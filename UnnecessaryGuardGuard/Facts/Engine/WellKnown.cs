using System.Linq;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>One specific .NET API, resolved from the compilation's references and compared as a symbol (never by a name).</summary>
    internal static class WellKnown
    {
        /// <summary>True when the type is, by symbol identity, one of the named metadata types of the compilation (a generic one by its definition).</summary>
        public static bool IsType(ITypeSymbol? type, Compilation? compilation, params string[] metadataNames) =>
            type is not null
            && (IsCoreType(type, metadataNames)
                || (compilation is not null
                    && metadataNames.Any(name => compilation.GetTypeByMetadataName(name) is { } known && SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, known))));

        /// <summary>
        /// True when the symbol is declared in the assembly that defines <c>System.Object</c> (the compilation's core library, the one
        /// Roslyn gives the special types), not in the analysed code and not in a package that declares a look-alike.
        /// </summary>
        public static bool IsCoreLibrary(ISymbol? symbol) => symbol?.ContainingAssembly is { } assembly && IsCoreAssembly(assembly);

        private static bool IsCoreAssembly(IAssemblySymbol assembly) =>
            assembly.GetTypeByMetadataName("System.Object") is { SpecialType: SpecialType.System_Object };

        /// <summary>
        /// True when the type is the named type of the referenced assembly that declares it (a metadata assembly, never the analysed
        /// code): the type equals what that assembly resolves the metadata name to. For a type outside the core library, when no
        /// compilation is at hand.
        /// </summary>
        public static bool IsReferencedType(ITypeSymbol? type, string metadataName) =>
            type?.OriginalDefinition is { } definition
            && definition.ContainingAssembly is { } assembly
            && !definition.Locations.Any(static location => location.IsInSource)
            && assembly.GetTypeByMetadataName(metadataName) is { } known
            && SymbolEqualityComparer.Default.Equals(definition, known);

        /// <summary>True when the type is, by symbol identity, one of the named types of the core library (a generic one by its definition).</summary>
        public static bool IsCoreType(ITypeSymbol? type, params string[] metadataNames)
        {
            if (type?.OriginalDefinition is not { } definition || definition.ContainingAssembly is not { } assembly || !IsCoreAssembly(assembly))
            {
                return false;
            }

            foreach (string name in metadataNames)
            {
                if (assembly.GetTypeByMetadataName(name) is { } known && SymbolEqualityComparer.Default.Equals(definition, known))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// True when the property is the length of an array, a string, a Span, ReadOnlySpan, Memory, ReadOnlyMemory or ImmutableArray, or
        /// the Count of ICollection, ICollection&lt;T&gt; or IReadOnlyCollection&lt;T&gt; (as the property that implements it on the
        /// instance's type): each is documented as the number of elements, never negative. The property is a library member, not
        /// code of the analysed compilation. Arrays and strings are known without a compilation, by their special type.
        /// </summary>
        public static bool IsMeasure(IPropertySymbol property, ITypeSymbol? instanceType, Compilation? compilation, bool countToo = true)
        {
            if (property.IsIndexer || property.Locations.Any(static location => location.IsInSource))
            {
                return false;
            }

            ITypeSymbol owner = property.ContainingType;
            if (string.Equals(property.Name, "Length", System.StringComparison.Ordinal))
            {
                return owner.SpecialType is SpecialType.System_Array or SpecialType.System_String
                    || IsType(owner, compilation, "System.Span`1", "System.ReadOnlySpan`1", "System.Memory`1", "System.ReadOnlyMemory`1", "System.Collections.Immutable.ImmutableArray`1");
            }

            return countToo
                && compilation is not null
                && string.Equals(property.Name, "Count", System.StringComparison.Ordinal)
                && Limits.IdentityUse.ImplementsCollectionCount(property, instanceType ?? owner, compilation);
        }

        /// <summary>True for the named property of <c>Nullable&lt;T&gt;</c> (HasValue or Value): the member of the special type itself.</summary>
        public static bool IsNullableProperty(IPropertySymbol property, string member) =>
            property.ContainingType is { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T }
            && string.Equals(property.Name, member, System.StringComparison.Ordinal);

        /// <summary>True for the IsEmpty of a Span, ReadOnlySpan, Memory, ReadOnlyMemory or ImmutableArray: true exactly when the length is 0.</summary>
        public static bool IsEmptiness(IPropertySymbol property, Compilation? compilation) =>
            !property.IsIndexer
            && string.Equals(property.Name, "IsEmpty", System.StringComparison.Ordinal)
            && !property.Locations.Any(static location => location.IsInSource)
            && IsType(property.ContainingType, compilation, "System.Span`1", "System.ReadOnlySpan`1", "System.Memory`1", "System.ReadOnlyMemory`1", "System.Collections.Immutable.ImmutableArray`1");

        /// <summary>The compilation an operation belongs to, or null for a detached operation.</summary>
        public static Compilation? CompilationOf(IOperation operation) => operation.SemanticModel?.Compilation;
    }
}
