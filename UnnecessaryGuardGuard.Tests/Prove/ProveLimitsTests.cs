using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    /// <summary>The limits of <c>ugg prove</c> are settings: raise-only, from the command line or the solution folder's .editorconfig, and printed.</summary>
    public sealed class ProveLimitsTests
    {
        private static readonly string[] Arguments = { "prove", "x.sln", "--timeout-factor", "8", "--max-selected-tests", "200", "--delete", "Lib*" };

        private static Dictionary<string, string> Setting(string key, string value) => new(StringComparer.Ordinal) { [key] = value };

        public static TheoryData<string> Keys()
        {
            var data = new TheoryData<string>();
            foreach (var key in ProveLimits.Keys)
            {
                data.Add(key.Key);
            }

            return data;
        }

        private static (ProveLimits Limits, string Description, List<string> Problems) Resolve(IReadOnlyDictionary<string, string>? commandLine, string? editorConfig = null)
        {
            var directory = Path.Combine(Path.GetTempPath(), "ugg-prove-limits-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                if (editorConfig is not null)
                {
                    File.WriteAllText(Path.Combine(directory, ".editorconfig"), editorConfig);
                }

                var problems = new List<string>();
                var (limits, description) = ProveLimits.Resolve(directory, commandLine, problems);
                return (limits, description, problems);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [Fact]
        public void TheDefaultsLoadAndAreAllPrintedWithTheirSource()
        {
            var (limits, description, problems) = Resolve(commandLine: null);

            Assert.Equal(ProveLimits.Defaults, limits);
            Assert.Empty(problems);
            foreach (var key in ProveLimits.Keys)
            {
                Assert.Contains(key.Name + " " + key.Get(ProveLimits.Defaults).ToString(CultureInfo.InvariantCulture) + " (default)", description, StringComparison.Ordinal);
            }
        }

        [Theory]
        [MemberData(nameof(Keys))]
        public void ARaisedValueLoadsFromTheCommandLineAndFromTheEditorConfig(string name)
        {
            var key = ProveLimits.Keys.Single(k => string.Equals(k.Key, name, StringComparison.Ordinal));
            var raised = key.Get(ProveLimits.Defaults) + 1;
            var text = raised.ToString(CultureInfo.InvariantCulture);

            var fromCommandLine = Resolve(Setting(name, text));
            var fromEditorConfig = Resolve(commandLine: null, "root = true\n[*]\n" + name + " = " + text + "\n");

            Assert.Equal(raised, key.Get(fromCommandLine.Limits));
            Assert.Contains("(command line)", fromCommandLine.Description, StringComparison.Ordinal);
            Assert.Equal(raised, key.Get(fromEditorConfig.Limits));
            Assert.Contains("(.editorconfig)", fromEditorConfig.Description, StringComparison.Ordinal);
            Assert.Empty(fromCommandLine.Problems);
            Assert.Empty(fromEditorConfig.Problems);
        }

        [Theory]
        [MemberData(nameof(Keys))]
        public void AValueBelowTheDefaultIsAnErrorNamingTheKeyAndTheDefaultIsKept(string name)
        {
            var key = ProveLimits.Keys.Single(k => string.Equals(k.Key, name, StringComparison.Ordinal));
            var shipped = key.Get(ProveLimits.Defaults);
            var (limits, _, problems) = Resolve(Setting(name, (shipped - 1).ToString(CultureInfo.InvariantCulture)));

            var problem = Assert.Single(problems);
            Assert.Contains("'" + name + "' = " + (shipped - 1).ToString(CultureInfo.InvariantCulture) + " is below ugg prove's default " + shipped.ToString(CultureInfo.InvariantCulture), problem, StringComparison.Ordinal);
            Assert.Equal(shipped, key.Get(limits));
        }

        [Fact]
        public void ANonIntegerIsAnError()
        {
            var (_, _, problems) = Resolve(Setting("ugg_prove_timeout_factor", "soon"));

            Assert.Contains("is not a non-negative integer", Assert.Single(problems), StringComparison.Ordinal);
        }

        [Fact]
        public void TheCommandLineOptionsAreParsedIntoTheirKeys()
        {
            var parsed = CommandLine.Parse(Arguments);

            Assert.NotNull(parsed);
            Assert.Equal("Lib*", parsed.DeleteGlob);
            Assert.Equal("8", parsed.ProveSettings?["ugg_prove_timeout_factor"]);
            Assert.Equal("200", parsed.ProveSettings?["ugg_prove_max_selected_tests"]);
        }

        [Theory]
        [InlineData("prove", "x.sln", "--timeout-factor")]
        [InlineData("prove", "x.sln", "--nonsense", "1")]
        public void AnOptionWithoutAValueOrAnUnknownOptionIsAUsageError(params string[] arguments) =>
            Assert.Null(CommandLine.Parse(arguments));

        [Theory]
        [InlineData("ugg_prove_timeout_factor", "line 3: 'ugg_prove_timeout_factor' is not 'key = value'.")]
        [InlineData("ugg_prove_nonsense = 3", "line 3: 'ugg_prove_nonsense' is not a setting of ugg prove (")]
        [InlineData("ugg_prove_timeout_factor =", "'ugg_prove_timeout_factor' = '' is not a non-negative integer")]
        [InlineData("ugg_prove_timeout_factor = fast", "'ugg_prove_timeout_factor' = 'fast' is not a non-negative integer")]
        [InlineData("ugg_prove_timeout_factor = -2", "'ugg_prove_timeout_factor' = '-2' is not a non-negative integer")]
        [InlineData("ugg_prove_timeout_factor = 4", "'ugg_prove_timeout_factor' = 4 is below ugg prove's default 5; a lower value would hide findings. Remove the setting or raise it.")]
        public async System.Threading.Tasks.Task AMalformedEditorConfigLineIsAPrintedProblemAndExitCode1Async(string line, string expected)
        {
            var directory = Path.Combine(Path.GetTempPath(), "ugg-prove-malformed-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                await File.WriteAllTextAsync(Path.Combine(directory, ".editorconfig"), "root = true\n[*]\n" + line + "\n", TestContext.Current.CancellationToken).ConfigureAwait(true);
                using var output = new StringWriter();

                var code = await ProveCommand.RunAsync(Path.Combine(directory, "x.slnx"), new ProveOptions(), output, null, null, TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.Equal(1, code);
                Assert.Contains(expected, output.ToString(), StringComparison.Ordinal);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [Fact]
        public async System.Threading.Tasks.Task AValueBelowTheDefaultOnTheCommandLineIsAPrintedProblemAndExitCode1Async()
        {
            var directory = Path.Combine(Path.GetTempPath(), "ugg-prove-cli-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                using var output = new StringWriter();

                var code = await ProveCommand.RunAsync(Path.Combine(directory, "x.slnx"), new ProveOptions(Settings: Setting("ugg_prove_max_selected_tests", "99")), output, null, null, TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.Equal(1, code);
                Assert.Contains("'ugg_prove_max_selected_tests' = 99 is below ugg prove's default 100", output.ToString(), StringComparison.Ordinal);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [Fact]
        public void AnUnknownBranchMakesTheExitCodeNonZeroAndAnUndefendedOneDoesToo()
        {
            var clean = new DeletionResult(2, 2, 0, 0, ImmutableArray<string>.Empty);
            var unknown = new DeletionResult(2, 1, 0, 2, ImmutableArray<string>.Empty, Unknown: 1, UnknownBranches: ImmutableArray.Create("Unknown (the test runs timed out, so the branch is neither defended nor undefended): Lib/Gate.cs:7 reject returns-failure"));
            var undefended = new DeletionResult(2, 1, 0, 0, ImmutableArray.Create("No test fails without this branch: Lib/Gate.cs:7 reject returns-failure"));

            Assert.Equal(0, ProveCommand.ExitCode(0, clean));
            Assert.Equal(1, ProveCommand.ExitCode(0, unknown));
            Assert.Equal(1, ProveCommand.ExitCode(0, undefended));
            Assert.Equal(1, ProveCommand.ExitCode(1, clean));
            Assert.Contains("1 unknown (timed out, no test went red)", unknown.Summary(), StringComparison.Ordinal);
        }
    }
}
