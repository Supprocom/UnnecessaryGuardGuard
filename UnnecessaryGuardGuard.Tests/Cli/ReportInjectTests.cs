using System;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    public sealed class ReportInjectTests
    {
        private static string[] Args(params string[] arguments) => arguments;

        [Fact]
        public void ReportAcceptsInjectAfterThePath()
        {
            var parsed = CommandLine.Parse(Args("report", "My.slnx", "--inject"));

            Assert.NotNull(parsed);
            Assert.Equal(CommandKind.Report, parsed.Kind);
            Assert.Equal("My.slnx", parsed.Path);
            Assert.True(parsed.Inject);
        }

        [Theory]
        [InlineData("prove", "My.slnx", "--inject")]
        [InlineData("report", "My.slnx", "--other")]
        [InlineData("report", " ", "--inject")]
        public void InjectIsOnlyForReport(params string[] arguments) => Assert.Null(CommandLine.Parse(arguments));

        [Fact]
        public void PlainReportIsNotInjected()
        {
            Assert.False(CommandLine.Parse(Args("report", "My.slnx"))!.Inject);
        }

        [Fact]
        public void InjectedTargetsAddTheAnalyzerAndImportUggsTargets()
        {
            var targets = ReportCommand.ReportTargets("/tmp/work", "/tool/UnnecessaryGuardGuard.dll", "/tool/inject/UnnecessaryGuardGuard.targets");

            Assert.Contains("<Analyzer Include=\"/tool/UnnecessaryGuardGuard.dll\" />", targets, StringComparison.Ordinal);
            Assert.Contains("<Import Project=\"/tool/inject/UnnecessaryGuardGuard.targets\" />", targets, StringComparison.Ordinal);
            Assert.Contains("<UnnecessaryGuardGuardNarrowingLocked>true</UnnecessaryGuardGuardNarrowingLocked>", targets, StringComparison.Ordinal);
            Assert.Contains("UnnecessaryGuardGuardForceInjectedLock", targets, StringComparison.Ordinal);
            Assert.Contains("<ErrorLog>", targets, StringComparison.Ordinal);
        }

        [Fact]
        public void WorkspaceInjectTargetsSetNarrowingLockedTrue()
        {
            var targets = WorkspaceReport.InjectTargetsXml("/tool/UnnecessaryGuardGuard.dll", "/tool/inject/UnnecessaryGuardGuard.targets");

            Assert.Contains("<Analyzer Include=\"/tool/UnnecessaryGuardGuard.dll\" />", targets, StringComparison.Ordinal);
            Assert.Contains("<UnnecessaryGuardGuardNarrowingLocked>true</UnnecessaryGuardGuardNarrowingLocked>", targets, StringComparison.Ordinal);
            Assert.Contains("UnnecessaryGuardGuardForceInjectedLock", targets, StringComparison.Ordinal);
        }

        [Fact]
        public void PlainTargetsDoNotInject()
        {
            var targets = ReportCommand.ReportTargets("/tmp/work");

            Assert.DoesNotContain("<Analyzer", targets, StringComparison.Ordinal);
            Assert.DoesNotContain("<Import", targets, StringComparison.Ordinal);
            Assert.DoesNotContain("UnnecessaryGuardGuardNarrowingLocked", targets, StringComparison.Ordinal);
        }
    }
}
