using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// Registers the actions of the areas on the real context, each wrapped so that it runs with the limits of the tree it analyzes
    /// (<see cref="AnalysisLimits.Current"/>): the settings of the tree's .editorconfig, over the compilation's. Actions of the
    /// compilation as a whole and of additional files run with the compilation's limits.
    /// </summary>
    internal sealed class LimitScopedContext : CompilationStartAnalysisContext
    {
        private readonly UggCompilationState _state;

        public LimitScopedContext(Compilation compilation, AnalyzerOptions options, UggCompilationState state, System.Threading.CancellationToken cancellationToken)
            : base(compilation, options, cancellationToken) => _state = state;

        /// <summary>The real context the wrapped actions are registered on.</summary>
        public CompilationStartAnalysisContext? Real { get; set; }

        private CompilationStartAnalysisContext Inner => Real ?? throw new InvalidOperationException("The real context is not set.");

        private void Run(Action action) => DeepStack.Run(DeepStack.SizeFor(Compilation), action);

        private AnalysisLimits LimitsOf(SyntaxTree? tree) => tree is null ? _state.GlobalLimits : _state.LimitsFor(tree);

        public override void RegisterCompilationEndAction(Action<CompilationAnalysisContext> action) =>
            Inner.RegisterCompilationEndAction(context =>
            {
                Run(() =>
                {
                    using var scope = AnalysisLimits.Enter(_state.GlobalLimits);
                    action(context);
                });
            });

        public override void RegisterSemanticModelAction(Action<SemanticModelAnalysisContext> action) =>
            Inner.RegisterSemanticModelAction(context =>
            {
                Run(() =>
                {
                    using var scope = AnalysisLimits.Enter(LimitsOf(context.SemanticModel.SyntaxTree));
                    action(context);
                });
            });

        public override void RegisterSymbolAction(Action<SymbolAnalysisContext> action, ImmutableArray<SymbolKind> symbolKinds) =>
            Inner.RegisterSymbolAction(
                context =>
                {
                    Run(() =>
                    {
                        using var scope = AnalysisLimits.Enter(LimitsOf(context.Symbol.Locations.Select(location => location.SourceTree).FirstOrDefault(tree => tree is not null)));
                        action(context);
                    });
                },
                symbolKinds);

        public override void RegisterSymbolStartAction(Action<SymbolStartAnalysisContext> action, SymbolKind symbolKind) =>
            Inner.RegisterSymbolStartAction(action, symbolKind);

        public override void RegisterCodeBlockStartAction<TLanguageKindEnum>(Action<CodeBlockStartAnalysisContext<TLanguageKindEnum>> action) =>
            Inner.RegisterCodeBlockStartAction(action);

        public override void RegisterCodeBlockAction(Action<CodeBlockAnalysisContext> action) =>
            Inner.RegisterCodeBlockAction(context =>
            {
                Run(() =>
                {
                    using var scope = AnalysisLimits.Enter(LimitsOf(context.CodeBlock.SyntaxTree));
                    action(context);
                });
            });

        public override void RegisterSyntaxTreeAction(Action<SyntaxTreeAnalysisContext> action) =>
            Inner.RegisterSyntaxTreeAction(context =>
            {
                Run(() =>
                {
                    using var scope = AnalysisLimits.Enter(LimitsOf(context.Tree));
                    action(context);
                });
            });

        public override void RegisterAdditionalFileAction(Action<AdditionalFileAnalysisContext> action) =>
            Inner.RegisterAdditionalFileAction(context =>
            {
                Run(() =>
                {
                    using var scope = AnalysisLimits.Enter(_state.GlobalLimits);
                    action(context);
                });
            });

        public override void RegisterSyntaxNodeAction<TLanguageKindEnum>(Action<SyntaxNodeAnalysisContext> action, ImmutableArray<TLanguageKindEnum> syntaxKinds) =>
            Inner.RegisterSyntaxNodeAction(
                context =>
                {
                    Run(() =>
                    {
                        using var scope = AnalysisLimits.Enter(LimitsOf(context.Node.SyntaxTree));
                        action(context);
                    });
                },
                syntaxKinds);

        public override void RegisterOperationBlockStartAction(Action<OperationBlockStartAnalysisContext> action) =>
            Inner.RegisterOperationBlockStartAction(action);

        public override void RegisterOperationBlockAction(Action<OperationBlockAnalysisContext> action) =>
            Inner.RegisterOperationBlockAction(context =>
            {
                Run(() =>
                {
                    using var scope = AnalysisLimits.Enter(LimitsOf(context.OperationBlocks.Select(block => block.Syntax.SyntaxTree).FirstOrDefault()));
                    action(context);
                });
            });

        public override void RegisterOperationAction(Action<OperationAnalysisContext> action, ImmutableArray<OperationKind> operationKinds) =>
            Inner.RegisterOperationAction(
                context =>
                {
                    Run(() =>
                    {
                        using var scope = AnalysisLimits.Enter(LimitsOf(context.Operation.Syntax.SyntaxTree));
                        action(context);
                    });
                },
                operationKinds);
    }
}
