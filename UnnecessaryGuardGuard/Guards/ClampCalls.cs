using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Whether a method is a clamp: a static <c>Clamp</c> of System.Math, System.MathF, a numeric type or a number interface, found by the full name of its type.</summary>
    internal static class ClampCalls
    {
        public static bool IsClamp(IMethodSymbol method) =>
            method.IsStatic
            && string.Equals(method.Name, "Clamp", System.StringComparison.Ordinal)
            && IsClampOwner(method.ContainingType);

        public static bool IsClampOwner(INamedTypeSymbol? owner) =>
            owner is not null
            && (string.Equals(owner.ToDisplayString(), "System.Math", System.StringComparison.Ordinal)
                || string.Equals(owner.ToDisplayString(), "System.MathF", System.StringComparison.Ordinal)
                || ValidityTests.IsNumeric(owner)
                || ValidityTests.IsNumberInterface(owner));
    }
}
