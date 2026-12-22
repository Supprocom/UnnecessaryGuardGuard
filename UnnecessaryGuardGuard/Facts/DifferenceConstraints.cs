using System;
using System.Collections.Generic;
using System.Linq;

namespace UnnecessaryGuardGuard.Facts
{
    /// <summary>
    /// A small store of constraints <c>x - y &lt;= c</c> over integer variable IDs, for pairs that appear together in
    /// a condition. ID 0 is the zero variable: <c>x &lt;= c</c> is <c>x - 0 &lt;= c</c>, so no other variable may use
    /// ID 0. At most the limit of variables (32 by default) are kept; a constraint that needs more is dropped, which
    /// only loses precision. <see cref="HasDroppedConstraints"/> says whether that happened.
    /// </summary>
    internal sealed class DifferenceConstraints
    {
        /// <summary>The ID that stands for the constant zero.</summary>
        public const int ZeroVariable = 0;

        private const long Unknown = long.MaxValue;

        private readonly int _size = Analysis.AnalysisLimits.Current.DifferenceVariables;
        private readonly int[] _ids;
        private readonly long[] _bounds;
        private int _count;
        private bool _closed = true;
        private bool _infeasible;

        /// <summary>An empty store, sized by the current limit.</summary>
        public DifferenceConstraints()
        {
            _ids = new int[_size];
            _bounds = CreateBounds(_size);
        }

        /// <summary>True when a constraint was dropped because the store was full.</summary>
        public bool HasDroppedConstraints { get; private set; }

        /// <summary>The IDs of the variables in the store.</summary>
        public IEnumerable<int> Variables => _ids.Take(_count);

        /// <summary>The number of variables in the store.</summary>
        public int VariableCount => _count;

        /// <summary>True when no assignment satisfies the constraints (a negative cycle). Closes the store first.</summary>
        public bool IsInfeasible
        {
            get
            {
                Close();
                return _infeasible;
            }
        }

        /// <summary>Adds <c>x - y &lt;= c</c>. Returns false when the constraint was dropped.</summary>
        public bool Add(int x, int y, long c)
        {
            int needed = (IndexOf(x) < 0 ? 1 : 0) + (y != x && IndexOf(y) < 0 ? 1 : 0);
            if (_count + needed > _size)
            {
                HasDroppedConstraints = true;
                return false;
            }

            int ix = IndexOf(x);
            if (ix < 0)
            {
                ix = Register(x);
            }

            int iy = IndexOf(y);
            if (iy < 0)
            {
                iy = Register(y);
            }

            int slot = (ix * _size) + iy;
            if (c < _bounds[slot])
            {
                _bounds[slot] = c;
                if (_closed && IsFarFromOverflow(c))
                {
                    CloseThrough(ix, iy);
                }
                else
                {
                    _closed = false;
                }
            }

            return true;
        }

        /// <summary>Adds <c>x &lt;= c</c>.</summary>
        public bool AddUpperBound(int x, long c) => Add(x, ZeroVariable, c);

        /// <summary>Adds <c>x &gt;= c</c>.</summary>
        public bool AddLowerBound(int x, long c)
        {
            // x >= long.MinValue holds for every long, so there is nothing to store.
            return c == long.MinValue || Add(ZeroVariable, x, -c);
        }

        /// <summary>
        /// The tightest known bound <c>b</c> with <c>x - y &lt;= b</c>, or null when none is known. Closes the store first.
        /// </summary>
        public long? GetBound(int x, int y)
        {
            Close();
            int ix = IndexOf(x);
            int iy = IndexOf(y);
            if (ix < 0 || iy < 0)
            {
                return null;
            }

            long bound = _bounds[(ix * _size) + iy];
            return bound == Unknown ? null : bound;
        }

        /// <summary>Derives every implied constraint (Floyd-Warshall) and detects a negative cycle.</summary>
        public void Close()
        {
            if (_closed)
            {
                return;
            }

            for (int k = 0; k < _count; k++)
            {
                for (int i = 0; i < _count; i++)
                {
                    RelaxThrough(k, i);
                }
            }

            for (int i = 0; i < _count; i++)
            {
                if (_bounds[(i * _size) + i] < 0)
                {
                    _infeasible = true;
                }
            }

            _closed = true;
        }

        /// <summary>An independent copy of the store.</summary>
        public DifferenceConstraints Clone()
        {
            var copy = new DifferenceConstraints();
            Array.Copy(_ids, copy._ids, _ids.Length);
            Array.Copy(_bounds, copy._bounds, _bounds.Length);
            copy._count = _count;
            copy._closed = _closed;
            copy._infeasible = _infeasible;
            copy.HasDroppedConstraints = HasDroppedConstraints;
            return copy;
        }

        /// <summary>
        /// The constraints that hold in both stores (the weaker bound of each pair). An infeasible store holds
        /// everything, so joining with one gives the other.
        /// </summary>
        public DifferenceConstraints Join(DifferenceConstraints other)
        {
            if (IsInfeasible)
            {
                return other.Clone();
            }

            if (other.IsInfeasible)
            {
                return Clone();
            }

            var result = new DifferenceConstraints { HasDroppedConstraints = HasDroppedConstraints || other.HasDroppedConstraints };
            for (int i = 0; i < _count; i++)
            {
                if (other.IndexOf(_ids[i]) >= 0)
                {
                    result.Register(_ids[i]);
                }
            }

            var own = new int[result._count];
            var others = new int[result._count];
            for (int i = 0; i < result._count; i++)
            {
                own[i] = IndexOf(result._ids[i]);
                others[i] = other.IndexOf(result._ids[i]);
            }

            for (int i = 0; i < result._count; i++)
            {
                for (int k = 0; k < result._count; k++)
                {
                    result._bounds[(i * _size) + k] = WeakerBound(_bounds[(own[i] * _size) + own[k]], other._bounds[(others[i] * _size) + others[k]]);
                }
            }

            // Both stores are closed, and the weaker bound of two closed stores is closed: there is nothing left to derive.
            result._closed = true;
            return result;
        }

        /// <summary>True when both stores hold the same constraints once closed.</summary>
        public bool SameAs(DifferenceConstraints other)
        {
            if (IsInfeasible != other.IsInfeasible || _count != other._count)
            {
                return false;
            }

            var map = new int[_count];
            for (int i = 0; i < _count; i++)
            {
                map[i] = other.IndexOf(_ids[i]);
                if (map[i] < 0)
                {
                    return false;
                }
            }

            for (int i = 0; i < _count; i++)
            {
                for (int k = 0; k < _count; k++)
                {
                    if (_bounds[(i * _size) + k] != other._bounds[(map[i] * _size) + map[k]])
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Forgets a variable and every constraint on it; constraints implied through it are kept.</summary>
        public void Remove(int id)
        {
            Close();
            int index = IndexOf(id);
            if (index < 0)
            {
                return;
            }

            long[] old = _bounds.ToArray();
            for (int i = 0; i < _bounds.Length; i++)
            {
                _bounds[i] = Unknown;
            }

            int ni = 0;
            for (int i = 0; i < _count; i++)
            {
                if (i == index)
                {
                    continue;
                }

                int nk = 0;
                for (int k = 0; k < _count; k++)
                {
                    if (k != index)
                    {
                        _bounds[(ni * _size) + nk] = old[(i * _size) + k];
                        nk++;
                    }
                }

                _ids[ni] = _ids[i];
                ni++;
            }

            _count--;
        }

        private static long WeakerBound(long first, long second) =>
            first == Unknown || second == Unknown ? Unknown : Math.Max(first, second);

        // A bound this far from the ends of long can't saturate a sum of three, so the order the sums are taken in gives the same value.
        private static bool IsFarFromOverflow(long bound) => bound > long.MinValue / sizeof(long) && bound < long.MaxValue / sizeof(long);

        // The store was closed before the bound from x to y got tighter, so every path that got shorter uses that one edge:
        // one pass over the pairs derives all of them, where Close would take a pass for every variable.
        private void CloseThrough(int x, int y)
        {
            long edge = _bounds[(x * _size) + y];
            for (int i = 0; i < _count; i++)
            {
                long toEdge = _bounds[(i * _size) + x];
                if (toEdge == Unknown)
                {
                    continue;
                }

                if (!IsFarFromOverflow(toEdge))
                {
                    _closed = false;
                    return;
                }

                long start = SaturatingAdd(toEdge, edge);
                for (int j = 0; j < _count; j++)
                {
                    long fromEdge = _bounds[(y * _size) + j];
                    if (fromEdge == Unknown)
                    {
                        continue;
                    }

                    if (!IsFarFromOverflow(fromEdge))
                    {
                        _closed = false;
                        return;
                    }

                    long candidate = SaturatingAdd(start, fromEdge);
                    int slot = (i * _size) + j;
                    if (candidate < _bounds[slot])
                    {
                        _bounds[slot] = candidate;
                    }
                }
            }

            for (int i = 0; i < _count; i++)
            {
                if (_bounds[(i * _size) + i] < 0)
                {
                    _infeasible = true;
                }
            }
        }

        private static long[] CreateBounds(int size)
        {
            var bounds = new long[size * size];
            for (int i = 0; i < bounds.Length; i++)
            {
                bounds[i] = Unknown;
            }

            return bounds;
        }

        private static long SaturatingAdd(long a, long b)
        {
            long sum = unchecked(a + b);
            if (((a ^ sum) & (b ^ sum)) >= 0)
            {
                return sum;
            }

            // A too-small sum is replaced by the smallest long, a weaker (implied) bound; a too-large one is no bound.
            return a < 0 ? long.MinValue : Unknown;
        }

        private void RelaxThrough(int k, int i)
        {
            long viaStart = _bounds[(i * _size) + k];
            if (viaStart == Unknown)
            {
                return;
            }

            for (int j = 0; j < _count; j++)
            {
                long viaEnd = _bounds[(k * _size) + j];
                if (viaEnd == Unknown)
                {
                    continue;
                }

                long candidate = SaturatingAdd(viaStart, viaEnd);
                int slot = (i * _size) + j;
                if (candidate < _bounds[slot])
                {
                    _bounds[slot] = candidate;
                }
            }
        }

        private int IndexOf(int id)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_ids[i] == id)
                {
                    return i;
                }
            }

            return -1;
        }

        private int Register(int id)
        {
            int index = _count;
            _ids[index] = id;
            _bounds[(index * _size) + index] = 0;
            _count++;
            return index;
        }
    }
}
