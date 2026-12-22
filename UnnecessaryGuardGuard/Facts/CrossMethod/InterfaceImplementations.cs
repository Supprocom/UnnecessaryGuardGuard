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
        private static readonly ConditionalWeakTable<Compilation, Lazy<HashSet<IMethodSymbol>>> Cache = new();

        public static bool Includes(Compilation compilation, IMethodSymbol method) =>
            Cache.GetValue(compilation, static key => new Lazy<HashSet<IMethodSymbol>>(() => Collect(key), LazyThreadSafetyMode.ExecutionAndPublication))
                .Value.Contains(method.OriginalDefinition);

        private static HashSet<IMethodSymbol> Collect(Compilation compilation)
        {
            var found = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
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
                        _ = found.Add(implementation.OriginalDefinition);
                    }
                }
            }

            return found;
        }
    }
}
