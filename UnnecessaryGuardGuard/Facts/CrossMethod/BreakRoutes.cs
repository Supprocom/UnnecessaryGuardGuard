using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>Whether a member can be written by a resolved/uninvited route, only by an unresolved route, or by neither.</summary>
    internal enum RouteWriteKind : byte
    {
        None = 0,
        UnresolvedOnly = 1,
        Definite = 2,
    }

    /// <summary>
    /// The routes in the analysed code that can break a fact about a member (spec: the route rule). A caller or write fact about a
    /// member stops proving a guard unnecessary only where one of these can reach the member. A route whose target is known is
    /// resolved: it is one more caller or writer of the member. A route whose target is not known is unresolved: it counts as every
    /// member it could reach.
    /// </summary>
    internal sealed partial class BreakRoutes
    {
        private static readonly IReadOnlyList<RouteEdge> NoEdges = Array.Empty<RouteEdge>();
        private static readonly IReadOnlyList<RouteSite> NoSites = Array.Empty<RouteSite>();

        private readonly Dictionary<ISymbol, List<RouteEdge>> _resolved = new(SymbolEqualityComparer.Default);
        private readonly List<UnresolvedRoute> _unresolved = new();
        private readonly Dictionary<IFieldSymbol, List<RouteSite>> _sharedByCode = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<IFieldSymbol, List<RouteSite>> _sharedByLibrary = new(SymbolEqualityComparer.Default);
        private readonly List<RouteSite> _sharesAll = new();
        private readonly HashSet<IFieldSymbol> _writtenOutsideConstructors = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<ISymbol, IReadOnlyList<RouteSite>> _unresolvedCache = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<ISymbol, RouteWriteKind> _writeKindCache = new(SymbolEqualityComparer.Default);
        private List<UnresolvedRoute>? _globalUnresolved;
        private ReachMask _globalUnresolvedMask;
        private Dictionary<INamedTypeSymbol, ScopedUnresolved>? _scopedUnresolved;
        private HashSet<INamedTypeSymbol>? _uninvitedAndAncestors;

        private BreakRoutes()
        {
        }

        /// <summary>No route at all.</summary>
        public static BreakRoutes Empty { get; } = new BreakRoutes();

        /// <summary>The types a deserializer, creation without a constructor or a declaration can fill with any value, and where.</summary>
        public Dictionary<INamedTypeSymbol, List<RouteSite>> Uninvited { get; } = new(SymbolEqualityComparer.Default);

        // What is given to Unsafe, interop or an extern method, or has its address taken: that code can reach the object's fields.
        private readonly HashSet<ITypeSymbol> _handedToMemoryCode = new(SymbolEqualityComparer.Default);

        /// <summary>True when an instance of the class may be handed to code that writes memory, under its own type or one it has.</summary>
        public bool MayBeHandedToMemoryCode(INamedTypeSymbol type) =>
            _handedToMemoryCode.Any(handed => handed is not INamedTypeSymbol named
                || named.SpecialType == SpecialType.System_Object
                || IsOrDerivesFrom(type, named)
                || IsOrDerivesFrom(named, type)
                || type.AllInterfaces.Any(held => SymbolEqualityComparer.Default.Equals(held.OriginalDefinition, named.OriginalDefinition)));

        private static bool IsOrDerivesFrom(INamedTypeSymbol type, INamedTypeSymbol ancestor)
        {
            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, ancestor.OriginalDefinition))
                {
                    return true;
                }
            }

            return false;
        }

        private void HandToMemoryCode(ITypeSymbol? type)
        {
            while (type is IArrayTypeSymbol array)
            {
                type = array.ElementType;
            }

            if (type is { IsValueType: false, SpecialType: not SpecialType.System_String })
            {
                _ = _handedToMemoryCode.Add(type);
            }
        }

        /// <summary>True when some route has a target that cannot be resolved (a reflection call, a deserializer, an unsafe write or a start the code does not name).</summary>
        public bool HasUnresolved => _unresolved.Count > 0 || _sharesAll.Count > 0;

        /// <summary>True when any resolved, uninvited, or unresolved route exists that could write a field or property.</summary>
        internal bool HasPotentialMemberWriteRoutes => _resolved.Count > 0 || Uninvited.Count > 0 || _unresolved.Count > 0;

        /// <summary>The resolved routes that reach the member: its parameter, field or property.</summary>
        public IReadOnlyList<RouteEdge> EdgesOf(ISymbol member) =>
            _resolved.TryGetValue(KeyOf(member), out List<RouteEdge>? edges) ? edges : NoEdges;

        internal bool HasEdgesForKey(ISymbol key) => _resolved.ContainsKey(key);

        /// <summary>True when any unresolved route may reach the member, without allocating a site list.</summary>
        public bool HasUnresolvedFor(ISymbol member) =>
            _unresolved.Count > 0 && HasUnresolvedForKey(KeyOf(member));

        internal bool HasUnresolvedForKey(ISymbol key)
        {
            if (_unresolved.Count == 0)
            {
                return false;
            }

            ReachMask accepted = MatchesMaskOf(key);
            if (accepted == ReachMask.None)
            {
                return false;
            }

            if ((_globalUnresolvedMask & accepted) != ReachMask.None)
            {
                return true;
            }

            ScopedUnresolved? scoped = GetScopedUnresolved(key);
            return scoped is not null && (scoped.Mask & accepted) != ReachMask.None;
        }

        internal RouteWriteKind WriteKindOfKey(ISymbol key)
        {
            if (!HasPotentialMemberWriteRoutes)
            {
                return RouteWriteKind.None;
            }

            return _writeKindCache.TryGetValue(key, out RouteWriteKind cached)
                ? cached
                : _writeKindCache.GetOrAdd(key, ComputeWriteKind);
        }

        private RouteWriteKind ComputeWriteKind(ISymbol key)
        {
            if (_resolved.ContainsKey(key)
                || (!key.IsStatic && key.ContainingType is { } owner && IsUninvitedOrHasUninvitedSubtype(owner)))
            {
                return RouteWriteKind.Definite;
            }

            return HasUnresolvedForKey(key) ? RouteWriteKind.UnresolvedOnly : RouteWriteKind.None;
        }

        /// <summary>The unresolved routes that may reach the member, in file and line order.</summary>
        public IReadOnlyList<RouteSite> UnresolvedSitesOf(ISymbol member)
        {
            if (_unresolved.Count == 0)
            {
                return NoSites;
            }

            ISymbol key = KeyOf(member);
            return _unresolvedCache.TryGetValue(key, out IReadOnlyList<RouteSite>? existing)
                ? existing
                : _unresolvedCache.GetOrAdd(key, ComputeUnresolvedSites);
        }

        private IReadOnlyList<RouteSite> ComputeUnresolvedSites(ISymbol key)
        {
            ReachMask accepted = MatchesMaskOf(key);
            if (accepted == ReachMask.None)
            {
                return NoSites;
            }

            List<UnresolvedRoute>? global = (_globalUnresolvedMask & accepted) != ReachMask.None ? _globalUnresolved : null;
            ScopedUnresolved? scopedEntry = GetScopedUnresolved(key);
            List<UnresolvedRoute>? scoped = scopedEntry is not null && (scopedEntry.Mask & accepted) != ReachMask.None ? scopedEntry.Routes : null;
            if (global is null)
            {
                return scoped is null ? NoSites : FilterUnresolvedSites(scoped, accepted);
            }

            return scoped is null
                ? FilterUnresolvedSites(global, accepted)
                : MergeUnresolvedSites(global, scoped, accepted);
        }

        private static IReadOnlyList<RouteSite> FilterUnresolvedSites(List<UnresolvedRoute> routes, ReachMask accepted)
        {
            List<RouteSite>? found = null;
            RouteSite? lastAdded = null;
            for (int i = 0; i < routes.Count; i++)
            {
                UnresolvedRoute route = routes[i];
                if (route.MatchesMask(accepted) && (lastAdded is null || !route.Site.Equals(lastAdded)))
                {
                    lastAdded = route.Site;
                    (found ??= new List<RouteSite>()).Add(lastAdded);
                }
            }

            return found is null ? NoSites : found;
        }

        private static IReadOnlyList<RouteSite> MergeUnresolvedSites(List<UnresolvedRoute> global, List<UnresolvedRoute> scoped, ReachMask accepted)
        {
            List<RouteSite>? found = null;
            RouteSite? lastAdded = null;
            int g = 0;
            int s = 0;
            while (g < global.Count || s < scoped.Count)
            {
                UnresolvedRoute route = s >= scoped.Count || (g < global.Count && global[g].Order < scoped[s].Order)
                    ? global[g++]
                    : scoped[s++];
                if (route.MatchesMask(accepted) && (lastAdded is null || !route.Site.Equals(lastAdded)))
                {
                    lastAdded = route.Site;
                    (found ??= new List<RouteSite>()).Add(lastAdded);
                }
            }

            return found is null ? NoSites : found;
        }

        private ScopedUnresolved? GetScopedUnresolved(ISymbol key)
        {
            if (_scopedUnresolved is null)
            {
                return null;
            }

            INamedTypeSymbol? owner = key switch
            {
                IParameterSymbol { ContainingSymbol: IMethodSymbol method } => method.ContainingType,
                _ => key.ContainingType,
            };
            return owner is not null && _scopedUnresolved.TryGetValue(owner.OriginalDefinition, out ScopedUnresolved? entry)
                ? entry
                : null;
        }

        private static ReachMask MatchesMaskOf(ISymbol key) =>
            key switch
            {
                IParameterSymbol { ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.Constructor } } => ReachMask.Parameters | ReachMask.ConstructorParameters,
                IParameterSymbol { ContainingSymbol: IMethodSymbol } => ReachMask.Parameters,
                IFieldSymbol or IPropertySymbol => key.IsStatic ? ReachMask.Members : ReachMask.Members | ReachMask.InstanceMembers,
                _ => ReachMask.None,
            };

        internal void FreezeUnresolved()
        {
            if (_unresolved.Count > sizeof(byte))
            {
                _unresolved.Sort(static (first, second) => RouteSite.Compare(first.Site, second.Site));
            }

            if (_unresolved.Count > 0)
            {
                PartitionUnresolved();
            }

            if (Uninvited.Count > 0)
            {
                var set = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
                foreach (INamedTypeSymbol uninvited in Uninvited.Keys)
                {
                    for (INamedTypeSymbol? current = uninvited; current is not null; current = current.BaseType)
                    {
                        if (!set.Add(current.OriginalDefinition))
                        {
                            break;
                        }
                    }
                }

                _uninvitedAndAncestors = set;
            }
        }

        private void PartitionUnresolved()
        {
            List<UnresolvedRoute>? global = null;
            ReachMask globalMask = ReachMask.None;
            Dictionary<INamedTypeSymbol, ScopedUnresolved>? scoped = null;
            for (int i = 0; i < _unresolved.Count; i++)
            {
                UnresolvedRoute route = _unresolved[i];
                route.Order = i;
                if (route.Scope is null)
                {
                    (global ??= new List<UnresolvedRoute>()).Add(route);
                    globalMask |= route.Mask;
                }
                else
                {
                    scoped ??= new Dictionary<INamedTypeSymbol, ScopedUnresolved>(SymbolEqualityComparer.Default);
                    foreach (INamedTypeSymbol type in route.Scope)
                    {
                        INamedTypeSymbol original = type.OriginalDefinition;
                        if (!scoped.TryGetValue(original, out ScopedUnresolved? entry))
                        {
                            entry = new ScopedUnresolved();
                            scoped.Add(original, entry);
                        }

                        if (!ReferenceEquals(entry.LastAdded, route))
                        {
                            entry.LastAdded = route;
                            entry.Routes.Add(route);
                            entry.Mask |= route.Mask;
                        }
                    }
                }
            }

            _globalUnresolved = global;
            _globalUnresolvedMask = globalMask;
            _scopedUnresolved = scoped;
        }

        /// <summary>True when a deserializer or unconstructor route can fill <paramref name="type"/> or a type derived from it.</summary>
        public bool IsUninvitedOrHasUninvitedSubtype(INamedTypeSymbol type) =>
            _uninvitedAndAncestors is { } set && set.Contains(type.OriginalDefinition);

        /// <summary>True when some route, resolved or (unless <paramref name="mode"/> assumes them a miss) unresolved, reaches the member.</summary>
        public bool IsReached(ISymbol member, RouteMode mode)
        {
            ISymbol key = KeyOf(member);
            return _resolved.ContainsKey(key) || (mode != RouteMode.AssumeUnresolvedMiss && HasUnresolvedForKey(key));
        }

        /// <summary>True when the field may be accessed by several threads while one of them writes it, by a route whose target is known.</summary>
        public bool IsSharedResolved(IFieldSymbol field, RouteMode mode)
        {
            IFieldSymbol key = field.OriginalDefinition;
            return _sharedByCode.ContainsKey(key) || (mode != RouteMode.AssumeEntriesClosed && _sharedByLibrary.ContainsKey(key));
        }

        /// <summary>The unresolved starts that make the field shared (a start whose delegate is not known), in file and line order.</summary>
        public IReadOnlyList<RouteSite> SharedUnresolvedSitesOf(IFieldSymbol field)
        {
            if (_sharesAll.Count == 0 || field.IsReadOnly || field.IsConst || !_writtenOutsideConstructors.Contains(field.OriginalDefinition))
            {
                return NoSites;
            }

            return _sharesAll;
        }

        /// <summary>The sites of the resolved routes that share the field, in file and line order.</summary>
        public IReadOnlyList<RouteSite> SharedSitesOf(IFieldSymbol field)
        {
            IFieldSymbol key = field.OriginalDefinition;
            var sites = new List<RouteSite>();
            if (_sharedByCode.TryGetValue(key, out List<RouteSite>? byCode))
            {
                sites.AddRange(byCode);
            }

            if (_sharedByLibrary.TryGetValue(key, out List<RouteSite>? byLibrary))
            {
                sites.AddRange(byLibrary);
            }

            sites.Sort(RouteSite.Compare);
            return sites;
        }

        /// <summary>The key a member is filed under: the original definition; an auto-property's backing field is its property.</summary>
        internal static ISymbol KeyOf(ISymbol member) =>
            member switch
            {
                IFieldSymbol { AssociatedSymbol: IPropertySymbol property } => property.OriginalDefinition,
                _ => member.OriginalDefinition,
            };

        private void AddEdge(ISymbol member, RouteSite site, RouteValue? value)
        {
            ISymbol key = KeyOf(member);
            if (!_resolved.TryGetValue(key, out List<RouteEdge>? edges))
            {
                edges = new List<RouteEdge>();
                _resolved.Add(key, edges);
            }

            edges.Add(new RouteEdge(site, value));
        }

        private void AddUnresolved(RouteSite site, ISet<INamedTypeSymbol>? scope, ReachMask mask) =>
            _unresolved.Add(new UnresolvedRoute(site, scope, mask));

        private sealed class ScopedUnresolved
        {
            public List<UnresolvedRoute> Routes { get; } = new();

            public ReachMask Mask { get; set; }

            public UnresolvedRoute? LastAdded { get; set; }
        }

        private sealed class UnresolvedRoute
        {
            public UnresolvedRoute(RouteSite site, ISet<INamedTypeSymbol>? scope, ReachMask mask)
            {
                Site = site;
                Scope = scope;
                Mask = mask;
            }

            public RouteSite Site { get; }

            public ISet<INamedTypeSymbol>? Scope { get; }

            public ReachMask Mask { get; }

            public int Order { get; set; }

            public bool MatchesMask(ReachMask accepted) => (Mask & accepted) != ReachMask.None;
        }
    }
}
