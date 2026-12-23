using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.ClassOne;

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
            if (!_state.IsAnalyzed(access.SyntaxTree) || CannotBeNull(access.Expression))
            {
                return;
            }

            // The flow state is read once; the symbol is looked up only for an access that would be reported.
            TypeInfo info = context.SemanticModel.GetTypeInfo(access.Expression, context.CancellationToken);
            if (info.Nullability.FlowState == NullableFlowState.MaybeNull
                && info.Type is { } type
                && (IsReferenceOrUnconstrainedTypeParameter(type)
                    || (string.Equals(access.Name.Identifier.ValueText, "Value", StringComparison.Ordinal)
                        && type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T))
                && !IsExtensionCall(context, access))
            {
                Report(context, access.Expression);
            }
        }

        private static bool IsReferenceOrUnconstrainedTypeParameter(ITypeSymbol type) =>
            type.IsReferenceType || (type.TypeKind == TypeKind.TypeParameter && !type.IsValueType);

        /// <summary>An extension method takes its receiver as an argument; null is the extension's business.</summary>
        private static bool IsExtensionCall(SyntaxNodeAnalysisContext context, MemberAccessExpressionSyntax access) =>
            context.SemanticModel.GetSymbolInfo(access, context.CancellationToken).Symbol is IMethodSymbol { MethodKind: MethodKind.ReducedExtension } or IMethodSymbol { IsExtensionMethod: true };

        /// <summary>Receivers whose value is never null by their syntax: the compiler's flow state for them is always not-null.</summary>
        private static bool CannotBeNull(ExpressionSyntax receiver) =>
            receiver.Kind() is SyntaxKind.ThisExpression
                or SyntaxKind.BaseExpression
                or SyntaxKind.PredefinedType
                or SyntaxKind.ObjectCreationExpression
                or SyntaxKind.ImplicitObjectCreationExpression
                or SyntaxKind.ArrayCreationExpression
                or SyntaxKind.ImplicitArrayCreationExpression
                or SyntaxKind.InterpolatedStringExpression
                or SyntaxKind.TypeOfExpression
                or SyntaxKind.StringLiteralExpression
                or SyntaxKind.NumericLiteralExpression
                or SyntaxKind.CharacterLiteralExpression
                or SyntaxKind.TrueLiteralExpression
                or SyntaxKind.FalseLiteralExpression;

        // d.Invoke(): the member access names the delegate's Invoke method itself, so the dereference of d is the member access's own.
        private static bool IsExplicitDelegateInvoke(SyntaxNodeAnalysisContext context, InvocationExpressionSyntax invocation) =>
            invocation.Expression is MemberAccessExpressionSyntax access
            && context.SemanticModel.GetSymbolInfo(access.Name, context.CancellationToken).Symbol is IMethodSymbol { MethodKind: MethodKind.DelegateInvoke };

        private void AnalyzeInvocation(SyntaxNodeAnalysisContext context)
        {
            var invocation = (InvocationExpressionSyntax)context.Node;
            if (invocation.Expression is MemberBindingExpressionSyntax
                || CannotBeNull(invocation.Expression)
                || !_state.IsAnalyzed(invocation.SyntaxTree))
            {
                return;
            }

            // Calling a delegate value: the delegate itself is dereferenced. The flow state is checked first so normal calls skip overload resolution.
            if (NullFlow.IsMaybeNullReference(context.SemanticModel, invocation.Expression, context.CancellationToken)
                && context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol is IMethodSymbol { MethodKind: MethodKind.DelegateInvoke }
                && !IsExplicitDelegateInvoke(context, invocation))
            {
                Report(context, invocation.Expression);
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
            // A test for null makes the compiler's flow state "may be null" even where the value was proven not null before it,
            // so the method's own facts are asked. They need nothing from other methods, so the finding still shows at once.
            if (context.SemanticModel.GetOperation(receiver, context.CancellationToken) is { } value
                && context.SemanticModel.GetEnclosingSymbol(receiver.SpanStart, context.CancellationToken) is { } owner
                && ClassOneArea.IsProvenNotNull(value, owner, _state))
            {
                return;
            }

            var message = $"'{SyntaxSnippet.Of(receiver)}' may be null here, and this dereferences it. Make the value non-null where it comes from.";
            _state.Sink.Report(Diagnostic.Create(UggDescriptors.MaybeNullDereference, receiver.GetLocation(), message), context.ReportDiagnostic);
        }
    }
}
