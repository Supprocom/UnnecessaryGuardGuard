using System.Threading;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// Per-ID severities (<c>dotnet_diagnostic.ID.severity</c>) parsed by <see cref="AnalyzerConfigSet"/> from the project's
    /// analyzer-config documents, used when a workspace compilation has no <see cref="SyntaxTreeOptionsProvider"/> of its own.
    /// </summary>
    internal sealed class WorkspaceSyntaxTreeOptions : SyntaxTreeOptionsProvider
    {
        private readonly AnalyzerConfigSet _configs;

        public WorkspaceSyntaxTreeOptions(AnalyzerConfigSet configs) => _configs = configs;

        public override GeneratedKind IsGenerated(SyntaxTree tree, CancellationToken cancellationToken) => GeneratedKind.Unknown;

        public override bool TryGetDiagnosticValue(SyntaxTree tree, string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity)
        {
            if (!string.IsNullOrEmpty(tree.FilePath)
                && _configs.GetOptionsForSourcePath(tree.FilePath).TreeOptions.TryGetValue(diagnosticId, out severity))
            {
                return true;
            }

            severity = ReportDiagnostic.Default;
            return false;
        }

        public override bool TryGetGlobalDiagnosticValue(string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity) =>
            _configs.GlobalConfigOptions.TreeOptions.TryGetValue(diagnosticId, out severity);
    }
}
