using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // A foreach over an array reads each element as an object, and unboxing a null object to T? gives a T? without a value.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesUnboxedNullableTests
    {
        // CC-1776: a decimal?[] holds nulls, so the check on the element is needed.
        private const string Source1776 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1776
            {
                // BEGIN_CITED
                public static class Fees
                {
                    public static decimal All(decimal?[] rates) => Sum(rates);

                    private static decimal Sum(decimal?[] rates)
                    {
                        var sum = 0m;
                        var missing = 0;
                        foreach (var rate in rates)
                        {
                            if (rate is null) // <- MUST-NOT-FIRE here
                            {
                                missing++;
                            }

                            sum += rate ?? 0m;
                        }

                        Console.Error.WriteLine($"{missing} rates were missing.");
                        return sum;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1776")]
        public Task CC1776Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1776",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1776);
    }
}
