using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>
    /// <c>ugg prove</c> (spec 10.3): every named test passes with the guard and fails without it. Exit code 0 when every guard
    /// is proven, 1 otherwise.
    /// </summary>
    internal static class ProveCommand
    {
        public static Task<int> RunAsync(
            string solutionPath,
            ProveOptions options,
            TextWriter output,
            IDotnetRunner? runner = null,
            TextWriter? progress = null,
            CancellationToken cancellationToken = default) =>
            PrintingAProblemAsync(output, () => RunCoreAsync(solutionPath, options, output, runner, progress, cancellationToken));

        /// <summary>Runs <paramref name="run"/>; a file of the run that is not in its shape (a trace line that is not <c>N TAB test</c>) is printed with its file and line, and the exit code is 1.</summary>
        internal static async Task<int> PrintingAProblemAsync(TextWriter output, Func<Task<int>> run)
        {
            try
            {
                return await run().ConfigureAwait(false);
            }
            catch (InvalidDataException problem)
            {
                await output.WriteLineAsync(problem.Message).ConfigureAwait(false);
                return 1;
            }
        }

        private static async Task<int> RunCoreAsync(
            string solutionPath,
            ProveOptions options,
            TextWriter output,
            IDotnetRunner? runner,
            TextWriter? progress,
            CancellationToken cancellationToken)
        {
            var solution = Path.GetFullPath(solutionPath);
            var (limits, limitsLine, limitProblems) = ResolveLimits(solution, options);
            if (limitProblems.Count > 0)
            {
                foreach (var problem in limitProblems)
                {
                    await output.WriteLineAsync(problem).ConfigureAwait(false);
                }

                return 1;
            }

            options = options with { Limits = limits };
            var (projects, loadFailed) = await LoadProjectsAsync(solution, output, progress, cancellationToken).ConfigureAwait(false);
            if (loadFailed)
            {
                return CommandLine.UsageError;
            }

            var failures = new List<string>();
            var plan = Plan(projects, solution, options, failures);
            var proven = 0;
            if (plan.Switched.Length + plan.Deleted.Length > 0 && failures.Count == 0)
            {
                var dotnet = runner ?? new ProcessDotnetRunner();
                proven = await ProveAsync(plan, solution, options, dotnet, failures, cancellationToken).ConfigureAwait(false);
            }

            var deletion = await DeletionTest.RunAsync(projects, solution, options, runner ?? new ProcessDotnetRunner(), failures, progress, cancellationToken).ConfigureAwait(false);
            foreach (var line in failures.Concat(deletion.Undefended).Concat(Lines(deletion.UnknownBranches)).Concat(Lines(deletion.NotRunBranches)).Concat(Lines(deletion.CacheNotes)).Append(limitsLine))
            {
                await output.WriteLineAsync(line).ConfigureAwait(false);
            }

            if (progress is not null && !deletion.Breakdown.IsDefault)
            {
                foreach (var line in deletion.Breakdown)
                {
                    await progress.WriteLineAsync(line).ConfigureAwait(false);
                }
            }

            await output.WriteLineAsync(string.Create(
                CultureInfo.InvariantCulture,
                $"ugg prove: {proven} guard(s) proven, {plan.AlreadyProven} already proven (cache), {failures.Count} problem(s).")).ConfigureAwait(false);
            if (deletion.Tested > 0)
            {
                await output.WriteLineAsync(deletion.Summary()).ConfigureAwait(false);
            }

            return ExitCode(failures.Count, deletion);
        }

        private static async Task<(IReadOnlyList<LoadedProject> Projects, bool Failed)> LoadProjectsAsync(
            string solution,
            TextWriter output,
            TextWriter? progress,
            CancellationToken cancellationToken)
        {
            try
            {
                return (await SolutionLoader.LoadAsync(solution, cancellationToken, progress).ConfigureAwait(false), false);
            }
            catch (WorkspaceLoadException problem)
            {
                foreach (var failure in problem.Failures)
                {
                    await (progress ?? output).WriteLineAsync(failure).ConfigureAwait(false);
                }

                return (Array.Empty<LoadedProject>(), true);
            }
        }

        /// <summary>Whether a project name matches a glob whose only wildcard is <c>*</c>.</summary>
        // UGG override: UGG7001
        // Why: the glob comes from the command line and is matched against project names from the user's solution, so the
        // match timeout is a required backstop against catastrophic backtracking, not a limit on the domain.
        public static bool MatchesGlob(string name, string glob) =>
            Regex.IsMatch(name, "^" + Regex.Escape(glob).Replace("\\*", ".*", StringComparison.Ordinal) + "$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

        private static System.Collections.Generic.IEnumerable<string> Lines(System.Collections.Immutable.ImmutableArray<string> lines) =>
            lines.IsDefault ? System.Linq.Enumerable.Empty<string>() : lines;

        private static (ProveLimits Limits, string Line, List<string> Problems) ResolveLimits(string solution, ProveOptions options)
        {
            var problems = new List<string>();
            var (limits, line) = ProveLimits.Resolve(Path.GetFullPath(Path.Combine(solution, "..")), options.Settings, problems);
            return (limits, line, problems);
        }

        /// <summary>0 when nothing failed and every branch is defended; 1 for a problem, an undefended branch, an unknown one (its runs timed out) or one not run (its runs wrote no result).</summary>
        internal static int ExitCode(int failures, DeletionResult deletion) =>
            failures == 0 && deletion.Undefended.Length == 0 && deletion.Unknown == 0 && deletion.NotRun == 0 ? 0 : 1;

        private static ProofPlan Plan(IReadOnlyList<LoadedProject> projects, string solution, ProveOptions options, List<string> failures)
        {
            var testProjects = projects.Where(p => p.Packages.IsTestProject).ToList();
            var tests = testProjects.SelectMany(p => TestResolver.FindTests(p.Name, p.Compilation)).ToImmutableArray();
            var solutionDirectory = Path.GetFullPath(Path.Combine(solution, ".."));
            var platforms = testProjects.ToDictionary(p => p.Name, p => PlatformOf(p, solutionDirectory), StringComparer.Ordinal);
            var switched = ImmutableArray.CreateBuilder<ProofTarget>();
            var deleted = ImmutableArray.CreateBuilder<ProofTarget>();
            var caches = new Dictionary<string, ProofCache>(StringComparer.Ordinal);
            var already = 0;
            var number = 0;
            foreach (var project in projects.Where(p => !p.Packages.IsTestProject))
            {
                foreach (var guard in ProofDiscovery.Find(project.Compilation))
                {
                    var resolved = guard.TestNames.Select(name => TestResolver.Resolve(name, tests)).ToList();
                    if (resolved.Count == 0)
                    {
                        failures.Add("Proof names no test: (the Proof: line at " + guard.Describe() + " is empty)");
                        continue;
                    }

                    var problems = resolved.Where(r => !r.Resolved).Select(r => r.Problem).ToList();
                    if (problems.Count > 0)
                    {
                        failures.AddRange(problems);
                        continue;
                    }

                    var matched = resolved
                        .SelectMany(r => r.Test is { } test ? new[] { (r.Name, Test: test) } : Array.Empty<(string Name, ResolvedTest Test)>())
                        .ToImmutableArray();
                    var key = ProofKey.For(guard.ContainingMember, matched.Select(m => m.Test.Declaration));
                    if (!caches.TryGetValue(project.Directory, out var cache))
                    {
                        caches[project.Directory] = cache = ProofCache.Load(project.Directory);
                    }

                    if (cache.IsProven(key))
                    {
                        already++;
                        continue;
                    }

                    var target = new ProofTarget(guard, project, matched, key, ++number);
                    (options.DeleteProjectGlob is { } glob && MatchesGlob(project.Name, glob) ? deleted : switched).Add(target);
                }
            }

            return new ProofPlan(switched.ToImmutable(), deleted.ToImmutable(), testProjects, platforms, caches, already);
        }

        private static async Task<int> ProveAsync(
            ProofPlan plan,
            string solution,
            ProveOptions options,
            IDotnetRunner dotnet,
            List<string> failures,
            CancellationToken cancellationToken)
        {
            var solutionDirectory = Path.GetFullPath(Path.Combine(solution, ".."));
            var passed = new List<ProofTarget>();
            var copies = new List<string>();
            try
            {
                if (plan.Switched.Length > 0)
                {
                    var copy = Prepare(solutionDirectory, plan.Switched, SwitchMode.Switch, failures);
                    copies.Add(copy);
                    if (await BuildAsync(dotnet, copy, solution, solutionDirectory, options, failures, cancellationToken).ConfigureAwait(false))
                    {
                        var runner = new TestClassRunner(dotnet, copy, options.Configuration);
                        passed.AddRange(await CheckSwitchedAsync(plan, plan.Switched, runner, copy, solutionDirectory, failures, cancellationToken).ConfigureAwait(false));
                    }
                }

                foreach (var target in plan.Deleted)
                {
                    var copy = Prepare(solutionDirectory, ImmutableArray.Create(target), SwitchMode.Delete, failures);
                    copies.Add(copy);
                    if (!await BuildAsync(dotnet, copy, solution, solutionDirectory, options, failures, cancellationToken).ConfigureAwait(false))
                    {
                        continue;
                    }

                    var runner = new TestClassRunner(dotnet, copy, options.Configuration);
                    if (await ExpectVerdictAsync(plan, target, runner, copy, solutionDirectory, null, TestVerdict.Fail, "passes without the guard", failures, cancellationToken).ConfigureAwait(false))
                    {
                        passed.Add(target);
                    }
                }
            }
            finally
            {
                foreach (var copy in copies)
                {
                    TryDelete(copy);
                }
            }

            foreach (var target in passed)
            {
                plan.Caches[target.Project.Directory].RecordPass(target.Key);
            }

            foreach (var project in passed.Select(t => t.Project.Directory).Distinct(StringComparer.Ordinal))
            {
                plan.Caches[project].Save(project);
            }

            return passed.Count;
        }

        /// <summary>Copies the solution and rewrites the guards of <paramref name="targets"/> in the copy.</summary>
        private static string Prepare(string solutionDirectory, ImmutableArray<ProofTarget> targets, SwitchMode mode, List<string> failures) =>
            PrepareCopy(
                solutionDirectory,
                targets.Select(t => new RewriteItem(t.Guard.Tree, SwitchSpecs.For(t.Guard, t.Number, mode), t.Project, t.Guard.Describe())).ToList(),
                failures);

        /// <summary>One guard to rewrite in a copy: its tree, what to do to it, its project and a text for messages.</summary>
        internal sealed record RewriteItem(SyntaxTree Tree, SwitchSpec Spec, LoadedProject Project, string Describe);

        /// <summary>Copies the solution and applies the rewrites; a guard of a shape the rewriter has no rule for is reported in <paramref name="failures"/>.</summary>
        internal static string PrepareCopy(string solutionDirectory, IReadOnlyList<RewriteItem> items, List<string> failures) =>
            PrepareCopy(solutionDirectory, items, failures, out _);

        /// <summary>As above, also returning the switch numbers that could not be applied.</summary>
        internal static string PrepareCopy(string solutionDirectory, IReadOnlyList<RewriteItem> items, List<string> failures, out ImmutableHashSet<int> unsupported, IReadOnlyList<(string RelativePath, string Text)>? extraFiles = null)
        {
            var copy = SolutionCopy.NewTemporaryFolder();
            SolutionCopy.Copy(solutionDirectory, copy);
            var notApplied = ImmutableHashSet.CreateBuilder<int>();
            foreach (var byTree in items.GroupBy(t => t.Tree))
            {
                var result = SwitchRewriter.Rewrite(byTree.Key, byTree.Select(t => t.Spec).ToList());
                foreach (var number in result.Unsupported)
                {
                    notApplied.Add(number);
                    failures.Add("ugg prove can't switch the guard at " + items.First(t => t.Spec.Number == number).Describe + " (a shape it has no rewrite for)");
                }

                File.WriteAllText(Path.Combine(copy, Path.GetRelativePath(solutionDirectory, byTree.Key.FilePath)), result.Text);
            }

            foreach (var project in items.Select(t => t.Project).Distinct())
            {
                File.WriteAllText(Path.Combine(copy, Path.GetRelativePath(solutionDirectory, project.Directory), UggSwitchSource.FileName), UggSwitchSource.Text);
            }

            foreach (var (relativePath, text) in extraFiles ?? Array.Empty<(string, string)>())
            {
                File.WriteAllText(Path.Combine(copy, relativePath), text);
            }

            unsupported = notApplied.ToImmutable();
            return copy;
        }

        // The copy is built only to run its tests, with a guard switched off or deleted. A project that runs UGG at build would
        // reject that copy (the analyzer's errors, or warnings as errors, fail the build before any test can show the guard's
        // absence), so the build turns analyzers and warnings-as-errors off. The package targets raise UGG9002 when analyzers
        // are off, so the copy gets an empty stand-in for that one target. Neither touches the user's own build.
        private const string ProveCopyTargets = "<Project><Target Name=\"UnnecessaryGuardGuardCheckAnalyzers\" /></Project>";

        /// <summary>The <c>dotnet build</c> arguments for the copy (pinned by a test).</summary>
        internal static string[] CopyBuildArguments(string solutionInCopy, string configuration, string targetsPath) => new[]
        {
            "build",
            solutionInCopy,
            "--configuration",
            configuration,
            "--disable-build-servers",
            "-nodeReuse:false",
            "-p:TreatWarningsAsErrors=false",
            "-p:WarningsAsErrors=",
            "-p:RunAnalyzers=false",
            "-p:CustomAfterMicrosoftCommonTargets=" + targetsPath,
        };

        internal static async Task<bool> BuildAsync(
            IDotnetRunner dotnet,
            string copy,
            string solution,
            string solutionDirectory,
            ProveOptions options,
            List<string> failures,
            CancellationToken cancellationToken)
        {
            var targetsPath = Path.Combine(copy, "ugg-prove.targets");
            await File.WriteAllTextAsync(targetsPath, ProveCopyTargets, cancellationToken).ConfigureAwait(false);
            var solutionInCopy = Path.Combine(copy, Path.GetRelativePath(solutionDirectory, solution));
            var buildArgs = CopyBuildArguments(solutionInCopy, options.Configuration, targetsPath);
            var exit = await dotnet.RunAsync(copy, buildArgs, cancellationToken).ConfigureAwait(false);
            if (exit != 0)
            {
                failures.Add("The build of the copy failed (dotnet build exit code " + exit.ToString(CultureInfo.InvariantCulture) + ").");
            }

            return exit == 0;
        }

        private static async Task<List<ProofTarget>> CheckSwitchedAsync(
            ProofPlan plan,
            ImmutableArray<ProofTarget> targets,
            TestClassRunner runner,
            string copy,
            string solutionDirectory,
            List<string> failures,
            CancellationToken cancellationToken)
        {
            var good = new List<ProofTarget>();
            var withGuard = new HashSet<ProofTarget>();
            foreach (var target in targets)
            {
                if (await ExpectVerdictAsync(plan, target, runner, copy, solutionDirectory, null, TestVerdict.Pass, "fails with the guard in place", failures, cancellationToken).ConfigureAwait(false))
                {
                    withGuard.Add(target);
                }
            }

            foreach (var target in withGuard)
            {
                if (await ExpectVerdictAsync(plan, target, runner, copy, solutionDirectory, target.Number, TestVerdict.Fail, "passes without the guard", failures, cancellationToken).ConfigureAwait(false))
                {
                    good.Add(target);
                }
            }

            return good;
        }

        /// <summary>Runs every test of the target and checks each one's verdict; reports "Proof test T <paramref name="what"/>" otherwise.</summary>
        private static async Task<bool> ExpectVerdictAsync(
            ProofPlan plan,
            ProofTarget target,
            TestClassRunner runner,
            string copy,
            string solutionDirectory,
            int? switchOff,
            TestVerdict expected,
            string what,
            List<string> failures,
            CancellationToken cancellationToken)
        {
            var ok = true;
            var rowsByClass = new Dictionary<(string, string), ImmutableArray<TrxRow>?>();
            foreach (var (name, test) in target.Tests)
            {
                var project = plan.TestProjects.First(p => string.Equals(p.Name, test.ProjectName, StringComparison.Ordinal));
                if (!rowsByClass.TryGetValue((test.ProjectName, test.ClassName), out var rows))
                {
                    var projectInCopy = Path.Combine(copy, Path.GetRelativePath(solutionDirectory, project.FilePath));
                    rows = await runner.RunAsync(projectInCopy, TestFolder(copy, solutionDirectory, project), plan.Platforms[project.Name], test.ClassName, switchOff, cancellationToken).ConfigureAwait(false);
                    rowsByClass[(test.ProjectName, test.ClassName)] = rows;
                }

                if (rows is null)
                {
                    failures.Add("add a TRX reporter to run proofs in project " + project.Name);
                    ok = false;
                    continue;
                }

                var verdict = TrxVerdict.Judge(rows.Value, test.ClassName, test.MethodName);
                if (verdict == TestVerdict.DidNotRun)
                {
                    failures.Add("Proof test " + name + " did not run");
                    ok = false;
                }
                else if (verdict != expected)
                {
                    failures.Add("Proof test " + name + " " + what);
                    ok = false;
                }
            }

            return ok;
        }

        /// <summary>
        /// The folder <c>dotnet test</c> runs in for a test project: its own folder under <paramref name="root"/> (the solution folder, or a copy
        /// of it). The runner choice is read from this same folder, so prove and the SDK read the same global.json.
        /// </summary>
        internal static string TestFolder(string root, string solutionDirectory, LoadedProject project) =>
            Path.GetFullPath(Path.Combine(root, Path.GetRelativePath(solutionDirectory, project.Directory)));

        /// <summary>The test platform of a test project, chosen from the global.json the SDK finds from <see cref="TestFolder"/>.</summary>
        internal static TestPlatform PlatformOf(LoadedProject project, string solutionDirectory) =>
            PlatformDetector.Detect(project.Packages.PackageIds, GlobalJsonUsesMtp(TestFolder(solutionDirectory, solutionDirectory, project), solutionDirectory));

        /// <summary>
        /// Whether the first global.json found walking up from <paramref name="startDirectory"/> selects Microsoft.Testing.Platform, as the
        /// SDK finds it. The walk stops at <paramref name="stopDirectory"/> (the solution folder): prove copies only that folder, so a
        /// global.json above it is not there when the tests run.
        /// </summary>
        internal static bool GlobalJsonUsesMtp(string startDirectory, string stopDirectory)
        {
            var stop = Path.TrimEndingDirectorySeparator(Path.GetFullPath(stopDirectory));
            for (var directory = new DirectoryInfo(startDirectory); directory is not null; directory = directory.Parent)
            {
                var path = Path.Combine(directory.FullName, "global.json");
                if (File.Exists(path))
                {
                    return PlatformDetector.GlobalJsonUsesMicrosoftTestingPlatform(File.ReadAllText(path));
                }

                if (string.Equals(Path.TrimEndingDirectorySeparator(directory.FullName), stop, StringComparison.Ordinal))
                {
                    break;
                }
            }

            return false;
        }

        internal static void TryDelete(string directory)
        {
            try
            {
                Directory.Delete(directory, recursive: true);
            }
            catch (IOException)
            {
                // A temporary folder that stays behind is harmless.
            }
            catch (UnauthorizedAccessException)
            {
                // Same.
            }
        }
    }
}
