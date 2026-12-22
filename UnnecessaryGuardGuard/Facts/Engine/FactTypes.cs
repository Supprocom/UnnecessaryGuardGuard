using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>What a type tells about the values it holds.</summary>
    internal static class FactTypes
    {
        /// <summary>The type inside <c>Nullable&lt;T&gt;</c>, and the underlying type of an enum.</summary>
        public static ITypeSymbol Unwrap(ITypeSymbol type)
        {
            ITypeSymbol current = type;
            if (IsNullableValue(current) && current is INamedTypeSymbol nullable)
            {
                current = nullable.TypeArguments[0];
            }

            return current is INamedTypeSymbol { EnumUnderlyingType: { } underlying } ? underlying : current;
        }

        /// <summary>True for <c>Nullable&lt;T&gt;</c>.</summary>
        public static bool IsNullableValue(ITypeSymbol? type) =>
            type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T };

        /// <summary>True for a single-precision float.</summary>
        public static bool IsSingle(ITypeSymbol? type) => type is not null && Unwrap(type).SpecialType == SpecialType.System_Single;

        /// <summary>The family of a type.</summary>
        public static FactFamily FamilyOf(ITypeSymbol? type)
        {
            if (type is null)
            {
                return FactFamily.Other;
            }

            switch (Unwrap(type).SpecialType)
            {
                case SpecialType.System_Single:
                case SpecialType.System_Double:
                    return FactFamily.Float;
                case SpecialType.System_SByte:
                case SpecialType.System_Byte:
                case SpecialType.System_Int16:
                case SpecialType.System_UInt16:
                case SpecialType.System_Int32:
                case SpecialType.System_UInt32:
                case SpecialType.System_Int64:
                case SpecialType.System_UInt64:
                case SpecialType.System_Char:
                case SpecialType.System_Boolean:
                    return FactFamily.Integer;
                default:
                    return FactFamily.Other;
            }
        }

        /// <summary>
        /// The range of an integer type. The upper end of a 64-bit unsigned type is unbounded, because it does not fit
        /// in a long.
        /// </summary>
        public static bool TryGetRange(ITypeSymbol? type, out Interval range)
        {
            range = Interval.Top;
            if (type is null)
            {
                return false;
            }

            switch (Unwrap(type).SpecialType)
            {
                case SpecialType.System_SByte:
                    range = Interval.Range(sbyte.MinValue, sbyte.MaxValue);
                    return true;
                case SpecialType.System_Byte:
                    range = Interval.Range(byte.MinValue, byte.MaxValue);
                    return true;
                case SpecialType.System_Int16:
                    range = Interval.Range(short.MinValue, short.MaxValue);
                    return true;
                case SpecialType.System_UInt16:
                case SpecialType.System_Char:
                    range = Interval.Range(0, ushort.MaxValue);
                    return true;
                case SpecialType.System_Int32:
                    range = Interval.Range(int.MinValue, int.MaxValue);
                    return true;
                case SpecialType.System_UInt32:
                    range = Interval.Range(0, uint.MaxValue);
                    return true;
                case SpecialType.System_Int64:
                    range = Interval.Range(long.MinValue, long.MaxValue);
                    return true;
                case SpecialType.System_UInt64:
                    range = Interval.AtLeast(0);
                    return true;
                case SpecialType.System_Boolean:
                    range = Interval.Range(0, 1);
                    return true;
                default:
                    return false;
            }
        }

        private static readonly ValueFact NonNullOtherTop = new(NullState.NotNull, Interval.Top, FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact NonNullSByteTop = new(NullState.NotNull, Interval.Range(sbyte.MinValue, sbyte.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact NonNullByteTop = new(NullState.NotNull, Interval.Range(byte.MinValue, byte.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact NonNullInt16Top = new(NullState.NotNull, Interval.Range(short.MinValue, short.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact NonNullUInt16Top = new(NullState.NotNull, Interval.Range(0, ushort.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact NonNullInt32Top = new(NullState.NotNull, Interval.Range(int.MinValue, int.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact NonNullUInt32Top = new(NullState.NotNull, Interval.Range(0, uint.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact NonNullInt64Top = new(NullState.NotNull, Interval.Range(long.MinValue, long.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact NonNullUInt64Top = new(NullState.NotNull, Interval.AtLeast(0), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact NonNullBoolTop = new(NullState.NotNull, Interval.Range(0, 1), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact EitherSByteTop = new(NullState.Either, Interval.Range(sbyte.MinValue, sbyte.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact EitherByteTop = new(NullState.Either, Interval.Range(byte.MinValue, byte.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact EitherInt16Top = new(NullState.Either, Interval.Range(short.MinValue, short.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact EitherUInt16Top = new(NullState.Either, Interval.Range(0, ushort.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact EitherInt32Top = new(NullState.Either, Interval.Range(int.MinValue, int.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact EitherUInt32Top = new(NullState.Either, Interval.Range(0, uint.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact EitherInt64Top = new(NullState.Either, Interval.Range(long.MinValue, long.MaxValue), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact EitherUInt64Top = new(NullState.Either, Interval.AtLeast(0), FloatClass.All, SmallSet.Top, Interval.Top);
        private static readonly ValueFact EitherBoolTop = new(NullState.Either, Interval.Range(0, 1), FloatClass.All, SmallSet.Top, Interval.Top);

        /// <summary>
        /// What a declaration of this type promises: not null only for a non-nullable value type (a reference's
        /// annotation is not a run-time fact), the type's range for integers, every class for floats.
        /// </summary>
        public static ValueFact TopOf(ITypeSymbol? type)
        {
            if (type is null)
            {
                return ValueFact.Top;
            }

            bool nonNullValue = type.IsValueType && !IsNullableValue(type);
            return TopForSpecial(Unwrap(type).SpecialType, nonNullValue);
        }

        /// <summary>
        /// What an expression of this type can be: like <see cref="TopOf"/>, but a reference is never assumed not
        /// null, because the type of an expression carries no flow state.
        /// </summary>
        public static ValueFact TopOfExpression(ITypeSymbol? type) => TopOf(type);

        private static ValueFact TopForSpecial(SpecialType special, bool nonNull) =>
            special switch
            {
                SpecialType.System_Int32 => nonNull ? NonNullInt32Top : EitherInt32Top,
                SpecialType.System_Int64 => nonNull ? NonNullInt64Top : EitherInt64Top,
                SpecialType.System_UInt32 => nonNull ? NonNullUInt32Top : EitherUInt32Top,
                SpecialType.System_UInt64 => nonNull ? NonNullUInt64Top : EitherUInt64Top,
                SpecialType.System_Byte => nonNull ? NonNullByteTop : EitherByteTop,
                SpecialType.System_SByte => nonNull ? NonNullSByteTop : EitherSByteTop,
                SpecialType.System_Int16 => nonNull ? NonNullInt16Top : EitherInt16Top,
                SpecialType.System_UInt16 or SpecialType.System_Char => nonNull ? NonNullUInt16Top : EitherUInt16Top,
                SpecialType.System_Boolean => nonNull ? NonNullBoolTop : EitherBoolTop,
                _ => nonNull ? NonNullOtherTop : ValueFact.Top,
            };

        /// <summary>True when every integer in <paramref name="mathematical"/> is representable in <paramref name="type"/> without wrapping or overflow.</summary>
        public static bool FitsInType(Interval mathematical, ITypeSymbol? type)
        {
            if (!TryGetRange(type, out Interval range))
            {
                return false;
            }

            if (mathematical.IsEmpty)
            {
                return true;
            }

            return range.Hi is null
                ? mathematical.Hi is not null && mathematical.Lo is >= 0
                : mathematical.Lo is not null && mathematical.Hi is not null && mathematical.Meet(range) == mathematical;
        }

        /// <summary>
        /// The result of integer arithmetic done on mathematical integers: unchanged when it fits in the type; when it
        /// does not, the full range of the type, since C# arithmetic wraps, or the part inside the range in a checked
        /// context, where an overflow throws.
        /// </summary>
        public static Interval Clip(Interval mathematical, ITypeSymbol? type, bool isChecked)
        {
            if (!TryGetRange(type, out Interval range) || mathematical.IsEmpty || FitsInType(mathematical, type))
            {
                return mathematical;
            }

            return isChecked ? mathematical.Meet(range) : range;
        }
    }
}
