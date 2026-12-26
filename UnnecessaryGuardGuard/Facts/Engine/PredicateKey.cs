using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using System.Linq;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// A call of a pure predicate on tracked values and constants, as the tag the engine keeps after a test of it
    /// (spec section 3, item 8). Two calls are the same tag when they name the same method and the same arguments.
    /// </summary>
    internal sealed class PredicateKey : IEquatable<PredicateKey>
    {
        private readonly ImmutableArray<TrackedValue?> _keys;
        private readonly ImmutableArray<object?> _constants;
        private readonly bool _isHalfRelationTag;
        private readonly long? _halfMaxExactExclusive;

        /// <summary>Builds a tag: for each argument either its key or its constant.</summary>
        public PredicateKey(IMethodSymbol method, ImmutableArray<TrackedValue?> keys, ImmutableArray<object?> constants)
            : this(method, keys, constants, isHalfRelationTag: false, halfMaxExactExclusive: null)
        {
        }

        private PredicateKey(
            IMethodSymbol method,
            ImmutableArray<TrackedValue?> keys,
            ImmutableArray<object?> constants,
            bool isHalfRelationTag,
            long? halfMaxExactExclusive)
        {
            Method = method;
            _keys = keys;
            _constants = constants;
            _isHalfRelationTag = isHalfRelationTag;
            _halfMaxExactExclusive = halfMaxExactExclusive;
        }

        /// <summary>Builds a typed <see cref="HalfRelation"/> tag for <paramref name="small"/> and <paramref name="total"/>.</summary>
        public static PredicateKey CreateHalfRelation(IMethodSymbol method, TrackedValue small, TrackedValue total, long? maxExactExclusive) =>
            new(
                method,
                ImmutableArray.Create<TrackedValue?>(small, total),
                ImmutableArray.Create<object?>(maxExactExclusive, null),
                isHalfRelationTag: true,
                halfMaxExactExclusive: maxExactExclusive);

        // Marks the constants of an upper-bound tag, so that it is never equal to a half-relation tag of the same method.
        private const string UpperBoundMark = "upper";

        /// <summary>Builds the tag <c>small &lt;= total</c>, held where <paramref name="small"/> is below the exact ceiling.</summary>
        public static PredicateKey CreateUpperBound(IMethodSymbol method, TrackedValue small, TrackedValue total, long? maxExactExclusive) =>
            new(
                method,
                ImmutableArray.Create<TrackedValue?>(small, total),
                ImmutableArray.Create<object?>(maxExactExclusive, UpperBoundMark),
                isHalfRelationTag: false,
                halfMaxExactExclusive: maxExactExclusive);

        /// <summary>True for the upper-bound tag of these two values.</summary>
        public bool IsUpperBound(TrackedValue small, TrackedValue total, out long? maxExactExclusive)
        {
            maxExactExclusive = _halfMaxExactExclusive;
            // UGG override: UGG7001
            // Why: the 2 is the two operands of the relation the tag records, the small value and the total.
            return !_isHalfRelationTag
                && _constants is [_, UpperBoundMark]
                && _keys is [var first, var second]
                && Equals(first, small)
                && Equals(second, total);
        }

        /// <summary>The predicate.</summary>
        public IMethodSymbol Method { get; }

        /// <summary>True for the tag of <see cref="HalfRelation"/>: a Min combinator, the small value first and the total second.</summary>
        public bool IsHalfRelation(TrackedValue small, TrackedValue total) => IsHalfRelation(small, total, out _);

        /// <summary>True for the tag of <see cref="HalfRelation"/>: a Min combinator, the small value first and the total second.</summary>
        public bool IsHalfRelation(TrackedValue small, TrackedValue total, out long? maxExactExclusive)
        {
            maxExactExclusive = _halfMaxExactExclusive;
            // UGG override: UGG7001
            // Why: the source of the 2 is the tag itself: a half relation has two keys, the small value and the total.
            return _isHalfRelationTag
                && _keys.Length == 2
                && Equals(_keys[0], small)
                && Equals(_keys[1], total);
        }

        /// <summary>True when one of the arguments is a tracked value the selector chooses.</summary>
        public bool ReadsAny(Func<TrackedValue, bool> selector)
        {
            foreach (TrackedValue? key in _keys)
            {
                if (key is not null && selector(key))
                {
                    return true;
                }
            }

            return false;
        }

        /// <inheritdoc />
        public bool Equals(PredicateKey? other)
        {
            if (other is null || !SymbolEqualityComparer.Default.Equals(Method, other.Method) || _keys.Length != other._keys.Length)
            {
                return false;
            }

            return Enumerable.Range(0, _keys.Length).All(i => Equals(_keys[i], other._keys[i]) && Equals(_constants[i], other._constants[i]));
        }

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is PredicateKey other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = SymbolEqualityComparer.Default.GetHashCode(Method);
                for (int i = 0; i < _keys.Length; i++)
                {
                    hash = (hash * 31) + System.Collections.Generic.EqualityComparer<TrackedValue?>.Default.GetHashCode(_keys[i]);
                    hash = (hash * 31) + System.Collections.Generic.EqualityComparer<object?>.Default.GetHashCode(_constants[i]);
                }

                return hash;
            }
        }
    }
}
