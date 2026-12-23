using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Whether a yes is reached from a key through its calls, solved once per compilation. Every unanswered key reachable from the one
    /// asked is read, each once, and yes spreads from the keys that have it themselves (and from calls already answered yes) back to their
    /// callers. The set read is closed, so every key yes never reached is a final no, in a circle of calls too. No step recurses.
    /// </summary>
    internal sealed class CallReach<TKey>
        where TKey : notnull
    {
        private readonly ConcurrentDictionary<TKey, bool> _answers;
        private readonly IEqualityComparer<TKey> _comparer;
        private readonly Func<TKey, (bool Own, IReadOnlyList<TKey> Callees)> _read;
        private readonly Action _step;

        public CallReach(IEqualityComparer<TKey> comparer, Func<TKey, (bool Own, IReadOnlyList<TKey> Callees)> read, Action step)
        {
            _comparer = comparer;
            _answers = new ConcurrentDictionary<TKey, bool>(comparer);
            _read = read;
            _step = step;
        }

        public bool Yes(TKey asked)
        {
            if (_answers.TryGetValue(asked, out var known))
            {
                return known;
            }

            var callers = new Dictionary<TKey, List<TKey>>(_comparer);
            var reached = new HashSet<TKey>(_comparer);
            var seen = ReadFrom(asked, callers, reached);
            var spread = new Stack<TKey>(reached);
            while (spread.Count > 0)
            {
                if (callers.TryGetValue(spread.Pop(), out var list))
                {
                    foreach (var caller in list.Where(reached.Add))
                    {
                        spread.Push(caller);
                    }
                }
            }

            foreach (var key in seen)
            {
                _answers.TryAdd(key, reached.Contains(key));
            }

            return reached.Contains(asked);
        }

        // Reads every unanswered key reachable from the one asked: who calls each, and which of them have a yes before it spreads.
        private HashSet<TKey> ReadFrom(TKey asked, Dictionary<TKey, List<TKey>> callers, HashSet<TKey> reached)
        {
            var seen = new HashSet<TKey>(_comparer) { asked };
            var pending = new Stack<TKey>();
            pending.Push(asked);
            while (pending.Count > 0)
            {
                var key = pending.Pop();
                _step();
                var (own, callees) = _read(key);
                foreach (var callee in callees)
                {
                    _step();
                    if (_answers.TryGetValue(callee, out var answered))
                    {
                        own |= answered;
                        continue;
                    }

                    if (!callers.TryGetValue(callee, out var list))
                    {
                        list = new List<TKey>();
                        callers.Add(callee, list);
                    }

                    list.Add(key);
                    if (seen.Add(callee))
                    {
                        pending.Push(callee);
                    }
                }

                if (own)
                {
                    reached.Add(key);
                }
            }

            return seen;
        }
    }
}
