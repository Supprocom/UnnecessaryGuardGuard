using System;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// Whether an assembly ships with the .NET SDK (owner, 20 Dec 2026: "If it ships with the SDK, it is .NET"): an assembly of the shared
    /// frameworks Microsoft.NETCore.App, Microsoft.AspNetCore.App and Microsoft.WindowsDesktop.App (implementation or reference pack), or one of
    /// the SDK's own components, Roslyn and MSBuild. The answer comes from where the compilation resolved the reference from, never from the
    /// assembly's or a type's name. A NuGet-only package, an in-memory reference and the analysed code itself are not .NET.
    /// </summary>
    internal static class DotNetAssemblies
    {
        // The directories the SDK installs those assemblies in: shared/<framework>/<version>, packs/<framework>.Ref/<version>/ref/<tfm>, sdk/<version>/Roslyn and sdk/<version>.
        private static readonly string[] Frameworks = { "Microsoft.NETCore.App", "Microsoft.AspNetCore.App", "Microsoft.WindowsDesktop.App" };

        // The answer depends on the reference's path alone, and the question is asked at every member access of a proof.
        private static readonly ConditionalWeakTable<PortableExecutableReference, StrongBox<bool>> ByReference = new();

        /// <summary>True when the assembly was resolved from a shared framework, a reference pack of one, or the SDK's Roslyn or MSBuild directories.</summary>
        public static bool ShipsWithSdk(Compilation compilation, IAssemblySymbol? assembly)
        {
            if (assembly is null || SymbolEqualityComparer.Default.Equals(assembly, compilation.Assembly))
            {
                return false;
            }

            return compilation.GetMetadataReference(assembly) is PortableExecutableReference { FilePath: { Length: > 0 } } reference
                && ByReference.GetValue(reference, static key => new StrongBox<bool>(IsSdkPath(key.FilePath!))).Value;
        }

        /// <summary>True when the symbol is declared in an assembly that ships with the SDK.</summary>
        public static bool ShipsWithSdk(Compilation compilation, ISymbol? symbol) => ShipsWithSdk(compilation, symbol?.ContainingAssembly);

        private static bool IsSdkPath(string path)
        {
            string[] parts = Path.GetFullPath(path).Split(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries);
            // UGG override: UGG7001
            // Why: position arithmetic: a directory of the path counts only when a part follows it (the version folder or the file), so the loop stops one before the last part; the 1 is the count of those following parts.
            for (int i = 0; i + 1 < parts.Length; i++)
            {
                if (IsFrameworkDirectory(parts[i]) && (i == 0 || IsSharedOrPacks(parts[i - 1])))
                {
                    return true;
                }

                // sdk/<version>/... : the SDK's own Roslyn and MSBuild assemblies.
                if (string.Equals(parts[i], "sdk", StringComparison.Ordinal) && i + 2 < parts.Length)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsSharedOrPacks(string directory) =>
            string.Equals(directory, "shared", StringComparison.Ordinal) || string.Equals(directory, "packs", StringComparison.Ordinal);

        private static bool IsFrameworkDirectory(string directory)
        {
            foreach (string framework in Frameworks)
            {
                if (string.Equals(directory, framework, StringComparison.Ordinal) || string.Equals(directory, framework + ".Ref", StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
