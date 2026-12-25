using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // Ruling of 23 Dec on the overrides, point 3: the last known miss there. A getter with a statement before its return is its field
    // where that statement cannot write it.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesGetterStatementTests
    {
        // CC-1992: a harmless statement before the return.
        private const string Source1992 =
            """"
            #nullable enable
            namespace CanonicalCase_1992
            {
                // BEGIN_CITED
                internal static class P
                {
                    private sealed class R
                    {
                        internal int Position { get { var spare = 0; return field; } }
                        internal R() { Position = 0; }
                    }

                    public static int Read()
                    {
                        var r = new R();
                        if (r.Position > 0)   // <- MUST-FIRE here
                        {
                            return r.Position;
                        }

                        return -1;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1992")]
        public Task CC1992Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1992", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.Class1Or2ImpliedError, Source1992);

        // CC-1993: the statement writes the field.
        private const string Source1993 =
            """"
            #nullable enable
            namespace CanonicalCase_1993
            {
                // BEGIN_CITED
                internal static class P
                {
                    private sealed class R
                    {
                        internal int Position { get { field++; return field; } }
                        internal R() { Position = 0; }
                    }

                    public static int Read()
                    {
                        var r = new R();
                        if (r.Position > 0)   // <- MUST-NOT-FIRE here
                        {
                            return r.Position;
                        }

                        return -1;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1993")]
        public Task CC1993Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1993", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass1Or2, Source1993);
    }
}
