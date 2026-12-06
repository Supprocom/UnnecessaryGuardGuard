using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Tests.SuppressionRoutes
{
    /// <summary>A test-only suppressor that declares a suppression for UGG1001 and suppresses every one it is shown.</summary>
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    internal sealed class ProbeSuppressor : DiagnosticSuppressor
    {
        private readonly SuppressionDescriptor _descriptor;

        public ProbeSuppressor()
            : this(DiagnosticIds.NeverFires)
        {
        }

        public ProbeSuppressor(string suppressedId) => _descriptor = new SuppressionDescriptor("TESTSUP1", suppressedId, "test suppression");

        public static SuppressionDescriptor Descriptor { get; } = new("TESTSUP1", DiagnosticIds.NeverFires, "test suppression");

        public override ImmutableArray<SuppressionDescriptor> SupportedSuppressions => ImmutableArray.Create(_descriptor);

        public override void ReportSuppressions(SuppressionAnalysisContext context)
        {
            foreach (var diagnostic in context.ReportedDiagnostics)
            {
                context.ReportSuppression(Suppression.Create(_descriptor, diagnostic));
            }
        }
    }
}
