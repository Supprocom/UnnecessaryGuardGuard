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

            var facts = MethodFactsOf(request, method, body.Root);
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
    }
}
