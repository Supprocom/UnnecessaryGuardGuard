using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    public sealed class CommandLineTests
    {
        private static readonly string[] ExpectedSitesCalls = { "sites My.slnx ", "sites My.slnx old.txt" };
        [Theory]
        [InlineData("report", "Report")]
        [InlineData("prove", "Prove")]
        public void KnownCommandWithOnePathParses(string name, string expected)
        {
            var parsed = CommandLine.Parse(A(name, "My.slnx"));
            Assert.NotNull(parsed);
            Assert.Equal(expected, parsed.Kind.ToString());
            Assert.Equal("My.slnx", parsed.Path);
        }

        [Fact]
        public void NoArgumentsDoNotParse() => Assert.Null(CommandLine.Parse(System.Array.Empty<string>()));

        [Fact]
        public void UnknownCommandDoesNotParse() => Assert.Null(CommandLine.Parse(A("build", "x.slnx")));

        [Fact]
        public void MissingPathDoesNotParse() => Assert.Null(CommandLine.Parse(A("report")));

        [Fact]
        public void BlankPathDoesNotParse() => Assert.Null(CommandLine.Parse(A("report", " ")));

        [Fact]
        public void ExtraArgumentDoesNotParse() => Assert.Null(CommandLine.Parse(A("report", "a.slnx", "b.slnx")));

        [Fact]
        public async Task UsageErrorPrintsTheUsageAndExitsWithTwoAsync()
        {
            var services = new FakeServices();
            using var output = new StringWriter();
            using var error = new StringWriter();
            var code = await CommandLine.RunAsync(A("nonsense"), output, error, services, CancellationToken.None).ConfigureAwait(true);
            Assert.Equal(2, code);
            Assert.Contains("usage:", error.ToString(), System.StringComparison.Ordinal);
            Assert.Empty(services.Calls);
        }

        [Fact]
        public async Task ReportIsDispatchedWithItsPathAndExitCodeAsync()
        {
            var services = new FakeServices { ReportCode = 0 };
            using var output = new StringWriter();
            using var error = new StringWriter();
            var code = await CommandLine.RunAsync(A("report", "My.slnx"), output, error, services, CancellationToken.None).ConfigureAwait(true);
            Assert.Equal(0, code);
            Assert.Equal("report My.slnx", Assert.Single(services.Calls));
        }

        [Fact]
        public async Task SitesAreDispatchedWithTheEarlierListingAsync()
        {
            var services = new FakeServices();
            using var output = new StringWriter();
            using var error = new StringWriter();
            await CommandLine.RunAsync(A("report", "My.slnx", "--sites"), output, error, services, CancellationToken.None).ConfigureAwait(true);
            await CommandLine.RunAsync(A("report", "My.slnx", "--sites", "--diff", "old.txt"), output, error, services, CancellationToken.None).ConfigureAwait(true);
            Assert.Equal(ExpectedSitesCalls, services.Calls, System.StringComparer.Ordinal);
        }

        [Theory]
        [InlineData("report", "My.slnx", "--sites", "--diff")]
        [InlineData("report", "My.slnx", "--sites", "--other", "x")]
        [InlineData("report", "My.slnx", "--sites", "--diff", " ")]
        [InlineData("prove", "My.slnx", "--sites")]
        public void SitesAreOnlyForReportWithAnOptionalEarlierListing(params string[] arguments) => Assert.Null(CommandLine.Parse(arguments));

        [Fact]
        public void BaselineIsNoLongerACommand() => Assert.Null(CommandLine.Parse(A("baseline", "App.csproj")));

        [Fact]
        public async Task ProveIsDispatchedWithItsPathAsync()
        {
            var services = new FakeServices { ProveCode = 1 };
            using var output = new StringWriter();
            using var error = new StringWriter();
            var code = await CommandLine.RunAsync(A("prove", "My.slnx"), output, error, services, CancellationToken.None).ConfigureAwait(true);
            Assert.Equal(1, code);
            Assert.Equal("prove My.slnx ", Assert.Single(services.Calls));
        }

        [Fact]
        public async Task ProveWithDeleteGlobPassesTheGlobOnAsync()
        {
            var services = new FakeServices();
            using var output = new StringWriter();
            using var error = new StringWriter();
            var code = await CommandLine.RunAsync(A("prove", "My.slnx", "--delete", "Core.*"), output, error, services, CancellationToken.None).ConfigureAwait(true);
            Assert.Equal(0, code);
            Assert.Equal("prove My.slnx Core.*", Assert.Single(services.Calls));
        }

        [Theory]
        [InlineData("report", "My.slnx", "--delete", "x")]
        [InlineData("prove", "My.slnx", "--delete")]
        [InlineData("prove", "My.slnx", "--other", "x")]
        [InlineData("prove", "My.slnx", "--delete", " ")]
        public void DeleteIsOnlyForProveWithAGlob(params string[] arguments) => Assert.Null(CommandLine.Parse(arguments));

        private static string[] A(params string[] arguments) => arguments;

        private sealed class FakeServices : IToolServices
        {
            public List<string> Calls { get; } = new();

            public int ReportCode { get; init; }

            public int ProveCode { get; init; }

            public Task<int> ReportAsync(string path, bool inject, TextWriter output, TextWriter error, CancellationToken cancellationToken)
            {
                Calls.Add("report " + path + (inject ? " inject" : string.Empty));
                return Task.FromResult(ReportCode);
            }

            public Task<int> SitesAsync(string path, string? diffPath, TextWriter output, TextWriter error, CancellationToken cancellationToken)
            {
                Calls.Add("sites " + path + " " + diffPath);
                return Task.FromResult(ReportCode);
            }

            public Task<int> ProveAsync(string path, string? deleteGlob, IReadOnlyDictionary<string, string>? settings, TextWriter output, TextWriter error, CancellationToken cancellationToken)
            {
                Calls.Add("prove " + path + " " + deleteGlob);
                return Task.FromResult(ProveCode);
            }
        }
    }
}
