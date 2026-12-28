// Sounding · Probe installation and calibration
//
// Purpose
//   Measure the empty wrapper and exercise an explicit set of selected bodies.
// Responsibilities
//   Isolate installation failures and transfer every attempted patch to capture cleanup.
//   Keep calibration separate from selected invocations and ordinary baseline recordings.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Sounding
{
    internal sealed class ProbeRun
    {
        private const int Batch = 2048, Rounds = 5;
        private readonly Dictionary<MethodInfo, ProbeCounts> installed = new Dictionary<MethodInfo, ProbeCounts>();
        internal IReadOnlyDictionary<MethodInfo, ProbeCounts> Installed => installed;
        private readonly Dictionary<MethodInfo, string> failed = new Dictionary<MethodInfo, string>();
        internal IReadOnlyDictionary<MethodInfo, string> Failed => failed;
        internal ProbeCalibration Calibration { get; private set; }
        internal InvocationTrace Trace { get; private set; } = null!;

        /// <summary>Supplies the same non-inlined body before and during calibration.</summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void Empty() { }

        /// <summary>Times one warmed batch in stopwatch ticks, using the same call site on both paths.</summary>
        private static long Measure(Action? call, int count)
        {
            long start = Stopwatch.GetTimestamp();
            if (call == null)
                for (int i = 0; i < count; i++) Empty();
            else
                for (int i = 0; i < count; i++) call();
            return Stopwatch.GetTimestamp() - start;
        }

        /// <summary>Requires exactly one completion per warmup and timed call before admitting real targets.</summary>
        private static ProbeCalibration Calibrate(CaptureSampling sampling, Action? empty, CaptureSegment capture)
        {
            var hook = ProbeHook.Create(0);
            sampling.Own(hook);
            var bare = new long[Rounds];
            var timed = new long[Rounds];
            var spans = new long[Rounds];
            Measure(empty, 256);
            for (int i = 0; i < Rounds; i++) bare[i] = Measure(empty, Batch);
            var method = (empty ?? Empty).Method;
            // Exercise the same stack and publication work without consuming a target sequence.
            hook.Counts.Trace = new InvocationTrace(capture, new SessionClock(), new[] { new MethodIdentity(method).Key },
                calibrationCalls: 256 + Rounds * Batch);
            hook.Install(method);
            Measure(empty, 256);
            for (int i = 0; i < Rounds; i++)
            {
                long start = hook.Counts.Ticks;
                timed[i] = Measure(empty, Batch);
                spans[i] = hook.Counts.Ticks - start;
            }
            if (hook.Counts.Calls != 256 + Rounds * Batch || hook.Counts.Exceptions != 0)
                throw new InvalidOperationException("Empty-call probe count mismatch.");
            hook.Dispose();
            Array.Sort(bare);
            Array.Sort(timed);
            Array.Sort(spans);
            return new ProbeCalibration(Batch, Rounds, bare[Rounds / 2], timed[Rounds / 2], spans[Rounds / 2]);
        }

        /// <summary>Installs an explicit, bounded plan on the game thread while the session is arming.</summary>
        /// <param name="sampling">Current capture's retryable registration owner.</param>
        /// <param name="targets">Selected managed methods. Duplicate entries share one installation.</param>
        /// <param name="empty">Optional offline wrapper used to simulate Harmony dispatch.</param>
        /// <param name="capture">Identity and generation assigned at arm.</param>
        /// <param name="clock">Shared heartbeat clock, also readable on worker threads.</param>
        /// <param name="catalog">Latest discovery, or null for an explicit plan without discovery.</param>
        /// <param name="begin">For interactive setup, assigns the first segment after the last patch attempt.</param>
        /// <returns>A game-thread cursor yielding the attempted count before each distinct target.</returns>
        /// <remarks>Advance through completion before opening admission. Failed calibration or rollback aborts setup.
        /// An isolated target failure leaves peers available. The sampling owner retains all cleanup responsibility.</remarks>
        internal IEnumerator<int> Install(CaptureSampling sampling, MethodInfo[] targets, Action? empty,
            CaptureSegment capture, SessionClock clock, MethodCatalog? catalog, Func<CaptureSegment>? begin)
        {
            if (targets.Length == 0 || targets.Length > BroadPlan.Budget)
                throw new ArgumentOutOfRangeException(nameof(targets));
            Calibration = Calibrate(sampling, empty, capture);
            var keys = new List<(Guid, int)>();
            var seen = new HashSet<MethodInfo>();
            foreach (var target in targets)
            {
                if (!seen.Add(target)) continue;
                yield return installed.Count + failed.Count;
                // At cutoff this probe would still be open on the sealing thread. Keep the
                // attempted key in coverage and leave real open calls subject to truncation.
                if (Plugin.OwnsCutoff(target))
                {
                    failed.Add(target, "RecorderBoundary");
                    continue;
                }
                var hook = ProbeHook.Create(installed.Count);
                hook.Counts.Closed = true;
                hook.Counts.Slot = installed.Count;
                hook.Counts.Floor = Calibration.Floor * clock.Frequency / Stopwatch.Frequency;
                sampling.Own(hook);
                try
                {
                    var key = new MethodIdentity(target).Key;
                    hook.Install(target);
                    keys.Add(key);
                }
                catch (Exception error)
                {
                    hook.Dispose();
                    failed.Add(target, error.GetType().Name);
                    continue;
                }
                installed.Add(target, hook.Counts);
            }
            var failures = catalog == null || failed.Count == 0 ? null : catalog.Bodies
                .Where(b => failed.ContainsKey((MethodInfo)b.Identity.Method))
                .ToDictionary(b => b.Identity.Key, b => failed[(MethodInfo)b.Identity.Method]);
            Trace = new InvocationTrace(begin?.Invoke() ?? capture, clock, keys, failed: failures)
                { FloorMilliseconds = Calibration.Floor * 1000 / Stopwatch.Frequency };
            if (catalog != null) Trace.Publish(catalog);
            foreach (var counts in installed.Values) counts.Trace = Trace;
        }

        /// <summary>Opens target counters only after every provider has finished attaching.</summary>
        internal void Open()
        {
            foreach (var counts in installed.Values) counts.Closed = false;
        }

        /// <summary>Closes admission before cleanup, including on a partially installed run.</summary>
        internal void Close(bool drain)
        {
            Trace?.Close(drain);
            foreach (var counts in installed.Values)
            {
                counts.Closed = true;
                // A wrapper still in the game must not keep the entire retired pool alive.
                counts.Trace = null;
            }
        }
    }
}
