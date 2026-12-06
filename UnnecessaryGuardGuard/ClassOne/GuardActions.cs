using System;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// The action of a guard: what its diverting branch does. Two guards have the same action when it is the same kind and
    /// the same target (spec section 3): the same exception type, the same returned constant, the same loop, the same
    /// written location and value. A guard whose action can't be compared has no action.
    /// </summary>
    internal static class GuardActions
    {
        /// <summary>A text that is equal for two guards with the same action, or null when the action can't be compared.</summary>
        public static string? KeyOf(GuardSite site)
        {
            switch (site.Operation)
            {
                case IInvocationOperation invocation when site.Kind == GuardKind.Refuse:
                    return KeyOfHelper(invocation.TargetMethod, site.ExceptionType);
                case IConditionalOperation conditional when site.Node is IfStatementSyntax:
                    return KeyOfIf(site, conditional);
                default:
                    return null;
            }
        }

        /// <summary>True for an <c>if</c> guard whose continuing branch holds no statement, so nothing runs between its condition and what follows.</summary>
        public static bool ContinuesImmediately(GuardSite site)
        {
            if (site.Operation is not IConditionalOperation conditional)
            {
                return site.Operation is IInvocationOperation;
            }

            IOperation? continuing = site.FiresWhenConditionFalse ? conditional.WhenTrue : conditional.WhenFalse;
            return continuing is null || (continuing is IBlockOperation { Operations.IsEmpty: true });
        }

        private static string? KeyOfHelper(IMethodSymbol method, ITypeSymbol? exceptionType)
        {
            if (string.Equals(method.Name, "ThrowIfNullOrEmpty", StringComparison.Ordinal)
                || string.Equals(method.Name, "ThrowIfNullOrWhiteSpace", StringComparison.Ordinal))
            {
                // Two exception types, by the argument: not one action.
                return null;
            }

            return exceptionType is null ? null : "refuse:" + exceptionType.ToDisplayString();
        }

        private static string? KeyOfIf(GuardSite site, IConditionalOperation conditional)
        {
            IOperation? branch = site.FiresWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
            if (branch is null)
            {
                return null;
            }

            if (site.Kind == GuardKind.Refuse)
            {
                return site.ExceptionType is { } type ? "refuse:" + type.ToDisplayString() : null;
            }

            IOperation? last = LastStatement(branch);
            switch (last)
            {
                case IReturnOperation returned:
                    return KeyOfReturn(returned);
                case IBranchOperation branched:
                    return "branch:" + branched.BranchKind;
                default:
                    return site.Kind == GuardKind.Replace ? KeyOfWrites(branch) : null;
            }
        }

        private static string? KeyOfReturn(IReturnOperation returned)
        {
            IOperation? value = ValidityTests.StripConversions(returned.ReturnedValue);
            if (value is null)
            {
                return "return";
            }

            if (value is IDefaultValueOperation)
            {
                return "return:default";
            }

            return value.ConstantValue.HasValue
                ? "return:" + Convert.ToString(value.ConstantValue.Value, CultureInfo.InvariantCulture) + ":" + value.Type?.ToDisplayString()
                : null;
        }

        private static string? KeyOfWrites(IOperation branch)
        {
            var statements = branch is IBlockOperation block ? block.Operations : System.Collections.Immutable.ImmutableArray.Create(branch);
            if (statements.IsEmpty)
            {
                return null;
            }

            var texts = statements.Select(WriteText).ToList();
            return texts.Any(static text => text is null) ? null : "writes:" + string.Join(";", texts);
        }

        private static string? WriteText(IOperation statement)
        {
            bool constantAssignment = statement is IExpressionStatementOperation { Operation: ISimpleAssignmentOperation assignment }
                && assignment.Value.ConstantValue.HasValue
                && assignment.Target is ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation;
            return constantAssignment ? ProofText.Normalize(statement.Syntax) : null;
        }

        private static IOperation? LastStatement(IOperation operation)
        {
            switch (operation)
            {
                case IBlockOperation block:
                    return block.Operations.IsEmpty ? null : LastStatement(block.Operations[block.Operations.Length - 1]);
                case IExpressionStatementOperation statement:
                    return statement.Operation;
                default:
                    return operation;
            }
        }
    }
}
