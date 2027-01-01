using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Overrides;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// .NET-defined values, inherited documentation of a filter, the zero form of a test against 1, overrides of UGG7006 and a header
    /// below another comment line: the IDs, severities, lines and messages.
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesDecidedRulesRowsTests
    {
        private const string Consider = ", a value .NET gives a meaning here; consider whether that meaning is the one you intend.";

        private const string Marked = "// <- MUST-FIRE here";

        // CC-2440: int.MaxValue less a margin is an Information that names the .NET value.
        private const string Source2440 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2440
            {
                public static class Service
                {
            // BEGIN_CITED
                    public static void Check(int x)
                    {
                        if (x > int.MaxValue - 8) throw new ArgumentOutOfRangeException(nameof(x));    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2440")]
        public Task CC2440Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2440", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass7, Source2440);

        // CC-2441: A test against Timeout.Infinite is an Information that names it.
        private const string Source2441 =
            """"
            #nullable enable
            using System;
            using System.Threading;

            namespace CanonicalCase_2441
            {
                public static class Service
                {
            // BEGIN_CITED
                    public static void Show(int x)
                    {
                        if (x != Timeout.Infinite) Console.WriteLine(x);    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2441")]
        public Task CC2441Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2441", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass7, Source2441);

        // CC-2442: int.MaxValue as the fallback of ?? is an Information that names it; that a missing value silently becomes it is a finding of its own.
        private const string Source2442 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2442
            {
                public static class Service
                {
            // BEGIN_CITED
                    public static int Cap(int? x) => x ?? int.MaxValue;    // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2442")]
        public Task CC2442Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2442", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoLimitBesideNarrowing, Source2442);

        // CC-2443: A test below zero is an Information that says indexes start there.
        private const string Source2443 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2443
            {
                public static class Service
                {
            // BEGIN_CITED
                    public static void Check(int x)
                    {
                        if (x < 0) throw new ArgumentOutOfRangeException(nameof(x));    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2443")]
        public Task CC2443Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2443", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass7, Source2443);

        // CC-2444: Zeros that are values and not bounds, and an enum member, get no limit finding.
        private const string Source2444 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2444
            {
                public static class Service
                {
            // BEGIN_CITED
                    public static int Total()
                    {
                        var total = 0;    // <- MUST-NOT-FIRE here
                        return total;    // <- MUST-NOT-FIRE here
                    }

                    public static void Empty(int[] a)
                    {
                        if (a.Length == 0) throw new ArgumentException("empty");    // <- MUST-NOT-FIRE here
                    }

                    public static void Positive(double d)
                    {
                        if (d > 0.0) Console.WriteLine(d);    // <- MUST-NOT-FIRE here
                    }

                    public static void Ordinal(StringComparison c)
                    {
                        if (c == StringComparison.Ordinal) Console.WriteLine(c);    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2444")]
        public Task CC2444Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2444", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity, Source2444);

        // CC-2445: A filter whose inheritdoc leads to a member with a summary is documented.
        private const string Source2445 =
            """"
            #nullable enable
            using System.Collections.Generic;

            namespace CanonicalCase_2445
            {
                public sealed class Item
                {
                    public bool Ok { get; init; }
                }

            // BEGIN_CITED
                public interface IPicker
                {
                    /// <summary>The items that are ok.</summary>
                    List<Item> Pick(IEnumerable<Item> items);
                }

                public sealed class Picker : IPicker
                {
                    /// <inheritdoc/>
                    public List<Item> Pick(IEnumerable<Item> items)
                    {
                        var result = new List<Item>();
                        foreach (var x in items)
                        {
                            if (!x.Ok) continue;    // <- MUST-NOT-FIRE here
                            result.Add(x);
                        }

                        return result;
                    }
                }
            // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2445")]
        public Task CC2445Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2445", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2445);

        // CC-2446: CC-2445 without the summary on the inherited member: the skip is reported.
        private const string Source2446 =
            """"
            #nullable enable
            using System.Collections.Generic;

            namespace CanonicalCase_2446
            {
                public sealed class Item
                {
                    public bool Ok { get; init; }
                }

            // BEGIN_CITED
                public interface IPicker
                {
                    List<Item> Pick(IEnumerable<Item> items);
                }

                public sealed class Picker : IPicker
                {
                    /// <inheritdoc/>
                    public List<Item> Pick(IEnumerable<Item> items)
                    {
                        var result = new List<Item>();
                        foreach (var x in items)
                        {
                            if (!x.Ok) continue;    // <- MUST-FIRE here
                            result.Add(x);
                        }

                        return result;
                    }
                }
            // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2446")]
        public Task CC2446Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2446", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2446);

        // CC-2447: A length tested against 1: the finding names the test against zero.
        private const string Source2447 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2447
            {
                public static class Service
                {
            // BEGIN_CITED
                    public static void Run(int[] a)
                    {
                        if (a.Length < 1) return;    // <- MUST-FIRE here
                        Console.WriteLine(a[0]);
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2447")]
        public Task CC2447Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2447", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2447);

        // CC-2448: An override covers UGG7006 as it covers a literal limit.
        private const string Source2448 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2448
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static List<int> Read(List<int> rows, Options options)
                    {
                        // UGG override: UGG7006
                        // Why: the caller asks for this many rows
                        return rows.Take(options.Max).ToList();    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2448")]
        public Task CC2448Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2448", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoMissingLimitHalf, Source2448);

        // CC-2449: A header under another comment line covers nothing, and the finding names its ID.
        private const string Source2449 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.Linq;

            namespace CanonicalCase_2449
            {
                public static class Service
                {
            // BEGIN_CITED
                    public static List<int> Read(List<int> rows)
                    {
                        // The first rows.
                        // UGG override: UGG7001
                        // Why: the page size
                        return rows.Take(100).ToList();
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2449")]
        public Task CC2449Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2449", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.StaleOverride, Source2449);

        [Theory]
        [InlineData(Source2440, "This is int.MaxValue")]
        [InlineData(Source2441, "This is Timeout.Infinite")]
        [InlineData(Source2442, "This is int.MaxValue")]
        [InlineData(Source2443, "This is 0, where indexes start")]
        public async Task ADotNetValueIsAnInformationWithItsMessageAsync(string source, string start)
        {
            var found = await SingleOnLineAsync(source, Marked, "UGG7001").ConfigureAwait(true);

            Assert.Equal(DiagnosticSeverity.Info, found.Severity);
            Assert.Equal(start + Consider, found.GetMessage(CultureInfo.InvariantCulture));
        }

        [Fact]
        public async Task ValuesThatAreNoBoundGetNoLimitFindingAtAllAsync()
        {
            var all = await AnalyzerHarness.RunAsync(Source2444).ConfigureAwait(true);

            Assert.DoesNotContain(all, d => d.Id.StartsWith("UGG7", StringComparison.Ordinal));
        }

        [Fact]
        public async Task ALengthBelowOneIsAWarningThatNamesTheZeroFormAsync()
        {
            var found = await SingleOnLineAsync(Source2447, Marked, "UGG7001").ConfigureAwait(true);

            Assert.Equal(DiagnosticSeverity.Warning, found.Severity);
            Assert.Contains("a.Length is never negative, so this test can also be written `a.Length <= 0`", found.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task AnOverrideOfUgg7006IsUsedAndListedAsUggo7006Async()
        {
            var reported = await AnalyzerHarness.RunAsync(Source2448).ConfigureAwait(true);
            Assert.DoesNotContain(reported, d => d.Id is "UGG3003" or "UGG3004" or "UGG7006");

            var listed = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new OverrideListingAnalyzer(), Source2448).ConfigureAwait(true);
            var entry = Assert.Single(listed, d => string.Equals(d.Id, "UGGO7006", StringComparison.Ordinal));
            Assert.Equal("UnnecessaryGuardGuard.Overrides.Class7", entry.Descriptor.Category);
        }

        [Fact]
        public async Task AHeaderBelowAnotherCommentLineSaysToMakeItTheFirstAsync()
        {
            var found = await SingleOnLineAsync(Source2449, "// UGG override: UGG7001", "UGG3004").ConfigureAwait(true);

            Assert.Equal(
                "This override for UGG7001 covers nothing, because it isn't the first line of its comment. Make it the first line, directly above the code, or delete it.",
                found.GetMessage(CultureInfo.InvariantCulture));
        }

        // The one finding of the ID on the first line that holds the text.
        private static async Task<Diagnostic> SingleOnLineAsync(string source, string text, string id)
        {
            var marked = Array.FindIndex(source.Split('\n'), line => line.Contains(text, StringComparison.Ordinal));
            var all = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);

            return Assert.Single(
                all,
                d => string.Equals(d.Id, id, StringComparison.Ordinal) && d.Location.GetLineSpan().StartLinePosition.Line == marked);
        }
    }
}
