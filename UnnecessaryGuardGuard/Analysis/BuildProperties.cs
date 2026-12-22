using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// What the package's targets file passes to the analyzer. The names here are the contract between
    /// build/UnnecessaryGuardGuard.targets and the analyzer.
    /// </summary>
    internal sealed class BuildProperties
    {
        /// <summary>Set by the targets file; its absence means the build assets were not imported.</summary>
        private static readonly char[] ListSeparators = { ';', ',' };

        public const string TargetsVersionKey = "build_property.UnnecessaryGuardGuardTargets";
        public const string IsPackableKey = "build_property.IsPackable";
        public const string IsTestProjectKey = "build_property.IsTestProject";

        /// <summary>When true, applies locked severity floors and blocks suppression.</summary>
        public const string NarrowingLockedKey = "build_property.UnnecessaryGuardGuardNarrowingLocked";

        /// <summary>Semicolon-separated assembly names of this build's project references.</summary>
        public const string ProjectReferenceAssembliesKey = "build_property.UnnecessaryGuardGuardProjectReferences";

        /// <summary>The file names, without extension, of the analyzer assemblies this project loads.</summary>
        public const string AnalyzersKey = "build_property.UnnecessaryGuardGuardAnalyzers";

        /// <summary>Per-file metadata the targets file puts on every Compile item.</summary>
        public const string CompileItemKey = "build_metadata.Compile.UnnecessaryGuardGuardSource";

        /// <summary>The project's warnings-as-errors build properties.</summary>
        public const string TreatWarningsAsErrorsKey = "build_property.TreatWarningsAsErrors";

        public const string WarningsAsErrorsKey = "build_property.WarningsAsErrors";

        public const string WarningsNotAsErrorsKey = "build_property.WarningsNotAsErrors";

        private BuildProperties(bool targetsImported, bool isPackable, bool isTestProject, bool narrowingLocked, ImmutableHashSet<string> projectReferenceAssemblies, ImmutableHashSet<string> analyzers, WarningsAsErrorsSettings warnings)
        {
            Analyzers = analyzers;
            NarrowingLocked = narrowingLocked;
            TreatWarningsAsErrors = warnings.All;
            WarningsAsErrors = warnings.Raised;
            WarningsNotAsErrors = warnings.Exempt;
            TargetsImported = targetsImported;
            IsPackable = isPackable;
            IsTestProject = isTestProject;
            ProjectReferenceAssemblies = projectReferenceAssemblies;
        }

        public bool TargetsImported { get; }

        public bool IsPackable { get; }

        public bool IsTestProject { get; }

        public bool NarrowingLocked { get; }

        public bool TreatWarningsAsErrors { get; }

        /// <summary>The IDs <c>WarningsAsErrors</c> names.</summary>
        public ImmutableHashSet<string> WarningsAsErrors { get; }

        /// <summary>The IDs <c>WarningsNotAsErrors</c> names.</summary>
        public ImmutableHashSet<string> WarningsNotAsErrors { get; }

        public ImmutableHashSet<string> ProjectReferenceAssemblies { get; }

        public ImmutableHashSet<string> Analyzers { get; }

        public static BuildProperties Read(AnalyzerConfigOptionsProvider provider)
        {
            var global = provider.GlobalOptions;
            var targetsImported = global.TryGetValue(TargetsVersionKey, out var version) && !string.IsNullOrWhiteSpace(version);
            var isPackable = IsTrue(global, IsPackableKey);
            var isTestProject = IsTrue(global, IsTestProjectKey);
            var references = ListOf(global, ProjectReferenceAssembliesKey, StringComparer.OrdinalIgnoreCase);
            var warnings = new WarningsAsErrorsSettings(
                IsTrue(global, TreatWarningsAsErrorsKey),
                ListOf(global, WarningsAsErrorsKey, StringComparer.OrdinalIgnoreCase),
                ListOf(global, WarningsNotAsErrorsKey, StringComparer.OrdinalIgnoreCase));
            return new BuildProperties(targetsImported, isPackable, isTestProject, IsTrue(global, NarrowingLockedKey), references, ListOf(global, AnalyzersKey, StringComparer.OrdinalIgnoreCase), warnings);
        }

        private static ImmutableHashSet<string> ListOf(AnalyzerConfigOptions options, string key, StringComparer comparer)
        {
            var items = ImmutableHashSet.Create<string>(comparer);
            if (options.TryGetValue(key, out var list) && list is not null)
            {
                foreach (var name in list.Split(ListSeparators, StringSplitOptions.RemoveEmptyEntries))
                {
                    items = items.Add(name.Trim());
                }
            }

            return items;
        }

        /// <summary>True for a tree that comes from the project's Compile items; false for source-generator output.</summary>
        public static bool IsCompileItem(AnalyzerConfigOptionsProvider provider, SyntaxTree tree) =>
            IsTrue(provider.GetOptions(tree), CompileItemKey);

        private static bool IsTrue(AnalyzerConfigOptions options, string key) =>
            options.TryGetValue(key, out var value) && string.Equals(value?.Trim(), "true", StringComparison.OrdinalIgnoreCase);

        private readonly record struct WarningsAsErrorsSettings(bool All, ImmutableHashSet<string> Raised, ImmutableHashSet<string> Exempt);
    }
}
