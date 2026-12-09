using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>The control flow graph of one body with its dominators, for placing guards (spec 4, UGG2002).</summary>
    internal sealed class GuardFlow
    {
        private readonly ControlFlowGraph _graph;
        private readonly bool[] _reachable;
        private readonly bool[][] _dominators;

        private GuardFlow(ControlFlowGraph graph)
        {
            _graph = graph;
            var count = graph.Blocks.Length;
            _reachable = new bool[count];
            MarkReachable();
            _dominators = new bool[count][];
            ComputeDominators();
        }

        /// <summary>The graph of a method, constructor or block body; null when there is none.</summary>
        public static GuardFlow? Create(IOperation root)
        {
            // The block an analyzer is handed may be the body inside a method or constructor body operation.
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            try
            {
                var graph = root switch
                {
                    IMethodBodyOperation method => ControlFlowGraph.Create(method),
                    IConstructorBodyOperation constructor => ControlFlowGraph.Create(constructor),
                    IBlockOperation block => ControlFlowGraph.Create(block),
                    _ => null,
                };
                return graph is null ? null : new GuardFlow(graph);
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        /// <summary>The first reachable block that evaluates something written inside the span; null when none does.</summary>
        public int? BlockOf(TextSpan span)
        {
            foreach (var block in _graph.Blocks.Where(block => _reachable[block.Ordinal]))
            {
                var operations = block.BranchValue is null ? block.Operations : block.Operations.Add(block.BranchValue);
                if (operations.Any(operation => operation.DescendantsAndSelf().Any(node => !node.Syntax.Span.IsEmpty && span.Contains(node.Syntax.Span))))
                {
                    return block.Ordinal;
                }
            }

            return null;
        }

        /// <summary>The nearest block that dominates every given block.</summary>
        public int? NearestCommonDominator(IReadOnlyList<int> blocks)
        {
            var common = Enumerable.Range(0, _reachable.Length).Where(b => blocks.All(g => _dominators[g][b])).ToList();
            return common.Count == 0 ? null : common.OrderByDescending(b => _dominators[b].Count(d => d)).First();
        }

        /// <summary>True when the body can leave or loop back from the block without entering any of the stop blocks.</summary>
        public bool CanFinishAvoiding(int from, ISet<int> stops)
        {
            var seen = new HashSet<int> { from };
            var pending = new Stack<int>();
            pending.Push(from);
            while (pending.Count > 0)
            {
                var block = _graph.Blocks[pending.Pop()];
                if (block.Kind == BasicBlockKind.Exit || !Successors(block).Any())
                {
                    return true;
                }

                foreach (var next in Successors(block))
                {
                    if (!stops.Contains(next) && next <= from)
                    {
                        return true;
                    }

                    if (!stops.Contains(next) && seen.Add(next))
                    {
                        pending.Push(next);
                    }
                }
            }

            return false;
        }

        /// <summary>The syntax where the block branches (after any straight-line declarations in the block), for naming the dominating point.</summary>
        public SyntaxNode BranchPointOf(int ordinal)
        {
            var block = _graph.Blocks[ordinal];
            if (block.BranchValue?.Syntax is { } branchSyntax)
            {
                var lastSetupEnd = 0;
                foreach (var operation in block.Operations)
                {
                    if (operation is not IFlowCaptureOperation && !branchSyntax.Span.Contains(operation.Syntax.Span))
                    {
                        lastSetupEnd = Math.Max(lastSetupEnd, operation.Syntax.Span.End);
                    }
                }

                for (var node = branchSyntax; node is not null; node = node.Parent)
                {
                    if (node is Microsoft.CodeAnalysis.CSharp.Syntax.IfStatementSyntax or Microsoft.CodeAnalysis.CSharp.Syntax.SwitchStatementSyntax
                        && node.SpanStart >= lastSetupEnd)
                    {
                        return node;
                    }
                }

                return branchSyntax;
            }

            return StartOf(ordinal);
        }

        /// <summary>The syntax where the block starts, for naming the dominating point.</summary>
        public SyntaxNode StartOf(int ordinal)
        {
            var block = _graph.Blocks[ordinal];
            return block.Operations.FirstOrDefault()?.Syntax ?? block.BranchValue?.Syntax ?? _graph.OriginalOperation.Syntax;
        }

        private static IEnumerable<int> Successors(BasicBlock block)
        {
            if (block.ConditionalSuccessor?.Destination is { } conditional)
            {
                yield return conditional.Ordinal;
            }

            if (block.FallThroughSuccessor?.Destination is { } next)
            {
                yield return next.Ordinal;
            }
        }

        private void MarkReachable()
        {
            var pending = new Stack<int>();
            pending.Push(0);
            _reachable[0] = true;
            while (pending.Count > 0)
            {
                foreach (var next in Successors(_graph.Blocks[pending.Pop()]))
                {
                    if (!_reachable[next])
                    {
                        _reachable[next] = true;
                        pending.Push(next);
                    }
                }
            }
        }

        private void ComputeDominators()
        {
            var count = _reachable.Length;
            for (var b = 0; b < count; b++)
            {
                _dominators[b] = new bool[count];
                for (var d = 0; d < count; d++)
                {
                    _dominators[b][d] = b == 0 ? d == 0 : _reachable[b] && _reachable[d];
                }
            }

            var changed = true;
            while (changed)
            {
                changed = false;
                for (var b = 1; b < count; b++)
                {
                    // UGG override: UGG3002
                    // Drop: the blocks that no path from the entry reaches are not given dominators
                    // Trace: an unreachable block has no code that runs, so no finding can come from it; their dominator sets stay as initialised
                    if (!_reachable[b])
                    {
                        continue;
                    }

                    var predecessors = _graph.Blocks[b].Predecessors.Select(p => p.Source.Ordinal).Where(p => _reachable[p]).ToList();
                    for (var d = 0; d < count; d++)
                    {
                        var holds = d == b || (predecessors.Count > 0 && predecessors.All(p => _dominators[p][d]));
                        if (_dominators[b][d] && !holds)
                        {
                            _dominators[b][d] = false;
                            changed = true;
                        }
                    }
                }
            }
        }
    }
}
