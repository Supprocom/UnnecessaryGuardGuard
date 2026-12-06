using System.Collections.Immutable;
using System.Threading;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Tests.Harness
{
    /// <summary>
    /// Per-ID severities (<c>dotnet_diagnostic.ID.severity</c>) from the compiler's own analyzer-config parsing, handed
    /// to the compilation the way a build does. Nothing is generated code.
    /// </summary>
    internal sealed class TestSyntaxTreeOptions : SyntaxTreeOptionsProvider
    {
        private readonly ImmutableDictionary<string, ReportDiagnostic> _severities;

        public TestSyntaxTreeOptions(ImmutableDictionary<string, ReportDiagnostic> severities) => _severities = severities.WithComparers(System.StringComparer.OrdinalIgnoreCase);

        public override GeneratedKind IsGenerated(SyntaxTree tree, CancellationToken cancellationToken) => GeneratedKind.Unknown;

        public override bool TryGetDiagnosticValue(SyntaxTree tree, string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity) =>
            _severities.TryGetValue(diagnosticId, out severity);

        public override bool TryGetGlobalDiagnosticValue(string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity) =>
            _severities.TryGetValue(diagnosticId, out severity);
    }
}
