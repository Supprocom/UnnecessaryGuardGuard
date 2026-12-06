using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard
{
    /// <summary>The main analyzer. Every finding is an error that only an override comment can clear.</summary>
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class UggAnalyzer : DiagnosticAnalyzer
    {
        /// <summary>Areas in registration order. Each spec area adds one entry.</summary>
        private static readonly IUggArea[] Areas =
        {
        };

        /// <inheritdoc />
        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => UggDescriptors.All;

        /// <inheritdoc />
        public override void Initialize(AnalysisContext context)
        {
            context.EnableConcurrentExecution();
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
            context.RegisterCompilationStartAction(Start);
        }

        private static void Start(CompilationStartAnalysisContext context)
        {
            var build = BuildProperties.Read(context.Options.AnalyzerConfigOptionsProvider);
            if (!build.TargetsImported)
            {
                context.RegisterCompilationEndAction(end => end.ReportDiagnostic(Diagnostic.Create(
                    UggDescriptors.ToolInputsMissing,
                    Location.None,
                    "The UnnecessaryGuardGuard build assets were not imported (for example ExcludeAssets=\"build\"), so the analyzer can't run.")));
                return;
            }

            if (build.IsTestProject && !build.IsPackable)
            {
                // A test project (spec 2.6). UGG9004 and UGG9005 come from the targets file.
                return;
            }

            var state = new UggCompilationState(context.Compilation, context.Options, build, NoOverrides.Instance);
            foreach (var area in Areas)
            {
                area.Register(context, state);
            }
        }
    }
}
