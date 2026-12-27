// Sounding · Method statistics verification
//
// Purpose
//   Detect clipped samples, substituted thread or owner evidence, and invalid rank calculations.
// Responsibilities
//   Drive production probes on a controlled clock, compare both final formats, and
//   exercise missing and recycled detail independently of frame-normalized ranking.

using System.Diagnostics;
using System.Text.Json.Nodes;
using HarmonyLib;
using Sounding;
using static WriterFixture;

internal static class MethodStatisticsFixture
{
    /// <summary>Checks exact units, compatibility, loss handling, and scratch use.</summary>
    internal static void Run()
    {
        foreach (var format in new[] { CaptureFormat.Uncompressed, CaptureFormat.Compressed }) RoundTrip(format);
        Intervals();
        Rollover();
    }

    /// <summary>Checks the live panel, sealed export, and independent reader on the same measured entries.</summary>
    private static void RoundTrip(CaptureFormat format)
    {
        string root = Scratch();
        try
        {
            long now = 100;
            CaptureSampling? sampling = null;
            using var startup = new StartupSession(() => { }, new SessionClock(() => now, 1000, DateTimeOffset.UnixEpoch),
                attach: s => sampling = s);
            var session = startup.Captures;
            session.Format = format;
            session.ManualMode = RecordingMode.Continuous;
            var method = typeof(DualEntry).GetMethod("Update", Type.EmptyTypes)!;
            session.PublishMethods(new CatalogScan().Read(typeof(OwnershipFixture), [method.Module.Assembly], 1));
            session.StartProbed([method], ProbeFixture.Empty);
            var wrapper = Harmony.Wrappers[method];
            void Beat() => sampling!.Heartbeat(FrameBoundary.PlayerLoopStart, false);
            Beat();
            for (int n = 100; n > 0; n--)
            {
                wrapper.Enter(out var state);
                now += n;
                wrapper.Exit(ref state, null);
                Beat();
            }
            now += 10;
            Beat();
            var panel = new CapturePanel();
            void Click(ViewCommand command, string? key = null) =>
                panel.Apply(command, session.CaptureId!.Value, startup, StartupGate.Ready, "", key);
            void Paint()
            {
                now += 250;
                panel.Refresh(session);
            }
            Click(ViewCommand.Panel);
            Paint();
            Click(ViewCommand.ModsTab);
            Paint();
            var top = panel.Ranking.Rows[0];
            Check(top is { Entries: 100, Frames: 101 } && top.Methods[0].Timing == null, "Hidden method work.");
            Click(ViewCommand.Rank1, top.Id);
            Paint();
            string Verify(RankRow row)
            {
                Check(row is { Entries: 100, Frames: 101, Self: 5050 } &&
                    row.Timing is { Entries: 100, Slices: 1, Partial: false, FloorMilliseconds: >= 0 },
                    "Scope or floor differs.");
                foreach (var metric in new[] { row.Timing!.Inclusive, row.Timing.Self })
                    Check(metric is { Valid: 100, Overlap: 5050, Total: 5050, Mean: 50.5, Minimum: 1, Maximum: 100,
                        Median: 50, P95: 95, P99: 99 }, "Unexpected count, total, mean, extrema, or nearest rank.");
                string text = RankingPanel.Metrics(row, 1000);
                Check(text.Contains("p50 50") && text.Contains("p95 95") && text.Contains("p99 99"), "Rank display.");
                return text;
            }
            string live = Verify(panel.Ranking.Rows.Single());
            Check(session.Stop(), "Stop failed.");
            Paint();
            var frozen = panel.Ranking.Rows.Single();
            Check(Verify(frozen) == live, "Frozen result changed.");
            Paint();
            Check(panel.Ranking.Rows.Single() == frozen, "Frozen cache lost.");
            string path = Save(session, root);
            var reopened = CaptureReader.Open(path);
            var rank = new ModRanking(reopened.Ranking!, reopened.Frames, [(100, 5160)]);
            var rows = rank.Mods.Single(m => m.Instrumented > 0).Methods;
            rank.Measure(rows, 1000);
            Check(Verify(rows.Single()) == live, "Reopened result changed.");
            Console.WriteLine($"PASS {format} live, frozen, reopened\n{live}");
            if (format == CaptureFormat.Uncompressed) Compatibility(path);
        }
        finally { Directory.Delete(root, true); }
    }

    /// <summary>Changes metadata with refreshed digests so the semantic validator must reject invalid fields.</summary>
    private static void Compatibility(string path)
    {
        string metadata = Path.Combine(path, RankingFile.Metadata);
        var root = JsonNode.Parse(File.ReadAllText(metadata))!.AsObject();
        var contract = root["method_statistics"]!.AsObject();
        void SaveJson()
        {
            File.WriteAllText(metadata, root.ToJsonString());
            ReopenFixture.Refresh(path);
        }
        foreach (var (name, value) in new[] { ("version", 2), ("calibration_hz", 0), ("loss_flags", 1) })
        {
            var saved = contract[name];
            contract[name] = value;
            SaveJson();
            Throws<InvalidDataException>(() => CaptureReader.Open(path));
            contract[name] = saved;
        }
        root.Remove("method_statistics");
        SaveJson();
        var old = CaptureReader.Open(path);
        Check(old.Ranking is { FloorMilliseconds: null } && old.Ranking.Read().Count() == 100, "Earlier ranking unreadable.");
        Console.WriteLine("PASS legacy ranking, invalid statistics version, clock, and loss reasons");
    }

    /// <summary>Wraps the real pool and the frame history, then measures the retained subset twice.</summary>
    private static void Rollover()
    {
        long now = 0;
        var segment = new CaptureSegment(Guid.NewGuid(), Guid.NewGuid(), 1, 1, now);
        var frames = new HistoryRing<FrameRecord>(1);
        var method = typeof(DualEntry).GetMethod("Update", Type.EmptyTypes)!;
        var trace = new InvocationTrace(segment, new SessionClock(() => now, 1000, DateTimeOffset.UnixEpoch),
            [new MethodIdentity(method).Key]);
        trace.Publish(new CatalogScan().Read(typeof(OwnershipFixture), [method.Module.Assembly], 1));
        var counts = new ProbeCounts { Trace = trace };
        frames.Append(new FrameRecord(segment, 1, 0, 1, false, default, default));
        for (int i = 0; i <= InvocationTrace.Capacity; i++)
        {
            ProbeCall call = default;
            trace.Enter(counts, ref call);
            now++;
            trace.Exit(counts, call, false);
        }
        frames.Append(new FrameRecord(segment, 2, 1, now, false, default, default));
        void Inspect()
        {
            var ranking = new ModRanking(trace.Evidence!, frames, [(0, now)]);
            var rows = ranking.Mods.Single(m => m.Instrumented > 0).Methods;
            ranking.Measure(rows, 1000);
            Check(rows[0] is { PerFrame: null, Timing: { Partial: true, Loss: DetailLoss.Overwrite,
                Entries: InvocationTrace.Capacity, Self: { Valid: InvocationTrace.Capacity, P99: 1 },
                Inclusive.Total: InvocationTrace.Capacity } }, "Recycled calls lost, duplicated, or reported as complete history.");
        }
        Inspect();
        trace.Close(true);
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        long stamp = Stopwatch.GetTimestamp();
        Inspect();
        bytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
        Console.WriteLine($"PASS {trace.Used} retained calls, {trace.Overwritten} overwritten, " +
            $"{bytes} warm bytes, {Stopwatch.GetElapsedTime(stamp).TotalMilliseconds:0.000} ms");
    }

    /// <summary>Checks the two metric populations independently, including recursion and a recycled lane.</summary>
    private static void Intervals()
    {
        var capture = new CaptureSegment(Guid.NewGuid(), Guid.NewGuid(), 1, 1, 0);
        var frames = new HistoryRing<FrameRecord>(2);
        frames.Append(new FrameRecord(capture, 1, 0, 10, false, default, default));
        frames.Append(new FrameRecord(capture, 2, 10, 20, false, default, default));
        var method = new ProbeMethod((Guid.NewGuid(), 0x06000001), 1, "Outer");
        var child = new ProbeMethod((Guid.NewGuid(), 0x06000002), 1, "Inner");
        var failed = new ProbeMethod((Guid.NewGuid(), 0x06000003), 1, "Failed", failure: "Rejected");
        var revision = new ProbeRevision(1, false, new() { [ProbeRevision.Unknown] = 4 }, [method, child, failed], null);
        Invocation Call(long n, long parent, long start, long? end, long children = 0, ProbeMethod? target = null,
            int lane = 0) => new((capture.CaptureId, 1, 1 + lane, lane, n), parent, target ?? method, start, end,
                children, false, false, end == null);
        Invocation[] calls = [Call(1, 0, 1, 9, 1), Call(2, 1, 3, 6, target: child), Call(1, 0, 1, 8, lane: 1)];
        var full = new (long, long)[] { (0, 20) };
        DetailLoss loss = DetailLoss.None;
        RankRow[] Analyze((long, long)[]? scope = null, int lane = -1, long? frame = null)
        {
            var source = new ProbeEvidence(capture.CaptureId, 1, 1, [revision], () => calls,
                () => loss != DetailLoss.None, loss, 1.0);
            var ranking = new ModRanking(source, frames, scope ?? full, lane, frame);
            var rows = ranking.Mods.Single().Methods.ToArray();
            ranking.Measure(rows, 1000);
            return rows;
        }
        MethodStatistics First((long, long)[]? scope = null) => Analyze(scope)[0].Timing!;
        Check(First() is { Inclusive.Total: 8, Self.Total: 5 } && Analyze(lane: 1)[0].Timing is
            { Thread: 2, Self.Total: 7 }, "Parent or worker merged.");
        Check(First([(2, 4), (6, 8)]) is { Clipped: 1, Entries: 0, Inclusive: { Overlap: 4, Valid: 0 },
            Self: { Overlap: 3, Valid: 0 } }, "Disjoint child overlap.");
        Check(First([(1, 4), (4, 9)]) is { Entries: 1, Self.Total: 5 }, "Contiguous slices.");
        var idle = Analyze(frame: 2);
        Check(idle[0].Timing is { Entries: 0, Self.Mean: null } && RankingPanel.Metrics(idle[0], 1000).Contains("no calls") &&
            RankingPanel.Metrics(idle[2], 1000).Contains("Probe failed") &&
            RankingPanel.Metrics(idle[0].Mod!, 1000).Contains("1 unselected"), "Idle, failed, or unselected conflated.");
        calls = [Call(1, 0, 1, 9)];
        Check(First([(2, 4), (6, 8)]) is { Entries: 0, Inclusive.Overlap: 4, Self.Overlap: 4, Self.Valid: 0 },
            "Clipping created a sample.");
        calls = [Call(1, 0, 1, 9, 1), Call(2, 1, 3, 6), Call(3, 0, 9, 9)];
        Check(First() is { Inclusive.Total: 11, Self: { Total: 8, Valid: 3, Minimum: 0, NearFloor: 1 } },
            "Recursion or zero duration.");
        loss = DetailLoss.Overwrite | DetailLoss.Truncation;
        calls = [Call(9, 0, 15, null), Call(8, 0, 11, 13), Call(6, 4, 1, 9, 1)];
        Check(First() is { Partial: true, MissingParents: 1, Truncated: 1, Entries: 3,
            Inclusive: { Valid: 2, Total: 10 }, Self: { Valid: 1, Total: 2, Missing: 2 } },
            "Missing child invalidated inclusive or missing exit became a short call.");
        Console.WriteLine("PASS 8/3/5 ms, recursion, worker, disjoint 4 ms, idle, failed, missing child, truncation, and loss");
        loss = DetailLoss.None;
        calls = Enumerable.Range(1, 10000).Select(i => Call(i, 0, 1, 1)).ToArray();
        _ = First();
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        long stamp = Stopwatch.GetTimestamp();
        var measured = First();
        bytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
        Check(measured.Self.Valid == calls.Length && bytes < 64000, "Unbounded warm page allocation.");
        Console.WriteLine($"PASS 10,000 method calls, {bytes} warm bytes, {Stopwatch.GetElapsedTime(stamp).TotalMilliseconds:0.000} ms");
    }
}
