using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>Identifies a cached <see cref="MethodFacts"/> run by its body syntax and the basic blocks it solved.</summary>
    internal readonly record struct MethodFactsKey(SyntaxNode Body, NeededBlocks Needed);
}
