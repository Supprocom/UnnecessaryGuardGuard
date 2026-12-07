using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using System.Linq;

namespace UnnecessaryGuardGuard.NullSafety
{
    /// <summary>
    /// A must-be-assigned forward analysis over a constructor's control flow graph: the set of tracked members written on
    /// every path to the normal exit. The state is a set of member indexes; joins intersect.
    /// </summary>
    internal sealed class ConstructorExitFlow
    {
        private const string MemberNotNull = "System.Diagnostics.CodeAnalysis.MemberNotNullAttribute";

        private readonly ControlFlowGraph _graph;
        private readonly TrackedMembers _members;
        private readonly ImmutableHashSet<int>[] _written;
        private readonly Dictionary<int, ImmutableHashSet<int>> _finallyWrites = new();
        private readonly HashSet<CaptureId> _capturedThis = new();
        private readonly Dictionary<CaptureId, int> _capturedMembers = new();

        public ConstructorExitFlow(ControlFlowGraph graph, TrackedMembers members)
        {
            _graph = graph;
            _members = members;
            _written = new ImmutableHashSet<int>[graph.Blocks.Length];
            foreach (var block in graph.Blocks)
            {
                foreach (var operation in block.Operations)
                {
                    FindCaptures(operation);
                }
            }

            for (var i = 0; i < _written.Length; i++)
            {
                var builder = ImmutableHashSet.CreateBuilder<int>();
                foreach (var operation in graph.Blocks[i].Operations)
                {
                    Collect(operation, builder);
                }

                Collect(graph.Blocks[i].BranchValue, builder);
                _written[i] = builder.ToImmutable();
            }
        }

        /// <summary>
        /// The members written on every path to the normal exit, or null when the constructor has no normal exit
        /// (it always throws).
        /// </summary>
        public ImmutableHashSet<int>? AssignedAtExit()
        {
            var blocks = _graph.Blocks;
            var states = Solve(0, blocks.Length - 1, ImmutableHashSet<int>.Empty);
            ImmutableHashSet<int>? result = null;
            foreach (var branch in blocks[blocks.Length - 1].Predecessors.Where(branch => branch.Semantics is ControlFlowBranchSemantics.Regular or ControlFlowBranchSemantics.Return))
            {
                var source = states[branch.Source.Ordinal];
                if (source is null)
                {
                    continue;
                }

                var edge = EdgeState(branch, source);
                result = result is null ? edge : result.Intersect(edge);
            }

            return result;
        }

        private ImmutableHashSet<int>?[] Solve(int first, int last, ImmutableHashSet<int> entry)
        {
            var blocks = _graph.Blocks;
            var states = new ImmutableHashSet<int>?[blocks.Length];
            states[first] = entry;
            bool changed;
            do
            {
                changed = false;
                for (var ordinal = first + 1; ordinal <= last; ordinal++)
                {
                    // UGG override: UGG3002
                    // Drop: an unreachable block gets no in-state
                    // Trace: no code in an unreachable block runs, so it contributes nothing to what is assigned at the exit; its slot in the state array stays null
                    if (!blocks[ordinal].IsReachable)
                    {
                        continue;
                    }

                    var state = InState(blocks[ordinal], first, last, states);
                    if (state is null)
                    {
                        continue;
                    }

                    var old = states[ordinal];
                    if (old is null || !old.SetEquals(state))
                    {
                        states[ordinal] = state;
                        changed = true;
                    }
                }
            }
            while (changed);
            return states;
        }

        private ImmutableHashSet<int>? InState(BasicBlock block, int first, int last, ImmutableHashSet<int>?[] states)
        {
            ImmutableHashSet<int>? result = null;
            foreach (var branch in block.Predecessors)
            {
                var source = branch.Source.Ordinal;
                if (source < first || source > last || states[source] is not { } sourceState)
                {
                    continue;
                }

                var edge = EdgeState(branch, sourceState);
                result = result is null ? edge : result.Intersect(edge);
            }

            return result ?? CatchEntryState(block, states);
        }

        /// <summary>A catch or filter starts from what was written before its try began.</summary>
        private static ImmutableHashSet<int>? CatchEntryState(BasicBlock block, ImmutableHashSet<int>?[] states)
        {
            for (var region = block.EnclosingRegion; region is not null; region = region.EnclosingRegion)
            {
                if ((region.Kind == ControlFlowRegionKind.Catch || region.Kind == ControlFlowRegionKind.Filter)
                    && region.FirstBlockOrdinal == block.Ordinal)
                {
                    var tryAndCatch = region;
                    while (tryAndCatch is not null && tryAndCatch.Kind != ControlFlowRegionKind.TryAndCatch)
                    {
                        tryAndCatch = tryAndCatch.EnclosingRegion;
                    }

                    return tryAndCatch is null ? null : states[tryAndCatch.FirstBlockOrdinal];
                }
            }

            return null;
        }

        private ImmutableHashSet<int> EdgeState(ControlFlowBranch branch, ImmutableHashSet<int> sourceState)
        {
            var state = sourceState.Union(_written[branch.Source.Ordinal]);
            foreach (var region in branch.FinallyRegions)
            {
                state = state.Union(FinallyWrites(region));
            }

            return state;
        }

        /// <summary>What a finally region writes whenever it runs: the state at the end of the region's own flow.</summary>
        private ImmutableHashSet<int> FinallyWrites(ControlFlowRegion region)
        {
            if (_finallyWrites.TryGetValue(region.FirstBlockOrdinal, out var known))
            {
                return known;
            }

            _finallyWrites[region.FirstBlockOrdinal] = ImmutableHashSet<int>.Empty;
            var states = Solve(region.FirstBlockOrdinal, region.LastBlockOrdinal, ImmutableHashSet<int>.Empty);
            var end = states[region.LastBlockOrdinal];
            var writes = end is null ? ImmutableHashSet<int>.Empty : end.Union(_written[region.LastBlockOrdinal]);
            _finallyWrites[region.FirstBlockOrdinal] = writes;
            return writes;
        }

        /// <summary>
        /// When an assignment's right side has control flow, the graph captures the target (a field or property
        /// reference on this) first and writes through the capture.
        /// </summary>
        private void FindCaptures(IOperation root)
        {
            foreach (var operation in root.DescendantsAndSelf())
            {
                if (operation is not IFlowCaptureOperation capture)
                {
                    continue;
                }

                if (IsThis(capture.Value))
                {
                    _capturedThis.Add(capture.Id);
                }
                else
                {
                    switch (capture.Value)
                    {
                        case IFieldReferenceOperation field when IsThis(field.Instance):
                            CaptureMember(capture.Id, field.Field);
                            break;
                        case IPropertyReferenceOperation property when IsThis(property.Instance):
                            CaptureMember(capture.Id, property.Property);
                            break;
                    }
                }
            }
        }

        private void CaptureMember(CaptureId captureId, ISymbol member)
        {
            var index = _members.IndexOf(member);
            if (index >= 0)
            {
                _capturedMembers[captureId] = index;
            }
        }

        private void Collect(IOperation? root, ImmutableHashSet<int>.Builder writes)
        {
            if (root is null)
            {
                return;
            }

            foreach (var operation in root.DescendantsAndSelf())
            {
                switch (operation)
                {
                    case ISimpleAssignmentOperation assignment:
                        AddTarget(assignment.Target, writes);
                        break;
                    case ICoalesceAssignmentOperation coalesce:
                        AddTarget(coalesce.Target, writes);
                        break;
                    case IDeconstructionAssignmentOperation deconstruction:
                        AddTarget(deconstruction.Target, writes);
                        break;
                    case IArgumentOperation { Parameter.RefKind: RefKind.Out } argument:
                        AddTarget(argument.Value, writes);
                        break;
                    case IInvocationOperation invocation when IsThis(invocation.Instance):
                        AddAttributeWrites(invocation.TargetMethod, writes);
                        break;
                    default:
                        break;
                }
            }
        }

        private void AddTarget(IOperation? target, ImmutableHashSet<int>.Builder writes)
        {
            switch (target)
            {
                case IFieldReferenceOperation field when IsThis(field.Instance):
                    AddIndex(_members.IndexOf(field.Field), writes);
                    break;
                case IPropertyReferenceOperation property when IsThis(property.Instance):
                    AddIndex(_members.IndexOf(property.Property), writes);
                    break;
                case IFlowCaptureReferenceOperation capture when _capturedMembers.TryGetValue(capture.Id, out var captured):
                    AddIndex(captured, writes);
                    break;
                case ITupleOperation tuple:
                    foreach (var element in tuple.Elements)
                    {
                        AddTarget(element, writes);
                    }

                    break;
                default:
                    break;
            }
        }

        private void AddAttributeWrites(IMethodSymbol method, ImmutableHashSet<int>.Builder writes)
        {
            foreach (var attribute in method.GetAttributes())
            {
                var name = attribute.AttributeClass?.ToDisplayString();
                if (!string.Equals(name, MemberNotNull, StringComparison.Ordinal))
                {
                    continue;
                }

                foreach (var argument in attribute.ConstructorArguments)
                {
                    if (argument.Kind == TypedConstantKind.Array)
                    {
                        foreach (var value in argument.Values)
                        {
                            AddNamed(ConstantReads.StringOf(value), writes);
                        }
                    }
                    else
                    {
                        AddNamed(ConstantReads.StringOf(argument), writes);
                    }
                }
            }
        }

        private void AddNamed(string? name, ImmutableHashSet<int>.Builder writes)
        {
            if (name is null)
            {
                return;
            }

            foreach (var index in _members.IndexesNamed(name))
            {
                writes.Add(index);
            }
        }

        private static void AddIndex(int index, ImmutableHashSet<int>.Builder writes)
        {
            if (index >= 0)
            {
                writes.Add(index);
            }
        }

        private bool IsThis(IOperation? instance) =>
            instance is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance }
            || (instance is IFlowCaptureReferenceOperation reference && _capturedThis.Contains(reference.Id));
    }
}
