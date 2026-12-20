using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// A literal passed to a native import is a Class 7 finding, and a native import is told by the attribute symbol the references define:
    /// an attribute of the same full name declared in the analysed source is not LibraryImport.
    /// </summary>
    public sealed class NativeImportIdentityTests
    {
        private const string LookAlike = """
            namespace System.Runtime.InteropServices
            {
                [System.AttributeUsage(System.AttributeTargets.Method)]
                internal sealed class LibraryImportAttribute : System.Attribute
                {
                    public LibraryImportAttribute(string library) { }
                }
            }

            internal static class Holder
            {
                [System.Runtime.InteropServices.LibraryImport("native")]
                internal static int Query(int ordinal) => ordinal;

                internal static int Run() => Query(7);
            }
            """;

        private const string RealImport = """
            using System.Runtime.InteropServices;

            internal static class Holder
            {
                [DllImport("native")]
                internal static extern int Query(int ordinal);

                internal static int Run() => Query(7);
            }
            """;

        [Fact]
        public async Task AnAttributeOfTheSameFullNameDeclaredInSourceIsNotANativeImportAsync()
        {
            var options = HarnessOptions.Default with { IsPackable = true };
            var compilation = AnalyzerHarness.Compile(options, LookAlike);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal) && d.GetMessage(null).Contains("extern argument", StringComparison.Ordinal));
        }

        [Fact]
        public async Task ALiteralPassedToADllImportIsAClassSevenFindingAsync()
        {
            var options = HarnessOptions.Default with { IsPackable = true };
            var compilation = AnalyzerHarness.Compile(options, RealImport);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal) && d.GetMessage(null).Contains("extern argument", StringComparison.Ordinal));
        }
    }
}
