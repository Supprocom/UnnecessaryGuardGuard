using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.Defer
{
    /// <summary>SonarAnalyzer S126: an if that continues with else if must end with else.</summary>
    internal sealed class MissingElse : OtherRule
    {
        public MissingElse()
            : base("S126", "Critical Code Smell", "SonarAnalyzer.CSharp", ReportDiagnostic.Suppress)
        {
        }

        public override Location? WouldReportAt(Place place)
        {
            // The final else goes with its throw.
            var node = place.Found;
            if (node is not ThrowStatementSyntax)
            {
                return null;
            }

            var parent = node.Parent is BlockSyntax block ? block.Parent : node.Parent;
            return parent is ElseClauseSyntax { Parent: IfStatementSyntax { Parent: ElseClauseSyntax } last }
                ? last.IfKeyword.GetLocation()
                : null;
        }
    }
}
