using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// The calls a loop-invariant guard may contain and a loop body may make without possibly writing a field or property
    /// (spec 4, UGG2001): proven-pure BCL validity predicates, pure static methods of <c>Math</c>, <c>MathF</c> and concrete
    /// BCL numeric types, BCL throw helpers, and methods of this compilation proven pure from their bodies.
    /// </summary>
    internal static class PureCalls
    {
        /// <summary>True when the call is proven free of side effects and mutable state reads.</summary>
        public static bool IsAllowed(IInvocationOperation invocation, ISymbolFacts? symbolFacts = null)
        {
            var method = invocation.TargetMethod;
            if (ValidityTests.IsPureValidityInvocation(invocation) || IsBclThrowHelper(invocation))
            {
                return true;
            }

            if (method.IsStatic && method.ContainingType is { } owner && IsPureMathOrNumericCall(method, owner))
            {
                return true;
            }

            if (symbolFacts is not null
                && method.OriginalDefinition.Locations.Any(static location => location.IsInSource)
                && (invocation.Instance is null || invocation.Instance is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance }))
            {
                return symbolFacts.IsPure(method.OriginalDefinition);
            }

            return false;
        }

        private static bool IsBclThrowHelper(IInvocationOperation invocation) =>
            GuardWalker.IsThrowHelper(invocation) && FactTypes.IsInSystemNamespace(invocation.TargetMethod.ContainingType);

        private static bool IsPureMathOrNumericCall(IMethodSymbol method, INamedTypeSymbol owner)
        {
            if (method.Parameters.Any(static parameter => parameter.RefKind is RefKind.Ref or RefKind.Out || IsWritableSpan(parameter.Type)))
            {
                return false;
            }

            return string.Equals(owner.ToDisplayString(), "System.Math", StringComparison.Ordinal)
                || string.Equals(owner.ToDisplayString(), "System.MathF", StringComparison.Ordinal)
                || (owner.TypeKind != TypeKind.Interface && ValidityTests.IsNumeric(owner));
        }

        private static bool IsWritableSpan(ITypeSymbol type) =>
            type is INamedTypeSymbol { Name: "Span" or "Memory" } named && FactTypes.IsInSystemNamespace(named);
    }
}
