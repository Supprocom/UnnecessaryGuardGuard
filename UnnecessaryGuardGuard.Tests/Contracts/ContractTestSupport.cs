using System.Collections.Immutable;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;

namespace UnnecessaryGuardGuard.Tests.Contracts
{
    /// <summary>Wraps members in a class with the contract attributes declared, as a project may declare them itself.</summary>
    internal static class ContractTestSupport
    {
        public const string Attributes =
            "namespace UnnecessaryGuardGuard\n"
            + "{\n"
            + "    [System.AttributeUsage(System.AttributeTargets.Parameter | System.AttributeTargets.ReturnValue | System.AttributeTargets.Field | System.AttributeTargets.Property)]\n"
            + "    public sealed class FiniteAttribute : System.Attribute { }\n"
            + "    [System.AttributeUsage(System.AttributeTargets.Parameter | System.AttributeTargets.ReturnValue | System.AttributeTargets.Field | System.AttributeTargets.Property)]\n"
            + "    public sealed class InRangeAttribute : System.Attribute { public InRangeAttribute(double minimum, double maximum) { } }\n"
            + "    [System.AttributeUsage(System.AttributeTargets.Parameter | System.AttributeTargets.ReturnValue | System.AttributeTargets.Field | System.AttributeTargets.Property)]\n"
            + "    public sealed class NotEmptyAttribute : System.Attribute { }\n"
            + "    [System.AttributeUsage(System.AttributeTargets.Parameter)]\n"
            + "    public sealed class PropagatesNonFiniteAttribute : System.Attribute { }\n"
            + "    [System.AttributeUsage(System.AttributeTargets.All)]\n"
            + "    public sealed class GuardBoundaryAttribute : System.Attribute { }\n"
            + "}\n";

        private const string Header = "using System;\nusing UnnecessaryGuardGuard;\n";

        public static string Wrap(string members) => Header + "public class C\n{\n" + members + "\n}\n" + Attributes;

        public static Task VerifyAsync(string members, HarnessOptions? options = null) =>
            AnalyzerHarness.VerifyAsync(Wrap(members), options);

        /// <summary>A library compiled in memory, with or without the analyzed marker, to reference from a test.</summary>
        public static MetadataReference Library(string members, bool marked)
        {
            var source = Header
                + (marked ? "[assembly: System.Reflection.AssemblyMetadata(\"UnnecessaryGuardGuard.Analyzed\", \"0.1.0\")]\n" : string.Empty)
                + "public static class Lib\n{\n" + members + "\n}\n" + Attributes;
            var compilation = AnalyzerHarness.Compile(new HarnessOptions { AssemblyName = marked ? "MarkedLib" : "PlainLib" }, source);
            var errors = AnalyzerHarness.CompilerErrors(compilation);
            Xunit.Assert.True(errors.IsEmpty, string.Join("\n", errors));
            return compilation.ToMetadataReference();
        }

        public static HarnessOptions With(MetadataReference reference) =>
            new() { ExtraReferences = ImmutableArray.Create(reference) };
    }
}
