using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Limits;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Measurement only (G6): prints results and asserts nothing.</summary>
    [Trait("Area", "CapAudit")]
    public sealed class CapAuditG6Tests
    {
        [Theory]
        [InlineData(8)]
        [InlineData(9)]
        [InlineData(10)]
        public async Task LiteralPassedThroughACallerChainToABoundAsync(int methods)
        {
            var members = new StringBuilder();
            members.Append("private const int Cap = 100;\n");
            members.Append("private static readonly List<int> Sink = new List<int>();\n");
            members.Append("public void Run() { M1(Cap); }\n");
            for (int i = 1; i < methods; i++)
            {
                members.Append(CultureInfo.InvariantCulture, $"private void M{i}(int x) {{ M{i + 1}(x); }}\n");
            }

            members.Append(CultureInfo.InvariantCulture, $"private void M{methods}(int x) {{ for (int i = 0; i < x; i++) {{ Sink.Add(i); }} }}\n");
            string source = LimitsTestSupport.Wrap(members.ToString());
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            var text = new StringBuilder();
            text.Append(CultureInfo.InvariantCulture, $"=== G6a chain of {methods} methods (Run -> M1(Cap) ... M{methods} has the bound): {all.Count(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal))} UGG7xxx diagnostic(s)\n");
            foreach (var d in all.Where(d => !string.Equals(d.Id, "UGG0001", StringComparison.Ordinal)).OrderBy(d => d.Location.SourceSpan.Start))
            {
                var span = d.Location.SourceSpan;
                text.Append(CultureInfo.InvariantCulture, $"DIAG {d.Id} {d.Severity} line {d.Location.GetLineSpan().StartLinePosition.Line + 1} at '{source.AsSpan(span.Start, span.Length).ToString()}': {d.GetMessage(CultureInfo.InvariantCulture)}\n");
            }

            Print(text.ToString());
        }

        private static void Print(string text)
        {
            TestContext.Current.SendDiagnosticMessage("{0}", text);
            TestContext.Current.TestOutputHelper?.WriteLine(text);
        }
    }
}
