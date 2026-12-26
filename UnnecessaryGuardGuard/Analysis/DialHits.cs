using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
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
            if (at is null)
            {
                return;
            }

            // The hit goes with the answer being worked out as well as into the list: a thread with no list of its own still keeps it.
            DialHit hit = DialHit.Of(dial, at.SyntaxTree, at.Span, AnalysisLimits.Current);
            Facts.CrossMethod.Footprint.Current?.AddPlace(hit);
            _current?.Keep(hit);
        }

        /// <summary>Adds a place to the compilation's list; a place already there stays there once.</summary>
        public void Keep(DialHit hit) => _ = _root._sites.TryAdd(hit, value: 0);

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

        /// <summary>
        /// Holds the hits of a check of a kept answer on this thread. <see cref="Holding.List"/> passes them on once the answer is taken;
        /// without it they are dropped on dispose, as the check's reads are. An answer worked out on the way keeps its places in its own
        /// footprint, so whoever asks for it later still lists them. A thread with no list has nothing to hold and stays without one.
        /// </summary>
        public static Holding Hold()
        {
            var previous = _current;
            var held = previous is null ? null : new DialHits();
            _current = held;
            return new Holding(previous, held);
        }

        /// <summary>The hits of one check, not yet in the list of the thread that makes it.</summary>
        public readonly struct Holding : IDisposable
        {
            private readonly DialHits? _previous;
            private readonly DialHits? _held;

            public Holding(DialHits? previous, DialHits? held)
            {
                _previous = previous;
                _held = held;
            }

            /// <summary>Passes the held hits and counts to the list around the check.</summary>
            public void List()
            {
                if (_previous is { } previous && _held is { } held)
                {
                    foreach (DialHit hit in held.Sites)
                    {
                        previous.Keep(hit);
                    }

                    Interlocked.Add(ref previous._classOne, held.ClassOne);
                    Interlocked.Add(ref previous._pathCap, held.PathCap);
                    previous.AddEngineHits(held.RefinementDepth, held.NonConvergence);
                }
            }

            public void Dispose() => _current = _previous;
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
