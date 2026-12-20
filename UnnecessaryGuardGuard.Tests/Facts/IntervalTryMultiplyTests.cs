using System;
using System.Reflection;
using UnnecessaryGuardGuard.Facts;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Facts
{
    /// <summary>The overflow guard of Interval.TryMultiply: which input each half of it catches.</summary>
    public sealed class IntervalTryMultiplyTests
    {
        private static readonly long[] Grid =
        {
            long.MinValue, long.MinValue + 1, long.MinValue / 2, -3037000500L, -3037000499L, -3, -2, -1, 0, 1, 2, 3, 3037000499L, 3037000500L, long.MaxValue / 2, long.MaxValue - 1, long.MaxValue,
        };

        // xorshift64*: a fixed sequence, so the run is the same every time; the shift and the sign vary the magnitude so small, large and negative products all occur.
        private static long Next(ref ulong state)
        {
            state ^= state >> 12;
            state ^= state << 25;
            state ^= state >> 27;
            var value = unchecked((long)(state * 0x2545F4914F6CDD1DUL));
            return value >> (int)((state >> 58) & 63);
        }

        private static (bool Ok, long Product) Call(long a, long b)
        {
            var method = typeof(Interval).GetMethod("TryMultiply", BindingFlags.NonPublic | BindingFlags.Static)!;
            var args = new object[] { a, b, 0L };
            var ok = (bool)method.Invoke(null, args)!;
            return (ok, (long)args[2]);
        }

        private static (bool Ok, long Product) Expected(long a, long b)
        {
            try
            {
                return (true, checked(a * b));
            }
            catch (OverflowException)
            {
                return (false, 0);
            }
        }

        [Fact]
        public void MinValueTimesMinusOneIsAnOverflowAndDoesNotThrow() =>
            Assert.False(Call(long.MinValue, -1).Ok);

        [Fact]
        public void MinusOneTimesMinValueIsAnOverflowAndDoesNotThrow() =>
            Assert.False(Call(-1, long.MinValue).Ok);

        [Fact]
        public void EveryBoundaryPairAgreesWithCheckedMultiplication()
        {
            foreach (var a in Grid)
            {
                foreach (var b in Grid)
                {
                    var (ok, product) = Call(a, b);
                    var expected = Expected(a, b);
                    Assert.True(expected.Ok == ok, a + " * " + b);
                    if (ok)
                    {
                        Assert.Equal(expected.Product, product);
                    }
                }
            }
        }

        [Fact]
        public void TwoHundredThousandSeededPairsAgreeWithCheckedMultiplication()
        {
            var state = 0x9E3779B97F4A7C15UL;
            for (var i = 0; i < 200_000; i++)
            {
                var a = Next(ref state);
                var b = Next(ref state);
                var (ok, product) = Call(a, b);
                var expected = Expected(a, b);
                Assert.True(expected.Ok == ok, a + " * " + b);
                if (ok)
                {
                    Assert.Equal(expected.Product, product);
                }
            }
        }
    }
}
