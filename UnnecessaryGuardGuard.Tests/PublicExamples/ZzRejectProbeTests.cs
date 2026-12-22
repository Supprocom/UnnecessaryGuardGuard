using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.PublicExamples
{
    public sealed class ZzRejectProbeTests
    {
        [Fact]
        public async Task ProbeAsync()
        {
            string[] members =
            [
                "public static bool M(object? o) { if (o == null) return false; return true; }",
                "public static string? M(object? o) { if (o == null) return null; return \"a\"; }",
                "public static string? M(string s) { try { return int.Parse(s).ToString(); } catch (System.FormatException) { return null; } }",
                "public static bool M(string s) { try { _ = int.Parse(s); return true; } catch (System.FormatException) { return false; } }",
                "public static bool M(object? o) => o == null ? false : o.GetHashCode() > 0;",
                "public static string? M(int i) => i switch { int.MaxValue => \"a\", _ => null };",
                "private static int _n; public static string? M(int[] data, int at) { if (at >= data.Length) return null; _n += data[at]; return \"a\"; }",
                "public static int? M(int n) { if (n > 4096) return null; return n; }",
            ];
            var lines = new System.Collections.Generic.List<string>();
            foreach (var member in members)
            {
                var found = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), "public static class C\n{\n    " + member + "\n}\n").ConfigureAwait(true);
                lines.Add(member + " => " + string.Join(", ", found.Where(d => d.Id.StartsWith("UGG3", System.StringComparison.Ordinal)).Select(d => d.Id + " " + d.Severity)));
            }

            await File.WriteAllLinesAsync("/home/claude/data/unnecessaryguardguard/b4-d19/reject-probe.txt", lines, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }
    }
}
