using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A parameter whose literal default is used as a bound (UGG7002).</summary>
    internal sealed record ParameterDefaultSite(IParameterSymbol Parameter, string Position, bool IsNameAssumption = false);
}
