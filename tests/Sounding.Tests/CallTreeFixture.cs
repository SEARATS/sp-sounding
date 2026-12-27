// Sounding · Measured call tree verification
//
// Purpose
//   Catch merged caller paths, guessed edges, lost selection, and duplicated inclusive costs.
// Responsibilities
//   Compare hand-counted simulated hooks with both exported formats. Exercise missing
//   evidence, historical owners, clipping, and bounded refresh work independently.

using System.Diagnostics;
using System.Reflection;
using HarmonyLib;
using Sounding;
using static WriterFixture;

internal static class CallTreeFixture
{
    /// <summary>Verifies tree navigation and directed costs from one source of measured calls.</summary>
    internal static void Run()
    {
        foreach (var format in new[] { CaptureFormat.Uncompressed, CaptureFormat.Compressed }) RoundTrip(format);
        Boundaries();
        DistinctPaths();
    }

    /// <summary>Provides an installed body without a discovered owner.</summary>
    public static void Unknown() { }

    /// <summary>Exercises production admission, timing, and retirement through the fixture Harmony dispatcher.</summary>
    private static void Call(MethodInfo method, Action body)
    {
        var wrapper = Harmony.Wrappers[method];
        wrapper.Enter(out var state);
        try { body(); }
        finally { wrapper.Exit(ref state, null); }
    }

    /// <summary>Reproduces the 2/1 shared helper split and a third owner's nested leaf in live and sealed data.</summary>
    private static void RoundTrip(CaptureFormat format)
    {
        var a = typeof(DualEntry).GetMethod("Update", Type.EmptyTypes)!;
        var b = typeof(PatchOnly).GetMethod("Filter")!;
        var shared = typeof(OwnershipFixture).GetMethod("Shared")!;
        var third = typeof(OwnershipFixture).GetMethod("Local")!;
        var unknown = typeof(CallTreeFixture).GetMethod(nameof(Unknown))!;
        string root = Scratch();
        try
        {
            Harmony.Targets[typeof(DualEntry).GetMethod("Yield")!] = new Patches
            {
                Prefixes = [new("fixture.only", b), new("fixture.only", shared), new("fixture.inactive", third)],
                Postfixes = [new("fixture.anchor", shared)]
            };
            long now = 100;
            CaptureSampling? sampling = null;
            using var startup = new StartupSession(() => { }, new SessionClock(() => now, 1000, DateTimeOffset.UnixEpoch),
                attach: s => sampling = s);
            var session = startup.Captures;
            session.Format = format;
            session.ManualMode = RecordingMode.Continuous;
            session.PublishMethods(new CatalogScan().Read(typeof(OwnershipFixture), [a.Module.Assembly], 1));
            session.StartProbed([a, b, shared, third, unknown], ProbeFixture.Empty);
            void Beat() => sampling!.Heartbeat(FrameBoundary.PlayerLoopStart, false);
            Beat();
            Check(session.MarkPhase(null, session.CaptureId!.Value, PhaseAction.Begin, null, "Paths", "General",
                null, out _, out _) == null, "Begin phase.");
            Call(a, () =>
            {
                now++;
                Call(shared, () =>
                {
                    now++;
                    Call(shared, () =>
                    {
                        now++;
                        Call(third, () => now += 3);
                        now++;
                    });
                    now += 2;
                });
                Call(shared, () => now += 4);
                now += 2;
            });
            Beat();
            Call(b, () =>
            {
                now++;
                Call(shared, () =>
                {
                    Task.Run(() => Call(third, () => now += 2)).Wait();
                    Call(unknown, () => now++);
                    now += 2;
                });
                now++;
            });
            Beat();
            Check(session.MarkPhase(null, session.CaptureId.Value, PhaseAction.End, "P0001", null, null,
                null, out _, out _) == null, "End phase.");
            Check(now == 122, "Unexpected fixture clock.");
            var panel = new CapturePanel();
            var tab = panel.Ranking;
            void Paint() { now += 250; panel.Refresh(session); }
            void Click(ViewCommand command, string? target = null) =>
                panel.Apply(command, session.CaptureId!.Value, startup, StartupGate.Ready, "", target);
            Click(ViewCommand.Panel);
            Paint();
            Click(ViewCommand.ModsTab);
            Paint();
            Check(!tab.Result!.HasCallTree, "Hidden tree reduced.");
            Click(ViewCommand.CallTree);
            Check(!tab.Result.HasCallTree, "Button performed a reduction.");
            Paint();
            string live = CheckPaths(tab.Result!, session.RankingEvidence!, session.History!.Frames);
            Click(ViewCommand.Rank1, "stale");
            Check(tab.Focus == null, "Stale click redirected.");
            void Expand(int index) => Click(ViewCommand.Rank1 + index, tab.Paths[index].Identity);
            Expand(0);
            Expand(0);
            string selected = tab.Focus!.Identity;
            Check(tab.Focus.Entries == 2 && tab.Paths.Single().Depth == 3, "Expansion lost recursion.");
            Click(ViewCommand.Callees);
            Expand(0);
            Check(tab.Paths.Single().Row.Group == "fixture.inactive", "Wrong third owner.");
            Click(ViewCommand.RankBack);
            Click(ViewCommand.RankBack);
            Check(tab.View == CallView.Tree && tab.Focus?.Identity == selected && tab.Paths.Single().Depth == 3,
                "Back lost the selected path or expansion.");
            Click(ViewCommand.Callers);
            Expand(0);
            Check(tab.Focus?.Depth == 1, "Caller did not lead to the parent.");
            for (int i = 0; i < 8 && tab.View != null; i++) Click(ViewCommand.RankBack);
            Check(tab.View == null, "Could not return to the ranking.");
            var owner = tab.Rows.Single(r => r.Group == ProbeRevision.Shared);
            Click(ViewCommand.Rank1, owner.Id);
            Click(ViewCommand.Rank1, tab.Rows.Single().Id);
            Check(tab.View == CallView.Callers && tab.Paths.Length == 3, "Method drill-down.");
            Check(session.Stop(), "Stop failed.");
            Paint();
            var frozen = tab.Result!;
            Check(tab.Paths.Length == 3 && CheckPaths(frozen, session.RankingEvidence!, session.Frozen!.History.Frames) == live,
                "Frozen paths differ.");
            Paint();
            Check(tab.Result == frozen && tab.Result.Calls() == frozen.Calls(), "Repeated frozen reduction.");
            Click(ViewCommand.SelectPhase, "P0001");
            Click(ViewCommand.Scope);
            Click(ViewCommand.Latest);
            Paint();
            Click(ViewCommand.RankFrame);
            Paint();
            Click(ViewCommand.RankLane);
            Paint();
            Click(ViewCommand.CallTree);
            Paint();
            Check(tab.Paths.Single() is { Self: 2, Parent: null }, "Pinned worker frame.");
            Expand(0);
            string workerPath = tab.Focus!.Identity;
            Click(ViewCommand.Callers);
            Click(ViewCommand.RankBack);
            Paint();
            Check(tab.Focus?.Identity == workerPath && tab.Lane == 1 && tab.Result?.Frame == 2 &&
                panel.Review is { Phase: 1, Exclusive: true, SelectedFrame: 2 } &&
                tab.CallStatus!.Contains("P0001 · Exclusive · frame 2 · Worker 1"), "Back changed selection.");
            var saved = Save(session, root);
            var file = CaptureReader.Open(saved);
            var scope = OfflineReview.Open(RecordingRecovery.Open(saved));
            Check(scope.Inspect(ViewCommand.SelectPhase, "P0001") && scope.Inspect(ViewCommand.Scope) &&
                scope.Inspect(ViewCommand.Latest), "Reopen worker scope.");
            var branch = new ModRanking(file.Ranking!, file.Frames, scope.RankingSlices(), 1, scope.SelectedFrame);
            Check(branch.Calls().Paths.Single().Identity == workerPath && branch.Frame == 2, "Reopened worker changed.");
            var reopened = new ModRanking(file.Ranking!, file.Frames, [(100, 122)]);
            Check(CheckPaths(reopened, file.Ranking!, file.Frames) == live, "Reopened paths differ.");
            Console.WriteLine($"PASS {format} live, frozen, reopened · A 2/12/7, B 1/5/4, recursion 1/5/2, third 1/3/3, " +
                "unresolved 1/1/1, worker 1/2/2, main self 22, and Back");
        }
        finally
        {
            Harmony.Targets.Clear();
            Directory.Delete(root, true);
        }
    }

    /// <summary>Checks both edge directions against independent costs, including a concurrent worker root.</summary>
    private static string CheckPaths(ModRanking rank, ProbeEvidence evidence, IHistoryView<FrameRecord> frames)
    {
        var tree = rank.Calls();
        var roots = tree.Rows(CallView.Tree).ToArray();
        Check(roots.Length == 2 && tree.Paths.Sum(n => n.Self) == 22 &&
            roots.Sum(n => n.Inclusive) == 22 && tree.Paths.Sum(n => n.Inclusive) > 22, "Double counting.");
        var helper = tree.Rows(CallView.Tree, focus: roots[0]).Single();
        var incoming = tree.Rows(CallView.Callers, helper.Row).ToArray();
        Check(incoming.Length == 3 && helper.Binding.Basis == OwnershipBasis.Shared &&
            helper.Binding.Candidates.Contains(nameof(DualEntry)) && helper.Binding.Candidates.Contains(nameof(PatchOnly)) &&
            helper is { Entries: 2, Inclusive: 12, Self: 7 } &&
            incoming[1] is { Entries: 1, Inclusive: 5, Self: 2, Depth: 3 } &&
            incoming[2] is { Entries: 1, Inclusive: 5, Self: 4 } &&
            roots[0].Row.Group != roots[1].Row.Group, "Shared edges or recursion.");
        foreach (var node in tree.Paths.Where(n => n.Parent != null))
        {
            Check(tree.Rows(CallView.Callers, node.Row).Contains(node) &&
                tree.Rows(CallView.Callees, node.Parent!.Row).Contains(node), "Asymmetric direction.");
        }
        Check(tree.Rows(CallView.Callees, focus: incoming[1]).Single() is
            { Row.Group: "fixture.inactive", Inclusive: 3, Self: 3 } &&
            tree.Rows(CallView.Callees, focus: incoming[2]).Single() is
            { Row.Group: ProbeRevision.Unknown, Inclusive: 1, Self: 1 }, "Unknown or third owner.");
        var worker = new ModRanking(evidence, frames, [(100, 122)], rank.Workers.Keys.Single()).Calls();
        Check(worker.Paths.Single() is { Parent: null, MissingParent: 0, Self: 2 } && worker.Thread != tree.Thread,
            "Worker stitched into the main tree.");
        return string.Join("\n", tree.Paths.Select(n => n.Identity + n.Title + n.Describe(1000)));
    }

    /// <summary>Measures a high number of distinct ordered paths separately from repeated calls to a single body.</summary>
    private static void DistinctPaths()
    {
        var segment = new CaptureSegment(Guid.NewGuid(), Guid.NewGuid(), 1, 1, 0);
        var frames = new HistoryRing<FrameRecord>(1);
        frames.Append(new FrameRecord(segment, 1, 0, 10000, false, default, default));
        var module = Guid.NewGuid();
        var definitions = Enumerable.Range(1, 100).Select(i => new ProbeMethod((module, 0x06000000 + i), 1, $"M{i}")).ToArray();
        var revision = new ProbeRevision(1, false, new() { [ProbeRevision.Unknown] = 100 }, definitions, null);
        var entries = new List<Invocation>();
        long tick = 0;
        foreach (var caller in definitions)
        {
            int parent = entries.Count + 1;
            entries.Add(new Invocation((segment.CaptureId, 1, 1, 0, parent), 0, caller, tick, tick + 100, 100, false, false));
            foreach (var callee in definitions)
            {
                entries.Add(new Invocation((segment.CaptureId, 1, 1, 0, entries.Count + 1), parent, callee,
                    tick, tick + 1, 0, false, false));
                tick++;
            }
        }
        var source = new ProbeEvidence(segment.CaptureId, 1, 1, [revision], () => entries, () => false);
        var rank = new ModRanking(source, frames, [(0, tick)]);
        Check(!rank.HasCallTree, "Eager path indexing.");
        long stamp = Stopwatch.GetTimestamp();
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        var tree = rank.Calls();
        bytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
        var elapsed = Stopwatch.GetElapsedTime(stamp);
        Check(tree.Count == 10100 && tree.Paths.Sum(p => p.Self) == tick && bytes < 5000000 &&
            tree.Rows(CallView.Callers, tree.Paths.First().Row).Count() == 100, "Distinct path count, cost, or allocation.");
        Console.WriteLine($"PASS 10,100 distinct nodes · {bytes} index bytes · {elapsed.TotalMilliseconds:0.000} ms");
    }

    /// <summary>Separates historical evidence across a revision and tests overwritten, pending, and clipped calls.</summary>
    private static void Boundaries()
    {
        var capture = new CaptureSegment(Guid.NewGuid(), Guid.NewGuid(), 1, 1, 0);
        var frames = new HistoryRing<FrameRecord>(2);
        frames.Append(new FrameRecord(capture, 1, 0, 10, false, default, default));
        frames.Append(new FrameRecord(capture, 2, 10, 20, false, default, default));
        var a = new ProbeMethod((Guid.NewGuid(), 0x06000001), 1, "Outer", OwnershipBasis.EntryType, "Original", "a");
        var b = new ProbeMethod(a.Key, 2, "New", OwnershipBasis.Candidate, candidates: ["Possible"]);
        var first = new ProbeRevision(1, false, new() { ["a"] = 1 }, [a], null);
        var next = new ProbeRevision(2, false, new() { [ProbeRevision.Unknown] = 1 }, [b], first) { Start = 3 };
        Invocation Entry(long seq, long parent, long start, long? end, ProbeMethod method, long children = 0) =>
            new((capture.CaptureId, 1, 1, 0, seq), parent, method, start, end, children, false, false, end == null);
        Invocation[] trace = [Entry(1, 0, 1, 9, a, 1), Entry(2, 1, 3, 6, b)];
        DetailLoss loss = DetailLoss.None;
        CallTree Tree((long, long)[] scope, long? frame = null) =>
            new ModRanking(new ProbeEvidence(capture.CaptureId, 1, 1, [first, next], () => trace,
                () => loss != 0, loss), frames, scope, frame: frame).Calls();
        var both = new (long, long)[] { (0, 20) };
        var clipped = Tree([(2, 4), (6, 8)], 1).Paths.ToArray();
        Check(clipped[0] is { Entries: 0, Clipped: 1, Inclusive: 4, Self: 3 } &&
            clipped[1] is { Entries: 1, Clipped: 1, Inclusive: 1, Self: 1 } &&
            clipped[1].Title.Contains("R1/C1") && clipped[1].Describe(1000).Contains("Possible") &&
            !Tree(both, 2).Paths.Any(), "Disjoint clipping, frame, or owner change.");
        loss = DetailLoss.Overwrite | DetailLoss.Truncation;
        trace = [Entry(6, 0, 11, null, b), Entry(3, 2, 4, 7, b, 1), Entry(1, 0, 1, 9, a, 1)];
        var gap = Tree(both);
        var orphan = gap.Paths.ElementAt(1);
        Check(orphan is { MissingParent: 2, Parent: null, MissingSelf: 1, Inclusive: 3 } &&
            gap.Paths.First().MissingSelf == 1 && gap.Paths.Last().Truncated == 1 &&
            gap.Rows(CallView.Callers, orphan.Row).Single() == orphan &&
            !gap.Rows(CallView.Callees, gap.Paths.First().Row).Any() && gap.Status.Contains("retained subset") &&
            orphan.Title.Contains("Missing parent") && orphan.Describe(1000).Contains("unavailable"),
            "Inferred edge or false self time across a gap.");
        trace = [Entry(1, 0, 1, 9, a, 1), new((capture.CaptureId, 2, 1, 0, 2), 1, b, 4, 6, 0, false, false)];
        Check(!Tree(both).Stable, "Cross-generation join.");
        trace[1] = new((capture.CaptureId, 1, 1, 1, 2), 1, b, 4, 6, 0, false, false);
        Check(!Tree(both).Stable, "Cross-lane join.");
        Console.WriteLine("PASS disjoint clipping, frame scope, cross-revision candidate, gap, and truncation");
        loss = DetailLoss.None;
        trace = Enumerable.Range(1, 10000).Select(i => Entry(i, 0, 1, 1, a)).ToArray();
        _ = Tree(both);
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        long stamp = Stopwatch.GetTimestamp();
        var measured = Tree(both);
        bytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
        Check(measured.Count == 1 && measured.Paths.Single().Entries == 10000 && bytes < 64000, "Path allocation.");
        Console.WriteLine($"PASS 10,000 entries · one path · {bytes} warm bytes · " +
            $"{Stopwatch.GetElapsedTime(stamp).TotalMilliseconds:0.000} ms");
    }
}
