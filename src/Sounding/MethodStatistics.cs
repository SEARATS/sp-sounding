// Sounding · Method timing distributions
//
// Purpose
//   Separate work inside the selected intervals from the duration of complete calls.
// Responsibilities
//   Intersect retained time with phase slices, subtract direct measured children,
//   and calculate exact order statistics independently for each metric.
// Threading and performance
//   Run on demand outside probes. Keep a depth-64 stack, pooled numeric samples,
//   and a sequence sort only for a recycled or otherwise incomplete trace.

using System;
using System.Buffers;
using System.Collections.Generic;

namespace Sounding
{
    internal sealed class MethodStatistics
    {
        internal sealed class Duration
        {
            internal long Overlap, Total, Minimum, Maximum, Median, P95, P99;
            internal int Valid, NearFloor, Missing;
            internal double? Mean => Valid == 0 ? (double?)null : Total / (double)Valid;
            private long[] samples = Array.Empty<long>();

            /// <summary>Accumulates overlap separately. Only whole calls enter the order statistics.</summary>
            internal void Add(long ticks, bool whole, double? floor)
            {
                Overlap = checked(Overlap + ticks);
                if (!whole) return;
                if (Valid == samples.Length)
                {
                    var larger = ArrayPool<long>.Shared.Rent(Math.Max(16, Valid * 2));
                    Array.Copy(samples, larger, Valid);
                    Release();
                    samples = larger;
                }
                if (Valid == 0 || ticks < Minimum) Minimum = ticks;
                if (Valid == 0 || ticks > Maximum) Maximum = ticks;
                samples[Valid++] = ticks;
                Total = checked(Total + ticks);
                if (ticks <= floor) NearFloor++;
            }

            /// <summary>Uses one-based ceiling ranks, including for even populations and ties.</summary>
            internal void Finish()
            {
                if (Valid == 0) return;
                if (Minimum != Maximum) Array.Sort(samples, 0, Valid);
                Median = samples[(50 * Valid - 1) / 100];
                P95 = samples[(95 * Valid - 1) / 100];
                P99 = samples[(99 * Valid - 1) / 100];
            }

            /// <summary>Returns numeric scratch as soon as the page has been reduced.</summary>
            internal void Release()
            {
                if (samples.Length != 0) ArrayPool<long>.Shared.Return(samples);
                samples = Array.Empty<long>();
            }
        }

        internal readonly Duration Inclusive = new Duration(), Self = new Duration();
        internal int Entries, Clipped, Truncated, Pending, MissingParents;
        internal long? From, Through;
        internal int Slices;
        internal bool Partial;
        internal DetailLoss Loss;
        internal double? FloorMilliseconds;
        internal int Lane, Thread;
    }

    internal sealed partial class ModRanking
    {
        private readonly ProbeEvidence evidence;
        private readonly IHistoryView<FrameRecord> history;

        // Complete frames use end assignment for the ranking. Interval accounting
        // retains both sides of a phase boundary inside a single observed frame.
        private sealed class MethodWindow
        {
            private readonly List<(long Start, long End, long Prior)> parts =
                new List<(long, long, long)>();

            /// <summary>Merges contiguous selected time and indexes elapsed ticks before each slice.</summary>
            internal MethodWindow(ModRanking ranking)
            {
                int first = 0;
                long total = 0;
                for (int i = 0; i < ranking.history.Count; i++)
                {
                    var frame = ranking.history[i];
                    if (ranking.Frame.HasValue && ranking.Frame != frame.Number) continue;
                    while (first < ranking.Scope.Count && ranking.Scope[first].End <= frame.StartTicks) first++;
                    for (int j = first; j < ranking.Scope.Count && ranking.Scope[j].Start < frame.EndTicks; j++)
                    {
                        long start = Math.Max(frame.StartTicks, ranking.Scope[j].Start);
                        long end = Math.Min(frame.EndTicks, ranking.Scope[j].End);
                        if (end <= start) continue;
                        int last = parts.Count - 1;
                        if (last >= 0 && parts[last].End == start)
                            parts[last] = (parts[last].Start, end, parts[last].Prior);
                        else parts.Add((start, end, total));
                        total += end - start;
                    }
                }
            }

            /// <summary>Finds the first slice ending strictly after a tick, including calls of zero duration.</summary>
            private int Find(long tick)
            {
                int lo = 0, hi = parts.Count;
                while (lo < hi)
                {
                    int mid = (lo + hi) / 2;
                    if (parts[mid].End <= tick) lo = mid + 1;
                    else hi = mid;
                }
                return lo;
            }

            /// <summary>Reports only time when this exact entry binding could receive calls.</summary>
            internal void Coverage(MethodStatistics result, long from, long until)
            {
                if (until <= from) return;
                for (int i = Find(from); i < parts.Count && parts[i].Start < until; i++)
                {
                    result.From ??= Math.Max(from, parts[i].Start);
                    result.Through = Math.Min(until, parts[i].End);
                    result.Slices++;
                }
            }

            /// <summary>Computes the selected overlap without turning disjoint pieces into calls.</summary>
            internal long Clip(long start, long? end, out bool entered, out bool whole, out bool intersects)
            {
                int i = Find(start);
                entered = i < parts.Count && parts[i].Start <= start;
                intersects = entered || i < parts.Count && (!end.HasValue || parts[i].Start < end);
                whole = entered && end <= parts[i].End;
                if (!intersects || !end.HasValue) return 0;
                if (whole) return end.Value - start;
                int last = Find(end.Value - 1);
                if (last == parts.Count || parts[last].Start >= end) last--;
                var tail = parts[last];
                return tail.Prior + Math.Min(end.Value, tail.End) - tail.Start -
                    (parts[i].Prior + Math.Max(0, start - parts[i].Start));
            }
        }

        private readonly struct Sample : IComparable<Sample>
        {
            internal readonly long Sequence, Parent, Start, End, Children;
            internal readonly ProbeMethod Method;
            internal readonly bool Threw, NearFloor;

            /// <summary>Encodes an absent exit in the child count. A live entry has no final child count.</summary>
            internal Sample(Invocation call)
            {
                Sequence = call.Id.Sequence;
                Parent = call.ParentSequence;
                Start = call.Start;
                End = call.End.GetValueOrDefault();
                Children = call.End.HasValue ? call.Children : call.Truncated ? -2 : -1;
                Method = call.Method;
                Threw = call.Threw;
                NearFloor = call.NearFloor;
            }

            /// <summary>Orders recycled slots by their immutable identity on the selected lane.</summary>
            public int CompareTo(Sample other) => Sequence.CompareTo(other.Sequence);
        }

        private struct Level
        {
            internal Sample Call;
            internal CallNode? Path;
            internal long Children, ChildTicks;
            internal bool Invalid;
        }

        /// <summary>Reduces a visible method page or a requested offline group once per selection.</summary>
        /// <param name="rows">Method rows belonging to this ranking, from the same lane and capture.</param>
        /// <param name="frequency">Positive session ticks per second for the calibration comparison.</param>
        /// <remarks>Scratch is released before returning. No new entries are admitted by this operation.</remarks>
        internal void Measure(IReadOnlyList<RankRow> rows, long frequency)
        {
            if (rows.Count == 0 || rows[0].Method == null) return;
            var wanted = new Dictionary<RankRow, MethodStatistics>();
            var window = new MethodWindow(this);
            foreach (var row in rows)
            {
                if (row.Timing != null) continue;
                var result = new MethodStatistics
                {
                    FloorMilliseconds = evidence.FloorMilliseconds, Loss = evidence.Loss,
                    Lane = Lane, Thread = Lane < 0 ? evidence.MainThread :
                        Workers.TryGetValue(Lane, out int thread) ? thread : 0,
                    Partial = Partial || Gap
                };
                long until = long.MaxValue;
                foreach (var revision in evidence.Revisions)
                    if (revision.Revision > row.LastRevision) { until = revision.Start; break; }
                window.Coverage(result, row.Revision.Start, until);
                wanted.Add(row, result);
            }
            if (wanted.Count == 0) return;
            try
            {
                if (!Walk(window, wanted, evidence.FloorMilliseconds * frequency / 1000, null)) return;
                foreach (var pair in wanted)
                {
                    pair.Value.Inclusive.Finish();
                    pair.Value.Self.Finish();
                    pair.Key.Timing = pair.Value;
                }
            }
            finally
            {
                foreach (var result in wanted.Values)
                {
                    result.Inclusive.Release();
                    result.Self.Release();
                }
            }
        }

        /// <summary>Feeds distributions, grouped paths, or individual entries from the same ordered lane and interval arithmetic.</summary>
        private bool Walk(MethodWindow window, Dictionary<RankRow, MethodStatistics>? wanted, double? floor,
            CallTree? tree, InvocationHistory? entries = null)
        {
            var stack = new Level[64];
            int size = 0;

            void Complete()
            {
                var level = stack[--size];
                var call = level.Call;
                long? end = call.Children < 0 ? (long?)null : call.End;
                long ticks = window.Clip(call.Start, end, out bool entered, out bool whole, out bool overlaps);
                bool parent = size > 0 && stack[size - 1].Call.Sequence == call.Parent;
                if (parent)
                {
                    ref var caller = ref stack[size - 1];
                    caller.Children++;
                    if (!end.HasValue) caller.Invalid = true;
                    else caller.ChildTicks += ticks;
                }
                bool validSelf = end.HasValue && !level.Invalid && call.Children == level.Children && level.ChildTicks <= ticks;
                if (entries != null)
                {
                    entries.Close(size, parent, overlaps, whole, ticks, validSelf ? ticks - level.ChildTicks : (long?)null);
                    return;
                }
                if (!overlaps) return;
                if (tree != null)
                {
                    level.Path!.Observe(entered, whole, call.Children, ticks, validSelf ? ticks - level.ChildTicks : (long?)null);
                    return;
                }
                if (!wanted!.TryGetValue(methods[call.Method], out var result)) return;
                if (entered) result.Entries++;
                if (!parent && call.Parent != 0) result.MissingParents++;
                if (!end.HasValue)
                {
                    if (call.Children == -2) result.Truncated++;
                    else result.Pending++;
                    result.Inclusive.Missing++;
                    result.Self.Missing++;
                    return;
                }
                if (!whole) result.Clipped++;
                result.Inclusive.Add(ticks, whole, floor);
                if (!validSelf)
                    result.Self.Missing++;
                else result.Self.Add(ticks - level.ChildTicks, whole, floor);
            }

            void Push(Sample call)
            {
                while (size > 0 && stack[size - 1].Call.Sequence != call.Parent &&
                    stack[size - 1].Call.Children >= 0 && stack[size - 1].Call.End <= call.Start) Complete();
                CallNode? path = null;
                if (tree != null)
                {
                    var parent = size > 0 && stack[size - 1].Call.Sequence == call.Parent ? stack[size - 1].Path : null;
                    path = tree.Bind(parent, call.Method, methods[call.Method], parent == null ? call.Parent : 0);
                }
                entries?.Begin(size, call.Sequence, call.Parent, call.Start, call.End, call.Children,
                    call.Method, methods[call.Method], call.Threw, call.NearFloor);
                stack[size++] = new Level { Call = call, Path = path };
            }

            Sample[]? scratch = null;
            try
            {
                int count = 0, pivot = 0, selectedLane = -1;
                long sequence = 0;
                bool lost = evidence.Incomplete();
                if (lost && (evidence.Loss == DetailLoss.None || (evidence.Loss & DetailLoss.Overwrite) != 0))
                    scratch = ArrayPool<Sample>.Shared.Rent(RankingFile.Capacity);
                foreach (var call in evidence.Read())
                {
                    if (call.Id.Capture != Capture || call.Id.Generation != Generation) return false;
                    if (Lane < 0 ? call.Id.Thread != evidence.MainThread : call.Id.Lane != Lane ||
                        !Workers.TryGetValue(Lane, out int thread) || call.Id.Thread != thread) continue;
                    if (selectedLane < 0)
                    {
                        selectedLane = call.Id.Lane;
                        if (entries != null) entries.Lane = selectedLane;
                    }
                    if (call.Id.Lane != selectedLane) return false;
                    var sample = new Sample(call);
                    if (scratch != null)
                    {
                        // Most wrapped lanes contain two sorted runs. Reservations
                        // that skipped a live slot can leave more than one break.
                        if (count != 0 && scratch[count - 1].Sequence > sample.Sequence)
                            pivot = pivot == 0 ? count : -1;
                        scratch[count++] = sample;
                    }
                    else
                    {
                        if (sample.Sequence != ++sequence) return false;
                        Push(sample);
                    }
                }
                if (scratch != null)
                {
                    if (pivot < 0 || pivot > 0 && scratch[count - 1].Sequence > scratch[0].Sequence)
                    {
                        Array.Sort(scratch, 0, count);
                        pivot = 0;
                    }
                    for (int i = pivot; i < count; i++) Push(scratch[i]);
                    for (int i = 0; i < pivot; i++) Push(scratch[i]);
                }
                else if (!lost && evidence.Incomplete()) return false;
                while (size != 0) Complete();
                return entries == null || lost == evidence.Incomplete();
            }
            finally
            {
                if (scratch != null) ArrayPool<Sample>.Shared.Return(scratch, true);
            }
        }
    }
}
