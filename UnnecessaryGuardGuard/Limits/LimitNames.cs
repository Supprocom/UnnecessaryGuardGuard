using System;
using System.Text;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>Names of types and methods as the limits rules match them: namespace and type names without generic arity.</summary>
    internal static class LimitNames
    {
        /// <summary>The full name of a type without type parameters, for example <c>System.Collections.Generic.List</c>.</summary>
        public static string QualifiedName(ITypeSymbol? type)
        {
            if (type is null)
            {
                return string.Empty;
            }

            var name = new StringBuilder(type.Name);
            for (var outer = type.ContainingType; outer is not null; outer = outer.ContainingType)
            {
                name.Insert(0, outer.Name + ".");
            }

            var ns = type.ContainingNamespace;
            return ns is null || ns.IsGlobalNamespace ? name.ToString() : ns.ToDisplayString() + "." + name;
        }

        /// <summary>The full name of a method: its containing type's full name, a dot and the method name.</summary>
        public static string QualifiedName(IMethodSymbol method) => QualifiedName(method.ContainingType) + "." + method.Name;

        /// <summary>True when the type or one of its base types has this full name.</summary>
        public static bool IsOrDerivesFrom(ITypeSymbol? type, string qualifiedName)
        {
            for (var current = type; current is not null; current = current.BaseType)
            {
                if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(current, qualifiedName))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>True when the identifier has <paramref name="word"/> as a word part, in any case (<c>millisecondsTimeout</c>, <c>TimeoutMs</c>, <c>CONNECT_TIMEOUT</c>).</summary>
        public static bool HasWordPart(string identifier, string word)
        {
            var part = new StringBuilder();
            for (var i = 0; i <= identifier.Length; i++)
            {
                var c = i < identifier.Length ? identifier[i] : '_';
                var boundary = !char.IsLetterOrDigit(c)
                    || (i > 0 && i < identifier.Length && char.IsUpper(c) && char.IsLower(identifier[i - 1]));
                if (boundary)
                {
                    if (string.Equals(part.ToString(), word, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }

                    part.Clear();
                }

                if (char.IsLetterOrDigit(c) && i < identifier.Length)
                {
                    part.Append(c);
                }
            }

            return false;
        }
    }
}
