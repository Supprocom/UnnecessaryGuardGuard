using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>TEMPORARY profiling hook; removed before the change is pushed.</summary>
    internal static class Prof
    {
        private static readonly ConcurrentDictionary<string, long[]> Table = new(StringComparer.Ordinal);

        private static readonly ConcurrentDictionary<object, byte> Seen = new();

        public static Scope Time(string key) => new(key);

        /// <summary>The key with ".first" when this is the first call for the member, ".later" otherwise.</summary>
        public static Scope TimeFirstOrLater(string key, object member) => new(key + (Seen.TryAdd(member, 0) ? ".first" : ".later"));

        public static void Reset()
        {
            Table.Clear();
            Seen.Clear();
        }

        public static string Dump()
        {
            var text = new StringBuilder();
            foreach (var pair in Table)
            {
                text.Append(pair.Key).Append(": ").Append(pair.Value[0]).Append(" calls, ")
                    .Append((pair.Value[1] * 1000.0 / Stopwatch.Frequency).ToString("F0", System.Globalization.CultureInfo.InvariantCulture)).Append(" ms\n");
            }

            return text.ToString();
        }

        internal readonly struct Scope : IDisposable
        {
            private readonly string _key;
            private readonly long _start;

            public Scope(string key)
            {
                _key = key;
                _start = Stopwatch.GetTimestamp();
            }

            public void Dispose()
            {
                var entry = Table.GetOrAdd(_key, _ => new long[2]);
                System.Threading.Interlocked.Increment(ref entry[0]);
                System.Threading.Interlocked.Add(ref entry[1], Stopwatch.GetTimestamp() - _start);
            }
        }
    }
}
