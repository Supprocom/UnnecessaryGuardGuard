using System;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>Boundaries (spec 2.4): methods and constructors marked with UnnecessaryGuardGuard.GuardBoundaryAttribute.</summary>
    internal static class Boundaries
    {
        public const string AttributeFullName = "UnnecessaryGuardGuard.GuardBoundaryAttribute";

        /// <summary>True when <see cref="AttributeFullName"/> exists in <paramref name="compilation"/> or its referenced assemblies.</summary>
        public static bool ExistsIn(Compilation compilation) =>
            !compilation.GetTypesByMetadataName(AttributeFullName).IsEmpty;

        /// <summary>True when the method itself carries the attribute, matched by full name.</summary>
        public static bool IsBoundary(IMethodSymbol method)
        {
            foreach (var attribute in method.GetAttributes())
            {
                if (attribute.AttributeClass is { } type && type.ContainingAssembly?.GetTypeByMetadataName(AttributeFullName) is { } known && SymbolEqualityComparer.Default.Equals(type, known))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// The member whose body holds code in <paramref name="symbol"/>: local functions and lambdas lead to the method
        /// they are written in. Null when there is none.
        /// </summary>
        public static IMethodSymbol? EnclosingMember(ISymbol? symbol)
        {
            var current = symbol;
            while (current is IMethodSymbol method && method.MethodKind is MethodKind.LocalFunction or MethodKind.AnonymousFunction)
            {
                current = method.ContainingSymbol;
            }

            return current as IMethodSymbol;
        }

        /// <summary>True for code inside a boundary: its body, with its local functions and lambdas.</summary>
        public static bool IsInsideBoundary(ISymbol? containingSymbol) =>
            EnclosingMember(containingSymbol) is { } member && IsBoundary(member);
    }
}
