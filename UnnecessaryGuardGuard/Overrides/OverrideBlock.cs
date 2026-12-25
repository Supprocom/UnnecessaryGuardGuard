using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace UnnecessaryGuardGuard.Overrides
{
    /// <summary>One override comment block (spec section 5): a header naming IDs, and the lines under it.</summary>
    internal sealed class OverrideBlock
    {
        private readonly ConcurrentDictionary<string, byte> _used = new(StringComparer.Ordinal);
        private readonly ConcurrentDictionary<string, ImmutableArray<string>> _missing = new(StringComparer.Ordinal);

        public OverrideBlock(SyntaxTree tree, TextSpan headerSpan, ImmutableArray<string> ids, ImmutableArray<string> lines, TargetKey? target, bool misplaced)
        {
            Misplaced = misplaced;
            Tree = tree;
            HeaderSpan = headerSpan;
            Ids = ids;
            Lines = lines;
            Target = target;
        }

        public SyntaxTree Tree { get; }

        /// <summary>The span of the header comment (without its line break).</summary>
        public TextSpan HeaderSpan { get; }

        /// <summary>The IDs the header names, in order, without repeats.</summary>
        public ImmutableArray<string> Ids { get; }

        /// <summary>The text of every line after the header, without the leading <c>// </c>.</summary>
        public ImmutableArray<string> Lines { get; }

        /// <summary>The node the block targets, or null when no statement, member or directive follows it directly.</summary>
        public TargetKey? Target { get; }

        /// <summary>True when the header stands under another comment line, so the block covers nothing.</summary>
        public bool Misplaced { get; }

        public bool Names(string id) => Ids.Contains(id, StringComparer.Ordinal);

        /// <summary>True when a line of the block begins with <paramref name="key"/>.</summary>
        public bool HasLine(string key)
        {
            return Lines.Any(line => line.StartsWith(key, StringComparison.Ordinal));
        }

        public void MarkUsed(string id) => _used.TryAdd(id, 0);

        public bool IsUsed(string id) => _used.ContainsKey(id);

        /// <summary>Records the required lines of <paramref name="id"/> that the block lacks (merged over diagnostics).</summary>
        public void RecordMissing(string id, ImmutableArray<string> keys) =>
            _missing.AddOrUpdate(id, keys, (_, existing) => existing.Union(keys, StringComparer.Ordinal).ToImmutableArray());

        /// <summary>The IDs with missing lines and the lines each lacks, sorted by ID.</summary>
        public IReadOnlyList<KeyValuePair<string, ImmutableArray<string>>> MissingLines()
        {
            var list = new List<KeyValuePair<string, ImmutableArray<string>>>(_missing);
            list.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
            return list;
        }
    }
}
