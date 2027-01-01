using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// The two assemblies the generated programs call for a contract from a referenced assembly: one carries the analyzed marker and
    /// keeps what its attributes say, the other carries none and breaks it. Every generated program is compiled against both.
    /// </summary>
    internal static class GeneratedLibraries
    {
        private const string Marker = "[assembly: System.Reflection.AssemblyMetadata(\"UnnecessaryGuardGuard.Analyzed\", \"0.1.0\")]\n";

        private const string Attributes = """

            namespace UnnecessaryGuardGuard
            {
                [System.AttributeUsage(System.AttributeTargets.All)] internal sealed class FiniteAttribute : System.Attribute { }

                [System.AttributeUsage(System.AttributeTargets.All)] internal sealed class InRangeAttribute : System.Attribute { public InRangeAttribute(double lo, double hi) { } }
            }
            """;

        private const string Marked = Marker + """
            public static class UggMarkedLib
            {
                [return: UnnecessaryGuardGuard.Finite] public static double Finite(double x) => double.IsFinite(x) ? x : 0.0;

                [return: UnnecessaryGuardGuard.InRange(0, 10)] public static int Ranged(int x) => System.Math.Clamp(x, 0, 10);
            }
            """ + Attributes;

        private const string Unmarked = """
            public static class UggUnmarkedLib
            {
                [return: UnnecessaryGuardGuard.Finite] public static double Finite(double x) => x;

                [return: UnnecessaryGuardGuard.InRange(0, 10)] public static int Ranged(int x) => x;
            }
            """ + Attributes;

        private static readonly Lazy<IReadOnlyList<byte[]>> Emitted = new(() => new[] { Emit("UggMarkedLib", Marked), Emit("UggUnmarkedLib", Unmarked) });

        private static readonly Lazy<HarnessOptions> Referencing = new(() => HarnessOptions.Default with
        {
            ExtraReferences = Emitted.Value.Select(image => (MetadataReference)MetadataReference.CreateFromImage(image)).ToList(),
        });

        /// <summary>The two assemblies, to load beside a generated program.</summary>
        public static IReadOnlyList<byte[]> Images => Emitted.Value;

        /// <summary>The options a generated program is compiled with.</summary>
        public static HarnessOptions Options => Referencing.Value;

        private static byte[] Emit(string assemblyName, string source)
        {
            var compilation = AnalyzerHarness.Compile(new HarnessOptions { AssemblyName = assemblyName }, source);
            using var stream = new MemoryStream();
            var emitted = compilation.Emit(stream);
            Assert.True(emitted.Success, string.Join("\n", emitted.Diagnostics.Where(found => found.Severity == DiagnosticSeverity.Error)));
            return stream.ToArray();
        }
    }
}
