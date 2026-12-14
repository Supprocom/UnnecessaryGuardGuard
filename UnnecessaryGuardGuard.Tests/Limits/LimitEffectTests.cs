using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Tests.FactEngine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// A limit is read from its setting: on a fixture that reaches the limit at its default the result is cut, and it is whole when the
    /// setting is raised (through the same editorconfig key a project would use, or, for the engine's own limits, through the limits
    /// of the tree the engine runs with).
    /// </summary>
    public sealed class LimitEffectTests
    {
        private static Interval RangeOf(string members, AnalysisLimits limits)
        {
            using (AnalysisLimits.Enter(limits))
            {
                return FactProbe.Create(members).At(0).Range;
            }
        }

        [Fact]
        public void WidenAfterVisitsTakesEffectALoopCounterIsExactUntilTheLoopHeadIsWidened()
        {
            const string members = "static void M() { int i; for (i = 0; i < 10; i++) { } Probe(i); }";

            var atDefault = RangeOf(members, AnalysisLimits.Defaults);
            var raised = RangeOf(members, AnalysisLimits.Defaults with { WidenAfterVisits = 50 });

            Assert.True(atDefault.Equals(Interval.Range(10, int.MaxValue)) && raised.Equals(Interval.Point(10)), "MEASURED default " + atDefault + " raised " + raised);
        }

        [Fact]
        public void WidenEverywhereAfterVisitsTakesEffectAHundredIterationsAreExactOnlyWhenTheLimitIsRaised()
        {
            const string members = "static void M() { int i; for (i = 0; i < 100; i++) { } Probe(i); }";
            var loopHeadNeverWidens = AnalysisLimits.Defaults with { WidenAfterVisits = 1000 };

            var atDefault = RangeOf(members, loopHeadNeverWidens);
            var raised = RangeOf(members, loopHeadNeverWidens with { WidenEverywhereAfterVisits = 1000 });

            Assert.True(atDefault.Equals(Interval.Range(100, int.MaxValue)) && raised.Equals(Interval.Point(100)), "MEASURED default " + atDefault + " raised " + raised);
        }

        private static string RefineChain(int length)
        {
            var text = new StringBuilder("static void M(int x) { int a0 = x * 1;");
            for (var i = 1; i < length; i++)
            {
                text.Append(CultureInfo.InvariantCulture, $" int a{i} = a{i - 1} * 1;");
            }

            text.Append(CultureInfo.InvariantCulture, $" if (x > 5) {{ Probe(a{length - 1}); }} }}");
            return text.ToString();
        }

        [Fact]
        public void RefineStepsTakesEffectAChainOfDefinitionsLongerThanTheLimitIsRefinedOnlyWhenItIsRaised()
        {
            var members = RefineChain(40);

            var atDefault = RangeOf(members, AnalysisLimits.Defaults);
            var raised = RangeOf(members, AnalysisLimits.Defaults with { RefineSteps = 200 });

            Assert.Equal(Interval.Range(int.MinValue, int.MaxValue), atDefault);
            Assert.Equal(Interval.Range(6, int.MaxValue), raised);
        }

        [Fact]
        public void RefinementDepthTakesEffectConditionsAssumedInsideOneAnotherAreCutAtTheLimit()
        {
            const string members = "static void M(int x) { if (x >= 10) { Probe(((x > 5 ? 1 : 0) > 0 ? 1 : 0) > 0 ? 1 : 0); } }";

            var atDefault = RangeOf(members, AnalysisLimits.Defaults);
            var cut = RangeOf(members, AnalysisLimits.Defaults with { RefinementDepth = 1 });

            Assert.Equal(Interval.Point(1), atDefault);
            Assert.NotEqual(Interval.Point(1), cut);
        }

        private static async Task<List<Diagnostic>> RunAsync(string source, string? config = null)
        {
            var all = await AnalyzerHarness.RunAsync(new HarnessOptions { AnalyzerConfig = config }, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.ToList();
        }

        private static string SummaryOf(List<Diagnostic> all) =>
            all.Single(d => string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);

        private static string SwitchOfArms(int arms)
        {
            var text = new StringBuilder("using System;\nclass C\n{\n    public void M(int k)\n    {\n        var v = k switch\n        {\n");
            for (var i = 0; i < arms - 1; i++)
            {
                text.Append(CultureInfo.InvariantCulture, $"            {i} => {i},\n");
            }

            text.Append("            _ => 1000,\n        };\n        if (v == 0 && k != 0) throw new ArgumentException(\"x\");\n    }\n}\n");
            return text.ToString();
        }

        [Fact]
        public async Task PathCapTakesEffectASwitchOfMoreArmsThanTheCapIsNotFollowedUntilTheCapIsRaised()
        {
            var within = await RunAsync(SwitchOfArms(30));
            var beyond = await RunAsync(SwitchOfArms(65));
            var raised = await RunAsync(SwitchOfArms(65), "ugg_limit_path_cap = 100");

            Assert.Contains(within, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
            Assert.DoesNotContain(beyond, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
            Assert.Contains("path cap 1", SummaryOf(beyond), StringComparison.Ordinal);
            Assert.Contains(raised, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }

        private const string FiveValues = """
            using System;
            class C
            {
                public void M(int a, int b, int c, int d, int e)
                {
                    if (a < 0 || a > 10) throw new ArgumentException("a");
                    if (b < 0 || b > 10) throw new ArgumentException("b");
                    if (c < 0 || c > 10) throw new ArgumentException("c");
                    if (d < 0 || d > 10) throw new ArgumentException("d");
                    if (e < 0 || e > 10) throw new ArgumentException("e");
                    if (!(a >= 0 & b >= 0 & c >= 0 & d >= 0 & e >= 0)) throw new InvalidOperationException("all");
                }
            }
            """;

        [Fact]
        public async Task ValuesShownTakesEffectTheProofTextNamesMoreValuesWhenItIsRaised()
        {
            var atDefault = await RunAsync(FiveValues);
            var raised = await RunAsync(FiveValues, "ugg_limit_values_shown = 10");

            var shortText = Assert.Single(atDefault, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
            var longText = Assert.Single(raised, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);

            Assert.Equal(3, shortText.Split(';').Length - 1);
            Assert.Equal(4, longText.Split(';').Length - 1);
        }

        private static string ManyCallers(int methods, int callsPerMethod)
        {
            var text = new StringBuilder("using System;\nclass C\n{\n    private static int Take(int x) { if (x > 10) throw new ArgumentException(\"x\"); return x; }\n");
            for (var m = 0; m < methods; m++)
            {
                text.Append(CultureInfo.InvariantCulture, $"    private static void C{m}() {{");
                for (var c = 0; c < callsPerMethod; c++)
                {
                    text.Append(" Take(5);");
                }

                text.Append(" }\n");
            }

            text.Append("}\n");
            return text.ToString();
        }

        [Fact]
        public async Task CrossMethodStepsTakesEffectAQuestionThatNeedsMoreStepsThanTheBudgetIsCutUntilItIsRaised()
        {
            var source = ManyCallers(201, 100);

            var atDefault = await RunAsync(source);
            var raised = await RunAsync(source, "ugg_limit_cross_method_steps = 1000000");

            var measured = "MEASURED default: " + string.Join(" | ", atDefault.Where(d => d.Id.StartsWith("UGG1", StringComparison.Ordinal)).Select(d => d.Location.GetLineSpan().StartLinePosition.Line + " " + d.GetMessage(CultureInfo.InvariantCulture))) + " raised: " + string.Join(" | ", raised.Where(d => d.Id.StartsWith("UGG1", StringComparison.Ordinal)).Select(d => d.Location.GetLineSpan().StartLinePosition.Line + " " + d.GetMessage(CultureInfo.InvariantCulture)));
            Assert.False(atDefault.Any(d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal)), measured);
            Assert.Contains("cross-method", SummaryOf(atDefault), StringComparison.Ordinal);
            Assert.Contains(raised, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }
    }
}
