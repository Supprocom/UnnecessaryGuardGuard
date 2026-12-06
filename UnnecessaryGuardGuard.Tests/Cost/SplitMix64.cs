namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>A small deterministic generator (SplitMix64), so the generated compilation is the same on every machine and run.</summary>
    internal sealed class SplitMix64
    {
        private ulong _state;

        public SplitMix64(ulong seed) => _state = seed;

        public ulong NextUInt64()
        {
            _state += 0x9E3779B97F4A7C15UL;
            var z = _state;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }

        /// <summary>A number in <c>[0, bound)</c>.</summary>
        public int Next(int bound) => (int)(NextUInt64() % (ulong)bound);
    }
}
