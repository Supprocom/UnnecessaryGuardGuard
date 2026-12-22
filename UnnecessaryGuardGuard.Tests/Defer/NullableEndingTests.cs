using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Defer
{
    /// <summary>A null check UGG proves unnecessary names the way out of the CS86xx its removal would leave, and the way works.</summary>
    public sealed class NullableEndingTests
    {
        private const string Check = "        if (name == null) { return 0; }\n";

        private const string WayA = "Delete this check and declare 'name' without '?'.";

        private const string WayB = "Delete this check and write 'name!' where the compiler then warns, with '// UGG override: UGG4003' and a Why: that says why it can't be null.";

        private const string Private = "#nullable enable\ninternal static class C\n{\n    private static int M(string? name)\n    {\n"
            + Check + "        return name.Length;\n    }\n\n    internal static int Use() => M(\"a\");\n}\n";

        // The compiler sees the field as maybe null at the call; UGG sees that it never is.
        private const string FromMarkedField = "#nullable enable\ninternal static class C\n{\n    private static readonly string? Known = \"a\";\n\n"
            + "    private static int M(string? name)\n    {\n" + Check + "        return name.Length;\n    }\n\n    internal static int Use() => M(Known);\n}\n";

        private const string FromInterface = "#nullable enable\ninternal static class C\n{\n    private interface IRead\n    {\n        int M(string? name);\n    }\n\n"
            + "    private sealed class Read : IRead\n    {\n    public int M(string? name)\n    {\n" + Check + "        return name.Length;\n    }\n    }\n\n"
            + "    internal static int Use() => new Read().M(\"a\");\n}\n";

        private static async Task<string> MessageAsync(string source)
        {
            var found = await AnalyzerHarness.RunAsync(source).ConfigureAwait(false);
            var finding = Assert.Single(found, d => d.Id.StartsWith("UGG1", StringComparison.Ordinal));
            return finding.GetMessage(CultureInfo.InvariantCulture);
        }

        private static async Task AssertCleanAsync(string source)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            Assert.DoesNotContain(compilation.GetDiagnostics(TestContext.Current.CancellationToken), d => d.Id.StartsWith("CS86", StringComparison.Ordinal) || d.Severity == DiagnosticSeverity.Error);
            var found = await AnalyzerHarness.RunAsync(source).ConfigureAwait(false);
            Assert.DoesNotContain(found, d => d.Id != "UGG0001");
        }

        [Fact]
        public async Task EveryWriteNonNullDeclareWithoutTheMarkAsync()
        {
            Assert.EndsWith(WayA, await MessageAsync(Private).ConfigureAwait(false), StringComparison.Ordinal);

            await AssertCleanAsync(Private.Replace(Check, string.Empty, StringComparison.Ordinal).Replace("string? name", "string name", StringComparison.Ordinal)).ConfigureAwait(false);
        }

        [Fact]
        public async Task AMaybeNullWriteTakesTheOverriddenForgivenessAsync()
        {
            Assert.EndsWith(WayB, await MessageAsync(FromMarkedField).ConfigureAwait(false), StringComparison.Ordinal);

            var followed = FromMarkedField.Replace(Check, string.Empty, StringComparison.Ordinal).Replace(
                "        return name.Length;\n",
                "        // UGG override: UGG4003\n        // Why: the one caller passes a field that holds \"a\".\n        return name!.Length;\n",
                StringComparison.Ordinal);
            await AssertCleanAsync(followed).ConfigureAwait(false);
        }

        [Fact]
        public async Task ASignatureAnInterfaceGivesTakesTheOverriddenForgivenessAsync()
        {
            Assert.EndsWith(WayB, await MessageAsync(FromInterface).ConfigureAwait(false), StringComparison.Ordinal);

            var followed = FromInterface.Replace(Check, string.Empty, StringComparison.Ordinal).Replace(
                "        return name.Length;\n",
                "        // UGG override: UGG4003\n        // Why: the one caller passes a literal.\n        return name!.Length;\n",
                StringComparison.Ordinal);
            await AssertCleanAsync(followed).ConfigureAwait(false);
        }
    }
}
