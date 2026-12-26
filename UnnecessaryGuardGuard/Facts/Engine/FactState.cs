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
        private readonly FactMap<ValueFact> _facts;
        private readonly ImmutableDictionary<CaptureId, TrackedValue> _aliases;
        private readonly FactMap<FactDefinition> _definitions;
        private readonly DifferenceConstraints? _constraints;
        private readonly ImmutableDictionary<PredicateKey, bool> _predicates;
        private readonly ArrayTaint _taint;

        // The keys whose facts or definitions changed since every definition was last found to narrow nothing, or null when
        // any definition may narrow something.
        private readonly ImmutableHashSet<TrackedValue>? _unsettled;

        private FactState(
            FactContext context,
            bool isBottom,
            FactMap<ValueFact> facts,
            ImmutableDictionary<CaptureId, TrackedValue> aliases,
            FactMap<FactDefinition> definitions,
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

        /// <summary>This state bound to <paramref name="context"/>, sharing all underlying immutable fact and constraint tables.</summary>
        internal FactState WithContext(FactContext context) =>
            ReferenceEquals(Context, context)
                ? this
                : new FactState(context, IsBottom, _facts, _aliases, _definitions, _constraints, _predicates, _taint, _unsettled);

        /// <summary>True when no execution reaches this point.</summary>
        public bool IsBottom { get; }

        /// <summary>The definitions of the tracked values that have one.</summary>
        public IEnumerable<KeyValuePair<TrackedValue, FactDefinition>> Definitions => _definitions;

        internal FactMap<FactDefinition> DefinitionMap => _definitions;

        internal ImmutableHashSet<TrackedValue>? UnsettledKeys => _unsettled;

        /// <summary>The current definition of <paramref name="key"/>, or null when it has none.</summary>
        public FactDefinition? DefinitionOf(TrackedValue key) => _definitions.Lookup(Context.SlotOf(key));

        /// <summary>Attaches or replaces the definition of <paramref name="key"/> without changing any other fact.</summary>
        public FactState WithDefinition(TrackedValue key, FactDefinition definition)
        {
            if (IsBottom)
            {
                return this;
            }

            Context.NoteDefinition(key, definition);
            return new FactState(Context, isBottom: false, _facts, _aliases, _definitions.SetItem(Context.SlotOf(key), key, definition), _constraints, _predicates, _taint, _unsettled?.Add(key));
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

            if (found.Count == 1)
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
            _facts.Lookup(Context.SlotOf(key)) ?? UnnarrowedFact(key);

        private ValueFact UnnarrowedFact(TrackedValue key) =>
            key.Kind == TrackedKind.Element && _taint.IsDead(key.Array)
                ? FactTypes.TopOfExpression(key.Type)
                : Declared(key, _taint.Lengths);

        // The default fact of a key once calls have run: the length of a collection that can change was true only until then.
        private ValueFact Declared(TrackedValue key, bool lengthsForgotten)
        {
            ValueFact fact = Context.DefaultFor(key);
            return lengthsForgotten && !FactTransfer.HasImmutableLength(key.Type, Context.Compilation) ? WithoutLength(fact) : fact;
        }

        /// <summary>The fact with nothing known of its length.</summary>
        internal static ValueFact WithoutLength(ValueFact fact) =>
            fact.Length.Lo is > 0 || fact.Length.Hi.HasValue ? fact.WithLength(Interval.Top) : fact;

        /// <summary>The fact a narrowing set for the key, or null when nothing was narrowed (the key is as its declaration and the outside facts say).</summary>
        public ValueFact? NarrowedFact(TrackedValue key) => _facts.Lookup(Context.SlotOf(key));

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

            return WithPrecheckedDefault(key, fact, Declared(key, _taint.Lengths));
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
            int slot = Context.SlotOf(key);
            FactMap<ValueFact> facts;
            if (fact.SameAs(defaultFact))
            {
                if (!_facts.ContainsSlot(slot))
                {
                    return this;
                }

                facts = _facts.Remove(slot);
            }
            else if (_facts.Lookup(slot) is { } existing && existing.SameAs(fact))
            {
                return this;
            }
            else
            {
                facts = _facts.SetItem(slot, key, fact);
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

            int slot = Context.SlotOf(key);
            ValueFact defaultFact = Declared(key, _taint.Lengths);
            FactMap<ValueFact> facts;
            if (fact.SameAs(defaultFact))
            {
                facts = _facts.Remove(slot);
            }
            else if (_facts.Lookup(slot) is { } existingFact && existingFact.SameAs(fact))
            {
                facts = _facts;
            }
            else
            {
                facts = _facts.SetItem(slot, key, fact);
            }

            ImmutableDictionary<CaptureId, TrackedValue> aliases = _aliases.IsEmpty ? _aliases : RemoveAliasesOfSingleKey(key);
            FactMap<FactDefinition> definitions = AssignSingleKeyDefinitions(slot, key, definition);
            DifferenceConstraints? constraints = RemoveSingleKeyConstraint(key);
            ImmutableDictionary<PredicateKey, bool> predicates = _predicates.IsEmpty
                ? _predicates
                : RemovePredicatesMatching(k => k.Equals(key) || k.DependsOn(key));
            ArrayTaint taint = key.Type is IArrayTypeSymbol ? _taint.WithArray(key) : _taint;
            ImmutableHashSet<TrackedValue>? unsettled = definitions.IsEmpty && _definitions.IsEmpty ? _unsettled : _unsettled?.Add(key);
            return facts.SameBackingAs(_facts)
                && ReferenceEquals(aliases, _aliases)
                && definitions.SameBackingAs(_definitions)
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

        private FactMap<FactDefinition> AssignSingleKeyDefinitions(int slot, TrackedValue key, FactDefinition? definition)
        {
            FactMap<FactDefinition> definitions = _definitions;
            HashSet<int>? removedSlots = null;
            if (!definitions.IsEmpty)
            {
                IReadOnlyList<TrackedValue> readers = Context.ReadersOf(key);
                for (int i = 0; i < readers.Count; i++)
                {
                    TrackedValue reader = readers[i];
                    if (Context.TryIdOf(reader, out int readerSlot)
                        && definitions.Lookup(readerSlot) is { } existing
                        && (reader.Equals(key) || reader.DependsOn(key) || ReadsKeyOrDependent(existing.Reads, key)))
                    {
                        (removedSlots ??= new HashSet<int>()).Add(readerSlot);
                    }
                }
            }

            if (definition is null)
            {
                if (removedSlots is null)
                {
                    return definitions.Remove(slot);
                }

                removedSlots.Add(slot);
                return RemoveSlots(definitions, removedSlots);
            }

            if (removedSlots is not null)
            {
                definitions = RemoveSlots(definitions, removedSlots);
            }

            Context.NoteDefinition(key, definition);
            return definitions.SetItem(slot, key, definition);
        }

        private static bool ReadsKeyOrDependent(ImmutableArray<TrackedValue> reads, TrackedValue key)
        {
            for (int i = 0; i < reads.Length; i++)
            {
                TrackedValue read = reads[i];
                if (read.Equals(key) || read.DependsOn(key))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ReadsSelected(ImmutableArray<TrackedValue> reads, HashSet<TrackedValue> selected)
        {
            for (int i = 0; i < reads.Length; i++)
            {
                if (IsSelectedOrDependent(selected, reads[i]))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsSelectedOrDependent(HashSet<TrackedValue> selected, TrackedValue key) =>
            selected.Contains(key)
            || (key.Array is not null && selected.Contains(key.Array))
            || (key.Index is not null && selected.Contains(key.Index))
            || (key.Instance is not null && selected.Contains(key.Instance));

        private static FactMap<TValue> RemoveSlots<TValue>(FactMap<TValue> map, HashSet<int> slots)
            where TValue : class
        {
            FactMap<TValue>.Entry[] entries = map.RawEntries;
            List<FactMap<TValue>.Entry>? kept = null;
            for (int i = 0; i < entries.Length; i++)
            {
                if (slots.Contains(entries[i].Slot))
                {
                    kept ??= CopyEntryPrefix(entries, i);
                }
                else
                {
                    kept?.Add(entries[i]);
                }
            }

            return kept is null ? map : FactMap<TValue>.FromSorted(kept);
        }

        private ImmutableDictionary<CaptureId, TrackedValue> RemoveAliasesMatching(Func<KeyValuePair<CaptureId, TrackedValue>, bool> shouldRemove)
        {
            if (_aliases.IsEmpty)
            {
                return _aliases;
            }

            ImmutableDictionary<CaptureId, TrackedValue>.Builder? builder = null;
            foreach (KeyValuePair<CaptureId, TrackedValue> pair in _aliases)
            {
                if (shouldRemove(pair))
                {
                    builder ??= _aliases.ToBuilder();
                    builder.Remove(pair.Key);
                }
            }

            return builder is null ? _aliases : builder.ToImmutable();
        }

        private ImmutableDictionary<PredicateKey, bool> RemovePredicatesMatching(Func<TrackedValue, bool> shouldRemove)
        {
            if (_predicates.IsEmpty)
            {
                return _predicates;
            }

            ImmutableDictionary<PredicateKey, bool>.Builder? builder = null;
            foreach (KeyValuePair<PredicateKey, bool> pair in _predicates)
            {
                if (pair.Key.ReadsAny(shouldRemove))
                {
                    builder ??= _predicates.ToBuilder();
                    builder.Remove(pair.Key);
                }
            }

            return builder is null ? _predicates : builder.ToImmutable();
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
            return unknown.SameAs(Declared(key, _taint.Lengths)) ? cleared : cleared.With(key, unknown);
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
            if (IsBottom
                || (_facts.IsEmpty && _aliases.IsEmpty && _definitions.IsEmpty && _constraints is null && _predicates.IsEmpty))
            {
                return this;
            }

            IReadOnlyList<TrackedValue> nonLocals = Context.NonLocalKeys;
            IReadOnlyList<TrackedValue> routeChangeable = Context.RouteChangeableKeys;
            if (nonLocals.Count == 0 && routeChangeable.Count == 0)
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
                    selected = AddWithDerived(selected, candidate);
                }
            }

            for (int i = 0; i < routeChangeable.Count; i++)
            {
                selected = AddWithDerived(selected, routeChangeable[i]);
            }

            return selected is null ? this : KillSelected(selected, resetUnsettled: true);
        }

        private HashSet<TrackedValue> AddWithDerived(HashSet<TrackedValue>? selected, TrackedValue candidate)
        {
            selected ??= new HashSet<TrackedValue>();
            if (selected.Add(candidate))
            {
                foreach (TrackedValue derived in Context.DerivedFrom(candidate))
                {
                    selected.Add(derived);
                }
            }

            return selected;
        }

        /// <summary>
        /// A call ran that may have changed a collection: no length of one that can change is known any more, whether a
        /// narrowing set it or it is what callers gave (<see cref="ArrayTaint.Lengths"/>).
        /// </summary>
        public FactState ForgetMutableLengths()
        {
            if (IsBottom)
            {
                return this;
            }

            ArrayTaint taint = _taint.WithLengths();
            FactMap<ValueFact>.Entry[] entries = _facts.RawEntries;
            List<FactMap<ValueFact>.Entry>? updated = null;
            for (int i = 0; i < entries.Length; i++)
            {
                FactMap<ValueFact>.Entry entry = entries[i];
                ValueFact mapped = FactTransfer.HasImmutableLength(entry.Key.Type, Context.Compilation) ? entry.Value : WithoutLength(entry.Value);
                if (!ReferenceEquals(mapped, entry.Value))
                {
                    updated ??= CopyEntryPrefix(entries, i);
                    if (!mapped.SameAs(Declared(entry.Key, lengthsForgotten: true)))
                    {
                        updated.Add(new FactMap<ValueFact>.Entry(entry.Slot, entry.Key, mapped));
                    }
                }
                else
                {
                    updated?.Add(entry);
                }
            }

            if (updated is null && ReferenceEquals(taint, _taint))
            {
                return this;
            }

            FactMap<ValueFact> facts = updated is null ? _facts : FactMap<ValueFact>.FromSorted(updated);
            return new FactState(Context, isBottom: false, facts, _aliases, _definitions, _constraints, _predicates, taint, unsettled: null);
        }

        private FactState KillSelected(HashSet<TrackedValue> selected, bool resetUnsettled)
        {
            FactMap<ValueFact> facts = RemoveSelectedFacts(selected);
            ImmutableDictionary<CaptureId, TrackedValue> aliases = RemoveAliasesMatching(
                pair => IsSelectedOrDependent(selected, pair.Value) || IsSelectedOrDependent(selected, TrackedValue.ForCapture(pair.Key, type: null)));
            FactMap<FactDefinition> definitions = RemoveSelectedDefinitions(selected);
            DifferenceConstraints? constraints = RemoveSelectedConstraints(selected);
            ImmutableDictionary<PredicateKey, bool> predicates = RemovePredicatesMatching(k => IsSelectedOrDependent(selected, k));
            if (facts.SameBackingAs(_facts)
                && ReferenceEquals(aliases, _aliases)
                && definitions.SameBackingAs(_definitions)
                && ReferenceEquals(constraints, _constraints)
                && ReferenceEquals(predicates, _predicates))
            {
                return this;
            }

            ImmutableHashSet<TrackedValue>? unsettled = resetUnsettled
                ? null
                : (definitions.IsEmpty && _definitions.IsEmpty ? _unsettled : _unsettled?.Union(selected));
            return new FactState(Context, isBottom: false, facts, aliases, definitions, constraints, predicates, _taint, unsettled);
        }

        private FactMap<ValueFact> RemoveSelectedFacts(HashSet<TrackedValue> selected)
        {
            if (_facts.IsEmpty || selected.Count == 0)
            {
                return _facts;
            }

            if (selected.Count == 1)
            {
                foreach (TrackedValue single in selected)
                {
                    return Context.TryIdOf(single, out int singleSlot) ? _facts.Remove(singleSlot) : _facts;
                }
            }

            var slots = new HashSet<int>();
            foreach (TrackedValue key in selected)
            {
                if (Context.TryIdOf(key, out int id))
                {
                    slots.Add(id);
                }
            }

            return slots.Count == 0 ? _facts : RemoveSlots(_facts, slots);
        }

        private FactMap<FactDefinition> RemoveSelectedDefinitions(HashSet<TrackedValue> selected)
        {
            if (_definitions.IsEmpty || selected.Count == 0)
            {
                return _definitions;
            }

            HashSet<int>? removedSlots = null;
            foreach (TrackedValue key in selected)
            {
                if (Context.TryIdOf(key, out int keySlot) && _definitions.ContainsSlot(keySlot))
                {
                    (removedSlots ??= new HashSet<int>()).Add(keySlot);
                }

                IReadOnlyList<TrackedValue> readers = Context.ReadersOf(key);
                for (int i = 0; i < readers.Count; i++)
                {
                    TrackedValue reader = readers[i];
                    if (Context.TryIdOf(reader, out int readerSlot)
                        && _definitions.Lookup(readerSlot) is { } definition
                        && (IsSelectedOrDependent(selected, reader) || ReadsSelected(definition.Reads, selected)))
                    {
                        (removedSlots ??= new HashSet<int>()).Add(readerSlot);
                    }
                }
            }

            return removedSlots is null ? _definitions : RemoveSlots(_definitions, removedSlots);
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

            FactMap<ValueFact> facts = _facts.RemoveWhere(entry => predicate(entry.Key));
            ImmutableDictionary<CaptureId, TrackedValue> aliases = RemoveAliasesMatching(
                pair => predicate(pair.Value) || predicate(TrackedValue.ForCapture(pair.Key, type: null)));
            FactMap<FactDefinition> definitions = _definitions.RemoveWhere(entry => predicate(entry.Key) || entry.Value.Reads.Any(predicate));
            DifferenceConstraints? constraints = RemoveConstraintsWhere(predicate);
            ImmutableDictionary<PredicateKey, bool> predicates = RemovePredicatesMatching(predicate);
            if (facts.SameBackingAs(_facts)
                && ReferenceEquals(aliases, _aliases)
                && definitions.SameBackingAs(_definitions)
                && ReferenceEquals(constraints, _constraints)
                && ReferenceEquals(predicates, _predicates))
            {
                return this;
            }

            return new FactState(Context, isBottom: false, facts, aliases, definitions, constraints, predicates, _taint, unsettled: null);
        }

        private DifferenceConstraints? RemoveConstraintsWhere(Func<TrackedValue, bool> predicate)
        {
            if (_constraints is null)
            {
                return null;
            }

            DifferenceConstraints? copy = null;
            IReadOnlyList<TrackedValue> knownKeys = Context.KnownKeys;
            for (int i = 0; i < knownKeys.Count; i++)
            {
                TrackedValue key = knownKeys[i];
                if (Context.TryIdOf(key, out int id) && _constraints.ContainsVariable(id) && predicate(key))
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

        /// <summary>Replaces the fact of every entry.</summary>
        public FactState MapFacts(Func<TrackedValue, ValueFact, ValueFact> map)
        {
            if (IsBottom || _facts.IsEmpty)
            {
                return this;
            }

            FactMap<ValueFact>.Entry[] entries = _facts.RawEntries;
            List<FactMap<ValueFact>.Entry>? changed = null;
            for (int i = 0; i < entries.Length; i++)
            {
                FactMap<ValueFact>.Entry entry = entries[i];
                ValueFact mapped = map(entry.Key, entry.Value);
                if (!mapped.SameAs(entry.Value))
                {
                    changed ??= CopyEntryPrefix(entries, i);
                    if (!mapped.SameAs(Declared(entry.Key, _taint.Lengths)))
                    {
                        changed.Add(new FactMap<ValueFact>.Entry(entry.Slot, entry.Key, mapped));
                    }
                }
                else
                {
                    changed?.Add(entry);
                }
            }

            return changed is null
                ? this
                : new FactState(Context, isBottom: false, FactMap<ValueFact>.FromSorted(changed), _aliases, _definitions, _constraints, _predicates, _taint, unsettled: null);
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
            ImmutableHashSet<TrackedValue>? nextUnsettled = _definitions.IsEmpty || _unsettled is null
                ? _unsettled
                : _unsettled.Union(constraints.Variables.Where(static id => id != DifferenceConstraints.ZeroVariable).Select(Context.KeyOfId));
            return new FactState(Context, isBottom: false, _facts, _aliases, _definitions, constraints, _predicates, _taint, nextUnsettled);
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
            FactMap<ValueFact> facts = JoinFacts(other);
            ImmutableDictionary<CaptureId, TrackedValue> aliases = JoinAliases(other._aliases);
            FactMap<FactDefinition> definitions = JoinDefinitions(other._definitions);
            DifferenceConstraints? constraints = JoinConstraints(other._constraints);
            ImmutableDictionary<PredicateKey, bool> predicates = JoinPredicates(other._predicates);
            if (facts.SameBackingAs(_facts)
                && ReferenceEquals(aliases, _aliases)
                && definitions.SameBackingAs(_definitions)
                && ReferenceEquals(constraints, _constraints)
                && ReferenceEquals(predicates, _predicates)
                && taint.SameAs(_taint))
            {
                return this;
            }

            return new FactState(Context, isBottom: false, facts, aliases, definitions, constraints, predicates, taint, unsettled: null);
        }

        private FactMap<ValueFact> JoinFacts(FactState other)
        {
            if (_facts.SameBackingAs(other._facts) && _taint.SameAs(other._taint))
            {
                return _facts;
            }

            FactMap<ValueFact>.Entry[] a = _facts.RawEntries;
            FactMap<ValueFact>.Entry[] b = other._facts.RawEntries;
            List<FactMap<ValueFact>.Entry>? changed = null;
            int i = 0;
            int j = 0;
            while (i < a.Length || j < b.Length)
            {
                if (i < a.Length && (j >= b.Length || a[i].Slot < b[j].Slot))
                {
                    JoinLeftOnlyFact(a, i, other, ref changed);
                    i++;
                }
                else if (j < b.Length && (i >= a.Length || b[j].Slot < a[i].Slot))
                {
                    JoinRightOnlyFact(a, i, b[j], _taint.Lengths || other._taint.Lengths, ref changed);
                    j++;
                }
                else
                {
                    JoinSharedFact(a, i, b[j], _taint.Lengths || other._taint.Lengths, ref changed);
                    i++;
                    j++;
                }
            }

            return changed is null ? _facts : FactMap<ValueFact>.FromSorted(changed);
        }

        private void JoinLeftOnlyFact(
            FactMap<ValueFact>.Entry[] a,
            int index,
            FactState other,
            ref List<FactMap<ValueFact>.Entry>? changed)
        {
            FactMap<ValueFact>.Entry left = a[index];
            ValueFact otherFact = other.UnnarrowedFact(left.Key);
            if (!left.Value.SameAs(otherFact))
            {
                ValueFact joined = left.Value.Join(otherFact);
                if (!joined.SameAs(left.Value))
                {
                    changed ??= CopyEntryPrefix(a, index);
                    if (!joined.SameAs(Declared(left.Key, _taint.Lengths || other._taint.Lengths)))
                    {
                        changed.Add(new FactMap<ValueFact>.Entry(left.Slot, left.Key, joined));
                    }

                    return;
                }
            }

            changed?.Add(left);
        }

        private void JoinRightOnlyFact(
            FactMap<ValueFact>.Entry[] a,
            int leftIndex,
            FactMap<ValueFact>.Entry right,
            bool lengthsForgotten,
            ref List<FactMap<ValueFact>.Entry>? changed)
        {
            ValueFact ownDefault = UnnarrowedFact(right.Key);
            ValueFact joined = ownDefault.Join(right.Value);
            if (!joined.SameAs(ownDefault) && !joined.SameAs(Declared(right.Key, lengthsForgotten)))
            {
                changed ??= CopyEntryPrefix(a, leftIndex);
                changed.Add(new FactMap<ValueFact>.Entry(right.Slot, right.Key, joined));
            }
        }

        private void JoinSharedFact(
            FactMap<ValueFact>.Entry[] a,
            int index,
            FactMap<ValueFact>.Entry right,
            bool lengthsForgotten,
            ref List<FactMap<ValueFact>.Entry>? changed)
        {
            FactMap<ValueFact>.Entry left = a[index];
            if (!left.Value.SameAs(right.Value))
            {
                ValueFact joined = left.Value.Join(right.Value);
                if (!joined.SameAs(left.Value))
                {
                    changed ??= CopyEntryPrefix(a, index);
                    if (!joined.SameAs(Declared(left.Key, lengthsForgotten)))
                    {
                        changed.Add(new FactMap<ValueFact>.Entry(left.Slot, left.Key, joined));
                    }

                    return;
                }
            }

            changed?.Add(left);
        }

        private static List<FactMap<TItem>.Entry> CopyEntryPrefix<TItem>(FactMap<TItem>.Entry[] source, int count)
            where TItem : class
        {
            List<FactMap<TItem>.Entry> list = FactMap<TItem>.Builder();
            for (int i = 0; i < count; i++)
            {
                list.Add(source[i]);
            }

            return list;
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

        private FactMap<FactDefinition> JoinDefinitions(FactMap<FactDefinition> otherDefinitions)
        {
            if (_definitions.SameBackingAs(otherDefinitions) || _definitions.IsEmpty)
            {
                return _definitions;
            }

            if (otherDefinitions.IsEmpty)
            {
                return otherDefinitions;
            }

            FactMap<FactDefinition>.Entry[] a = _definitions.RawEntries;
            FactMap<FactDefinition>.Entry[] b = otherDefinitions.RawEntries;
            List<FactMap<FactDefinition>.Entry>? changed = null;
            int i = 0;
            int j = 0;
            while (i < a.Length && j < b.Length)
            {
                if (a[i].Slot < b[j].Slot)
                {
                    changed ??= CopyEntryPrefix(a, i);
                    i++;
                }
                else if (b[j].Slot < a[i].Slot)
                {
                    j++;
                }
                else
                {
                    JoinSharedDefinition(a, i, b[j], ref changed);
                    i++;
                    j++;
                }
            }

            if (i < a.Length)
            {
                changed ??= CopyEntryPrefix(a, i);
            }

            return changed is null ? _definitions : FactMap<FactDefinition>.FromSorted(changed);
        }

        private static void JoinSharedDefinition(
            FactMap<FactDefinition>.Entry[] a,
            int index,
            FactMap<FactDefinition>.Entry right,
            ref List<FactMap<FactDefinition>.Entry>? changed)
        {
            FactMap<FactDefinition>.Entry left = a[index];
            if (!ReferenceEquals(right.Value.Expression, left.Value.Expression))
            {
                changed ??= CopyEntryPrefix(a, index);
                return;
            }

            if (right.Value.NonFiniteOnly && !left.Value.NonFiniteOnly)
            {
                changed ??= CopyEntryPrefix(a, index);
                changed.Add(new FactMap<FactDefinition>.Entry(left.Slot, left.Key, right.Value));
                return;
            }

            changed?.Add(left);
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

            if (other._predicates.IsEmpty && other._facts.IsEmpty && _taint.SameAs(other._taint))
            {
                return this;
            }

            FactState result = new FactState(Context, isBottom: false, _facts, _aliases, _definitions, _constraints, _predicates, _taint.Join(other._taint), unsettled: null);
            foreach (KeyValuePair<PredicateKey, bool> tag in other._predicates)
            {
                if (!result._predicates.TryGetValue(tag.Key, out bool existingValue) || existingValue != tag.Value)
                {
                    result = result.WithPredicate(tag.Key, tag.Value);
                }
            }

            FactMap<ValueFact>.Entry[] otherEntries = other._facts.RawEntries;
            for (int i = 0; i < otherEntries.Length; i++)
            {
                TrackedValue key = otherEntries[i].Key;
                result = result.With(key, result.Get(key).Meet(otherEntries[i].Value));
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

            // UGG override: UGG3105
            // Why: false is the answer of this equality: states of different sizes differ.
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

        private bool SameFactsMap(FactMap<ValueFact> otherFacts)
        {
            FactMap<ValueFact>.Entry[] a = _facts.RawEntries;
            FactMap<ValueFact>.Entry[] b = otherFacts.RawEntries;
            if (ReferenceEquals(a, b))
            {
                return true;
            }

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i].Slot != b[i].Slot || !a[i].Value.SameAs(b[i].Value))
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

        private bool SameDefinitionsMap(FactMap<FactDefinition> otherDefinitions)
        {
            FactMap<FactDefinition>.Entry[] a = _definitions.RawEntries;
            FactMap<FactDefinition>.Entry[] b = otherDefinitions.RawEntries;
            if (ReferenceEquals(a, b))
            {
                return true;
            }

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i].Slot != b[i].Slot
                    || !ReferenceEquals(a[i].Value.Expression, b[i].Value.Expression)
                    || a[i].Value.NonFiniteOnly != b[i].Value.NonFiniteOnly)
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
                FactMap<ValueFact>.Empty,
                ImmutableDictionary<CaptureId, TrackedValue>.Empty,
                FactMap<FactDefinition>.Empty,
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
