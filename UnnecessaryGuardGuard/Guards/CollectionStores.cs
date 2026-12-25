using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// A call that stores its argument into the collection it is called on: a member of a referenced .NET collection type (or of a type that
    /// implements one of its interfaces) that adds, inserts, enqueues, pushes or appends. The type is resolved from the compilation and
    /// compared as a symbol; the member name only selects among that type's own members.
    /// </summary>
    internal static class CollectionStores
    {
        private static readonly string[] Owners =
        {
            "System.Collections.Generic.ICollection`1",
            "System.Collections.IList",
            "System.Collections.Generic.IDictionary`2",
            "System.Collections.Generic.Queue`1",
            "System.Collections.Generic.Stack`1",
            "System.Collections.Concurrent.IProducerConsumerCollection`1",
            "System.Text.StringBuilder",
        };

        private static readonly string[] Members = { "Add", "TryAdd", "Insert", "AddRange", "Append", "AppendLine", "Enqueue", "Push" };

        /// <summary>False when a member written as <paramref name="written"/> cannot be a store, so it need not be bound.</summary>
        internal static bool MayBeStore(string written) => Array.IndexOf(Members, written) >= 0;

        internal static bool IsStore(Compilation compilation, IMethodSymbol method) =>
            MayBeStore(method.Name) && method.ContainingType is { } owner && IsCollectionType(compilation, owner);

        internal static bool IsStore(IInvocationOperation call) =>
            call.SemanticModel?.Compilation is { } compilation && IsStore(compilation, call.TargetMethod);

        /// <summary>A call of TryGetValue on a referenced IDictionary or IReadOnlyDictionary (or a type that implements one).</summary>
        internal static bool IsDictionaryLookup(IInvocationOperation call) =>
            call.SemanticModel?.Compilation is { } compilation
            && string.Equals(call.TargetMethod.Name, "TryGetValue", StringComparison.Ordinal)
            && call.TargetMethod.ContainingType is { } owner
            && (WellKnown.IsSdkType(compilation, owner, "System.Collections.Generic.IDictionary`2")
                || WellKnown.IsSdkType(compilation, owner, "System.Collections.Generic.IReadOnlyDictionary`2")
                || owner.AllInterfaces.Any(@interface => WellKnown.IsSdkType(compilation, @interface, "System.Collections.Generic.IDictionary`2")
                    || WellKnown.IsSdkType(compilation, @interface, "System.Collections.Generic.IReadOnlyDictionary`2")));

        private static bool IsCollectionType(Compilation compilation, INamedTypeSymbol owner)
        {
            foreach (string name in Owners)
            {
                if (WellKnown.IsSdkType(compilation, owner, name) || owner.AllInterfaces.Any(@interface => WellKnown.IsSdkType(compilation, @interface, name)))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
