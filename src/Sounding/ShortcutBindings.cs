// Sounding · Manual shortcut bindings
//
// Purpose
//   Choose physical keys without intercepting another input consumer.
// Responsibilities
//   Read saved settings once, report overlaps, and share the same keys between polling and hints.

using System;
using BepInEx.Configuration;
using UnityEngine.InputSystem;

namespace Sounding
{
    internal sealed class ShortcutBindings
    {
        // Key.None in the first position preserves Ctrl+Shift for bare, saved key names.
        private readonly (ViewCommand Command, Key Key, Key Prefix)[] entries;

        /// <summary>Reads the seven settings, preserving the original function-key names and numeric values.</summary>
        internal ShortcutBindings(ConfigFile config, Action<string> warn)
        {
            entries = new[]
            {
                Read(ViewCommand.Panel, "PanelFunctionKey", "Backslash+H", true),
                Read(ViewCommand.Arm, "ArmFunctionKey", "Backslash+U", true),
                Read(ViewCommand.Mark, "BookmarkKey", "Backslash+V"),
                Read(ViewCommand.BeginPhase, "BeginPhaseKey", "Backslash+Semicolon"),
                Read(ViewCommand.EndPhase, "EndPhaseKey", "Backslash+Quote"),
                Read(ViewCommand.Stop, "StopKey", "Slash+U"),
                Read(ViewCommand.Discard, "DiscardKey", "Slash+V")
            };
            for (int i = 0; i < entries.Length; i++)
            {
                var (command, key, prefix) = entries[i];
                if (key == Key.None) continue;
                for (int j = 0; j < i; j++)
                    if (entries[j].Key == key && entries[j].Prefix == prefix)
                        warn($"{command} and {entries[j].Command} both use {Chord(key, prefix)}. Choose distinct keys to enable them.");
            }

            (ViewCommand, Key, Key) Read(ViewCommand action, string name, string fallback, bool legacyNumber = false)
            {
                string value = config.Bind("Controls", name, fallback,
                    "Use Backslash+ or Slash+ with A-Z, F1-F12, Semicolon, or Quote. " +
                    "A bare key (including Slash or Backslash) keeps Ctrl+Shift. None disables the shortcut." +
                    (legacyNumber ? " Existing numbers 1-12 still select function keys." : "")).Value.Trim();
                int plus = value.IndexOf('+');
                var prefix = plus < 0 ? Key.None : Parse(value.Substring(0, plus));
                var key = plus < 0 ? Parse(value, legacyNumber) : Parse(value.Substring(plus + 1));
                if (plus >= 0 && (prefix != Key.Backslash && prefix != Key.Slash ||
                    key == Key.Backslash || key == Key.Slash)) key = Key.None;
                if (key == Key.None && value.Length != 0 && !value.Equals("None", StringComparison.OrdinalIgnoreCase))
                    warn($"{name} disabled. Choose a supported key or None.");
                else if (key != Key.None && !value.Equals(fallback, StringComparison.OrdinalIgnoreCase))
                    warn($"{name} uses {Chord(key, prefix)}. The desktop, game, or another mod may also respond. " +
                        $"Check your bindings or set {name} to {fallback} or None.");
                return (action, key, prefix);
            }
        }

        /// <summary>Accepts only named physical keys, plus numeric spellings of the two legacy settings.</summary>
        internal static Key Parse(string value, bool legacyNumber = false)
        {
            if (legacyNumber && int.TryParse(value, out int number) && number >= 1 && number <= 12)
                return Key.F1 + (number - 1);
            if (!Enum.TryParse(value, true, out Key key) ||
                !key.ToString().Equals(value, StringComparison.OrdinalIgnoreCase)) return Key.None;
            return key >= Key.A && key <= Key.Z || key >= Key.F1 && key <= Key.F12 ||
                key == Key.Semicolon || key == Key.Quote || key == Key.Slash || key == Key.Backslash
                ? key : Key.None;
        }

        /// <summary>Formats the effective chord for both startup warnings and panel hints.</summary>
        private static string Chord(Key key, Key prefix) => (prefix == Key.None ? "Ctrl+Shift" : prefix.ToString()) + "+" + key;

        /// <summary>Returns the current chord or the reason it cannot dispatch.</summary>
        internal string Hint(ViewCommand command)
        {
            foreach (var entry in entries)
            {
                if (entry.Command != command) continue;
                if (entry.Key == Key.None) return "Shortcut off";
                foreach (var other in entries)
                    if (other.Command != command && other.Key == entry.Key && other.Prefix == entry.Prefix)
                        return "Key conflict";
                return Chord(entry.Key, entry.Prefix);
            }
            throw new ArgumentOutOfRangeException(nameof(command));
        }

        /// <summary>Samples only Sounding keys. Ambiguous chords reach the latch so releasing one cannot trigger the other.</summary>
        internal ViewCommand Read(Keyboard keyboard, out bool conflict)
        {
            var found = ViewCommand.None;
            conflict = false;
            bool backslash = keyboard[Key.Backslash].isPressed;
            bool slash = keyboard[Key.Slash].isPressed;
            bool ctrl = keyboard.ctrlKey.isPressed;
            bool shift = keyboard.shiftKey.isPressed;
            if (!backslash && !slash && !(ctrl && shift)) return found;
            foreach (var entry in entries)
            {
                bool legacy = entry.Prefix == Key.None;
                if (legacy ? !(ctrl && shift) : !(entry.Prefix == Key.Backslash ? backslash : slash)) continue;
                if (entry.Key == Key.None || !keyboard[entry.Key].isPressed) continue;
                if (found != ViewCommand.None || !legacy && (ctrl || shift || backslash && slash)) conflict = true;
                found = entry.Command;
            }
            if (found != ViewCommand.None && (keyboard.altKey.isPressed ||
                keyboard[Key.LeftMeta].isPressed || keyboard[Key.RightMeta].isPressed)) conflict = true;
            return found;
        }
    }
}
