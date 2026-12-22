using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Defer
{
    /// <summary>SonarAnalyzer S3900: arguments of public methods should be validated against null.</summary>
    internal sealed class S3900 : ArgumentCheckRule
    {
        public S3900(Compilation compilation, AnalyzerOptions options, Func<SyntaxTree, SemanticModel> modelOf)
            : base("S3900", "Major Code Smell", "SonarAnalyzer.CSharp", ReportDiagnostic.Suppress, compilation, options, modelOf)
        {
        }

        protected override bool Covers(IMethodSymbol method, SyntaxTree tree) =>
            string.Equals(VisibilityOf(method), "PUBLIC", StringComparison.Ordinal);
    }
}
