// Sounding · Selected hitch verification
//
// Purpose
//   Detect worker double counting, excluded contributions, guessed rankings, and broken return navigation.
// Responsibilities
//   Drive both heartbeat sources around nested calls and compare original evidence in both final formats.

using System.Diagnostics;
using System.Reflection;
using HarmonyLib;
using Sounding;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using static WriterFixture;

internal static class HitchFixture
{
    /// <summary>Exercises the installed heartbeat, the Update fallback, and incomplete traces.</summary>
    internal static void Run()
    {
        RoundTrip(false, CaptureFormat.Compressed);
        RoundTrip(true, CaptureFormat.Uncompressed);
        Limits();
    }

    /// <summary>Invokes the current probe wrappers around timed work on the executing thread.</summary>
    private static void Call(MethodInfo method, Action work)
    {
        var wrapper = Harmony.Wrappers[method];
        wrapper.Enter(out var state);
        try { work(); }
        finally { wrapper.Exit(ref state, null); }
    }

    /// <summary>Records two hitches. The longer frame and a nested phase must both disappear from the selection.</summary>
    private static void RoundTrip(bool fallback, CaptureFormat format)
    {
        var prior = PlayerLoop.Current;
        string root = Scratch();
        try
        {
            PlayerLoop.Current = new PlayerLoopSystem { subSystemList = fallback ? [] : [new() { type = typeof(TimeUpdate) }] };
            var outer = typeof(DualEntry).GetMethod("Update", Type.EmptyTypes)!;
            var shared = typeof(OwnershipFixture).GetMethod("Shared")!;
            var leaf = typeof(PatchOnly).GetMethod("Filter")!;
            Harmony.Targets[typeof(DualEntry).GetMethod("Yield")!] = new Patches
            {
                Prefixes = [new("fixture.only", leaf), new("fixture.only", shared)],
                Postfixes = [new("fixture.anchor", shared)]
            };
            long now = 100;
            FrameHeartbeat? heartbeat = null;
            using var host = new StartupSession(() => { }, new SessionClock(() => now, 1000, DateTimeOffset.UnixEpoch),
                attach: s => heartbeat = new FrameHeartbeat(s));
            var session = host.Captures;
            session.Format = format;
            session.ManualMode = RecordingMode.Continuous;
            session.PublishMethods(new CatalogScan().Read(typeof(OwnershipFixture), [outer.Module.Assembly], 1));
            session.StartProbed([outer, shared, leaf], ProbeFixture.Empty);
            var id = session.CaptureId!.Value;
            void Beat()
            {
                Time.frameCount++;
                foreach (var node in PlayerLoop.Current.subSystemList!) node.updateDelegate?.Invoke();
                heartbeat!.Update();
            }
            void Phase(string? close = null) => Check(session.MarkPhase(null, id,
                close == null ? PhaseAction.Begin : PhaseAction.End, close, close == null ? "Test" : null,
                close == null ? "General" : null, null, out _, out _) == null, "Phase.");
            Beat();
            Phase();
            now += 2;
            Call(outer, () =>
            {
                now += 3;
                Call(shared, () =>
                {
                    now += 5;
                    Phase();
                    Call(leaf, () => now += 10);
                    Phase("P0002");
                    now += 5;
                });
                now += 7;
            });
            Call(leaf, () =>
            {
                Task.Run(() => Call(leaf, () => now += 4)).Wait();
                now += 12;
            });
            now += 7;
            Beat();
            Phase("P0001");
            Call(leaf, () => now += 70);
            Beat();
            var panel = new CapturePanel();
            var tab = panel.Ranking;
            void Paint() { now += 251; panel.Refresh(session); }
            void Click(ViewCommand cmd, string? key = null) => panel.Apply(cmd, id, host, StartupGate.Ready, root, key);
            void Back() { Click(ViewCommand.RankBack); Paint(); }
            Click(ViewCommand.Panel);
            Paint();
            Click(ViewCommand.ModsTab);
            Click(ViewCommand.SelectPhase, "P0001");
            Click(ViewCommand.Scope);
            Paint();
            Click(ViewCommand.RankFrame);
            Paint();
            var live = tab.FrameStatus;
            Check(tab.Explanation is { Frame.IsHitch: true, Frame.Number: 1, Included: 45, Pieces: 2, Measured: 36,
                Unexplained: 9 } && live!.Contains(fallback ? "update_fallback" : "player_loop_start") &&
                live.Contains("misalignment") == fallback && live.Contains("10 ms excluded"), "Hitch " + live);
            Check(!tab.Result!.HasInvocations && !tab.Result.HasCallTree, "Eager detail.");
            var worker = new ModRanking(session.RankingEvidence!, session.History!.Frames, tab.Result.Scope, 1, 1);
            Check(new HitchExplanation(tab.Explanation!.Frame, worker.Scope, worker) is { Measured: 4, Unexplained: null },
                "A worker explained main-thread wall time.");
            void Follow(long ticks, long sequence)
            {
                var owner = tab.Rows.Single(r => r.Self == ticks && (ticks != 10 || r.Group == ProbeRevision.Shared));
                Click(ViewCommand.Rank1, owner.Id);
                var lead = tab.Lead!;
                Check(lead.Self == ticks, "Wrong top method.");
                Click(ViewCommand.ContributorPath, "stale");
                Check(tab.View == null, "Stale lead.");
                Click(ViewCommand.ContributorPath, tab.ContributorTarget);
                Paint();
                Check(tab.History!.Score == 20 && tab.Shown == (ticks == 16 ? 1 : 2), "Global and contributor paths.");
                int index = tab.Entries[tab.Shown - 1];
                Click(ViewCommand.Rank1, tab.History.Target(index));
                Paint();
                Check(tab.Bookmark is { Frame: 1, Phase: 1, Exclusive: true } saved && saved.Id.Sequence == sequence,
                    "Wrong call.");
            }
            Follow(16, 4);
            Back();
            Back();
            Back();
            Check(tab.FrameStatus == live && tab.Selected == null, "Lost frame from contributor.");
            Follow(10, 2);
            Click(ViewCommand.Callers);
            Paint();
            Check(tab.Paths.Single().Self == 10, "Caller scope.");
            Back();
            Click(ViewCommand.Callees);
            Paint();
            Check(tab.Paths.Length == 0, "Excluded child leaked.");
            Back();
            Click(ViewCommand.InvocationParent, tab.History!.Target(tab.Current));
            Click(ViewCommand.Callees);
            Paint();
            Check(tab.Paths.Single().Self == 10, "Parent's callee.");
            Back();
            Back();
            Check(tab.Bookmark?.Id.Sequence == 2 && session.Stop(), "Lost call or Stop.");
            Paint();
            var frozen = tab.Result;
            Paint();
            Check(tab.Result == frozen && tab.FrameStatus == live && tab.Bookmark?.Id.Sequence == 2, "Frozen selection.");
            Click(ViewCommand.Export);
            for (int i = 0; i < 1000 && panel.ExportPending; i++) { Thread.Sleep(10); Paint(); }
            string path = session.Frozen!.PublishedPath ?? throw new InvalidOperationException(panel.Message);
            var file = CaptureReader.Open(path);
            var review = OfflineReview.Open(RecordingRecovery.Open(path));
            Check(review.Inspect(ViewCommand.SelectPhase, "P0001") && review.Inspect(ViewCommand.Scope), "Phase restore.");
            var selection = file.Ranking!.Selection!.Value;
            var reopened = new ModRanking(file.Ranking, file.Frames, review.RankingSlices(), frame: selection.Frame);
            var detail = new HitchExplanation(file.Frames[0], reopened.Scope, reopened);
            var calls = reopened.Invocations();
            Check(selection.Equals(tab.Bookmark) && calls.Find(selection) == 1 && calls[1].Self == 10 &&
                calls[1].ParentIndex == 0 && !calls[2].Visible && !calls[4].Visible &&
                detail.Describe(1000) == tab.Explanation!.Describe(1000) &&
                OfflineReview.Show(path, ["P0001", "exclusive", "hitch", "selected-call"]) == 0, "Reopened hitch.");
            Back();
            Back();
            Back();
            Check(tab.FrameStatus == live && tab.Selected == null && tab.View == null &&
                panel.Review is { SelectedFrame: 1, Phase: 1, Exclusive: true }, "Hitch Back.");
            Console.WriteLine($"PASS {format} · {live} · global 20, contributor 16, shared #2, both directions, and Back");
        }
        finally
        {
            PlayerLoop.Current = prior;
            Harmony.Targets.Clear();
            Directory.Delete(root, true);
        }
    }

    /// <summary>Checks empty, partial, and excluded frames, missing evidence, and a tied method with repeated roots.</summary>
    private static void Limits()
    {
        var s = new CaptureSegment(Guid.NewGuid(), Guid.NewGuid(), 1, 1, 0, FrameBoundary.PlayerLoopStart);
        var frames = new HistoryRing<FrameRecord>(1);
        var frame = new FrameRecord(s, 1, 0, 50, true, default, default);
        frames.Append(frame);
        var a = new ProbeMethod((Guid.NewGuid(), 1), 1, "A", OwnershipBasis.EntryType, "A", "mod");
        var b = new ProbeMethod((a.Key.Module, 2), 1, "B", OwnershipBasis.EntryType, "B", "mod");
        var revision = new ProbeRevision(1, false, new() { ["mod"] = 2 }, [a, b], null);
        Invocation Entry(long id, ProbeMethod method, long start, long? end, long children = 0) =>
            new((s.CaptureId, 1, 1, 0, id), 0, method, start, end, children, false, false, false);
        Invocation[] entries = [];
        DetailLoss loss = 0;
        ModRanking Rank(long end = 50) => HitchExplanation.Rank(new ProbeEvidence(s.CaptureId, 1, 1, [revision],
            () => entries, () => loss != 0, loss), frames, [(0, end)], -1, 1);
        HitchExplanation Explain(ModRanking rank) => new(frame, rank.Scope, rank);
        Check(Explain(Rank()).Unexplained == 50 && new HitchExplanation(frame, [(0, 50)], null).Unexplained == null,
            "Zero and absent probes conflated.");
        entries = [Entry(1, b, 1, 11), Entry(2, a, 11, 16), Entry(3, a, 16, 21)];
        var tied = Rank();
        var winner = Explain(tied).Lead(tied.Mods.Single())!;
        var chain = tied.Invocations().Through(winner);
        Check(winner.Method == a && chain.Score == 5 && chain.Ties == 2 && chain.Path.Single() == 1, "Ties.");
        var excluded = Rank(49);
        Check(Explain(excluded).Included == 0 && excluded.Invocations().Score == null && !excluded.Calls().Paths.Any(),
            "End-excluded frame.");
        foreach (var broken in new[] { Entry(1, a, 2, 8, 1), Entry(1, a, 2, null), Entry(2, a, 2, 8) })
        {
            entries = [broken];
            var gap = Rank();
            Check(Explain(gap).Unexplained == null && Explain(gap).Lead(gap.Mods.Single()) == null &&
                gap.Invocations().Score == null, "Invented self winner.");
        }
        loss = DetailLoss.Overwrite;
        Check(Explain(Rank()).Describe(1000).Contains("Overwrite"), "No reason for the withheld cost.");
        var replacement = new ProbeMethod(a.Key, 2, "Renamed", OwnershipBasis.EntryType, "New", "new");
        var updated = new ProbeRevision(2, false, new() { ["new"] = 1 }, [replacement], revision) { Start = 50 };
        var prior = new ProbeEvidence(s.CaptureId, 1, 1, [revision, updated],
            () => [Entry(1, a, 48, 56)], () => false);
        var across = new HistoryRing<FrameRecord>(2);
        across.Append(frame);
        across.Append(new FrameRecord(s, 2, 50, 100, true, default, default));
        var mixed = new ModRanking(prior, across, [(0, 100)], frame: 2);
        Check(mixed.BindingGap && new HitchExplanation(across[1], mixed.Scope, mixed).Measured == null &&
            mixed.Mods.All(row => row.PerFrame == null),
            "Prior publication charged to a new owner.");
        updated.Start = 52;
        var changed = HitchExplanation.Rank(prior, across, [(0, 100)], -1, 2);
        var original = changed.Invocations();
        Check(changed.Excluded == 1 && original.Score == null && original[0].Self == 6 &&
            original[0].Binding == a, "Excluded frame supplied a winner or lost the historical call.");
        Console.WriteLine("PASS no probes, empty hitch, end assignment, ties, missing child, open exit, gap, and overwrite");

        loss = DetailLoss.None;
        entries = Enumerable.Range(1, InvocationTrace.Capacity).Select(i => Entry(i, a, 1, 1)).ToArray();
        entries[^1] = Entry(entries.Length, a, 2, 10);
        var full = Rank();
        var lead = Explain(full).Lead(full.Mods.Single())!;
        Check(!full.HasInvocations, "A selected frame eagerly reduced call history.");
        var history = full.Invocations();
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        long start = Stopwatch.GetTimestamp();
        var measured = history.Through(lead);
        var elapsed = Stopwatch.GetElapsedTime(start);
        bytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
        Check(measured.Path.Single() == entries.Length - 1 && measured.Score == 8 && measured.Ties == 1 &&
            bytes < 8192, "Unexpected path or per-entry scratch.");
        long warm = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1000; i++)
            Check(history.Through(lead).Path == measured.Path, "Cached path changed.");
        Check(GC.GetAllocatedBytesForCurrentThread() == warm, "Repeated path work.");
        Console.WriteLine($"PASS {history.Count} calls · contributor scan {elapsed.TotalMilliseconds:0.000} ms · " +
            $"{bytes} bytes · 1,000 cached reads without allocation");
    }
}
