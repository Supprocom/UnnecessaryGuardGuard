using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>A traceless clamp's narrowing diagnostic, kept until the configuration types are known (spec 2.2, shape 4).</summary>
    /// <param name="Diagnostic">The UGG3104 diagnostic as UGG made it, with its site properties.</param>
    /// <param name="ClampedProperties">The properties the clamped value reads.</param>
    internal sealed record PendingClamp(Diagnostic Diagnostic, System.Collections.Immutable.ImmutableArray<IPropertySymbol> ClampedProperties);
}
