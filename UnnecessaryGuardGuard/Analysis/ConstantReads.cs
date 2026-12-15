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
        /// <summary>True for a compile-time constant that is not <c>null</c>.</summary>
        [GuardBoundary]
        public static bool IsNonNull(IOperation operation) => operation.ConstantValue.HasValue && operation.ConstantValue.Value is not null;

        /// <summary>True for a compile-time constant that is <c>null</c>.</summary>
        [GuardBoundary]
        public static bool IsNull(IOperation operation) => operation.ConstantValue.HasValue && operation.ConstantValue.Value is null;

        /// <summary>True for the constant <c>false</c>.</summary>
        [GuardBoundary]
        public static bool IsFalse(IOperation operation) => operation.ConstantValue.HasValue && operation.ConstantValue.Value is false;

        /// <summary>True for the constant <c>true</c>.</summary>
        [GuardBoundary]
        public static bool IsTrue(IOperation operation) => operation.ConstantValue.HasValue && operation.ConstantValue.Value is true;

        /// <summary>True for a numeric constant that equals zero.</summary>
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

        /// <summary>The integer value of a constant, when it is one.</summary>
        [GuardBoundary]
        public static long? IntegerOf(IOperation operation) =>
            operation.ConstantValue.HasValue ? IntegerOfValue(operation.ConstantValue.Value) : null;

        /// <summary>The integer value of an explicit parameter default, when it has one.</summary>
        [GuardBoundary]
        public static long? IntegerOfDefault(IParameterSymbol parameter) =>
            parameter.HasExplicitDefaultValue ? IntegerOfValue(parameter.ExplicitDefaultValue) : null;

        /// <summary>Invariant display text of an operation's compile-time constant value, or null when it has none.</summary>
        [GuardBoundary]
        public static string? DisplayOfOperationConstant(IOperation operation) =>
            operation.ConstantValue.HasValue ? FormatValue(operation.ConstantValue.Value) : null;

        /// <summary>Invariant display text of a <c>const</c> field or local symbol's value, or null when it has none.</summary>
        [GuardBoundary]
        public static string? DisplayOfSymbolConstant(ISymbol symbol) =>
            symbol switch
            {
                IFieldSymbol { HasConstantValue: true } field => FormatValue(field.ConstantValue),
                ILocalSymbol { HasConstantValue: true } local => FormatValue(local.ConstantValue),
                _ => null,
            };

        [GuardBoundary]
        private static long? IntegerOfValue(object? value) =>
            value switch
            {
                sbyte or byte or short or ushort or int or uint or long => Convert.ToInt64(value, CultureInfo.InvariantCulture),
                ulong u when u <= long.MaxValue => (long)u,
                _ => null,
            };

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

        /// <summary>As <see cref="TypedClassOf{T}"/>, for a value type (an <c>int</c>, an enum's underlying value).</summary>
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

        /// <summary>A key that the caller knows is a <typeparamref name="T"/>; <paramref name="why"/> says why only that can arrive.</summary>
        [GuardBoundary]
        public static T OnlyOf<T>(object key, string why)
            where T : class =>
            key switch
            {
                T typed => typed,
                _ => throw new UnreachableException(why),
            };

        /// <summary>The boolean value of an attribute argument, when it is one.</summary>
        [GuardBoundary]
        public static bool? BoolOf(TypedConstant constant) => constant.Value is bool value ? value : null;

        /// <summary>The integer value of an attribute argument, when it is an <c>int</c>.</summary>
        [GuardBoundary]
        public static int? IntOf(TypedConstant constant) => constant.Value is int value ? value : null;

        /// <summary>The string value of an attribute argument, when it is one.</summary>
        [GuardBoundary]
        public static string? StringOf(TypedConstant constant) => constant.Value as string;

        /// <summary>The value of a numeric attribute argument as a double, or null when it is none.</summary>
        [GuardBoundary]
        public static double? DoubleOf(TypedConstant constant) => DoubleOfValue(constant.Value);

        /// <summary>A numeric constant value as a double, or null when it is none.</summary>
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
    }
}
