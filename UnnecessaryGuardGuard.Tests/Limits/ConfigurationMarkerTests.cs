using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// Class 7 on the shape of UGG's own limits: the same bound is flagged when it is a literal (a constant of an unmarked type) and
    /// is not flagged when it is read from a property, whether the type is marked <c>[Configuration]</c> or not; and a read of a limit
    /// through a static <c>Current</c>, as <c>AnalysisLimits.Current.InputDepth</c> is read, is not flagged.
    /// </summary>
    public sealed class ConfigurationMarkerTests
    {
        private static async Task<List<Diagnostic>> LimitDiagnosticsAsync(string members) =>
            (await RunAsync(members).ConfigureAwait(true))
                .Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal))
                .ToList();

        private static async Task<List<string>> LimitFindingsAsync(string members) =>
            (await LimitDiagnosticsAsync(members).ConfigureAwait(true))
                .Select(d => d.Id + " " + d.GetMessage(CultureInfo.InvariantCulture))
                .ToList();

        private const string Fill = "private static readonly List<int> Sink = new List<int>();\n";

        [Fact]
        public async Task ALiteralBoundInAnUnmarkedTypeIsFlagged()
        {
            var found = await LimitFindingsAsync(Fill + """
                public sealed class Plain { public const int Cap = 100; }

                public void Run() { for (var i = 0; i < Plain.Cap; i++) { Sink.Add(i); } }
                """);

            Assert.Single(found);
            Assert.StartsWith("UGG7001 ", found[0], StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheSameBoundReadFromAPropertyOfAMarkedTypeIsNotFlagged()
        {
            var found = await LimitDiagnosticsAsync(Fill + """
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Marked { public int Cap { get; init; } = 100; }

                public void Run(Marked limits) { for (var i = 0; i < limits.Cap; i++) { Sink.Add(i); } }
                """);

            // A proven [Configuration] loop bound with no log or throw emits UGG7006 (Information) only; UGG7001..7004 stay empty at every severity.
            var hint = Assert.Single(found);
            Assert.Equal(DiagnosticIds.MissingLimitHalf, hint.Id);
            Assert.Equal(DiagnosticSeverity.Info, hint.Severity);
            Assert.Contains("Consider logging or throwing there.", hint.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheSameBoundReadFromAPropertyOfAnUnmarkedTypeIsNotFlaggedEitherSoTheMarkerIsNotWhatClearsIt()
        {
            var found = await LimitFindingsAsync(Fill + """
                public sealed class Unmarked { public int Cap { get; init; } = 100; }

                public void Run(Unmarked limits) { for (var i = 0; i < limits.Cap; i++) { Sink.Add(i); } }
                """);

            Assert.Empty(found);
        }

        [Fact]
        public async Task AReadOfALimitThroughAStaticCurrentIsNotFlagged()
        {
            var found = await LimitDiagnosticsAsync(Fill + """
                [UnnecessaryGuardGuard.Configuration]
                public sealed record Lim
                {
                    public int Steps { get; init; } = 5000;

                    public static Lim Defaults { get; } = new();

                    [ThreadStatic]
                    private static Lim? _current;

                    public static Lim Current => _current ?? Defaults;
                }

                public void Run() { for (var i = 0; i < Lim.Current.Steps; i++) { Sink.Add(i); } }
                """);

            // A proven [Configuration] loop bound with no log or throw emits UGG7006 (Information) only; UGG7001..7004 stay empty at every severity.
            var hint = Assert.Single(found);
            Assert.Equal(DiagnosticIds.MissingLimitHalf, hint.Id);
            Assert.Equal(DiagnosticSeverity.Info, hint.Severity);
            Assert.Contains("Consider logging or throwing there.", hint.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task ALiteralThatReplacesAConfiguredValueIsFlaggedWhetherOrNotTheTypeIsMarked()
        {
            var marked = await LimitFindingsAsync(Fill + """
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Marked { public int Cap { get; init; } = 100; }

                public void Run(Marked limits) { for (var i = 0; i < Math.Min(limits.Cap, 7); i++) { Sink.Add(i); } }
                """);
            var unmarked = await LimitFindingsAsync(Fill + """
                public sealed class Unmarked { public int Cap { get; init; } = 100; }

                public void Run(Unmarked limits) { for (var i = 0; i < Math.Min(limits.Cap, 7); i++) { Sink.Add(i); } }
                """);

            TestContext.Current.SendDiagnosticMessage("{0}", "marked: " + string.Join(" | ", marked) + "\nunmarked: " + string.Join(" | ", unmarked));
            Assert.Single(marked);
            Assert.Single(unmarked);
        }
    }
}
