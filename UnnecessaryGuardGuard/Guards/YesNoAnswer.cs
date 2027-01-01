using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// A method that only answers yes or no: where the code a <c>return true;</c> or <c>return false;</c> branch bypasses does nothing but
    /// work out the same answer, the two are one expression written on several lines.
    /// </summary>
    internal static class YesNoAnswer
    {
        public static bool Is(Compilation compilation, ISymbol containing, IConditionalOperation test, List<IOperation> bypassed) =>
            IsInYesNoMethod(containing, test)
            && test.WhenFalse is null
            && ReturnsTrueOrFalse(test.WhenTrue)
            && bypassed.Count > 0
            && bypassed.All(statement => HasNoEffect(compilation, statement));

        /// <summary>
        /// True for a switch that is itself the returned answer of a method that only answers yes or no: its options are part of the
        /// expression, where nothing in the whole body has an effect.
        /// </summary>
        public static bool IsReturnedSwitch(Compilation compilation, ISymbol containing, ISwitchExpressionOperation dispatch, IOperation body) =>
            IsInYesNoMethod(containing, dispatch)
            && dispatch.Parent is IReturnOperation or IConversionOperation { Parent: IReturnOperation }
            && HasNoEffect(compilation, body);

        /// <summary>True when nothing under <paramref name="root"/> writes outside the method's own locals or calls something that may.</summary>
        public static bool HasNoEffect(Compilation compilation, IOperation root) =>
            root.DescendantsAndSelf().All(node => IsQuiet(compilation, node));

        // A bool method that hands nothing back by reference, and the operation is its own, not a lambda's or a local function's.
        private static bool IsInYesNoMethod(ISymbol containing, IOperation operation) =>
            containing is IMethodSymbol { IsAsync: false, ReturnType.SpecialType: SpecialType.System_Boolean } method
            && method.Parameters.All(static parameter => parameter.RefKind is not (RefKind.Ref or RefKind.Out))
            && !operation.Syntax.Ancestors().Any(static node => node is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax);

        private static bool ReturnsTrueOrFalse(IOperation branch) =>
            branch switch
            {
                IBlockOperation { Operations: [var only] } => ReturnsTrueOrFalse(only),
                IReturnOperation { ReturnedValue: ILiteralOperation { ConstantValue: { HasValue: true, Value: bool } } } => true,
                _ => false,
            };

        private static bool IsQuiet(Compilation compilation, IOperation node) =>
            node switch
            {
                IAssignmentOperation or IIncrementOrDecrementOperation =>
                    WriteTargets.AssignedBy(node).All(IsOwnLocal) && !RunsOwnOperator(compilation, node),
                IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument => IsOwnLocal(argument.Value),
                IInvocationOperation call => !FactCalls.IsKillingAsWritten(call, compilation) || CalleeEffects.IsSilent(compilation, call.TargetMethod),
                // The exception a throw makes belongs to the throw.
                IObjectCreationOperation creation => IsThrown(creation) || !FactCalls.IsKillingAsWritten(creation, compilation),
                IUsingOperation or IUsingDeclarationOperation => false,
                IDynamicInvocationOperation or IDynamicMemberReferenceOperation or IDynamicObjectCreationOperation or IDynamicIndexerAccessOperation => false,
                _ => !RunsOwnOperator(compilation, node) && !FactCalls.IsKillingAsWritten(node, compilation),
            };

        private static bool RunsOwnOperator(Compilation compilation, IOperation node)
        {
            var method = node switch
            {
                ICompoundAssignmentOperation compound => compound.OperatorMethod,
                IIncrementOrDecrementOperation increment => increment.OperatorMethod,
                IBinaryOperation binary => binary.OperatorMethod,
                IUnaryOperation unary => unary.OperatorMethod,
                IConversionOperation conversion => conversion.OperatorMethod,
                _ => null,
            };
            return method is not null && WellKnown.HasSourceLocation(method, compilation);
        }

        private static bool IsOwnLocal(IOperation target) =>
            target switch
            {
                IDiscardOperation => true,
                IDeclarationExpressionOperation declaration => IsOwnLocal(declaration.Expression),
                ITupleOperation tuple => tuple.Elements.All(IsOwnLocal),
                ILocalReferenceOperation local => local.Local.RefKind == RefKind.None,
                _ => false,
            };

        private static bool IsThrown(IOperation creation) =>
            creation.Parent is IThrowOperation || (creation.Parent is IConversionOperation { Parent: IThrowOperation });
    }
}
