using System;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// The basic blocks of one control flow graph that an evaluation needs solved: either every block of the graph
    /// (<see cref="All"/>) or the backward-reachable closure of the asked places. Immutable after creation.
    /// </summary>
    internal readonly struct NeededBlocks : IEquatable<NeededBlocks>
    {
        private readonly bool[]? _mask;
        private readonly int _count;
        private readonly int _hash;

        private NeededBlocks(bool[] mask, int count, int hash)
        {
            _mask = mask;
            _count = count;
            _hash = hash;
        }

        /// <summary>Every block of the body.</summary>
        public static NeededBlocks All => default;

        /// <summary>True when every block of the body is needed.</summary>
        public bool IsAll => _mask is null;

        /// <summary>True when block <paramref name="ordinal"/> belongs to the needed set.</summary>
        public bool Contains(int ordinal) =>
            _mask is null || ((uint)ordinal < (uint)_mask.Length && _mask[ordinal]);

        /// <summary>Builds a needed set from a block mask; returns <see cref="All"/> when every block is marked.</summary>
        public static NeededBlocks FromMask(bool[] mask, int count)
        {
            if (count >= mask.Length)
            {
                return All;
            }

            int hash = mask.Length;
            for (int i = 0; i < mask.Length; i++)
            {
                if (mask[i])
                {
                    hash = unchecked((hash * 31) + i + sizeof(byte));
                }
            }

            return new NeededBlocks(mask, count, hash);
        }

        /// <summary>True when every block in <paramref name="subset"/> is also in this set.</summary>
        public bool Covers(NeededBlocks subset)
        {
            if (_mask is null || ReferenceEquals(_mask, subset._mask))
            {
                return true;
            }

            if (subset._mask is null || _count < subset._count || _mask.Length != subset._mask.Length)
            {
                return false;
            }

            for (int i = 0; i < _mask.Length; i++)
            {
                if (subset._mask[i] && !_mask[i])
                {
                    return false;
                }
            }

            return true;
        }

        /// <inheritdoc />
        public bool Equals(NeededBlocks other)
        {
            if (ReferenceEquals(_mask, other._mask))
            {
                return true;
            }

            if (_mask is null
                || other._mask is null
                || _hash != other._hash
                || _count != other._count
                || _mask.Length != other._mask.Length)
            {
                return false;
            }

            for (int i = 0; i < _mask.Length; i++)
            {
                if (_mask[i] != other._mask[i])
                {
                    return false;
                }
            }

            return true;
        }

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is NeededBlocks other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => _mask is null ? 0 : _hash;
    }
}
