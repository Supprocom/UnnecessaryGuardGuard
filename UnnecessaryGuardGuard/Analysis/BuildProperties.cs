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

        /// <summary>When true, the silent narrowings are at least warnings, whatever the project asks (spec 5). The targets file never sets it.</summary>
        public const string NarrowingLockedKey = "build_property.UnnecessaryGuardGuardNarrowingLocked";

        /// <summary>Semicolon-separated assembly names of this build's project references.</summary>
        public const string ProjectReferenceAssembliesKey = "build_property.UnnecessaryGuardGuardProjectReferences";

        /// <summary>Semicolon-separated ids of this project's <c>PackageReference</c> items.</summary>
        public const string PackageReferencesKey = "build_property.UnnecessaryGuardGuardPackageReferences";

        /// <summary>Per-file metadata the targets file puts on every Compile item.</summary>
        public const string CompileItemKey = "build_metadata.Compile.UnnecessaryGuardGuardSource";

        /// <summary>The project's warnings-as-errors settings, which UGG applies itself to its NotConfigurable findings (spec 5a).</summary>
        public const string TreatWarningsAsErrorsKey = "build_property.TreatWarningsAsErrors";

        public const string WarningsAsErrorsKey = "build_property.WarningsAsErrors";

        public const string WarningsNotAsErrorsKey = "build_property.WarningsNotAsErrors";

        private BuildProperties(bool targetsImported, bool isPackable, bool isTestProject, bool narrowingLocked, ImmutableHashSet<string> projectReferenceAssemblies, bool referencesTestFramework, WarningsAsErrorsSettings warnings)
        {
            NarrowingLocked = narrowingLocked;
            TreatWarningsAsErrors = warnings.All;
            WarningsAsErrors = warnings.Raised;
            WarningsNotAsErrors = warnings.Exempt;
            TargetsImported = targetsImported;
            IsPackable = isPackable;
            IsTestProject = isTestProject;
            ProjectReferenceAssemblies = projectReferenceAssemblies;
            ReferencesTestFramework = referencesTestFramework;
        }

        public bool TargetsImported { get; }

        public bool IsPackable { get; }

        public bool IsTestProject { get; }

        /// <summary>True when the project references a test framework package (the list in <see cref="TestFrameworkPackages"/>).</summary>
        public bool ReferencesTestFramework { get; }

        public bool NarrowingLocked { get; }

        public bool TreatWarningsAsErrors { get; }

        /// <summary>The IDs <c>WarningsAsErrors</c> names.</summary>
        public ImmutableHashSet<string> WarningsAsErrors { get; }

        /// <summary>The IDs <c>WarningsNotAsErrors</c> names.</summary>
        public ImmutableHashSet<string> WarningsNotAsErrors { get; }

        public ImmutableHashSet<string> ProjectReferenceAssemblies { get; }

        public static BuildProperties Read(AnalyzerConfigOptionsProvider provider)
        {
            var global = provider.GlobalOptions;
            var targetsImported = global.TryGetValue(TargetsVersionKey, out var version) && !string.IsNullOrWhiteSpace(version);
            var isPackable = IsTrue(global, IsPackableKey);
            var isTestProject = IsTrue(global, IsTestProjectKey);
            var references = ListOf(global, ProjectReferenceAssembliesKey, StringComparer.OrdinalIgnoreCase);
            var referencesTestFramework = ListOf(global, PackageReferencesKey, StringComparer.OrdinalIgnoreCase).Any(TestFrameworkPackages.IsTestFramework);
            var warnings = new WarningsAsErrorsSettings(
                IsTrue(global, TreatWarningsAsErrorsKey),
                ListOf(global, WarningsAsErrorsKey, StringComparer.OrdinalIgnoreCase),
                ListOf(global, WarningsNotAsErrorsKey, StringComparer.OrdinalIgnoreCase));
            return new BuildProperties(targetsImported, isPackable, isTestProject, IsTrue(global, NarrowingLockedKey), references, referencesTestFramework, warnings);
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
