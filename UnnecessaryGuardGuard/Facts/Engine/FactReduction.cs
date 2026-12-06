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

            long[] kept = values.Where(fact.Range.Contains).ToArray();
            SmallSet set = kept.Length == values.Count ? fact.Set : SmallSet.Of(kept);
            if (kept.Length == 0)
            {
                return fact.WithSet(set);
            }

            Interval span = Interval.Range(kept[0], kept[kept.Length - 1]);
            return fact.WithSet(set).WithRange(fact.Range.Meet(span));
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
