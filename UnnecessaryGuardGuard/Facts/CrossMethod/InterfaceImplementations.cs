using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// The methods of a compilation's source that some type of it has as its implementation of an interface member, accessors
    /// included. That type need not be the one that declares the method: <c>class D : B, I</c> gives I's member to a method of B,
    /// and a call through I on a D runs it.
    /// </summary>
    internal static class InterfaceImplementations
    {
        private static readonly ConditionalWeakTable<Compilation, Lazy<Found>> Cache = new();

        private static Found Get(Compilation compilation) =>
            Cache.GetValue(compilation, static key => new Lazy<Found>(() => Collect(key), LazyThreadSafetyMode.ExecutionAndPublication)).Value;

        public static bool Includes(Compilation compilation, IMethodSymbol method) =>
            Get(compilation).Members.ContainsKey(method.OriginalDefinition);

        /// <summary>The interface members some type of the compilation has the method as its implementation of.</summary>
        public static IEnumerable<IMethodSymbol> MembersOf(Compilation compilation, IMethodSymbol method) =>
            Get(compilation).Members.TryGetValue(method.OriginalDefinition, out HashSet<IMethodSymbol>? members)
                ? members
                : Enumerable.Empty<IMethodSymbol>();

        /// <summary>True when an interface member the method is the implementation of comes from outside the compilation.</summary>
        public static bool IncludesOutside(Compilation compilation, IMethodSymbol method) =>
            Get(compilation).Outside.Contains(method.OriginalDefinition);

        /// <summary>The methods that some type of the compilation has as its implementation of the interface member.</summary>
        public static IEnumerable<IMethodSymbol> ImplementationsOf(Compilation compilation, IMethodSymbol member) =>
            Get(compilation).Implementations.TryGetValue(member.OriginalDefinition, out List<IMethodSymbol>? implementations)
                ? implementations
                : Enumerable.Empty<IMethodSymbol>();

        /// <summary>
        /// The method and every member it can be called through: each slot it overrides, and what some type gives any of them to.
        /// </summary>
        public static IEnumerable<IMethodSymbol> CalledThrough(Compilation compilation, IMethodSymbol method)
        {
            for (IMethodSymbol? slot = method.OriginalDefinition; slot is not null; slot = slot.OverriddenMethod?.OriginalDefinition)
            {
                yield return slot;
                foreach (IMethodSymbol member in MembersOf(compilation, slot))
                {
                    yield return member;
                }
            }
        }

        /// <summary>The methods that some type of the compilation has as its implementation of the interface member.</summary>
        public static IEnumerable<IMethodSymbol> ImplementationsOf(Compilation compilation, IMethodSymbol member) =>
            Cache.GetValue(compilation, Collect).Members
                .Where(pair => pair.Value.Contains(member.OriginalDefinition))
                .Select(static pair => pair.Key);

        /// <summary>
        /// The method and every member it can be called through: each slot it overrides, and what some type gives any of them to.
        /// </summary>
        public static IEnumerable<IMethodSymbol> CalledThrough(Compilation compilation, IMethodSymbol method)
        {
            for (IMethodSymbol? slot = method.OriginalDefinition; slot is not null; slot = slot.OverriddenMethod?.OriginalDefinition)
            {
                yield return slot;
                foreach (IMethodSymbol member in MembersOf(compilation, slot))
                {
                    yield return member;
                }
            }
        }

        private static Found Collect(Compilation compilation)
        {
            var found = new Found();
            var pending = new Stack<INamespaceOrTypeSymbol>();
            pending.Push(compilation.Assembly.GlobalNamespace);
            while (pending.Count > 0)
            {
                INamespaceOrTypeSymbol current = pending.Pop();
                foreach (INamespaceOrTypeSymbol member in current.GetMembers().OfType<INamespaceOrTypeSymbol>())
                {
                    pending.Push(member);
                }

                if (current is not INamedTypeSymbol type)
                {
                    continue;
                }

                foreach (IMethodSymbol required in type.AllInterfaces.SelectMany(contract => contract.GetMembers().OfType<IMethodSymbol>()))
                {
                    if (type.FindImplementationForInterfaceMember(required) is IMethodSymbol implementation)
                    {
                        IMethodSymbol implKey = implementation.OriginalDefinition;
                        IMethodSymbol requiredKey = required.OriginalDefinition;
                        if (!found.Members.TryGetValue(implKey, out HashSet<IMethodSymbol>? members))
                        {
                            members = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
                            found.Members.Add(implKey, members);
                        }

                        if (members.Add(requiredKey))
                        {
                            if (!found.Implementations.TryGetValue(requiredKey, out List<IMethodSymbol>? implementations))
                            {
                                implementations = new List<IMethodSymbol>();
                                found.Implementations.Add(requiredKey, implementations);
                            }

                            implementations.Add(implKey);
                        }

                        if (!SymbolEqualityComparer.Default.Equals(required.ContainingAssembly, compilation.Assembly))
                        {
                            _ = found.Outside.Add(implKey);
                        }
                    }
                }
            }

            return found;
        }

        private sealed class Found
        {
            public Dictionary<IMethodSymbol, HashSet<IMethodSymbol>> Members { get; } = new(SymbolEqualityComparer.Default);

            public Dictionary<IMethodSymbol, List<IMethodSymbol>> Implementations { get; } = new(SymbolEqualityComparer.Default);

            public HashSet<IMethodSymbol> Outside { get; } = new(SymbolEqualityComparer.Default);
        }
    }
}
