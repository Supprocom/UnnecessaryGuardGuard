using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;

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

        private readonly Dictionary<SyntaxTree, HashSet<TextSpan>> _regions = new();
        private readonly HashSet<(SyntaxTree Tree, TextSpan Span)> _seen = new();
        private HashSet<Footprint>? _merged;
        private HashSet<DialHit>? _cuts;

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

        /// <summary>Adds what a finished computation read to this one.</summary>
        public void Add(Footprint other)
        {
            if (ReferenceEquals(other, this)
                || (!other.DiffersWhenMissed && !other.DiffersWhenClosed && other._regions.Count == 0 && other._seen.Count == 0 && other._cuts is null)
                || !(_merged ??= new HashSet<Footprint>()).Add(other))
            {
                return;
            }

            DiffersWhenMissed |= other.DiffersWhenMissed;
            DiffersWhenClosed |= other.DiffersWhenClosed;
            foreach (KeyValuePair<SyntaxTree, HashSet<TextSpan>> entry in other._regions)
            {
                if (!_regions.TryGetValue(entry.Key, out HashSet<TextSpan>? regions))
                {
                    regions = new HashSet<TextSpan>();
                    _regions[entry.Key] = regions;
                }

                regions.UnionWith(entry.Value);
            }

            _seen.UnionWith(other._seen);
            if (other._cuts is not null)
            {
                (_cuts ??= new HashSet<DialHit>()).UnionWith(other._cuts);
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

            foreach (KeyValuePair<SyntaxTree, ImmutableArray<TextSpan>> entry in removedByTree)
            {
                if (!_regions.TryGetValue(entry.Key, out HashSet<TextSpan>? regions))
                {
                    continue;
                }

                foreach (TextSpan span in entry.Value)
                {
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
