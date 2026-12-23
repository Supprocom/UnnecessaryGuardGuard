using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch29Tests
    {
        private const string Source1300 =
            """"
            using System;
            namespace CanonicalCase_1300
            {
                internal static class Shapes
                {
                    internal static double Fill()
                    {
                        var v = new double[3];
                        // BEGIN_CITED
                        for (var i = 0; i < 3; i++)   // <- MUST-FIRE here
                        {
                            v[i] = 1.5;
                        }
                        // END_CITED

                        return v[0];
                    }
                }
            }
            """";

        private const string Source1301 =
            """"
            using System;
            namespace CanonicalCase_1301
            {
                internal static class Shapes
                {
                    internal static int Scan(uint mask)
                    {
                        var total = 0;
                        // BEGIN_CITED
                        for (var bit = 0; bit < 32; bit++)   // <- MUST-FIRE here
                        {
                            if (((mask >> bit) & 1U) != 0U)
                            {
                                total++;
                            }
                        }
                        // END_CITED

                        return total;
                    }
                }
            }
            """";

        private const string Source1302 =
            """"
            using System;
            namespace CanonicalCase_1302
            {
                internal static class Shapes
                {
                    internal static void Set(ulong[] words, int count)
                    {
                        for (var i = 0; i < count; i++)
                        {
                            // BEGIN_CITED
                            words[i / 64] |= 1UL << (i % 64);   // <- MUST-FIRE here
                            // END_CITED
                        }
                    }
                }
            }
            """";

        private const string Source1303 =
            """"
            using System;
            namespace CanonicalCase_1303
            {
                internal static class Shapes
                {
                    internal static unsafe int Sum()
                    {
                        Pair pair = default;
                        var total = 0;
                        // BEGIN_CITED
                        for (var i = 0; i < 16; i++)   // <- MUST-FIRE here
                        {
                            total += pair.Slots[i];
                        }
                        // END_CITED

                        return total;
                    }

                    internal unsafe struct Pair
                    {
                        internal fixed int Slots[16];
                    }
                }
            }
            """";

        private const string Source1304 =
            """"
            using System;
            namespace CanonicalCase_1304
            {
                internal static class Shapes
                {
                    internal static double Fill(double[] v)
                    {
                        var total = 0.0;
                        // BEGIN_CITED
                        for (var i = 0; i < v.Length; i++)   // <- MUST-NOT-FIRE here
                        {
                            total += v[i];
                        }
                        // END_CITED

                        return total;
                    }
                }
            }
            """";

        private const string Source1305 =
            """"
            using System;
            namespace CanonicalCase_1305
            {
                internal static class Shapes
                {
                    internal static int Scan(uint mask)
                    {
                        var total = 0;
                        // BEGIN_CITED
                        for (var bit = 0; bit < sizeof(uint) * 8; bit++)   // <- MUST-NOT-FIRE here
                        {
                            if (((mask >> bit) & 1U) != 0U)
                            {
                                total++;
                            }
                        }
                        // END_CITED

                        return total;
                    }
                }
            }
            """";

        private const string Source1306 =
            """"
            using System;
            namespace CanonicalCase_1306
            {
                internal static class Shapes
                {
                    internal static ulong Word(ulong[] words, int index)
                    {
                        // BEGIN_CITED
                        return words[index / WordBits];   // <- MUST-NOT-FIRE here
                        // END_CITED
                    }

                    private const int WordBits = sizeof(ulong) * 8;
                }
            }
            """";

        private const string Source1307 =
            """"
            using System;
            namespace CanonicalCase_1307
            {
                internal static class Holder
                {
                    private const int WordBits = sizeof(ulong) * 8;

                    internal static void ShiftRightJam128(ulong hi, ulong lo, int d, out ulong rhi, out ulong rlo)
                    {
                        if (d <= 0) { rhi = hi; rlo = lo; return; }
                        // BEGIN_CITED
                        if (d >= 2 * WordBits) { rhi = 0UL; rlo = (hi | lo) != 0UL ? 1UL : 0UL; return; }   // <- MUST-NOT-FIRE here
                        if (d >= sizeof(ulong) * 8)   // <- MUST-NOT-FIRE here
                        {
                            int k = d - 64;
                            ulong lost = lo | (hi & ((1UL << k) - 1UL));
                            rhi = 0UL;
                            rlo = (hi >> k) | (lost != 0UL ? 1UL : 0UL);
                            return;
                        }
                        // END_CITED

                        ulong lost2 = lo & ((1UL << d) - 1UL);
                        rhi = hi >> d;
                        rlo = (lo >> d) | (hi << (64 - d)) | (lost2 != 0UL ? 1UL : 0UL);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1300")]
        public Task CC1300Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1300",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1300);

        [Fact(DisplayName = "CC-1301")]
        public Task CC1301Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1301",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1301);

        [Fact(DisplayName = "CC-1302")]
        public Task CC1302Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1302",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1302);

        [Fact(DisplayName = "CC-1303")]
        public Task CC1303Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1303",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1303);

        [Fact(DisplayName = "CC-1304")]
        public Task CC1304Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1304",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1304);

        [Fact(DisplayName = "CC-1305")]
        public Task CC1305Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1305",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1305);

        [Fact(DisplayName = "CC-1306")]
        public Task CC1306Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1306",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1306);

        [Fact(DisplayName = "CC-1307")]
        public Task CC1307Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1307",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1307);
    }
}
