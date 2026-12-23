using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;
using System.Linq;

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
            OperationKind.YieldReturn,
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
                    // The flow state of an out argument expression is the state before the call, so the callee's
                    // declared output annotation is what says whether null is written.
                    if (parameter.NullableAnnotation == NullableAnnotation.Annotated || NullFlow.HasAttribute(parameter, NullFlow.MaybeNull))
                    {
                        Check(context, argument.Value, NullTarget.Of(argument.Value), requireMaybeNullState: false);
                    }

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
            if (returned.ReturnedValue is { } value)
            {
                Check(context, value, ReturnTarget(context, returned));
            }
        }

        /// <summary>
        /// What a return or yield return writes into: the declared return type of the member or local function, the
        /// converted delegate's Invoke for a lambda, or the element type of an iterator's declared return type.
        /// </summary>
        private static NullTarget? ReturnTarget(OperationAnalysisContext context, IReturnOperation returned)
        {
            var method = ReturnedMethod(context, returned, out var isAsync);
            if (method is null
                || NullFlow.HasAttribute(method, NullFlow.MaybeNull)
                || NullFlow.HasAttribute(method.AssociatedSymbol, NullFlow.MaybeNull)
                || HasReturnAttribute(method, NullFlow.MaybeNull))
            {
                return null;
            }

            var type = method.ReturnType;
            var annotation = method.ReturnNullableAnnotation;
            if (returned.Kind == OperationKind.YieldReturn)
            {
                return type is INamedTypeSymbol { TypeArguments.IsEmpty: false } sequence && IsGenericSequence(sequence)
                    ? new NullTarget(sequence.TypeArguments[0], sequence.TypeArguments[0].NullableAnnotation, null)
                    : null;
            }

            // UGG override: UGG7001
            // Why: the source of the 1 is the .NET generic async return shape (`Task<TResult>`, `ValueTask<TResult>`, `IAsyncEnumerable<T>`), which carries one result type argument (unlike non-generic `Task`).
            if (isAsync && type is INamedTypeSymbol { TypeArguments: [var resultType] })
            {
                type = resultType;
                annotation = type.NullableAnnotation;
            }

            return new NullTarget(type, annotation, null);
        }

        private static bool IsGenericSequence(INamedTypeSymbol type) =>
            WellKnown.IsLibraryType(
                type,
                "System.Collections.Generic.IEnumerable`1",
                "System.Collections.Generic.IEnumerator`1",
                "System.Collections.Generic.IAsyncEnumerable`1",
                "System.Collections.Generic.IAsyncEnumerator`1");

        private static bool HasReturnAttribute(IMethodSymbol method, string fullName)
        {
            foreach (var attribute in method.GetReturnTypeAttributes())
            {
                if (WellKnown.IsLibraryType(attribute.AttributeClass, fullName))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The method whose return annotation a return is held to; for a lambda, the Invoke of its converted delegate.</summary>
        private static IMethodSymbol? ReturnedMethod(OperationAnalysisContext context, IOperation returned, out bool isAsync)
        {
            for (var current = returned.Parent; current is not null; current = current.Parent)
            {
                switch (current)
                {
                    case IAnonymousFunctionOperation function:
                        isAsync = function.Symbol.IsAsync;
                        var delegateType = function.Parent switch
                        {
                            IDelegateCreationOperation creation => creation.Type,
                            IConversionOperation conversion => conversion.Type,
                            _ => null,
                        };
                        return (delegateType as INamedTypeSymbol)?.DelegateInvokeMethod;
                    case ILocalFunctionOperation local:
                        isAsync = local.Symbol.IsAsync;
                        return local.Symbol;
                    default:
                        break;
                }
            }

            var member = context.ContainingSymbol as IMethodSymbol;
            isAsync = member?.IsAsync ?? false;
            return member;
        }

        private void AnalyzeFieldInitializer(OperationAnalysisContext context, IFieldInitializerOperation initializer)
        {
            _ = initializer.InitializedFields.Any(field => Check(context, initializer.Value, NullTarget.Of(field)));
        }

        private void AnalyzePropertyInitializer(OperationAnalysisContext context, IPropertyInitializerOperation initializer)
        {
            _ = initializer.InitializedProperties.Any(property => Check(context, initializer.Value, NullTarget.Of(property)));
        }

        private void AnalyzeCollectionExpression(OperationAnalysisContext context, ICollectionExpressionOperation collection)
        {
            // UGG override: UGG7001
            // Why: the source of the 1 is the C# collection-expression target shape: a collection expression constructs a single-element-type sequence (`IEnumerable<T>`, `List<T>`, `Span<T>`).
            var element = collection.Type switch
            {
                IArrayTypeSymbol array => new NullTarget(array.ElementType, array.ElementNullableAnnotation, null),
                INamedTypeSymbol { TypeArguments: [var elementType] } => new NullTarget(elementType, elementType.NullableAnnotation, null),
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

        // The x of x?.M() is what M is called on only where x is there, so it is not null as an extension's `this` argument.
        private static bool IsPresentReceiver(IOperation value)
        {
            var written = value;
            while (written is IConversionOperation { OperatorMethod: null } conversion)
            {
                written = conversion.Operand;
            }

            return written is IConditionalAccessInstanceOperation;
        }

        private bool Check(OperationAnalysisContext context, IOperation? value, NullTarget? target, bool requireMaybeNullState = true)
        {
            if (value is null || target is null || !target.RejectsNull || IsPresentReceiver(value))
            {
                return false;
            }

            var model = value.SemanticModel ?? _state.GetSemanticModel(value.Syntax.SyntaxTree);
            if (requireMaybeNullState && !NullFlow.IsMaybeNullState(model, value.Syntax, context.CancellationToken))
            {
                return false;
            }

            var message = $"'{SyntaxSnippet.Of(value.Syntax)}' may be null, and it is written into a non-null declaration. Make the value non-null where it comes from, or declare the target nullable.";
            _state.Sink.Report(Diagnostic.Create(UggDescriptors.MaybeNullWrite, value.Syntax.GetLocation(), message), context.ReportDiagnostic);
            return true;
        }
    }
}
