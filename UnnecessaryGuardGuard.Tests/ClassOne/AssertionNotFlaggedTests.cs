using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// Class 1 (UGG1001, UGG1002, UGG1003) must not report a throw of UnreachableException, in an if, a coalesce or a switch
    /// default arm, whether or not the facts prove the condition never true. Each case prints its full diagnostic list.
    /// </summary>
    [Trait("Area", "FloatAndAssertions")]
    public sealed class AssertionNotFlaggedTests
    {
        private static readonly string[] ClassOneIds = { "UGG1001", "UGG1002", "UGG1003" };

        private readonly ITestOutputHelper _output;

        public AssertionNotFlaggedTests(ITestOutputHelper output)
        {
            _output = output;
        }

        public static TheoryData<string, string> Cases => new()
        {
            { "if, condition not provable", "public void M(int x) { if (x > 5) throw new UnreachableException(); Use(); }" },
            { "if, condition contradicts a previous check", "public void M(int x) { if (x < 0) return; if (x < 0) throw new UnreachableException(); Use(); }" },
            { "if, condition contradicts a non-null parameter", "public void M(string s) { if (s == null) throw new UnreachableException(); Use(); }" },
            { "coalesce, nullable parameter", "public string M(string? s) => s ?? throw new UnreachableException();" },
            { "coalesce, non-null parameter", "public string M(string s) => s ?? throw new UnreachableException();" },
            { "switch statement default, int not covered", "public int M(int x) { switch (x) { case 1: return 1; default: throw new UnreachableException(); } }" },
            { "switch statement default, enum with all members handled", "public enum E { A, B }\npublic int M(E e) { switch (e) { case E.A: return 1; case E.B: return 2; default: throw new UnreachableException(); } }" },
            { "switch expression discard arm, int not covered", "public int M(int x) => x switch { 1 => 1, _ => throw new UnreachableException() };" },
            { "switch expression discard arm, enum with all members handled", "public enum E { A, B }\npublic int M(E e) => e switch { E.A => 1, E.B => 2, _ => throw new UnreachableException() };" },
            { "coalesce, value from new", "public string M() { var s = new string('a', 1); return s ?? throw new UnreachableException(); }" },
            { "coalesce, literal", "public string M() { string s = \"a\"; return s ?? throw new UnreachableException(); }" },
            { "switch statement default, value limited by an earlier check", "public int M(int x) { if (x < 1 || x > 2) return 0; switch (x) { case 1: return 1; case 2: return 2; default: throw new UnreachableException(); } }" },
            { "switch expression discard arm, value limited by an earlier check", "public int M(int x) { if (x < 1 || x > 2) return 0; return x switch { 1 => 1, 2 => 2, _ => throw new UnreachableException() }; }" },
            { "if, value from new", "public void M() { var o = new object(); if (o is null) throw new UnreachableException(); Use(); }" },
        };

        [Theory]
        [MemberData(nameof(Cases))]
        public async Task AnUnreachableAssertionIsNotReportedByClassOneAsync(string name, string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            _output.WriteLine("case: " + name);
            _output.WriteLine("diagnostics: " + diagnostics.Length.ToString(CultureInfo.InvariantCulture));
            foreach (var d in diagnostics)
            {
                _output.WriteLine("  " + d.Id + " " + d.Location.GetLineSpan().Span + " " + d.GetMessage(CultureInfo.InvariantCulture));
            }

            var classOne = diagnostics.Where(d => ClassOneIds.Contains(d.Id, StringComparer.Ordinal)).Select(d => d.Id + " " + d.GetMessage(CultureInfo.InvariantCulture)).ToList();
            Assert.True(classOne.Count == 0, "Class 1 reported on an assertion: " + string.Join(" | ", classOne));
        }

        /// <summary>
        /// The same cases with an ordinary exception in place of UnreachableException. It asserts nothing: it prints which cases
        /// Class 1 reports when the throw is not an assertion, so a pass above can be read against it.
        /// </summary>
        [Theory]
        [MemberData(nameof(Cases))]
        public async Task TheSameCaseWithAnOrdinaryExceptionIsPrintedAsync(string name, string members)
        {
            var ordinary = members.Replace("UnreachableException", "InvalidOperationException", StringComparison.Ordinal);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(ordinary)).ConfigureAwait(true);
            var classOne = diagnostics.Where(d => ClassOneIds.Contains(d.Id, StringComparer.Ordinal)).Select(d => d.Id + " " + d.GetMessage(CultureInfo.InvariantCulture)).ToList();
            _output.WriteLine("control: " + name + " | Class 1: " + (classOne.Count == 0 ? "none" : string.Join(" | ", classOne)));
            Assert.Contains("InvalidOperationException", ordinary, StringComparison.Ordinal);
        }
    }
}
