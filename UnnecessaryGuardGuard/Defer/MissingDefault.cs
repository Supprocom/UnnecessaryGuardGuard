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
            var section = place.Found.AncestorsAndSelf().OfType<SwitchSectionSyntax>().FirstOrDefault();
            if (section?.Parent is not SwitchStatementSyntax statement || !section.Labels.Any(label => label is DefaultSwitchLabelSyntax))
            {
                return null;
            }

            // The section goes with its label or its throw; a check among its statements goes and leaves it.
            var goes = place.Found is DefaultSwitchLabelSyntax or SwitchSectionSyntax
                || (place.Found is ThrowStatementSyntax && (place.Found.Parent == section || (place.Found.Parent is BlockSyntax block && block.Parent == section)));
            return goes ? statement.SwitchKeyword.GetLocation() : null;
        }
    }
}
