using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch34Tests
    {
        private const string Source1554 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1554
            {
                internal static class Calls
                {
                    // BEGIN_CITED
                    public sealed record Span(int Rule, TimeSpan Duration = default);
                    public static Span Omitted(int rule) => new Span(rule);   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1554")]
        public Task CC1554Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1554",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1554);

        private const string Source1555 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1555
            {
                internal static class Calls
                {
                    // BEGIN_CITED
                    public sealed record Span(int Rule, TimeSpan Duration = default);
                    public static object Run(int rule, TimeSpan wait = default) => new Span(rule, wait);
                    public static object Omitted(int rule) => Run(rule);   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1555")]
        public Task CC1555Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1555",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1555);

        private const string Source1556 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1556
            {
                internal static class Calls
                {
                    // BEGIN_CITED
                    public static Task Chosen() => Task.Delay(TimeSpan.FromMilliseconds(20));   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1556")]
        public Task CC1556Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1556",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1556);

        private const string Source1557 =
            """"
            using System;
            using System.IO;
            namespace CanonicalCase_1557
            {
                // BEGIN_CITED
                public sealed class NewFile(string path) : IDisposable
                {
                    public bool IsTemporary { get; set; }

                    public static NewFile Create(string path)
                    {
                        File.WriteAllText(path, "half");
                        return new NewFile(path) { IsTemporary = true };   // <- MUST-NOT-FIRE here
                    }

                    public static void PutInPlace(NewFile file) => file.IsTemporary = false;

                    public void Dispose()
                    {
                        if (IsTemporary)
                            File.Delete(path);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1557")]
        public Task CC1557Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1557",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1557);
    }
}
