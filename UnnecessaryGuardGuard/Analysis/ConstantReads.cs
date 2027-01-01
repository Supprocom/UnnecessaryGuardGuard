using System;
using System.Diagnostics;
using System.Globalization;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// The reads of Roslyn's untyped constant values (<c>object</c>), each turned into a typed answer inside a boundary.
    /// </summary>
    internal static class ConstantReads
    {
        /// <summary>True for a compile-time constant that is not <c>null</c>. The compiler gives the value as an untyped object (IOperation.ConstantValue), and this is where it is read.</summary>
        [GuardBoundary]
        public static bool IsNonNull(IOperation operation) => operation.ConstantValue.HasValue && operation.ConstantValue.Value is not null;

        /// <summary>True for a compile-time constant that is <c>null</c>. The compiler gives the value as an untyped object (IOperation.ConstantValue), and this is where it is read.</summary>
        [GuardBoundary]
        public static bool IsNull(IOperation operation) => operation.ConstantValue.HasValue && operation.ConstantValue.Value is null;

        /// <summary>True for the constant <c>false</c>. The compiler gives the value as an untyped object (IOperation.ConstantValue), and this is where it is read.</summary>
        [GuardBoundary]
        public static bool IsFalse(IOperation operation) => operation.ConstantValue.HasValue && operation.ConstantValue.Value is false;

        /// <summary>True for the constant <c>true</c>. The compiler gives the value as an untyped object (IOperation.ConstantValue), and this is where it is read.</summary>
        [GuardBoundary]
        public static bool IsTrue(IOperation operation) => operation.ConstantValue.HasValue && operation.ConstantValue.Value is true;

        /// <summary>True for a numeric constant that equals zero. The compiler gives the value as an untyped object (IOperation.ConstantValue), and this is where it is read.</summary>
        [GuardBoundary]
        public static bool IsZero(IOperation operation)
        {
            if (!operation.ConstantValue.HasValue)
            {
                return false;
            }

            return operation.ConstantValue.Value switch
            {
                sbyte or byte or short or ushort or int or uint or long or ulong => Convert.ToDecimal(operation.ConstantValue.Value, CultureInfo.InvariantCulture) == 0m,
                float f => f == 0f,
                double d => d == 0d,
                decimal m => m == 0m,
                _ => false,
            };
        }

        /// <summary>True for the constant <c>'\0'</c>. The compiler gives the value as an untyped object (IOperation.ConstantValue), and this is where it is read.</summary>
        [GuardBoundary]
        public static bool IsNulCharacter(IOperation operation) => operation.ConstantValue.HasValue && operation.ConstantValue.Value is '\0';

        /// <summary>The integer value of a constant, when it is one. The compiler gives the value as an untyped object (IOperation.ConstantValue), and this is where it is read.</summary>
        [GuardBoundary]
        public static long? IntegerOf(IOperation operation) =>
            operation.ConstantValue.HasValue ? IntegerOfValue(operation.ConstantValue.Value) : null;

        /// <summary>The integer value of an explicit parameter default, when it has one. The compiler gives the default as an untyped object (IParameterSymbol.ExplicitDefaultValue), and IntegerOfValue reads it.</summary>
        [GuardBoundary]
        public static long? IntegerOfDefault(IParameterSymbol parameter) =>
            parameter.HasExplicitDefaultValue ? IntegerOfValue(parameter.ExplicitDefaultValue) : null;

        /// <summary>Invariant display text of an operation's compile-time constant value, or null when it has none. The compiler gives the value as an untyped object (IOperation.ConstantValue), and this is where it is read.</summary>
        [GuardBoundary]
        public static string? DisplayOfOperationConstant(IOperation operation) =>
            operation.ConstantValue.HasValue ? FormatValue(operation.ConstantValue.Value) : null;

        /// <summary>Invariant display text of a <c>const</c> field or local symbol's value, or null when it has none. The compiler gives the value as an untyped object (IFieldSymbol.ConstantValue, ILocalSymbol.ConstantValue), and FormatValue reads it.</summary>
        [GuardBoundary]
        public static string? DisplayOfSymbolConstant(ISymbol symbol) =>
            symbol switch
            {
                IFieldSymbol { HasConstantValue: true } field => FormatValue(field.ConstantValue),
                ILocalSymbol { HasConstantValue: true } local => FormatValue(local.ConstantValue),
                _ => null,
            };

        /// <summary>The integer value of a constant of an integer type, a bool or a char counting as its number; null for any other value (a ulong above the largest long too). The compiler gives the value as an untyped object (IOperation.ConstantValue), and this is where it is read.</summary>
        [GuardBoundary]
        public static long? IntegerOfConstant(object? value) =>
            value switch
            {
                bool or char => Convert.ToInt64(value, CultureInfo.InvariantCulture),
                _ => IntegerOfValue(value),
            };

        // The value is the untyped object the compiler gives for a constant or a parameter default, and this is where its integer type is read.
        [GuardBoundary]
        private static long? IntegerOfValue(object? value) =>
            value switch
            {
                sbyte or byte or short or ushort or int or uint or long => Convert.ToInt64(value, CultureInfo.InvariantCulture),
                ulong u when u <= long.MaxValue => (long)u,
                _ => null,
            };

        // The value is the untyped object the compiler gives for a constant, and this is where its type is read to format it.
        [GuardBoundary]
        private static string? FormatValue(object? value) =>
            value switch
            {
                null => null,
                bool b => b ? "true" : "false",
                string s => "\"" + s + "\"",
                char c => "'" + c + "'",
                float f => f.ToString("R", CultureInfo.InvariantCulture),
                double d => d.ToString("R", CultureInfo.InvariantCulture),
                decimal m => m.ToString(CultureInfo.InvariantCulture),
                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                _ => Convert.ToString(value, CultureInfo.InvariantCulture),
            };

        /// <summary>
        /// The value of an attribute argument that the compiler has typed as <typeparamref name="T"/> (a string, a type); null when the argument is
        /// absent, null or in error.
        /// An attribute argument's TypedConstant.Value is an untyped object, and this is where it is read.
        /// </summary>
        [GuardBoundary]
        public static T? TypedClassOf<T>(TypedConstant constant)
            where T : class =>
            constant.Kind is TypedConstantKind.Error or TypedConstantKind.Array
                ? null
                : constant.Value switch
                {
                    null => null,
                    T typed => typed,
                    _ => throw new UnreachableException("The compiler checked the attribute argument against its parameter type, so only that type can arrive."),
                };

        /// <summary>As <see cref="TypedClassOf{T}"/>, for a value type (an <c>int</c>, an enum's underlying value). An attribute argument's TypedConstant.Value is an untyped object, and this is where it is read.</summary>
        [GuardBoundary]
        public static T? TypedStructOf<T>(TypedConstant constant)
            where T : struct =>
            constant.Kind is TypedConstantKind.Error or TypedConstantKind.Array
                ? null
                : constant.Value switch
                {
                    null => null,
                    T typed => typed,
                    _ => throw new UnreachableException("The compiler checked the attribute argument against its parameter type, so only that type can arrive."),
                };

        /// <summary>The boolean value of an attribute argument, when it is one. An attribute argument's TypedConstant.Value is an untyped object, and this is where it is read.</summary>
        [GuardBoundary]
        public static bool? BoolOf(TypedConstant constant) => constant.Value is bool value ? value : null;

        /// <summary>The string value of an attribute argument, when it is one. An attribute argument's TypedConstant.Value is an untyped object, and this is where it is read.</summary>
        [GuardBoundary]
        public static string? StringOf(TypedConstant constant) => constant.Value as string;

        /// <summary>The value of a numeric attribute argument as a double, or null when it is none. An attribute argument's TypedConstant.Value is an untyped object, and DoubleOfValue reads it.</summary>
        [GuardBoundary]
        public static double? DoubleOf(TypedConstant constant) => DoubleOfValue(constant.Value);

        /// <summary>A numeric constant value as a double, or null when it is none. The value is the untyped object the compiler gives for a constant or an attribute argument, and this is where it is read.</summary>
        [GuardBoundary]
        public static double? DoubleOfValue(object? value)
        {
            try
            {
                return value is null ? null : Convert.ToDouble(value, CultureInfo.InvariantCulture);
            }
            catch (Exception ex) when (ex is InvalidCastException or FormatException or OverflowException)
            {
                return null;
            }
        }

        /// <summary>
        /// Exact comparison of two numeric constant values (-1, 0, or 1), preserving full 64-bit signed/unsigned and 96-bit decimal precision;
        /// null when either value is non-numeric or <c>NaN</c>.
        /// Both values are the untyped objects the compiler gives for constants (IOperation.ConstantValue), and this is where they are read.
        /// </summary>
        [GuardBoundary]
        public static int? CompareNumbers(object? first, object? second)
        {
            if (TryDecimal(first, out decimal leftDecimal) && TryDecimal(second, out decimal rightDecimal))
            {
                return decimal.Compare(leftDecimal, rightDecimal);
            }

            if (TryDouble(first, out double leftDouble) && TryDouble(second, out double rightDouble))
            {
                if (double.IsNaN(leftDouble) || double.IsNaN(rightDouble))
                {
                    return null;
                }

                return leftDouble < rightDouble ? -1 : leftDouble > rightDouble ? 1 : 0;
            }

            return null;
        }

        // The value is an untyped constant object from the compiler, and this is where its type is read.
        [GuardBoundary]
        private static bool TryDecimal(object? value, out decimal result)
        {
            switch (value)
            {
                case sbyte or byte or short or ushort or int or uint or long or ulong or decimal:
                    result = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
                    return true;
                case char ch:
                    result = ch;
                    return true;
                default:
                    result = 0m;
                    return false;
            }
        }

        // The value is an untyped constant object from the compiler, and this is where its type is read.
        [GuardBoundary]
        private static bool TryDouble(object? value, out double result)
        {
            switch (value)
            {
                case sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal:
                    result = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                    return true;
                case char ch:
                    result = ch;
                    return true;
                default:
                    result = 0d;
                    return false;
            }
        }

        /// <summary>A numeric constant as a decimal, or null when it is none or out of a decimal's range. The compiler gives the value as an untyped object (IOperation.ConstantValue), and this is where it is read.</summary>
        [GuardBoundary]
        public static decimal? DecimalOf(IOperation operation) =>
            operation.ConstantValue.Value switch
            {
                sbyte or byte or short or ushort or int or uint or long or ulong or decimal => Convert.ToDecimal(operation.ConstantValue.Value, CultureInfo.InvariantCulture),
                double wide when Math.Abs(wide) < (double)decimal.MaxValue => (decimal)wide,
                float narrow when Math.Abs(narrow) < (float)decimal.MaxValue => (decimal)narrow,
                _ => null,
            };

        /// <summary>True for a numeric constant strictly less than zero. The compiler gives the value as an untyped object (IOperation.ConstantValue), and this is where it is read.</summary>
        [GuardBoundary]
        public static bool IsNegativeNumber(IOperation operation) =>
            operation.ConstantValue.HasValue
            && operation.ConstantValue.Value is not null and not bool
            && CompareNumbers(operation.ConstantValue.Value, 0) is < 0;

        /// <summary>True when <paramref name="operation"/> is a compile-time constant equal to <paramref name="field"/>'s constant value.</summary>
        [GuardBoundary]
        public static bool EqualsFieldConstant(IOperation operation, IFieldSymbol field) =>
            field.HasConstantValue
            && operation.ConstantValue.HasValue
            && Equals(operation.ConstantValue.Value, field.ConstantValue);

        /// <summary>The <see cref="System.Numerics.BigInteger"/> value of an operation's compile-time integer or char constant, or null.</summary>
        [GuardBoundary]
        public static System.Numerics.BigInteger? BigIntegerOfOperation(IOperation operation) =>
            operation.ConstantValue.HasValue ? BigIntegerOfValue(operation.ConstantValue.Value) : null;

        /// <summary>The <see cref="System.Numerics.BigInteger"/> value of a constant field symbol, or null.</summary>
        [GuardBoundary]
        public static System.Numerics.BigInteger? BigIntegerOfField(IFieldSymbol field) =>
            field.HasConstantValue ? BigIntegerOfValue(field.ConstantValue) : null;

        // The value is an untyped constant object from the compiler, and this is where its type is read.
        [GuardBoundary]
        private static System.Numerics.BigInteger? BigIntegerOfValue(object? value) =>
            value switch
            {
                ulong unsigned => unsigned,
                char character => character,
                sbyte or byte or short or ushort or int or uint or long => Convert.ToInt64(value, CultureInfo.InvariantCulture),
                _ => null,
            };
    }
}
