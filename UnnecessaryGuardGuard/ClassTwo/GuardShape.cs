using System;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// A string that two guards share exactly when they test the same condition on the same values and take the same
    /// action: the operators, the constants, the values read and the target of the diverting branch. A name function
    /// decides how a local, a parameter, a field or a property is spelled, or refuses it by returning null.
    /// </summary>
    internal static class GuardShape
    {
        /// <summary>The shape of a guard's whole fire condition and action; null when it uses something not modelled.</summary>
        public static string? Of(GuardSite guard, Func<ISymbol, string?> name)
        {
            if (guard.FireConditionParts.IsEmpty)
            {
                return null;
            }

            var text = new StringBuilder();
            text.Append(GuardKinds.Name(guard.Kind)).Append('|').Append(guard.ExceptionType?.ToDisplayString()).Append('|').Append(guard.FiresWhenConditionFalse).Append('|');
            if (!AppendAction(text, guard, name))
            {
                return null;
            }

            text.Append('|');
            var spelled = guard.FireConditionParts.All(part =>
            {
                if (!Append(text, part, name))
                {
                    return false;
                }

                text.Append(';');
                return true;
            });
            return spelled ? text.ToString() : null;
        }

        /// <summary>For a <c>break</c> or <c>continue</c> guard, the span of the innermost loop or switch it leaves.</summary>
        public static TextSpan? BranchTargetSpan(GuardSite guard)
        {
            if (DivertingStatement(guard) is not IBranchOperation { BranchKind: BranchKind.Break or BranchKind.Continue } branch)
            {
                return null;
            }

            for (var parent = guard.Operation.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return null;
                }

                if (parent is ILoopOperation || (branch.BranchKind == BranchKind.Break && parent is ISwitchOperation))
                {
                    return parent.Syntax.Span;
                }
            }

            return null;
        }

        /// <summary>The single diverting statement of an <c>if</c> guard, unwrapped from a one-statement block.</summary>
        public static IOperation? DivertingStatement(GuardSite guard)
        {
            if (guard.Operation is not IConditionalOperation conditional || guard.Node is not IfStatementSyntax)
            {
                return null;
            }

            IOperation? branch = guard.FiresWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
            return branch switch
            {
                IBlockOperation => BlockShapes.LoneStatementOf(branch),
                _ => branch,
            };
        }

        private static bool AppendAction(StringBuilder text, GuardSite guard, Func<ISymbol, string?> name)
        {
            switch (guard.Kind)
            {
                case GuardKind.Refuse:
                    return AppendRefuseAction(text, guard, name);
                case GuardKind.Clamp:
                    return guard.Operation switch
                    {
                        IInvocationOperation => true,
                        IConditionalOperation conditional =>
                            Tag(text, "clamp:")
                            && Append(text, ValidityTests.StripConversions(conditional.WhenTrue), name)
                            && Tag(text, ":")
                            && Append(text, ValidityTests.StripConversions(conditional.WhenFalse), name),
                        _ => false,
                    };
                case GuardKind.Reject:
                case GuardKind.Replace:
                case GuardKind.Skip:
                    return AppendBranchAction(text, guard, name);
                case GuardKind.Swallow:
                    return false;
                default:
                    throw new System.Diagnostics.UnreachableException();
            }
        }

        private static bool AppendBranchAction(StringBuilder text, GuardSite guard, Func<ISymbol, string?> name)
        {
            switch (DivertingStatement(guard))
            {
                case IReturnOperation { Kind: OperationKind.Return, ReturnedValue: null }:
                    return Tag(text, "ret:void");
                case IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } returned }:
                    IOperation? stripped = ValidityTests.StripConversions(returned);
                    return stripped is IDefaultValueOperation
                        ? Tag(text, "ret:default:") && Tag(text, stripped.Type?.ToDisplayString() ?? string.Empty)
                        : IsPureExpression(stripped) && Tag(text, "ret:") && Append(text, stripped, name);
                case IBranchOperation { BranchKind: BranchKind.Break or BranchKind.Continue } branch:
                    return BranchTargetSpan(guard) is { } span
                        && Tag(text, "br:")
                        && Tag(text, branch.BranchKind.ToString())
                        && Tag(text, ":")
                        && Tag(text, span.Start.ToString(CultureInfo.InvariantCulture))
                        && Tag(text, ":")
                        && Tag(text, span.Length.ToString(CultureInfo.InvariantCulture));
                case IExpressionStatementOperation { Operation: ISimpleAssignmentOperation assignment }
                    when guard.Kind == GuardKind.Replace
                        && assignment.Target is ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation
                        && IsPureExpression(assignment.Value):
                    return Tag(text, "set:")
                        && Append(text, assignment.Target, name)
                        && Tag(text, "=")
                        && Append(text, ValidityTests.StripConversions(assignment.Value), name);
                default:
                    return false;
            }
        }

        private static bool IsStringContentThrowHelper(IMethodSymbol method) =>
            method.Name is "ThrowIfNullOrEmpty" or "ThrowIfNullOrWhiteSpace"
            && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(method.ContainingType, "System.ArgumentException");

        private static bool AppendRefuseAction(StringBuilder text, GuardSite guard, Func<ISymbol, string?> name)
        {
            if (guard.Operation is IInvocationOperation call)
            {
                if (IsStringContentThrowHelper(call.TargetMethod))
                {
                    return false;
                }

                text.Append("helper:").Append(call.TargetMethod.OriginalDefinition.ToDisplayString());
                foreach (IArgumentOperation argument in ArgumentOrder.ByParameter(call.Arguments))
                {
                    string param = argument.Parameter?.Name ?? string.Empty;
                    text.Append('|').Append(param).Append('=');
                    if (string.Equals(param, "paramName", StringComparison.Ordinal))
                    {
                        if (UnnecessaryGuardGuard.ClassOne.GuardActions.ResolveCallerArgumentParamName(call, argument) is not { } resolved)
                        {
                            return false;
                        }

                        text.Append(NormalizeParamNameForShape(guard, resolved, name));
                        continue;
                    }

                    if (!IsPureExpression(argument.Value) || !Append(text, ValidityTests.StripConversions(argument.Value), name))
                    {
                        return false;
                    }
                }

                return true;
            }

            if (DivertingStatement(guard) is not IThrowOperation { Exception: { } thrownException }
                || ValidityTests.StripConversions(thrownException) is not IObjectCreationOperation { Constructor: { } ctor } creation
                || (creation.Initializer is not null && !creation.Initializer.Initializers.IsEmpty))
            {
                return false;
            }

            text.Append("thrownew:").Append(ctor.OriginalDefinition.ToDisplayString());
            foreach (IArgumentOperation argument in ArgumentOrder.ByParameter(creation.Arguments))
            {
                string param = argument.Parameter?.Name ?? string.Empty;
                text.Append('|').Append(param).Append('=');
                if (string.Equals(param, "paramName", StringComparison.Ordinal)
                    && argument.Value.ConstantValue is { HasValue: true, Value: string paramStr })
                {
                    text.Append("s:").Append(NormalizeParamNameForShape(guard, paramStr, name));
                    continue;
                }

                if (!IsPureExpression(argument.Value) || !Append(text, ValidityTests.StripConversions(argument.Value), name))
                {
                    return false;
                }
            }

            return true;
        }

        private static string NormalizeParamNameForShape(GuardSite guard, string paramName, Func<ISymbol, string?> name)
        {
            if (guard.ContainingSymbol is IMethodSymbol method)
            {
                IParameterSymbol? matching = method.Parameters.FirstOrDefault(p => string.Equals(p.Name, paramName, StringComparison.Ordinal));
                if (matching is not null && string.Equals(name(matching), "$", StringComparison.Ordinal))
                {
                    return "$";
                }
            }

            return paramName;
        }

        private static bool IsPureExpression(IOperation? operation)
        {
            if (operation is null)
            {
                return false;
            }

            foreach (var node in operation.DescendantsAndSelf())
            {
                bool impure = node switch
                {
                    IInvocationOperation invocation => !PureCalls.IsAllowed(invocation),
                    IAssignmentOperation or IIncrementOrDecrementOperation or IAwaitOperation or IObjectCreationOperation
                        or IAnonymousFunctionOperation or IDynamicInvocationOperation or IDynamicObjectCreationOperation => true,
                    IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } => true,
                    IFieldReferenceOperation { Field.IsVolatile: true } => true,
                    _ => false,
                };
                if (impure)
                {
                    return false;
                }
            }

            return true;
        }

        // Apart from Append, so the closure is only allocated when the stack is low.
        private static bool AppendOnFreshStack(StringBuilder text, IOperation? operation, Func<ISymbol, string?> name) =>
            Analysis.DeepStack.RunOnSufficientStack(() => Append(text, operation, name));

        private static bool Append(StringBuilder text, IOperation? operation, Func<ISymbol, string?> name)
        {
            if (!Analysis.DeepStack.HasSufficientExecutionStack())
            {
                return AppendOnFreshStack(text, operation, name);
            }

            if (operation is null)
            {
                return false;
            }

            if (operation.ConstantValue.HasValue)
            {
                text.Append("c(").Append(operation.Type?.ToDisplayString()).Append(':')
                    .Append(Convert.ToString(operation.ConstantValue.Value, CultureInfo.InvariantCulture)).Append(')');
                return true;
            }

            switch (operation)
            {
                case IConversionOperation { OperatorMethod: null } conversion:
                    text.Append("cv(").Append(conversion.Type?.ToDisplayString()).Append(':');
                    return Append(text, conversion.Operand, name) && Close(text);
                case ILocalReferenceOperation local:
                    return Symbol(text, local.Local, name);
                case IParameterReferenceOperation parameter:
                    return Symbol(text, parameter.Parameter, name);
                case IInstanceReferenceOperation:
                    text.Append("this");
                    return true;
                case IFieldReferenceOperation field:
                    return Symbol(text, field.Field.OriginalDefinition, name) && AppendInstance(text, field.Instance, name);
                case IPropertyReferenceOperation property:
                    return Symbol(text, property.Property.OriginalDefinition, name)
                        && AppendInstance(text, property.Instance, name)
                        && AppendArguments(text, property.Arguments, name);
                case IBinaryOperation binary:
                    text.Append('(').Append(binary.OperatorKind).Append(binary.OperatorMethod?.ToDisplayString()).Append(' ');
                    return Append(text, binary.LeftOperand, name) && Space(text) && Append(text, binary.RightOperand, name) && Close(text);
                case IUnaryOperation unary:
                    text.Append('(').Append(unary.OperatorKind).Append(unary.OperatorMethod?.ToDisplayString()).Append(' ');
                    return Append(text, unary.Operand, name) && Close(text);
                case IInvocationOperation call:
                    text.Append("call(").Append(call.TargetMethod.OriginalDefinition.ToDisplayString()).Append(' ');
                    return AppendInstance(text, call.Instance, name) && AppendArguments(text, call.Arguments, name) && Close(text);
                case IIsPatternOperation isPattern:
                    text.Append("is(").Append(string.Concat(isPattern.Pattern.Syntax.ToString().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))).Append(' ');
                    return Append(text, isPattern.Value, name) && Close(text);
                case IArrayElementReferenceOperation element:
                    text.Append("elem(");
                    return Append(text, element.ArrayReference, name) && AppendIndices(text, element, name) && Close(text);
                default:
                    return false;
            }
        }

        private static bool AppendInstance(StringBuilder text, IOperation? instance, Func<ISymbol, string?> name)
        {
            if (instance is null)
            {
                return true;
            }

            text.Append('.');
            return Append(text, instance, name);
        }

        private static bool AppendIndices(StringBuilder text, IArrayElementReferenceOperation element, Func<ISymbol, string?> name)
        {
            return element.Indices.All(index =>
            {
                text.Append(',');
                return Append(text, index, name);
            });
        }

        private static bool AppendArguments(StringBuilder text, ImmutableArray<IArgumentOperation> arguments, Func<ISymbol, string?> name)
        {
            return arguments.All(argument =>
            {
                text.Append(',');
                return Append(text, argument.Value, name);
            });
        }

        private static bool Symbol(StringBuilder text, ISymbol symbol, Func<ISymbol, string?> name)
        {
            var spelled = name(symbol);
            if (spelled is null)
            {
                return false;
            }

            text.Append(spelled);
            return true;
        }

        private static bool Tag(StringBuilder text, string value)
        {
            text.Append(value);
            return true;
        }

        private static bool Space(StringBuilder text)
        {
            text.Append(' ');
            return true;
        }

        private static bool Close(StringBuilder text)
        {
            text.Append(')');
            return true;
        }
    }
}
