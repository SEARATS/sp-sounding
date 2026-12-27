// Sounding · Panel and layout tests
//
// Purpose
//   Detect broken markup contracts, unreachable controls, and commands applied to stale targets.
// Responsibilities
//   Inspect embedded views and replay placement, input gating, export, and confirmation choices.

using System.Reflection;
using System.Threading;
using System.Xml.Linq;
using Sounding;
using UnityEngine;
using UnityEngine.InputSystem;
using static WriterFixture;

internal static class PanelFixture
{
    /// <summary>Runs layout and input checks alongside isolated publication and release scenarios.</summary>
    internal static void Run()
    {
        CheckMarkup();
        CheckPlacement();
        WindowHostsFixture.Run();
        FeedbackFixture.Run();
        WindowTransfer transfer = default;
        Check(transfer.Wait(true, false) && !transfer.Wait(true, false),
            "A missing destination must recover after one refresh.");
        transfer = default;
        Check(!transfer.Wait(false, false) && !transfer.Wait(true, true) && transfer.Wait(true, false),
            "Close or monitor loss waited for a transfer.");
        CheckInput();
        CheckEditorCapture();
        CheckFloatingEdit();
        CheckConsecutiveClicks();
        CheckShortcutProfiles();
        ConfiguredShortcuts();
        foreach (var sample in Enum.GetValues<EndSample>()) CheckPhaseShortcut(sample);
        CheckPhaseShortcut(EndSample.Capture, legacy: false);
        string root = Scratch();
        try
        {
            CheckControls(root);
            Confirmations(root);
        }
        finally { Directory.Delete(root, true); }
        Console.WriteLine("PASS panel markup, placement, gated input, controls, visibility, navigation, export, and stale events");
    }

    /// <summary>Checks the gameplay typing guard across focus loss, transfer, and teardown.</summary>
    private static void CheckEditorCapture()
    {
        var home = new Noesis.TextBox();
        var floating = new Noesis.TextBox();
        EditorCapture.Acquire(home);
        var input = SeaPower.InputHandler.Current = new SeaPower.InputHandler();
        try
        {
            EditorCapture.Acquire(home);
            Check(input.typingActive && input.typingElement == home, "Gameplay received an unguarded edit.");
            EditorCapture.Acquire(floating);
            EditorCapture.Release(home);
            Check(input.typingActive && input.typingElement == floating, "A retired editor released its successor.");
            EditorCapture.Release(floating);
            EditorCapture.Release(floating);
            Check(!input.typingActive && input.typingElement == null, "Gameplay stayed blocked after editing.");
            input.typingActive = true;
            input.typingElement = new Noesis.TextBox();
            EditorCapture.Release(home);
            Check(input.typingActive && input.typingElement != null, "Unload cleared another window's editor.");
            SeaPower.InputHandler.Quitting = true;
            EditorCapture.Acquire(home);
            EditorCapture.Release(home);
            Check(input.typingActive && input.typingElement != home, "Quit changed an inaccessible typing guard.");
        }
        finally
        {
            SeaPower.InputHandler.Quitting = false;
            SeaPower.InputHandler.Current = null;
        }
        EditorCapture.Release(home);
    }

    /// <summary>Preserves the current text recipient through a floating button press and cancellation.</summary>
    private static void CheckFloatingEdit()
    {
        var buttons = new Noesis.Button[(int)ViewCommand.Discard + 1];
        for (int i = 1; i < buttons.Length; i++) buttons[i] = new Noesis.Button();
        var arm = buttons[(int)ViewCommand.Arm];
        var mark = buttons[(int)ViewCommand.Mark];
        mark.Focusable = false;
        var first = new Noesis.TextBox();
        var second = new Noesis.TextBox();
        FloatingEdit edit = default;
        Check(!edit.Active, "A normal press lost focus.");
        edit.Begin(first, buttons);
        Check(!arm.Focusable && !buttons[(int)ViewCommand.BeginPhase].Focusable &&
            !buttons[(int)ViewCommand.EndPhase].Focusable && !mark.Focusable &&
            buttons[(int)ViewCommand.Discard].Focusable, "Incorrect deferred button set.");
        edit.Begin(second, buttons);
        edit.End(first, buttons);
        Check(!arm.Focusable && edit.Active && !buttons[(int)ViewCommand.Stop].Focusable &&
            !FloatingEdit.Handles(ViewCommand.Discard), "A stale blur dismissed the new editor.");
        edit.End(second, buttons);
        edit.End(second, buttons);
        Check(!edit.Active && arm.Focusable && buttons[(int)ViewCommand.Stop].Focusable,
            "The real blur left capture controls disabled for keyboard input.");
        edit.Begin(first, buttons);
        edit.Press(arm, 17);
        edit.End(first, buttons);
        Check(edit.Complete(arm, 17) == first && edit.Complete(arm, 17) == null,
            "Only a matching completed click may recover a caret once.");
        edit.Begin(first, buttons);
        edit.Press(arm, 17);
        edit.End(first, buttons);
        Check(edit.Complete(arm, 18) == null, "A different player window recovered an editor.");
        edit.Begin(first, buttons);
        edit.Press(arm, 17);
        edit.Begin(second, buttons);
        edit.End(second, buttons);
        Check(edit.Complete(arm, 17) == null, "A newer editor did not supersede the earlier press.");
        edit.Begin(first, buttons);
        edit.Press(arm, 17);
        edit.Detach(buttons);
        Check(arm.Focusable && !mark.Focusable && !edit.Active && edit.Complete(arm, 17) == null,
            "An edit changed the original focus policy.");
    }

    /// <summary>Runs consecutive floating actions without an intervening main-window click or a shortcut.</summary>
    private static void CheckConsecutiveClicks()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var plugin = new Plugin(_ => null);
        Action Bind(string name) => typeof(Plugin).GetMethod(name, flags)!.CreateDelegate<Action>(plugin);
        var tick = Bind("LateUpdate");
        var keyboard = Keyboard.current;
        var domain = Sounding.AppDomain.CurrentDomain;
        var previous = (domain.KeelType, keyboard.Pressed, Application.Focused, reportOpen, starting, gateReads);
        try
        {
            domain.KeelType = typeof(PanelFixture);
            Application.Focused = true;
            keyboard.Pressed = default;
            reportOpen = starting = false;
            Bind("OnEnable")();
            tick();
            var session = ((StartupSession)typeof(Plugin).GetField("session", flags)!.GetValue(plugin)!).Captures;
            keyboard.Pressed = new(false, false, Key.H, Key.Backslash);
            tick();
            keyboard.Pressed = default;
            tick();
            var windows = NativeWindows.Last!;
            void Click(ViewCommand action)
            {
                windows.Click(action, windows.panel!.Target);
                tick();
                tick();
            }
            Click(ViewCommand.PhasesTab);
            var surface = windows.panel!;
            surface.Type("PhaseLabel", "test");
            surface.Type("PhaseNote", "first");
            windows.Editing = true;
            Application.Focused = false;
            surface.FloatingFocus = 41;
            tick();
            int before = gateReads;
            // Model the native editor losing its caret after pointer down.
            // The player window still owns the completed button click.
            windows.Editing = false;
            Click(ViewCommand.Arm);
            Check(session.IsSampling, "A focused floating click failed to arm.");
            var history = session.History!;
            // The panel binds the new capture at its next shared refresh. A
            // user cannot click Begin on the preceding, disabled surface.
            Check(SpinWait.SpinUntil(() =>
            {
                tick();
                return surface.Target == session.CaptureId && surface.Control(ViewCommand.BeginPhase).IsEnabled;
            }, 2000), "The floating panel never offered Begin for the current capture.");
            Click(ViewCommand.BeginPhase);
            Check(history.Phases.Active?.Start.Id == "P0001" && history.Bookmarks.Newest.Label == "test",
                "A second click after Arm failed to begin the named phase.");
            Click(ViewCommand.Mark);
            Click(ViewCommand.EndPhase);
            Check(history.Bookmarks.Count == 3 && history.Phases.Active == null,
                "Consecutive floating actions lost or duplicated a boundary.");
            Click(ViewCommand.Stop);
            Check(!session.IsSampling && gateReads == before + 5, "Expected one Keel check per click.");
        }
        finally
        {
            Bind("OnDisable")();
            (domain.KeelType, keyboard.Pressed, Application.Focused, reportOpen, starting, gateReads) = previous;
        }
    }

    /// <summary>Checks named template parts, scrolling layout, command coverage, and compact-view columns.</summary>
    private static void CheckMarkup()
    {
        var assembly = typeof(PanelFixture).Assembly;
        XName name = XNamespace.Get("http://schemas.microsoft.com/winfx/2006/xaml") + "Name";
        foreach (string view in new[] { "Panel", "Shell", "Indicator", "Overlay", "HostItem", "TitleButtons" })
        {
            using var resource = assembly.GetManifestResourceStream("Sounding." + view + ".xaml");
            var document = XDocument.Load(resource!);
            var labels = document.Descendants().Where(e => e.Name.LocalName == "TextBlock" && e.Attribute(name) != null)
                .ToDictionary(e => e.Attribute(name)!.Value);
            void CheckColumn(string key, string column) =>
                Check((string?)labels[key].Attribute("Grid.Column") == column &&
                    (string?)labels[key].Attribute("TextAlignment") == "Right", $"Misaligned {key}.");
            if (view == "Panel")
            {
                var controls = document.Descendants().Single(e => (string?)e.Attribute(name) == "Controls");
                var rows = controls.Elements().First().Elements().Select(e => (string?)e.Attribute("Height"));
                var details = controls.Elements().Single(e => (string?)e.Attribute(name) == "Details");
                var footer = controls.Elements().Single(e => (string?)e.Attribute("Grid.Row") == "2");
                Check(controls.Name.LocalName == "Grid" && rows.SequenceEqual(new[] { "Auto", "*", "Auto" }) &&
                    details.Name.LocalName == "ScrollViewer" && (string?)details.Attribute("Grid.Row") == "1" &&
                    footer.Descendants().Any(e => (string?)e.Attribute(name) == "Export") &&
                    new[] { "Budget", "Place", "Reset" }.All(key =>
                        footer.Descendants().Any(e => (string?)e.Attribute(name) == key)),
                    "Pop-Out needs a scrolling review between the header and the visible footer.");
                Check(document.Descendants().Any(e => e.Name.LocalName == "ControlTemplate" &&
                    (string?)e.Attribute("TargetType") == "TextBox" &&
                    e.Descendants().Any(child => (string?)child.Attribute(name) == "PART_ContentHost")),
                    "Sea Power needs an explicit content host to render text input.");
            }
            if (view == "Overlay")
            {
                Check(document.Descendants().Any(e => e.Name.LocalName == "TextBlock" &&
                    (string?)e.Attribute("Text") == "Bottleneck   Not implemented"),
                    "The overlay must disclose that bottleneck diagnosis is pending.");
                foreach (string lane in new[] { "Frame", "Main", "Render", "Gpu" })
                {
                    CheckColumn(lane + "Median", "1");
                    CheckColumn(lane + "Peak", "2");
                }
            }
            if (view == "Shell")
            {
                Check(!document.Descendants().Any(e => (string?)e.Attribute("TargetName") == "TitleButtons" &&
                    (string?)e.Attribute("Value") == "Collapsed"), "Locked views must still construct title buttons.");
                var slot = document.Descendants().Single(e => (string?)e.Attribute(name) == "TitleButtons");
                Check(slot.Name.LocalName == "ContentPresenter" && (string?)slot.Attribute("Grid.Column") == "1" &&
                    (string?)slot.Attribute("ContentTemplate") == "{TemplateBinding ButtonsTemplate}",
                    "The header needs a dedicated button presenter for AGI.");
                Check((string?)slot.Attribute("Margin") == "{TemplateBinding Padding}" &&
                    (string?)slot.Attribute("Height") == "26" && slot.Parent!.Attribute("Height") == null &&
                    (string?)document.Descendants().First(e => e.Name.LocalName == "RowDefinition").Attribute("Height") == "Auto",
                    "The indicator must reserve the floating host's resize band without clipping the title.");
            }
            if (view == "TitleButtons")
            {
                var close = document.Descendants().Single(e => (string?)e.Attribute(name) == "CloseButton");
                Check(close.Name.LocalName == "Button" && close.Parent?.Name.LocalName == "StackPanel" &&
                    (string?)close.Parent.Attribute("Orientation") == "Horizontal",
                    "The close button needs a shared row for optional title commands.");
                const float scale = 720f / 1080;
                float inset = WindowTransfer.TitleInset(CaptureView.Indicator, false);
                Check((string?)close.Attribute("Width") == "26" && (string?)close.Attribute("Height") == "26" &&
                    inset * scale >= 8 + 1,
                    "The floating X intersects the resize band at 720p.");
                Check(WindowTransfer.TitleInset(CaptureView.Indicator, true) == 0 &&
                    WindowTransfer.TitleInset(CaptureView.Panel, false) == 0 &&
                    WindowTransfer.TitleInset(CaptureView.Overlay, false) == 0, "Changed an unrelated title.");
            }
            if (view != "Panel") continue;
            Check((string?)labels["Identity"].Attribute("TextWrapping") == "Wrap",
                "The panel needs a wrapping identity and allocation warning.");
            var dialog = document.Descendants().Single(e => (string?)e.Attribute(name) == "ConfirmationDialog");
            var choices = dialog.Descendants().Where(e => e.Name.LocalName == "ContentControl").ToArray();
            Check((string?)dialog.Attribute("Visibility") == "Collapsed" &&
                (string?)choices[0].Attribute(name) == "Dismiss" && (string?)choices[1].Attribute(name) == "Confirm" &&
                (string?)choices[1].Attribute("Focusable") == "False" && (string?)labels["PromptDetail"].Attribute("TextWrapping") == "Wrap",
                "The prompt needs distinct refusal and deliberate confirmation.");
            foreach (string key in new[] { "Summary", "Frame", "CpuMain", "Draws", "Managed", "Marker" })
                CheckColumn(key, "1");
            foreach (string key in new[] { "Peak", "FrameSegment", "CpuRender", "Batches", "TotalUsed", "MarkerAge" })
                CheckColumn(key, "4");
            var buttons = document.Descendants().Where(e => e.Name.LocalName == "ContentControl" && e.Attribute("Tag") == null)
                .Select(b => b.Attribute(name)!.Value);
            Check(buttons.Order().SequenceEqual(Enum.GetNames<ViewCommand>().Skip(1).Take((int)ViewCommand.Discard).Order()), "Panel commands changed.");
        }
    }

    /// <summary>Replays both saved 110% layouts and exercises resize, drag, and native preference recovery.</summary>
    private static void CheckPanelBounds(ViewPlacement panel)
    {
        const float left = 492, top = 143, width = 578, title = ViewPlacement.TitleHeight;
        const float scaled = 1080 / 1.1f;
        // The Windows floating host accepted a 30-unit title-only resize.
        // Constrain its body while retaining the original size for the return.
        const float home = 830;
        Check(ViewPlacement.FloatingBody(home, 30) == 490 &&
            ViewPlacement.FloatingBody(home, 516) == 490 &&
            ViewPlacement.FloatingBody(home, 584.9f) == 558 &&
            ViewPlacement.FloatingBody(home, 950) == home &&
            ViewPlacement.FloatingBody(home, float.NaN) == home &&
            ViewPlacement.FloatingBody(620, 856) == 620,
            "Floating resize must preserve the fixed controls and the home size.");
        Check(ViewPlacement.PanelHeight(1080, top) == 830 && ViewPlacement.PanelHeight(scaled, top) == 812 &&
            ViewPlacement.PanelHeight(scaled, 53.3f / 1.1f) == 830, "Unexpected body height before or after a drag.");
        foreach (float height in new[] { 1080, scaled, 720, 600, 516, 480, 1080 })
        {
            float body = ViewPlacement.PanelHeight(height, top);
            var shown = ViewPlacement.Fit(left, top, 1920, height, width, body + title);
            Check(shown.X == left && shown.Y == (height >= 720 ? top : Math.Max(0, height - 516)),
                "Moved a fitting origin or lost the title when space ran out.");
            Check(body >= 490 && body <= 830 && (height < 516 || shown.Y + title + body <= height),
                "The header or fixed footer did not fit the viewport.");
        }
        float bottom = (top + title + ViewPlacement.PanelHeight(scaled, top)) * 1.1f;
        Check(Math.Abs(bottom - 1079.1f) < 0.01f && bottom - 15 * 1.1f < 1080,
            "The 110% panel or its bottom row is clipped.");
        Check(bottom - 15 * 1.1f > 1080 - 32 * 1.1f,
            "The screen-only fit no longer reproduces the obscured hit boxes.");
        CheckMissionFooter(panel);
        panel.Save(left, top);
        var native = panel.Resolve(1920, scaled, width, ViewPlacement.PanelHeight(scaled) + title);
        Check(native.X == left && native.Y == scaled - 856 && panel.Resolve(1920, 1080, width, 856) == (left, top),
            "Native layout adopted the managed height or overwrote a saved coordinate.");
        Check(ViewPlacement.Fit(480, 300, 800, 720, width, 516) == (222, 204) &&
            ViewPlacement.Fit(-80, -1, 500, 480, width, 516) == (0, 0), "Lost an edge on a smaller display.");
        Console.WriteLine($"  Managed 110% panel bottom {bottom:F1} px, footer bottom {bottom - 15 * 1.1f:F1} px.");
    }

    /// <summary>Replays the full-width mission row, its disappearance, and a lower drag at multiple scales.</summary>
    private static void CheckMissionFooter(ViewPlacement panel)
    {
        const float width = 578, title = ViewPlacement.TitleHeight;
        panel.Save(492, 143);
        foreach (var (pixels, scale) in new[] { (1080, 1f), (1080, 1.1f), (900, 1.1f * 900 / 1080), (1080, 1.1f) })
        {
            float h = pixels / scale, w = h * 16 / 9;
            foreach (float inset in new[] { 32f, 48f, 0f, 32f })
            {
                float edge = ViewPlacement.PanelBottom(h, 492, width, 0, w, h - inset, h);
                Check(inset == 0 ? edge == h : edge < h - inset, "Stale HUD boundary at a fixed viewport.");
                foreach (float y in new[] { 143f, 320f, h - 20 })
                {
                    float body = ViewPlacement.PanelHeight(edge, y);
                    var fit = ViewPlacement.Fit(492, y, w, edge, width, body + title);
                    float bottom = (fit.Y + body + title) * scale;
                    float hitBottom = bottom - 15 * scale;
                    Check(fit.X == 492 && (y + 516 > edge || fit.Y == y) && body >= 490 &&
                        bottom <= pixels - inset * scale + .01f && hitBottom < pixels - inset * scale,
                        "Footer hit boxes reach the mission row or a fitting title moved.");
                    if (y == 143 && inset == 32)
                        Console.WriteLine($"  Mission {pixels} at scale {scale:F3}, panel {bottom:F1}, row {hitBottom:F1}, HUD {(h - inset) * scale:F1} px.");
                }
            }
        }
        Check(ViewPlacement.PanelBottom(600, 200, width, 0, 200, 568, 600) == 600 &&
            ViewPlacement.PanelBottom(600, 200, width, 778, 800, 568, 600) == 600 &&
            ViewPlacement.PanelBottom(600, 200, width, 0, 800, 568, 600) < 568 &&
            panel.Resolve(1920, 1080, width, 856) == (492, 143), "Nonoverlapping HUD or saved origin changed.");
    }

    /// <summary>Verifies anchors, viewport clamping, preference migration, and bounded transfer waiting.</summary>
    private static void CheckPlacement()
    {
        var config = new BepInEx.Configuration.ConfigFile();
        var panel = new ViewPlacement(config, CaptureView.Panel);
        var overlay = new ViewPlacement(config, CaptureView.Overlay);
        var indicator = new ViewPlacement(config, CaptureView.Indicator);
        Check(panel.Resolve(1920, 1080, 540, 546) == (320, 55), "Panel moved.");
        CheckPanelBounds(panel);
        foreach (float width in new[] { 1280f, 1536f, 1920f, 2560f })
        {
            var a = indicator.Resolve(width, 720, 207, 58);
            var b = overlay.Resolve(width, 720, 282, 309);
            Check(a.X + 207 == width - 18 && b.X + 282 == width - 18, "Right edges drifted.");
            Check(a.Y >= 64 && b.Y > a.Y + 58 && b.X > 320 + 540, "Default displays overlap.");
        }

        overlay.Save(1400, 620);
        Check(overlay.Resolve(1280, 720, 282, 309) == (998, 411), "Saved position outside viewport.");
        overlay = new ViewPlacement(config, CaptureView.Overlay);
        Check(overlay.Resolve(1920, 1080, 282, 309) == (1400, 620), "Clamping overwrote a saved position.");
        overlay.Reset();
        Check(overlay.Resolve(1920, 1080, 282, 309) == (1620, 154), "Reset lost right anchor.");
        Check(overlay.Resolve(200, 200, 282, 309) == (0, 0), "Oversized display lost its header.");

        overlay.Save(18, 86);
        indicator.Save(18, 16);
        Check(new ViewPlacement(config, CaptureView.Overlay).Resolve(1920, 1080, 282, 309) == (1620, 154) &&
              new ViewPlacement(config, CaptureView.Indicator).Resolve(1920, 1080, 207, 58) == (1695, 84),
            "Previous preview defaults covered Formation Manager.");
        indicator.Save(18, 90);
        Check(new ViewPlacement(config, CaptureView.Indicator).Resolve(1920, 1080, 207, 58) == (18, 90),
            "Custom placement near the old default was lost.");
    }

    public const string Version = "0.9.0";
    public sealed record Report(bool StartupComplete, bool ReportOpen);
    private static bool reportOpen, starting;
    private static int gateReads;

    /// <summary>Counts actual plugin requests for startup and report state.</summary>
    public static Report GetUiState()
    {
        gateReads++;
        return new Report(!starting, reportOpen);
    }

    private enum EndSample
    {
        Capture, Phases, BetweenUpdates, NoSampledRelease, Unfocused, Editing, Starting, Report, Prompt,
        ModifiersHeld, MissingCtrl, MissingShift, ShiftLast, ConflictingLetters
    }

    /// <summary>Replays the original Windows sequence with saved keys and checks its clean-profile equivalent.</summary>
    private static void CheckPhaseShortcut(EndSample sample, bool legacy = true)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var plugin = new Plugin(_ => null);
        if (legacy)
        {
            plugin.Config.Bind("Controls", "PanelFunctionKey", "H", "");
            plugin.Config.Bind("Controls", "BeginPhaseKey", "B", "");
            plugin.Config.Bind("Controls", "EndPhaseKey", "E", "");
            plugin.Config.Bind("Controls", "BookmarkKey", "M", "");
        }
        var mark = legacy ? Key.M : Key.V;
        var end = legacy ? Key.E : Key.Quote;
        Action Bind(string name) => typeof(Plugin).GetMethod(name, flags)!.CreateDelegate<Action>(plugin);
        var tick = Bind("LateUpdate");
        var keyboard = Keyboard.current;
        var domain = Sounding.AppDomain.CurrentDomain;
        var previous = (domain.KeelType, keyboard.Pressed, Application.Focused, reportOpen, starting, gateReads);
        void Press(Key key, bool sampleRelease = true)
        {
            keyboard.Pressed = legacy ? new(true, true, key) : new(false, false, key, Key.Backslash);
            tick();
            keyboard.Pressed = default;
            if (sampleRelease) tick();
        }
        void Click(ViewCommand command, Guid target)
        {
            NativeWindows.Last!.Click(command, target);
            tick();
        }

        try
        {
            domain.KeelType = typeof(PanelFixture);
            Application.Focused = true;
            keyboard.Pressed = default;
            reportOpen = starting = false;
            Bind("OnEnable")();
            tick();
            var session = ((StartupSession)typeof(Plugin).GetField("session", flags)!.GetValue(plugin)!).Captures;
            session.StartCapture(RecordingMode.Continuous);
            Press(Key.H);
            var windows = NativeWindows.Last!;
            var id = session.CaptureId!.Value;
            var history = session.History!;
            Press(legacy ? Key.B : Key.Semicolon);
            Press(mark);
            if (sample == EndSample.Phases) Click(ViewCommand.PhasesTab, id);
            Check(windows.panel?.Target == id && windows.PaintedPhase == (sample == EndSample.Phases ? "P0001" : null),
                $"Unexpected panel binding before End for {sample}.");
            Press(mark, sampleRelease: sample is not (EndSample.NoSampledRelease or EndSample.ModifiersHeld));
            Check(history.Phases.Active?.Start.Id == "P0001" && history.Bookmarks.Count == 3 &&
                history.Bookmarks.Newest.Reference == "M0003", $"Lost a command before End for {sample}.");
            if (sample == EndSample.Prompt)
            {
                Click(ViewCommand.Cancel, id);
                Check(windows.panel!.ConfirmationId != Guid.Empty, "Cancel did not open a prompt.");
                var token = windows.panel.ConfirmationId;
                keyboard.Pressed = new(false, false, Key.Slash, Key.U);
                tick();
                keyboard.Pressed = default;
                tick();
                Check(session.IsSampling && windows.panel.ConfirmationId == token,
                    "Stop bypassed the Cancel prompt.");
            }

            // Count only the polls around E. Opening or dismissing a prompt has its own gate read.
            int before = gateReads;
            if (sample == EndSample.ModifiersHeld)
            {
                keyboard.Pressed = new(true, true);
                tick();
            }
            Application.Focused = sample != EndSample.Unfocused;
            windows.Editing = sample == EndSample.Editing;
            starting = sample == EndSample.Starting;
            reportOpen = sample == EndSample.Report;
            keyboard.Pressed = sample switch
            {
                EndSample.MissingCtrl => new(false, true, end),
                EndSample.MissingShift or EndSample.ShiftLast => new(true, false, end),
                EndSample.ConflictingLetters => new(true, true, mark, end),
                _ => legacy ? new(true, true, end) : new(false, false, end, Key.Backslash)
            };
            // A chord pressed and released between updates has no down sample.
            if (sample != EndSample.BetweenUpdates) tick();
            Application.Focused = true;
            windows.Editing = starting = reportOpen = false;
            // Completing a partial chord can create an edge. Dropping a conflicting letter cannot.
            if (sample is EndSample.ShiftLast or EndSample.ConflictingLetters)
            {
                Check(gateReads == before, $"Incomplete or conflicting shortcut reached Keel for {sample}.");
                keyboard.Pressed = new(true, true, end);
            }
            if (sample != EndSample.BetweenUpdates) tick();
            keyboard.Pressed = default;
            tick();
            bool accepted = sample is EndSample.Capture or EndSample.Phases or EndSample.ModifiersHeld or EndSample.ShiftLast;
            bool reachesKeel = accepted || sample is EndSample.Starting or EndSample.Report;
            int reads = gateReads - before;
            Check(reads == (reachesKeel ? 1 : 0), $"Unexpected Keel reads around End for {sample}: {reads}.");
            if (sample == EndSample.Prompt) Click(ViewCommand.Dismiss, windows.panel!.ConfirmationId);

            var phase = history.Phases[0];
            Check(phase.Start.Id == "P0001" && phase.Start.Marker.Reference == "M0001" &&
                phase.State == (accepted ? PhaseState.Completed : PhaseState.Active) &&
                phase.End?.Reference == (accepted ? "M0004" : null) && history.Bookmarks.Count == (accepted ? 4 : 3) &&
                windows.panel!.Text("Message") == (accepted ? "Ended P0001." : "Bookmark added."),
                $"Unexpected phase boundary after {sample}.");
            Press(mark);
            Click(ViewCommand.Stop, id);
            Check(session.Frozen?.LastSegment.CaptureId == id && history.Phases.Count == 1 &&
                phase.State == (accepted ? PhaseState.Completed : PhaseState.Truncated) &&
                phase.Cutoff == (accepted ? null : CaptureCompletion.Stopped) &&
                history.Bookmarks.Newest.Label == (accepted ? "Bookmark 0005" : "Bookmark 0004"),
                $"The next bookmark or Stop changed the End outcome for {sample}.");
            Console.WriteLine($"  End {sample}, Keel reads {reads}, P0001 {phase.State}, End {phase.End?.Reference ?? "absent"}, " +
                $"last bookmark {history.Bookmarks.Newest.Reference}.");
        }
        finally
        {
            Bind("OnDisable")();
            (domain.KeelType, keyboard.Pressed, Application.Focused, reportOpen, starting, gateReads) = previous;
        }
    }

    private delegate bool ReadKey(out ViewCommand action);

    /// <summary>Checks fresh, upgraded, disabled, and conflicting profiles without rewriting any saved key.</summary>
    private static void CheckShortcutProfiles()
    {
        var names = new[] { "PanelFunctionKey", "ArmFunctionKey", "BookmarkKey", "BeginPhaseKey",
            "EndPhaseKey", "StopKey", "DiscardKey" };
        var commands = new[] { ViewCommand.Panel, ViewCommand.Arm, ViewCommand.Mark, ViewCommand.BeginPhase,
            ViewCommand.EndPhase, ViewCommand.Stop, ViewCommand.Discard };
        var defaults = new[] { Key.H, Key.U, Key.V, Key.Semicolon, Key.Quote, Key.U, Key.V };
        var previousDefaults = new[] { Key.H, Key.U, Key.V, Key.Semicolon, Key.Quote, Key.Slash, Key.Backslash };
        var old = new[] { Key.F9, Key.F8, Key.M, Key.B, Key.E, Key.S, Key.D };
        var keyboard = Keyboard.current;
        var previous = keyboard.Pressed;
        try
        {
            CheckProfile(Array.Empty<string>(), defaults, 0);
            CheckProfile(defaults.Select((key, i) => (i < 5 ? "backslash+" : "slash+") + key).ToArray(), defaults, 0);
            CheckProfile(previousDefaults.Select(key => key.ToString()).ToArray(), previousDefaults, 7);
            CheckProfile(new[] { "Backslash+H", "h", "None", "Slash+1", "Slash+", "Slash+Backslash", "Ctrl+U" },
                new[] { Key.H, Key.H, Key.None, Key.None, Key.None, Key.None, Key.None }, 5);
            CheckProfile(new[] { "9", "8", "m", "B", "e", "S", "D" }, old, 7);
            CheckProfile(new[] { "12", "3", "None", "z", "Y", "", "F6" },
                new[] { Key.F12, Key.F3, Key.None, Key.Z, Key.Y, Key.None, Key.F6 }, 5);
            var config = new BepInEx.Configuration.ConfigFile();
            config.Bind("Controls", "DiscardKey", "backslash+h", "");
            var warnings = new List<string>();
            var conflict = new ShortcutBindings(config, warnings.Add);
            keyboard.Pressed = new(false, false, Key.H, Key.Backslash);
            conflict.Read(keyboard, out bool blocked);
            Check(blocked && warnings.Count == 2 && conflict.Hint(ViewCommand.Panel) == "Key conflict",
                "A duplicate binding could discard or toggle.");
            foreach (var invalid in new[] { "1", "0", "None", "", "Ctrl+B", "é", "F13", "LeftAlt", "A,B" })
                Check(ShortcutBindings.Parse(invalid) == Key.None, $"Accepted {invalid}.");
            Console.WriteLine("  Seven fresh shortcuts, saved numeric keys, overrides, warnings, and conflicts.");
        }
        finally { keyboard.Pressed = previous; }

        void CheckProfile(string[] saved, Key[] expected, int warnings)
        {
            var config = new BepInEx.Configuration.ConfigFile();
            for (int i = 0; i < saved.Length; i++) config.Bind("Controls", names[i], saved[i], "");
            var messages = new List<string>();
            var keys = new ShortcutBindings(config, messages.Add);
            Check(messages.Count == warnings, "Unexpected overlap warnings.");
            for (int i = 0; i < commands.Length; i++)
            {
                var key = expected[i];
                var action = commands[i];
                bool pair = saved.Length == 0 || saved[i].Contains('+');
                var prefix = i < 5 ? Key.Backslash : Key.Slash;
                Check(keys.Hint(action) == (key == Key.None ? "Shortcut off" : (pair ? prefix + "+" : "Ctrl+Shift+") + key),
                    $"Mismatched hint for {action}.");
                if (i < saved.Length)
                    Check(config.Bind("Controls", names[i], "", "").Value == saved[i], "Changed a saved binding.");
                keyboard.Pressed = pair ? new(false, false, key, prefix) : new(true, true, key);
                Check(keys.Read(keyboard, out bool duplicate) == (key == Key.None ? ViewCommand.None : action) &&
                    !duplicate, $"Unexpected assignment for {action}.");
                if (key == Key.None) continue;
                foreach (var extra in new[] { Key.LeftAlt, Key.RightAlt, Key.LeftMeta, Key.RightMeta })
                {
                    keyboard.Pressed = pair ? new(false, false, key, prefix, extra) : new(true, true, key, extra);
                    keys.Read(keyboard, out bool blocked);
                    Check(blocked, "An extra modifier dispatched a shortcut.");
                }
                if (!pair) continue;
                keyboard.Pressed = new(true, true, key, prefix);
                keys.Read(keyboard, out bool mixed);
                Check(mixed, "Mixed modifiers bypassed the conflict latch.");
                foreach (var input in new Keyboard.Keys[] { new(false, false, key),
                    new(false, false, key, Key.RightAlt), new(false, false, prefix) })
                {
                    keyboard.Pressed = input;
                    Check(keys.Read(keyboard, out _) == ViewCommand.None, $"A subset or right Alt invoked {action}.");
                }
            }
            if (saved.Length != 0) return;
            foreach (var key in old.Concat(new[] { Key.K, Key.P, Key.G }))
            {
                keyboard.Pressed = new(false, false, key, Key.Backslash);
                Check(keys.Read(keyboard, out _) == ViewCommand.None, "A game or mod chord reached Sounding.");
            }
            foreach (var key in previousDefaults)
            {
                keyboard.Pressed = new(true, true, key);
                Check(keys.Read(keyboard, out _) == ViewCommand.None, "A previous default reached a fresh profile.");
            }
            foreach (var input in new Keyboard.Keys[] { new(false, false, Key.U, Key.Slash, Key.Backslash),
                new(false, false, Key.U, Key.V, Key.Backslash), new(true, false, Key.V, Key.Slash),
                new(false, true, Key.V, Key.Backslash) })
            {
                var gate = new ShortcutGate();
                keyboard.Pressed = input;
                var chord = keys.Read(keyboard, out bool conflict);
                Check(conflict && !gate.Press(chord, conflict, true, false), "An ambiguous pair dispatched.");
                keyboard.Pressed = new(false, false, Key.V, Key.Backslash);
                chord = keys.Read(keyboard, out conflict);
                Check(!gate.Press(chord, conflict, true, false), "A modifier release bypassed the latch.");
                gate.Press(ViewCommand.None, false, true, false);
                Check(gate.Press(chord, conflict, true, false) && !gate.Press(chord, conflict, true, false),
                    "A new eligible pair did not dispatch exactly once.");
            }
        }
    }

    /// <summary>Exercises configured, disabled, and conflicting phase keys through plugin input.</summary>
    private static void ConfiguredShortcuts()
    {
        var keyboard = Keyboard.current;
        var domain = Sounding.AppDomain.CurrentDomain;
        var previous = domain.KeelType;
        domain.KeelType = typeof(PanelFixture);
        try
        {
            CheckBindings("z", "None", Key.A + 25, ViewCommand.BeginPhase);
            CheckBindings("", "Y", Key.A + 24, ViewCommand.EndPhase);
            CheckBindings("B", "b", Key.B, ViewCommand.None);
        }
        finally
        {
            keyboard.HeldKey = Key.U;
            keyboard.ShortcutHeld = false;
            domain.KeelType = previous;
        }

        void CheckBindings(string begin, string end, Key key, ViewCommand expected)
        {
            var plugin = new Plugin(_ => null);
            plugin.Config.Bind("Controls", "BeginPhaseKey", begin, "");
            plugin.Config.Bind("Controls", "EndPhaseKey", end, "");
            MethodInfo Method(string name) => typeof(Plugin).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!;
            Method("OnEnable").Invoke(plugin, null);
            try
            {
                Method("LateUpdate").Invoke(plugin, null);
                var read = Method("ReadShortcut").CreateDelegate<ReadKey>(plugin);
                bool Press(Key letter, ViewCommand command)
                {
                    keyboard.ShortcutHeld = false;
                    read(out _);
                    keyboard.HeldKey = letter;
                    keyboard.Pressed = letter == Key.V ? new(false, false, letter, Key.Backslash) : new(true, true, letter);
                    bool pressed = read(out var actual);
                    return (command == ViewCommand.None ? !pressed : pressed && actual == command) && !read(out _);
                }
                Check(Press(Key.B, ViewCommand.None) && Press(Key.E, ViewCommand.None) &&
                    Press(key, expected) && Press(Key.V, ViewCommand.Mark), "Rebound, disabled, or duplicated keys leaked.");
            }
            finally
            {
                keyboard.ShortcutHeld = false;
                Method("OnDisable").Invoke(plugin, null);
            }
        }
    }

    /// <summary>Checks focused input and report ownership against the plugin callbacks.</summary>
    private static void CheckInput()
    {
        var plugin = new Plugin(_ => null);
        Action Message(string name) => typeof(Plugin)
            .GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.CreateDelegate<Action>(plugin);
        var tick = Message("LateUpdate");
        var keyboard = Keyboard.current;
        var domain = Sounding.AppDomain.CurrentDomain;
        var previous = domain.KeelType;
        domain.KeelType = typeof(PanelFixture);
        keyboard.HeldKey = Key.H;
        Message("OnEnable")();
        void Press()
        {
            keyboard.ShortcutHeld = false;
            tick();
            keyboard.ShortcutHeld = true;
            tick();
        }
        reportOpen = true;
        Press();
        Check(NativeWindows.Last == null, "Keel had the input.");
        reportOpen = false;
        Application.Focused = false;
        Press();
        Application.Focused = true;
        tick();
        Check(NativeWindows.Last == null, "Refocusing while held opened the panel.");
        Press();
        tick();
        var windows = NativeWindows.Last;
        Check(windows != null, "Panel shortcut failed.");
        keyboard.ShortcutHeld = false;
        reportOpen = true;
        windows!.Click(ViewCommand.Panel, Guid.Empty);
        tick();
        Check(NativeWindows.Last == windows, "A panel click bypassed Keel.");
        reportOpen = false;
        Application.Focused = false;
        windows.Click(ViewCommand.Panel, Guid.Empty);
        tick();
        Application.Focused = true;
        tick();
        Check(NativeWindows.Last == windows, "A queued background click closed the panel or replayed on focus.");
        CheckFloatingDispatch(windows, tick);
        keyboard.HeldKey = Key.V;
        windows.Click(ViewCommand.Panel, Guid.Empty);
        keyboard.ShortcutHeld = true;
        tick();
        Check(NativeWindows.Last == windows, "A queued click overrode a simultaneous shortcut.");
        keyboard.ShortcutHeld = false;
        tick();
        keyboard.HeldKey = Key.H;
        windows.Editing = true;
        keyboard.ShortcutHeld = true;
        tick();
        Check(NativeWindows.Last == windows, "A shortcut bypassed an editor.");
        windows.Editing = false;
        keyboard.ShortcutHeld = false;
        tick();
        windows.Click(ViewCommand.Panel, Guid.Empty);
        windows.Click(ViewCommand.Budget, Guid.Empty);
        tick();
        Check(NativeWindows.Last == null, "The second click displaced Hide or the hidden idle host was retained.");
        Message("OnDisable")();
        domain.KeelType = previous;
        keyboard.HeldKey = Key.U;
    }

    /// <summary>Counts dispatches from the same floating attachment while the Unity window is unfocused.</summary>
    private static void CheckFloatingDispatch(NativeWindows windows, Action tick)
    {
        var panel = windows.panel!;
        int before = gateReads;
        Application.Focused = false;
        panel.FloatingFocus = 41;
        windows.Click(ViewCommand.Panel, Guid.Empty);
        tick();
        windows.Click(ViewCommand.Arm, Guid.Empty);
        panel.FloatingFocus = 42;
        tick();
        windows.Click(ViewCommand.Arm, Guid.Empty);
        panel.FloatingFocus = 0;
        tick();
        Check(gateReads == before, "Wrong window, lost focus, or an unrelated command reached Keel.");
        panel.FloatingFocus = 41;
        reportOpen = true;
        windows.Click(ViewCommand.Arm, Guid.Empty);
        tick();
        tick();
        Check(gateReads == before + 1 && panel.Target == Guid.Empty, "The report did not gate one floating click.");
        panel.FloatingFocus = 0;
        reportOpen = false;
        Application.Focused = true;
    }

    /// <summary>Replays panel controls, selection, and export while checking recording and view identity.</summary>
    private static void CheckControls(string root)
    {
        long now = 0;
        CaptureSampling source = null!;
        using var startup = new StartupSession(() => { }, new SessionClock(() => now, 1000, DateTimeOffset.UnixEpoch),
            s => source = s);
        var session = startup.Captures;
        WaitCallback? work = null;
        var panel = new CapturePanel(new CaptureWriter(enqueue: callback => { work = callback; return true; }));
        void Click(ViewCommand command) => panel.Apply(command, panel.Target, startup, StartupGate.Ready, root);
        Click(ViewCommand.Panel);
        panel.Refresh(session);
        Check(session.ManualMode == RecordingMode.FreezeOnHitch, "Unexpected Manual default.");
        Click(ViewCommand.Mode);
        Click(ViewCommand.Arm);
        Click(ViewCommand.Mode);
        Check(session.Mode == RecordingMode.Continuous && session.ManualMode == session.Mode,
            "Mode selection changed while armed.");
        now += 250;
        panel.Refresh(session);
        var old = panel.Target;
        Click(ViewCommand.Overlay);
        Click(ViewCommand.Place);
        Click(ViewCommand.Mark);
        Click(ViewCommand.CloseIndicator);
        Click(ViewCommand.CloseIndicator);
        Check(!panel.Views.ShowIndicator(session) && session.IsSampling, "Indicator close stopped recording.");
        Click(ViewCommand.ClosePanel);
        now += 250;
        Check(panel.Refresh(session) == CaptureView.Overlay, "A hidden indicator was refreshed.");
        Click(ViewCommand.Panel);
        now += 250;
        Check(panel.Refresh(session) == (CaptureView.Panel | CaptureView.Overlay) && panel.Target == old,
            "Reopening the panel restored the indicator or changed the recording.");
        Click(ViewCommand.Indicator);
        now += 250;
        Check((panel.Refresh(session) & CaptureView.Indicator) != 0 && session.IsSampling,
            "The panel did not restore the indicator during recording.");
        Click(ViewCommand.Place);
        Click(ViewCommand.ClosePanel);
        Click(ViewCommand.ClosePanel);
        Check(!panel.Placing && panel.Views.OverlayVisible && session.IsSampling, "Hiding stopped capture.");
        Click(ViewCommand.CloseOverlay);
        Click(ViewCommand.CloseOverlay);
        Check(!panel.Visible && panel.Views.ShowIndicator(session), "Overlay close affected another view.");
        source.SampleFrame(now, now += 31);
        source.SampleFrame(now, now += 10);
        source.SampleFrame(now, now += 16);
        Click(ViewCommand.Panel);
        Click(ViewCommand.Freeze);
        Check(session.State == CaptureState.Tail, "Freeze did not start a tail.");
        Click(ViewCommand.Stop);
        now += 250;
        panel.Refresh(session);
        long? Selected() => panel.Views.Selected(session)?.Number;
        Check(Selected() == 3 && session.Frozen!.Markers.Count >= 4, "Default review or visibility markers missing.");
        Click(ViewCommand.Overlay);
        Click(ViewCommand.Place);
        panel.LeaveMission(session);
        Check(!panel.Visible && !panel.Placing && Selected() == 3 && session.State == CaptureState.Frozen,
            "Mission exit covered the menu or released the selected capture.");
        Click(ViewCommand.Panel);
        Click(ViewCommand.Worst);
        Check(Selected() == 1, "Lost the slowest frame.");
        Click(ViewCommand.Next);
        Click(ViewCommand.Export);
        Click(ViewCommand.ClosePanel);
        Click(ViewCommand.Panel);
        now += 250;
        panel.Refresh(session);
        Click(ViewCommand.Discard);
        Click(ViewCommand.Finish);
        Check(Selected() == 2 && session.State == CaptureState.Writing, "Writer ownership or selection lost.");
        work!(null);
        now += 250;
        panel.Refresh(session);
        Check(panel.Message.StartsWith("Saved to ") && session.State == CaptureState.Frozen && Selected() == 2,
            "Publication failed. " + panel.Message);
        Click(ViewCommand.Finish);
        now += 250;
        panel.Refresh(session);
        Click(ViewCommand.Arm);
        panel.Apply(ViewCommand.Cancel, old, startup, StartupGate.Ready, root);
        Check(session.IsSampling && Selected() == null, "Stale command reached the new capture.");
        now += 250;
        panel.Refresh(session);
        panel.Apply(ViewCommand.CloseIndicator, old, startup, StartupGate.Ready, root);
        Check(panel.Views.ShowIndicator(session), "Stale close hid a new indicator.");
        Click(ViewCommand.CloseIndicator);
        Click(ViewCommand.Cancel);
        panel.Apply(ViewCommand.Confirm, panel.ConfirmationId, startup, StartupGate.Ready, root);
        now += 250;
        panel.Refresh(session);
        Check(session.ManualMode == RecordingMode.Continuous, "Cancel reset the selected mode.");
        Click(ViewCommand.Mode);
        Click(ViewCommand.Arm);
        Check(session.Mode == RecordingMode.FreezeOnHitch, "Could not restore freeze-on-hitch.");
        now += 250;
        panel.Refresh(session);
        Check(panel.Views.ShowIndicator(session) && panel.Target != panel.Views.HiddenIndicator,
            "New recording inherited a dismissed indicator.");
        Click(ViewCommand.Cancel);
        panel.Apply(ViewCommand.Confirm, panel.ConfirmationId, startup, StartupGate.Ready, root);
        Check(session.State == CaptureState.Idle, "Cancel did not return to idle.");
    }

    /// <summary>Checks prompt identity, eligibility changes, and delayed responses to destructive actions.</summary>
    private static void Confirmations(string root)
    {
        long now = 0;
        using var startup = new StartupSession(() => { }, new SessionClock(() => now, 1000, DateTimeOffset.UnixEpoch),
            reserve: new SessionAllocator(root).Reserve);
        var session = startup.Captures;
        var panel = new CapturePanel();
        void Click(ViewCommand action) => panel.Apply(action, action is ViewCommand.Confirm or ViewCommand.Dismiss
            ? panel.ConfirmationId : CapturePanel.Identity(session), startup, StartupGate.Ready, root);
        Click(ViewCommand.Panel);
        Click(ViewCommand.Arm);
        now += 12500;
        panel.Refresh(session);
        Click(ViewCommand.Cancel);
        string warning = panel.Warning(session);
        Check(panel.Confirmation == ViewCommand.Cancel && warning.Contains(session.CaptureRef!) &&
            warning.Contains(12.5.ToString("0.0") + " s") && warning.Contains("Checkpoints") &&
            warning.Contains("unsaved") && warning.Contains("no export"), "Incomplete active recording warning.");
        Click(ViewCommand.Cancel);
        Click(ViewCommand.Dismiss);
        Check(session.IsSampling && panel.Confirmation == ViewCommand.None, "Refusal canceled the recording.");
        Click(ViewCommand.Cancel);
        Click(ViewCommand.ClosePanel);
        Click(ViewCommand.Panel);
        Check(session.IsSampling && panel.Confirmation == ViewCommand.None, "Hiding the prompt confirmed or preserved it.");
        Click(ViewCommand.Cancel);
        session.Freeze();
        Click(ViewCommand.Confirm);
        Check(session.State == CaptureState.Tail && panel.Confirmation == ViewCommand.None,
            "An Armed prompt canceled the tail.");
        Click(ViewCommand.Cancel);
        now += 2000;
        Click(ViewCommand.Confirm);
        Check(session.State == CaptureState.Frozen, "Confirmation at the deadline lost the frozen capture.");
        Click(ViewCommand.Discard);
        using (session.BeginExport(session.CaptureId!.Value)) { }
        Click(ViewCommand.Confirm);
        Check(session.State == CaptureState.Frozen, "A confirmation survived a writer transition.");
        var writer = new CaptureWriter();
        var target = session.CaptureId!.Value;
        string block = Path.Combine(root, "blocked");
        File.WriteAllText(block, "occupied");
        Throws<IOException>(() => writer.ExportAsync(session, target, block, "Test").GetAwaiter().GetResult());
        Click(ViewCommand.Discard);
        Check(panel.Warning(session).Contains("Export failed"), "Lost failed publication status.");
        Click(ViewCommand.Dismiss);
        var archive = writer.ExportAsync(session, target, root, "Test").GetAwaiter().GetResult();
        var saved = File.ReadAllBytes(archive);
        Click(ViewCommand.ClosePanel);
        panel.RequestDiscard(session);
        Check(session.State == CaptureState.Frozen && panel.Visible && panel.Confirmation == ViewCommand.Discard &&
            panel.Warning(session).Contains("saved export will remain"), "Saved shortcut bypassed confirmation.");
        Click(ViewCommand.Dismiss);
        Click(ViewCommand.Discard);
        Check(session.State == CaptureState.Frozen && panel.Confirmation == ViewCommand.Discard, "Saved button released directly.");
        Click(ViewCommand.Confirm);
        Check(session.State == CaptureState.Idle && saved.Length > 0 && File.ReadAllBytes(archive).SequenceEqual(saved) &&
            CaptureReader.Validate(archive) == RecordingValidity.Valid, "Discard changed the saved ZIP.");
        Click(ViewCommand.Arm);
        Click(ViewCommand.Cancel);
        session.Cancel();
        session.StartCapture();
        Click(ViewCommand.Confirm);
        Check(session.IsSampling && panel.Confirmation == ViewCommand.None, "A stale confirmation canceled the replacement.");
        Click(ViewCommand.Cancel);
        session.Stop();
        panel.Refresh(session);
        Check(panel.Confirmation == ViewCommand.None, "A prompt survived a recorder transition.");
        Console.WriteLine("  Refusal, stale prompts, the Tail cutoff, writer transitions, and saved and failed publication.");
    }
}
