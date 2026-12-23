using System.Collections.Immutable;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// The arrays whose elements something may have written without the engine seeing it: a call that received the array,
    /// another name for it, a new array assigned to its variable. The elements of such an array have no fact but their
    /// type's. Also whether a call ran that could have changed the length of a collection nothing was narrowed for, so that the
    /// length a caller gave it is no longer known. Immutable.
    /// </summary>
    internal sealed class ArrayTaint
    {
        private readonly ImmutableHashSet<TrackedValue> _arrays;

        private ArrayTaint(ImmutableHashSet<TrackedValue> arrays, bool fields, bool lengths)
        {
            _arrays = arrays;
            Fields = fields;
            Lengths = lengths;
        }

        /// <summary>No array is tainted.</summary>
        public static ArrayTaint Empty { get; } = new(ImmutableHashSet<TrackedValue>.Empty, fields: false, lengths: false);

        /// <summary>True when every field array is tainted (a call ran that could write any field's elements).</summary>
        public bool Fields { get; }

        /// <summary>True when the length a key has by default no longer holds for a collection whose length can change.</summary>
        public bool Lengths { get; }

        public bool IsDead(TrackedValue? array) =>
            array is not null && (_arrays.Contains(array) || (Fields && array.Kind == TrackedKind.Field));

        public ArrayTaint WithArray(TrackedValue array) => _arrays.Contains(array) ? this : new ArrayTaint(_arrays.Add(array), Fields, Lengths);

        public ArrayTaint WithFields() => Fields ? this : new ArrayTaint(_arrays, fields: true, Lengths);

        public ArrayTaint WithLengths() => Lengths ? this : new ArrayTaint(_arrays, Fields, lengths: true);

        public ArrayTaint Join(ArrayTaint other)
        {
            if (ReferenceEquals(this, other) || (other._arrays.IsEmpty && (Fields || !other.Fields) && (Lengths || !other.Lengths)))
            {
                return this;
            }

            return _arrays.IsEmpty && (other.Fields || !Fields) && (other.Lengths || !Lengths)
                ? other
                : new ArrayTaint(_arrays.Union(other._arrays), Fields || other.Fields, Lengths || other.Lengths);
        }

        public bool SameAs(ArrayTaint other) => Fields == other.Fields && Lengths == other.Lengths && _arrays.SetEquals(other._arrays);
    }
}
