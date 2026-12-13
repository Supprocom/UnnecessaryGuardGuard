using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// The reason a Class 1 message names must be the fact that proves the part. Here the proof of both parts is that the property
    /// <c>c.G</c> is -1 (every constructor leaves -1 in it), not that <c>c</c> is not null.
    /// </summary>
    public sealed class ReasonTextTests
    {
        private const string Source = "using System;\n"
            + "public static class H { public static int Mix(int x) => x < 0 ? 0 : x; }\n"
            + "public sealed class Chain\n{\n    public readonly int F;\n    public int G { get; }\n\n"
            + "    public Chain(int a, int b) { F = H.Mix(a); G = b; }\n\n    public Chain(int a) : this(a, -1) { }\n}\n\n"
            + "public static class Probe\n{\n"
            + "    public static void A(int a)\n    {\n        var c = new Chain(a);\n        if (c.G > 3) throw new InvalidOperationException();\n    }\n\n"
            + "    public static void B(int a)\n    {\n        var c = new Chain(a);\n        if (c.G < -1) throw new InvalidOperationException();\n    }\n}\n";

        [Fact]
        public async Task TheReasonOfAPartThatReadsAPropertyNamesThePropertyAndItsValueAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Source).ConfigureAwait(true);
            List<Diagnostic> reports = diagnostics.Where(d => d.Id is "UGG1001").ToList();

            Assert.Equal(2, reports.Count);
            foreach (Diagnostic report in reports)
            {
                string message = report.GetMessage(CultureInfo.InvariantCulture);
                Assert.Contains("c.G is -1", message, StringComparison.Ordinal);
                Assert.DoesNotContain("c is not null", message, StringComparison.Ordinal);
            }
        }
    }
}
