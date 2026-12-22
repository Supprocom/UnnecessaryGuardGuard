using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// What is known about each tracked value at one point of a method. Immutable: every change gives a new state.
    /// A key with no entry has its default fact (<see cref="FactContext.DefaultFor"/>). A state can be unreachable,
    /// which is the result of a contradiction.
    /// </summary>
    internal sealed class FactState
    {
        private readonly ImmutableDictionary<TrackedValue, ValueFact> _facts;
        private readonly ImmutableDictionary<CaptureId, TrackedValue> _aliases;
        private readonly ImmutableDictionary<TrackedValue, FactDefinition> _definitions;
        private readonly DifferenceConstraints? _constraints;
        private readonly ImmutableDictionary<PredicateKey, bool> _predicates;
        private readonly ArrayTaint _taint;

        // The keys whose facts or definitions changed since every definition was last found to narrow nothing, or null when
        // any definition may narrow something.
        private readonly ImmutableHashSet<TrackedValue>? _unsettled;

        private FactState(
            FactContext context,
            bool isBottom,
            ImmutableDictionary<TrackedValue, ValueFact> facts,
            ImmutableDictionary<CaptureId, TrackedValue> aliases,
            ImmutableDictionary<TrackedValue, FactDefinition> definitions,
            DifferenceConstraints? constraints,
            ImmutableDictionary<PredicateKey, bool> predicates,
            ArrayTaint taint,
            ImmutableHashSet<TrackedValue>? unsettled)
        {
            Context = context;
            IsBottom = isBottom;
            _facts = facts;
            _aliases = aliases;
            _definitions = definitions;
            _constraints = constraints;
            _predicates = predicates;
            _taint = taint;
            _unsettled = unsettled;
        }

        /// <summary>The method the state belongs to.</summary>
        public FactContext Context { get; }

        /// <summary>True when no execution reaches this point.</summary>
        public bool IsBottom { get; }

        /// <summary>The definitions of the tracked values that have one.</summary>
        public IEnumerable<KeyValuePair<TrackedValue, FactDefinition>> Definitions => _definitions;

        /// <summary>The current definition of <paramref name="key"/>, or null when it has none.</summary>
        public FactDefinition? DefinitionOf(TrackedValue key) => _definitions.TryGetValue(key, out FactDefinition? definition) ? definition : null;

        /// <summary>Attaches or replaces the definition of <paramref name="key"/> without changing any other fact.</summary>
        public FactState WithDefinition(TrackedValue key, FactDefinition definition)
        {
            if (IsBottom)
            {
                return this;
            }

            Context.NoteDefinition(key, definition);
            return new FactState(Context, isBottom: false, _facts, _aliases, _definitions.SetItem(key, definition), _constraints, _predicates, _taint, _unsettled?.Add(key));
        }

        /// <summary>
        /// The definitions that may narrow something, in the order <see cref="Definitions"/> gives them: every other one was
        /// found to narrow nothing, and neither its value nor anything it reads has changed since.
        /// </summary>
        public IEnumerable<KeyValuePair<TrackedValue, FactDefinition>> DefinitionsToRefine()
        {
            if (_unsettled is null)
            {
                return _definitions;
            }

            var found = new Dictionary<TrackedValue, FactDefinition>();
            foreach (TrackedValue changed in _unsettled)
            {
                if (DefinitionOf(changed) is { } own)
                {
                    found[changed] = own;
                }

                foreach (TrackedValue reader in Context.ReadersOf(changed))
                {
                    if (DefinitionOf(reader) is { } definition && definition.Reads.Contains(changed))
                    {
                        found[reader] = definition;
                    }
                }
            }

            // The map enumerates by hash code; two keys with one hash code have an order only the map knows.
            var ordered = found.OrderBy(static pair => pair.Key.GetHashCode()).ToList();
            var hashes = new HashSet<int>();
            return ordered.All(pair => hashes.Add(pair.Key.GetHashCode())) ? ordered : _definitions;
        }

        /// <summary>The same state, with every definition found to narrow nothing.</summary>
        public FactState Settled() =>
            _unsettled is { IsEmpty: true }
                ? this
                : new FactState(Context, IsBottom, _facts, _aliases, _definitions, _constraints, _predicates, _taint, ImmutableHashSet<TrackedValue>.Empty);

        /// <summary>The state at the start of a method: only declarations are known.</summary>
        public static FactState Entry(FactContext context) => Create(context, isBottom: false);

        /// <summary>The same context with no possible execution.</summary>
        public FactState AsBottom() => IsBottom ? this : Create(Context, isBottom: true);

        /// <summary>The fact of a key.</summary>
        public ValueFact Get(TrackedValue key) =>
            Lookup(_facts, key) ?? (key.Kind == TrackedKind.Element && _taint.IsDead(key.Array) ? FactTypes.TopOfExpression(key.Type) : Context.DefaultFor(key));

        /// <summary>The fact a narrowing set for the key, or null when nothing was narrowed (the key is as its declaration and the outside facts say).</summary>
        public ValueFact? NarrowedFact(TrackedValue key) => Lookup(_facts, key);

        /// <summary>The value a flow capture is a copy of, while that value has not changed.</summary>
        public TrackedValue? AliasOf(CaptureId id) => Lookup(_aliases, id);

        /// <summary>Sets the fact of a key (a narrowing). An empty fact makes the state unreachable.</summary>
        public FactState With(TrackedValue key, ValueFact fact)
        {
            if (IsBottom)
            {
                return this;
            }

            if (fact.IsEmpty)
            {
                return AsBottom();
            }

            ImmutableDictionary<TrackedValue, ValueFact> facts = fact.SameAs(Context.DefaultFor(key)) ? _facts.Remove(key) : _facts.SetItem(key, fact);
            Context.Note(key);
            return new FactState(Context, isBottom: false, facts, _aliases, _definitions, _constraints, _predicates, _taint, _unsettled?.Add(key));
        }

        /// <summary>
        /// Writes a value: forgets everything that depended on the old one (elements, constraints, aliases,
        /// definitions that read it), then sets the fact and the definition.
        /// </summary>
        public FactState Assign(TrackedValue key, ValueFact fact, FactDefinition? definition)
        {
            FactState cleared = KillOf(key);
            FactState written = cleared.With(key, fact);
            if (key.Type is IArrayTypeSymbol)
            {
                // A new array is not the one a contract or an earlier fact was about.
                written = written.TaintArray(key);
            }

            if (written.IsBottom || definition is null)
            {
                return written;
            }

            return written.WithDefinition(key, definition);
        }

        /// <summary>Forgets a value: what is left is what its declaration says, not what callers or constructors left in it.</summary>
        public FactState Kill(TrackedValue key)
        {
            FactState cleared = KillOf(key);
            ValueFact unknown = FactContext.UnknownFor(key);
            return unknown.SameAs(Context.DefaultFor(key)) ? cleared : cleared.With(key, unknown);
        }

        // KillWhere of a key and the keys built on it, which the context knows: nothing else in the state is looked at.
        private FactState KillOf(TrackedValue key)
        {
            if (IsBottom)
            {
                return this;
            }

            bool Selected(TrackedValue k) => k.Equals(key) || k.DependsOn(key);
            var selected = new List<TrackedValue> { key };
            selected.AddRange(Context.DerivedFrom(key));

            ImmutableDictionary<TrackedValue, ValueFact> facts = _facts.RemoveRange(selected);
            ImmutableDictionary<CaptureId, TrackedValue> aliases = _aliases.IsEmpty
                ? _aliases
                : _aliases.RemoveRange(_aliases.Where(pair => Selected(pair.Value) || Selected(TrackedValue.ForCapture(pair.Key, type: null))).Select(pair => pair.Key));
            ImmutableDictionary<TrackedValue, FactDefinition> definitions = _definitions;
            if (!definitions.IsEmpty)
            {
                foreach (TrackedValue candidate in selected.Concat(selected.SelectMany(Context.ReadersOf)))
                {
                    if (definitions.TryGetValue(candidate, out FactDefinition? definition) && (Selected(candidate) || definition.Reads.Any(Selected)))
                    {
                        definitions = definitions.Remove(candidate);
                    }
                }
            }

            DifferenceConstraints? constraints = _constraints;
            if (constraints is not null)
            {
                constraints = constraints.Clone();
                foreach (TrackedValue gone in selected)
                {
                    if (Context.TryIdOf(gone, out int id))
                    {
                        constraints.Remove(id);
                    }
                }

                constraints = constraints.VariableCount == 0 ? null : constraints;
            }

            ImmutableDictionary<PredicateKey, bool> predicates = _predicates.IsEmpty ? _predicates : _predicates.RemoveRange(_predicates.Keys.Where(tag => tag.ReadsAny(Selected)));
            return new FactState(Context, isBottom: false, facts, aliases, definitions, constraints, predicates, _taint, _unsettled?.Union(selected));
        }

        /// <summary>Forgets every value the predicate selects, with the constraints, aliases and definitions on them.</summary>
        public FactState KillWhere(Func<TrackedValue, bool> predicate)
        {
            if (IsBottom)
            {
                return this;
            }

            ImmutableDictionary<TrackedValue, ValueFact> facts = _facts.RemoveRange(_facts.Keys.Where(predicate));
            ImmutableDictionary<CaptureId, TrackedValue> aliases = _aliases.RemoveRange(_aliases.Where(pair => predicate(pair.Value) || predicate(TrackedValue.ForCapture(pair.Key, type: null))).Select(pair => pair.Key));
            IEnumerable<TrackedValue> staleDefinitions = _definitions
                .Where(pair => predicate(pair.Key) || pair.Value.Reads.Any(predicate))
                .Select(pair => pair.Key);
            ImmutableDictionary<TrackedValue, FactDefinition> definitions = _definitions.RemoveRange(staleDefinitions);
            DifferenceConstraints? constraints = _constraints;
            if (constraints is not null)
            {
                constraints = constraints.Clone();
                foreach (TrackedValue key in Context.KnownKeys.Where(predicate))
                {
                    constraints.Remove(Context.IdOf(key));
                }

                constraints = constraints.VariableCount == 0 ? null : constraints;
            }

            ImmutableDictionary<PredicateKey, bool> predicates = _predicates.RemoveRange(_predicates.Keys.Where(tag => tag.ReadsAny(predicate)));
            return new FactState(Context, isBottom: false, facts, aliases, definitions, constraints, predicates, _taint, unsettled: null);
        }

        /// <summary>Replaces the fact of every entry.</summary>
        public FactState MapFacts(Func<TrackedValue, ValueFact, ValueFact> map)
        {
            if (IsBottom)
            {
                return this;
            }

            ImmutableDictionary<TrackedValue, ValueFact>.Builder facts = _facts.ToBuilder();
            foreach (KeyValuePair<TrackedValue, ValueFact> pair in _facts)
            {
                ValueFact mapped = map(pair.Key, pair.Value);
                if (mapped.SameAs(Context.DefaultFor(pair.Key)))
                {
                    facts.Remove(pair.Key);
                }
                else
                {
                    facts[pair.Key] = mapped;
                }
            }

            return new FactState(Context, isBottom: false, facts.ToImmutable(), _aliases, _definitions, _constraints, _predicates, _taint, unsettled: null);
        }

        /// <summary>Records <c>x - y &lt;= c</c>. A contradiction makes the state unreachable.</summary>
        public FactState WithConstraint(TrackedValue x, TrackedValue y, long c)
        {
            if (IsBottom)
            {
                return this;
            }

            DifferenceConstraints constraints = _constraints?.Clone() ?? new DifferenceConstraints();
            constraints.Add(Context.IdOf(x), Context.IdOf(y), c);
            if (constraints.IsInfeasible)
            {
                return AsBottom();
            }

            // A new bound can tighten the bound between any two values of the store, and nothing outside it.
            return new FactState(Context, isBottom: false, _facts, _aliases, _definitions, constraints, _predicates, _taint, _unsettled?.Union(constraints.Variables.Where(static id => id != DifferenceConstraints.ZeroVariable).Select(Context.KeyOfId)));
        }

        /// <summary>What an earlier test of a pure predicate showed, while its arguments have not changed; null when unknown.</summary>
        public bool? PredicateValue(PredicateKey predicate) => _predicates.TryGetValue(predicate, out bool value) ? value : null;

        /// <summary>True when the state holds <c>x - y &lt;= c</c> for a <c>c</c> no larger than the one given.</summary>
        public bool HoldsDifferenceAtMost(TrackedValue x, TrackedValue y, long c) =>
            _constraints?.Clone().GetBound(Context.IdOf(x), Context.IdOf(y)) is { } bound && bound <= c;

        /// <summary>True when a tag the match accepts is held as true.</summary>
        public bool HasPredicate(Func<PredicateKey, bool> match) => _predicates.Any(pair => pair.Value && match(pair.Key));

        /// <summary>Records that a pure predicate gave the value for these arguments.</summary>
        public FactState WithPredicate(PredicateKey predicate, bool value) =>
            IsBottom ? this : new FactState(Context, isBottom: false, _facts, _aliases, _definitions, _constraints, _predicates.SetItem(predicate, value), _taint, unsettled: null);

        /// <summary>
        /// The array's elements can be written by code the engine does not see (a call that got the array, another name for
        /// it), so what is known about them, a contract included, no longer holds.
        /// </summary>
        public FactState TaintArray(TrackedValue array)
        {
            if (IsBottom)
            {
                return this;
            }

            FactState killed = KillWhere(k => k.Kind == TrackedKind.Element && array.Equals(k.Array));
            return new FactState(Context, isBottom: false, killed._facts, killed._aliases, killed._definitions, killed._constraints, killed._predicates, _taint.WithArray(array), unsettled: null);
        }

        /// <summary>Every tracked field array is tainted: another method may write its elements through its own reference.</summary>
        public FactState TaintFieldArrays()
        {
            if (IsBottom || _taint.Fields)
            {
                return this;
            }

            return new FactState(Context, isBottom: false, _facts, _aliases, _definitions, _constraints, _predicates, _taint.WithFields(), unsettled: null);
        }

        /// <summary>Records that a capture is a copy of a tracked value.</summary>
        public FactState WithAlias(CaptureId id, TrackedValue target)
        {
            if (IsBottom)
            {
                return this;
            }

            Context.Note(target);
            return new FactState(Context, isBottom: false, _facts, _aliases.SetItem(id, target), _definitions, _constraints, _predicates, _taint, unsettled: null);
        }

        /// <summary>What is known at a point where either state may hold.</summary>
        public FactState Join(FactState other)
        {
            if (IsBottom)
            {
                return other;
            }

            if (other.IsBottom || ReferenceEquals(this, other))
            {
                return this;
            }

            var keys = new HashSet<TrackedValue>(_facts.Keys);
            keys.UnionWith(other._facts.Keys);
            ImmutableDictionary<TrackedValue, ValueFact>.Builder facts = ImmutableDictionary.CreateBuilder<TrackedValue, ValueFact>();
            foreach (TrackedValue key in keys)
            {
                ValueFact joined = Get(key).Join(other.Get(key));
                if (!joined.SameAs(Context.DefaultFor(key)))
                {
                    facts[key] = joined;
                }
            }

            ImmutableDictionary<CaptureId, TrackedValue> aliases = _aliases.Where(pair => Lookup(other._aliases, pair.Key) is { } t && t.Equals(pair.Value)).ToImmutableDictionary();
            // A definition holds after the join when both paths hold it; when either path keeps only its non-finite part
            // (after a store that may alias its operands), only that part holds.
            ImmutableDictionary<TrackedValue, FactDefinition> definitions = _definitions
                .Where(pair => Lookup(other._definitions, pair.Key) is { } d && ReferenceEquals(d.Expression, pair.Value.Expression))
                .ToImmutableDictionary(
                    pair => pair.Key,
                    pair => Lookup(other._definitions, pair.Key) is { NonFiniteOnly: true } d && !pair.Value.NonFiniteOnly ? d : pair.Value);
            DifferenceConstraints? constraints = _constraints is not null && other._constraints is not null ? _constraints.Join(other._constraints) : null;
            ImmutableDictionary<PredicateKey, bool> predicates = _predicates
                .Where(pair => other._predicates.TryGetValue(pair.Key, out bool value) && value == pair.Value)
                .ToImmutableDictionary();
            return new FactState(Context, isBottom: false, facts.ToImmutable(), aliases, definitions, constraints?.VariableCount == 0 ? null : constraints, predicates, _taint.Join(other._taint), unsettled: null);
        }

        /// <summary>
        /// For a loop head after several visits: this state is the join of the previous state and a new one; every end
        /// of an interval that moved since <paramref name="previous"/> goes to the end of the type's range.
        /// </summary>
        public FactState Widen(FactState previous)
        {
            if (IsBottom || previous.IsBottom)
            {
                return this;
            }

            FactState widened = MapFacts((key, fact) =>
            {
                ValueFact old = previous.Get(key);
                FactTypes.TryGetRange(key.Type, out Interval typeRange);
                SmallSet set = old.Set.SameAs(fact.Set) ? fact.Set : SmallSet.Top;
                long? floor = old.NonNegativeFloor == fact.NonNegativeFloor ? fact.NonNegativeFloor : null;
                return new ValueFact(
                    fact.Nullness,
                    WidenInterval(old.Range, fact.Range, typeRange),
                    fact.Floats,
                    WidenFloatRange(old.FloatRange, fact.FloatRange),
                    set,
                    WidenInterval(old.Length, fact.Length, Interval.Range(0, int.MaxValue)),
                    floor);
            });

            bool constraintsMoved = _constraints is not null && (previous._constraints is null || !_constraints.SameAs(previous._constraints));
            return constraintsMoved
                ? new FactState(Context, isBottom: false, widened._facts, widened._aliases, widened._definitions, null, widened._predicates, widened._taint, unsettled: null)
                : widened;
        }

        /// <summary>What is known when both states hold. Constraints, aliases and definitions are this state's.</summary>
        public FactState Meet(FactState other)
        {
            if (IsBottom || other.IsBottom)
            {
                return AsBottom();
            }

            FactState result = new FactState(Context, isBottom: false, _facts, _aliases, _definitions, _constraints, _predicates, _taint.Join(other._taint), unsettled: null);
            foreach (KeyValuePair<PredicateKey, bool> tag in other._predicates)
            {
                result = result.WithPredicate(tag.Key, tag.Value);
            }

            foreach (TrackedValue key in other._facts.Keys)
            {
                result = result.With(key, result.Get(key).Meet(other.Get(key)));
            }

            return result;
        }

        /// <summary>True when both states hold the same facts, constraints, aliases and definitions.</summary>
        public bool SameAs(FactState other)
        {
            if (IsBottom || other.IsBottom)
            {
                return IsBottom && other.IsBottom;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            if (_facts.Count != other._facts.Count || _aliases.Count != other._aliases.Count || _definitions.Count != other._definitions.Count)
            {
                return false;
            }

            bool sameFacts = _facts.All(pair => Lookup(other._facts, pair.Key) is { } fact && fact.SameAs(pair.Value));
            bool sameAliases = _aliases.All(pair => Lookup(other._aliases, pair.Key) is { } target && target.Equals(pair.Value));
            bool sameDefinitions = _definitions.All(pair => Lookup(other._definitions, pair.Key) is { } d && ReferenceEquals(d.Expression, pair.Value.Expression) && d.NonFiniteOnly == pair.Value.NonFiniteOnly);
            bool samePredicates = _predicates.Count == other._predicates.Count
                && _predicates.All(pair => other._predicates.TryGetValue(pair.Key, out bool value) && value == pair.Value);
            return sameFacts && sameAliases && sameDefinitions && samePredicates && _taint.SameAs(other._taint) && SameConstraints(other);
        }

        /// <inheritdoc />
        public override string ToString() =>
            IsBottom
                ? "unreachable"
                : string.Join("; ", _facts.Select(pair => pair.Key + " = " + pair.Value))
                    + (_constraints is null ? string.Empty : " [constraints on " + _constraints.VariableCount + " values]");

        private static TValue? Lookup<TKey, TValue>(ImmutableDictionary<TKey, TValue> map, TKey key)
            where TKey : notnull
            where TValue : class =>
            map.TryGetValue(key, out TValue? value) ? value : null;

        private static FactState Create(FactContext context, bool isBottom) =>
            new(
                context,
                isBottom,
                ImmutableDictionary<TrackedValue, ValueFact>.Empty,
                ImmutableDictionary<CaptureId, TrackedValue>.Empty,
                ImmutableDictionary<TrackedValue, FactDefinition>.Empty,
                constraints: null,
                ImmutableDictionary<PredicateKey, bool>.Empty,
                ArrayTaint.Empty,
                ImmutableHashSet<TrackedValue>.Empty);

        private static Interval WidenInterval(Interval previous, Interval current, Interval bound)
        {
            if (previous.IsEmpty || current.IsEmpty)
            {
                return current;
            }

            Interval result = Interval.Top;
            long? lo = current.Lo == previous.Lo ? current.Lo : bound.Lo;
            long? hi = current.Hi == previous.Hi ? current.Hi : bound.Hi;
            if (lo is { } low)
            {
                result = result.Meet(Interval.AtLeast(low));
            }

            if (hi is { } high)
            {
                result = result.Meet(Interval.AtMost(high));
            }

            return result;
        }

        private static FloatInterval WidenFloatRange(FloatInterval previous, FloatInterval current)
        {
            if (previous.IsEmpty || current.IsEmpty)
            {
                return current;
            }

            double lo = current.Lo == previous.Lo ? current.Lo : double.NegativeInfinity;
            double hi = current.Hi == previous.Hi ? current.Hi : double.PositiveInfinity;
            return new FloatInterval(lo, hi);
        }

        private bool SameConstraints(FactState other)
        {
            if (_constraints is null || other._constraints is null)
            {
                return _constraints is null && other._constraints is null;
            }

            return _constraints.SameAs(other._constraints);
        }
    }
}
