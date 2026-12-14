using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>What one engine run asked the outside facts about: symbols whose fact it read, symbols whose elements it read, and fields it asked about sharing.</summary>
    internal sealed class QueriedSymbols
    {
        public HashSet<ISymbol> Facts { get; } = new(SymbolEqualityComparer.Default);

        public HashSet<ISymbol> Elements { get; } = new(SymbolEqualityComparer.Default);

        public HashSet<IFieldSymbol> Fields { get; } = new(SymbolEqualityComparer.Default);
    }
}
