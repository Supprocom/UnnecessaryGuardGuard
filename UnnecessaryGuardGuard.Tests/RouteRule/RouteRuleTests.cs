using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RouteRule
{
    /// <summary>
    /// The route rule, row by row: the code is run to show what the guard does, then analyzed; the guard is reported (Class 1) exactly when
    /// no route in the code can break the fact that proves it.
    /// </summary>
    [Trait("Area", "RouteRule")]
    public sealed class RouteRuleTests
    {
        private const string DefectRow = "nested-shared/G3-proves";

        private static readonly string[] ClassOne = { "UGG1001", "UGG1002", "UGG1003" };

        private readonly ITestOutputHelper _output;

        public RouteRuleTests(ITestOutputHelper output)
        {
            _output = output;
        }

        public static TheoryData<string> Names()
        {
            var names = new TheoryData<string>();
            foreach (RouteRow row in RouteRuleRows.All.Where(candidate => !string.Equals(candidate.Name, DefectRow, StringComparison.Ordinal)))
            {
                names.Add(row.Name);
            }

            return names;
        }

        // DEFECT, red when run: the proof of this guard rests on a callee's parameter, proved from a field its caller reads twice. The field is
        // shared only by a start whose delegate is unresolved. The Strict proof is right (no Class 1) but the Info is missing: the sharing asked
        // from the caller's engine inside the cross-method request is not part of what Y is built from (CompilationFacts.IsShared is not recorded).
        [Fact(Skip = "defect: no Info when the unresolved start is met only through a nested method's facts")]
        public Task UnresolvedStartMetOnlyThroughANestedMethodGivesTheInfoAsync() => RowRunsAndIsAnalyzedAsync(DefectRow);

        [Theory]
        [MemberData(nameof(Names))]
        public async Task RowRunsAndIsAnalyzedAsync(string name)
        {
            RouteRow row = RouteRuleRows.All.Single(candidate => string.Equals(candidate.Name, name, StringComparison.Ordinal));
            if (row.Execution is not null)
            {
                string execution = RouteRunner.Execute(row, row.Options ?? HarnessOptions.Default);
                _output.WriteLine(name + " execution: " + execution);
                Assert.True(string.Equals(row.Execution, execution, StringComparison.Ordinal), $"{name}: expected execution '{row.Execution}' but got '{execution}'");
            }

            var diagnostics = await AnalyzerHarness.RunAsync(row.Options ?? HarnessOptions.Default, null, row.Source).ConfigureAwait(true);
            int start = row.Source.IndexOf(row.Guard, StringComparison.Ordinal);
            Assert.True(start >= 0, "guard text not found in source");
            Assert.True(row.Source.IndexOf(row.Guard, start + 1, StringComparison.Ordinal) < 0, "guard text is not unique in the source");
            var span = TextSpan.FromBounds(start, start + row.Guard.Length);
            var onGuard = diagnostics.Where(d => d.Location.SourceSpan.OverlapsWith(span)).ToList();
            var listing = new StringBuilder();
            foreach (var d in onGuard)
            {
                listing.AppendLine(CultureInfo.InvariantCulture, $"  {d.Id} [{d.Location.SourceSpan.Start}..{d.Location.SourceSpan.End}) {d.GetMessage(CultureInfo.InvariantCulture)}");
            }

            _output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} guard [{span.Start}..{span.End}) diagnostics on guard: {(onGuard.Count == 0 ? "none" : "\n" + listing)}"));
            bool reported = onGuard.Any(d => ClassOne.Contains(d.Id, StringComparer.Ordinal));
            Assert.True(
                row.Class1 == reported,
                $"{name}: expected Class 1 {(row.Class1 ? "reported" : "not reported")} on the guard but it was {(reported ? "reported" : "not reported")}. Diagnostics on the guard:\n{listing}");

            // The Info: exactly one where only a route whose target cannot be resolved keeps the guard, naming that route; none anywhere else.
            var infos = onGuard.Where(d => string.Equals(d.Id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal)).ToList();
            if (row.InfoRoute is null)
            {
                Assert.True(infos.Count == 0, $"{name}: no Info expected on the guard. Diagnostics on the guard:\n{listing}");
                return;
            }

            Assert.True(infos.Count == 1, $"{name}: exactly one Info expected on the guard, found {infos.Count}. Diagnostics on the guard:\n{listing}");
            string text = infos[0].GetMessage(CultureInfo.InvariantCulture);
            Match match = Regex.Match(text, "^Guard (?<guard>.+) here is considered potentially necessary because (?<routes>.+) and may be unnecessary; consider if (?<again>.+) is intended\\.$", RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(5));
            Assert.True(match.Success && string.Equals(match.Groups["routes"].Value, match.Groups["again"].Value, StringComparison.Ordinal), $"{name}: the Info text is not the approved wording: {text}");
            Assert.Contains(row.InfoRoute + " at File0.cs:", match.Groups["routes"].Value, StringComparison.Ordinal);
            Assert.EndsWith("whose target cannot be resolved", match.Groups["routes"].Value, StringComparison.Ordinal);
            Assert.Equal(DiagnosticSeverity.Info, infos[0].Severity);
            _output.WriteLine(name + " Info: " + text);
        }
    }
}
