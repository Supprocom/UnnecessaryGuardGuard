using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A write of a property. The value is null for a write that is not a plain value.</summary>
    /// <param name="Property">The property written.</param>
    /// <param name="Value">The value written.</param>
    /// <param name="Flow">The provenance of the member that holds the write.</param>
    internal sealed record PropertyWriteSite(IPropertySymbol Property, IOperation? Value, ValueFlow Flow);
}
