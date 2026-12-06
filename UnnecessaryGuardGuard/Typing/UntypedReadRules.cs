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
    /// <summary>UGG4002: an untyped value is read outside a boundary.</summary>
    internal sealed class UntypedReadRules
    {
        private static readonly ImmutableArray<OperationKind> Kinds = ImmutableArray.Create(
            OperationKind.Conversion,
            OperationKind.IsType,
            OperationKind.IsPattern,
            OperationKind.Switch,
            OperationKind.SwitchExpression,
            OperationKind.Invocation,
            OperationKind.PropertyReference,
            OperationKind.FieldReference,
            OperationKind.MethodReference,
            OperationKind.EventReference,
            OperationKind.ObjectCreation);

        private readonly UggCompilationState _state;
        private readonly TypingSymbols _symbols;
        private readonly Carriers _carriers;
        private readonly ForeignSignatures _foreign;

        public UntypedReadRules(UggCompilationState state, TypingSymbols symbols, Carriers carriers, ForeignSignatures foreign)
        {
            _state = state;
            _symbols = symbols;
            _carriers = carriers;
            _foreign = foreign;
        }

        public void Register(CompilationStartAnalysisContext context)
        {
            context.RegisterOperationAction(AnalyzeOperation, Kinds);
            context.RegisterSyntaxNodeAction(AnalyzeForEach, SyntaxKind.ForEachStatement);
        }

        private void AnalyzeOperation(OperationAnalysisContext context)
        {
            using var p0 = Prof.Time("Untyped.operation");
            var operation = context.Operation;
            if (!_state.IsAnalyzed(operation.Syntax.SyntaxTree) || Boundaries.IsInsideBoundary(context.ContainingSymbol))
            {
                return;
            }

            if (IsRead(operation))
            {
                Report(context.ReportDiagnostic, ReportedNode(operation));
            }
        }

        private void AnalyzeForEach(SyntaxNodeAnalysisContext context)
        {
            using var p1 = Prof.Time("Untyped.foreach");
            var loop = (ForEachStatementSyntax)context.Node;
            if (loop.Type.IsVar || !_state.IsAnalyzed(loop.SyntaxTree) || Boundaries.IsInsideBoundary(context.ContainingSymbol))
            {
                return;
            }

            var model = context.SemanticModel;
            var collection = model.GetTypeInfo(loop.Expression, context.CancellationToken).Type;
            var variable = model.GetTypeInfo(loop.Type, context.CancellationToken).Type;
            if (_carriers.Classify(collection) == CarrierKind.ObjectLike && _carriers.Classify(variable) != CarrierKind.ObjectLike)
            {
                // The loop variable's type is an explicit conversion of every untyped element.
                Report(context.ReportDiagnostic, loop.Expression);
            }
        }

        private static SyntaxNode ReportedNode(IOperation operation) =>
            operation switch
            {
                ISwitchOperation s => s.Value.Syntax,
                ISwitchExpressionOperation s => s.Value.Syntax,
                _ => operation.Syntax,
            };

        private bool IsRead(IOperation operation) =>
            operation switch
            {
                IConversionOperation conversion => IsConversionRead(conversion),
                IIsTypeOperation isType => IsObjectLike(isType.ValueOperand),
                IIsPatternOperation isPattern => IsObjectLike(isPattern.Value),
                ISwitchOperation statement => IsObjectLike(statement.Value),
                ISwitchExpressionOperation expression => IsObjectLike(expression.Value),
                IInvocationOperation invocation => IsInvocationRead(invocation),
                IMemberReferenceOperation reference => IsDocumentValue(reference.Instance),
                IObjectCreationOperation creation => _symbols.IsSpanFromPointer(creation.Constructor),
                _ => false,
            };

        private bool IsConversionRead(IConversionOperation conversion)
        {
            if (conversion.Type is IPointerTypeSymbol target && ChangesMemoryView(conversion.Operand.Type, target))
            {
                return true;
            }

            var operand = Unwrap(conversion.Operand);
            if (operand is null || _foreign.IsForeignParameter(operand))
            {
                return false;
            }

            if (conversion.IsTryCast)
            {
                return _carriers.Classify(operand.Type) == CarrierKind.ObjectLike;
            }

            // A conversion out of dynamic is a dynamic use, reported once as UGG4001.
            return !conversion.IsImplicit
                && _carriers.Classify(operand.Type) == CarrierKind.ObjectLike
                && conversion.Conversion.Exists
                && !conversion.Conversion.IsImplicit;
        }

        private bool IsInvocationRead(IInvocationOperation invocation)
        {
            if (_symbols.IsByteRead(invocation.TargetMethod))
            {
                return true;
            }

            var instance = Unwrap(invocation.Instance);
            var kind = _carriers.Classify(instance?.Type);
            if (kind == CarrierKind.None || _foreign.IsForeignParameter(instance))
            {
                return false;
            }

            if (kind == CarrierKind.Document)
            {
                return true;
            }

            var method = invocation.TargetMethod;
            return method.Parameters.IsEmpty
                && (string.Equals(method.Name, "GetType", StringComparison.Ordinal) || string.Equals(method.Name, "ToString", StringComparison.Ordinal));
        }

        private bool IsObjectLike(IOperation? value)
        {
            var unwrapped = Unwrap(value);
            return _carriers.Classify(unwrapped?.Type) == CarrierKind.ObjectLike && !_foreign.IsForeignParameter(unwrapped);
        }

        private bool IsDocumentValue(IOperation? value)
        {
            var unwrapped = Unwrap(value);
            return _carriers.Classify(unwrapped?.Type) == CarrierKind.Document && !_foreign.IsForeignParameter(unwrapped);
        }

        /// <summary>Memory viewed through another typed pointer type. A pointer to void or byte keeps or writes bytes.</summary>
        private static bool ChangesMemoryView(ITypeSymbol? from, IPointerTypeSymbol to)
        {
            var target = to.PointedAtType;
            if (target.SpecialType == SpecialType.System_Void || target.SpecialType == SpecialType.System_Byte)
            {
                return false;
            }

            if (from is IPointerTypeSymbol source)
            {
                var origin = source.PointedAtType;
                if (SymbolEqualityComparer.Default.Equals(origin, target))
                {
                    return false;
                }

                return true;
            }

            return from is not null && from.SpecialType == SpecialType.System_IntPtr;
        }

        private static IOperation? Unwrap(IOperation? operation)
        {
            var current = operation;
            while (true)
            {
                switch (current)
                {
                    case IConversionOperation { IsImplicit: true } conversion:
                        current = conversion.Operand;
                        break;
                    case IParenthesizedOperation parenthesized:
                        current = parenthesized.Operand;
                        break;
                    default:
                        return current;
                }
            }
        }

        private void Report(Action<Diagnostic> report, SyntaxNode node)
        {
            var message = $"'{SyntaxSnippet.Of(node)}' reads an untyped value. Type it inside a [GuardBoundary] method, or remove the untyped input.";
            _state.Sink.Report(Diagnostic.Create(UggDescriptors.UntypedRead, node.GetLocation(), message), report);
        }
    }
}
