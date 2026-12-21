using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>One specific .NET API, resolved from the compilation's references and compared as a symbol (never by a name).</summary>
    internal static class WellKnown
    {
        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<string, INamedTypeSymbol?>> SdkCache = new();

        /// <summary>Resolves a metadata name from the compilation's references only when the declaring assembly ships with the .NET SDK.</summary>
        public static INamedTypeSymbol? ResolveSdkType(Compilation compilation, string metadataName) =>
            SdkCache.GetValue(compilation, static _ => new ConcurrentDictionary<string, INamedTypeSymbol?>(StringComparer.Ordinal))
                .GetOrAdd(metadataName, name => compilation.GetTypeByMetadataName(name) is { } found && DotNetAssemblies.ShipsWithSdk(compilation, found.ContainingAssembly) ? found : null);

        /// <summary>True when the type (or its generic definition) is the SDK-shipped referenced type with that metadata name.</summary>
        public static bool IsSdkType(Compilation compilation, ITypeSymbol? type, string metadataName) =>
            type is not null && ResolveSdkType(compilation, metadataName) is { } known && SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, known);

        /// <summary>The same, resolved in the compilation the operation was bound in.</summary>
        public static bool IsSdkType(IOperation operation, ITypeSymbol? type, string metadataName) =>
            operation.SemanticModel?.Compilation is { } compilation && IsSdkType(compilation, type, metadataName);

        /// <summary>True when the symbol carries an attribute whose type is the SDK-shipped referenced attribute type with that metadata name.</summary>
        public static bool HasSdkAttribute(Compilation compilation, ISymbol symbol, string metadataName) =>
            symbol.GetAttributes().Any(attribute => IsSdkType(compilation, attribute.AttributeClass, metadataName));

        /// <summary>True when the method implements a member of one of the SDK-shipped referenced interfaces with those metadata names.</summary>
        public static bool ImplementsSdkInterface(Compilation compilation, IMethodSymbol method, params string[] interfaceNames)
        {
            if (method.ContainingType is not { } owner)
            {
                return false;
            }

            IMethodSymbol definition = method.OriginalDefinition;
            foreach (INamedTypeSymbol contract in owner.TypeKind == TypeKind.Interface ? owner.AllInterfaces.Add(owner) : owner.AllInterfaces)
            {
                if (!interfaceNames.Any(name => IsSdkType(compilation, contract, name)))
                {
                    continue;
                }

                foreach (IMethodSymbol member in contract.GetMembers().OfType<IMethodSymbol>())
                {
                    ISymbol? implementation = owner.TypeKind == TypeKind.Interface ? member : owner.FindImplementationForInterfaceMember(member);
                    if (SymbolEqualityComparer.Default.Equals(implementation?.OriginalDefinition, definition))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// True when the type is, by symbol identity, one of the named metadata types (a generic one by its definition): resolved from the
        /// compilation's references when one is at hand, else from the assembly that declares the type.
        /// </summary>
        public static bool IsType(ITypeSymbol? type, Compilation? compilation, params string[] metadataNames) =>
            type is not null
            && (compilation is null
                ? IsLibraryType(type, metadataNames)
                : metadataNames.Any(name => compilation.GetTypeByMetadataName(name) is { } known && SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, known)));

        /// <summary>True when the symbol is declared in a referenced assembly only, never in the analysed code.</summary>
        public static bool IsDeclaredInMetadata(ISymbol? symbol) =>
            symbol is not null && !symbol.Locations.IsEmpty && !symbol.Locations.Any(static location => location.IsInSource);

        /// <summary>
        /// True when the type is one of the named types of the assembly that declares it (a referenced assembly, never the analysed code):
        /// the type equals what that assembly resolves the metadata name to (a generic one by its definition). For when no compilation is at hand.
        /// </summary>
        public static bool IsLibraryType(ITypeSymbol? type, params string[] metadataNames)
        {
            if (type?.OriginalDefinition is not { } definition || definition.ContainingAssembly is not { } assembly || !IsDeclaredInMetadata(definition))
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

        /// <summary>True when the attribute class on the symbol is the named library attribute type.</summary>
        public static bool HasAttribute(ISymbol symbol, string metadataName, Compilation? compilation = null) =>
            symbol.GetAttributes().Any(attribute => IsType(attribute.AttributeClass, compilation, metadataName));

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
