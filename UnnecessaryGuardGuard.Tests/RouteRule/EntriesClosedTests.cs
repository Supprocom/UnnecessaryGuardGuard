using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RouteRule
{
    /// <summary>
    /// Prove(guard, AssumeEntriesClosed): every externally visible member of a packable library is taken as called only from inside the
    /// compilation, so caller facts apply as for a private member. Strict takes the entries as open. The mode emits no Info.
    /// </summary>
    [Trait("Area", "RouteRule")]
    public sealed class EntriesClosedTests
    {
        private const string Guard = "if (x < 0) throw new InvalidOperationException();";

        private const string Library =
            "using System;\npublic static class Lib\n{\n    public static string M(int x) { " + Guard + " return \"ok\"; }\n    static string Caller() { return M(3); }\n}\n";

        private static readonly string[] ClassOne = { "UGG1001", "UGG1002", "UGG1003" };

        private static async Task<string[]> OnGuardAsync(RouteMode mode, bool packable)
        {
            var options = new HarnessOptions { IsPackable = packable };
            var diagnostics = await AnalyzerHarness.RunAsync(options, new UggAnalyzer(mode), Library).ConfigureAwait(false);
            int start = Library.IndexOf(Guard, StringComparison.Ordinal);
            var span = TextSpan.FromBounds(start, start + Guard.Length);
            return diagnostics.Where(d => d.Location.SourceSpan.OverlapsWith(span)).Select(d => d.Id).ToArray();
        }

        [Fact]
        public async Task StrictTakesThePublicMethodOfAPackableLibraryAsCalledFromOutsideAsync()
        {
            string[] ids = await OnGuardAsync(RouteMode.Strict, packable: true).ConfigureAwait(true);
            Assert.DoesNotContain(ids, id => ClassOne.Contains(id, StringComparer.Ordinal));
            Assert.DoesNotContain(ids, id => string.Equals(id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal));
        }

        [Fact]
        public async Task AssumeEntriesClosedAppliesTheCallersFactsAsForAPrivateMethodAsync()
        {
            string[] ids = await OnGuardAsync(RouteMode.AssumeEntriesClosed, packable: true).ConfigureAwait(true);
            Assert.Contains(ids, id => string.Equals(id, DiagnosticIds.NeverFires, StringComparison.Ordinal));
            Assert.DoesNotContain(ids, id => string.Equals(id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal));
        }

        [Fact]
        public async Task AProjectThatIsNotPackableEmitsInfoOnPublicEntryInStrictAndErrorInClosedAsync()
        {
            string[] strict = await OnGuardAsync(RouteMode.Strict, packable: false).ConfigureAwait(true);
            string[] closed = await OnGuardAsync(RouteMode.AssumeEntriesClosed, packable: false).ConfigureAwait(true);
            Assert.DoesNotContain(strict, id => ClassOne.Contains(id, StringComparer.Ordinal));
            Assert.Contains(strict, id => string.Equals(id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal));
            Assert.Contains(closed, id => string.Equals(id, DiagnosticIds.NeverFires, StringComparison.Ordinal));
        }
    }
}
