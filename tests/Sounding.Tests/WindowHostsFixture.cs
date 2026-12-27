// Sounding · Window host selection fixture
//
// Purpose
//   Reproduce a stale registered pause host and repeated transfers without loading Noesis.
// Responsibilities
//   Check host identity, menu precedence, detached views, binding reuse, and the number of Unity searches.

using Noesis;
using SeapowerUI;
using Sounding;
using static WriterFixture;

internal static class WindowHostsFixture
{
    /// <summary>Requires one search per resume and none while the same host or grid remains loaded.</summary>
    internal static void Run()
    {
        CheckTransfers();
        var manager = WindowHostManager.Instance;
        var menu = new Grid();
        var mission = new MainGameView();
        var host = new WindowHost { AssociatedObject = mission };
        var pause = new WindowHost { AssociatedObject = new Grid() };
        var inactive = new MainGameView();
        inactive.Behaviors.Add(new WindowHost { AssociatedObject = inactive });
        mission.Behaviors.Add(new WindowHost());
        mission.Behaviors.Add(host);
        UnityEngine.Object.Views = [new(menu), new(inactive) { isActiveAndEnabled = false }, new(mission)];
        UnityEngine.Object.Searches = 0;
        try
        {
            manager.CurrentHost = host;
            Check(WindowHosts.Resolve(null, null).Host == host, "Missed the first mission host.");
            manager.CurrentHost = pause;
            for (int cycle = 1; cycle <= 2; cycle++)
            {
                pause.AssociatedObject!.IsLoaded = true;
                Check(WindowHosts.Resolve(host, null).Host == pause, "A mission window covered Pause.");
                pause.AssociatedObject.IsLoaded = false;
                var resumed = WindowHosts.Resolve(pause, null);
                Check(resumed.Host == host && resumed.Menu == null && manager.CurrentHost == pause,
                    "Resume lost the existing host or changed the game registration.");
                for (int i = 0; i < 1000; i++)
                    Check(WindowHosts.Resolve(host, null).Host == host, "Lost the resumed host.");
                Check(UnityEngine.Object.Searches == cycle, "Repeated the Unity search on a stable host.");
            }
            mission.IsLoaded = false;
            var fallback = WindowHosts.Resolve(host, null);
            Check(fallback.Host == null && fallback.Menu == menu, "Reused an unloaded or inactive mission.");
            Check(WindowHosts.Resolve(null, menu).Menu == menu && UnityEngine.Object.Searches == 3,
                "Searched for a replacement while the fallback was still loaded.");
            menu.IsLoaded = false;
            Check(WindowHosts.Resolve(null, menu) == (null, null) && UnityEngine.Object.Searches == 4,
                "Kept a stale menu instead of deferring the paint.");
        }
        finally
        {
            manager.CurrentHost = null;
            UnityEngine.Object.Views = [];
        }
    }

    /// <summary>Replays two three-item transfers and returns against the production presenter binding.</summary>
    private static void CheckTransfers()
    {
        long now = 0;
        using var session = new CaptureSession(new SessionClock(() => now, 1000, DateTimeOffset.UnixEpoch));
        session.StartCapture();
        var id = session.CaptureId!.Value;
        var panel = new CapturePanel();
        panel.Views.PanelVisible = panel.Views.OverlayVisible = true;
        var home = new List<object>();
        var away = new List<object>();
        HostItem[] items = [new SoundingPanel(new Surface(), panel, home), new SoundingOverlay(new Surface(), panel, home),
            new SoundingIndicator(new Surface(), panel, home)];
        home.AddRange(items);
        foreach (var item in items) Check(item.Window == item.Current.Window && item.Current.Home, "Lost the initial binding.");

        for (int cycle = 0; cycle < 2; cycle++)
        {
            foreach (var item in items) Move(item, home, away);
            foreach (var item in items.Reverse()) Move(item, away, home);
        }
        foreach (var item in items)
        {
            Check(item.Current.Bindings == 4, "Duplicate or missing replacement visual.");
            item.Current.Retired = item.Current.Detached = true;
            Check(item.Window == null && item.Current.Bindings == 4, "A late binding revived a closed item.");
        }
        Check(session.CaptureId == id && session.IsSampling, "Retiring a window ended recording.");
        Console.WriteLine("  One recording, two transfers and returns per view, 12 replacement visuals, 12,000 stable binding reads.");

        void Move(HostItem item, List<object> source, List<object> destination)
        {
            now += 250;
            Check(panel.Refresh(session) == (CaptureView.Panel | CaptureView.Overlay | CaptureView.Indicator) &&
                panel.Target == id && session.IsSampling, "A transfer interrupted the recording.");
            var old = item.Current;
            Check(source.Remove(item) && !destination.Contains(item), "The source did not own exactly one entry.");
            old.Detached = true;
            destination.Add(item);
            var window = item.Window;
            Check(window != null && old.Retired && window != old.Window && item.Current.Model == panel &&
                item.Current.Home == (destination == home), "The destination reused a stale visual or lost the model.");
            for (int i = 0; i < 1000; i++)
                Check(item.Window == window, "A stable presenter created another visual.");
            Check(home.Count + away.Count == 3 && home.Concat(away).Distinct().Count() == 3, "Lost or duplicated an item.");
        }
    }
}

namespace Sounding
{
    // The host item and its Window getter are production code. Only the visual is simulated.
    internal sealed partial class Surface
    {
        internal Window Window { get; } = new();
        internal bool Detached, Retired, Home;
        internal int Bindings;
        internal CapturePanel? Model;

        /// <summary>Counts visual replacements without constructing native controls.</summary>
        internal Surface Rebind(CapturePanel model)
        {
            Check(Detached && !Retired, "Unexpected rebind.");
            Retired = true;
            return new Surface { Model = model, Bindings = Bindings + 1 };
        }

        /// <summary>Records which host requested the live visual.</summary>
        internal void PreparePresentation(bool home) => Home = home;
    }
}

internal sealed class NoesisView(FrameworkElement root)
{
    internal FrameworkElement Content => root;
    internal bool isActiveAndEnabled { get; init; } = true;
}

namespace UnityEngine
{
    internal enum FindObjectsSortMode { None }
    internal static class Object
    {
        internal static NoesisView[] Views = [];
        internal static int Searches;

        /// <summary>Counts each scene query and supplies the active and inactive fixture roots.</summary>
        internal static T[] FindObjectsByType<T>(FindObjectsSortMode mode)
        {
            Searches++;
            return (T[])(object)Views;
        }
    }
}

namespace Noesis
{
    internal class DependencyObject { }
    internal partial class FrameworkElement : DependencyObject
    {
        internal bool IsLoaded { get; set; } = true;
    }
    internal sealed class Grid : FrameworkElement { }

    internal static class VisualTreeHelper
    {
        /// <summary>The fixture places its grid directly at the view root.</summary>
        internal static int GetChildrenCount(DependencyObject item) => 0;
        /// <summary>Rejects attempts to descend into an empty tree.</summary>
        internal static DependencyObject GetChild(DependencyObject item, int index) => throw new InvalidOperationException();
    }
}

namespace Noesis.Interactivity
{
    internal static class Interaction
    {
        /// <summary>Lists the behaviors already attached to the simulated game view.</summary>
        internal static List<WindowHost> GetBehaviors(MainGameView view) => view.Behaviors;
    }
}

namespace SeapowerUI
{
    internal sealed class Window : FrameworkElement { }
    internal sealed class MainGameView : FrameworkElement
    {
        internal List<WindowHost> Behaviors { get; } = [];
    }

    internal sealed class WindowHost
    {
        internal FrameworkElement? AssociatedObject { get; init; }
    }
}
