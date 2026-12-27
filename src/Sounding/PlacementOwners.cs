// Sounding · Desktop and placement ownership
//
// Purpose
//   Coordinate in-game position preferences with optional UI mods and monitor changes.
// Responsibilities
//   Query the player's desktop and probe each window's placement owner without mandatory mod references.

using System;
using System.Reflection;
using System.Runtime.InteropServices;
using SeapowerUI;

namespace Sounding
{
    internal static class Desktop
    {
        /// <summary>Reads the window with keyboard focus on the caller's input queue.</summary>
        [DllImport("user32.dll")]
        private static extern IntPtr GetFocus();

        /// <summary>Reads the current foreground window without requesting activation.</summary>
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        /// <summary>Identifies the process that owns a focused window.</summary>
        /// <param name="window">The current keyboard target.</param>
        /// <param name="process">The owning process ID on success.</param>
        /// <returns>The creating thread ID, or zero on failure.</returns>
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr window, out uint process);

        /// <summary>Reads the current Windows player process ID.</summary>
        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentProcessId();

        /// <summary>Checks foreground ownership for a click on a transferred panel.</summary>
        /// <returns>The focused foreground player window, or zero if ownership cannot be established.</returns>
        /// <remarks>Called on the UI thread only at a click and its dispatch. Never changes focus.</remarks>
        internal static IntPtr PlayerFocus()
        {
            try
            {
                var window = GetFocus();
                return window != IntPtr.Zero && window == GetForegroundWindow() &&
                    GetWindowThreadProcessId(window, out var process) != 0 && process == GetCurrentProcessId()
                    ? window : IntPtr.Zero;
            }
            catch (DllNotFoundException) { return IntPtr.Zero; }
            catch (EntryPointNotFoundException) { return IntPtr.Zero; }
        }

        // The Windows player under Proton also exposes its desktop via user32.
        /// <summary>Reads a Windows desktop metric through the player's user32 interface.</summary>
        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int metric);
        /// <summary>Returns the visible monitor count or zero when the desktop entry point is unavailable.</summary>
        internal static int MonitorCount()
        {
            const int monitorCount = 80; // SM_CMONITORS
            try { return GetSystemMetrics(monitorCount); }
            catch (DllNotFoundException) { return 0; }
            catch (EntryPointNotFoundException) { return 0; }
        }
    }

    // Ask the loaded mods whether they remember this specific window. No hard
    // references, config edits, or per-frame pattern matching. Missing optional
    // APIs leave native placement available.
    internal sealed class PlacementOwners
    {
        private const BindingFlags Static = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static;
        private readonly PropertyInfo? agi, memory;
        private readonly MethodInfo? match, pattern;
        internal bool PopOut { get; }

        /// <summary>Discovers optional placement APIs once for this window adapter.</summary>
        internal PlacementOwners()
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var name = assembly.GetName().Name;
                if (name == "SeaPowerPopOut")
                {
                    PopOut = true;
                    var type = assembly.GetType("SeaPowerPopOut.SmartWindows.WindowMemory");
                    memory = type?.GetProperty("Active", Static);
                    pattern = type?.GetMethod("PatternOf", Static, null, new[] { typeof(Window) }, null);
                }
                if (name == "AlternativeGameInterface" || name == "SeaPower.AlternativeGameInterface")
                {
                    var type = assembly.GetType("AlternativeGameInterface.AlternativeGameInterfacePlugin");
                    agi = type?.GetProperty("Active", Static);
                    match = type?.GetMethod("MatchPattern", BindingFlags.NonPublic | BindingFlags.Instance, null,
                        new[] { typeof(object), typeof(string).MakeByRefType() }, null);
                }
            }
        }

        /// <summary>Checks whether AGI or active Pop-Out memory recognizes this particular game window.</summary>
        internal bool Manages(Window window)
        {
            try
            {
                if (agi?.GetValue(null) is object instance &&
                    match?.Invoke(instance, new object?[] { window, null }) is string) return true;
            }
            catch (TargetInvocationException) { }
            try
            {
                return memory?.GetValue(null) is true && pattern?.Invoke(null, new object[] { window }) is string;
            }
            catch (TargetInvocationException) { return false; }
        }
    }
}
