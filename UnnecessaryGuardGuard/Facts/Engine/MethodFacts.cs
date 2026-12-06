using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// What is known about each tracked value at every point of one method body. The body is analysed on its control
    /// flow graph by forward dataflow over the basic blocks. A lambda or a local function is analysed as a method of
    /// its own: a variable of the outer method is not tracked inside it.
    /// </summary>
    internal sealed class MethodFacts
    {
        private const int WidenAfterVisits = 3;
        private const int WidenEverywhereAfterVisits = 12;
        private const int StepsPerBlock = 64;
        private const int MinimumSteps = 1000;

        private readonly ControlFlowGraph _graph;
        private readonly FactContext _context;
        private readonly FactEvaluator _evaluator;
        private readonly FactAssumer _assumer;
        private readonly FactTransfer _transfer;
        private readonly FactState?[] _inStates;
        private readonly int[] _visits;
        private readonly Dictionary<SyntaxNode, BlockPosition> _positions = new();
        private readonly SortedSet<int> _pending = new();

        private MethodFacts(ControlFlowGraph graph, FactContext context)
        {
            _graph = graph;
            _context = context;
            _evaluator = new FactEvaluator(context);
            _assumer = new FactAssumer(context, _evaluator);
            _transfer = new FactTransfer(context, _evaluator);
            _inStates = new FactState?[graph.Blocks.Length];
            _visits = new int[graph.Blocks.Length];
        }

        /// <summary>
        /// False when the iteration ran out of steps. The result is then no knowledge at all: every query answers with
        /// the declarations only.
        /// </summary>
        public bool Converged { get; private set; }

        /// <summary>
        /// The state where the method returns normally: the join over every normal exit (a <c>return</c> or the end of
        /// the body). False when the iteration did not converge. The state is null when no normal exit is reachable.
        /// </summary>
        public bool TryGetExitState(out FactState? state)
        {
            state = null;
            if (!Converged)
            {
                return false;
            }

            foreach (BasicBlock block in _graph.Blocks)
            {
                if (block.Kind == BasicBlockKind.Exit)
                {
                    state = _inStates[block.Ordinal];
                }
            }

            return true;
        }

        /// <summary>The state at the start of the method.</summary>
        public FactState EntryState => FactState.Entry(_context);

        /// <summary>
        /// Analyses a method, constructor, local function or lambda body. <paramref name="root"/> is the
        /// <c>IMethodBodyOperation</c>, <c>IConstructorBodyOperation</c>, <c>IBlockOperation</c>,
        /// <c>ILocalFunctionOperation</c> or <c>IAnonymousFunctionOperation</c> of the body. Returns null for any
        /// other root, or when the body has no control flow graph.
        /// </summary>
        public static MethodFacts? Create(IMethodSymbol method, IOperation root, bool isPackable) =>
            Create(method, root, isPackable, NoSymbolFacts.Instance);

        /// <summary>As <see cref="Create(IMethodSymbol, IOperation, bool)"/>, with facts from outside the method.</summary>
        public static MethodFacts? Create(IMethodSymbol method, IOperation root, bool isPackable, ISymbolFacts symbolFacts)
        {
            ControlFlowGraph? graph = CreateGraph(root);
            if (graph is null)
            {
                return null;
            }

            var context = new FactContext(method, isPackable, symbolFacts, UntrackedScanner.Scan(root));
            var facts = new MethodFacts(graph, context);
            facts.IndexOperations();
            facts.Solve();
            return facts;
        }

        /// <summary>The fact of an expression in a state.</summary>
        public ValueFact Evaluate(FactState state, IOperation expression) => _evaluator.Evaluate(state, expression);

        /// <summary>The state when a condition has the given truth.</summary>
        public FactState Assume(FactState state, IOperation condition, bool truth) => _assumer.Assume(state, condition, truth);

        /// <summary>
        /// The state just before an operation runs: the state at the entry of its basic block, then the effect of the
        /// block's earlier operations. An operation inside another operation gets the state before the outer one.
        /// Unreachable code gets an unreachable state; null means the operation is not part of this method's graph.
        /// </summary>
        public FactState? FactsBefore(IOperation operation)
        {
            BlockPosition? position = Locate(operation.Syntax);
            if (position is null)
            {
                return null;
            }

            if (!Converged)
            {
                return EntryState;
            }

            FactState? start = _inStates[position.Block];
            if (start is null)
            {
                return EntryState.AsBottom();
            }

            BasicBlock block = _graph.Blocks[position.Block];
            FactState state = start;
            for (int i = 0; i < position.Index; i++)
            {
                state = _transfer.Apply(state, block.Operations[i]);
            }

            return state;
        }

        private static ControlFlowGraph? CreateGraph(IOperation root)
        {
            switch (root)
            {
                case IMethodBodyOperation method:
                    return ControlFlowGraph.Create(method);
                case IConstructorBodyOperation constructor:
                    return ControlFlowGraph.Create(constructor);
                case IBlockOperation block:
                    return ControlFlowGraph.Create(block);
                case ILocalFunctionOperation or IAnonymousFunctionOperation:
                    return CreateNestedGraph(root);
                default:
                    return null;
            }
        }

        // The graph of a lambda or local function is a part of the graph of the body that holds it: it cannot be built
        // from its own body, which has a parent.
        private static ControlFlowGraph? CreateNestedGraph(IOperation nested)
        {
            IOperation top = nested;
            while (top.Parent is { } parent)
            {
                top = parent;
            }

            ControlFlowGraph? outer = top is IMethodBodyOperation or IConstructorBodyOperation or IBlockOperation ? CreateGraph(top) : null;
            return outer is null ? null : FindNested(outer, nested);
        }

        private static ControlFlowGraph? FindNested(ControlFlowGraph graph, IOperation target)
        {
            foreach (IMethodSymbol function in LocalFunctionsOf(graph.Root))
            {
                ControlFlowGraph inner = graph.GetLocalFunctionControlFlowGraphInScope(function);
                if (target is ILocalFunctionOperation local && SymbolEqualityComparer.Default.Equals(local.Symbol, function))
                {
                    return inner;
                }

                if (FindNested(inner, target) is { } deeper)
                {
                    return deeper;
                }
            }

            foreach (BasicBlock block in graph.Blocks)
            {
                foreach (IFlowAnonymousFunctionOperation lambda in FlowLambdasOf(block))
                {
                    ControlFlowGraph inner = graph.GetAnonymousFunctionControlFlowGraphInScope(lambda);
                    if (target is IAnonymousFunctionOperation anonymous && SymbolEqualityComparer.Default.Equals(anonymous.Symbol, lambda.Symbol))
                    {
                        return inner;
                    }

                    if (FindNested(inner, target) is { } deeper)
                    {
                        return deeper;
                    }
                }
            }

            return null;
        }

        private static IEnumerable<IMethodSymbol> LocalFunctionsOf(ControlFlowRegion region)
        {
            foreach (IMethodSymbol function in region.LocalFunctions)
            {
                yield return function;
            }

            foreach (ControlFlowRegion nested in region.NestedRegions)
            {
                foreach (IMethodSymbol function in LocalFunctionsOf(nested))
                {
                    yield return function;
                }
            }
        }

        private static IEnumerable<IFlowAnonymousFunctionOperation> FlowLambdasOf(BasicBlock block)
        {
            foreach (IOperation operation in block.Operations)
            {
                foreach (IOperation node in operation.DescendantsAndSelf())
                {
                    if (node is IFlowAnonymousFunctionOperation lambda)
                    {
                        yield return lambda;
                    }
                }
            }

            if (block.BranchValue is { } branchValue)
            {
                foreach (IOperation node in branchValue.DescendantsAndSelf())
                {
                    if (node is IFlowAnonymousFunctionOperation lambda)
                    {
                        yield return lambda;
                    }
                }
            }
        }

        private BlockPosition? Locate(SyntaxNode syntax)
        {
            for (SyntaxNode? node = syntax; node is not null; node = node.Parent)
            {
                if (_positions.TryGetValue(node, out BlockPosition? position))
                {
                    return position;
                }
            }

            // The graph may have taken the operation apart (a condition split at || or &&, a ! folded into the branch):
            // then the first of the pieces inside it stands for it.
            BlockPosition? first = null;
            foreach (SyntaxNode inner in syntax.DescendantNodes())
            {
                if (_positions.TryGetValue(inner, out BlockPosition? candidate) && (first is null || candidate.IsBefore(first)))
                {
                    first = candidate;
                }
            }

            return first;
        }

        private void IndexOperations()
        {
            foreach (BasicBlock block in _graph.Blocks)
            {
                for (int i = 0; i < block.Operations.Length; i++)
                {
                    Remember(block.Operations[i].Syntax, block.Ordinal, i);
                }

                if (block.BranchValue is { } branchValue)
                {
                    Remember(branchValue.Syntax, block.Ordinal, block.Operations.Length);
                }
            }
        }

        private void Remember(SyntaxNode syntax, int block, int index)
        {
            if (!_positions.ContainsKey(syntax))
            {
                _positions.Add(syntax, new BlockPosition(block, index));
            }
        }

        private void Solve()
        {
            FactState entry = FactState.Entry(_context);
            _inStates[0] = entry;
            _pending.Add(0);
            SeedHandlers(_graph.Root, entry);
            int steps = Math.Max(MinimumSteps, _graph.Blocks.Length * StepsPerBlock);
            while (_pending.Count > 0)
            {
                if (--steps < 0)
                {
                    Converged = false;
                    return;
                }

                int ordinal = _pending.Min;
                _pending.Remove(ordinal);
                Process(_graph.Blocks[ordinal]);
            }

            Converged = true;
        }

        private void SeedHandlers(ControlFlowRegion region, FactState entry)
        {
            if (region.Kind is ControlFlowRegionKind.Catch or ControlFlowRegionKind.Filter or ControlFlowRegionKind.Finally)
            {
                _inStates[region.FirstBlockOrdinal] = entry;
                _pending.Add(region.FirstBlockOrdinal);
            }

            foreach (ControlFlowRegion nested in region.NestedRegions)
            {
                SeedHandlers(nested, entry);
            }
        }

        private void Process(BasicBlock block)
        {
            FactState? incoming = _inStates[block.Ordinal];
            if (incoming is null)
            {
                return;
            }

            FactState state = incoming;
            foreach (IOperation operation in block.Operations)
            {
                state = _transfer.Apply(state, operation);
            }

            IOperation? branchValue = block.BranchValue;
            FactState afterOperations = branchValue is null ? state : _transfer.Apply(state, branchValue);
            if (branchValue is not null && block.ConditionKind != ControlFlowConditionKind.None)
            {
                bool whenTrue = block.ConditionKind == ControlFlowConditionKind.WhenTrue;
                Propagate(block.ConditionalSuccessor, _assumer.Assume(afterOperations, branchValue, whenTrue));
                Propagate(block.FallThroughSuccessor, _assumer.Assume(afterOperations, branchValue, !whenTrue));
                return;
            }

            Propagate(block.FallThroughSuccessor, afterOperations);
        }

        private void Propagate(ControlFlowBranch? branch, FactState edge)
        {
            if (branch?.Destination is not { } destination || edge.IsBottom)
            {
                return;
            }

            FactState outgoing = branch.FinallyRegions.IsEmpty ? edge : HavocFinally(edge, branch.FinallyRegions);
            int ordinal = destination.Ordinal;
            FactState? existing = _inStates[ordinal];
            FactState merged = existing is null ? outgoing : existing.Join(outgoing);
            if (existing is not null && ShouldWiden(destination))
            {
                merged = merged.Widen(existing);
            }

            if (existing is null || !merged.SameAs(existing))
            {
                _inStates[ordinal] = merged;
                _visits[ordinal]++;
                _pending.Add(ordinal);
            }
        }

        // Only a loop head is widened after a few visits; any block is after many, so that the iteration always ends.
        private bool ShouldWiden(BasicBlock block)
        {
            int visits = _visits[block.Ordinal];
            return visits >= WidenEverywhereAfterVisits || (visits >= WidenAfterVisits && IsLoopHead(block));
        }

        private static bool IsLoopHead(BasicBlock block)
        {
            foreach (ControlFlowBranch predecessor in block.Predecessors)
            {
                if (predecessor.Source.Ordinal >= block.Ordinal)
                {
                    return true;
                }
            }

            return false;
        }

        private FactState HavocFinally(FactState state, ImmutableArray<ControlFlowRegion> regions)
        {
            FactState current = state;
            foreach (ControlFlowRegion region in regions)
            {
                for (int ordinal = region.FirstBlockOrdinal; ordinal <= region.LastBlockOrdinal; ordinal++)
                {
                    BasicBlock block = _graph.Blocks[ordinal];
                    foreach (IOperation operation in block.Operations)
                    {
                        current = _transfer.Havoc(current, operation);
                    }

                    if (block.BranchValue is { } branchValue)
                    {
                        current = _transfer.Havoc(current, branchValue);
                    }
                }
            }

            return current;
        }

        private sealed class BlockPosition
        {
            public BlockPosition(int block, int index)
            {
                Block = block;
                Index = index;
            }

            public int Block { get; }

            public int Index { get; }

            public bool IsBefore(BlockPosition other) => Block < other.Block || (Block == other.Block && Index < other.Index);
        }
    }
}
