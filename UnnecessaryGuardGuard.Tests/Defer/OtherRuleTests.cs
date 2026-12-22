using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Defer
{
    /// <summary>The table of other analyzers' rules, held against the real analyzers and against UGG.</summary>
    public sealed class OtherRuleTests
    {
        private const string ArgumentCheck = "if (name == null) { return 0; }";

        private const string Thrown = "throw new System.ArgumentOutOfRangeException(nameof(x));";

        private const string Argument = "#nullable enable\npublic class C\n{\n    public int M(string name)\n    {\n        " + ArgumentCheck + "\n        return name.Length;\n    }\n}\n"
            + "internal static class Caller { internal static int Use() => new C().M(\"a\"); }\n";

        private const string ArgumentGone = "#nullable enable\npublic class C\n{\n    public int M(string name)\n    {\n        return name.Length;\n    }\n}\n"
            + "internal static class Caller { internal static int Use() => new C().M(\"a\"); }\n";

        private const string Head = "#nullable enable\ninternal static class C\n{\n    private static int M(int x)\n    {\n";

        private const string Tail = "\n    }\n\n    internal static int Use() => M(1) + M(2);\n}\n";

        private const string Default = Head + "switch (x)\n{\ncase 1: return 1;\ncase 2: return 2;\ndefault: " + Thrown + "\n}" + Tail;

        private const string DefaultGone = Head + "switch (x)\n{\ncase 1: return 1;\ncase 2: return 2;\n}\nreturn 0;" + Tail;

        private const string Else = Head + "if (x == 1) { return 1; }\nelse if (x == 2) { return 2; }\nelse { " + Thrown + " }" + Tail;

        private const string ElseGone = Head + "if (x == 1) { return 1; }\nelse if (x == 2) { return 2; }\nreturn 0;" + Tail;

        private const string Enums = "#nullable enable\ninternal enum E { A, B }\ninternal enum F { A, B, C }\ninternal static class C\n{\n";

        private const string EnumUse = "\n    internal static int Use() => M(E.A) + M(E.B) + N(F.A) + N(F.B);\n}\n";

        private const string Discard = "_ => throw new System.ArgumentOutOfRangeException(nameof(e)),";

        private const string AllNamed = "private static int M(E e) => e switch { E.A => 1, E.B => 2, " + Discard + " };\n";

        private const string NotAllNamed = "private static int N(F e) => e switch { F.A => 1, F.B => 2, " + Discard + " };\n";

        private const string Unused = "private static int N(F f) => 0;\n";

        private const string UnusedM = "private static int M(E e) => 0;\n";

        // With the code, without it, and the rules of all the loaded analyzers that report only without it.
        public static readonly TheoryData<string, string, string> Demanding = new()
        {
            { Argument, ArgumentGone, "CA1062,S3900" },
            { Default, DefaultGone, "IDE0010,S131" },
            { Else, ElseGone, "S126" },
            { Enums + AllNamed + Unused + EnumUse, Enums + AllNamed.Replace(Discard, string.Empty, StringComparison.Ordinal) + Unused + EnumUse, "IDE0072" },
        };

        [Theory]
        [MemberData(nameof(Demanding))]
        public async Task OnlyTheseRealRulesDemandTheCodeAsync(string with, string without, string expected)
        {
            var before = await CountsAsync(with).ConfigureAwait(false);
            var after = await CountsAsync(without).ConfigureAwait(false);
            var demanding = after.Where(pair => pair.Value > before.GetValueOrDefault(pair.Key)).Select(pair => pair.Key).Order(StringComparer.Ordinal);

            Assert.Equal(expected, string.Join(',', demanding));
        }

        // Sonar marks the rules of Sonar way enabled by default; S1871 is one of them.
        [Theory]
        [InlineData("S1871", "Major Code Smell", true, DiagnosticSeverity.Warning)]
        [InlineData("S3900", "Major Code Smell", false, DiagnosticSeverity.Warning)]
        [InlineData("S131", "Critical Code Smell", false, DiagnosticSeverity.Warning)]
        [InlineData("S126", "Critical Code Smell", false, DiagnosticSeverity.Warning)]
        [InlineData("IDE0010", "Style", true, DiagnosticSeverity.Hidden)]
        [InlineData("CA1062", "Design", false, DiagnosticSeverity.Warning)]
        public void TheTableHasTheRealDefaults(string id, string category, bool enabled, DiagnosticSeverity severity)
        {
            var descriptor = RealAnalyzers.Descriptors(id).First();

            Assert.Equal((category, enabled, severity), (descriptor.Category, descriptor.IsEnabledByDefault, descriptor.DefaultSeverity));
        }

        [Theory]
        [InlineData(Argument, ArgumentCheck, "S3900", "SonarAnalyzer.CSharp")]
        [InlineData(Default, Thrown, "IDE0010", "Microsoft.CodeAnalysis.CSharp.CodeStyle")]
        [InlineData(Default, Thrown, "S131", "SonarAnalyzer.CSharp")]
        [InlineData(Else, Thrown, "S126", "SonarAnalyzer.CSharp")]
        public async Task UggDefersToTheRuleOnlyWhereItIsOnAndLoadedAsync(string source, string code, string rule, string assembly)
        {
            var on = "dotnet_diagnostic." + rule + ".severity = warning\n";
            var loaded = "build_property.UnnecessaryGuardGuardAnalyzers = " + assembly + "\n";

            Assert.False(await CallsItUnnecessaryAsync(source, code, on + loaded).ConfigureAwait(false));
            Assert.True(await CallsItUnnecessaryAsync(source, code, loaded).ConfigureAwait(false));
            Assert.True(await CallsItUnnecessaryAsync(source, code, on).ConfigureAwait(false));
        }

        // The compiler demands the last arm of a switch expression, and UGG says nothing against it.
        [Theory]
        [InlineData(AllNamed + Unused, Discard, "CS8524")]
        [InlineData(UnusedM + NotAllNamed, Discard, "CS8509")]
        [InlineData("private static int M(E e) => e switch { E.A => 1, E.B => 2, };\n" + Unused, "E.B => 2,", "CS8509")]
        public async Task UggReportsNothingOnTheArmTheCompilerDemandsAsync(string members, string arm, string id)
        {
            var source = Enums + members + EnumUse;
            var without = source.Replace(arm, string.Empty, StringComparison.Ordinal);

            Assert.DoesNotContain(CompilerIds(source), found => string.Equals(found, id, StringComparison.Ordinal));
            Assert.Contains(id, CompilerIds(without));
            Assert.False(await CallsItUnnecessaryAsync(source, arm, string.Empty).ConfigureAwait(false));
        }

        private static IEnumerable<string> CompilerIds(string source) =>
            AnalyzerHarness.Compile(HarnessOptions.Default, source).GetDiagnostics(TestContext.Current.CancellationToken).Select(found => found.Id);

        private static async Task<bool> CallsItUnnecessaryAsync(string source, string code, string config)
        {
            var span = new TextSpan(source.IndexOf(code, StringComparison.Ordinal), code.Length);
            var found = await AnalyzerHarness.RunAsync(HarnessOptions.Default with { AnalyzerConfig = config }, null, source).ConfigureAwait(false);
            return found.Any(d => d.Id is ['U', 'G', 'G', '1' or '2', ..] && d.Location.SourceSpan.IntersectsWith(span));
        }

        // Every rule of every loaded analyzer switched on, and how often each reports.
        private static async Task<Dictionary<string, int>> CountsAsync(string source)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var all = RealAnalyzers.All;
            var on = all.SelectMany(analyzer => analyzer.SupportedDiagnostics).Select(descriptor => descriptor.Id).Distinct(StringComparer.Ordinal)
                .Select(id => KeyValuePair.Create(id, ReportDiagnostic.Warn));
            var options = compilation.Options.WithSpecificDiagnosticOptions(on);
            var found = await compilation.WithOptions(options)
                .WithAnalyzers(all, new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty))
                .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
            Assert.DoesNotContain(found, diagnostic => diagnostic.Id is "AD0001" or "AD0002");
            return found.GroupBy(diagnostic => diagnostic.Id, StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
        }
    }
}
