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

        /// <summary>Builds a tag: for each argument either its key or its constant.</summary>
        public PredicateKey(IMethodSymbol method, ImmutableArray<TrackedValue?> keys, ImmutableArray<object?> constants)
        {
            Method = method;
            _keys = keys;
            _constants = constants;
        }

        /// <summary>The predicate.</summary>
        public IMethodSymbol Method { get; }

        /// <summary>True for the tag of <see cref="HalfRelation"/>: a Min combinator, the small value first and the total second.</summary>
        public bool IsHalfRelation(TrackedValue small, TrackedValue total) => IsHalfRelation(small, total, out _);

        /// <summary>True for the tag of <see cref="HalfRelation"/>: a Min combinator, the small value first and the total second.</summary>
        // UGG override: UGG7001
        // Why: the source of the 2 is the tag's shape: it names two values, the smaller part and the total (HalfRelation.TagOfStore builds it with those two keys).
        public bool IsHalfRelation(TrackedValue small, TrackedValue total, out long? maxExactExclusive)
        {
            maxExactExclusive = _constants.Length > 0 ? _constants[0] as long? : null;
            return _keys.Length == 2
                && (FactCalls.IsMathType(Method.ContainingType) || (_constants.Length > sizeof(byte) && _constants[sizeof(byte)] is true))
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
