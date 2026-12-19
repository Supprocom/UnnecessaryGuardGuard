using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A <c>??</c> whose left operand is also passed on (<c>Record(x?.Limit)</c> beside <c>x?.Limit ?? 4096</c>) shows the absence
    /// wherever that value goes: traced when every passing on ends in a print, a log or a throw; Info when one can't be followed to its
    /// end; a Warning only when each is followed to its end without a sink.
    /// </summary>
    public sealed class PassedOnOperandTests
    {
        private const string Types =
            "public sealed class Exec { public int? Limit { get; set; } }\n"
            + "public interface IRecorder { void Record(int? value); }\n"
            + "private readonly List<int?> _kept = new List<int?>();\n"
            + "private readonly bool _verbose = false;\n"
            + "private void Record(int? v) { if (_verbose) Console.WriteLine(v); }\n"
            + "private void RecordAlways(int? v) { Console.WriteLine(v); }\n";

        [Theory]
        [InlineData("public int M(Exec? execution) { Console.WriteLine(execution?.Limit); return execution?.Limit ?? 4096; }", null)]
        [InlineData("public int M(Exec? execution) { _kept.Add(execution?.Limit); return execution?.Limit ?? 4096; }", DiagnosticSeverity.Warning)]
        [InlineData("public int M(Exec? execution, IRecorder recorder) { recorder.Record(execution?.Limit); return execution?.Limit ?? 4096; }", DiagnosticSeverity.Info)]
        // Printed before the coalesce on every path where it may be null: the default is on record (the rule of CC-1380..1389), whatever else is done with the operand.
        [InlineData("public int M(Exec? execution, IRecorder recorder) { Console.WriteLine(execution?.Limit); recorder.Record(execution?.Limit); return execution?.Limit ?? 4096; }", null)]
        [InlineData("public int M(Exec? execution) { return execution?.Limit ?? 4096; }", DiagnosticSeverity.Warning)]
        [InlineData("public int M(Exec? execution) { var first = execution?.Limit ?? 4096; var second = execution?.Limit ?? 4096; return first + second; }", DiagnosticSeverity.Warning)]
        [InlineData("public int M(Exec? execution) { Record(execution?.Limit); return execution?.Limit ?? 4096; }", DiagnosticSeverity.Info)]
        [InlineData("public int M(Exec? execution) { RecordAlways(execution?.Limit); return execution?.Limit ?? 4096; }", null)]
        [InlineData("public int M(Exec? execution) { Console.WriteLine(execution?.Limit); _kept.Add(execution?.Limit); return execution?.Limit ?? 4096; }", null)]
        public async Task ACoalesceWhoseLeftOperandIsPassedOnIsJudgedByWhereItGoesAsync(string member, DiagnosticSeverity? expected)
        {
            var diagnostics = await GuardDiagnosticsAsync(Types + member).ConfigureAwait(true);
            var found = diagnostics.Where(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal)).ToList();
            if (expected is null)
            {
                Assert.Empty(found);
                return;
            }

            Assert.NotEmpty(found);
            Assert.All(found, d => Assert.Equal(expected, d.Severity));
        }
    }
}
