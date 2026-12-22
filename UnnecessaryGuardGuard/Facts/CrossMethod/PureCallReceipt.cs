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
            ImmutableArray<(IFieldSymbol, bool)>.Empty,
            ImmutableArray<(IParameterSymbol, IPropertySymbol, ValueFact)>.Empty);

        public PureCallReceipt(
            ImmutableArray<(ISymbol Symbol, ValueFact Fact, DialCuts Cuts)> facts,
            ImmutableArray<(IMethodSymbol Method, bool IsPure, DialCuts Cuts)> pure,
            ImmutableArray<(IFieldSymbol Field, bool IsShared)> sharedFields,
            ImmutableArray<(IParameterSymbol Parameter, IPropertySymbol Member, ValueFact Fact)> memberFacts)
        {
            Facts = facts;
            Pure = pure;
            SharedFields = sharedFields;
            MemberFacts = memberFacts;
        }

        public ImmutableArray<(ISymbol Symbol, ValueFact Fact, DialCuts Cuts)> Facts { get; }

        public ImmutableArray<(IMethodSymbol Method, bool IsPure, DialCuts Cuts)> Pure { get; }

        public ImmutableArray<(IFieldSymbol Field, bool IsShared)> SharedFields { get; }

        public ImmutableArray<(IParameterSymbol Parameter, IPropertySymbol Member, ValueFact Fact)> MemberFacts { get; }

        public bool IsEmpty => Facts.IsEmpty && Pure.IsEmpty && SharedFields.IsEmpty && MemberFacts.IsEmpty;

        /// <summary>True when both ask the same questions, in the same order, and expect the same answers.</summary>
        public bool SameAs(PureCallReceipt other) =>
            ReferenceEquals(this, other)
            || (Facts.Length == other.Facts.Length
                && Pure.Length == other.Pure.Length
                && SharedFields.Length == other.SharedFields.Length
                && MemberFacts.Length == other.MemberFacts.Length
                && SameFacts(other)
                && SamePure(other)
                && SameShared(other)
                && SameMembers(other));

        private bool SameFacts(PureCallReceipt other)
        {
            for (int i = 0; i < Facts.Length; i++)
            {
                if (!SymbolEqualityComparer.Default.Equals(Facts[i].Symbol, other.Facts[i].Symbol)
                    || !Facts[i].Fact.SameAs(other.Facts[i].Fact)
                    || Facts[i].Cuts != other.Facts[i].Cuts)
                {
                    return false;
                }
            }

            return true;
        }

        private bool SamePure(PureCallReceipt other)
        {
            for (int i = 0; i < Pure.Length; i++)
            {
                if (!SymbolEqualityComparer.Default.Equals(Pure[i].Method, other.Pure[i].Method)
                    || Pure[i].IsPure != other.Pure[i].IsPure
                    || Pure[i].Cuts != other.Pure[i].Cuts)
                {
                    return false;
                }
            }

            return true;
        }

        private bool SameShared(PureCallReceipt other)
        {
            for (int i = 0; i < SharedFields.Length; i++)
            {
                if (!SymbolEqualityComparer.Default.Equals(SharedFields[i].Field, other.SharedFields[i].Field)
                    || SharedFields[i].IsShared != other.SharedFields[i].IsShared)
                {
                    return false;
                }
            }

            return true;
        }

        private bool SameMembers(PureCallReceipt other)
        {
            for (int i = 0; i < MemberFacts.Length; i++)
            {
                if (!SymbolEqualityComparer.Default.Equals(MemberFacts[i].Parameter, other.MemberFacts[i].Parameter)
                    || !SymbolEqualityComparer.Default.Equals(MemberFacts[i].Member, other.MemberFacts[i].Member)
                    || !MemberFacts[i].Fact.SameAs(other.MemberFacts[i].Fact))
                {
                    return false;
                }
            }

            return true;
        }

        internal sealed class Builder
        {
            private HashSet<ISymbol>? _seenFacts;
            private List<(ISymbol Symbol, ValueFact Fact, DialCuts Cuts)>? _facts;
            private HashSet<IMethodSymbol>? _seenPure;
            private List<(IMethodSymbol Method, bool IsPure, DialCuts Cuts)>? _pure;
            private HashSet<IFieldSymbol>? _seenShared;
            private List<(IFieldSymbol Field, bool IsShared)>? _shared;
            private HashSet<(ISymbol Parameter, ISymbol Member)>? _seenMembers;
            private List<(IParameterSymbol Parameter, IPropertySymbol Member, ValueFact Fact)>? _members;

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

            public void RecordMemberFact(IParameterSymbol parameter, IPropertySymbol member, ValueFact fact)
            {
                if (Uncacheable)
                {
                    return;
                }

                IParameterSymbol paramKey = parameter.OriginalDefinition;
                IPropertySymbol memberKey = member.OriginalDefinition;
                if ((_seenMembers ??= new HashSet<(ISymbol, ISymbol)>(CompilationFacts.MemberFactKeyComparer.Instance)).Add((paramKey, memberKey)))
                {
                    (_members ??= new List<(IParameterSymbol, IPropertySymbol, ValueFact)>()).Add((paramKey, memberKey, fact));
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

                for (int i = 0; i < child.MemberFacts.Length; i++)
                {
                    (IParameterSymbol parameter, IPropertySymbol member, ValueFact fact) = child.MemberFacts[i];
                    RecordMemberFact(parameter, member, fact);
                }
            }

            public PureCallReceipt Build()
            {
                if (_facts is null && _pure is null && _shared is null && _members is null)
                {
                    return Empty;
                }

                return new PureCallReceipt(
                    _facts is null ? ImmutableArray<(ISymbol, ValueFact, DialCuts)>.Empty : _facts.ToImmutableArray(),
                    _pure is null ? ImmutableArray<(IMethodSymbol, bool, DialCuts)>.Empty : _pure.ToImmutableArray(),
                    _shared is null ? ImmutableArray<(IFieldSymbol, bool)>.Empty : _shared.ToImmutableArray(),
                    _members is null ? ImmutableArray<(IParameterSymbol, IPropertySymbol, ValueFact)>.Empty : _members.ToImmutableArray());
            }
        }
    }
}
