// Sounding · Interactive probe setup
//
// Purpose
//   Keep the recorder responsive while the game thread installs or removes a manual selection.
// Responsibilities
//   Pin the accepted selection, hold admission closed, and commit only after every provider is ready.
// Threading and performance
//   A single Harmony operation cannot be preempted. Return to Unity between small groups of targets.

using System;
using System.Collections.Generic;
using System.Reflection;

namespace Sounding
{
    internal sealed partial class CaptureSession
    {
        private const int ProbesPerUpdate = 4;
        private ProbeSetup? preparing;
        private bool incrementalCleanup, removing;

        private sealed class ProbeSetup
        {
            internal readonly IEnumerator<int> Installation;
            internal readonly MethodInfo[] Targets;
            internal readonly MethodCatalog? Catalog;
            internal readonly FocusedPreset? Focused;
            internal readonly SessionAllocation Reservation;
            internal readonly long Number;
            internal readonly CheckpointOptions Checkpoints;
            internal readonly string? Warning;
            internal int Attempted;

            /// <summary>Preserves the original batch and reservation across subsequent player updates.</summary>
            internal ProbeSetup(IEnumerator<int> installation, MethodInfo[] targets, MethodCatalog? catalog,
                FocusedPreset? focused, SessionAllocation reservation, long number, CheckpointOptions checkpoints,
                string? warning)
            {
                Installation = installation;
                Targets = targets;
                Catalog = catalog;
                Focused = focused;
                Reservation = reservation;
                Number = number;
                Checkpoints = checkpoints;
                Warning = warning;
            }
        }

        internal bool ProbeWork => preparing != null || removing;
        internal string? ProbeProgress => preparing != null
            ? $"Installing {preparing.Attempted}/{preparing.Targets.Length}"
            : removing ? $"Removing · {sampling?.Remaining} left" : null;

        /// <summary>Starts the trace, history, and checkpoint schedule together after installation.</summary>
        private CaptureSegment BeginPreparedCapture()
        {
            var first = CurrentSegment!;
            var start = Clock.ReadTicks();
            var options = preparing!.Checkpoints;
            if (options.Enabled && !options.Fits(start, Clock.Frequency))
                throw new InvalidOperationException(CheckpointOptions.Guidance);
            CurrentSegment = new CaptureSegment(Id, first.CaptureId, first.Generation, 1, start,
                captureRef: first.CaptureRef);
            History!.Begin(CurrentSegment);
            return CurrentSegment;
        }

        /// <summary>Advances one bounded group of game-thread installations or detachments.</summary>
        /// <returns>True only on the transition from preparing a manual batch to recording it.</returns>
        /// <remarks>
        /// Call once per player update before accepting new commands. Individual patch failures are recorded.
        /// A failed calibration or provider aborts the capture. A failed cleanup requires an explicit retry.
        /// Disposal always unwinds the entire remaining set without relying on a future update.
        /// </remarks>
        internal bool PollProbes()
        {
            if (removing)
            {
                RetryCleanup();
                return false;
            }
            var work = preparing;
            if (work == null) return false;
            try
            {
                for (int i = 0; i < ProbesPerUpdate; i++)
                {
                    if (work.Installation.MoveNext())
                    {
                        work.Attempted = work.Installation.Current;
                        continue;
                    }
                    work.Installation.Dispose();
                    preparing = null;
                    History!.Calibration = probes!.Calibration;
                    if (work.Focused != null)
                        History.Focused = work.Focused.Evidence(work.Catalog!, work.Targets, probes);
                    if (methodCatalog != null && methodCatalog != work.Catalog)
                        probes.Trace.Publish(methodCatalog);
                    attach?.Invoke(sampling!);
                    if (disposed) throw new ObjectDisposedException(nameof(CaptureSession));
                    if (sampling?.Counters != null) History.Catalog = sampling.Counters.Catalog;
                    incrementalCleanup = true;
                    CommitArm(work.Reservation, work.Number, work.Checkpoints, CurrentSegment!, work.Warning, work.Focused);
                    return true;
                }
                return false;
            }
            catch (Exception setupError)
            {
                if (phase == CaptureState.Arming)
                {
                    try { Retire(null); }
                    catch (Exception cleanupError) { throw new AggregateException(setupError, cleanupError); }
                }
                throw;
            }
        }
    }
}
