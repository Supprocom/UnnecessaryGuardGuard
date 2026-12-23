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

        // Hexadecimal, as the runtime reads DOTNET_Thread_DefaultStackSize: 1.5 MB.
        private const string WindowsStack = "180000";

        public static TheoryData<string> Cases() => new(Sources.Keys.ToArray());

        // Three findings every case must still give: a repeated check, a literal limit and a cast of an untyped value.
        private const string Tail = "if (a < 0) throw new System.ArgumentException(); if (a < 0) throw new System.ArgumentException(); "
            + "if (items.Count > 100) throw new System.ArgumentException();";

        private const string Head = "class C { C N() => this; static void M(int a, object o, string s, System.Collections.Generic.List<int> items) { ";

        // The first term of a chain of operators or of calls is the deepest in the tree, so the cast stands there.
        private static readonly Dictionary<string, string> Sources = new(StringComparer.Ordinal)
        {
            ["sum chain"] = Head + "var b = (int)o + " + Join(" + ", 10000, _ => "a") + "; " + Tail + " } }",
            ["string chain"] = Head + "var b = (string)o + " + Join(" + ", 5000, i => "s + \"part " + i + "\"") + "; " + Tail + " } }",
            ["and chain"] = Head + "if ((int)o != 0 && " + Join(" && ", 10000, i => "a != " + i) + ") return; " + Tail + " } }",
            ["or chain"] = Head + "if ((int)o == 0 || " + Join(" || ", 10000, i => "a == " + i) + ") return; " + Tail + " } }",
            ["coalesce chain"] = Head + "var b = (string)o ?? " + Join(" ?? ", 10000, _ => "s") + "; " + Tail + " } }",
            ["call chain"] = Head + "var b = ((C)o)" + Join(string.Empty, 5000, _ => ".N()") + "; " + Tail + " } }",
            ["else-if chain"] = Head + Join(" else ", 1500, i => "if (a == " + i + ") { return; }") + " else { var b = (int)o; " + Tail + " } } }",
        };

        private static readonly string[] ExpectedIds = { "UGG1001", "UGG4002", "UGG7001" };

        [Theory]
        [MemberData(nameof(Cases))]
        public async Task TheAnalyzerDoesNotOverflowTheStackAsync(string name)
        {
            var environment = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["DOTNET_Thread_DefaultStackSize"] = WindowsStack,
                [CaseVariable] = name,
            };
            using var log = new StringWriter(CultureInfo.InvariantCulture);
            var exit = await ProcessRunner.RunAsync(
                "dotnet",
                new[] { typeof(DeepNestingTests).Assembly.Location, "--filter-method", "*" + nameof(TheChildRunsOneCaseAsync) },
                log,
                TestContext.Current.CancellationToken,
                environment).ConfigureAwait(true);
            var text = log.ToString();
            Assert.True(exit == 0, name + " exited with " + exit.ToString(CultureInfo.InvariantCulture) + ":\n" + text.Substring(0, Math.Min(text.Length, 6000)));
        }

        /// <summary>The body of the child process; without the case variable there is nothing to do.</summary>
        [Fact]
        public async Task TheChildRunsOneCaseAsync()
        {
            if (Environment.GetEnvironmentVariable(CaseVariable) is not { } name)
            {
                return;
            }

            var options = HarnessOptions.Default;
            var compilation = AnalyzerHarness.Compile(options, Sources[name]);
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, diagnostic => diagnostic.Id.StartsWith("AD", StringComparison.Ordinal));
            foreach (var id in ExpectedIds)
            {
                Assert.Contains(diagnostics, diagnostic => string.Equals(diagnostic.Id, id, StringComparison.Ordinal));
            }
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

        private static string Join(string separator, int count, Func<int, string> term) =>
            string.Join(separator, Enumerable.Range(0, count).Select(term));
    }
}
