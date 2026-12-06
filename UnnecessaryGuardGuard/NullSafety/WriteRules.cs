using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.NullSafety
{
    /// <summary>UGG5002: a value the compiler's flow state says may be null, written into a non-null declaration.</summary>
    internal sealed class WriteRules
    {
        private static readonly ImmutableArray<OperationKind> Kinds = ImmutableArray.Create(
            OperationKind.SimpleAssignment,
            OperationKind.CoalesceAssignment,
            OperationKind.Argument,
            OperationKind.Return,
            OperationKind.FieldInitializer,
            OperationKind.PropertyInitializer,
            OperationKind.ParameterInitializer,
            OperationKind.VariableDeclarator,
            OperationKind.CollectionExpression,
            OperationKind.ArrayInitializer);

        private readonly UggCompilationState _state;

        public WriteRules(UggCompilationState state) => _state = state;

        public void Register(CompilationStartAnalysisContext context) =>
            context.RegisterOperationAction(Analyze, Kinds);

        private void Analyze(OperationAnalysisContext context)
        {
            var operation = context.Operation;
            if (!_state.IsAnalyzed(operation.Syntax.SyntaxTree))
            {
                return;
            }

            switch (operation)
            {
                case ISimpleAssignmentOperation assignment:
                    Check(context, assignment.Value, NullTarget.Of(assignment.Target));
                    break;
                case ICoalesceAssignmentOperation coalesce:
                    Check(context, coalesce.Value, NullTarget.Of(coalesce.Target));
                    break;
                case IArgumentOperation argument:
                    AnalyzeArgument(context, argument);
                    break;
                case IReturnOperation returned:
                    AnalyzeReturn(context, returned);
                    break;
                case IFieldInitializerOperation field:
                    AnalyzeFieldInitializer(context, field);
                    break;
                case IPropertyInitializerOperation property:
                    AnalyzePropertyInitializer(context, property);
                    break;
                case IParameterInitializerOperation parameter:
                    Check(context, parameter.Value, NullTarget.Of(parameter.Parameter));
                    break;
                case IVariableDeclaratorOperation declarator:
                    Check(context, declarator.Initializer?.Value, NullTarget.Of(declarator.Symbol));
                    break;
                case ICollectionExpressionOperation collection:
                    AnalyzeCollectionExpression(context, collection);
                    break;
                case IArrayInitializerOperation initializer:
                    AnalyzeArrayInitializer(context, initializer);
                    break;
                default:
                    break;
            }
        }

        private void AnalyzeArgument(OperationAnalysisContext context, IArgumentOperation argument)
        {
            if (argument.ArgumentKind != ArgumentKind.Explicit || argument.Parameter is not { } parameter)
            {
                return;
            }

            switch (parameter.RefKind)
            {
                case RefKind.Out:
                    // The compiler's flow state of the argument after the call is what the callee wrote into it.
                    Check(context, argument.Value, NullTarget.Of(argument.Value));
                    break;
                case RefKind.None:
                case RefKind.In:
                case RefKind.RefReadOnlyParameter:
                    Check(context, argument.Value, NullTarget.Of(parameter));
                    break;
                default:
                    break;
            }
        }

        private void AnalyzeReturn(OperationAnalysisContext context, IReturnOperation returned)
        {
            if (returned.ReturnedValue is not { } value || ReturnedMethod(context, returned) is not { } method)
            {
                return;
            }

            var type = method.ReturnType;
            var annotation = method.ReturnNullableAnnotation;
            if (method.IsAsync && type is INamedTypeSymbol { TypeArguments.Length: 1 } task)
            {
                type = task.TypeArguments[0];
                annotation = type.NullableAnnotation;
            }

            if (NullFlow.HasAttribute(method, NullFlow.MaybeNull)
                || NullFlow.HasAttribute(method.AssociatedSymbol, NullFlow.MaybeNull)
                || HasReturnAttribute(method, NullFlow.MaybeNull))
            {
                return;
            }

            Check(context, value, new NullTarget(type, annotation, null));
        }

        private static bool HasReturnAttribute(IMethodSymbol method, string fullName)
        {
            foreach (var attribute in method.GetReturnTypeAttributes())
            {
                if (attribute.AttributeClass is { } type && string.Equals(type.ToDisplayString(), fullName, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The method a return belongs to: the nearest lambda or local function, else the member being analyzed.</summary>
        private static IMethodSymbol? ReturnedMethod(OperationAnalysisContext context, IOperation returned)
        {
            for (var current = returned.Parent; current is not null; current = current.Parent)
            {
                switch (current)
                {
                    case IAnonymousFunctionOperation function:
                        return function.Symbol;
                    case ILocalFunctionOperation local:
                        return local.Symbol;
                    default:
                        break;
                }
            }

            return context.ContainingSymbol as IMethodSymbol;
        }

        private void AnalyzeFieldInitializer(OperationAnalysisContext context, IFieldInitializerOperation initializer)
        {
            foreach (var field in initializer.InitializedFields)
            {
                if (Check(context, initializer.Value, NullTarget.Of(field)))
                {
                    return;
                }
            }
        }

        private void AnalyzePropertyInitializer(OperationAnalysisContext context, IPropertyInitializerOperation initializer)
        {
            foreach (var property in initializer.InitializedProperties)
            {
                if (Check(context, initializer.Value, NullTarget.Of(property)))
                {
                    return;
                }
            }
        }

        private void AnalyzeCollectionExpression(OperationAnalysisContext context, ICollectionExpressionOperation collection)
        {
            var element = collection.Type switch
            {
                IArrayTypeSymbol array => new NullTarget(array.ElementType, array.ElementNullableAnnotation, null),
                INamedTypeSymbol { TypeArguments.Length: 1 } named => new NullTarget(named.TypeArguments[0], named.TypeArguments[0].NullableAnnotation, null),
                _ => null,
            };

            foreach (var item in collection.Elements)
            {
                if (item is not ISpreadOperation)
                {
                    Check(context, item, element);
                }
            }
        }

        private void AnalyzeArrayInitializer(OperationAnalysisContext context, IArrayInitializerOperation initializer)
        {
            if (initializer.Parent is not IArrayCreationOperation { Type: IArrayTypeSymbol array })
            {
                return;
            }

            var element = new NullTarget(array.ElementType, array.ElementNullableAnnotation, null);
            foreach (var value in initializer.ElementValues)
            {
                if (value is not IArrayInitializerOperation)
                {
                    Check(context, value, element);
                }
            }
        }

        private bool Check(OperationAnalysisContext context, IOperation? value, NullTarget? target)
        {
            if (value is null || target is null || !target.RejectsNull)
            {
                return false;
            }

            var model = context.Compilation.GetSemanticModel(value.Syntax.SyntaxTree);
            if (!NullFlow.IsMaybeNullState(model, value.Syntax, context.CancellationToken))
            {
                return false;
            }

            var message = $"'{SyntaxSnippet.Of(value.Syntax)}' may be null, and it is written into a non-null declaration. Make the value non-null where it comes from, or declare the target nullable.";
            _state.Sink.Report(Diagnostic.Create(UggDescriptors.MaybeNullWrite, value.Syntax.GetLocation(), message), context.ReportDiagnostic);
            return true;
        }
    }
}
