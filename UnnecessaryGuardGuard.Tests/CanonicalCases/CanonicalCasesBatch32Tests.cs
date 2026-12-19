using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch32Tests
    {
        private const string Source1360 =
            """"
            using System;
            using System.Runtime.CompilerServices;
            namespace CanonicalCase_1360
            {
                internal static class Shapes
                {
                    internal static ulong Word(ulong[] words, int index)
                    {
                        // BEGIN_CITED
                        return words[index / 64];   // <- MUST-NOT-FIRE here
                        // END_CITED
                    }
                }
            }
            """";

        private const string Source1361 =
            """"
            using System;
            using System.Runtime.CompilerServices;
            namespace CanonicalCase_1361
            {
                internal static class Shapes
                {
                    [InlineArray(16)]
                    internal struct Slots16
                    {
                        private int _element;
                    }

                    internal static int Sum()
                    {
                        Slots16 slots = default;
                        var total = 0;
                        // BEGIN_CITED
                        for (var i = 0; i < 16; i++)   // <- MUST-FIRE here
                        {
                            total += slots[i];
                        }
                        // END_CITED

                        return total;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1360")]
        public Task CC1360Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1360",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1360);

        [Fact(DisplayName = "CC-1361")]
        public Task CC1361Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1361",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1361);
    }
}
