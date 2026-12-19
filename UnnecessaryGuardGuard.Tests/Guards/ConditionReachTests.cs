using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A fallback that reaches a print only under a condition: traced when the condition is the code base's own configuration switch or holds
    /// wherever the default is taken (it is implied by the null); a Warning when the condition is fixed in code, true or false (a literal or a const is no switch);
    /// an Info when anything else decides it.
    /// </summary>
    public sealed class ConditionReachTests
    {
        private const string Helpers =
            "private readonly Options _options = new Options();\n"
            + "private bool _flag;\n"
            + "private const bool On = true;\n"
            + "private const bool Off = false;\n";

        private const string Types =
            "}\n[UnnecessaryGuardGuard.Configuration] public sealed class Options { public bool LogSkippedRows { get; set; } }\n"
            + "namespace UnnecessaryGuardGuard { public sealed class ConfigurationAttribute : Attribute { } }\n\n"
            + "public class Unused\n{\n";

        [Theory]
        [InlineData("a configuration switch", "if (_options.LogSkippedRows) Console.WriteLine(v);", null, "")]
        [InlineData("implied by the null: is null", "if (p is null) Console.WriteLine(v);", null, "")]
        [InlineData("implied by the null: == null", "if (p == null) Console.WriteLine(v);", null, "")]
        [InlineData("implied by the null: else of is not null", "if (p is not null) { Use(); } else { Console.WriteLine(v); }", null, "")]
        [InlineData("implied by the null: or", "if (p is null || _flag) Console.WriteLine(v);", null, "")]
        [InlineData("fixed true in code", "if (true) Console.WriteLine(v);", DiagnosticSeverity.Warning, "flow=dropped")]
        [InlineData("fixed false in code", "if (false) Console.WriteLine(v);", DiagnosticSeverity.Warning, "flow=dropped")]
        [InlineData("const true", "if (On) Console.WriteLine(v);", DiagnosticSeverity.Warning, "flow=dropped")]
        [InlineData("const false", "if (Off) Console.WriteLine(v);", DiagnosticSeverity.Warning, "flow=dropped")]
        [InlineData("else of a const false", "if (Off) { Use(); } else { Console.WriteLine(v); }", DiagnosticSeverity.Warning, "flow=dropped")]
        [InlineData("another condition", "if (_flag) Console.WriteLine(v);", DiagnosticSeverity.Info, "reached only under a condition [if (_flag)]")]
        // Where the value is used only when p is not null, the default is never used: no finding (the rule of CC-1380..1389: no null path reaches a use).
        [InlineData("used only when p is not null", "if (p is not null) Console.WriteLine(v);", null, "")]
        [InlineData("a loop", "foreach (var k in new[] { 1 }) { Console.WriteLine(v); }", DiagnosticSeverity.Info, "reached only under a condition [ForEachStatement]")]
        public async Task ACondtionIsJudgedByWhatDecidesItAsync(string condition, string body, DiagnosticSeverity? expected, string expectedText)
        {
            Assert.NotEmpty(condition);
            var member = Helpers + "public void M(string? p) { var v = p ?? \"d\"; " + body + " }\n" + Types;
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            var found = diagnostics.Where(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal)).ToList();
            if (expected is null)
            {
                Assert.True(found.Count == 0, string.Join(" | ", found.Select(d => d.Severity + " " + d.GetMessage(System.Globalization.CultureInfo.InvariantCulture))));
                return;
            }

            var one = Assert.Single(found);
            Assert.Equal(expected, one.Severity);
            Assert.Contains(expectedText, one.Properties["UggSiteFlow"], StringComparison.Ordinal);
        }
    }
}
