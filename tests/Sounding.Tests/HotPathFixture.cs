// Sounding · Hot path verification
//
// Purpose
//   Detect invented ancestry, reused selections, sibling sums, and inconsistent review scopes.
// Responsibilities
//   Drive measured wrappers, compare both final formats, and test retained loss independently.

using System.Diagnostics;
using System.Reflection;
using HarmonyLib;
using Sounding;
using static WriterFixture;

internal static class HotPathFixture
{
    /// <summary>Checks the two branching examples, selection recovery, and bounded failure cases.</summary>
    internal static void Run()
    {
        foreach (var format in new[] { CaptureFormat.Compressed, CaptureFormat.Uncompressed }) Branches(format);
        Coverage();
        Overwrite();
    }

    /// <summary>Runs the fixture's installed entry and exit around an actual nested workload.</summary>
    private static void Call(MethodInfo body, Action work)
    {
        var wrapper = Harmony.Wrappers[body];
        wrapper.Enter(out var state);
        try { work(); }
        finally { wrapper.Exit(ref state, null); }
    }

    /// <summary>Exercises clipping, a repeated recursive body, an overlapping worker, and two distinct branches.</summary>
    private static void Branches(CaptureFormat format)
    {
        string root = Scratch();
        try
        {
            long now = 100;
            var outer = typeof(DualEntry).GetMethod("Update", Type.EmptyTypes)!;
            var branch = typeof(OwnershipFixture).GetMethod("Shared")!;
            var leaf = typeof(PatchOnly).GetMethod("Filter")!;
            Harmony.Targets[typeof(DualEntry).GetMethod("Yield")!] = new Patches
            {
                Prefixes = [new("fixture.only", leaf), new("fixture.only", branch)],
                Postfixes = [new("fixture.anchor", branch)]
            };
            CaptureSampling? sampling = null;
            using var startup = new StartupSession(() => { }, new SessionClock(() => now, 1000, DateTimeOffset.UnixEpoch),
                attach: s => sampling = s);
            var session = startup.Captures;
            session.Format = format;
            session.ManualMode = RecordingMode.Continuous;
            session.PublishMethods(new CatalogScan().Read(typeof(OwnershipFixture), [outer.Module.Assembly], 1));
            session.StartProbed([outer, branch, leaf], ProbeFixture.Empty);
            var id = session.CaptureId!.Value;
            void Beat() => sampling!.Heartbeat(FrameBoundary.PlayerLoopStart, false);
            void Mark(string? closing) => Check(session.MarkPhase(null, id,
                closing == null ? PhaseAction.Begin : PhaseAction.End, closing, closing == null ? "Load" : null,
                closing == null ? "General" : null, null, out _, out _) == null, "Phase boundary.");
            Beat();
            Mark(null);
            Call(outer, () =>
            {
                now++;
                Call(branch, () =>
                {
                    now++;
                    Call(branch, () => now += 3);
                    Mark(null);
                    Call(branch, () => { now++; Beat(); now += 2; });
                    Mark("P0002");
                    Call(branch, () => now += 3);
                });
                Call(leaf, () =>
                {
                    Task.Run(() => Call(leaf, () => now += 3)).Wait();
                    now += 3;
                });
            });
            Beat();
            Mark("P0001");
            Call(outer, () =>
            {
                now++;
                Call(branch, () =>
                {
                    now++;
                    Call(branch, () => now += 3);
                    Call(branch, () => now += 3);
                });
                Call(leaf, () => now += 3);
                now++;
            });
            Beat();
            Check(now == 129, "Fixture timing.");
            var panel = new CapturePanel();
            var tab = panel.Ranking;
            void Paint() { now += 251; panel.Refresh(session); }
            void Click(ViewCommand command, string? target = null) =>
                panel.Apply(command, id, startup, StartupGate.Ready, root, target);
            void Pick(int row) => Click(ViewCommand.Rank1 + row, tab.History!.Target(tab.Entries[row]));
            void Jump(ViewCommand command) => Click(command, tab.History!.Target(tab.Current));
            Click(ViewCommand.Panel);
            Paint();
            Click(ViewCommand.ModsTab);
            Paint();
            Check(!tab.Result!.HasInvocations, "Hidden history ran.");
            Click(ViewCommand.HotPath);
            Check(!tab.Result.HasInvocations, "Reduction on click.");
            Paint();
            string live = Verify(tab.Result, session.RankingEvidence!, session.History!.Frames);
            Check(tab.Visible == 2 && tab.History!.Score == 7, "Winner page.");
            Click(ViewCommand.Rank1, "obsolete");
            Check(tab.View == CallView.HotPath, "Stale click selected a replacement.");
            Pick(0);
            Check(tab.Visible == 2 && tab.Bookmark?.Id.Sequence == 1, "Children.");
            Pick(1);
            Check(tab.Bookmark?.Id.Sequence == 6 && tab.CallStatus!.Contains("duration 6 ms"), "Wrong child.");
            Jump(ViewCommand.InvocationParent);
            Check(tab.Bookmark?.Id.Sequence == 1, "Parent.");
            Click(ViewCommand.RankBack);
            Jump(ViewCommand.InvocationMethod);
            Paint();
            Check(tab.Rows.Single().Method!.Key == new MethodIdentity(leaf).Key &&
                tab.Rows[0].Timing?.Entries == 2, "Method.");
            Click(ViewCommand.Invocations);
            Check(tab.Count == 2, "Method history.");
            Click(ViewCommand.RankBack);
            Click(ViewCommand.RankBack);
            Jump(ViewCommand.InvocationFrame);
            Paint();
            Check(tab.Result?.Frame == 2 && tab.History?.Score == 6, "Jump to first frame.");
            Click(ViewCommand.RankBack);
            Paint();
            Check(tab.Bookmark?.Id.Sequence == 6 && !tab.SingleFrame, "Frame Back.");
            Click(ViewCommand.CaptureTab);
            int reductions = tab.Reductions;
            Paint();
            Check(tab.Reductions == reductions, "Hidden view refreshed.");
            Click(ViewCommand.ModsTab);
            Paint();
            Check(session.Stop(), "Stop.");
            Paint();
            Check(Verify(tab.Result!, session.RankingEvidence!, session.Frozen!.History.Frames) == live, "Frozen.");
            var frozen = tab.History;
            Paint();
            Check(tab.History == frozen, "Repeated frozen reduction.");
            Click(ViewCommand.SelectPhase, "P0001");
            Click(ViewCommand.Scope);
            Paint();
            Click(ViewCommand.HotPath);
            Paint();
            Check(tab.History!.Score == 7 && !tab.History[3].Visible, "Exclusive phase.");
            Click(ViewCommand.Invocations);
            Check(tab.Count == 5 && tab.Visible == 4, "Virtual page.");
            Click(ViewCommand.RankNext);
            Check(tab.Visible == 1, "Last page.");
            Pick(0);
            Check(tab.Bookmark is { Id.Sequence: 6, Phase: 1, Exclusive: true }, "Pinned selection.");
            var selection = tab.Bookmark!.Value;
            Click(ViewCommand.Export);
            for (int i = 0; i < 1000 && panel.ExportPending; i++) { Thread.Sleep(10); Paint(); }
            string saved = session.Frozen.PublishedPath ?? throw new InvalidOperationException(panel.Message);
            var file = CaptureReader.Open(saved);
            var source = file.Ranking!;
            Check(source.Selection.Equals(selection), "Export lost selection.");
            var original = OfflineReview.Open(RecordingRecovery.Open(saved));
            Check(original.Inspect(ViewCommand.SelectPhase, "P0001") && original.Inspect(ViewCommand.Scope),
                "Phase restore.");
            var restored = new ModRanking(source, file.Frames, original.RankingSlices()).Invocations();
            int index = restored.Find(selection);
            Check(index == 5 && restored[index].Binding.Revision == 1 && !restored[3].Visible &&
                restored[0].Inclusive == 14 && restored[index].ParentIndex == 0, "Wrong retained entry after reopen.");
            var reopened = new ModRanking(source, file.Frames, [(100, 129)]);
            Check(Verify(reopened, source, file.Frames) == live &&
                OfflineReview.Show(saved, ["selected-call", "hot", "invocation:0:6"]) == 0, "Reopened evidence.");
            Console.WriteLine($"PASS {format} · 7 over 5, two tied 6 ms paths, exclusive, worker, navigation, and reopen");
        }
        finally
        {
            Harmony.Targets.Clear();
            Directory.Delete(root, true);
        }
    }

    /// <summary>Compares identities and both clocks against the hand-counted trace independently of the UI.</summary>
    private static string Verify(ModRanking ranking, ProbeEvidence source, IHistoryView<FrameRecord> frames)
    {
        var h = ranking.Invocations();
        Check(h.Count == 11 && h.Score == 7 && h.Ties == 1 && h.Hot.SequenceEqual([0, 5]) &&
            h[1] is { Inclusive: 10, Self: 1 } && h[5] is { Parent: 1, Self: 6 } &&
            h.Range(0) == (1, 2) && h.Range(3) == (1, 2), "Largest inclusive branch or frame range.");
        var tie = new ModRanking(source, frames, [(100, 129)], frame: 3).Invocations();
        Check(tie.Score == 6 && tie.Ties == 2 && tie.Hot.SequenceEqual([6, 7, 8]), "Sequence tie.");
        var worker = new ModRanking(source, frames, [(100, 129)], ranking.Workers.Keys.Single()).Invocations();
        Check(worker.Score == 3 && worker[0].Parent == 0 && worker.Find(h.Select(0, 0, false)) == -1, "Worker.");
        return string.Join("\n", Enumerable.Range(0, h.Count).Select(i => h.Target(i) + h[i].Title + h.Describe(i, 1000)));
    }

    /// <summary>Confirms disjoint clipping, changing catalog ownership, partial exits, and lost relationships.</summary>
    private static void Coverage()
    {
        var segment = new CaptureSegment(Guid.NewGuid(), Guid.NewGuid(), 1, 1, 0);
        var frames = new HistoryRing<FrameRecord>(2);
        frames.Append(new FrameRecord(segment, 1, 0, 10, false, default, default));
        frames.Append(new FrameRecord(segment, 2, 10, 20, false, default, default));
        var old = new ProbeMethod((Guid.NewGuid(), 0x06000001), 1, "Old", OwnershipBasis.EntryType, "first", "a");
        var next = new ProbeMethod(old.Key, 2, "New", OwnershipBasis.EntryType, "second", "b");
        var one = new ProbeRevision(1, false, new() { ["a"] = 1 }, [old], null);
        var two = new ProbeRevision(2, false, new() { ["b"] = 1 }, [next], one) { Start = 3 };
        Invocation Entry(long seq, long parent, long start, long? end, long children = 0, bool truncated = false) =>
            new((segment.CaptureId, 1, 1, 0, seq), parent, start < 3 ? old : next, start, end, children, false, false, truncated);
        Invocation[] rows = [Entry(1, 0, 1, 9, 1), Entry(2, 1, 3, 6)];
        DetailLoss loss = 0;
        InvocationHistory Read(params (long, long)[] scope) => new ModRanking(new ProbeEvidence(
            segment.CaptureId, 1, 1, [one, two], () => rows, () => loss != 0, loss), frames, scope).Invocations();
        var h = Read((2, 4), (6, 8));
        Check(h.Score == 4 && h[0].Self == 3 && h[1].Self == 1 && h[0].Binding == old &&
            h[1].Binding == next && h[1].ParentIndex == 0, "Publication or disjoint coverage.");
        var selected = h.Select(1, 0, false);
        Check(h.Find(new InvocationSelection((segment.CaptureId, 2, 1, 0, 2), 0, false, null)) < 0, "Generation alias.");
        rows = [Entry(1, 0, 1, 3, 1), Entry(2, 1, 3, 3)];
        h = Read((3, 5));
        Check(h.Hot.SequenceEqual([0, 1]) && !h[0].Overlaps && h.Score == 0, "Zero-cost context.");
        rows = [Entry(1, 0, 3, 5), Entry(2, 0, 7, 9)];
        h = Read((0, 10));
        Check(h.Ties == 2 && h.Hot.Single() == 0, "Root entry tie.");
        rows = [Entry(1, 0, 3, null)];
        h = Read((0, 10));
        Check(h.Score == null && h[0].Pending && h[0].Self < 0, "Missing exit.");
        loss = DetailLoss.Truncation | DetailLoss.Overwrite;
        rows = [Entry(7, 0, 12, null, 0, true), Entry(3, 2, 4, 7), Entry(1, 0, 1, 9, 1)];
        h = Read((0, 20));
        Check(h.Score == null && h[0].Self < 0 && h[1].ParentIndex == -1 && h[1].Self == 3 &&
            h[2].Truncated && h.Find(selected) == -1 && h.Describe(1, 1000).Contains("Missing parent #2"),
            "Missing parent, child, or truncated exit.");
        Console.WriteLine("PASS ties, recursion, publication, disjoint scopes, zero-cost ancestor, missing child, and truncation");
    }

    /// <summary>Recycles the selected root's slot under a real child and measures the maximum retained index.</summary>
    private static void Overwrite()
    {
        long now = 0;
        var segment = new CaptureSegment(Guid.NewGuid(), Guid.NewGuid(), 1, 1, 0);
        var trace = new InvocationTrace(segment, new SessionClock(() => now, 1000, DateTimeOffset.UnixEpoch),
            [new MethodIdentity(typeof(DualEntry).GetMethod("Update", Type.EmptyTypes)!).Key]);
        trace.Publish(new CatalogScan().Read(typeof(OwnershipFixture), [typeof(DualEntry).Assembly], 1));
        var counts = new ProbeCounts { Trace = trace };
        var frames = new HistoryRing<FrameRecord>(1);
        frames.Append(new FrameRecord(segment, 1, 0, 10, false, default, default));
        ProbeCall root = default, child = default;
        trace.Enter(counts, ref root);
        now++;
        trace.Enter(counts, ref child);
        now += 3;
        trace.Exit(counts, child, false);
        trace.Exit(counts, root, false);
        ModRanking Read() => new ModRanking(trace.Evidence!, frames, [(0, 10)]);
        var selection = Read().Invocations().Select(0, 0, false);
        for (int i = 1; i < InvocationTrace.Capacity; i++)
        {
            ProbeCall leaf = default;
            trace.Enter(counts, ref leaf);
            trace.Exit(counts, leaf, false);
        }
        trace.Close(true);
        var storage = new List<RetainedCall[]>();
        var rank = Read();
        long before = GC.GetAllocatedBytesForCurrentThread();
        long start = Stopwatch.GetTimestamp();
        var h = rank.Invocations(storage);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Check(h.Count == InvocationTrace.Capacity && h.Score == null && h.Find(selection) == -1 &&
            h[0] is { Sequence: 2, Parent: 1, ParentIndex: -1, Self: 3 } &&
            h[h.Count - 1].Sequence == h.Count + 1 && rank.Invocations() == h &&
            storage.Sum(block => block.Length) == h.Count, "Recycled entry, gap, or index limit.");
        Console.WriteLine($"PASS {h.Count} calls · expired #1, retained #2 · {allocated} allocated bytes · " +
            $"{Stopwatch.GetElapsedTime(start).TotalMilliseconds:0.000} ms");
        var refresh = Read();
        before = GC.GetAllocatedBytesForCurrentThread();
        var refreshed = refresh.Invocations(storage);
        long warm = GC.GetAllocatedBytesForCurrentThread() - before;
        Check(warm < 64000 && refreshed.Count == h.Count, "Repeated page allocation.");
        Console.WriteLine($"PASS warm reuse · {warm} bytes");
    }
}
