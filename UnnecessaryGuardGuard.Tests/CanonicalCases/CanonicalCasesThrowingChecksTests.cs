using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>Canonical cases and twins for checks that throw in another shape than an if of their own (CC-2387 through CC-2399).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesThrowingChecksTests
    {
        // CC-2387: a ?: whose other arm throws is a check that throws.
        private const string Source2387 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2387
            {
                // BEGIN_CITED
                internal static class Checks
                {
                    public static double At(double[] grid, int index) =>
                        index >= 1 && index <= grid.Length ? grid[index - 1] : throw new ArgumentOutOfRangeException(nameof(index));    // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2387")]
        public Task CC2387Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2387", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf, Source2387);

        // CC-2388: twin of CC-2387: the other arm hands out a value and records nothing.
        private const string Source2388 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2388
            {
                // BEGIN_CITED
                internal static class Checks
                {
                    public static double At(double[] grid, int index) =>
                        index >= 1 && index <= grid.Length ? grid[index - 1] : 0.0;    // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2388")]
        public Task CC2388Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2388", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2388);

        // CC-2389: the number is one part of a longer condition of an if that throws.
        private const string Source2389 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2389
            {
                // BEGIN_CITED
                internal static class Checks
                {
                    private const int Current = 2;

                    public static int Version(uint magic, int version)
                    {
                        if (magic != 0x4D564531U || (version != 1 && version != Current))    // <- MUST-NOT-FIRE here
                            throw new InvalidDataException("The format is not known.");
                        return version;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2389")]
        public Task CC2389Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2389", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf, Source2389);

        // CC-2390: twin of CC-2389: the if returns and records nothing.
        private const string Source2390 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2390
            {
                // BEGIN_CITED
                internal static class Checks
                {
                    private const int Current = 2;

                    public static int Version(uint magic, int version)
                    {
                        if (magic != 0x4D564531U || (version != 1 && version != Current))    // <- MUST-FIRE here
                            return 0;
                        return version;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2390")]
        public Task CC2390Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2390", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2390);

        // CC-2391: the number is inside a lambda whose matches an if throws for.
        private const string Source2391 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2391
            {
                // BEGIN_CITED
                internal static class Checks
                {
                    public static void Widths(int[] widths)
                    {
                        if (widths.Where((width, index) => width < 2 || index > 0 && width <= widths[index - 1]).Any())    // <- MUST-NOT-FIRE here
                            throw new ArgumentException("The widths must rise.", nameof(widths));
                        Array.Sort(widths);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2391")]
        public Task CC2391Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2391", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf, Source2391);

        // CC-2392: twin of CC-2391: the if returns and records nothing.
        private const string Source2392 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2392
            {
                // BEGIN_CITED
                internal static class Checks
                {
                    public static void Widths(int[] widths)
                    {
                        if (widths.Where((width, index) => width < 2 || index > 0 && width <= widths[index - 1]).Any())    // <- MUST-FIRE here
                            return;
                        Array.Sort(widths);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2392")]
        public Task CC2392Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2392", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2392);

        // CC-2393: the check is handed to a helper that throws when it is false.
        private const string Source2393 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2393
            {
                // BEGIN_CITED
                internal static class Checks
                {
                    private static string? Last { get; set; }

                    private static void Require(bool condition, string message)
                    {
                        Last = message;
                        if (!condition)
                            throw new InvalidDataException(message);
                        Console.WriteLine(Last);
                    }

                    public static void Share(double value) => Require(value > 0.0 && value <= 1.0, "A share is above 0 and at most 1.");    // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2393")]
        public Task CC2393Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2393", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf, Source2393);

        // CC-2394: twin of CC-2393: the helper only returns when the check is false.
        private const string Source2394 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2394
            {
                // BEGIN_CITED
                internal static class Checks
                {
                    private static string? Last { get; set; }

                    private static void Require(bool condition, string message)
                    {
                        Last = message;
                        if (!condition)
                            return;
                        Console.WriteLine(Last);
                    }

                    public static void Share(double value) => Require(value > 0.0 && value <= 1.0, "A share is above 0 and at most 1.");    // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2394")]
        public Task CC2394Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2394", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2394);

        // CC-2395: the message is returned and the only caller throws it.
        private const string Source2395 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2395
            {
                // BEGIN_CITED
                internal static class Checks
                {
                    private static string? FirstViolation(int regions) => regions < 2 ? "At least 2 regions." : null;    // <- MUST-NOT-FIRE here

                    public static void Validate(int regions)
                    {
                        if (FirstViolation(regions) is { } violation)
                            throw new InvalidDataException(violation);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2395")]
        public Task CC2395Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2395", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf, Source2395);

        // CC-2396: twin of CC-2395: the only caller drops the message.
        private const string Source2396 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2396
            {
                // BEGIN_CITED
                internal static class Checks
                {
                    private static string? FirstViolation(int regions) => regions < 2 ? "At least 2 regions." : null;    // <- MUST-FIRE here

                    public static void Validate(int regions)
                    {
                        _ = FirstViolation(regions);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2396")]
        public Task CC2396Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2396", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2396);

        // CC-2397: twin of CC-2395: a second caller drops the message.
        private const string Source2397 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2397
            {
                // BEGIN_CITED
                internal static class Checks
                {
                    private static string? FirstViolation(int regions) => regions < 2 ? "At least 2 regions." : null;    // <- MUST-FIRE here

                    public static void Validate(int regions)
                    {
                        if (FirstViolation(regions) is { } violation)
                            throw new InvalidDataException(violation);
                    }

                    public static void Skim(int regions) => _ = FirstViolation(regions);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2397")]
        public Task CC2397Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2397", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2397);

        // CC-2398: the message goes into a list that is thrown when it holds one; the twin beside it only counts the list.
        private const string Source2398 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2398
            {
                // BEGIN_CITED
                internal static class Thrown
                {
                    private static string? FirstViolation(int regions) => regions < 2 ? "At least 2 regions." : null;    // <- MUST-NOT-FIRE here

                    public static void Validate(int regions)
                    {
                        var violations = new List<string>();
                        if (FirstViolation(regions) is { } violation)
                            violations.Add(violation);
                        if (violations.Count > 0)
                            throw new InvalidDataException(string.Join("; ", violations));
                    }
                }

                internal static class Counted
                {
                    private static string? FirstViolation(int regions) => regions < 2 ? "At least 2 regions." : null;    // <- MUST-FIRE here

                    public static int Validate(int regions)
                    {
                        var violations = new List<string>();
                        if (FirstViolation(regions) is { } violation)
                            violations.Add(violation);
                        return violations.Count;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2398")]
        public Task CC2398Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2398", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2398);

        // CC-2399: a packable library hands the message to callers that are not seen; the twin beside it is internal.
        private const string Source2399 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2399
            {
                // BEGIN_CITED
                public static class Open
                {
                    public static string? FirstViolation(int regions) => regions < 2 ? "At least 2 regions." : null;    // <- MUST-NOT-FIRE here
                }

                internal static class Closed
                {
                    public static string? FirstViolation(int regions) => regions < 2 ? "At least 2 regions." : null;    // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2399")]
        public Task CC2399Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2399", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2399, isPackable: true);
    }
}
