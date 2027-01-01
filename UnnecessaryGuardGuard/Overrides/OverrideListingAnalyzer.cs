using System;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Overrides;

namespace UnnecessaryGuardGuard
{
    /// <summary>
    /// The optional listing analyzer (spec section 8). It lists each override at its header line as a suggestion (Info) by
    /// default, honouring compiler and editorconfig severity and suppression settings unless
    /// <c>UnnecessaryGuardGuardNarrowingLocked=true</c> is set.
    /// </summary>
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class OverrideListingAnalyzer : DiagnosticAnalyzer
    {
        private const string NoReason = "(no reason line)";

        private static readonly string[] ReasonKeys = { "Why:" };

        /// <inheritdoc />
        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ListingDescriptors.Supported;

        /// <inheritdoc />
        public override void Initialize(AnalysisContext context)
        {
            context.EnableConcurrentExecution();
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
            context.RegisterCompilationStartAction(Start);
        }

        private static void Start(CompilationStartAnalysisContext context)
        {
            var provider = context.Options.AnalyzerConfigOptionsProvider;
            var build = BuildProperties.Read(provider);
            var policy = build.NarrowingLocked ? new SeverityPolicy(context.Compilation, provider, build) : null;
            bool testProjectOnly = build.IsTestProject && !build.IsPackable;
            context.RegisterSyntaxTreeAction(treeContext => Analyze(treeContext, policy, testProjectOnly));
        }

        private static void Analyze(SyntaxTreeAnalysisContext context, SeverityPolicy? lockedPolicy, bool testProjectOnly)
        {
            if (!BuildProperties.IsCompileItem(context.Options.AnalyzerConfigOptionsProvider, context.Tree))
            {
                return;
            }

            // A header under another comment line overrides nothing: UGG3004 reports it, and it isn't listed.
            foreach (var block in OverrideParser.Parse(context.Tree).Where(block => !block.Misplaced))
            {
                foreach (var id in block.Ids)
                {
                    if (testProjectOnly && !DiagnosticIds.IsTestProjectFinding(id))
                    {
                        continue;
                    }

                    var descriptor = ListingDescriptors.ForOverriddenId(id);
                    if (descriptor is not null)
                    {
                        var message = string.Format(CultureInfo.InvariantCulture, "Override of {0}: {1}", id, ReasonOf(block));
                        var location = Location.Create(context.Tree, block.HeaderSpan);
                        var diagnostic = lockedPolicy is null
                            ? Diagnostic.Create(descriptor, location, message)
                            : lockedPolicy.CreateLockedListing(descriptor, location, message);
                        context.ReportDiagnostic(diagnostic);
                    }
                }
            }
        }

        private static string ReasonOf(OverrideBlock block)
        {
            return block.Lines
                .SelectMany(line => ReasonKeys.Where(key => line.StartsWith(key, StringComparison.Ordinal)).Select(key => line.Substring(key.Length).Trim()))
                .FirstOrDefault() ?? NoReason;
        }
    }
}
