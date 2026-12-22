using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// The outside symbol queries a helper call forwarded to its backing facts while computing its return fact,
    /// with the answers those queries gave, so a cached return fact can be reused whenever the backing facts still match.
    /// </summary>
    internal sealed class PureCallReceipt
    {
        public static PureCallReceipt Empty { get; } = new(
            ImmutableArray<(ISymbol, ValueFact, DialCuts)>.Empty,
            ImmutableArray<(IMethodSymbol, bool, DialCuts)>.Empty,
            ImmutableArray<(IFieldSymbol, bool)>.Empty);

        public PureCallReceipt(
            ImmutableArray<(ISymbol Symbol, ValueFact Fact, DialCuts Cuts)> facts,
            ImmutableArray<(IMethodSymbol Method, bool IsPure, DialCuts Cuts)> pure,
            ImmutableArray<(IFieldSymbol Field, bool IsShared)> sharedFields)
        {
            Facts = facts;
            Pure = pure;
            SharedFields = sharedFields;
        }

        public ImmutableArray<(ISymbol Symbol, ValueFact Fact, DialCuts Cuts)> Facts { get; }

        public ImmutableArray<(IMethodSymbol Method, bool IsPure, DialCuts Cuts)> Pure { get; }

        public ImmutableArray<(IFieldSymbol Field, bool IsShared)> SharedFields { get; }

        public bool IsEmpty => Facts.IsEmpty && Pure.IsEmpty && SharedFields.IsEmpty;

        internal sealed class Builder
        {
            private HashSet<ISymbol>? _seenFacts;
            private List<(ISymbol Symbol, ValueFact Fact, DialCuts Cuts)>? _facts;
            private HashSet<IMethodSymbol>? _seenPure;
            private List<(IMethodSymbol Method, bool IsPure, DialCuts Cuts)>? _pure;
            private HashSet<IFieldSymbol>? _seenShared;
            private List<(IFieldSymbol Field, bool IsShared)>? _shared;

            public bool Uncacheable { get; set; }

            public void RecordFact(ISymbol symbol, ValueFact fact, DialCuts cuts)
            {
                if (Uncacheable)
                {
                    return;
                }

                ISymbol key = symbol.OriginalDefinition;
                if ((_seenFacts ??= new HashSet<ISymbol>(SymbolEqualityComparer.Default)).Add(key))
                {
                    (_facts ??= new List<(ISymbol, ValueFact, DialCuts)>()).Add((key, fact, cuts));
                }
            }

            public void RecordPure(IMethodSymbol method, bool isPure, DialCuts cuts)
            {
                if (Uncacheable)
                {
                    return;
                }

                IMethodSymbol key = method.OriginalDefinition;
                if ((_seenPure ??= new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)).Add(key))
                {
                    (_pure ??= new List<(IMethodSymbol, bool, DialCuts)>()).Add((key, isPure, cuts));
                }
            }

            public void RecordShared(IFieldSymbol field, bool isShared)
            {
                if (Uncacheable)
                {
                    return;
                }

                IFieldSymbol key = field.OriginalDefinition;
                if ((_seenShared ??= new HashSet<IFieldSymbol>(SymbolEqualityComparer.Default)).Add(key))
                {
                    (_shared ??= new List<(IFieldSymbol, bool)>()).Add((key, isShared));
                }
            }

            public void Merge(PureCallReceipt child)
            {
                if (Uncacheable || child.IsEmpty)
                {
                    return;
                }

                for (int i = 0; i < child.Facts.Length; i++)
                {
                    (ISymbol symbol, ValueFact fact, DialCuts cuts) = child.Facts[i];
                    RecordFact(symbol, fact, cuts);
                }

                for (int i = 0; i < child.Pure.Length; i++)
                {
                    (IMethodSymbol method, bool isPure, DialCuts cuts) = child.Pure[i];
                    RecordPure(method, isPure, cuts);
                }

                for (int i = 0; i < child.SharedFields.Length; i++)
                {
                    (IFieldSymbol field, bool isShared) = child.SharedFields[i];
                    RecordShared(field, isShared);
                }
            }

            public PureCallReceipt Build()
            {
                if (_facts is null && _pure is null && _shared is null)
                {
                    return Empty;
                }

                return new PureCallReceipt(
                    _facts is null ? ImmutableArray<(ISymbol, ValueFact, DialCuts)>.Empty : _facts.ToImmutableArray(),
                    _pure is null ? ImmutableArray<(IMethodSymbol, bool, DialCuts)>.Empty : _pure.ToImmutableArray(),
                    _shared is null ? ImmutableArray<(IFieldSymbol, bool)>.Empty : _shared.ToImmutableArray());
            }
        }
    }
}
