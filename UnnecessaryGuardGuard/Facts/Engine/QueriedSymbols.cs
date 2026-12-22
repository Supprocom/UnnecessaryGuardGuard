using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>What one engine run asked the outside facts about: symbols whose fact it read, symbols whose elements it read, and fields it asked about sharing.</summary>
    internal sealed class QueriedSymbols
    {
        private readonly ConcurrentDictionary<ISymbol, byte> _facts = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<ISymbol, byte> _elements = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<IFieldSymbol, byte> _fields = new(SymbolEqualityComparer.Default);

        public ICollection<ISymbol> Facts => _facts.Keys;

        public ICollection<ISymbol> Elements => _elements.Keys;

        public ICollection<IFieldSymbol> Fields => _fields.Keys;

        public void RecordFact(ISymbol symbol) => _facts.TryAdd(symbol, 0);

        public void RecordElement(ISymbol symbol) => _elements.TryAdd(symbol, 0);

        public void RecordField(IFieldSymbol field) => _fields.TryAdd(field, 0);

        public QueriedSymbols Copy()
        {
            var copy = new QueriedSymbols();
            foreach (ISymbol symbol in Facts)
            {
                copy.RecordFact(symbol);
            }

            foreach (ISymbol symbol in Elements)
            {
                copy.RecordElement(symbol);
            }

            foreach (IFieldSymbol field in Fields)
            {
                copy.RecordField(field);
            }

            return copy;
        }
    }
}
