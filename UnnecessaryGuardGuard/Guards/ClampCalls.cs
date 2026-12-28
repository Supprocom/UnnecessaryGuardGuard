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
        /// <summary>
        /// The two operands of a call of System.Math or System.MathF Min or Max, resolved by symbol: every such method has exactly the two
        /// parameters, so its first and its last argument are the two operands. False for any other call.
        /// </summary>
        public static bool TryGetMinMaxOperands(
            IInvocationOperation call,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out IArgumentOperation? first,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out IArgumentOperation? second)
        {
            first = null;
            second = null;
            if (!call.TargetMethod.IsStatic || call.Arguments.IsEmpty)
            {
                return false;
            }

            var head = call.Arguments[0];
            var tail = call.Arguments[call.Arguments.Length - 1];
            if (ReferenceEquals(head, tail)
                || !UnnecessaryGuardGuard.Facts.Engine.FactCalls.IsMathMember(call.TargetMethod, "Min", "Max"))
            {
                return false;
            }

            first = head;
            second = tail;
            return true;
        }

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
