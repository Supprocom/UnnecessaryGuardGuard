using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A call of one of the loader families (spec 20.1): the loaded type, or the type parameter of the containing method.</summary>
    internal sealed record LoaderCall(ITypeSymbol? Type, ITypeParameterSymbol? TypeParameter, bool Deserializer = false);
}
