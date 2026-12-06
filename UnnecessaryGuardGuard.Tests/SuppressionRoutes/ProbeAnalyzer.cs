using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Tests.SuppressionRoutes
{
    /// <summary>A test-only analyzer that reports one descriptor on every <c>if</c> condition, configured as UggAnalyzer is.</summary>
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    internal sealed class ProbeAnalyzer : DiagnosticAnalyzer
    {
        private readonly DiagnosticDescriptor _descriptor;

        public ProbeAnalyzer()
            : this(UggDescriptors.NeverFires)
        {
        }

        public ProbeAnalyzer(DiagnosticDescriptor descriptor) => _descriptor = descriptor;

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(_descriptor);

        public override void Initialize(AnalysisContext context)
        {
            context.EnableConcurrentExecution();
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
            context.RegisterSyntaxNodeAction(
                node =>
                {
                    var statement = (IfStatementSyntax)node.Node;
                    node.ReportDiagnostic(Diagnostic.Create(_descriptor, statement.Condition.GetLocation(), "probe"));
                },
                SyntaxKind.IfStatement);
        }
    }
}
