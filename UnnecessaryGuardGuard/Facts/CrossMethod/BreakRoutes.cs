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
        private readonly ConcurrentDictionary<INamedTypeSymbol, bool> _uninvitedOrSubtypeCache = new(SymbolEqualityComparer.Default);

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

        /// <summary>The resolved routes that reach the member: its parameter, field or property.</summary>
        public IReadOnlyList<RouteEdge> EdgesOf(ISymbol member) =>
            _resolved.TryGetValue(KeyOf(member), out List<RouteEdge>? edges) ? edges : NoEdges;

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
            List<RouteSite>? found = null;
            for (int i = 0; i < _unresolved.Count; i++)
            {
                UnresolvedRoute route = _unresolved[i];
                if (route.Reaches(key) && (found is null || !route.Site.Equals(found[found.Count - sizeof(byte)])))
                {
                    (found ??= new List<RouteSite>()).Add(route.Site);
                }
            }

            return found is null ? NoSites : found;
        }

        internal void FreezeUnresolved()
        {
            if (_unresolved.Count > sizeof(byte))
            {
                _unresolved.Sort(static (first, second) => RouteSite.Compare(first.Site, second.Site));
            }
        }

        /// <summary>True when a deserializer or unconstructor route can fill <paramref name="type"/> or a type derived from it.</summary>
        public bool IsUninvitedOrHasUninvitedSubtype(INamedTypeSymbol type)
        {
            if (Uninvited.Count == 0)
            {
                return false;
            }

            INamedTypeSymbol original = type.OriginalDefinition;
            return Uninvited.ContainsKey(original)
                || _uninvitedOrSubtypeCache.GetOrAdd(original, candidate => Uninvited.Keys.Any(uninvited => IsOrDerivesFrom(uninvited, candidate)));
        }

        /// <summary>True when some route, resolved or (unless <paramref name="mode"/> assumes them a miss) unresolved, reaches the member.</summary>
        public bool IsReached(ISymbol member, RouteMode mode) =>
            EdgesOf(member).Count > 0 || (mode != RouteMode.AssumeUnresolvedMiss && UnresolvedSitesOf(member).Count > 0);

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

        private sealed class UnresolvedRoute
        {
            private readonly ISet<INamedTypeSymbol>? _scope;
            private readonly ReachMask _mask;

            public UnresolvedRoute(RouteSite site, ISet<INamedTypeSymbol>? scope, ReachMask mask)
            {
                Site = site;
                _scope = scope;
                _mask = mask;
            }

            public RouteSite Site { get; }

            public bool Reaches(ISymbol key)
            {
                INamedTypeSymbol? owner = key switch
                {
                    IParameterSymbol { ContainingSymbol: IMethodSymbol method } => method.ContainingType,
                    _ => key.ContainingType,
                };
                if (_scope is not null && (owner is null || !_scope.Contains(owner.OriginalDefinition)))
                {
                    return false;
                }

                switch (key)
                {
                    case IParameterSymbol { ContainingSymbol: IMethodSymbol method }:
                        return (_mask & ReachMask.Parameters) != ReachMask.None || ((_mask & ReachMask.ConstructorParameters) != ReachMask.None && method.MethodKind == MethodKind.Constructor);
                    case IFieldSymbol or IPropertySymbol:
                        return (_mask & ReachMask.Members) != ReachMask.None || ((_mask & ReachMask.InstanceMembers) != ReachMask.None && !key.IsStatic);
                    default:
                        return false;
                }
            }
        }
    }
}
