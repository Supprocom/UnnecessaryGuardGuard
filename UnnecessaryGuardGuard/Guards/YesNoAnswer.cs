using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// A method, local function or lambda that only answers yes or no: where the code a <c>return true;</c> or <c>return false;</c> branch
    /// bypasses does nothing but work out the same answer, the two are one expression written on several lines.
    /// </summary>
    internal static class YesNoAnswer
    {
        public static bool Is(Compilation compilation, ISymbol containing, IConditionalOperation test, List<IOperation> bypassed)
        {
            var (inner, _) = InnerFunctionOf(test);
            return IsYesNo(inner ?? containing)
                && test.WhenFalse is null
                && ReturnsTrueOrFalse(test.WhenTrue)
                && bypassed.Count > 0
                && bypassed.All(statement => HasNoEffect(compilation, statement, inner));
        }

        /// <summary>
        /// True for a switch that is itself the returned answer of a function that only answers yes or no: its options are part of the
        /// expression, where nothing in the whole body has an effect.
        /// </summary>
        public static bool IsReturnedSwitch(Compilation compilation, ISymbol containing, ISwitchExpressionOperation dispatch, IOperation body)
        {
            var (inner, function) = InnerFunctionOf(dispatch);
            return IsYesNo(inner ?? containing)
                && dispatch.Parent is IReturnOperation or IConversionOperation { Parent: IReturnOperation }
                && HasNoEffect(compilation, function ?? body, inner);
        }

        /// <summary>True when nothing under <paramref name="root"/> writes outside the method's own locals or calls something that may.</summary>
        public static bool HasNoEffect(Compilation compilation, IOperation root) => HasNoEffect(compilation, root, inner: null);

        // Inside a local function or a lambda, a local of the code around it is not its own.
        private static bool HasNoEffect(Compilation compilation, IOperation root, IMethodSymbol? inner) =>
            root.DescendantsAndSelf().All(node => IsQuiet(compilation, node, inner));

        // The innermost local function or lambda that holds the operation; nothing where the method itself does.
        private static (IMethodSymbol? Symbol, IOperation? Function) InnerFunctionOf(IOperation operation)
        {
            for (var node = operation.Parent; node is not null; node = node.Parent)
            {
                switch (node)
                {
                    case ILocalFunctionOperation local:
                        return (local.Symbol, local);
                    case IAnonymousFunctionOperation lambda:
                        return (lambda.Symbol, lambda);
                    default:
                        break;
                }
            }

            return default;
        }

        // Answers with a bool and hands nothing back by reference.
        private static bool IsYesNo(ISymbol function) =>
            function is IMethodSymbol { IsAsync: false, ReturnType.SpecialType: SpecialType.System_Boolean } method
            && method.Parameters.All(static parameter => parameter.RefKind is not (RefKind.Ref or RefKind.Out));

        private static bool ReturnsTrueOrFalse(IOperation branch) =>
            branch switch
            {
                IBlockOperation { Operations: [var only] } => ReturnsTrueOrFalse(only),
                IReturnOperation { ReturnedValue: ILiteralOperation { ConstantValue: { HasValue: true, Value: bool } } } => true,
                _ => false,
            };

        private static bool IsQuiet(Compilation compilation, IOperation node, IMethodSymbol? inner) =>
            node switch
            {
                IAssignmentOperation or IIncrementOrDecrementOperation =>
                    WriteTargets.AssignedBy(node).All(target => IsOwnLocal(target, inner)) && !RunsOwnOperator(compilation, node),
                IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument => IsOwnLocal(argument.Value, inner),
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

        private static bool IsOwnLocal(IOperation target, IMethodSymbol? inner) =>
            target switch
            {
                IDiscardOperation => true,
                IDeclarationExpressionOperation declaration => IsOwnLocal(declaration.Expression, inner),
                ITupleOperation tuple => tuple.Elements.All(element => IsOwnLocal(element, inner)),
                ILocalReferenceOperation local => local.Local.RefKind == RefKind.None && IsDeclaredUnder(local.Local, inner),
                _ => false,
            };

        private static bool IsDeclaredUnder(ILocalSymbol local, IMethodSymbol? function)
        {
            if (function is null)
            {
                return true;
            }

            for (var owner = local.ContainingSymbol; owner is not null; owner = owner.ContainingSymbol)
            {
                if (SymbolEqualityComparer.Default.Equals(owner, function))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsThrown(IOperation creation) =>
            creation.Parent is IThrowOperation || (creation.Parent is IConversionOperation { Parent: IThrowOperation });
    }
}
