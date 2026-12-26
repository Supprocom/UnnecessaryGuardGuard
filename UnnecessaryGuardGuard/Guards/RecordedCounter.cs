using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Whether a count held in a local is a record: on every path of the method's control flow graph from the count, the local is
    /// read by something loud (it is printed, logged, thrown with or on, or handed back) before it is set anew or the method ends.
    /// A path that ends in a throw has said what it says. Anything not understood is "not recorded".
    /// </summary>
    internal static class RecordedCounter
    {
        /// <summary>True when the count <paramref name="count"/> of <paramref name="counter"/> is said on every path that follows it.</summary>
        public static bool Holds(Compilation compilation, IOperation count, ILocalSymbol counter, ControlFlowGraph? graph = null)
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

            var work = PlacesAfter(count, graph);
            return work.Count > 0 && IsSaidOnEveryPath(work, said, counter);
        }

        private static ControlFlowGraph? GraphAround(IOperation count)
        {
            var root = count;
            while (root.Parent is { } up)
            {
                root = up;
            }

            return root switch
            {
                IMethodBodyOperation method => ControlFlowGraph.Create(method),
                IBlockOperation block => ControlFlowGraph.Create(block),
                IConstructorBodyOperation constructor => ControlFlowGraph.Create(constructor),
                _ => null,
            };
        }

        // The places in the graph right after the count.
        private static Queue<(BasicBlock Block, int From)> PlacesAfter(IOperation count, ControlFlowGraph graph)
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

            return work;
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
        private static HashSet<SyntaxNode> Said(Compilation compilation, ILocalSymbol counter)
        {
            var said = new HashSet<SyntaxNode>();
            foreach (var read in SymbolReads.ReferencesTo(compilation, counter))
            {
                if (read.FirstAncestorOrSelf<ThrowStatementSyntax>() is not null
                    || read.FirstAncestorOrSelf<ThrowExpressionSyntax>() is not null
                    || SymbolReads.EvaluateExpressionLoudSink(compilation, read) == LoudSinkOutcome.ProvenLoud
                    || IsHandedOut(compilation, read))
                {
                    said.Add(read);
                }
            }

            return said;
        }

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
    }
}
