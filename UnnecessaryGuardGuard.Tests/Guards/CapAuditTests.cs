using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Measurement only: each case prints every diagnostic and every site UGG sees, and asserts nothing.</summary>
    [Trait("Area", "CapAudit")]
    public sealed class CapAuditTests
    {
        private const string Tree =
            "public abstract class Node0 { }\n"
            + "public sealed class Leaf : Node0 { public bool IsInput { get; set; } }\n"
            + "public sealed class Node : Node0 { public List<Node0> Children { get; } = new List<Node0>(); }\n";

        [Fact]
        public Task C1CapInsideSwitchArmInLambdaAsync() => PrintAsync("C1", """
            private const int Cap = 4;
            private static bool Reads(Node n, int depth) => n.Children.Any(c => c switch { Leaf l => l.IsInput, Node m => depth < Cap && Reads(m, depth + 1), _ => false });
            """);

        [Fact]
        public Task C2CapInIfReturnFalseAsync() => PrintAsync("C2", """
            private const int Cap = 4;
            private static bool Reads(Node n, int depth)
            {
                if (depth >= Cap) return false;
                foreach (var c in n.Children)
                    if (c is Leaf { IsInput: true } || (c is Node m && Reads(m, depth + 1))) return true;
                return false;
            }
            """);

        [Fact]
        public Task C3CapInIfThatThrowsAsync() => PrintAsync("C3", """
            private const int Cap = 4;
            private static bool Reads(Node n, int depth)
            {
                if (depth > Cap) throw new InvalidOperationException();
                foreach (var c in n.Children)
                    if (c is Leaf { IsInput: true } || (c is Node m && Reads(m, depth + 1))) return true;
                return false;
            }
            """);

        [Fact]
        public Task C4NullGuardReturnFalseAsync() => PrintAsync("C4", """
            private static bool IsInput(Node? x, int depth)
            {
                if (x is null) return false;
                foreach (var c in x.Children)
                    if (c is Leaf { IsInput: true } || (c is Node m && IsInput(m, depth + 1))) return true;
                return false;
            }
            """);

        [Fact]
        public Task C5LiteralCapInIfReturnFalseAsync() => PrintAsync("C5", """
            private static bool Reads(Node n, int depth)
            {
                if (depth >= 4) return false;
                foreach (var c in n.Children)
                    if (c is Leaf { IsInput: true } || (c is Node m && Reads(m, depth + 1))) return true;
                return false;
            }
            """);

        private static async Task PrintAsync(string name, string members)
        {
            string source = GuardTestSupport.Wrap(members).Replace("using static H;\n", "using static H;\nusing System.Linq;\n", StringComparison.Ordinal) + Tree;
            var seen = new ConcurrentQueue<NarrowingSite>();
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(seen.Enqueue), source).ConfigureAwait(false);
            var text = new System.Text.StringBuilder();
            text.Append(CultureInfo.InvariantCulture, $"=== {name}: {all.Length} diagnostic(s)\n");
            foreach (var d in all.OrderBy(d => d.Location.SourceSpan.Start))
            {
                text.Append(CultureInfo.InvariantCulture, $"DIAG {d.Id} {d.Severity} {d.Location.GetLineSpan().StartLinePosition.Line + 1}: {d.GetMessage(CultureInfo.InvariantCulture)}\n");
            }

            text.Append(CultureInfo.InvariantCulture, $"--- {name}: {seen.Count} site(s)\n");
            foreach (var site in seen.OrderBy(s => s.Diagnostic.Location.SourceSpan.Start))
            {
                var p = site.Diagnostic.Properties;
                string Prop(string key) => p.TryGetValue(key, out var v) && v is not null ? v : string.Empty;
                text.Append(CultureInfo.InvariantCulture, $"SITE id={site.Diagnostic.Id} kind={Prop(DiagnosticProperties.SiteKind)} rule={site.Rule ?? Prop(DiagnosticProperties.SiteRule)} status={site.Status} failing={Prop(DiagnosticProperties.SiteFailing)} trace={Prop(DiagnosticProperties.SiteTrace)} value={Prop(DiagnosticProperties.SiteValue)} line={site.Diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1} code={Prop(DiagnosticProperties.SiteCode)}\n");
            }

            TestContext.Current.SendDiagnosticMessage("{0}", text.ToString());
            TestContext.Current.TestOutputHelper?.WriteLine(text.ToString());
        }
    }
}
