using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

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

            for (int i = 0; i < _keys.Length; i++)
            {
                if (!Equals(_keys[i], other._keys[i]) || !Equals(_constants[i], other._constants[i]))
                {
                    return false;
                }
            }

            return true;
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
                    hash = (hash * 31) + (_keys[i]?.GetHashCode() ?? 0);
                    hash = (hash * 31) + (_constants[i]?.GetHashCode() ?? 0);
                }

                return hash;
            }
        }
    }
}
