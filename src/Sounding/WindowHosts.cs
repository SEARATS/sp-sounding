// Sounding · Native window host selection
//
// Purpose
//   Recover the live mission host and preserve one logical item per transferable window.
// Responsibilities
//   Prefer loaded game hosts, reuse the current surface container, and find a menu grid only as a fallback.
//   Bind only the current visual when a presenter changes.

using System.Collections.Generic;
using Noesis;
using Noesis.Interactivity;
using SeapowerUI;
using UnityEngine;
using Window = SeapowerUI.Window;

namespace Sounding
{
    internal static class WindowHosts
    {
        /// <summary>Chooses a loaded host or a menu grid on the game thread during a due paint.</summary>
        internal static (WindowHost? Host, Grid? Menu) Resolve(WindowHost? previous, Grid? menu)
        {
            // The game registers the newest host in its constructor. Resume unloads
            // the pause host without re-registering the still-loaded mission host.
            var registered = WindowHostManager.InstanceExists(false) ? WindowHostManager.Instance.CurrentHost : null;
            if (registered?.AssociatedObject is FrameworkElement { IsLoaded: true }) return (registered, null);
            if (previous?.AssociatedObject is MainGameView { IsLoaded: true }) return (previous, null);
            if (menu?.IsLoaded == true) return (null, menu);

            Grid? fallback = null;
            foreach (var view in UnityEngine.Object.FindObjectsByType<NoesisView>(FindObjectsSortMode.None))
            {
                if (!view.isActiveAndEnabled || !(view.Content is { IsLoaded: true } root)) continue;
                if (root is MainGameView mission)
                {
                    // Use the existing behavior so Pop-Out can find the original item.
                    // Never register a host on behalf of the game.
                    var behaviors = Interaction.GetBehaviors(mission);
                    for (int i = 0; i < behaviors.Count; i++)
                        if (behaviors[i] is WindowHost host && host.AssociatedObject == mission)
                            return (host, null);
                }
                fallback ??= FirstGrid(root, 0);
            }
            return (null, fallback);
        }

        /// <summary>Searches at most six visual levels below the root for a menu window container.</summary>
        private static Grid? FirstGrid(DependencyObject item, int depth)
        {
            if (item is Grid grid) return grid;
            if (depth >= 6) return null;
            int count = VisualTreeHelper.GetChildrenCount(item);
            for (int i = 0; i < count; i++)
            {
                var match = FirstGrid(VisualTreeHelper.GetChild(item, i), depth + 1);
                if (match != null) return match;
            }
            return null;
        }
    }

    // Pop-Out remembers a host item by its CLR type name. Sharing the base Window
    // type here would cause one view's monitor preference to move the other two.
    internal abstract class HostItem
    {
        private readonly CapturePanel model;
        private readonly IList<object> home;
        internal Surface Current { get; private set; }

        /// <summary>Retains a stable item and the original host list across presentation changes.</summary>
        protected HostItem(Surface surface, CapturePanel model, IList<object> home)
        {
            Current = surface;
            this.model = model;
            this.home = home;
        }

        // Noesis binds the destination presenter after removing the source.
        // A visual cannot have two parents. Keep the data item, replace only
        // the unloaded visual, and never read a retired native window.
        /// <summary>Provides the visual for the destination's Window binding, or null after retirement.</summary>
        /// <remarks>Reading this property may rebuild a detached surface and transfer pending edits.</remarks>
        public Window? Window
        {
            get
            {
                if (Current.Retired) return null;
                if (Current.Detached) Current = Current.Rebind(model);
                Current.PreparePresentation(home.Contains(this));
                return Current.Window;
            }
        }
    }

    internal sealed class SoundingPanel : HostItem
    {
        /// <summary>Gives the panel a distinct type for Pop-Out placement memory.</summary>
        internal SoundingPanel(Surface view, CapturePanel model, IList<object> home) : base(view, model, home) { }
    }

    internal sealed class SoundingOverlay : HostItem
    {
        /// <summary>Keeps the overlay's remembered destination independent of the panel.</summary>
        internal SoundingOverlay(Surface view, CapturePanel model, IList<object> home) : base(view, model, home) { }
    }

    internal sealed class SoundingIndicator : HostItem
    {
        /// <summary>Keeps the recording indicator's monitor preference separate from the other views.</summary>
        internal SoundingIndicator(Surface view, CapturePanel model, IList<object> home) : base(view, model, home) { }
    }
}
