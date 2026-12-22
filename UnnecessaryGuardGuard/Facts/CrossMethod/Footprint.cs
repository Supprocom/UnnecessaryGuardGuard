using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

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

        /// <summary>The footprint of the computation running on this thread, or null.</summary>
        public static Footprint? Current => _current;

        /// <summary>Starts the footprint of one computation; on dispose it is added to the computation around it.</summary>
        public static Recording Record(out Footprint footprint)
        {
            footprint = new Footprint();
            var recording = new Recording(_current, footprint);
            _current = footprint;
            return recording;
        }

        /// <summary>True when something read along the way is answered differently under another route mode.</summary>
        public bool ModesDiffer { get; private set; }

        /// <summary>Records one read of the route mode: whether any mode would have answered it differently.</summary>
        public void ReadMode(bool differs) => ModesDiffer |= differs;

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
            if (ReferenceEquals(other, this) || !(_merged ??= new HashSet<Footprint>()).Add(other))
            {
                return;
            }

            ModesDiffer |= other.ModesDiffer;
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

        /// <summary>The running footprint; disposing restores the one around it and adds this one to it.</summary>
        public readonly struct Recording : IDisposable
        {
            private readonly Footprint? _outer;
            private readonly Footprint _own;

            public Recording(Footprint? outer, Footprint own)
            {
                _outer = outer;
                _own = own;
            }

            public void Dispose()
            {
                _current = _outer;
                _outer?.Add(_own);
            }
        }
    }
}
