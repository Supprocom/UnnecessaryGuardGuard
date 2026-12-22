using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Whether a call is a clamp: a static <c>Clamp</c> of the referenced System.Math or System.MathF, of a numeric type or of a number interface.
    /// Math and MathF are compared as the compilation's referenced symbols; documented behaviour relied on: Clamp(value, min, max) returns min when
    /// value is below min and max when it is above max.
    /// </summary>
    internal static class ClampCalls
    {
        /// <summary>The two operands of a call whose method is known to be a Min or a Max; null when the call does not pass two.</summary>
        public static (IArgumentOperation First, IArgumentOperation Second)? Operands(IInvocationOperation call) =>
            call.Arguments is [var one, var other] ? (one, other) : null;

        public static bool IsClamp(IInvocationOperation call) =>
            call.TargetMethod.IsStatic
            && string.Equals(call.TargetMethod.Name, "Clamp", System.StringComparison.Ordinal)
            && IsClampOwner(call, call.TargetMethod.ContainingType);

        public static bool IsClampOwner(IOperation context, INamedTypeSymbol? owner) =>
            owner is not null
            && (WellKnown.IsSdkType(context, owner, "System.Math")
                || WellKnown.IsSdkType(context, owner, "System.MathF")
                || ValidityTests.IsNumeric(owner)
                || ValidityTests.IsNumberInterface(owner));
    }
}
