using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Identity of one specific .NET type: the type the compilation's references define under a metadata name, compared as a symbol. A type that
    /// someone declares in their own source under the same name is not it.
    /// </summary>
    internal static class ReferencedTypes
    {
        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<string, INamedTypeSymbol?>> Cache = new();

        // The folders the .NET SDK installs its assemblies in: the shared frameworks (Microsoft.NETCore.App, Microsoft.AspNetCore.App,
        // Microsoft.WindowsDesktop.App), their reference packs, and the SDK itself (its Roslyn and MSBuild). Owner, 20 Dec: "If it ships with the SDK, it is .NET".
        private static readonly string[] SdkSubfolders = { "shared", "packs", "sdk" };

        private static readonly string[] SdkFolders = BuildSdkFolders();

        private static string[] BuildSdkFolders()
        {
            var runtime = RuntimeEnvironment.GetRuntimeDirectory();
            var root = Path.GetFullPath(Path.Combine(runtime, "..", "..", ".."));
            return SdkSubfolders
                .Select(folder => Path.Combine(root, folder) + Path.DirectorySeparatorChar)
                .ToArray();
        }

        /// <summary>True when the assembly is one the compilation references from a folder the .NET SDK installs (never decided by a namespace or a name).</summary>
        internal static bool ShipsWithSdk(Compilation compilation, IAssemblySymbol assembly) =>
            compilation.GetMetadataReference(assembly) is PortableExecutableReference { FilePath: { } path }
            && SdkFolders.Any(folder => path.StartsWith(folder, StringComparison.OrdinalIgnoreCase));

        internal static INamedTypeSymbol? Resolve(Compilation compilation, string metadataName) =>
            Cache.GetValue(compilation, static _ => new ConcurrentDictionary<string, INamedTypeSymbol?>(StringComparer.Ordinal))
                .GetOrAdd(metadataName, name => compilation.GetTypeByMetadataName(name) is { } found && ShipsWithSdk(compilation, found.ContainingAssembly) ? found : null);

        /// <summary>True when the type is (its definition is) the referenced type with that metadata name.</summary>
        internal static bool Is(Compilation compilation, ITypeSymbol? type, string metadataName) =>
            type is not null && Resolve(compilation, metadataName) is { } known && SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, known);

        /// <summary>The same, for a type met at an operation: the compilation is the one the operation was bound in.</summary>
        internal static bool Is(IOperation operation, ITypeSymbol? type, string metadataName) =>
            operation.SemanticModel?.Compilation is { } compilation && Is(compilation, type, metadataName);

        /// <summary>True when the attribute is the referenced attribute type with that metadata name.</summary>
        internal static bool HasAttribute(Compilation compilation, ISymbol symbol, string metadataName) =>
            symbol.GetAttributes().Any(attribute => Is(compilation, attribute.AttributeClass, metadataName));

        /// <summary>True when the method implements a member of one of the referenced interfaces with those metadata names.</summary>
        internal static bool Implements(Compilation compilation, IMethodSymbol method, params string[] interfaceNames)
        {
            if (method.ContainingType is not { } owner)
            {
                return false;
            }

            var definition = method.OriginalDefinition;
            foreach (var contract in owner.TypeKind == TypeKind.Interface ? owner.AllInterfaces.Add(owner) : owner.AllInterfaces)
            {
                if (!interfaceNames.Any(name => Is(compilation, contract, name)))
                {
                    continue;
                }

                foreach (var member in contract.GetMembers().OfType<IMethodSymbol>())
                {
                    var implementation = owner.TypeKind == TypeKind.Interface ? member : owner.FindImplementationForInterfaceMember(member);
                    if (SymbolEqualityComparer.Default.Equals(implementation?.OriginalDefinition, definition))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
