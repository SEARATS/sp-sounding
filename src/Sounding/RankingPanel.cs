// Sounding · Mods tab and method drill-down
//
// Purpose
//   Keep inspection state outside a native presenter, including transfers and hidden periods.
// Responsibilities
//   Pin clicks to the painted owner and revision, reuse sealed results, and page visible rows.

using System;
using System.Collections.Generic;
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
        internal CallView? View { get; private set; }
        internal CallNode[] Paths { get; private set; } = Array.Empty<CallNode>();
        internal CallNode? Focus { get; private set; }
        internal RankRow? Method { get; private set; }
        internal string? CallStatus { get; private set; }
        internal int Visible => View.HasValue ? Paths.Length : Rows.Length;
        private readonly List<(CallView? View, ProbeMethod? Method, CallNode? Path, int Offset)> trail =
            new List<(CallView?, ProbeMethod?, CallNode?, int)>();
        private CallNode? path;
        private ProbeMethod? definition;
        private string? selection;
        private int previous, phase;
        private bool exclusive, frozen;
        private long? pinned;

        /// <summary>Releases the previous capture's selection and trace before another capture binds.</summary>
        internal void Reset()
        {
            Result = null;
            ClearCalls();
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
                exclusive == review.Exclusive && Result.Frame == number && Result.Lane == Lane)
            {
                if (View.HasValue && CallStatus == null) CallPage(Result.Calls(), review.Frequency);
                else if (Selected != null && Rows.Any(row => row.Timing == null)) Result.Measure(Rows, review.Frequency);
                return;
            }
            var source = session.RankingEvidence;
            if (source == null || frames == null || SingleFrame && !number.HasValue)
            {
                Result = null;
                Page();
                return;
            }
            if (phase != review.Phase || exclusive != review.Exclusive) ClearCalls();
            phase = review.Phase;
            exclusive = review.Exclusive;
            frozen = held != null;
            Result = new ModRanking(source, frames, review.RankingSlices(), Lane, number);
            Reductions++;
            Page();
            if (View.HasValue) CallPage(Result.Calls(), review.Frequency);
            else if (Selected != null) Result.Measure(Rows, review.Frequency);
        }

        /// <summary>Changes only navigation state between shared paints. Never map a stale click by position.</summary>
        internal void Choose(ViewCommand command, string? target, CaptureSession session, PhaseReview review)
        {
            if (command == ViewCommand.RankFrame && (SingleFrame || review.SelectedFrame.HasValue))
            {
                ClearCalls();
                SingleFrame = !SingleFrame;
                pinned = SingleFrame ? review.SelectedFrame : null;
                Result = null;
            }
            else if (command == ViewCommand.RankLane && Result != null)
            {
                ClearCalls();
                Lane = Result.Workers.Keys.Where(slot => slot > Lane).DefaultIfEmpty(-1).First();
                Result = null;
            }
            else if (Result != null && command == ViewCommand.CallTree)
                Navigate(CallView.Tree, null, View == CallView.Tree ? null : Focus);
            else if (Result != null && (command == ViewCommand.Callers || command == ViewCommand.Callees) &&
                (Focus != null || Method != null))
                Navigate(command == ViewCommand.Callers ? CallView.Callers : CallView.Callees, Method?.Method, Focus);
            else if (command == ViewCommand.RankSort && !View.HasValue)
            {
                Sort = (RankOrder)(((int)Sort + 1) % 3);
                Offset = 0;
            }
            else if (command == ViewCommand.RankNext && Offset + PageSize < Count) Offset += PageSize;
            else if (command == ViewCommand.RankPrevious && Offset > 0) Offset -= PageSize;
            else if (command == ViewCommand.RankBack && trail.Count != 0)
            {
                (View, definition, path, Offset) = trail[trail.Count - 1];
                trail.RemoveAt(trail.Count - 1);
            }
            else if (command == ViewCommand.RankBack)
            {
                selection = null;
                Offset = previous;
            }
            else if (command == ViewCommand.RankProfile && Selected != null && CanProfile)
                session.ProfileNext(session.NextMod == Selected.Group ? null : Selected.Group);
            else if (command >= ViewCommand.Rank1 && command <= ViewCommand.Rank4 && Result != null)
            {
                if (View.HasValue)
                {
                    var node = Paths.FirstOrDefault(n => n.Identity == target);
                    if (node != null)
                        Navigate(CallView.Tree, null, View == CallView.Callers ? node.Parent ?? node : node);
                }
                else if (Rows.FirstOrDefault(row => row.Id == target) is RankRow clicked)
                {
                    if (clicked.Method != null) Navigate(CallView.Callers, clicked.Method, null);
                    else
                    {
                        selection = target;
                        previous = Offset;
                        Offset = 0;
                    }
                }
            }
            Page();
            if (View.HasValue && Result?.HasCallTree == true) CallPage(Result.Calls(), review.Frequency);
        }

        /// <summary>Saves bounded drill-down history. The initial Back target is the original ranking page.</summary>
        private void Navigate(CallView view, ProbeMethod? method, CallNode? node)
        {
            if (View == view && definition == method && path == node) return;
            if (trail.Count == 128) trail.RemoveAt(1);
            trail.Add((View, definition, path, Offset));
            View = view;
            definition = method;
            path = node;
            Offset = 0;
        }

        /// <summary>Invalidates a path when another scope, capture, or thread replaces its evidence.</summary>
        private void ClearCalls()
        {
            if (trail.Count != 0) Offset = trail[0].Offset;
            trail.Clear();
            View = null;
            path = null;
            definition = null;
            ClearPage();
        }

        /// <summary>Prevents a queued row action from using a path from the previous paint.</summary>
        private void ClearPage()
        {
            Paths = Array.Empty<CallNode>();
            Focus = null;
            Method = null;
            CallStatus = null;
        }

        /// <summary>Rebinds the exact selected path and exposes only a page of direct children or directed edges.</summary>
        private void CallPage(CallTree tree, long frequency)
        {
            if (!tree.Stable) return;
            string scope = phase == 0 ? "Whole capture" : $"P{phase:D4} · {(exclusive ? "Exclusive" : "Inclusive")}";
            string lane = Lane < 0 ? "Main" : $"Worker {Lane}";
            CallStatus = scope + (pinned.HasValue ? $" · frame {pinned}" : "") + $" · {lane} · " + tree.Status;
            if (path != null) Focus = tree.Resolve(path);
            if (definition != null) Method = Selected?.Methods.FirstOrDefault(r => r.Method == definition);
            if (path != null && Focus == null || definition != null && Method == null)
            {
                CallStatus += "\nSelection no longer retained. Use Back.";
                return;
            }
            if (Focus != null)
                CallStatus += $"\n{Focus.Title}\n{Focus.Describe(frequency)}";
            else if (Method != null)
                CallStatus += "\n" + CallNode.Endpoint(Method.Method!, Method.Revision.Coverage);
            var rows = tree.Rows(View!.Value, Method, Focus);
            Count = rows.Count();
            Offset = Math.Min(Offset, Math.Max(0, (Count - 1) / PageSize * PageSize));
            Paths = rows.Skip(Offset).Take(PageSize).ToArray();
            if (Count == 0) CallStatus += "\n" + (Method?.Method?.Failure ??
                (View == CallView.Callers ? "No retained measured callers." :
                View == CallView.Callees || Focus != null ? "No retained measured children." : "No retained paths."));
        }

        internal bool CanProfile => !View.HasValue && Selected != null && Selected.Eligible > 0 &&
            FocusedSelection.ValidMod(Selected.Group);

        /// <summary>Retains a stable owner across live reordering and formats only a page at a time.</summary>
        private void Page()
        {
            Selected = selection == null ? null : Result?.Mods.FirstOrDefault(r => r.Id == selection);
            ClearPage();
            if (View.HasValue)
            {
                Rows = Array.Empty<RankRow>();
                Count = 0;
                return;
            }
            var all = Selected?.Methods ?? Result?.Mods;
            Count = all?.Count ?? 0;
            Offset = Math.Min(Offset, Math.Max(0, (Count - 1) / PageSize * PageSize));
            Rows = all == null ? Array.Empty<RankRow>() :
                ModRanking.Sort(all, Sort).Skip(Offset).Take(PageSize).ToArray();
        }

        /// <summary>Separates interval work from complete-call distributions and their independent sample counts.</summary>
        private static string Distribution(RankRow row, long frequency)
        {
            var data = row.Timing;
            if (row.Method!.Failure != null) return "Probe failed · " + row.Method.Failure;
            if (data == null) return "Waiting for a stable method sample.";
            if (data.Thread == 0) return "Worker lane unavailable in retained history.";
            double ms = 1000.0 / frequency;
            string lane = data.Lane < 0 ? $"Main thread {data.Thread}" : $"Worker {data.Lane} · thread {data.Thread}";
            string floor = data.FloorMilliseconds is double threshold ?
                $"floor {threshold:G5} ms" : "floor unavailable · earlier recording";
            string range = data.Slices == 0 ? "No retained binding coverage" :
                $"{data.Slices} covered {(data.Slices == 1 ? "slice" : "slices")} · [{data.From}, {data.Through}) ticks";
            string scope = $"{lane} · {floor}\n{range}";
            bool subset = data.Partial || data.Pending + data.Truncated + data.MissingParents + data.Self.Missing > 0;
            string calls = $"{data.Entries} {(data.Entries == 1 ? "entry" : "entries")} · {data.Clipped} clipped";
            if (data.Loss != DetailLoss.None) calls += $" · {data.Loss}";
            if (data.Pending > 0) calls += $" · {data.Pending} open";
            if (data.Truncated > 0) calls += $" · {data.Truncated} truncated";
            if (data.MissingParents > 0) calls += $" · {data.MissingParents} missing parents";
            if (data.Self.Missing > data.Inclusive.Missing) calls += " · missing child evidence";
            string Describe(string title, MethodStatistics.Duration metric)
            {
                string amount = metric.Missing > 0 || data.Slices == 0 && metric.Overlap == 0 ||
                    subset && metric.Valid == 0 && data.Clipped == 0 ? "overlap unavailable" :
                    $"overlap {metric.Overlap * ms:G7} ms";
                string label = $"{title} · {amount} · {metric.Valid} valid";
                if (metric.Valid == 0)
                    return label + (metric.Missing > 0 ? " · missing detail" :
                        data.Clipped > 0 ? " · clipped only" : subset || data.Slices == 0 ?
                            " · no retained calls" : " · no calls");
                if (metric.NearFloor > 0) label += $" · {metric.NearFloor} at or below floor";
                return label + $"\nTotal {metric.Total * ms:G7} · mean {metric.Mean * ms:G7} · " +
                    $"min {metric.Minimum * ms:G7} · max {metric.Maximum * ms:G7} ms" +
                    $"\np50 {metric.Median * ms:G7} · p95 {metric.P95 * ms:G7} · p99 {metric.P99 * ms:G7} ms";
            }
            return scope + "\n" + (subset ? "Retained subset · " : "") + calls +
                "\nComplete calls only for distributions" +
                "\n" + Describe("Inclusive", data.Inclusive) + "\n" + Describe("Observed self", data.Self);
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
            return cost + "\n" + coverage + (row.Method == null ? "" : "\n" + Distribution(row, frequency));
        }
    }
}
