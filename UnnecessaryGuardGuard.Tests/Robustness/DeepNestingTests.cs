using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Cli;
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

        // Hexadecimal, as the runtime reads DOTNET_DefaultStackSize: 1.5 MB.
        private const string WindowsStack = "180000";

        public static TheoryData<string> Cases() => new(Sources.Keys.ToArray());

        private static readonly Dictionary<string, string> Sources = new(StringComparer.Ordinal)
        {
            ["sum chain"] = "class C { void M(int a) { var b = " + Join(" + ", 3000, _ => "a") + "; if (b < 0) return; } }",
            ["and chain"] = "class C { void M(int x) { if (" + Join(" && ", 3000, i => "x != " + i) + ") throw new System.Exception(); } }",
            ["or chain"] = "class C { void M(int x) { if (" + Join(" || ", 3000, i => "x == " + i) + ") throw new System.Exception(); } }",
            ["coalesce chain"] = "class C { string M(string? a) => " + Join(" ?? ", 3000, _ => "a") + " ?? throw new System.Exception(); }",
            ["else-if chain"] = "class C { int M(int x) { " + Join(" else ", 1500, i => "if (x == " + i + ") { return " + i + "; }") + " return -1; } }",
            ["call chain"] = "class C { C N() => this; void M(C c) { if (c" + Join(string.Empty, 2000, _ => ".N()") + " == null) return; } }",
            ["nested initializers"] = "class C { C? Next; static C M() => " + Join(string.Empty, 600, _ => "new C { Next = ") + "null" + new string('}', 600) + "; }",
            ["condition on a sum chain"] = "class C { void M(int a) { if (" + Join(" + ", 3000, _ => "a") + " < 0) throw new System.Exception(); if (a < 0) throw new System.Exception(); } }",
        };

        [Theory]
        [MemberData(nameof(Cases))]
        public async Task TheAnalyzerDoesNotOverflowTheStackAsync(string name)
        {
            var environment = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["DOTNET_DefaultStackSize"] = WindowsStack,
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
        }

        private static string Join(string separator, int count, Func<int, string> term) =>
            string.Join(separator, Enumerable.Range(0, count).Select(term));
    }
}
