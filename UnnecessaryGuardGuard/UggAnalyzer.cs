using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.ClassTwo;
using UnnecessaryGuardGuard.Contracts;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Limits;
using UnnecessaryGuardGuard.NullSafety;
using UnnecessaryGuardGuard.Overrides;
using UnnecessaryGuardGuard.Typing;

namespace UnnecessaryGuardGuard
{
    /// <summary>The main analyzer. Every finding is an error that only an override comment can clear.</summary>
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class UggAnalyzer : DiagnosticAnalyzer
    {
        private readonly System.TimeSpan _factsTimeCap;

        /// <summary>The analyzer as the compiler loads it.</summary>
        public UggAnalyzer()
            : this(Facts.CrossMethod.CompilationFacts.TimeCap)
        {
        }

        /// <summary>An analyzer whose cross-method facts get only this much wall time: a test of what a cut-off may change.</summary>
        internal UggAnalyzer(System.TimeSpan factsTimeCap) => _factsTimeCap = factsTimeCap;

        /// <inheritdoc />
        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => UggDescriptors.All;

        /// <inheritdoc />
        public override void Initialize(AnalysisContext context)
        {
            context.EnableConcurrentExecution();
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
            context.RegisterCompilationStartAction(start => Start(start, _factsTimeCap));
        }

        /// <summary>Areas in registration order. Each spec area adds one entry; Finish runs after all of them.</summary>
        private static UggArea[] CreateAreas() => new UggArea[]
        {
            new GuardArea(),
            new ClassOneArea(),
            new LoopInvariantArea(),
            new PlacementArea(),
            new TypingArea(),
            new NullSafetyArea(),
            new LimitsArea(),
            new ContractsArea(),
        };

        private static void Start(CompilationStartAnalysisContext context, System.TimeSpan factsTimeCap)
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
                context.RegisterCompilationEndAction(end => end.ReportDiagnostic(Diagnostic.Create(
                    UggDescriptors.Summary,
                    Location.None,
                    "UnnecessaryGuardGuard: skipped as a test project.")));
                return;
            }

            var provider = context.Options.AnalyzerConfigOptionsProvider;
            var overrides = new OverrideIndex(context.Compilation.SyntaxTrees.Where(tree => BuildProperties.IsCompileItem(provider, tree)));
            var state = new UggCompilationState(context.Compilation, context.Options, build, overrides, factsTimeCap);
            var areas = CreateAreas();
            foreach (var area in areas)
            {
                area.Register(context, state);
            }

            context.RegisterCompilationEndAction(end =>
            {
                foreach (var area in areas)
                {
                    area.CompilationEnd(end, state);
                }

                Finish.Run(end, state);
            });
        }
    }
}
