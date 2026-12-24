using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // Needed checks behind a range contract that code runs into without a written call.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesHiddenContractTests
    {
        // CC-1744: The base constructor calls Describe while Size is still 0, and without the check the division throws.
        private const string Source1744 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1744
            {
                // BEGIN_CITED
                internal abstract class View
                {
                    protected View() => Width = Describe();
                    internal int Width { get; }
                    protected abstract int Describe();
                }

                internal sealed class Page : View
                {
                    [InRange(1, 5)] internal int Size;

                    internal Page() => Size = 2;

                    protected override int Describe()
                    {
                        if (Size < 1)   // <- MUST-NOT-FIRE here
                            return 0;
                        return 100 / Size;
                    }
                }

                public static class Entry
                {
                    public static int Run() => new Page().Width;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1744")]
        public Task CC1744Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1744",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1744);
    }
}
