using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// Identity of one framework API by its full symbol (namespace, type, member and parameter types), never by a name or a pattern in one
    /// (owner rule, 20 Dec: no name decides anything). A symbol declared in source is never the framework's.
    /// </summary>
    internal static class FrameworkApi
    {
        private static readonly ConditionalWeakTable<ISymbol, string> DisplayCache = new();

        /// <summary>The full symbol text of the symbol's original definition, formatted at most once per symbol.</summary>
        public static string FullSymbol(ISymbol symbol)
        {
            ISymbol key = ((symbol as IMethodSymbol)?.ReducedFrom ?? symbol).OriginalDefinition;
            return DisplayCache.GetValue(key, static target => target.ToDisplayString(Format));
        }

        // Namespace, containing types, member, type parameters and parameter types (with in, ref and out); no return type, no `this`, keywords for the special types.
        private static readonly SymbolDisplayFormat Format = new(
            globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.Omitted,
            typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
            genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
            memberOptions: SymbolDisplayMemberOptions.IncludeContainingType | SymbolDisplayMemberOptions.IncludeParameters,
            parameterOptions: SymbolDisplayParameterOptions.IncludeType | SymbolDisplayParameterOptions.IncludeParamsRefOut,
            miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes);

        /// <summary>True when the symbol is the framework API with exactly this full symbol.</summary>
        public static bool Is(ISymbol symbol, string fullSymbol) =>
            !symbol.Locations.Any(static location => location.IsInSource)
            && string.Equals(FullSymbol(symbol), fullSymbol, System.StringComparison.Ordinal);

        /// <summary>True when the symbol is one of the framework APIs with exactly these full symbols.</summary>
        public static bool IsAny(ISymbol symbol, params string[] fullSymbols) =>
            !symbol.Locations.Any(static location => location.IsInSource)
            && fullSymbols.Contains(FullSymbol(symbol), System.StringComparer.Ordinal);

        public const string Dictionary = "System.Collections.Generic.Dictionary<TKey, TValue>";
        public const string HashSet = "System.Collections.Generic.HashSet<T>";
        public const string ReadOnlySequence = "System.Buffers.ReadOnlySequence<T>";
    }
}
