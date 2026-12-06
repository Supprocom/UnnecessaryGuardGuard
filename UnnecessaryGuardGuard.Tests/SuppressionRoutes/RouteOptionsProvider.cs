using System;
using System.Threading;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Tests.SuppressionRoutes
{
    /// <summary>
    /// What the compiler's own provider does with editorconfig and globalconfig files: severities from
    /// <c>dotnet_diagnostic.ID.severity</c> and the <c>generated_code</c> key, read through an in-memory AnalyzerConfigSet.
    /// </summary>
    internal sealed class RouteOptionsProvider : SyntaxTreeOptionsProvider
    {
        private readonly AnalyzerConfigSet _set;

        public RouteOptionsProvider(AnalyzerConfigSet set) => _set = set;

        public override GeneratedKind IsGenerated(SyntaxTree tree, CancellationToken cancellationToken)
        {
            var options = _set.GetOptionsForSourcePath(tree.FilePath).AnalyzerOptions;
            if (options.TryGetValue("generated_code", out var value))
            {
                return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase) ? GeneratedKind.MarkedGenerated : GeneratedKind.NotGenerated;
            }

            return GeneratedKind.Unknown;
        }

        public override bool TryGetDiagnosticValue(SyntaxTree tree, string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity)
        {
            var treeOptions = _set.GetOptionsForSourcePath(tree.FilePath).TreeOptions;
            if (treeOptions.TryGetValue(diagnosticId, out severity))
            {
                return true;
            }

            return TryGetGlobalDiagnosticValue(diagnosticId, cancellationToken, out severity);
        }

        public override bool TryGetGlobalDiagnosticValue(string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity) =>
            _set.GlobalConfigOptions.TreeOptions.TryGetValue(diagnosticId, out severity);

        public override bool Equals(object? obj) => obj is RouteOptionsProvider other && ReferenceEquals(other._set, _set);

        public override int GetHashCode() => _set.GetHashCode();
    }
}
