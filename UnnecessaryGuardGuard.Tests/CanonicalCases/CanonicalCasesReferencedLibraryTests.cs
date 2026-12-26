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

        // The same two libraries in the other order.
        private static readonly string[] TwoDeclarationsSwapped =
        {
            Declaration,
            "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"CanonicalCaseAssembly\")]\n" + Declaration,
        };

        private const string BoundaryDeclaration =
            """
            namespace UnnecessaryGuardGuard
            {
                [System.AttributeUsage(System.AttributeTargets.Method | System.AttributeTargets.Constructor)]
                internal sealed class GuardBoundaryAttribute : System.Attribute { }
            }
            """;

        // Two libraries that each declare the boundary attribute; the first shares its copy with the case.
        private static readonly string[] TwoBoundaryDeclarations =
        {
            "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"CanonicalCaseAssembly\")]\n" + BoundaryDeclaration,
            BoundaryDeclaration,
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

        [Fact(DisplayName = "CC-2298, libraries in the other order")]
        public Task CC2298InTheOtherOrderAsync() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2298",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity,
                Source2298,
                libraries: TwoDeclarationsSwapped);

        // CC-2303: an attribute whose full name only ends like UGG's.
        private const string Source2303 =
            """
            namespace Other.UnnecessaryGuardGuard
            {
                [System.AttributeUsage(System.AttributeTargets.Class)]
                internal sealed class ConfigurationAttribute : System.Attribute { }
            }

            namespace CanonicalCase_2303
            {
                public static class Name1
                {
                    public static int Name2(Name3 value1, int value2) => System.Math.Min(value2, value1.Name4);
                }

                [Other.UnnecessaryGuardGuard.ConfigurationAttribute]
                public sealed class Name3
                {
            // BEGIN_CITED
                    public int Name4 { get; init; } = 100;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """;

        [Fact(DisplayName = "CC-2303")]
        public Task CC2303Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2303",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2303,
                libraries: TwoDeclarations);

        // CC-2304: a method marked as a guard boundary with one of the two copies of the attribute.
        private const string Source2304 =
            """
            namespace CanonicalCase_2304
            {
                public static class Name1
                {
                    [UnnecessaryGuardGuard.GuardBoundary]
            // BEGIN_CITED
                    public static int Name2(object value1) => (int)value1;   // <- MUST-NOT-FIRE here
            // END_CITED
                }
            }
            """;

        [Fact(DisplayName = "CC-2304")]
        public Task CC2304Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2304",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source2304,
                libraries: TwoBoundaryDeclarations);

        // CC-2305: the same method without the mark.
        private const string Source2305 =
            """
            namespace CanonicalCase_2305
            {
                public static class Name1
                {
            // BEGIN_CITED
                    public static int Name2(object value1) => (int)value1;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """;

        [Fact(DisplayName = "CC-2305")]
        public Task CC2305Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2305",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightUntypedReadError,
                Source2305,
                libraries: TwoBoundaryDeclarations);
    }
}
