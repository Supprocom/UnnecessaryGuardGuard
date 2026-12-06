using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A call of a generic method with its type arguments, kept to follow type parameters through generic loaders.</summary>
    internal sealed record GenericCall(IMethodSymbol Definition, ImmutableArray<ITypeSymbol> TypeArguments);
}
