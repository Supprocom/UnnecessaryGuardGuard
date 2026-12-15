using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// The action of a guard: its canonical action key, every symbol read by its diverting branch, and (for fall-through
    /// replacements) every symbol written by its diverting branch.
    /// </summary>
    internal sealed record GuardAction(
        string Key,
        ImmutableArray<ISymbol> ReadSymbols,
        ImmutableArray<ISymbol> FallThroughTargets);
}
