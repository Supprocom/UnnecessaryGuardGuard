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
        // The lazy value is what makes it one walk: the table alone may run its factory on several threads at once.
        private static readonly ConditionalWeakTable<Compilation, Lazy<Found>> Cache = new();

        private static Found Of(Compilation compilation) =>
            Cache.GetValue(compilation, static key => new Lazy<Found>(() => Collect(key), LazyThreadSafetyMode.ExecutionAndPublication)).Value;

        public static bool Includes(Compilation compilation, IMethodSymbol method) =>
            Of(compilation).Members.ContainsKey(method.OriginalDefinition);

        /// <summary>The interface members some type of the compilation has the method as its implementation of.</summary>
        public static IEnumerable<IMethodSymbol> MembersOf(Compilation compilation, IMethodSymbol method) =>
            Of(compilation).Members.TryGetValue(method.OriginalDefinition, out HashSet<IMethodSymbol>? members)
                ? members
                : Enumerable.Empty<IMethodSymbol>();

        /// <summary>True when an interface member the method is the implementation of comes from outside the compilation.</summary>
        public static bool IncludesOutside(Compilation compilation, IMethodSymbol method) =>
            Of(compilation).Outside.Contains(method.OriginalDefinition);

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
                        if (!found.Members.TryGetValue(implementation.OriginalDefinition, out HashSet<IMethodSymbol>? members))
                        {
                            members = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
                            found.Members.Add(implementation.OriginalDefinition, members);
                        }

                        _ = members.Add(required.OriginalDefinition);
                        if (!SymbolEqualityComparer.Default.Equals(required.ContainingAssembly, compilation.Assembly))
                        {
                            _ = found.Outside.Add(implementation.OriginalDefinition);
                        }
                    }
                }
            }

            return found;
        }

        private sealed class Found
        {
            public Dictionary<IMethodSymbol, HashSet<IMethodSymbol>> Members { get; } = new(SymbolEqualityComparer.Default);

            public HashSet<IMethodSymbol> Outside { get; } = new(SymbolEqualityComparer.Default);
        }
    }
}
