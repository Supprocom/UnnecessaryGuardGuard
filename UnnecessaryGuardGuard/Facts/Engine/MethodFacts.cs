using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// What is known about each tracked value at every point of one method body. The body is analysed on its control
    /// flow graph by forward dataflow over the basic blocks. A lambda or a local function is analysed as a method of
    /// its own: a variable of the outer method is not tracked inside it.
    /// </summary>
    internal sealed class MethodFacts
    {
        private readonly ControlFlowGraph _graph;
        private readonly BodyShape _shape;
        private readonly FactContext _context;
        private readonly RecordedSymbolFacts _recordedFacts;
        private readonly FactEvaluator _evaluator;
        private readonly FactAssumer _assumer;
        private readonly FactTransfer _transfer;
        private readonly FactState?[] _inStates;
        private readonly int? _stepLimit;
        private readonly IReadOnlyList<Microsoft.CodeAnalysis.Text.TextSpan> _removedConditions;
        private RemovedSpanIndex? _removedIndex;
        private readonly NeededBlocks _needed;
        private readonly object _stateOriginId;
        // The limits the body was solved with: what is asked of it later runs under them too, whoever asks.
        private readonly AnalysisLimits _limits;

        private MethodFacts(BodyShape shape, ControlFlowGraph graph, FactContext context, RecordedSymbolFacts recordedFacts, int? stepLimit, IReadOnlyList<Microsoft.CodeAnalysis.Text.TextSpan> removedConditions, NeededBlocks needed)
        {
            _stateOriginId = new object();
            _limits = AnalysisLimits.Current;
            _stepLimit = stepLimit;
            _removedConditions = removedConditions;
            _shape = shape;
            _graph = graph;
            _context = context;
            _recordedFacts = recordedFacts;
            _needed = needed;
            _evaluator = new FactEvaluator(context);
            _assumer = new FactAssumer(context, _evaluator);
            _transfer = new FactTransfer(context, _evaluator, IsRemoved);
            _inStates = new FactState?[graph.Blocks.Length];
        }

        // A second run over the same graph, with the same engines and its own states: see RunForward.
        private MethodFacts(MethodFacts source, HashSet<int> stops)
        {
            _stateOriginId = new object();
            _limits = source._limits;
            _stepLimit = source._stepLimit;
            _removedConditions = source._removedConditions;
            _removedIndex = source._removedIndex;
            _shape = source._shape;
            _graph = source._graph;
            _context = source._context;
            _recordedFacts = source._recordedFacts;
            _needed = NeededBlocks.All;
            _evaluator = source._evaluator;
            _assumer = source._assumer;
            _transfer = source._transfer;
            _inStates = new FactState?[_graph.Blocks.Length];
            _stops = stops;
        }

        private MethodFacts(MethodFacts source, CallResults callResults, FactState?[] states)
        {
            _stateOriginId = new object();
            _limits = source._limits;
            _stepLimit = source._stepLimit;
            _removedConditions = source._removedConditions;
            _removedIndex = source._removedIndex;
            _shape = source._shape;
            _graph = source._graph;
            _context = source._context;
            _recordedFacts = source._recordedFacts;
            _needed = NeededBlocks.All;
            _evaluator = new FactEvaluator(_context, callResults);
            _assumer = new FactAssumer(_context, _evaluator);
            _transfer = new FactTransfer(_context, _evaluator, IsRemoved);
            _inStates = states;
            Converged = source.Converged;
        }

        /// <summary>These solved states, with engines that also read what a call returns from its body: for runs forward from one of them.</summary>
        internal MethodFacts Reading(CallResults callResults) => new(this, callResults, (FactState?[])_inStates.Clone());

        /// <summary>The body solved again from its entry with engines that read what calls return.</summary>
        internal MethodFacts SolvedReading(CallResults callResults)
        {
            var read = new MethodFacts(this, callResults, new FactState?[_graph.Blocks.Length]);
            read.Solve();
            return read;
        }

        /// <summary>What reads the results of calls for these engines; null when they do not.</summary>
        internal CallResults? CallResults => _evaluator.CallResults;

        private readonly HashSet<int>? _stops;
        private static readonly ConditionalWeakTable<IOperation, BodyShape> Shapes = new();

        private QueriedSymbols _solveQueried = new();
        private ISymbol[] _solveAsked = Array.Empty<ISymbol>();
        private DialCuts _solveCuts;
        private CrossMethod.Footprint? _solveReads;

        /// <summary>What solving this body read of the compilation's removed checks and route mode.</summary>
        internal CrossMethod.Footprint? SolveReads => _solveReads;

        /// <summary>True when both instances hold the exact same solved basic-block entry states.</summary>
        internal bool SharesSolvedStatesWith(MethodFacts other) => ReferenceEquals(_stateOriginId, other._stateOriginId);

        // The solved states of a run whose solve reads the same under the mode of the other outside facts.
        private MethodFacts(MethodFacts source, ISymbolFacts symbolFacts, NeededBlocks needed, CrossMethod.Footprint? solveReads = null)
        {
            _stateOriginId = source._stateOriginId;
            _limits = source._limits;
            _stepLimit = source._stepLimit;
            _removedConditions = source._removedConditions;
            _removedIndex = source._removedIndex;
            _shape = source._shape;
            _graph = source._graph;
            _needed = needed;
            _recordedFacts = new RecordedSymbolFacts(symbolFacts, source._solveQueried.Copy(), source._solveCuts);
            _context = source._context.With(_recordedFacts);
            _evaluator = new FactEvaluator(_context);
            _assumer = new FactAssumer(_context, _evaluator);
            _transfer = new FactTransfer(_context, _evaluator, IsRemoved);
            _inStates = RebindStates(source._inStates, _context);
            _solveQueried = source._solveQueried;
            _solveAsked = source._solveAsked;
            _solveCuts = source._solveCuts;
            _solveReads = solveReads;
            Converged = source.Converged;
            Steps = source.Steps;
        }

        private static FactState?[] RebindStates(FactState?[] sourceStates, FactContext context)
        {
            var copy = new FactState?[sourceStates.Length];
            for (int i = 0; i < sourceStates.Length; i++)
            {
                copy[i] = sourceStates[i]?.WithContext(context);
            }

            return copy;
        }

        /// <summary>
        /// What solving this body over <paramref name="symbolFacts"/>, the facts of another route mode, would give, without solving
        /// it again; null when the solve here read something the two modes answer differently.
        /// </summary>
        public MethodFacts? ForOtherMode(CrossMethod.CompilationFacts symbolFacts)
        {
            if (_solveReads is null
                || _context.CompilationFacts is not { } solvedOver
                || !_solveReads.Serves(solvedOver.Mode, symbolFacts.Mode))
            {
                return null;
            }

            var copy = new MethodFacts(this, symbolFacts, _needed, _solveReads);
            foreach (ISymbol symbol in _solveAsked)
            {
                _ = symbolFacts.FactOf(symbol);
            }

            return copy;
        }

        /// <summary>
        /// False when the iteration ran out of steps. The result is then no knowledge at all: every query answers with
        /// the declarations only.
        /// </summary>
        public bool Converged { get; private set; }

        /// <summary>The blocks the iteration processed: the work of this run, counted exactly.</summary>
        public int Steps { get; private set; }

        /// <summary>The dials that cut this engine run or any cross-method fact it queried.</summary>
        public DialCuts Cuts => (_assumer.RefinementDepthHit ? DialCuts.RefinementDepth : DialCuts.None) | _recordedFacts.Cuts;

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


        /// <summary>A basic block the forward run reached, with the state at its start.</summary>
        internal sealed record ForwardBlock(BasicBlock Block, FactState In);

        /// <summary>What a forward run reached: false when it did not converge.</summary>
        internal sealed record ForwardRun(bool Converged, IReadOnlyList<ForwardBlock> Reached, IReadOnlyList<ForwardBlock> Stopped);

        /// <summary>
        /// The two places the condition of a guard leads to: <paramref name="seed"/> is the block that starts <paramref name="afterSyntax"/>
        /// (the code that follows the guard), <paramref name="fire"/> is the other place the condition's branches leave to (the
        /// guard's own way out). False when the condition does not lead to exactly these two places.
        /// </summary>
        public bool TryFindExits(Microsoft.CodeAnalysis.Text.TextSpan condition, SyntaxNode afterSyntax, out int seed, out int fire)
        {
            seed = -1;
            fire = -1;
            int seedBlock;
            if (Locate(afterSyntax) is not { Index: 0 } position)
            {
                return false;
            }

            var inside = new HashSet<int>();
            foreach (BasicBlock block in _graph.Blocks)
            {
                if (block.BranchValue is { } branchValue && block.ConditionKind != ControlFlowConditionKind.None && condition.Contains(branchValue.Syntax.Span))
                {
                    inside.Add(block.Ordinal);
                }
            }

            var outside = new HashSet<int>();
            foreach (int ordinal in inside)
            {
                foreach (ControlFlowBranch? branch in new[] { _graph.Blocks[ordinal].ConditionalSuccessor, _graph.Blocks[ordinal].FallThroughSuccessor })
                {
                    if (branch?.Destination is { } destination && !inside.Contains(destination.Ordinal))
                    {
                        outside.Add(destination.Ordinal);
                    }
                }
            }

            // UGG override: UGG7001
            // Why: the two is the two places the summary of this method names, the seed block and the guard's own way out; it counts places in the graph and is no bound that could be set differently.
            if (outside.Count != 2 || !outside.Contains(position.Block))
            {
                return false;
            }

            seedBlock = position.Block;
            seed = seedBlock;
            fire = outside.Single(ordinal => ordinal != seedBlock);
            return true;
        }

        /// <summary>
        /// As <see cref="TryFindExits"/>, with the code at <paramref name="fireSyntax"/> as the guard's own way out (a <c>break</c> leaves to the
        /// statement after the loop), and the other place the condition leads to as the code that follows the guard.
        /// </summary>
        public bool TryFindExitsByFire(Microsoft.CodeAnalysis.Text.TextSpan condition, SyntaxNode fireSyntax, out int seed, out int fire)
        {
            seed = -1;
            fire = -1;
            if (!TryFindExits(condition, fireSyntax, out int other, out int rest))
            {
                return false;
            }

            fire = other;
            seed = rest;
            return true;
        }

        /// <summary>True when the block lies in a catch handler, a filter or a try that has one: what runs there is not the plain flow of the body.</summary>
        public bool IsInCatch(int ordinal) => (uint)ordinal < (uint)_shape.InCatch.Length && _shape.InCatch[ordinal];

        private static bool IsInCatch(ControlFlowRegion region, int ordinal) =>
            region.FirstBlockOrdinal <= ordinal && ordinal <= region.LastBlockOrdinal
            && (region.Kind is ControlFlowRegionKind.Catch or ControlFlowRegionKind.Filter or ControlFlowRegionKind.TryAndCatch
                || region.NestedRegions.Any(nested => IsInCatch(nested, ordinal)));

        /// <summary>
        /// Runs the body again from the start of block <paramref name="seed"/> with <paramref name="state"/> there, and nothing else
        /// reaching it: the blocks the code that follows a guard can reach when the guard's condition holds. The run does not go
        /// on from block <paramref name="stop"/>. When <paramref name="canReachBlock"/> rejects a reached block, returns null immediately.
        /// </summary>
        public ForwardRun? RunForward(int seed, FactState state, int stop, Func<BasicBlock, bool>? canReachBlock = null)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            if (!Converged || (seed != stop && canReachBlock is not null && !canReachBlock(_graph.Blocks[seed])))
            {
                return null;
            }

            var run = new MethodFacts(this, new HashSet<int> { stop });
            var scratch = SolveScratch.Create(_graph.Blocks.Length);
            run._inStates[seed] = state;
            scratch.Pending.Add(seed);
            var limits = AnalysisLimits.Current;
            int steps = _stepLimit ?? Math.Max(limits.MinimumSteps, _graph.Blocks.Length * limits.StepsPerBlock);
            while (scratch.Pending.Count > 0)
            {
                if (--steps < 0)
                {
                    return new ForwardRun(false, Array.Empty<ForwardBlock>(), Array.Empty<ForwardBlock>());
                }

                int ordinal = scratch.Pending.Min;
                scratch.Pending.Remove(ordinal);
                if (ordinal != stop && canReachBlock is not null && !canReachBlock(_graph.Blocks[ordinal]))
                {
                    return null;
                }

                run.Process(_graph.Blocks[ordinal], scratch);
            }

            var reached = new List<ForwardBlock>();
            var stopped = new List<ForwardBlock>();
            foreach (BasicBlock block in _graph.Blocks)
            {
                if (run._inStates[block.Ordinal] is { IsBottom: false } incoming)
                {
                    (block.Ordinal == stop ? stopped : reached).Add(new ForwardBlock(block, incoming));
                }
            }

            return new ForwardRun(true, reached, stopped);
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
        public static MethodFacts? Create(IMethodSymbol method, IOperation root, bool isPackable, ISymbolFacts symbolFacts, int? stepLimit = null) =>
            Create(method, root, isPackable, symbolFacts, stepLimit, removedConditions: null);

        /// <summary>
        /// As above, with the checks whose conditions lie in <paramref name="removedConditions"/> taken out of the body: the
        /// branch on such a condition tests nothing, so neither way out of it narrows anything. That is the state of a body
        /// from which the check was deleted, or more (an exit it had is still analysed, with the state before the check).
        /// </summary>
        public static MethodFacts? Create(
            IMethodSymbol method,
            IOperation root,
            bool isPackable,
            ISymbolFacts symbolFacts,
            int? stepLimit,
            IReadOnlyList<Microsoft.CodeAnalysis.Text.TextSpan>? removedConditions,
            IReadOnlyList<IOperation>? asked = null) =>
            Create(method, root, isPackable, symbolFacts, stepLimit, removedConditions, NeededOf(root, asked, removedConditions));

        /// <summary>As above, solving only the precomputed <paramref name="needed"/> basic blocks of <paramref name="root"/>.</summary>
        public static MethodFacts? Create(
            IMethodSymbol method,
            IOperation root,
            bool isPackable,
            ISymbolFacts symbolFacts,
            int? stepLimit,
            IReadOnlyList<Microsoft.CodeAnalysis.Text.TextSpan>? removedConditions,
            NeededBlocks needed)
        {
            BodyShape shape = ShapeOf(root);

            // A body is read with its model: a root without one has no compilation to tell what is declared here.
            if (shape.Graph is not { } graph || root.SemanticModel?.Compilation is not { } compilation)
            {
                return null;
            }

            bool useBank = CrossMethod.CompilationFacts.SupportsSolveBank(symbolFacts);
            SolveBankKey bankKey = default;
            if (useBank)
            {
                bankKey = MakeBankKey(stepLimit, removedConditions, symbolFacts.SeedsFields);
                if (TryReuseFromSolveBank(shape, bankKey, symbolFacts, needed) is { } reused)
                {
                    return reused;
                }
            }

            return SolveAndPublishBody(method, root, shape, graph, symbolFacts, stepLimit, removedConditions, needed, useBank, bankKey, compilation);
        }

        private static MethodFacts SolveAndPublishBody(
            IMethodSymbol method,
            IOperation root,
            BodyShape shape,
            ControlFlowGraph graph,
            ISymbolFacts symbolFacts,
            int? stepLimit,
            IReadOnlyList<Microsoft.CodeAnalysis.Text.TextSpan>? removedConditions,
            NeededBlocks needed,
            bool useBank,
            SolveBankKey bankKey,
            Compilation compilation)
        {
            var recordedFacts = new RecordedSymbolFacts(symbolFacts);
            FactContext context = CreateSolveContext(method, root, shape, recordedFacts, compilation);
            var facts = new MethodFacts(shape, graph, context, recordedFacts, stepLimit, removedConditions ?? Array.Empty<Microsoft.CodeAnalysis.Text.TextSpan>(), needed);
            SolveReceipt.Builder? receiptBuilder = useBank ? new SolveReceipt.Builder() : null;
            DialHits? dials = DialHits.Current;
            // UGG override: UGG7001
            // Why: the 0 is the neutral hit count when no DialHits counter is active on the calling thread, used only in a delta across Solve().
            int refBefore = dials?.RefinementDepth ?? 0;
            // UGG override: UGG7001
            // Why: the 0 is the neutral hit count when no DialHits counter is active on the calling thread, used only in a delta across Solve().
            int nonConvBefore = dials?.NonConvergence ?? 0;
            ISymbol[] solveAsked;
            CrossMethod.Footprint solveReads;
            using (CrossMethod.Footprint.Record(out solveReads))
            {
                solveAsked = RunBodySolve(facts, context, recordedFacts, receiptBuilder);
            }

            facts._solveQueried = recordedFacts.Queried.Copy();
            facts._solveAsked = solveAsked;
            facts._solveCuts = facts.Cuts;
            // UGG override: UGG7001
            // Why: the 0 is the neutral hit count when no DialHits counter is active on the calling thread, used only in a delta across Solve().
            int refDelta = (dials?.RefinementDepth ?? 0) - refBefore;
            // UGG override: UGG7001
            // Why: the 0 is the neutral hit count when no DialHits counter is active on the calling thread, used only in a delta across Solve().
            int nonConvDelta = (dials?.NonConvergence ?? 0) - nonConvBefore;
            if (receiptBuilder is { Uncacheable: false } && refDelta == 0 && nonConvDelta == 0)
            {
                StoreInSolveBank(shape, bankKey, needed, receiptBuilder.Build(), facts, solveReads);
            }

            return facts;
        }

        private static FactContext CreateSolveContext(IMethodSymbol method, IOperation root, BodyShape shape, RecordedSymbolFacts recordedFacts, Compilation compilation)
        {
            var context = new FactContext(method, recordedFacts, shape.Untracked, compilation)
            {
                Root = root,
                HeldField = (recordedFacts.Inner as CrossMethod.StartingValueFacts)?.Field,
                WriteOnceTernaries = shape.WriteOnceTernaries,
            };
            foreach (CaptureId id in shape.ThisCaptures)
            {
                context.RegisterThisCapture(id);
            }

            foreach (KeyValuePair<CaptureId, IOperation> location in shape.Locations)
            {
                context.RegisterLocationCapture(location.Key, location.Value);
            }

            return context;
        }

        private static ISymbol[] RunBodySolve(
            MethodFacts facts,
            FactContext context,
            RecordedSymbolFacts recordedFacts,
            SolveReceipt.Builder? receiptBuilder)
        {
            recordedFacts.BeginSolve();
            context.BeginSolve();
            using SolveReceipt.Scope receiptScope = SolveReceipt.Enter(receiptBuilder);
            try
            {
                using (CrossMethod.Footprint.Record(out CrossMethod.Footprint reads))
                {
                    facts.Solve();
                    facts._solveReads = reads;
                }
            }
            finally
            {
                context.EndSolve();
            }

            return recordedFacts.EndSolve();
        }

        private static SolveBankKey MakeBankKey(
            int? stepLimit,
            IReadOnlyList<Microsoft.CodeAnalysis.Text.TextSpan>? removedConditions,
            bool seedsFields)
        {
            AnalysisLimits current = AnalysisLimits.Current;
            var engineLimits = new EngineLimitsKey(
                current.StepsPerBlock,
                current.MinimumSteps,
                current.RefinementDepth,
                current.RefineSteps,
                current.DifferenceVariables,
                current.SmallSetSize,
                current.WidenAfterVisits,
                current.WidenEverywhereAfterVisits);
            string removedKey = removedConditions is not { Count: > 0 }
                ? string.Empty
                : string.Join(
                    ",",
                    removedConditions.OrderBy(static s => s.Start).ThenBy(static s => s.Length)
                        .Select(static s => s.Start.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" + s.Length.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            return new SolveBankKey(stepLimit, engineLimits, removedKey, seedsFields);
        }

        private static MethodFacts? TryReuseFromSolveBank(
            BodyShape shape,
            SolveBankKey bankKey,
            ISymbolFacts symbolFacts,
            NeededBlocks needed)
        {
            if (!shape.SolveBank.TryGetValue(bankKey, out ImmutableArray<CachedSolve> entries) || entries.IsDefaultOrEmpty)
            {
                return null;
            }

            for (int i = 0; i < entries.Length; i++)
            {
                CachedSolve entry = entries[i];
                if (entry.Needed.Equals(needed)
                    && CrossMethod.CompilationFacts.TryMatchAndReplaySolveReceipt(symbolFacts, entry.Receipt, exactNeeded: true, out CrossMethod.Footprint? replayReads))
                {
                    CrossMethod.Footprint.UsePlaces(entry.Reads);
                    return new MethodFacts(entry.SolvedFacts, symbolFacts, needed, replayReads);
                }
            }

            for (int i = 0; i < entries.Length; i++)
            {
                CachedSolve entry = entries[i];
                if (!entry.Needed.Equals(needed)
                    && entry.Needed.Covers(needed)
                    && CrossMethod.CompilationFacts.TryMatchAndReplaySolveReceipt(symbolFacts, entry.Receipt, exactNeeded: false, out CrossMethod.Footprint? replayReads))
                {
                    CrossMethod.Footprint.UsePlaces(entry.Reads);
                    return new MethodFacts(entry.SolvedFacts, symbolFacts, needed, replayReads);
                }
            }

            return null;
        }

        private static void StoreInSolveBank(
            BodyShape shape,
            SolveBankKey bankKey,
            NeededBlocks needed,
            SolveReceipt receipt,
            MethodFacts solved,
            CrossMethod.Footprint reads)
        {
            int kept = AnalysisLimits.Current.SolveEntriesPerBody;
            ImmutableArray<CachedSolve> held = shape.SolveBankRef(bankKey).Entries;
            if (!held.IsDefault && held.Length >= kept)
            {
                // Not a dial hit: a full bank costs a solve and changes no answer, and which solves fill it depends on who asked first.
                return;
            }

            var candidate = new CachedSolve(needed, receipt, solved, reads);
            _ = ImmutableInterlocked.Update(
                ref shape.SolveBankRef(bankKey).Entries,
                static (existing, item) =>
                {
                    ImmutableArray<CachedSolve> current = existing.IsDefault ? ImmutableArray<CachedSolve>.Empty : existing;
                    return current.Length >= item.kept ? current : current.Add(item.candidate);
                },
                (candidate, kept));
        }

        /// <summary>
        /// The basic blocks of <paramref name="root"/> needed to answer queries at <paramref name="asked"/> (or <see cref="NeededBlocks.All"/>
        /// when <paramref name="asked"/> is null): the blocks of <paramref name="asked"/>, the blocks of <paramref name="removedConditions"/>,
        /// and every block reachable backwards from them over <see cref="BasicBlock.Predecessors"/>.
        /// </summary>
        public static NeededBlocks NeededOf(
            IOperation root,
            IReadOnlyList<IOperation>? asked,
            IReadOnlyList<Microsoft.CodeAnalysis.Text.TextSpan>? removedConditions)
        {
            if (asked is null)
            {
                return NeededBlocks.All;
            }

            BodyShape shape = ShapeOf(root);
            if (shape.Graph is not { } graph)
            {
                return NeededBlocks.All;
            }

            var mask = new bool[graph.Blocks.Length];
            // Each block is taken once, so the blocks in the order they were marked are also the ones still to be read.
            var marked = new int[graph.Blocks.Length];
            int count = 0;
            EnqueueNeeded(mask, marked, ref count, 0);
            SeedAskedBlocks(shape, asked, mask, marked, ref count);
            if (removedConditions is { Count: > 0 })
            {
                SeedRemovedBlocks(graph, removedConditions, mask, marked, ref count);
            }

            for (int next = 0; next < count; next++)
            {
                BasicBlock current = graph.Blocks[marked[next]];
                foreach (ControlFlowBranch predecessor in current.Predecessors)
                {
                    EnqueueNeeded(mask, marked, ref count, predecessor.Source.Ordinal);
                }
            }

            return NeededBlocks.FromMask(mask, count);
        }

        private static void SeedAskedBlocks(BodyShape shape, IReadOnlyList<IOperation> asked, bool[] mask, int[] marked, ref int count)
        {
            for (int i = 0; i < asked.Count; i++)
            {
                IOperation operation = asked[i];
                SyntaxNode reachedAt = ReachedSyntaxOf(operation);
                if (LocateInShape(shape, reachedAt) is { } beforePos)
                {
                    EnqueueNeeded(mask, marked, ref count, beforePos.Block);
                }

                if (!ReferenceEquals(reachedAt, operation.Syntax) && LocateInShape(shape, operation.Syntax) is { } ownPos)
                {
                    EnqueueNeeded(mask, marked, ref count, ownPos.Block);
                }
            }
        }

        private static void SeedRemovedBlocks(
            ControlFlowGraph graph,
            IReadOnlyList<Microsoft.CodeAnalysis.Text.TextSpan> removedConditions,
            bool[] mask,
            int[] marked,
            ref int count)
        {
            if (removedConditions.Count == 1)
            {
                Microsoft.CodeAnalysis.Text.TextSpan only = removedConditions[0];
                foreach (BasicBlock block in graph.Blocks)
                {
                    if (block.BranchValue is { } branchValue && only.Contains(branchValue.Syntax.Span))
                    {
                        EnqueueNeeded(mask, marked, ref count, block.Ordinal);
                    }
                }

                return;
            }

            RemovedSpanIndex index = RemovedSpanIndex.Create(removedConditions);
            foreach (BasicBlock block in graph.Blocks)
            {
                if (block.BranchValue is { } branchValue && index.Contains(branchValue.Syntax.Span))
                {
                    EnqueueNeeded(mask, marked, ref count, block.Ordinal);
                }
            }
        }

        private static void EnqueueNeeded(bool[] mask, int[] marked, ref int count, int ordinal)
        {
            if ((uint)ordinal < (uint)mask.Length && !mask[ordinal])
            {
                mask[ordinal] = true;
                marked[count] = ordinal;
                count++;
            }
        }

        private static SyntaxNode ReachedSyntaxOf(IOperation operation) =>
            operation switch
            {
                IConditionalOperation { Condition: { } condition } => condition.Syntax,
                ICoalesceOperation { Value: { } value } => value.Syntax,
                _ => operation.Syntax,
            };

        /// <summary>The symbols this engine asked the outside facts about, so the proof can name the routes its answer rested on.</summary>
        public QueriedSymbols Queried => _recordedFacts.Queried;

        /// <summary>The context: keys of operations and the declared defaults.</summary>
        public FactContext Context => _context;

        /// <summary>The state when <c>left op right</c> has the given truth.</summary>
        public FactState AssumeRelation(FactState state, IOperation left, BinaryOperatorKind kind, IOperation right, bool truth)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            return _assumer.AssumeRelation(state, left, kind, right, truth);
        }

        /// <summary>The state when <c>operand op other</c> has the given truth, the other side known as a fact only.</summary>
        public FactState AssumeAgainst(FactState state, IOperation operand, BinaryOperatorKind kind, ValueFact other, bool truth)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            return _assumer.AssumeAgainst(state, operand, kind, other, truth);
        }

        /// <summary>The state when the operand is (or is not) null.</summary>
        public FactState AssumeNull(FactState state, IOperation operand, bool wantNull)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            return _assumer.AssumeNullTest(state, operand, wantNull);
        }

        /// <summary>The state when the value matches (or does not match) the pattern.</summary>
        public FactState AssumePattern(FactState state, IOperation value, IPatternOperation pattern, bool truth)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            return _assumer.AssumePatternTest(state, value, pattern, truth);
        }

        /// <summary>The state when <c>string.IsNullOrEmpty</c> or <c>IsNullOrWhiteSpace</c> of the argument has the given truth.</summary>
        public FactState AssumeStringTest(FactState state, IOperation argument, string name, bool truth)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            return _assumer.AssumeStringTest(state, argument, name, truth);
        }

        /// <summary>The state after one straight-line operation ran.</summary>
        public FactState TransferOne(FactState state, IOperation operation)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            return _transfer.Apply(state, operation);
        }

        /// <summary>
        /// The state after the operations ran in order. The operations must be straight-line code (no branch, loop,
        /// short-circuit or conditional expression inside): their effects are applied unconditionally.
        /// </summary>
        public FactState TransferThrough(FactState state, IEnumerable<IOperation> operations)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            FactState current = state;
            foreach (IOperation operation in operations)
            {
                current = _transfer.Apply(current, operation);
            }

            return current;
        }

        /// <summary>The state after the tracked value was assigned the value of an expression.</summary>
        public FactState AssignKey(FactState state, TrackedValue key, IOperation value)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            return _transfer.AssignKey(state, key, value);
        }

        /// <summary>The fact of an expression in a state.</summary>
        public ValueFact Evaluate(FactState state, IOperation expression)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            return _evaluator.Evaluate(state, expression);
        }

        /// <summary>The state when a condition has the given truth.</summary>
        public FactState Assume(FactState state, IOperation condition, bool truth)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            return _assumer.Assume(state, condition, truth);
        }

        /// <summary>Thread-isolated <see cref="Assume"/> for a shared helper engine called concurrently across worker threads.</summary>
        internal FactState AssumeIsolated(FactState state, IOperation condition, bool truth)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            return new FactAssumer(_context, _evaluator).Assume(state, condition, truth);
        }

        /// <summary>Re-evaluates the state's definitions against its current facts.</summary>
        public FactState Refine(FactState state)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            return _assumer.Refine(state);
        }

        /// <summary>
        /// The state just before an operation runs: the state at the entry of its basic block, then the effect of the
        /// block's earlier operations. An operation inside another operation gets the state before the outer one.
        /// Unreachable code gets an unreachable state; null means the operation is not part of this method's graph.
        /// </summary>
        public FactState? FactsBefore(IOperation operation, WalkMemo? memo = null)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            // An `if` or a `?:` is reached where its condition is evaluated, and a `??` where its value is. The graph may number the block of a
            // branch (a throw) below the block of the condition, so the earliest block among the parts of the statement is not the place it is reached.
            BlockPosition? position = Locate(ReachedSyntaxOf(operation));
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
            if (memo is not null)
            {
                return WalkOn(memo, block, position.Block, position.Index, start);
            }

            FactState state = start;
            for (int i = 0; i < position.Index; i++)
            {
                state = _transfer.Apply(state, block.Operations[i]);
            }

            return state;
        }

        // From the furthest state the memo holds, keeping each further one for as long as applying the operations costs nothing.
        private FactState WalkOn(WalkMemo memo, BasicBlock block, int number, int end, FactState start)
        {
            int from = 0;
            FactState state = start;
            if (memo.Reached(this, number, end) is { } kept)
            {
                (from, state) = kept;
            }

            bool free = true;
            for (int i = from; i < end; i++)
            {
                (long, int, int) before = memo.Cost();
                state = _transfer.Apply(state, block.Operations[i]);
                free = free && memo.Cost() == before;
                if (free)
                {
                    memo.Keep(this, number, i + 1, state);
                }
            }

            return state;
        }

        /// <summary>
        /// The states one asker has reached in the blocks it walked, so that asking about many places of one long block walks it once
        /// and not once for each place. A state is kept only while the operations up to it cost nothing when applied: one that is
        /// charged steps or counts a dial is applied again, so that the asker is charged and counts what it would without this.
        /// </summary>
        public sealed class WalkMemo
        {
            private readonly Dictionary<(MethodFacts Facts, int Block), (int Index, FactState State)> _reached = new();

            public WalkMemo(Func<(long Steps, int Refinement, int NonConvergence)> cost) => Cost = cost;

            public Func<(long Steps, int Refinement, int NonConvergence)> Cost { get; }

            // The state kept for the block, when it lies no further than end.
            internal (int Index, FactState State)? Reached(MethodFacts facts, int block, int end) =>
                _reached.TryGetValue((facts, block), out (int Index, FactState State) kept) && kept.Index <= end ? kept : null;

            internal void Keep(MethodFacts facts, int block, int index, FactState state)
            {
                if (!_reached.TryGetValue((facts, block), out (int Index, FactState State) kept) || kept.Index < index)
                {
                    _reached[(facts, block)] = (index, state);
                }
            }
        }

        /// <summary>
        /// The state on first reaching an operation at the head of a loop from outside the loop, excluding loop back-edges.
        /// </summary>
        public FactState? PreHeaderFacts(IOperation operation)
        {
            using AnalysisLimits.Scope own = AnalysisLimits.Enter(_limits);
            BlockPosition? position = Locate(operation.Syntax);
            if (position is null)
            {
                return null;
            }

            if (!Converged)
            {
                return EntryState;
            }

            if (position.Index > 0)
            {
                return FactsBefore(operation);
            }

            if (position.Block == 0)
            {
                return _inStates[0];
            }

            FactState joined = EntryState.AsBottom();
            BasicBlock target = _graph.Blocks[position.Block];
            foreach (ControlFlowBranch predecessor in target.Predecessors)
            {
                if (predecessor.Source.Ordinal < position.Block && OutgoingEdgeState(predecessor.Source, predecessor) is { } edge)
                {
                    joined = joined.Join(edge);
                }
            }

            return joined;
        }

        internal bool IsRemovedConditionSpan(Microsoft.CodeAnalysis.Text.TextSpan span)
        {
            int count = _removedConditions.Count;
            if (count == 0)
            {
                return false;
            }

            if (count == 1)
            {
                return _removedConditions[0].Contains(span);
            }

            return GetRemovedIndex().Contains(span);
        }

        private RemovedSpanIndex GetRemovedIndex()
        {
            RemovedSpanIndex? existing = System.Threading.Volatile.Read(ref _removedIndex);
            if (existing is not null)
            {
                return existing;
            }

            RemovedSpanIndex created = RemovedSpanIndex.Create(_removedConditions);
            return System.Threading.Interlocked.CompareExchange(ref _removedIndex, created, null) ?? created;
        }

        private bool IsRemoved(IOperation branchValue) => IsRemovedConditionSpan(branchValue.Syntax.Span);

        // The starts in order, and at each the furthest end of the conditions up to it: a span is contained in one of them when the
        // furthest end of those that start at or before it reaches its end.
        private sealed class RemovedSpanIndex
        {
            private readonly int[] _starts;
            private readonly int[] _reach;

            private RemovedSpanIndex(int[] starts, int[] reach)
            {
                _starts = starts;
                _reach = reach;
            }

            public static RemovedSpanIndex Create(IReadOnlyList<Microsoft.CodeAnalysis.Text.TextSpan> removed)
            {
                var ordered = new Microsoft.CodeAnalysis.Text.TextSpan[removed.Count];
                for (int i = 0; i < removed.Count; i++)
                {
                    ordered[i] = removed[i];
                }

                Array.Sort(ordered, static (a, b) => a.Start.CompareTo(b.Start));
                var starts = new int[ordered.Length];
                var reach = new int[ordered.Length];
                int furthest = ordered[0].End;
                for (int i = 0; i < ordered.Length; i++)
                {
                    starts[i] = ordered[i].Start;
                    if (ordered[i].End > furthest)
                    {
                        furthest = ordered[i].End;
                    }

                    reach[i] = furthest;
                }

                return new RemovedSpanIndex(starts, reach);
            }

            public bool Contains(Microsoft.CodeAnalysis.Text.TextSpan span)
            {
                int found = Array.BinarySearch(_starts, span.Start);
                if (found < 0)
                {
                    found = ~found - 1;
                }
                else
                {
                    while (found + 1 < _starts.Length && _starts[found + 1] == span.Start)
                    {
                        found++;
                    }
                }

                return found >= 0 && _reach[found] >= span.End;
            }
        }

        private FactState? OutgoingEdgeState(BasicBlock source, ControlFlowBranch branch)
        {
            FactState? incoming = _inStates[source.Ordinal];
            if (incoming is null)
            {
                return null;
            }

            FactState state = incoming;
            foreach (IOperation operation in source.Operations)
            {
                state = _transfer.Apply(state, operation);
            }

            IOperation? branchValue = source.BranchValue;
            FactState afterOperations = branchValue is null ? state : _transfer.Apply(state, branchValue);
            FactState edge = afterOperations;
            if (branchValue is not null && source.ConditionKind != ControlFlowConditionKind.None && !IsRemoved(branchValue))
            {
                bool whenTrue = source.ConditionKind == ControlFlowConditionKind.WhenTrue;
                bool isConditional = ReferenceEquals(branch, source.ConditionalSuccessor);
                edge = _assumer.Assume(afterOperations, branchValue, isConditional ? whenTrue : !whenTrue);
            }

            return branch.FinallyRegions.IsEmpty ? edge : HavocFinally(edge, branch.FinallyRegions);
        }

        private static void FindCaptures(ControlFlowGraph graph, List<CaptureId> thisCaptures, List<KeyValuePair<CaptureId, IOperation>> locations)
        {
            var state = new CaptureScanState(thisCaptures);
            foreach (BasicBlock block in graph.Blocks)
            {
                foreach (IOperation operation in block.Operations)
                {
                    OperationWalk.Visit(operation, ref state, VisitCaptureNode);
                }

                if (block.BranchValue is { } branch)
                {
                    OperationWalk.Visit(branch, ref state, VisitCaptureNode);
                }
            }

            if (state.Written is null || state.Captured is null)
            {
                return;
            }

            foreach (CaptureId id in state.Written)
            {
                if (state.Captured.TryGetValue(id, out IOperation? location))
                {
                    locations.Add(new KeyValuePair<CaptureId, IOperation>(id, location));
                }
            }
        }

        private static bool VisitCaptureNode(IOperation node, ref CaptureScanState state)
        {
            switch (node)
            {
                case IFlowCaptureOperation { Value: IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } } capture:
                    state.ThisCaptures.Add(capture.Id);
                    (state.Captured ??= new Dictionary<CaptureId, IOperation>())[capture.Id] = capture.Value;
                    break;
                case IFlowCaptureOperation other:
                    (state.Captured ??= new Dictionary<CaptureId, IOperation>())[other.Id] = other.Value;
                    break;
                case IAssignmentOperation { Target: IFlowCaptureReferenceOperation target }:
                    (state.Written ??= new HashSet<CaptureId>()).Add(target.Id);
                    break;
                case IIncrementOrDecrementOperation { Target: IFlowCaptureReferenceOperation incremented }:
                    (state.Written ??= new HashSet<CaptureId>()).Add(incremented.Id);
                    break;
                default:
                    break;
            }

            return true;
        }

        private struct CaptureScanState
        {
            public CaptureScanState(List<CaptureId> thisCaptures)
            {
                ThisCaptures = thisCaptures;
                Captured = null;
                Written = null;
            }

            public List<CaptureId> ThisCaptures { get; }

            public Dictionary<CaptureId, IOperation>? Captured { get; set; }

            public HashSet<CaptureId>? Written { get; set; }
        }

        private static readonly ConditionalWeakTable<IOperation, ControlFlowGraph?> Graphs = new();

        /// <summary>The flow graph of <paramref name="root"/>, built once for every rule that reads it; null when it has none.</summary>
        internal static ControlFlowGraph? SharedGraph(IOperation root) => Graphs.GetValue(root, static key => CreateGraph(key));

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

            ControlFlowGraph? outer = top is IMethodBodyOperation or IConstructorBodyOperation or IBlockOperation ? ShapeOf(top).Graph : null;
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

        private static IReadOnlyList<IFlowAnonymousFunctionOperation> FlowLambdasOf(BasicBlock block)
        {
            List<IFlowAnonymousFunctionOperation>? found = null;
            foreach (IOperation operation in block.Operations)
            {
                OperationWalk.Visit(operation, ref found, CollectFlowLambda);
            }

            if (block.BranchValue is { } branchValue)
            {
                OperationWalk.Visit(branchValue, ref found, CollectFlowLambda);
            }

            return found is null ? Array.Empty<IFlowAnonymousFunctionOperation>() : found;
        }

        private static bool CollectFlowLambda(IOperation node, ref List<IFlowAnonymousFunctionOperation>? found)
        {
            if (node is IFlowAnonymousFunctionOperation lambda)
            {
                (found ??= new List<IFlowAnonymousFunctionOperation>()).Add(lambda);
            }

            return true;
        }

        // The graph may have taken the operation apart (a condition split at || or &&, a ! folded into the branch, a ??
        // turned into a branch): then the first of the pieces inside it stands for it, and it is reached before the
        // statement that holds the pieces together. Otherwise the nearest enclosing piece of the graph is used.
        private BlockPosition? Locate(SyntaxNode syntax) => LocateInShape(_shape, syntax);

        private static BlockPosition? LocateInShape(BodyShape shape, SyntaxNode syntax) =>
            shape.Located.GetOrAdd(syntax, node => ComputeLocation(shape.Positions, node));

        private static BlockPosition? ComputeLocation(IReadOnlyDictionary<SyntaxNode, BlockPosition> positions, SyntaxNode syntax)
        {
            BlockPosition? first = null;
            if (positions.TryGetValue(syntax, out BlockPosition? own))
            {
                first = own;
            }

            foreach (SyntaxNode inner in syntax.DescendantNodes())
            {
                if (positions.TryGetValue(inner, out BlockPosition? candidate) && (first is null || candidate.IsBefore(first)))
                {
                    first = candidate;
                }
            }

            if (first is not null)
            {
                return first;
            }

            for (SyntaxNode? node = syntax.Parent; node is not null; node = node.Parent)
            {
                if (positions.TryGetValue(node, out BlockPosition? position))
                {
                    return position;
                }
            }

            return null;
        }

        private static BodyShape ShapeOf(IOperation root) => Shapes.GetValue(root, static key => BuildShape(key));

        internal static ControlFlowGraph? GraphOf(IOperation root) => ShapeOf(root).Graph;

        private static BodyShape BuildShape(IOperation root)
        {
            ControlFlowGraph? graph = SharedGraph(root);
            var positions = new Dictionary<SyntaxNode, BlockPosition>();
            var thisCaptures = new List<CaptureId>();
            var locations = new List<KeyValuePair<CaptureId, IOperation>>();
            if (graph is null)
            {
                return new BodyShape(null, positions, new ConcurrentDictionary<SyntaxNode, BlockPosition?>(), new HashSet<ISymbol>(SymbolEqualityComparer.Default), thisCaptures, locations, Array.Empty<bool>(), ImmutableDictionary<ISymbol, ImmutableArray<(ILocalSymbol, IConditionalOperation)>>.Empty, new ConcurrentDictionary<SolveBankKey, SolveBankBucket>());
            }

            var inCatch = new bool[graph.Blocks.Length];
            foreach (BasicBlock block in graph.Blocks)
            {
                inCatch[block.Ordinal] = IsInCatch(graph.Root, block.Ordinal);
                for (int i = 0; i < block.Operations.Length; i++)
                {
                    Remember(positions, block.Operations[i].Syntax, block.Ordinal, i);
                }

                if (block.BranchValue is { } branchValue)
                {
                    Remember(positions, branchValue.Syntax, block.Ordinal, block.Operations.Length);
                }
            }

            FindCaptures(graph, thisCaptures, locations);
            return new BodyShape(graph, positions, new ConcurrentDictionary<SyntaxNode, BlockPosition?>(), UntrackedScanner.Scan(root), thisCaptures, locations, inCatch, ScanWriteOnceTernaries(root), new ConcurrentDictionary<SolveBankKey, SolveBankBucket>());
        }

        internal static IReadOnlyDictionary<ISymbol, ImmutableArray<(ILocalSymbol Dependent, IConditionalOperation Ternary)>> ScanWriteOnceTernaries(IOperation root)
        {
            var scan = new WriteOnceTernaryScanState();
            OperationWalk.Visit(root, ref scan, VisitWriteOnceTernaryNode);
            if (scan.Candidates is null || scan.WriteCounts is null)
            {
                return ImmutableDictionary<ISymbol, ImmutableArray<(ILocalSymbol, IConditionalOperation)>>.Empty;
            }

            Dictionary<ISymbol, ImmutableArray<(ILocalSymbol Dependent, IConditionalOperation Ternary)>.Builder>? map = null;
            for (int i = 0; i < scan.Candidates.Count; i++)
            {
                var (flag, dep, ternary) = scan.Candidates[i];
                if (scan.WriteCounts.TryGetValue(flag, out int flagWrites) && flagWrites == 1
                    && scan.WriteCounts.TryGetValue(dep, out int depWrites) && depWrites == 1)
                {
                    map ??= new Dictionary<ISymbol, ImmutableArray<(ILocalSymbol, IConditionalOperation)>.Builder>(SymbolEqualityComparer.Default);
                    if (!map.TryGetValue(flag, out var builder))
                    {
                        builder = ImmutableArray.CreateBuilder<(ILocalSymbol, IConditionalOperation)>();
                        map[flag] = builder;
                    }

                    builder.Add((dep, ternary));
                }
            }

            return map is null
                ? ImmutableDictionary<ISymbol, ImmutableArray<(ILocalSymbol, IConditionalOperation)>>.Empty
                : map.ToDictionary(static pair => pair.Key, static pair => pair.Value.ToImmutable(), SymbolEqualityComparer.Default);
        }

        private static bool VisitWriteOnceTernaryNode(IOperation node, ref WriteOnceTernaryScanState scan)
        {
            if (node is IVariableDeclaratorOperation { Initializer: not null } declarator)
            {
                RecordLocalWrite(ref scan, declarator.Symbol);
                if (declarator.Initializer is { Value: { } initVal }
                    && FactContext.Unwrap(initVal) is IConditionalOperation { WhenFalse: not null } ternary
                    && FactContext.Unwrap(ternary.Condition) is ILocalReferenceOperation condRef)
                {
                    (scan.Candidates ??= new List<(ILocalSymbol, ILocalSymbol, IConditionalOperation)>()).Add((condRef.Local, declarator.Symbol, ternary));
                }

                return true;
            }

            foreach (IOperation target in WriteTargets.TargetsOf(node))
            {
                if (target is ILocalReferenceOperation written)
                {
                    RecordLocalWrite(ref scan, written.Local);
                }
            }

            return true;
        }

        private static void RecordLocalWrite(ref WriteOnceTernaryScanState scan, ILocalSymbol local)
        {
            Dictionary<ISymbol, int> writeCounts = scan.WriteCounts ??= new Dictionary<ISymbol, int>(SymbolEqualityComparer.Default);
            writeCounts.TryGetValue(local, out int prev);
            writeCounts[local] = prev + 1;
        }

        private struct WriteOnceTernaryScanState
        {
            public Dictionary<ISymbol, int>? WriteCounts { get; set; }

            public List<(ILocalSymbol Flag, ILocalSymbol Dependent, IConditionalOperation Ternary)>? Candidates { get; set; }
        }

        private static void Remember(Dictionary<SyntaxNode, BlockPosition> positions, SyntaxNode syntax, int block, int index)
        {
            if (!positions.ContainsKey(syntax))
            {
                positions.Add(syntax, new BlockPosition(block, index));
            }
        }

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Auto)]
        private readonly record struct EngineLimitsKey(
            int StepsPerBlock,
            int MinimumSteps,
            int RefinementDepth,
            int RefineSteps,
            int DifferenceVariables,
            int SmallSetSize,
            int WidenAfterVisits,
            int WidenEverywhereAfterVisits);

        private readonly record struct SolveBankKey(
            int? StepLimit,
            EngineLimitsKey Limits,
            string RemovedKey,
            bool SeedsFields);

        private sealed record CachedSolve(NeededBlocks Needed, SolveReceipt Receipt, MethodFacts SolvedFacts, CrossMethod.Footprint Reads);

        private sealed class SolveBankBucket
        {
            public ImmutableArray<CachedSolve> Entries = ImmutableArray<CachedSolve>.Empty;
        }

        // What every run over one body shares: it depends on the body alone, and nothing in it is written after it is built (except the concurrent SolveBank).
        private sealed record BodyShape(
            ControlFlowGraph? Graph,
            IReadOnlyDictionary<SyntaxNode, BlockPosition> Positions,
            ConcurrentDictionary<SyntaxNode, BlockPosition?> Located,
            HashSet<ISymbol> Untracked,
            IReadOnlyList<CaptureId> ThisCaptures,
            IReadOnlyList<KeyValuePair<CaptureId, IOperation>> Locations,
            bool[] InCatch,
            IReadOnlyDictionary<ISymbol, ImmutableArray<(ILocalSymbol Dependent, IConditionalOperation Ternary)>>? WriteOnceTernaries,
            ConcurrentDictionary<SolveBankKey, SolveBankBucket> SolveBankMap)
        {
            public SolveBankBucket SolveBankRef(SolveBankKey key) => SolveBankMap.GetOrAdd(key, static _ => new SolveBankBucket());

            public SolveBankFacade SolveBank => new(SolveBankMap);
        }

        private readonly struct SolveBankFacade
        {
            private readonly ConcurrentDictionary<SolveBankKey, SolveBankBucket> _map;

            public SolveBankFacade(ConcurrentDictionary<SolveBankKey, SolveBankBucket> map) => _map = map;

            public bool TryGetValue(SolveBankKey key, out ImmutableArray<CachedSolve> entries)
            {
                if (_map.TryGetValue(key, out SolveBankBucket? bucket))
                {
                    entries = bucket.Entries;
                    return !entries.IsDefaultOrEmpty;
                }

                entries = ImmutableArray<CachedSolve>.Empty;
                return false;
            }
        }

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Auto)]
        private readonly record struct SolveScratch(SortedSet<int> Pending, int[] Visits, int[] BackVisits)
        {
            public static SolveScratch Create(int blockCount) => new(new SortedSet<int>(), new int[blockCount], new int[blockCount]);

            // A loop head is widened after a few changes that arrive along its back edges, never because the code before the
            // loop changed: that would throw away what the outer loops know. Any block is widened after many changes, so
            // that the iteration always ends.
            public bool ShouldWiden(int ordinal, bool backEdge) =>
                Visits[ordinal] >= AnalysisLimits.Current.WidenEverywhereAfterVisits
                || (backEdge && BackVisits[ordinal] >= AnalysisLimits.Current.WidenAfterVisits);
        }

        private void Solve()
        {
            var scratch = SolveScratch.Create(_graph.Blocks.Length);
            FactState entry = FactState.Entry(_context);
            _inStates[0] = entry;
            scratch.Pending.Add(0);
            SeedHandlers(_graph.Root, entry, scratch);
            var limits = AnalysisLimits.Current;
            int steps = _stepLimit ?? Math.Max(limits.MinimumSteps, _graph.Blocks.Length * limits.StepsPerBlock);
            while (scratch.Pending.Count > 0)
            {
                if (--steps < 0)
                {
                    Converged = false;
                    Budgets.CountNonConvergence(_graph.OriginalOperation.Syntax);
                    return;
                }

                int ordinal = scratch.Pending.Min;
                scratch.Pending.Remove(ordinal);
                Steps++;
                Process(_graph.Blocks[ordinal], scratch);
            }

            Converged = true;
        }

        private void SeedHandlers(ControlFlowRegion region, FactState entry, SolveScratch scratch)
        {
            if (region.Kind is ControlFlowRegionKind.Catch or ControlFlowRegionKind.Filter or ControlFlowRegionKind.Finally
                && _needed.Contains(region.FirstBlockOrdinal))
            {
                // A handler is reached after any part of its block ran, calls included.
                _inStates[region.FirstBlockOrdinal] = entry.ForgetMutableLengths();
                scratch.Pending.Add(region.FirstBlockOrdinal);
            }

            foreach (ControlFlowRegion nested in region.NestedRegions)
            {
                SeedHandlers(nested, entry, scratch);
            }
        }

        private void Process(BasicBlock block, SolveScratch scratch)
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
                if (IsRemoved(branchValue))
                {
                    Propagate(block, block.ConditionalSuccessor, afterOperations, scratch);
                    Propagate(block, block.FallThroughSuccessor, afterOperations, scratch);
                    return;
                }

                bool whenTrue = block.ConditionKind == ControlFlowConditionKind.WhenTrue;
                Propagate(block, block.ConditionalSuccessor, _assumer.Assume(afterOperations, branchValue, whenTrue), scratch);
                Propagate(block, block.FallThroughSuccessor, _assumer.Assume(afterOperations, branchValue, !whenTrue), scratch);
                return;
            }

            Propagate(block, block.FallThroughSuccessor, afterOperations, scratch);
        }

        private void Propagate(BasicBlock source, ControlFlowBranch? branch, FactState edge, SolveScratch scratch)
        {
            if (branch?.Destination is not { } destination || edge.IsBottom || !_needed.Contains(destination.Ordinal))
            {
                return;
            }

            FactState outgoing = branch.FinallyRegions.IsEmpty ? edge : HavocFinally(edge, branch.FinallyRegions);
            int ordinal = destination.Ordinal;
            FactState? existing = _inStates[ordinal];
            FactState merged = existing is null ? outgoing : existing.Join(outgoing);
            bool backEdge = source.Ordinal >= ordinal;
            if (existing is not null && scratch.ShouldWiden(ordinal, backEdge))
            {
                merged = merged.Widen(existing);
            }

            if (existing is null || !merged.SameAs(existing))
            {
                _inStates[ordinal] = merged;
                scratch.Visits[ordinal]++;
                if (backEdge)
                {
                    scratch.BackVisits[ordinal]++;
                }

                if (_stops is null || !_stops.Contains(ordinal))
                {
                    scratch.Pending.Add(ordinal);
                }
            }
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

        private sealed class RecordedSymbolFacts : ISymbolFacts
        {
            private readonly ISymbolFacts _inner;
            private HashSet<ISymbol>? _solveAsked;
            private Dictionary<ISymbol, (ValueFact Fact, DialCuts Cuts)>? _solveFacts;
            private Dictionary<IMethodSymbol, (bool Pure, DialCuts Cuts)>? _solvePure;
            private int _cuts;

            public RecordedSymbolFacts(ISymbolFacts inner)
                : this(inner, new QueriedSymbols(), DialCuts.None)
            {
            }

            public RecordedSymbolFacts(ISymbolFacts inner, QueriedSymbols queried, DialCuts cuts)
            {
                _inner = inner;
                Queried = queried;
                _cuts = (int)cuts;
            }

            public ISymbolFacts Inner => _inner;

            public void BeginSolve()
            {
                _solveAsked = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
                if (_inner.UnderlyingCompilationFacts?.HasActiveRequest != true)
                {
                    _solveFacts = new Dictionary<ISymbol, (ValueFact, DialCuts)>(SymbolEqualityComparer.Default);
                    _solvePure = new Dictionary<IMethodSymbol, (bool, DialCuts)>(SymbolEqualityComparer.Default);
                }

                Queried.BeginSolve();
            }

            public ISymbol[] EndSolve()
            {
                Queried.EndSolve();
                ISymbol[] asked = _solveAsked is { Count: > 0 } ? _solveAsked.ToArray() : Array.Empty<ISymbol>();
                _solveAsked = null;
                _solveFacts = null;
                _solvePure = null;
                return asked;
            }

            public System.Action<ClassOne.ProofReason>? ProofObserver => _inner.ProofObserver;

            public CrossMethod.CompilationFacts? UnderlyingCompilationFacts => _inner.UnderlyingCompilationFacts;

            public bool SeedsFields => _inner.SeedsFields;

            public DialCuts Cuts => (DialCuts)System.Threading.Volatile.Read(ref _cuts);

            /// <summary>The symbols the engine asked the outside facts about.</summary>
            public QueriedSymbols Queried { get; }

            public ValueFact FactOf(ISymbol symbol)
            {
                SolveReceipt.Builder? receipt = SolveReceipt.Current;
                if (_solveFacts is { } cache)
                {
                    ISymbol key = symbol.OriginalDefinition;
                    if (cache.TryGetValue(key, out (ValueFact Fact, DialCuts Cuts) hit))
                    {
                        receipt?.RecordFact(key, hit.Fact, hit.Cuts);
                        return hit.Fact;
                    }

                    Queried.RecordFact(symbol);
                    _ = _solveAsked?.Add(symbol);
                    ValueFact computed;
                    DialCuts cuts;
                    using (SolveReceipt.Suspend())
                    {
                        computed = _inner.FactOf(symbol);
                        cuts = _inner.CutsOfFact(symbol);
                    }

                    AddCuts(cuts);
                    cache[key] = (computed, cuts);
                    receipt?.RecordFact(key, computed, cuts);
                    return computed;
                }

                Queried.RecordFact(symbol);
                _ = _solveAsked?.Add(symbol);

                ValueFact fact;
                DialCuts reqCuts;
                using (SolveReceipt.Suspend())
                {
                    fact = _inner.FactOf(symbol);
                    reqCuts = _inner.CutsOfFact(symbol);
                }

                AddCuts(reqCuts);
                receipt?.RecordFact(symbol, fact, reqCuts);
                return fact;
            }

            public DialCuts CutsOfFact(ISymbol symbol) =>
                _solveFacts is { } cache && cache.TryGetValue(symbol.OriginalDefinition, out (ValueFact Fact, DialCuts Cuts) hit)
                    ? hit.Cuts
                    : _inner.CutsOfFact(symbol);

            public bool IsPure(IMethodSymbol method)
            {
                SolveReceipt.Builder? receipt = SolveReceipt.Current;
                if (_solvePure is { } cache)
                {
                    IMethodSymbol key = method.OriginalDefinition;
                    if (cache.TryGetValue(key, out (bool Pure, DialCuts Cuts) hit))
                    {
                        receipt?.RecordPure(key, hit.Pure, hit.Cuts);
                        return hit.Pure;
                    }

                    bool computed;
                    DialCuts cuts;
                    using (SolveReceipt.Suspend())
                    {
                        computed = _inner.IsPure(method);
                        cuts = _inner.CutsOfPure(method);
                    }

                    AddCuts(cuts);
                    cache[key] = (computed, cuts);
                    receipt?.RecordPure(key, computed, cuts);
                    return computed;
                }

                bool pure;
                DialCuts reqCuts;
                using (SolveReceipt.Suspend())
                {
                    pure = _inner.IsPure(method);
                    reqCuts = _inner.CutsOfPure(method);
                }

                AddCuts(reqCuts);
                receipt?.RecordPure(method, pure, reqCuts);
                return pure;
            }

            public DialCuts CutsOfPure(IMethodSymbol method) =>
                _solvePure is { } cache && cache.TryGetValue(method.OriginalDefinition, out (bool Pure, DialCuts Cuts) hit)
                    ? hit.Cuts
                    : _inner.CutsOfPure(method);

            public ValueFact ElementFactOf(ISymbol symbol)
            {
                Queried.RecordElement(symbol);
                if (_inner.UnderlyingCompilationFacts?.HasContractAttributes != false)
                {
                    SolveReceipt.NoteUncacheable();
                }

                using (SolveReceipt.Suspend())
                {
                    return _inner.ElementFactOf(symbol);
                }
            }

            public ValueFact MemberFactOf(IParameterSymbol parameter, IPropertySymbol member)
            {
                Queried.RecordFact(parameter);
                SolveReceipt.Builder? receipt = SolveReceipt.Current;
                ValueFact fact;
                using (SolveReceipt.Suspend())
                {
                    fact = _inner.MemberFactOf(parameter, member);
                }

                receipt?.RecordMemberFact(parameter, member, fact);
                return fact;
            }

            public ValueFact? ReturnFactOfCall(IMethodSymbol method, System.Collections.Immutable.ImmutableArray<ValueFact> arguments)
            {
                Queried.RecordFact(method);
                SolveReceipt.NoteUncacheable();
                using (SolveReceipt.Suspend())
                {
                    return _inner.ReturnFactOfCall(method, arguments);
                }
            }

            public bool IsShared(IFieldSymbol field)
            {
                Queried.RecordField(field);
                SolveReceipt.Builder? receipt = SolveReceipt.Current;
                bool shared;
                using (SolveReceipt.Suspend())
                {
                    shared = _inner.IsShared(field);
                }

                receipt?.RecordShared(field, shared);
                return shared;
            }

            private void AddCuts(DialCuts added)
            {
                if (added == DialCuts.None)
                {
                    return;
                }

                int current;
                do
                {
                    current = System.Threading.Volatile.Read(ref _cuts);
                }
                while (System.Threading.Interlocked.CompareExchange(ref _cuts, current | (int)added, current) != current);
            }

            public bool PropagatesNonFinite(IParameterSymbol parameter) => _inner.PropagatesNonFinite(parameter);

            public CrossMethod.ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method) => _inner.ThrowHelperOf(method);

            public IOperation? ForwardedReturnOf(IMethodSymbol method) => _inner.ForwardedReturnOf(method);
        }
    }
}
