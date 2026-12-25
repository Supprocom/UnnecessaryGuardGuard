using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.ClassTwo;
using UnnecessaryGuardGuard.Contracts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Limits;
using UnnecessaryGuardGuard.NullSafety;
using UnnecessaryGuardGuard.Overrides;
using UnnecessaryGuardGuard.Typing;

namespace UnnecessaryGuardGuard
{
    /// <summary>The main analyzer.</summary>
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class UggAnalyzer : DiagnosticAnalyzer
    {
        private readonly int? _crossMethodSteps;
        private readonly int? _refinementDepth;

        private readonly Action<Analysis.NarrowingSite>? _siteObserver;
        private readonly RouteMode _proofMode;
        private readonly Analysis.AnalysisLimits? _testLimits;
        private readonly Action<ClassOne.ProofReason>? _proofObserver;

        /// <summary>The analyzer as the compiler loads it.</summary>
        public UggAnalyzer()
        {
        }

        /// <summary>An analyzer whose cross-method questions get only this many steps each: a test of what a cut-off may change.</summary>
        internal UggAnalyzer(int crossMethodSteps) => _crossMethodSteps = crossMethodSteps;

        /// <summary>An analyzer with custom dial limits for testing cut-offs (cross-method budget and refinement depth).</summary>
        internal UggAnalyzer(int? crossMethodSteps, int? refinementDepth)
        {
            _crossMethodSteps = crossMethodSteps;
            _refinementDepth = refinementDepth;
        }

        /// <summary>An analyzer whose Class 1 proof takes the routes as <paramref name="proofMode"/> says (tests of Prove(guard, mode)).</summary>
        internal UggAnalyzer(RouteMode proofMode) => _proofMode = proofMode;

        /// <summary>An analyzer whose compilation limits are these, not read from the options: a test of what a limit changes (the values are not checked against the shipped defaults).</summary>
        internal UggAnalyzer(Analysis.AnalysisLimits testLimits) => _testLimits = testLimits;

        /// <summary>An analyzer with these limits that also tells <paramref name="siteObserver"/> of every narrowing and what became of it.</summary>
        internal UggAnalyzer(Action<Analysis.NarrowingSite> siteObserver, Analysis.AnalysisLimits testLimits)
        {
            _siteObserver = siteObserver;
            _testLimits = testLimits;
        }

        /// <summary>An analyzer that tells <paramref name="proofObserver"/> of every reason its messages build, in its own compilations only (tests of the reasons).</summary>
        internal UggAnalyzer(Action<ClassOne.ProofReason> proofObserver) => _proofObserver = proofObserver;

        /// <summary>An analyzer that also tells <paramref name="siteObserver"/> of every narrowing and what became of it (<c>ugg report --sites</c>).</summary>
        internal UggAnalyzer(Action<Analysis.NarrowingSite> siteObserver) => _siteObserver = siteObserver;

        /// <inheritdoc />
        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => UggDescriptors.All;

        /// <inheritdoc />
        public override void Initialize(AnalysisContext context)
        {
            context.EnableConcurrentExecution();
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
            context.RegisterCompilationStartAction(start => Start(start, _crossMethodSteps, _refinementDepth, _siteObserver, _proofMode, _testLimits, _proofObserver));
        }

        /// <summary>The summary of a test project; <c>ugg report</c> reads it.</summary>
        internal const string SkippedTestProject = "UnnecessaryGuardGuard: skipped as a test project.";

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
            new ThrownAwayArea(),
        };

        private static void Start(
            CompilationStartAnalysisContext context,
            int? crossMethodSteps,
            int? refinementDepth,
            Action<Analysis.NarrowingSite>? siteObserver,
            RouteMode proofMode,
            Analysis.AnalysisLimits? testLimits,
            Action<ClassOne.ProofReason>? proofObserver)
        {
            var provider = context.Options.AnalyzerConfigOptionsProvider;
            var build = BuildProperties.Read(provider);
            var policy = new SeverityPolicy(context.Compilation, provider, build);
            if (!build.TargetsImported)
            {
                context.RegisterCompilationEndAction(end => ReportIfAny(end, policy.Apply(Diagnostic.Create(
                    UggDescriptors.ToolInputsMissing,
                    Location.None,
                    "The UnnecessaryGuardGuard build assets were not imported (for example ExcludeAssets=\"build\"), so the analyzer can't run."))));
                return;
            }

            if (build.IsTestProject && !build.IsPackable)
            {
                // A test project (spec 2.6). UGG9004 and UGG9005 come from the targets file.
                context.RegisterCompilationEndAction(end =>
                {
                    ReportIfAny(end, policy.Apply(Diagnostic.Create(UggDescriptors.Summary, Location.None, SkippedTestProject)));

                    // Nothing is reported in this project, so no override in it covers anything.
                    var unused = new OverrideIndex(end.Compilation.SyntaxTrees.Where(tree => BuildProperties.IsCompileItem(provider, tree)));
                    Finish.ReportUnused(end, policy, unused);
                });
                return;
            }

            var overrides = new OverrideIndex(context.Compilation.SyntaxTrees.Where(tree => BuildProperties.IsCompileItem(provider, tree)));
            var state = new UggCompilationState(context.Compilation, context.Options, build, overrides, crossMethodSteps, refinementDepth, siteObserver, proofMode, testLimits, proofObserver);
            var areas = CreateAreas();
            var scoped = new LimitScopedContext(context.Compilation, context.Options, state, context.CancellationToken) { Real = context };

            // Every tree's settings are read (and a setting that is not accepted found) even when no other action touches the tree.
            context.RegisterSyntaxTreeAction(tree => state.LimitsFor(tree.Tree));
            foreach (var area in areas)
            {
                area.Register(scoped, state);
            }

            scoped.RegisterCompilationEndAction(end =>
            {
                foreach (var area in areas)
                {
                    area.CompilationEnd(end, state);
                }

                foreach (var problem in state.LimitProblems())
                {
                    ReportIfAny(end, state.Policy.Apply(Diagnostic.Create(UggDescriptors.LimitSettingRejected, Location.None, problem.Message)));
                }

                Finish.Run(end, state);
            });
        }

        private static void ReportIfAny(CompilationAnalysisContext context, Diagnostic? diagnostic)
        {
            if (diagnostic is not null)
            {
                context.ReportDiagnostic(diagnostic);
            }
        }
    }
}
