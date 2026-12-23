using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// What a zero quotient says about a length. For a length <c>n</c> and constants <c>k &gt;= 0</c> and <c>c &gt; 0</c>, computed
    /// without wrapping, <c>n * (n - k) / c == 0</c> gives <c>n &lt;= max(k, c - 1)</c>: a larger <c>n</c> makes the second factor at
    /// least one and the product at least <c>n</c>, so at least <c>c</c>.
    /// </summary>
    internal static class ProductBound
    {
        /// <summary>The value whose length the zero quotient bounds, and the bound, or null when the expression is not one.</summary>
        public static (TrackedValue Owner, long Bound)? OfZero(FactContext context, IOperation expression)
        {
            if (Exact(expression) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Divide, OperatorMethod: null } quotient
                || Constant(quotient.RightOperand) is not { } divisor
                || divisor <= 0
                || !IsInteger(quotient.Type)
                || Exact(quotient.LeftOperand) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Multiply, OperatorMethod: null } product
                || !IsInteger(product.Type)
                || !(product.IsChecked || product.Type?.SpecialType == SpecialType.System_Int64)
                || Exact(product.RightOperand) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Subtract, OperatorMethod: null } less
                || !IsInteger(less.Type)
                || Constant(less.RightOperand) is not { } subtrahend
                || subtrahend < 0
                || LengthOwner(context, product.LeftOperand) is not { } first
                || LengthOwner(context, less.LeftOperand) is not { } second
                || !first.Equals(second))
            {
                return null;
            }

            // UGG override: UGG7001
            // Why: divisor - 1 is the greatest remainder of a division by divisor.
            return (first, System.Math.Max(subtrahend, divisor - 1));
        }

        // The expression under the conversions between integers that cannot change its value without throwing: widening and checked
        // ones. A floating-point value rounds, so nothing is read through or from one.
        private static IOperation Exact(IOperation operation)
        {
            while (true)
            {
                switch (operation)
                {
                    case IParenthesizedOperation parenthesized:
                        operation = parenthesized.Operand;
                        break;
                    case IConversionOperation { OperatorMethod: null } conversion
                        when (conversion.IsChecked || conversion.Conversion.IsImplicit) && IsInteger(conversion.Type) && IsInteger(conversion.Operand.Type):
                        operation = conversion.Operand;
                        break;
                    default:
                        return operation;
                }
            }
        }

        private static bool IsInteger(ITypeSymbol? type) =>
            type?.SpecialType is SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16
                or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64;

        private static long? Constant(IOperation operation) =>
            operation.ConstantValue is { HasValue: true } constant ? ConstantReads.IntegerOfConstant(constant.Value) : null;

        // An array, span or string: its length never changes while it is the same value.
        private static TrackedValue? LengthOwner(FactContext context, IOperation operation) =>
            context.TryGetTarget(Exact(operation), FactFamily.Integer) is { IsLength: true } length
            && (length.Key.Type is IArrayTypeSymbol || FactContext.IsSpanType(length.Key.Type, context.Compilation) || length.Key.Type?.SpecialType == SpecialType.System_String)
                ? length.Key
                : null;
    }
}
