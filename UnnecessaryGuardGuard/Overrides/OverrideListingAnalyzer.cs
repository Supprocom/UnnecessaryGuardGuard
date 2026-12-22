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
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.RegisterCompilationStartAction(Start);
        }

        private static void Start(CompilationStartAnalysisContext context)
        {
            var provider = context.Options.AnalyzerConfigOptionsProvider;
            var build = BuildProperties.Read(provider);
            if (build.Disabled)
            {
                return;
            }

            var policy = build.NarrowingLocked ? new SeverityPolicy(context.Compilation, provider, build) : null;
            context.RegisterSyntaxTreeAction(treeContext => Analyze(treeContext, policy));
        }

        private static void Analyze(SyntaxTreeAnalysisContext context, SeverityPolicy? lockedPolicy)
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
