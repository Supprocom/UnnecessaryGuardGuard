using System;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests
{
    // SCRATCH (d5): not committed. Runs UGG on every *.cs in UGG_PROBE_DIR, writes <name>.out to UGG_PROBE_OUT; runs Probe.Run() when present.
    public sealed class D5ProbeScratch
    {
        [Fact]
        [Trait("Lane", "D5Probe")]
        public async Task Probe()
        {
            string? dir = Environment.GetEnvironmentVariable("UGG_PROBE_DIR");
            string? outDir = Environment.GetEnvironmentVariable("UGG_PROBE_OUT");
            if (dir is null || outDir is null) { return; }
            Directory.CreateDirectory(outDir);
            foreach (string f in Directory.GetFiles(dir, "*.cs").OrderBy(x => x, StringComparer.Ordinal))
            {
                string src = File.ReadAllText(f);
                var sb = new StringBuilder();
                try
                {
                    var options = HarnessOptions.Default with { AssemblyName = "CanonicalCaseAssembly", OutputKind = OutputKind.DynamicallyLinkedLibrary };
                    var comp = AnalyzerHarness.Compile(options, src);
                    var errs = AnalyzerHarness.CompilerErrors(comp);
                    foreach (var e in errs) { sb.AppendLine("COMPILE-ERROR " + e); }
                    var diags = await AnalyzerHarness.RunOnAsync(comp, options, new UnnecessaryGuardGuard.UggAnalyzer());
                    foreach (var d in diags.Where(d => d.Id != UnnecessaryGuardGuard.DiagnosticIds.Summary).OrderBy(d => d.Location.SourceSpan.Start))
                    {
                        var ls = d.Location.GetLineSpan().StartLinePosition.Line + 1;
                        sb.AppendLine($"DIAG {d.Id} {d.Severity} L{ls}: {d.GetMessage()}");
                    }
                    if (src.Contains("class Probe") && errs.IsEmpty)
                    {
                        using var ms = new MemoryStream();
                        var er = comp.Emit(ms);
                        if (!er.Success) { sb.AppendLine("EMIT-FAIL " + string.Join(";", er.Diagnostics.Where(x => x.Severity == DiagnosticSeverity.Error))); }
                        else
                        {
                            var asm = Assembly.Load(ms.ToArray());
                            var t = asm.GetTypes().First(x => x.Name == "Probe");
                            try { sb.AppendLine("RUN " + t.GetMethod("Run")!.Invoke(null, null)); }
                            catch (TargetInvocationException ex) { sb.AppendLine("RUN-THROWS " + ex.InnerException!.GetType().Name + ": " + ex.InnerException.Message); }
                        }
                    }
                }
                catch (Exception ex) { sb.AppendLine("PROBE-EXC " + ex); }
                File.WriteAllText(Path.Combine(outDir, Path.GetFileName(f) + ".out"), sb.ToString());
            }
        }
    }
}
