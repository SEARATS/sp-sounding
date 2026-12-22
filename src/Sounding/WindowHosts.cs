// Sounding · Native window host selection
//
// Purpose
//   Recover the live mission host after a temporary menu replaces the registered host.
// Responsibilities
//   Prefer loaded game hosts, reuse the current surface container, and find a menu grid only as a fallback.

using Noesis;
using Noesis.Interactivity;
using SeapowerUI;
using UnityEngine;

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
}
