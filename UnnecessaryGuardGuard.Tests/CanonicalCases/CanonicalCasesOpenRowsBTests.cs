using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>Canonical cases for a zero time span that reaches a time limit by a way round (CC-2640 through CC-2642).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesOpenRowsBTests
    {
        // CC-2640: the zero reaches Task.Delay as the result of a lambda.
        private const string Source2640 =
            """"
            #nullable enable
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_2640
            {
                // BEGIN_CITED
                public static class Pauses
                {
                    private static Task Pause(TimeSpan by)
                    {
                        Func<TimeSpan> get = () => by;
                        return Task.Delay(get());
                    }

                    public static Task Run() => Pause(TimeSpan.Zero);   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        // CC-2641: the zero goes into a dictionary and reaches Task.Delay through the out parameter of TryGetValue.
        private const string Source2641 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Threading.Tasks;
            namespace CanonicalCase_2641
            {
                // BEGIN_CITED
                public static class Pauses
                {
                    private static Task Pause(TimeSpan by)
                    {
                        var held = new Dictionary<string, TimeSpan> { { "pause", by } };
                        return held.TryGetValue("pause", out var found) ? Task.Delay(found) : throw new InvalidOperationException("no pause");
                    }

                    public static Task Run() => Pause(TimeSpan.Zero);   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        // CC-2642: twin of CC-2641: the value found is only printed, so the zero reaches no limit.
        private const string Source2642 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2642
            {
                // BEGIN_CITED
                public static class Pauses
                {
                    private static void Show(TimeSpan by)
                    {
                        var held = new Dictionary<string, TimeSpan> { { "pause", by } };
                        Console.WriteLine(held.TryGetValue("pause", out var found) ? found : throw new InvalidOperationException("no pause"));
                    }

                    public static void Run() => Show(TimeSpan.Zero);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2640")]
        public Task CC2640Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2640", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2640);

        [Fact(DisplayName = "CC-2641")]
        public Task CC2641Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2641", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2641);

        [Fact(DisplayName = "CC-2642")]
        public Task CC2642Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2642", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity, Source2642);
    }
}
