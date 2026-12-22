using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.Defer
{
    /// <summary>A rule that demands a default section of every switch statement: without the one found, it reports the statement.</summary>
    internal sealed class MissingDefault : OtherRule
    {
        public MissingDefault(string id, string category, string assembly, ReportDiagnostic defaultSeverity)
            : base(id, category, assembly, defaultSeverity)
        {
        }

        public override Location? WouldReportAt(Place place)
        {
            var section = place.Code.AncestorsAndSelf().OfType<SwitchSectionSyntax>().FirstOrDefault();
            return section?.Labels.Any(label => label is DefaultSwitchLabelSyntax) == true
                && (place.Code is DefaultSwitchLabelSyntax or SwitchSectionSyntax)
                && section.Parent is SwitchStatementSyntax statement
                    ? statement.SwitchKeyword.GetLocation()
                    : null;
        }
    }
}
