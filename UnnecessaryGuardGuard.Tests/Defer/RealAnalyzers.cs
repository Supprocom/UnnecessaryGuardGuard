using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Tests.Targets;

namespace UnnecessaryGuardGuard.Tests.Defer
{
    /// <summary>The analyzers UGG defers to, loaded from the SDK and from the packages the test project downloads.</summary>
    internal static class RealAnalyzers
    {
        private static readonly Lazy<ImmutableArray<DiagnosticAnalyzer>> Loaded = new(LoadAll);

        public static ImmutableArray<DiagnosticAnalyzer> All => Loaded.Value;

        public static IEnumerable<DiagnosticDescriptor> Descriptors(string id) =>
            All.SelectMany(analyzer => analyzer.SupportedDiagnostics).Where(descriptor => string.Equals(descriptor.Id, id, StringComparison.Ordinal));

        public static ImmutableArray<DiagnosticAnalyzer> Reporting(string id) =>
            All.Where(analyzer => analyzer.SupportedDiagnostics.Any(descriptor => string.Equals(descriptor.Id, id, StringComparison.Ordinal))).ToImmutableArray();

        private static ImmutableArray<DiagnosticAnalyzer> LoadAll()
        {
            var packages = typeof(RealAnalyzers).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .Single(attribute => string.Equals(attribute.Key, "NuGetPackageRoot", StringComparison.Ordinal)).Value!;
            var sdk = Path.Combine(MsBuildRegistration.SdkDirectory, "Sdks", "Microsoft.NET.Sdk");
            var roslynator = Path.Combine(packages, "roslynator.analyzers", "5.0.0", "analyzers", "dotnet", "roslyn4.7", "cs");
            var files = new List<string>
            {
                Path.Combine(sdk, "analyzers", "Microsoft.CodeAnalysis.NetAnalyzers.dll"),
                Path.Combine(sdk, "analyzers", "Microsoft.CodeAnalysis.CSharp.NetAnalyzers.dll"),
                Path.Combine(sdk, "codestyle", "cs", "Microsoft.CodeAnalysis.CodeStyle.dll"),
                Path.Combine(sdk, "codestyle", "cs", "Microsoft.CodeAnalysis.CSharp.CodeStyle.dll"),
                Path.Combine(packages, "sonaranalyzer.csharp", "10.38.0.16364", "analyzers", "SonarAnalyzer.CSharp.dll"),
                Path.Combine(packages, "stylecop.analyzers.unstable", "1.2.0.556", "analyzers", "dotnet", "cs", "StyleCop.Analyzers.dll"),
                Path.Combine(packages, "meziantou.analyzer", "3.0.290", "analyzers", "dotnet", "roslyn5.0", "cs", "Meziantou.Analyzer.dll"),
            };
            files.AddRange(Directory.GetFiles(roslynator, "*.dll").Where(file => !file.EndsWith("CodeFixes.dll", StringComparison.Ordinal)));
            return files.SelectMany(Load).ToImmutableArray();
        }

        private static IEnumerable<DiagnosticAnalyzer> Load(string file)
        {
            Type?[] types;
            var assembly = Assembly.LoadFrom(file);
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException partly)
            {
                types = partly.Types;
            }

            return types
                .Where(type => type is { IsAbstract: false } && typeof(DiagnosticAnalyzer).IsAssignableFrom(type)
                    && type.GetCustomAttribute<DiagnosticAnalyzerAttribute>()?.Languages.Contains(LanguageNames.CSharp, StringComparer.Ordinal) == true)
                .Select(type => (DiagnosticAnalyzer)Activator.CreateInstance(type!)!);
        }
    }
}
