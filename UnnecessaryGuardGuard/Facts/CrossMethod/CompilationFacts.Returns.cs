using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<IOperation, BodyReturnInfo> ReturnInfos = new();

        private readonly System.Collections.Concurrent.ConcurrentDictionary<CallKey, System.Lazy<Tracked<ValueFact?>>> _callReturns = new(new CallKeyComparer());
        private readonly System.Collections.Concurrent.ConcurrentDictionary<CallKey, Tracked<PureCallEntry>> _pureCallReturns = new(new CallKeyComparer());
        private readonly System.Collections.Concurrent.ConcurrentDictionary<CallKey, Tracked<DepthFreePureCallEntry>> _depthFreePureCallReturns = new(new CallKeyComparer());

        [System.ThreadStatic]
        private static int _minHelperMargin;

        internal sealed record PureCallEntry(ValueFact? Fact, int RefHits, int NonConvHits, PureCallReceipt Receipt);

        internal sealed record DepthFreePureCallEntry(PureCallEntry Entry, int MaxValidDepth);

        internal sealed record BodyReturnInfo(
            bool IsEligibleForPlainReturn,
            System.Collections.Generic.List<IReturnOperation> Returns,
            System.Collections.Generic.List<IOperation> ValueOperations);

        internal static BodyReturnInfo GetReturnInfo(IOperation root) =>
            ReturnInfos.GetValue(root, static r => BuildReturnInfo(r));

        private static BodyReturnInfo BuildReturnInfo(IOperation root)
        {
            var returns = new System.Collections.Generic.List<IReturnOperation>();
            var values = new System.Collections.Generic.List<IOperation>();
            bool eligible = true;
            foreach (IOperation op in OwnOperations(root))
            {
                if (op.Kind == OperationKind.YieldBreak)
                {
                    eligible = false;
                }
                else if (op is IReturnOperation ret)
                {
                    if (ret.Kind != OperationKind.Return)
                    {
                        eligible = false;
                    }

                    returns.Add(ret);
                    if (ret.ReturnedValue is { } val)
                    {
                        values.Add(val);
                    }
                }
            }

            return new BodyReturnInfo(eligible, returns, values);
        }

        // One call read with its arguments' facts: the body run depends on nothing else but the outside facts and how deep it already is.
        private readonly record struct CallKey(
            IMethodSymbol Method,
            System.Collections.Immutable.ImmutableArray<ValueFact> Arguments,
            ISymbolFacts? Backing,
            int Depth);

        private sealed class CallKeyComparer : System.Collections.Generic.IEqualityComparer<CallKey>
        {
            public bool Equals(CallKey x, CallKey y) =>
                x.Depth == y.Depth
                && ReferenceEquals(x.Backing, y.Backing)
                && SymbolEqualityComparer.Default.Equals(x.Method, y.Method)
                && x.Arguments.Length == y.Arguments.Length
                && x.Arguments.Zip(y.Arguments, static (first, second) => first.SameAs(second)).All(static same => same);

            public int GetHashCode(CallKey obj) =>
                obj.Arguments.Aggregate(
                    unchecked((SymbolEqualityComparer.Default.GetHashCode(obj.Method) * 397) ^ obj.Depth),
                    static (hash, fact) => unchecked((hash * 31) + (fact.Range.GetHashCode() * 7) + fact.Length.GetHashCode() + (int)fact.Nullness));
        }

        // Fact 7. The join of what the method returns at every return of its body. A method an override could replace
        // has no answer.
        private ValueFact ReturnFact(Request request, IMethodSymbol method)
        {
            bool replaceable = method.IsAbstract || method.IsVirtual || (method.IsOverride && !method.IsSealed)
                || method.ContainingType is not { } owner || owner.TypeKind == TypeKind.Interface;
            if (replaceable || method.MethodKind is not (MethodKind.Ordinary or MethodKind.LocalFunction)
                || method.IsAsync || method.IsExtern || method.ReturnsVoid || method.RefKind != RefKind.None)
            {
                return ValueFact.Top;
            }

            var body = _bodies.BodyOf(method);
            if (body is null)
            {
                return ValueFact.Top;
            }

            BodyReturnInfo returnInfo = GetReturnInfo(body.Root);
            if (!returnInfo.IsEligibleForPlainReturn)
            {
                return ValueFact.Top;
            }

            var returns = returnInfo.Returns;
            System.Collections.Generic.IReadOnlyList<IOperation>? asked = returnInfo.ValueOperations.Count > 0 ? returnInfo.ValueOperations : null;

            // A method with parameters is read with nothing known about them from its callers. Asking the callers asks this method's own
            // return back (they evaluate its calls): the request meets itself, the answer is cut to the contract, and a method with a
            // parameter would have no return fact at all. What the body returns for any argument is true for every caller's.
            var facts = method.Parameters.IsEmpty
                ? MethodFactsOf(request, method, body.Root, asked)
                : OpenParamMethodFactsOf(request, method, body.Root, asked);
            return facts is null ? ValueFact.Top : JoinReturnFactStatements(facts, returns, method.ReturnType);
        }

        private ValueFact JoinReturnFactStatements(
            MethodFacts facts,
            System.Collections.Generic.List<IReturnOperation> returns,
            ITypeSymbol returnType)
        {
            ValueFact? joined = null;
            foreach (var returned in returns)
            {
                if (returned.ReturnedValue is { } value)
                {
                    var state = facts.FactsBefore(value);
                    if (state is null)
                    {
                        return ValueFact.Top;
                    }

                    if (!state.IsBottom)
                    {
                        var fact = facts.Evaluate(state, value);
                        joined = joined is null ? fact : joined.Join(fact);
                        if (!_hasContractAttributes && IsSaturatedFactForType(joined, returnType))
                        {
                            return joined;
                        }
                    }
                }
            }

            return joined ?? ValueFact.Top;
        }

        /// <inheritdoc />
        public ValueFact? ReturnFactOfCall(IMethodSymbol method, System.Collections.Immutable.ImmutableArray<ValueFact> arguments) =>
            CurrentRequest is not null ? null : EvaluateCallWithArguments(method, arguments, this);

        internal ValueFact? EvaluateCallWithArguments(
            IMethodSymbol method,
            System.Collections.Immutable.ImmutableArray<ValueFact> arguments,
            ISymbolFacts backingFacts)
        {
            // A helper deeper than the setting isn't followed. A proof that needed it is unfinished: see HelperChainPassesDepth.
            NoteHelperMargin(_limits.CrossMethodDepth);
            if (_helperEvalDepth >= _limits.CrossMethodDepth
                || method.OriginalDefinition is not { } definition
                || arguments.Length != definition.Parameters.Length)
            {
                return null;
            }

            if (!IsFollowedHelper(definition)
                || _bodies.BodyOf(definition) is not { } body)
            {
                return null;
            }

            BodyReturnInfo returnInfo = GetReturnInfo(body.Root);
            if (!returnInfo.IsEligibleForPlainReturn || returnInfo.Returns.Count == 0)
            {
                return null;
            }

            SolveReceipt.Builder? outerSolveReceipt = ReferenceEquals(backingFacts, this) ? SolveReceipt.Current : null;
            using SolveReceipt.Scope suspendedSolve = SolveReceipt.Suspend();
            ValueFact? result = EvaluateEligibleCall(definition, body, arguments, backingFacts, returnInfo);
            outerSolveReceipt?.RecordCall(definition, arguments, result);
            return result;
        }

        /// <summary>
        /// True when a call under <paramref name="root"/> starts a chain of helpers longer than <c>ugg_limit_cross_method_depth</c>,
        /// so that a proof about the body stopped before the end of it. A recursive helper is such a chain.
        /// </summary>
        public bool HelperChainPassesDepth(IOperation root)
        {
            var seen = new System.Collections.Generic.HashSet<(ISymbol Helper, int Depth)>();
            var pending = new System.Collections.Generic.Stack<(IOperation Body, int Depth)>();
            pending.Push((root, 0));
            while (pending.Count > 0)
            {
                var (body, depth) = pending.Pop();
                foreach (var call in body.DescendantsAndSelf().OfType<IInvocationOperation>())
                {
                    var helper = call.TargetMethod.OriginalDefinition;
                    if (!IsFollowedHelper(helper) || _bodies.BodyOf(helper) is not { } next)
                    {
                        continue;
                    }

                    if (depth >= _limits.CrossMethodDepth)
                    {
                        return true;
                    }

                    if (seen.Add((helper, depth + 1)))
                    {
                        pending.Push((next.Root, depth + 1));
                    }
                }
            }

            return false;
        }

        // A call that can't run another body, and that hands out a value.
        private static bool IsFollowedHelper(IMethodSymbol definition) =>
            !(definition.IsAbstract || definition.IsVirtual || (definition.IsOverride && !definition.IsSealed)
                || definition.ContainingType is not { } owner || owner.TypeKind == TypeKind.Interface)
            && definition.MethodKind is MethodKind.Ordinary
            && !definition.IsAsync && !definition.IsExtern && !definition.ReturnsVoid && definition.RefKind == RefKind.None;

        internal static void NoteHelperMargin(int cap)
        {
            int margin = cap - sizeof(byte) - _helperEvalDepth;
            if (margin < _minHelperMargin)
            {
                _minHelperMargin = margin;
            }
        }

        private ValueFact? EvaluateEligibleCall(
            IMethodSymbol definition,
            BodyRoot body,
            System.Collections.Immutable.ImmutableArray<ValueFact> arguments,
            ISymbolFacts backingFacts,
            BodyReturnInfo returnInfo)
        {
            var pureKey = new CallKey(definition, arguments, Backing: null, _helperEvalDepth);
            if (TryFindPureCallReturn(pureKey, backingFacts, out ValueFact? pureFact))
            {
                return pureFact;
            }

            if (CurrentRequest is not null || Analysis.DialHits.Current is null || IsAnswering)
            {
                return ReadCall(definition, body, arguments, backingFacts, returnInfo, pureKey);
            }

            var key = new CallKey(definition, arguments, ReferenceEquals(backingFacts, this) ? null : backingFacts, _helperEvalDepth);
            return Remembered(
                _callReturns,
                _across.CallReturns,
                key,
                asked => ReadCall(definition, body, asked.Arguments, backingFacts, returnInfo, pureKey));
        }

        private bool TryPeekPureCallEntry(
            IMethodSymbol definition,
            System.Collections.Immutable.ImmutableArray<ValueFact> arguments,
            out PureCallEntry? entry)
        {
            var depthFreeKey = new CallKey(definition, arguments, Backing: null, Depth: 0);
            if (_depthFreePureCallReturns.TryGetValue(depthFreeKey, out Tracked<DepthFreePureCallEntry>? dfHit)
                && _helperEvalDepth <= dfHit.Value.MaxValidDepth)
            {
                entry = dfHit.Value.Entry;
                return true;
            }

            if (_across.DepthFreePureCallReturns.Find(depthFreeKey, _mode, _removedByTree) is { } dfAcross
                && _helperEvalDepth <= dfAcross.Value.MaxValidDepth)
            {
                _ = _depthFreePureCallReturns.TryAdd(depthFreeKey, dfAcross);
                entry = dfAcross.Value.Entry;
                return true;
            }

            var pureKey = new CallKey(definition, arguments, Backing: null, _helperEvalDepth);
            if (!_pureCallReturns.TryGetValue(pureKey, out Tracked<PureCallEntry>? hit))
            {
                hit = _across.PureCallReturns.Find(pureKey, _mode, _removedByTree) is { } acrossHit
                    ? _pureCallReturns.GetOrAdd(pureKey, acrossHit)
                    : null;
            }

            entry = hit?.Value;
            return entry is not null;
        }

        private bool TryFindPureCallReturn(CallKey pureKey, ISymbolFacts backingFacts, out ValueFact? fact)
        {
            var depthFreeKey = new CallKey(pureKey.Method, pureKey.Arguments, Backing: null, Depth: 0);
            Tracked<PureCallEntry>? hit = null;
            if (_depthFreePureCallReturns.TryGetValue(depthFreeKey, out Tracked<DepthFreePureCallEntry>? dfHit)
                && pureKey.Depth <= dfHit.Value.MaxValidDepth)
            {
                hit = new Tracked<PureCallEntry>(dfHit.Value.Entry, dfHit.Reads);
            }
            else if (_across.DepthFreePureCallReturns.Find(depthFreeKey, _mode, _removedByTree) is { } dfAcross
                && pureKey.Depth <= dfAcross.Value.MaxValidDepth)
            {
                _ = _depthFreePureCallReturns.TryAdd(depthFreeKey, dfAcross);
                hit = new Tracked<PureCallEntry>(dfAcross.Value.Entry, dfAcross.Reads);
            }
            else if (!_pureCallReturns.TryGetValue(pureKey, out hit))
            {
                hit = _across.PureCallReturns.Find(pureKey, _mode, _removedByTree) is { } acrossHit
                    ? _pureCallReturns.GetOrAdd(pureKey, acrossHit)
                    : null;
            }

            if (hit is null || !TryReplayPureReceipt(backingFacts, hit.Value.Receipt))
            {
                fact = null;
                return false;
            }

            Footprint.Current?.Add(hit.Reads);
            Analysis.DialHits.Current?.AddEngineHits(hit.Value.RefHits, hit.Value.NonConvHits);
            fact = hit.Value.Fact;
            return true;
        }

        private static bool IsAnswering =>
            _activeMemberQueries is { Count: > 0 }
            || _activeReceiverFieldQueries is { Count: > 0 }
            || _activeValidatorQueries is { Count: > 0 }
            || _activeEqualLengthQueries is { Count: > 0 };

        private ValueFact? ReadCall(
            IMethodSymbol definition,
            BodyRoot body,
            System.Collections.Immutable.ImmutableArray<ValueFact> arguments,
            ISymbolFacts backingFacts,
            BodyReturnInfo returnInfo,
            CallKey pureKey)
        {
            int entryDepth = _helperEvalDepth;
            int outerMinMargin = _minHelperMargin;
            _minHelperMargin = int.MaxValue;
            _helperEvalDepth++;
            int touchesBefore = _untrackedCompFactsTouches;
            PureCallReceipt.Builder? outerReceipt = _activeReceipt;
            var receiptBuilder = new PureCallReceipt.Builder();
            _activeReceipt = receiptBuilder;
            Analysis.DialHits? outerDials = Analysis.DialHits.Current;
            var callDials = new Analysis.DialHits(outerDials);
            using Analysis.DialHits.Scope dialScope = callDials.Enter();
            try
            {
                using var limitScope = Analysis.AnalysisLimits.Enter(_limits);
                var openParams = new OpenParameterFacts(backingFacts, definition, arguments, receiptBuilder);
                System.Collections.Generic.IReadOnlyList<IOperation>? asked = returnInfo.ValueOperations.Count > 0 ? returnInfo.ValueOperations : null;
                Footprint reads;
                ValueFact? returned;
                using (Footprint.Record(out reads))
                {
                    var facts = MethodFacts.Create(definition, body.Root, _isPackable, openParams, stepLimit: null, RemovedConditionsIn(body.Root), asked);
                    returned = facts is null ? null : JoinReturnedFacts(facts, returnInfo.Returns);
                }

                outerDials?.AddEngineHits(callDials.RefinementDepth, callDials.NonConvergence);
                PublishPureCallReturn(pureKey, entryDepth, _minHelperMargin, returned, callDials, receiptBuilder, outerReceipt, touchesBefore, outerDials, reads);
                return returned;
            }
            finally
            {
                if (_minHelperMargin < outerMinMargin)
                {
                    outerMinMargin = _minHelperMargin;
                }

                _minHelperMargin = outerMinMargin;
                _activeReceipt = outerReceipt;
                _helperEvalDepth--;
            }
        }

        private void PublishPureCallReturn(
            CallKey pureKey,
            int entryDepth,
            int subtreeMargin,
            ValueFact? returned,
            Analysis.DialHits callDials,
            PureCallReceipt.Builder receiptBuilder,
            PureCallReceipt.Builder? outerReceipt,
            int touchesBefore,
            Analysis.DialHits? outerDials,
            Footprint reads)
        {
            if (!receiptBuilder.Uncacheable && _untrackedCompFactsTouches == touchesBefore)
            {
                PureCallReceipt builtReceipt = receiptBuilder.Build();
                outerReceipt?.Merge(builtReceipt);
                var pureEntry = new PureCallEntry(returned, callDials.RefinementDepth, callDials.NonConvergence, builtReceipt);
                var tracked = new Tracked<PureCallEntry>(pureEntry, reads);
                _pureCallReturns.TryAdd(pureKey, tracked);
                if (outerDials is not null)
                {
                    _across.PureCallReturns.Add(pureKey, _mode, tracked, reads);
                }

                if (subtreeMargin >= 0)
                {
                    const int MaxValidCap = sizeof(short);
                    int maxValid = subtreeMargin == int.MaxValue ? MaxValidCap : System.Math.Min(MaxValidCap, entryDepth + subtreeMargin);
                    var dfKey = new CallKey(pureKey.Method, pureKey.Arguments, Backing: null, Depth: 0);
                    var dfTracked = new Tracked<DepthFreePureCallEntry>(new DepthFreePureCallEntry(pureEntry, maxValid), reads);
                    _depthFreePureCallReturns[dfKey] = dfTracked;
                    if (outerDials is not null)
                    {
                        _across.DepthFreePureCallReturns.Add(dfKey, _mode, dfTracked, reads);
                    }
                }
            }
            else
            {
                if (outerReceipt is not null)
                {
                    outerReceipt.Uncacheable = true;
                }

                _untrackedCompFactsTouches++;
            }
        }

        private static ValueFact? JoinReturnedFacts(MethodFacts facts, System.Collections.Generic.List<IReturnOperation> returns)
        {
            ValueFact? joined = null;
            foreach (IReturnOperation returned in returns)
            {
                if (returned.ReturnedValue is { } value)
                {
                    if (facts.FactsBefore(value) is not { } state)
                    {
                        return null;
                    }

                    if (!state.IsBottom)
                    {
                        ValueFact fact = facts.Evaluate(state, value);
                        joined = joined is null ? fact : joined.Join(fact);
                    }
                }
            }

            return joined;
        }
    }
}
