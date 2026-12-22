using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>What one engine run asked the outside facts about: symbols whose fact it read, symbols whose elements it read, and fields it asked about sharing.</summary>
    internal sealed class QueriedSymbols
    {
        private readonly ConcurrentDictionary<ISymbol, byte> _facts = new(SymbolEqualityComparer.Default);
        private ConcurrentDictionary<ISymbol, byte>? _elements;
        private ConcurrentDictionary<IFieldSymbol, byte>? _fields;

        public ICollection<ISymbol> Facts => _facts.Keys;

        public ICollection<ISymbol> Elements => _elements is { } elements ? elements.Keys : Array.Empty<ISymbol>();

        public ICollection<IFieldSymbol> Fields => _fields is { } fields ? fields.Keys : Array.Empty<IFieldSymbol>();

        public void RecordFact(ISymbol symbol)
        {
            if (!_facts.ContainsKey(symbol))
            {
                _ = _facts.TryAdd(symbol, 0);
            }
        }

        public void RecordElement(ISymbol symbol)
        {
            ConcurrentDictionary<ISymbol, byte> elements = LazyInitializer.EnsureInitialized(
                ref _elements,
                static () => new ConcurrentDictionary<ISymbol, byte>(SymbolEqualityComparer.Default))!;
            if (!elements.ContainsKey(symbol))
            {
                _ = elements.TryAdd(symbol, 0);
            }
        }

        public void RecordField(IFieldSymbol field)
        {
            ConcurrentDictionary<IFieldSymbol, byte> fields = LazyInitializer.EnsureInitialized(
                ref _fields,
                static () => new ConcurrentDictionary<IFieldSymbol, byte>(SymbolEqualityComparer.Default))!;
            if (!fields.ContainsKey(field))
            {
                _ = fields.TryAdd(field, 0);
            }
        }

        public QueriedSymbols Copy()
        {
            var copy = new QueriedSymbols();
            foreach (ISymbol symbol in Facts)
            {
                copy.RecordFact(symbol);
            }

            if (_elements is not null)
            {
                foreach (ISymbol symbol in _elements.Keys)
                {
                    copy.RecordElement(symbol);
                }
            }

            if (_fields is not null)
            {
                foreach (IFieldSymbol field in _fields.Keys)
                {
                    copy.RecordField(field);
                }
            }

            return copy;
        }
    }
}
