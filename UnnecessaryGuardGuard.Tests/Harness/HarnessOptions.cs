using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Tests.Harness
{
    /// <summary>The build inputs a test compilation pretends to have.</summary>
    internal sealed record HarnessOptions
    {
        public static HarnessOptions Default { get; } = new();

        /// <summary>False simulates a build without the package's targets file (UGG9002).</summary>
        public bool TargetsImported { get; init; } = true;

        public bool IsPackable { get; init; }

        public bool IsTestProject { get; init; }

        public NullableContextOptions Nullable { get; init; } = NullableContextOptions.Enable;

        /// <summary>Contents of UnnecessaryGuardGuard.Baseline.txt, or null for no baseline file.</summary>
        public string? Baseline { get; init; }

        /// <summary>Assembly names passed as this build's project references.</summary>
        public IReadOnlyList<string> ProjectReferences { get; init; } = new List<string>();

        public IReadOnlyList<MetadataReference> ExtraReferences { get; init; } = new List<MetadataReference>();

        /// <summary>Indexes (into the source list) of trees treated as source-generator output, not Compile items.</summary>
        public IReadOnlyList<int> GeneratedTrees { get; init; } = new List<int>();

        /// <summary>Severity options by diagnostic ID, as <c>SpecificDiagnosticOptions</c> of the compilation (a ruleset or <c>NoWarn</c>).</summary>
        public IReadOnlyDictionary<string, ReportDiagnostic> SpecificDiagnosticOptions { get; init; } = new Dictionary<string, ReportDiagnostic>(System.StringComparer.Ordinal);

        /// <summary>
        /// Text of a global analyzer config (key = value lines, without the global marker), parsed by the compiler's own
        /// analyzer-config API: per-ID severities reach the compilation, every other key reaches the analyzers' options.
        /// </summary>
        public string? AnalyzerConfig { get; init; }

        public string AssemblyName { get; init; } = "TestAssembly";

        public OutputKind OutputKind { get; init; } = OutputKind.DynamicallyLinkedLibrary;
    }
}
