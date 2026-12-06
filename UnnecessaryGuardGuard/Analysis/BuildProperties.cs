using System;
using System.Collections.Immutable;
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
        private static readonly char[] ListSeparators = { ';' };

        public const string TargetsVersionKey = "build_property.UnnecessaryGuardGuardTargets";
        public const string IsPackableKey = "build_property.IsPackable";
        public const string IsTestProjectKey = "build_property.IsTestProject";

        /// <summary>When true, the silent narrowings are reported as locked, NotConfigurable warnings (spec 5). The targets file never sets it.</summary>
        public const string NarrowingLockedKey = "build_property.UnnecessaryGuardGuardNarrowingLocked";

        /// <summary>Semicolon-separated assembly names of this build's project references.</summary>
        public const string ProjectReferenceAssembliesKey = "build_property.UnnecessaryGuardGuardProjectReferences";

        /// <summary>Per-file metadata the targets file puts on every Compile item.</summary>
        public const string CompileItemKey = "build_metadata.Compile.UnnecessaryGuardGuardSource";

        public const string BaselineFileName = "UnnecessaryGuardGuard.Baseline.txt";

        private BuildProperties(bool targetsImported, bool isPackable, bool isTestProject, bool narrowingLocked, ImmutableHashSet<string> projectReferenceAssemblies)
        {
            NarrowingLocked = narrowingLocked;
            TargetsImported = targetsImported;
            IsPackable = isPackable;
            IsTestProject = isTestProject;
            ProjectReferenceAssemblies = projectReferenceAssemblies;
        }

        public bool TargetsImported { get; }

        public bool IsPackable { get; }

        public bool IsTestProject { get; }

        public bool NarrowingLocked { get; }

        public ImmutableHashSet<string> ProjectReferenceAssemblies { get; }

        public static BuildProperties Read(AnalyzerConfigOptionsProvider provider)
        {
            var global = provider.GlobalOptions;
            var targetsImported = global.TryGetValue(TargetsVersionKey, out var version) && !string.IsNullOrWhiteSpace(version);
            var isPackable = IsTrue(global, IsPackableKey);
            var isTestProject = IsTrue(global, IsTestProjectKey);
            var references = ImmutableHashSet.Create<string>(StringComparer.OrdinalIgnoreCase);
            if (global.TryGetValue(ProjectReferenceAssembliesKey, out var list) && list is not null)
            {
                foreach (var name in list.Split(ListSeparators, StringSplitOptions.RemoveEmptyEntries))
                {
                    references = references.Add(name.Trim());
                }
            }

            return new BuildProperties(targetsImported, isPackable, isTestProject, IsTrue(global, NarrowingLockedKey), references);
        }

        /// <summary>True for a tree that comes from the project's Compile items; false for source-generator output.</summary>
        public static bool IsCompileItem(AnalyzerConfigOptionsProvider provider, SyntaxTree tree) =>
            IsTrue(provider.GetOptions(tree), CompileItemKey);

        private static bool IsTrue(AnalyzerConfigOptions options, string key) =>
            options.TryGetValue(key, out var value) && string.Equals(value?.Trim(), "true", StringComparison.OrdinalIgnoreCase);
    }
}
