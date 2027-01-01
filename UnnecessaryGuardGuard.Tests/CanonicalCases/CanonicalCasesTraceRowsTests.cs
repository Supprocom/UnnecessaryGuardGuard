using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>Canonical cases and twins for skips and time limits that the code shows (CC-2455 through CC-2467).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesTraceRowsTests
    {
        // CC-2455: a skip written to a parameter every caller gives the console is on record.
        private const string Source2455 =
            """"
            #nullable enable
            using System;
            using System.IO;

            namespace CanonicalCase_2455
            {
                // BEGIN_CITED
                public static class C
                {
                    private static int _total;
                    private static void Use(int value) => _total += value;
                    public static int Total => _total;
                    private static void Run(TextWriter error, int x) { if (x < 0) { error.WriteLine(x); return; } Use(x); }   // <- MUST-NOT-FIRE here
                    public static void Start(int x, int y) { Run(Console.Error, x); Run(Console.Out, y); }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2455")]
        public Task CC2455Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2455", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2455);

        // CC-2456: twin of CC-2455, one caller passes another writer.
        private const string Source2456 =
            """"
            #nullable enable
            using System;
            using System.IO;

            namespace CanonicalCase_2456
            {
                // BEGIN_CITED
                public static class C
                {
                    private static int _total;
                    private static void Use(int value) => _total += value;
                    public static int Total => _total;
                    private static void Run(TextWriter error, int x) { if (x < 0) { error.WriteLine(x); return; } Use(x); }   // <- MUST-FIRE here
                    public static void Start(int x, int y) { Run(Console.Error, x); Run(new StringWriter(), y); }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2456")]
        public Task CC2456Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2456", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2456);

        // CC-2457: twin of CC-2455, the method is public, so a caller that isn't seen may pass anything.
        private const string Source2457 =
            """"
            #nullable enable
            using System;
            using System.IO;

            namespace CanonicalCase_2457
            {
                // BEGIN_CITED
                public static class C
                {
                    private static int _total;
                    private static void Use(int value) => _total += value;
                    public static int Total => _total;
                    public static void Run(TextWriter error, int x) { if (x < 0) { error.WriteLine(x); return; } Use(x); }   // <- MUST-FIRE here
                    public static void Start(int x) => Run(Console.Error, x);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2457")]
        public Task CC2457Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2457", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2457);

        // CC-2458: twin of CC-2455, the method gives the parameter another writer.
        private const string Source2458 =
            """"
            #nullable enable
            using System;
            using System.IO;

            namespace CanonicalCase_2458
            {
                // BEGIN_CITED
                public static class C
                {
                    private static int _total;
                    private static void Use(int value) => _total += value;
                    public static int Total => _total;
                    private static void Run(TextWriter error, int x) { if (x > 9) error = new StringWriter(); if (x < 0) { error.WriteLine(x); return; } Use(x); }   // <- MUST-FIRE here
                    public static void Start(int x) => Run(Console.Error, x);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2458")]
        public Task CC2458Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2458", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2458);

        // CC-2459: twin of CC-2455, the writer may still be null behind `?.`, and then nothing is written.
        private const string Source2459 =
            """"
            #nullable enable
            using System;
            using System.IO;

            namespace CanonicalCase_2459
            {
                // BEGIN_CITED
                public static class C
                {
                    private static int _total;
                    private static void Use(int value) => _total += value;
                    public static int Total => _total;
                    private static TextWriter? _log;
                    public static void On() => _log = Console.Out;
                    public static void Run(int x) { if (x < 0) { _log?.WriteLine(x); return; } Use(x); }   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2459")]
        public Task CC2459Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2459", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2459);

        // CC-2460: a skipped-row count handed to a method that prints it is on record.
        private const string Source2460 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2460
            {
                // BEGIN_CITED
                public static class C
                {
                    private static int _skipped;
                    private static int _total;
                    private static void Use(int value) => _total += value;
                    public static int Total => _total;
                    public static void Run(int x) { if (x < 0) { _skipped++; return; } Use(x); }   // <- MUST-NOT-FIRE here
                    public static void Show() => Take(_skipped);
                    private static void Take(int count) => Console.WriteLine(count);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2460")]
        public Task CC2460Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2460", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2460);

        // CC-2461: twin of CC-2460, the method only stores the count.
        private const string Source2461 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2461
            {
                // BEGIN_CITED
                public static class C
                {
                    private static int _skipped;
                    private static int _total;
                    private static void Use(int value) => _total += value;
                    public static int Total => _total;
                    public static int Last;
                    public static void Run(int x) { if (x < 0) { _skipped++; return; } Use(x); }   // <- MUST-FIRE here
                    public static void Show() => Take(_skipped);
                    private static void Take(int count) => Last = count;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2461")]
        public Task CC2461Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2461", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2461);

        // CC-2462: the helper throws on every value that reaches the call, so the skip is on record.
        private const string Source2462 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2462
            {
                // BEGIN_CITED
                public static class C
                {
                    private static int _total;
                    private static void Use(int value) => _total += value;
                    public static int Total => _total;
                    private static void Check(int value) { if (value < 0) { throw new InvalidOperationException("low"); } }
                    public static void Run(int x) { if (x < 0) { Check(x); return; } Use(x); }   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2462")]
        public Task CC2462Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2462", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2462);

        // CC-2463: twin of CC-2462, the helper throws on some of those values only.
        private const string Source2463 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2463
            {
                // BEGIN_CITED
                public static class C
                {
                    private static int _total;
                    private static void Use(int value) => _total += value;
                    public static int Total => _total;
                    private static void Check(int value) { if (value < -5) { throw new InvalidOperationException("low"); } }
                    public static void Run(int x) { if (x < 0) { Check(x); return; } Use(x); }   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2463")]
        public async Task CC2463Async()
        {
            await CanonicalCaseHarness.VerifyAsync("CC-2463", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2463).ConfigureAwait(true);

            var all = await AnalyzerHarness.RunAsync(Source2463).ConfigureAwait(true);
            var skip = Assert.Single(all, d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Info, skip.Severity);
            Assert.Equal(
                Source2463.Split('\n').TakeWhile(line => !line.Contains("if (x < 0)", StringComparison.Ordinal)).Count(),
                skip.Location.GetLineSpan().StartLinePosition.Line);
            Assert.Contains("throws on some paths only", skip.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        // CC-2464: a [Conditional] helper's call is left out of this build, so its throw records nothing.
        private const string Source2464 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2464
            {
                // BEGIN_CITED
                public static class C
                {
                    private static int _total;
                    private static void Use(int value) => _total += value;
                    public static int Total => _total;
                    [System.Diagnostics.Conditional("DEBUG")] private static void Check(int value) { if (value < 0) { throw new InvalidOperationException("low"); } }
                    public static void Run(int x) { if (x < 0) { Check(x); return; } Use(x); }   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2464")]
        public Task CC2464Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2464", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2464);

        // CC-2465: a [Conditional] write is left out of this build, so it records nothing.
        private const string Source2465 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2465
            {
                // BEGIN_CITED
                public static class C
                {
                    private static int _total;
                    private static void Use(int value) => _total += value;
                    public static int Total => _total;
                    public static void Run(int x) { if (x < 0) { System.Diagnostics.Debug.WriteLine(x); return; } Use(x); }   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2465")]
        public Task CC2465Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2465", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2465);

        // CC-2466: a literal handed to a .NET member listed as taking a time limit is a limit.
        private const string Source2466 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2466
            {
                // BEGIN_CITED
                public static class C
                {
                    public static void Close(System.Net.Sockets.Socket socket) => socket.Close(5);   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2466")]
        public Task CC2466Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2466", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2466);

        // CC-2467: twin of CC-2466, a parameter of the code's own that is only named timeout is not one.
        private const string Source2467 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2467
            {
                // BEGIN_CITED
                public static class C
                {
                    private static void Own(int timeout) { _ = timeout; }
                    public static void Start() => Own(5);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2467")]
        public Task CC2467Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2467", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity, Source2467);
    }
}
