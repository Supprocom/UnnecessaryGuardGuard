using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// The calls a loop-invariant guard may contain and a loop body may make without possibly writing a field or property
    /// (spec 4, UGG2001): the validity-test methods of spec 2.1, the static methods of <c>Math</c>, <c>MathF</c> and the
    /// numeric types, and the throw helpers, which only throw.
    /// </summary>
    internal static class PureCalls
    {
        /// <summary>True when the call is one of the allowed methods.</summary>
        public static bool IsAllowed(IInvocationOperation invocation)
        {
            var method = invocation.TargetMethod;
            if (ValidityTests.IsValidityTest(invocation) || GuardWalker.IsThrowHelper(method))
            {
                return true;
            }

            return method.IsStatic && method.ContainingType is { } owner && IsMathOrNumeric(owner);
        }

        private static bool IsMathOrNumeric(INamedTypeSymbol owner) =>
            string.Equals(owner.ToDisplayString(), "System.Math", StringComparison.Ordinal)
            || string.Equals(owner.ToDisplayString(), "System.MathF", StringComparison.Ordinal)
            || ValidityTests.IsNumeric(owner)
            || ValidityTests.IsNumberInterface(owner);
    }
}
