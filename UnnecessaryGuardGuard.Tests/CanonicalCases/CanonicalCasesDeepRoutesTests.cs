using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>A hardcoded default is hardcoded however deep its expression is nested (CC-2810, CC-2811, CC-2817, CC-2933, CC-2934).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesDeepRoutesTests
    {
        // CC-2810: the "??" default is built from a literal alone, through ten calls. Nothing records that the value was missing.
        private const string Source2810 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2810
            {
                internal static class Holder
                {
                    private static string W(string s) => s + "x";

                    // BEGIN_CITED
                    public static string Read(string? name)
                    {
                        return name ?? W(W(W(W(W(W(W(W(W(W("d"))))))))));   // <- MUST-FIRE here
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2810")]
        public Task CC2810Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2810", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentReplace, Source2810);

        // CC-2933: twin of CC-2810. The innermost value is the caller's other argument, so the default is not hardcoded.
        private const string Source2933 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2933
            {
                internal static class Holder
                {
                    private static string W(string s) => s + "x";

                    // BEGIN_CITED
                    public static string Read(string? name, string other)
                    {
                        return name ?? W(W(W(W(W(W(W(W(W(W(other))))))))));   // <- MUST-NOT-FIRE here
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2933")]
        public Task CC2933Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2933", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3, Source2933);

        // CC-2811: the "??" default is built from a literal alone, through two calls. Nothing records that the value was missing.
        private const string Source2811 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2811
            {
                internal static class Holder
                {
                    private static string W(string s) => s + "x";

                    // BEGIN_CITED
                    public static string Read(string? name)
                    {
                        return name ?? W(W("d"));   // <- MUST-FIRE here
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2811")]
        public Task CC2811Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2811", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentReplace, Source2811);

        // CC-2817: the catch-all arm answers every unlisted key with a value built from a literal alone, through ten calls.
        private const string Source2817 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2817
            {
                internal static class Holder
                {
                    private static string W(string s) => s + "x";

                    // BEGIN_CITED
                    public static string Name(int key) => key switch
                    {
                        1 => "one",
                        2 => "two",
                        _ => W(W(W(W(W(W(W(W(W(W("d")))))))))),   // <- MUST-FIRE here
                    };
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2817")]
        public Task CC2817Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2817", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentReplace, Source2817);

        // CC-2934: twin of CC-2817. The catch-all arm is built from the caller's other argument, so each call has its own answer.
        private const string Source2934 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2934
            {
                internal static class Holder
                {
                    private static string W(string s) => s + "x";

                    // BEGIN_CITED
                    public static string Name(int key, string other) => key switch
                    {
                        1 => "one",
                        2 => "two",
                        _ => W(W(W(W(W(W(W(W(W(W(other)))))))))),   // <- MUST-NOT-FIRE here
                    };
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2934")]
        public Task CC2934Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2934", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3, Source2934);
    }
}
