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
        internal HitchExplanation? Explanation { get; private set; }
        internal string? FrameStatus { get; private set; }
        internal RankRow? Lead => !View.HasValue && Selected != null ? Explanation?.Lead(Selected) : null;
        internal string? ContributorTarget => Lead is RankRow lead ?
            $"{Result!.Capture:N}/{Result.Generation}/{Lane}/{phase}/{exclusive}/{pinned}/{lead.Id}" : null;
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
        internal int Visible => !View.HasValue || View == CallView.Method ? Rows.Length : Browsing ? Shown : Paths.Length;
        internal bool Browsing => View == CallView.HotPath || View == CallView.Invocations ||
            View == CallView.Invocation || View == CallView.Method;
        internal InvocationHistory? History { get; private set; }
        internal int[] Entries { get; } = new int[PageSize];
        internal int Shown { get; private set; }
        internal int Current { get; private set; } = -1;
        internal InvocationSelection? Bookmark => View == CallView.Invocation && Current >= 0 ? entry : null;
        // Keep numeric history separate from the measured pool and reuse the same bounded pages.
        private readonly List<RetainedCall[]> blocks = new List<RetainedCall[]>();
        private readonly List<int> matches = new List<int>();
        private (InvocationHistory? Source, int Parent, RankRow? Method) filter;
        private InvocationSelection? entry;
        private readonly List<(CallView? View, ProbeMethod? Method, CallNode? Path, int Offset,
            InvocationSelection? Entry, long? Frame, string? Owner)> trail =
            new List<(CallView?, ProbeMethod?, CallNode?, int, InvocationSelection?, long?, string?)>();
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
            Explanation = null;
            FrameStatus = null;
            ClearCalls();
            blocks.Clear();
            filter = default;
            matches.Clear();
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
                if (CallStatus == null || View == CallView.Method && Rows.Any(row => row.Timing == null))
                {
                    if (Browsing) Page();
                    Inspect(Result, review.Frequency, true);
                }
                return;
            }
            var source = session.RankingEvidence;
            if (phase != review.Phase || exclusive != review.Exclusive) ClearCalls();
            phase = review.Phase;
            exclusive = review.Exclusive;
            frozen = held != null;
            var scope = review.RankingSlices();
            Result = source != null && frames != null && (!SingleFrame || number.HasValue) ?
                HitchExplanation.Rank(source, frames, scope, Lane, number) : null;
            Explanation = frames != null && number.HasValue && FrameLookup.Find(frames, number.Value) is FrameRecord frame ?
                new HitchExplanation(frame, scope, Result) : null;
            FrameStatus = !number.HasValue ? null : Explanation == null ? $"Frame {number} expired. Use All frames." :
                (phase == 0 ? "Whole capture" : $"P{phase:D4} · {(exclusive ? "Exclusive" : "Inclusive")}") +
                " · " + Explanation.Describe(review.Frequency);
            if (Result == null) { Page(); return; }
            Reductions++;
            filter = default;
            Page();
            Inspect(Result, review.Frequency, true);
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
            else if (Result != null && command == ViewCommand.HotPath)
                Navigate(CallView.HotPath, null, null);
            else if (Result != null && command == ViewCommand.ContributorPath && Lead is RankRow winner && ContributorTarget == target)
                Navigate(CallView.HotPath, winner.Method, null);
            else if (Result != null && command == ViewCommand.Invocations)
            {
                var method = View == CallView.Invocations ? null : Method ?? Focus?.Row;
                Navigate(CallView.Invocations, method?.Method, null);
                if (method != null) selection = method.Mod!.Id;
            }
            else if (History != null && Current >= 0 && command >= ViewCommand.InvocationParent &&
                command <= ViewCommand.InvocationFrame && History.Target(Current) == target)
            {
                var current = History[Current];
                if (command == ViewCommand.InvocationParent && current.ParentIndex >= 0)
                    Navigate(CallView.Invocation, null, null, History.Select(current.ParentIndex, phase, exclusive));
                else if (command == ViewCommand.InvocationMethod)
                {
                    Navigate(CallView.Method, null, null, entry);
                    selection = current.Row.Mod!.Id;
                }
                else if (command == ViewCommand.InvocationFrame && History.Range(Current).First is long number)
                {
                    Navigate(CallView.HotPath, null, null);
                    pinned = number;
                    SingleFrame = true;
                    Result = null;
                }
            }
            else if (Result != null && command == ViewCommand.CallTree)
                Navigate(CallView.Tree, null, View == CallView.Tree ? null : Focus);
            else if (Result != null && (command == ViewCommand.Callers || command == ViewCommand.Callees) &&
                (Focus != null || Method != null))
            {
                Navigate(command == ViewCommand.Callers ? CallView.Callers : CallView.Callees, Method?.Method, Focus);
                if (Method != null) selection = Method.Mod!.Id;
            }
            else if (command == ViewCommand.RankSort && !View.HasValue)
            {
                Sort = (RankOrder)(((int)Sort + 1) % 3);
                Offset = 0;
            }
            else if (command == ViewCommand.RankNext && Offset + PageSize < Count) Offset += PageSize;
            else if (command == ViewCommand.RankPrevious && Offset > 0) Offset -= PageSize;
            else if (command == ViewCommand.RankBack && trail.Count != 0)
            {
                (View, definition, path, Offset, entry, pinned, selection) = trail[trail.Count - 1];
                SingleFrame = pinned.HasValue;
                if (Result?.Frame != pinned) Result = null;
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
                if (Browsing && View != CallView.Method && History != null)
                {
                    for (int i = 0; i < Shown; i++)
                        if (History.Target(Entries[i]) == target)
                        {
                            Navigate(CallView.Invocation, null, null, History.Select(Entries[i], phase, exclusive));
                            break;
                        }
                }
                else if (View.HasValue && View != CallView.Method)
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
            if (Result == null) { Explanation = null; FrameStatus = null; }
            Page();
            if (Result != null) Inspect(Result, review.Frequency, false);
        }

        /// <summary>Saves bounded drill-down history. The initial Back target is the original ranking page.</summary>
        private void Navigate(CallView view, ProbeMethod? method, CallNode? node, InvocationSelection? selected = null)
        {
            if (View == view && definition == method && path == node && entry?.Id == selected?.Id) return;
            if (trail.Count == 128) trail.RemoveAt(1);
            trail.Add((View, definition, path, Offset, entry, pinned, selection));
            entry = selected;
            View = view;
            definition = method;
            path = node;
            Offset = 0;
        }

        /// <summary>Invalidates a path when another scope, capture, or thread replaces its evidence.</summary>
        private void ClearCalls()
        {
            if (trail.Count != 0)
            {
                Offset = trail[0].Offset;
                selection = trail[0].Owner;
            }
            entry = null;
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
            History = null;
            Shown = 0;
            Current = -1;
            Focus = null;
            Method = null;
            CallStatus = null;
        }

        /// <summary>Refreshes a visible page only at the shared content tick. Clicks can reuse an existing index.</summary>
        private void Inspect(ModRanking result, long frequency, bool refresh)
        {
            if (Browsing)
            {
                if (refresh || result.HasInvocations) InvocationPage(result, frequency, refresh);
            }
            else if (View.HasValue)
            {
                if (refresh || result.HasCallTree) CallPage(result.Calls(), frequency);
            }
            else if (refresh && Selected != null && Rows.Any(row => row.Timing == null)) result.Measure(Rows, frequency);
        }

        /// <summary>Shows one connected chain, a method's entries, or one retained call and its measured children.</summary>
        private void InvocationPage(ModRanking result, long frequency, bool refresh)
        {
            var history = History = result.Invocations(blocks);
            string scope = phase == 0 ? "Whole capture" : $"P{phase:D4} · {(exclusive ? "Exclusive" : "Inclusive")}";
            CallStatus = scope + (pinned.HasValue ? $" · frame {pinned}" : "") +
                (Lane < 0 ? " · Main · " : $" · Worker {Lane} · ") + history.Status(frequency, result.Loss, result.Floor);
            if (!history.Stable) return;
            if (pinned.HasValue && !result.Retains(pinned.Value))
            {
                CallStatus += $"\nFrame {pinned} expired. Use Back or All frames.";
                return;
            }
            if (entry.HasValue)
            {
                Current = history.Find(entry.Value);
                if (Current < 0)
                {
                    CallStatus += $"\nInvocation #{entry.Value.Id.Sequence} expired or overwritten. Use Back.";
                    return;
                }
                var call = history[Current];
                Method = call.Row;
                CallStatus += $"\n{call.Title}\n{history.Describe(Current, frequency)}";
                if (View == CallView.Method)
                {
                    Rows = new[] { Method };
                    if (refresh) result.Measure(Rows, frequency);
                    Count = 1;
                    return;
                }
            }
            if (definition != null)
            {
                Method = Selected?.Methods.FirstOrDefault(r => r.Method == definition);
                if (Method == null) { CallStatus += "\nMethod no longer retained."; return; }
                CallStatus += "\n" + CallNode.Endpoint(definition, Method.Revision.Coverage);
            }
            if (View == CallView.HotPath)
            {
                IReadOnlyList<int> chain = history.Hot;
                if (Method != null)
                {
                    if (!refresh && !history.HasPath(Method)) { CallStatus = null; return; }
                    if (Selected == null || Explanation?.Lead(Selected) != Method)
                    {
                        CallStatus += "\nContributor unavailable. Use Back.";
                        return;
                    }
                    var branch = history.Through(Method);
                    chain = branch.Path;
                    CallStatus += chain.Count == 0 ? "\nContributor path unavailable." :
                        $"\nContributor path · {branch.Score * (1000.0 / frequency):G7} ms self" +
                        (branch.Ties > 1 ? $" · {branch.Ties} tied paths" : "");
                }
                Count = chain.Count;
                ClampPage();
                for (int i = Offset; i < Count && Shown < PageSize; i++) Entries[Shown++] = chain[i];
                return;
            }
            // Paging never scans the ring. Defer large filter changes to a shared refresh too.
            if (filter != (history, Current, Method))
            {
                if (!refresh && history.Count > 256) { CallStatus = null; return; }
                matches.Clear();
                for (int i = 0; i < history.Count; i++)
                    if (Current >= 0 ? history[i].ParentIndex == Current :
                        history[i].Visible && (Method == null || history[i].Row == Method)) matches.Add(i);
                filter = (history, Current, Method);
            }
            Count = matches.Count;
            ClampPage();
            for (int i = Offset; i < Count && Shown < PageSize; i++) Entries[Shown++] = matches[i];
            CallStatus += Current >= 0 ? $"\n{Count} retained measured children" :
                Count == 0 ? "\nNo retained calls in this selection." : "";
        }

        /// <summary>Keeps the last page in range when a live selection shrinks.</summary>
        private void ClampPage() => Offset = Math.Min(Offset, Math.Max(0, (Count - 1) / PageSize * PageSize));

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
            ClampPage();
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
            ClampPage();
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
