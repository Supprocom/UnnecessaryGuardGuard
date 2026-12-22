using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Whether code after a value decides on it: the value is stored in a local that a condition, a loop or a switch then tests, or the
    /// method returns it and a call of that method in the compilation tests the result. Code that tests the value handles it in a way UGG
    /// does not decide for, so a replace that feeds it is no proven loss; it stays an Info. A value that is only mixed into other values
    /// (arithmetic, a stored field), or a returned value of a method whose callers the compilation does not show, is not decided on by
    /// any code UGG can see.
    /// </summary>
    internal static class DownstreamUse
    {
        internal static bool Of(IOperation value, ISymbol containing, ISymbolFacts? facts)
        {
            var node = value;
            var parent = node.Parent;
            while (parent is IConversionOperation or IParenthesizedOperation
                || (parent is IConditionalOperation ternary && (ReferenceEquals(ternary.WhenTrue, node) || ReferenceEquals(ternary.WhenFalse, node))))
            {
                node = parent;
                parent = parent.Parent;
            }

            return parent switch
            {
                IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator } => LocalIsDecidedOn(declarator.Symbol, value),
                ISimpleAssignmentOperation { Target: ILocalReferenceOperation target } assignment when ReferenceEquals(assignment.Value, node) => LocalIsDecidedOn(target.Local, value),
                IReturnOperation => ReturnedValueIsUsed(value, containing, facts),
                _ => false,
            };
        }

        internal static bool ReturnedValueIsUsed(IOperation value, ISymbol containing, ISymbolFacts? facts)
        {
            for (var ancestor = value.Parent; ancestor is not null; ancestor = ancestor.Parent)
            {
                if (ancestor is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return false;
                }
            }

            if (containing is not IMethodSymbol method || facts is not CompilationFacts compilationFacts || compilationFacts.AnalyzedCallersOf(method) is not { } sites)
            {
                return false;
            }

            foreach (var site in sites)
            {
                if (IsDecidedOn(site.Call) || CallResultStoredInDecidedLocal(site.Call))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool CallResultStoredInDecidedLocal(IOperation call)
        {
            var node = call;
            var parent = node.Parent;
            while (parent is IConversionOperation or IParenthesizedOperation
                || (parent is IConditionalOperation ternary && (ReferenceEquals(ternary.WhenTrue, node) || ReferenceEquals(ternary.WhenFalse, node))))
            {
                node = parent;
                parent = parent.Parent;
            }

            return parent switch
            {
                IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator } => LocalIsDecidedOn(declarator.Symbol, call),
                ISimpleAssignmentOperation { Target: ILocalReferenceOperation target } assignment when ReferenceEquals(assignment.Value, node) => LocalIsDecidedOn(target.Local, call),
                _ => false,
            };
        }

        private static bool LocalIsDecidedOn(ILocalSymbol local, IOperation from)
        {
            var root = from;
            while (root.Parent is not null)
            {
                root = root.Parent;
            }

            foreach (var operation in root.DescendantsAndSelf())
            {
                if (operation is ILocalReferenceOperation reference
                    && SymbolEqualityComparer.Default.Equals(reference.Local, local)
                    && IsDecidedOn(reference))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsDecidedOn(IOperation use)
        {
            var current = use;
            while (true)
            {
                var parent = current.Parent;
                switch (parent)
                {
                    case IConversionOperation or IParenthesizedOperation or IIsPatternOperation or ITupleBinaryOperation:
                    case IPropertyReferenceOperation { Property.Type.SpecialType: SpecialType.System_Boolean }:
                    case IFieldReferenceOperation { Field.Type.SpecialType: SpecialType.System_Boolean }:
                    case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not }:
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals or BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual or BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr or BinaryOperatorKind.And or BinaryOperatorKind.Or }:
                        current = parent;
                        continue;
                    case IConditionalOperation conditional:
                        return ReferenceEquals(conditional.Condition, current);
                    case IWhileLoopOperation loop:
                        return ReferenceEquals(loop.Condition, current);
                    case ISwitchOperation dispatch:
                        return ReferenceEquals(dispatch.Value, current);
                    case ISwitchExpressionOperation dispatchExpression:
                        return ReferenceEquals(dispatchExpression.Value, current);
                    default:
                        return false;
                }
            }
        }
    }
}
