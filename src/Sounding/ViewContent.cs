// Sounding · Window content
//
// Purpose
//   Render recorder state, review selections, and measurement availability in Noesis controls.
// Responsibilities
//   Populate the panel tabs, explain disabled actions, and draw independent timing lanes.

using System;
using Noesis;
using Path = Noesis.Path;

namespace Sounding
{
    // Paint value snapshots. Neither the windows nor their event handlers need a ring or a lease.
    internal static class ViewContent
    {
        /// <summary>Formats an optional quantity to one decimal place with a dash for absence.</summary>
        private static string Number(double? value, string unit = "") =>
            value.HasValue ? value.Value.ToString("0.0") + unit : "—";

        /// <summary>Shows a count, scaled reading, or provider-specific reason for missing data.</summary>
        private static string Counter(CounterValue value, double divisor = 1, string unit = "") =>
            value.Value is long n ? (divisor == 1 ? n.ToString("N0") : Number(n / divisor, unit)) : value.Reason.ToString();

        /// <summary>Explains the current ownership or recorder state restriction.</summary>
        private static string Blocked(bool manual) =>
            manual ? "Unavailable in this recorder state." : "Take Manual Control to interrupt automation.";

        /// <summary>Shows export acceptance or the settled result without rebuilding the review or reading history.</summary>
        internal static void Publication(Surface s, CapturePanel model, CaptureSession session)
        {
            var state = model.DisplayState(session);
            bool review = state == CaptureState.Frozen;
            bool manual = !session.External;
            bool saved = review && session.Frozen?.PublishedPath != null;
            string blocked = Blocked(manual);
            s.Label("Status", state + (session.CaptureId == null ? "" : manual ? " · Manual" : " · External" +
                (session.ControllerName == null ? "" : " · " + session.ControllerName)));
            s.Enable(ViewCommand.Export, manual && review && model.ReviewBound(session) && !saved && session.DescriptionError == null,
                session.DescriptionError ?? (saved ? "Already saved." : blocked));
            s.Enable(ViewCommand.Finish, manual && review && saved, manual && review ? "Export before finishing." : blocked);
            s.Enable(ViewCommand.Discard, manual && review, blocked);
            s.Label("Message", session.ProbeProgress is string progress ? progress :
                state == CaptureState.Closing ? "Cleanup is incomplete. Select Retry to finish releasing resources." :
                !manual ? "External Control owns this capture. Inspection remains available." :
                !model.ReviewBound(session) ? "Preparing frozen review…" :
                session.DescriptionError != null ? session.DescriptionError :
                model.Message.Length > 0 ? model.Message :
                review ? saved ? "Saved. Finish releases this capture." : "Export before Finish, or discard the unsaved capture." :
                "Freeze records a tail. Stop now opens review immediately.");
        }

        /// <summary>Refreshes measurements once and fills every visible control from this same update.</summary>
        internal static void Panel(Surface s, CapturePanel model, CaptureSession session)
        {
            Summary(s, model, session);
            Update(s, model, session, true);
        }

        /// <summary>Dispatches coalesced changes to the same control renderers used by the shared paint.</summary>
        internal static void Update(Surface s, CapturePanel model, CaptureSession session, bool full = false)
        {
            bool Needs(PanelFeedback group) => full || (model.Feedback & group) != 0;
            bool page = Needs(PanelFeedback.Page);
            bool state = Needs(PanelFeedback.Lifecycle | PanelFeedback.Export);
            bool notes = model.NotesTab && session.Frozen != null;
            bool capture = !notes && !model.PhasesTab && !model.ModsTab;
            if (model.ModsTab && (page || state || Needs(PanelFeedback.Review | PanelFeedback.Frame)))
                Ranking(s, model, session);
            bool manual = !session.External;
            string blocked = Blocked(manual);
            if (state || Needs(PanelFeedback.Description)) Descriptions(s, model, session, blocked);
            if (state || Needs(PanelFeedback.Description | PanelFeedback.Phase | PanelFeedback.Notes))
                Publication(s, model, session);
            if (Needs(PanelFeedback.Prompt)) Prompt(s, model, session);
            if (Needs(PanelFeedback.Placement))
                s.Caption(ViewCommand.Place, model.Placing ? "Lock displays" : "Move displays");
            if (Needs(PanelFeedback.Budget))
            {
                s.Caption(ViewCommand.Budget, $"Budget {model.Budget} FPS");
                s.Label("FrameBudget", Number(1000.0 / model.Budget, " ms"));
            }
            if (page || Needs(PanelFeedback.Review | PanelFeedback.Notes)) Scope(s, model.Review);
            if (notes && (state || page || Needs(PanelFeedback.Notes | PanelFeedback.Review | PanelFeedback.Frame | PanelFeedback.Bookmark)))
                Notes(s, model, session, manual && model.DisplayState(session) == CaptureState.Frozen, blocked);
            if (model.PhasesTab)
            {
                if (page || state || Needs(PanelFeedback.Phase | PanelFeedback.Active))
                    Phases(s, model, session, blocked);
                if (model.Reviewing)
                {
                    if (page || Needs(PanelFeedback.Review)) Review(s, model);
                    else
                    {
                        if (Needs(PanelFeedback.Bookmark)) Bookmark(s, model.Review);
                        if (Needs(PanelFeedback.Budget)) Measurements(s, model);
                    }
                }
            }
            if (capture && (page || Needs(PanelFeedback.Frame) || state && !model.ReviewBound(session)))
                Frame(s, model, session);
            // Populate a hidden destination before making it interactive.
            if (page || state) Tabs(s, model, session);
        }

        /// <summary>Reconciles tab styling and available pages with the recorder's current binding.</summary>
        private static void Tabs(Surface s, CapturePanel model, CaptureSession session)
        {
            var frozen = model.ReviewBound(session) ? session.Frozen : null;
            var scope = model.Review;
            bool notes = model.NotesTab && frozen != null;
            s.Element<StackPanel>("CapturePage").Visibility = model.PhasesTab || notes || model.ModsTab ? Visibility.Collapsed : Visibility.Visible;
            s.Element<StackPanel>("ModsPage").Visibility = model.ModsTab ? Visibility.Visible : Visibility.Collapsed;
            s.Element<Button>("ModsTab").Background = s.Element<Button>(model.ModsTab ? "Arm" : "Overlay").Background;
            s.Element<StackPanel>("NotesPage").Visibility = notes ? Visibility.Visible : Visibility.Collapsed;
            s.Element<Button>("NotesTab").Visibility = s.Element<Button>("AnnotationView").Visibility =
                frozen != null ? Visibility.Visible : Visibility.Collapsed;
            s.Element<Button>("Mode").Visibility = s.Element<Button>("Detection").Visibility =
                frozen == null ? Visibility.Visible : Visibility.Collapsed;
            s.Element<Button>("NotesTab").Background = s.Element<Button>(notes ? "Arm" : "Overlay").Background;
            s.Caption(ViewCommand.AnnotationView, scope.Annotated ? "Show Original" : "Show Annotated");
            s.Element<StackPanel>("PhasesPage").Visibility = model.PhasesTab ? Visibility.Visible : Visibility.Collapsed;
            s.Element<Button>("CaptureTab").Background = s.Element<Button>(model.PhasesTab || notes || model.ModsTab ? "Overlay" : "Arm").Background;
            s.Element<Button>("PhasesTab").Background = s.Element<Button>(model.PhasesTab ? "Arm" : "Overlay").Background;
        }

        /// <summary>Paints a bounded page and pins each drill-down action to the owner shown.</summary>
        private static void Ranking(Surface s, CapturePanel model, CaptureSession session)
        {
            var tab = model.Ranking;
            var data = tab.Result;
            var owner = tab.Selected;
            s.Caption(ViewCommand.RankLane, tab.Lane < 0 ? "Main thread" : $"Worker lane {tab.Lane}");
            s.Enable(ViewCommand.RankLane, data?.Workers.Count > 0, "No measured worker lanes.");
            s.Caption(ViewCommand.RankFrame, tab.SingleFrame ? "All frames" : "Selected frame");
            s.Enable(ViewCommand.RankFrame, tab.SingleFrame || model.Review.SelectedFrame.HasValue, "Select a retained frame.");
            s.Caption(ViewCommand.RankSort, "Sort by " + tab.Sort);
            bool calls = tab.View.HasValue;
            s.Enable(ViewCommand.RankSort, !calls, "Measured paths follow entry order.");
            s.Caption(ViewCommand.RankBack, calls ? "Back" : "All mods");
            s.Enable(ViewCommand.RankBack, owner != null || calls);
            s.Caption(ViewCommand.CallTree, tab.View == CallView.Tree && tab.Focus != null ? "Tree roots" : "Call tree");
            s.Enable(ViewCommand.CallTree, data != null);
            s.Enable(ViewCommand.HotPath, data != null);
            var contributor = tab.ContributorTarget;
            s.ReviewTargets[(int)ViewCommand.ContributorPath] = contributor;
            s.Enable(ViewCommand.ContributorPath, contributor != null, "Open a measured contributor in Selected frame.");
            s.Enable(ViewCommand.Invocations, data != null);
            s.Caption(ViewCommand.Invocations, tab.View == CallView.Invocations && tab.Method != null ?
                "All invocations" : "Invocations");
            var history = tab.History;
            int current = tab.Current;
            bool detail = history != null && current >= 0 && tab.View == CallView.Invocation;
            s.Element<StackPanel>("InvocationActions").Visibility = detail ? Visibility.Visible : Visibility.Collapsed;
            string? target = detail ? history!.Target(current) : null;
            s.ReviewTargets[(int)ViewCommand.InvocationParent] = s.ReviewTargets[(int)ViewCommand.InvocationFrame] =
                s.ReviewTargets[(int)ViewCommand.InvocationMethod] = target;
            s.Enable(ViewCommand.InvocationParent, detail && history![current].ParentIndex >= 0, "No retained parent.");
            s.Enable(ViewCommand.InvocationFrame, detail && history!.Range(current).First.HasValue, "No retained frame.");
            s.Enable(ViewCommand.InvocationMethod, detail);
            bool inspect = tab.Focus != null || tab.Method != null;
            s.Enable(ViewCommand.Callers, inspect, "Select a method or measured path.");
            s.Enable(ViewCommand.Callees, inspect, "Select a method or measured path.");
            s.Label("RankHeading", calls ? tab.View == CallView.Tree ? "Call tree" :
                tab.View == CallView.HotPath && tab.Method != null ? "Contributor path" :
                tab.View == CallView.HotPath ? "Hot path" : tab.View.ToString()! :
                owner == null ? "Mods · Observed self time" : $"Methods · {owner.Label}");
            string status = data == null ? session.RankingEvidence == null ?
                "No method evidence. Enable BroadDiscovery or a focused preset before Arm." : "Updating selection…" :
                $"{data.Frames} retained {(data.Frames == 1 ? "frame" : "frames")} · {data.Excluded} excluded · zero-call frames count" +
                (data.Gap ? "\nIncomplete trace. Frame rankings unavailable. Inspect retained calls in Methods." : "") +
                (data.Partial ? "\nPartial window or coverage gap." : "") +
                "\nSelf includes unmeasured calls and waits. Worst is per frame.";
            if (calls) status = tab.CallStatus ?? "Updating measured paths…";
            else if (tab.FrameStatus != null) status = tab.FrameStatus + "\n" + status +
                (owner == null ? "" : tab.Explanation?.Contributor(owner, model.Review.Frequency));
            if (session.NextMod != null) status += $"\nNext manual Arm · {session.NextMod}, batch 1";
            s.Label("RankStatus", status);
            s.Element<Button>("RankProfile").Visibility = tab.CanProfile ? Visibility.Visible : Visibility.Collapsed;
            s.Caption(ViewCommand.RankProfile, owner != null && session.NextMod == owner.Group ?
                "Clear next run" : "Profile this mod next run");
            s.Enable(ViewCommand.RankProfile, tab.CanProfile && !session.External, "Requires a single owner and manual control.");
            for (int i = 0; i < RankingPanel.PageSize; i++)
            {
                var action = ViewCommand.Rank1 + i;
                bool show = i < tab.Visible;
                s.Element<StackPanel>($"RankBlock{i + 1}").Visibility = show ? Visibility.Visible : Visibility.Collapsed;
                s.ReviewTargets[(int)action] = null;
                if (!show) continue;
                if (tab.Browsing && tab.View != CallView.Method)
                {
                    int index = tab.Entries[i];
                    s.ReviewTargets[(int)action] = history!.Target(index);
                    s.Caption(action, "Inspect");
                    s.Label($"RankName{i + 1}", (history.Hot.Contains(index) ? "Hot · " : "") + history[index].Title);
                    s.Label($"RankValue{i + 1}", history.Describe(index, model.Review.Frequency));
                    continue;
                }
                if (calls && tab.View != CallView.Method)
                {
                    var node = tab.Paths[i];
                    s.ReviewTargets[(int)action] = node.Identity;
                    s.Caption(action, tab.View == CallView.Callers && node.Parent != null ? "Caller" : "Expand");
                    s.Label($"RankName{i + 1}", node.Title);
                    s.Label($"RankValue{i + 1}", node.Describe(model.Review.Frequency));
                    continue;
                }
                var row = tab.Rows[i];
                s.ReviewTargets[(int)action] = row.Id;
                s.Caption(action, owner == null ? "Methods" : "Calls");
                s.Label($"RankName{i + 1}", $"{row.Label} · {row.Publication} / C{row.Revision.Coverage} · " +
                    $"{row.Frames} {(row.Frames == 1 ? "frame" : "frames")}");
                string value = RankingPanel.Metrics(row, model.Review.Frequency);
                if (row.Method == null) value += tab.Explanation?.Contributor(row, model.Review.Frequency);
                if (row.Method is ProbeMethod m)
                {
                    value += $"\n{m.Basis ?? OwnershipBasis.Unknown} · {m.Key.Module:N}/{m.Key.Token:x8}";
                    if (m.Candidates.Count > 0) value += "\nCandidates · " + string.Join(", ", m.Candidates);
                    if (m.Targets.Count > 0) value += "\nPossible targets · " + string.Join("\n", m.Targets);
                }
                s.Label($"RankValue{i + 1}", value);
            }
            s.Label("RankRange", tab.Count == 0 ? "No rows" : $"{tab.Offset + 1}–{tab.Offset + tab.Visible} of {tab.Count}");
            s.Enable(ViewCommand.RankPrevious, tab.Offset > 0);
            s.Enable(ViewCommand.RankNext, tab.Offset + tab.Visible < tab.Count);
        }

        /// <summary>Updates settings, ownership, field locks, and validated previews without polling the game.</summary>
        private static void Descriptions(Surface s, CapturePanel model, CaptureSession session, string blocked)
        {
            var state = model.DisplayState(session);
            var frozen = session.Frozen;
            var history = session.IsSampling ? session.History : null;
            bool manual = !session.External;
            var mode = state == CaptureState.Idle ? session.ManualMode : session.Mode;
            s.Caption(ViewCommand.Mode, mode == RecordingMode.Continuous ? "Continuous" : "Freeze on hitch");
            s.Enable(ViewCommand.Mode, manual && state == CaptureState.Idle, "Choose the recording mode before arming.");
            var latest = frozen?.LatestContext ?? history?.LatestContext;
            string? scenario = session.Scenario ?? latest?.Display;
            bool describe = state != CaptureState.Writing && session.MayDescribe;
            bool naming = describe && !session.CaptureNameLocked;
            bool prepare = manual && (session.State == CaptureState.Idle || session.IsSampling);
            s.Caption(ViewCommand.Detection, session.DetectionEnabled ? "Auto scenario on" : "Auto scenario off");
            s.Enable(ViewCommand.Detection, manual && state == CaptureState.Idle,
                manual ? "Change scenario detection before arming." : blocked);
            const string locked = "The first checkpoint or export attempt fixed this name and destination.";
            Field("SessionName", naming && !session.NameLocked, "Optional. Up to 64 characters across this session.", session.NameLocked);
            Field("CaptureName", naming, "Optional. Up to 64 characters for this recording.", session.CaptureNameLocked);
            Field("Scenario", describe, "Optional. An override keeps the original detection and transitions.");
            Field("PhaseLabel", prepare, "Up to 96 characters. Begin from the keyboard to generate a label.");
            Field("PhaseCategory", prepare, "Use up to 32 characters, or leave blank for General.");
            Field("PhaseNote", prepare, "Up to 256 characters. Begin clears this note and the label.");
            Field("ClosingNote", prepare, "Up to 256 characters. Saved only with an explicit End.");
            void Field(string key, bool enabled, string hint, bool fixedName = false)
            {
                var box = s.Element<TextBox>(key);
                box.IsEnabled = enabled;
                ToolTipService.SetShowOnDisabled(box, true);
                ToolTipService.SetToolTip(box, enabled ? hint : !manual ? blocked : fixedName ? locked : blocked);
            }
            var initial = frozen?.InitialContext ?? history?.InitialContext;
            string context = latest.HasValue ? $"Start  {initial?.Display}    ·    Now  {latest.Value.Display}    ·    " +
                $"{frozen?.Transitions ?? history?.Transitions} changes" :
                session.DetectionEnabled ? "Automatic detection begins on Arm." : "Automatic detection is off.";
            Info("Detected", context, context);
            string? preview = session.PreviewPath;
            if (preview != null)
            {
                var path = System.IO.Path.GetFileName(System.IO.Path.GetDirectoryName(preview)) + "/" +
                    System.IO.Path.GetFileName(preview);
                string tip = preview + (session.PlannedCheckpoints is string folder ? "\nCheckpoints  " + folder : "") +
                    (session.Shortened ? "\nFolder names were shortened. The full descriptions stay in the recording." : "");
                Info("Destination", (session.CaptureNameLocked ? "Locked  " : "Preview  ") +
                    (session.Shortened ? "· Shortened · " : "") + path, tip);
            }
            else
            {
                string hint = session.DescriptionError ?? (session.CaptureId == null ?
                    "Arm to preview the destination with generated recording IDs." : new CheckpointPathException().Message);
                Info("Destination", hint, hint);
            }
            void Info(string key, string text, string hint)
            {
                s.Label(key, text);
                ToolTipService.SetToolTip(s.Element<TextBlock>(key), hint);
            }
            s.Element<FrameworkElement>("DestinationLock").Visibility = session.NameLocked || !manual
                ? Visibility.Visible : Visibility.Collapsed;
            ToolTipService.SetToolTip(s.Element<FrameworkElement>("DestinationLock"), !manual ? blocked : session.CaptureNameLocked
                ? "Session and capture names and destinations are locked by a publication attempt."
                : "The session name and folder are locked. A new capture has its own name.");
            s.Label("Identity", CapturePanel.IdentityLabel(session) + (scenario == null ? "" : " · " + scenario) +
                CapturePanel.CheckpointLabel(session) + (model.ControlNotice == null ? "" : "\n" + model.ControlNotice));
            s.Enable(ViewCommand.Indicator, session.IsSampling, "Start a recording to show the indicator.");
            bool closing = state == CaptureState.Closing;
            s.Element<Button>("Arm").Visibility = closing ? Visibility.Collapsed : Visibility.Visible;
            s.Element<Button>("Retry").Visibility = closing ? Visibility.Visible : Visibility.Collapsed;
            s.Enable(ViewCommand.Arm, manual && state == CaptureState.Idle && session.ManualError == null && session.DescriptionError == null, session.DescriptionError ?? session.ManualError ?? blocked);
            s.Enable(ViewCommand.Retry, closing && !session.ProbeWork, "No pending cleanup.");
            s.Enable(ViewCommand.Mark, manual && session.IsSampling, blocked);
            s.Enable(ViewCommand.Freeze, manual && state == CaptureState.Armed, blocked);
            s.Enable(ViewCommand.Stop, manual && session.IsSampling, blocked);
            s.Enable(ViewCommand.Cancel, manual && session.IsSampling, blocked);
            s.Enable(ViewCommand.Takeover, !manual, "No external owner.");
        }

        /// <summary>Shows the attached windows after host synchronization, including delayed transfers.</summary>
        internal static void Windows(Surface s, bool indicator, bool overlay)
        {
            s.Caption(ViewCommand.Indicator, indicator ? "Hide indicator" : "Show indicator");
            s.Caption(ViewCommand.Overlay, overlay ? "Hide overlay" : "Show overlay");
        }

        /// <summary>Changes dialog identity and underlying input ownership together.</summary>
        private static void Prompt(Surface s, CapturePanel model, CaptureSession session)
        {
            bool confirming = model.Confirmation != ViewCommand.None;
            s.ConfirmationId = model.ConfirmationId;
            s.Element<Grid>("Controls").IsEnabled = !confirming;
            s.Element<Border>("ConfirmationDialog").Visibility = confirming ? Visibility.Visible : Visibility.Collapsed;
            if (confirming)
            {
                bool cancel = model.Confirmation == ViewCommand.Cancel;
                bool discard = model.Confirmation == ViewCommand.Discard;
                bool finish = model.Confirmation == ViewCommand.Finish;
                s.Enable(ViewCommand.Confirm, !finish || session.Frozen?.Annotations.ValidDraft == true,
                    "Correct invalid annotations before saving.");
                s.Element<Button>("DropChanges").Visibility = finish ? Visibility.Visible : Visibility.Collapsed;
                s.Label("PromptTitle", cancel ? "Cancel recording?" : discard ? "Discard frozen capture?" : "Take manual control?");
                s.Label("PromptDetail", model.Warning(session));
                s.Caption(ViewCommand.Confirm, cancel ? "Yes, cancel recording" : discard ? "Yes, discard" : "Yes, take control");
                s.Caption(ViewCommand.Dismiss, cancel ? "No, keep recording" : discard ? "No, keep capture" : "No, keep automation");
                if (finish)
                {
                    s.Label("PromptTitle", "Finish with unsaved annotations?");
                    s.Caption(ViewCommand.Dismiss, "Cancel");
                    s.Caption(ViewCommand.Confirm, "Save and Finish");
                }
            }
        }

        /// <summary>Names the current scope without exposing measurements from another scope.</summary>
        private static void Scope(Surface s, PhaseReview scope)
        {
            s.Element<Grid>("ScopeBar").Visibility = scope.Phase == 0 ? Visibility.Collapsed : Visibility.Visible;
            s.Label("ReviewScope", ReviewText.Name(scope));
            s.Caption(ViewCommand.Scope, scope.Exclusive ? "Exclusive" : "Inclusive");
            Surface.Tooltip(s.Element<Button>("Scope"), scope.Exclusive ?
                "Select to include child phases." : "Select to exclude child phases.");
        }

        /// <summary>Populates the Capture summary on shared updates even while another tab is visible.</summary>
        private static void Summary(Surface s, CapturePanel model, CaptureSession session)
        {
            var views = model.Views;
            var frozen = session.Frozen;
            var history = session.IsSampling ? session.History : null;
            var frames = frozen?.Frames ?? history?.Frames;
            var segment = frozen?.LastSegment ?? session.CurrentSegment;
            var pace = views.LastSecond;
            long hz = session.Clock.Frequency;
            s.Label("Summary", Number(pace.Fps));
            s.Label("Peak", Number(pace.Maximum * 1000.0 / hz, " ms"));
            s.Label("FrameCount", pace.Count.ToString("N0"));
            s.Label("Segment", segment?.Number.ToString() ?? "—");
            s.Label("Boundary", segment?.Boundary.ToString() ?? "Waiting");
            s.Label("Alignment", segment == null ? "—" : "±1 frame");
            s.Label("Retained", (frames?.Count ?? 0).ToString("N0"));
            s.Label("Overwritten", (frames?.Overwritten ?? 0).ToString("N0"));
            s.Label("TailDrops", (frozen?.TailFrameDrops ?? history?.TailFrameDrops ?? 0).ToString("N0"));
        }

        /// <summary>Replaces all dependent fields and boundary reasons from one retained frame number.</summary>
        private static void Frame(Surface s, CapturePanel model, CaptureSession session)
        {
            var frozen = session.Frozen;
            var history = session.IsSampling ? session.History : null;
            var frames = frozen?.Frames ?? history?.Frames;
            var segment = frozen?.LastSegment ?? session.CurrentSegment;
            var scope = model.Review;
            var frame = model.ReviewBound(session) && frames != null && scope.SelectedFrame is long number
                ? CaptureViews.Find(frames, number) : (FrameRecord?)null;
            long hz = session.Clock.Frequency;
            string unavailable = !scope.ScopeReady || !model.ReviewBound(session) ? "Updating selection…" :
                "No retained frames in this scope.";
            s.Enable(ViewCommand.Previous, frame.HasValue && scope.CanPrevious, frame.HasValue ? "First retained frame in scope." : unavailable);
            s.Enable(ViewCommand.Next, frame.HasValue && scope.CanNext, frame.HasValue ? "Last retained frame in scope." : unavailable);
            s.Enable(ViewCommand.Worst, frame.HasValue, unavailable);
            s.Enable(ViewCommand.Latest, frame.HasValue, unavailable);

            var row = frame.GetValueOrDefault();
            var c = row.Counters;
            var mission = frozen == null && frame.HasValue && segment?.Number != row.Segment.Number ? default : row.Mission;
            s.Label("Frame", frame?.Number.ToString("N0") ?? "—");
            s.Label("FrameSegment", frame?.Segment.Number.ToString() ?? "—");
            s.Label("Duration", frame.HasValue ? $"{(row.EndTicks - row.StartTicks) * 1000.0 / hz:0.00} ms" : "—");
            s.Label("Hitch", !frame.HasValue ? "—" : row.IsHitch ? "Yes" : "No");
            s.Label("CpuMain", frame.HasValue ? Counter(c.MainThread, 1e6, " ms") : "—");
            s.Label("CpuRender", frame.HasValue ? Counter(c.RenderThread, 1e6, " ms") : "—");
            s.Label("Draws", frame.HasValue ? Counter(c.DrawCalls) : "—");
            s.Label("Batches", frame.HasValue ? Counter(c.Batches) : "—");
            s.Label("Triangles", frame.HasValue ? Counter(c.Triangles) : "—");
            s.Label("Mission", frame.HasValue ? mission.Status.ToString() : "—");
            s.Label("MissionTime", mission.AwaitingClock ? "Waiting for clock" : Number(mission.Seconds, " s"));
            s.Label("Requested", Number(mission.Requested, "×"));
            s.Label("Achieved", Number(mission.Achieved, "×"));

            var memory = frozen?.Memory ?? history?.Memory;
            var prior = frame.HasValue && memory != null ? CaptureViews.MemoryAt(memory, row) : null;
            string absent = frame.HasValue ? "None in segment" : "—";
            s.Label("MemoryAge", prior.HasValue ? Number((row.EndTicks - prior.Value.Ticks) / (double)hz, " s") : absent);
            s.Label("Managed", prior.HasValue ? Counter(prior.Value.Counters.GcUsed, 1048576, " MiB") : "—");
            s.Label("TotalUsed", prior.HasValue ? Counter(prior.Value.Counters.TotalUsed, 1048576, " MiB") : "—");

            var markers = frozen?.Markers ?? history?.Markers;
            var marker = frame.HasValue && markers != null ? CaptureViews.MarkerAt(markers, row) : null;
            s.Label("Marker", marker?.Kind.ToString() ?? absent);
            s.Label("MarkerAge", Number((row.EndTicks - marker?.Ticks) * 1000.0 / hz, " ms"));
        }

        /// <summary>Pins End to the displayed active ID and chooses between prepared input and phase review.</summary>
        private static void Phases(Surface s, CapturePanel model, CaptureSession session, string blocked)
        {
            s.Element<StackPanel>("MarkBody").Visibility = model.Reviewing ? Visibility.Collapsed : Visibility.Visible;
            s.Element<StackPanel>("ReviewBody").Visibility = model.Reviewing ? Visibility.Visible : Visibility.Collapsed;
            s.Caption(ViewCommand.ReviewPage, model.Reviewing ? "Phase controls" : "Review phases");
            s.Caption(ViewCommand.ShowActive, model.ShowActive ? "Hide active phase" : "Show active phase");
            Surface.Tooltip(s.Element<Button>("ShowActive"), "Include the innermost active phase on the timing overlay.");
            var phases = (session.History ?? session.Frozen?.History)?.Phases;
            int used = phases?.Count ?? 0, depth = phases?.Depth ?? 0;
            bool manual = session.IsSampling && !session.External;
            bool valid = RecordingText.Valid(model.PhaseLabel, 96, false) &&
                RecordingText.Valid(model.PhaseNote, 256, true) && RecordingText.Valid(model.PhaseCategory, 32, true);
            s.Enable(ViewCommand.BeginPhase, manual && valid && depth < PhaseHistory.DepthLimit && used < PhaseHistory.Capacity,
                !manual ? blocked : used == PhaseHistory.Capacity ? "All 256 phase IDs have been used." :
                depth == PhaseHistory.DepthLimit ? "End the innermost phase first." :
                "Provide a label and check the field limits, paths, and personal information.");
            s.Enable(ViewCommand.EndPhase, manual && depth > 0 && RecordingText.Valid(model.ClosingNote, 256, true),
                !manual ? blocked : depth == 0 ? "Begin a phase first." : "Check the closing note.");
            s.Label("BeginHint", model.BeginHint);
            s.Label("EndHint", model.EndHint);
            s.Label("PhaseCapacity", $"DEPTH  {depth} / 8      PHASES  {used} / 256      REMAINING  {256 - used}");
            s.PaintedPhase = phases?.Active?.Start.Id;
            s.Caption(ViewCommand.EndPhase, s.PaintedPhase == null ? "End phase" : "End " + s.PaintedPhase);
            if (model.Reviewing) return;
            string active = used == 0 ? "No active phase" : "All phases closed";
            string tree = "";
            if (depth > 0)
            {
                var stack = phases!.Snapshot();
                var last = stack[depth - 1];
                active = model.Elapsed(last, s.Target) + last.Marker.Label;
                var lines = new System.Text.StringBuilder();
                foreach (var phase in stack)
                {
                    if (lines.Length > 0) lines.AppendLine();
                    lines.Append(' ', (phase.Depth - 1) * 3).Append(phase.Id).Append("    ")
                        .Append(phase.Marker.Label).Append("   ·   ").Append(phase.Marker.Category);
                }
                tree = lines.ToString();
            }
            s.Label("ActivePhase", active);
            s.Label("Hierarchy", tree);
            ToolTipService.SetToolTip(s.Element<TextBlock>("Hierarchy"), tree);
        }

        /// <summary>Populates visible tree rows with stable command targets, measurements, and navigation state.</summary>
        private static void Review(Surface s, CapturePanel model)
        {
            var review = model.Review;
            int start = review.Offset, end = Math.Min(review.VisibleCount, start + PhaseReview.PageSize);
            s.Label("PageNumber", end == 0 ? "No phases recorded" : $"PHASES   {start + 1}–{end} of {review.VisibleCount} visible");
            s.Enable(ViewCommand.EarlierPhases, start > 0, "First page.");
            s.Enable(ViewCommand.LaterPhases, end < review.VisibleCount, "Last page.");
            for (int i = 0; i < PhaseReview.PageSize; i++)
            {
                var container = s.Element<Grid>("Tree" + (i + 1));
                var row = review.At(start + i);
                container.Visibility = row.HasValue ? Visibility.Visible : Visibility.Collapsed;
                var branch = ViewCommand.Branch1 + i;
                var select = ViewCommand.Row1 + i;
                if (!(row is PhaseReview.Row item))
                {
                    s.ReviewTargets[(int)select] = s.ReviewTargets[(int)branch] = null;
                    s.Enable(select, false);
                    s.Enable(branch, false);
                    s.Caption(select, "");
                    s.Caption(branch, "");
                    continue;
                }
                var phase = item.Start;
                container.Margin = new Thickness((phase.Depth - 1) * 12, 0, 0, 3);
                bool children = review.Branch(phase.Number);
                s.Enable(select, true);
                s.Enable(branch, children);
                s.ReviewTargets[(int)select] = phase.Id;
                s.ReviewTargets[(int)branch] = children ? phase.Id : null;
                s.Element<Button>(branch.ToString()).Visibility = children ? Visibility.Visible : Visibility.Hidden;
                s.Caption(branch, review.Collapsed(phase.Number) ? "+" : "−");
                Surface.Tooltip(s.Element<Button>(branch.ToString()), !children ? null :
                    review.Collapsed(phase.Number) ? "Expand children" : "Collapse children");
                var display = review.Display(phase);
                string label = display.Label;
                if (review.DisplayNotes?.Edited(phase.Id) == true) label = "* " + label;
                if (label.Length > 18)
                    label = label.Substring(0, char.IsHighSurrogate(label[17]) ? 17 : 18) + "…";
                double seconds = (item.Through - phase.Marker.Ticks) / (double)review.Frequency;
                s.Caption(select, $"{phase.Id}    {label}    ·    {seconds:0.0} s    ·    {item.State}");
                var button = s.Element<Button>(select.ToString());
                button.Background = s.Element<Button>(phase.Number == review.Phase ? "Arm" : "Overlay").Background;
                ToolTipService.SetToolTip(button, display.Label + "  ·  " + display.Category);
            }
            s.Label("PhaseDetail", ReviewText.Details(review));
            Measurements(s, model);
            s.Label("PhaseMemory", ReviewText.Memory(review));
            Bookmark(s, review);
        }

        /// <summary>Uses only cached statistics for the selected scope and budget.</summary>
        private static void Measurements(Surface s, CapturePanel model) =>
            s.Label("Measurements", model.Review.Statistics.HasValue ?
                ReviewText.Measurements(model.Review, model.Budget) : "Updating measurements…");

        /// <summary>Shows the cached selection and replaces the targets of all three bookmark buttons together.</summary>
        internal static void Bookmark(Surface s, PhaseReview review)
        {
            s.Label("BookmarkDetail", ReviewText.Bookmark(review));
            s.ReviewTargets[(int)ViewCommand.EarlierBookmark] = review.Before;
            s.ReviewTargets[(int)ViewCommand.LaterBookmark] = review.After;
            s.ReviewTargets[(int)ViewCommand.JumpBookmark] = review.BookmarkId;
            s.Enable(ViewCommand.EarlierBookmark, review.Before != null, "No earlier bookmark.");
            s.Enable(ViewCommand.LaterBookmark, review.After != null, "No later bookmark.");
            s.Enable(ViewCommand.JumpBookmark, review.CanJump, review.JumpIssue);
        }

        /// <summary>Reflects the current draft, edit permissions, and per-field restore choices.</summary>
        private static void Notes(Surface s, CapturePanel panel, CaptureSession session, bool manual, string blocked)
        {
            var review = panel.Review;
            var held = session.Frozen!;
            var book = held.Annotations;
            bool editable = manual && book.Available && !book.ReadOnly;
            bool edit = editable && review.Annotated;
            string? id = panel.NoteId;
            string reason = !manual ? blocked : !editable ? "Annotations are read-only." :
                !review.Annotated ? "Choose Show Annotated to edit." : "No entry selected.";
            s.Label("NotesStatus", (review.Annotated ? "ANNOTATED" : "ORIGINAL") +
                (held.AnnotationWrite != null ? "   ·   Saving…" : !book.ValidDraft ? "   ·   Invalid edits" :
                book.Dirty ? "   ·   Unsaved changes" : "   ·   No unsaved changes"));
            s.Caption(ViewCommand.NotePhase, review.Current?.Start.Id ?? "Phase");
            s.Caption(ViewCommand.NoteBookmark, review.BookmarkId ?? "Bookmark");
            s.Enable(ViewCommand.NotePhase, review.Phase != 0, "Select a phase on the Phases tab.");
            s.Enable(ViewCommand.NoteBookmark, review.BookmarkId != null, "Select or add a bookmark.");
            s.Caption(ViewCommand.AddRetrospective, review.SelectedFrame is long frame ? $"Add at frame {frame}" :
                review.Phase == 0 ? "Add at cutoff" : "Add at phase start");
            s.Enable(ViewCommand.AddRetrospective, edit && book.Additions.Count < AnnotationBook.Capacity,
                !edit ? reason : "All retrospective bookmarks used.");
            s.Element<StackPanel>("EntryEditor").Visibility = id == null ? Visibility.Collapsed : Visibility.Visible;
            s.Element<Grid>("ClosingEditor").Visibility = panel.EditingBookmark ? Visibility.Collapsed : Visibility.Visible;
            string original = id == null ? "Choose a phase or bookmark on Phases, or add one here." :
                $"{id}   ·   Original   {panel.Original("label")}   ·   {panel.Original("category")}" +
                (panel.Original("note") == "" ? "" : "\nOpening / note   " + panel.Original("note")) +
                (panel.Original("closing") == "" ? "" : "\nClosing   " + panel.Original("closing"));
            s.Label("NoteOriginal", original);
            Field("EditLabel", ViewCommand.RestoreLabel, "label");
            Field("EditCategory", ViewCommand.RestoreCategory, "category");
            Field("EditNote", ViewCommand.RestoreNote, "note");
            Field("EditClosing", ViewCommand.RestoreClosing, "closing");
            Field("Investigation", ViewCommand.RestoreInvestigation, "note", true);
            s.Enable(ViewCommand.SaveNotes, editable && book.ValidDraft && book.Dirty && held.PublishedPath != null,
                !editable ? reason : !book.ValidDraft ? "Correct invalid edits first." :
                held.PublishedPath == null ? "Export the recording first." : "No unsaved edits.");
            s.Label("NotesHint", !edit ? reason : held.PublishedPath == null ? "Export saves the recording, then these edits." :
                "Saves a separate file beside the recording.");

            void Field(string key, ViewCommand restore, string field, bool general = false)
            {
                string? target = general ? "" : id;
                var box = s.Element<TextBox>(key);
                box.IsEnabled = edit && target != null;
                bool changed = target != null && book.Get(target, field) != null;
                s.Enable(restore, changed && edit, !edit ? reason : "Already showing the original.");
                s.Caption(restore, changed && review.Annotated ? "* Restore" : "Restore");
            }
        }

        /// <summary>Shows the current active identity with elapsed time only from a matching shared sample.</summary>
        internal static void Active(Surface s, CapturePanel model)
        {
            var live = s.Element<TextBlock>("LivePhase");
            live.Visibility = model.OverlayPhase.HasValue ? Visibility.Visible : Visibility.Collapsed;
            if (model.OverlayPhase is PhaseStart phase)
                live.Text = $"{model.Elapsed(phase, s.Target)}·    Depth {phase.Depth}\n{phase.Marker.Label}";
            else live.Text = "";
        }

        /// <summary>Repositions the budget guide against the last plot without rebuilding any geometry.</summary>
        internal static void OverlayBudget(Surface s, CapturePanel model)
        {
            double budget = 1000.0 / model.Budget;
            var peaks = model.Views.Plot.Peaks;
            s.Label("BudgetLabel", $"Budget {budget:0.0} ms");
            s.Element<Rectangle>("BudgetLine").Margin = new Thickness(0, FramePlot.Y(budget, peaks.FrameMs, 58), 0, 0);
        }

        /// <summary>Draws one-second FPS and independent five-second lanes with an optional active phase.</summary>
        internal static void Overlay(Surface s, CapturePanel model)
        {
            Active(s, model);
            OverlayBudget(s, model);
            var views = model.Views;
            var plot = views.Plot;
            s.Label("Fps", "Game FPS   " + Number(views.LastSecond.Fps));
            s.Label("Mode", views.State.ToString());
            var peaks = plot.Peaks;
            var medians = plot.Medians;
            s.Label("WindowLabel", $"Last {FramePlot.Seconds} s (ms)");
            s.Label("FrameMedian", Number(medians.FrameMs));
            s.Label("FramePeak", Number(peaks.FrameMs));
            s.Label("MainMedian", Number(medians.MainMs));
            s.Label("MainPeak", Number(peaks.MainMs));
            s.Label("RenderMedian", Number(medians.RenderMs));
            s.Label("RenderPeak", Number(peaks.RenderMs));
            s.Label("GpuLabel", plot.GpuClockUnreliable ? "GPU unavailable (clock precision)" : "GPU (unaligned)");
            s.Label("GpuMedian", plot.GpuClockUnreliable ? "" : Number(medians.GpuReceivedMs));
            s.Label("GpuPeak", plot.GpuClockUnreliable ? "" : Number(peaks.GpuReceivedMs));
            Draw("Frames", 58, peaks.FrameMs, c => c.FrameMs);
            Draw("Main", 21, peaks.MainMs, c => c.MainMs);
            Draw("Render", 21, peaks.RenderMs, c => c.RenderMs);
            Draw("Gpu", 21, peaks.GpuReceivedMs, c => c.GpuReceivedMs);

            void Draw(string name, int height, double? max, Func<FramePlot.Column, double?> read)
            {
                if (!max.HasValue)
                {
                    s.Element<Path>(name).Data = null;
                    return;
                }
                var geometry = new StreamGeometry();
                using (var context = geometry.Open())
                {
                    for (int x = 0; x < plot.Width; x++)
                    {
                        var value = read(plot[x]);
                        if (!value.HasValue) continue;
                        float y = FramePlot.Y(value.Value, max, height);
                        context.BeginFigure(new Point(x + .5f, height), false, false);
                        context.LineTo(new Point(x + .5f, y), true, false);
                    }
                    context.Close();
                }
                s.Element<Path>(name).Data = geometry;
            }
        }
    }
}
