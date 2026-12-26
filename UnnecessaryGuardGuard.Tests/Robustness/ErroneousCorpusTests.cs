using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Robustness
{
    /// <summary>
    /// Erroneous and incomplete sources, run through the analyzer in memory as an IDE would while the user types. The
    /// sources do not compile; the analyzer must still never throw (a thrown exception shows as AD0001).
    /// </summary>
    public sealed class ErroneousCorpusTests
    {
        private static readonly HarnessOptions[] OptionSets =
        {
            HarnessOptions.Default,
            HarnessOptions.Default with { IsPackable = true },
            HarnessOptions.Default with { OutputKind = OutputKind.ConsoleApplication },
        };

        public static TheoryData<string, string> Sources()
        {
            var data = new TheoryData<string, string>();
            foreach (var (name, source) in Corpus())
            {
                data.Add(name, source);
            }

            return data;
        }

        private const string VeryLongOrChainName = "very long or chain";
        private const string VeryLongSumChainName = "very long sum chain";

        private static bool IsHeavyCorpusCase(string name) =>
            string.Equals(name, VeryLongOrChainName, StringComparison.Ordinal)
            || string.Equals(name, VeryLongSumChainName, StringComparison.Ordinal);

        [Theory]
        [MemberData(nameof(Sources))]
        public async Task AnalyzerNeverThrowsOnErroneousSourceAsync(string name, string source)
        {
            var token = TestContext.Current.CancellationToken;
            var tree = CSharpSyntaxTree.ParseText(
                source,
                new CSharpParseOptions(LanguageVersion.Latest),
                path: "/src/File0.cs",
                encoding: Encoding.UTF8,
                cancellationToken: token);
            if (IsHeavyCorpusCase(name))
            {
                using (await HeavyTestGate.AcquireAsync(token).ConfigureAwait(true))
                {
                    await RunHeavyCaseAsync(name, tree).ConfigureAwait(true);
                }

                return;
            }

            var tasks = OptionSets.Select(options =>
            {
                var compilation = AnalyzerHarness.CompileTrees(options, [tree]);
                return AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer());
            }).ToArray();
            var results = await Task.WhenAll(tasks).ConfigureAwait(true);
            foreach (var diagnostics in results)
            {
                AssertNoAdDiagnostics(name, diagnostics);
            }
        }

        private static async Task RunHeavyCaseAsync(string name, SyntaxTree tree)
        {
            // Run the three option sets sequentially so giant syntax trees do not triple peak RSS.
            foreach (var options in OptionSets)
            {
                var diagnostics = await AnalyzerHarness.RunOnAsync(AnalyzerHarness.CompileTrees(options, [tree]), options, new UggAnalyzer()).ConfigureAwait(false);
                AssertNoAdDiagnostics(name, diagnostics);
            }
        }

        private static void AssertNoAdDiagnostics(string name, ImmutableArray<Diagnostic> diagnostics)
        {
            var thrown = diagnostics.Where(d => d.Id.StartsWith("AD", StringComparison.Ordinal)).ToList();
            Assert.True(
                thrown.Count == 0,
                "corpus AD0001: " + name + ": " + string.Join(" | ", thrown.Select(d => d.GetMessage(System.Globalization.CultureInfo.InvariantCulture).Split('\n')[0])));
        }

        private static IEnumerable<(string Name, string Source)> Corpus() => CorpusA().Concat(CorpusB()).Concat(CorpusC());

        private static IEnumerable<(string Name, string Source)> CorpusA()
        {
            yield return ("missing semicolon after throw", "class C { void M(string s) { if (s == null) throw new System.ArgumentNullException(nameof(s)) } }");
            yield return ("missing closing braces", "class C { void M(int x) { if (x < 0) { throw new System.Exception(); ");
            yield return ("unresolved parameter type", "class C { void M(Foo f) { if (f == null) return; f.Bar(); } }");
            yield return ("unresolved member and exception", "class C { void M(string s) { if (s.Nope == null) throw new Exception(); } }");
            yield return ("missing reference namespace", "using Missing.Namespace; class C { void M(Thing t) { if (t is null) throw new System.ArgumentNullException(); } }");
            yield return ("half-written if", "class C { void M(object o) { if ( } }");
            yield return ("half-written if condition operator", "class C { void M(int x) { if (x < ) throw new System.Exception(); } }");
            yield return ("half-written switch", "class C { int M(int x) { switch (x) { case 1: return 1; case } } }");
            yield return ("switch expression missing arm value", "class C { int M(int x) => x switch { 1 => 2, _ => };");
            yield return ("property pattern without a pattern", "class C { bool M(object o) => o is string { Length: };}");
            yield return ("is not without a type", "class C { void M(object o) { if (o is not ) return; } }");
            yield return ("generic misuse", "class C<T> { void M<U>(T t, U u) where T : class where U { if (t == null) throw null; if (u is T<int> x) return; } }");
            yield return ("unresolved generic math constraint", "class C { T M<T>(T t) where T : INumber<T> { if (T.IsNaN(t)) throw new System.ArgumentException(); return t; } }");
            yield return ("partial method with and without body", "partial class C { partial void M(string s); partial void M(string s) { if (s == null) return; } partial void N(int x); }");
            yield return ("top-level statements", "int x = args.Length; if (x < 0) throw new System.Exception(); return;");
            yield return ("top-level statements before a type then more statements", "int x = 1; class A { } if (x < 0) return; int y = ;");
            yield return ("unsafe pointer guards", "unsafe class C { void M(int* p, int n) { if (p == null) return; for (int i = 0; i < n; i++) if (p[i] < 0) throw new System.Exception(); } }");
            yield return ("unsafe half-written", "unsafe class C { void M(byte* p) { if (p == (byte*) } }");
        }

        private static IEnumerable<(string Name, string Source)> CorpusB()
        {
            yield return (VeryLongOrChainName, "class C { void M(int x) { if (" + string.Join(" || ", Enumerable.Range(0, 2000).Select(i => "x == " + i)) + ") throw new System.Exception(); } }");
            yield return (VeryLongSumChainName, "class C { void M(int a) { var b = " + string.Join(" + ", Enumerable.Repeat("a", 3000)) + "; if (b < 0) return; } }");
            yield return ("deep parentheses", "class C { void M(int x) { if (" + new string('(', 400) + "x < 0" + new string(')', 400) + ") return; } }");
            yield return ("deep block nesting", "class C { void M(int x) { " + string.Concat(Enumerable.Repeat("if (x < 0) { ", 300)) + "x = 1;" + string.Concat(Enumerable.Repeat(" }", 300)) + " } }");
            yield return ("catch without a type", "class C { void M() { try { } catch ( { } } }");
            yield return ("TryGetValue half-written", "class C { void M(System.Collections.Generic.Dictionary<int,string> d) { if (!d.TryGetValue(1, out var v)) { d.Add(1, } return; } }");
            yield return ("lambda with an empty throw", "class C { void M() { System.Func<string, int> f = s => { if (s == null) throw ; return 1; }; } }");
            yield return ("coalesce throw without an exception", "class C { string M(string s) => s ?? throw ; }");
            yield return ("conditional with a missing arm", "class C { int M(int x) => x < 0 ? throw new System.Exception() : ; }");
            yield return ("clamp with a missing argument", "class C { int M(int x) => System.Math.Clamp(x, , 10); }");
            yield return ("throw helper without an argument", "class C { void M(string s) { System.ArgumentNullException.ThrowIfNull(; } }");
            yield return ("unterminated attribute", "[System.Diagnostics.CodeAnalysis.DoesNotReturnIf( class C { }");
            yield return ("override comment with an empty reason", "class C { void M(string s) {\n// UGG override: UGG3001\n// Why:\nif (s == null) throw new System.Exception(); } }");
            yield return ("override comment at the end of the file", "class C { void M(string s) { if (s == null) return; } }\n// UGG override: UGG3001\n// Why: nothing follows");
            yield return ("Enum.IsDefined with a missing type", "class C { void M(System.DayOfWeek d) { if (!System.Enum.IsDefined(typeof(), d)) throw new System.Exception(); } }");
            yield return ("loop with a drop and a half-written if", "class C { void M(int[] a) { foreach (var x in a) { if (x < 0) continue; if ( } } }");
            yield return ("null-forgiving member access cut off", "class C { void M(string? s) { if (s == null) return; var n = s!. } }");
            yield return ("duplicate members", "class C { void M(int x) { if (x < 0) throw new System.Exception(); } void M(int x) { if (x < 0) throw new System.Exception(); } }");
            yield return ("property accessor with a missing getter body", "class C { int P { set { if (value < 0) throw new System.Exception(); } get => ; } }");
            yield return ("empty source", string.Empty);
            yield return ("comments only", "// nothing here\n/* nor here */");
        }

        private static IEnumerable<(string Name, string Source)> CorpusC()
        {
            yield return ("nullable disabled with guards", "#nullable disable\nclass C { void M(string s) { if (s == null) throw new System.Exception(); } }");
            yield return ("unterminated preprocessor block", "#if X\nclass C { void M(string s) { if (s == null) return; } }");
            yield return ("circular inheritance", "class A : B { } class B : A { void M(A a) { if (a == null) return; } }");
            yield return ("operator without a body", "class C { public static bool operator ==(C a, C b) => ; void M(C c) { if (c == null) throw new System.Exception(); } }");
            yield return ("await with a missing operand", "class C { async void M(System.Threading.Tasks.Task<string> t) { if (await t == null) return; if (await ) return; } }");
            yield return ("float guard mixed with an unresolved type", "class C { void M(double d, Unknown u) { if (double.IsFinite(d) && u < 0 || d <) throw new System.Exception(); } }");
            yield return ("type switch over unresolved types", "class C { void M(object o) { switch (o) { case Foo f: return; default: break; } } }");
            yield return ("switch expression over unresolved types", "class C { int M(Missing m) => m switch { A a => 1, _ => 0 }; }");
            yield return ("switch statement with duplicate and missing labels", "class C { void M(int x) { switch (x) { case 1: case 1: break; default: default: return; case: break; } } }");
            yield return ("record with a broken primary constructor", "record R(int X, ) { void M() { if (X < 0) throw new System.Exception(); } }");
            yield return ("is pattern with an or and a missing operand", "class C { bool M(int x) => x is 1 or ; void N(object o) { if (o is string or ) return; } }");
            yield return ("string with an unterminated literal", "class C { void M(string s) { if (s == \"abc) return; } }");
            yield return ("interpolated string with a missing brace", "class C { void M(string s) { if (s == null) throw new System.Exception($\"bad {s\"); } }");
            yield return ("lock and using around guards", "class C { void M(object o, string s) { lock (o) { if (s == null) { using (var x = ) { } } } } }");
            yield return ("local function with a guard and a missing body", "class C { void M() { void L(string s) { if (s == null) throw new System.Exception(); } void K(int x) } }");
            yield return ("span guards with a missing operand", "class C { void M(System.Span<int> s) { if (s.IsEmpty || s.Length == ) return; } }");
            yield return ("null conditional chain cut off", "class C { void M(C c) { if (c?.  == null) return; } }");
        }
    }
}
