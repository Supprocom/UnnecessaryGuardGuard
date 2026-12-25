using System.IO;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Typing
{
    /// <summary>A second in-memory compilation, emitted to an image that a test compilation can reference.</summary>
    internal static class InMemoryLibrary
    {
        public static MetadataReference Build(string assemblyName, string source, params MetadataReference[] references)
        {
            var compilation = AnalyzerHarness.Compile(new HarnessOptions { AssemblyName = assemblyName, ExtraReferences = references }, source);
            using var stream = new MemoryStream();
            var result = compilation.Emit(stream);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            return MetadataReference.CreateFromImage(stream.ToArray());
        }
    }
}
