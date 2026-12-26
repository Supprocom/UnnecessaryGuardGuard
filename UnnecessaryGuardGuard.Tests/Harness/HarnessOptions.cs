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

        /// <summary>Ids of the project's package references, semicolon-separated, as the targets file passes them.</summary>

        public NullableContextOptions Nullable { get; init; } = NullableContextOptions.Enable;

        /// <summary>When true, the build sets <c>UnnecessaryGuardGuardNarrowingLocked</c> (spec 5, locked mode).</summary>
        public bool NarrowingLocked { get; init; }

        /// <summary>The lock is the one <c>ugg report --inject</c> sets.</summary>
        public bool InjectedLock { get; init; }

        /// <summary>The build's <c>TreatWarningsAsErrors</c>.</summary>
        public bool TreatWarningsAsErrors { get; init; }

        /// <summary>The build's <c>WarningsAsErrors</c> and <c>WarningsNotAsErrors</c>, as MSBuild passes them (semicolon-separated).</summary>
        public string WarningsAsErrors { get; init; } = string.Empty;

        public string WarningsNotAsErrors { get; init; } = string.Empty;

        /// <summary>Assembly names passed as this build's project references.</summary>
        public IReadOnlyList<string> ProjectReferences { get; init; } = new List<string>();

        /// <summary>The framework the sources compile against; null for the one the tests run on.</summary>
        public IReadOnlyList<MetadataReference>? FrameworkReferences { get; init; }

        public IReadOnlyList<MetadataReference> ExtraReferences { get; init; } = new List<MetadataReference>();

        /// <summary>Indexes (into the source list) of trees treated as source-generator output, not Compile items.</summary>
        public IReadOnlyList<int> GeneratedTrees { get; init; } = new List<int>();

        /// <summary>Severity options by diagnostic ID, as <c>SpecificDiagnosticOptions</c> of the compilation (a ruleset or <c>NoWarn</c>).</summary>
        public IReadOnlyDictionary<string, ReportDiagnostic> SpecificDiagnosticOptions { get; init; } = new Dictionary<string, ReportDiagnostic>(System.StringComparer.Ordinal);

        public ReportDiagnostic GeneralDiagnosticOption { get; init; } = ReportDiagnostic.Default;

        public int WarningLevel { get; init; } = 4;

        /// <summary>
        /// Text of a global analyzer config (key = value lines, without the global marker), parsed by the compiler's own
        /// analyzer-config API: per-ID severities reach the compilation, every other key reaches the analyzers' options.
        /// </summary>
        public string? AnalyzerConfig { get; init; }

        public string AssemblyName { get; init; } = "TestAssembly";

        public OutputKind OutputKind { get; init; } = OutputKind.DynamicallyLinkedLibrary;

        /// <summary>
        /// Loads the framework references for this compilation alone, so that it shares no symbol with another test's. UGG keeps static
        /// tables keyed by symbol, and the test compilations share the framework's symbols: a test that compares two runs with each
        /// other would read in the second what the first worked out, and so check less. Such a test sets this.
        /// </summary>
        public bool OwnReferences { get; init; }
    }
}
