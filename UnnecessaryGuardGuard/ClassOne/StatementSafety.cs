using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// Which statements the proof may carry a state through. Between a part and the check that covers it there may be
    /// no exit, no call outside the operation table, no write except to locals, and no operation that can throw unless
    /// the same operation already ran before the part (spec section 3).
    /// </summary>
    internal static class StatementSafety
    {
        /// <summary>
        /// True for a statement with no branch, loop, short-circuit, conditional expression or exit inside, so that the
        /// effects of its operations all happen, in order.
        /// </summary>
        public static bool IsStraightLine(IOperation statement)
        {
            if (statement is not (IExpressionStatementOperation or IVariableDeclarationGroupOperation))
            {
                return false;
            }

            foreach (IOperation node in statement.DescendantsAndSelf())
            {
                bool breaksLine = node.Kind is OperationKind.Conditional or OperationKind.Coalesce or OperationKind.CoalesceAssignment
                    or OperationKind.ConditionalAccess or OperationKind.SwitchExpression or OperationKind.Switch or OperationKind.Try
                    or OperationKind.Lock or OperationKind.Using or OperationKind.UsingDeclaration or OperationKind.AnonymousFunction
                    or OperationKind.LocalFunction or OperationKind.Throw or OperationKind.Return or OperationKind.YieldReturn
                    or OperationKind.Branch or OperationKind.Await or OperationKind.Labeled
                    || node is ILoopOperation
                    || node is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr };
                if (breaksLine)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// True when a statement is an assignment, an increment or a declaration of locals, from expressions that call
        /// nothing outside the operation table and create nothing. The statement may throw only where the same operation
        /// ran before the part (<paramref name="ran"/>) and nothing it reads was written since (<paramref name="written"/>).
        /// </summary>
        public static bool IsCarriable(IOperation statement, FactContext context, IReadOnlyList<IOperation> ran, ISet<ISymbol> written)
        {
            if (!IsStraightLine(statement))
            {
                return false;
            }

            var writes = new List<ISymbol>();
            foreach (IOperation node in statement.DescendantsAndSelf())
            {
                if (node is IAssignmentOperation or IIncrementOrDecrementOperation or IVariableDeclaratorOperation or IVariableDeclarationOperation or IVariableDeclarationGroupOperation or IExpressionStatementOperation)
                {
                    // UGG override: UGG3002
                    // Drop: a write that carries no fact stops the scan of the statement
                    // Trace: the statement is then not safe, so the part that follows it is proven without its facts: UGG says less, never more
                    if (!CarriableWrite(node, context, writes))
                    {
                        return false;
                    }

                    continue;
                }

                // UGG override: UGG3002
                // Drop: an impure node stops the scan of the statement
                // Trace: the statement is then not safe, so the part that follows it is proven without its facts: UGG says less, never more
                if (!IsPureNode(node) || (CanThrow(node) && !RanBefore(node, ran, written)))
                {
                    return false;
                }
            }

            foreach (ISymbol symbol in writes)
            {
                written.Add(symbol);
            }

            return true;
        }

        /// <summary>
        /// True when every operation of a condition is pure and can throw only where the same operation already ran.
        /// </summary>
        public static bool IsQuietCondition(IOperation condition, IReadOnlyList<IOperation> ran, ISet<ISymbol> written) =>
            condition.DescendantsAndSelf().All(node => IsPureNode(node) && !HasWrite(node) && (!CanThrow(node) || RanBefore(node, ran, written)));

        /// <summary>The symbols a statement writes: assigned and incremented values and declared locals.</summary>
        public static IEnumerable<ISymbol> Writes(IOperation statement)
        {
            foreach (IOperation node in statement.DescendantsAndSelf())
            {
                switch (node)
                {
                    case IAssignmentOperation assignment when SymbolOf(assignment.Target) is { } target:
                        yield return target;
                        break;
                    case IIncrementOrDecrementOperation increment when SymbolOf(increment.Target) is { } incremented:
                        yield return incremented;
                        break;
                    case IVariableDeclaratorOperation declarator:
                        yield return declarator.Symbol;
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>The local, parameter or field an operation refers to, or null.</summary>
        public static ISymbol? SymbolOf(IOperation? operation) =>
            operation switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                IFieldReferenceOperation field => field.Field,
                _ => null,
            };

        /// <summary>True when the operation can raise an exception (or leave) when it runs.</summary>
        public static bool CanThrow(IOperation node)
        {
            switch (node)
            {
                case IArrayElementReferenceOperation:
                case IObjectCreationOperation:
                case IArrayCreationOperation:
                case IAwaitOperation:
                case IThrowOperation:
                    return true;
                case IBinaryOperation binary:
                    return binary.IsChecked || (IsIntegerDivision(binary) && !binary.ConstantValue.HasValue);
                case IUnaryOperation unary:
                    return unary.IsChecked;
                case IConversionOperation conversion:
                    return conversion.IsChecked || (!conversion.Conversion.IsImplicit && !conversion.Conversion.IsNumeric && !conversion.Conversion.IsIdentity);
                case IInvocationOperation invocation:
                    return !IsQuietCall(invocation.TargetMethod);
                case IFieldReferenceOperation field:
                    return field.Instance is not null and not IInstanceReferenceOperation;
                case IPropertyReferenceOperation property:
                    return property.Instance is not null and not IInstanceReferenceOperation;
                default:
                    return false;
            }
        }

        private static bool IsIntegerDivision(IBinaryOperation binary) =>
            binary.OperatorKind is BinaryOperatorKind.Divide or BinaryOperatorKind.Remainder
            && FactTypes.FamilyOf(binary.Type) == FactFamily.Integer;

        private static bool IsQuietCall(IMethodSymbol method)
        {
            if (string.Equals(method.Name, "Clamp", System.StringComparison.Ordinal))
            {
                return false;
            }

            INamedTypeSymbol type = method.ContainingType;
            if (FactCalls.IsMathType(type))
            {
                return FactTypes.FamilyOf(method.ReturnType) == FactFamily.Float;
            }

            if (type.SpecialType is SpecialType.System_Single or SpecialType.System_Double)
            {
                return !method.Name.StartsWith("Parse", System.StringComparison.Ordinal)
                    && !method.Name.StartsWith("CreateChecked", System.StringComparison.Ordinal)
                    && !(string.Equals(method.Name, "CompareTo", System.StringComparison.Ordinal)
                        && method.Parameters.Length == 1
                        && method.Parameters[0].Type.SpecialType == SpecialType.System_Object);
            }

            return type.SpecialType == SpecialType.System_String
                && method.IsStatic
                && method.Name.StartsWith("IsNullOr", System.StringComparison.Ordinal);
        }

        private static bool IsPureNode(IOperation node) =>
            node switch
            {
                IInvocationOperation invocation => FactCalls.IsOperationTable(invocation.TargetMethod),
                IObjectCreationOperation or IArrayCreationOperation or IAwaitOperation or IAnonymousFunctionOperation => false,
                IBinaryOperation binary => binary.OperatorMethod is null || FactCalls.IsOperationTable(binary.OperatorMethod),
                IPropertyReferenceOperation property => FactCalls.IsLibraryProperty(property.Property) || FactCalls.IsPlainAutoProperty(property.Property),
                _ => true,
            };

        private static bool HasWrite(IOperation node) =>
            node is IAssignmentOperation or IIncrementOrDecrementOperation || (node is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out });

        private static bool CarriableWrite(IOperation node, FactContext context, List<ISymbol> writes)
        {
            switch (node)
            {
                case IAssignmentOperation assignment:
                    return NoteLocalWrite(assignment.Target, context, writes);
                case IIncrementOrDecrementOperation increment:
                    return NoteLocalWrite(increment.Target, context, writes);
                case IVariableDeclaratorOperation declarator:
                    if (context.KeyOfLocal(declarator.Symbol) is null)
                    {
                        return false;
                    }

                    writes.Add(declarator.Symbol);
                    return true;
                default:
                    return true;
            }
        }

        private static bool NoteLocalWrite(IOperation target, FactContext context, List<ISymbol> writes)
        {
            if (target is not ILocalReferenceOperation local || context.TryGetKey(local) is null)
            {
                return false;
            }

            writes.Add(local.Local);
            return true;
        }

        private static bool RanBefore(IOperation node, IReadOnlyList<IOperation> ran, ISet<ISymbol> written)
        {
            bool equivalent = ran.Any(other => SyntaxFactory.AreEquivalent(node.Syntax, other.Syntax, topLevel: false));
            return equivalent && !node.DescendantsAndSelf().Any(inner => SymbolOf(inner) is { } symbol && written.Contains(symbol));
        }
    }
}
