using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        private readonly System.Collections.Concurrent.ConcurrentDictionary<CallKey, System.Lazy<Tracked<ValueFact?>>> _callReturns = new(new CallKeyComparer());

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

            var returns = OwnOperations(body.Root).OfType<IReturnOperation>().ToList();
            if (returns.Any(r => r.Kind != OperationKind.Return) || OwnOperations(body.Root).Any(o => o.Kind == OperationKind.YieldBreak))
            {
                return ValueFact.Top;
            }

            // A method with parameters is read with nothing known about them from its callers. Asking the callers asks this method's own
            // return back (they evaluate its calls): the request meets itself, the answer is cut to the contract, and a method with a
            // parameter would have no return fact at all. What the body returns for any argument is true for every caller's.
            var facts = method.Parameters.IsEmpty
                ? MethodFactsOf(request, method, body.Root)
                : Charged(request, MethodFacts.Create(method, body.Root, _isPackable, new OpenParameterFacts(this, method), stepLimit: null, RemovedConditionsIn(body.Root)));
            if (facts is null)
            {
                return ValueFact.Top;
            }

            ValueFact? joined = null;
            foreach (var returned in returns)
            {
                if (returned.ReturnedValue is not { } value)
                {
                    continue;
                }

                var state = facts.FactsBefore(value);
                if (state is null)
                {
                    return ValueFact.Top;
                }

                if (state.IsBottom)
                {
                    continue;
                }

                var fact = facts.Evaluate(state, value);
                joined = joined is null ? fact : joined.Join(fact);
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
            if (_helperEvalDepth >= sizeof(short) + sizeof(byte)
                || method.OriginalDefinition is not { } definition
                || arguments.Length != definition.Parameters.Length)
            {
                return null;
            }

            bool replaceable = definition.IsAbstract || definition.IsVirtual || (definition.IsOverride && !definition.IsSealed)
                || definition.ContainingType is not { } owner || owner.TypeKind == TypeKind.Interface;
            if (replaceable || definition.MethodKind is not MethodKind.Ordinary
                || definition.IsAsync || definition.IsExtern || definition.ReturnsVoid || definition.RefKind != RefKind.None
                || _bodies.BodyOf(definition) is not { } body)
            {
                return null;
            }

            var returns = OwnOperations(body.Root).OfType<IReturnOperation>().ToList();
            if (returns.Any(r => r.Kind != OperationKind.Return) || OwnOperations(body.Root).Any(o => o.Kind == OperationKind.YieldBreak))
            {
                return null;
            }

            // Inside a request the call's questions spend that request's steps, inside another open question they may meet it, and
            // without a dial counter a cut would go unnoted: those runs are made anew.
            if (CurrentRequest is not null || Analysis.DialHits.Current is null || IsAnswering)
            {
                return ReadCall(definition, body, arguments, backingFacts, returns);
            }

            var key = new CallKey(definition, arguments, ReferenceEquals(backingFacts, this) ? null : backingFacts, _helperEvalDepth);
            return Remembered(
                _callReturns,
                _across.CallReturns,
                key,
                asked => ReadCall(definition, body, asked.Arguments, backingFacts, returns));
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
            System.Collections.Generic.List<IReturnOperation> returns)
        {
            _helperEvalDepth++;
            try
            {
                using var limitScope = Analysis.AnalysisLimits.Enter(_limits);
                var facts = MethodFacts.Create(definition, body.Root, _isPackable, new OpenParameterFacts(backingFacts, definition, arguments), stepLimit: null, RemovedConditionsIn(body.Root));
                return facts is null ? null : JoinReturnedFacts(facts, returns);
            }
            finally
            {
                _helperEvalDepth--;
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
