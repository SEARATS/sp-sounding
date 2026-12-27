// Sounding · Mod ranking verification
//
// Purpose
//   Detect missing zero frames, incorrect clipping, merged workers, and reassigned probe slots.
// Responsibilities
//   Exercise the real admission and finalizer paths through simulated Harmony dispatch.
//   Compare live, sealed, and independently decoded data with hand-counted timelines.

using System.Diagnostics;
using System.Reflection;
using HarmonyLib;
using Sounding;
using static WriterFixture;

internal static class RankingFixture
{
    private static readonly MethodInfo Helper = typeof(OwnershipFixture).GetMethod("Local")!;
    private static readonly MethodInfo Update = typeof(DualEntry).GetMethod("Update", Type.EmptyTypes)!;

    /// <summary>Runs the production hooks with a controlled clock.</summary>
    private static void Call(MethodInfo method, Action body)
    {
        var hook = Harmony.Wrappers[method];
        hook.Enter(out var state);
        try { body(); }
        finally { hook.Exit(ref state, null); }
    }

    /// <summary>Checks both final formats and the separate no-probe fallback.</summary>
    internal static void Run()
    {
        foreach (var format in new[] { CaptureFormat.Uncompressed, CaptureFormat.Compressed })
            RoundTrip(format);
        Work();
    }

    /// <summary>Keeps a call open over an ownership change, reuses slots, and then clears coverage.</summary>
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
            MethodCatalog Scan(int revision) =>
                new CatalogScan().Read(typeof(OwnershipFixture), [Helper.Module.Assembly], revision);
            var a = new MethodIdentity(Helper).Key;
            var b = new MethodIdentity(Update).Key;
            Harmony.Targets[typeof(DualEntry).GetMethod("Yield")!] = new Patches { Prefixes = [new("fixture.anchor", Helper)] };
            session.PublishMethods(Scan(1));
            var run = session.StartProbed([Helper, Update], ProbeFixture.Empty);
            var id = session.CaptureId!.Value;
            void Beat(long tick)
            {
                now = tick;
                sampling!.Heartbeat(FrameBoundary.PlayerLoopStart, false);
            }
            void Mark(bool begin)
            {
                Check(session.MarkPhase(null, id, begin ? PhaseAction.Begin : PhaseAction.End,
                    begin ? null : session.History!.Phases.Active!.Start.Id, begin ? "scope" : null,
                    begin ? "General" : null, null, out _, out _) == null, "Phase boundary.");
            }
            run.Trace.Publish(Scan(2), [a]);
            Beat(100);
            Mark(true);
            now = 101;
            Call(Helper, () => now = 104);
            now = 105;
            Call(Helper, () =>
            {
                Beat(110);
                Mark(true);
                Harmony.Targets[typeof(DualEntry).GetMethod("Wait")!] = new Patches { Prefixes = [new("fixture.only", Helper)] };
                run.Trace.Publish(Scan(3), [b, a]);
                Call(Helper, () =>
                {
                    now = 111;
                    Mark(true);
                    now = 112;
                    Mark(false);
                    now = 113;
                });
            });
            Beat(120);
            Mark(false);
            run.Trace.Publish(Scan(4), [a, b]);
            now = 122;
            Task.Run(() => Call(Update, () => now = 124)).Wait();
            Call(Helper, () => now = 129);
            Beat(130);
            Beat(140);
            Mark(false);
            run.Trace.Publish(Scan(5), []);
            Call(Helper, () => now = 141);
            Beat(150);
            var panel = new CapturePanel();
            void Click(ViewCommand command, string? key = null) =>
                panel.Apply(command, id, startup, StartupGate.Ready, "", key);
            void Paint()
            {
                now += 250;
                panel.Refresh(session);
            }
            Click(ViewCommand.Panel);
            Paint();
            Check(panel.Ranking.Reductions == 0, "Hidden ranking ran.");
            Click(ViewCommand.SelectPhase, "P0001");
            Click(ViewCommand.ModsTab);
            Paint();
            Check(panel.Ranking.Reductions == 1 && panel.Ranking.Result!.Frames == 4, "Live panel scope.");
            var top = panel.Ranking.Rows[0];
            Check(top is { Entries: 2, Self: 8, Worst: 8 } && top.Methods.Count == 1 && top.Methods[0].Observed == 1,
                "Wrong default order, frame cost, or contributing method count.");
            Click(ViewCommand.Rank1, "stale");
            Check(panel.Ranking.Selected == null, "Accepted stale ranking.");
            Click(ViewCommand.Rank1, top.Id);
            Check(panel.Ranking.Selected == top && panel.Ranking.Rows.Single().Method?.Key == a, "Cannot inspect ranking.");
            Click(ViewCommand.RankProfile);
            Check(session.NextMod == top.Group, "Missing queued preset.");
            Click(ViewCommand.RankProfile);
            Check(session.NextMod == null, "Cannot clear the queued preset.");
            Click(ViewCommand.RankProfile);
            Click(ViewCommand.Scope);
            Paint();
            Check(panel.Ranking.Result!.Frames == 3, "Exclusive parent should exclude just its direct child.");
            Click(ViewCommand.Panel);
            Paint();
            Check(panel.Ranking.Reductions == 2, "Hidden refresh ran.");
            Verify(session.RankingEvidence!, session.History!.Frames, panel.Review);
            Check(session.Stop(), "Stop.");
            Click(ViewCommand.Panel);
            Paint();
            int closed = panel.Ranking.Reductions;
            Paint();
            Check(panel.Ranking.Reductions == closed && panel.Ranking.Selected?.Id == top.Id, "Lost frozen selection or cache.");
            Verify(session.RankingEvidence!, session.Frozen!.History.Frames, panel.Review);
            Harmony.Targets.Clear();
            string path = Save(session, root);
            var reopened = CaptureReader.Open(path);
            var review = OfflineReview.Open(RecordingRecovery.Open(path));
            Check(review.Inspect(ViewCommand.SelectPhase, "P0001") && review.Inspect(ViewCommand.Scope), "Reopen scope.");
            Verify(reopened.Ranking!, reopened.Frames, review);
            Check(session.Finish(id), "Release ranking capture.");
            session.StartCapture(ProbeFixture.Empty);
            Check(session.NextMod == null && session.History!.Focused != null && session.Cancel(),
                "One-shot focused arm did not consume the queued batch.");
            Console.WriteLine($"PASS {format} live, frozen, reopened · direct 8 ticks, shared 3/5, worker 2, " +
                "exclusive 3 frames, inclusive 4, entry binding, slot reuse, and cleared coverage");
            if (format == CaptureFormat.Uncompressed)
            {
                string csv = Path.Combine(path, RankingFile.Calls);
                var lines = File.ReadAllLines(csv);
                foreach (var (column, value) in new[] { (4, 99), (4, 3), (3, 1), (5, 99), (8, 1), (0, 33) })
                {
                    var copy = lines.ToArray();
                    var row = lines[1].Split(',');
                    row[column] = value.ToString();
                    copy[1] = string.Join(',', row);
                    File.WriteAllLines(csv, copy);
                    ReopenFixture.Refresh(path);
                    Throws<InvalidDataException>(() => CaptureReader.Open(path));
                }
            }
        }
        finally
        {
            Harmony.Targets.Clear();
            Directory.Delete(root, true);
        }
    }

    /// <summary>Asserts the same timeline without relying on slot order or current registrations.</summary>
    private static void Verify(ProbeEvidence source, IHistoryView<FrameRecord> frames, PhaseReview review)
    {
        var entries = source.Read().ToArray();
        var parent = entries.Single(c => c.Start == 105);
        var child = entries.Single(c => c.Start == 110);
        Check(entries.Length == 5 && parent.Method.Basis == OwnershipBasis.PatchGuid &&
            parent.Method.Targets.Count == 1 && child.Method.Basis == OwnershipBasis.Shared &&
            child.Method.Targets.Count == 2 && child.Method.Candidates.Contains(nameof(DualEntry)) &&
            child.Method.Candidates.Contains(nameof(PatchOnly)) &&
            child.ParentSequence == parent.Id.Sequence && child.Id.Lane == parent.Id.Lane &&
            source.Revisions.Select(r => r.Coverage).SequenceEqual([1, 2, 3, 3, 4]),
            $"Entry reference changed. {entries.Length} calls, {parent.Method.Basis}/{child.Method.Basis}, " +
            $"targets {parent.Method.Targets.Count}/{child.Method.Targets.Count}, {child.ParentSequence}, " +
            $"coverage {string.Join('/', source.Revisions.Select(r => r.Coverage))}.");
        var exclusive = new ModRanking(source, frames, review.RankingSlices());
        var inclusive = new ModRanking(source, frames, [(100, 140)]);
        RankRow Shared(ModRanking ranking, int revision) => ranking.Mods.Single(m =>
            m.Group == ProbeRevision.Shared && m.Revision.Revision == revision);
        var direct = inclusive.Mods.Single(m => m.Revision.Revision == 2 && m.Instrumented == 1);
        Check(direct is { Frames: 1, Self: 8, Entries: 2, Worst: 8, WorstFrame: 1, Observed: 1 } &&
            !inclusive.Gap && inclusive.Frames == 4 && exclusive.Frames == 3 &&
            Shared(inclusive, 3) is { Self: 8, LastRevision: 4, Observed: 1, Entries: 2 } &&
            Shared(exclusive, 3).PerFrame == 2.5 && Shared(exclusive, 3).Worst == 5 &&
            Shared(inclusive, 3).PerFrame == 8.0 / 3, "Coverage, zero frame, or double counting.");
        var worker = new ModRanking(source, frames, review.RankingSlices(), exclusive.Workers.Single().Key);
        Check(worker.Mods.Sum(m => m.Self) == 2 && exclusive.Mods.Sum(m => m.Self) == 13, "Worker merged.");
        var zero = new ModRanking(source, frames, review.RankingSlices(), frame: 4);
        Check(Shared(zero, 3) is { PerFrame: 0, Entries: 0, Frames: 1 } &&
            zero.Mods.Any(m => m.Instrumented == 0 && m.PerFrame == null), "Zero confused with missing.");
    }

    /// <summary>Compares selective clipping with a hand-counted timeline and measures refresh scratch.</summary>
    private static void Work()
    {
        var capture = new CaptureSegment(Guid.NewGuid(), Guid.NewGuid(), 1, 1, 0);
        var frames = new HistoryRing<FrameRecord>(5);
        for (int i = 0; i < 5; i++)
            frames.Append(new FrameRecord(capture, i + 1, 10 * i, 10 * i + 10, false, default, default));
        var method = new ProbeMethod((Guid.NewGuid(), 0x06000001), 1, "Unknown");
        var failed = new ProbeMethod((Guid.NewGuid(), 0x06000002), 1, "Skipped", failure: "NotSupportedException");
        var revision = new ProbeRevision(1, true, new() { [ProbeRevision.Unknown] = 3 }, [method, failed], null);
        Invocation Entry(long number, long parent, long start, long end, long children) =>
            new((capture.CaptureId, 1, 1, 0, number), parent, method, start, end, children, false, false);
        Invocation[] calls = [Entry(1, 0, 1, 38, 1), Entry(2, 1, 4, 33, 0)];
        var source = new ProbeEvidence(capture.CaptureId, 1, 1, [revision], () => calls, () => false);
        var clipped = new ModRanking(source, frames, [(2, 10), (30, 50)]);
        Check(clipped.Mods.Single() is { Frames: 3, Self: 16, Entries: 1, Worst: 8, Clipped: 2,
                Eligible: 3, Instrumented: 1, Observed: 1, Failed: 1 } &&
            clipped.Mods.Single().Methods.Single(row => row.Method == failed).PerFrame == null &&
            RankingPanel.Metrics(clipped.Mods.Single(), 1000).Contains("1 unselected"),
            "Disjoint clipped work, recursion, or entry count.");
        var lost = new ProbeEvidence(capture.CaptureId, 1, 1, [revision], () => calls.Take(1), () => false);
        Check(new ModRanking(lost, frames, [(0, 50)]).Mods.Single().PerFrame == null, "Missing child ranked.");
        var resolved = new ProbeMethod(method.Key, 2, "Known", OwnershipBasis.EntryType, "Plugin", "example");
        var next = new ProbeRevision(2, false, new() { ["example"] = 1 }, [resolved], revision) { Start = 15 };
        var changed = new ProbeEvidence(capture.CaptureId, 1, 1, [revision, next],
            () => [Entry(1, 0, 1, 9, 0)], () => false);
        var owners = new ModRanking(changed, frames, [(0, 50)]);
        Check(next.Coverage == revision.Coverage && owners.Excluded == 1 &&
            owners.Mods[0] is { Frames: 1, PerFrame: 8 } && owners.Mods[1] is { Frames: 3, PerFrame: 0 },
            "Reassigned owner inherited its predecessor's coverage.");
        calls = Enumerable.Range(1, 10000).Select(i => Entry(i, 0, 1, 1, 0)).ToArray();
        ModRanking Rank() => new(source, frames, [(0, 50)]);
        _ = Rank();
        long start = GC.GetAllocatedBytesForCurrentThread();
        long stamp = Stopwatch.GetTimestamp();
        var result = Rank();
        long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
        Check(result.Mods.Single().Entries == calls.Length && bytes < 64000, "Refresh grew per entry.");
        Console.WriteLine($"PASS 10,000 entries, {bytes} managed bytes, {Stopwatch.GetElapsedTime(stamp).TotalMilliseconds:0.000} ms. Hidden tab zero reductions.");
    }
}
