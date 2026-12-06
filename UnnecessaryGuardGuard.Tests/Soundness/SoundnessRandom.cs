using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A small seeded generator (SplitMix64), so every run of the lane makes the same programs and inputs.</summary>
    internal sealed class SoundnessRandom
    {
        private ulong _state;

        public SoundnessRandom(ulong seed) => _state = seed;

        public ulong NextBits()
        {
            unchecked
            {
                _state += 0x9E3779B97F4A7C15UL;
                ulong z = _state;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }

        /// <summary>A number in [0, limit).</summary>
        public int Next(int limit) => (int)(NextBits() % (ulong)limit);

        /// <summary>True with the given probability.</summary>
        public bool Chance(double probability) => (NextBits() >> 11) / (double)(1UL << 53) < probability;

        /// <summary>A number in [0, 1).</summary>
        public double NextUnit() => (NextBits() >> 11) / (double)(1UL << 53);

        public T Pick<T>(IReadOnlyList<T> items) => items[Next(items.Count)];
    }
}
