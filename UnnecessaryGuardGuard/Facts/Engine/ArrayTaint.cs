using System.Collections.Immutable;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// The arrays whose elements something may have written without the engine seeing it: a call that received the array,
    /// another name for it, a new array assigned to its variable. The elements of such an array have no fact but their
    /// type's. Immutable.
    /// </summary>
    internal sealed class ArrayTaint
    {
        private readonly ImmutableHashSet<TrackedValue> _arrays;

        private ArrayTaint(ImmutableHashSet<TrackedValue> arrays, bool fields)
        {
            _arrays = arrays;
            Fields = fields;
        }

        /// <summary>No array is tainted.</summary>
        public static ArrayTaint Empty { get; } = new(ImmutableHashSet<TrackedValue>.Empty, fields: false);

        /// <summary>True when every field array is tainted (a call ran that could write any field's elements).</summary>
        public bool Fields { get; }

        public bool IsDead(TrackedValue? array) =>
            array is not null && (_arrays.Contains(array) || (Fields && array.Kind == TrackedKind.Field));

        public ArrayTaint WithArray(TrackedValue array) => _arrays.Contains(array) ? this : new ArrayTaint(_arrays.Add(array), Fields);

        public ArrayTaint WithFields() => Fields ? this : new ArrayTaint(_arrays, fields: true);

        public ArrayTaint Join(ArrayTaint other)
        {
            if (ReferenceEquals(this, other) || (other._arrays.IsEmpty && (Fields || !other.Fields)))
            {
                return this;
            }

            return _arrays.IsEmpty && (other.Fields || !Fields) ? other : new ArrayTaint(_arrays.Union(other._arrays), Fields || other.Fields);
        }

        public bool SameAs(ArrayTaint other) => Fields == other.Fields && _arrays.SetEquals(other._arrays);
    }
}
