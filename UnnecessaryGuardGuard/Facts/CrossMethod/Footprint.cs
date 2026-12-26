using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// What one answer read of the checks taken as deleted: every region of code whose removed conditions were asked for, and the
    /// removed spans that lay in one of them. The answer is the same under another set of removed checks exactly when that set has
    /// the same spans in those regions (<see cref="Holds"/>). The answer also carries the places where its computation hit a dial, so that
    /// whoever takes it from a cache lists what it would have listed working it out (<see cref="Use"/>).
    /// </summary>
    internal sealed class Footprint
    {
        [ThreadStatic]
        private static Footprint? _current;

        private readonly Dictionary<SyntaxTree, HashSet<TextSpan>> _regions = new();
        private readonly HashSet<(SyntaxTree Tree, TextSpan Span)> _seen = new();
        private HashSet<Footprint>? _merged;
        private HashSet<DialHit>? _places;

        /// <summary>The footprint of the computation running on this thread, or null.</summary>
        public static Footprint? Current => _current;

        /// <summary>Makes <paramref name="footprint"/> the current footprint on this thread until the returned scope is disposed.</summary>
        public static Scope Enter(Footprint? footprint)
        {
            var previous = _current;
            _current = footprint;
            return new Scope(previous);
        }

        /// <summary>Takes a kept answer's footprint: the computation running here has read what it read, and the compilation lists its dial places.</summary>
        public static void Use(Footprint reads)
        {
            KeepPlaces(reads);
            _current?.Add(reads);
        }

        /// <summary>Takes only the dial places of a kept result: the compilation lists them and the computation running here carries them.</summary>
        public static void UsePlaces(Footprint reads)
        {
            KeepPlaces(reads);
            if (_current is { } current && !ReferenceEquals(current, reads) && reads._places is { } places)
            {
                (current._places ??= new HashSet<DialHit>()).UnionWith(places);
            }
        }

        private static void KeepPlaces(Footprint reads)
        {
            if (DialHits.Current is { } dials && reads._places is { } places)
            {
                foreach (DialHit place in places)
                {
                    dials.Keep(place);
                }
            }
        }

        /// <summary>Records a dial hit of the computation this footprint belongs to.</summary>
        public void AddPlace(DialHit place) => _ = (_places ??= new HashSet<DialHit>()).Add(place);

        /// <summary>Starts the footprint of one computation; on dispose it is added to the computation around it.</summary>
        public static Recording Record(out Footprint footprint)
        {
            footprint = new Footprint();
            var recording = new Recording(_current, footprint);
            _current = footprint;
            return recording;
        }

        /// <summary>True when something read along the way is answered differently once unresolved routes are taken to miss.</summary>
        public bool DiffersWhenMissed { get; private set; }

        /// <summary>True when something read along the way is answered differently once open entries are taken to be closed.</summary>
        public bool DiffersWhenClosed { get; private set; }

        /// <summary>Records one read of the route mode: what each mode would have answered.</summary>
        public void ReadMode(bool strict, bool missed, bool closed)
        {
            DiffersWhenMissed |= strict != missed;
            DiffersWhenClosed |= strict != closed;
        }

        /// <summary>True when an answer computed under <paramref name="computed"/> with these reads is also the answer under <paramref name="asked"/>.</summary>
        public bool Serves(RouteMode computed, RouteMode asked) =>
            computed == asked
            || (!(DiffersWhenMissed && (computed == RouteMode.AssumeUnresolvedMiss || asked == RouteMode.AssumeUnresolvedMiss))
                && !(DiffersWhenClosed && (computed == RouteMode.AssumeEntriesClosed || asked == RouteMode.AssumeEntriesClosed)));

        /// <summary>Records that the removed checks of <paramref name="region"/> were read, and which there were.</summary>
        public void Read(SyntaxTree tree, TextSpan region, IReadOnlyList<TextSpan>? removed)
        {
            if (!_regions.TryGetValue(tree, out HashSet<TextSpan>? regions))
            {
                regions = new HashSet<TextSpan>();
                _regions[tree] = regions;
            }

            _ = regions.Add(region);
            if (removed is null)
            {
                return;
            }

            foreach (TextSpan span in removed)
            {
                if (span.OverlapsWith(region))
                {
                    _ = _seen.Add((tree, span));
                }
            }
        }

        /// <summary>
        /// Adds what a finished computation read to this one. Its regions are not copied: it is kept, and <see cref="Holds"/>, the only
        /// reader of regions, walks to it. Copying them into every computation above cost more than all the walks.
        /// </summary>
        public void Add(Footprint other)
        {
            if (ReferenceEquals(other, this)
                || (!other.DiffersWhenMissed && !other.DiffersWhenClosed && other._regions.Count == 0 && other._seen.Count == 0 && other._places is null && other._merged is null)
                || !(_merged ??= new HashSet<Footprint>()).Add(other))
            {
                return;
            }

            DiffersWhenMissed |= other.DiffersWhenMissed;
            DiffersWhenClosed |= other.DiffersWhenClosed;
            _seen.UnionWith(other._seen);
            if (other._places is { } places)
            {
                (_places ??= new HashSet<DialHit>()).UnionWith(places);
            }
        }

        /// <summary>True when the regions read have exactly the removed spans in <paramref name="removedByTree"/> that they had when they were read.</summary>
        public bool Holds(IReadOnlyDictionary<SyntaxTree, ImmutableArray<TextSpan>>? removedByTree)
        {
            foreach ((SyntaxTree tree, TextSpan span) in _seen)
            {
                if (removedByTree is null || !removedByTree.TryGetValue(tree, out ImmutableArray<TextSpan> spans) || !spans.Contains(span))
                {
                    return false;
                }
            }

            if (removedByTree is null)
            {
                return true;
            }

            var walked = new HashSet<Footprint> { this };
            var pending = new Stack<Footprint>();
            pending.Push(this);
            while (pending.Count > 0)
            {
                Footprint read = pending.Pop();
                if (!UnreadRemovalFree(read, removedByTree))
                {
                    return false;
                }

                if (read._merged is { } merged)
                {
                    foreach (Footprint other in merged)
                    {
                        if (walked.Add(other))
                        {
                            pending.Push(other);
                        }
                    }
                }
            }

            return true;
        }

        // True when no region <paramref name="read"/> itself recorded holds a removed span that this answer has not seen.
        private bool UnreadRemovalFree(Footprint read, IReadOnlyDictionary<SyntaxTree, ImmutableArray<TextSpan>> removedByTree)
        {
            foreach (KeyValuePair<SyntaxTree, ImmutableArray<TextSpan>> entry in removedByTree)
            {
                if (!read._regions.TryGetValue(entry.Key, out HashSet<TextSpan>? regions))
                {
                    continue;
                }

                foreach (TextSpan span in entry.Value)
                {
                    // UGG override: UGG3002
                    // Why: a span already recorded is in the result once; skipping it loses nothing.
                    if (_seen.Contains((entry.Key, span)))
                    {
                        continue;
                    }

                    foreach (TextSpan region in regions)
                    {
                        if (span.OverlapsWith(region))
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        /// <summary>Restores the previous current footprint without merging.</summary>
        public readonly struct Scope : IDisposable
        {
            private readonly Footprint? _previous;

            public Scope(Footprint? previous) => _previous = previous;

            public void Dispose() => _current = _previous;
        }

        /// <summary>The running footprint; disposing restores the one around it and adds this one to it unless discarded.</summary>
        public struct Recording : IDisposable
        {
            private readonly Footprint? _outer;
            private readonly Footprint _own;
            private bool _discarded;

            public Recording(Footprint? outer, Footprint own)
            {
                _outer = outer;
                _own = own;
                _discarded = false;
            }

            public void Discard() => _discarded = true;

            public void Dispose()
            {
                _current = _outer;
                if (!_discarded)
                {
                    _outer?.Add(_own);
                }
            }
        }
    }
}
