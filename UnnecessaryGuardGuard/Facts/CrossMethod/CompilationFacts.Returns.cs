using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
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
            if (method.OriginalDefinition is not { } definition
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

            if (!TryEnterHelperEval(definition))
            {
                return null;
            }

            try
            {
                using var limitScope = Analysis.AnalysisLimits.Enter(_limits);
                var facts = MethodFacts.Create(definition, body.Root, _isPackable, new OpenParameterFacts(backingFacts, definition, arguments), stepLimit: null, RemovedConditionsIn(body.Root));
                return facts is null ? null : JoinReturnedFacts(facts, returns);
            }
            finally
            {
                LeaveHelperEval(definition);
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
