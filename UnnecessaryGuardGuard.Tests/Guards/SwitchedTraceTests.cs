using System.Linq;
using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A trace may sit behind a switch that turns it off entirely when the switch comes from the code base's own configuration.
    /// A switch fixed in code (a const, a literal) or one nothing configures does not make the branch traced.
    /// </summary>
    public sealed class SwitchedTraceTests
    {
        private const string Helpers =
            "public sealed class Logger { public void LogWarning(string m) { Console.Error.WriteLine(m); } }\n"
            + "private readonly Logger _log = new Logger();\n"
            + "private readonly Options _options = new Options();\n"
            + "private bool _flag;\n"
            + "private const bool Log = false;\n"
            + "private const bool On = true;\n";

        private const string Types =
            "}\n[UnnecessaryGuardGuard.Configuration] public sealed class Options { public bool LogSkippedRows { get; set; } public bool LogSkippedRowsDefaultOff { get; set; } = false; public int Level { get; set; } public Mode Mode { get; set; } }\n"
            + "public enum Mode { Quiet, Verbose }\n"
            + "namespace UnnecessaryGuardGuard { public sealed class ConfigurationAttribute : Attribute { } }\n\n"
            + "public class Unused\n{\n";

        public static TheoryData<string, string, string> Rows()
        {
            var data = new TheoryData<string, string, string>();
            foreach (var (name, trace) in new[] { ("log", "_log.LogWarning(\"skip\");"), ("throw", "throw new ArgumentException(\"skip\");") })
            {
                data.Add(name + " unswitched", trace, string.Empty);
                data.Add(name + " config switch", "if (_options.LogSkippedRows) " + trace, string.Empty);
                data.Add(name + " default-off config switch", "if (_options.LogSkippedRowsDefaultOff) " + trace, string.Empty);
                data.Add(name + " negated config switch", "if (!_options.LogSkippedRows) " + trace, string.Empty);
                data.Add(name + " const switch", "if (Log) " + trace, "UGG3105");
                data.Add(name + " literal switch", "if (false) " + trace, "UGG3105");
                data.Add(name + " non-config switch", "if (_flag) " + trace, "UGG3105");
                data.Add(name + " config and false switch", "if (_options.LogSkippedRows && false) " + trace, "UGG3105");
                data.Add(name + " config or true switch", "if (_options.LogSkippedRows || true) " + trace, string.Empty);
                data.Add(name + " config or const true switch", "if (_options.LogSkippedRows || On) " + trace, string.Empty);
                data.Add(name + " literal true", "if (true) " + trace, string.Empty);
                data.Add(name + " const true", "if (On) " + trace, string.Empty);
                data.Add(name + " negated const false", "if (!Log) " + trace, string.Empty);
                data.Add(name + " else of const false", "if (Log) { } else " + "{ " + trace + " }", string.Empty);
                data.Add(name + " else of const true", "if (On) { } else " + "{ " + trace + " }", "UGG3105");
                data.Add(name + " config threshold switch", "if (_options.Level > 1) " + trace, string.Empty);
                data.Add(name + " config enum switch", "if (_options.Mode == Mode.Verbose) " + trace, string.Empty);
                data.Add(name + " config and threshold switch", "if (_options.LogSkippedRows && _options.Level > 1) " + trace, string.Empty);
                data.Add(name + " config and non-config switch", "if (_options.LogSkippedRows && _flag) " + trace, "UGG3105");
            }

            data.Add("both arms trace", "if (row.Length > 5) throw new ArgumentException(\"skip\"); else _log.LogWarning(\"skip\");", string.Empty);
            data.Add("one data-conditional arm traces", "if (row.Length > 5) _log.LogWarning(\"skip\");", "UGG3105");
            return data;
        }

        [Theory]
        [MemberData(nameof(Rows))]
        public async Task ASwitchedTraceCountsOnlyWhenTheCodeBasesConfigurationHoldsTheSwitchAsync(string row, string trace, string reported)
        {
            var members = Helpers
                + "public void M(string[] rows) { foreach (var row in rows) { if (row.Length == 0) { " + trace + " continue; } Use(); } }\n"
                + Types;
            var diagnostics = await GuardDiagnosticsAsync(members).ConfigureAwait(true);
            Assert.True(
                string.Equals(reported, string.Join(",", diagnostics.Select(d => d.Id)), System.StringComparison.Ordinal),
                row + ": got " + string.Join(",", diagnostics.Select(d => d.Id + "/" + d.Severity)));
        }
    }
}
