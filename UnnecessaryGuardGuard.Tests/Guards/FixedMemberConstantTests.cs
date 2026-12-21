using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A read of a static readonly field or get-only auto-property is a constant replacement (a Warning) only when nothing changes it after
    /// its initialiser: no other write, no reflection route in the code, an immutable value or a collection nobody writes to. Each
    /// condition has a twin that fails it and is only an Info.
    /// </summary>
    public sealed class FixedMemberConstantTests
    {
        private const string Fixed = "public static IReadOnlyList<string> Names { get; } = Array.AsReadOnly(new[] { \"a\", \"b\" });\n";

        private const string Replace = "public static IReadOnlyList<string> Pick(IReadOnlyList<string>? given) => given ?? Names;\n";

        private static async Task<DiagnosticSeverity> SeverityAsync(string members)
        {
            var diagnostics = await GuardDiagnosticsAsync(members).ConfigureAwait(true);
            return Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3103", System.StringComparison.Ordinal)).Severity;
        }

        [Fact]
        public async Task AReadOnlyCollectionNobodyWritesToIsAConstantReplacementAsync() =>
            Assert.Equal(DiagnosticSeverity.Warning, await SeverityAsync(Fixed + Replace).ConfigureAwait(true));

        [Fact]
        public async Task AViewOfTheCollectionThatIsCastToAWritableInterfaceAndWrittenIsOnlyAnInfoAsync() =>
            Assert.Equal(
                DiagnosticSeverity.Info,
                await SeverityAsync(Fixed + "public static void Touch() { ((IList<string>)Names)[0] = \"z\"; }\n" + Replace).ConfigureAwait(true));

        [Fact]
        public async Task AViewOfTheCollectionPassedToACalleeThatTakesAWritableInterfaceIsOnlyAnInfoAsync() =>
            Assert.Equal(
                DiagnosticSeverity.Info,
                await SeverityAsync(Fixed + "public static void Fill(IList<string> into) { into.Add(\"b\"); }\npublic static void Touch() { Fill((IList<string>)Names); }\n" + Replace).ConfigureAwait(true));

        [Fact]
        public async Task ACollectionTypedWithAnAddMethodIsOnlyAnInfoAsync() =>
            Assert.Equal(
                DiagnosticSeverity.Info,
                await SeverityAsync("public static IList<string> Names { get; } = Array.AsReadOnly(new[] { \"a\", \"b\" });\npublic static void Touch() { Names.Add(\"b\"); }\npublic static IList<string> Pick(IList<string>? given) => given ?? Names;\n").ConfigureAwait(true));

        [Fact]
        public async Task AnArrayNobodyWritesAnElementOfIsAConstantReplacementAsync() =>
            Assert.Equal(
                DiagnosticSeverity.Warning,
                await SeverityAsync("private static readonly int[] Tags = [1, 2];\npublic static int[] Pick(int[]? given) => given ?? Tags;\n").ConfigureAwait(true));

        [Fact]
        public async Task AnArrayWhoseElementAMethodWritesIsOnlyAnInfoAsync() =>
            Assert.Equal(
                DiagnosticSeverity.Info,
                await SeverityAsync("private static readonly int[] Tags = [1, 2];\npublic static void Touch() { Tags[0] = 9; }\npublic static int[] Pick(int[]? given) => given ?? Tags;\n").ConfigureAwait(true));

        [Fact]
        public async Task AFieldAssignedInAStaticConstructorIsOnlyAnInfoAsync() =>
            Assert.Equal(
                DiagnosticSeverity.Info,
                await SeverityAsync("public static readonly IReadOnlyList<string> Names = Array.AsReadOnly(new[] { \"a\", \"b\" });\nstatic C() { Names = Array.AsReadOnly(new[] { \"c\" }); }\n" + Replace).ConfigureAwait(true));

        [Fact]
        public async Task AMemberAReflectionCallInTheCodeCanReachIsOnlyAnInfoAsync() =>
            Assert.Equal(
                DiagnosticSeverity.Info,
                await SeverityAsync(Fixed + Replace + "public static object? Peek() => typeof(C).GetProperty(\"Names\")!.GetValue(null);\n").ConfigureAwait(true));
    }
}
