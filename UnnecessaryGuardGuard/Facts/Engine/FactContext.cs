using System.Linq;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// What the engine knows about the method it analyses: its symbol, whether the project is packable, the outside
    /// facts, the symbols it never tracks, and the keys it has met.
    /// </summary>
    internal sealed class FactContext
    {
        private readonly HashSet<ISymbol> _untracked;
        private readonly Dictionary<TrackedValue, int> _ids = new();
        private readonly List<TrackedValue> _keys = new();

        // Which element and member keys are built on a key, and which values' definitions read it, over every state of this
        // engine. Only ever added to: a state is asked what it really holds, so an entry it does not have costs a lookup.
        private readonly Dictionary<TrackedValue, HashSet<TrackedValue>> _derived = new();
        private readonly Dictionary<TrackedValue, List<TrackedValue>> _derivedLists = new();
        private readonly Dictionary<TrackedValue, HashSet<TrackedValue>> _readers = new();
        private readonly Dictionary<TrackedValue, List<TrackedValue>> _readerLists = new();
        private readonly HashSet<TrackedValue> _nonLocalSet = new();
        private readonly List<TrackedValue> _nonLocalList = new();
        private readonly HashSet<TrackedValue> _routeCheckedSet = new();
        private readonly List<TrackedValue> _routeCheckedList = new();
        private readonly HashSet<CaptureId> _thisCaptures = new();
        private readonly Dictionary<CaptureId, IOperation> _locations = new();
        private readonly Dictionary<ILocalSymbol, TrackedValue?> _localKeys = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<IParameterSymbol, TrackedValue?> _paramKeys = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<IFieldSymbol, TrackedValue> _fieldKeys = new(SymbolEqualityComparer.Default);

        private Dictionary<TrackedValue, ValueFact>? _solveDefaults;
        private Dictionary<IOperation, TrackedValue?>? _solveOpKeys;
        private Dictionary<TrackedValue, bool>? _solveMayChangeByRoute;
        private List<TrackedValue>? _solveRouteChangeable;
        private int _solveRouteScannedCount;
        private Dictionary<TrackedValue, int>? _frozenIds;
        private TrackedValue[] _frozenKeys = System.Array.Empty<TrackedValue>();
        private IReadOnlyList<TrackedValue> _frozenNonLocals = System.Array.Empty<TrackedValue>();
        private IReadOnlyList<TrackedValue> _frozenRouteChecked = System.Array.Empty<TrackedValue>();
        private Dictionary<TrackedValue, TrackedValue[]>? _frozenDerived;
        private Dictionary<TrackedValue, TrackedValue[]>? _frozenReaders;
        private bool _frozenRouteAllNone;
        private bool _hasPostSolveIds;
        private bool _hasPostSolveDerived;
        private bool _solving;

        /// <summary>Builds the context of one method body.</summary>
        public FactContext(IMethodSymbol method, ISymbolFacts symbolFacts, HashSet<ISymbol> untracked, Compilation compilation)
        {
            Compilation = compilation;
            Method = method;
            SymbolFacts = symbolFacts;
            _untracked = untracked;
        }

        // The same body asked of other outside facts. The key tables are shared: the solved states number their keys with them.
        private FactContext(FactContext source, ISymbolFacts symbolFacts)
        {
            Compilation = source.Compilation;
            Root = source.Root;
            WriteOnceTernaries = source.WriteOnceTernaries;
            Method = source.Method;
            SymbolFacts = symbolFacts;
            _untracked = source._untracked;
            _isIterator = source._isIterator;
            _ids = source._ids;
            _keys = source._keys;
            _derived = source._derived;
            _derivedLists = source._derivedLists;
            _readers = source._readers;
            _readerLists = source._readerLists;
            _nonLocalSet = source._nonLocalSet;
            _nonLocalList = source._nonLocalList;
            _routeCheckedSet = source._routeCheckedSet;
            _routeCheckedList = source._routeCheckedList;
            _thisCaptures = source._thisCaptures;
            _locations = source._locations;
            _localKeys = source._localKeys;
            _paramKeys = source._paramKeys;
            _fieldKeys = source._fieldKeys;
            _frozenIds = source._frozenIds;
            _frozenKeys = source._frozenKeys;
            _frozenNonLocals = source._frozenNonLocals;
            _frozenRouteChecked = source._frozenRouteChecked;
            _frozenDerived = source._frozenDerived;
            _frozenReaders = source._frozenReaders;
            _hasPostSolveIds = source._hasPostSolveIds;
            _hasPostSolveDerived = source._hasPostSolveDerived;
        }

        /// <summary>This context with the outside facts taken from <paramref name="symbolFacts"/>.</summary>
        public FactContext With(ISymbolFacts symbolFacts) => new(this, symbolFacts);

        /// <summary>Enables single-thread per-key caching and lock-free tables while <see cref="MethodFacts"/> solves this body.</summary>
        internal void BeginSolve()
        {
            _solving = true;
            _solveDefaults = new Dictionary<TrackedValue, ValueFact>();
            _solveOpKeys = new Dictionary<IOperation, TrackedValue?>(OperationReferenceComparer.Instance);
            _solveMayChangeByRoute = new Dictionary<TrackedValue, bool>();
            _solveRouteChangeable = null;
            _solveRouteScannedCount = 0;
        }

        /// <summary>Clears the single-thread solve caches and publishes lock-free read snapshots before the engine is shared.</summary>
        internal void EndSolve()
        {
            for (int i = 0; i < _keys.Count; i++)
            {
                NoteCore(_keys[i]);
            }

            _frozenIds = new Dictionary<TrackedValue, int>(_ids);
            _frozenKeys = _keys.Count == 0 ? System.Array.Empty<TrackedValue>() : _keys.ToArray();
            _frozenNonLocals = _nonLocalList.Count == 0 ? System.Array.Empty<TrackedValue>() : _nonLocalList.ToArray();
            _frozenRouteChecked = _routeCheckedList.Count == 0 ? System.Array.Empty<TrackedValue>() : _routeCheckedList.ToArray();
            _frozenDerived = FreezeLinkLists(_derivedLists);
            _frozenReaders = FreezeLinkLists(_readerLists);
            _solving = false;
            _solveDefaults = null;
            _solveOpKeys = null;
            _solveMayChangeByRoute = null;
            _solveRouteChangeable = null;
            _solveRouteScannedCount = 0;
        }

        private static Dictionary<TrackedValue, TrackedValue[]>? FreezeLinkLists(Dictionary<TrackedValue, List<TrackedValue>> source)
        {
            if (source.Count == 0)
            {
                return null;
            }

            var copy = new Dictionary<TrackedValue, TrackedValue[]>(source.Count);
            foreach (KeyValuePair<TrackedValue, List<TrackedValue>> pair in source)
            {
                copy[pair.Key] = pair.Value.ToArray();
            }

            return copy;
        }

        /// <summary>The compilation of the body, to resolve the .NET APIs by symbol; null when the body has no semantic model.</summary>
        public Compilation Compilation { get; }

        /// <summary>The operation tree of the body the graph was made from, with the parents the graph's own operations lack.</summary>
        public IOperation? Root { get; init; }

        /// <summary>Precomputed write-once locals initialized to a ternary over a write-once boolean local flag in <see cref="Root"/>.</summary>
        internal IReadOnlyDictionary<ISymbol, ImmutableArray<(ILocalSymbol Dependent, IConditionalOperation Ternary)>>? WriteOnceTernaries { get; init; }

        /// <summary>The method (or local function or lambda) whose body is analysed.</summary>
        public IMethodSymbol Method { get; }

        /// <summary>
        /// The field a constructor is solved for to see what it leaves there: a call keeps it, and the settable auto-property it
        /// backs is read and written as the field. Null in every other solve.
        /// </summary>
        public IFieldSymbol? HeldField { get; init; }

        /// <summary>The facts that come from outside the method.</summary>
        public ISymbolFacts SymbolFacts { get; }

        /// <summary>The compilation-wide cross-method fact store underlying <see cref="SymbolFacts"/>, if any.</summary>
        public CrossMethod.CompilationFacts? CompilationFacts => SymbolFacts.UnderlyingCompilationFacts;

        /// <summary>Every key the engine has met so far.</summary>
        public IReadOnlyList<TrackedValue> KnownKeys
        {
            get
            {
                if (_solving)
                {
                    return _keys.Count == 0 ? System.Array.Empty<TrackedValue>() : _keys;
                }

                if (_frozenIds is not null && !System.Threading.Volatile.Read(ref _hasPostSolveIds))
                {
                    return _frozenKeys;
                }

                lock (_ids)
                {
                    return _keys.ToArray();
                }
            }
        }

        /// <summary>Notes that a flow capture holds <c>this</c>: a member read or written through it is a member of this instance.</summary>
        public void RegisterThisCapture(CaptureId id) => _thisCaptures.Add(id);

        /// <summary>
        /// Notes that a flow capture holds a location that is written through: <c>x.F = c ? a : b</c> captures the
        /// reference <c>x.F</c> first and assigns to the capture. The capture then stands for the location itself.
        /// </summary>
        public void RegisterLocationCapture(CaptureId id, IOperation location) => _locations[id] = location;

        /// <summary>True when the flow capture stands for a location that is written through.</summary>
        public bool IsLocationCapture(CaptureId id) => _locations.ContainsKey(id);

        /// <summary>The location a write goes to: a capture of a location is replaced by the location it holds.</summary>
        public IOperation ResolveTarget(IOperation target)
        {
            IOperation current = target;
            while (current is IFlowCaptureReferenceOperation capture && _locations.TryGetValue(capture.Id, out IOperation? location))
            {
                current = location;
            }

            return current;
        }

        private bool IsThisInstance(IOperation? instance) =>
            instance is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance }
            || (instance is IFlowCaptureReferenceOperation capture && _thisCaptures.Contains(capture.Id));

        /// <summary>The dense per-context slot of <paramref name="key"/>, cached on the key instance.</summary>
        internal int SlotOf(TrackedValue key)
        {
            if (key.TryGetCachedSlot(_ids, out int cached))
            {
                return cached;
            }

            if (_frozenIds is { } frozen && frozen.TryGetValue(key, out int frozenSlot))
            {
                key.CacheSlot(_ids, frozenSlot);
                return frozenSlot;
            }

            int id;
            if (_solving)
            {
                id = GetOrCreateIdCore(key);
            }
            else
            {
                lock (_ids)
                {
                    id = GetOrCreateIdCore(key);
                    System.Threading.Volatile.Write(ref _hasPostSolveIds, true);
                }
            }

            key.CacheSlot(_ids, id);
            return id;
        }

        /// <summary>The number of a key in the difference constraints; 0 is reserved for the zero variable.</summary>
        public int IdOf(TrackedValue key)
        {
            Note(key);
            return SlotOf(key);
        }

        private int GetOrCreateIdCore(TrackedValue key)
        {
            if (!_ids.TryGetValue(key, out int id))
            {
                id = _ids.Count + 1;
                _ids.Add(key, id);
                _keys.Add(key);
            }

            return id;
        }

        /// <summary>The ID of a key that has one, without giving it one.</summary>
        public bool TryIdOf(TrackedValue key, out int id)
        {
            if (key.TryGetCachedSlot(_ids, out id))
            {
                return true;
            }

            if (_solving)
            {
                return _ids.TryGetValue(key, out id);
            }

            if (_frozenIds is { } frozen)
            {
                if (frozen.TryGetValue(key, out id))
                {
                    key.CacheSlot(_ids, id);
                    return true;
                }

                if (!System.Threading.Volatile.Read(ref _hasPostSolveIds))
                {
                    id = 0;
                    return false;
                }
            }

            lock (_ids)
            {
                return _ids.TryGetValue(key, out id);
            }
        }

        /// <summary>The key an ID stands for.</summary>
        public TrackedValue KeyOfId(int id)
        {
            if (_solving)
            {
                return _keys[id - 1];
            }

            TrackedValue[] frozen = _frozenKeys;
            if ((uint)(id - 1) < (uint)frozen.Length)
            {
                return frozen[id - 1];
            }

            lock (_ids)
            {
                return _keys[id - 1];
            }
        }

        /// <summary>Notes a key a state holds, so that an element or member key is found from the keys it is built on.</summary>
        public void Note(TrackedValue key)
        {
            if (_solving)
            {
                NoteCore(key);
                return;
            }

            if ((!key.IsNonLocal && !key.IsWriteOncePropertyOrBacking && key.Array is null && key.Index is null && key.Instance is null)
                || (_frozenIds is { } frozen && frozen.ContainsKey(key)))
            {
                return;
            }

            lock (_derived)
            {
                NoteCore(key);
                System.Threading.Volatile.Write(ref _hasPostSolveDerived, true);
            }
        }

        private void NoteCore(TrackedValue key)
        {
            if (key.IsNonLocal && _nonLocalSet.Add(key))
            {
                _nonLocalList.Add(key);
            }

            if (key.IsWriteOncePropertyOrBacking && _routeCheckedSet.Add(key))
            {
                _routeCheckedList.Add(key);
            }

            if (key.Array is { } array)
            {
                Link(_derived, _derivedLists, array, key);
            }

            if (key.Index is { } index)
            {
                Link(_derived, _derivedLists, index, key);
            }

            if (key.Instance is { } instance)
            {
                Link(_derived, _derivedLists, instance, key);
            }
        }

        /// <summary>The non-local keys (mutable fields and array/span elements) any state of this engine has noted.</summary>
        public IReadOnlyList<TrackedValue> NonLocalKeys
        {
            get
            {
                if (_solving)
                {
                    return _nonLocalList.Count == 0 ? System.Array.Empty<TrackedValue>() : _nonLocalList;
                }

                if (_frozenIds is not null && !System.Threading.Volatile.Read(ref _hasPostSolveDerived))
                {
                    return _frozenNonLocals;
                }

                lock (_derived)
                {
                    return _nonLocalList.Count == 0 ? System.Array.Empty<TrackedValue>() : _nonLocalList.ToArray();
                }
            }
        }

        /// <summary>The get-only/init-only property and backing-field keys any state of this engine has noted.</summary>
        public IReadOnlyList<TrackedValue> RouteCheckedKeys
        {
            get
            {
                if (_solving)
                {
                    return _routeCheckedList.Count == 0 ? System.Array.Empty<TrackedValue>() : _routeCheckedList;
                }

                if (_frozenIds is not null && !System.Threading.Volatile.Read(ref _hasPostSolveDerived))
                {
                    return _frozenRouteChecked;
                }

                lock (_derived)
                {
                    return _routeCheckedList.Count == 0 ? System.Array.Empty<TrackedValue>() : _routeCheckedList.ToArray();
                }
            }
        }

        /// <summary>The route-changeable write-once property and backing-field keys noted so far under this context's route mode.</summary>
        internal IReadOnlyList<TrackedValue> RouteChangeableKeys
        {
            get
            {
                if (_solving)
                {
                    int total = _routeCheckedList.Count;
                    if (total == 0)
                    {
                        return System.Array.Empty<TrackedValue>();
                    }

                    for (int i = _solveRouteScannedCount; i < total; i++)
                    {
                        TrackedValue candidate = _routeCheckedList[i];
                        if (MayChangeByRoute(candidate))
                        {
                            (_solveRouteChangeable ??= new List<TrackedValue>()).Add(candidate);
                        }
                    }

                    _solveRouteScannedCount = total;
                    return _solveRouteChangeable is null ? System.Array.Empty<TrackedValue>() : _solveRouteChangeable;
                }

                bool fromFrozen = _frozenIds is not null && !System.Threading.Volatile.Read(ref _hasPostSolveDerived);
                if (fromFrozen && System.Threading.Volatile.Read(ref _frozenRouteAllNone))
                {
                    return System.Array.Empty<TrackedValue>();
                }

                IReadOnlyList<TrackedValue> candidates = fromFrozen ? _frozenRouteChecked : RouteCheckedKeys;
                if (candidates.Count == 0 || CompilationFacts is not { } compFacts || !compFacts.Routes.HasPotentialMemberWriteRoutes)
                {
                    return System.Array.Empty<TrackedValue>();
                }

                return ScanPostSolveRouteChangeable(candidates, compFacts, fromFrozen);
            }
        }

        private IReadOnlyList<TrackedValue> ScanPostSolveRouteChangeable(
            IReadOnlyList<TrackedValue> candidates,
            CrossMethod.CompilationFacts compFacts,
            bool fromFrozen)
        {
            CrossMethod.BreakRoutes routes = compFacts.Routes;
            bool allNone = fromFrozen;
            List<TrackedValue>? changeable = null;
            for (int i = 0; i < candidates.Count; i++)
            {
                TrackedValue candidate = candidates[i];
                if (!candidate.IsWriteOncePropertyOrBacking || candidate.Symbol is not { } symbol)
                {
                    continue;
                }

                CrossMethod.RouteWriteKind status = routes.WriteKindOfKey(CrossMethod.BreakRoutes.KeyOf(symbol));
                if (status == CrossMethod.RouteWriteKind.Definite)
                {
                    allNone = false;
                    (changeable ??= new List<TrackedValue>()).Add(candidate);
                }
                else if (status == CrossMethod.RouteWriteKind.UnresolvedOnly)
                {
                    allNone = false;
                    SolveReceipt.NoteUncacheable();
                    CrossMethod.Footprint.Current?.ReadMode(strict: true, missed: false, closed: true);
                    if (compFacts.Mode != CrossMethod.RouteMode.AssumeUnresolvedMiss)
                    {
                        (changeable ??= new List<TrackedValue>()).Add(candidate);
                    }
                }
            }

            if (allNone)
            {
                System.Threading.Volatile.Write(ref _frozenRouteAllNone, true);
            }

            return changeable is null ? System.Array.Empty<TrackedValue>() : changeable;
        }

        /// <summary>True when a reflection, backing-field, or deserialization route in the analysed code can write this property or backing field.</summary>
        public bool MayChangeByRoute(TrackedValue key)
        {
            if (!key.IsWriteOncePropertyOrBacking || key.Symbol is not { } symbol || CompilationFacts is not { } compFacts)
            {
                return false;
            }

            if (_solveMayChangeByRoute is { } cache)
            {
                if (cache.TryGetValue(key, out bool cached))
                {
                    return cached;
                }

                bool mayChange = compFacts.MayBeWrittenByRoute(symbol);
                cache[key] = mayChange;
                return mayChange;
            }

            return compFacts.MayBeWrittenByRoute(symbol);
        }

        /// <summary>Notes the definition a state holds for a key, so that it is found from the values it reads.</summary>
        public void NoteDefinition(TrackedValue key, FactDefinition definition)
        {
            if (_solving)
            {
                NoteCore(key);
                foreach (TrackedValue read in definition.Reads)
                {
                    NoteCore(read);
                    Link(_readers, _readerLists, read, key);
                }

                return;
            }

            Note(key);
            foreach (TrackedValue read in definition.Reads)
            {
                Note(read);
                lock (_derived)
                {
                    Link(_readers, _readerLists, read, key);
                    System.Threading.Volatile.Write(ref _hasPostSolveDerived, true);
                }
            }
        }

        /// <summary>The noted element and member keys built on <paramref name="key"/>.</summary>
        public IReadOnlyList<TrackedValue> DerivedFrom(TrackedValue key) => Linked(_derivedLists, _frozenDerived, key);

        /// <summary>The keys that had, in some state, a definition that reads <paramref name="read"/>.</summary>
        public IReadOnlyList<TrackedValue> ReadersOf(TrackedValue read) => Linked(_readerLists, _frozenReaders, read);

        private static void Link(
            Dictionary<TrackedValue, HashSet<TrackedValue>> sets,
            Dictionary<TrackedValue, List<TrackedValue>> lists,
            TrackedValue from,
            TrackedValue to)
        {
            if (!sets.TryGetValue(from, out HashSet<TrackedValue>? set))
            {
                set = new HashSet<TrackedValue>();
                sets.Add(from, set);
                var list = new List<TrackedValue> { to };
                lists.Add(from, list);
                set.Add(to);
                return;
            }

            if (set.Add(to))
            {
                lists[from].Add(to);
            }
        }

        private IReadOnlyList<TrackedValue> Linked(
            Dictionary<TrackedValue, List<TrackedValue>> lists,
            Dictionary<TrackedValue, TrackedValue[]>? frozenMap,
            TrackedValue from)
        {
            if (_solving)
            {
                return lists.TryGetValue(from, out List<TrackedValue>? list) ? list : System.Array.Empty<TrackedValue>();
            }

            if (_frozenIds is not null && !System.Threading.Volatile.Read(ref _hasPostSolveDerived))
            {
                return frozenMap is not null && frozenMap.TryGetValue(from, out TrackedValue[]? frozen) ? frozen : System.Array.Empty<TrackedValue>();
            }

            lock (_derived)
            {
                return lists.TryGetValue(from, out List<TrackedValue>? linked) ? linked.ToArray() : System.Array.Empty<TrackedValue>();
            }
        }

        /// <summary>
        /// What is known about a key when nothing else is: the declaration of a non-null reference, the type's range,
        /// and what the outside facts say. A parameter of a public or protected member of a packable library may be null.
        /// </summary>
        public ValueFact DefaultFor(TrackedValue key)
        {
            if (_solveDefaults is { } cache)
            {
                if (cache.TryGetValue(key, out ValueFact? cached))
                {
                    return cached;
                }

                ValueFact computed = ComputeDefaultFor(key);
                cache[key] = computed;
                return computed;
            }

            return ComputeDefaultFor(key);
        }

        private ValueFact ComputeDefaultFor(TrackedValue key)
        {
            ValueFact unknown = UnknownFor(key);
            switch (key.Kind)
            {
                case TrackedKind.Parameter when key.Symbol is IParameterSymbol parameter:
                    ValueFact passed = unknown.Meet(SymbolFacts.FactOf(parameter));
                    return HoldsSinceTheCall(parameter) || FactTransfer.HasImmutableLength(parameter.Type, Compilation)
                        ? passed
                        : FactState.WithoutLength(passed);
                case TrackedKind.Field when key.Symbol is IFieldSymbol field:
                    ValueFact baseFieldFact = unknown.Meet(AsRead(field, SymbolFacts.FactOf(field)));
                    if (field.AssociatedSymbol is IPropertySymbol && MayChangeByRoute(key))
                    {
                        return unknown;
                    }

                    // What the calls a reader's instance saw say of a field is not so for a method that waits while others are made.
                    return !field.IsReadOnly && !SymbolFacts.SeedsFields && !Method.IsAsync && !IsIterator && CompilationFacts is { } compFacts
                        ? baseFieldFact.Meet(compFacts.ReceiverScopedPrivateFieldFact(Method, field))
                        : baseFieldFact;
                case TrackedKind.Element when key.Array is { Symbol: IParameterSymbol or IFieldSymbol } array && array.Symbol is not null:
                    return unknown.Meet(SymbolFacts.ElementFactOf(array.Symbol));
                case TrackedKind.Member when key.Symbol is IFieldSymbol held:
                    return unknown.Meet(AsRead(held, SymbolFacts.FactOf(held)));
                case TrackedKind.Member when key.Symbol is IPropertySymbol property:
                    // What every constructor leaves in the property, and, for a parameter of a method whose every caller is in the code, what the callers' own checks say of it.
                    ValueFact built = unknown.Meet(AsRead(property, SymbolFacts.FactOf(property)));
                    if (MayChangeByRoute(key))
                    {
                        return unknown;
                    }
                    if (key.Instance is not { Kind: TrackedKind.Parameter, Symbol: IParameterSymbol owner })
                    {
                        return built;
                    }

                    ValueFact asPassed = built.Meet(SymbolFacts.MemberFactOf(owner, property));
                    return HoldsSinceTheCall(owner) || FactTransfer.HasImmutableLength(property.Type, Compilation)
                        ? asPassed
                        : FactState.WithoutLength(asPassed);
                default:
                    return unknown;
            }
        }

        /// <summary>The fact of a member as this body may find it: the method can run before the constructor wrote it.</summary>
        internal ValueFact AsRead(ISymbol member, ValueFact fact) =>
            CompilationFacts is { } facts ? facts.AsReadBy(Method, member, fact) : fact;

        // What a caller knew of a collection holds where the method's own body starts to run at the call. A lambda or local
        // function reads an outer parameter at any later time, and an iterator runs when its caller asks for a value.
        private bool HoldsSinceTheCall(IParameterSymbol parameter) =>
            SymbolEqualityComparer.Default.Equals(parameter.ContainingSymbol?.OriginalDefinition, Method.OriginalDefinition)
            && !IsIterator;

        private bool IsIterator => _isIterator ??= Method.DeclarationsIn(Compilation).Any(static reference => Yields(reference.GetSyntax()));

        private bool? _isIterator;

        // A yield is a statement, and the only statements inside an expression are a lambda's, which are not this method's: no
        // expression has to be entered.
        private static bool Yields(SyntaxNode declaration) =>
            declaration
                .DescendantNodes(node => node == declaration || node is not (LocalFunctionStatementSyntax or ExpressionSyntax))
                .Any(static node => node is YieldStatementSyntax);

        /// <summary>
        /// What is known about a key when a value of unknown content was written into it: the declaration only. The
        /// outside facts (callers, constructors) are about the value the key held before, not about a new one.
        /// </summary>
        public static ValueFact UnknownFor(TrackedValue key)
        {
            ValueFact declared = FactTypes.TopOf(key.Type);
            switch (key.Kind)
            {
                case TrackedKind.Element:
                case TrackedKind.Capture:
                case TrackedKind.Member:
                    return FactTypes.TopOfExpression(key.Type);
                case TrackedKind.Local:
                case TrackedKind.Parameter:
                case TrackedKind.Field:
                    return declared;
                default:
                    throw new System.Diagnostics.UnreachableException("A TrackedKind member has no branch here.");
            }
        }

        /// <summary>The key of the value an operation reads, or null when the engine does not track it.</summary>
        public TrackedValue? TryGetKey(IOperation? operation)
        {
            // Only these can have a key (ComputeKey). Any other is answered before the cache: keeping "no key" for every operation
            // of a body cost more than finding it out.
            if (operation is not (ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation
                or IPropertyReferenceOperation or IArrayElementReferenceOperation or IFlowCaptureReferenceOperation))
            {
                return null;
            }

            if (_solveOpKeys is { } cache)
            {
                if (cache.TryGetValue(operation, out TrackedValue? cached))
                {
                    return cached;
                }

                TrackedValue? resolved = ComputeKey(operation);
                cache[operation] = resolved;
                return resolved;
            }

            return ComputeKey(operation);
        }

        private TrackedValue? ComputeKey(IOperation operation)
        {
            switch (operation)
            {
                case ILocalReferenceOperation { Local: { } local }:
                    return KeyOfLocal(local);
                case IParameterReferenceOperation { Parameter: { } parameter }:
                    return KeyOfParameter(parameter);
                case IFieldReferenceOperation field:
                    return IsTrackedField(field) ? InternFieldKey(field.Field) : TryGetStructFieldKey(field);
                case IPropertyReferenceOperation property:
                    return IsSpanIndexer(property) ? TryGetSpanElementKey(property) : TryGetHeldBackingKey(property) ?? TryGetBackingKey(property) ?? TryGetMemberKey(property);
                case IArrayElementReferenceOperation element:
                    return TryGetElementKey(element);
                case IFlowCaptureReferenceOperation capture:
                    return _locations.TryGetValue(capture.Id, out IOperation? location)
                        ? TryGetKey(location)
                        : TrackedValue.ForCapture(capture.Id, capture.Type);
                default:
                    return null;
            }
        }

        // A constructor solved for one field reads and writes a settable property backed by it (when its setter stores directly) as that field.
        private TrackedValue? TryGetHeldBackingKey(IPropertyReferenceOperation reference)
        {
            if (HeldField is not { } held)
            {
                return null;
            }

            IPropertySymbol property = reference.Property;
            bool thisOrStatic = property.IsStatic
                ? reference.Instance is null
                : IsThisInstance(reference.Instance);
            if (!thisOrStatic
                || !property.Parameters.IsEmpty
                || !WellKnown.HasSourceLocation(property, Compilation)
                || !SymbolEqualityComparer.Default.Equals(held.AssociatedSymbol, property)
                || !TrackedValue.StoresInItsField((IPropertySymbol)property.OriginalDefinition, Compilation))
            {
                return null;
            }

            return _untracked.Contains(held) ? null : InternFieldKey(held);
        }

        /// <summary>
        /// A get-only or init-only auto-property of this instance (or a static one) is tracked as its backing field: the
        /// property can only be written by a constructor, so it behaves like a readonly field.
        /// </summary>
        private TrackedValue? TryGetBackingKey(IPropertyReferenceOperation reference)
        {
            IPropertySymbol property = reference.Property;
            bool thisOrStatic = property.IsStatic
                ? reference.Instance is null
                : IsThisInstance(reference.Instance);
            if (!thisOrStatic || !property.Parameters.IsEmpty || !WellKnown.HasSourceLocation(property, Compilation))
            {
                return null;
            }

            // A setter with code of its own may store another value or none: its write only ends what is known of the field.
            IFieldSymbol? backing = HeldField is { } held && SymbolEqualityComparer.Default.Equals(held.AssociatedSymbol, property)
                && TrackedValue.StoresInItsField((IPropertySymbol)property.OriginalDefinition, Compilation)
                ? held
                : TrackedValue.BackingFieldOf(property, Compilation);
            return backing is null || _untracked.Contains(backing) ? null : InternFieldKey(backing);
        }

        /// <summary>
        /// A get-only or init-only auto-property of a tracked local or parameter is tracked as <c>x.P</c>: the property can only be written by a
        /// constructor, so it keeps its value for as long as <c>x</c> is not written.
        /// </summary>
        private TrackedValue? TryGetMemberKey(IPropertyReferenceOperation reference)
        {
            IPropertySymbol property = reference.Property;
            if (property.IsStatic || !property.Parameters.IsEmpty || reference.Instance is not { } instance)
            {
                return null;
            }

            if (property.DeclarationsIn(Compilation).IsEmpty)
            {
                return property.SetMethod is null
                    && FactCalls.IsReadOnlyRoslynMetadataOwner(property.ContainingType)
                    && TryGetKey(Unwrap(instance)) is { Kind: TrackedKind.Local or TrackedKind.Parameter } libOwner
                        ? TrackedValue.ForMember(libOwner, property)
                        : null;
            }

            IFieldSymbol? backing = TrackedValue.BackingFieldOf(property, Compilation);
            if (backing is null || _untracked.Contains(backing))
            {
                return null;
            }

            return TryGetKey(Unwrap(instance)) is { Kind: TrackedKind.Local or TrackedKind.Parameter } owner ? TrackedValue.ForMember(owner, property) : null;
        }

        // A readonly field of a readonly struct a local holds keeps its value while the local is not written: a local by value, or a
        // `ref readonly` iteration variable over elements the loop leaves alone.
        private TrackedValue? TryGetStructFieldKey(IFieldReferenceOperation reference)
        {
            IFieldSymbol field = reference.Field;
            if (field.IsStatic
                || !field.IsReadOnly
                || field.ContainingType is not { TypeKind: TypeKind.Struct, IsReadOnly: true }
                || reference.Instance is not ILocalReferenceOperation { Local: var local }
                || _untracked.Contains(local)
                || !SymbolEqualityComparer.Default.Equals(local.ContainingSymbol, Method))
            {
                return null;
            }

            return IsTrackedLocal(local) || (local.RefKind == RefKind.RefReadOnly && HasStableElements(local))
                ? TrackedValue.ForMember(TrackedValue.ForLocal(local), field)
                : null;
        }

        private readonly System.Collections.Concurrent.ConcurrentDictionary<ILocalSymbol, bool> _stableElements = new(SymbolEqualityComparer.Default);

        // The walk over the method and the loop's body is done once for a local. A solved context is read by several threads, and each
        // of them gets the same answer.
        private bool HasStableElements(ILocalSymbol local) =>
            _stableElements.GetOrAdd(local, key => Root is { } root && StableElements.Holds(root, key));

        /// <summary>The key of a local, or null when the engine does not track it.</summary>
        public TrackedValue? KeyOfLocal(ILocalSymbol local)
        {
            if (_solving)
            {
                if (_localKeys.TryGetValue(local, out TrackedValue? cached))
                {
                    return cached;
                }

                TrackedValue? created = IsTrackedLocal(local) ? TrackedValue.ForLocal(local) : null;
                _localKeys[local] = created;
                return created;
            }

            return IsTrackedLocal(local) ? TrackedValue.ForLocal(local) : null;
        }

        private TrackedValue? KeyOfParameter(IParameterSymbol parameter)
        {
            if (_solving)
            {
                if (_paramKeys.TryGetValue(parameter, out TrackedValue? cached))
                {
                    return cached;
                }

                TrackedValue? created = IsTrackedParameter(parameter) ? TrackedValue.ForParameter(parameter) : null;
                _paramKeys[parameter] = created;
                return created;
            }

            return IsTrackedParameter(parameter) ? TrackedValue.ForParameter(parameter) : null;
        }

        private TrackedValue InternFieldKey(IFieldSymbol field)
        {
            if (_solving)
            {
                if (_fieldKeys.TryGetValue(field, out TrackedValue? cached))
                {
                    return cached;
                }

                var created = TrackedValue.ForField(field);
                _fieldKeys[field] = created;
                return created;
            }

            return TrackedValue.ForField(field);
        }

        private sealed class OperationReferenceComparer : IEqualityComparer<IOperation>
        {
            public static OperationReferenceComparer Instance { get; } = new();

            public bool Equals(IOperation? x, IOperation? y) => ReferenceEquals(x, y);

            public int GetHashCode(IOperation obj) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
        }

        /// <summary>The operation without conversions that keep the value: identity, reference, nullable and widening.</summary>
        public static IOperation Unwrap(IOperation operation)
        {
            IOperation current = operation;
            while (current is IConversionOperation { IsTryCast: false } conversion && PreservesValue(conversion))
            {
                current = conversion.Operand;
            }

            return current;
        }

        /// <summary>The operand as it is written, a boxing aside: code that takes it as an object still gets a value of that type.</summary>
        public static IOperation AsWritten(IOperation operation)
        {
            IOperation current = Unwrap(operation);
            while (current is IConversionOperation { OperatorMethod: null, IsTryCast: false, Type.IsReferenceType: true, Operand.Type.IsValueType: true } boxed)
            {
                current = Unwrap(boxed.Operand);
            }

            return current;
        }

        /// <summary>
        /// What a comparison or a predicate narrows: a tracked value, or the length of a tracked array, string or
        /// collection (<c>x.Length</c>, <c>x.Count</c>), when the value belongs to the given family.
        /// </summary>
        public FactTarget? TryGetTarget(IOperation operation, FactFamily family)
        {
            IOperation core = Unwrap(operation);
            if (family == FactFamily.Integer
                && core is IPropertyReferenceOperation { Instance: { } instance, Property: { Type.SpecialType: SpecialType.System_Int32 } property }
                && WellKnown.IsMeasure(property, instance.Type, Compilation)
                && TryGetKey(Unwrap(instance)) is { } owner)
            {
                return new FactTarget(owner, isLength: true);
            }

            TrackedValue? key = TryGetKey(core);
            bool fits = key is not null && (family == FactFamily.Other || FactTypes.FamilyOf(key.Type) == family);
            return fits && key is not null ? new FactTarget(key, isLength: false) : null;
        }

        /// <summary>The tracked values an expression reads, with the arrays and indexes of the elements it reads.</summary>
        public ImmutableArray<TrackedValue> ReadsOf(IOperation expression)
        {
            var collector = new ReadsCollector(this);
            OperationWalk.Visit(expression, ref collector, CollectRead);
            return collector.Reads is null ? ImmutableArray<TrackedValue>.Empty : collector.Reads.ToImmutable();
        }

        private static bool CollectRead(IOperation node, ref ReadsCollector collector)
        {
            TrackedValue? key = collector.Context.TryGetKey(node);
            if (key is null)
            {
                return true;
            }

            ImmutableArray<TrackedValue>.Builder reads = collector.Reads ??= ImmutableArray.CreateBuilder<TrackedValue>();
            reads.Add(key);
            if (key.Array is not null && key.Index is not null)
            {
                reads.Add(key.Array);
                reads.Add(key.Index);
            }

            return true;
        }

        private struct ReadsCollector
        {
            public ReadsCollector(FactContext context)
            {
                Context = context;
                Reads = null;
            }

            public FactContext Context { get; }

            public ImmutableArray<TrackedValue>.Builder? Reads { get; set; }
        }

        private static bool PreservesValue(IConversionOperation conversion)
        {
            CommonConversion c = conversion.Conversion;
            if (c.IsUserDefined || conversion.OperatorMethod is not null)
            {
                return false;
            }

            return c.IsIdentity || c.IsReference || c.IsNullable || (c.IsNumeric && c.IsImplicit);
        }

        /// <summary>
        /// True when code outside this compilation may access or invoke <paramref name="member"/> directly
        /// (Option 2A: <c>public</c>/<c>protected</c>/<c>protected internal</c> chains on any compilation, plus
        /// <c>internal</c>/<c>private protected</c> chains when the assembly declares <c>[InternalsVisibleTo]</c>).
        /// </summary>
        internal static bool IsReachableFromOutside(ISymbol member, bool hasInternalsVisibleTo)
        {
            if (member is IMethodSymbol { MethodKind: MethodKind.LocalFunction or MethodKind.AnonymousFunction })
            {
                return false;
            }

            ISymbol? current = member;
            while (current is not null and not INamespaceSymbol)
            {
                bool visible = current.DeclaredAccessibility switch
                {
                    Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal => true,
                    Accessibility.Internal or Accessibility.ProtectedAndInternal => hasInternalsVisibleTo,
                    _ => current is IMethodSymbol { ExplicitInterfaceImplementations.IsEmpty: false },
                };
                if (!visible)
                {
                    return false;
                }

                current = current.ContainingType;
            }

            return true;
        }

        /// <summary>True when code outside the compilation may access the member without <c>[InternalsVisibleTo]</c>.</summary>
        internal static bool IsExternallyVisible(ISymbol member) => IsReachableFromOutside(member, hasInternalsVisibleTo: false);

        private bool IsTrackedLocal(ILocalSymbol local) =>
            !local.IsConst
            && local.RefKind == RefKind.None
            && !_untracked.Contains(local)
            && SymbolEqualityComparer.Default.Equals(local.ContainingSymbol, Method);

        private bool IsTrackedParameter(IParameterSymbol parameter) =>
            parameter.RefKind is RefKind.None or RefKind.Out
            && !_untracked.Contains(parameter)
            && SymbolEqualityComparer.Default.Equals(parameter.ContainingSymbol, Method);

        private bool IsTrackedField(IFieldReferenceOperation reference)
        {
            IFieldSymbol field = reference.Field;
            if (field.IsConst || field.IsVolatile || _untracked.Contains(field) || SymbolFacts.IsShared(field))
            {
                return false;
            }

            return field.IsStatic
                ? reference.Instance is null
                : reference.Instance is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance };
        }

        private TrackedValue? TryGetElementKey(IArrayElementReferenceOperation element)
        {
            if (element.ArrayReference.Type is not IArrayTypeSymbol { IsSZArray: true })
            {
                return null;
            }

            TrackedValue? array = TryGetKey(Unwrap(element.ArrayReference));
            TrackedValue? index = TryGetKey(Unwrap(element.Indices[0]));
            bool simple = array is { Kind: TrackedKind.Local or TrackedKind.Parameter or TrackedKind.Field } && index is { Kind: TrackedKind.Local or TrackedKind.Parameter };
            if (!simple || array is null || index is null || FactTypes.FamilyOf(index.Type) != FactFamily.Integer)
            {
                return null;
            }

            return TrackedValue.ForElement(array, index, element.Type);
        }

        internal static bool IsSpanType(ITypeSymbol? type, Compilation? compilation) =>
            WellKnown.IsType(type, compilation, "System.Span`1", "System.ReadOnlySpan`1");

        // UGG override: UGG7001
        // Why: the source of the 1 is the .NET indexer shape: the indexer of Span<T> and ReadOnlySpan<T> takes one argument, the index; the count is of the reference's arguments.
        internal static bool IsSpanIndexer(IPropertyReferenceOperation reference) =>
            reference.Property.IsIndexer
            && reference.Arguments is [_]
            && reference.Instance is not null
            && IsSpanType(reference.Property.ContainingType, WellKnown.CompilationOf(reference));

        private TrackedValue? TryGetSpanElementKey(IPropertyReferenceOperation indexer)
        {
            if (indexer.Instance is not { } instance || indexer.Arguments.IsEmpty)
            {
                return null;
            }

            IArgumentOperation onlyIndexArgument = indexer.Arguments[0];

            TrackedValue? span = TryGetKey(Unwrap(instance));
            TrackedValue? index = TryGetKey(Unwrap(onlyIndexArgument.Value));
            bool simple = span is { Kind: TrackedKind.Local or TrackedKind.Parameter or TrackedKind.Field }
                && index is { Kind: TrackedKind.Local or TrackedKind.Parameter };
            if (!simple || span is null || index is null || FactTypes.FamilyOf(index.Type) != FactFamily.Integer)
            {
                return null;
            }

            return TrackedValue.ForElement(span, index, indexer.Type);
        }
    }
}
