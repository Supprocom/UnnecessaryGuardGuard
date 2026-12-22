using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// What one answer read of the checks taken as deleted: every region of code whose removed conditions were asked for, and the
    /// removed spans that lay in one of them. The answer is the same under another set of removed checks exactly when that set has
    /// the same spans in those regions (<see cref="Holds"/>).
    /// </summary>
    internal sealed class Footprint
    {
        [ThreadStatic]
        private static Footprint? _current;

        // What this computation read itself. What the computations inside it read is kept by reference: a finished footprint
        // never changes, and copying its reads into every computation around it cost more than the rare walk over them.
        private Dictionary<SyntaxTree, HashSet<TextSpan>>? _regions;
        private HashSet<(SyntaxTree Tree, TextSpan Span)>? _seen;
        private List<Footprint>? _inner;
        private HashSet<Footprint>? _innerSet;
        private bool _hasRegions;
        private bool _hasSeen;

        // The whole of it, gathered on first need; an immutable object published once.
        private Flat? _flat;

        private static int _lateReads;
        private volatile bool _missedARead;

        // True once these reads are part of some gathered whole, its own or that of a footprint around it.
        private volatile bool _gathered;

        // Its own cuts and those of what it used, copied as they are added, so a finished footprint has all of them without gathering.
        private HashSet<DialHit>? _cuts;

        /// <summary>The reads that arrived after their footprint was gathered, in this process. Zero unless a footprint is used before it is finished.</summary>
        public static int LateReads => Volatile.Read(ref _lateReads);

        /// <summary>The footprint of the computation running on this thread, or null.</summary>
        public static Footprint? Current => _current;

        /// <summary>The dial cuts made while this was computed, its own and those of what it used; null when there was none.</summary>
        public IReadOnlyCollection<DialHit>? Cuts => _cuts;

        /// <summary>True when the computation was cut inside a solve: at the refinement depth or before it converged.</summary>
        public bool HasEngineCut => _cuts?.Any(static cut => cut.Kind is DialKind.RefinementDepth or DialKind.NonConvergence) == true;

        /// <summary>Records a cut made by this computation, so whoever takes its kept answer counts it too.</summary>
        public void NoteCut(DialHit cut) => _ = (_cuts ??= new HashSet<DialHit>()).Add(cut);

        /// <summary>Takes a kept answer's footprint: what it read joins the running computation, and its cuts are counted here.</summary>
        public static void Use(Footprint kept)
        {
            _current?.Add(kept);
            DialHits.Replay(kept);
        }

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
            if (IsLate())
            {
                return;
            }

            _regions ??= new Dictionary<SyntaxTree, HashSet<TextSpan>>();
            if (!_regions.TryGetValue(tree, out HashSet<TextSpan>? regions))
            {
                regions = new HashSet<TextSpan>();
                _regions[tree] = regions;
            }

            _ = regions.Add(region);
            _hasRegions = true;
            if (removed is null)
            {
                return;
            }

            foreach (TextSpan span in removed)
            {
                if (span.OverlapsWith(region))
                {
                    _ = (_seen ??= new HashSet<(SyntaxTree Tree, TextSpan Span)>()).Add((tree, span));
                    _hasSeen = true;
                }
            }
        }

        /// <summary>Adds what a finished computation read to this one.</summary>
        public void Add(Footprint other)
        {
            if (IsLate())
            {
                return;
            }

            // What rests on an answer that missed a read misses it too.
            _missedARead |= other._missedARead;
            DiffersWhenMissed |= other.DiffersWhenMissed;
            DiffersWhenClosed |= other.DiffersWhenClosed;
            if (other._cuts is not null && !ReferenceEquals(other, this))
            {
                (_cuts ??= new HashSet<DialHit>()).UnionWith(other._cuts);
            }

            if (ReferenceEquals(other, this)
                || (!other._hasRegions && !other._hasSeen)
                || !(_innerSet ??= new HashSet<Footprint>()).Add(other))
            {
                return;
            }

            _hasRegions |= other._hasRegions;
            _hasSeen |= other._hasSeen;
            (_inner ??= new List<Footprint>()).Add(other);
        }

        /// <summary>True when the regions read have exactly the removed spans in <paramref name="removedByTree"/> that they had when they were read.</summary>
        public bool Holds(IReadOnlyDictionary<SyntaxTree, ImmutableArray<TextSpan>>? removedByTree)
        {
            // A footprint that holds this one by reference gathers no flag with its reads, so it is looked for, once any read at all was late.
            if (_missedARead || (LateReads != 0 && Reachable().Any(static next => next._missedARead)))
            {
                return false;
            }

            if (removedByTree is null)
            {
                return !_hasSeen;
            }

            Flat flat = Volatile.Read(ref _flat) ?? Gather();
            foreach ((SyntaxTree tree, TextSpan span) in flat.Seen)
            {
                if (!removedByTree.TryGetValue(tree, out ImmutableArray<TextSpan> spans) || !spans.Contains(span))
                {
                    return false;
                }
            }

            foreach (KeyValuePair<SyntaxTree, ImmutableArray<TextSpan>> entry in removedByTree)
            {
                if (!flat.Regions.TryGetValue(entry.Key, out HashSet<TextSpan>? regions))
                {
                    continue;
                }

                foreach (TextSpan span in entry.Value)
                {
                    if (flat.Seen.Contains((entry.Key, span)))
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

        // A read that arrives after the reads were gathered cannot join them: an answer kept with them would miss a dependency. So the
        // answer is not given out again: this footprint no longer holds anywhere, and neither a solve being recorded on this thread nor a
        // pure call, field return or out call being read on it is kept. Nothing is
        // thrown, since a throw in an analyzer is a failed analysis.
        private bool IsLate()
        {
            if (!_gathered)
            {
                return false;
            }

            _missedARead = true;
            _ = Interlocked.Increment(ref _lateReads);
            SolveReceipt.NoteUncacheable();
            CompilationFacts.NoteUncacheable();
            return true;
        }

        // This footprint and every one it holds by reference, each once.
        private IEnumerable<Footprint> Reachable()
        {
            var visited = new HashSet<Footprint> { this };
            var pending = new Stack<Footprint>();
            pending.Push(this);
            while (pending.Count > 0)
            {
                Footprint next = pending.Pop();
                yield return next;
                if (next._inner is not null)
                {
                    foreach (Footprint inner in next._inner)
                    {
                        if (visited.Add(inner))
                        {
                            pending.Push(inner);
                        }
                    }
                }
            }
        }

        private Flat Gather()
        {
            var flat = new Flat(new Dictionary<SyntaxTree, HashSet<TextSpan>>(), new HashSet<(SyntaxTree Tree, TextSpan Span)>());
            foreach (Footprint next in Reachable())
            {
                next._gathered = true;
                if (next._regions is not null)
                {
                    foreach (KeyValuePair<SyntaxTree, HashSet<TextSpan>> entry in next._regions)
                    {
                        if (!flat.Regions.TryGetValue(entry.Key, out HashSet<TextSpan>? regions))
                        {
                            regions = new HashSet<TextSpan>();
                            flat.Regions[entry.Key] = regions;
                        }

                        regions.UnionWith(entry.Value);
                    }
                }

                if (next._seen is not null)
                {
                    flat.Seen.UnionWith(next._seen);
                }
            }

            return Interlocked.CompareExchange(ref _flat, flat, null) ?? flat;
        }

        private sealed class Flat
        {
            public Flat(Dictionary<SyntaxTree, HashSet<TextSpan>> regions, HashSet<(SyntaxTree Tree, TextSpan Span)> seen)
            {
                Regions = regions;
                Seen = seen;
            }

            public Dictionary<SyntaxTree, HashSet<TextSpan>> Regions { get; }

            public HashSet<(SyntaxTree Tree, TextSpan Span)> Seen { get; }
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
