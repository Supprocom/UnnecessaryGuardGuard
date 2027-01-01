using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>The limits of the analyzer are settings: a project may raise one, never lower it (except the input depth), and every run says what was in force.</summary>
    public sealed class LimitSettingsTests
    {
        private sealed class MapOptions : AnalyzerConfigOptions
        {
            private readonly Dictionary<string, string> _values;

            public MapOptions(params (string Key, string Value)[] values) =>
                _values = values.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.OrdinalIgnoreCase);

            public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value) => _values.TryGetValue(key, out value);
        }

        public static TheoryData<string> Keys()
        {
            var data = new TheoryData<string>();
            foreach (var key in AnalysisLimits.Keys)
            {
                data.Add(key.Key);
            }

            return data;
        }

        public static TheoryData<string> KeysThatMustNotGoLower()
        {
            var data = new TheoryData<string>();
            foreach (var key in AnalysisLimits.Keys.Where(key => !key.MayGoLower))
            {
                data.Add(key.Key);
            }

            return data;
        }

        private static LimitKey KeyOf(string name) => AnalysisLimits.Keys.Single(key => string.Equals(key.Key, name, StringComparison.Ordinal));

        private static (AnalysisLimits Limits, List<LimitProblem> Problems, List<LimitSetting> Found) Read(AnalyzerConfigOptions options, AnalysisLimits? fallback = null, bool global = true)
        {
            var problems = new List<LimitProblem>();
            var found = new List<LimitSetting>();
            var limits = AnalysisLimits.Read(options, fallback ?? AnalysisLimits.Defaults, global, problems, found);
            return (limits, problems, found);
        }

        [Theory]
        [MemberData(nameof(Keys))]
        public void TheDefaultLoadsWhenNothingIsSet(string name)
        {
            var key = KeyOf(name);
            var (limits, problems, found) = Read(new MapOptions());

            Assert.Equal(key.Get(AnalysisLimits.Defaults), key.Get(limits));
            Assert.Empty(problems);
            Assert.Empty(found);
        }

        [Theory]
        [MemberData(nameof(Keys))]
        public void ARaisedValueLoadsAndIsRecordedWithItsSource(string name)
        {
            var key = KeyOf(name);
            var raised = key.Get(AnalysisLimits.Defaults) + 1;
            var (limits, problems, found) = Read(new MapOptions((name, raised.ToString(CultureInfo.InvariantCulture))));

            Assert.Equal(raised, key.Get(limits));
            Assert.Empty(problems);
            var setting = Assert.Single(found);
            Assert.Equal(name, setting.Key);
            Assert.Equal(raised, setting.Value);
            Assert.Equal("global options", setting.Source);
        }

        [Theory]
        [MemberData(nameof(KeysThatMustNotGoLower))]
        public void AValueBelowTheDefaultIsAnErrorNamingTheKeyAndTheDefaultIsKept(string name)
        {
            var key = KeyOf(name);
            var shipped = key.Get(AnalysisLimits.Defaults);
            var (limits, problems, found) = Read(new MapOptions((name, (shipped - 1).ToString(CultureInfo.InvariantCulture))));

            var problem = Assert.Single(problems);
            Assert.Equal(name, problem.Key);
            Assert.Contains("'" + name + "' = " + (shipped - 1).ToString(CultureInfo.InvariantCulture) + " is below UnnecessaryGuardGuard's default " + shipped.ToString(CultureInfo.InvariantCulture), problem.Message, StringComparison.Ordinal);
            Assert.Equal("'" + name + "' = " + (shipped - 1).ToString(CultureInfo.InvariantCulture) + " is below UnnecessaryGuardGuard's default " + shipped.ToString(CultureInfo.InvariantCulture) + "; a lower value would hide findings. Remove the setting or raise it.", problem.Message);
            Assert.Equal(shipped, key.Get(limits));
            Assert.Empty(found);
        }

        [Theory]
        [InlineData("0")]
        [InlineData("1")]
        [InlineData("3")]
        public void TheInputDepthMayGoLowerDownToZero(string value)
        {
            var (limits, problems, found) = Read(new MapOptions(("ugg_limit_input_depth", value)));

            Assert.Equal(int.Parse(value, CultureInfo.InvariantCulture), limits.InputDepth);
            Assert.Empty(problems);
            Assert.Single(found);
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("-1")]
        [InlineData("1.5")]
        [InlineData("")]
        public void AValueThatIsNoNonNegativeIntegerIsAnErrorAndTheDefaultIsKept(string value)
        {
            var (limits, problems, found) = Read(new MapOptions(("ugg_limit_class_one_steps", value)));

            var problem = Assert.Single(problems);
            Assert.Equal("'ugg_limit_class_one_steps' = '" + value + "' is not a non-negative integer; the default " + AnalysisLimits.Defaults.ClassOneSteps.ToString(CultureInfo.InvariantCulture) + " is used.", problem.Message);
            Assert.Equal(AnalysisLimits.Defaults.ClassOneSteps, limits.ClassOneSteps);
            Assert.Empty(found);
        }

        [Fact]
        public void TheOptionsOfATreeLeaveTheKeysOfTheCompilationToTheGlobalOptions()
        {
            var (limits, problems, found) = Read(new MapOptions(("ugg_limit_cross_method_steps", "99999"), ("ugg_limit_path_cap", "100")), global: false);

            Assert.Equal(AnalysisLimits.Defaults.CrossMethodSteps, limits.CrossMethodSteps);
            Assert.Equal(100, limits.PathCap);
            Assert.Empty(problems);
            Assert.Equal("tree options", Assert.Single(found).Source);
        }

        [Fact]
        public void ATreeValueEqualToTheCompilationsIsNoSettingOfTheTree()
        {
            var fallback = AnalysisLimits.Defaults with { PathCap = 100 };
            var (limits, problems, found) = Read(new MapOptions(("ugg_limit_path_cap", "100")), fallback, global: false);

            Assert.Equal(100, limits.PathCap);
            Assert.Empty(problems);
            Assert.Empty(found);
        }

        private static async Task<ImmutableDiagnostics> RunAsync(string? config, AnalysisLimits? testLimits = null, string source = "class C { }")
        {
            var options = new HarnessOptions { AnalyzerConfig = config };
            DiagnosticAnalyzer analyzer = testLimits is null ? new UggAnalyzer() : new UggAnalyzer(testLimits);
            var all = await AnalyzerHarness.RunAsync(options, analyzer, source).ConfigureAwait(true);
            return new ImmutableDiagnostics(all);
        }

        private sealed class ImmutableDiagnostics
        {
            public ImmutableDiagnostics(IEnumerable<Diagnostic> all) => All = all.ToList();

            public List<Diagnostic> All { get; }

            public string Summary => All.Single(d => string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
        }

        [Fact]
        public async Task AValueBelowTheDefaultIsUgg9007AtTheConfigurationAndTheDefaultStaysInForce()
        {
            var run = await RunAsync("ugg_limit_class_one_steps = 1");

            var error = Assert.Single(run.All, d => string.Equals(d.Id, "UGG9007", StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Warning, error.Severity);
            Assert.Contains("'ugg_limit_class_one_steps' = 1 is below UnnecessaryGuardGuard's default 5000", error.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
            Assert.Contains("class-one-steps 5000 (default)", run.Summary, StringComparison.Ordinal);
        }

        [Fact]
        public async Task AGarbageValueIsUgg9007AndTheDefaultIsUsed()
        {
            var run = await RunAsync("ugg_limit_path_cap = lots");

            var error = Assert.Single(run.All, d => string.Equals(d.Id, "UGG9007", StringComparison.Ordinal));
            Assert.Contains("is not a non-negative integer", error.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
            Assert.Contains("path-cap 64 (default)", run.Summary, StringComparison.Ordinal);
        }

        [Fact]
        public async Task ARaisedValueGivesNoErrorAndTheSummaryNamesItsSource()
        {
            var run = await RunAsync("ugg_limit_class_one_steps = 10000\nugg_limit_input_depth = 2");

            Assert.DoesNotContain(run.All, d => string.Equals(d.Id, "UGG9007", StringComparison.Ordinal));
            Assert.Contains("class-one-steps 10000 (global options)", run.Summary, StringComparison.Ordinal);
            Assert.Contains("input-depth 2 (global options)", run.Summary, StringComparison.Ordinal);
            Assert.Contains("path-cap 64 (default)", run.Summary, StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheSummaryPrintsEveryResolvedValueWithItsSource()
        {
            var run = await RunAsync(config: null);

            Assert.Contains("limits: ", run.Summary, StringComparison.Ordinal);
            foreach (var key in AnalysisLimits.Keys)
            {
                var expected = key.Name + " " + key.Get(AnalysisLimits.Defaults).ToString(CultureInfo.InvariantCulture) + " (default)";
                Assert.Contains(expected, run.Summary, StringComparison.Ordinal);
            }

            var raised = await RunAsync(string.Join("\n", AnalysisLimits.Keys.Select(key => key.Key + " = " + (key.Get(AnalysisLimits.Defaults) + 1).ToString(CultureInfo.InvariantCulture))));
            foreach (var key in AnalysisLimits.Keys)
            {
                var expected = key.Name + " " + (key.Get(AnalysisLimits.Defaults) + 1).ToString(CultureInfo.InvariantCulture) + " (global options)";
                Assert.Contains(expected, raised.Summary, StringComparison.Ordinal);
            }
        }

        private const string TwoGuards = """
            using System;
            class C
            {
                public void M(int x)
                {
                    if (x > 10) throw new ArgumentException("x");
                    if (x > 20) throw new ArgumentException("x");
                }
            }
            """;

        [Fact]
        public async Task TheClassOneBudgetTakesEffectAGuardNeedsItsStepsToBeProven()
        {
            var normal = await RunAsync(config: null, testLimits: null, TwoGuards);
            var starved = await RunAsync(config: null, AnalysisLimits.Defaults with { ClassOneSteps = 0 }, TwoGuards);
            var raised = await RunAsync("ugg_limit_class_one_steps = 10000", testLimits: null, TwoGuards);

            Assert.Contains(normal.All, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
            Assert.DoesNotContain(starved.All, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
            Assert.Contains("class-1 steps", starved.Summary, StringComparison.Ordinal);
            Assert.Contains(raised.All, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }

        private const string Loop = """
            class C
            {
                public int M(int n)
                {
                    if (n < 0) throw new System.ArgumentOutOfRangeException(nameof(n));
                    var sum = 0;
                    for (var i = 0; i < n; i++) { if (i % 2 == 0) { sum += i; } else { sum -= i; } }
                    return sum;
                }
            }
            """;

        [Fact]
        public async Task TheSolverStepsTakeEffectAMethodThatRunsOutOfThemIsCounted()
        {
            var normal = await RunAsync(config: null, testLimits: null, Loop);
            var starved = await RunAsync(config: null, AnalysisLimits.Defaults with { MinimumSteps = 1, StepsPerBlock = 0 }, Loop);

            Assert.DoesNotContain("non-convergence", normal.Summary, StringComparison.Ordinal);
            Assert.Contains("non-convergence", starved.Summary, StringComparison.Ordinal);
        }

        [Fact]
        public void TheSmallSetSizeTakesEffect()
        {
            var values = new long[] { 1, 2, 3, 4 };

            Assert.False(SmallSet.Of(values).IsTop);
            using (AnalysisLimits.Enter(AnalysisLimits.Defaults with { SmallSetSize = 3 }))
            {
                Assert.True(SmallSet.Of(values).IsTop);
            }
        }

        [Fact]
        public void TheDifferenceVariablesTakeEffect()
        {
            var normal = new DifferenceConstraints();
            normal.Add(1, 2, 3);
            normal.Add(3, 4, 3);
            Assert.False(normal.HasDroppedConstraints);

            using (AnalysisLimits.Enter(AnalysisLimits.Defaults with { DifferenceVariables = 2 }))
            {
                var small = new DifferenceConstraints();
                small.Add(1, 2, 3);
                small.Add(3, 4, 3);
                Assert.True(small.HasDroppedConstraints);
            }
        }

        [Fact]
        public void TheLimitsThatReplacedLiteralsDefaultToTheOldLiterals()
        {
            // Class 7 on UGG's own source: each depth was a literal in the code before it became a setting.
            Assert.Equal(8, AnalysisLimits.Defaults.HardcodedValueDepth);
            Assert.Equal(3, AnalysisLimits.Defaults.ThrowHelperDepth);
            Assert.Equal("ugg_limit_hardcoded_value_depth", AnalysisLimits.Keys[15].Key);
            Assert.Equal("ugg_limit_throw_helper_depth", AnalysisLimits.Keys[16].Key);
        }

        [Fact]
        public void TheSnippetLengthTakesEffect()
        {
            var node = Microsoft.CodeAnalysis.CSharp.SyntaxFactory.ParseExpression("abcdefghijklmnop");

            Assert.Equal("abcdefghijklmnop", SyntaxSnippet.Of(node));
            using (AnalysisLimits.Enter(AnalysisLimits.Defaults with { SnippetLength = 5 }))
            {
                Assert.Equal("abcde...", SyntaxSnippet.Of(node));
            }
        }

        [Theory]
        [InlineData(8, "UGG7001:Cap")]
        [InlineData(10, "UGG7001:Cap")]
        public async Task AConstantThroughAChainIsReportedAtItsDefinitionWhateverTheCrossMethodDepth(int methods, string expectedAtDefault)
        {
            var members = new System.Text.StringBuilder();
            members.Append("private const int Cap = 100;\nprivate static readonly List<int> Sink = new List<int>();\npublic void Run() { M1(Cap); }\n");
            for (var i = 1; i < methods; i++)
            {
                members.Append(CultureInfo.InvariantCulture, $"private void M{i}(int x) {{ M{i + 1}(x); }}\n");
            }

            members.Append(CultureInfo.InvariantCulture, $"private void M{methods}(int x) {{ for (int i = 0; i < x; i++) {{ Sink.Add(i); }} }}\n");
            var source = LimitsTestSupport.Wrap(members.ToString());

            async Task<string> FoundAsync(AnalysisLimits? limits)
            {
                DiagnosticAnalyzer analyzer = limits is null ? new UggAnalyzer() : new UggAnalyzer(limits);
                var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, analyzer, source).ConfigureAwait(true);
                var one = Assert.Single(all, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
                var text = one.Location.SourceTree is { } tree ? (await tree.GetTextAsync(TestContext.Current.CancellationToken).ConfigureAwait(true)).ToString(one.Location.SourceSpan) : string.Empty;
                return one.Id + ":" + text;
            }

            Assert.Equal(expectedAtDefault, await FoundAsync(limits: null));
            Assert.Equal("UGG7001:Cap", await FoundAsync(AnalysisLimits.Defaults with { CrossMethodDepth = 1 }));
        }

        [Theory]
        [InlineData(3, false)]
        [InlineData(10, true)]
        public async Task TheCrossMethodDepthTakesEffectForAChainWhoseTopIsAConfigurationRead(int methods, bool expectedInfoAtDefault)
        {
            var members = new System.Text.StringBuilder();
            // Each method does something with the value: one that only hands it on is no level.
            members.Append("private static readonly List<int> Sink = new List<int>();\npublic void Run(Settings s) { M1(s.Max); }\n");
            for (var i = 1; i < methods; i++)
            {
                members.Append(CultureInfo.InvariantCulture, $"private void M{i}(int x) {{ Sink.Add(x); M{i + 1}(x); }}\n");
            }

            members.Append(CultureInfo.InvariantCulture, $"private void M{methods}(int x) {{ for (int i = 0; i < x; i++) {{ Sink.Add(i); }} }}\n");
            var source = LimitsTestSupport.Wrap(members.ToString());

            async Task<int> InfosAsync(AnalysisLimits? limits)
            {
                DiagnosticAnalyzer analyzer = limits is null ? new UggAnalyzer() : new UggAnalyzer(limits);
                var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, analyzer, source).ConfigureAwait(true);
                return all.Count(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
            }

            Assert.Equal(expectedInfoAtDefault ? 1 : 0, await InfosAsync(limits: null));
            Assert.Equal(1, await InfosAsync(AnalysisLimits.Defaults with { CrossMethodDepth = 1 }));
        }
    }
}
