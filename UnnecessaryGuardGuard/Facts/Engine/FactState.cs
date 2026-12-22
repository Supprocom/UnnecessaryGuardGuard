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

        /// <summary>True when no tracked value currently holds a symbolic definition.</summary>
        public bool HasNoDefinitions => _definitions.IsEmpty;

        /// <summary>True when no definition can currently narrow anything further.</summary>
        public bool HasNoUnsettledDefinitions => _definitions.IsEmpty || _unsettled is { IsEmpty: true };

        /// <summary>
        /// The definitions that may narrow something, in the order <see cref="Definitions"/> gives them: every other one was
        /// found to narrow nothing, and neither its value nor anything it reads has changed since.
        /// </summary>
        public IEnumerable<KeyValuePair<TrackedValue, FactDefinition>> DefinitionsToRefine()
        {
            if (_definitions.IsEmpty || _unsettled is { IsEmpty: true })
            {
                return Array.Empty<KeyValuePair<TrackedValue, FactDefinition>>();
            }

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

            if (found.Count == 0)
            {
                return Array.Empty<KeyValuePair<TrackedValue, FactDefinition>>();
            }

            if (found.Count == sizeof(byte))
            {
                return found;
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

            return WithPrecheckedDefault(key, fact, Context.DefaultFor(key));
        }

        /// <summary>As <see cref="With"/>, using a pre-queried <paramref name="defaultFact"/> for <paramref name="key"/>.</summary>
        internal FactState WithPrecheckedDefault(TrackedValue key, ValueFact fact, ValueFact defaultFact)
        {
            if (IsBottom)
            {
                return this;
            }

            if (fact.IsEmpty)
            {
                return AsBottom();
            }

            Context.Note(key);
            ImmutableDictionary<TrackedValue, ValueFact> facts;
            if (fact.SameAs(defaultFact))
            {
                if (!_facts.ContainsKey(key))
                {
                    return this;
                }

                facts = _facts.Remove(key);
            }
            else if (_facts.TryGetValue(key, out ValueFact? existing) && existing.SameAs(fact))
            {
                return this;
            }
            else
            {
                facts = _facts.SetItem(key, fact);
            }

            ImmutableHashSet<TrackedValue>? nextUnsettled = _definitions.IsEmpty ? _unsettled : _unsettled?.Add(key);
            return new FactState(Context, isBottom: false, facts, _aliases, _definitions, _constraints, _predicates, _taint, nextUnsettled);
        }

        /// <summary>
        /// Writes a value: forgets everything that depended on the old one (elements, constraints, aliases,
        /// definitions that read it), then sets the fact and the definition.
        /// </summary>
        public FactState Assign(TrackedValue key, ValueFact fact, FactDefinition? definition)
        {
            if (IsBottom)
            {
                return this;
            }

            if (Context.DerivedFrom(key).Count == 0)
            {
                return AssignLeafKey(key, fact, definition);
            }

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

        private FactState AssignLeafKey(TrackedValue key, ValueFact fact, FactDefinition? definition)
        {
            Context.Note(key);
            if (fact.IsEmpty)
            {
                return AsBottom();
            }

            ValueFact defaultFact = Context.DefaultFor(key);
            ImmutableDictionary<TrackedValue, ValueFact> facts;
            if (fact.SameAs(defaultFact))
            {
                facts = _facts.ContainsKey(key) ? _facts.Remove(key) : _facts;
            }
            else if (_facts.TryGetValue(key, out ValueFact? existingFact) && existingFact.SameAs(fact))
            {
                facts = _facts;
            }
            else
            {
                facts = _facts.SetItem(key, fact);
            }

            ImmutableDictionary<CaptureId, TrackedValue> aliases = _aliases.IsEmpty ? _aliases : RemoveAliasesOfSingleKey(key);
            ImmutableDictionary<TrackedValue, FactDefinition> definitions = AssignSingleKeyDefinitions(key, definition);
            DifferenceConstraints? constraints = RemoveSingleKeyConstraint(key);
            ImmutableDictionary<PredicateKey, bool> predicates = _predicates.IsEmpty
                ? _predicates
                : _predicates.RemoveRange(_predicates.Keys.Where(tag => tag.ReadsAny(k => k.Equals(key) || k.DependsOn(key))));
            ArrayTaint taint = key.Type is IArrayTypeSymbol ? _taint.WithArray(key) : _taint;
            ImmutableHashSet<TrackedValue>? unsettled = definitions.IsEmpty && _definitions.IsEmpty ? _unsettled : _unsettled?.Add(key);
            return ReferenceEquals(facts, _facts)
                && ReferenceEquals(aliases, _aliases)
                && ReferenceEquals(definitions, _definitions)
                && ReferenceEquals(constraints, _constraints)
                && ReferenceEquals(predicates, _predicates)
                && taint.SameAs(_taint)
                && ReferenceEquals(unsettled, _unsettled)
                    ? this
                    : new FactState(Context, isBottom: false, facts, aliases, definitions, constraints, predicates, taint, unsettled);
        }

        private ImmutableDictionary<CaptureId, TrackedValue> RemoveAliasesOfSingleKey(TrackedValue key)
        {
            ImmutableDictionary<CaptureId, TrackedValue>.Builder? builder = null;
            foreach (KeyValuePair<CaptureId, TrackedValue> pair in _aliases)
            {
                bool matchesCapture = key.Kind == TrackedKind.Capture && pair.Key.Equals(key.Capture);
                if (matchesCapture || pair.Value.Equals(key) || pair.Value.DependsOn(key))
                {
                    builder ??= _aliases.ToBuilder();
                    builder.Remove(pair.Key);
                }
            }

            return builder is null ? _aliases : builder.ToImmutable();
        }

        private ImmutableDictionary<TrackedValue, FactDefinition> AssignSingleKeyDefinitions(TrackedValue key, FactDefinition? definition)
        {
            ImmutableDictionary<TrackedValue, FactDefinition> definitions = _definitions;
            if (!definitions.IsEmpty)
            {
                IReadOnlyList<TrackedValue> readers = Context.ReadersOf(key);
                for (int i = 0; i < readers.Count; i++)
                {
                    TrackedValue reader = readers[i];
                    if (definitions.TryGetValue(reader, out FactDefinition? existing)
                        && (reader.Equals(key) || reader.DependsOn(key) || existing.Reads.Any(r => r.Equals(key) || r.DependsOn(key))))
                    {
                        definitions = definitions.Remove(reader);
                    }
                }
            }

            if (definition is null)
            {
                return definitions.Remove(key);
            }

            Context.NoteDefinition(key, definition);
            return definitions.TryGetValue(key, out FactDefinition? curDef) && ReferenceEquals(curDef, definition)
                ? definitions
                : definitions.SetItem(key, definition);
        }

        private DifferenceConstraints? RemoveSingleKeyConstraint(TrackedValue key)
        {
            if (_constraints is null || !Context.TryIdOf(key, out int id) || !_constraints.ContainsVariable(id))
            {
                return _constraints;
            }

            DifferenceConstraints copy = _constraints.Clone();
            copy.Remove(id);
            return copy.VariableCount == 0 ? null : copy;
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

            var selected = new HashSet<TrackedValue> { key };
            foreach (TrackedValue derived in Context.DerivedFrom(key))
            {
                selected.Add(derived);
            }

            return KillSelected(selected, resetUnsettled: false);
        }

        /// <summary>Forgets every non-local key this engine has seen except those <paramref name="preserveField"/> keeps.</summary>
        public FactState KillNonLocalKeys(Func<IFieldSymbol, bool>? preserveField)
        {
            if (IsBottom)
            {
                return this;
            }

            IReadOnlyList<TrackedValue> nonLocals = Context.NonLocalKeys;
            if (nonLocals.Count == 0)
            {
                return this;
            }

            HashSet<TrackedValue>? selected = null;
            for (int i = 0; i < nonLocals.Count; i++)
            {
                TrackedValue candidate = nonLocals[i];
                bool keep = preserveField is not null
                    && candidate is { Kind: TrackedKind.Field, Symbol: IFieldSymbol field }
                    && preserveField(field);
                if (!keep)
                {
                    selected ??= new HashSet<TrackedValue>();
                    if (selected.Add(candidate))
                    {
                        foreach (TrackedValue derived in Context.DerivedFrom(candidate))
                        {
                            selected.Add(derived);
                        }
                    }
                }
            }

            return selected is null ? this : KillSelected(selected, resetUnsettled: true);
        }

        /// <summary>Clears any narrowed mutable collection length without rebuilding or querying defaults for keys whose length is already Top or immutable.</summary>
        public FactState ForgetMutableLengths(Func<TrackedValue, bool> hasImmutableLength)
        {
            if (IsBottom || _facts.IsEmpty)
            {
                return this;
            }

            ImmutableDictionary<TrackedValue, ValueFact>.Builder? builder = null;
            foreach (KeyValuePair<TrackedValue, ValueFact> pair in _facts)
            {
                if (!pair.Value.Length.IsTop && !hasImmutableLength(pair.Key))
                {
                    builder ??= _facts.ToBuilder();
                    ValueFact mapped = pair.Value.WithLength(Interval.Top);
                    if (mapped.SameAs(Context.DefaultFor(pair.Key)))
                    {
                        builder.Remove(pair.Key);
                    }
                    else
                    {
                        builder[pair.Key] = mapped;
                    }
                }
            }

            return builder is null
                ? this
                : new FactState(Context, isBottom: false, builder.ToImmutable(), _aliases, _definitions, _constraints, _predicates, _taint, unsettled: null);
        }

        private FactState KillSelected(HashSet<TrackedValue> selected, bool resetUnsettled)
        {
            bool Selected(TrackedValue k) => selected.Contains(k) || selected.Any(k.DependsOn);
            ImmutableDictionary<TrackedValue, ValueFact> facts = RemoveSelectedFacts(selected);
            ImmutableDictionary<CaptureId, TrackedValue> aliases = _aliases.IsEmpty
                ? _aliases
                : _aliases.RemoveRange(_aliases.Where(pair => Selected(pair.Value) || Selected(TrackedValue.ForCapture(pair.Key, type: null))).Select(pair => pair.Key));
            ImmutableDictionary<TrackedValue, FactDefinition> definitions = RemoveSelectedDefinitions(selected, Selected);
            DifferenceConstraints? constraints = RemoveSelectedConstraints(selected);
            ImmutableDictionary<PredicateKey, bool> predicates = _predicates.IsEmpty
                ? _predicates
                : _predicates.RemoveRange(_predicates.Keys.Where(tag => tag.ReadsAny(Selected)));
            if (ReferenceEquals(facts, _facts)
                && ReferenceEquals(aliases, _aliases)
                && ReferenceEquals(definitions, _definitions)
                && ReferenceEquals(constraints, _constraints)
                && ReferenceEquals(predicates, _predicates))
            {
                return this;
            }

            ImmutableHashSet<TrackedValue>? unsettled = resetUnsettled ? null : _unsettled?.Union(selected);
            return new FactState(Context, isBottom: false, facts, aliases, definitions, constraints, predicates, _taint, unsettled);
        }

        private ImmutableDictionary<TrackedValue, ValueFact> RemoveSelectedFacts(HashSet<TrackedValue> selected)
        {
            if (_facts.IsEmpty)
            {
                return _facts;
            }

            ImmutableDictionary<TrackedValue, ValueFact>.Builder? builder = null;
            foreach (TrackedValue key in selected)
            {
                if (_facts.ContainsKey(key))
                {
                    builder ??= _facts.ToBuilder();
                    builder.Remove(key);
                }
            }

            return builder is null ? _facts : builder.ToImmutable();
        }

        private ImmutableDictionary<TrackedValue, FactDefinition> RemoveSelectedDefinitions(HashSet<TrackedValue> selected, Func<TrackedValue, bool> isSelected)
        {
            if (_definitions.IsEmpty)
            {
                return _definitions;
            }

            ImmutableDictionary<TrackedValue, FactDefinition> definitions = _definitions;
            foreach (TrackedValue key in selected)
            {
                if (definitions.ContainsKey(key))
                {
                    definitions = definitions.Remove(key);
                }

                foreach (TrackedValue reader in Context.ReadersOf(key))
                {
                    if (definitions.TryGetValue(reader, out FactDefinition? definition) && (isSelected(reader) || definition.Reads.Any(isSelected)))
                    {
                        definitions = definitions.Remove(reader);
                    }
                }
            }

            return definitions;
        }

        private DifferenceConstraints? RemoveSelectedConstraints(HashSet<TrackedValue> selected)
        {
            if (_constraints is null)
            {
                return null;
            }

            DifferenceConstraints? copy = null;
            foreach (TrackedValue gone in selected)
            {
                if (Context.TryIdOf(gone, out int id) && (_constraints.ContainsVariable(id)))
                {
                    copy ??= _constraints.Clone();
                    copy.Remove(id);
                }
            }

            if (copy is null)
            {
                return _constraints;
            }

            return copy.VariableCount == 0 ? null : copy;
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
            _constraints is not null
            && Context.TryIdOf(x, out int ix)
            && Context.TryIdOf(y, out int iy)
            && _constraints.ReadBound(ix, iy) is { } bound
            && bound <= c;

        /// <summary>True when at least one pure predicate or half-relation tag is held in this state.</summary>
        public bool HasPredicates => !_predicates.IsEmpty;

        /// <summary>True when a tag the match accepts is held as true.</summary>
        public bool HasPredicate(Func<PredicateKey, bool> match) => _predicates.Any(pair => pair.Value && match(pair.Key));

        /// <summary>Records that a pure predicate gave the value for these arguments.</summary>
        public FactState WithPredicate(PredicateKey predicate, bool value)
        {
            if (IsBottom)
            {
                return this;
            }

            NotePredicateKeys(predicate);
            return new FactState(Context, isBottom: false, _facts, _aliases, _definitions, _constraints, _predicates.SetItem(predicate, value), _taint, unsettled: null);
        }

        private void NotePredicateKeys(PredicateKey predicate)
        {
            _ = predicate.ReadsAny(key =>
            {
                Context.Note(key);
                return false;
            });
        }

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

            ArrayTaint taint = _taint.Join(other._taint);
            ImmutableDictionary<TrackedValue, ValueFact> facts = JoinFacts(other);
            ImmutableDictionary<CaptureId, TrackedValue> aliases = JoinAliases(other._aliases);
            ImmutableDictionary<TrackedValue, FactDefinition> definitions = JoinDefinitions(other._definitions);
            DifferenceConstraints? constraints = JoinConstraints(other._constraints);
            ImmutableDictionary<PredicateKey, bool> predicates = JoinPredicates(other._predicates);
            if (ReferenceEquals(facts, _facts)
                && ReferenceEquals(aliases, _aliases)
                && ReferenceEquals(definitions, _definitions)
                && ReferenceEquals(constraints, _constraints)
                && ReferenceEquals(predicates, _predicates)
                && taint.SameAs(_taint))
            {
                return this;
            }

            return new FactState(Context, isBottom: false, facts, aliases, definitions, constraints, predicates, taint, unsettled: null);
        }

        private ImmutableDictionary<TrackedValue, ValueFact> JoinFacts(FactState other)
        {
            if (ReferenceEquals(_facts, other._facts) && _taint.SameAs(other._taint))
            {
                return _facts;
            }

            ImmutableDictionary<TrackedValue, ValueFact>.Builder? builder = null;
            foreach (KeyValuePair<TrackedValue, ValueFact> pair in _facts)
            {
                ValueFact otherFact = other.Get(pair.Key);
                if (!pair.Value.SameAs(otherFact))
                {
                    ValueFact joined = pair.Value.Join(otherFact);
                    if (!joined.SameAs(pair.Value))
                    {
                        builder ??= _facts.ToBuilder();
                        if (joined.SameAs(Context.DefaultFor(pair.Key)))
                        {
                            builder.Remove(pair.Key);
                        }
                        else
                        {
                            builder[pair.Key] = joined;
                        }
                    }
                }
            }

            foreach (KeyValuePair<TrackedValue, ValueFact> pair in other._facts)
            {
                if (!_facts.ContainsKey(pair.Key))
                {
                    ValueFact ownDefault = pair.Key.Kind == TrackedKind.Element && _taint.IsDead(pair.Key.Array)
                        ? FactTypes.TopOfExpression(pair.Key.Type)
                        : Context.DefaultFor(pair.Key);
                    ValueFact joined = ownDefault.Join(pair.Value);
                    if (!joined.SameAs(ownDefault))
                    {
                        builder ??= _facts.ToBuilder();
                        builder[pair.Key] = joined;
                    }
                }
            }

            return builder is null ? _facts : builder.ToImmutable();
        }

        private ImmutableDictionary<CaptureId, TrackedValue> JoinAliases(ImmutableDictionary<CaptureId, TrackedValue> otherAliases)
        {
            if (ReferenceEquals(_aliases, otherAliases) || _aliases.IsEmpty)
            {
                return _aliases;
            }

            if (otherAliases.IsEmpty)
            {
                return otherAliases;
            }

            ImmutableDictionary<CaptureId, TrackedValue>.Builder? builder = null;
            foreach (KeyValuePair<CaptureId, TrackedValue> pair in _aliases)
            {
                if (!otherAliases.TryGetValue(pair.Key, out TrackedValue? otherTarget) || !otherTarget.Equals(pair.Value))
                {
                    builder ??= _aliases.ToBuilder();
                    builder.Remove(pair.Key);
                }
            }

            return builder is null ? _aliases : builder.ToImmutable();
        }

        private ImmutableDictionary<TrackedValue, FactDefinition> JoinDefinitions(ImmutableDictionary<TrackedValue, FactDefinition> otherDefinitions)
        {
            if (ReferenceEquals(_definitions, otherDefinitions) || _definitions.IsEmpty)
            {
                return _definitions;
            }

            if (otherDefinitions.IsEmpty)
            {
                return otherDefinitions;
            }

            ImmutableDictionary<TrackedValue, FactDefinition>.Builder? builder = null;
            foreach (KeyValuePair<TrackedValue, FactDefinition> pair in _definitions)
            {
                if (!otherDefinitions.TryGetValue(pair.Key, out FactDefinition? otherDef)
                    || !ReferenceEquals(otherDef.Expression, pair.Value.Expression))
                {
                    builder ??= _definitions.ToBuilder();
                    builder.Remove(pair.Key);
                }
                else if (otherDef.NonFiniteOnly && !pair.Value.NonFiniteOnly)
                {
                    builder ??= _definitions.ToBuilder();
                    builder[pair.Key] = otherDef;
                }
            }

            return builder is null ? _definitions : builder.ToImmutable();
        }

        private DifferenceConstraints? JoinConstraints(DifferenceConstraints? otherConstraints)
        {
            if (_constraints is null || otherConstraints is null)
            {
                return null;
            }

            if (ReferenceEquals(_constraints, otherConstraints))
            {
                return _constraints;
            }

            DifferenceConstraints joined = _constraints.Join(otherConstraints);
            if (joined.VariableCount == 0)
            {
                return null;
            }

            return joined.SameAs(_constraints) ? _constraints : joined;
        }

        private ImmutableDictionary<PredicateKey, bool> JoinPredicates(ImmutableDictionary<PredicateKey, bool> otherPredicates)
        {
            if (ReferenceEquals(_predicates, otherPredicates) || _predicates.IsEmpty)
            {
                return _predicates;
            }

            if (otherPredicates.IsEmpty)
            {
                return otherPredicates;
            }

            ImmutableDictionary<PredicateKey, bool>.Builder? builder = null;
            foreach (KeyValuePair<PredicateKey, bool> pair in _predicates)
            {
                if (!otherPredicates.TryGetValue(pair.Key, out bool value) || value != pair.Value)
                {
                    builder ??= _predicates.ToBuilder();
                    builder.Remove(pair.Key);
                }
            }

            return builder is null ? _predicates : builder.ToImmutable();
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
            if (ReferenceEquals(this, other))
            {
                return true;
            }

            if (IsBottom || other.IsBottom)
            {
                return IsBottom && other.IsBottom;
            }

            if (_facts.Count != other._facts.Count
                || _aliases.Count != other._aliases.Count
                || _definitions.Count != other._definitions.Count
                || _predicates.Count != other._predicates.Count
                || !_taint.SameAs(other._taint))
            {
                return false;
            }

            return SameFactsMap(other._facts)
                && SameAliasesMap(other._aliases)
                && SameDefinitionsMap(other._definitions)
                && SamePredicatesMap(other._predicates)
                && SameConstraints(other);
        }

        private bool SameFactsMap(ImmutableDictionary<TrackedValue, ValueFact> otherFacts)
        {
            if (ReferenceEquals(_facts, otherFacts))
            {
                return true;
            }

            foreach (KeyValuePair<TrackedValue, ValueFact> pair in _facts)
            {
                if (!otherFacts.TryGetValue(pair.Key, out ValueFact? fact) || !fact.SameAs(pair.Value))
                {
                    return false;
                }
            }

            return true;
        }

        private bool SameAliasesMap(ImmutableDictionary<CaptureId, TrackedValue> otherAliases)
        {
            if (ReferenceEquals(_aliases, otherAliases))
            {
                return true;
            }

            foreach (KeyValuePair<CaptureId, TrackedValue> pair in _aliases)
            {
                if (!otherAliases.TryGetValue(pair.Key, out TrackedValue? target) || !target.Equals(pair.Value))
                {
                    return false;
                }
            }

            return true;
        }

        private bool SameDefinitionsMap(ImmutableDictionary<TrackedValue, FactDefinition> otherDefinitions)
        {
            if (ReferenceEquals(_definitions, otherDefinitions))
            {
                return true;
            }

            foreach (KeyValuePair<TrackedValue, FactDefinition> pair in _definitions)
            {
                if (!otherDefinitions.TryGetValue(pair.Key, out FactDefinition? def)
                    || !ReferenceEquals(def.Expression, pair.Value.Expression)
                    || def.NonFiniteOnly != pair.Value.NonFiniteOnly)
                {
                    return false;
                }
            }

            return true;
        }

        private bool SamePredicatesMap(ImmutableDictionary<PredicateKey, bool> otherPredicates)
        {
            if (ReferenceEquals(_predicates, otherPredicates))
            {
                return true;
            }

            foreach (KeyValuePair<PredicateKey, bool> pair in _predicates)
            {
                if (!otherPredicates.TryGetValue(pair.Key, out bool value) || value != pair.Value)
                {
                    return false;
                }
            }

            return true;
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
            if (ReferenceEquals(_constraints, other._constraints))
            {
                return true;
            }

            if (_constraints is null || other._constraints is null)
            {
                return false;
            }

            return _constraints.SameAs(other._constraints);
        }
    }
}
