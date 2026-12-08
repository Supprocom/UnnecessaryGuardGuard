using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Tests.SuppressionRoutes
{
    /// <summary>A test-only suppressor that declares a suppression for UGG1001 and suppresses every one it is shown.</summary>
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    internal sealed class ProbeSuppressor : DiagnosticSuppressor
    {
        public static readonly SuppressionDescriptor Descriptor = new("TESTSUP1", DiagnosticIds.NeverFires, "test suppression");

        public override ImmutableArray<SuppressionDescriptor> SupportedSuppressions => ImmutableArray.Create(Descriptor);

        public override void ReportSuppressions(SuppressionAnalysisContext context)
        {
            foreach (var diagnostic in context.ReportedDiagnostics)
            {
                context.ReportSuppression(Suppression.Create(Descriptor, diagnostic));
            }
        }
    }
}
