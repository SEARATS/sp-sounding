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
    // Match Sea Power's TextInputCaptureBehavior on focus. Its unconditional
    // detach would also clear a replacement editor after a host transfer.
    internal static class EditorCapture
    {
        /// <summary>Suspends gameplay key processing while a Sounding field owns keyboard focus.</summary>
        /// <param name="editor">The newly focused field in the current visual.</param>
        /// <remarks>Run on the UI thread. Menus without an input handler need no capture.</remarks>
        internal static void Acquire(TextBox editor)
        {
            if (!SeaPower.InputHandler.InstanceExists(false)) return;
            var input = SeaPower.InputHandler.Instance;
            if (input == null) return;
            input.typingElement = editor;
            input.typingActive = true;
        }

        /// <summary>Releases only the field that still owns the game's typing guard.</summary>
        /// <param name="editor">The field losing focus or leaving its host.</param>
        /// <remarks>Compare managed identities so teardown never touches a retired native wrapper.</remarks>
        internal static void Release(TextBox editor)
        {
            if (!SeaPower.InputHandler.InstanceExists(false)) return;
            var input = SeaPower.InputHandler.Instance;
            // Sea Power can still report an existing singleton while refusing access during quit.
            if (input == null || !ReferenceEquals(input.typingElement, editor)) return;
            input.typingActive = false;
            input.typingElement = null;
        }
    }

    // Pop-Out checks the focused control immediately after pointer down. A
    // button taking focus then can return the keyboard to the player before
    // Noesis sees the release. Keep ordinary release and cancellation behavior.
    internal struct FloatingEdit
    {
        private TextBox? owner;
        private (Button? Button, TextBox? Field, System.IntPtr Window) press;
        private int restore;
        private static readonly ViewCommand[] Actions =
            { ViewCommand.Arm, ViewCommand.BeginPhase, ViewCommand.EndPhase, ViewCommand.Mark, ViewCommand.Stop };

        internal bool Active => owner != null;

        /// <summary>Defers button focus for capture actions in an active floating editor.</summary>
        /// <param name="editor">The current text field on this surface.</param>
        /// <param name="buttons">The mounted controls indexed by command.</param>
        internal void Begin(TextBox editor, Button?[] buttons)
        {
            press = default;
            owner = editor;
            for (int i = 0; i < Actions.Length; i++)
            {
                var button = buttons[(int)Actions[i]]!;
                if (!button.Focusable) continue;
                restore |= 1 << i;
                button.Focusable = false;
            }
        }

        /// <summary>Restores only the controls changed by this editor, ignoring a late blur.</summary>
        /// <param name="editor">The field losing focus.</param>
        /// <param name="buttons">The controls on the same surface.</param>
        internal void End(TextBox editor, Button?[] buttons)
        {
            if (!ReferenceEquals(editor, owner)) return;
            for (int i = 0; i < Actions.Length; i++)
                if ((restore & (1 << i)) != 0) buttons[(int)Actions[i]]!.Focusable = true;
            // Sea Power can clear the caret between pointer down and up.
            // The completed click must still match the original press.
            owner = null;
            restore = 0;
        }

        /// <summary>Remembers the field for this press only, without issuing any command.</summary>
        /// <param name="button">The capture button under the pointer.</param>
        /// <param name="window">The current foreground player window, or zero.</param>
        internal void Press(Button button, System.IntPtr window) =>
            press = window != System.IntPtr.Zero && owner != null ? (button, owner, window) : default;

        /// <summary>Consumes the press after a real click, even when the window or button changed.</summary>
        /// <param name="button">The button that received the release.</param>
        /// <param name="window">The foreground player window at release.</param>
        /// <returns>The previous editor only if it blurred on this same press.</returns>
        internal TextBox? Complete(Button button, System.IntPtr window)
        {
            var original = press;
            press = default;
            return owner == null && ReferenceEquals(original.Button, button) &&
                window != System.IntPtr.Zero && original.Window == window ? original.Field : null;
        }

        /// <summary>Limits the floating focus exception to the capture buttons covered by the editor.</summary>
        internal static bool Handles(ViewCommand action) => System.Array.IndexOf(Actions, action) >= 0;

        /// <summary>Restores changed buttons when the same visual leaves the floating host without a blur.</summary>
        internal void Detach(Button?[] buttons)
        {
            press = default;
            if (owner != null) End(owner, buttons);
        }
    }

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
