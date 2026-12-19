using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    /// <summary>A SARIF file the build left empty (the compile died while writing it) is refused with its name and the build's exit code, not a JSON exception.</summary>
    public sealed class EmptySarifTests
    {
        [Theory]
        [InlineData("")]
        [InlineData("  \n\t ")]
        public async Task AnEmptySarifFileIsRefusedWithItsNameAndTheExitCodeAsync(string content)
        {
            var directory = Directory.CreateTempSubdirectory("ugg-empty-sarif-");
            try
            {
                var good = Path.Combine(directory.FullName, "A@net10.0.sarif");
                var empty = Path.Combine(directory.FullName, "B@net10.0.sarif");
                await File.WriteAllTextAsync(good, "{\"runs\":[]}", TestContext.Current.CancellationToken).ConfigureAwait(true);
                await File.WriteAllTextAsync(empty, content, TestContext.Current.CancellationToken).ConfigureAwait(true);
                using var error = new StringWriter(CultureInfo.InvariantCulture);

                var refused = await ReportCommand.RefuseOnEmptySarifAsync(new[] { good, empty }, 137, "/work/build.log", error, TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.Equal(CommandLine.Findings, refused);
                var text = error.ToString();
                Assert.Contains(empty, text, StringComparison.Ordinal);
                Assert.Contains("exit code 137", text, StringComparison.Ordinal);
                Assert.Contains("/work/build.log", text, StringComparison.Ordinal);
                Assert.DoesNotContain(good, text, StringComparison.Ordinal);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Theory]
        [InlineData(1, "the build failed (exit code 1) and left the SARIF file")]
        [InlineData(0, "is empty although the build (exit code 0) did not fail")]
        public async Task AFailedBuildIsRefusedAsAFailedBuildAndASuccessfulOneAsAnEmptyFileAsync(int exitCode, string expected)
        {
            var directory = Directory.CreateTempSubdirectory("ugg-empty-sarif-");
            try
            {
                var empty = Path.Combine(directory.FullName, "B@net10.0.sarif");
                await File.WriteAllTextAsync(empty, string.Empty, TestContext.Current.CancellationToken).ConfigureAwait(true);
                using var error = new StringWriter(CultureInfo.InvariantCulture);

                var refused = await ReportCommand.RefuseOnEmptySarifAsync(new[] { empty }, exitCode, "/work/build.log", error, TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.Equal(CommandLine.Findings, refused);
                var text = error.ToString();
                Assert.Contains(expected, text, StringComparison.Ordinal);
                Assert.Contains(empty, text, StringComparison.Ordinal);
                Assert.Contains("/work/build.log", text, StringComparison.Ordinal);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public async Task FilesWithContentAreNotRefusedAsync()
        {
            var directory = Directory.CreateTempSubdirectory("ugg-empty-sarif-");
            try
            {
                var good = Path.Combine(directory.FullName, "A@net10.0.sarif");
                await File.WriteAllTextAsync(good, "{\"runs\":[]}", TestContext.Current.CancellationToken).ConfigureAwait(true);
                using var error = new StringWriter(CultureInfo.InvariantCulture);

                Assert.Null(await ReportCommand.RefuseOnEmptySarifAsync(new[] { good }, 0, "/work/build.log", error, TestContext.Current.CancellationToken).ConfigureAwait(true));
                Assert.Equal(string.Empty, error.ToString());
                Assert.Null(await ReportCommand.RefuseOnEmptySarifAsync(Array.Empty<string>(), 1, "/work/build.log", error, TestContext.Current.CancellationToken).ConfigureAwait(true));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public async Task TheOldReadOfAnEmptyFileThrewAJsonExceptionAsync()
        {
            var directory = Directory.CreateTempSubdirectory("ugg-empty-sarif-");
            try
            {
                var empty = Path.Combine(directory.FullName, "B@net10.0.sarif");
                await File.WriteAllTextAsync(empty, string.Empty, TestContext.Current.CancellationToken).ConfigureAwait(true);

                await Assert.ThrowsAnyAsync<System.Text.Json.JsonException>(() => ReportCommand.ReadSarifFindingsAsync(new[] { empty }, TestContext.Current.CancellationToken)).ConfigureAwait(true);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }
    }
}
