using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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
    /// read by something loud (it is printed, logged, thrown with or on, or handed back) before it is set anew or the method ends.
    /// A path that ends in a throw has said what it says. Anything not understood is "not recorded".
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

            var said = Said(compilation, counter, allowHandedOut: IsNonZeroConstantStep(count));
            if (said.Count == 0)
            {
                return false;
            }

            var work = PlacesAfter(count, graph, counter);
            return work.Count > 0 && IsSaidOnEveryPath(work, said, counter);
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

        private static bool IsSaidOnEveryPath(Queue<(BasicBlock Block, int From)> work, HashSet<SyntaxNode> said, ILocalSymbol counter)
        {
            var seen = new HashSet<int>();
            // Bounded by the graph: each block is queued from its start once.
            while (work.Count > 0)
            {
                var (block, from) = work.Dequeue();
                if (block.Kind == BasicBlockKind.Exit)
                {
                    return false;
                }

                var ended = false;
                foreach (var operation in OperationsOf(block).Skip(from))
                {
                    if (operation.DescendantsAndSelf().Any(node => said.Contains(node.Syntax)))
                    {
                        ended = true;
                        break;
                    }

                    if (operation.DescendantsAndSelf().Any(node => SetsAnew(node, counter)))
                    {
                        return false;
                    }
                }

                if (ended)
                {
                    continue;
                }

                foreach (var next in new[] { block.ConditionalSuccessor, block.FallThroughSuccessor })
                {
                    if (next?.Destination is { } destination && seen.Add(destination.Ordinal))
                    {
                        work.Enqueue((destination, 0));
                    }
                }
            }

            return true;
        }

        private static List<IOperation> OperationsOf(BasicBlock block) =>
            block.BranchValue is { } branch ? block.Operations.Append(branch).ToList() : block.Operations.ToList();

        // The reads of the counter that say it: what follows the value to a loud sink, a throw that carries it, or a return from a member
        // that is visible outside the assembly and that nothing here calls.
        private static HashSet<SyntaxNode> Said(Compilation compilation, ILocalSymbol counter, bool allowHandedOut)
        {
            var said = new HashSet<SyntaxNode>();
            foreach (var read in SymbolReads.ReferencesTo(compilation, counter))
            {
                if (read.FirstAncestorOrSelf<ThrowStatementSyntax>() is not null
                    || read.FirstAncestorOrSelf<ThrowExpressionSyntax>() is not null
                    || SymbolReads.EvaluateExpressionLoudSink(compilation, read) == LoudSinkOutcome.ProvenLoud
                    || (allowHandedOut && IsHandedOut(compilation, read)))
                {
                    said.Add(read);
                }
            }

            return said;
        }

        // Only a step by a non-zero constant counts how many times a branch ran; summing a variable (total += i) mixes values, so returning total does not record the branch.
        private static bool IsNonZeroConstantStep(IOperation count) =>
            count switch
            {
                IIncrementOrDecrementOperation => true,
                ICompoundAssignmentOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } compound =>
                    IsNonZeroConstant(compound.Value),
                ISimpleAssignmentOperation assignment
                    when ValidityTests.StripConversions(assignment.Value) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } sum =>
                    IsNonZeroConstant(sum.LeftOperand) || IsNonZeroConstant(sum.RightOperand),
                _ => false,
            };

        private static bool IsNonZeroConstant(IOperation operation) =>
            ValidityTests.StripConversions(operation) is { ConstantValue: { HasValue: true, Value: { } value } }
            && ConstantReads.CompareNumbers(value, 0) is not (null or 0);

        private static bool IsHandedOut(Compilation compilation, SimpleNameSyntax read)
        {
            var returned = read.Ancestors().FirstOrDefault(node => node is ReturnStatementSyntax or StatementSyntax or LambdaExpressionSyntax);
            if (returned is not ReturnStatementSyntax)
            {
                return false;
            }

            var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, read.SyntaxTree);
            return model.GetEnclosingSymbol(read.SpanStart) is IMethodSymbol { MethodKind: MethodKind.Ordinary } method
                && SymbolReads.IsExposed(method)
                && SymbolReads.CallSitesOf(compilation, method.OriginalDefinition).Count == 0;
        }

        private static bool SetsAnew(IOperation node, ILocalSymbol counter) =>
            node switch
            {
                ISimpleAssignmentOperation assignment => IsCounter(assignment.Target, counter)
                    && !assignment.Value.DescendantsAndSelf().Any(value => IsCounter(value, counter)),
                IArgumentOperation { Parameter.RefKind: RefKind.Out } argument => IsCounter(argument.Value, counter),
                _ => false,
            };

        private static bool IsCounter(IOperation operation, ILocalSymbol counter) =>
            ValidityTests.StripConversions(operation) is ILocalReferenceOperation local && SymbolEqualityComparer.Default.Equals(local.Local, counter);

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
