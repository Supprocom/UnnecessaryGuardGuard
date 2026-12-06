namespace UnnecessaryGuardGuard.Facts
{
    /// <summary>
    /// A small store of constraints <c>x - y &lt;= c</c> over integer variable IDs, for pairs that appear together in
    /// a condition. ID 0 is the zero variable: <c>x &lt;= c</c> is <c>x - 0 &lt;= c</c>, so no other variable may use
    /// ID 0. At most <see cref="MaxVariables"/> variables are kept; a constraint that needs more is dropped, which
    /// only loses precision. <see cref="HasDroppedConstraints"/> says whether that happened.
    /// </summary>
    internal sealed class DifferenceConstraints
    {
        /// <summary>The most variables (including the zero variable, when used) a store keeps.</summary>
        public const int MaxVariables = 32;

        /// <summary>The ID that stands for the constant zero.</summary>
        public const int ZeroVariable = 0;

        private const long Unknown = long.MaxValue;

        private readonly int[] _ids = new int[MaxVariables];
        private readonly long[] _bounds = CreateBounds();
        private int _count;
        private bool _closed = true;
        private bool _infeasible;

        /// <summary>True when a constraint was dropped because the store was full.</summary>
        public bool HasDroppedConstraints { get; private set; }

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
            if (_count + needed > MaxVariables)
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

            int slot = (ix * MaxVariables) + iy;
            if (c < _bounds[slot])
            {
                _bounds[slot] = c;
                _closed = false;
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

            long bound = _bounds[(ix * MaxVariables) + iy];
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
                if (_bounds[(i * MaxVariables) + i] < 0)
                {
                    _infeasible = true;
                }
            }

            _closed = true;
        }

        private static long[] CreateBounds()
        {
            var bounds = new long[MaxVariables * MaxVariables];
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
            long viaStart = _bounds[(i * MaxVariables) + k];
            if (viaStart == Unknown)
            {
                return;
            }

            for (int j = 0; j < _count; j++)
            {
                long viaEnd = _bounds[(k * MaxVariables) + j];
                if (viaEnd == Unknown)
                {
                    continue;
                }

                long candidate = SaturatingAdd(viaStart, viaEnd);
                int slot = (i * MaxVariables) + j;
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
            _bounds[(index * MaxVariables) + index] = 0;
            _count++;
            _closed = false;
            return index;
        }
    }
}
