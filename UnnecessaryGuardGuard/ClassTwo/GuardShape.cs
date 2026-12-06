using System;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// A string that two guards share exactly when they test the same condition on the same values: the operators, the
    /// constants and the values read. A name function decides how a local, a parameter, a field or a property is spelled,
    /// or refuses it by returning null.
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
            foreach (var part in guard.FireConditionParts)
            {
                if (!Append(text, part, name))
                {
                    return null;
                }

                text.Append(';');
            }

            return text.ToString();
        }

        private static bool Append(StringBuilder text, IOperation? operation, Func<ISymbol, string?> name)
        {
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
            foreach (var index in element.Indices)
            {
                text.Append(',');
                if (!Append(text, index, name))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool AppendArguments(StringBuilder text, ImmutableArray<IArgumentOperation> arguments, Func<ISymbol, string?> name)
        {
            foreach (var argument in arguments)
            {
                text.Append(',');
                if (!Append(text, argument.Value, name))
                {
                    return false;
                }
            }

            return true;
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
