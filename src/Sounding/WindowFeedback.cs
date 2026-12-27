// Sounding · Current window feedback
//
// Purpose
//   Reconcile controls between shared measurement updates without resolving or creating hosts.
// Responsibilities
//   Match commands to attached visuals, preserve pending edits, and update only affected controls.

using System;
using Noesis;

namespace Sounding
{
    internal sealed partial class NativeWindows
    {
        internal string? PaintedPhase => Current(panel)?.PaintedPhase;
        /// <summary>Returns the phase or bookmark ID painted for the requested control.</summary>
        internal string? ReviewTarget(ViewCommand action) => Current(panel)?.ReviewTargets[(int)action];
        /// <summary>Collects pending field changes from the current panel even between paints.</summary>
        internal void ReadEdits(CapturePanel model, CaptureSession session) =>
            Current(panel)?.ReadEdits(model, session);

        /// <summary>Returns the attachment token at the input edge, without retaining a native object.</summary>
        internal object? Source(ViewCommand action)
        {
            var surface = action == ViewCommand.CloseIndicator ? indicator :
                action == ViewCommand.CloseOverlay ? overlay : panel;
            return surface != null && Current(surface) == surface && surface.Attached ? surface.Binding : null;
        }

        /// <summary>Checks the original attachment before querying a secondary player window.</summary>
        /// <param name="source">The binding from the completed button click.</param>
        /// <param name="action">The queued capture action.</param>
        /// <returns>Zero for a home, stale, unsupported, or background click.</returns>
        internal IntPtr FloatingFocus(object? source, ViewCommand action) =>
            source != null && FloatingEdit.Handles(action) && source == Source(action)
                ? panel!.FloatingFocus : IntPtr.Zero;

        /// <summary>Rejects clicks from another attachment, page, prompt, or edited record before dispatch.</summary>
        internal bool Accepts(object? source, ViewCommand action, CapturePanel model, CaptureSession session)
        {
            if (source == null || source != Source(action)) return false;
            if (action == ViewCommand.CloseOverlay) return model.Views.OverlayVisible;
            if (action == ViewCommand.CloseIndicator) return model.Views.ShowIndicator(session);
            return model.PanelBound && panel!.Target == CapturePanel.Identity(session) &&
                panel.Matches(model) && (action != ViewCommand.Reset || model.Confirmation == ViewCommand.None);
        }

        /// <summary>Publishes control state only on matching, fully bound attachments.</summary>
        internal void ShowFeedback(CapturePanel model, CaptureSession session)
        {
            var changes = model.Feedback;
            var id = CapturePanel.Identity(session);
            bool Live(Surface? view) => view != null && view == Current(view) && view.Target == id && view.Attached;
            if ((changes & PanelFeedback.Placement) != 0)
            {
                if (Live(overlay)) overlay!.Interaction(model.Placing);
                if (Live(indicator)) indicator!.Interaction(model.Placing);
            }
            if (model.Views.OverlayVisible && (changes & (PanelFeedback.Budget | PanelFeedback.Active |
                PanelFeedback.Lifecycle)) != 0 && Live(overlay))
            {
                if ((changes & PanelFeedback.Budget) != 0) ViewContent.OverlayBudget(overlay!, model);
                if ((changes & PanelFeedback.Active) != 0) ViewContent.Active(overlay!, model);
                if ((changes & PanelFeedback.Lifecycle) != 0) overlay!.Label("Mode", model.DisplayState(session).ToString());
            }
            if ((changes & PanelFeedback.Lifecycle) != 0 && model.Views.ShowIndicator(session) && Live(indicator))
                indicator!.Label("Recording", CapturePanel.IndicatorLabel(session));
            if (changes != PanelFeedback.None && model.PanelBound && model.Target == id && Live(panel))
                panel!.Present(model, session, false);
        }
    }

    internal sealed partial class Surface
    {
        internal object Binding { get; private set; } = new object();
        internal bool Attached => visible && !Detached && !Retired && Window.IsLoaded && Window.IsVisible;
        private (bool Phases, bool Review, bool Notes, bool Annotated, bool Mods) page;
        private bool painting;
        private int changed;
        private string[]? edits;
        internal string? PaintedPhase { get; set; }
        private string? paintedNote;
        private static readonly string[] NoteKeys = { "label", "category", "note", "closing", "investigation" };
        private const int FirstNote = 7;
        internal readonly string?[] ReviewTargets = new string?[(int)ViewCommand.Discard + 1];
        private static readonly string[] FieldNames =
            { "SessionName", "CaptureName", "Scenario", "PhaseLabel", "PhaseCategory", "PhaseNote", "ClosingNote",
              "EditLabel", "EditCategory", "EditNote", "EditClosing", "Investigation" };

        /// <summary>Checks the page and editable identity last made visible on this attachment.</summary>
        internal bool Matches(CapturePanel model) =>
            page == (model.PhasesTab, model.Reviewing, model.NotesTab, model.Review.Annotated, model.ModsTab) &&
            (!model.NotesTab || paintedNote == model.NoteId) && ConfirmationId == model.ConfirmationId;

        /// <summary>Populates a current page before accepting input against its targets.</summary>
        internal void Present(CapturePanel model, CaptureSession session, bool full)
        {
            var targetPage = (model.PhasesTab, model.Reviewing, model.NotesTab, model.Review.Annotated, model.ModsTab);
            var changes = model.Feedback;
            if (!full)
            {
                if (page != targetPage && (changes & PanelFeedback.Page) == 0 ||
                    ConfirmationId != model.ConfirmationId && (changes & PanelFeedback.Prompt) == 0 ||
                    model.NotesTab && paintedNote != model.NoteId &&
                    (changes & (PanelFeedback.Page | PanelFeedback.Notes | PanelFeedback.Review | PanelFeedback.Bookmark)) == 0)
                    return;
            }
            if (page != targetPage || ConfirmationId != model.ConfirmationId ||
                model.NotesTab && paintedNote != model.NoteId)
                Binding = new object();
            if (full || (changes & (PanelFeedback.Phase | PanelFeedback.Notes | PanelFeedback.Page |
                PanelFeedback.Lifecycle)) != 0 || model.NotesTab && paintedNote != model.NoteId)
                SetFields(model);
            if (full) ViewContent.Panel(this, model, session);
            else ViewContent.Update(this, model, session);
            page = targetPage;
        }

        /// <summary>Buffers user text by field and ignores changes raised by painting or a retired visual.</summary>
        private void Edited(object sender, RoutedEventArgs args)
        {
            if (painting || Detached || queue == null || fields == null) return;
            for (int i = 0; i < fields.Length; i++)
            {
                if (fields[i] != sender as TextBox) continue;
                edits![i] = fields[i].Text;
                changed |= 1 << i;
                break;
            }
        }

        // Changes are delivered independently of the shared 4 Hz paint clock.
        /// <summary>Routes changed fields to the model with their original capture and annotation targets.</summary>
        internal void ReadEdits(CapturePanel model, CaptureSession session)
        {
            if (changed == 0 || fields == null || Detached || Retired) return;
            if (!model.PanelBound || Target != CapturePanel.Identity(session))
            {
                changed = 0;
                return;
            }
            for (int i = 0; i < fields.Length; i++)
            {
                if ((changed & (1 << i)) == 0) continue;
                if (i < FirstNote) model.Edit(session, Target, FieldNames[i], edits![i]);
                else model.EditNote(session, Target, paintedNote, NoteKeys[i - FirstNote], edits![i]);
            }
            changed = 0;
        }

        /// <summary>Synchronizes displayed text under a guard that suppresses synthetic edit events.</summary>
        internal void SetFields(CapturePanel model)
        {
            if (fields == null) return;
            painting = true;
            try
            {
                Set(0, model.SessionText);
                Set(1, model.CaptureText);
                Set(2, model.Scenario);
                Set(3, model.PhaseLabel);
                Set(4, model.PhaseCategory);
                Set(5, model.PhaseNote);
                Set(6, model.ClosingNote);
                if ((changed >> FirstNote) == 0) paintedNote = model.NoteId;
                for (int i = 0; i < NoteKeys.Length; i++) Set(i + FirstNote, model.NoteText(NoteKeys[i]));
            }
            finally { painting = false; }
            void Set(int i, string value)
            {
                if ((changed & (1 << i)) != 0) return;
                if (fields[i].Text != value) fields[i].Text = value;
            }
        }
    }
}
