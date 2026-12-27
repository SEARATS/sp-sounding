// Sounding · Probe coverage and entry bindings
//
// Purpose
//   Keep the exact catalog, coverage, and executing thread available across review and export.
// Responsibilities
//   Detach selected method identities and possible targets at publication. Retain counts for
//   unselected mods without keeping loaded assemblies or scanning them on a panel refresh.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Sounding
{
    internal enum OwnershipBasis { Unknown, Candidate, Shared, EntryType, PatchGuid, Assembly }

    [Flags]
    internal enum DetailLoss
    {
        None = 0, Overwrite = 1, ThreadLimit = 2, DepthLimit = 4, Reservation = 8,
        Suppressed = 16, StackMismatch = 32, Truncation = 64
    }

    internal sealed class ProbeMethod
    {
        internal readonly (Guid Module, int Token) Key;
        internal readonly int? Revision;
        internal readonly OwnershipBasis? Basis;
        internal readonly string? Owner, Mod, Failure;
        internal readonly string Name;
        internal readonly IReadOnlyList<string> Candidates, Targets;
        internal string Group => Mod ?? (Basis == OwnershipBasis.Shared ? ProbeRevision.Shared : ProbeRevision.Unknown);

        /// <summary>Preserves the effective key even when a rescan no longer finds the definition.</summary>
        internal ProbeMethod((Guid, int) key, int? revision = null, string name = "", OwnershipBasis? basis = null,
            string? owner = null, string? mod = null, string? failure = null, string[]? candidates = null,
            string[]? targets = null)
        {
            Key = key;
            Revision = revision;
            Name = name;
            Basis = basis;
            Owner = owner;
            Mod = mod;
            Failure = failure;
            Candidates = Array.AsReadOnly(candidates ?? Array.Empty<string>());
            Targets = Array.AsReadOnly(targets ?? Array.Empty<string>());
        }
    }

    /// <summary>One publication. Reordering the same successful keys leaves the coverage epoch intact.</summary>
    internal sealed class ProbeRevision
    {
        // Reserved group IDs cannot coincide with a registered plugin GUID.
        internal const string Shared = "\0shared", Unknown = "\0unknown";
        internal readonly int Revision, Coverage;
        internal readonly bool Limited;
        internal readonly ProbeMethod[] Methods;
        internal readonly IReadOnlyDictionary<string, int> Eligible;
        internal long Start;
        private readonly long metadata;

        /// <summary>Validates a publication against its predecessor before admitting any entries.</summary>
        internal ProbeRevision(int revision, bool limited, Dictionary<string, int> eligible,
            ProbeMethod[] methods, ProbeRevision? previous)
        {
            if (revision <= (previous?.Revision ?? 0) || methods.Length > 256 ||
                methods.Select(m => m.Key).Distinct().Count() != methods.Length ||
                eligible.Count > 16384 || eligible.Values.Any(n => n < 0))
                throw new InvalidDataException("Invalid probe publication.");
            Revision = revision;
            Limited = limited;
            Eligible = eligible;
            Methods = methods;
            // Reserve the worst JSON string escape size plus punctuation and fixed fields.
            // Keep the complete history within the reader's 8 MiB limit before accepting it.
            long Text(string? value) => 8L + 6L * (value?.Length ?? 0);
            metadata = (previous?.metadata ?? 1024L) + 256 + eligible.Keys.Sum(g => Text(g) + 16) +
                methods.Sum(m => 320 + Text(m.Name) + Text(m.Mod) + Text(m.Owner) + Text(m.Failure) +
                    m.Candidates.Sum(Text) + m.Targets.Sum(Text));
            if (metadata > 8 * 1024 * 1024) throw new InvalidDataException("Probe metadata limit reached.");
            var keys = new HashSet<(Guid, int)>(methods.Where(m => m.Failure == null).Select(m => m.Key));
            bool changed = previous == null || !keys.SetEquals(previous.Methods.Where(m => m.Failure == null).Select(m => m.Key));
            Coverage = (previous?.Coverage ?? 0) + (changed ? 1 : 0);
        }

#if !SOUNDING_READER
        /// <summary>Projects only attempted definitions, including claims that disagree about a helper.</summary>
        internal static ProbeRevision Create(MethodCatalog catalog, (Guid, int)[] active,
            Dictionary<(Guid, int), string> failures, ProbeRevision? previous)
        {
            var bodies = catalog.Bodies.ToDictionary(b => b.Identity.Key);
            var guids = catalog.Entries.ToDictionary(e => e, BroadPlan.ModGuid);
            var eligible = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (string guid in catalog.Registrations.Concat(guids.Values)) eligible[guid] = 0;
            foreach (var b in catalog.Bodies)
            {
                string group = b.Ownership.Owner is CatalogEntry owner ? guids[owner] :
                    b.Ownership.Basis == OwnershipBasis.Shared ? Shared : Unknown;
                eligible.TryGetValue(group, out int count);
                eligible[group] = count + 1;
            }
            var methods = active.Concat(failures.Keys).Select(key =>
            {
                bodies.TryGetValue(key, out var b);
                failures.TryGetValue(key, out var failure);
                var attribution = b?.Ownership;
                if (b == null) eligible.TryAdd(Unknown, 0);
                return new ProbeMethod(key, catalog.Revision,
                    b == null ? $"{key.Item1:N}/{key.Item2:x8}" : $"{b.Identity.DeclaringType}::{b.Identity.Signature}",
                    attribution?.Basis, attribution?.Owner?.Type.FullName,
                    attribution?.Owner == null ? null : guids[attribution.Owner], failure,
                    attribution?.Candidates.Select(e => e.Type.FullName ?? e.Type.Name).ToArray(),
                    b?.Patches.Select(p => $"{p.Target.ModuleId:N}/{p.Target.Token:x8} {p.Role} {p.Owner} " +
                        $"{p.Target.DeclaringType}::{p.Target.Signature}").ToArray());
            }).ToArray();
            return new ProbeRevision(catalog.Revision, catalog.Limited || catalog.Errors != 0, eligible, methods, previous);
        }
#endif
    }

    /// <summary>Capture-local source. Enumerate live calls only during the refresh that requested them.</summary>
    internal sealed class ProbeEvidence
    {
        internal readonly Guid Capture;
        internal readonly long Generation;
        internal readonly int MainThread;
        internal readonly IReadOnlyList<ProbeRevision> Revisions;
        internal readonly Func<IEnumerable<Invocation>> Read;
        internal readonly Func<bool> Incomplete;
        internal readonly DetailLoss Loss;
        internal readonly double? FloorMilliseconds;
        internal InvocationSelection? Selection;

        /// <summary>Pairs the capture and original game thread with a bounded source of entry records.</summary>
        internal ProbeEvidence(Guid capture, long generation, int mainThread, IReadOnlyList<ProbeRevision> revisions,
            Func<IEnumerable<Invocation>> read, Func<bool> incomplete, DetailLoss loss = DetailLoss.None,
            double? floorMilliseconds = null)
        {
            Capture = capture;
            Generation = generation;
            MainThread = mainThread;
            Revisions = revisions;
            Read = read;
            Incomplete = incomplete;
            Loss = loss;
            FloorMilliseconds = floorMilliseconds;
        }
    }
}
