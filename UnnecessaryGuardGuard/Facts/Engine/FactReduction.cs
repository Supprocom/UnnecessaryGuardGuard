using System.Linq;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>Narrowing of facts by comparisons, and the exchange of knowledge between range and small set.</summary>
    internal static class FactReduction
    {
        /// <summary>
        /// Removes from the small set the values outside the range, and cuts the range to the span of the small set.
        /// </summary>
        public static ValueFact Reduce(ValueFact fact)
        {
            if (fact.Set.Values is not { } values)
            {
                return fact;
            }

            int count = values.Count;
            if (count == 0)
            {
                return fact;
            }

            Interval range = fact.Range;
            long first = values[0];
            long last = values[count - sizeof(byte)];
            if (range.Contains(first) && range.Contains(last))
            {
                return fact.WithRange(range.Meet(Interval.Range(first, last)));
            }

            return FilterReducedSet(fact, values, range, count);
        }

        private static ValueFact FilterReducedSet(ValueFact fact, System.Collections.Generic.IReadOnlyList<long> values, Interval range, int count)
        {
            int keptCount = 0;
            for (int i = 0; i < count; i++)
            {
                if (range.Contains(values[i]))
                {
                    keptCount++;
                }
            }

            if (keptCount == 0)
            {
                return fact.WithSet(SmallSet.Empty);
            }

            var kept = new long[keptCount];
            int idx = 0;
            for (int i = 0; i < count; i++)
            {
                long candidate = values[i];
                if (range.Contains(candidate))
                {
                    kept[idx++] = candidate;
                }
            }

            Interval span = Interval.Range(kept[0], kept[kept.Length - sizeof(byte)]);
            return fact.WithSet(SmallSet.OfPresorted(kept)).WithRange(range.Meet(span));
        }

        /// <summary>The range left when <c>x op y</c> holds for some y in <paramref name="other"/>.</summary>
        public static Interval NarrowInterval(Interval range, BinaryOperatorKind kind, Interval other) =>
            kind switch
            {
                BinaryOperatorKind.LessThan => range.AssumeLess(other),
                BinaryOperatorKind.LessThanOrEqual => range.AssumeLessOrEqual(other),
                BinaryOperatorKind.GreaterThan => range.AssumeGreater(other),
                BinaryOperatorKind.GreaterThanOrEqual => range.AssumeGreaterOrEqual(other),
                BinaryOperatorKind.Equals => range.AssumeEqual(other),
                BinaryOperatorKind.NotEquals => range.AssumeNotEqual(other),
                _ => range,
            };

        /// <summary>
        /// Narrows an integer fact by <c>x op y</c> being true. When the comparison is lifted over a nullable value,
        /// a true ordering or equality with a non-null operand also means x is not null.
        /// </summary>
        public static ValueFact NarrowInteger(ValueFact current, BinaryOperatorKind kind, ValueFact other, bool lifted)
        {
            SmallSet set = current.Set;
            if (kind == BinaryOperatorKind.Equals)
            {
                set = other.Range.IsPoint && other.Range.Lo is { } point ? set.AssumeEqual(point) : set.Meet(other.Set);
            }
            else if (kind == BinaryOperatorKind.NotEquals && other.Range.IsPoint && other.Range.Lo is { } excluded)
            {
                set = set.AssumeNotEqual(excluded);
            }

            ValueFact narrowed = current.WithRange(NarrowInterval(current.Range, kind, other.Range)).WithSet(set);
            bool impliesNotNull = lifted && (FactRelations.IsOrdering(kind) || (kind == BinaryOperatorKind.Equals && other.Nullness == NullState.NotNull));
            if (impliesNotNull)
            {
                narrowed = narrowed.WithNullness(narrowed.Nullness.Meet(NullState.NotNull));
            }

            return Reduce(narrowed);
        }
    }
}
