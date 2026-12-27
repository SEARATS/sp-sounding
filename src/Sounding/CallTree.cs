// Sounding · Measured call paths
//
// Purpose
//   Explain incoming and outgoing work using the historical binding at each endpoint.
// Responsibilities
//   Group the selected lane by its ordered measured ancestors. Keep missing parents
//   separate from roots and charge the child's clipped work once in either direction.
// Threading and performance
//   Index at most one node per retained entry outside callbacks. Only a displayed
//   path needs text. The index belongs to a single ranking and its selection.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Sounding
{
    internal enum CallView { Tree, Callers, Callees, HotPath, Invocations, Invocation, Method }

    internal sealed class CallNode
    {
        internal readonly CallNode? Parent;
        internal readonly ProbeMethod Binding;
        internal readonly RankRow Row;
        internal readonly long MissingParent;
        internal readonly int Depth;
        internal int Entries, Overlaps, Clipped, Open, Truncated, MissingSelf;
        internal long Inclusive, Self;
        internal bool Visible;

        /// <summary>Retains the exact publication even if frame ranking combined two identical plans.</summary>
        internal CallNode(CallNode? parent, ProbeMethod binding, RankRow row, long missing)
        {
            Parent = parent;
            Binding = binding;
            Row = row;
            MissingParent = missing;
            Depth = (parent?.Depth ?? 0) + 1;
        }

        /// <summary>Counts a clipped continuation without inventing an entry, exit, or self duration.</summary>
        internal void Observe(bool entered, bool whole, long children, long ticks, long? self)
        {
            for (CallNode? node = this; node != null && !node.Visible; node = node.Parent) node.Visible = true;
            Overlaps++;
            if (entered) Entries++;
            if (children < 0)
            {
                if (children == -2) Truncated++;
                else Open++;
                return;
            }
            if (!whole) Clipped++;
            Inclusive = checked(Inclusive + ticks);
            if (self.HasValue) Self = checked(Self + self.Value);
            else MissingSelf++;
        }

        /// <summary>Names both the historical owner evidence and effective method, including uncertain claims.</summary>
        internal static string Endpoint(ProbeMethod method, int coverage)
        {
            string owner = method.Mod ?? (method.Basis == OwnershipBasis.Shared ? "Shared" : "Unresolved");
            string candidates = method.Candidates.Count == 0 ? "" : " · candidates " + string.Join(", ", method.Candidates);
            string basis = method.Basis == OwnershipBasis.Shared ? "" : $" · {method.Basis ?? OwnershipBasis.Unknown}";
            return $"{method.Name} · R{method.Revision}/C{coverage}\n{owner}{basis}{candidates}";
        }

        /// <summary>Identifies an ordered path independently of the current page, node index, and ring slots.</summary>
        internal string Identity => Append(new StringBuilder(), true).ToString();

        /// <summary>Shows measured levels and makes the unknown start of a path explicit.</summary>
        internal string Trail => Append(new StringBuilder(), false).ToString();

        /// <summary>Builds a visible breadcrumb or stable click target in one pass of at most 64 levels.</summary>
        private StringBuilder Append(StringBuilder text, bool identity)
        {
            if (Parent != null) Parent.Append(text, identity);
            else if (identity) text.Append("root/").Append(MissingParent);
            else if (MissingParent != 0) text.Append("Missing parent #").Append(MissingParent);
            if (identity) return text.Append($"/{Binding.Revision}:{Binding.Key.Module:N}:{Binding.Key.Token:x8}");
            if (text.Length > 0) text.Append(" → ");
            return text.Append(Binding.Name).Append(" [R").Append(Binding.Revision).Append(']');
        }

        internal string Title => Parent == null ? MissingParent == 0 ? "Measured root" : $"Missing parent #{MissingParent}" :
            "From " + Endpoint(Parent.Binding, Parent.Row.Revision.Coverage);

        /// <summary>Formats the same child cost in either direction without adding the parent's inclusive time.</summary>
        internal string Describe(long frequency)
        {
            string Time(long value) => $"{value * (1000.0 / frequency):G7} ms";
            string inclusive = Open + Truncated == 0 ? Time(Inclusive) : "unavailable";
            string self = Open + Truncated + MissingSelf == 0 ? Time(Self) : "unavailable";
            string coverage = Overlaps == 0 ? "Ancestor outside selection" : $"{Entries} {(Entries == 1 ? "entry" : "entries")} · {Clipped} clipped";
            if (Open != 0) coverage += $" · {Open} open";
            if (Truncated != 0) coverage += $" · {Truncated} truncated";
            if (MissingSelf != 0) coverage += $" · {MissingSelf} missing child evidence";
            return $"→ {Endpoint(Binding, Row.Revision.Coverage)}\n{coverage}\nInclusive {inclusive} · observed self {self}" +
                (Depth > 2 ? $"\nLevel {Depth} · {Trail}" : "");
        }
    }

    internal sealed class CallTree
    {
        private readonly Dictionary<(CallNode? Parent, ProbeMethod Binding, long Missing), CallNode> index =
            new Dictionary<(CallNode?, ProbeMethod, long), CallNode>();
        private readonly List<CallNode> order = new List<CallNode>();
        internal readonly int Thread;
        internal readonly DetailLoss Loss;
        internal readonly bool Partial;
        internal readonly double? Floor;
        internal bool Stable;
        internal int Count => order.Count;

        /// <summary>Captures lane-wide coverage once. Each node keeps the publication and epoch of its own entry.</summary>
        internal CallTree(int thread, DetailLoss loss, bool partial, double? floor)
        {
            Thread = thread;
            Loss = loss;
            Partial = partial;
            Floor = floor;
        }

        /// <summary>Interns a path prefix using the measured parent only. Missing sequences never join known roots.</summary>
        internal CallNode Bind(CallNode? parent, ProbeMethod binding, RankRow row, long missing)
        {
            var key = (parent, binding, missing);
            if (!index.TryGetValue(key, out var node))
            {
                node = new CallNode(parent, binding, row, missing);
                index.Add(key, node);
                order.Add(node);
            }
            return node;
        }

        /// <summary>Rebinds a selected path across refreshes using the capture's immutable publications.</summary>
        internal CallNode? Resolve(CallNode prior)
        {
            var parent = prior.Parent == null ? null : Resolve(prior.Parent);
            if (prior.Parent != null && parent == null) return null;
            return index.TryGetValue((parent, prior.Binding, prior.MissingParent), out var node) && node.Visible ? node : null;
        }

        /// <summary>Lists one level, or directs the same edge rows toward or away from a method or exact path.</summary>
        internal IEnumerable<CallNode> Rows(CallView view, RankRow? method = null, CallNode? focus = null)
        {
            if (!Stable) yield break;
            foreach (var node in order)
            {
                if (!node.Visible) continue;
                if (view == CallView.Tree)
                {
                    if (node.Parent == focus) yield return node;
                    continue;
                }
                if (node.Overlaps == 0 || node.Parent == null && node.MissingParent == 0) continue;
                var endpoint = view == CallView.Callers ? node : node.Parent;
                if (endpoint != null && (focus == null ? endpoint.Row == method : endpoint == focus)) yield return node;
            }
        }

        /// <summary>Returns all retained paths in first-entry order for offline reporting.</summary>
        internal IEnumerable<CallNode> Paths => order.Where(node => Stable && node.Visible);

        /// <summary>Reports shared limitations even when the selected method has no retained edges.</summary>
        internal string Status =>
            (!Stable ? "Trace changed during review. Waiting for a stable sample.\n" : "") +
            (Thread == 0 ? "Thread unavailable" : $"Thread {Thread}") +
            (Partial ? " · retained subset" : "") + (Loss == DetailLoss.None ? "" : $" · {Loss}") +
            (Floor.HasValue ? $" · floor {Floor:G5} ms" : " · floor unavailable") +
            "\nNearest measured parent only. Unmeasured calls may intervene. Self includes waits. Inclusive costs overlap.";
    }

    internal sealed partial class ModRanking
    {
        private CallTree? calls;

        /// <summary>Builds at most one ordered path index for a visible selection, outside the probe callbacks.</summary>
        /// <returns>Measured paths for this capture, lane, frame, and investigation scope.</returns>
        internal CallTree Calls()
        {
            if (calls != null) return calls;
            int thread = Lane < 0 ? evidence.MainThread : Workers.TryGetValue(Lane, out int worker) ? worker : 0;
            var tree = new CallTree(thread, evidence.Loss, Partial || Gap, evidence.FloorMilliseconds);
            tree.Stable = Walk(new MethodWindow(this), null, null, tree);
            if (tree.Stable) calls = tree;
            return tree;
        }

        internal bool HasCallTree => calls != null;
    }
}
