using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>A pointer and its count kept as a pair by every write: a null check before a loop over them is unneeded, and the twins one detail away.</summary>
    public sealed class NullCountPairTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        private const string Template = """
            using System.Runtime.InteropServices;
            internal sealed unsafe class P {
                private int* _slots;
                private int _capacity;
                internal int Sum;
                private void Copy(int* source, int count) {
                    if (source == null) { return; }
                    for (int i = 0; i < count; i++) { Sum += source[i]; }
                }
                internal void Grow(int next) {
                    int* old = _slots;
                    int oldCapacity = _capacity;
                    int* memory = (int*)NativeMemory.AllocZeroed((nuint)next, (nuint)sizeof(int));
                    Copy(old, oldCapacity);
                    NativeMemory.Free(old);
                    _slots = memory;
                    _capacity = next;
                }
                internal void Dispose() {
                    NativeMemory.Free(_slots);
                    CLEAR
                }
            }
            """;

        [Fact]
        public async Task ADeconstructionThatBreaksThePairIsAWrite()
        {
            // Tuples hold no pointers, so this twin keeps an array and its count.
            const string Source = """
                internal sealed class P {
                    private int[] _slots;
                    private int _capacity;
                    internal int Sum;
                    private void Copy(int[] source, int count) {
                        if (source == null) { return; }
                        for (int i = 0; i < count; i++) { Sum += source[i]; }
                    }
                    internal void Grow() { int[] old = _slots; int oldCapacity = _capacity; Copy(old, oldCapacity); }
                    internal void Dispose() { (_slots, _capacity) = (null, 5); }
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(Source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }

        // `this` is never null, so the `?.` is reported; the write behind it still breaks the pair.
        [Fact]
        public async Task AConditionalWriteThroughACopyOfThisReportsOnlyTheNullConditional()
        {
            var source = Template.Replace("CLEAR", "P other = this; other?._slots = null;", StringComparison.Ordinal);
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            var reported = Assert.Single(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
            var line = reported.Location.GetLineSpan().StartLinePosition.Line;
            Assert.Contains("other?._slots", source.Split('\n')[line], StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("_slots = null; _capacity = 0;", true)]
        [InlineData("_slots = null;", false)]
        [InlineData("_slots = null; _capacity = 1;", false)]
        [InlineData("_slots = null; Sum = 0; _capacity = 0;", false)]
        [InlineData("_slots = null; _capacity = 0; _capacity++;", false)]
        [InlineData("P other = this; other._slots = null; other._capacity = 0;", true)]
        [InlineData("P other = this; other._slots = null;", false)]
        [InlineData("P other = this; other._slots = null; _capacity = 0;", false)]
        [InlineData("P? other = Sum > 0 ? this : null; other?._slots = null;", false)]
        [InlineData("fixed (int** p = &_slots) { *p = null; }", false)]
        [InlineData("_ = System.Text.Json.JsonSerializer.Deserialize<P>(\"{}\");", false)]
        [InlineData("_slots = null; _capacity = 0; _ = System.Runtime.InteropServices.GCHandle.Alloc(this);", false)]
        [InlineData("_slots = null; _capacity = 0; System.Runtime.CompilerServices.Unsafe.AsRef(in _capacity) = 5;", false)]
        public async Task ANullPointerHasTheCountZero(string clear, bool unneeded)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Template.Replace("CLEAR", clear, StringComparison.Ordinal)).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
