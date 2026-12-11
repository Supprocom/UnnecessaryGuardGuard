using System;
using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// What a literal is for the limits class (spec 20.4): any compile-time constant (Roslyn's <c>ConstantValue.HasValue</c>), a
    /// <c>static readonly</c> field initialized from one, and <c>TimeSpan.From*(…)</c> or <c>new TimeSpan(…)</c> of those.
    /// </summary>
    internal static class Literals
    {
        private const string TimeSpanName = "System.TimeSpan";

        /// <summary>True for a compile-time constant that is not <c>null</c>.</summary>
        public static bool IsConstant(IOperation operation) =>
            ConstantReads.IsNonNull(operation);

        /// <summary>True for a <c>static readonly</c> field (whether it is initialized from a literal is decided from its declaration).</summary>
        public static bool IsStaticReadonly(IFieldSymbol field) => field.IsStatic && field.IsReadOnly && !field.IsConst;

        /// <summary>True for <c>TimeSpan.FromSeconds</c> and the other <c>TimeSpan.From*</c> factories.</summary>
        public static bool IsTimeSpanFactory(IMethodSymbol method) =>
            method.IsStatic
            && method.Name.StartsWith("From", StringComparison.Ordinal)
            && string.Equals(LimitNames.QualifiedName(method.ContainingType), TimeSpanName, StringComparison.Ordinal);

        /// <summary>True for a constructor of <c>TimeSpan</c>.</summary>
        public static bool IsTimeSpanConstructor(IMethodSymbol constructor) =>
            string.Equals(LimitNames.QualifiedName(constructor.ContainingType), TimeSpanName, StringComparison.Ordinal);

        /// <summary>True for a number, an enum or a <c>TimeSpan</c>: the kinds of value a bound can be.</summary>
        public static bool IsQuantityType(ITypeSymbol? type)
        {
            if (type is null)
            {
                return false;
            }

            return ValidityTests.IsNumeric(type)
                || type.TypeKind == TypeKind.Enum
                || string.Equals(LimitNames.QualifiedName(type), TimeSpanName, StringComparison.Ordinal);
        }

        /// <summary>True when the operation is a compile-time constant that equals zero.</summary>
        public static bool IsZero(IOperation operation) => ConstantReads.IsZero(operation);

        /// <summary>
        /// E4 (spec 20.3): true when the constant is an extreme of <paramref name="type"/> itself: <c>T.MinValue</c> or
        /// <c>T.MaxValue</c> of an integer type, or an infinity or <c>±MaxValue</c> of float or double. A constant of another
        /// type (an <c>int.MaxValue</c> in a clamp that works in <c>long</c>) is not an extreme of this one.
        /// </summary>
        [GuardBoundary]
        public static bool IsOwnExtreme(IOperation bound, ITypeSymbol? type)
        {
            if (type is null || !bound.ConstantValue.HasValue)
            {
                return false;
            }

            object? value = bound.ConstantValue.Value;
            return type.SpecialType switch
            {
                SpecialType.System_SByte => value is sbyte v && (v == sbyte.MinValue || v == sbyte.MaxValue),
                SpecialType.System_Byte => value is byte v && (v == byte.MinValue || v == byte.MaxValue),
                SpecialType.System_Int16 => value is short v && (v == short.MinValue || v == short.MaxValue),
                SpecialType.System_UInt16 => value is ushort v && (v == ushort.MinValue || v == ushort.MaxValue),
                SpecialType.System_Int32 => value is int v && (v == int.MinValue || v == int.MaxValue),
                SpecialType.System_UInt32 => value is uint v && (v == uint.MinValue || v == uint.MaxValue),
                SpecialType.System_Int64 => value is long v && (v == long.MinValue || v == long.MaxValue),
                SpecialType.System_UInt64 => value is ulong v && (v == ulong.MinValue || v == ulong.MaxValue),
                SpecialType.System_Single => value is float v && (float.IsInfinity(v) || v == float.MaxValue || v == float.MinValue),
                SpecialType.System_Double => value is double v && (double.IsInfinity(v) || v == double.MaxValue || v == double.MinValue),
                _ => false,
            };
        }

        /// <summary>The integer value of a constant, when it is one.</summary>
        public static long? IntegerValue(IOperation operation) => ConstantReads.IntegerOf(operation);

        /// <summary>The source text of the expression, for messages.</summary>
        public static string TextOf(IOperation operation) => operation.Syntax.ToString();
    }
}
