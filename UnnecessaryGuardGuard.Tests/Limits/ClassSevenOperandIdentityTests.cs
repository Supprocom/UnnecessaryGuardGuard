using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    public sealed class ClassSevenOperandIdentityTests
    {
        private static Task<Diagnostic[]> LimitErrorsAsync(string source) => FindingsAsync(source, "UGG7001");

        private static async Task<Diagnostic[]> FindingsAsync(string source, string id)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Where(d => string.Equals(d.Id, id, StringComparison.Ordinal)).ToArray();
        }

        [Fact]
        public async Task ConstantUsedOnlyForIdentityIsNotAFindingAsync()
        {
            var found = await LimitErrorsAsync("""
                using System.Threading;

                public sealed class Slot
                {
                    private const int Ready = 1;
                    private int _state;
                    private int _tag;

                    public bool IsReady(int observed) => observed == Ready;

                    public void Check(int observed)
                    {
                        if (observed != Ready)
                        {
                            throw new System.InvalidOperationException("state");
                        }

                        Volatile.Write(ref _state, Ready);
                        _tag = Ready;
                    }
                }
                """).ConfigureAwait(true);

            Assert.Empty(found);
        }

        [Fact]
        public async Task ConstantAlsoUsedAsALoopBoundStillFiresAsync()
        {
            var found = await LimitErrorsAsync("""
                public sealed class Slot
                {
                    private const int Ready = 4;

                    public bool Same(int observed) => observed == Ready;

                    public int Count()
                    {
                        var total = 0;
                        for (var i = 0; i < Ready; i++)
                        {
                            total += i;
                        }

                        return total;
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

        [Fact]
        public async Task ConstantComparedWithACountStillFiresAsync()
        {
            var found = await LimitErrorsAsync("""
                using System;
                using System.Collections.Generic;

                public static class Cap
                {
                    private const int Max = 16;

                    public static void Add(List<int> list, int value)
                    {
                        if (list.Count == Max)
                        {
                            return;
                        }

                        list.Add(value);
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

        [Fact]
        public async Task ConstantComparedWithALengthStillFiresAsync()
        {
            var found = await LimitErrorsAsync("""
                public static class Record
                {
                    private const int FieldCount = 14;

                    public static bool Skip(string[] fields)
                    {
                        if (fields.Length != FieldCount)
                        {
                            return true;
                        }

                        return false;
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

        [Fact]
        public async Task ConstantComparedWithALoopCounterStillFiresAsync()
        {
            var found = await LimitErrorsAsync("""
                public static class Spin
                {
                    private const int Limit = 100;

                    public static int Run()
                    {
                        for (var i = 0; ; i++)
                        {
                            if (i == Limit)
                            {
                                break;
                            }
                        }

                        return 0;
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

        [Fact]
        public async Task MagicNumberReadThroughVolatileAndStateConstantAreIdentityAsync()
        {
            var found = await LimitErrorsAsync("""
                using System;
                using System.Threading;

                public sealed class Header
                {
                    private const int ExpectedMagic = 5638873;
                    private const int StateActive = 2;
                    private int _magic;
                    private int _state;

                    public void Check()
                    {
                        if (Volatile.Read(ref _magic) != ExpectedMagic)
                        {
                            throw new InvalidOperationException("magic");
                        }

                        if (_state == StateActive)
                        {
                            throw new InvalidOperationException("state");
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.Empty(found);
        }

        [Fact]
        public async Task UserPropertyCalledCountIsNotAQuantityAsync()
        {
            var found = await LimitErrorsAsync("""
                using System;

                public sealed class Tally
                {
                    public int Count { get; set; }
                }

                public static class Check
                {
                    private const int Expected = 7;

                    public static void Run(Tally tally)
                    {
                        if (tally.Count == Expected)
                        {
                            throw new InvalidOperationException("kind");
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.Empty(found);
        }

        [Fact]
        public async Task LocalCalledSizeIsNotAQuantityAsync()
        {
            var found = await LimitErrorsAsync("""
                using System;

                public static class Check
                {
                    private const int Expected = 7;

                    private static int GetIt() => 3;

                    public static void Run()
                    {
                        int size = GetIt();
                        if (size == Expected)
                        {
                            throw new InvalidOperationException("kind");
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.Empty(found);
        }

        // A name used only with == or != is exempt (ruling of 15 Dec); an order comparison with it is a bound.
        [Fact]
        public async Task ConstantComparedWithAnArithmeticLocalFiresForAnOrderAndNotForEqualityAsync()
        {
            var equal = await LimitErrorsAsync("""
                using System;

                public static class Check
                {
                    private const int Limit = 7;

                    public static void Run(int width, int height)
                    {
                        int area = width * height;
                        if (area == Limit)
                        {
                            throw new InvalidOperationException("area");
                        }
                    }
                }
                """).ConfigureAwait(true);
            var ordered = await LimitErrorsAsync("""
                using System;

                public static class Check
                {
                    private const int Limit = 7;

                    public static void Run(int width, int height)
                    {
                        int area = width * height;
                        if (area >= Limit)
                        {
                            return;
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.Empty(equal);
            Assert.NotEmpty(ordered);
        }

        [Fact]
        public async Task PublicConstantUsedOnlyForIdentityIsNotAFindingAsync()
        {
            var found = await LimitErrorsAsync("""
                using System;

                public sealed class Slot
                {
                    public const int Ready = 1;

                    public void Check(int observed)
                    {
                        if (observed != Ready)
                        {
                            throw new InvalidOperationException("state");
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.Empty(found);
        }

        [Fact]
        public async Task SourceConstantAddedToADotNetConstantStillFiresAsync()
        {
            var found = await LimitErrorsAsync("""
                using System;
                using System.Security.Cryptography;

                public static class Frame
                {
                    private const int HeaderBytes = 16;

                    public static void Check(int n)
                    {
                        if (n > HeaderBytes + SHA256.HashSizeInBytes)
                        {
                            return;
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

        [Fact]
        public async Task SizeOfAddedToADotNetConstantIsOnlyNotedAsync()
        {
            var found = await LimitErrorsAsync("""
                using System;
                using System.Security.Cryptography;

                public static class Frame
                {
                    public static void Check(int n)
                    {
                        if (n > sizeof(long) + SHA256.HashSizeInBytes)
                        {
                            throw new InvalidOperationException("frame");
                        }
                    }
                }
                """).ConfigureAwait(true);

            // The one finding is the Information on the value .NET defines.
            Assert.Equal(DiagnosticSeverity.Info, Assert.Single(found).Severity);
        }

        [Fact]
        public async Task DotNetDefaultOnANonConfigurationTypeIsNotAFindingAsync()
        {
            var found = await FindingsAsync("""
                using System;

                public static class Gate
                {
                    public static void Over(double x, double limit = double.NaN)
                    {
                        if (x > limit)
                        {
                            throw new InvalidOperationException("limit");
                        }
                    }
                }
                """, "UGG7002").ConfigureAwait(true);

            Assert.Empty(found);
        }

        [Fact]
        public async Task DotNetDefaultOnAConfigurationTypeStillFiresAsync()
        {
            var found = await FindingsAsync("""
                using System;

                namespace UnnecessaryGuardGuard
                {
                    [AttributeUsage(AttributeTargets.Class)]
                    public sealed class ConfigurationAttribute : Attribute { }
                }

                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public void Over(double x, double limit = double.NaN)
                    {
                        if (x > limit)
                        {
                            return;
                        }
                    }
                }
                """, "UGG7002").ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

        [Fact]
        public async Task BareOneComparedForEqualityFiresWhileTheSameValueAsANamedConstantDoesNotAsync()
        {
            var bare = await LimitErrorsAsync("""
                using System;

                public sealed class Slot
                {
                    private int _state;

                    public void Set(int state) => _state = state;

                    public void Check()
                    {
                        if (_state == 1)
                        {
                            return;
                        }
                    }
                }
                """).ConfigureAwait(true);
            var named = await LimitErrorsAsync("""
                using System;

                public sealed class Slot
                {
                    private const int Active = 1;
                    private int _state;

                    public void Set(int state) => _state = state;

                    public void Check()
                    {
                        if (_state == Active)
                        {
                            return;
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(bare);
            Assert.Empty(named);
        }

        [Theory]
        [InlineData("double?", "x ?? double.NaN", false)]
        [InlineData("float?", "x ?? float.NaN", false)]
        [InlineData("double?", "x ?? 0.5", true)]
        [InlineData("double?", "x ?? (double.NaN + 1)", true)]
        public async Task CoalesceFallbackFiresOnlyWhenAnOperandIsABareLiteralAsync(string type, string expression, bool fires)
        {
            var found = await LimitErrorsAsync($$"""
                using System;

                public static class Use
                {
                    public static {{type.TrimEnd('?')}} Read({{type}} x) => {{expression}};
                }
                """).ConfigureAwait(true);

            if (fires)
            {
                Assert.NotEmpty(found);
            }
            else
            {
                // A NaN fallback is a value .NET gives a meaning: an Information, never more.
                Assert.Equal(DiagnosticSeverity.Info, Assert.Single(found).Severity);
            }
        }

        [Fact]
        public async Task NanFallbackOfAConfigurationValueIsOnlyAnInformationAsync()
        {
            var found = await LimitErrorsAsync("""
                using System;

                namespace UnnecessaryGuardGuard
                {
                    [AttributeUsage(AttributeTargets.Class)]
                    public sealed class ConfigurationAttribute : Attribute { }
                }

                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public double? Threshold { get; set; }
                }

                public static class Use
                {
                    public static double Read(Options options) => options.Threshold ?? double.NaN;
                }
                """).ConfigureAwait(true);

            Assert.Equal(DiagnosticSeverity.Info, Assert.Single(found).Severity);
        }

        [Fact]
        public async Task LoopModulusThatOnlyFeedsFloatingPointArithmeticIsNotAFindingAsync()
        {
            var found = await LimitErrorsAsync("""
                public static class Fill
                {
                    public static double[] Vector(int length)
                    {
                        var values = new double[length];
                        for (var i = 0; i < values.Length; i++)
                        {
                            values[i] = 1.0 + ((i * 7) % 13) * 0.05;
                        }

                        return values;
                    }
                }
                """).ConfigureAwait(true);

            Assert.Empty(found);
        }

        [Fact]
        public async Task LoopModulusThatIsComparedStillFiresAsync()
        {
            var found = await LimitErrorsAsync("""
                public static class Fill
                {
                    public static bool[] Marks(int length)
                    {
                        var marks = new bool[length];
                        for (var i = 0; i < marks.Length; i++)
                        {
                            marks[i] = i % 13 == 5;
                        }

                        return marks;
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

        // A count that is only returned records nothing; one that is printed does.
        [Theory]
        [InlineData("return hits;", "UGG7001")]
        [InlineData("System.Console.WriteLine(hits); return hits;", "UGG7006")]
        public async Task LoopModulusWhoseMatchesAreCountedIsRecordedOnlyWhereTheCountIsSaidAsync(string after, string id)
        {
            var source = $$"""
                public static class Fill
                {
                    public static int Count(int length)
                    {
                        var hits = 0;
                        for (var i = 0; i < length; i++)
                        {
                            if (i % 13 == 5)
                            {
                                hits++;
                            }
                        }

                        {{after}}
                    }
                }
                """;

            Assert.NotEmpty(await FindingsAsync(source, id).ConfigureAwait(true));
            Assert.Empty(await FindingsAsync(source, string.Equals(id, "UGG7001", StringComparison.Ordinal) ? "UGG7006" : "UGG7001").ConfigureAwait(true));
        }

        [Fact]
        public async Task LoopModulusThatSelectsASlotStillFiresAsync()
        {
            var found = await LimitErrorsAsync("""
                public static class Fill
                {
                    public static int[] Spread(int length)
                    {
                        var slots = new int[length];
                        for (var i = 0; i < length; i++)
                        {
                            slots[i % 13] += i;
                        }

                        return slots;
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

        [Fact]
        public async Task BareLiteralIdentityValueStillFiresAsync()
        {
            var found = await LimitErrorsAsync("""
                public sealed class Slot
                {
                    public void Check(int observed)
                    {
                        if (observed != 7)
                        {
                            return;
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

        [Fact]
        public async Task DotNetConstantWrittenByNameIsOnlyNotedAsync()
        {
            var found = await LimitErrorsAsync("""
                using System;
                using System.Security.Cryptography;

                public static class Digests
                {
                    public static ReadOnlySpan<byte> Slot(byte[] digests, int index) =>
                        digests.AsSpan(index * SHA256.HashSizeInBytes, SHA256.HashSizeInBytes);
                }
                """).ConfigureAwait(true);

            // The one finding is the Information on the value .NET defines.
            Assert.Equal(DiagnosticSeverity.Info, Assert.Single(found).Severity);
        }

        [Fact]
        public async Task OwnConstantWrittenAsTheSameSizeStillFiresAsync()
        {
            var found = await LimitErrorsAsync("""
                using System;

                public static class Digests
                {
                    private const int HashSize = 32;

                    public static ReadOnlySpan<byte> Slot(byte[] digests, int index) =>
                        digests.AsSpan(index * HashSize, HashSize);
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

    }
}
