using System;
using System.Buffers;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// The models of the exit-equivalence proof (Overwatch, R5 group C, 20 Dec). The first tests run the .NET operation each rule rests on; the
    /// others show the analyzer reports a guard only when the modelled operation is what the code below does, and keeps it otherwise.
    /// </summary>
    [Trait("Area", "ExitModels")]
    public sealed class ExitModelTests
    {
        private static ReadOnlySequence<byte> Segmented()
        {
            var first = new Segment(new byte[] { 1, 2, 3 });
            Segment last = first.Append(new byte[] { 4, 5 });
            return new ReadOnlySequence<byte>(first, 0, last, 2);
        }

        private static ReadOnlySequence<byte>[] Sequences() => new[] { ReadOnlySequence<byte>.Empty, new ReadOnlySequence<byte>(new byte[] { 1, 2 }), Segmented() };

        private sealed class Segment : ReadOnlySequenceSegment<byte>
        {
            public Segment(byte[] memory) => Memory = memory;

            public Segment Append(byte[] memory)
            {
                var next = new Segment(memory) { RunningIndex = RunningIndex + Memory.Length };
                Next = next;
                return next;
            }
        }

        // Rule Slice(0): the sequence itself, for an empty, a single-segment and a multi-segment sequence.
        [Fact]
        public void SliceFromZeroGivesTheSameSequence()
        {
            foreach (var sequence in Sequences())
            {
                Assert.Equal(sequence, sequence.Slice(0));
                Assert.Equal(sequence, sequence.Slice(0L));
            }
        }

        // Rule Slice(0, 0) and CopyTo: an empty sequence, copied to an empty or a non-empty span, copies nothing and throws nothing.
        [Fact]
        public void CopyToOfAnEmptySliceChangesNothing()
        {
            foreach (var sequence in Sequences())
            {
                Assert.Equal(0, sequence.Slice(0, 0).Length);
                BuffersExtensions.CopyTo(sequence.Slice(0, 0), Span<byte>.Empty);
                var destination = new byte[] { 9, 9 };
                BuffersExtensions.CopyTo(sequence.Slice(0, 0), destination);
                Assert.Equal(new byte[] { 9, 9 }, destination);
            }
        }

        private const string Sequence = """
            private System.Buffers.ReadOnlySequence<byte> _seq;
            private static int Zero() { return 0; }
            private static int One() { return 1; }
            private static int Chatty() { System.Console.WriteLine(); return 0; }
            """;

        [Fact]
        public Task AReadWhoseSliceAndCopyAreNoOpsIsReportedAsync() => VerifyAsync(Sequence + """
            public int Read(Span<byte> d)
            {
                if ({|UGG1002:d.Length == 0|}) return 0;
                var n = Zero();
                System.Buffers.BuffersExtensions.CopyTo(_seq.Slice(0, n), d);
                _seq = _seq.Slice(n);
                return n;
            }
            """);

        // Slice(start): a start that is not 0 moves the field.
        [Fact]
        public Task ASliceFromOneKeepsTheGuardAsync() => KeptAsync(Sequence + """
            public int Read(Span<byte> d)
            {
                if (d.Length == 0) return 0;
                var n = One();
                _seq = _seq.Slice(n);
                return 0;
            }
            """);

        // CopyTo: a slice that is not empty copies bytes.
        [Fact]
        public Task ACopyOfANonEmptySliceKeepsTheGuardAsync() => KeptAsync(Sequence + """
            public int Read(Span<byte> d)
            {
                if (d.Length == 0) return 0;
                var n = One();
                System.Buffers.BuffersExtensions.CopyTo(_seq.Slice(0, n), d);
                return 0;
            }
            """);

        // The call: a method that does something is not a no-op.
        [Fact]
        public Task ACalleeThatWritesKeepsTheGuardAsync() => KeptAsync(Sequence + """
            public int Read(Span<byte> d)
            {
                if (d.Length == 0) return 0;
                var n = Chatty();
                return n;
            }
            """);

        // Self-store: a different field than the one sliced.
        [Fact]
        public Task ASliceStoredInAnotherFieldKeepsTheGuardAsync() => KeptAsync(Sequence + """
            private System.Buffers.ReadOnlySequence<byte> _other;
            public int Read(Span<byte> d)
            {
                if (d.Length == 0) return 0;
                _other = _seq.Slice(0);
                return 0;
            }
            """);

        // The real shape of CC-0587 (MathBlocks OpenMath.Input.cs, ReadOnlySequenceStream.Read): the count is Math.Min of the span's and the sequence's length.
        [Fact]
        public async Task AReadWhoseCountIsTheMinimumOfTheLengthsIsReportedAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Sequence + """
                public int Read(Span<byte> d)
                {
                    if (d.Length == 0 || _seq.IsEmpty) return 0;
                    var n = (int)Math.Min(d.Length, _seq.Length);
                    System.Buffers.BuffersExtensions.CopyTo(_seq.Slice(0, n), d);
                    _seq = _seq.Slice(n);
                    return n;
                }
                """)).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
        }

        private static async Task KeptAsync(string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }
    }
}
