// Sounding · Capture sampling registrations
//
// Purpose
//   Isolate callbacks and acquired resources by recording generation.
// Responsibilities
//   Forward observations while attached and unwind providers in reverse acquisition order.

using System;
using System.Collections.Generic;

namespace Sounding
{
    // Each arm gets its own callback target. A delayed callback cannot address a later capture.
    internal sealed class CaptureSampling
    {
        private CaptureSession? session;
        private List<IDisposable>? registrations;

        /// <summary>Connects a fresh callback target to the arming session.</summary>
        internal CaptureSampling(CaptureSession session) => this.session = session;

        /// <summary>Takes responsibility for cleanup or disposes a late registration immediately.</summary>
        /// <param name="registration">Handle acquired during setup, released in reverse registration order.</param>
        /// <remarks>Register each handle on the game thread before acquiring the next one.</remarks>
        /// <exception cref="ObjectDisposedException">The callback was already disconnected and disposal succeeded.</exception>
        internal void Own(IDisposable registration)
        {
            if (session == null)
            {
                registration.Dispose();
                throw new ObjectDisposedException(nameof(CaptureSampling));
            }
            (registrations ??= new List<IDisposable>()).Add(registration);
        }

        internal CounterSet? Counters { get; set; }
        internal MissionClock? Mission { get; set; }

        /// <summary>Forwards a player edge and its continuity flag while still connected.</summary>
        internal void Heartbeat(FrameBoundary boundary, bool skipped) =>
            session?.Heartbeat(this, boundary, skipped);

        /// <summary>Submits an explicit interval in session ticks with an optional on-demand memory probe.</summary>
        internal void SampleFrame(long start, long end, Func<long?>? readMemory = null) =>
            session?.SampleFrame(this, start, end, readMemory);

        /// <summary>Counts live targets only. Calibration and rolled-back attempts have already detached.</summary>
        internal int Remaining
        {
            get
            {
                int count = 0;
                if (registrations != null)
                    foreach (var item in registrations)
                        if (item is ProbeHook hook && hook.Attached) count++;
                return count;
            }
        }

        /// <summary>Disconnects and releases all registrations, retaining failures for an explicit retry.</summary>
        internal void Release() => Release(int.MaxValue);

        /// <summary>Disconnects all callbacks immediately and unwinds registrations in reverse order.</summary>
        /// <param name="probeLimit">Maximum probe registrations to release during this update.</param>
        /// <returns>True after the last registration has been removed.</returns>
        /// <exception cref="AggregateException">One or more detachments failed and remain available for retry.</exception>
        internal bool Release(int probeLimit)
        {
            // An externally retained callback must not keep the session or a later capture alive.
            session = null;
            Counters = null;
            Mission = null;
            if (registrations == null)
                return true;
            List<Exception>? failures = null;
            for (int i = registrations.Count - 1; i >= 0; i--)
            {
                if (registrations[i] is ProbeHook hook && hook.Attached && probeLimit-- == 0) break;
                try
                {
                    registrations[i].Dispose();
                    registrations.RemoveAt(i);
                }
                catch (Exception error)
                {
                    (failures ??= new List<Exception>()).Add(error);
                }
            }
            if (failures != null)
                throw new AggregateException("Capture sampling cleanup failed.", failures);
            if (registrations.Count != 0) return false;
            registrations = null;
            return true;
        }
    }
}
