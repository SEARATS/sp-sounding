// Sounding · Window transfer and placement
//
// Purpose
//   Keep in-game layout preferences usable across host sizes and transfers.
// Responsibilities
//   Bound transfer waiting, migrate preview defaults, and clamp positions without rewriting preferences.

using System;
using BepInEx.Configuration;

namespace Sounding
{
    // A transfer gets one layout interval before we recover in the game.
    // Closing, resetting, and losing a monitor must take effect immediately.
    internal struct WindowTransfer
    {
        private bool waited;

        /// <summary>Insets the floating indicator's title controls past Pop-Out's eight-pixel resize edges at 720p.</summary>
        internal static float TitleInset(CaptureView view, bool home) =>
            !home && view == CaptureView.Indicator ? 15 : 0;

        /// <summary>Allows one refresh for a visible transfer unless immediate recovery was requested.</summary>
        internal bool Wait(bool visible, bool recover)
        {
            if (!visible || recover || waited) return false;
            waited = true;
            return true;
        }
    }

    // Positions are in Noesis host units. Store the right edge preference separately
    // from the resolved coordinate so changing the viewport never saves a clamped X.
    internal sealed class ViewPlacement
    {
        internal const float TitleHeight = 26;
        internal const float MinimumPanelHeight = 490;
        private const float Right = -1;
        private const float Inset = 18;
        private readonly ConfigEntry<float> x, y;
        private readonly float defaultX, defaultY;

        /// <summary>Binds the view's layout entries and migrates the previous compact-view defaults.</summary>
        internal ViewPlacement(ConfigFile config, CaptureView view)
        {
            (defaultX, defaultY) = view switch
            {
                CaptureView.Panel => (320f, 55f),
                CaptureView.Indicator => (Right, 84f),
                CaptureView.Overlay => (Right, 154f),
                _ => throw new ArgumentOutOfRangeException(nameof(view))
            };
            string key = "Sounding" + view;
            x = config.Bind("Layout", key + "X", defaultX, "Horizontal position in game UI units. Use -1 for the right edge.");
            y = config.Bind("Layout", key + "Y", defaultY, "Vertical position in game UI units.");

            // The previous preview persisted these defaults even without a drag.
            if (x.Value == 18 && ((view == CaptureView.Indicator && y.Value == 16) ||
                                 (view == CaptureView.Overlay && y.Value == 86)))
                Reset();
        }

        /// <summary>Resolves the right anchor and clamps in host units without updating stored preferences.</summary>
        internal (float X, float Y) Resolve(float hostWidth, float hostHeight, float width, float height)
        {
            float left = x.Value == Right ? hostWidth - width - Inset : x.Value;
            return Fit(left, y.Value, hostWidth, hostHeight, width, height);
        }

        /// <summary>Reserves the overlapping mission strip and two host units for edge rounding.</summary>
        internal static float PanelBottom(float height, float left, float width,
            float stripLeft, float stripRight, float stripTop, float stripBottom) =>
            stripRight > left && stripLeft < left + width && stripRight > stripLeft &&
            stripBottom > stripTop && stripTop > 0 && stripTop < height
                ? Math.Max(0, stripTop - 2) : height;

        /// <summary>Fits the scrolling body below a restored title while retaining room for the fixed controls.</summary>
        internal static float PanelHeight(float hostHeight, float top = 0)
        {
            float preferred = Math.Min(830, hostHeight - 100);
            float available = (float)Math.Floor(hostHeight - Math.Max(0, top) - TitleHeight);
            return Math.Max(MinimumPanelHeight, Math.Min(preferred, available));
        }

        /// <summary>Fits the floating body to an explicit host resize without changing the remembered home height.</summary>
        internal static float FloatingBody(float homeHeight, float requestedHeight) =>
            float.IsNaN(requestedHeight) ? homeHeight :
                Math.Max(MinimumPanelHeight, Math.Min(homeHeight, (float)Math.Floor(requestedHeight - TitleHeight)));

        /// <summary>Fits the visual only. An oversized window keeps its top left corner accessible.</summary>
        internal static (float X, float Y) Fit(float left, float top, float hostWidth, float hostHeight,
            float width, float height) =>
            (Math.Max(0, Math.Min(left, hostWidth - width)), Math.Max(0, Math.Min(top, hostHeight - height)));

        /// <summary>Persists a completed move as nonnegative in-game coordinates.</summary>
        internal void Save(float left, float top)
        {
            x.Value = Math.Max(0, left);
            y.Value = Math.Max(0, top);
        }

        /// <summary>Restores this view's default coordinates, including any right-edge preference.</summary>
        internal void Reset()
        {
            x.Value = defaultX;
            y.Value = defaultY;
        }
    }
}
