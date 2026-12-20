using System.Linq;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// Identity of one framework API by its full symbol (namespace, type, member and parameter types), never by a name or a pattern in one
    /// (owner rule, 20 Dec: no name decides anything). A symbol declared in source is never the framework's.
    /// </summary>
    internal static class FrameworkApi
    {
        /// <summary>The full symbol text of the symbol's original definition.</summary>
        public static string FullSymbol(ISymbol symbol) => symbol.OriginalDefinition.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat);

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
