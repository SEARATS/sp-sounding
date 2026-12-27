// Sounding · Final ranking evidence
//
// Purpose
//   Reopen the measured entries with their original owners, lanes, and coverage.
// Responsibilities
//   Stream two optional, inventoried originals on the final writer. Validate references
//   without loading mods or relying on the physical order of a recycled trace.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Sounding
{
    internal static class RankingFile
    {
        internal const string Metadata = "ranking.json", Calls = "invocations.csv";
        private const string Header = "lane,thread,sequence,parent,revision,slot,start,end,children,flags";
        internal const int Capacity = 262144;

#if !SOUNDING_READER
        /// <summary>Writes detached publications and one bounded numeric row per retained entry.</summary>
        /// <param name="evidence">Sealed trace and its immutable bindings.</param>
        /// <param name="frequency">Session ticks per second.</param>
        /// <param name="save">The final writer's paced and checksummed output callback.</param>
        internal static void Write(ProbeEvidence evidence, long frequency, Action<string, Action<Stream>> save)
        {
            var slots = new Dictionary<ProbeMethod, int>();
            int count = 0;
            var selection = evidence.Selection;
            bool retained = false;
            foreach (var revision in evidence.Revisions)
                for (int i = 0; i < revision.Methods.Length; i++) slots.Add(revision.Methods[i], i);
            save(Calls, output =>
            {
                using var text = new StreamWriter(output, new UTF8Encoding(false), 16384, true);
                text.WriteLine(Header);
                foreach (var call in evidence.Read())
                {
                    var id = call.Id;
                    if (selection.HasValue && id == selection.Value.Id) retained = true;
                    int flags = (call.Threw ? 1 : 0) | (call.NearFloor ? 2 : 0) | (call.Truncated ? 4 : 0);
                    text.WriteLine(FormattableString.Invariant($"{id.Lane},{id.Thread},{id.Sequence},{call.ParentSequence},{call.Method.Revision},{slots[call.Method]},{call.Start},{call.End},{call.Children},{flags}"));
                    count++;
                }
            });
            save(Metadata, output =>
            {
                using var json = new Utf8JsonWriter(output);
                json.WriteStartObject();
                json.WriteString("capture", evidence.Capture);
                json.WriteNumber("generation", evidence.Generation);
                json.WriteNumber("frequency", frequency);
                json.WriteNumber("main_thread", evidence.MainThread);
                json.WriteNumber("entries", count);
                json.WriteBoolean("incomplete", evidence.Incomplete());
                json.WriteStartObject("method_statistics");
                json.WriteNumber("version", 1);
                json.WriteNumber("calibration_hz", System.Diagnostics.Stopwatch.Frequency);
                json.WriteNumber("loss_flags", (int)evidence.Loss);
                json.WriteEndObject();
                if (retained && selection is InvocationSelection target)
                {
                    json.WriteStartObject("selected_invocation");
                    json.WriteNumber("version", 1);
                    json.WriteNumber("thread", target.Id.Thread);
                    json.WriteNumber("lane", target.Id.Lane);
                    json.WriteNumber("sequence", target.Id.Sequence);
                    json.WriteNumber("phase", target.Phase);
                    json.WriteBoolean("exclusive", target.Exclusive);
                    if (target.Frame.HasValue) json.WriteNumber("frame", target.Frame.Value);
                    json.WriteEndObject();
                }
                json.WriteStartArray("revisions");
                foreach (var r in evidence.Revisions)
                {
                    json.WriteStartObject();
                    json.WriteNumber("revision", r.Revision);
                    json.WriteNumber("coverage", r.Coverage);
                    json.WriteNumber("start", r.Start);
                    json.WriteBoolean("limited", r.Limited);
                    json.WriteStartObject("eligible");
                    foreach (var group in r.Eligible) json.WriteNumber(group.Key, group.Value);
                    json.WriteEndObject();
                    json.WriteStartArray("methods");
                    foreach (var m in r.Methods)
                    {
                        json.WriteStartObject();
                        json.WriteString("module", m.Key.Module);
                        json.WriteNumber("token", m.Key.Token);
                        json.WriteString("name", m.Name);
                        json.WriteString("basis", m.Basis?.ToString());
                        json.WriteString("owner", m.Owner);
                        json.WriteString("mod", m.Mod);
                        json.WriteString("failure", m.Failure);
                        json.WriteStartArray("candidates");
                        foreach (string candidate in m.Candidates) json.WriteStringValue(candidate);
                        json.WriteEndArray();
                        json.WriteStartArray("targets");
                        foreach (string name in m.Targets) json.WriteStringValue(name);
                        json.WriteEndArray();
                        json.WriteEndObject();
                    }
                    json.WriteEndArray();
                    json.WriteEndObject();
                    json.Flush();
                }
                json.WriteEndArray();
                json.WriteEndObject();
            });
        }
#endif

        /// <summary>Rejects invalid references instead of treating corruption as missing observations.</summary>
        private static void Require(bool valid)
        {
            if (!valid) throw new InvalidDataException("Invalid ranking evidence.");
        }

        /// <summary>Restores one detached definition with its original confidence and possible targets.</summary>
        private static ProbeMethod Method(JsonElement row, int revision)
        {
            string? Text(string key) => row.GetProperty(key).GetString();
            string[] List(string key) => row.GetProperty(key).EnumerateArray()
                .Select(v => v.GetString() ?? throw new InvalidDataException("Missing method evidence.")).ToArray();
            var module = row.GetProperty("module").GetGuid();
            int token = row.GetProperty("token").GetInt32();
            var basis = Text("basis") is string value ? Enum.Parse<OwnershipBasis>(value) : (OwnershipBasis?)null;
            string? mod = Text("mod"), owner = Text("owner");
            var candidates = List("candidates");
            bool resolved = basis == OwnershipBasis.EntryType || basis == OwnershipBasis.PatchGuid || basis == OwnershipBasis.Assembly;
            Require(module != Guid.Empty && token > 0x06000000 && token <= 0x06ffffff &&
                !string.IsNullOrEmpty(Text("name")) && basis?.ToString() == Text("basis") &&
                (!basis.HasValue || Enum.IsDefined(typeof(OwnershipBasis), basis.Value)) &&
                (resolved ? !string.IsNullOrEmpty(mod) && mod![0] != '\0' && !string.IsNullOrEmpty(owner) :
                    mod == null && owner == null) &&
                (candidates.Length > 0) == (basis == OwnershipBasis.Shared || basis == OwnershipBasis.Candidate));
            return new ProbeMethod((module, token), revision, Text("name")!, basis, owner, mod,
                Text("failure"), candidates, List("targets"));
        }

        /// <summary>Rebuilds a capture-local source. A missing measured parent is legal only with reported loss.</summary>
        /// <param name="source">Final directory or ZIP already checked by the recording reader.</param>
        /// <param name="manifest">Validated capture identity, timebase, and cutoff.</param>
        /// <returns>Original records with references to their own revision's definitions.</returns>
        internal static ProbeEvidence Read(RecordingSource source, CaptureManifest manifest)
        {
            using var document = JsonDocument.Parse(source.ReadBytes(Metadata, 8 * 1024 * 1024));
            var root = document.RootElement;
            CheckpointReader.Unique(root);
            var capture = root.GetProperty("capture").GetGuid();
            int main = root.GetProperty("main_thread").GetInt32(), count = root.GetProperty("entries").GetInt32();
            bool incomplete = root.GetProperty("incomplete").GetBoolean();
            DetailLoss loss = DetailLoss.None;
            double? floor = null;
            // A #50 final has stopwatch ticks but no calibration frequency. The reader's
            // local clock cannot supply that missing piece of the recorded timebase.
            if (root.TryGetProperty("method_statistics", out var statistics))
            {
                int flags = statistics.GetProperty("loss_flags").GetInt32();
                long hz = statistics.GetProperty("calibration_hz").GetInt64();
                Require(statistics.GetProperty("version").GetInt32() == 1 && hz > 0 &&
                    flags >= 0 && flags <= 127 && (flags != 0) == incomplete);
                loss = (DetailLoss)flags;
                floor = manifest.Calibration!.Value.Floor * 1000 / hz;
            }
            Require(capture == Guid.Parse(manifest.CaptureId) && main > 0 && count >= 0 && count <= Capacity &&
                root.GetProperty("generation").GetInt64() == manifest.Generation &&
                root.GetProperty("frequency").GetInt64() == manifest.Frequency);
            var revisions = new List<ProbeRevision>();
            foreach (var item in root.GetProperty("revisions").EnumerateArray())
            {
                int revision = item.GetProperty("revision").GetInt32();
                long start = item.GetProperty("start").GetInt64();
                var prior = revisions.LastOrDefault();
                Require(revisions.Count < 64 && (prior == null ? start == manifest.Start : start >= prior.Start) &&
                    start <= manifest.End && item.GetProperty("methods").GetArrayLength() <= 256);
                var eligible = item.GetProperty("eligible").EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetInt32());
                var methods = item.GetProperty("methods").EnumerateArray().Select(m => Method(m, revision)).ToArray();
                var current = new ProbeRevision(revision, item.GetProperty("limited").GetBoolean(), eligible, methods, prior)
                    { Start = start };
                Require(current.Coverage == item.GetProperty("coverage").GetInt32() &&
                    methods.GroupBy(m => m.Group).All(g => eligible.TryGetValue(g.Key, out int n) &&
                        n >= g.Count(m => m.Basis.HasValue)));
                revisions.Add(current);
            }
            Require(revisions.Count > 0);
            var index = revisions.ToDictionary(r => r.Revision, revisions.IndexOf);
            using var input = source.OpenFile(Calls);
            Require(input.Length <= 32 * 1024 * 1024);
            using var text = new StreamReader(input, new UTF8Encoding(false, true), false);
            var csv = new CaptureCsv(text.ReadLine(), Header);
            var calls = new Invocation[count];
            var threads = new int[32];
            bool truncated = false;
            for (int i = 0; i < count; i++)
            {
                csv.Read(text.ReadLine() ?? throw new InvalidDataException("Missing invocation."));
                int Integer(string name) => checked((int)csv.Long(name));
                int thread = Integer("thread"), lane = Integer("lane"), slot = Integer("slot"), flags = Integer("flags");
                long seq = csv.Long("sequence"), parent = csv.Long("parent"), children = csv.Long("children");
                long start = csv.Long("start");
                long? end = csv.Optional("end");
                truncated |= !end.HasValue;
                Require(index.TryGetValue(Integer("revision"), out int k) && lane >= 0 && lane < threads.Length &&
                    thread > 0 && (threads[lane] == 0 || threads[lane] == thread));
                threads[lane] = thread;
                var r = revisions[k];
                Require(slot >= 0 && slot < r.Methods.Length && r.Methods[slot].Failure == null &&
                    start >= r.Start && start <= manifest.End && (k + 1 == revisions.Count || start < revisions[k + 1].Start) &&
                    seq > parent && parent >= 0 && children >= 0 &&
                    (end.HasValue ? end >= start && flags >= 0 && flags < 4 : incomplete && flags == 4));
                calls[i] = new Invocation((capture, manifest.Generation, thread, lane, seq), parent,
                    r.Methods[slot], start, end, children, (flags & 1) != 0, (flags & 2) != 0, end == null);
            }
            Require(text.ReadLine() == null && (!floor.HasValue || truncated == ((loss & DetailLoss.Truncation) != 0)));
            Array.Sort(calls, (a, b) => a.Id.Lane == b.Id.Lane ? a.Id.Sequence.CompareTo(b.Id.Sequence) :
                a.Id.Lane.CompareTo(b.Id.Lane));
            Validate(calls, incomplete);
            var evidence = new ProbeEvidence(capture, manifest.Generation, main, revisions, () => calls, () => incomplete, loss, floor);
            if (root.TryGetProperty("selected_invocation", out var selected))
            {
                var id = (capture, manifest.Generation, selected.GetProperty("thread").GetInt32(),
                    selected.GetProperty("lane").GetInt32(), selected.GetProperty("sequence").GetInt64());
                int phase = selected.GetProperty("phase").GetInt32();
                bool exclusive = selected.GetProperty("exclusive").GetBoolean();
                long? frame = selected.TryGetProperty("frame", out var value) ? value.GetInt64() : (long?)null;
                Require(selected.GetProperty("version").GetInt32() == 1 && phase >= 0 &&
                    (!exclusive || phase != 0) && calls.Any(call => call.Id == id));
                evidence.Selection = new InvocationSelection(id, phase, exclusive, frame);
            }
            return evidence;
        }

        /// <summary>Checks stack order, enclosure, entry sequences, and direct child counts independently per lane.</summary>
        private static void Validate(Invocation[] calls, bool incomplete)
        {
            var stack = new Invocation[64];
            var children = new long[64];
            int depth = 0, lane = -1, first = 0;
            long sequence = 0, last = long.MinValue;
            void Pop()
            {
                depth--;
                if (stack[depth].End.HasValue)
                    Require(incomplete ? children[depth] <= stack[depth].Children : children[depth] == stack[depth].Children);
            }
            for (int i = 0; i < calls.Length; i++)
            {
                var c = calls[i];
                if (lane != c.Id.Lane)
                {
                    while (depth > 0) Pop();
                    first = i;
                    lane = c.Id.Lane;
                    sequence = 0;
                    last = long.MinValue;
                }
                Require(c.Start >= last && (incomplete ? c.Id.Sequence > sequence : c.Id.Sequence == sequence + 1));
                last = c.Start;
                sequence = c.Id.Sequence;
                while (depth != 0 && stack[depth - 1].Id.Sequence != c.ParentSequence &&
                    stack[depth - 1].End <= c.Start) Pop();
                if (depth > 0)
                {
                    var parent = stack[depth - 1];
                    Require(parent.End == null || c.End <= parent.End);
                    if (parent.Id.Sequence == c.ParentSequence) children[depth - 1]++;
                    else Require(incomplete && c.ParentSequence > parent.Id.Sequence);
                }
                else Require(c.ParentSequence == 0 || incomplete);
                // A loss marker can explain an absent parent, never a retained one
                // that already closed or lies on another branch of this stack.
                if (c.ParentSequence != 0 && (depth == 0 || stack[depth - 1].Id.Sequence != c.ParentSequence))
                {
                    int lo = first, hi = i;
                    while (lo < hi)
                    {
                        int mid = lo + (hi - lo) / 2;
                        if (calls[mid].Id.Sequence < c.ParentSequence) lo = mid + 1;
                        else hi = mid;
                    }
                    Require(calls[lo].Id.Sequence != c.ParentSequence);
                }
                Require(depth < stack.Length);
                children[depth] = 0;
                stack[depth++] = c;
            }
            while (depth > 0) Pop();
        }
    }
}
