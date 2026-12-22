using System;
using System.Collections;
using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// An immutable map from <see cref="TrackedValue"/> (ordered by its dense <see cref="FactContext"/> slot) to <typeparamref name="TValue"/>,
    /// stored in a contiguous sorted array to avoid tree allocations and hash lookups on small method states.
    /// </summary>
    internal readonly struct FactMap<TValue> : IEnumerable<KeyValuePair<TrackedValue, TValue>>
        where TValue : class
    {
        public static FactMap<TValue> Empty { get; } = new(Array.Empty<Entry>());

        private readonly Entry[]? _entries;

        private FactMap(Entry[] entries) => _entries = entries;

        public bool IsEmpty => _entries is not { Length: > 0 };

        public int Count => _entries?.Length ?? 0;

        internal Entry[] RawEntries => _entries ?? Array.Empty<Entry>();

        // The list a map is being built in, kept by the thread between two builds: a map copies it, so its buffer is free again.
        [ThreadStatic]
        private static List<Entry>? _spare;

        /// <summary>An empty list to build a map in; <see cref="FromSorted"/> takes it back, and the caller must not use it after that.</summary>
        public static List<Entry> Builder()
        {
            List<Entry> list = _spare ?? new List<Entry>();
            _spare = null;
            return list;
        }

        public static FactMap<TValue> FromSorted(List<Entry> sorted)
        {
            FactMap<TValue> map = sorted.Count == 0 ? Empty : new FactMap<TValue>(sorted.ToArray());
            sorted.Clear();
            _spare = sorted;
            return map;
        }

        public bool SameBackingAs(FactMap<TValue> other) =>
            ReferenceEquals(RawEntries, other.RawEntries);

        public bool ContainsSlot(int slot) =>
            _entries is { Length: > 0 } entries && FindSlot(entries, slot) >= 0;

        public TValue? Lookup(int slot)
        {
            if (_entries is { Length: > 0 } entries)
            {
                int idx = FindSlot(entries, slot);
                if (idx >= 0)
                {
                    return entries[idx].Value;
                }
            }

            return null;
        }

        public FactMap<TValue> SetItem(int slot, TrackedValue key, TValue value)
        {
            if (_entries is not { Length: > 0 } entries)
            {
                return new FactMap<TValue>(new[] { new Entry(slot, key, value) });
            }

            int idx = FindSlot(entries, slot);
            if (idx >= 0)
            {
                if (ReferenceEquals(entries[idx].Value, value))
                {
                    return this;
                }

                var updated = (Entry[])entries.Clone();
                updated[idx] = new Entry(slot, key, value);
                return new FactMap<TValue>(updated);
            }

            int insertAt = ~idx;
            var grown = new Entry[entries.Length + sizeof(byte)];
            if (insertAt > 0)
            {
                Array.Copy(entries, 0, grown, 0, insertAt);
            }

            grown[insertAt] = new Entry(slot, key, value);
            int tail = entries.Length - insertAt;
            if (tail > 0)
            {
                Array.Copy(entries, insertAt, grown, insertAt + sizeof(byte), tail);
            }

            return new FactMap<TValue>(grown);
        }

        public FactMap<TValue> Remove(int slot)
        {
            if (_entries is not { Length: > 0 } entries)
            {
                return this;
            }

            int idx = FindSlot(entries, slot);
            if (idx < 0)
            {
                return this;
            }

            if (entries.Length == sizeof(byte))
            {
                return Empty;
            }

            var shrunk = new Entry[entries.Length - sizeof(byte)];
            if (idx > 0)
            {
                Array.Copy(entries, 0, shrunk, 0, idx);
            }

            int tail = entries.Length - idx - sizeof(byte);
            if (tail > 0)
            {
                Array.Copy(entries, idx + sizeof(byte), shrunk, idx, tail);
            }

            return new FactMap<TValue>(shrunk);
        }

        public FactMap<TValue> RemoveWhere(Func<Entry, bool> shouldRemove)
        {
            if (_entries is not { Length: > 0 } entries)
            {
                return this;
            }

            List<Entry>? kept = null;
            for (int i = 0; i < entries.Length; i++)
            {
                if (shouldRemove(entries[i]))
                {
                    if (kept is null)
                    {
                        kept = Builder();
                        for (int p = 0; p < i; p++)
                        {
                            kept.Add(entries[p]);
                        }
                    }
                }
                else
                {
                    kept?.Add(entries[i]);
                }
            }

            return kept is null ? this : FromSorted(kept);
        }

        public Enumerator GetEnumerator() => new(RawEntries);

        IEnumerator<KeyValuePair<TrackedValue, TValue>> IEnumerable<KeyValuePair<TrackedValue, TValue>>.GetEnumerator() =>
            GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private static int FindSlot(Entry[] entries, int slot)
        {
            int lo = 0;
            int hi = entries.Length - sizeof(byte);
            while (lo <= hi)
            {
                int mid = (int)((uint)(lo + hi) >> sizeof(byte));
                int midSlot = entries[mid].Slot;
                if (midSlot == slot)
                {
                    return mid;
                }

                if (midSlot < slot)
                {
                    lo = mid + sizeof(byte);
                }
                else
                {
                    hi = mid - sizeof(byte);
                }
            }

            return ~lo;
        }

        internal readonly struct Entry
        {
            public Entry(int slot, TrackedValue key, TValue value)
            {
                Slot = slot;
                Key = key;
                Value = value;
            }

            public int Slot { get; }

            public TrackedValue Key { get; }

            public TValue Value { get; }
        }

        internal struct Enumerator : IEnumerator<KeyValuePair<TrackedValue, TValue>>
        {
            private readonly Entry[] _entries;
            private int _index;

            public Enumerator(Entry[] entries)
            {
                _entries = entries;
                _index = -sizeof(byte);
            }

            public KeyValuePair<TrackedValue, TValue> Current
            {
                get
                {
                    Entry entry = _entries[_index];
                    return new KeyValuePair<TrackedValue, TValue>(entry.Key, entry.Value);
                }
            }

            object IEnumerator.Current => Current;

            public bool MoveNext()
            {
                int next = _index + sizeof(byte);
                if (next < _entries.Length)
                {
                    _index = next;
                    return true;
                }

                return false;
            }

            public void Reset() => _index = -sizeof(byte);

            public void Dispose()
            {
            }
        }
    }
}
