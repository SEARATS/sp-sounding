// Sounding · Plugin host substitutes
//
// Purpose
//   Exercise startup and controls without loading the game or rendering a window.
// Responsibilities
//   Expose host state and counted operations so tests can detect extra lookups and retained registrations.

using System.Reflection;

namespace Sounding
{
    internal sealed partial class NativeWindows(BepInEx.Configuration.ConfigFile config, Action<ViewCommand, Guid> queue) : IDisposable
    {
        internal static NativeWindows? Last;
        internal Action<ViewCommand, Guid> Click => queue;
        internal bool Editing { get; set; }
        internal Surface? panel, overlay, indicator;
        /// <summary>Returns the fixture surface at the current attachment.</summary>
        private static Surface? Current(Surface? view) => view;

        /// <summary>Runs the real control renderers over simulated attachments.</summary>
        internal void Paint(CapturePanel model, CaptureSession session, CaptureView due)
        {
            _ = config;
            Last = this;
            Bind(ref panel, CaptureView.Panel);
            Bind(ref overlay, CaptureView.Overlay);
            Bind(ref indicator, CaptureView.Indicator);
            if (panel != null)
            {
                panel.Present(model, session, true);
                ViewContent.Windows(panel, indicator != null, overlay != null);
            }
            if (overlay != null) ViewContent.Overlay(overlay, model);

            void Bind(ref Surface? view, CaptureView kind)
            {
                if ((due & kind) == 0) view = null;
                else (view ??= new Surface()).Target = CapturePanel.Identity(session);
            }
        }
        /// <summary>Leaves placement unchanged in the windowless host.</summary>
        internal void Reset() { }
        /// <summary>Simulates shutdown without native view resources.</summary>
        internal void Abandon() { }
        /// <summary>Clears the last painted host only if this instance still owns it.</summary>
        public void Dispose() { if (Last == this) Last = null; }
    }

    internal sealed class AppDomain
    {
        public static AppDomain CurrentDomain { get; } = new();
        public int Searches { get; private set; }
        public Type? KeelType { get; set; }

        /// <summary>Counts assembly searches and exposes only the configured Keel substitute.</summary>
        public TestAssembly[] GetAssemblies()
        {
            Searches++;
            return KeelType == null ? [] : [new TestAssembly(KeelType)];
        }
    }

    internal sealed class TestAssembly(Type type)
    {
        /// <summary>Advertises the assembly identity expected by plugin discovery.</summary>
        public AssemblyName GetName() => new("SeaPowerKeel");
        /// <summary>Resolves only the Keel entry type to the configured substitute.</summary>
        public Type? GetType(string name) => name == "SeaPowerKeel.Keel" ? type : null;
    }
}

namespace UnityEngine
{
    internal static class Time { public static float unscaledTime; public static int frameCount; }
    internal static class Screen
    {
        internal static int width => 1920;
        internal static int height => 1080;
    }
    internal static class QualitySettings { internal static int vSyncCount => 1; }

    internal static class Application
    {
        public static string unityVersion => "fixture";
        internal static string version => "fixture";
        internal static int targetFrameRate => 60;
        public static bool Focused = true;
        public static int FocusReads;
        public static bool isFocused
        {
            get
            {
                FocusReads++;
                return Focused;
            }
        }
    }

}

namespace UnityEngine.InputSystem
{
    internal enum Key { None, F1, F2, F3, F4, F5, F6, F7, F8, F9, F10, F11, F12,
        A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y, Z,
        Semicolon, Quote, Slash, Backslash, LeftAlt, RightAlt, LeftMeta, RightMeta }
    internal sealed class Keyboard
    {
        internal readonly record struct Keys(bool Ctrl, bool Shift, Key? First = null, Key? Second = null,
            Key? Third = null);
        internal readonly record struct Button(bool isPressed);

        public static Keyboard current { get; } = new();
        internal Keys Pressed;
        public Button ctrlKey => new(Pressed.Ctrl);
        public Button altKey => new(this[Key.LeftAlt].isPressed || this[Key.RightAlt].isPressed);
        public Button shiftKey => new(Pressed.Shift);
        public Button this[Key key] => new(key == Pressed.First || key == Pressed.Second ||
            key == Pressed.Third);

        // Single-chord fixtures can press and release a default binding together.
        public Key HeldKey = Key.U;
        public Key Prefix = Key.Backslash;
        public bool ShortcutHeld
        {
            get => this[Prefix].isPressed && this[HeldKey].isPressed;
            set => Pressed = value ? new(false, false, HeldKey, Prefix) : default;
        }
    }
}

namespace SeaPower
{
    internal sealed class InputHandler
    {
        internal static InputHandler? Current;
        /// <summary>Simulates the game handler appearing only in a mission.</summary>
        internal static bool InstanceExists(bool log) => Current != null;
        internal static bool Quitting;
        internal static InputHandler? Instance => Quitting ? null :
            Current ?? throw new InvalidOperationException("No game input.");
        internal bool typingActive;
        internal Noesis.TextBox? typingElement;
    }

    internal enum SceneIndex { MainMenu, Mission, ScenarioEditor, DynamicCampaign, LinearCampaign }
    internal sealed class SceneCreator
    {
        /// <summary>Simulates an absent scene creator without touching game state.</summary>
        public static bool InstanceExists(bool log) => false;
        public static SceneCreator Instance => throw new InvalidOperationException("Missing game context.");
        public bool IsLoadingDone => false;
        public bool _isLinearCampaign => false;
        public string? CurrentMissionName => null;
    }
}

namespace UnityEngine.SceneManagement
{
    internal static class SceneManager
    {
        internal static bool InMission;
        public static event Action<Scene, LoadSceneMode>? sceneLoaded;
        public static event Action<Scene>? sceneUnloaded;
        public static event Action<Scene, Scene>? activeSceneChanged;
        /// <summary>Uses the shared simulated mission flag for any scene name.</summary>
        public static Scene GetSceneByName(string name) => default;
        /// <summary>Uses the same simulated mission flag for any scene index.</summary>
        public static Scene GetSceneByBuildIndex(int index) => default;
        internal static bool Subscribed => sceneLoaded != null || sceneUnloaded != null || activeSceneChanged != null;
        /// <summary>Delivers the simulated scene transition to subscribed handlers.</summary>
        internal static void Switch(bool active)
        {
            InMission = active;
            if (active) sceneLoaded?.Invoke(default, default);
            else sceneUnloaded?.Invoke(default);
            activeSceneChanged?.Invoke(default, default);
        }
    }
    internal enum LoadSceneMode { Single, Additive }
    internal readonly struct Scene { public bool isLoaded => SceneManager.InMission; }
}

namespace SeapowerUI
{
    internal sealed class MissionEditorView : Noesis.FrameworkElement { }

    internal sealed class WindowHostManager
    {
        /// <summary>Reports whether a window host has been assigned.</summary>
        internal static bool InstanceExists(bool create) => Instance.CurrentHost != null;
        internal static WindowHostManager Instance { get; } = new();
        internal WindowHost? CurrentHost { get; set; }
    }
}

namespace SeapowerUI.ViewModels
{
    internal sealed class MenuSystemViewModel { }
}

namespace BepInEx
{
    [AttributeUsage(AttributeTargets.Class)]
    internal sealed class BepInDependency : Attribute
    {
        /// <summary>Accepts a hard plugin dependency without participating in assembly loading.</summary>
        public BepInDependency(string guid, string minimumVersion) { }
    }

    [AttributeUsage(AttributeTargets.Class)]
    internal sealed class BepInPlugin : Attribute
    {
        /// <summary>Accepts plugin metadata without registering a loader component.</summary>
        public BepInPlugin(string guid, string name, string version) { }
    }

    internal static class Paths { internal static string BepInExRootPath { get; set; } = ""; }

    public class BaseUnityPlugin : UnityEngine.MonoBehaviour
    {
        internal Configuration.ConfigFile Config { get; } = new();
        internal TestLogger Logger { get; } = new();
    }

    internal sealed class TestLogger
    {
        internal readonly List<string> Warnings = new();
        /// <summary>Ignores routine startup messages in the test host.</summary>
        public void LogInfo(string message) { }
        /// <summary>Retains diagnostics so the fixture can detect repeated warnings.</summary>
        public void LogWarning(string message) => Warnings.Add(message);
    }
}

namespace BepInEx.Bootstrap
{
    internal static class Chainloader
    {
        public static readonly Dictionary<string, Registration> PluginInfos = new() { ["test.example"] = new() };
        internal sealed record Registration(BaseUnityPlugin? Instance = null);
    }
}

namespace BepInEx.Configuration
{
    internal sealed record ConfigDescription(string Description, object Range);
    internal sealed record AcceptableValueRange<T>(T Minimum, T Maximum);
    internal sealed class ConfigEntry<T>(T value)
    {
        public T Value { get; set; } = value;
    }
    internal sealed class ConfigFile
    {
        private readonly Dictionary<(string, string), object> entries = new();
        /// <summary>Returns a fresh entry with the declared default for a constrained setting.</summary>
        public ConfigEntry<T> Bind<T>(string section, string key, T value, ConfigDescription description) => new(value);
        /// <summary>Reuses entries by section and key to preserve test settings across binding calls.</summary>
        public ConfigEntry<T> Bind<T>(string section, string key, T value, string description)
        {
            if (!entries.TryGetValue((section, key), out var entry))
                entries[(section, key)] = entry = new ConfigEntry<T>(value);
            return (ConfigEntry<T>)entry;
        }
    }
}
