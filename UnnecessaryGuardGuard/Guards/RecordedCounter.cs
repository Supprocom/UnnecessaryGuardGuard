using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Whether a count held in a local is a record: on every path of the method's control flow graph from the count, the local is
    /// read by something loud (it is printed, logged, or thrown with or on) before it is set anew or the method ends.
    /// The paths run through finally regions, into the method's own catches and through its local functions.
    /// A path that ends in a throw out of the method, or in a catch that logs, has said what it says. Anything not understood is "not recorded".
    /// </summary>
    internal static class RecordedCounter
    {
        private static readonly ConditionalWeakTable<Compilation, ConditionalWeakTable<IOperation, CacheEntry>> HoldsCache = new();

        /// <summary>True when the count <paramref name="count"/> of <paramref name="counter"/> is said on every path that follows it.</summary>
        public static bool Holds(Compilation compilation, IOperation count, ILocalSymbol counter, ControlFlowGraph? graph = null)
        {
            if (graph is not null)
            {
                return ComputeHolds(compilation, count, counter, graph);
            }

            var crossMethodDepth = AnalysisLimits.Current.CrossMethodDepth;
            var byCount = HoldsCache.GetValue(compilation, static _ => new ConditionalWeakTable<IOperation, CacheEntry>());
            var entry = byCount.TryGetValue(count, out var cached)
                ? cached
                : byCount.GetValue(
                    count,
                    key => new CacheEntry(counter, crossMethodDepth, ComputeHolds(compilation, key, counter, null)));
            return entry.Matches(counter, crossMethodDepth)
                ? entry.Holds
                : ComputeHolds(compilation, count, counter, null);
        }

        private static bool ComputeHolds(Compilation compilation, IOperation count, ILocalSymbol counter, ControlFlowGraph? graph)
        {
            graph ??= GraphAround(count);
            if (graph is null)
            {
                return false;
            }

            var said = Said(compilation, counter);
            if (said.Count == 0)
            {
                return false;
            }

            said.UnionWith(LogsInCatches(compilation, count));
            var work = PlacesAfter(count, graph, counter);
            return work.Count > 0
                && new PathWalk(graph, said, counter, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default), null).Run(work) == PathOutcome.Said;
        }

        private static ControlFlowGraph? GraphAround(IOperation count)
        {
            var root = count;
            while (root.Parent is { } up)
            {
                root = up;
            }

            return root is IMethodBodyOperation or IBlockOperation or IConstructorBodyOperation
                ? MethodFacts.SharedGraph(root)
                : null;
        }

        // The places in the graph right after the count (or after the foreach-owned Enumerable.Where call holding a lambda count).
        private static Queue<(BasicBlock Block, int From)> PlacesAfter(IOperation count, ControlFlowGraph graph, ILocalSymbol counter)
        {
            var work = new Queue<(BasicBlock Block, int From)>();
            foreach (var block in graph.Blocks)
            {
                var operations = OperationsOf(block);
                for (var index = 0; index < operations.Count; index++)
                {
                    if (operations[index].DescendantsAndSelf().Any(node => node.Syntax == count.Syntax))
                    {
                        work.Enqueue((block, index + 1));
                    }
                }
            }

            if (work.Count == 0 && EnclosingForEachWhereLambda(count, counter) is { } lambda)
            {
                PlacesAfterLambda(lambda, graph, work);
            }

            return work;
        }

        private static IAnonymousFunctionOperation? EnclosingForEachWhereLambda(IOperation count, ILocalSymbol counter)
        {
            IAnonymousFunctionOperation? lambda = null;
            for (var current = count.Parent; current is not null; current = current.Parent)
            {
                if (current is IAnonymousFunctionOperation found)
                {
                    lambda = found;
                    break;
                }
            }

            if (lambda is null || lambda.Body.DescendantsAndSelf().Any(node => SetsAnew(node, counter)))
            {
                return null;
            }

            var delegateNode = lambda.Parent;
            while (delegateNode is IConversionOperation or IDelegateCreationOperation)
            {
                delegateNode = delegateNode.Parent;
            }

            if (delegateNode is not IArgumentOperation { Parent: IInvocationOperation filter })
            {
                return null;
            }

            var applied = filter.TargetMethod.ReducedFrom ?? filter.TargetMethod;
            if (!string.Equals(applied.Name, nameof(Enumerable.Where), StringComparison.Ordinal)
                || !WellKnown.IsLibraryType(applied.ContainingType, "System.Linq.Enumerable"))
            {
                return null;
            }

            var sequence = (IOperation)filter;
            while (sequence.Parent is IConversionOperation)
            {
                sequence = sequence.Parent;
            }

            return sequence.Parent is IForEachLoopOperation loop && ReferenceEquals(loop.Collection, sequence)
                ? lambda
                : null;
        }

        private static void PlacesAfterLambda(IAnonymousFunctionOperation lambda, ControlFlowGraph graph, Queue<(BasicBlock Block, int From)> work)
        {
            foreach (var block in graph.Blocks)
            {
                var operations = OperationsOf(block);
                for (var index = 0; index < operations.Count; index++)
                {
                    if (operations[index].DescendantsAndSelf().Any(node =>
                            node is IFlowAnonymousFunctionOperation flow && SymbolEqualityComparer.Default.Equals(flow.Symbol, lambda.Symbol)))
                    {
                        work.Enqueue((block, index + 1));
                    }
                }
            }
        }

        private static List<IOperation> OperationsOf(BasicBlock block) =>
            block.BranchValue is { } branch ? block.Operations.Append(branch).ToList() : block.Operations.ToList();

        // The reads of the counter that say it: what follows the value to a loud sink, or a throw that carries it. A count
        // that is only stored or returned is said by nothing.
        private static HashSet<SyntaxNode> Said(Compilation compilation, ILocalSymbol counter)
        {
            var said = new HashSet<SyntaxNode>();
            foreach (var read in SymbolReads.ReferencesTo(compilation, counter))
            {
                if (read.FirstAncestorOrSelf<ThrowStatementSyntax>() is not null
                    || read.FirstAncestorOrSelf<ThrowExpressionSyntax>() is not null
                    || SymbolReads.EvaluateCountReadSink(compilation, read) == LoudSinkOutcome.ProvenLoud)
                {
                    said.Add(read);
                }
            }

            return said;
        }

        // A catch that logs has said that the work was broken off, as a throw out of the method does.
        private static IEnumerable<SyntaxNode> LogsInCatches(Compilation compilation, IOperation count)
        {
            var root = count;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            return root.DescendantsAndSelf()
                .OfType<ICatchClauseOperation>()
                .SelectMany(static clause => clause.Handler.DescendantsAndSelf())
                .OfType<IInvocationOperation>()
                .Where(call => SiteColumnRules.IsLogging(compilation, call))
                .Select(static call => call.Syntax);
        }

        // Every way the counter gets a value that doesn't come from the one it held.
        private static bool SetsAnew(IOperation node, ILocalSymbol counter) =>
            node switch
            {
                ISimpleAssignmentOperation assignment => IsCounter(assignment.Target, counter)
                    && !assignment.Value.DescendantsAndSelf().Any(value => IsCounter(value, counter)),
                IDeconstructionAssignmentOperation deconstruction => Assigns(deconstruction.Target, counter)
                    && !deconstruction.Value.DescendantsAndSelf().Any(value => IsCounter(value, counter)),
                IArgumentOperation { Parameter.RefKind: RefKind.Out } argument => IsCounter(argument.Value, counter),
                IArgumentOperation { Parameter.RefKind: RefKind.Ref } argument => IsCounter(argument.Value, counter) && !KeepsCount(argument),
                _ => false,
            };

        private static bool Assigns(IOperation target, ILocalSymbol counter) =>
            target is ITupleOperation tuple
                ? tuple.Elements.Any(element => Assigns(element, counter))
                : IsCounter(target, counter);

        // The framework's atomic reads and additions leave the count a count of what it counted.
        private static bool KeepsCount(IArgumentOperation argument)
        {
            if (argument.Parent is not IInvocationOperation call)
            {
                return false;
            }

            var method = call.TargetMethod;
            if (WellKnown.IsSdkType(call, method.ContainingType, "System.Threading.Volatile"))
            {
                return string.Equals(method.Name, nameof(Volatile.Read), StringComparison.Ordinal);
            }

            return WellKnown.IsSdkType(call, method.ContainingType, "System.Threading.Interlocked")
                && method.Name is nameof(Interlocked.Increment) or nameof(Interlocked.Decrement) or nameof(Interlocked.Add) or nameof(Interlocked.Read);
        }

        private static bool IsCounter(IOperation operation, ILocalSymbol counter) =>
            ValidityTests.StripConversions(operation) is ILocalReferenceOperation local && SymbolEqualityComparer.Default.Equals(local.Local, counter);

        // What the paths from some places do with the count: every one says it, one reaches the end without, or one loses it.
        private enum PathOutcome
        {
            Said,
            Passes,
            Lost,
        }

        // The paths of one graph, or of one finally region of it.
        private sealed class PathWalk
        {
            private readonly ControlFlowGraph _graph;
            private readonly HashSet<SyntaxNode> _said;
            private readonly ILocalSymbol _counter;
            private readonly HashSet<IMethodSymbol> _entered;
            private readonly ControlFlowRegion? _region;
            private readonly Queue<(BasicBlock Block, int From)> _work = new();
            private readonly HashSet<int> _seen = new();
            private bool _passes;

            public PathWalk(
                ControlFlowGraph graph,
                HashSet<SyntaxNode> said,
                ILocalSymbol counter,
                HashSet<IMethodSymbol> entered,
                ControlFlowRegion? region)
            {
                _graph = graph;
                _said = said;
                _counter = counter;
                _entered = entered;
                _region = region;
            }

            public PathOutcome Run(IEnumerable<(BasicBlock Block, int From)> places)
            {
                foreach (var place in places)
                {
                    _work.Enqueue(place);
                }

                // Bounded by the graph: each block is queued from its start once.
                while (_work.Count > 0)
                {
                    var (block, from) = _work.Dequeue();
                    if (block.Kind == BasicBlockKind.Exit)
                    {
                        _passes = true;
                    }
                    else if (!Walk(block, from))
                    {
                        return PathOutcome.Lost;
                    }
                }

                return _passes ? PathOutcome.Passes : PathOutcome.Said;
            }

            // False when a path from here loses the count.
            private bool Walk(BasicBlock block, int from)
            {
                foreach (var operation in OperationsOf(block).Skip(from))
                {
                    var step = Step(operation, block);
                    if (step != PathOutcome.Passes)
                    {
                        return step == PathOutcome.Said;
                    }
                }

                var semantics = block.FallThroughSuccessor?.Semantics;
                if (semantics is ControlFlowBranchSemantics.Throw or ControlFlowBranchSemantics.Rethrow && !Raise(block))
                {
                    return false;
                }

                if (semantics == ControlFlowBranchSemantics.StructuredExceptionHandling && !LeaveFinally(block))
                {
                    return false;
                }

                return Follow(block.ConditionalSuccessor) && Follow(block.FallThroughSuccessor);
            }

            private PathOutcome Step(IOperation operation, BasicBlock block)
            {
                var nodes = operation.DescendantsAndSelf().ToList();
                if (nodes.Any(node => _said.Contains(node.Syntax)))
                {
                    return PathOutcome.Said;
                }

                foreach (var call in nodes.OfType<IInvocationOperation>())
                {
                    var called = LocalFunction(call.TargetMethod.OriginalDefinition);
                    if (called != PathOutcome.Passes)
                    {
                        return called;
                    }
                }

                var runsCode = nodes.Any(static node => node is IInvocationOperation or IObjectCreationOperation or IPropertyReferenceOperation or IAwaitOperation);
                return (runsCode && !Raise(block)) || nodes.Any(node => SetsAnew(node, _counter))
                    ? PathOutcome.Lost
                    : PathOutcome.Passes;
            }

            // What a call of a local function does with the count before it comes back. An iterator runs nothing when called.
            private PathOutcome LocalFunction(IMethodSymbol method)
            {
                if (method.MethodKind != MethodKind.LocalFunction
                    || !_graph.LocalFunctions.Contains(method, SymbolEqualityComparer.Default)
                    || method.DeclaringSyntaxReferences.Any(static reference => reference.GetSyntax().DescendantNodes().OfType<YieldStatementSyntax>().Any())
                    || !_entered.Add(method))
                {
                    return PathOutcome.Passes;
                }

                var body = _graph.GetLocalFunctionControlFlowGraph(method);
                var outcome = new PathWalk(body, _said, _counter, _entered, null).Run(new[] { (body.Blocks[0], 0) });
                _entered.Remove(method);
                return outcome;
            }

            private bool Follow(ControlFlowBranch? branch) =>
                branch?.Destination is not { } destination || Enter(branch.FinallyRegions, destination);

            // The finally regions run in order before control arrives.
            private bool Enter(IEnumerable<ControlFlowRegion> finallyRegions, BasicBlock destination)
            {
                foreach (var region in finallyRegions)
                {
                    var walk = new PathWalk(_graph, _said, _counter, _entered, region);
                    var outcome = walk.Run(new[] { (_graph.Blocks[region.FirstBlockOrdinal], 0) });
                    if (outcome != PathOutcome.Passes)
                    {
                        return outcome == PathOutcome.Said;
                    }
                }

                if (_seen.Add(destination.Ordinal))
                {
                    _work.Enqueue((destination, 0));
                }

                return true;
            }

            // An exception raised here that a catch of this graph takes goes on in that catch. One that leaves says what it says.
            private bool Raise(BasicBlock block)
            {
                var finallyRegions = new List<ControlFlowRegion>();
                for (var region = block.EnclosingRegion; region?.EnclosingRegion is { } parent; region = parent)
                {
                    if (region.Kind != ControlFlowRegionKind.Try)
                    {
                        continue;
                    }

                    var takesAll = false;
                    foreach (var handler in parent.NestedRegions)
                    {
                        if (handler.Kind == ControlFlowRegionKind.Finally)
                        {
                            finallyRegions.Add(handler);
                        }
                        else if (handler.Kind is ControlFlowRegionKind.Catch or ControlFlowRegionKind.FilterAndHandler)
                        {
                            if (!Enter(finallyRegions, _graph.Blocks[handler.FirstBlockOrdinal]))
                            {
                                return false;
                            }

                            takesAll |= handler.Kind == ControlFlowRegionKind.Catch
                                && (handler.ExceptionType?.SpecialType == SpecialType.System_Object
                                    || WellKnown.IsLibraryType(handler.ExceptionType, "System.Exception"));
                        }
                    }

                    if (takesAll)
                    {
                        break;
                    }
                }

                return true;
            }

            // The end of a finally region: the one being walked passes on; one the count sits in goes where control was leaving to.
            private bool LeaveFinally(BasicBlock block)
            {
                var ended = block.EnclosingRegion;
                while (ended is not null && ended.Kind != ControlFlowRegionKind.Finally)
                {
                    ended = ended.EnclosingRegion;
                }

                if (ended is null)
                {
                    return true;
                }

                if (ended.FirstBlockOrdinal == _region?.FirstBlockOrdinal)
                {
                    _passes = true;
                    return true;
                }

                var leaving = _graph.Blocks
                    .SelectMany(static source => new[] { source.ConditionalSuccessor, source.FallThroughSuccessor })
                    .OfType<ControlFlowBranch>()
                    .Where(branch => branch.FinallyRegions.Contains(ended));
                foreach (var branch in leaving)
                {
                    var rest = branch.FinallyRegions.SkipWhile(region => region != ended).Skip(1);
                    if (branch.Destination is { } destination && !Enter(rest, destination))
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        private sealed class CacheEntry
        {
            public CacheEntry(ILocalSymbol counter, int crossMethodDepth, bool holds)
            {
                Counter = counter;
                CrossMethodDepth = crossMethodDepth;
                Holds = holds;
            }

            public ILocalSymbol Counter { get; }

            public int CrossMethodDepth { get; }

            public bool Holds { get; }

            public bool Matches(ILocalSymbol counter, int crossMethodDepth) =>
                CrossMethodDepth == crossMethodDepth && SymbolEqualityComparer.Default.Equals(Counter, counter);
        }
    }
}
