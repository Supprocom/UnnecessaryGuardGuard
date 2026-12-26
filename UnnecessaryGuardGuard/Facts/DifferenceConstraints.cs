using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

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

        private static readonly int DefaultLimit = Analysis.AnalysisLimits.Defaults.DifferenceVariables;
        private static readonly long[] DefaultEmptyBounds = CreateBounds(DefaultLimit);

        private readonly int _size;
        private int[] _ids;
        private long[] _bounds;
        private int _count;
        private volatile bool _closed = true;
        private bool _infeasible;
        private bool _shared;
        private int _closing;

        /// <summary>An empty store, sized by the current limit, sharing immutable empty backing arrays until written.</summary>
        public DifferenceConstraints()
        {
            _size = Analysis.AnalysisLimits.Current.DifferenceVariables;
            _ids = Array.Empty<int>();
            _bounds = _size == DefaultLimit ? DefaultEmptyBounds : CreateBounds(_size);
            _shared = true;
        }

        private DifferenceConstraints(
            int size,
            int[] ids,
            long[] bounds,
            int count,
            bool closed,
            bool infeasible,
            bool hasDropped,
            bool shared)
        {
            _size = size;
            _ids = ids;
            _bounds = bounds;
            _count = count;
            _closed = closed;
            _infeasible = infeasible;
            HasDroppedConstraints = hasDropped;
            _shared = shared;
        }

        /// <summary>True when a constraint was dropped because the store was full.</summary>
        public bool HasDroppedConstraints { get; private set; }

        /// <summary>The IDs of the variables in the store.</summary>
        public IEnumerable<int> Variables => _ids.Take(_count);

        /// <summary>The number of variables in the store.</summary>
        public int VariableCount => _count;

        /// <summary>True when variable <paramref name="id"/> is present in the store.</summary>
        public bool ContainsVariable(int id) => IndexOf(id) >= 0;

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
            int ix = IndexOf(x);
            int iy = y == x ? ix : IndexOf(y);
            int needed = (ix < 0 ? 1 : 0) + (y != x && iy < 0 ? 1 : 0);
            if (_count + needed > _size)
            {
                HasDroppedConstraints = true;
                return false;
            }

            if (ix >= 0 && iy >= 0 && c >= _bounds[(ix * _size) + iy])
            {
                return true;
            }

            EnsureWritable();
            if (ix < 0)
            {
                ix = Register(x);
                if (y == x)
                {
                    iy = ix;
                }
            }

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
            return ReadClosedBound(x, y);
        }

        /// <summary>Reads <see cref="GetBound"/> without mutating a shared store.</summary>
        public long? ReadBound(int x, int y)
        {
            if (_closed)
            {
                return ReadClosedBound(x, y);
            }

            DifferenceConstraints copy = CopyUnshared();
            return copy.GetBound(x, y);
        }

        private long? ReadClosedBound(int x, int y)
        {
            int ix = -1;
            int iy = -1;
            int[] ids = _ids;
            int count = _count;
            for (int i = 0; i < count; i++)
            {
                int id = ids[i];
                if (id == x)
                {
                    ix = i;
                    if (x == y)
                    {
                        iy = i;
                        break;
                    }

                    if (iy >= 0)
                    {
                        break;
                    }
                }
                else if (id == y)
                {
                    iy = i;
                    if (ix >= 0)
                    {
                        break;
                    }
                }
            }

            if (ix < 0 || iy < 0)
            {
                return null;
            }

            long bound = _bounds[(ix * _size) + iy];
            return bound == Unknown ? null : bound;
        }

        /// <summary>
        /// Derives every implied constraint (Floyd-Warshall) and detects a negative cycle. A store left open near the ends of long is
        /// kept in states that several threads read, and each read closes it: one thread derives the constraints in a copy that then
        /// takes the place of the open one while concurrent callers wait for it, so no reader sees or writes a half-closed array or
        /// duplicates the closure work.
        /// </summary>
        public void Close()
        {
            while (!_closed)
            {
                if (Interlocked.CompareExchange(ref _closing, 1, 0) == 0)
                {
                    try
                    {
                        if (!_closed)
                        {
                            CloseCore();
                        }
                    }
                    finally
                    {
                        Volatile.Write(ref _closing, 0);
                    }

                    return;
                }

                var spinner = new SpinWait();
                while (!_closed && Volatile.Read(ref _closing) != 0)
                {
                    spinner.SpinOnce();
                }
            }
        }

        private void CloseCore()
        {
            int count = _count;
            if (count == 0)
            {
                _closed = true;
                return;
            }

            int size = _size;
            long[] bounds = CloseBounds(size, count);
            bool infeasible = _infeasible;
            for (int i = 0; i < count; i++)
            {
                if (bounds[(i * size) + i] < 0)
                {
                    infeasible = true;
                    break;
                }
            }

            _infeasible = infeasible;
            _bounds = bounds;
            _closed = true;
        }

        private long[] CloseBounds(int size, int count)
        {
            var bounds = (long[])_bounds.Clone();
            var activeCols = new int[count];
            for (int k = 0; k < count; k++)
            {
                int rowK = k * size;
                int activeCount = CollectActiveColumns(bounds, rowK, count, activeCols);
                if (activeCount == 0)
                {
                    continue;
                }

                if (activeCount == count)
                {
                    RelaxThroughDense(bounds, size, count, k, rowK);
                }
                else
                {
                    RelaxThroughSparse(bounds, size, count, k, rowK, activeCols, activeCount);
                }
            }

            return bounds;
        }

        private static int CollectActiveColumns(long[] bounds, int rowK, int count, int[] activeCols)
        {
            int activeCount = 0;
            for (int j = 0; j < count; j++)
            {
                if (bounds[rowK + j] != Unknown)
                {
                    activeCols[activeCount++] = j;
                }
            }

            return activeCount;
        }

        /// <summary>An independent copy of the store, sharing backing arrays copy-on-write once closed.</summary>
        public DifferenceConstraints Clone()
        {
            if (!_closed)
            {
                Close();
            }

            bool closed = _closed;
            int[] ids = _ids;
            long[] bounds = _bounds;
            int count = _count;
            bool infeasible = _infeasible;
            _shared = true;
            return new DifferenceConstraints(_size, ids, bounds, count, closed, infeasible, HasDroppedConstraints, shared: true);
        }

        private DifferenceConstraints CopyUnshared()
        {
            bool closed = _closed;
            int size = _size;
            int count = _count;
            int[] ids = _ids;
            long[] bounds = _bounds;
            bool infeasible = _infeasible;
            bool hasDropped = HasDroppedConstraints;
            var nextIds = new int[size];
            if (ids.Length > 0)
            {
                Array.Copy(ids, nextIds, count);
            }

            var nextBounds = (long[])bounds.Clone();
            return new DifferenceConstraints(size, nextIds, nextBounds, count, closed, infeasible, hasDropped, shared: false);
        }

        private void EnsureWritable()
        {
            if (!_shared)
            {
                return;
            }

            var nextIds = new int[_size];
            if (_ids.Length > 0)
            {
                Array.Copy(_ids, nextIds, _count);
            }

            var nextBounds = (long[])_bounds.Clone();
            _ids = nextIds;
            _bounds = nextBounds;
            _shared = false;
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

            bool dropped = HasDroppedConstraints || other.HasDroppedConstraints;
            if (ReferenceEquals(_ids, other._ids) && ReferenceEquals(_bounds, other._bounds) && _count == other._count)
            {
                _shared = true;
                other._shared = true;
                return new DifferenceConstraints(_size, _ids, _bounds, _count, _closed, _infeasible, dropped, shared: true);
            }

            int sharedCount = CountSharedIds(other);
            if (sharedCount == 0)
            {
                long[] emptyBounds = _size == DefaultLimit ? DefaultEmptyBounds : CreateBounds(_size);
                return new DifferenceConstraints(_size, Array.Empty<int>(), emptyBounds, 0, closed: true, infeasible: false, dropped, shared: true);
            }

            var result = new DifferenceConstraints { HasDroppedConstraints = dropped };
            result.EnsureWritable();
            PopulateJoinedBounds(other, result);
            result._closed = true;
            return result;
        }

        private int CountSharedIds(DifferenceConstraints other)
        {
            int sharedCount = 0;
            for (int i = 0; i < _count; i++)
            {
                if (other.IndexOf(_ids[i]) >= 0)
                {
                    sharedCount++;
                }
            }

            return sharedCount;
        }

        private void PopulateJoinedBounds(DifferenceConstraints other, DifferenceConstraints result)
        {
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
        }

        /// <summary>True when both stores hold the same constraints once closed.</summary>
        public bool SameAs(DifferenceConstraints other)
        {
            if (ReferenceEquals(this, other))
            {
                return true;
            }

            if (IsInfeasible != other.IsInfeasible || _count != other._count)
            {
                return false;
            }

            if (ReferenceEquals(_ids, other._ids) && ReferenceEquals(_bounds, other._bounds))
            {
                return true;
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

            EnsureWritable();
            CompactWithout(index);
        }

        private void CompactWithout(int removedIndex)
        {
            int last = _count - 1;
            int ni = 0;
            for (int i = 0; i < _count; i++)
            {
                if (i != removedIndex)
                {
                    int nk = 0;
                    for (int k = 0; k < _count; k++)
                    {
                        if (k != removedIndex)
                        {
                            _bounds[(ni * _size) + nk] = _bounds[(i * _size) + k];
                            nk++;
                        }
                    }

                    _ids[ni] = _ids[i];
                    ni++;
                }
            }

            for (int k = 0; k < _count; k++)
            {
                _bounds[(last * _size) + k] = Unknown;
                _bounds[(k * _size) + last] = Unknown;
            }

            _ids[last] = 0;
            _count = last;
        }

        private static long WeakerBound(long first, long second) =>
            first == Unknown || second == Unknown ? Unknown : Math.Max(first, second);

        // A bound this far from the ends of long can't saturate a sum of three, so the order the sums are taken in gives the same value.
        // UGG override: UGG7001
        // Why: the source of the 3 is the sum it guards: at most three bounds are added, so each may be a third of a long.
        private static bool IsFarFromOverflow(long bound) => bound > long.MinValue / 3 && bound < long.MaxValue / 3;

        // The store was closed before the bound from x to y got tighter, so every path that got shorter uses that one edge:
        // one pass over the pairs derives all of them, where Close would take a pass for every variable.
        private void CloseThrough(int x, int y)
        {
            int size = _size;
            int count = _count;
            long[] bounds = _bounds;
            int rowY = y * size;
            long edge = bounds[(x * size) + y];
            for (int i = 0; i < count; i++)
            {
                int rowI = i * size;
                long toEdge = bounds[rowI + x];
                if (toEdge != Unknown)
                {
                    if (!IsFarFromOverflow(toEdge))
                    {
                        _closed = false;
                        return;
                    }

                    if (!PropagateFromStart(bounds, rowI, rowY, count, SaturatingAdd(toEdge, edge)))
                    {
                        _closed = false;
                        return;
                    }
                }
            }

            for (int i = 0; i < count; i++)
            {
                if (bounds[(i * size) + i] < 0)
                {
                    _infeasible = true;
                    break;
                }
            }
        }

        private static bool PropagateFromStart(long[] bounds, int rowI, int rowY, int count, long start)
        {
            for (int j = 0; j < count; j++)
            {
                long fromEdge = bounds[rowY + j];
                if (fromEdge != Unknown)
                {
                    if (!IsFarFromOverflow(fromEdge))
                    {
                        return false;
                    }

                    long candidate = SaturatingAdd(start, fromEdge);
                    int slot = rowI + j;
                    if (candidate < bounds[slot])
                    {
                        bounds[slot] = candidate;
                    }
                }
            }

            return true;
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

        private static void RelaxThroughDense(long[] bounds, int size, int count, int k, int rowK)
        {
            for (int i = 0; i < count; i++)
            {
                int rowI = i * size;
                long viaStart = bounds[rowI + k];
                if (viaStart == Unknown)
                {
                    continue;
                }

                for (int j = 0; j < count; j++)
                {
                    long candidate = SaturatingAdd(viaStart, bounds[rowK + j]);
                    int slot = rowI + j;
                    if (candidate < bounds[slot])
                    {
                        bounds[slot] = candidate;
                    }
                }
            }
        }

        private static void RelaxThroughSparse(long[] bounds, int size, int count, int k, int rowK, int[] activeCols, int activeCount)
        {
            for (int i = 0; i < count; i++)
            {
                int rowI = i * size;
                long viaStart = bounds[rowI + k];
                if (viaStart == Unknown)
                {
                    continue;
                }

                for (int a = 0; a < activeCount; a++)
                {
                    int j = activeCols[a];
                    long candidate = SaturatingAdd(viaStart, bounds[rowK + j]);
                    int slot = rowI + j;
                    if (candidate < bounds[slot])
                    {
                        bounds[slot] = candidate;
                    }
                }
            }
        }

        private int IndexOf(int id)
        {
            int[] ids = _ids;
            int count = _count;
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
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
