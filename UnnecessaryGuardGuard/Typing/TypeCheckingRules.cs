using System.Linq;
using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>UGG4003: type checking switched off, by the project setting, a file's generated_code setting, a #nullable directive or the ! operator.</summary>
    internal sealed class TypeCheckingRules
    {
        private readonly UggCompilationState _state;

        public TypeCheckingRules(UggCompilationState state) => _state = state;

        public void Register(CompilationStartAnalysisContext context)
        {
            context.RegisterSyntaxTreeAction(AnalyzeTree);
            context.RegisterSyntaxNodeAction(AnalyzeSuppression, SyntaxKind.SuppressNullableWarningExpression);
        }

        /// <summary>The project form: one finding at no location when the nullable context is not enable.</summary>
        public void ReportProject(CompilationAnalysisContext context)
        {
            if (IsProjectNullableEnabled(context.Compilation))
            {
                return;
            }

            const string message = "Nullable analysis is not enabled for this project. Turn it on with <Nullable>enable</Nullable> in the project file.";
            _state.Sink.Report(Diagnostic.Create(UggDescriptors.TypeCheckingOff, Location.None, message), context.ReportDiagnostic);
        }

        private static bool IsProjectNullableEnabled(Compilation compilation) =>
            compilation.Options is CSharpCompilationOptions { NullableContextOptions: NullableContextOptions.Enable };

        private void AnalyzeTree(SyntaxTreeAnalysisContext context)
        {
            if (!_state.IsAnalyzed(context.Tree))
            {
                return;
            }

            var projectEnabled = IsProjectNullableEnabled(_state.Compilation);
            var root = context.Tree.GetCompilationUnitRoot(context.CancellationToken);

            // The compiler runs no null analysis in a generated file. A file that only the setting calls generated shows no sign of it.
            var offBySetting = projectEnabled && GeneratedFiles.BySettingAlone(_state.Compilation, context.Tree);
            if (offBySetting)
            {
                ReportFileOffBySetting(context, root);
            }

            if (!root.ContainsDirectives)
            {
                return;
            }

            for (var directive = root.GetFirstDirective(); directive is not null; directive = directive.GetNextDirective())
            {
                if (directive is NullableDirectiveTriviaSyntax nullable)
                {
                    AnalyzeDirective(context, nullable, restoreSwitchesOff: !projectEnabled || offBySetting);
                }
            }
        }

        // Reported at the file's first declaration, unless #nullable has switched the analysis on before it. A file that declares
        // nothing has nothing to analyze.
        private void ReportFileOffBySetting(SyntaxTreeAnalysisContext context, CompilationUnitSyntax root)
        {
            var declaration = root.DescendantNodes(node => node is CompilationUnitSyntax or BaseNamespaceDeclarationSyntax)
                .FirstOrDefault(node => node is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax or GlobalStatementSyntax);
            if (declaration is null || IsSwitchedOnBefore(root, declaration.SpanStart))
            {
                return;
            }

            const string message = "Nullable analysis is off in this file: the generated_code setting marks it as generated code. Remove the setting for this file, or add #nullable enable at its top.";
            _state.Sink.Report(Diagnostic.Create(UggDescriptors.TypeCheckingOff, declaration.GetFirstToken().GetLocation(), message), context.ReportDiagnostic);
        }

        // Whether the #nullable directives ahead of the position leave both annotations and warnings on.
        private static bool IsSwitchedOnBefore(CompilationUnitSyntax root, int position)
        {
            var annotations = false;
            var warnings = false;
            for (var directive = root.GetFirstDirective(); directive is not null && directive.SpanStart < position; directive = directive.GetNextDirective())
            {
                if (directive is NullableDirectiveTriviaSyntax { IsActive: true } nullable)
                {
                    var on = nullable.SettingToken.IsKind(SyntaxKind.EnableKeyword);
                    var target = nullable.TargetToken.Kind();
                    annotations = target == SyntaxKind.WarningsKeyword ? annotations : on;
                    warnings = target == SyntaxKind.AnnotationsKeyword ? warnings : on;
                }
            }

            return annotations && warnings;
        }

        private void AnalyzeDirective(SyntaxTreeAnalysisContext context, NullableDirectiveTriviaSyntax directive, bool restoreSwitchesOff)
        {
            var setting = directive.SettingToken.Kind();
            var switchesOff = setting == SyntaxKind.DisableKeyword || (setting == SyntaxKind.RestoreKeyword && restoreSwitchesOff);
            if (!switchesOff)
            {
                return;
            }

            var last = directive.TargetToken.IsKind(SyntaxKind.None) ? directive.SettingToken : directive.TargetToken;
            var location = Location.Create(context.Tree, TextSpan.FromBounds(directive.HashToken.SpanStart, last.Span.End));
            var text = context.Tree.GetText(context.CancellationToken).ToString(location.SourceSpan);
            var message = $"'{text}' switches nullable checking off. Remove the directive and fix the code so the compiler's checks hold.";
            _state.Sink.Report(Diagnostic.Create(UggDescriptors.TypeCheckingOff, location, message), context.ReportDiagnostic);
        }

        private void AnalyzeSuppression(SyntaxNodeAnalysisContext context)
        {
            if (!_state.IsAnalyzed(context.Node.SyntaxTree))
            {
                return;
            }

            var node = context.Node;
            var message = "`!` switches off the null check here, so a null would travel on before anything fails. Say why it can't be null and fail loudly if it ever is: `x ?? throw new UnreachableException(\"<why it can't be null>\")`, or throw an exception with the reason. Only if that is really impossible here, explain it with '// UGG override: UGG4003' and Why:.";
            _state.Sink.Report(Diagnostic.Create(UggDescriptors.TypeCheckingOff, node.GetLocation(), message), context.ReportDiagnostic);
        }
    }
}
