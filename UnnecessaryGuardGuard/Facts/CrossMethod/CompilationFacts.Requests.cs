using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// The deterministic, lock-free evaluation of cross-method facts. One analyzer question (a top-level call) is one request
    /// with its own step budget, depth and cycle bookkeeping on its worker thread, so its answer is a function of the question
    /// alone: not of the order in which threads ask, not of the clock, and not of what earlier requests happened to cache.
    /// </summary>
    /// <remarks>
    /// Untainted results are shared across all depths whenever re-evaluating from scratch would hit no outer cut-off.
    /// Context-free tainted subproblems (shaped only by depth or internal cycles, with no budget cut-off, no outer active-cycle
    /// dependency and no outer intra-request cache read) are shared at their exact starting depth and replay their exact step
    /// cost, reach, cut-offs, intra-request entries and dial hits.
    /// </remarks>
    internal sealed partial class CompilationFacts
    {
        private const int KindFact = 0;
        private const int KindPure = 1;
        private const int KindMethodFacts = 2;
        private const int KindExit = 3;
        private const int KindShared = 4;
        private const int KindOpenParamMethodFacts = 5;

        /// <summary>
        /// What a request visited: the kind of cache and the key it was asked about, held in the member that has the key's type (a symbol,
        /// a method-facts key, or a field), so that a reader of the closure gets the type back without a cast.
        /// </summary>
        private readonly record struct ClosureKey(int Kind, ISymbol? Symbol, MethodFactsKey Method, IFieldSymbol? Field)
        {
            public static ClosureKey OfSymbol(int kind, ISymbol symbol) => new(kind, symbol, default, null);

            public static ClosureKey OfMethod(MethodFactsKey key) => new(KindMethodFacts, null, key, null);

            public static ClosureKey OfOpenMethod(MethodFactsKey key) => new(KindOpenParamMethodFacts, null, key, null);

            public static ClosureKey OfField(IFieldSymbol field) => new(KindShared, null, default, field);
        }

        [ThreadStatic]
        private static Dictionary<CompilationFacts, Request?>? _threadRequests;

        [ThreadStatic]
        private static PureCallReceipt.Builder? _activeReceipt;

        private readonly ConcurrentDictionary<ISymbol, Lazy<TopFactEntry>> _topFacts = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<ISymbol, Lazy<TopPureEntry>> _topPure = new(SymbolEqualityComparer.Default);
        private readonly CacheSlot<ISymbol, ValueFact> _factSlot = new(KindFact, static r => r.Facts, SymbolEqualityComparer.Default, cyclicIsCut: true, static k => ClosureKey.OfSymbol(KindFact, k));
        private readonly CacheSlot<ISymbol, bool> _pureSlot = new(KindPure, static r => r.Pure, SymbolEqualityComparer.Default, cyclicIsCut: false, static k => ClosureKey.OfSymbol(KindPure, k));
        private readonly CacheSlot<MethodFactsKey, MethodFacts?> _methodSlot = new(KindMethodFacts, static r => r.Methods, EqualityComparer<MethodFactsKey>.Default, cyclicIsCut: false, static k => ClosureKey.OfMethod(k));
        private readonly CacheSlot<MethodFactsKey, MethodFacts?> _openParamMethodSlot = new(KindOpenParamMethodFacts, static r => r.OpenParamMethods, EqualityComparer<MethodFactsKey>.Default, cyclicIsCut: false, static k => ClosureKey.OfOpenMethod(k));
        private readonly CacheSlot<IMethodSymbol, ConstructorExit> _exitSlot = new(KindExit, static r => r.Exits, SymbolEqualityComparer.Default, cyclicIsCut: false, static k => ClosureKey.OfSymbol(KindExit, k));
        private int _exhaustedRequests;
        private int _depthRequests;

        /// <summary>How many requests (questions to the facts) ended with a budget cut-off. For tests and measurement.</summary>
        internal int ExhaustedRequests => Volatile.Read(ref _exhaustedRequests);

        /// <summary>How many top-level requests had a computation cut at the cross-method depth.</summary>
        internal int DepthRequests => Volatile.Read(ref _depthRequests);

        private Request? CurrentRequest
        {
            get
            {
                Dictionary<CompilationFacts, Request?> map = _threadRequests ??= new Dictionary<CompilationFacts, Request?>();
                _ = map.TryGetValue(this, out Request? running);
                return running;
            }
        }

        private void RecordSharedField(IFieldSymbol field) => CurrentRequest?.Visited.Add(ClosureKey.OfField(field));

        internal bool HasActiveRequest => CurrentRequest is not null;

        internal bool IsProvablyTopSymbolFact(ISymbol symbol)
        {
            ISymbol key = symbol.OriginalDefinition;
            return key switch
            {
                IMethodSymbol method => method.DeclaringSyntaxReferences.IsEmpty && HasNoActiveContract(method),
                IPropertySymbol property => HasNoActiveContract(property)
                    && HasNoRouteFacts(property)
                    && !MayBeNeverSet(property)
                    && (!property.Parameters.IsEmpty
                        || property.IsIndexer
                        || property.DeclaringSyntaxReferences.IsEmpty
                        || property.ContainingType is not { TypeKind: TypeKind.Class, IsRecord: false }
                        || TrackedValue.BackingFieldOf(property) is null),
                IFieldSymbol { AssociatedSymbol: IPropertySymbol assocProp } assocField =>
                    HasNoActiveContract(assocField) && HasNoRouteFacts(assocField) && IsProvablyTopSymbolFact(assocProp),
                IFieldSymbol field => HasNoActiveContract(field)
                    && HasNoRouteFacts(field)
                    && !MayBeNeverSet(field)
                    && (!field.IsReadOnly
                        || field.IsConst
                        || field.DeclaringSyntaxReferences.IsEmpty
                        || field.ContainingType is not { TypeKind: TypeKind.Class, IsRecord: false }),
                _ => false,
            };
        }

        // A settable field or auto-property of a source class that no code sets has a fact too (NeverSetFact), so it is not Top unasked.
        private bool MayBeNeverSet(ISymbol member) =>
            !member.DeclaringSyntaxReferences.IsEmpty
            && member.ContainingType is { TypeKind: TypeKind.Class }
            && member is IFieldSymbol { IsReadOnly: false, IsConst: false }
                or IPropertySymbol { SetMethod.IsInitOnly: false, IsIndexer: false, IsAbstract: false, IsVirtual: false, IsOverride: false }
            && !(_index.IsValueCreated && Index.IsSet(member));

        private bool HasNoActiveContract(ISymbol symbol) =>
            !ContractVisible(symbol) || Contract.Of(symbol) is null;

        private bool HasNoRouteFacts(ISymbol key) =>
            key.DeclaringSyntaxReferences.IsEmpty
            || (_index.IsValueCreated && Routes.UnresolvedSitesOf(key).Count == 0 && Routes.EdgesOf(key).Count == 0);

        private bool IsReturnFactAlreadyComplete(IMethodSymbol def) =>
            CurrentRequest is { } req
                ? req.Facts.TryGetValue(def, out Entry<ValueFact>? entry) && !entry.Tainted
                : _factSlot.Shared.ContainsKey(def);

        private bool TryReplayPureReceipt(ISymbolFacts backingFacts, PureCallReceipt receipt)
        {
            if (receipt.IsEmpty)
            {
                return true;
            }

            if (CurrentRequest is { } running)
            {
                if (!ReferenceEquals(backingFacts, this) || !CanReplayReceiptInRequest(running, receipt))
                {
                    return false;
                }

                _ = ExecuteReceiptReplay(backingFacts, receipt);
                _activeReceipt?.Merge(receipt);
                return true;
            }

            using (OrderProbe.CheckScope probeCheck = OrderProbe.Check("pure-receipt-replay"))
            {
                using Footprint.Recording rec = Footprint.Record(out _);
                if (!ExecuteReceiptReplay(backingFacts, receipt))
                {
                    rec.Discard();
                    return false;
                }

                probeCheck.Fits = true;
            }

            _activeReceipt?.Merge(receipt);
            return true;
        }

        private bool CanReplayReceiptInRequest(Request running, PureCallReceipt receipt)
        {
            long projectedSteps = running.Steps;
            for (int i = 0; i < receipt.Facts.Length; i++)
            {
                (ISymbol symbol, ValueFact expectedFact, DialCuts expectedCuts) = receipt.Facts[i];
                if (!CanPeekFactInRequest(running, symbol.OriginalDefinition, expectedFact, expectedCuts, ref projectedSteps))
                {
                    return false;
                }
            }

            for (int i = 0; i < receipt.Pure.Length; i++)
            {
                (IMethodSymbol method, bool expectedPure, DialCuts expectedCuts) = receipt.Pure[i];
                if (!CanPeekPureInRequest(running, method.OriginalDefinition, expectedPure, expectedCuts, ref projectedSteps))
                {
                    return false;
                }
            }

            for (int i = 0; i < receipt.SharedFields.Length; i++)
            {
                (IFieldSymbol field, bool expectedShared) = receipt.SharedFields[i];
                if (PeekIsSharedField(field) != expectedShared)
                {
                    return false;
                }
            }

            for (int i = 0; i < receipt.MemberFacts.Length; i++)
            {
                (IParameterSymbol parameter, IPropertySymbol member, ValueFact expectedFact) = receipt.MemberFacts[i];
                if (!CanPeekMemberFact(parameter, member, expectedFact))
                {
                    return false;
                }
            }

            return true;
        }

        private bool CanPeekMemberFact(IParameterSymbol parameter, IPropertySymbol member, ValueFact expectedFact)
        {
            var key = ((ISymbol)parameter.OriginalDefinition, (ISymbol)member.OriginalDefinition);
            if (_memberFacts.TryGetValue(key, out Lazy<Tracked<MemberFactAnswer>>? existing) && existing.IsValueCreated)
            {
                return existing.Value.Value.Fact.SameAs(expectedFact);
            }

            return _across.MemberFacts.Find(key, _mode, _removedByTree) is { } acrossHit
                && acrossHit.Value.Fact.SameAs(expectedFact);
        }

        private bool CanPeekFactInRequest(Request running, ISymbol key, ValueFact expectedFact, DialCuts expectedCuts, ref long projectedSteps)
        {
            if (running.Facts.TryGetValue(key, out Entry<ValueFact>? seen))
            {
                return seen.Value.SameAs(expectedFact) && seen.Cuts == expectedCuts;
            }

            if (!_factSlot.Shared.TryGetValue(key, out Shared<ValueFact>? shared))
            {
                shared = _factSlot.Across?.Find(key, _mode, _removedByTree) is { } fromAcross
                    ? _factSlot.Shared.GetOrAdd(key, fromAcross)
                    : null;
            }

            if (shared is not null && running.CanReuseAtSteps(shared, projectedSteps))
            {
                projectedSteps += shared.Cost;
                return shared.Value.SameAs(expectedFact) && expectedCuts == DialCuts.None;
            }

            if (projectedSteps == running.Steps
                && _factSlot.SharedAtDepth.TryGetValue((key, running.Depth), out SharedAtDepth<ValueFact>? depthCached)
                && running.CanReuseAtDepth(depthCached))
            {
                projectedSteps += running.ProjectedCostAtDepth(depthCached);
                return depthCached.Value.SameAs(expectedFact) && depthCached.SubCuts == expectedCuts;
            }

            return CanPeekCutOrImmediateFactInRequest(running, key, expectedFact, expectedCuts, ref projectedSteps);
        }

        private bool CanPeekCutOrImmediateFactInRequest(
            Request running,
            ISymbol key,
            ValueFact expectedFact,
            DialCuts expectedCuts,
            ref long projectedSteps)
        {
            if (!_hasContractAttributes && running.Depth >= _limits.CrossMethodDepth)
            {
                return expectedFact.SameAs(ValueFact.Top) && expectedCuts == running.Cuts;
            }

            var closureId = ClosureKey.OfSymbol(KindFact, key);
            if (!_hasContractAttributes
                && running.Depth < _limits.CrossMethodDepth
                && projectedSteps < _limits.CrossMethodSteps
                && running.Active.Contains(closureId))
            {
                return expectedFact.SameAs(ValueFact.Top) && expectedCuts == running.Cuts;
            }

            if (running.Depth < _limits.CrossMethodDepth
                && projectedSteps + sizeof(byte) < _limits.CrossMethodSteps
                && !running.Active.Contains(closureId)
                && TryPeekImmediateRequestFact(key, out ValueFact immediateFact))
            {
                projectedSteps += sizeof(byte);
                return expectedFact.SameAs(immediateFact) && expectedCuts == DialCuts.None;
            }

            return false;
        }

        private bool TryPeekImmediateRequestFact(ISymbol key, out ValueFact fact)
        {
            if (IsProvablyTopSymbolFact(key))
            {
                fact = ValueFact.Top;
                return true;
            }

            if (!_hasContractAttributes && _index.IsValueCreated)
            {
                if (key is IParameterSymbol or IFieldSymbol or IPropertySymbol
                    && TypeOf(key) is { } uType
                    && Routes.UnresolvedSitesOf(key).Count > 0
                    && _mode != RouteMode.AssumeUnresolvedMiss)
                {
                    fact = FactTypes.TopOf(uType);
                    return true;
                }

                if (key is IParameterSymbol param
                    && Routes.UnresolvedSitesOf(param).Count == 0
                    && Routes.EdgesOf(param).Count == 0
                    && (param.RefKind != RefKind.None
                        || param.ContainingSymbol is not IMethodSymbol ownerMethod
                        || (FactContext.IsReachableFromOutside(ownerMethod, _hasInternalsVisibleTo) && _mode != RouteMode.AssumeEntriesClosed)))
                {
                    fact = ValueFact.Top;
                    return true;
                }
            }

            fact = ValueFact.Top;
            return false;
        }

        private bool CanPeekPureInRequest(Request running, ISymbol key, bool expectedPure, DialCuts expectedCuts, ref long projectedSteps)
        {
            if (running.Pure.TryGetValue(key, out Entry<bool>? seen))
            {
                return seen.Value == expectedPure && seen.Cuts == expectedCuts;
            }

            if (!_pureSlot.Shared.TryGetValue(key, out Shared<bool>? shared))
            {
                shared = _pureSlot.Across?.Find(key, _mode, _removedByTree) is { } fromAcross
                    ? _pureSlot.Shared.GetOrAdd(key, fromAcross)
                    : null;
            }

            if (shared is not null && running.CanReuseAtSteps(shared, projectedSteps))
            {
                projectedSteps += shared.Cost;
                return shared.Value == expectedPure && expectedCuts == DialCuts.None;
            }

            if (running.Depth >= _limits.CrossMethodDepth)
            {
                return !expectedPure && expectedCuts == running.Cuts;
            }

            if (projectedSteps < _limits.CrossMethodSteps && running.Active.Contains(ClosureKey.OfSymbol(KindPure, key)))
            {
                return !expectedPure && expectedCuts == running.Cuts;
            }

            return false;
        }

        private bool PeekIsSharedField(IFieldSymbol field)
        {
            IFieldSymbol original = field.OriginalDefinition;
            bool unresolved = Routes.SharedUnresolvedSitesOf(original).Count > 0;
            return _mode switch
            {
                RouteMode.AssumeUnresolvedMiss => Routes.IsSharedResolved(original, RouteMode.AssumeUnresolvedMiss),
                RouteMode.AssumeEntriesClosed => Routes.IsSharedResolved(original, RouteMode.AssumeEntriesClosed) || unresolved,
                _ => Routes.IsSharedResolved(original, RouteMode.Strict) || unresolved,
            };
        }

        private static bool ExecuteReceiptReplay(ISymbolFacts backingFacts, PureCallReceipt receipt)
        {
            for (int i = 0; i < receipt.Facts.Length; i++)
            {
                (ISymbol symbol, ValueFact expectedFact, DialCuts expectedCuts) = receipt.Facts[i];
                if (!backingFacts.FactOf(symbol).SameAs(expectedFact) || backingFacts.CutsOfFact(symbol) != expectedCuts)
                {
                    return false;
                }
            }

            for (int i = 0; i < receipt.Pure.Length; i++)
            {
                (IMethodSymbol method, bool expectedPure, DialCuts expectedCuts) = receipt.Pure[i];
                if (backingFacts.IsPure(method) != expectedPure || backingFacts.CutsOfPure(method) != expectedCuts)
                {
                    return false;
                }
            }

            for (int i = 0; i < receipt.SharedFields.Length; i++)
            {
                (IFieldSymbol field, bool expectedShared) = receipt.SharedFields[i];
                if (backingFacts.IsShared(field) != expectedShared)
                {
                    return false;
                }
            }

            for (int i = 0; i < receipt.MemberFacts.Length; i++)
            {
                (IParameterSymbol parameter, IPropertySymbol member, ValueFact expectedFact) = receipt.MemberFacts[i];
                if (!backingFacts.MemberFactOf(parameter, member).SameAs(expectedFact))
                {
                    return false;
                }
            }

            return true;
        }

        /// <inheritdoc />
        public ValueFact FactOf(ISymbol symbol)
        {
            ISymbol key = symbol.OriginalDefinition;
            if (key is not (IParameterSymbol or IFieldSymbol or IPropertySymbol or IMethodSymbol))
            {
                return ValueFact.Top;
            }

            if (CurrentRequest is { } running)
            {
                return FactIn(running, key);
            }

            if (IsProvablyTopSymbolFact(key)
                && _limits.CrossMethodSteps > sizeof(byte)
                && _limits.CrossMethodDepth > 0)
            {
                return ValueFact.Top;
            }

            return GetTopFact(key).Fact;
        }

        /// <inheritdoc />
        public DialCuts CutsOfFact(ISymbol symbol)
        {
            ISymbol key = symbol.OriginalDefinition;
            if (key is not (IParameterSymbol or IFieldSymbol or IPropertySymbol or IMethodSymbol))
            {
                return DialCuts.None;
            }

            if (CurrentRequest is { } running)
            {
                return running.Facts.TryGetValue(key, out Entry<ValueFact>? entry) ? entry.Cuts : running.Cuts;
            }

            if (IsProvablyTopSymbolFact(key)
                && _limits.CrossMethodSteps > sizeof(byte)
                && _limits.CrossMethodDepth > 0)
            {
                return DialCuts.None;
            }

            if (!_topFacts.TryGetValue(key, out Lazy<TopFactEntry>? lazy))
            {
                return DialCuts.None;
            }

            Footprint.Use(lazy.Value.Reads);
            return lazy.Value.Cuts;
        }

        /// <inheritdoc />
        public bool IsPure(IMethodSymbol method)
        {
            ISymbol key = method.OriginalDefinition;
            if (CurrentRequest is { } running)
            {
                return PureIn(running, key);
            }

            return GetTopPure(key).IsPure;
        }

        /// <inheritdoc />
        public DialCuts CutsOfPure(IMethodSymbol method)
        {
            ISymbol key = method.OriginalDefinition;
            if (CurrentRequest is { } running)
            {
                return running.Pure.TryGetValue(key, out Entry<bool>? entry) ? entry.Cuts : running.Cuts;
            }

            if (!_topPure.TryGetValue(key, out Lazy<TopPureEntry>? lazy))
            {
                return DialCuts.None;
            }

            Footprint.Use(lazy.Value.Reads);
            return lazy.Value.Cuts;
        }

        private TopFactEntry GetTopFact(ISymbol key)
        {
            if (_topFacts.TryGetValue(key, out Lazy<TopFactEntry>? existing) && existing.IsValueCreated)
            {
                TopFactEntry ready = existing.Value;
                if (OrderProbe.Watched(key)) { OrderProbe.Log.Enqueue($"TOPFact ready {key.ToDisplayString()} mode={_mode} dials={DialHits.Current is not null}\n" + OrderProbe.Stack() + "\n"); }
                Footprint.Use(ready.Reads);
                return ready;
            }

            TopFactEntry answer = _topFacts.GetOrAdd(
                key,
                target => new Lazy<TopFactEntry>(
                    () =>
                    {
                        var found = _across.TopFacts.Find(target, _mode, _removedByTree);
                        if (OrderProbe.Watched(target)) { OrderProbe.Log.Enqueue($"TOPFact {(found is null ? "compute" : "across")} {target.ToDisplayString()} mode={_mode} dials={DialHits.Current is not null}\n" + OrderProbe.Stack() + "\n"); }
                        return found ?? ComputeTopFact(target);
                    },
                    LazyThreadSafetyMode.ExecutionAndPublication)).Value;
            Footprint.Use(answer.Reads);
            return answer;
        }

        private TopFactEntry ComputeTopFact(ISymbol key)
        {
            DialHits? outerDials = DialHits.Current;
            var requestDials = new DialHits(outerDials);
            using DialHits.Scope dialScope = requestDials.Enter();
            DialCuts cuts = DialCuts.None;
            var closure = new HashSet<ClosureKey>();
            ValueFact result;
            Footprint reads;
            using (Footprint.Record(out reads))
            {
                result = RunRequest(key, request =>
                {
                    ValueFact computed = FactIn(request, key);
                    cuts = request.Cuts;
                    closure = request.Facts.TryGetValue(key, out Entry<ValueFact>? entry) ? entry.Closure : closure;
                    return computed;
                });
            }

            outerDials?.AddEngineHits(requestDials.RefinementDepth, requestDials.NonConvergence);
            var answer = new TopFactEntry(result, cuts, closure, reads);
            if (outerDials is not null)
            {
                _across.TopFacts.Add(key, _mode, answer, reads);
            }

            return answer;
        }

        private TopPureEntry GetTopPure(ISymbol key)
        {
            if (_topPure.TryGetValue(key, out Lazy<TopPureEntry>? existing) && existing.IsValueCreated)
            {
                TopPureEntry ready = existing.Value;
                if (OrderProbe.Watched(key)) { OrderProbe.Log.Enqueue($"TOPPure ready {key.ToDisplayString()} mode={_mode} dials={DialHits.Current is not null}\n" + OrderProbe.Stack() + "\n"); }
                Footprint.Use(ready.Reads);
                return ready;
            }

            TopPureEntry answer = _topPure.GetOrAdd(
                key,
                target => new Lazy<TopPureEntry>(
                    () =>
                    {
                        var found = _across.TopPure.Find(target, _mode, _removedByTree);
                        if (OrderProbe.Watched(target)) { OrderProbe.Log.Enqueue($"TOPPure {(found is null ? "compute" : "across")} {target.ToDisplayString()} mode={_mode} dials={DialHits.Current is not null}\n" + OrderProbe.Stack() + "\n"); }
                        return found ?? ComputeTopPure(target);
                    },
                    LazyThreadSafetyMode.ExecutionAndPublication)).Value;
            Footprint.Use(answer.Reads);
            return answer;
        }

        private TopPureEntry ComputeTopPure(ISymbol key)
        {
            DialHits? outerDials = DialHits.Current;
            var requestDials = new DialHits(outerDials);
            using DialHits.Scope dialScope = requestDials.Enter();
            DialCuts cuts = DialCuts.None;
            bool result;
            Footprint reads;
            using (Footprint.Record(out reads))
            {
                result = RunRequest(key, request =>
                {
                    bool computed = PureIn(request, key);
                    cuts = request.Cuts;
                    return computed;
                });
            }

            outerDials?.AddEngineHits(requestDials.RefinementDepth, requestDials.NonConvergence);
            var answer = new TopPureEntry(result, cuts, reads);
            if (outerDials is not null)
            {
                _across.TopPure.Add(key, _mode, answer, reads);
            }

            return answer;
        }

        private T RunRequest<T>(ISymbol key, Func<Request, T> body) =>
            TryRunRequestAttempt(key, body, allowUpperBoundReuse: true, out T firstResult)
                ? firstResult
                : RunExactRequestAttempt(key, body);

        private bool TryRunRequestAttempt<T>(ISymbol key, Func<Request, T> body, bool allowUpperBoundReuse, out T result)
        {
            Dictionary<CompilationFacts, Request?> map = _threadRequests ??= new Dictionary<CompilationFacts, Request?>();
            bool hadSaved = map.TryGetValue(this, out Request? saved);
            DialHits? outerDials = DialHits.Current;
            var attemptDials = new DialHits(outerDials);
            var request = new Request(_limits.CrossMethodSteps, _limits.CrossMethodDepth, allowUpperBoundReuse && !OrderProbe.NoUpperBound);
            map[this] = request;
            using var limitScope = AnalysisLimits.Enter(_limits);
            using DialHits.Scope dialScope = attemptDials.Enter();
            using Footprint.Recording recording = Footprint.Record(out _);
            bool probe = OrderProbe.Open(key, $"mode={_mode} upper={allowUpperBoundReuse} outerDials={outerDials is not null} removed={_removedByTree?.Sum(x => x.Value.Length)} thread={Environment.CurrentManagedThreadId}");
            try
            {
                result = body(request);
                OrderProbe.Close(probe, $"depthHit={request.DepthHit} steps={request.Steps} budgetHit={request.BudgetHit} upperUsed={request.UsedUpperBoundReuse}");
                if (allowUpperBoundReuse && request.BudgetHit && request.UsedUpperBoundReuse)
                {
                    recording.Discard();
                    return false;
                }

                CommitRequestOutcome(key, request, outerDials, attemptDials);
                return true;
            }
            catch
            {
                recording.Discard();
                throw;
            }
            finally
            {
                RestoreRequest(map, hadSaved, saved);
            }
        }

        private T RunExactRequestAttempt<T>(ISymbol key, Func<Request, T> body)
        {
            _ = TryRunRequestAttempt(key, body, allowUpperBoundReuse: false, out T exactResult);
            return exactResult;
        }

        private void CommitRequestOutcome(ISymbol key, Request request, DialHits? outerDials, DialHits attemptDials)
        {
            outerDials?.AddEngineHits(attemptDials.RefinementDepth, attemptDials.NonConvergence);
            if (request.DepthHit)
            {
                DialHits.Note(DialKind.CrossMethodDepth, (key is IParameterSymbol depthParameter ? depthParameter.ContainingSymbol : key).DeclaringSyntaxReferences.FirstOrDefault(reference => _compilation.ContainsSyntaxTree(reference.SyntaxTree))?.GetSyntax());
                Interlocked.Increment(ref _depthRequests);
            }

            if (request.BudgetHit)
            {
                DialHits.Note(DialKind.CrossMethodBudget, (key is IParameterSymbol parameter ? parameter.ContainingSymbol : key).DeclaringSyntaxReferences.FirstOrDefault(reference => _compilation.ContainsSyntaxTree(reference.SyntaxTree))?.GetSyntax());
                Interlocked.Increment(ref _exhaustedRequests);
            }
        }

        /// <summary>Runs <paramref name="body"/> outside any running request, so what it asks of the facts is answered afresh.</summary>
        private T Detached<T>(Func<T> body)
        {
            Dictionary<CompilationFacts, Request?> map = _threadRequests ??= new Dictionary<CompilationFacts, Request?>();
            bool hadSaved = map.TryGetValue(this, out Request? saved);
            map[this] = null;
            try
            {
                return body();
            }
            finally
            {
                RestoreRequest(map, hadSaved, saved);
            }
        }

        private void RestoreRequest(Dictionary<CompilationFacts, Request?> map, bool hadSaved, Request? saved)
        {
            if (hadSaved)
            {
                map[this] = saved;
            }
            else
            {
                _ = map.Remove(this);
            }
        }

        // A cut-off answer is the symbol's contract (or Top); a computed one is met with the contract (spec section 18).
        private ValueFact FactIn(Request request, ISymbol key) =>
            Evaluate(request, _factSlot, key, () => Gated(request, key), ContractFactOf(key));

        // The single gate for caller and write facts: what the callers and writers in the code say, the contract when no route can bypass it,
        // and what each route that reaches the member gives it. A route whose target cannot be resolved gives it any value (unless the proof
        // takes such a route to miss).
        private ValueFact Gated(Request request, ISymbol key)
        {
            if (!_hasContractAttributes
                && key is IParameterSymbol or IFieldSymbol or IPropertySymbol
                && TypeOf(key) is { } preType
                && HasUnresolvedRouteTo(key))
            {
                return FactTypes.TopOf(preType);
            }

            ValueFact fact = WithContract(Compute(request, key), key);
            if (key is not (IParameterSymbol or IFieldSymbol or IPropertySymbol) || TypeOf(key) is not { } type)
            {
                return fact;
            }

            BreakRoutes routes = Routes;
            if (HasUnresolvedRouteTo(key))
            {
                return FactTypes.TopOf(type);
            }

            IReadOnlyList<RouteEdge> edges = routes.EdgesOf(key);
            Dictionary<IOperation, List<IOperation>>? askedByRoot = null;
            foreach (RouteEdge edge in edges)
            {
                if (edge.Value is { } edgeValue)
                {
                    List<IOperation>? asked = null;
                    if (edgeValue.Root is { } edgeRoot)
                    {
                        askedByRoot ??= GroupEdgeExpressionsByRoot(edges);
                        askedByRoot.TryGetValue(edgeRoot, out asked);
                    }

                    ValueFact? routed = ExpressionFact(request, edgeValue.Function, edgeValue.Root, edgeValue.Expression, asked);
                    if (routed is not null)
                    {
                        fact = fact.Join(routed);
                    }
                }
                else
                {
                    fact = fact.Join(FactTypes.TopOf(type));
                }
            }

            return fact;
        }

        private static Dictionary<IOperation, List<IOperation>> GroupEdgeExpressionsByRoot(IReadOnlyList<RouteEdge> edges)
        {
            var map = new Dictionary<IOperation, List<IOperation>>();
            foreach (RouteEdge edge in edges)
            {
                if (edge.Value is { Root: { } root, Expression: var expr })
                {
                    if (!map.TryGetValue(root, out List<IOperation>? list))
                    {
                        list = new List<IOperation>();
                        map[root] = list;
                    }

                    list.Add(expr);
                }
            }

            return map;
        }

        // A route whose target cannot be resolved may reach the member, and the mode does not take it to miss.
        private bool HasUnresolvedRouteTo(ISymbol key)
        {
            bool reaches = Routes.UnresolvedSitesOf(key).Count > 0;
            Footprint.Current?.ReadMode(strict: reaches, missed: false, closed: reaches);
            return reaches && _mode != RouteMode.AssumeUnresolvedMiss;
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
            Evaluate(request, _pureSlot, key, () => ComputePurity((IMethodSymbol)key), cut: false);

        /// <summary>The facts of a method body for the needed blocks of <paramref name="asked"/>, computed once per needed set; null when the engine has no graph for the body.</summary>
        private MethodFacts? MethodFactsOf(Request request, IMethodSymbol method, IOperation root, IReadOnlyList<IOperation>? asked = null)
        {
            IReadOnlyList<Microsoft.CodeAnalysis.Text.TextSpan>? removed = RemovedConditionsIn(root);
            NeededBlocks needed = MethodFacts.NeededOf(root, asked, removed);
            var key = new MethodFactsKey(root.Syntax, needed);
            return Evaluate(
                request,
                _methodSlot,
                key,
                () => Charged(request, MethodFacts.Create(method, root, _isPackable, this, stepLimit: null, removed, needed)),
                cut: null);
        }

        private MethodFacts? OpenParamMethodFactsOf(Request request, IMethodSymbol method, IOperation root, IReadOnlyList<IOperation>? asked = null)
        {
            IReadOnlyList<Microsoft.CodeAnalysis.Text.TextSpan>? removed = RemovedConditionsIn(root);
            NeededBlocks needed = MethodFacts.NeededOf(root, asked, removed);
            var key = new MethodFactsKey(root.Syntax, needed);
            return Evaluate(
                request,
                _openParamMethodSlot,
                key,
                () => Charged(request, MethodFacts.Create(method, root, _isPackable, new OpenParameterFacts(this, method), stepLimit: null, removed, needed)),
                cut: null);
        }

        private ConstructorExit ExitIn(Request request, IMethodSymbol constructor) =>
            Evaluate(request, _exitSlot, constructor, () => ComputeExit(request, constructor), ConstructorExit.Unknown);

        /// <summary>Charges the steps and dial cuts an engine run took to the running request.</summary>
        private static MethodFacts? Charged(Request request, MethodFacts? facts)
        {
            if (facts is not null)
            {
                request.AddSteps(facts.Steps);
                request.Cuts |= facts.Cuts;
            }

            return facts;
        }

        /// <summary>Counts one unit of work (a call site, for one) and says whether the request ran out of budget.</summary>
        private static bool OverBudget(Request request)
        {
            request.AddSteps(sizeof(byte));
            return request.CheckBudget();
        }

        private T Evaluate<TKey, T>(
            Request request,
            CacheSlot<TKey, T> slot,
            TKey key,
            Func<T> compute,
            T cut)
            where TKey : notnull
        {
            Dictionary<TKey, Entry<T>> local = slot.SelectLocal(request);
            if (local.TryGetValue(key, out Entry<T>? seen))
            {
                if (OrderProbe.Tracing) { var c = slot.MakeKey(key); OrderProbe.E($"d={request.Depth} kind={slot.Kind} {c.Symbol?.ToDisplayString() ?? c.Method.Body?.SyntaxTree.FilePath + c.Method.Body?.Span} LOCAL h={seen.Height} start={seen.StartDepth} cuts={seen.DepthCuts} v={seen.Value}"); }
                Footprint.Use(seen.Reads);
                request.Seen(seen);
                return seen.Value;
            }

            var id = slot.MakeKey(key);
            string what = OrderProbe.Tracing ? $"d={request.Depth} kind={slot.Kind} {id.Symbol?.ToDisplayString() ?? id.Method.Body?.SyntaxTree.FilePath + id.Method.Body?.Span}" : "";
            bool ownShared = slot.Shared.ContainsKey(key);
            if (!slot.Shared.TryGetValue(key, out Shared<T>? cached))
            {
                cached = slot.Across?.Find(key, _mode, _removedByTree) is { } fromAnotherView ? slot.Shared.GetOrAdd(key, fromAnotherView) : null;
            }

            if (cached is not null && request.CanReuse(cached))
            {
                OrderProbe.E($"{what} SHARED own={ownShared} h={cached.Height} v={cached.Value}");
                Footprint.Use(cached.Reads);
                request.Reuse(cached);
                _ = request.RecordLocal(slot.SelectLocal, id, key, new Entry<T>(cached.Value, Tainted: false, DialCuts.None, cached.Closure, request.NextOrder(), cached.Height, request.Depth, 0, cached.Reads, cached.Cost, cached.Peak, ContextFreeAtDepth: false, ImmutableArray<LocalWrite>.Empty));
                return cached.Value;
            }

            if (slot.SharedAtDepth.TryGetValue((key, request.Depth), out SharedAtDepth<T>? depthCached) && request.CanReuseAtDepth(depthCached))
            {
                OrderProbe.E($"{what} ATDEPTH h={depthCached.Height} cuts={depthCached.DepthCuts} v={depthCached.Value}");
                Footprint.Use(depthCached.Reads);
                request.ReuseAtDepth(depthCached);
                return depthCached.Value;
            }

            if (!request.TryBegin(id, slot.CyclicIsCut, out Frame frame))
            {
                OrderProbe.E($"{what} CUT depthHit={request.DepthHit} budget={request.BudgetHit} active={request.Active.Contains(id)}");
                return cut;
            }

            OrderProbe.E($"{what} BEGIN");
            T result;
            using (Footprint.Record(out Footprint reads))
            {
                try
                {
                    result = compute();
                }
                finally
                {
                    request.LeaveActive(id);
                }

                if (request.Cyclic.Remove(id))
                {
                    result = cut;
                }

                request.FinishFrame(frame, slot, id, key, result, reads);
                OrderProbe.E($"{what} DONE v={result} depthHit={request.DepthHit}");
            }

            return result;
        }

        private sealed record TopFactEntry(ValueFact Fact, DialCuts Cuts, HashSet<ClosureKey> Closure, Footprint Reads);

        private sealed record TopPureEntry(bool IsPure, DialCuts Cuts, Footprint Reads);

        private sealed class CacheSlot<TKey, T>
            where TKey : notnull
        {
            public CacheSlot(
                int kind,
                Func<Request, Dictionary<TKey, Entry<T>>> selectLocal,
                IEqualityComparer<TKey> comparer,
                bool cyclicIsCut,
                Func<TKey, ClosureKey> makeKey)
            {
                MakeKey = makeKey;
                Kind = kind;
                SelectLocal = selectLocal;
                CyclicIsCut = cyclicIsCut;
                Shared = new ConcurrentDictionary<TKey, Shared<T>>(comparer);
                SharedAtDepth = new ConcurrentDictionary<(TKey Key, int Depth), SharedAtDepth<T>>(new DepthKeyComparer<TKey>(comparer));
            }

            public int Kind { get; }

            /// <summary>The closure key of a key of this slot: the slot's kind with the key in the member that holds its type.</summary>
            public Func<TKey, ClosureKey> MakeKey { get; }

            public Func<Request, Dictionary<TKey, Entry<T>>> SelectLocal { get; }

            public bool CyclicIsCut { get; }

            public ConcurrentDictionary<TKey, Shared<T>> Shared { get; }

            /// <summary>The same answers as the other views of this mode left them; null for what a view can't share (method facts hold their view).</summary>
            public AcrossViews<TKey, Shared<T>>? Across { get; set; }

            /// <summary>The route mode of the view the slot belongs to.</summary>
            public RouteMode Mode { get; set; }

            public ConcurrentDictionary<(TKey Key, int Depth), SharedAtDepth<T>> SharedAtDepth { get; }
        }

        private sealed class DepthKeyComparer<TKey> : IEqualityComparer<(TKey Key, int Depth)>
            where TKey : notnull
        {
            private readonly IEqualityComparer<TKey> _comparer;

            public DepthKeyComparer(IEqualityComparer<TKey> comparer) => _comparer = comparer;

            public bool Equals((TKey Key, int Depth) x, (TKey Key, int Depth) y) =>
                x.Depth == y.Depth && _comparer.Equals(x.Key, y.Key);

            public int GetHashCode((TKey Key, int Depth) obj) =>
                unchecked((_comparer.GetHashCode(obj.Key) * 397) ^ obj.Depth);
        }

        private abstract class LocalWrite
        {
            public abstract ClosureKey Id { get; }

            public abstract bool IsTainted { get; }

            public abstract int StartDepth { get; }

            public abstract void Replay(Request target);
        }

        private sealed class TypedLocalWrite<TKey, T> : LocalWrite
            where TKey : notnull
        {
            private readonly Func<Request, Dictionary<TKey, Entry<T>>> _selectLocal;
            private readonly ClosureKey _id;
            private readonly TKey _key;
            private readonly T _value;
            private readonly bool _tainted;
            private readonly DialCuts _cuts;
            private readonly HashSet<ClosureKey> _closure;
            private readonly int _height;
            private readonly int _startDepth;
            private readonly int _depthCuts;
            private readonly Footprint _reads;
            private readonly long _freshCost;
            private readonly long _freshPeak;
            private readonly bool _contextFreeAtDepth;
            private ImmutableArray<LocalWrite> _subtreeWrites;

            public TypedLocalWrite(
                Func<Request, Dictionary<TKey, Entry<T>>> selectLocal,
                ClosureKey id,
                TKey key,
                Entry<T> entry)
            {
                _selectLocal = selectLocal;
                _id = id;
                _key = key;
                _value = entry.Value;
                _tainted = entry.Tainted;
                _cuts = entry.Cuts;
                _closure = entry.Closure;
                _height = entry.Height;
                _startDepth = entry.StartDepth;
                _depthCuts = entry.DepthCuts;
                _reads = entry.Reads;
                _freshCost = entry.FreshCost;
                _freshPeak = entry.FreshPeak;
                _contextFreeAtDepth = entry.ContextFreeAtDepth;
                _subtreeWrites = entry.SubtreeWrites;
            }

            public override ClosureKey Id => _id;

            public override bool IsTainted => _tainted;

            public override int StartDepth => _startDepth;

            public void SetSubtreeWrites(ImmutableArray<LocalWrite> subtreeWrites) => _subtreeWrites = subtreeWrites;

            public override void Replay(Request target)
            {
                Dictionary<TKey, Entry<T>> local = _selectLocal(target);
                if (local.ContainsKey(_key))
                {
                    target.Writes.Add(this);
                    return;
                }

                local[_key] = new Entry<T>(_value, _tainted, _cuts, _closure, target.NextOrder(), _height, _startDepth, _depthCuts, _reads, _freshCost, _freshPeak, _contextFreeAtDepth, _subtreeWrites);
                if (_tainted)
                {
                    target.Tainted.Add(_id);
                }

                target.Writes.Add(this);
            }
        }

        /// <summary>The bookkeeping of one computation in progress.</summary>
        private readonly record struct Frame(
            long StepsBefore,
            int CutoffsBefore,
            DialCuts OuterCuts,
            long OuterPeak,
            int OuterDeepest,
            HashSet<ClosureKey> OuterVisited,
            HashSet<ClosureKey> Visited,
            int StartDepth,
            int OuterMinCycleDepth,
            int OuterMinReadOrder,
            int OuterMinTaintedReadOrder,
            long UpperExtraBefore,
            long OuterUpperPeak,
            bool OuterUsedUpperBound,
            int EntryOrderBefore,
            int WriteIndexBefore,
            int RefinementBefore,
            int NonConvergenceBefore,
            int DepthCutsBefore);

        /// <summary>One evaluation's state: the budget, the depth, the cycle bookkeeping and the answers it has computed.</summary>
        private sealed class Request
        {
            private readonly int _budget;
            private readonly int _maxDepth;
            private readonly bool _allowUpperBoundReuse;
            private int _nextOrder;
            private bool _frameUsedUpperBound;

            public Request(int budget, int maxDepth, bool allowUpperBoundReuse = true)
            {
                _budget = budget;
                _maxDepth = maxDepth;
                _allowUpperBoundReuse = allowUpperBoundReuse;
            }

            public long Steps { get; private set; }

            public long UpperExtraSteps { get; private set; }

            public long UpperPeak { get; private set; }

            public bool UsedUpperBoundReuse { get; private set; }

            public int Cutoffs { get; set; }

            public DialCuts Cuts { get; set; }

            public int Depth { get; set; }

            public int Deepest { get; set; }

            public long Peak { get; set; }

            public bool BudgetHit { get; private set; }

            /// <summary>True when a computation of this request was cut at the cross-method depth.</summary>
            public bool DepthHit { get; private set; }

            /// <summary>How many computations of this request were cut at the cross-method depth.</summary>
            public int DepthCuts { get; private set; }

            public int MinOuterCycleDepth { get; set; } = int.MaxValue;

            public int MinReadOrder { get; set; } = int.MaxValue;

            public int MinTaintedReadOrder { get; set; } = int.MaxValue;

            public HashSet<ClosureKey> Active { get; } = new();

            public Dictionary<ClosureKey, int> ActiveDepth { get; } = new();

            public HashSet<ClosureKey> Cyclic { get; } = new();

            public HashSet<ClosureKey> Tainted { get; } = new();

            public HashSet<ClosureKey> Visited { get; set; } = new();

            public List<LocalWrite> Writes { get; } = new();

            public Dictionary<ISymbol, Entry<ValueFact>> Facts { get; } = new(SymbolEqualityComparer.Default);

            public Dictionary<ISymbol, Entry<bool>> Pure { get; } = new(SymbolEqualityComparer.Default);

            public Dictionary<MethodFactsKey, Entry<MethodFacts?>> Methods { get; } = new();

            public Dictionary<MethodFactsKey, Entry<MethodFacts?>> OpenParamMethods { get; } = new();

            public Dictionary<IMethodSymbol, Entry<ConstructorExit>> Exits { get; } = new(SymbolEqualityComparer.Default);

            public int NextOrder() => _nextOrder++;

            public void AddSteps(long delta)
            {
                Steps += delta;
                UpperPeak = Math.Max(UpperPeak, Steps + UpperExtraSteps);
            }

            public TypedLocalWrite<TKey, T> RecordLocal<TKey, T>(
                Func<Request, Dictionary<TKey, Entry<T>>> selectLocal,
                ClosureKey id,
                TKey key,
                Entry<T> entry)
                where TKey : notnull
            {
                Dictionary<TKey, Entry<T>> local = selectLocal(this);
                local[key] = entry;
                if (entry.Tainted)
                {
                    Tainted.Add(id);
                }

                var write = new TypedLocalWrite<TKey, T>(selectLocal, id, key, entry);
                Writes.Add(write);
                return write;
            }

            /// <summary>Notes a use of an answer already computed in this request.</summary>
            public void Seen<T>(Entry<T> seen)
            {
                bool cutHere = seen.DepthCuts == 0 && Depth + seen.Height > _maxDepth;
                if (seen.Tainted)
                {
                    Cutoffs++;
                }

                Cuts |= seen.Cuts;
                if (seen.DepthCuts > 0)
                {
                    DepthCuts += seen.DepthCuts;
                    DepthHit = true;
                }

                if (cutHere)
                {
                    // Computed higher up, where it fitted; from here its walk would reach the cap. (An answer that was cut already made this request's
                    // walk reach the cap, so one asked for again lower down adds nothing.)
                    Cutoffs++;
                    DepthHit = true;
                    DepthCuts++;
                }

                bool sameDepthContextFree = seen.Tainted
                    && !cutHere
                    && _allowUpperBoundReuse
                    && seen.ContextFreeAtDepth
                    && seen.StartDepth == Depth
                    && !Active.Overlaps(seen.Closure);
                if ((seen.Tainted && !sameDepthContextFree) || cutHere)
                {
                    MinTaintedReadOrder = Math.Min(MinTaintedReadOrder, seen.Order);
                }
                else
                {
                    RecordUpperBoundRead(seen, sameDepthContextFree);
                }

                Deepest = Math.Max(Deepest, Depth + seen.Height);
                Visited.UnionWith(seen.Closure);
                MinReadOrder = Math.Min(MinReadOrder, seen.Order);
            }

            private void RecordUpperBoundRead<T>(Entry<T> seen, bool sameDepthContextFree)
            {
                if (sameDepthContextFree)
                {
                    UsedUpperBoundReuse = true;
                    _frameUsedUpperBound = true;
                    if (Active.Count > 0 && !seen.SubtreeWrites.IsDefaultOrEmpty)
                    {
                        for (int i = 0; i < seen.SubtreeWrites.Length; i++)
                        {
                            Writes.Add(seen.SubtreeWrites[i]);
                        }
                    }
                }

                UpperPeak = Math.Max(UpperPeak, Steps + UpperExtraSteps + seen.FreshPeak);
                UpperExtraSteps += seen.FreshCost;
                UpperPeak = Math.Max(UpperPeak, Steps + UpperExtraSteps);
            }

            /// <summary>Starts a computation unless a cut-off (depth, budget, cycle) stops it first.</summary>
            public bool TryBegin(ClosureKey id, bool cyclicIsCut, out Frame frame)
            {
                frame = default;
                if (Depth >= _maxDepth)
                {
                    Cutoffs++;
                    DepthHit = true;
                    DepthCuts++;
                    return false;
                }

                if (CheckBudget())
                {
                    return false;
                }

                if (!Active.Add(id))
                {
                    RecordCycleHit(id, cyclicIsCut);
                    return false;
                }

                ActiveDepth[id] = Depth;
                var visited = new HashSet<ClosureKey> { id };
                DialHits? dials = DialHits.Current;
                // UGG override: UGG7001
                // Why: the 0 is the neutral element of the hit counts: no DialHits instance means no dial was reached, which reads the same as a counter nothing hit (test ADialCounterNothingHitReadsZeroSoNoCounterIsZeroHitsToo), and the count only goes into a difference of two such counts.
                frame = new Frame(
                    Steps,
                    Cutoffs,
                    Cuts,
                    Peak,
                    Deepest,
                    Visited,
                    visited,
                    Depth,
                    MinOuterCycleDepth,
                    MinReadOrder,
                    MinTaintedReadOrder,
                    UpperExtraSteps,
                    UpperPeak,
                    _frameUsedUpperBound,
                    _nextOrder,
                    Writes.Count,
                    dials?.RefinementDepth ?? 0,
                    dials?.NonConvergence ?? 0,
                    DepthCuts);
                Cuts = DialCuts.None;
                Visited = visited;
                Peak = Steps;
                UpperPeak = Steps + UpperExtraSteps;
                MinOuterCycleDepth = int.MaxValue;
                MinReadOrder = int.MaxValue;
                MinTaintedReadOrder = int.MaxValue;
                _frameUsedUpperBound = false;
                Depth++;
                Deepest = Depth;
                AddSteps(sizeof(byte));
                return true;
            }

            public void LeaveActive(ClosureKey id)
            {
                Active.Remove(id);
                ActiveDepth.Remove(id);
            }

            private void RecordCycleHit(ClosureKey id, bool cyclicIsCut)
            {
                if (cyclicIsCut)
                {
                    Cyclic.Add(id);
                }

                Visited.Add(id);
                if (ActiveDepth.TryGetValue(id, out int targetDepth))
                {
                    MinOuterCycleDepth = Math.Min(MinOuterCycleDepth, targetDepth);
                }

                Cutoffs++;
            }

            /// <summary>Ends a computation, records its intra-request entry, and publishes it to the appropriate shared cache.</summary>
            public void FinishFrame<TKey, T>(Frame frame, CacheSlot<TKey, T> slot, ClosureKey id, TKey key, T result, Footprint reads)
                where TKey : notnull
            {
                Depth--;
                DialCuts subCuts = Cuts;
                Cuts = frame.OuterCuts | subCuts;
                int cutoffsDelta = Cutoffs - frame.CutoffsBefore;
                int depthCutsDelta = DepthCuts - frame.DepthCutsBefore;
                bool tainted = cutoffsDelta != 0 || subCuts != DialCuts.None;
                long cost = Steps - frame.StepsBefore;
                int height = Deepest - frame.StartDepth;
                long peak = Peak - frame.StepsBefore;
                bool usedUpperHere = _frameUsedUpperBound;
                bool exactContextFree = !BudgetHit && !usedUpperHere && MinOuterCycleDepth >= frame.StartDepth && MinReadOrder >= frame.EntryOrderBefore;
                bool taintedContextFree = !BudgetHit && MinOuterCycleDepth >= frame.StartDepth && MinTaintedReadOrder >= frame.EntryOrderBefore;
                long freshCost = exactContextFree ? cost : cost + (UpperExtraSteps - frame.UpperExtraBefore);
                long freshPeak = exactContextFree ? peak : Math.Max(peak, UpperPeak - (frame.StepsBefore + frame.UpperExtraBefore));
                RestoreOuterFrame(frame, usedUpperHere);

                DialHits? dials = DialHits.Current;
                // UGG override: UGG7001
                // Why: the 0 is the neutral element of the hit counts: no DialHits instance means no dial was reached, which reads the same as a counter nothing hit (test ADialCounterNothingHitReadsZeroSoNoCounterIsZeroHitsToo), and the count only goes into a difference of two such counts.
                int refHits = (dials?.RefinementDepth ?? 0) - frame.RefinementBefore;
                // UGG override: UGG7001
                // Why: the 0 is the neutral element of the hit counts: no DialHits instance means no dial was reached, which reads the same as a counter nothing hit (test ADialCounterNothingHitReadsZeroSoNoCounterIsZeroHitsToo), and the count only goes into a difference of two such counts.
                int nonConvHits = (dials?.NonConvergence ?? 0) - frame.NonConvergenceBefore;
                bool contextFreeAtDepth = tainted && taintedContextFree && refHits == 0 && nonConvHits == 0;
                var localEntry = new Entry<T>(result, tainted, subCuts, frame.Visited, NextOrder(), height, frame.StartDepth, depthCutsDelta, reads, freshCost, freshPeak, contextFreeAtDepth, ImmutableArray<LocalWrite>.Empty);
                TypedLocalWrite<TKey, T> ownWrite = RecordLocal(slot.SelectLocal, id, key, localEntry);
                PublishFrameResult(frame, slot, key, result, reads, tainted, exactContextFree, taintedContextFree, subCuts, cutoffsDelta, depthCutsDelta, cost, height, peak, freshCost, freshPeak, refHits, nonConvHits, dials, localEntry, ownWrite);
            }

            private void RestoreOuterFrame(Frame frame, bool usedUpperHere)
            {
                MinOuterCycleDepth = Math.Min(frame.OuterMinCycleDepth, MinOuterCycleDepth);
                MinReadOrder = Math.Min(frame.OuterMinReadOrder, MinReadOrder);
                MinTaintedReadOrder = Math.Min(frame.OuterMinTaintedReadOrder, MinTaintedReadOrder);
                _frameUsedUpperBound = frame.OuterUsedUpperBound || usedUpperHere;
                Visited = frame.OuterVisited;
                frame.OuterVisited.UnionWith(frame.Visited);
                Peak = Math.Max(frame.OuterPeak, Peak);
                UpperPeak = Math.Max(frame.OuterUpperPeak, UpperPeak);
                Deepest = Math.Max(frame.OuterDeepest, Deepest);
            }

            private void PublishFrameResult<TKey, T>(
                Frame frame,
                CacheSlot<TKey, T> slot,
                TKey key,
                T result,
                Footprint reads,
                bool tainted,
                bool exactContextFree,
                bool taintedContextFree,
                DialCuts subCuts,
                int cutoffsDelta,
                int depthCutsDelta,
                long cost,
                int height,
                long peak,
                long freshCost,
                long freshPeak,
                int refHits,
                int nonConvHits,
                DialHits? dials,
                Entry<T> localEntry,
                TypedLocalWrite<TKey, T> ownWrite)
                where TKey : notnull
            {
                if (!tainted)
                {
                    var shared = new Shared<T>(result, freshCost, height, freshPeak, frame.Visited, refHits, nonConvHits, reads);
                    slot.Shared[key] = shared;
                    if (dials is not null)
                    {
                        slot.Across?.Add(key, slot.Mode, shared, reads);
                    }
                }
                else if (taintedContextFree)
                {
                    ImmutableArray<LocalWrite> slice = CollectDistinctWrites(frame.WriteIndexBefore);
                    if (localEntry.ContextFreeAtDepth)
                    {
                        ownWrite.SetSubtreeWrites(slice);
                        slot.SelectLocal(this)[key] = localEntry with { SubtreeWrites = slice };
                    }

                    var taintedDepths = new Dictionary<ClosureKey, int>();
                    foreach (LocalWrite write in slice)
                    {
                        if (write.IsTainted)
                        {
                            taintedDepths[write.Id] = write.StartDepth;
                        }
                    }

                    var depthEntry = new SharedAtDepth<T>(
                        result,
                        subCuts,
                        cutoffsDelta,
                        cost,
                        height,
                        peak,
                        freshCost,
                        freshPeak,
                        !exactContextFree,
                        frame.Visited,
                        taintedDepths,
                        slice,
                        refHits,
                        nonConvHits,
                        depthCutsDelta,
                        reads);
                    if (exactContextFree)
                    {
                        slot.SharedAtDepth[(key, frame.StartDepth)] = depthEntry;
                    }
                    else
                    {
                        _ = slot.SharedAtDepth.TryAdd((key, frame.StartDepth), depthEntry);
                    }
                }
            }

            private ImmutableArray<LocalWrite> CollectDistinctWrites(int startIndex)
            {
                int count = Writes.Count - startIndex;
                if (count <= 0)
                {
                    return ImmutableArray<LocalWrite>.Empty;
                }

                var seenIds = new HashSet<ClosureKey>();
                ImmutableArray<LocalWrite>.Builder builder = ImmutableArray.CreateBuilder<LocalWrite>(count);
                for (int i = startIndex; i < Writes.Count; i++)
                {
                    LocalWrite write = Writes[i];
                    if (seenIds.Add(write.Id))
                    {
                        builder.Add(write);
                    }
                }

                return builder.ToImmutable();
            }

            /// <summary>The budget check: false while steps remain. A check that fails is a cut-off.</summary>
            public bool CheckBudget()
            {
                Peak = Math.Max(Peak, Steps);
                UpperPeak = Math.Max(UpperPeak, Steps + UpperExtraSteps);
                if (Steps < _budget)
                {
                    return false;
                }

                Cutoffs++;
                BudgetHit = true;
                Cuts |= DialCuts.CrossMethodBudget;
                return true;
            }

            /// <summary>True when a shared untainted result is what computing it here would give.</summary>
            public bool CanReuse<T>(Shared<T> cached) => CanReuseAtSteps(cached, Steps);

            public bool CanReuseAtSteps<T>(Shared<T> cached, long projectedSteps) =>
                Depth + cached.Height <= _maxDepth
                && projectedSteps + cached.Peak < _budget
                && !Active.Overlaps(cached.Closure)
                && !Tainted.Overlaps(cached.Closure);

            /// <summary>Takes a shared untainted result as if it had been computed here.</summary>
            public void Reuse<T>(Shared<T> cached)
            {
                Peak = Math.Max(Peak, Steps + cached.Peak);
                UpperPeak = Math.Max(UpperPeak, Steps + UpperExtraSteps + cached.Peak);
                Deepest = Math.Max(Deepest, Depth + cached.Height);
                AddSteps(cached.Cost);
                Visited.UnionWith(cached.Closure);
                DialHits.Current?.AddEngineHits(cached.RefinementHits, cached.NonConvergenceHits);
            }

            /// <summary>True when a depth-keyed context-free result is identical to computing it afresh at this depth.</summary>
            public bool CanReuseAtDepth<T>(SharedAtDepth<T> cached)
            {
                if (Active.Overlaps(cached.Closure))
                {
                    return false;
                }

                if (!cached.HasUpperBoundCost && Steps + cached.Peak < _budget && !HasLocalIn(cached.Closure))
                {
                    return true;
                }

                return _allowUpperBoundReuse
                    && Steps + cached.FreshPeak < _budget
                    && AreLocalsCompatibleAtDepth(cached);
            }

            private bool AreLocalsCompatibleAtDepth<T>(SharedAtDepth<T> cached)
            {
                int localTotal = Facts.Count + Pure.Count + Methods.Count + OpenParamMethods.Count + Exits.Count;
                if (localTotal == 0)
                {
                    return true;
                }

                if (localTotal <= cached.Closure.Count)
                {
                    return AllMapEntriesCompatible(Facts, cached, static k => ClosureKey.OfSymbol(KindFact, k))
                        && AllMapEntriesCompatible(Pure, cached, static k => ClosureKey.OfSymbol(KindPure, k))
                        && AllMapEntriesCompatible(Methods, cached, static k => ClosureKey.OfMethod(k))
                        && AllMapEntriesCompatible(OpenParamMethods, cached, static k => ClosureKey.OfOpenMethod(k))
                        && AllMapEntriesCompatible(Exits, cached, static k => ClosureKey.OfSymbol(KindExit, k));
                }

                foreach (ClosureKey entry in cached.Closure)
                {
                    if (TryGetLocalEntryInfo(entry, out bool localTainted, out bool localContextFree, out int localStartDepth)
                        && !IsCompatibleWithCachedAtDepth(entry, localTainted, localContextFree, localStartDepth, cached.TaintedDepths))
                    {
                        return false;
                    }
                }

                return true;
            }

            private static bool AllMapEntriesCompatible<TMapKey, TMapVal, TCached>(
                Dictionary<TMapKey, Entry<TMapVal>> map,
                SharedAtDepth<TCached> cached,
                Func<TMapKey, ClosureKey> toKey)
                where TMapKey : notnull
            {
                foreach (KeyValuePair<TMapKey, Entry<TMapVal>> pair in map)
                {
                    ClosureKey ck = toKey(pair.Key);
                    if (cached.Closure.Contains(ck)
                        && !IsCompatibleWithCachedAtDepth(ck, pair.Value.Tainted, pair.Value.ContextFreeAtDepth, pair.Value.StartDepth, cached.TaintedDepths))
                    {
                        return false;
                    }
                }

                return true;
            }

            private static bool IsCompatibleWithCachedAtDepth(
                ClosureKey key,
                bool localTainted,
                bool localContextFree,
                int localStartDepth,
                Dictionary<ClosureKey, int> cachedTaintedDepths) =>
                cachedTaintedDepths.TryGetValue(key, out int cachedDepth)
                    ? localTainted && localContextFree && localStartDepth == cachedDepth
                    : !localTainted;

            private bool TryGetLocalEntryInfo(ClosureKey entry, out bool tainted, out bool contextFree, out int startDepth)
            {
                switch (entry.Kind)
                {
                    case KindFact when entry.Symbol is { } s && Facts.TryGetValue(s, out Entry<ValueFact>? f):
                        (tainted, contextFree, startDepth) = (f.Tainted, f.ContextFreeAtDepth, f.StartDepth);
                        return true;
                    case KindPure when entry.Symbol is { } p && Pure.TryGetValue(p, out Entry<bool>? b):
                        (tainted, contextFree, startDepth) = (b.Tainted, b.ContextFreeAtDepth, b.StartDepth);
                        return true;
                    case KindMethodFacts when entry.Method.Body is not null && Methods.TryGetValue(entry.Method, out Entry<MethodFacts?>? m):
                        (tainted, contextFree, startDepth) = (m.Tainted, m.ContextFreeAtDepth, m.StartDepth);
                        return true;
                    case KindOpenParamMethodFacts when entry.Method.Body is not null && OpenParamMethods.TryGetValue(entry.Method, out Entry<MethodFacts?>? om):
                        (tainted, contextFree, startDepth) = (om.Tainted, om.ContextFreeAtDepth, om.StartDepth);
                        return true;
                    case KindExit when entry.Symbol is IMethodSymbol c && Exits.TryGetValue(c, out Entry<ConstructorExit>? ex):
                        (tainted, contextFree, startDepth) = (ex.Tainted, ex.ContextFreeAtDepth, ex.StartDepth);
                        return true;
                    default:
                        (tainted, contextFree, startDepth) = (false, false, 0);
                        return false;
                }
            }

            public long ProjectedCostAtDepth<T>(SharedAtDepth<T> cached) =>
                (cached.HasUpperBoundCost || HasLocalIn(cached.Closure)) ? cached.FreshCost : cached.Cost;

            public bool AllowUpperBoundReuse => _allowUpperBoundReuse;

            public void MarkUpperBoundReuse()
            {
                UsedUpperBoundReuse = true;
                _frameUsedUpperBound = true;
            }

            /// <summary>Replays a depth-keyed context-free result and every intra-request entry it produced.</summary>
            public void ReuseAtDepth<T>(SharedAtDepth<T> cached)
            {
                bool upper = cached.HasUpperBoundCost || HasLocalIn(cached.Closure);
                long usedPeak = upper ? cached.FreshPeak : cached.Peak;
                long usedCost = upper ? cached.FreshCost : cached.Cost;
                if (upper)
                {
                    UsedUpperBoundReuse = true;
                    _frameUsedUpperBound = true;
                }

                Peak = Math.Max(Peak, Steps + usedPeak);
                UpperPeak = Math.Max(UpperPeak, Steps + UpperExtraSteps + cached.FreshPeak);
                Deepest = Math.Max(Deepest, Depth + cached.Height);
                AddSteps(usedCost);
                Cutoffs += cached.CutoffsDelta;
                Cuts |= cached.SubCuts;
                if (cached.DepthCuts > 0)
                {
                    // The walk that made this entry was cut at the depth: so is a walk of it here, and its request says so.
                    DepthCuts += cached.DepthCuts;
                    DepthHit = true;
                }

                Visited.UnionWith(cached.Closure);
                DialHits.Current?.AddEngineHits(cached.RefinementHits, cached.NonConvergenceHits);
                foreach (LocalWrite write in cached.Writes)
                {
                    write.Replay(this);
                }
            }

            private bool HasLocalIn(HashSet<ClosureKey> closure) =>
                Facts.Count + Pure.Count + Methods.Count + OpenParamMethods.Count + Exits.Count <= closure.Count
                    ? Facts.Keys.Any(k => closure.Contains(ClosureKey.OfSymbol(KindFact, k)))
                        || Pure.Keys.Any(k => closure.Contains(ClosureKey.OfSymbol(KindPure, k)))
                        || Methods.Keys.Any(k => closure.Contains(ClosureKey.OfMethod(k)))
                        || OpenParamMethods.Keys.Any(k => closure.Contains(ClosureKey.OfOpenMethod(k)))
                        || Exits.Keys.Any(k => closure.Contains(ClosureKey.OfSymbol(KindExit, k)))
                    : closure.Any(ContainsLocal);

            // A closure entry is a ClosureKey made only by CacheSlot<TKey, T> (KindFact and KindPure with a symbol, KindMethodFacts and KindOpenParamMethodFacts with a method-facts key, KindExit with a method symbol); KindShared and any other kind are not local caches, so the answer for them is false.
            private bool ContainsLocal(ClosureKey entry) =>
                entry.Kind switch
                {
                    KindFact => entry.Symbol is { } s && Facts.ContainsKey(s),
                    KindPure => entry.Symbol is { } p && Pure.ContainsKey(p),
                    KindMethodFacts => entry.Method.Body is not null && Methods.ContainsKey(entry.Method),
                    KindOpenParamMethodFacts => entry.Method.Body is not null && OpenParamMethods.ContainsKey(entry.Method),
                    KindExit => entry.Symbol is IMethodSymbol m && Exits.ContainsKey(m),
                    _ => false,
                };
        }

        /// <summary>An answer inside one request; <c>Tainted</c> when a cut-off shaped it.</summary>
        private sealed record Entry<T>(
            T Value,
            bool Tainted,
            DialCuts Cuts,
            HashSet<ClosureKey> Closure,
            int Order,
            int Height,
            int StartDepth,
            int DepthCuts,
            Footprint Reads,
            long FreshCost,
            long FreshPeak,
            bool ContextFreeAtDepth,
            ImmutableArray<LocalWrite> SubtreeWrites);

        /// <summary>An answer no cut-off shaped, with what computing it used.</summary>
        private sealed record Shared<T>(T Value, long Cost, int Height, long Peak, HashSet<ClosureKey> Closure, int RefinementHits, int NonConvergenceHits, Footprint Reads);

        /// <summary>A context-free answer at a fixed starting depth, with every intra-request entry and dial hit it produced.</summary>
        private sealed record SharedAtDepth<T>(
            T Value,
            DialCuts SubCuts,
            int CutoffsDelta,
            long Cost,
            int Height,
            long Peak,
            long FreshCost,
            long FreshPeak,
            bool HasUpperBoundCost,
            HashSet<ClosureKey> Closure,
            Dictionary<ClosureKey, int> TaintedDepths,
            ImmutableArray<LocalWrite> Writes,
            int RefinementHits,
            int NonConvergenceHits,
            int DepthCuts,
            Footprint Reads);

        private void ShareSlots()
        {
            _factSlot.Mode = _mode;
            _pureSlot.Mode = _mode;
            _exitSlot.Mode = _mode;
            _factSlot.Across = _across.Facts;
            _pureSlot.Across = _across.Pure;
            _exitSlot.Across = _across.Exits;
        }

        /// <summary>One mode's answers that all its views may use.</summary>
        private sealed class Answers
        {
            public AcrossViews<CallKey, Tracked<ValueFact?>> CallReturns { get; } = new(new CallKeyComparer());

            public AcrossViews<CallKey, Tracked<PureCallEntry>> PureCallReturns { get; } = new(new CallKeyComparer());

            public AcrossViews<CallKey, Tracked<DepthFreePureCallEntry>> DepthFreePureCallReturns { get; } = new(new CallKeyComparer());

            public AcrossViews<CallKey, Tracked<PureCallEntry>> PureInstanceFieldReturns { get; } = new(new CallKeyComparer());

            public AcrossViews<CallKey, Tracked<ValueFact?>> InstanceFieldReturns { get; } = new(new CallKeyComparer());

            public AcrossViews<CallKey, Tracked<PureOutCallEntry>> PureOutCallFacts { get; } = new(new CallKeyComparer());

            public AcrossViews<CallKey, Tracked<ImmutableDictionary<int, ValueFact>?>> OutCallFacts { get; } = new(new CallKeyComparer());

            public AcrossViews<ISymbol, TopFactEntry> TopFacts { get; } = new(SymbolEqualityComparer.Default);

            public AcrossViews<ISymbol, TopPureEntry> TopPure { get; } = new(SymbolEqualityComparer.Default);

            public AcrossViews<ISymbol, Shared<ValueFact>> Facts { get; } = new(SymbolEqualityComparer.Default);

            public AcrossViews<ISymbol, Shared<bool>> Pure { get; } = new(SymbolEqualityComparer.Default);

            public AcrossViews<IMethodSymbol, Shared<ConstructorExit>> Exits { get; } = new(SymbolEqualityComparer.Default);

            public AcrossViews<(ISymbol Parameter, ISymbol Member), Tracked<MemberFactAnswer>> MemberFacts { get; } = new(MemberFactKeyComparer.Instance);

            public AcrossViews<(ISymbol Method, ISymbol Field), Tracked<ValueFact>> ReceiverFieldFacts { get; } = new(new MemberFactKeyComparer());

            public AcrossViews<IMethodSymbol, Tracked<ImmutableArray<(IPropertySymbol Property, ValueFact Fact)>>> ValidatorFacts { get; } = new(SymbolEqualityComparer.Default);

            public AcrossViews<IMethodSymbol, Tracked<ImmutableArray<(int First, int Second)>>> EqualLengthParams { get; } = new(SymbolEqualityComparer.Default);

            public AcrossViews<IMethodSymbol, Tracked<ImmutableArray<(int ArrayOrdinal, int IndexOrdinal, int Offset)>>> ArrayIndexPostFacts { get; } = new(SymbolEqualityComparer.Default);

            public AcrossViews<IMethodSymbol, Tracked<ImmutableArray<(IMethodSymbol Method, ImmutableArray<ValueFact> Args)>?>> ReachableMutators { get; } = new(SymbolEqualityComparer.Default);

            public AcrossViews<ConditionalCtorKey, Tracked<FactState?>> ConditionalCtorExits { get; } = new(new ConditionalCtorKeyComparer());
        }

        /// <summary>An answer of a cache of this view: taken from another view when its footprint holds here, computed otherwise.</summary>
        private TValue Remembered<TKey, TValue>(
            ConcurrentDictionary<TKey, Lazy<Tracked<TValue>>> own,
            AcrossViews<TKey, Tracked<TValue>> across,
            TKey key,
            Func<TKey, TValue> compute)
            where TKey : notnull
        {
            if (own.TryGetValue(key, out Lazy<Tracked<TValue>>? existing) && existing.IsValueCreated)
            {
                Tracked<TValue> ready = existing.Value;
                OrderProbe.E($"REMEMBERED ready {typeof(TValue).Name} {key}");
                Footprint.Use(ready.Reads);
                return ready.Value;
            }

            Tracked<TValue> answer = own.GetOrAdd(
                key,
                target => new Lazy<Tracked<TValue>>(
                    () =>
                    {
                        if (across.Find(target, _mode, _removedByTree) is { } known)
                        {
                            OrderProbe.E($"REMEMBERED across {typeof(TValue).Name} {target}");
                            return known;
                        }

                        OrderProbe.E($"REMEMBERED compute {typeof(TValue).Name} {target}");
                        TValue value;
                        Footprint reads;
                        using (Footprint.Record(out reads))
                        {
                            value = compute(target);
                        }

                        var computed = new Tracked<TValue>(value, reads);
                        if (DialHits.Current is not null)
                        {
                            across.Add(target, _mode, computed, reads);
                        }

                        return computed;
                    },
                    LazyThreadSafetyMode.PublicationOnly)).Value;
            Footprint.Use(answer.Reads);
            return answer.Value;
        }
    }
}
