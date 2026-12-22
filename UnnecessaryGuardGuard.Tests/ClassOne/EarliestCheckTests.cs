using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>Which check of two checks of the same thing Class 1 names: the earlier or the later one.</summary>
    [Trait("Area", "EarliestCheck")]
    public sealed class EarliestCheckTests
    {
        private static readonly string[] ClassOneIds = { "UGG1001", "UGG1002", "UGG1003" };

        private readonly ITestOutputHelper _output;

        public EarliestCheckTests(ITestOutputHelper output)
        {
            _output = output;
        }

        public static TheoryData<string, string> Cases => new()
        {
            { "equal null pair", "public int M(string? s) { if (s is null) throw new ArgumentNullException(nameof(s)); Use(); if (s is null) throw new ArgumentNullException(nameof(s)); return s.Length; }" },
            { "equal int pair", "public int M(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); Use(); if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); return x; }" },
            { "broader, movable", "public int M(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); Use(); if (x < 0 || x > 10) throw new ArgumentOutOfRangeException(nameof(x)); return x; }" },
            { "float difference, separate statements", "public double M(double a, double b) { if (!double.IsFinite(a)) throw new ArgumentException(\"x\"); double v = a - b; if (!double.IsFinite(v)) throw new ArgumentException(\"x\"); return v; }" },
            { "effect between", "private int _count;\npublic int M(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); _count++; if (x < 0 || x > 10) throw new ArgumentOutOfRangeException(nameof(x)); return x; }" },
            { "equal int pair, pure local between", "public int M(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); int t = x + 1; if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); return x + t; }" },
            { "equal null pair, pure local between", "public int M(string? s) { if (s is null) throw new ArgumentNullException(nameof(s)); int n = 2; if (s is null) throw new ArgumentNullException(nameof(s)); return s.Length + n; }" },
            { "broader movable, pure local between", "public int M(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); int t = x + 1; if (x < 0 || x > 10) throw new ArgumentOutOfRangeException(nameof(x)); return x + t; }" },
            { "broader reading a value made between", "public int M(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); int t = x * 2; if (x < 0 || t > 20) throw new ArgumentOutOfRangeException(nameof(x)); return t; }" },
        };

        [Fact]
        public Task EqualNullPairKeepsTheFirstCheckAndFlagsTheSecondAsync() => VerifyAsync("""
            public int M(string? s) { if (s is null) throw new ArgumentNullException(nameof(s)); Use(); if ({|UGG1001:s is null|}) throw new ArgumentNullException(nameof(s)); return s.Length; }
            """);

        [Fact]
        public Task EqualIntPairKeepsTheFirstCheckAndFlagsTheSecondAsync() => VerifyAsync("""
            public int M(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); Use(); if ({|UGG1001:x < 0|}) throw new ArgumentOutOfRangeException(nameof(x)); return x; }
            """);

        [Fact]
        public Task EqualIntPairWithAPureLocalBetweenKeepsTheFirstCheckAsync() => VerifyAsync("""
            public int M(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); int t = x + 1; if ({|UGG1001:x < 0|}) throw new ArgumentOutOfRangeException(nameof(x)); return x + t; }
            """);

        [Fact]
        public Task EqualNullPairWithAPureLocalBetweenKeepsTheFirstCheckAsync() => VerifyAsync("""
            public int M(string? s) { if (s is null) throw new ArgumentNullException(nameof(s)); int n = 2; if ({|UGG1001:s is null|}) throw new ArgumentNullException(nameof(s)); return s.Length + n; }
            """);

        [Fact]
        public Task BroaderCheckWithAPureLocalBetweenIsToBeMovedUpAsync() => VerifyAsync("""
            public int M(int x) { if ({|UGG1002:x < 0|}) throw new ArgumentOutOfRangeException(nameof(x)); int t = x + 1; if (x < 0 || x > {|UGG7001:10|}) throw new ArgumentOutOfRangeException(nameof(x)); return x + t; }
            """);

        [Fact]
        public async Task TheMoveMessageNamesTheLaterGuardAndTheMoveAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("public int M(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); int t = x + 1; if (x < 0 || x > 10) throw new ArgumentOutOfRangeException(nameof(x)); return x + t; }")).ConfigureAwait(true);
            var message = diagnostics.Single(d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
            _output.WriteLine(message);
            Assert.Equal("'x < 0' is covered by the guard 'x < 0 || x > 10' at line 8, which reads only values that exist here. Move that guard up to this point and delete this check.", message);
        }

        [Fact]
        public Task FloatDifferenceKeepsTodaysCoveredByLaterMessageAsync() => VerifyAsync("""
            public double M(double a, double b) { if ({|UGG1002:!double.IsFinite(a)|}) throw new ArgumentException("x"); double v = a - b; if (!double.IsFinite(v)) throw new ArgumentException("x"); return v; }
            """);

        [Fact]
        public Task BroaderCheckReadingAValueMadeBetweenIsCoveredByTheLaterOneAsync() => VerifyAsync("""
            public int M(int x) { if ({|UGG1002:x < 0|}) throw new ArgumentOutOfRangeException(nameof(x)); int t = x * 2; if (x < 0 || t > {|UGG7001:20|}) throw new ArgumentOutOfRangeException(nameof(x)); return t; }
            """);

        [Fact]
        public Task BroaderCheckWithACallBetweenKeepsTodaysOutcomeAsync() => VerifyAsync("""
            public int M(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); Use(); if ({|UGG1001:x < 0|} || x > {|UGG7001:10|}) throw new ArgumentOutOfRangeException(nameof(x)); return x; }
            """);

        [Fact]
        public Task BroaderCheckWithAFieldWriteBetweenKeepsTodaysOutcomeAsync() => VerifyAsync("""
            private int _count;
            public int M(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); _count++; if ({|UGG1001:x < 0|} || x > {|UGG7001:10|}) throw new ArgumentOutOfRangeException(nameof(x)); return x; }
            """);

        [Theory]
        [MemberData(nameof(Cases))]
        public async Task TodaysClassOneDiagnosticsAreRecordedAsync(string name, string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            _output.WriteLine("case: " + name);
            foreach (var d in diagnostics.Where(d => ClassOneIds.Contains(d.Id, StringComparer.Ordinal)))
            {
                _output.WriteLine("  class1: " + d.Id + " " + d.Location.GetLineSpan().Span + " " + d.GetMessage(CultureInfo.InvariantCulture));
            }

            foreach (var d in diagnostics.Where(d => !ClassOneIds.Contains(d.Id, StringComparer.Ordinal)))
            {
                _output.WriteLine("  other: " + d.Id + " " + d.Location.GetLineSpan().Span);
            }
        }
    }
}
