using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// Whether an assembly ships with the .NET SDK (owner, 20 Dec 2026: "If it ships with the SDK, it is .NET"): an assembly of the shared
    /// frameworks Microsoft.NETCore.App, Microsoft.AspNetCore.App and Microsoft.WindowsDesktop.App (implementation or reference pack), or one of
    /// the SDK's own components, Roslyn and MSBuild; and the reference assemblies of .NET Standard (the NETStandard.Library package or
    /// reference pack). The answer comes from where the compilation resolved the reference from, never from the
    /// assembly's or a type's name. A NuGet-only package, an in-memory reference and the analysed code itself are not .NET.
    /// </summary>
    internal static class DotNetAssemblies
    {
        // The directories the SDK installs those assemblies in: shared/<framework>/<version>, packs/<framework>.Ref/<version>/ref/<tfm>, sdk/<version>/Roslyn and sdk/<version>.
        private const string NetCoreApp = "Microsoft.NETCore.App";

        private const string NetStandard = "NETStandard.Library";

        private static readonly ConcurrentDictionary<string, bool> ByNetCorePath = new(StringComparer.Ordinal);

        private static readonly string[] Frameworks = { NetCoreApp, "Microsoft.AspNetCore.App", "Microsoft.WindowsDesktop.App", NetStandard };

        // The answer depends on the reference's path alone, and the question is asked at every member access of a proof.
        private static readonly ConditionalWeakTable<PortableExecutableReference, StrongBox<bool>> ByReference = new();

        // The public key tokens .NET, ASP.NET, the Extensions packages and Roslyn are signed with.
        private static readonly string[] DotNetKeys = { "7cec85d7bea7798e", "b03f5f7f11d50a3a", "b77a5c561934e089", "cc7b13ffcd2ddd51", "adb9793829ddae60", "31bf3856ad364e35" };

        private static readonly ConditionalWeakTable<IAssemblySymbol, StrongBox<bool>> ByKey = new();

        /// <summary>
        /// True when the symbol's assembly is signed as .NET's own are: asked where no compilation is at hand to say where the
        /// reference came from. The key is the assembly's identity, the same for a project reference and for its dll, and a library
        /// of another maker that declares a type under one of .NET's names doesn't have it.
        /// </summary>
        public static bool IsSignedAsDotNet(ISymbol symbol) =>
            symbol.ContainingAssembly is { } assembly
            && ByKey.GetValue(assembly, static key => new StrongBox<bool>(HasDotNetKey(key))).Value;

        private static bool HasDotNetKey(IAssemblySymbol assembly)
        {
            var token = string.Concat(assembly.Identity.PublicKeyToken.Select(static part => part.ToString("x2", CultureInfo.InvariantCulture)));
            return DotNetKeys.Contains(token, StringComparer.Ordinal);
        }

        /// <summary>True when the assembly was resolved from a shared framework, a reference pack of one, or the SDK's Roslyn or MSBuild directories.</summary>
        public static bool ShipsWithSdk(Compilation compilation, IAssemblySymbol? assembly)
        {
            if (assembly is null || SymbolEqualityComparer.Default.Equals(assembly, compilation.Assembly))
            {
                return false;
            }

            return compilation.GetMetadataReference(assembly) is PortableExecutableReference { FilePath: { Length: > 0 } } reference
                && ByReference.GetValue(reference, static key => new StrongBox<bool>(IsSdkPath(key.FilePath ?? throw new System.Diagnostics.UnreachableException("The pattern above requires a file path.")))).Value;
        }

        /// <summary>True when the symbol is declared in an assembly that ships with the SDK.</summary>
        public static bool ShipsWithSdk(Compilation compilation, ISymbol? symbol) => ShipsWithSdk(compilation, symbol?.ContainingAssembly);

        /// <summary>
        /// True when the assembly was resolved from the shared folder or the reference pack of Microsoft.NETCore.App itself. The other
        /// frameworks the SDK ships, ASP.NET and Windows Desktop, make and fill the program's objects as any library does.
        /// </summary>
        public static bool IsNetCoreApp(Compilation compilation, IAssemblySymbol? assembly) =>
            ShipsWithSdk(compilation, assembly)
            && compilation.GetMetadataReference(assembly ?? throw new System.Diagnostics.UnreachableException("No assembly does not ship with the SDK.")) is PortableExecutableReference { FilePath: { } path }
            && ByNetCorePath.GetOrAdd(path, static key => IsInNetCoreApp(key));

        // .NET Standard is the same library under the name its consumers compile against.
        private static bool IsInNetCoreApp(string path)
        {
            if (IsNetStandardPackage(path))
            {
                return true;
            }

            string[] parts = PartsOf(path);
            for (int i = 0; i < parts.Length; i++)
            {
                if ((IsDirectoryOf(parts[i], NetCoreApp) || IsDirectoryOf(parts[i], NetStandard)) && (i == 0 || IsSharedOrPacks(parts[i - 1])))
                {
                    return true;
                }
            }

            return false;
        }

        private static string[] PartsOf(string path) =>
            Path.GetFullPath(path).Split(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries);

        private static bool IsDirectoryOf(string directory, string framework) =>
            string.Equals(directory, framework, StringComparison.Ordinal) || string.Equals(directory, framework + ".Ref", StringComparison.Ordinal);

        // packages/netstandard.library/<version>/build/netstandard<n>/ref: where a netstandard2.0 build resolves .NET itself from.
        private static bool IsNetStandardPackage(string path)
        {
            var references = Path.GetDirectoryName(Path.GetFullPath(path));
            var framework = Path.GetDirectoryName(references);
            var build = Path.GetDirectoryName(framework);
            var package = Path.GetDirectoryName(Path.GetDirectoryName(build));
            return IsNamed(references, "ref")
                && Path.GetFileName(framework) is { } target && target.StartsWith("netstandard", StringComparison.Ordinal)
                && IsNamed(build, "build")
                && IsNamed(package, "netstandard.library");
        }

        private static bool IsNamed(string? directory, string name) => string.Equals(Path.GetFileName(directory), name, StringComparison.Ordinal);

        private static bool IsSdkPath(string path)
        {
            if (IsNetStandardPackage(path))
            {
                return true;
            }

            string[] parts = PartsOf(path);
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
                if (IsDirectoryOf(directory, framework))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
