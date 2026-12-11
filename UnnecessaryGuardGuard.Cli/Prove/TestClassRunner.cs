using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>Runs one test class of one test project with <c>dotnet test --no-build</c> and reads its TRX file (spec 10.4).</summary>
    internal sealed class TestClassRunner
    {
        private readonly IDotnetRunner _runner;
        private readonly string _copyRoot;
        private readonly string _configuration;

        public TestClassRunner(IDotnetRunner runner, string copyRoot, string configuration)
        {
            _runner = runner;
            _copyRoot = copyRoot;
            _configuration = configuration;
        }

        /// <summary>The TRX rows of the class, or null when no TRX file was written (a Microsoft.Testing.Platform project without a reporter).</summary>
        public async Task<ImmutableArray<TrxRow>?> RunAsync(
            string projectPathInCopy,
            TestPlatform platform,
            string className,
            int? switchOff,
            CancellationToken cancellationToken)
        {
            var results = Path.Combine(_copyRoot, ".ugg-results", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(results);
            var args = TestCommandLine.Build(platform, projectPathInCopy, className, _configuration, results, "ugg.trx", switchOff);
            await _runner.RunAsync(Path.GetFullPath(Path.Combine(projectPathInCopy, "..")), args, cancellationToken).ConfigureAwait(false);
            var trx = Directory.EnumerateFiles(results, "*.trx", SearchOption.AllDirectories).FirstOrDefault();
            if (trx is null)
            {
                return null;
            }

            var text = await File.ReadAllTextAsync(trx, cancellationToken).ConfigureAwait(false);
            return TrxParser.Parse(text);
        }

        /// <summary>The distinct classes of a set of tests, as (project, class) pairs.</summary>
        public static IReadOnlyList<(string Project, string ClassName)> Classes(IEnumerable<ResolvedTest> tests) =>
            tests.Select(t => (t.ProjectName, t.ClassName)).Distinct().ToList();
    }
}
