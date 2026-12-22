using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace UnnecessaryGuardGuard.Facts
{
    /// <summary>
    /// The possible values of an enum, a bool or an integer compared with constants: up to the small-set limit of values (64
    /// by default), or Top (any value). A set that would exceed the limit becomes Top.
    /// </summary>
    internal sealed class SmallSet
    {
        private readonly long[]? _values;

        private SmallSet()
        {
        }

        private SmallSet(long[] sortedDistinct) => _values = sortedDistinct;

        /// <summary>Any value.</summary>
        public static SmallSet Top { get; } = new SmallSet();

        /// <summary>No value.</summary>
        public static SmallSet Empty { get; } = new SmallSet(Array.Empty<long>());

        /// <summary>True when any value is possible.</summary>
        public bool IsTop => _values is null;

        /// <summary>True when no value is possible.</summary>
        public bool IsEmpty => _values is { Length: 0 };

        /// <summary>The values in ascending order, or null for Top.</summary>
        public IReadOnlyList<long>? Values => _values;

        /// <summary>The set holding only <paramref name="value"/>.</summary>
        public static SmallSet Of(long value) => new(new[] { value });

        /// <summary>The set of the given values; Top when there are more distinct values than the small-set limit.</summary>
        public static SmallSet Of(IEnumerable<long> values)
        {
            long[] sorted = values.Distinct().OrderBy(static v => v).ToArray();
            return OfPresorted(sorted);
        }

        /// <summary>The set of already-sorted distinct values; Top when there are more values than the small-set limit.</summary>
        internal static SmallSet OfPresorted(long[] sortedDistinct) =>
            sortedDistinct.Length > Analysis.AnalysisLimits.Current.SmallSetSize ? Top : new SmallSet(sortedDistinct);

        /// <summary>True when <paramref name="value"/> is possible.</summary>
        public bool Contains(long value) => _values is not { } values || Array.BinarySearch(values, value) >= 0;

        /// <summary>The values in both sets.</summary>
        public SmallSet Meet(SmallSet other)
        {
            if (_values is not { } mine)
            {
                return other;
            }

            if (other._values is not { } theirs)
            {
                return this;
            }

            return new SmallSet(mine.Intersect(theirs).ToArray());
        }

        /// <summary>The values in either set; Top when the union is too large.</summary>
        public SmallSet Join(SmallSet other)
        {
            if (_values is not { } mine || other._values is not { } theirs)
            {
                return Top;
            }

            return Of(mine.Union(theirs));
        }

        /// <summary>Narrows by <c>x == value</c>.</summary>
        public SmallSet AssumeEqual(long value) => Contains(value) ? Of(value) : Empty;

        /// <summary>Narrows by <c>x != value</c>. Top stays Top: its values cannot be listed.</summary>
        public SmallSet AssumeNotEqual(long value)
        {
            if (_values is not { } values)
            {
                return this;
            }

            return new SmallSet(values.Where(v => v != value).ToArray());
        }

        /// <summary>True when both sets hold the same values (or both are Top).</summary>
        public bool SameAs(SmallSet other)
        {
            if (_values is not { } mine || other._values is not { } theirs)
            {
                return IsTop && other.IsTop;
            }

            return mine.SequenceEqual(theirs);
        }

        /// <inheritdoc />
        public override string ToString() =>
            _values is { } values
                ? "{" + string.Join(", ", values.Select(static v => v.ToString(CultureInfo.InvariantCulture))) + "}"
                : "any";
    }
}
