#pragma warning disable CA1305, CA1307, CA1849, MA0006, MA0074, xUnit1030, CA2007, CA1031, MA0004, MA0011, MA0001, CA1311, CA1310, IDE0005, VSTHRD103, VSTHRD200, xUnit1051, MA0048
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests
{
    public sealed class ProbeTmp
    {
        [Fact]
        public async Task DumpTmpAsync()
        {
            var outPath = Environment.GetEnvironmentVariable("B5_OUT");
            if (string.IsNullOrEmpty(outPath)) { return; }
            var src = """
                using System.Collections.Generic;
                using System.Linq;

                public static class Gates
                {
                    private const int MaxBatch = 256;

                    public static int Bucket(ulong size) => size switch
                    {
                        < 4UL => 0,
                        _ => 1,
                    };

                    public static bool WithinBatch(int count, IEnumerable<string> parts)
                    {
                        if (count > 4096)
                        {
                            return false;
                        }

                        bool small = count <= MaxBatch;
                        return small && parts.Where(p => p.Length > 1).Any();
                    }
                }
                """;
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UnnecessaryGuardGuard.UggAnalyzer(), src);
            File.WriteAllLines(outPath, all.Select(d => $"{d.Id} {d.Severity} L{d.Location.GetLineSpan().StartLinePosition.Line + 1}: {d.GetMessage()}"));
        }
    }
}
