using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Defer
{
    /// <summary>One rule of another analyzer that demands a piece of code UGG could call unnecessary.</summary>
    internal abstract class OtherRule
    {
        protected OtherRule(string id, string category, string assembly, ReportDiagnostic defaultSeverity)
        {
            Id = id;
            Category = category;
            Assembly = assembly;
            DefaultSeverity = defaultSeverity;
        }

        public string Id { get; }

        public string Category { get; }

        /// <summary>The file name, without extension, of the analyzer assembly that owns the rule.</summary>
        public string Assembly { get; }

        /// <summary>The severity the rule has when nothing is configured; Suppress for a rule that is off.</summary>
        public ReportDiagnostic DefaultSeverity { get; }

        /// <summary>Where the rule would report if the place's code were gone, or null when it would not.</summary>
        public abstract Location? WouldReportAt(Place place);
    }
}
