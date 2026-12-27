// Sounding · Broad discovery through focused replay
//
// Purpose
//   Catch a biased suspect choice, a lost measured edge, or a stale cross-process selection.
// Responsibilities
//   Vary the hidden cost among neutral definitions. Give the reviewer only recording data.
//   Compare each reduction with the controlled workload after committing both choices.

using System.Reflection;
using HarmonyLib;
using Sounding;
using static WriterFixture;

internal static class InvestigationHitchFixture
{
    private sealed class One { }
    private sealed class Two { }

    /// <summary>Rotates the workload through both owners and both definition positions.</summary>
    internal static void Run()
    {
        for (int slot = 0; slot < 4; slot++)
        {
            string root = Scratch();
            try { Investigate(root, slot); }
            finally
            {
                Harmony.FailPatch = null;
                Directory.Delete(root, true);
            }
        }
        Console.WriteLine("PASS four independent broad and focused pairs, cross-owner calls, gaps, and replay");
    }

    private sealed record Finding(Guid Capture, string Mod, (Guid Module, int Token) Method,
        InvocationSelection Selection, long Start, long End);

    /// <summary>Ranks the hitch without receiving the workload, then follows the actual winning chain.</summary>
    private static Finding Review(ProbeEvidence evidence, IHistoryView<FrameRecord> frames, PhaseReview phase, bool focused)
    {
        Check(phase.Phase == 1 && phase.Choose(ViewCommand.Worst, live: frames) &&
            phase.SelectedFrame == phase.Slowest && phase.RankingSlices().SequenceEqual([(100L, 170L)]),
            "The hitch must be selected within the original phase.");
        var frame = FrameLookup.Find(frames, phase.SelectedFrame!.Value)!.Value;
        var rank = new ModRanking(evidence, frames, phase.RankingSlices(), frame: frame.Number);
        var suspect = ModRanking.Sort(rank.Mods, RankOrder.Self).First();
        var lead = ModRanking.Sort(suspect.Methods, RankOrder.Self).First();
        var calls = rank.Invocations();
        var first = calls[calls.Hot.First()];
        int index = calls.Hot.Last();
        var retained = calls[index];
        Check(frame.IsHitch && !rank.Gap && first.Binding == lead.Method && first.Self == (focused ? 57 : 45) &&
            calls.Score == (focused ? 57 : 51) && first.Start == 102 && first.End == 159, "Unsupported winner.");
        var detail = new HitchExplanation(frame, rank.Scope, rank);
        Check(detail.Measured == (focused ? 58 : 63) && detail.Unexplained == (focused ? 12 : 7),
            "Worker, omitted, or nested work counted twice.");
        if (focused)
        {
            rank.Measure([lead], 1000);
            Check(lead.Timing!.Inclusive is { Valid: 1, Total: 57, Mean: 57 } &&
                lead.Timing.Self is { Valid: 1, Total: 57, Mean: 57 }, "Focused timing drifted.");
            Check(calls.Hot.Count == 1 && retained.Parent == 0 && rank.Mods.Where(m => m != suspect)
                .All(m => m.Instrumented == 0 && m.PerFrame == null), "A missing peer became measured work.");
        }
        else
        {
            var peer = retained.Row;
            Check(calls.Hot.Count == 2 && retained.Parent == first.Sequence && peer.Group != suspect.Group &&
                retained.Self == 6 && retained.Start == 118 && retained.End == 124, "Wrong retained child.");
            var tree = rank.Calls();
            var outgoing = tree.Rows(CallView.Callees, lead).Single();
            Check(outgoing == tree.Rows(CallView.Callers, peer).Single() && outgoing.Row == peer &&
                outgoing is { Entries: 3, Inclusive: 12, Self: 12 }, "Direction or population changed.");
            rank.Measure([lead, peer], 1000);
            Check(lead.Timing!.Inclusive.Total == 57 && lead.Timing.Self.Total == 45 &&
                peer.Timing!.Self is { Valid: 3, Total: 12, Mean: 4, Minimum: 2, Maximum: 6,
                    Median: 4, P95: 6, P99: 6 }, "Wrong timing distribution.");
            var shared = rank.Mods.Single(m => m.Group == ProbeRevision.Shared);
            Check(shared is { Eligible: 4, Instrumented: 3, Observed: 2, Failed: 1, Entries: 2, Self: 4 } &&
                shared.Methods.Single(m => m.Method!.Targets.Count == 2) is { Entries: 1, Self: 3 } &&
                shared.Methods.Single(m => m.Instrumented == 1 && m.Observed == 0).PerFrame == 0 &&
                shared.Methods.Single(m => m.Failed == 1).PerFrame == null &&
                evidence.Read().Single(c => c.Threw).End.HasValue, "Coverage or exception evidence changed.");
        }
        return new Finding(rank.Capture, suspect.Group, lead.Method!.Key, calls.Select(index, 1, false),
            retained.Start, retained.End);
    }

    /// <summary>Constructs the neutral catalog, including one shared definition on two possible targets.</summary>
    private static MethodCatalog Catalog(MethodInfo[] bodies)
    {
        var owners = new[]
        {
            new CatalogEntry(typeof(One), [("mod.one", "BepInEx instance", true)], null),
            new CatalogEntry(typeof(Two), [("mod.two", "BepInEx instance", true)], null)
        };
        var shared = new CatalogOwnership(OwnershipBasis.Shared, candidates: owners);
        return new MethodCatalog(owners, ["mod.one", "mod.two"], bodies.Select((m, i) =>
            new CatalogBody(new MethodIdentity(m), Discovery.Prefix, i == 4 ?
                [(Discovery.Prefix, "mod.one", new MethodIdentity(bodies[0])),
                 (Discovery.Prefix, "mod.two", new MethodIdentity(bodies[2]))] : [],
                i < 4 ? new CatalogOwnership(OwnershipBasis.EntryType, owners[i / 2]) : shared, null)),
            false, 0, 0, 1);
    }

    /// <summary>Simulates wrapper dispatch while leaving the work unchanged for omitted and failed probes.</summary>
    private static void Invoke(MethodInfo body, Action action, Exception? exception = null)
    {
        if (!Harmony.Wrappers.TryGetValue(body, out var hook)) { action(); return; }
        hook.Enter(out var state);
        try { action(); }
        finally { hook.Exit(ref state, exception); }
    }

    /// <summary>Derives the next preset only from the broad result, then creates a new session and reads it back.</summary>
    private static void Investigate(string root, int slot)
    {
        var bodies = BroadDiscoveryFixture.Definitions(8);
        var catalog = Catalog(bodies);
        var preset = Path.Combine(root, "focused.json");
        Harmony.FailPatch = bodies[7];
        var broad = Record(false);
        FocusedPreset.CreateBatch(catalog, broad.Mod, 1).Save(preset);
        var focused = Record(true);
        Check(focused.Capture != broad.Capture && focused.Mod == broad.Mod && focused.Method == broad.Method &&
            focused.Method == new MethodIdentity(bodies[slot]).Key, "Wrong focused identification.");

        // Start each pass with a new clock, capture, and probe revision.
        Finding Record(bool focus)
        {
            long now = 100;
            CaptureSampling sampling = null!;
            using var session = new CaptureSession(new SessionClock(() => now, 1000, DateTimeOffset.UnixEpoch),
                s => sampling = s) { ManualMode = RecordingMode.Continuous, ManualBroadDiscovery = !focus,
                Format = focus ? CaptureFormat.Compressed : CaptureFormat.Uncompressed };
            session.PublishMethods(catalog);
            if (focus) session.UseFocusedPreset(FocusedPreset.Load(preset), _ => { });
            session.StartCapture(ProbeFixture.Empty);
            var id = session.CaptureId!.Value;
            sampling.Heartbeat(FrameBoundary.PlayerLoopStart, false);
            Check(session.MarkPhase(null, id, PhaseAction.Begin, null, "Action", "General", null,
                out _, out _) == null, "Begin.");
            now += 2;
            Invoke(bodies[slot], () =>
            {
                now += 10;
                foreach (int duration in new[] { 2, 4, 6 })
                    Invoke(bodies[slot ^ 2], () => now += duration);
                now += 35;
            });
            Invoke(bodies[slot ^ 1], () => now++);
            Invoke(bodies[slot ^ 3], () => now++);
            Invoke(bodies[4], () => now += 3);
            Invoke(bodies[5], () => now++, new InvalidOperationException());
            now += 5;
            sampling.Heartbeat(FrameBoundary.PlayerLoopStart, false);
            Check(session.MarkPhase(null, id, PhaseAction.End, "P0001", null, null, null,
                out _, out _) == null, "End.");
            // The whole recording has a slower frame with a different owner.
            Invoke(bodies[slot ^ 2], () => now += 80);
            sampling.Heartbeat(FrameBoundary.PlayerLoopStart, false);
            var live = Inspect(session, focus);
            Check(session.Stop() && Harmony.Wrappers.Count == 0, "Hook leak.");
            Check(live == Inspect(session, focus), "Frozen drift.");
            var path = new CaptureWriter().ExportAsync(session, id, root, "Action", 1,
                invocation: live.Selection).GetAwaiter().GetResult();
            var recovery = RecordingRecovery.Open(path);
            var file = recovery.Final!;
            var phase = OfflineReview.Open(recovery);
            Check(file.Ranking!.Selection.Equals(live.Selection) && phase.Inspect(ViewCommand.SelectPhase, "P0001") &&
                live == Review(file.Ranking, file.Frames, phase, focus), "Reopened drift.");
            return live;
        }
    }

    /// <summary>Selects the recorded phase afresh using the panel's live or frozen index.</summary>
    private static Finding Inspect(CaptureSession session, bool focus)
    {
        var phase = new PhaseReview();
        var views = new CaptureViews(256);
        phase.Refresh(session, views, false);
        Check(phase.Slowest == 2 && phase.Choose(ViewCommand.SelectPhase, "P0001"), "Missing control frame or phase.");
        phase.Refresh(session, views, false);
        return Review(session.RankingEvidence!, (session.Frozen?.History ?? session.History!).Frames, phase, focus);
    }
}
