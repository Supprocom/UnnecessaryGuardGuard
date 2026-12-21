using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>UGG4001: dynamic dispatch, everywhere, boundaries included.</summary>
    internal sealed class DynamicDispatchRules
    {
        private static readonly ImmutableArray<OperationKind> Kinds = ImmutableArray.Create(
            OperationKind.DynamicInvocation,
            OperationKind.DynamicMemberReference,
            OperationKind.DynamicIndexerAccess,
            OperationKind.DynamicObjectCreation,
            OperationKind.Conversion,
            OperationKind.ObjectCreation,
            OperationKind.Invocation,
            OperationKind.PropertyReference,
            OperationKind.FieldReference,
            OperationKind.MethodReference,
            OperationKind.EventReference,
            OperationKind.LocalReference,
            OperationKind.ParameterReference,
            OperationKind.TypeOf);

        private readonly UggCompilationState _state;
        private readonly TypingSymbols _symbols;
        private readonly ReflectionByName _byName;

        public DynamicDispatchRules(UggCompilationState state, TypingSymbols symbols)
        {
            _state = state;
            _symbols = symbols;
            _byName = new ReflectionByName(symbols);
        }

        public void Register(CompilationStartAnalysisContext context)
        {
            context.RegisterSyntaxNodeAction(AnalyzeIdentifier, SyntaxKind.IdentifierName);
            context.RegisterOperationAction(AnalyzeOperation, Kinds);
        }

        private void AnalyzeIdentifier(SyntaxNodeAnalysisContext context)
        {
            var name = (IdentifierNameSyntax)context.Node;
            if (!string.Equals(name.Identifier.ValueText, "dynamic", StringComparison.Ordinal) || !_state.IsAnalyzed(name.SyntaxTree))
            {
                return;
            }

            if (context.SemanticModel.GetTypeInfo(name, context.CancellationToken).Type?.TypeKind == TypeKind.Dynamic)
            {
                Report(context.ReportDiagnostic, name, "is untyped: every use is looked up at run time");
            }
        }

        private void AnalyzeOperation(OperationAnalysisContext context)
        {
            var operation = context.Operation;
            if (!_state.IsAnalyzed(operation.Syntax.SyntaxTree))
            {
                return;
            }

            // Spec 6, 5.1: reflection by name in a boundary whose every failing lookup is refused with a throw is checked at the source.
            if (operation is IInvocationOperation call && Boundaries.IsInsideBoundary(context.ContainingSymbol) && _byName.IsRefused(call))
            {
                return;
            }

            var reason = Describe(operation);
            if (reason is not null)
            {
                Report(context.ReportDiagnostic, operation.Syntax, reason);
            }
        }

        private string? Describe(IOperation operation)
        {
            switch (operation)
            {
                case IDynamicMemberReferenceOperation member:
                    // d.Foo() is one finding at the call, not a second one at d.Foo.
                    return member.Parent is IDynamicInvocationOperation call && ReferenceEquals(call.Operation, member) ? null : "is a dynamic member lookup";
                case IDynamicInvocationOperation:
                case IDynamicIndexerAccessOperation:
                case IDynamicObjectCreationOperation:
                    return "is bound at run time";
                case IConversionOperation conversion:
                    return DescribeConversion(conversion);
                case IInvocationOperation invocation:
                    return DescribeInvocation(invocation);
                case IObjectCreationOperation creation:
                    return IsReflectionEmit(creation.Constructor?.ContainingType) ? "uses System.Reflection.Emit" : DescribeProvider(operation);
                case IMemberReferenceOperation reference:
                    return IsReflectionEmit(reference.Member.ContainingType) ? "uses System.Reflection.Emit" : DescribeProvider(operation);
                case ITypeOfOperation typeOf:
                    return IsReflectionEmit(typeOf.TypeOperand) ? "uses System.Reflection.Emit" : null;
                default:
                    return DescribeProvider(operation);
            }
        }

        private string? DescribeConversion(IConversionOperation conversion)
        {
            if (conversion.Type?.TypeKind == TypeKind.Dynamic && conversion.Operand.Type?.TypeKind != TypeKind.Dynamic)
            {
                return "converts a value to dynamic";
            }

            return !conversion.IsImplicit && conversion.Type is { } target && _symbols.IsDynamicMetaObject(target)
                ? "uses a dynamic object (ExpandoObject or another IDynamicMetaObjectProvider)"
                : null;
        }

        private string? DescribeInvocation(IInvocationOperation invocation)
        {
            if (_symbols.IsReflectionDispatch(invocation.TargetMethod))
            {
                return "picks code or a member by reflection at run time";
            }

            return IsReflectionEmit(invocation.TargetMethod.ContainingType) ? "uses System.Reflection.Emit" : DescribeProvider(invocation);
        }

        private string? DescribeProvider(IOperation operation) =>
            operation.Type is { } type && _symbols.IsDynamicMetaObject(type)
                ? "uses a dynamic object (ExpandoObject or another IDynamicMetaObjectProvider)"
                : null;

        // The type is declared in an assembly that ships with the SDK (a type of the same namespace in the analysed code or a package is not Reflection.Emit).
        private bool IsReflectionEmit(ITypeSymbol? type)
        {
            var ns = type?.ContainingNamespace;
            return ns is not null
                && type is not null
                && UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(_state.Compilation, type)
                && string.Equals(ns.Name, "Emit", StringComparison.Ordinal)
                && ns.ContainingNamespace is { } reflection
                && string.Equals(reflection.Name, "Reflection", StringComparison.Ordinal)
                && reflection.ContainingNamespace is { } system
                && string.Equals(system.Name, "System", StringComparison.Ordinal)
                && system.ContainingNamespace is { IsGlobalNamespace: true };
        }

        private void Report(Action<Diagnostic> report, SyntaxNode node, string reason)
        {
            var message = $"'{SyntaxSnippet.Of(node)}' {reason}. Use a typed call, a generic constraint or an interface, and drop the run-time lookup.";
            _state.Sink.Report(Diagnostic.Create(UggDescriptors.DynamicDispatch, node.GetLocation(), message), report);
        }
    }
}
