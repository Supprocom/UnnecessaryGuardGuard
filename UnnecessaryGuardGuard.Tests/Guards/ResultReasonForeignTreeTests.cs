using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A method that returns a value built by a type from another compilation (a project reference loaded as source, as the workspace
    /// does) is still walked: the reason of that type's constructor can't be followed, and its guards are reported all the same.
    /// </summary>
    public sealed class ResultReasonForeignTreeTests
    {
        [Fact]
        public async Task AMethodReturningAValueOfAnotherCompilationKeepsItsGuardsAsync()
        {
            var optionsA = HarnessOptions.Default with { AssemblyName = "Verdicts", OutputKind = OutputKind.DynamicallyLinkedLibrary };
            var libraryA = AnalyzerHarness.Compile(
                optionsA,
                "public sealed class Verdict { public Verdict(string detail) { Detail = detail; } public string Detail { get; } }");
            var optionsB = HarnessOptions.Default with
            {
                AssemblyName = "Reader",
                OutputKind = OutputKind.DynamicallyLinkedLibrary,
                ExtraReferences = new MetadataReference[] { libraryA.ToMetadataReference() },
            };
            var consumer = AnalyzerHarness.Compile(
                optionsB,
                "using System.IO;\npublic static class Reader\n{\n    public static Verdict Read(TextReader reader)\n    {\n        try\n        {\n            return new Verdict(reader.ReadToEnd());\n        }\n        catch (IOException exception)\n        {\n            return new Verdict(\"could not read: \" + exception.Message);\n        }\n    }\n}\n");
            Assert.True(AnalyzerHarness.CompilerErrors(consumer).IsEmpty);

            var all = await AnalyzerHarness.RunOnAsync(consumer, optionsB, new UggAnalyzer()).ConfigureAwait(true);

            var guards = all.Where(diagnostic => diagnostic.Id.StartsWith("UGG31", StringComparison.Ordinal) && diagnostic.Location.GetLineSpan().StartLinePosition.Line >= 8).ToList();
            Assert.NotEmpty(guards);

            // What the other compilation does with the reason is not known here: the guard is an Info, not a proven silent one.
            Assert.All(guards, diagnostic => Assert.Equal(DiagnosticSeverity.Info, diagnostic.Severity));
            Assert.DoesNotContain(all, diagnostic => string.Equals(diagnostic.Id, "AD0001", StringComparison.Ordinal));
        }
    }
}
