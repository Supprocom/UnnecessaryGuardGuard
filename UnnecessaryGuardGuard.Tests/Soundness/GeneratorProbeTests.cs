using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>Probe for the generator: asserts nothing, writes the Class 1 reports of two program bodies to the file named by UGG_PROBE_FILE.</summary>
    [Trait("Area", "GeneratorProbe")]
    public sealed class GeneratorProbeTests
    {
        [Fact]
        public async Task ProbeWhetherAnEarlierGuardHidesALaterCallGuardAsync()
        {
            ProgramSpec WithGuard(string name) => Build(name, withGuard: true);
            ProgramSpec WithoutGuard(string name) => Build(name, withGuard: false);
            var programs = new[] { WithGuard("PA"), WithoutGuard("PB") };
            var programSpans = new List<ProgramSpan>();
            string source = ProgramRenderer.RenderBatch(programs, new List<PartSpan>(), programSpans);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            var text = new StringBuilder();
            foreach (ProgramSpan span in programSpans)
            {
                text.Append("== ").Append(span.Program.Name).Append(string.Equals(span.Program.Name, "PA", StringComparison.Ordinal) ? " (guard, then ThrowIfNull(e1))" : " (ThrowIfNull(e1) only)").Append('\n');
                foreach (Diagnostic d in diagnostics.Where(d => d.Id.StartsWith("UGG1", StringComparison.Ordinal) && span.Contains(d.Location.SourceSpan.Start)))
                {
                    text.Append(d.Id).Append(" at ").Append(source.AsSpan(d.Location.SourceSpan.Start, d.Location.SourceSpan.Length))
                        .Append(" : ").Append(d.GetMessage(CultureInfo.InvariantCulture)).Append('\n');
                }
            }

            if (Environment.GetEnvironmentVariable("UGG_PROBE_FILE") is { Length: > 0 } file)
            {
                await System.IO.File.WriteAllTextAsync(file, text.ToString() + "\n" + source, TestContext.Current.CancellationToken).ConfigureAwait(true);
            }
        }

        private static ProgramSpec Build(string name, bool withGuard)
        {
            var items = new List<ProgramItem>
            {
                new RawItem("string[] sa = new string[1 + (k[i] & 1)]; if (k[i] > 0) sa[0] = \"a\"; string e1 = sa[0];"),
            };
            if (withGuard)
            {
                items.Add(new GuardItem(new List<string> { "e1 is null" }, "continue;"));
            }

            items.Add(new CallGuardItem("ArgumentNullException.ThrowIfNull(e1)"));
            items.Add(new RawItem("result[i] = (double)(e1 is null ? 0 : e1.Length);"));
            return new ProgramSpec(name, "double", items) { Shape = "probe" };
        }
    }
}
