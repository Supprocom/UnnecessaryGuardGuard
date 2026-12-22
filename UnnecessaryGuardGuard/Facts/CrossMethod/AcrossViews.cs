using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>An answer with what it read of the removed checks.</summary>
    internal sealed record Tracked<T>(T Value, Footprint Reads);

    /// <summary>
    /// The answers that every view of the facts may use: each is kept with its footprint, and a view takes one only when its own
    /// removed checks agree with the footprint. An answer every route mode gives alike is kept once; one that differs between
    /// them is kept for the mode that computed it.
    /// </summary>
    internal sealed class AcrossViews<TKey, TAnswer>
        where TKey : notnull
        where TAnswer : class
    {
        private readonly ConcurrentDictionary<TKey, ImmutableArray<(TAnswer Answer, Footprint Reads)>> _anyMode;
        private readonly ConcurrentDictionary<RouteMode, ConcurrentDictionary<TKey, ImmutableArray<(TAnswer Answer, Footprint Reads)>>> _oneMode = new();
        private readonly IEqualityComparer<TKey> _comparer;

        public AcrossViews(IEqualityComparer<TKey> comparer)
        {
            _comparer = comparer;
            _anyMode = new(comparer);
        }

        public TAnswer? Find(TKey key, RouteMode mode, IReadOnlyDictionary<SyntaxTree, ImmutableArray<TextSpan>>? removedByTree) =>
            FindIn(_anyMode, key, removedByTree) ?? (_oneMode.TryGetValue(mode, out var answers) ? FindIn(answers, key, removedByTree) : null);

        public void Add(TKey key, RouteMode mode, TAnswer answer, Footprint reads)
        {
            var answers = reads.ModesDiffer ? _oneMode.GetOrAdd(mode, _ => new(_comparer)) : _anyMode;
            _ = answers.AddOrUpdate(key, _ => ImmutableArray.Create((answer, reads)), (_, versions) => versions.Add((answer, reads)));
        }

        private static TAnswer? FindIn(
            ConcurrentDictionary<TKey, ImmutableArray<(TAnswer Answer, Footprint Reads)>> answers,
            TKey key,
            IReadOnlyDictionary<SyntaxTree, ImmutableArray<TextSpan>>? removedByTree) =>
            answers.TryGetValue(key, out ImmutableArray<(TAnswer Answer, Footprint Reads)> versions)
                ? versions.FirstOrDefault(version => version.Reads.Holds(removedByTree)).Answer
                : null;
    }
}
