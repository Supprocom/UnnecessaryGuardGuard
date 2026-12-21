using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// The effect summary of a callee whose body is in the analysed code (the 20 Dec ruling: a stub body is the code as it is).
    /// A callee is silent when every operation of its body, and of every body it calls, writes nothing outside its own locals and its
    /// <c>out</c> and <c>ref</c> parameters, calls only System.Math or other silent callees, and cannot throw whatever its arguments are.
    /// The body is read to its end; a cycle of calls is not silent.
    /// </summary>
    internal static class CalleeEffects
    {
        /// <summary>True when a call to the method is silent (see the type); false for a library, interface, abstract or virtual member.</summary>
        public static bool IsSilent(Compilation compilation, IMethodSymbol method) =>
            IsSilent(compilation, method, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default));

        /// <summary>The operation of an <c>out var x</c> argument without its declaration wrapper.</summary>
        public static IOperation Unwrap(IOperation value) => value is IDeclarationExpressionOperation declaration ? declaration.Expression : value;

        private static bool IsSilent(Compilation compilation, IMethodSymbol method, HashSet<IMethodSymbol> inProgress)
        {
            IMethodSymbol definition = method.OriginalDefinition;
            if (method.MethodKind is not MethodKind.Ordinary
                || !SiteColumnRules.CanInspectHelperBody(compilation, definition, out IOperation? body)
                || body is null
                || !inProgress.Add(definition))
            {
                return false;
            }

            try
            {
                foreach (IOperation node in body.DescendantsAndSelf())
                {
                    if (!NodeIsSilent(compilation, node, inProgress))
                    {
                        return false;
                    }
                }

                return true;
            }
            finally
            {
                inProgress.Remove(definition);
            }
        }

        private static bool NodeIsSilent(Compilation compilation, IOperation node, HashSet<IMethodSymbol> inProgress)
        {
            switch (node)
            {
                case IMethodBodyOperation or IBlockOperation or IExpressionStatementOperation or IReturnOperation { Kind: OperationKind.Return }
                    or IEmptyOperation or ILiteralOperation or ILocalReferenceOperation or IParameterReferenceOperation
                    or IInstanceReferenceOperation or IDefaultValueOperation or IVariableDeclarationGroupOperation
                    or IVariableDeclarationOperation or IVariableDeclaratorOperation or ISymbolInitializerOperation
                    or IDeclarationExpressionOperation or IParenthesizedOperation:
                    return true;
                case IFieldReferenceOperation { Field.IsStatic: true }:
                    return true;
                case IConditionalOperation:
                    return true;
                case IPropertyReferenceOperation { Instance: IParameterReferenceOperation or ILocalReferenceOperation } property:
                    return property.Arguments.IsEmpty && IsLengthOfSpanOrArray(property.Property, compilation);
                case IFieldReferenceOperation { Instance: IInstanceReferenceOperation }:
                    return true;
                case IConversionOperation conversion:
                    return conversion.OperatorMethod is null
                        && !conversion.IsChecked
                        && (conversion.Conversion.IsIdentity || conversion.Conversion.IsNumeric || (conversion.IsImplicit && conversion.Conversion.IsReference));
                case IBinaryOperation binary:
                    return binary.OperatorMethod is null
                        && !binary.IsChecked
                        && (binary.OperatorKind is not (BinaryOperatorKind.Divide or BinaryOperatorKind.Remainder) || IsFloat(binary.Type));
                case IUnaryOperation unary:
                    return unary.OperatorMethod is null && !unary.IsChecked;
                case ISimpleAssignmentOperation assignment:
                    return !assignment.IsRef && IsOwnTarget(assignment.Target);
                case ICompoundAssignmentOperation compound:
                    return compound.OperatorMethod is null && !compound.IsChecked && IsOwnTarget(compound.Target)
                        && (compound.OperatorKind is not (BinaryOperatorKind.Divide or BinaryOperatorKind.Remainder) || IsFloat(compound.Type));
                case IIncrementOrDecrementOperation increment:
                    return !increment.IsChecked && IsOwnTarget(increment.Target);
                case IArgumentOperation argument:
                    return argument.Parameter is not { RefKind: RefKind.Ref or RefKind.Out } || IsOwnTarget(Unwrap(argument.Value));
                case IInvocationOperation invocation:
                    return (invocation.TargetMethod.IsStatic && FactCalls.IsMathType(invocation.TargetMethod.ContainingType))
                        || ((invocation.Instance is null || invocation.Instance is IInstanceReferenceOperation)
                            && IsSilent(compilation, invocation.TargetMethod, inProgress));
                default:
                    return false;
            }
        }

        // Exactly System.Span<T>.Length, System.ReadOnlySpan<T>.Length or System.Array.Length, identified by the full symbol: it reads a field of the value and cannot throw.
        private static bool IsLengthOfSpanOrArray(IPropertySymbol property, Compilation compilation) =>
            string.Equals(property.Name, "Length", System.StringComparison.Ordinal)
            && WellKnown.IsType(property.ContainingType, compilation, "System.Span`1", "System.ReadOnlySpan`1", "System.Array");

        private static bool IsFloat(ITypeSymbol? type) => type?.SpecialType is SpecialType.System_Single or SpecialType.System_Double;

        // A local of the body, or a parameter that is passed out or by reference; the caller judges what it passed in.
        private static bool IsOwnTarget(IOperation target) =>
            target is ILocalReferenceOperation or IDiscardOperation
            || target is IParameterReferenceOperation { Parameter.RefKind: RefKind.Out or RefKind.Ref };
    }
}
