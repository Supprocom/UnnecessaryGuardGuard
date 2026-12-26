using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// An analyzer must never fail on code that does not compile (an IDE gives it such code all the time): no exception,
    /// so no AD0001, and no endless recursion in the facts.
    /// </summary>
    public sealed class ErroneousSourceTests
    {
        private static readonly string[] Broken =
        {
            "public class C { public void M(int x) { if (x < Missing.Limit || x > Nowhere(x)) throw new Unknown(); } }",
            "public class C { public void M(Foo f) { if (f.Count < 0 || f.Name == null) return; var y = f.Next(); if (y.Length == 0) throw new Bad(); } }",
            "public class C { public void M( { if (x < 0 throw new ArgumentException(); } public int N(int a) => a <; }",
            "public class C { private int _f = Undefined; public C(int a) { _f = a < 0 ? Oops : a; } public void M() { if (_f < 0) throw new X(); Helper(_f); } void Helper(int v) { if (v < 0) throw new X(); Helper(v - 1); } }",
            "public class C { public void M(int x) { bool a = x < y; bool b = a && z > 0; bool c = b || a; if (c) { Use(x); } } }",
            "public class C { public int A(int p) => B(p); public int B(int p) => A(p) + C2(p); public int C2(int p) => B(p); public void M() { var v = A(1); if (v < 0) throw new Err(); } }",
            "using Missing.Ns; public partial class C { public void M(Widget w) { foreach (var i in w.Items) { if (i.Size < 0) continue; Process(i); } } }",
        };

        [Fact]
        public async Task CodeThatDoesNotCompileDoesNotCrashTheAnalyzerAsync()
        {
            foreach (string source in Broken)
            {
                await AssertNoAnalyzerFailureAsync(new[] { source }).ConfigureAwait(true);
            }
        }

        [Fact]
        public async Task LongAndCyclicCallChainsInCodeThatDoesNotCompileDoNotCrashTheAnalyzerAsync()
        {
            const int Methods = 400;
            var source = new System.Text.StringBuilder("public class C { public void Start(Missing m) { M0(Missing.Value, m); bool b = M0Check(3); }\n");
            for (int index = 0; index < Methods; index++)
            {
                int next = (index + 1) % Methods;
                source.Append("private static void M").Append(index).Append("(int x, Missing m) { if (x < 0 || m.Size > x) throw new Unknown(); M")
                    .Append(next).Append("(x - 1, m); }\n");
                source.Append("private static bool M").Append(index).Append("Check(int x) => x > 0 && M").Append(next).Append("Check(x + Missing.Step);\n");
            }

            source.Append('}');
            await AssertNoAnalyzerFailureAsync(new[] { source.ToString() }).ConfigureAwait(true);
        }

        [Fact]
        public async Task TheToolsOwnSourceWithoutItsReferencesDoesNotCrashTheAnalyzerAsync()
        {
            string? directory = AppContext.BaseDirectory;
            while (directory is not null && !Directory.Exists(Path.Combine(directory, "UnnecessaryGuardGuard", "ClassOne")))
            {
                directory = Path.GetDirectoryName(directory);
            }

            Assert.NotNull(directory);
            string root = Path.Combine(directory, "UnnecessaryGuardGuard");
            string[] sources = Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories)
                .Where(path => !path.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar, StringComparison.Ordinal)
                    && !path.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                .Select(File.ReadAllText)
                .ToArray();

            using (await HeavyTestGate.AcquireAsync(TestContext.Current.CancellationToken).ConfigureAwait(true))
            {
                await AssertNoAnalyzerFailureAsync(sources).ConfigureAwait(true);
            }
        }

        private static async Task AssertNoAnalyzerFailureAsync(string[] sources)
        {
            var options = HarnessOptions.Default;
            CSharpCompilation compilation = AnalyzerHarness.Compile(options, sources);
            Assert.NotEmpty(AnalyzerHarness.CompilerErrors(compilation));
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);

            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "AD0001", StringComparison.Ordinal));
        }
    }
}
