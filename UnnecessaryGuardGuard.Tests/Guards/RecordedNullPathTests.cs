using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// The walk over the method's control flow graph (RecordedNullPath) has no step cap: it is bounded by the graph (a block, a null state and
    /// a recorded flag are queued once). A loop, with its back edge, ends; and a [Conditional] call is a record only where its symbol is defined.
    /// </summary>
    public sealed class RecordedNullPathTests
    {
        private static async Task<int> Ugg3103Async(string members, string prefix = "")
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, prefix + Wrap(members)).ConfigureAwait(true);
            return all.Count(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
        }

        [Fact]
        public async Task ALoopThatRunsItsBodyOnceAndLogsOnTheNullPathEndsAndIsTracedAsync() =>
            Assert.Equal(0, await Ugg3103Async("public int M(int? p, bool c) { do { if (p is null) { Console.Error.WriteLine(\"no value\"); } } while (c); return p ?? 0; }\n").ConfigureAwait(true));

        [Fact]
        public async Task ALoopThatMayNotRunItsBodyLeavesTheNullPathUnrecordedAsync() =>
            Assert.Equal(1, await Ugg3103Async("public int M(int? p, bool c) { while (c) { if (p is null) { Console.Error.WriteLine(\"no value\"); } c = false; } return p ?? 0; }\n").ConfigureAwait(true));

        [Fact]
        public async Task ADebugWriteIsARecordOnlyWhereDebugIsDefinedAsync()
        {
            const string Member = "public int M(int? p) { if (p is null) { System.Diagnostics.Debug.WriteLine(\"no value\"); } return p ?? 0; }\n";
            Assert.Equal(1, await Ugg3103Async(Member, "#define TRACE\n").ConfigureAwait(true));
            Assert.Equal(0, await Ugg3103Async(Member, "#define DEBUG\n").ConfigureAwait(true));
        }

        [Theory]
        [InlineData("#if NEVER\n#define DEBUG\n#endif\n", 1)]
        [InlineData("#define DEBUG\n#if NEVER\n#undef DEBUG\n#endif\n", 0)]
        public async Task OnlyAnActiveDefineOrUndefCountsAsync(string directives, int unrecorded)
        {
            const string Member = "public int M(int? p) { if (p is null) { System.Diagnostics.Debug.WriteLine(\"no value\"); } return p ?? 0; }\n";
            Assert.Equal(unrecorded, await Ugg3103Async(Member, directives).ConfigureAwait(true));
        }

        [Fact]
        public void TheSymbolsOfTheProjectDecideWhichConditionalCallsAreCompiled()
        {
            var cancellation = TestContext.Current.CancellationToken;
            const string Source = "using System.Diagnostics; public class C { public void M() { Trace.WriteLine(\"t\"); Debug.WriteLine(\"d\"); } }";
            var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path)).ToList();
            var tree = CSharpSyntaxTree.ParseText(Source, new CSharpParseOptions(LanguageVersion.Latest).WithPreprocessorSymbols("TRACE"), cancellationToken: cancellation);
            var compilation = CSharpCompilation.Create("t", new[] { tree }, references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            var model = compilation.GetSemanticModel(tree);
            var calls = tree.GetRoot(cancellation).DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.InvocationExpressionSyntax>()
                .Select(syntax => (IInvocationOperation)model.GetOperation(syntax, cancellation)!).ToList();
            Assert.False(SiteColumnRules.IsCompiledOut(compilation, calls.Single(call => string.Equals(call.TargetMethod.ContainingType.Name, "Trace", StringComparison.Ordinal))));
            Assert.True(SiteColumnRules.IsCompiledOut(compilation, calls.Single(call => string.Equals(call.TargetMethod.ContainingType.Name, "Debug", StringComparison.Ordinal))));
        }
    }
}
