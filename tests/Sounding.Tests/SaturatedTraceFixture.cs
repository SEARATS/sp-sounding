// Sounding · Maximum probe publication
//
// Purpose
//   Exercise a complete wrapped trace in the same recording as a deferred checkpoint.
// Responsibilities
//   Check writer exclusion, the actual submitted bytes, rolling limits, and every reopened entry.
//   The controlled capture clock is independent of the wall clock used to measure writes.

using System.Diagnostics;
using HarmonyLib;
using Sounding;
using static WriterFixture;

internal static class SaturatedTraceFixture
{
    private const int Bodies = 256, Rounds = 1025, Period = 600_000;
    private const long Origin = 10_000_000, Frequency = 10_000_000;

    /// <summary>Isolates the full-size directory publication from the identification workload.</summary>
    internal static void Run()
    {
        string root = Scratch();
        try { Publish(root); }
        finally { Directory.Delete(root, true); }
    }

    /// <summary>Holds one sealed writer across a second deadline, then drains and publishes under the default wait.</summary>
    private static void Publish(string root)
    {
        var methods = BroadDiscoveryFixture.Definitions(300);
        var owner = new CatalogEntry(typeof(SaturatedTraceFixture), [("stress.mod", "BepInEx instance", true)], null);
        var catalog = new MethodCatalog([owner], ["stress.mod"], methods.Select(method =>
            new CatalogBody(new MethodIdentity(method), Discovery.Unity, [],
                new CatalogOwnership(OwnershipBasis.EntryType, owner), null)), false, 0, 0, 1);
        long now = Origin;
        CaptureSampling sampling = null!;
        using var release = new ManualResetEventSlim(false);
        int submitted = 0;
        // Keep the real checkpoint pending until Stop has signalled drain.
        Task<string> Defer(Func<string> write)
        {
            submitted++;
            return Task.Run(() => { release.Wait(); return write(); });
        }
        using var session = new CaptureSession(new SessionClock(() => now, Frequency, DateTimeOffset.UnixEpoch),
            s => sampling = s, reserve: () => new SessionAllocation(52, null), submitCheckpoint: Defer)
        {
            InstallationRoot = root, ManualMode = RecordingMode.Continuous, ManualCheckpoints = new(30),
            Format = CaptureFormat.Uncompressed
        };
        session.PublishMethods(catalog);
        session.UseFocusedPreset(FocusedPreset.CreateBatch(catalog, "stress.mod", 1), _ => { });
        session.StartCapture(ProbeFixture.Empty);
        var schedule = session.Checkpoints!;
        var id = session.CaptureId!.Value;
        long before = WriteBudget.FinalBytes;
        Stopwatch elapsed;
        try
        {
            Check(Harmony.Wrappers.Keys.SequenceEqual(methods.Take(Bodies)), "Batch membership drifted.");
            var hooks = methods.Take(Bodies).Select(m => Harmony.Wrappers[m]).ToArray();
            sampling.Heartbeat(FrameBoundary.PlayerLoopStart, false);
            for (int round = 1; round <= Rounds; round++)
            {
                foreach (var hook in hooks)
                {
                    hook.Enter(out var state);
                    now += 100;
                    hook.Exit(ref state, null);
                }
                now = Origin + round * Period;
                sampling.Heartbeat(FrameBoundary.PlayerLoopStart, false);
                session.PollCheckpoints();
            }
            Check(submitted == 1 && schedule is { Busy: true, Skipped: 1, SealedSequence: 1 },
                "The busy deadline must count as a skip.");
            elapsed = Stopwatch.StartNew();
            Check(session.Stop() && session.State == CaptureState.Closing && schedule.Pacing.Draining &&
                Harmony.Wrappers.Count == 0, "Stop bypassed the checkpoint or leaked probes.");
        }
        finally { release.Set(); }

        var deadline = TimeSpan.FromSeconds(120);
        var checkpoint = schedule.Pending!.WaitAsync(deadline).GetAwaiter().GetResult();
        session.PollCheckpoints();
        var trace = session.Frozen!.Invocations!;
        Check(schedule is { Completed: 1, Busy: false, Failed: 0 } &&
            trace is { Used: 262144, Overwritten: 256, Truncated: 0, ThreadDrops: 0, DepthDrops: 0, PoolDrops: 0 },
            "Drain or pool accounting.");
        var files = new Meter();
        string path = new CaptureWriter(files).ExportAsync(session, id, root, "Stress")
            .WaitAsync(deadline - elapsed.Elapsed).GetAwaiter().GetResult();
        // Stop publishes a separate completion record after the sealed checkpoint drains.
        // It can race the directory writer and consumes the same final byte allowance.
        Check(session.Outcomes.Latest!.WaitAsync(deadline - elapsed.Elapsed).GetAwaiter().GetResult() == null,
            "Missing outcome.");
        elapsed.Stop();
        long charged = WriteBudget.FinalBytes - before;
        var previous = CheckpointReader.Open(checkpoint);
        Check(previous.CaptureId == id && previous.CutoffTicks == Origin + 30 * Frequency, "Wrong checkpoint.");
        var recording = CaptureReader.Open(path);
        var evidence = recording.Ranking!;
        Check(recording.Frames.Count == Rounds && evidence.Capture == id && evidence.Loss == DetailLoss.Overwrite,
            "Missing frames or overwrite flag.");
        var seen = new bool[InvocationTrace.Capacity];
        foreach (var call in evidence.Read())
        {
            long index = call.Id.Sequence - 1;
            int slot = (int)(index % Bodies);
            long expected = Origin + index / Bodies * Period + slot * 100;
            int position = checked((int)(index - Bodies));
            Check(position >= 0 && position < seen.Length && !seen[position] &&
                call.Method.Key == (methods[slot].Module.ModuleVersionId, methods[slot].MetadataToken) &&
                call.Start == expected && call.End == expected + 100 && call.ParentSequence == 0,
                "Lost, duplicated, or rebound invocation.");
            seen[position] = true;
        }
        Check(seen.All(x => x), "Incomplete final trace.");
        long final = Size(path), prior = Size(checkpoint);
        long outcome = new FileInfo(Directory.EnumerateFiles(root, "*.outcome.json", SearchOption.AllDirectories).Single()).Length;
        long csv = new FileInfo(Path.Combine(path, RankingFile.Calls)).Length;
        long submittedBytes = files.Events.Sum(e => (long)e.Bytes);
        Check(charged == final + outcome && submittedBytes == final && files.TraceBytes == csv && csv > 5_000_000,
            $"Charged {charged}, final {final}, outcome {outcome}, submitted {submittedBytes}, calls {files.TraceBytes}/{csv}.");
        // Charge both smaller publications in full to each window, including those across Stop.
        long one = files.Peak(1) + prior + outcome, ten = files.Peak(10) + prior + outcome;
        Check(one <= 5_000_000 && ten <= 30_000_000 && elapsed.Elapsed <= deadline, "Publication exceeded budget.");
        Console.WriteLine($"PASS {Bodies * Rounds} calls, 256 overwritten, {seen.Length} replayed, one busy skip. " +
            $"Checkpoint {prior} B, outcome {outcome} B, final {final} B including {csv} B of calls in {files.Events.Count} final writes. " +
            $"Upper bounds {one} B/1 s, {ten} B/10 s. Drain and export {elapsed.Elapsed.TotalMilliseconds:F1} ms.");
    }

    /// <summary>Counts all files in one closed publication, including the checksum list.</summary>
    private static long Size(string path) => Directory.EnumerateFiles(path).Sum(f => new FileInfo(f).Length);

    private sealed class Meter : PublicationFiles
    {
        internal readonly List<(long Tick, int Bytes)> Events = [];
        internal long TraceBytes;

        /// <summary>Intercepts actual paced output to the test directory below the hashing stream.</summary>
        internal override Stream Create(string path) =>
            new Sink(base.Create(path), this, Path.GetFileName(path) == RankingFile.Calls);

        /// <summary>Examines every half-open window ending at a submission, including nonaligned bursts.</summary>
        internal long Peak(int seconds)
        {
            int first = 0;
            long sum = 0, peak = 0;
            foreach (var e in Events)
            {
                while (e.Tick - Events[first].Tick >= seconds * Stopwatch.Frequency) sum -= Events[first++].Bytes;
                sum += e.Bytes;
                peak = Math.Max(sum, peak);
            }
            return peak;
        }
    }

    private sealed class Sink(Stream file, Meter meter, bool calls) : Stream
    {
        /// <summary>Times submission on the single writer without modifying application data.</summary>
        public override void Write(ReadOnlySpan<byte> data)
        {
            meter.Events.Add((Stopwatch.GetTimestamp(), data.Length));
            if (calls) meter.TraceBytes += data.Length;
            file.Write(data);
        }

        /// <summary>Measures both Stream overloads once.</summary>
        public override void Write(byte[] b, int offset, int count) => Write(b.AsSpan(offset, count));
        /// <summary>Forwards the publication flush.</summary>
        public override void Flush() => file.Flush();
        /// <summary>Closes the owned file before the publication rename.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing) file.Dispose();
            base.Dispose(disposing);
        }

        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => file.Length;
        public override long Position { get => file.Position; set => throw new NotSupportedException(); }
        /// <summary>Rejects reads from the recording sink.</summary>
        public override int Read(byte[] b, int offset, int count) => throw new NotSupportedException();
        /// <summary>Requires sequential publication.</summary>
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        /// <summary>Prevents truncation.</summary>
        public override void SetLength(long value) => throw new NotSupportedException();
    }
}
