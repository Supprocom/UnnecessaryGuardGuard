using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Tests.Contracts;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// The two catalog rows for a contract from a second assembly, by a two-assembly compile and run. A library whose result is marked Finite is
    /// compiled with and without the analyzed marker; a caller in a second assembly tests the result. With the marker the contract is a fact,
    /// the caller's test is reported, and removing it changes no output. Without the marker the contract is ignored, the test is kept, and
    /// (the library breaking its promise) removing it changes the output.
    /// </summary>
    [Trait("Area", "SecondAssemblyContract")]
    public sealed class SecondAssemblyContractTests
    {
        private const string KeepsItsPromise = "[return: Finite] public static double Get(double x) { return double.IsFinite(x) ? x : 0.0; }";
        private const string BreaksItsPromise = "[return: Finite] public static double Get(double x) { return x; }";

        private const string CallerWithTest = """
            public static class Caller
            {
                public static string Run(double x)
                {
                    double v = Lib.Get(x);
                    if (!double.IsFinite(v)) { return "refused"; }
                    return "ok " + v.ToString(System.Globalization.CultureInfo.InvariantCulture);
                }
            }
            """;

        private static readonly double[] Inputs = { 0.0, 1.5, -2.0, double.NaN, double.PositiveInfinity, double.NegativeInfinity, double.MaxValue };

        [Fact]
        public async Task AContractFromAMarkedSecondAssemblyIsAFactTheCallersTestIsReportedAndRemovingItChangesNothingAsync()
        {
            (CSharpCompilation library, byte[] image) = Library(KeepsItsPromise, marked: true);
            HarnessOptions options = ContractTestSupport.With(library.ToMetadataReference());

            var diagnostics = await AnalyzerHarness.RunAsync(options, null, CallerWithTest).ConfigureAwait(true);

            Assert.Contains(diagnostics, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal) && d.Location.SourceTree is { } tree && string.Equals(tree.ToString().Substring(d.Location.SourceSpan.Start, d.Location.SourceSpan.Length), "!double.IsFinite(v)", StringComparison.Ordinal));
            string removed = CallerWithTest.Replace("if (!double.IsFinite(v)) { return \"refused\"; }", string.Empty, StringComparison.Ordinal);
            foreach (double x in Inputs)
            {
                Assert.Equal(RunCaller(library, image, CallerWithTest, x), RunCaller(library, image, removed, x));
            }
        }

        [Fact]
        public async Task AContractFromAnUnmarkedSecondAssemblyIsIgnoredTheCallersTestIsKeptAndRemovingItChangesTheOutputAsync()
        {
            (CSharpCompilation library, byte[] image) = Library(BreaksItsPromise, marked: false);
            HarnessOptions options = ContractTestSupport.With(library.ToMetadataReference());

            var diagnostics = await AnalyzerHarness.RunAsync(options, null, CallerWithTest).ConfigureAwait(true);

            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005");
            string removed = CallerWithTest.Replace("if (!double.IsFinite(v)) { return \"refused\"; }", string.Empty, StringComparison.Ordinal);
            Assert.Equal("refused", RunCaller(library, image, CallerWithTest, double.NaN));
            Assert.Equal("ok NaN", RunCaller(library, image, removed, double.NaN));
        }

        private static (CSharpCompilation Compilation, byte[] Image) Library(string members, bool marked)
        {
            string source = "using System;\nusing UnnecessaryGuardGuard;\n"
                + (marked ? "[assembly: System.Reflection.AssemblyMetadata(\"UnnecessaryGuardGuard.Analyzed\", \"0.1.0\")]\n" : string.Empty)
                + "public static class Lib\n{\n" + members + "\n}\n" + ContractTestSupport.Attributes;
            CSharpCompilation compilation = AnalyzerHarness.Compile(new HarnessOptions { AssemblyName = marked ? "MarkedLib" : "PlainLib" }, source);
            using var stream = new MemoryStream();
            var emitted = compilation.Emit(stream);
            Assert.True(emitted.Success, string.Join("\n", emitted.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error)));
            return (compilation, stream.ToArray());
        }

        private static string RunCaller(CSharpCompilation library, byte[] libraryImage, string callerSource, double x)
        {
            CSharpCompilation caller = AnalyzerHarness.Compile(ContractTestSupport.With(library.ToMetadataReference()), callerSource);
            using var stream = new MemoryStream();
            var emitted = caller.Emit(stream);
            Assert.True(emitted.Success, string.Join("\n", emitted.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error)));
            stream.Position = 0;
            var context = new AssemblyLoadContext("second-assembly", isCollectible: true);
            using var libraryStream = new MemoryStream(libraryImage);
            context.LoadFromStream(libraryStream);
            Assembly assembly = context.LoadFromStream(stream);
            Type type = assembly.GetType("Caller") ?? throw new InvalidOperationException("No Caller class.");
            return (string)type.GetMethod("Run")!.Invoke(null, new object[] { x })!;
        }
    }
}
