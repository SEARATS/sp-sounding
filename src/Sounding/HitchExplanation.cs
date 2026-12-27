// Sounding · Selected frame attribution
//
// Purpose
//   Reconcile the observed interval with measured self time on the selected thread.
// Responsibilities
//   Preserve the recorded heartbeat, separate excluded time from unexplained time,
//   and link each contributor to a measured execution of its costliest method.

using System;
using System.Collections.Generic;
using System.Linq;

namespace Sounding
{
    internal sealed class HitchExplanation
    {
        internal readonly FrameRecord Frame;
        internal readonly long Included;
        internal readonly int Pieces;
        internal readonly long? Measured, Unexplained;
        private readonly string? limitation;
        private readonly int lane;

        /// <summary>Assigns the frame by end tick before intersecting its work with the disjoint phase slices.</summary>
        internal HitchExplanation(FrameRecord frame, IReadOnlyList<(long Start, long End)> scope, ModRanking? ranking)
        {
            Frame = frame;
            lane = ranking?.Lane ?? -1;
            if (!ContainsEnd(frame, scope))
            {
                limitation = "Frame ends outside the selected scope";
                return;
            }
            foreach (var slice in scope)
            {
                long overlap = Math.Min(slice.End, frame.EndTicks) - Math.Max(slice.Start, frame.StartTicks);
                if (overlap <= 0) continue;
                Included += overlap;
                Pieces++;
            }
            if (ranking == null) limitation = "No retained method evidence";
            else if (ranking.Gap || ranking.Loss != DetailLoss.None)
                limitation = "Incomplete trace · " + (ranking.Loss == DetailLoss.None ?
                    "missing entry, child, or exit" : ranking.Loss.ToString());
            else if (ranking.Frames != 1 || ranking.BindingGap) limitation = "Incomplete frame or probe coverage";
            else
            {
                Measured = ranking.Mods.Sum(row => row.Self);
                // Other threads can overlap the whole frame. Only main-thread self explains its wall time.
                if (lane < 0) Unexplained = Included - Measured;
            }
        }

        /// <summary>Keeps an excluded frame out of all hitch links without changing general interval analysis.</summary>
        /// <param name="source">The capture's original probe bindings and retained events.</param>
        /// <param name="frames">Retained frame records in chronological order.</param>
        /// <param name="scope">Ordered disjoint phase slices in recorder ticks.</param>
        /// <param name="lane">Minus one for main, otherwise the measured worker lane.</param>
        /// <param name="number">Pinned frame number, or null to keep the whole interval.</param>
        /// <returns>The scoped ranking with empty selection for an expired or excluded frame.</returns>
        internal static ModRanking Rank(ProbeEvidence source, IHistoryView<FrameRecord> frames,
            IReadOnlyList<(long Start, long End)> scope, int lane, long? number)
        {
            if (number.HasValue && (!(FrameLookup.Find(frames, number.Value) is FrameRecord frame) ||
                !ContainsEnd(frame, scope))) scope = Array.Empty<(long, long)>();
            var ranking = new ModRanking(source, frames, scope, lane, number);
            // Keep the actual entries across a mid-frame publication, but a frame
            // excluded for changing coverage cannot support a winning chain.
            if (number.HasValue && ranking.Excluded != 0) ranking.Partial = true;
            return ranking;
        }

        /// <summary>Applies the same open-left, closed-right assignment as phase frame navigation.</summary>
        private static bool ContainsEnd(FrameRecord frame, IReadOnlyList<(long Start, long End)> scope)
        {
            foreach (var slice in scope)
                if (frame.EndTicks > slice.Start && frame.EndTicks <= slice.End) return true;
            return false;
        }

        /// <summary>Returns the highest positive observed self cost with the ranking's stable definition tie break.</summary>
        internal RankRow? Lead(RankRow owner) => Measured.HasValue && owner.Self > 0 ?
            ModRanking.Sort(owner.Methods, RankOrder.Self).First() : null;

        /// <summary>Distinguishes an unmeasured remainder from a gap whose size cannot be established.</summary>
        internal string Describe(long frequency)
        {
            string Time(long ticks) => $"{ticks * (1000.0 / frequency):G7} ms";
            long duration = Frame.EndTicks - Frame.StartTicks;
            var segment = Frame.Segment;
            string label = Frame.IsHitch ? "Hitch" : "Frame";
            string text = $"{label} #{Frame.Number} · segment {segment.Number} · {segment.BoundaryLabel ?? "unknown boundary"}" +
                (segment.PossibleFrameMisalignment ? " · possible one-frame misalignment" : "") +
                $"\n[{Frame.StartTicks}, {Frame.EndTicks}) ticks · {Time(duration)}";
            if (Included != duration) text += $" · {Time(Included)} in {Pieces} slices · {Time(duration - Included)} excluded";
            if (limitation != null) return text + $"\n{limitation} · Self ranking and unexplained time unavailable.";
            if (lane >= 0) return text + $"\nWorker {lane} · {Time(Measured!.Value)} self. Overlaps main. See Main for unexplained time.";
            return text + $"\nMain · {Time(Measured!.Value)} measured self · {Time(Unexplained!.Value)} unexplained";
        }

        /// <summary>Names the winning definition and calls out a tie without attributing shared work twice.</summary>
        internal string Contributor(RankRow owner, long frequency)
        {
            var lead = Lead(owner);
            if (lead == null) return "";
            int ties = owner.Methods.Count(m => m.Self == lead.Self);
            return $"\nCostliest · {lead.Label} · {lead.Self * (1000.0 / frequency):G7} ms self" +
                (ties > 1 ? $" · {ties} tied" : "");
        }
    }
}
