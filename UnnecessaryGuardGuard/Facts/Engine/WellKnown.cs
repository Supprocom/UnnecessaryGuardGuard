using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>One specific .NET API, resolved from the compilation's references and compared as a symbol (never by a name).</summary>
    internal static class WellKnown
    {
        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<string, INamedTypeSymbol?>> SdkCache = new();
        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<string, INamedTypeSymbol?>> CompilationTypeCache = new();
        private static readonly ConditionalWeakTable<IAssemblySymbol, ConcurrentDictionary<string, INamedTypeSymbol?>> AssemblyTypeCache = new();
        private static readonly ConditionalWeakTable<ISymbol, object> LocationStateCache = new();
        private static readonly ConditionalWeakTable<ITypeSymbol, object> SaturatedStructCache = new();
        private static readonly object StateMetadata = new();
        private static readonly object StateInSource = new();
        private static readonly object StateEmpty = new();
        private static readonly object BoxTrue = new();
        private static readonly object BoxFalse = new();

        /// <summary>Resolves a metadata name from the compilation's references only when the declaring assembly ships with the .NET SDK.</summary>
        public static INamedTypeSymbol? ResolveSdkType(Compilation compilation, string metadataName) =>
            SdkCache.GetValue(compilation, static _ => new ConcurrentDictionary<string, INamedTypeSymbol?>(StringComparer.Ordinal))
                .GetOrAdd(metadataName, name => Only(compilation.GetTypesByMetadataName(name).Where(found => DotNetAssemblies.ShipsWithSdk(compilation, found.ContainingAssembly))));

        /// <summary>
        /// The compilation's type of that metadata name. A library may bring its own copy of a type, so that the compiler gives no
        /// answer for the name alone: then it is the one that ships with the .NET SDK, else the one public one. Null when there is no
        /// such one.
        /// </summary>
        public static INamedTypeSymbol? ResolveType(Compilation compilation, string metadataName) =>
            CompilationTypeCache.GetValue(compilation, static _ => new ConcurrentDictionary<string, INamedTypeSymbol?>(StringComparer.Ordinal))
                .GetOrAdd(metadataName, name => compilation.GetTypeByMetadataName(name)
                    ?? ResolveSdkType(compilation, name)
                    ?? Only(compilation.GetTypesByMetadataName(name).Where(static found => found.DeclaredAccessibility == Accessibility.Public)));

        private static INamedTypeSymbol? Only(IEnumerable<INamedTypeSymbol> found)
        {
            INamedTypeSymbol? only = null;
            foreach (var type in found)
            {
                if (only is not null)
                {
                    return null;
                }

                only = type;
            }

            return only;
        }

        /// <summary>
        /// True when the type is what its OWN assembly, the analysed code or a referenced one, gives for that metadata name. For an
        /// attribute a project declares itself, as every project that uses it does: several referenced assemblies may each hold one.
        /// </summary>
        public static bool IsOwnType(ITypeSymbol? type, string metadataName) =>
            type?.OriginalDefinition is { ContainingAssembly: { } assembly } definition
            && ResolveAssemblyType(assembly, metadataName) is { } known
            && SymbolEqualityComparer.Default.Equals(definition, known);

        private static INamedTypeSymbol? ResolveAssemblyType(IAssemblySymbol assembly, string metadataName) =>
            AssemblyTypeCache.GetValue(assembly, static _ => new ConcurrentDictionary<string, INamedTypeSymbol?>(StringComparer.Ordinal))
                .GetOrAdd(metadataName, assembly.GetTypeByMetadataName);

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
        public static bool ImplementsSdkInterface(Compilation compilation, IMethodSymbol method, params string[] interfaceNames) =>
            method.ContainingType is { } owner
            && (owner.TypeKind == TypeKind.Interface ? owner.AllInterfaces.Add(owner) : owner.AllInterfaces)
                .Where(contract => interfaceNames.Any(name => IsSdkType(compilation, contract, name)))
                .SelectMany(static contract => contract.GetMembers().OfType<IMethodSymbol>())
                .Any(member =>
                {
                    ISymbol? implementation = owner.TypeKind == TypeKind.Interface ? member : owner.FindImplementationForInterfaceMember(member);
                    return SymbolEqualityComparer.Default.Equals(implementation?.OriginalDefinition, method.OriginalDefinition);
                });

        /// <summary>True when the type is, by symbol identity, the named metadata type.</summary>
        public static bool IsType(ITypeSymbol? type, Compilation? compilation, string metadataName)
        {
            if (type is null)
            {
                return false;
            }

            if (compilation is null)
            {
                return IsLibraryType(type, metadataName);
            }

            return ResolveType(compilation, metadataName) is { } known
                && SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, known);
        }

        /// <summary>True when the type is, by symbol identity, either of the two named metadata types.</summary>
        public static bool IsType(ITypeSymbol? type, Compilation? compilation, string firstName, string secondName) =>
            IsType(type, compilation, firstName) || IsType(type, compilation, secondName);

        /// <summary>
        /// True when the type is, by symbol identity, one of the named metadata types (a generic one by its definition): resolved from the
        /// compilation's references when one is at hand, else from the assembly that declares the type.
        /// </summary>
        public static bool IsType(ITypeSymbol? type, Compilation? compilation, params string[] metadataNames)
        {
            if (type is null)
            {
                return false;
            }

            if (compilation is null)
            {
                return IsLibraryType(type, metadataNames);
            }

            ITypeSymbol definition = type.OriginalDefinition;
            for (int i = 0; i < metadataNames.Length; i++)
            {
                if (ResolveType(compilation, metadataNames[i]) is { } known
                    && SymbolEqualityComparer.Default.Equals(definition, known))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>True when any declaration of the symbol lies in source code of the compilation.</summary>
        public static bool HasSourceLocation(ISymbol? symbol, Compilation compilation)
        {
            if (symbol is null || !symbol.IsDeclaredIn(compilation))
            {
                return false;
            }

            if (!symbol.DeclaringSyntaxReferences.IsEmpty)
            {
                return true;
            }

            return ReferenceEquals(LocationStateCache.GetValue(symbol, ClassifyLocationState), StateInSource);
        }

        /// <summary>True when the symbol is declared in a referenced assembly only, never in the analysed code.</summary>
        public static bool IsDeclaredInMetadata(ISymbol? symbol, Compilation compilation) =>
            symbol is not null && !symbol.Locations.IsEmpty && !HasSourceLocation(symbol, compilation);

        private static object ClassifyLocationState(ISymbol target)
        {
            var locations = target.Locations;
            if (locations.IsEmpty)
            {
                return StateEmpty;
            }

            for (int i = 0; i < locations.Length; i++)
            {
                if (locations[i].IsInSource)
                {
                    return StateInSource;
                }
            }

            return StateMetadata;
        }

        /// <summary>
        /// True for a non-nullable value type outside the integer, float and measure domains: every reachable non-empty
        /// <see cref="ValueFact"/> of this type is <see cref="FactTypes.TopOf"/>.
        /// </summary>
        public static bool IsAlwaysSaturatedStruct(ITypeSymbol? type) =>
            type is { IsValueType: true }
            && ReferenceEquals(SaturatedStructCache.GetValue(type, ClassifySaturatedStruct), BoxTrue);

        private static object ClassifySaturatedStruct(ITypeSymbol target) =>
            FactTypes.IsNullableValue(target)
                || FactTypes.FamilyOf(target) != FactFamily.Other
                || IsType(target, compilation: null, EmptinessTypes)
                || ImplementsCollectionMeasureInterface(target)
                ? BoxFalse
                : BoxTrue;

        private static bool ImplementsCollectionMeasureInterface(ITypeSymbol target)
        {
            var interfaces = target.AllInterfaces;
            for (int i = 0; i < interfaces.Length; i++)
            {
                if (IsLibraryType(interfaces[i], CollectionMeasureInterfaces))
                {
                    return true;
                }
            }

            return false;
        }

        private static readonly string[] CollectionMeasureInterfaces =
        {
            "System.Collections.ICollection",
            "System.Collections.Generic.ICollection`1",
            "System.Collections.Generic.IReadOnlyCollection`1",
        };

        /// <summary>Single-name overload avoiding params array allocation.</summary>
        public static bool IsLibraryType(ITypeSymbol? type, string metadataName) =>
            type?.OriginalDefinition is { ContainingAssembly: { } assembly } definition
            && DotNetAssemblies.IsSignedAsDotNet(definition)
            && ResolveAssemblyType(assembly, metadataName) is { } known
            && SymbolEqualityComparer.Default.Equals(definition, known);

        /// <summary>Two-name overload avoiding params array allocation.</summary>
        public static bool IsLibraryType(ITypeSymbol? type, string firstName, string secondName) =>
            type?.OriginalDefinition is { ContainingAssembly: { } assembly } definition
            && DotNetAssemblies.IsSignedAsDotNet(definition)
            && ((ResolveAssemblyType(assembly, firstName) is { } first && SymbolEqualityComparer.Default.Equals(definition, first))
                || (ResolveAssemblyType(assembly, secondName) is { } second && SymbolEqualityComparer.Default.Equals(definition, second)));

        /// <summary>
        /// True when the type is the named type of a package that isn't part of .NET: what the assembly that declares it resolves the name to.
        /// </summary>
        public static bool IsPackageType(ITypeSymbol type, string metadataName) =>
            type.OriginalDefinition is { ContainingAssembly: { } assembly } definition
            && ResolveAssemblyType(assembly, metadataName) is { } known
            && SymbolEqualityComparer.Default.Equals(definition, known);

        /// <summary>
        /// True when the type is one of the named types of the assembly that declares it (a referenced assembly, never the analysed code):
        /// the type equals what that assembly resolves the metadata name to (a generic one by its definition). For when no compilation is at hand.
        /// </summary>
        public static bool IsLibraryType(ITypeSymbol? type, params string[] metadataNames)
        {
            if (type?.OriginalDefinition is not { ContainingAssembly: { } assembly } definition || !DotNetAssemblies.IsSignedAsDotNet(definition))
            {
                return false;
            }

            for (int i = 0; i < metadataNames.Length; i++)
            {
                if (ResolveAssemblyType(assembly, metadataNames[i]) is { } known
                    && SymbolEqualityComparer.Default.Equals(definition, known))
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
            if (property.IsIndexer)
            {
                return false;
            }

            ITypeSymbol owner = property.ContainingType;
            if (string.Equals(property.Name, "Length", StringComparison.Ordinal))
            {
                return owner.SpecialType is SpecialType.System_Array or SpecialType.System_String
                    || (DotNetAssemblies.IsSignedAsDotNet(owner) && IsType(owner, compilation, MeasureLengthTypes));
            }

            return countToo
                && compilation is not null
                && !property.IsDeclaredIn(compilation)
                && string.Equals(property.Name, "Count", StringComparison.Ordinal)
                && Limits.IdentityUse.ImplementsCollectionCount(property, instanceType ?? owner, compilation);
        }

        private static readonly string[] MeasureLengthTypes =
        {
            "System.Span`1",
            "System.ReadOnlySpan`1",
            "System.Memory`1",
            "System.ReadOnlyMemory`1",
            "System.Collections.Immutable.ImmutableArray`1",
        };

        private static readonly string[] EmptinessTypes =
        {
            "System.Span`1",
            "System.ReadOnlySpan`1",
            "System.Memory`1",
            "System.ReadOnlyMemory`1",
            "System.Collections.Immutable.ImmutableArray`1",
            "System.Buffers.ReadOnlySequence`1",
        };

        /// <summary>True for the named property of <c>Nullable&lt;T&gt;</c> (HasValue or Value): the member of the special type itself.</summary>
        public static bool IsNullableProperty(IPropertySymbol property, string member) =>
            property.ContainingType is { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T }
            && string.Equals(property.Name, member, StringComparison.Ordinal);

        /// <summary>True for the IsEmpty of a Span, ReadOnlySpan, Memory, ReadOnlyMemory, ImmutableArray or ReadOnlySequence: true exactly when the length is 0.</summary>
        public static bool IsEmptiness(IPropertySymbol property, Compilation? compilation) =>
            !property.IsIndexer
            && string.Equals(property.Name, "IsEmpty", StringComparison.Ordinal)
            && DotNetAssemblies.IsSignedAsDotNet(property)
            && IsType(property.ContainingType, compilation, EmptinessTypes);

        /// <summary>The compilation an operation belongs to, or null for an operation without a model (a flow graph's).</summary>
        public static Compilation? CompilationOf(IOperation operation) => operation.SemanticModel?.Compilation;
    }
}
