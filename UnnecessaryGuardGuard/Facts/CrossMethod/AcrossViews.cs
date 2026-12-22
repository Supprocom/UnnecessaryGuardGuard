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
    /// The answers that every view of the facts may use: each is kept with its footprint and the mode that computed it, and a view
    /// takes one only when its own removed checks agree with the footprint and nothing read tells its mode from that one.
    /// </summary>
    internal sealed class AcrossViews<TKey, TAnswer>
        where TKey : notnull
        where TAnswer : class
    {
        private readonly ConcurrentDictionary<TKey, ImmutableArray<(TAnswer Answer, Footprint Reads, RouteMode Mode)>> _answers;

        public AcrossViews(IEqualityComparer<TKey> comparer) => _answers = new(comparer);

        public TAnswer? Find(TKey key, RouteMode mode, IReadOnlyDictionary<SyntaxTree, ImmutableArray<TextSpan>>? removedByTree) =>
            _answers.TryGetValue(key, out ImmutableArray<(TAnswer Answer, Footprint Reads, RouteMode Mode)> versions)
                ? versions.FirstOrDefault(version => version.Reads.Serves(version.Mode, mode) && version.Reads.Holds(removedByTree)).Answer
                : null;

        public void Add(TKey key, RouteMode mode, TAnswer answer, Footprint reads) =>
            _ = _answers.AddOrUpdate(key, _ => ImmutableArray.Create((answer, reads, mode)), (_, versions) => versions.Add((answer, reads, mode)));
    }
}
