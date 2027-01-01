using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Robustness
{
    /// <summary>
    /// Code that compiles to a deep tree must not end the compiler process: a stack overflow can't be caught. Each case runs the
    /// analyzer in a child process whose threads have the stack of a thread on Windows. One child for each stack size runs all the
    /// cases one after another; a case that ends its child is that case's failure, and a new child goes on with the cases after it.
    /// </summary>
    public sealed class DeepNestingTests
    {
        private const string CasesVariable = "UGG_DEEP_NESTING_CASES";

        // Hexadecimal, as the runtime reads DOTNET_Thread_DefaultStackSize: 1.5 MB, and 256 MB to compare with.
        private const string WindowsStack = "180000";
        private const string BigStack = "10000000";
        private const string FindingsVariable = "UGG_DEEP_NESTING_FINDINGS";

        // What the child writes, one line each: the case it is about to run, then its findings or why it failed, then that it is done.
        private const string Begins = "case ";
        private const string Finding = "finding ";
        private const string Failed = "failed ";
        private const string Done = "done";

        public static TheoryData<string> Cases() => new(Sources.Keys.ToArray());

        // Three findings every case must still give: a repeated check, a literal limit that returns without a record, and a cast of an
        // untyped value.
        private const string Tail = "if (a < 0) throw new System.ArgumentException(); if (a < 0) throw new System.ArgumentException(); "
            + "if (items.Count > 100) return;";

        private const string Head = "class C { C N() => this; static void M(int a, object o, string s, System.Collections.Generic.List<int> items) { ";

        // The first term of a chain of operators or of calls is the deepest in the tree, so the cast stands there.
        private static readonly Dictionary<string, string> Sources = new(StringComparer.Ordinal)
        {
            ["sum chain"] = Head + "var b = (int)o + " + Join(" + ", 10000, _ => "a") + "; " + Tail + " } }",
            ["long sum chain"] = Head + "var b = (int)o + " + Join(" + ", 50000, _ => "a") + "; " + Tail + " } }",
            ["string chain"] = Head + "var b = (string)o + " + Join(" + ", 5000, i => "s + \"part " + i + "\"") + "; " + Tail + " } }",
            ["and chain"] = Head + "if ((int)o != 0 && " + Join(" && ", 1000, i => "a != " + i) + ") return; " + Tail + " } }",
            ["or chain"] = Head + "if ((int)o == 0 || " + Join(" || ", 1000, i => "a == " + i) + ") return; " + Tail + " } }",
            // The compiler's own walk of a ?? chain and of a call chain overflows a 1.5 MB stack on x64 Linux at about 1,000 terms, with an
            // analyzer that does nothing too (950 pass, 1,100 do not). 380 is 40% of 950, for the larger frames of other machines.
            ["coalesce chain"] = Head + "var b = (string)o ?? " + Join(" ?? ", 380, _ => "s") + "; " + Tail + " } }",
            ["call chain"] = Head + "var b = ((C)o)" + Join(string.Empty, 380, _ => ".N()") + "; " + Tail + " } }",
            // Long but not deep: no action leaves its own thread, so a walk that recurses from one statement to the next shows here.
            ["statement list"] = Head + "var b = (int)o; " + Join(" ", 500, i => "if (a == " + i + ") { return; }") + " " + Tail + " } }",
            ["else-if chain"] = Head + Join(" else ", 500, i => "if (a == " + i + ") { return; }") + " else { var b = (int)o; " + Tail + " } } }",
        };

        private static readonly string[] ExpectedIds = { "UGG1001", "UGG4002", "UGG7001" };

        // The deepest tree that still runs on the caller's own thread.
        private const int ShallowDepth = 200;

        // Enough copies of a shape that it is deeper than the rest of the source; and the length of a list that only grows longer.
        private const int MeasuredCopies = 20;
        private const int LongList = 500;
        private const string LimitPrefix = "at the limit: ";

        private const string LimitHead = "class D { public D X = null!; public int V; } "
            + "class C { C N() => this; static int F(int x) => x; static int R(System.Func<int> f) => f(); "
            + "static void M(int a, object o, string s, System.Collections.Generic.List<int> items) { ";

        // One entry per shape of code: the method's statements with the shape nested n times around an innermost expression, which
        // is a cast of the untyped parameter in as many parentheses as the depth still needs.
        private static readonly Dictionary<string, Func<int, int, string>> Shapes = new(StringComparer.Ordinal)
        {
            ["sum chain"] = (n, pad) => "var b = " + Number(pad) + Times(" + a", n) + ";",
            ["string chain"] = (n, pad) => "var b = " + Text(pad) + Join(string.Empty, n, i => " + s + \"part " + i + "\"") + ";",
            ["and chain"] = (n, pad) => "if (" + Number(pad) + " != 0" + Join(string.Empty, n, i => " && a != " + i) + ") return;",
            ["or chain"] = (n, pad) => "if (" + Number(pad) + " == 0" + Join(string.Empty, n, i => " || a == " + i) + ") return;",
            ["coalesce chain"] = (n, pad) => "var b = " + Text(pad) + Times(" ?? s", n) + ";",
            ["call chain"] = (n, pad) => "var b = " + Wrap("(C)o", pad + 1) + Times(".N()", n) + ";",
            ["statement list"] = (n, pad) => Join(" ", n, i => "if (a == " + i + ") { return; }") + " var b = " + Number(pad) + ";",
            ["else-if chain"] = (n, pad) => Join(" else ", n + 1, i => "if (a == " + i + ") { return; }") + " else { var b = " + Number(pad) + "; }",
            ["nested lambdas"] = (n, pad) => "var b = " + Times("R(() => { return ", n) + Number(pad) + Times("; })", n) + ";",
            ["nested blocks and ifs"] = (n, pad) => Times("{ if (a > 1) { ", n) + "var b = " + Number(pad) + ";" + Times(" } }", n),
            ["nested loops"] = (n, pad) => Times("while (a > 1) { do { ", n) + "var b = " + Number(pad) + ";" + Times(" } while (a > 2); }", n),
            ["nested arguments"] = (n, pad) => "var b = " + Times("F(", n) + Number(pad) + Times(")", n) + ";",
            ["nested parentheses"] = (n, pad) => "var b = " + Wrap("(int)o", pad + n) + ";",
            ["conditional chain"] = (n, pad) => "var b = " + Join(string.Empty, n, i => "a == " + i + " ? 1 : ") + Number(pad) + ";",
            ["nested switch expressions"] = (n, pad) => "var b = " + Times("a switch { 0 => ", n) + Number(pad) + Times(", _ => 1 }", n) + ";",
            ["nested initializers"] = (n, pad) => "var b = " + Times("new D { X = ", n) + "new D { V = " + Number(pad) + " }" + Times(" }", n) + ";",
        };

        public static TheoryData<string> LimitCases() => new(Shapes.Keys.ToArray());

        [Theory]
        [MemberData(nameof(Cases))]
        public Task TheAnalyzerFindsTheSameOnTheStackOfAWindowsThreadAsync(string name) => CompareAsync(name);

        [Theory]
        [MemberData(nameof(LimitCases))]
        public Task TheDeepestCodeThatKeepsItsThreadGivesTheSameFindingsAsync(string shape) => CompareAsync(LimitPrefix + shape);

        private static async Task CompareAsync(string name)
        {
            // Both children start now, so that they run beside each other.
            var onSmall = RanAsync(WindowsStack);
            var onBig = RanAsync(BigStack);
            var small = (await onSmall.ConfigureAwait(true))[name];
            var big = (await onBig.ConfigureAwait(true))[name];
            Assert.True(small.Failure is null, name + " with stack " + WindowsStack + " " + small.Failure);
            Assert.True(big.Failure is null, name + " with stack " + BigStack + " " + big.Failure);
            Assert.NotEmpty(big.Findings);
            Assert.NotEmpty(small.Findings);
            Assert.Equal(big.Findings, small.Findings);
        }

        private sealed record Outcome(IReadOnlyList<string> Findings, string? Failure);

        private static readonly Lock RanLock = new();
        private static readonly Dictionary<string, Task<Dictionary<string, Outcome>>> Ran = new(StringComparer.Ordinal);

        private static Task<Dictionary<string, Outcome>> RanAsync(string stack)
        {
            lock (RanLock)
            {
                if (!Ran.TryGetValue(stack, out var task))
                {
                    task = RunAllAsync(stack);
                    Ran.Add(stack, task);
                }

                return task;
            }
        }

        private const int ShardCount = 4;

        private static async Task<Dictionary<string, Outcome>> RunAllAsync(string stack)
        {
            var allCases = Sources.Keys.Concat(Shapes.Keys.Select(shape => LimitPrefix + shape)).ToList();
            var shards = Enumerable.Range(0, ShardCount)
                .Select(shard => allCases.Where((_, index) => index % ShardCount == shard).ToList())
                .Where(shard => shard.Count > 0)
                .ToList();
            var shardOutcomes = await Task.WhenAll(shards.Select(shard => RunShardAsync(shard, stack))).ConfigureAwait(false);
            var outcomes = new Dictionary<string, Outcome>(StringComparer.Ordinal);
            foreach (var shardOutcome in shardOutcomes)
            {
                foreach (var pair in shardOutcome)
                {
                    outcomes.Add(pair.Key, pair.Value);
                }
            }

            return outcomes;
        }

        private static async Task<Dictionary<string, Outcome>> RunShardAsync(IReadOnlyList<string> initialCases, string stack)
        {
            var outcomes = new Dictionary<string, Outcome>(StringComparer.Ordinal);
            var left = initialCases.ToList();
            while (left.Count > 0)
            {
                var (exit, log, written) = await RunChildAsync(left, stack).ConfigureAwait(false);
                Read(written, outcomes);
                var ended = string.Create(CultureInfo.InvariantCulture, $"exited with {exit}:\n{log.AsSpan(0, Math.Min(log.Length, 6000))}");

                // The case that began and isn't done ended the child. A child that began none ran nothing: that is every case's failure.
                var begun = written.LastOrDefault(line => line.StartsWith(Begins, StringComparison.Ordinal))?.Substring(Begins.Length);
                if (begun is null)
                {
                    foreach (var name in left)
                    {
                        outcomes.Add(name, new Outcome(Array.Empty<string>(), "never began; the child " + ended));
                    }
                }
                else if (!outcomes.ContainsKey(begun))
                {
                    outcomes.Add(begun, new Outcome(Array.Empty<string>(), ended));
                }

                left = left.Where(name => !outcomes.ContainsKey(name)).ToList();
            }

            return outcomes;
        }

        private static void Read(IReadOnlyList<string> written, Dictionary<string, Outcome> outcomes)
        {
            var name = string.Empty;
            var findings = new List<string>();
            string? failure = null;
            foreach (var line in written)
            {
                if (line.StartsWith(Begins, StringComparison.Ordinal))
                {
                    name = line.Substring(Begins.Length);
                    findings = new List<string>();
                    failure = null;
                }
                else if (line.StartsWith(Finding, StringComparison.Ordinal))
                {
                    findings.Add(line.Substring(Finding.Length));
                }
                else if (line.StartsWith(Failed, StringComparison.Ordinal))
                {
                    failure = string.Concat("failed: ", line.AsSpan(Failed.Length));
                }
                else if (string.Equals(line, Done, StringComparison.Ordinal))
                {
                    outcomes.Add(name, new Outcome(findings, failure));
                }
            }
        }

        // The named cases in one process whose threads have the given stack.
        private static async Task<(int Exit, string Log, string[] Written)> RunChildAsync(IReadOnlyList<string> names, string stack)
        {
            var cases = Path.GetTempFileName();
            var findings = Path.GetTempFileName();
            try
            {
                await File.WriteAllLinesAsync(cases, names).ConfigureAwait(false);
                var environment = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["DOTNET_Thread_DefaultStackSize"] = stack,
                    [CasesVariable] = cases,
                    [FindingsVariable] = findings,
                };
                using var log = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await ProcessRunner.RunAsync(
                    "dotnet",
                    new[] { typeof(DeepNestingTests).Assembly.Location, "-method", "*" + nameof(TheChildRunsOneCaseAsync) },
                    log,
                    CancellationToken.None,
                    environment).ConfigureAwait(false);
                return (exit, log.ToString(), await File.ReadAllLinesAsync(findings).ConfigureAwait(false));
            }
            finally
            {
                File.Delete(cases);
                File.Delete(findings);
            }
        }

        /// <summary>The body of the child process, one case after another; without the variables there is nothing to do.</summary>
        [Fact]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Whatever one case throws is that case's failure; the cases after it still run.")]
        public async Task TheChildRunsOneCaseAsync()
        {
            if (Environment.GetEnvironmentVariable(CasesVariable) is not { } cases
                || Environment.GetEnvironmentVariable(FindingsVariable) is not { } findings)
            {
                return;
            }

            foreach (var name in await File.ReadAllLinesAsync(cases, TestContext.Current.CancellationToken).ConfigureAwait(true))
            {
                // On disk before the case runs: a case that ends the process is known by it.
                await File.AppendAllLinesAsync(findings, new[] { Begins + name }, TestContext.Current.CancellationToken).ConfigureAwait(true);
                List<string> lines;
                try
                {
                    lines = (await FindingsOfAsync(name, TestContext.Current.CancellationToken).ConfigureAwait(true)).Select(line => Finding + line).ToList();
                }
                catch (Exception failure)
                {
                    lines = new List<string> { Failed + failure.ToString().ReplaceLineEndings(" | ") };
                }

                lines.Add(Done);
                await File.AppendAllLinesAsync(findings, lines, TestContext.Current.CancellationToken).ConfigureAwait(true);
            }
        }

        private static async Task<List<string>> FindingsOfAsync(string name, CancellationToken cancellationToken)
        {
            var options = HarnessOptions.Default;
            var atLimit = name.StartsWith(LimitPrefix, StringComparison.Ordinal);
            var source = atLimit ? AtShallowDepth(Shapes[name.Substring(LimitPrefix.Length)], cancellationToken) : Sources[name];
            var compilation = AnalyzerHarness.Compile(options, source);
            if (atLimit)
            {
                Assert.Equal(ShallowDepth, DeepStack.DepthOf(compilation));
                Assert.Equal(0, DeepStack.SizeFor(compilation));
            }

            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, diagnostic => diagnostic.Id.StartsWith("AD", StringComparison.Ordinal));
            foreach (var id in ExpectedIds)
            {
                Assert.Contains(diagnostics, diagnostic => string.Equals(diagnostic.Id, id, StringComparison.Ordinal));
            }

            return diagnostics.Select(diagnostic => diagnostic.ToString().ReplaceLineEndings(" ")).Order(StringComparer.Ordinal).ToList();
        }

        // Work handed to other threads from a thread with a deep stack keeps the limits and the dial counter of the caller.
        [Fact]
        public void WorkOnDeepThreadsKeepsTheLimitsAndTheDialCounter()
        {
            var limits = AnalysisLimits.Defaults with { PathCap = AnalysisLimits.Defaults.PathCap + 1 };
            var dials = new DialHits();
            DeepStack.Run(1 << 24, () =>
            {
                using var limitScope = AnalysisLimits.Enter(limits);
                using var dialScope = dials.Enter();
                var seen = ProgramIndex.InParallel(Enumerable.Range(0, 64).ToList(), _ => (AnalysisLimits.Current, DialHits.Current));
                Assert.All(seen, pair =>
                {
                    Assert.Same(limits, pair.Item1);
                    Assert.Same(dials, pair.Item2);
                });
            });
        }

        // The source of a shape nested as often as fits, padded to exactly the depth.
        private static string AtShallowDepth(Func<int, int, string> shape, CancellationToken cancellationToken)
        {
            var parseOptions = new CSharpParseOptions(LanguageVersion.Latest);
            string Source(int times, int pad) => LimitHead + shape(times, pad) + " " + Tail + " } }";
            int Depth(int times) => DepthOf(CSharpSyntaxTree.ParseText(Source(times, 0), parseOptions, cancellationToken: cancellationToken), cancellationToken);

            // Every further copy adds the same number of levels. A statement list grows longer and not deeper, so there the parentheses give the depth.
            var measured = Depth(MeasuredCopies);
            var levelsPerCopy = Depth(MeasuredCopies + 1) - measured;
            var count = levelsPerCopy == 0 ? LongList : MeasuredCopies + ((ShallowDepth - measured) / levelsPerCopy);
            return Source(count, ShallowDepth - Depth(count));
        }

        // Matches DeepStack.DepthOf(Compilation) for a single syntax tree, measured with an explicit stack.
        private static int DepthOf(SyntaxTree tree, CancellationToken cancellationToken)
        {
            var deepest = 0;
            var pending = new Stack<(SyntaxNode Node, int Depth)>();
            pending.Push((tree.GetRoot(cancellationToken), 1));
            while (pending.Count > 0)
            {
                var (node, depth) = pending.Pop();
                deepest = Math.Max(deepest, depth);
                foreach (var child in node.ChildNodes())
                {
                    pending.Push((child, depth + 1));
                }
            }

            return deepest;
        }

        private static string Wrap(string expression, int parentheses) => new string('(', parentheses) + expression + new string(')', parentheses);

        private static string Number(int pad) => Wrap("(int)o", pad);

        private static string Text(int pad) => Wrap("(string)o", pad);

        private static string Times(string text, int count) => string.Concat(Enumerable.Repeat(text, count));

        private static string Join(string separator, int count, Func<int, string> term) =>
            string.Join(separator, Enumerable.Range(0, count).Select(term));
    }
}
