// Sounding · Hot path and retained invocation history
//
// Purpose
//   Find the costliest connected measured execution on one thread and reopen its entries.
// Responsibilities
//   Compare individual child branches, preserve capture-local identity, and expose missing evidence.
// Threading and performance
//   The visible review owns the index. Blocks are reusable on the next live refresh.
//   One entry per retained call, one candidate per stack level, and one winning path.

using System;
using System.Collections.Generic;

namespace Sounding
{
    internal readonly struct InvocationSelection
    {
        internal readonly (Guid Capture, long Generation, int Thread, int Lane, long Sequence) Id;
        internal readonly int Phase;
        internal readonly bool Exclusive;
        internal readonly long? Frame;

        /// <summary>Freezes a review target independently of page order, the physical slot, and the current catalog.</summary>
        internal InvocationSelection((Guid, long, int, int, long) id, int phase, bool exclusive, long? frame)
        {
            Id = id;
            Phase = phase;
            Exclusive = exclusive;
            Frame = frame;
        }
    }

    internal struct RetainedCall
    {
        internal long Sequence, Parent, Start, End, Inclusive, Self;
        internal ProbeMethod Binding;
        internal RankRow Row;
        internal int ParentIndex;
        internal bool Pending, Truncated, Threw, NearFloor, Overlaps, Whole, Visible;
        internal bool Complete => !Pending && !Truncated;
        internal string Title => $"#{Sequence} · " + CallNode.Endpoint(Binding, Row.Revision.Coverage);
    }

    internal sealed class InvocationHistory
    {
        private const int Block = 512;
        private readonly List<RetainedCall[]> blocks;
        private readonly ModRanking ranking;
        private readonly IHistoryView<FrameRecord> frames;
        private readonly long origin;
        private readonly (int Index, Candidate Best)[] stack = new (int, Candidate)[64];
        private Candidate best;
        private RankRow? contributor;
        private readonly List<int> connected = new List<int>();
        private Candidate through;
        private bool missing;
        internal int Count { get; private set; }
        internal int Lane = -1;
        internal readonly int Thread;
        internal bool Stable { get; private set; }
        internal readonly List<int> Hot = new List<int>(64);
        internal long? Score => Hot.Count == 0 ? (long?)null : best.Score;
        internal int Ties => Hot.Count == 0 ? 0 : best.Ties;
        internal ref readonly RetainedCall this[int i] => ref blocks[i / Block][i % Block];

        private struct Candidate
        {
            internal int Leaf, Ties;
            internal long Score;

            /// <summary>Keep the first maximum. Ordered depth-first traversal visits tied sequences lexicographically.</summary>
            internal void Compare(Candidate branch)
            {
                if (Ties == 0 || branch.Score > Score) this = branch;
                else if (branch.Score == Score) Ties += branch.Ties;
            }
        }

        /// <summary>Uses only detached review scratch. No slots are reserved in the recorder.</summary>
        internal InvocationHistory(ModRanking ranking, IHistoryView<FrameRecord> frames, long origin, int thread,
            List<RetainedCall[]>? storage)
        {
            this.ranking = ranking;
            this.frames = frames;
            this.origin = origin;
            Thread = thread;
            blocks = storage ?? new List<RetainedCall[]>();
        }

        /// <summary>Appends one entry in sequence order before any children. Never intern repeated executions.</summary>
        internal void Begin(int depth, long sequence, long parent, long start, long end, long children,
            ProbeMethod binding, RankRow row, bool threw, bool nearFloor)
        {
            if (Count == RankingFile.Capacity) throw new InvalidOperationException("Invocation capacity exceeded.");
            if (Count % Block == 0 && Count / Block == blocks.Count) blocks.Add(new RetainedCall[Block]);
            stack[depth] = (Count, default);
            blocks[Count / Block][Count % Block] = new RetainedCall
            {
                Sequence = sequence, Parent = parent, Start = start, End = end, Binding = binding, Row = row,
                Pending = children == -1, Truncated = children == -2, Threw = threw, NearFloor = nearFloor,
                ParentIndex = -1
            };
            Count++;
        }

        /// <summary>Extends only the best measured child branch with this call's clipped self contribution.</summary>
        internal void Close(int depth, bool parent, bool overlaps, bool whole, long inclusive, long? self)
        {
            var (index, branch) = stack[depth];
            ref var call = ref blocks[index / Block][index % Block];
            if (parent) call.ParentIndex = stack[depth - 1].Index;
            call.Overlaps = overlaps;
            call.Whole = whole;
            call.Inclusive = inclusive;
            call.Self = self ?? -1;
            call.Visible = overlaps || branch.Ties != 0;
            if (!call.Visible) return;
            if (!self.HasValue || !parent && call.Parent != 0) missing = true;
            if (branch.Ties == 0) branch = new Candidate { Leaf = index, Ties = 1 };
            branch.Score = checked(branch.Score + self.GetValueOrDefault());
            if (parent) stack[depth - 1].Best.Compare(branch);
            else if (call.Parent == 0) best.Compare(branch);
        }

        /// <summary>Publishes one verified chain only after all competing roots and coverage have been examined.</summary>
        internal void Finish(bool stable)
        {
            Stable = stable;
            if (!stable || missing || ranking.Gap || ranking.Partial || best.Ties == 0) return;
            for (int i = best.Leaf; i >= 0; i = this[i].ParentIndex) Hot.Add(i);
            Hot.Reverse();
        }

        /// <summary>Allows clicks to page the cached branch without rescanning history between shared refreshes.</summary>
        internal bool HasPath(RankRow method) => method == contributor;

        /// <summary>Scores actual visible leaves whose measured ancestry includes positive self work by the chosen method.</summary>
        /// <param name="method">The winning method row from this frame's contributor ranking.</param>
        /// <returns>The best connected chain, its clipped self ticks, and the number of tied leaves. No path on loss.</returns>
        internal (IReadOnlyList<int> Path, long Score, int Ties) Through(RankRow method)
        {
            if (contributor == method) return (connected, through.Score, through.Ties);
            connected.Clear();
            contributor = method;
            through = default;
            if (Hot.Count == 0) return (connected, 0, 0);
            // Preorder keeps the previous visible entry at the top. It is a leaf exactly
            // when the next entry is not its child. Descend by parent identity, never time.
            var path = new (int Index, long Score, bool Selected)[64];
            int depth = 0;
            for (int i = 0; i <= Count; i++)
            {
                if (i < Count && !this[i].Visible) continue;
                int parent = i < Count ? this[i].ParentIndex : -1;
                if (depth > 0 && path[depth - 1].Index != parent)
                {
                    var leaf = path[depth - 1];
                    if (leaf.Selected) through.Compare(new Candidate { Leaf = leaf.Index, Score = leaf.Score, Ties = 1 });
                    while (depth > 0 && path[depth - 1].Index != parent) depth--;
                }
                if (i == Count) break;
                var prefix = depth > 0 ? path[depth - 1] : default;
                path[depth++] = (i, prefix.Score + this[i].Self, prefix.Selected || this[i].Row == method && this[i].Self > 0);
            }
            if (through.Ties > 0)
            {
                for (int i = through.Leaf; i >= 0; i = this[i].ParentIndex) connected.Add(i);
                connected.Reverse();
            }
            return (connected, through.Score, through.Ties);
        }

        /// <summary>Looks up an exact retained identity, including the physical lane of the original main thread.</summary>
        internal int Find(InvocationSelection selection)
        {
            var id = selection.Id;
            if (!Stable || id.Capture != ranking.Capture || id.Generation != ranking.Generation ||
                id.Thread != Thread || id.Lane != Lane) return -1;
            int lo = 0, hi = Count;
            while (lo < hi)
            {
                int mid = (lo + hi) / 2;
                if (this[mid].Sequence < id.Sequence) lo = mid + 1;
                else hi = mid;
            }
            return lo < Count && this[lo].Sequence == id.Sequence ? lo : -1;
        }

        /// <summary>Captures a navigation target that remains meaningful after a fresh reduction or export.</summary>
        internal InvocationSelection Select(int index, int phase, bool exclusive) =>
            new InvocationSelection((ranking.Capture, ranking.Generation, Thread, Lane, this[index].Sequence),
                phase, exclusive, ranking.Frame);

        /// <summary>Keys queued clicks to the visible invocation even if live history rolls between paints.</summary>
        internal string Target(int index) =>
            $"{ranking.Capture:N}/{ranking.Generation}/{Thread}/{Lane}/{this[index].Sequence}";

        /// <summary>Returns the first and last retained frame touched by the original span, including point events.</summary>
        internal (long? First, long? Last) Range(int index)
        {
            ref readonly var call = ref this[index];
            int lo = 0, hi = frames.Count;
            while (lo < hi)
            {
                int mid = (lo + hi) / 2;
                if (frames[mid].EndTicks <= call.Start) lo = mid + 1;
                else hi = mid;
            }
            if (lo == frames.Count) return (null, null);
            int first = lo;
            if (call.Complete && call.Start == call.End)
            {
                if (frames[first].StartTicks > call.Start) return (null, null);
                return (frames[first].Number, frames[first].Number);
            }
            hi = frames.Count;
            while (lo < hi)
            {
                int mid = (lo + hi) / 2;
                if (!call.Complete || frames[mid].StartTicks < call.End) lo = mid + 1;
                else hi = mid;
            }
            if (first == lo) return (null, null);
            return (frames[first].Number, frames[lo - 1].Number);
        }

        /// <summary>Reports recorded limitations alongside the automatic winner or the reason for withholding it.</summary>
        internal string Status(long frequency, DetailLoss loss, double? floor)
        {
            string result = !Stable ? "Trace changed. Waiting for a stable sample." :
                missing || ranking.Gap || ranking.Partial ?
                    "Hot path unavailable · " + (missing ? "missing ancestry, child evidence, or exit." :
                        ranking.Gap ? "incomplete trace." : "partial frame or binding coverage.") :
                !Score.HasValue ? "No measured calls in this selection." :
                $"Hot path · {Score.Value * (1000.0 / frequency):G7} ms observed self" +
                (Ties > 1 ? $" · {Ties} tied paths, earliest root then sequence" : "");
            return (Lane < 0 ? "No retained lane" : $"Thread {Thread} · lane {Lane}") + (loss == DetailLoss.None ? "" : $" · {loss}") +
                (floor.HasValue ? $" · floor {floor:G5} ms" : " · floor unavailable") +
                "\n" + result + "\nNearest measured parents only. Self can include uninstrumented work and waits.";
        }

        /// <summary>Formats a visible row. Entry and exit are capture offsets. The score uses only selected work.</summary>
        internal string Describe(int index, long frequency)
        {
            var call = this[index];
            string Time(long ticks) => $"{ticks * (1000.0 / frequency):G7} ms";
            var (first, last) = Range(index);
            string range = first.HasValue ? $"retained frames {first}–{last}" : "no retained frame";
            string parent = call.Parent == 0 ? "Measured root" :
                (call.ParentIndex < 0 ? "Missing parent #" : "Parent #") + call.Parent;
            string validity = call.Pending ? "open" : call.Truncated ? "truncated" :
                call.Threw ? "exception exit" : "complete";
            string exit = call.Complete ? Time(call.End - origin) : "unavailable";
            string duration = call.Complete ? Time(call.End - call.Start) : "unavailable";
            string inclusive = call.Complete ? Time(call.Inclusive) : "unavailable";
            string self = call.Self >= 0 ? Time(call.Self) :
                call.Complete ? "unavailable · missing child evidence" : "unavailable";
            return $"{parent} · {range} · {validity}" + (call.NearFloor ? " · near floor" : "") +
                $"\nEntry +{Time(call.Start - origin)} · exit {exit} · duration {duration}" +
                $"\nSelected inclusive {inclusive} · observed self {self}" +
                (!call.Overlaps ? " · outside scope" : call.Whole ? "" : " · clipped");
        }
    }

    internal sealed partial class ModRanking
    {
        private InvocationHistory? invocations;
        internal bool HasInvocations => invocations != null;

        /// <summary>Rechecks a pinned frame against the current ring after a live rollover.</summary>
        internal bool Retains(long frame) => FrameLookup.Find(history, frame).HasValue;

        internal DetailLoss Loss => evidence.Loss;
        internal double? Floor => evidence.FloorMilliseconds;

        /// <summary>Runs the shared Methods walk once for a visible selection. Sealed review reuses its result.</summary>
        /// <param name="storage">Optional blocks owned by a single presenter for successive live reductions.</param>
        /// <returns>The selected lane's invocation index. An unstable result cannot be navigated.</returns>
        internal InvocationHistory Invocations(List<RetainedCall[]>? storage = null)
        {
            if (invocations != null) return invocations;
            int thread = Lane < 0 ? evidence.MainThread : Workers.TryGetValue(Lane, out int worker) ? worker : 0;
            var entries = new InvocationHistory(this, history, evidence.Revisions[0].Start, thread, storage);
            entries.Finish(Walk(new MethodWindow(this), null, null, null, entries));
            if (entries.Stable) invocations = entries;
            return entries;
        }
    }
}
