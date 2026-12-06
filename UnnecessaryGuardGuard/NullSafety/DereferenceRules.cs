using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.NullSafety
{
    /// <summary>UGG5001: a dereference of a value the compiler's flow state says may be null.</summary>
    internal sealed class DereferenceRules
    {
        private readonly UggCompilationState _state;

        public DereferenceRules(UggCompilationState state) => _state = state;

        public void Register(CompilationStartAnalysisContext context)
        {
            context.RegisterSyntaxNodeAction(AnalyzeMemberAccess, SyntaxKind.SimpleMemberAccessExpression);
            context.RegisterSyntaxNodeAction(AnalyzeInvocation, SyntaxKind.InvocationExpression);
            context.RegisterSyntaxNodeAction(AnalyzeElementAccess, SyntaxKind.ElementAccessExpression);
            context.RegisterSyntaxNodeAction(AnalyzeForEach, SyntaxKind.ForEachStatement, SyntaxKind.ForEachVariableStatement);
            context.RegisterSyntaxNodeAction(AnalyzeAwait, SyntaxKind.AwaitExpression);
            context.RegisterSyntaxNodeAction(AnalyzeLock, SyntaxKind.LockStatement);
            context.RegisterSyntaxNodeAction(AnalyzeThrowStatement, SyntaxKind.ThrowStatement);
            context.RegisterSyntaxNodeAction(AnalyzeThrowExpression, SyntaxKind.ThrowExpression);
        }

        private void AnalyzeMemberAccess(SyntaxNodeAnalysisContext context)
        {
            var access = (MemberAccessExpressionSyntax)context.Node;
            if (!_state.IsAnalyzed(access.SyntaxTree))
            {
                return;
            }

            var symbol = context.SemanticModel.GetSymbolInfo(access, context.CancellationToken).Symbol;
            if (symbol is IMethodSymbol { MethodKind: MethodKind.ReducedExtension } or IMethodSymbol { IsExtensionMethod: true })
            {
                // An extension method takes its receiver as an argument; null is the extension's business.
                return;
            }

            if (IsNullableValueRead(context, access))
            {
                Report(context, access.Expression);
                return;
            }

            CheckReceiver(context, access.Expression);
        }

        private static bool IsNullableValueRead(SyntaxNodeAnalysisContext context, MemberAccessExpressionSyntax access)
        {
            if (!string.Equals(access.Name.Identifier.ValueText, "Value", StringComparison.Ordinal))
            {
                return false;
            }

            var info = context.SemanticModel.GetTypeInfo(access.Expression, context.CancellationToken);
            return info.Nullability.FlowState == NullableFlowState.MaybeNull
                && info.Type is { } type
                && type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T;
        }

        private void AnalyzeInvocation(SyntaxNodeAnalysisContext context)
        {
            var invocation = (InvocationExpressionSyntax)context.Node;
            if (invocation.Expression is MemberBindingExpressionSyntax
                || invocation.Expression is MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Invoke" }
                || !_state.IsAnalyzed(invocation.SyntaxTree))
            {
                return;
            }

            // Calling a delegate value: the delegate itself is dereferenced.
            if (context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol is IMethodSymbol { MethodKind: MethodKind.DelegateInvoke })
            {
                CheckReceiver(context, invocation.Expression);
            }
        }

        private void AnalyzeElementAccess(SyntaxNodeAnalysisContext context)
        {
            var access = (ElementAccessExpressionSyntax)context.Node;
            CheckReceiver(context, access.Expression);
        }

        private void AnalyzeForEach(SyntaxNodeAnalysisContext context) =>
            CheckReceiver(context, ((CommonForEachStatementSyntax)context.Node).Expression);

        private void AnalyzeAwait(SyntaxNodeAnalysisContext context) =>
            CheckReceiver(context, ((AwaitExpressionSyntax)context.Node).Expression);

        private void AnalyzeLock(SyntaxNodeAnalysisContext context) =>
            CheckReceiver(context, ((LockStatementSyntax)context.Node).Expression);

        private void AnalyzeThrowStatement(SyntaxNodeAnalysisContext context) =>
            CheckReceiver(context, ((ThrowStatementSyntax)context.Node).Expression);

        private void AnalyzeThrowExpression(SyntaxNodeAnalysisContext context) =>
            CheckReceiver(context, ((ThrowExpressionSyntax)context.Node).Expression);

        private void CheckReceiver(SyntaxNodeAnalysisContext context, ExpressionSyntax? receiver)
        {
            if (receiver is null || !_state.IsAnalyzed(receiver.SyntaxTree))
            {
                return;
            }

            if (NullFlow.IsMaybeNullReference(context.SemanticModel, receiver, context.CancellationToken))
            {
                Report(context, receiver);
            }
        }

        private void Report(SyntaxNodeAnalysisContext context, ExpressionSyntax receiver)
        {
            var message = $"'{SyntaxSnippet.Of(receiver)}' may be null here, and this dereferences it. Make the value non-null where it comes from.";
            _state.Sink.Report(Diagnostic.Create(UggDescriptors.MaybeNullDereference, receiver.GetLocation(), message), context.ReportDiagnostic);
        }
    }
}
