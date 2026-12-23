using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>What one engine run asked the outside facts about: symbols whose fact it read, symbols whose elements it read, and fields it asked about sharing.</summary>
    internal sealed class QueriedSymbols
    {
        private bool _solving;
        private HashSet<ISymbol>? _solveFacts;
        private HashSet<ISymbol>? _solveElements;
        private HashSet<IFieldSymbol>? _solveFields;
        private ISymbol[] _frozenFacts = Array.Empty<ISymbol>();
        private ISymbol[] _frozenElements = Array.Empty<ISymbol>();
        private IFieldSymbol[] _frozenFields = Array.Empty<IFieldSymbol>();
        private ConcurrentDictionary<ISymbol, byte>? _extraFacts;
        private ConcurrentDictionary<ISymbol, byte>? _extraElements;
        private ConcurrentDictionary<IFieldSymbol, byte>? _extraFields;

        public QueriedSymbols()
        {
        }

        private QueriedSymbols(
            HashSet<ISymbol>? frozenFactSet,
            ISymbol[] frozenFacts,
            HashSet<ISymbol>? frozenElementSet,
            ISymbol[] frozenElements,
            HashSet<IFieldSymbol>? frozenFieldSet,
            IFieldSymbol[] frozenFields)
        {
            _solveFacts = frozenFactSet;
            _frozenFacts = frozenFacts;
            _solveElements = frozenElementSet;
            _frozenElements = frozenElements;
            _solveFields = frozenFieldSet;
            _frozenFields = frozenFields;
        }

        public ICollection<ISymbol> Facts => Combine(_solving ? _solveFacts : null, _frozenFacts, _extraFacts);

        public ICollection<ISymbol> Elements => Combine(_solving ? _solveElements : null, _frozenElements, _extraElements);

        public ICollection<IFieldSymbol> Fields => Combine(_solving ? _solveFields : null, _frozenFields, _extraFields);

        internal void BeginSolve()
        {
            _solving = true;
            _solveFacts = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
        }

        internal void EndSolve()
        {
            _frozenFacts = _solveFacts is { Count: > 0 } ? _solveFacts.ToArray() : Array.Empty<ISymbol>();
            _frozenElements = _solveElements is { Count: > 0 } ? _solveElements.ToArray() : Array.Empty<ISymbol>();
            _frozenFields = _solveFields is { Count: > 0 } ? _solveFields.ToArray() : Array.Empty<IFieldSymbol>();
            _solving = false;
        }

        public void RecordFact(ISymbol symbol)
        {
            if (_solving)
            {
                _ = (_solveFacts ?? throw new System.Diagnostics.UnreachableException("A solve starts with its fact set.")).Add(symbol);
                return;
            }

            if (_solveFacts is not null && _solveFacts.Contains(symbol))
            {
                return;
            }

            RecordConcurrent(ref _extraFacts, symbol, SymbolEqualityComparer.Default);
        }

        public void RecordElement(ISymbol symbol)
        {
            if (_solving)
            {
                _ = (_solveElements ??= new HashSet<ISymbol>(SymbolEqualityComparer.Default)).Add(symbol);
                return;
            }

            if (_solveElements is not null && _solveElements.Contains(symbol))
            {
                return;
            }

            RecordConcurrent(ref _extraElements, symbol, SymbolEqualityComparer.Default);
        }

        public void RecordField(IFieldSymbol field)
        {
            if (_solving)
            {
                _ = (_solveFields ??= new HashSet<IFieldSymbol>(SymbolEqualityComparer.Default)).Add(field);
                return;
            }

            if (_solveFields is not null && _solveFields.Contains(field))
            {
                return;
            }

            RecordConcurrent(ref _extraFields, field, SymbolEqualityComparer.Default);
        }

        public QueriedSymbols Copy()
        {
            var copy = new QueriedSymbols(_solveFacts, _frozenFacts, _solveElements, _frozenElements, _solveFields, _frozenFields);
            CopyConcurrent(_extraFacts, copy.RecordFact);
            CopyConcurrent(_extraElements, copy.RecordElement);
            CopyConcurrent(_extraFields, copy.RecordField);
            return copy;
        }

        private static void RecordConcurrent<TSymbol>(
            ref ConcurrentDictionary<TSymbol, byte>? map,
            TSymbol symbol,
            IEqualityComparer<TSymbol> comparer)
            where TSymbol : class, ISymbol
        {
            ConcurrentDictionary<TSymbol, byte> target = LazyInitializer.EnsureInitialized(
                ref map,
                () => new ConcurrentDictionary<TSymbol, byte>(comparer)) ?? throw new System.Diagnostics.UnreachableException("The factory never returns null.");
            if (!target.ContainsKey(symbol))
            {
                _ = target.TryAdd(symbol, 0);
            }
        }

        private static void CopyConcurrent<TSymbol>(ConcurrentDictionary<TSymbol, byte>? source, Action<TSymbol> record)
            where TSymbol : class, ISymbol
        {
            if (source is not null)
            {
                foreach (TSymbol item in source.Keys)
                {
                    record(item);
                }
            }
        }

        private static ICollection<TSymbol> Combine<TSymbol>(
            HashSet<TSymbol>? activeSolveSet,
            TSymbol[] frozen,
            ConcurrentDictionary<TSymbol, byte>? extra)
            where TSymbol : class, ISymbol
        {
            if (activeSolveSet is not null)
            {
                return activeSolveSet.Count == 0 ? Array.Empty<TSymbol>() : activeSolveSet.ToArray();
            }

            if (extra is null)
            {
                return frozen;
            }

            var combined = new List<TSymbol>(frozen.Length);
            combined.AddRange(frozen);
            combined.AddRange(extra.Keys);
            return combined;
        }
    }
}
