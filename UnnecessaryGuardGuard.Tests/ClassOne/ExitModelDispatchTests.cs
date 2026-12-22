using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// Row 42 of the merge report (Overwatch verdict 42): a method whose body is only `return &lt;literal or default&gt;` is quiet only when the call's
    /// dispatch is proven to reach that body: a static, private, sealed or non-virtual method, or a method of a sealed type.
    /// </summary>
    [Trait("Area", "ExitModels")]
    public sealed class ExitModelDispatchTests
    {
        private static int LineOf(string source, string text) => source.Substring(0, source.IndexOf(text, StringComparison.Ordinal)).Count(c => c == '\n') + 1;

        private const string Reader = """
            private System.Buffers.ReadOnlySequence<byte> _seq;
            """;

        // The same shape as ExitModelTests.AReadWhoseSliceAndCopyAreNoOpsIsReported, with the callee declared by the test.
        private static string Read(string callee) => Reader + callee + """
            public int Read(Span<byte> d)
            {
                if (d.Length == 0) return 0;
                var n = Zero();
                System.Buffers.BuffersExtensions.CopyTo(_seq.Slice(0, n), d);
                _seq = _seq.Slice(n);
                return n;
            }
            """;

        [Theory]
        [InlineData("private static int Zero() { return 0; }")]
        [InlineData("private int Zero() { return 0; }")]
        [InlineData("internal int Zero() { return 0; }")]
        [InlineData("private int Zero() => default;")]
        public async Task ANonVirtualCalleeThatOnlyReturnsALiteralIsQuietAsync(string callee)
        {
            string source = Wrap(Read(callee));
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            int guardLine = LineOf(source, "if (d.Length == 0) return 0;");
            Assert.Contains(diagnostics, d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal) && d.Location.GetLineSpan().StartLinePosition.Line + 1 == guardLine);
        }

        [Fact]
        public async Task AVirtualCalleeThatASubclassOverridesWithAnEffectIsNotQuietAsync()
        {
            const string source = """
                using System;

                public class Reader
                {
                    private System.Buffers.ReadOnlySequence<byte> _seq;

                    protected virtual int Zero() { return 0; }

                    public int Read(Span<byte> d)
                    {
                        if (d.Length == 0) return 0;
                        var n = Zero();
                        System.Buffers.BuffersExtensions.CopyTo(_seq.Slice(0, n), d);
                        _seq = _seq.Slice(n);
                        return n;
                    }
                }

                public sealed class Chatty : Reader
                {
                    protected override int Zero() { Console.WriteLine("effect"); return 1; }
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public async Task AnOverrideThatOnlyReturnsALiteralIsNotQuietAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                private System.Buffers.ReadOnlySequence<byte> _seq;
                public int Read(Span<byte> d)
                {
                    if (d.Length == 0) return 0;
                    var n = GetHashCode();
                    System.Buffers.BuffersExtensions.CopyTo(_seq.Slice(0, n), d);
                    return n;
                }
                public override int GetHashCode() { return 0; }
                """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public async Task ASealedOverrideThatOnlyReturnsALiteralIsQuietAsync()
        {
            string source = Wrap("""
                private System.Buffers.ReadOnlySequence<byte> _seq;
                public int Read(Span<byte> d)
                {
                    if (d.Length == 0) return 0;
                    var n = GetHashCode();
                    System.Buffers.BuffersExtensions.CopyTo(_seq.Slice(0, n), d);
                    _seq = _seq.Slice(n);
                    return n;
                }
                public sealed override int GetHashCode() { return 0; }
                """);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            int guardLine = LineOf(source, "if (d.Length == 0) return 0;");
            Assert.Contains(diagnostics, d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal) && d.Location.GetLineSpan().StartLinePosition.Line + 1 == guardLine);
        }
    }
}
