using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A check on the fallback value itself (<c>var q = p ?? Default; if (q &lt; 1) throw ... q</c>): when the default is a constant that trips the check,
    /// the throw runs on every path where the default is taken, so the fallback is on record. A default that passes the check, or one that is not a
    /// constant, leaves it an Info.
    /// </summary>
    public sealed class ConditionDefaultTests
    {
        [Theory]
        [InlineData("a default that trips the check", "private const int Default = 0;\npublic void M(int? p) { var q = p ?? Default; if (q < 1) throw new ArgumentException(\"bad \" + q); }", null)]
        [InlineData("a literal default that trips the check", "public void M(int? p) { var q = p ?? 0; if (q < 1) throw new ArgumentException(\"bad \" + q); }", null)]
        [InlineData("a pattern check", "private const int Default = 0;\npublic void M(int? p) { var q = p ?? Default; if (q is < 1) throw new ArgumentException(\"bad \" + q); }", null)]
        [InlineData("a range check the default trips", "private const double Default = 0.0;\npublic void M(double? p) { var q = p ?? Default; if (!(q > 0.0 && q <= 1.0)) throw new ArgumentException(\"bad \" + q); }", null)]
        [InlineData("a default that passes the check", "private const int Default = 5;\npublic void M(int? p) { var q = p ?? Default; if (q < 1) throw new ArgumentException(\"bad \" + q); }", "reached only under a condition [if (q < 1)]")]
        [InlineData("a range check the default passes", "private const double Default = 0.5;\npublic void M(double? p) { var q = p ?? Default; if (!(q > 0.0 && q <= 1.0)) throw new ArgumentException(\"bad \" + q); }", "reached only under a condition [if (!(q > 0.0 && q <= 1.0))]")]
        [InlineData("a default that is not a constant", "private static readonly int Default = 0;\npublic void M(int? p) { var q = p ?? Default; if (q < 1) throw new ArgumentException(\"bad \" + q); }", "reached only under a condition [if (q < 1)]")]
        [InlineData("a check on something else", "private const int Default = 0;\npublic void M(int? p, int other) { var q = p ?? Default; if (other < 1) throw new ArgumentException(\"bad \" + q); }", "reached only under a condition [if (other < 1)]")]
        public async Task ADefaultThatTripsTheCheckIsOnRecordAsync(string kind, string member, string? infoText)
        {
            Assert.NotEmpty(kind);
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            var found = diagnostics.Where(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal)).ToList();
            if (infoText is null)
            {
                Assert.True(found.Count == 0, string.Join(" | ", found.Select(d => d.Severity + " " + d.Properties["UggSiteFlow"])));
                return;
            }

            var one = Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Info, one.Severity);
            Assert.Contains(infoText, one.Properties["UggSiteFlow"], StringComparison.Ordinal);
        }
    }
}
