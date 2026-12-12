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

            NullState nullness = NullState.Either;
            if (type.IsValueType && !IsNullableValue(type))
            {
                nullness = NullState.NotNull;
            }

            Interval range = TryGetRange(type, out Interval typeRange) ? typeRange : Interval.Top;
            return ValueFact.Top.WithNullness(nullness).WithRange(range);
        }

        /// <summary>
        /// What an expression of this type can be: like <see cref="TopOf"/>, but a reference is never assumed not
        /// null, because the type of an expression carries no flow state.
        /// </summary>
        public static ValueFact TopOfExpression(ITypeSymbol? type)
        {
            ValueFact fact = TopOf(type);
            bool nonNullValue = type is { IsValueType: true } && !IsNullableValue(type);
            return nonNullValue ? fact : fact.WithNullness(NullState.Either);
        }

        /// <summary>
        /// A fact that comes from outside the method body (a caller's argument, a write to a field or property) without
        /// its nullness: reflection, deserializers, creation that skips constructors and other threads can all put null
        /// there, so these facts are not run-time proof. A non-nullable value type keeps its fact.
        /// </summary>
        public static ValueFact WithoutOutsideNullness(ITypeSymbol? type, ValueFact fact) =>
            type is { IsValueType: true } && !IsNullableValue(type) ? fact : fact.WithNullness(NullState.Either);

        /// <summary>
        /// The result of integer arithmetic done on mathematical integers: unchanged when it fits in the type; when it
        /// does not, the full range of the type, since C# arithmetic wraps, or the part inside the range in a checked
        /// context, where an overflow throws.
        /// </summary>
        public static Interval Clip(Interval mathematical, ITypeSymbol? type, bool isChecked)
        {
            if (!TryGetRange(type, out Interval range) || mathematical.IsEmpty)
            {
                return mathematical;
            }

            bool fits = range.Hi is null
                ? mathematical.Hi is not null && mathematical.Lo is >= 0
                : mathematical.Lo is not null && mathematical.Hi is not null && mathematical.Meet(range) == mathematical;
            if (fits)
            {
                return mathematical;
            }

            return isChecked ? mathematical.Meet(range) : range;
        }

        /// <summary>True when the symbol is declared in a namespace that starts with System.</summary>
        public static bool IsInSystemNamespace(ISymbol symbol)
        {
            INamespaceSymbol? current = symbol.ContainingNamespace;
            while (current is { IsGlobalNamespace: false })
            {
                if (current.ContainingNamespace is { IsGlobalNamespace: true })
                {
                    return string.Equals(current.Name, "System", System.StringComparison.Ordinal);
                }

                current = current.ContainingNamespace;
            }

            return false;
        }
    }
}
