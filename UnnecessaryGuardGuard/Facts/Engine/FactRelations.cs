using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>The comparison operators and what they say about float classes.</summary>
    internal static class FactRelations
    {
        /// <summary>True for the six comparison operators.</summary>
        public static bool IsComparison(BinaryOperatorKind kind) =>
            kind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals or BinaryOperatorKind.LessThan
                or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual;

        /// <summary>True for the four ordering operators.</summary>
        public static bool IsOrdering(BinaryOperatorKind kind) =>
            kind is BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual
                or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual;

        /// <summary>The operator that holds exactly when this one does not, for integers (no NaN).</summary>
        public static BinaryOperatorKind Negate(BinaryOperatorKind kind) =>
            kind switch
            {
                BinaryOperatorKind.Equals => BinaryOperatorKind.NotEquals,
                BinaryOperatorKind.NotEquals => BinaryOperatorKind.Equals,
                BinaryOperatorKind.LessThan => BinaryOperatorKind.GreaterThanOrEqual,
                BinaryOperatorKind.LessThanOrEqual => BinaryOperatorKind.GreaterThan,
                BinaryOperatorKind.GreaterThan => BinaryOperatorKind.LessThanOrEqual,
                BinaryOperatorKind.GreaterThanOrEqual => BinaryOperatorKind.LessThan,
                _ => kind,
            };

        /// <summary>The operator for the operands in the other order.</summary>
        public static BinaryOperatorKind Mirror(BinaryOperatorKind kind) =>
            kind switch
            {
                BinaryOperatorKind.LessThan => BinaryOperatorKind.GreaterThan,
                BinaryOperatorKind.LessThanOrEqual => BinaryOperatorKind.GreaterThanOrEqual,
                BinaryOperatorKind.GreaterThan => BinaryOperatorKind.LessThan,
                BinaryOperatorKind.GreaterThanOrEqual => BinaryOperatorKind.LessThanOrEqual,
                _ => kind,
            };

        /// <summary>
        /// The classes of x that remain when <c>x op y</c> has the given truth for some y of the classes in
        /// <paramref name="y"/>. NaN makes every comparison false except !=.
        /// </summary>
        public static FloatClass NarrowFloat(FloatClass x, BinaryOperatorKind kind, FloatClass y, bool truth)
        {
            int result = 0;
            foreach (int a in FloatClass.EachBit)
            {
                if ((x.Bits & a) != 0 && Possible(a, kind, y, truth))
                {
                    result |= a;
                }
            }

            return FloatClass.FromBits(result);
        }

        private static bool Possible(int x, BinaryOperatorKind kind, FloatClass y, bool truth)
        {
            foreach (int b in FloatClass.EachBit)
            {
                if ((y.Bits & b) != 0 && (truth ? CanBeTrue(x, kind, b) : CanBeFalse(x, kind, b)))
                {
                    return true;
                }
            }

            return false;
        }

        private enum FloatRank
        {
            NegativeInfinity,
            Negative,
            Zero,
            Positive,
            PositiveInfinity,
        }

        private static FloatRank Rank(int c) =>
            c switch
            {
                FloatClass.NegativeInfinityBit => FloatRank.NegativeInfinity,
                FloatClass.NegativeBit => FloatRank.Negative,
                FloatClass.ZeroBit => FloatRank.Zero,
                FloatClass.PositiveBit => FloatRank.Positive,
                FloatClass.PositiveInfinityBit => FloatRank.PositiveInfinity,
                _ => throw new System.Diagnostics.UnreachableException(),
            };

        private static bool Spreads(int c) => c == FloatClass.NegativeBit || c == FloatClass.PositiveBit;

        private static bool CanBeTrue(int x, BinaryOperatorKind kind, int y)
        {
            if (x == FloatClass.NaNBit || y == FloatClass.NaNBit)
            {
                return kind == BinaryOperatorKind.NotEquals;
            }

            FloatRank rx = Rank(x);
            FloatRank ry = Rank(y);
            return kind switch
            {
                BinaryOperatorKind.LessThan => rx < ry || (rx == ry && Spreads(x)),
                BinaryOperatorKind.LessThanOrEqual => rx <= ry,
                BinaryOperatorKind.GreaterThan => rx > ry || (rx == ry && Spreads(x)),
                BinaryOperatorKind.GreaterThanOrEqual => rx >= ry,
                BinaryOperatorKind.Equals => rx == ry,
                BinaryOperatorKind.NotEquals => rx != ry || Spreads(x),
                _ => true,
            };
        }

        private static bool CanBeFalse(int x, BinaryOperatorKind kind, int y)
        {
            if (x == FloatClass.NaNBit || y == FloatClass.NaNBit)
            {
                return kind != BinaryOperatorKind.NotEquals;
            }

            FloatRank rx = Rank(x);
            FloatRank ry = Rank(y);
            return kind switch
            {
                BinaryOperatorKind.LessThan => rx >= ry,
                BinaryOperatorKind.LessThanOrEqual => rx > ry || (rx == ry && Spreads(x)),
                BinaryOperatorKind.GreaterThan => rx <= ry,
                BinaryOperatorKind.GreaterThanOrEqual => rx < ry || (rx == ry && Spreads(x)),
                BinaryOperatorKind.Equals => rx != ry || Spreads(x),
                BinaryOperatorKind.NotEquals => rx == ry,
                _ => true,
            };
        }
    }
}
