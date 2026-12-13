using System;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// The deterministic evaluation of cross-method facts. One analyzer question (a top-level call) is one request with its own
    /// step budget, depth and cycle bookkeeping, so its answer is a function of the question alone: not of the order in which
    /// threads ask, not of the clock, and not of what earlier requests happened to cache.
    /// </summary>
    /// <remarks>
    /// A result is shared between requests only when no cut-off (depth, budget, cycle, refinement depth) shaped it. Such a result
    /// equals the unrestricted answer, so it is the same whether it was cached or computed; a request that reuses it is charged the
    /// steps, depth and budget checks its computation used, and does not reuse it when computing it afresh would have been cut.
    /// </remarks>
    internal sealed partial class CompilationFacts
    {
        private const int KindFact = 0;
        private const int KindPure = 1;
        private const int KindMethodFacts = 2;
        private const int KindExit = 3;

        private readonly Dictionary<ISymbol, (ValueFact Fact, DialCuts Cuts, HashSet<(int, object)> Closure)> _topFacts = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<ISymbol, (bool IsPure, DialCuts Cuts)> _topPure = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<ISymbol, Shared<ValueFact>> _sharedFacts = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<ISymbol, Shared<bool>> _sharedPure = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<SyntaxNode, Shared<MethodFacts?>> _sharedMethodFacts = new();
        private readonly Dictionary<IMethodSymbol, Shared<ConstructorExit>> _sharedExits = new(SymbolEqualityComparer.Default);
        private Request? _request;
        private int _exhaustedRequests;

        /// <summary>How many requests (questions to the facts) ended with a budget cut-off. For tests and measurement.</summary>
        internal int ExhaustedRequests
        {
            get
            {
                lock (_gate)
                {
                    return _exhaustedRequests;
                }
            }
        }

        /// <inheritdoc />
        public ValueFact FactOf(ISymbol symbol)
        {
            ISymbol key = symbol.OriginalDefinition;
            if (key is not (IParameterSymbol or IFieldSymbol or IPropertySymbol or IMethodSymbol))
            {
                return ValueFact.Top;
            }

            lock (_gate)
            {
                if (_request is { } running)
                {
                    return FactIn(running, key);
                }

                if (_topFacts.TryGetValue(key, out (ValueFact Fact, DialCuts Cuts, HashSet<(int, object)> Closure) known))
                {
                    return known.Fact;
                }

                DialCuts cuts = DialCuts.None;
                HashSet<(int, object)> closure = new();
                ValueFact result = RunRequest(request =>
                {
                    ValueFact computed = FactIn(request, key);
                    cuts = request.Cuts;
                    closure = request.Facts.TryGetValue(key, out Entry<ValueFact>? entry) ? entry.Closure : closure;
                    return computed;
                });
                _topFacts[key] = (result, cuts, closure);
                return result;
            }
        }

        /// <inheritdoc />
        public DialCuts CutsOfFact(ISymbol symbol)
        {
            ISymbol key = symbol.OriginalDefinition;
            if (key is not (IParameterSymbol or IFieldSymbol or IPropertySymbol or IMethodSymbol))
            {
                return DialCuts.None;
            }

            lock (_gate)
            {
                if (_request is { } running)
                {
                    return running.Facts.TryGetValue(key, out Entry<ValueFact>? entry) ? entry.Cuts : running.Cuts;
                }

                return _topFacts.TryGetValue(key, out (ValueFact Fact, DialCuts Cuts, HashSet<(int, object)> Closure) known) ? known.Cuts : DialCuts.None;
            }
        }

        /// <inheritdoc />
        public bool IsPure(IMethodSymbol method)
        {
            ISymbol key = method.OriginalDefinition;
            lock (_gate)
            {
                if (_request is { } running)
                {
                    return PureIn(running, key);
                }

                if (_topPure.TryGetValue(key, out (bool IsPure, DialCuts Cuts) known))
                {
                    return known.IsPure;
                }

                DialCuts cuts = DialCuts.None;
                bool result = RunRequest(request =>
                {
                    bool computed = PureIn(request, key);
                    cuts = request.Cuts;
                    return computed;
                });
                _topPure[key] = (result, cuts);
                return result;
            }
        }

        /// <inheritdoc />
        public DialCuts CutsOfPure(IMethodSymbol method)
        {
            ISymbol key = method.OriginalDefinition;
            lock (_gate)
            {
                if (_request is { } running)
                {
                    return running.Pure.TryGetValue(key, out Entry<bool>? entry) ? entry.Cuts : running.Cuts;
                }

                return _topPure.TryGetValue(key, out (bool IsPure, DialCuts Cuts) known) ? known.Cuts : DialCuts.None;
            }
        }

        private T RunRequest<T>(Func<Request, T> body)
        {
            var request = new Request(_limits.CrossMethodSteps, _limits.CrossMethodDepth);
            _request = request;
            using var scope = AnalysisLimits.Enter(_limits);
            try
            {
                return body(request);
            }
            finally
            {
                _request = null;
                if (request.BudgetHit)
                {
                    _exhaustedRequests++;
                }
            }
        }

        /// <summary>Runs <paramref name="body"/> outside any running request, so what it asks of the facts is answered afresh.</summary>
        private T Detached<T>(Func<T> body)
        {
            lock (_gate)
            {
                Request? saved = _request;
                _request = null;
                try
                {
                    return body();
                }
                finally
                {
                    _request = saved;
                }
            }
        }

        // A cut-off answer is the symbol's contract (or Top); a computed one is met with the contract (spec section 18).
        private ValueFact FactIn(Request request, ISymbol key) =>
            Evaluate(request, KindFact, key, request.Facts, _sharedFacts, () => Gated(request, key), ContractFactOf(key), cyclicIsCut: true);

        // The single gate for caller and write facts: what the callers and writers in the code say, the contract when no route can bypass it,
        // and what each route that reaches the member gives it. A route whose target cannot be resolved gives it any value (unless the proof
        // takes such a route to miss).
        private ValueFact Gated(Request request, ISymbol key)
        {
            ValueFact fact = WithContract(Compute(request, key), key);
            if (key is not (IParameterSymbol or IFieldSymbol or IPropertySymbol) || TypeOf(key) is not { } type)
            {
                return fact;
            }

            BreakRoutes routes = Routes;
            if (_mode != RouteMode.AssumeUnresolvedMiss && routes.UnresolvedSitesOf(key).Count > 0)
            {
                return FactTypes.TopOf(type);
            }

            foreach (RouteEdge edge in routes.EdgesOf(key))
            {
                ValueFact? routed = edge.Value is { } value ? ExpressionFact(request, value.Function, value.Root, value.Expression) : FactTypes.TopOf(type);
                if (routed is not null)
                {
                    fact = fact.Join(routed);
                }
            }

            return fact;
        }

        private ValueFact WithContract(ValueFact computed, ISymbol key)
        {
            ValueFact contract = ContractFactOf(key);
            if (ReferenceEquals(contract, ValueFact.Top))
            {
                return computed;
            }

            ValueFact met = computed.Meet(contract);
            return met.IsEmpty ? contract : met;
        }

        private bool PureIn(Request request, ISymbol key) =>
            Evaluate(request, KindPure, key, request.Pure, _sharedPure, () => ComputePurity((IMethodSymbol)key), false, cyclicIsCut: false);

        /// <summary>The facts of a method body, computed once; null when the engine has no graph for the body.</summary>
        private MethodFacts? MethodFactsOf(Request request, IMethodSymbol method, IOperation root) =>
            Evaluate(
                request,
                KindMethodFacts,
                root.Syntax,
                request.Methods,
                _sharedMethodFacts,
                () => Charged(request, MethodFacts.Create(method, root, _isPackable, this)),
                null,
                cyclicIsCut: false);

        private ConstructorExit ExitIn(Request request, IMethodSymbol constructor) =>
            Evaluate(request, KindExit, constructor, request.Exits, _sharedExits, () => ComputeExit(request, constructor), ConstructorExit.Unknown, cyclicIsCut: false);

        /// <summary>Charges the steps and dial cuts an engine run took to the running request.</summary>
        private static MethodFacts? Charged(Request request, MethodFacts? facts)
        {
            if (facts is not null)
            {
                request.Steps += facts.Steps;
                request.Cuts |= facts.Cuts;
            }

            return facts;
        }

        /// <summary>Counts one unit of work (a call site, for one) and says whether the request ran out of budget.</summary>
        private static bool OverBudget(Request request)
        {
            request.Steps++;
            return request.CheckBudget();
        }

        private static T Evaluate<TKey, T>(
            Request request,
            int kind,
            TKey key,
            Dictionary<TKey, Entry<T>> local,
            Dictionary<TKey, Shared<T>> shared,
            Func<T> compute,
            T cut,
            bool cyclicIsCut)
            where TKey : notnull
        {
            var id = (kind, (object)key);
            if (local.TryGetValue(key, out Entry<T>? seen))
            {
                request.Seen(seen.Tainted, seen.Cuts, seen.Closure);
                return seen.Value;
            }

            if (shared.TryGetValue(key, out Shared<T>? cached) && request.CanReuse(cached))
            {
                request.Reuse(cached);
                local[key] = new Entry<T>(cached.Value, Tainted: false, DialCuts.None, cached.Closure);
                return cached.Value;
            }

            if (!request.TryBegin(id, cyclicIsCut, out Frame frame))
            {
                return cut;
            }

            T result;
            try
            {
                result = compute();
            }
            finally
            {
                request.Active.Remove(id);
            }

            if (request.Cyclic.Remove(id))
            {
                result = cut;
            }

            request.End(frame, out bool tainted, out DialCuts subCuts, out long cost, out int height, out long peak);
            local[key] = new Entry<T>(result, tainted, subCuts, frame.Visited);
            if (tainted)
            {
                request.Tainted.Add(id);
            }
            else
            {
                shared[key] = new Shared<T>(result, cost, height, peak, frame.Visited);
            }

            return result;
        }

        /// <summary>The bookkeeping of one computation in progress.</summary>
        private readonly struct Frame
        {
            public Frame(long stepsBefore, int cutoffs, DialCuts outerCuts, long outerPeak, int outerDeepest, HashSet<(int, object)> outerVisited, HashSet<(int, object)> visited, int startDepth)
            {
                StepsBefore = stepsBefore;
                Cutoffs = cutoffs;
                OuterCuts = outerCuts;
                OuterPeak = outerPeak;
                OuterDeepest = outerDeepest;
                OuterVisited = outerVisited;
                Visited = visited;
                StartDepth = startDepth;
            }

            public long StepsBefore { get; }

            public int Cutoffs { get; }

            public DialCuts OuterCuts { get; }

            public long OuterPeak { get; }

            public int OuterDeepest { get; }

            public HashSet<(int, object)> OuterVisited { get; }

            public HashSet<(int, object)> Visited { get; }

            public int StartDepth { get; }
        }

        /// <summary>One evaluation's state: the budget, the depth, the cycle bookkeeping and the answers it has computed.</summary>
        private sealed class Request
        {
            private readonly int _budget;
            private readonly int _maxDepth;

            public Request(int budget, int maxDepth)
            {
                _budget = budget;
                _maxDepth = maxDepth;
            }

            public long Steps { get; set; }

            public int Cutoffs { get; set; }

            public DialCuts Cuts { get; set; }

            public int Depth { get; set; }

            public int Deepest { get; set; }

            public long Peak { get; set; }

            public bool BudgetHit { get; private set; }

            public HashSet<(int, object)> Active { get; } = new();

            public HashSet<(int, object)> Cyclic { get; } = new();

            public HashSet<(int, object)> Tainted { get; } = new();

            public HashSet<(int, object)> Visited { get; set; } = new();

            public Dictionary<ISymbol, Entry<ValueFact>> Facts { get; } = new(SymbolEqualityComparer.Default);

            public Dictionary<ISymbol, Entry<bool>> Pure { get; } = new(SymbolEqualityComparer.Default);

            public Dictionary<SyntaxNode, Entry<MethodFacts?>> Methods { get; } = new();

            public Dictionary<IMethodSymbol, Entry<ConstructorExit>> Exits { get; } = new(SymbolEqualityComparer.Default);

            /// <summary>Notes a use of an answer already computed in this request.</summary>
            public void Seen(bool tainted, DialCuts cuts, HashSet<(int, object)> closure)
            {
                if (tainted)
                {
                    Cutoffs++;
                }

                Cuts |= cuts;
                Visited.UnionWith(closure);
            }

            /// <summary>Starts a computation unless a cut-off (depth, budget, cycle) stops it first.</summary>
            public bool TryBegin((int, object) id, bool cyclicIsCut, out Frame frame)
            {
                frame = default;
                if (Depth >= _maxDepth)
                {
                    Cutoffs++;
                    return false;
                }

                if (CheckBudget())
                {
                    return false;
                }

                if (!Active.Add(id))
                {
                    if (cyclicIsCut)
                    {
                        Cyclic.Add(id);
                    }

                    Cutoffs++;
                    return false;
                }

                var visited = new HashSet<(int, object)> { id };
                frame = new Frame(Steps, Cutoffs, Cuts, Peak, Deepest, Visited, visited, Depth);
                Cuts = DialCuts.None;
                Visited = visited;
                Peak = Steps;
                Depth++;
                Deepest = Depth;
                Steps++;
                return true;
            }

            /// <summary>Ends a computation: merges what it visited and reached into the enclosing one.</summary>
            public void End(Frame frame, out bool tainted, out DialCuts subCuts, out long cost, out int height, out long peak)
            {
                Depth--;
                subCuts = Cuts;
                Cuts = frame.OuterCuts | subCuts;
                tainted = Cutoffs != frame.Cutoffs || subCuts != DialCuts.None;
                cost = Steps - frame.StepsBefore;
                height = Deepest - frame.StartDepth;
                peak = Peak - frame.StepsBefore;
                Visited = frame.OuterVisited;
                frame.OuterVisited.UnionWith(frame.Visited);
                Peak = Math.Max(frame.OuterPeak, Peak);
                Deepest = Math.Max(frame.OuterDeepest, Deepest);
            }

            /// <summary>The budget check: false while steps remain. A check that fails is a cut-off.</summary>
            public bool CheckBudget()
            {
                Peak = Math.Max(Peak, Steps);
                if (Steps < _budget)
                {
                    return false;
                }

                Cutoffs++;
                BudgetHit = true;
                Cuts |= DialCuts.CrossMethodBudget;
                return true;
            }

            /// <summary>True when a shared result is what computing it here would give.</summary>
            public bool CanReuse<T>(Shared<T> cached) =>
                Depth + cached.Height <= _maxDepth
                && Steps + cached.Peak < _budget
                && !Active.Overlaps(cached.Closure)
                && !Tainted.Overlaps(cached.Closure);

            /// <summary>Takes a shared result as if it had been computed here: its steps, its reach and its visited keys.</summary>
            public void Reuse<T>(Shared<T> cached)
            {
                Peak = Math.Max(Peak, Steps + cached.Peak);
                Deepest = Math.Max(Deepest, Depth + cached.Height);
                Steps += cached.Cost;
                Visited.UnionWith(cached.Closure);
            }
        }

        /// <summary>An answer inside one request; <c>Tainted</c> when a cut-off shaped it.</summary>
        private sealed record Entry<T>(T Value, bool Tainted, DialCuts Cuts, HashSet<(int, object)> Closure);

        /// <summary>An answer no cut-off shaped, with what computing it used.</summary>
        private sealed record Shared<T>(T Value, long Cost, int Height, long Peak, HashSet<(int, object)> Closure);
    }
}
