using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using System.Globalization;
using System.Threading;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// How often each dial of <see cref="Budgets"/> was reached while one compilation was analyzed. Counting sites that have no
    /// access to the compilation's state find the right instance through <see cref="Current"/>, which an area sets on its thread
    /// for the duration of its work (<see cref="Enter"/>).
    /// </summary>
    internal sealed class DialHits
    {
        [ThreadStatic]
        private static DialHits? _current;

        private readonly DialHits _root;
        private readonly ConcurrentDictionary<DialHit, byte> _sites = new();
        private readonly ConcurrentDictionary<Footprint, byte> _replayed = new();
        private int _classOne;
        private int _pathCap;
        private int _refinementDepth;
        private int _nonConvergence;

        public DialHits() => _root = this;

        /// <summary>A counter for one request or area inside the compilation of <paramref name="parent"/>: its hit sites go to the compilation's list.</summary>
        public DialHits(DialHits? parent) => _root = parent?._root ?? this;

        /// <summary>Every place a dial was hit in the compilation, each once.</summary>
        public IEnumerable<DialHit> Sites => _root._sites.Keys;

        /// <summary>Records that <paramref name="dial"/> was hit at <paramref name="at"/>, with the limit in force, for the compilation being analyzed on this thread.</summary>
        public static void Note(DialKind dial, SyntaxNode? at)
        {
            var footprint = Footprint.Current;
            if (at is null || (_current is null && footprint is null))
            {
                return;
            }

            var hit = DialHit.Of(dial, at.SyntaxTree, at.Span, AnalysisLimits.Current);
            footprint?.NoteCut(hit);
            _ = _current?._root._sites.TryAdd(hit, value: 0);
        }

        /// <summary>
        /// Counts the cuts stored with a kept answer for the compilation being analyzed on this thread: a cut belongs to the computation that made
        /// it, whichever thread ran it and whether or not that thread was counting.
        /// </summary>
        public static void Replay(Footprint kept)
        {
            if (_current is not { } current || kept.Cuts is not { } cuts || !current._root._replayed.TryAdd(kept, value: 0))
            {
                return;
            }

            foreach (var cut in cuts)
            {
                _ = current._root._sites.TryAdd(cut, value: 0);
            }
        }

        /// <summary>The instance of the compilation this thread is analyzing, or null.</summary>
        public static DialHits? Current => _current;

        public int ClassOne => Volatile.Read(ref _classOne);

        public int PathCap => Volatile.Read(ref _pathCap);

        public int RefinementDepth => Volatile.Read(ref _refinementDepth);

        public int NonConvergence => Volatile.Read(ref _nonConvergence);

        public void AddClassOne() => Interlocked.Increment(ref _classOne);

        public void AddPathCap() => Interlocked.Increment(ref _pathCap);

        public void AddRefinementDepth() => Interlocked.Increment(ref _refinementDepth);

        public void AddNonConvergence() => Interlocked.Increment(ref _nonConvergence);

        public void AddEngineHits(int refinementDepth, int nonConvergence)
        {
            Interlocked.Add(ref _refinementDepth, refinementDepth);
            Interlocked.Add(ref _nonConvergence, nonConvergence);
        }

        /// <summary>Makes this instance the current one on this thread until the returned scope is disposed.</summary>
        public Scope Enter()
        {
            var previous = _current;
            _current = this;
            return new Scope(previous);
        }

        /// <summary>
        /// The text of the hits, <c>dial hits: class-1 steps N, path cap N, cross-method N, refinement depth N, non-convergence N</c>, without the
        /// dials that were not hit; empty when none was.
        /// </summary>
        public string Describe(int crossMethod)
        {
            var parts = new System.Collections.Generic.List<string>();
            Add(parts, "class-1 steps", ClassOne);
            Add(parts, "path cap", PathCap);
            Add(parts, "cross-method", crossMethod);
            Add(parts, "refinement depth", RefinementDepth);
            Add(parts, "non-convergence", NonConvergence);
            return parts.Count == 0 ? string.Empty : "dial hits: " + string.Join(", ", parts);
        }

        private static void Add(System.Collections.Generic.List<string> parts, string name, int count)
        {
            if (count > 0)
            {
                parts.Add(name + " " + count.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>Restores the previous current instance.</summary>
        public readonly struct Scope : IDisposable
        {
            private readonly DialHits? _previous;

            public Scope(DialHits? previous) => _previous = previous;

            public void Dispose() => _current = _previous;
        }
    }
}
