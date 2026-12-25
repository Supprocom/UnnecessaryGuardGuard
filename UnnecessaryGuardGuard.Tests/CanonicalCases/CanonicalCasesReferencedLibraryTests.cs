using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// Cases whose verdict depends on what the referenced libraries declare: a type of one name in several assemblies is still the
    /// one the code means (reported on PatternResearcher with several of our packages, 25 Dec).
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesReferencedLibraryTests
    {
        private const string Declaration =
            """
            namespace UnnecessaryGuardGuard
            {
                [System.AttributeUsage(System.AttributeTargets.Class)]
                internal sealed class ConfigurationAttribute : System.Attribute { }
            }
            """;

        // Two libraries that each declare the attribute; the first shares its copy with the case.
        private static readonly string[] TwoDeclarations =
        {
            "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"CanonicalCaseAssembly\")]\n" + Declaration,
            Declaration,
        };

        // A library with a type of its own that has the name of a .NET type, seen by nobody else.
        private static readonly string[] OwnConsole = { "namespace System { internal static class Console { } }" };

        // CC-2298: the number is the default of a type marked as configuration with one of the two copies of the attribute.
        private const string Source2298 =
            """
            namespace CanonicalCase_2298
            {
                public static class Name1
                {
                    public static int Name2(Name3 value1, int value2) => System.Math.Min(value2, value1.Name4);
                }

                [UnnecessaryGuardGuard.Configuration]
                public sealed class Name3
                {
            // BEGIN_CITED
                    public int Name4 { get; init; } = 100;   // <- MUST-NOT-FIRE here
            // END_CITED
                }
            }
            """;

        [Fact(DisplayName = "CC-2298")]
        public Task CC2298Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2298",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity,
                Source2298,
                libraries: TwoDeclarations);

        // CC-2299: the same type without the mark.
        private const string Source2299 =
            """
            namespace CanonicalCase_2299
            {
                public static class Name1
                {
                    public static int Name2(Name3 value1, int value2) => System.Math.Min(value2, value1.Name4);
                }

                public sealed class Name3
                {
            // BEGIN_CITED
                    public int Name4 { get; init; } = 100;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """;

        [Fact(DisplayName = "CC-2299")]
        public Task CC2299Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2299",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2299,
                libraries: TwoDeclarations);

        // CC-2300: the missing value is written to the console on every path that replaces it.
        private const string Source2300 =
            """
            namespace CanonicalCase_2300
            {
                public static class Name1
                {
            // BEGIN_CITED
                    public static decimal Name2(decimal? value1)
                    {
                        if (value1 is null)
                        {
                            System.Console.WriteLine("missing");
                        }

                        return value1 ?? 0m;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """;

        [Fact(DisplayName = "CC-2300")]
        public Task CC2300Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2300",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source2300,
                libraries: OwnConsole);

        // CC-2301: the same method that writes nothing.
        private const string Source2301 =
            """
            namespace CanonicalCase_2301
            {
                public static class Name1
                {
            // BEGIN_CITED
                    public static decimal Name2(decimal? value1)
                    {
                        if (value1 is null)
                        {
                        }

                        return value1 ?? 0m;   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """;

        [Fact(DisplayName = "CC-2301")]
        public Task CC2301Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2301",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source2301,
                libraries: OwnConsole);
    }
}
