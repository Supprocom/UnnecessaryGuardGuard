using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Determinism
{
    // Scratch, not committed. One thread, a forced order, the dial places saved.
    public sealed class ZzForced
    {
        private const string Out = "/home/claude/data/unnecessaryguardguard/b4-d22/forced/";
        private static readonly string Label = Environment.GetEnvironmentVariable("UGG_PLACES_LABEL")!;

        // backward: the files in the opposite order, both as listed and as sorted by path (their names get a number in front).
        private static CSharpCompilation Compile(bool backward)
        {
            var root = "/home/claude/ugg-wt-d22-base/UnnecessaryGuardGuard";
            var paths = Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories)
                .Where(path => !path.Contains("/obj/", StringComparison.Ordinal) && !path.Contains("/bin/", StringComparison.Ordinal))
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToList();
            var trees = paths.Select((path, i) => CSharpSyntaxTree.ParseText(File.ReadAllText(path), new CSharpParseOptions(LanguageVersion.Latest),
                (backward ? paths.Count - i : i + 1).ToString("D5", CultureInfo.InvariantCulture) + "/" + path.Substring(root.Length + 1))).ToList();
            if (backward)
            {
                trees.Reverse();
            }

            var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                .Where(path => !string.Equals(Path.GetFileNameWithoutExtension(path), "UnnecessaryGuardGuard", StringComparison.Ordinal))
                .OrderBy(path => path, StringComparer.Ordinal)
                .Select(path => MetadataReference.CreateFromFile(path));
            return CSharpCompilation.Create("UnnecessaryGuardGuard", trees, references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable, allowUnsafe: true));
        }

        private static string Plain(string text) => Regex.Replace(text, "[0-9]{5}/", string.Empty);

        private static void Save(string name, IEnumerable<string> lines)
            => File.WriteAllLines(Out + Label + "-" + name + ".txt", lines.Select(Plain).Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal));

        // Every method of the source asked for its fact and its purity, forward or backward; "unlisted" asks them all first with no list.
        [Theory]
        [InlineData("forward", false, false)]
        [InlineData("backward", true, false)]
        [InlineData("unlisted-first", false, true)]
        public void AskEveryMethod(string name, bool backward, bool unlistedFirst)
        {
            var compilation = Compile(backward: false);
            var methods = compilation.SyntaxTrees.SelectMany(tree =>
            {
                var model = compilation.GetSemanticModel(tree);
                return tree.GetRoot().DescendantNodes().OfType<BaseMethodDeclarationSyntax>().Select(node => (IMethodSymbol)model.GetDeclaredSymbol(node)!);
            }).ToList();
            if (backward)
            {
                methods.Reverse();
            }

            var facts = new CompilationFacts(compilation, isPackable: true, AnalysisLimits.Defaults);
            var dials = new DialHits();
            var failed = 0;
            void AskAll()
            {
                foreach (var method in methods)
                {
                    try
                    {
                        _ = facts.FactOf(method);
                        _ = facts.IsPure(method);
                    }
                    catch (Exception)
                    {
                        failed++;
                    }
                }
            }

            var thread = new Thread(() =>
            {
                if (unlistedFirst)
                {
                    AskAll();
                }

                using (dials.Enter())
                {
                    AskAll();
                }
            }, 256 * 1024 * 1024);
            thread.Start();
            thread.Join();
            var rows = dials.Sites.Select(site => site.Kind + " " + site.Tree.FilePath + " " + site.Span).ToList();
            Save("asked-" + name, rows);
            File.WriteAllText(Out + Label + "-asked-" + name + ".count", $"methods {methods.Count}, failed {failed}, depth places {dials.Sites.Count(s => s.Kind == DialKind.CrossMethodDepth)}, all places {rows.Count}\n");
        }

        // The analyzer itself, sequential, with the files in one order and then in the other.
        [Theory]
        [InlineData("forward", false)]
        [InlineData("backward", true)]
        public async Task AnalyzeAsync(string name, bool backward)
        {
            var compilation = Compile(backward);
            var options = HarnessOptions.Default with { IsPackable = true, AssemblyName = "UnnecessaryGuardGuard" };
            var seen = new ConcurrentQueue<NarrowingSite>();
            var with = new CompilationWithAnalyzersOptions(AnalyzerHarness.AnalyzerOptionsFor(compilation, options), null, false, logAnalyzerExecutionTime: false, reportSuppressedDiagnostics: false);
            var found = await compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer(seen.Enqueue)), with)
                .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            AnalyzerHarness.FailOnAnalyzerCrash(found);
            Save("analyzed-" + name, seen.Where(s => s.Dial is not null).Select(s => s.Dial!.DialName + " " + s.Dial.Location.GetLineSpan()));
            Save("findings-" + name, found.Select(d => d.Id + " " + d.Severity + " " + d.Location.GetLineSpan() + " " + d.GetMessage(CultureInfo.InvariantCulture)));
        }
    }
}
