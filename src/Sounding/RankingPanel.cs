// Sounding · Mods tab and method drill-down
//
// Purpose
//   Keep inspection state outside a native presenter, including transfers and hidden periods.
// Responsibilities
//   Pin clicks to the painted owner and revision, reuse sealed results, and page visible rows.

using System;
using System.Linq;

namespace Sounding
{
    internal sealed class RankingPanel
    {
        internal const int PageSize = 4;
        internal ModRanking? Result { get; private set; }
        internal RankRow? Selected { get; private set; }
        internal RankRow[] Rows { get; private set; } = Array.Empty<RankRow>();
        internal int Offset { get; private set; }
        internal int Count { get; private set; }
        internal RankOrder Sort { get; private set; }
        internal int Lane { get; private set; } = -1;
        internal bool SingleFrame { get; private set; }
        internal int Reductions { get; private set; }
        private string? selection;
        private int previous, phase;
        private bool exclusive, frozen;
        private long? pinned;

        /// <summary>Releases the previous capture's selection and trace before another capture binds.</summary>
        internal void Reset()
        {
            Result = null;
            Selected = null;
            selection = null;
            Rows = Array.Empty<RankRow>();
            Count = Offset = previous = 0;
            Lane = -1;
            pinned = null;
            SingleFrame = frozen = false;
        }

        /// <summary>Runs only on the panel's shared content tick with the Mods tab visible.</summary>
        internal void Refresh(CaptureSession session, PhaseReview review)
        {
            var held = session.Frozen;
            var frames = held?.History.Frames ?? session.History?.Frames;
            long? number = pinned;
            if (held != null && frozen && Result != null && phase == review.Phase &&
                exclusive == review.Exclusive && Result.Frame == number && Result.Lane == Lane) return;
            var source = session.RankingEvidence;
            if (source == null || frames == null || SingleFrame && !number.HasValue)
            {
                Result = null;
                Page();
                return;
            }
            phase = review.Phase;
            exclusive = review.Exclusive;
            frozen = held != null;
            Result = new ModRanking(source, frames, review.RankingSlices(), Lane, number);
            Reductions++;
            Page();
        }

        /// <summary>Changes only navigation state between shared paints. Never map a stale click by position.</summary>
        internal void Choose(ViewCommand command, string? target, CaptureSession session, PhaseReview review)
        {
            if (command == ViewCommand.RankFrame && (SingleFrame || review.SelectedFrame.HasValue))
            {
                SingleFrame = !SingleFrame;
                pinned = SingleFrame ? review.SelectedFrame : null;
                Result = null;
            }
            else if (command == ViewCommand.RankLane && Result != null)
            {
                Lane = Result.Workers.Keys.Where(slot => slot > Lane).DefaultIfEmpty(-1).First();
                Result = null;
            }
            else if (command == ViewCommand.RankSort)
            {
                Sort = (RankOrder)(((int)Sort + 1) % 3);
                Offset = 0;
            }
            else if (command == ViewCommand.RankNext && Offset + PageSize < Count) Offset += PageSize;
            else if (command == ViewCommand.RankPrevious && Offset > 0) Offset -= PageSize;
            else if (command == ViewCommand.RankBack)
            {
                selection = null;
                Offset = previous;
            }
            else if (command == ViewCommand.RankProfile && Selected != null && CanProfile)
                session.ProfileNext(session.NextMod == Selected.Group ? null : Selected.Group);
            else if (command >= ViewCommand.Rank1 && command <= ViewCommand.Rank4 && Selected == null &&
                Rows.Any(row => row.Id == target))
            {
                selection = target;
                previous = Offset;
                Offset = 0;
            }
            Page();
        }

        internal bool CanProfile => Selected != null && Selected.Eligible > 0 &&
            FocusedSelection.ValidMod(Selected.Group);

        /// <summary>Retains a stable owner across live reordering and formats only a page at a time.</summary>
        private void Page()
        {
            Selected = selection == null ? null : Result?.Mods.FirstOrDefault(r => r.Id == selection);
            var all = Selected?.Methods ?? Result?.Mods;
            Count = all?.Count ?? 0;
            Offset = Math.Min(Offset, Math.Max(0, (Count - 1) / PageSize * PageSize));
            Rows = all == null ? Array.Empty<RankRow>() :
                ModRanking.Sort(all, Sort).Skip(Offset).Take(PageSize).ToArray();
        }

        /// <summary>Uses the same units and explicit coverage distinctions in the panel and offline review.</summary>
        internal static string Metrics(RankRow row, long frequency)
        {
            double ms = 1000.0 / frequency;
            string coverage = $"{(row.Revision.Limited ? "≥" : "")}{row.Eligible} eligible · {row.Instrumented} instrumented · " +
                $"{(row.Gap ? "?" : row.Observed.ToString())} observed";
            if (row.Failed > 0) coverage += $" · {row.Failed} failed";
            int skipped = row.Eligible - row.Instrumented - row.Failed;
            if (skipped > 0) coverage += $" · {skipped} unselected";
            string cost = row.PerFrame is double mean ?
                $"{mean * ms:0.####} ms/frame · {row.Entries} {(row.Entries == 1 ? "call" : "calls")} " +
                $"({(double)row.Entries / row.Frames:0.####}/frame) · worst {row.Worst * ms:0.####} ms" +
                (row.WorstFrame.HasValue ? $" (#{row.WorstFrame})" : "") +
                (row.Clipped > 0 ? $" · {row.Clipped} clipped" : "") :
                row.Method?.Failure ?? (row.Instrumented == 0 ? "No installed probes" :
                    row.Gap ? "Unavailable · incomplete trace" : "No covered frames");
            return cost + "\n" + coverage;
        }
    }
}
