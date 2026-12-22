using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A call that leaves out an optional parameter holds no literal; a chosen default is reported once, at the parameter.</summary>
    public sealed class OmittedArgumentTests
    {
        private static readonly string[] TheChosenOnes =
        [
            "UGG7001 public static Task Chosen() => Task.Delay(TimeSpan.FromMilliseconds(20));",
            "UGG7002 public sealed record Count(int Rule, long Cycles = 0);",
        ];

        private static readonly string[] TheChosenDefault =
            ["UGG7002 public static Task Run(int timeoutMs = 5000) => Task.Delay(timeoutMs);"];

        private const string Head = "using System;\nusing System.Threading;\nusing System.Threading.Tasks;\n";

        private static async Task<string[]> FindingsAsync(string source)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), Head + source).ConfigureAwait(true);
            return all.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning)
                .Select(d => d.Id + " " + d.Location.SourceTree!.GetText().Lines[d.Location.GetLineSpan().StartLinePosition.Line].ToString().Trim())
                .ToArray();
        }

        [Fact]
        public async Task OnlyTheChosenWaitAndTheNumberDefaultAreReportedAsync()
        {
            const string Source = """
                public sealed record Span(int Rule, TimeSpan Duration = default);
                public sealed record Count(int Rule, long Cycles = 0);
                public static class Calls
                {
                    public static object Run(int rule, TimeSpan wait = default) => new Span(rule, wait);
                    public static object Listen(int rule, CancellationToken stop = default) => stop.IsCancellationRequested ? rule : -rule;
                    public static Span OmittedInConstructor(int rule) => new Span(rule);
                    public static Span PassedInConstructor(int rule, TimeSpan duration) => new Span(rule, duration);
                    public static Count OmittedNumber(int rule) => new Count(rule);
                    public static object OmittedInMethod(int rule) => Run(rule);
                    public static object OmittedToken(int rule) => Listen(rule);
                    public static Task Chosen() => Task.Delay(TimeSpan.FromMilliseconds(20));
                }
                """;
            var findings = await FindingsAsync(Source).ConfigureAwait(true);
            Assert.Equal(TheChosenOnes, findings.Order(StringComparer.Ordinal), StringComparer.Ordinal);
        }

        [Fact]
        public async Task AnOmittedDefaultWaitIsReportedNowhereAsync()
        {
            const string Source = """
                public static class Calls
                {
                    public static Task Run(TimeSpan wait = default) => Task.Delay(wait);
                    public static Task Omitted() => Run();
                }
                """;
            Assert.Empty(await FindingsAsync(Source).ConfigureAwait(true));
        }

        [Fact]
        public async Task AChosenDefaultWaitIsReportedOnceAtTheParameterAsync()
        {
            const string Source = """
                public static class Calls
                {
                    public static Task Run(int timeoutMs = 5000) => Task.Delay(timeoutMs);
                    public static Task First() => Run();
                    public static Task Second() => Run();
                }
                """;
            var findings = await FindingsAsync(Source).ConfigureAwait(true);
            Assert.Equal(TheChosenDefault, findings, StringComparer.Ordinal);
        }
    }
}
