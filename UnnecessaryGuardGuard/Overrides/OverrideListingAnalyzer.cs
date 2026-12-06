using System;
using System.Collections.Immutable;
using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Overrides;

namespace UnnecessaryGuardGuard
{
    /// <summary>
    /// The optional listing analyzer (spec section 8). It lists each override as a warning at its header line. It does
    /// nothing until a project sets a severity for its diagnostics, and it shares only the comment parser with the main
    /// analyzer.
    /// </summary>
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class OverrideListingAnalyzer : DiagnosticAnalyzer
    {
        private const string NoReason = "(no reason line)";

        private static readonly string[] ReasonKeys = { "Why:", "Guard:", "Drop:" };

        /// <inheritdoc />
        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ListingDescriptors.All;

        /// <inheritdoc />
        public override void Initialize(AnalysisContext context)
        {
            context.EnableConcurrentExecution();
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.RegisterSyntaxTreeAction(Analyze);
        }

        private static void Analyze(SyntaxTreeAnalysisContext context)
        {
            if (!BuildProperties.IsCompileItem(context.Options.AnalyzerConfigOptionsProvider, context.Tree))
            {
                return;
            }

            foreach (var block in OverrideParser.Parse(context.Tree))
            {
                foreach (var id in block.Ids)
                {
                    var descriptor = ListingDescriptors.ForOverriddenId(id);
                    if (descriptor is not null)
                    {
                        var message = string.Format(CultureInfo.InvariantCulture, "Override of {0}: {1}", id, ReasonOf(block));
                        context.ReportDiagnostic(Diagnostic.Create(descriptor, Location.Create(context.Tree, block.HeaderSpan), message));
                    }
                }
            }
        }

        private static string ReasonOf(OverrideBlock block)
        {
            foreach (var line in block.Lines)
            {
                foreach (var key in ReasonKeys)
                {
                    if (line.StartsWith(key, StringComparison.Ordinal))
                    {
                        return line.Substring(key.Length).Trim();
                    }
                }
            }

            return NoReason;
        }
    }
}
