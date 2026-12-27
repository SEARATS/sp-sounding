// Sounding · Mod and method ranking
//
// Purpose
//   Compare measured work over complete covered frames without averaging per-call costs.
// Responsibilities
//   Intersect observed frames with the investigation, sweep one measured stack, and
//   charge each interval to its innermost measured owner. Never merge worker lanes.
// Threading and performance
//   Read only on demand. Scratch is bounded by the frame ring, published definitions,
//   and one 64-entry stack. No invocation graph or per-call row allocations.

using System;
using System.Collections.Generic;
using System.Linq;

namespace Sounding
{
    internal enum RankOrder { Self, Calls, Worst }

    internal sealed class RankRow
    {
        internal readonly ProbeRevision Revision;
        internal readonly string Group;
        internal readonly ProbeMethod? Method;
        internal readonly List<RankRow> Methods = new List<RankRow>();
        internal readonly RankRow? Mod;
        internal MethodStatistics? Timing;
        internal readonly int Eligible;
        internal int LastRevision;
        internal string Publication => Revision.Revision == LastRevision ? $"R{LastRevision}" :
            $"R{Revision.Revision}–{LastRevision}";
        internal int Instrumented, Observed, Failed, Frames, Entries, Clipped;
        internal bool Gap;
        internal long Self, Worst;
        internal long? WorstFrame;
        private long current, cost;
        internal double? PerFrame => Gap || Frames == 0 || Instrumented == 0 ? (double?)null : Self / (double)Frames;
        internal string Label => Method?.Name ?? (Group == ProbeRevision.Shared ? "Shared" :
            Group == ProbeRevision.Unknown ? "Unresolved" : Group);
        internal string Id => Method == null ? $"{Revision.Revision}/{Group}" :
            $"{Revision.Revision}/{Method.Key.Module:N}/{Method.Key.Token:x8}";

        /// <summary>Creates one owner row or one installed or failed definition under that owner.</summary>
        internal RankRow(ProbeRevision revision, string group, int eligible, ProbeMethod? method = null, RankRow? mod = null)
        {
            Revision = revision;
            LastRevision = revision.Revision;
            Group = group;
            Eligible = eligible;
            Method = method;
            Mod = mod;
            if (method == null) return;
            Failed = method.Failure == null ? 0 : 1;
            Instrumented = 1 - Failed;
            mod!.Methods.Add(this);
            mod.Failed += Failed;
            mod.Instrumented += Instrumented;
        }

        /// <summary>Counts entries separately from clipped continuations and distinct observed bodies.</summary>
        internal void Observe(bool entered, bool clipped)
        {
            if (entered)
            {
                Entries++;
                Mod!.Entries++;
                if (Observed == 0) { Observed = 1; Mod.Observed++; }
            }
            if (clipped) { Clipped++; Mod!.Clipped++; }
        }

        /// <summary>Accumulates consecutive contributions to one frame before comparing frame peaks.</summary>
        internal void Add(long frame, long ticks)
        {
            if (frame != current) { current = frame; cost = 0; }
            cost += ticks;
            Self += ticks;
            if (cost > Worst) { Worst = cost; WorstFrame = frame; }
        }
    }

    internal sealed partial class ModRanking
    {
        internal readonly Guid Capture;
        internal readonly long Generation;
        internal readonly int Lane;
        internal readonly long? Frame;
        internal readonly IReadOnlyList<(long Start, long End)> Scope;
        internal readonly List<RankRow> Mods = new List<RankRow>();
        internal readonly SortedDictionary<int, int> Workers = new SortedDictionary<int, int>();
        internal bool Gap, Partial;
        internal bool BindingGap { get; private set; }
        internal int Frames, Excluded;
        private readonly List<(long Number, long Start, long End, int Binding)> windows =
            new List<(long, long, long, int)>();
        private readonly Dictionary<ProbeMethod, RankRow> methods = new Dictionary<ProbeMethod, RankRow>();
        private readonly (Invocation Call, RankRow Row, long Children)[] stack = new (Invocation, RankRow, long)[64];
        private int depth, cursor;
        private long tick;

        /// <summary>Projects the same entry bindings and investigation in live, frozen, and reopened data.</summary>
        /// <param name="source">Detached bindings and the retained numeric trace.</param>
        /// <param name="frames">The chronological retained frame window for this capture.</param>
        /// <param name="scope">Ordered, nonoverlapping, half-open investigation intervals.</param>
        /// <param name="lane">Minus one for the original main thread, otherwise an exact worker slot.</param>
        /// <param name="frame">Optional retained frame number within the scope.</param>
        internal ModRanking(ProbeEvidence source, IHistoryView<FrameRecord> frames,
            IReadOnlyList<(long Start, long End)> scope, int lane = -1, long? frame = null)
        {
            evidence = source;
            history = frames;
            Capture = source.Capture;
            Generation = source.Generation;
            Lane = lane;
            Frame = frame;
            Scope = scope;
            Partial = frames.Overwritten != 0 || frames.Count > 0 && frames[0].Number > 1;
            Index(frames, source.Revisions);
            Gap = source.Incomplete();
            long sequence = 0;
            foreach (var c in source.Read())
            {
                bool main = c.Id.Thread == source.MainThread;
                if (!main) Workers[c.Id.Lane] = c.Id.Thread;
                if (lane < 0 ? !main : main || lane != c.Id.Lane) continue;
                if (c.Id.Sequence != ++sequence) Gap = true;
                if (Gap) continue;
                Enter(c);
            }
            while (depth > 0 && !Gap) Leave();
            Gap |= source.Incomplete() || lane >= 0 && !Workers.ContainsKey(lane);
            foreach (var row in Mods)
            {
                // A partial binding cannot support an individual frame's contributor order.
                row.Gap = Gap || Frame.HasValue && BindingGap;
                foreach (var child in row.Methods) child.Gap = row.Gap;
            }
        }

        /// <summary>Counts each valid end-assigned frame once, even when it contains no measured calls.</summary>
        private void Index(IHistoryView<FrameRecord> frames, IReadOnlyList<ProbeRevision> revisions)
        {
            int revision = 0, slice = 0;
            var active = new HashSet<int>(revisions.Where(r => r.Methods.Any(m => m.Failure == null)).Select(r => r.Coverage));
            // Ownership can change without changing the set of probed keys. A previous
            // claimant must never inherit the new claimant's idle frames, or vice versa.
            var binding = new int[revisions.Count];
            var counts = new int[revisions.Count];
            for (int i = 1; i < revisions.Count; i++)
                binding[i] = SameBindings(revisions[i - 1], revisions[i]) ? binding[i - 1] : i;
            long? previous = null;
            for (int i = 0; i < frames.Count; i++)
            {
                var f = frames[i];
                if (Frame.HasValue && Frame != f.Number) continue;
                if (f.Segment.CaptureId != Capture || f.Segment.Generation != Generation)
                    throw new ArgumentException("Frame from another capture.", nameof(frames));
                if (previous.HasValue && previous != f.StartTicks) Partial = true;
                previous = f.EndTicks;
                while (slice < Scope.Count && Scope[slice].End < f.EndTicks) slice++;
                if (slice == Scope.Count) break;
                if (f.EndTicks <= Scope[slice].Start) continue;
                while (revision + 1 < revisions.Count && revisions[revision + 1].Start <= f.StartTicks) revision++;
                var r = revisions[revision];
                int last = revision;
                while (last + 1 < revisions.Count && revisions[last + 1].Start < f.EndTicks) last++;
                if (f.EndTicks <= f.StartTicks || f.StartTicks < r.Start || !active.Contains(r.Coverage) ||
                    binding[revision] != binding[last])
                {
                    Excluded++;
                    continue;
                }
                counts[binding[revision]]++;
                Frames++;
                // A child can begin and end between two heartbeats. Keep both exclusive pieces.
                int first = slice;
                while (first > 0 && Scope[first - 1].End > f.StartTicks) first--;
                for (int j = first; j <= slice; j++)
                    windows.Add((f.Number, Math.Max(f.StartTicks, Scope[j].Start),
                        Math.Min(f.EndTicks, Scope[j].End), revisions[binding[revision]].Revision));
            }
            ProbeRevision? previousScan = null;
            var groups = new Dictionary<string, RankRow>(StringComparer.Ordinal);
            for (int i = 0; i < revisions.Count; i++)
            {
                var r = revisions[i];
                int n = counts[binding[i]];
                // A pure slot reorder cannot split an owner's cost or count a second observed method.
                if (previousScan != null && binding[i] != i)
                {
                    foreach (var mod in groups.Values) mod.LastRevision = r.Revision;
                    var prior = previousScan.Methods.ToDictionary(m => m.Key);
                    foreach (var m in r.Methods)
                    {
                        var row = methods[prior[m.Key]];
                        row.LastRevision = r.Revision;
                        methods.Add(m, row);
                    }
                    previousScan = r;
                    continue;
                }
                previousScan = r;
                groups.Clear();
                foreach (var pair in r.Eligible)
                {
                    var mod = new RankRow(r, pair.Key, pair.Value) { Frames = n };
                    groups.Add(pair.Key, mod);
                    Mods.Add(mod);
                }
                foreach (var m in r.Methods)
                    methods.Add(m, new RankRow(r, m.Group, 1, m, groups[m.Group]) { Frames = n });
            }
        }

        /// <summary>Combines adjacent identical plans only when every owner, claim, and target still agrees.</summary>
        private static bool SameBindings(ProbeRevision prior, ProbeRevision current)
        {
            if (prior.Coverage != current.Coverage || prior.Limited != current.Limited ||
                prior.Methods.Length != current.Methods.Length || prior.Eligible.Count != current.Eligible.Count ||
                !prior.Eligible.All(p => current.Eligible.TryGetValue(p.Key, out int n) && p.Value == n)) return false;
            var definitions = prior.Methods.ToDictionary(m => m.Key);
            return current.Methods.All(m => definitions.TryGetValue(m.Key, out var old) &&
                m.Name == old.Name && m.Mod == old.Mod && m.Owner == old.Owner && m.Basis == old.Basis &&
                m.Failure == old.Failure && m.Candidates.SequenceEqual(old.Candidates) && m.Targets.SequenceEqual(old.Targets));
        }

        /// <summary>Advances once through the selected frames, crediting only the current measured leaf.</summary>
        private void Advance(long end)
        {
            while (cursor < windows.Count)
            {
                var w = windows[cursor];
                if (w.Start >= end) break;
                long amount = Math.Min(w.End, end) - Math.Max(w.Start, tick);
                if (depth != 0 && amount > 0)
                {
                    var row = stack[depth - 1].Row;
                    if (row.Revision.Revision == w.Binding)
                    {
                        row.Add(w.Number, amount);
                        row.Mod!.Add(w.Number, amount);
                    }
                    else BindingGap = Partial = true;
                }
                if (w.End > end) break;
                cursor++;
            }
            tick = end;
        }

        /// <summary>Uses recorded parent sequences even for nested zero-duration calls at the same tick.</summary>
        private void Enter(Invocation call)
        {
            while (depth > 0 && stack[depth - 1].Call.Id.Sequence != call.ParentSequence)
            {
                Leave();
                if (Gap) return;
            }
            if (depth == 0 && call.ParentSequence != 0 || depth == stack.Length || call.End < call.Start ||
                depth > 0 && (stack[depth - 1].Call.End < call.End || stack[depth - 1].Call.End < call.Start))
            {
                Gap = true;
                return;
            }
            Advance(call.Start);
            if (depth > 0) stack[depth - 1].Children++;
            var row = methods[call.Method];
            if (cursor < windows.Count)
            {
                var w = windows[cursor];
                if (w.Start <= call.Start || call.End == null || w.Start < call.End)
                {
                    bool entered = w.Start <= call.Start && w.Binding == row.Revision.Revision;
                    long until = w.End;
                    for (int j = cursor + 1; until < call.End && j < windows.Count &&
                        windows[j].Start == until && windows[j].Binding == w.Binding; j++) until = windows[j].End;
                    row.Observe(entered, !entered || call.End == null || call.End > until);
                    if (call.End == null) Gap = true;
                }
            }
            stack[depth++] = (call, row, 0);
        }

        /// <summary>Rejects missing exits or children before exposing a ranking.</summary>
        private void Leave()
        {
            var entry = stack[depth - 1];
            if (entry.Call.End is long end)
            {
                if (entry.Children != entry.Call.Children || end < tick) Gap = true;
                else Advance(end);
            }
            else if (cursor < windows.Count) Gap = true;
            depth--;
        }

        /// <summary>Sorts unavailable work last and breaks ties by stable owner and definition identity.</summary>
        internal static IEnumerable<RankRow> Sort(IEnumerable<RankRow> rows, RankOrder order) =>
            rows.OrderByDescending(r => r.PerFrame.HasValue)
                .ThenByDescending(r => order == RankOrder.Calls ? r.Entries :
                    order == RankOrder.Worst ? r.Worst : r.PerFrame)
                .ThenBy(r => r.Group, StringComparer.Ordinal).ThenBy(r => r.Revision.Revision)
                .ThenBy(r => r.Method?.Key.Module).ThenBy(r => r.Method?.Key.Token);
    }
}
