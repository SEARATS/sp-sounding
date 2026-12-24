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
        private readonly (ViewCommand Command, Key Key)[] entries;

        /// <summary>Reads the seven settings, preserving the original function-key names and numeric values.</summary>
        internal ShortcutBindings(ConfigFile config, Action<string> warn)
        {
            entries = new[]
            {
                (ViewCommand.Panel, Read("PanelFunctionKey", "H", true)),
                (ViewCommand.Arm, Read("ArmFunctionKey", "U", true)),
                (ViewCommand.Mark, Read("BookmarkKey", "V")),
                (ViewCommand.BeginPhase, Read("BeginPhaseKey", "Semicolon")),
                (ViewCommand.EndPhase, Read("EndPhaseKey", "Quote")),
                (ViewCommand.Stop, Read("StopKey", "Slash")),
                (ViewCommand.Discard, Read("DiscardKey", "Backslash"))
            };
            for (int i = 0; i < entries.Length; i++)
            {
                var (command, key) = entries[i];
                if (key == Key.None) continue;
                for (int j = 0; j < i; j++)
                    if (entries[j].Key == key)
                        warn($"{command} and {entries[j].Command} both use Ctrl+Shift+{key}. Choose distinct keys to enable them.");
            }

            Key Read(string name, string fallback, bool legacyNumber = false)
            {
                string value = config.Bind("Controls", name, fallback,
                    "Physical key with Ctrl+Shift. Use A-Z, F1-F12, Semicolon, Quote, Slash, Backslash, or None." +
                    (legacyNumber ? " Existing numbers 1-12 still select function keys." : "")).Value.Trim();
                var key = Parse(value, legacyNumber);
                if (key == Key.None && value.Length != 0 && !value.Equals("None", StringComparison.OrdinalIgnoreCase))
                    warn($"{name} disabled. Choose a supported key or None.");
                else if (key != Key.None && !Screened(key))
                    warn($"{name} uses Ctrl+Shift+{key}. Sea Power or another mod may also respond. " +
                        $"Check your bindings or set {name} to {fallback} or None.");
                return key;
            }
        }

        /// <summary>Accepts only named physical keys, plus numeric spellings of the two legacy settings.</summary>
        internal static Key Parse(string value, bool legacyNumber = false)
        {
            if (legacyNumber && int.TryParse(value, out int number) && number >= 1 && number <= 12)
                return Key.F1 + (number - 1);
            if (!Enum.TryParse(value, true, out Key key) ||
                !key.ToString().Equals(value, StringComparison.OrdinalIgnoreCase)) return Key.None;
            return key >= Key.A && key <= Key.Z || key >= Key.F1 && key <= Key.F12 || Screened(key)
                ? key : Key.None;
        }

        /// <summary>Identifies the positions screened against the integrated UI fixtures, independent of the action.</summary>
        private static bool Screened(Key key) => key == Key.H || key == Key.U || key == Key.V ||
            key == Key.Semicolon || key == Key.Quote || key == Key.Slash || key == Key.Backslash;

        /// <summary>Returns the current chord or the reason it cannot dispatch.</summary>
        internal string Hint(ViewCommand command)
        {
            foreach (var entry in entries)
            {
                if (entry.Command != command) continue;
                if (entry.Key == Key.None) return "Shortcut off";
                foreach (var other in entries)
                    if (other.Command != command && other.Key == entry.Key) return "Key conflict";
                return "Ctrl+Shift+" + entry.Key;
            }
            throw new ArgumentOutOfRangeException(nameof(command));
        }

        /// <summary>Samples only Sounding keys. Ambiguous chords reach the latch so releasing one cannot trigger the other.</summary>
        internal ViewCommand Read(Keyboard keyboard, out bool conflict)
        {
            var found = ViewCommand.None;
            conflict = false;
            if (!keyboard.ctrlKey.isPressed || !keyboard.shiftKey.isPressed) return found;
            foreach (var entry in entries)
            {
                if (entry.Key == Key.None || !keyboard[entry.Key].isPressed) continue;
                if (found != ViewCommand.None) conflict = true;
                found = entry.Command;
            }
            if (found != ViewCommand.None && (keyboard.altKey.isPressed ||
                keyboard[Key.LeftMeta].isPressed || keyboard[Key.RightMeta].isPressed)) conflict = true;
            return found;
        }
    }
}
