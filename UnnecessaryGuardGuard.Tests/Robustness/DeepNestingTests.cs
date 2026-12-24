using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Robustness
{
    /// <summary>
    /// Code that compiles to a deep tree must not end the compiler process: a stack overflow can't be caught. Each case runs the
    /// analyzer in a child process of its own whose threads have the stack of a thread on Windows.
    /// </summary>
    public sealed class DeepNestingTests
    {
        private const string CaseVariable = "UGG_DEEP_NESTING_CASE";

        // Hexadecimal, as the runtime reads DOTNET_Thread_DefaultStackSize: 1.5 MB, and 256 MB to compare with.
        private const string WindowsStack = "180000";
        private const string BigStack = "10000000";
        private const string FindingsVariable = "UGG_DEEP_NESTING_FINDINGS";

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
        public async Task TheAnalyzerFindsTheSameOnTheStackOfAWindowsThreadAsync(string name)
        {
            var small = await RunChildAsync(name, WindowsStack).ConfigureAwait(true);
            var big = await RunChildAsync(name, BigStack).ConfigureAwait(true);
            Assert.NotEmpty(big);
            Assert.NotEmpty(small);
            Assert.Equal(big, small);
        }

        [Theory]
        [MemberData(nameof(LimitCases))]
        public async Task TheDeepestCodeThatKeepsItsThreadGivesTheSameFindingsAsync(string shape)
        {
            var small = await RunChildAsync(LimitPrefix + shape, WindowsStack).ConfigureAwait(true);
            var big = await RunChildAsync(LimitPrefix + shape, BigStack).ConfigureAwait(true);
            Assert.NotEmpty(big);
            Assert.NotEmpty(small);
            Assert.Equal(big, small);
        }

        // The findings of one case, one line each, from a process whose threads have the given stack.
        private static async Task<string[]> RunChildAsync(string name, string stack)
        {
            var findings = Path.GetTempFileName();
            try
            {
                var environment = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["DOTNET_Thread_DefaultStackSize"] = stack,
                    [CaseVariable] = name,
                    [FindingsVariable] = findings,
                };
                using var log = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await ProcessRunner.RunAsync(
                    "dotnet",
                    new[] { typeof(DeepNestingTests).Assembly.Location, "-method", "*" + nameof(TheChildRunsOneCaseAsync) },
                    log,
                    TestContext.Current.CancellationToken,
                    environment).ConfigureAwait(true);
                var text = log.ToString();
                Assert.True(exit == 0, name + " with stack " + stack + " exited with " + exit.ToString(CultureInfo.InvariantCulture) + ":\n" + text.Substring(0, Math.Min(text.Length, 6000)));
                return await File.ReadAllLinesAsync(findings, TestContext.Current.CancellationToken).ConfigureAwait(true);
            }
            finally
            {
                File.Delete(findings);
            }
        }

        /// <summary>The body of the child process; without the case variable there is nothing to do.</summary>
        [Fact]
        public async Task TheChildRunsOneCaseAsync()
        {
            if (Environment.GetEnvironmentVariable(CaseVariable) is not { } name
                || Environment.GetEnvironmentVariable(FindingsVariable) is not { } findings)
            {
                return;
            }

            var options = HarnessOptions.Default;
            var atLimit = name.StartsWith(LimitPrefix, StringComparison.Ordinal);
            var source = atLimit ? AtShallowDepth(options, Shapes[name.Substring(LimitPrefix.Length)]) : Sources[name];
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

            var lines = diagnostics.Select(diagnostic => diagnostic.ToString()).Order(StringComparer.Ordinal).ToList();
            await File.WriteAllLinesAsync(findings, lines, TestContext.Current.CancellationToken).ConfigureAwait(true);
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
        private static string AtShallowDepth(HarnessOptions options, Func<int, int, string> shape)
        {
            string Source(int times, int pad) => LimitHead + shape(times, pad) + " " + Tail + " } }";
            int Depth(int times) => DeepStack.DepthOf(AnalyzerHarness.Compile(options, Source(times, 0)));

            // Every further copy adds the same number of levels. A statement list grows longer and not deeper, so there the parentheses give the depth.
            var measured = Depth(MeasuredCopies);
            var levelsPerCopy = Depth(MeasuredCopies + 1) - measured;
            var count = levelsPerCopy == 0 ? LongList : MeasuredCopies + ((ShallowDepth - measured) / levelsPerCopy);
            return Source(count, ShallowDepth - Depth(count));
        }

        private static string Wrap(string expression, int parentheses) => new string('(', parentheses) + expression + new string(')', parentheses);

        private static string Number(int pad) => Wrap("(int)o", pad);

        private static string Text(int pad) => Wrap("(string)o", pad);

        private static string Times(string text, int count) => string.Concat(Enumerable.Repeat(text, count));

        private static string Join(string separator, int count, Func<int, string> term) =>
            string.Join(separator, Enumerable.Range(0, count).Select(term));
    }
}
