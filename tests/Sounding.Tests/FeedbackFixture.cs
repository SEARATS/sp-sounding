// Sounding · Between-refresh interaction tests
//
// Purpose
//   Catch stale controls, duplicate work, and selection drift before measuring rendered frames.
// Responsibilities
//   Drive the production panel and feedback renderers against controlled clocks, histories, and writers.

using Sounding;
using Noesis;
using static WriterFixture;

internal static class FeedbackFixture
{
    /// <summary>Exercises the same controls on either side of the shared clock and across lifecycle changes.</summary>
    internal static void Run()
    {
        Lookups();
        foreach (int offset in new[] { -1, 0, 1 }) Navigate(offset);
        Live();
        LiveScope();
        Ownership();
        Review();
        Settlement();
        Console.WriteLine("  Verified production feedback renderers, navigation, edits, prompts, and writer settlement.");
    }

    private sealed class Counted<T>(IHistoryView<T> source) : IHistoryView<T> where T : struct
    {
        internal int Reads;
        public int Count => source.Count;
        public long Overwritten => source.Overwritten;
        public T this[int index] { get { Reads++; return source[index]; } }
    }

    /// <summary>Bounds searches at capacity, including wraparound and equal ticks across a segment boundary.</summary>
    private static void Lookups()
    {
        var first = new CaptureSegment(Guid.NewGuid(), Guid.NewGuid(), 1, 1, 0);
        var next = new CaptureSegment(first.SessionId, first.CaptureId, 1, 2, 7200);
        var memory = new HistoryRing<MemorySample>(7200);
        var markers = new MarkerHistory();
        for (int i = 0; i <= 7200; i++)
        {
            memory.Append(new MemorySample(first, i, default));
            markers.Append(new CaptureMarker(first, i / 2, i % 2 == 0 ? MarkerKind.Manual : MarkerKind.Hitch, i));
        }
        markers.Append(new CaptureMarker(next, 7200, MarkerKind.Hitch, 7201));
        memory.Append(new MemorySample(next, 7200, default));
        var m = new Counted<MemorySample>(memory);
        var k = new Counted<CaptureMarker>(markers);
        var frame = new FrameRecord(first, 1, 3100, 3200, true, default, default);
        Check(CaptureViews.MarkerAt(k, frame)?.Order == 6401 && CaptureViews.MemoryAt(m, frame)?.Ticks == 3200,
            "Ties, chronological wrap, or the frame endpoint changed.");
        var edge = new FrameRecord(first, 2, 7199, 7200, false, default, default);
        Check(CaptureViews.MemoryAt(m, edge)?.Segment == first && CaptureViews.MarkerAt(k, edge)?.Order == 7200,
            "The next segment leaked into the last frame.");
        var missing = new FrameRecord(first, 3, 0, 0, false, default, default);
        Check(CaptureViews.MemoryAt(m, missing) == null && CaptureViews.MarkerAt(k, missing) == null,
            "A future observation filled an empty prefix.");
        for (int i = 0; i < 100; i++) Read();
        m.Reads = k.Reads = 0;
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 10000; i++) Read();
        long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
        Console.WriteLine($"  10,000 paired searches, {m.Reads} memory and {k.Reads} marker reads, {bytes} bytes.");
        Check(m.Reads is > 0 and <= 130000 && k.Reads is > 0 and <= 110000 && bytes == 0,
            "Frame navigation scanned history or allocated during lookup.");

        void Read()
        {
            _ = CaptureViews.MemoryAt(m, frame);
            _ = CaptureViews.MarkerAt(k, frame);
        }
    }

    private sealed class Driver : IDisposable
    {
        internal readonly StartupSession Startup;
        internal readonly CapturePanel Model;
        internal readonly NativeWindows Host = new(new BepInEx.Configuration.ConfigFile(), (_, _) => { });
        internal readonly string Root = Scratch();
        internal CaptureSession Session => Startup.Captures;
        internal Surface Panel => Host.panel!;
        internal long Now;
        internal int Full, Partial, Submissions;
        internal WaitCallback? Write;

        /// <summary>Uses real recording ownership and leaves publication under the fixture's control.</summary>
        internal Driver(bool reject = false)
        {
            Startup = new StartupSession(() => { }, new SessionClock(() => Now, 1000, DateTimeOffset.UnixEpoch),
                reserve: () => new SessionAllocation(42, null));
            Session.InstallationRoot = Root;
            Model = new CapturePanel(new CaptureWriter(enqueue: job => { Submissions++; Write = job; return !reject; }));
            Send(ViewCommand.Panel);
            Send(ViewCommand.Overlay);
        }

        /// <summary>Dispatches the displayed identity after collecting native edits, as in LateUpdate.</summary>
        internal void Send(ViewCommand action)
        {
            Host.ReadEdits(Model, Session);
            string? target = action == ViewCommand.EndPhase ? Host.PaintedPhase :
                action >= ViewCommand.Branch1 && action <= ViewCommand.JumpBookmark ? Host.ReviewTarget(action) : null;
            Guid id = action is ViewCommand.Dismiss or ViewCommand.Confirm or ViewCommand.DropChanges ?
                Panel.ConfirmationId : Host.panel?.Target ?? CapturePanel.Identity(Session);
            Model.Apply(action, id, Startup, StartupGate.Ready, Root, target);
        }

        /// <summary>Consumes one update and rejects simultaneous full and partial rendering.</summary>
        internal void Tick(int ms = 1)
        {
            Now += ms;
            Host.ReadEdits(Model, Session);
            var due = Model.Refresh(Session);
            if (due != CaptureView.None)
            {
                Check(Model.Feedback == PanelFeedback.None, "Double paint.");
                Full++;
                Host.Paint(Model, Session, due);
            }
            else if (Model.Feedback != PanelFeedback.None)
            {
                Partial++;
                Host.ShowFeedback(Model, Session);
            }
        }

        /// <summary>Runs one command between scheduled updates.</summary>
        internal void Click(ViewCommand action)
        {
            Send(action);
            Tick();
        }

        /// <summary>Shuts down the private session and deletes only its temporary recording folder.</summary>
        public void Dispose()
        {
            Host.Dispose();
            Startup.Dispose();
            Directory.Delete(Root, true);
        }
    }

    /// <summary>Moves Previous before, on, and after a due tick and reopens an immediate export.</summary>
    private static void Navigate(int offset)
    {
        using var d = new Driver();
        d.Session.StartCapture(RecordingMode.Continuous);
        var history = d.Session.History!;
        history.RecordMemory(0, 1048576);
        history.RecordFrame(0, d.Now = 16);
        d.Session.Mark();
        history.RecordFrame(16, d.Now = 76, new MissionReading(MissionStatus.Playing, 8, 2, 1));
        history.RecordFrame(76, d.Now = 90);
        d.Session.Stop();
        d.Tick(10);
        var s = d.Panel;
        for (int t = 101; t <= 351; t++)
        {
            if (t == 350 + offset) d.Send(ViewCommand.Previous);
            d.Tick();
            if (t == 350 + offset)
                Check(s.Text("Frame") == "2" && s.Text("Duration") == $"{60:0.00} ms" && s.Text("Hitch") == "Yes" &&
                    s.Text("Mission") == "Playing" && s.Text("MissionTime") == $"{8:0.0} s" &&
                    s.Text("Managed") == $"{1:0.0} MiB" && s.Text("Marker") == "Hitch" &&
                    s.Text("MarkerAge") == $"{0:0.0} ms" && s.Control(ViewCommand.Next).IsEnabled,
                    "The selected number, measurements, or navigation waited for the next update.");
        }
        Console.WriteLine($"  Previous at {350 + offset} ms, frame {s.Text("Frame")}, shared {d.Full}, partial {d.Partial}.");
        Check(d.Full == 2 && d.Partial == (offset == 0 ? 0 : 1), "Previous changed the shared schedule.");
        int labels = s.Labels;
        d.Click(ViewCommand.None);
        Check(s.Labels == labels && d.Model.Feedback == PanelFeedback.None, "Replayed an idle change.");
        d.Click(ViewCommand.Previous);
        Check(!s.Control(ViewCommand.Previous).IsEnabled && s.Control(ViewCommand.Previous).Tip!.StartsWith("First") &&
            s.Text("Frame") == "1" && s.Text("Hitch") == "No" && s.Text("Marker") == "Manual", "Wrong first frame.");
        d.Click(ViewCommand.Latest);
        Check(!s.Control(ViewCommand.Next).IsEnabled && s.Text("Frame") == "3", "Latest boundary missing.");
        d.Click(ViewCommand.Worst);
        Check(s.Text("Frame") == "2", "Wrong Slowest.");
        d.Send(ViewCommand.Next);
        d.Send(ViewCommand.Previous);
        d.Send(ViewCommand.Previous);
        d.Send(ViewCommand.Export);
        d.Send(ViewCommand.Export);
        d.Tick();
        Check(d.Model.Feedback.HasFlag(PanelFeedback.Frame | PanelFeedback.Export) && d.Submissions == 1 &&
            s.Text("Frame") == "1" && s.Text("Status").StartsWith("Writing") && !s.Control(ViewCommand.Finish).IsEnabled &&
            !s.Element<TextBox>("CaptureName").IsEnabled, "Lost combined selection, lock, or busy state.");
        d.Write!(null);
        d.Tick();
        Check(d.Full == 2 && s.Text("Message").StartsWith("Saved to ") && s.Control(ViewCommand.Finish).IsEnabled &&
            CaptureReader.Open(d.Session.Frozen!.PublishedPath!).Selected?.Number == 1, "The closed ZIP lost rapid navigation.");
    }

    /// <summary>Checks editable controls, active identity, overlay interaction, and stale surfaces.</summary>
    private static void Live()
    {
        using var d = new Driver();
        d.Tick();
        var s = d.Panel;
        d.Model.Apply(ViewCommand.Mode, Guid.Empty, d.Startup, StartupGate.ReportOwnsInput, d.Root);
        d.Tick();
        Check(d.Model.Feedback == PanelFeedback.None && s.Control(ViewCommand.Mode).Content == "Freeze on hitch",
            "A rejected action changed the caption.");
        d.Click(ViewCommand.Mode);
        d.Click(ViewCommand.Detection);
        Check(s.Control(ViewCommand.Mode).Content == "Continuous" &&
            s.Text("Detected").Contains("off"), "Idle options waited.");
        s.Type("Scenario", "/invalid");
        d.Tick();
        Check(!s.Control(ViewCommand.Arm).IsEnabled && s.Text("Message").Contains("Scenario"), "Invalid scenario accepted.");
        s.Type("SessionName", "North");
        s.Type("CaptureName", "Window");
        s.Type("Scenario", "Harbor");
        d.Tick();
        Check(s.Control(ViewCommand.Arm).IsEnabled && d.Session.CaptureName == "Window", "Corrections were ignored.");
        d.Click(ViewCommand.Arm);
        Check(d.Session.IsSampling && s.Target == Guid.Empty, "New recording bound before the shared refresh.");
        d.Tick(250);
        d.Click(ViewCommand.PhasesTab);
        var overlay = d.Host.overlay!;
        var lane = overlay.Element<Noesis.Path>("Frames");
        int draws = lane.Writes;
        foreach (int budget in new[] { 120, 30, 60 })
        {
            d.Click(ViewCommand.Budget);
            Check(s.Control(ViewCommand.Budget).Content == $"Budget {budget} FPS" &&
                s.Text("FrameBudget") == $"{1000d / budget:0.0} ms" &&
                overlay.Text("BudgetLabel") == "Budget " + s.Text("FrameBudget") &&
                overlay.Element<Rectangle>("BudgetLine").Margin.Top == FramePlot.Y(1000d / budget, null, 58) &&
                lane.Writes == draws, "Budget feedback rebuilt the plot or missed a control.");
        }
        d.Click(ViewCommand.Place);
        Check(overlay.Interactive && d.Host.indicator!.Interactive && s.Control(ViewCommand.Place).Content == "Lock displays",
            "Move did not change the attached passive surfaces.");
        d.Click(ViewCommand.Reset);
        Check(!overlay.Interactive && !d.Host.indicator!.Interactive, "Reset left passive input enabled.");
        d.Click(ViewCommand.ShowActive);
        Check(!overlay.Element<TextBlock>("LivePhase").IsVisible, "Empty phase line shown.");
        s.Type("PhaseLabel", "/invalid");
        d.Tick();
        Check(!s.Control(ViewCommand.BeginPhase).IsEnabled, "Invalid Begin enabled.");
        s.Type("PhaseLabel", "Outer");
        s.Type("PhaseNote", "Opening");
        s.Type("PhaseCategory", "Load");
        d.Click(ViewCommand.BeginPhase);
        Check(s.PaintedPhase == "P0001" && s.Text("Hierarchy").Contains("Outer") &&
            s.Element<TextBox>("PhaseLabel").Text == "" && s.Element<TextBox>("PhaseCategory").Text == "Load" &&
            s.Control(ViewCommand.EndPhase).Content == "End P0001" && overlay.Text("LivePhase").Contains("P0001") &&
            !overlay.Text("LivePhase").Contains("0.0 s"), "Begin, field reset, or active identity did not settle.");
        d.Tick(250);
        string elapsed = overlay.Text("LivePhase");
        d.Click(ViewCommand.ShowActive);
        d.Click(ViewCommand.ShowActive);
        Check(overlay.Text("LivePhase") == elapsed, "A setting advanced elapsed time.");
        d.Model.Shortcut(ViewCommand.Mark, d.Session);
        d.Tick();
        Check(s.Text("Message") == "Bookmark added.", "Shortcut missing.");
        s.Type("ClosingNote", "Closed");
        d.Click(ViewCommand.EndPhase);
        Check(!s.Control(ViewCommand.EndPhase).IsEnabled && s.PaintedPhase == null &&
            s.Element<TextBox>("ClosingNote").Text == "" && !overlay.Element<TextBlock>("LivePhase").IsVisible,
            "End left an old target or active phase.");
        d.Click(ViewCommand.Cancel);
        var prompt = s.ConfirmationId;
        Check(prompt != Guid.Empty && !s.Element<Grid>("Controls").IsEnabled && s.Element<Border>("ConfirmationDialog").IsVisible &&
            d.Session.IsSampling, "Prompt did not take input.");
        d.Click(ViewCommand.Dismiss);
        d.Click(ViewCommand.Cancel);
        d.Model.Apply(ViewCommand.Confirm, prompt, d.Startup, StartupGate.Ready, d.Root);
        Check(d.Session.IsSampling && s.ConfirmationId != prompt, "An old confirmation was accepted.");
        d.Session.Freeze();
        d.Tick();
        Check(s.ConfirmationId == Guid.Empty && s.Element<Grid>("Controls").IsEnabled && s.Text("Status").StartsWith("Tail") &&
            !s.Control(ViewCommand.Freeze).IsEnabled && d.Host.indicator!.Text("Recording").Contains("tail", StringComparison.OrdinalIgnoreCase),
            "A transition retained the prompt or Armed controls.");
        var token = d.Host.Source(ViewCommand.Budget);
        int labels = s.Labels;
        s.Detached = true;
        d.Click(ViewCommand.Budget);
        Check(s.Labels == labels && !d.Host.Accepts(token, ViewCommand.Budget, d.Model, d.Session), "Painted a detached view.");
        s.Detached = false;
        s.Window.IsLoaded = false;
        d.Click(ViewCommand.Budget);
        Check(s.Labels == labels, "Painted an unloaded view.");
        d.Host.panel = new Surface();
        d.Tick(250);
        Check(!d.Host.Accepts(token, ViewCommand.Budget, d.Model, d.Session), "A replaced visual retained input.");
        d.Click(ViewCommand.Stop);
        Check(d.Panel.Text("Status").StartsWith("Frozen") && !d.Panel.Control(ViewCommand.Export).IsEnabled,
            "New review enabled before binding.");
        d.Tick(250);
        d.Click(ViewCommand.ClosePanel);
        d.Model.RequestDiscard(d.Session);
        d.Tick();
        Check(d.Model.Feedback == PanelFeedback.None, "Hidden state replayed feedback.");
        d.Tick(250);
        Check(d.Panel.ConfirmationId == d.Model.ConfirmationId && d.Panel.ConfirmationId != Guid.Empty,
            "Shortcut prompt was lost on reopening.");
    }

    /// <summary>Verifies pinning, scope invalidation, and rollover between shared live updates.</summary>
    private static void LiveScope()
    {
        using var d = new Driver();
        d.Session.StartCapture(RecordingMode.Continuous);
        var h = d.Session.History!;
        d.Model.Shortcut(ViewCommand.BeginPhase, d.Session);
        h.RecordFrame(0, d.Now = 10);
        d.Session.Mark();
        h.RecordFrame(10, d.Now = 20);
        d.Tick();
        var s = d.Panel;
        d.Click(ViewCommand.Previous);
        h.RecordFrame(d.Now, d.Now += 10);
        d.Tick(250);
        Check(s.Text("Frame") == "1", "Shared update dropped the live pin.");
        d.Click(ViewCommand.Latest);
        h.RecordFrame(d.Now, d.Now += 10);
        d.Tick(250);
        Check(s.Text("Frame") == "4", "Latest did not release the pin.");
        d.Click(ViewCommand.PhasesTab);
        d.Click(ViewCommand.ReviewPage);
        d.Click(ViewCommand.Row1);
        d.Click(ViewCommand.LaterBookmark);
        d.Click(ViewCommand.JumpBookmark);
        Check(d.Model.PhasesTab && d.Model.Review.SelectedFrame == null && !s.Control(ViewCommand.JumpBookmark).IsEnabled,
            "Live scope reused the previous index.");
        d.Tick(250);
        Check(s.Control(ViewCommand.JumpBookmark).IsEnabled, "Shared tick failed to restore a valid jump.");
        for (int i = 0; i < 512; i++) d.Session.Mark();
        d.Click(ViewCommand.JumpBookmark);
        Check(d.Model.PhasesTab && d.Model.Review.BookmarkId == "M0003" &&
            d.Host.ReviewTarget(ViewCommand.JumpBookmark) == "M0003", "A rolled bookmark still jumped.");
        for (int i = 0; i <= CaptureHistory.FrameCapacity; i++) h.RecordFrame(d.Now, d.Now);
        d.Click(ViewCommand.JumpBookmark);
        Check(d.Model.PhasesTab, "A live bookmark jumped into a recycled slot.");
        d.Click(ViewCommand.CaptureTab);
        Check(s.Text("Frame") == "—" && !s.Control(ViewCommand.Previous).IsEnabled &&
            !s.Control(ViewCommand.Latest).IsEnabled, "Unretained data remained actionable.");
    }

    /// <summary>Checks inspection-only ownership and confirmation without reopening a closed host.</summary>
    private static void Ownership()
    {
        using var d = new Driver();
        d.Session.StartControlled(Guid.NewGuid(), "Reader", null, null, null);
        d.Tick();
        var s = d.Panel;
        d.Click(ViewCommand.Takeover);
        Check(d.Session.External && s.Text("PromptTitle").Contains("manual control") &&
            !s.Control(ViewCommand.Mark).IsEnabled, "Takeover acted before confirmation.");
        d.Click(ViewCommand.Confirm);
        Check(!d.Session.External && s.ConfirmationId == Guid.Empty && s.Control(ViewCommand.Mark).IsEnabled &&
            !s.Control(ViewCommand.Takeover).IsEnabled, "Ownership controls did not settle.");
        d.Click(ViewCommand.CloseOverlay);
        Check(d.Host.overlay != null && s.Control(ViewCommand.Overlay).Content == "Hide overlay",
            "Acknowledged a host removal too early.");
        d.Tick(250);
        Check(d.Host.overlay == null && s.Control(ViewCommand.Overlay).Content == "Show overlay", "Host and caption disagree.");
    }

    /// <summary>Exercises real painted button IDs through nested paging, scope changes, jumps, and notes.</summary>
    private static void Review()
    {
        using var d = new Driver();
        d.Session.StartCapture(RecordingMode.Continuous);
        var history = d.Session.History!;
        for (int i = 0; i < 7; i++)
        {
            d.Model.PhaseLabel = "Phase " + i;
            d.Model.Shortcut(ViewCommand.BeginPhase, d.Session);
            history.RecordFrame(d.Now, d.Now += 20);
            if (i != 0) d.Model.Shortcut(ViewCommand.EndPhase, d.Session);
        }
        d.Session.Stop();
        d.Tick();
        var s = d.Panel;
        d.Click(ViewCommand.PhasesTab);
        Check(s.Element<StackPanel>("PhasesPage").IsVisible && s.Element<StackPanel>("ReviewBody").IsVisible &&
            d.Host.ReviewTarget(ViewCommand.Row5) == "P0005" && d.Host.ReviewTarget(ViewCommand.Branch1) == "P0001",
            "Cached page not bound.");
        d.Click(ViewCommand.LaterPhases);
        Check(d.Host.ReviewTarget(ViewCommand.Row1) == "P0006" && d.Host.ReviewTarget(ViewCommand.Row3) == null &&
            !s.Control(ViewCommand.LaterPhases).IsEnabled && !s.Element<Grid>("Tree3").IsVisible, "Stale final page.");
        d.Click(ViewCommand.EarlierPhases);
        d.Click(ViewCommand.Branch1);
        Check(s.Control(ViewCommand.Branch1).Content == "+" && d.Host.ReviewTarget(ViewCommand.Row2) == null,
            "Collapsed children still actionable.");
        d.Click(ViewCommand.Branch1);
        d.Click(ViewCommand.Row1);
        d.Tick(250);
        Check(s.Text("Measurements").Contains("valid frames"), "No matching scope statistics.");
        d.Click(ViewCommand.Scope);
        Check(s.Control(ViewCommand.Scope).Content == "Exclusive" && s.Text("Measurements").Contains("Updating") &&
            s.Text("PhaseMemory") == "" && d.Model.Views.Selected(d.Session)?.Number == 1, "Old totals relabeled.");
        d.Click(ViewCommand.WholeCapture);
        Check(!s.Element<Grid>("ScopeBar").IsVisible, "Whole capture retained the phase header.");
        d.Click(ViewCommand.ReviewPage);
        Check(s.Element<StackPanel>("MarkBody").IsVisible, "Phase controls did not open.");
        d.Click(ViewCommand.ReviewPage);
        d.Click(ViewCommand.LaterBookmark);
        d.Click(ViewCommand.LaterBookmark);
        d.Click(ViewCommand.EarlierBookmark);
        Check(d.Host.ReviewTarget(ViewCommand.JumpBookmark) == "M0002" && s.Text("BookmarkDetail").Contains("M0002"),
            "Rapid directions used stale bookmark IDs.");
        d.Click(ViewCommand.EarlierBookmark);
        d.Click(ViewCommand.JumpBookmark);
        Check(d.Model.PhasesTab && !s.Control(ViewCommand.JumpBookmark).IsEnabled, "Jumped to a missing frame.");
        d.Click(ViewCommand.LaterBookmark);
        d.Click(ViewCommand.JumpBookmark);
        Check(s.Element<StackPanel>("CapturePage").IsVisible && s.Text("Frame") == "1", "Jump did not populate Capture.");
        d.Click(ViewCommand.PhasesTab);
        d.Click(ViewCommand.Row1);
        d.Click(ViewCommand.NotesTab);
        Check(s.Element<StackPanel>("NotesPage").IsVisible && d.Model.NoteId == "P0001" &&
            s.Element<TextBox>("EditLabel").Text == "Phase 0", "Notes bound to the wrong entry.");
        s.Type("EditNote", "Preserve");
        s.Type("EditLabel", "");
        d.Tick();
        Check(s.Text("NotesStatus").Contains("Invalid") && !s.Control(ViewCommand.SaveNotes).IsEnabled,
            "Invalid edits appeared valid.");
        s.Type("EditCategory", "Other");
        d.Tick();
        Check(s.Text("NotesStatus").Contains("Invalid"), "A different field cleared invalid text.");
        d.Click(ViewCommand.RestoreLabel);
        Check(s.Element<TextBox>("EditLabel").Text == "Phase 0" && s.Element<TextBox>("EditNote").Text == "Preserve" &&
            s.Element<TextBox>("EditCategory").Text == "Other" && !s.Control(ViewCommand.RestoreLabel).IsEnabled,
            "Restore overwrote another edit.");
        var stale = d.Host.Source(ViewCommand.RestoreNote);
        d.Click(ViewCommand.NoteBookmark);
        Check(!d.Host.Accepts(stale, ViewCommand.RestoreNote, d.Model, d.Session), "A stale Restore could edit a bookmark.");
        d.Click(ViewCommand.NotePhase);
        d.Click(ViewCommand.AddRetrospective);
        Check(d.Model.NoteId == "A0001" && s.Text("NoteOriginal").Contains("A0001") &&
            s.Text("NotesStatus").Contains("Unsaved") && !s.Element<Grid>("ClosingEditor").IsVisible,
            "Missing retrospective selection.");
        s.Type("EditNote", "Queued");
        s.SetFields(d.Model);
        Check(s.Element<TextBox>("EditNote").Text == "Queued", "Repaint erased pending input.");
        d.Click(ViewCommand.AnnotationView);
        Check(!s.Element<TextBox>("EditNote").IsEnabled &&
            d.Session.Frozen!.Annotations.Get("A0001", "note") == "Queued", "Variant switch lost the target.");
    }

    /// <summary>Rejects failed submissions and consumes each real save once at either polling site.</summary>
    private static void Settlement()
    {
        using (var busy = new Driver(reject: true))
        {
            busy.Session.StartCapture();
            busy.Session.Stop();
            busy.Tick();
            busy.Click(ViewCommand.Export);
            Check(busy.Panel.Text("Message").StartsWith("Export failed.") && !busy.Model.ExportPending &&
                !busy.Panel.Control(ViewCommand.Finish).IsEnabled, "Queue rejection appeared successful.");
        }
        using var d = new Driver();
        d.Session.StartCapture();
        d.Session.History!.RecordFrame(0, d.Now = 15);
        d.Session.Stop();
        d.Tick();
        d.Click(ViewCommand.Export);
        d.Write!(null);
        d.Tick();
        d.Click(ViewCommand.NotesTab);
        var frozen = d.Session.Frozen!;
        var s = d.Panel;
        s.Type("Investigation", "First");
        d.Tick();
        Check(s.Control(ViewCommand.SaveNotes).IsEnabled, "Save unavailable on a dirty published capture.");
        d.Send(ViewCommand.SaveNotes);
        var write = frozen.AnnotationWrite!;
        d.Send(ViewCommand.SaveNotes);
        Check(write == frozen.AnnotationWrite && d.Model.DisplayState(d.Session) == CaptureState.Writing,
            "A second writer replaced the pending write.");
        write.GetAwaiter().GetResult();
        d.Model.PollNotes(d.Session);
        d.Tick();
        Check(!s.Control(ViewCommand.SaveNotes).IsEnabled && s.Text("Message") == "Annotations saved." &&
            !frozen.Annotations.Dirty, "First poll lost save settlement.");
        s.Type("Investigation", "Second");
        d.Tick();
        d.Click(ViewCommand.Finish);
        Check(s.Control(ViewCommand.Confirm).Content == "Save and Finish", "No save choice.");
        d.Send(ViewCommand.Confirm);
        frozen.AnnotationWrite!.GetAwaiter().GetResult();
        frozen.Annotations.Set("", "note", "Newer");
        d.Tick();
        Check(d.Session.Frozen == frozen, "Save and Finish released a newer draft.");
        Check(frozen.Annotations.Dirty && s.Control(ViewCommand.SaveNotes).IsEnabled,
            "A newer draft was clean or unavailable to save.");
        Check(s.Text("Message").Contains("Unsaved"),
            $"Unexpected settlement for a newer draft. Message '{s.Text("Message")}', error {frozen.Annotations.NativeError:X8}.");
        d.Click(ViewCommand.Finish);
        d.Send(ViewCommand.Confirm);
        frozen.AnnotationWrite!.GetAwaiter().GetResult();
        d.Model.PollNotes(d.Session);
        d.Tick();
        Check(d.Session.State == CaptureState.Idle && !frozen.Annotations.Dirty, "Save and Finish missed its release.");
    }
}
