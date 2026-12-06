using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Overrides;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// UggAnalyzer's start action with a chosen set of areas (and optionally the finishing step), to time each area alone.
    /// It repeats the wiring of <see cref="UggAnalyzer"/> and nothing else, so no production code is touched.
    /// </summary>
    internal sealed class AreaProbeAnalyzer : DiagnosticAnalyzer
    {
        private readonly Func<UggArea[]> _areas;
        private readonly bool _finish;
        private readonly int? _crossMethodSteps;

        public AreaProbeAnalyzer(Func<UggArea[]> areas, bool finish, int? crossMethodSteps = null)
        {
            _areas = areas;
            _finish = finish;
            _crossMethodSteps = crossMethodSteps;
        }

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => UggDescriptors.All;

        public override void Initialize(AnalysisContext context)
        {
            context.EnableConcurrentExecution();
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
            context.RegisterCompilationStartAction(Start);
        }

        private void Start(CompilationStartAnalysisContext context)
        {
            var provider = context.Options.AnalyzerConfigOptionsProvider;
            var build = BuildProperties.Read(provider);
            var overrides = new OverrideIndex(context.Compilation.SyntaxTrees.Where(tree => BuildProperties.IsCompileItem(provider, tree)));
            var state = new UggCompilationState(context.Compilation, context.Options, build, overrides, _crossMethodSteps);
            var areas = _areas();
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

                if (_finish)
                {
                    Finish.Run(end, state);
                }
            });
        }
    }
}
