using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch36Tests
    {
        private const string Source1562 =
            """"
            using System;
            namespace CanonicalCase_1562
            {
                // BEGIN_CITED
                public static class Scale
                {
                    private const double Stretch = -0.211324865405187;   // <- MUST-NOT-FIRE here

                    public static int Part(double x, double y, int parts)
                    {
                        double xs = x + ((x + y) * Stretch);
                        return Math.Min((int)((xs - Math.Floor(xs)) * parts), parts);
                    }
                }

                public static class Hash
                {
                    private const uint Multiplier = 0xD256D193u;   // <- MUST-NOT-FIRE here

                    public static int Index(uint word, int count)
                    {
                        ulong product = (ulong)word * Multiplier;
                        return Math.Min((int)((((uint)(product >> 32) >> 8) * (uint)count) >> 24), count);
                    }
                }
                // END_CITED
            }
            """";

        private const string Source1563 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_1563
            {
                // BEGIN_CITED
                public static class Overlay
                {
                    public static long FromArray(IReadOnlyDictionary<int, long> pending, long[] committed, int index) =>
                        pending.TryGetValue(index, out var updated) ? updated : committed[index];   // <- MUST-FIRE here

                    public static long FromList(IReadOnlyDictionary<int, long> pending, IReadOnlyList<long> committed, int index) =>
                        pending.TryGetValue(index, out var updated) ? updated : committed[index];   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1562")]
        public Task CC1562Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1562",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1562);

        [Fact(DisplayName = "CC-1563")]
        public Task CC1563Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1563",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source1563);
    }
}
