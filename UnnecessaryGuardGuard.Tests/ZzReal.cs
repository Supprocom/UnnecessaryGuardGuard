using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests
{
    // Scratch, not committed: the whole analyzer on one method with many stores and many callers in many files.
    public sealed class ZzReal
    {
        [Fact]
        public async Task RepeatAsync()
        {
            var sources = new List<string>();
            var body = string.Concat(Enumerable.Range(0, 300).Select(i => string.Create(CultureInfo.InvariantCulture, $"int v{i} = a + {i}; if (v{i} < 0) return; ")));
            sources.Add("using System; public static partial class S { internal static int Store(int a) { if (a < 0) throw new ArgumentException(); " + body + "return Last(a); } private static int Last(int b) => b; }");
            for (var f = 0; f < 40; f++)
            {
                sources.Add(string.Create(CultureInfo.InvariantCulture, $"public static partial class S {{ public static int Call{f}(int x) {{ if (x < 0) return 0; var r = Store({f}); if (r < 0) return 1; return Store(x); }} }}"));
            }

            var watch = Stopwatch.StartNew();
            var failures = new List<string>();
            var runs = 0;
            while (runs < 50 && watch.Elapsed < TimeSpan.FromMinutes(6))
            {
                runs++;
                var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, sources.ToArray());
                var found = await AnalyzerHarness.CompileAndAnalyzeAsync(compilation, HarnessOptions.Default, System.Collections.Immutable.ImmutableArray.Create<Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer>(new UggAnalyzer()));
                failures.AddRange(found.Item2.Where(d => d.Id.StartsWith("AD", StringComparison.Ordinal)).Select(d => d.GetMessage(CultureInfo.InvariantCulture).Split('\n')[0]).Take(1));
            }

            System.IO.File.WriteAllText(System.IO.Path.Combine(AppContext.BaseDirectory, "zz-real.txt"), runs + " runs, " + failures.Count + " with AD0001\n" + string.Join("\n", failures.Distinct()));
        }
    }
}
