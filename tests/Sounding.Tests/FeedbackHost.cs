// Sounding · Offline window controls
//
// Purpose
//   Exercise production control rendering without starting Noesis or loading a game.
// Responsibilities
//   Keep observable labels, tooltips, field events, and draw counts on independent test surfaces.

using Noesis;

namespace Sounding
{
    internal sealed partial class Surface
    {
        private readonly Dictionary<string, FrameworkElement> elements = [];
        private readonly TextBox[] fields;
        private readonly Action<ViewCommand, Guid> queue = (_, _) => { };
        private bool visible = true;
        internal Guid Target, ConfirmationId;
        internal IntPtr FloatingFocus { get; set; }
        internal bool Interactive { get; private set; }
        internal int Labels { get; private set; }

        /// <summary>Connects the same twelve fields and change buffer as a native panel.</summary>
        internal Surface()
        {
            fields = FieldNames.Select(Element<TextBox>).ToArray();
            edits = new string[fields.Length];
        }

        /// <summary>Raises one native-style change before the next game update.</summary>
        internal void Type(string name, string value)
        {
            var field = Element<TextBox>(name);
            field.Text = value;
            Edited(field, new RoutedEventArgs());
        }

        /// <summary>Records the requested passive-display interaction mode.</summary>
        internal void Interaction(bool placing) => Interactive = placing;

        /// <summary>Returns a stable element for each named template part.</summary>
        internal T Element<T>(string name) where T : FrameworkElement, new()
        {
            if (!elements.TryGetValue(name, out var element)) elements[name] = element = new T();
            return (T)element;
        }

        /// <summary>Records a text write for both value and idle-work checks.</summary>
        internal void Label(string name, string value)
        {
            Element<TextBlock>(name).Text = value;
            Labels++;
        }

        /// <summary>Reads the last painted value.</summary>
        internal string Text(string key) => Element<TextBlock>(key).Text;
        /// <summary>Returns the named button including its painted command state.</summary>
        internal Button Control(ViewCommand key) => Element<Button>(key.ToString());
        /// <summary>Updates the button and its disabled reason together.</summary>
        internal void Enable(ViewCommand key, bool enabled, string? reason = null)
        {
            Control(key).IsEnabled = enabled;
            Control(key).Tip = enabled ? null : reason;
        }

        /// <summary>Records the displayed caption.</summary>
        internal void Caption(ViewCommand key, string value) => Control(key).Content = value;
        /// <summary>Records a button tooltip.</summary>
        internal static void Tooltip(Button button, string? text) => button.Tip = text;
    }
}

namespace Noesis
{
    internal enum Visibility { Visible, Hidden, Collapsed }
    internal sealed class RoutedEventArgs { }
    internal readonly record struct Thickness(double Left, double Top, double Right, double Bottom);
    internal readonly record struct Point(float X, float Y);
    internal partial class FrameworkElement
    {
        internal Visibility Visibility { get; set; }
        internal bool IsVisible => Visibility == Visibility.Visible;
        internal bool IsEnabled { get; set; } = true;
        internal Thickness Margin { get; set; }
        internal string? Tip { get; set; }
    }

    internal sealed class Button : FrameworkElement
    {
        internal bool Focusable { get; set; } = true;
        internal string Content { get; set; } = "";
        internal object Background { get; set; } = new();
    }
    internal sealed class StackPanel : FrameworkElement { }
    internal sealed class Rectangle : FrameworkElement { }
    internal sealed class Border : FrameworkElement { }
    internal sealed class TextBox : FrameworkElement { internal string Text { get; set; } = ""; }
    internal sealed class TextBlock : FrameworkElement { internal string Text { get; set; } = ""; }
    internal static class ToolTipService
    {
        /// <summary>Preserves tooltip text for assertions.</summary>
        internal static void SetToolTip(FrameworkElement element, string text) => element.Tip = text;
        /// <summary>Accepts tooltip policy without simulating a pointer.</summary>
        internal static void SetShowOnDisabled(FrameworkElement element, bool enabled) { }
    }

    internal sealed class Path : FrameworkElement
    {
        internal int Writes { get; private set; }
        internal StreamGeometry? Data { set => Writes++; }
    }
    internal sealed class StreamGeometry : IDisposable
    {
        /// <summary>Accepts lane drawing without native geometry.</summary>
        internal StreamGeometry Open() => this;
        /// <summary>Accepts a column start.</summary>
        internal void BeginFigure(Point point, bool filled, bool closed) { }
        /// <summary>Accepts a column extent.</summary>
        internal void LineTo(Point point, bool stroked, bool smooth) { }
        /// <summary>Ends the simulated drawing.</summary>
        internal void Close() { }
        /// <summary>Releases no native resources.</summary>
        public void Dispose() { }
    }
}
