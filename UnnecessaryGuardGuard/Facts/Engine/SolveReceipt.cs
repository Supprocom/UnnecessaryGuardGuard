using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// Records every outside query a <see cref="MethodFacts"/> dataflow solve makes, normalized to the effective fact the engine
    /// consumes, so a solved body can be reused across modes, requests and wrappers whenever those queries still match.
    /// </summary>
    internal sealed class SolveReceipt
    {
        [ThreadStatic]
        private static Builder? _current;

        public static SolveReceipt Empty { get; } = new(
            ImmutableArray<(ISymbol, ValueFact, DialCuts)>.Empty,
            ImmutableArray<(IMethodSymbol, bool, DialCuts)>.Empty,
            ImmutableArray<(IFieldSymbol, bool)>.Empty,
            ImmutableArray<(IParameterSymbol, IPropertySymbol, ValueFact)>.Empty,
            ImmutableArray<(IMethodSymbol, ImmutableArray<ValueFact>, ValueFact?)>.Empty,
            ImmutableArray<(IMethodSymbol, ImmutableArray<ValueFact>, ImmutableDictionary<int, ValueFact>?)>.Empty,
            ImmutableArray<(IMethodSymbol, ImmutableArray<SyntaxNode>)>.Empty,
            ImmutableArray<IMethodSymbol>.Empty,
            ImmutableArray<(Query Kind, int Index)>.Empty);

        public SolveReceipt(
            ImmutableArray<(ISymbol Symbol, ValueFact EffectiveFact, DialCuts Cuts)> facts,
            ImmutableArray<(IMethodSymbol Method, bool IsPure, DialCuts Cuts)> pure,
            ImmutableArray<(IFieldSymbol Field, bool IsShared)> sharedFields,
            ImmutableArray<(IParameterSymbol Parameter, IPropertySymbol Member, ValueFact EffectiveFact)> memberFacts,
            ImmutableArray<(IMethodSymbol Method, ImmutableArray<ValueFact> Arguments, ValueFact? Returned)> calls,
            ImmutableArray<(IMethodSymbol Method, ImmutableArray<ValueFact> Arguments, ImmutableDictionary<int, ValueFact>? OutFacts)> outCalls,
            ImmutableArray<(IMethodSymbol Method, ImmutableArray<SyntaxNode> Conditions)> throwHelpers,
            ImmutableArray<IMethodSymbol> validatorsWithoutFacts,
            ImmutableArray<(Query Kind, int Index)> order)
        {
            Facts = facts;
            Pure = pure;
            SharedFields = sharedFields;
            MemberFacts = memberFacts;
            Calls = calls;
            OutCalls = outCalls;
            ThrowHelpers = throwHelpers;
            Order = order;
            ValidatorsWithoutFacts = validatorsWithoutFacts;
        }

        /// <summary>Which of the lists below a query is kept in.</summary>
        internal enum Query
        {
            Fact,
            Pure,
            Shared,
            Member,
            Call,
            OutCall,
            ThrowHelper,
            Validator,
        }

        /// <summary>Every query kept, in the order the solve first asked it: the list it is in and its place there.</summary>
        public ImmutableArray<(Query Kind, int Index)> Order { get; }

        public static Builder? Current => _current;

        public ImmutableArray<(ISymbol Symbol, ValueFact EffectiveFact, DialCuts Cuts)> Facts { get; }

        public ImmutableArray<(IMethodSymbol Method, bool IsPure, DialCuts Cuts)> Pure { get; }

        public ImmutableArray<(IFieldSymbol Field, bool IsShared)> SharedFields { get; }

        public ImmutableArray<(IParameterSymbol Parameter, IPropertySymbol Member, ValueFact EffectiveFact)> MemberFacts { get; }

        public ImmutableArray<(IMethodSymbol Method, ImmutableArray<ValueFact> Arguments, ValueFact? Returned)> Calls { get; }

        public ImmutableArray<(IMethodSymbol Method, ImmutableArray<ValueFact> Arguments, ImmutableDictionary<int, ValueFact>? OutFacts)> OutCalls { get; }

        /// <summary>Each method asked for as a throw helper, with the conditions it answered; none when it is not a helper.</summary>
        public ImmutableArray<(IMethodSymbol Method, ImmutableArray<SyntaxNode> Conditions)> ThrowHelpers { get; }

        /// <summary>Each method asked for its validator post facts that answered none. A solve that was given some is not kept.</summary>
        public ImmutableArray<IMethodSymbol> ValidatorsWithoutFacts { get; }

        public bool IsEmpty =>
            Facts.IsEmpty
            && Pure.IsEmpty
            && SharedFields.IsEmpty
            && MemberFacts.IsEmpty
            && Calls.IsEmpty
            && OutCalls.IsEmpty
            && ThrowHelpers.IsEmpty
            && ValidatorsWithoutFacts.IsEmpty;

        public bool IsLocalOnly =>
            Facts.IsEmpty
            && Pure.IsEmpty
            && MemberFacts.IsEmpty
            && Calls.IsEmpty
            && OutCalls.IsEmpty
            && ValidatorsWithoutFacts.IsEmpty;

        /// <summary>A helper's answer as it is kept: the conditions that fire, which the removed checks can take away.</summary>
        public static ImmutableArray<SyntaxNode> ConditionsOf(ThrowHelperSummary? helper) =>
            helper is null ? ImmutableArray<SyntaxNode>.Empty : ImmutableArray.CreateRange(helper.Conditions, static condition => condition.Syntax);

        /// <summary>True when <paramref name="helper"/> answers the kept conditions.</summary>
        public static bool SameConditions(ImmutableArray<SyntaxNode> kept, ThrowHelperSummary? helper)
        {
            ImmutableArray<SyntaxNode> now = ConditionsOf(helper);
            if (kept.Length != now.Length)
            {
                return false;
            }

            for (int i = 0; i < kept.Length; i++)
            {
                if (!ReferenceEquals(kept[i], now[i]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// True when both solves were asked the same and told the same. Solves that get the same answers ask in the same order, so the
        /// lists are compared place by place.
        /// </summary>
        public bool SameAnswers(SolveReceipt other)
        {
            SymbolEqualityComparer symbols = SymbolEqualityComparer.Default;
            return Same(Facts, other.Facts, (a, b) => symbols.Equals(a.Symbol, b.Symbol) && a.EffectiveFact.SameAs(b.EffectiveFact) && a.Cuts == b.Cuts)
                && Same(Pure, other.Pure, (a, b) => symbols.Equals(a.Method, b.Method) && a.IsPure == b.IsPure && a.Cuts == b.Cuts)
                && Same(SharedFields, other.SharedFields, (a, b) => symbols.Equals(a.Field, b.Field) && a.IsShared == b.IsShared)
                && Same(MemberFacts, other.MemberFacts, (a, b) => symbols.Equals(a.Parameter, b.Parameter) && symbols.Equals(a.Member, b.Member) && a.EffectiveFact.SameAs(b.EffectiveFact))
                && Same(Calls, other.Calls, (a, b) => symbols.Equals(a.Method, b.Method) && SameArguments(a.Arguments, b.Arguments) && SameNullableFact(a.Returned, b.Returned))
                && Same(OutCalls, other.OutCalls, (a, b) => symbols.Equals(a.Method, b.Method) && SameArguments(a.Arguments, b.Arguments) && SameOutFacts(a.OutFacts, b.OutFacts))
                && Same(ThrowHelpers, other.ThrowHelpers, (a, b) => symbols.Equals(a.Method, b.Method) && a.Conditions.SequenceEqual(b.Conditions))
                && Same(ValidatorsWithoutFacts, other.ValidatorsWithoutFacts, (a, b) => symbols.Equals(a, b));
        }

        private static bool Same<T>(ImmutableArray<T> first, ImmutableArray<T> second, Func<T, T, bool> same)
        {
            if (first.Length != second.Length)
            {
                return false;
            }

            for (int i = 0; i < first.Length; i++)
            {
                if (!same(first[i], second[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public static Scope Enter(Builder? builder)
        {
            Builder? previous = _current;
            _current = builder;
            return new Scope(previous);
        }

        public static Scope Suspend() => Enter(null);

        public static void NoteUncacheable()
        {
            if (_current is { } active)
            {
                active.Uncacheable = true;
            }
        }

        public static ValueFact EffectiveFactOf(ISymbol symbol, ValueFact raw)
        {
            ITypeSymbol? type = symbol switch
            {
                IParameterSymbol parameter => parameter.Type,
                IFieldSymbol field => field.Type,
                IPropertySymbol property => property.Type,
                IMethodSymbol method => method.ReturnType,
                _ => null,
            };
            return type is null ? raw : FactTypes.TopOf(type).Meet(raw);
        }

        public static bool SameArguments(ImmutableArray<ValueFact> first, ImmutableArray<ValueFact> second)
        {
            if (first.Length != second.Length)
            {
                return false;
            }

            for (int i = 0; i < first.Length; i++)
            {
                if (!first[i].SameAs(second[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool SameNullableFact(ValueFact? first, ValueFact? second) =>
            first is null ? second is null : second is not null && first.SameAs(second);

        public static bool SameOutFacts(ImmutableDictionary<int, ValueFact>? first, ImmutableDictionary<int, ValueFact>? second)
        {
            if (ReferenceEquals(first, second))
            {
                return true;
            }

            if (first is null || second is null || first.Count != second.Count)
            {
                return false;
            }

            foreach (KeyValuePair<int, ValueFact> pair in first)
            {
                if (!second.TryGetValue(pair.Key, out ValueFact? other) || !pair.Value.SameAs(other))
                {
                    return false;
                }
            }

            return true;
        }

        internal readonly struct Scope : IDisposable
        {
            private readonly Builder? _previous;

            public Scope(Builder? previous) => _previous = previous;

            public void Dispose() => _current = _previous;
        }

        internal sealed class Builder
        {
            private HashSet<ISymbol>? _seenFacts;
            private List<(ISymbol Symbol, ValueFact EffectiveFact, DialCuts Cuts)>? _facts;
            private HashSet<IMethodSymbol>? _seenPure;
            private List<(IMethodSymbol Method, bool IsPure, DialCuts Cuts)>? _pure;
            private HashSet<IFieldSymbol>? _seenShared;
            private List<(IFieldSymbol Field, bool IsShared)>? _shared;
            private HashSet<(ISymbol Parameter, ISymbol Member)>? _seenMembers;
            private List<(IParameterSymbol Parameter, IPropertySymbol Member, ValueFact EffectiveFact)>? _members;
            private List<(IMethodSymbol Method, ImmutableArray<ValueFact> Arguments, ValueFact? Returned)>? _calls;
            private List<(IMethodSymbol Method, ImmutableArray<ValueFact> Arguments, ImmutableDictionary<int, ValueFact>? OutFacts)>? _outCalls;
            private HashSet<IMethodSymbol>? _seenHelpers;
            private List<(IMethodSymbol Method, ImmutableArray<SyntaxNode> Conditions)>? _helpers;

            private HashSet<IMethodSymbol>? _seenValidators;
            private List<IMethodSymbol>? _validators;

            private List<(Query Kind, int Index)>? _order;

            public bool Uncacheable { get; set; }

            // Called right after the query was added to its list, so its place is the last one there.
            private void Keep(Query kind, int count) => (_order ??= new List<(Query, int)>()).Add((kind, count - 1));

            public void RecordFact(ISymbol symbol, ValueFact rawFact, DialCuts cuts)
            {
                if (Uncacheable)
                {
                    return;
                }

                ISymbol key = symbol.OriginalDefinition;
                if ((_seenFacts ??= new HashSet<ISymbol>(SymbolEqualityComparer.Default)).Add(key))
                {
                    (_facts ??= new List<(ISymbol, ValueFact, DialCuts)>()).Add((key, EffectiveFactOf(key, rawFact), cuts));
                    Keep(Query.Fact, _facts.Count);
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
                    Keep(Query.Pure, _pure.Count);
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
                    Keep(Query.Shared, _shared.Count);
                }
            }

            public void RecordMemberFact(IParameterSymbol parameter, IPropertySymbol member, ValueFact rawFact)
            {
                if (Uncacheable)
                {
                    return;
                }

                IParameterSymbol paramKey = parameter.OriginalDefinition;
                IPropertySymbol memberKey = member.OriginalDefinition;
                if ((_seenMembers ??= new HashSet<(ISymbol, ISymbol)>(CompilationFacts.MemberFactKeyComparer.Instance)).Add((paramKey, memberKey)))
                {
                    (_members ??= new List<(IParameterSymbol, IPropertySymbol, ValueFact)>()).Add((paramKey, memberKey, EffectiveFactOf(memberKey, rawFact)));
                    Keep(Query.Member, _members.Count);
                }
            }

            public void RecordCall(IMethodSymbol definition, ImmutableArray<ValueFact> arguments, ValueFact? returned)
            {
                if (Uncacheable)
                {
                    return;
                }

                List<(IMethodSymbol Method, ImmutableArray<ValueFact> Arguments, ValueFact? Returned)> list =
                    _calls ??= new List<(IMethodSymbol, ImmutableArray<ValueFact>, ValueFact?)>();
                for (int i = 0; i < list.Count; i++)
                {
                    if (SymbolEqualityComparer.Default.Equals(list[i].Method, definition) && SameArguments(list[i].Arguments, arguments))
                    {
                        return;
                    }
                }

                list.Add((definition, arguments, returned));
                Keep(Query.Call, list.Count);
            }

            public void RecordOutCall(IMethodSymbol definition, ImmutableArray<ValueFact> arguments, ImmutableDictionary<int, ValueFact>? outFacts)
            {
                if (Uncacheable)
                {
                    return;
                }

                List<(IMethodSymbol Method, ImmutableArray<ValueFact> Arguments, ImmutableDictionary<int, ValueFact>? OutFacts)> list =
                    _outCalls ??= new List<(IMethodSymbol, ImmutableArray<ValueFact>, ImmutableDictionary<int, ValueFact>?)>();
                for (int i = 0; i < list.Count; i++)
                {
                    if (SymbolEqualityComparer.Default.Equals(list[i].Method, definition) && SameArguments(list[i].Arguments, arguments))
                    {
                        return;
                    }
                }

                list.Add((definition, arguments, outFacts));
                Keep(Query.OutCall, list.Count);
            }

            public void RecordThrowHelper(IMethodSymbol method, ThrowHelperSummary? answer)
            {
                if (Uncacheable)
                {
                    return;
                }

                IMethodSymbol key = method.OriginalDefinition;
                if ((_seenHelpers ??= new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)).Add(key))
                {
                    (_helpers ??= new List<(IMethodSymbol, ImmutableArray<SyntaxNode>)>()).Add((key, ConditionsOf(answer)));
                    Keep(Query.ThrowHelper, _helpers.Count);
                }
            }

            public void RecordNoValidatorFacts(IMethodSymbol method)
            {
                if (Uncacheable)
                {
                    return;
                }

                IMethodSymbol key = method.OriginalDefinition;
                if ((_seenValidators ??= new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)).Add(key))
                {
                    (_validators ??= new List<IMethodSymbol>()).Add(key);
                    Keep(Query.Validator, _validators.Count);
                }
            }

            public SolveReceipt Build()
            {
                if (_facts is null
                    && _pure is null
                    && _shared is null
                    && _members is null
                    && _calls is null
                    && _outCalls is null
                    && _helpers is null
                    && _validators is null)
                {
                    return Empty;
                }

                return new SolveReceipt(
                    _facts is null ? ImmutableArray<(ISymbol, ValueFact, DialCuts)>.Empty : _facts.ToImmutableArray(),
                    _pure is null ? ImmutableArray<(IMethodSymbol, bool, DialCuts)>.Empty : _pure.ToImmutableArray(),
                    _shared is null ? ImmutableArray<(IFieldSymbol, bool)>.Empty : _shared.ToImmutableArray(),
                    _members is null ? ImmutableArray<(IParameterSymbol, IPropertySymbol, ValueFact)>.Empty : _members.ToImmutableArray(),
                    _calls is null ? ImmutableArray<(IMethodSymbol, ImmutableArray<ValueFact>, ValueFact?)>.Empty : _calls.ToImmutableArray(),
                    _outCalls is null ? ImmutableArray<(IMethodSymbol, ImmutableArray<ValueFact>, ImmutableDictionary<int, ValueFact>?)>.Empty : _outCalls.ToImmutableArray(),
                    _helpers is null ? ImmutableArray<(IMethodSymbol, ImmutableArray<SyntaxNode>)>.Empty : _helpers.ToImmutableArray(),
                    _validators is null ? ImmutableArray<IMethodSymbol>.Empty : _validators.ToImmutableArray(),
                    _order is null ? ImmutableArray<(Query, int)>.Empty : _order.ToImmutableArray());
            }
        }
    }
}
