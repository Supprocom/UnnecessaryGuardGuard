using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    public sealed class GuardRemovalEquivalenceTests
    {
        private static readonly int[] PlaneBlockIds = { 0, 1, 2 };
        private static readonly bool[] TransparentByType = { false, true, true };
        private static readonly int[] PlaneOffsets = { 0, 64, 128 };
        private static readonly string[] SampleCaptureTokens = { "x", "y" };

        [Fact]
        public void AbsentSlotMaskSkipSucceedsWithGuardAndThrowsNegativeIndexWithoutGuard()
        {
            ushort[] rows = new ushort[16 * 16 * 16];
            rows[0] = 1;
            ulong presentMask = 1UL << 1;
            ulong[] statesWith = new ulong[240];
            ulong[] masksWith = new ulong[64];

            RunSlotMaskPlane(rows, presentMask, statesWith, masksWith, keepGuard: true);
            Assert.Equal(1UL, masksWith[0]);

            Assert.Throws<IndexOutOfRangeException>(() =>
            {
                ulong[] statesWithout = new ulong[240];
                ulong[] masksWithout = new ulong[64];
                RunSlotMaskPlane(rows, presentMask, statesWithout, masksWithout, keepGuard: false);
            });
        }

        [Fact]
        public void NumericAndSpanChangesNothingCasesMatchBitForBitWithoutGuard()
        {
            foreach (int n in new[] { 1, 2, 5, 17 })
            {
                var pts = Enumerable.Repeat((2.5f, -1.5f), n).ToArray();
                Assert.Equal(
                    BitConverter.SingleToUInt32Bits(RunCoincidentRatio(pts, (2.5f, -1.5f), keepGuard: true)),
                    BitConverter.SingleToUInt32Bits(RunCoincidentRatio(pts, (2.5f, -1.5f), keepGuard: false)));
            }

            foreach (int count in new[] { 0, 1 })
            {
                Assert.Equal(RunSpanningEdges(count, keepGuard: true), RunSpanningEdges(count, keepGuard: false));
                float[] xs = new float[count];
                float[] ys = new float[count];
                Assert.Equal(
                    BitConverter.SingleToUInt32Bits(RunShortSpanDelegation(xs, keepGuard: true)),
                    BitConverter.SingleToUInt32Bits(RunShortSpanDelegation(xs, keepGuard: false)));
                Assert.Equal(
                    BitConverter.SingleToUInt32Bits(RunPairwiseSlopes(xs, ys, keepGuard: true)),
                    BitConverter.SingleToUInt32Bits(RunPairwiseSlopes(xs, ys, keepGuard: false)));

                int[] sortA = count == 0 ? Array.Empty<int>() : new[] { 42 };
                int[] sortB = count == 0 ? Array.Empty<int>() : new[] { 42 };
                RunMergeSortWrapper(sortA, static (a, b) => a.CompareTo(b), keepGuard: true);
                RunMergeSortWrapper(sortB, static (a, b) => a.CompareTo(b), keepGuard: false);
                Assert.Equal(sortA, sortB);
            }

            foreach (double x in TinyAngleSamples())
            {
                Assert.Equal(
                    BitConverter.DoubleToUInt64Bits(RunTinyAngleSeries(x, keepGuard: true)),
                    BitConverter.DoubleToUInt64Bits(RunTinyAngleSeries(x, keepGuard: false)));
            }

            foreach (int selector in new[] { 0, 53, 55 })
            {
                Assert.Equal(
                    RunUpperMidpointSearch(selector, 1, 4, keepGuard: true),
                    RunUpperMidpointSearch(selector, 1, 4, keepGuard: false));
            }
        }

        [Fact]
        public void VectorAndAccumulatorChangesNothingCasesMatchBitForBitWithoutGuard()
        {
            foreach (float zero in new[] { 0f, -0f })
            {
                long[] chunksWith = new long[28];
                int loWith = 28;
                int hiWith = -1;
                RunZeroSquareAccumulator(chunksWith, ref loWith, ref hiWith, zero, keepGuard: true);

                long[] chunksWithout = new long[28];
                int loWithout = 28;
                int hiWithout = -1;
                RunZeroSquareAccumulator(chunksWithout, ref loWithout, ref hiWithout, zero, keepGuard: false);

                Assert.Equal(chunksWith, chunksWithout);
                Assert.Equal(loWith, loWithout);
                Assert.Equal(hiWith, hiWithout);
            }

            foreach ((bool simd, int len) in new[] { (false, 1), (false, 8), (true, 1), (true, 4) })
            {
                float[] v1 = { 1f, 0f, 2f, 0f, 3f, 0f, 4f, 5f };
                bool[] v2 = { true, false, true, true, false, true, false, true };
                float[] v3 = { 0f, 1f, 0f, 2f, 0f, 3f, 0f, 1f };
                int[] outWith = new int[len];
                int[] outWithout = new int[len];
                RunBackwardVectorScan(v1.AsSpan(0, len), v2.AsSpan(0, len), v3.AsSpan(0, len), outWith, simd, keepGuard: true);
                RunBackwardVectorScan(v1.AsSpan(0, len), v2.AsSpan(0, len), v3.AsSpan(0, len), outWithout, simd, keepGuard: false);
                Assert.Equal(outWith, outWithout);
            }

            foreach ((long n, int k) in new[] { (200L, 100), (500L, 200), (1200L, 599), (10_000_000L, 20) })
            {
                Assert.Equal(
                    BitConverter.SingleToUInt32Bits(RunBinomialOverflow(n, k, keepGuard: true)),
                    BitConverter.SingleToUInt32Bits(RunBinomialOverflow(n, k, keepGuard: false)));
            }

            byte[] maskA = new byte[32];
            byte[] maskB = new byte[32];
            var sampleVec = Vector128.Create(1f, float.PositiveInfinity, float.NaN, -2f);
            var maxVec = Vector128.Create(float.MaxValue);
            Assert.Equal(RunZeroBitmaskSweep(maskA, sampleVec, maxVec, keepGuard: true), RunZeroBitmaskSweep(maskB, sampleVec, maxVec, keepGuard: false));
            Assert.Equal(maskA, maskB);
        }

        [Fact]
        public void CollectionAndDirectoryChangesNothingCasesMatchBitForBitWithoutGuard()
        {
            foreach (int rawMin in new[] { -100, -1, 0, 3 })
            {
                foreach (long demand in new[] { 0L, 2L, 5L })
                {
                    Assert.Equal(
                        RunBatchMinimumLoop(rawMin, demand, 10, keepGuard: true),
                        RunBatchMinimumLoop(rawMin, demand, 10, keepGuard: false));
                }
            }

            Assert.Equal(RunZeroVectorMaskTally(keepGuard: true), RunZeroVectorMaskTally(keepGuard: false));
            VerifyNullCursorRetentionEquivalence();
            VerifyNullSlotRehashEquivalence();
            VerifyDirectoryWalkBreakEquivalence();
            VerifyRetiredPageSweepEquivalence();
            Assert.Equal(RunEmptyParameterSetScan(Array.Empty<string>(), keepGuard: true), RunEmptyParameterSetScan(Array.Empty<string>(), keepGuard: false));
            Assert.Equal(RunEmptyCaptureArrayScan(Array.Empty<string>(), SampleCaptureTokens, keepGuard: true), RunEmptyCaptureArrayScan(Array.Empty<string>(), SampleCaptureTokens, keepGuard: false));
        }

        private static double[] TinyAngleSamples() =>
            new[]
            {
                0.0,
                -0.0,
                double.Epsilon,
                -double.Epsilon,
                BitConverter.Int64BitsToDouble(0x3c5fffff_ffffffffL),
                -BitConverter.Int64BitsToDouble(0x3c5fffff_ffffffffL),
                BitConverter.Int64BitsToDouble(0x3c600000_00000000L),
                -BitConverter.Int64BitsToDouble(0x3c600000_00000000L),
                BitConverter.Int64BitsToDouble(0x3c600000_ffffffffL),
                -BitConverter.Int64BitsToDouble(0x3c600000_ffffffffL),
            };

        private static void RunSlotMaskPlane(ReadOnlySpan<ushort> sectionRows, ulong transparentTypeMask, Span<ulong> states, Span<ulong> transparentMasks, bool keepGuard)
        {
            const int dim = 16;
            const int wordsPerPlane = dim * dim / 64;
            Span<int> slots = stackalloc int[PlaneBlockIds.Length];
            slots.Fill(-1);
            int nextSlot = 0;
            for (int t = 0; t < PlaneBlockIds.Length; t++)
            {
                if ((transparentTypeMask & (1UL << t)) != 0)
                {
                    slots[t] = nextSlot++;
                }
            }

            Span<ulong> occupancy = stackalloc ulong[3 * wordsPerPlane];
            Span<ulong> planeMasks = stackalloc ulong[PlaneBlockIds.Length * wordsPerPlane];
            for (int z = 0; z < dim; z++)
            {
                occupancy.Clear();
                ulong planeTypes = 0;
                for (int y = 0; y < dim; y++)
                {
                    ReadOnlySpan<ushort> row = sectionRows.Slice((z * dim + y) * dim, dim);
                    AccumulatePlaneRow(row, y, keepGuard, ref planeTypes, occupancy, planeMasks);
                }

                FlushPlaneOccupancyAndMasks(z * wordsPerPlane, planeTypes, slots, occupancy, planeMasks, states, transparentMasks);
            }
        }

        private static void AccumulatePlaneRow(
            ReadOnlySpan<ushort> row,
            int y,
            bool keepGuard,
            ref ulong planeTypes,
            Span<ulong> occupancy,
            Span<ulong> planeMasks)
        {
            const int wordsPerPlane = 4;
            Vector128<ushort> low = Vector128.Create<ushort>(row);
            Vector128<ushort> high = Vector128.Create<ushort>(row.Slice(Vector128<ushort>.Count));
            uint emptyBits = RowMask(low, high, 0);
            uint transparentBits = 0;
            for (int t = 1; t < PlaneBlockIds.Length; t++)
            {
                if (!TransparentByType[t])
                {
                    continue;
                }

                uint typeBits = RowMask(low, high, PlaneBlockIds[t]);
                if (keepGuard && typeBits == 0)
                {
                    continue;
                }

                transparentBits |= typeBits;
                ulong bit = 1UL << t;
                if ((planeTypes & bit) == 0)
                {
                    planeTypes |= bit;
                    planeMasks.Slice(t * wordsPerPlane, wordsPerPlane).Clear();
                }

                SpreadRowMask(planeMasks.Slice(t * wordsPerPlane, wordsPerPlane), typeBits, y);
            }

            uint opaqueBits = ~(emptyBits | transparentBits) & 0xFFFF;
            SpreadRowMask(occupancy.Slice(0, wordsPerPlane), emptyBits, y);
            SpreadRowMask(occupancy.Slice(wordsPerPlane, wordsPerPlane), transparentBits, y);
            SpreadRowMask(occupancy.Slice(2 * wordsPerPlane, wordsPerPlane), opaqueBits, y);
        }

        private static void FlushPlaneOccupancyAndMasks(
            int planeWord,
            ulong planeTypes,
            ReadOnlySpan<int> slots,
            ReadOnlySpan<ulong> occupancy,
            ReadOnlySpan<ulong> planeMasks,
            Span<ulong> states,
            Span<ulong> transparentMasks)
        {
            const int wordsPerPlane = 4;
            const int maskWordsPerId = 64;
            for (int r = 0; r < PlaneOffsets.Length; r++)
            {
                ReadOnlySpan<ulong> words = occupancy.Slice(r * wordsPerPlane, wordsPerPlane);
                if ((words[0] | words[1] | words[2] | words[3]) == 0)
                {
                    continue;
                }

                Span<ulong> target = states.Slice(PlaneOffsets[r] + planeWord, wordsPerPlane);
                for (int i = 0; i < wordsPerPlane; i++)
                {
                    target[i] |= words[i];
                }
            }

            while (planeTypes != 0)
            {
                int t = BitOperations.TrailingZeroCount(planeTypes);
                planeTypes &= planeTypes - 1;
                int maskWord = slots[t] * maskWordsPerId + planeWord;
                for (int i = 0; i < wordsPerPlane; i++)
                {
                    transparentMasks[maskWord + i] |= planeMasks[t * wordsPerPlane + i];
                }
            }
        }

        private static uint RowMask(Vector128<ushort> low, Vector128<ushort> high, int id)
        {
            Vector128<ushort> target = Vector128.Create((ushort)id);
            return Vector128.ExtractMostSignificantBits(Vector128.Equals(low, target))
                | (Vector128.ExtractMostSignificantBits(Vector128.Equals(high, target)) << Vector128<ushort>.Count);
        }

        private static void SpreadRowMask(Span<ulong> words, uint rowBits, int shift)
        {
            ReadOnlySpan<ulong> spread = stackalloc ulong[16]
            {
                0x0000_0000_0000_0000, 0x0000_0000_0000_0001, 0x0000_0000_0001_0000, 0x0000_0000_0001_0001,
                0x0000_0001_0000_0000, 0x0000_0001_0000_0001, 0x0000_0001_0001_0000, 0x0000_0001_0001_0001,
                0x0001_0000_0000_0000, 0x0001_0000_0000_0001, 0x0001_0000_0001_0000, 0x0001_0000_0001_0001,
                0x0001_0001_0000_0000, 0x0001_0001_0000_0001, 0x0001_0001_0001_0000, 0x0001_0001_0001_0001,
            };
            words[0] |= spread[(int)(rowBits & 0xF)] << shift;
            words[1] |= spread[(int)((rowBits >> 4) & 0xF)] << shift;
            words[2] |= spread[(int)((rowBits >> 8) & 0xF)] << shift;
            words[3] |= spread[(int)((rowBits >> 12) & 0xF)] << shift;
        }

        private static float RunCoincidentRatio((float X, float Y)[] pts, (float X, float Y) center, bool keepGuard)
        {
            if (pts.Length == 0)
            {
                return float.NaN;
            }

            int same = 0;
            var shifted = new List<(float X, float Y)>(pts.Length);
            for (int i = 0; i < pts.Length; i++)
            {
                float dx = pts[i].X - center.X;
                float dy = pts[i].Y - center.Y;
                if (dx == 0f && dy == 0f)
                {
                    same++;
                }
                else
                {
                    shifted.Add((dx, dy));
                }
            }

            if (keepGuard && shifted.Count == 0)
            {
                return 1f;
            }

            int best = BestHalfPlaneCount(shifted, out bool sawNaN);
            return sawNaN ? float.NaN : (float)(same + shifted.Count - best) / pts.Length;
        }

        private static int BestHalfPlaneCount(List<(float X, float Y)> shifted, out bool sawNaN)
        {
            sawNaN = false;
            int best = 0;
            for (int i = 0; i < shifted.Count; i++)
            {
                int half = 0;
                for (int j = 0; j < shifted.Count; j++)
                {
                    float c = shifted[i].X * shifted[j].Y - shifted[i].Y * shifted[j].X;
                    float d = shifted[i].X * shifted[j].X + shifted[i].Y * shifted[j].Y;
                    if (float.IsNaN(c) || float.IsNaN(d))
                    {
                        sawNaN = true;
                        return 0;
                    }

                    if (c > 0f || (c == 0f && d > 0f))
                    {
                        half++;
                    }
                }

                if (half > best)
                {
                    best = half;
                }
            }

            return best;
        }

        private static float[] RunSpanningEdges(int count, bool keepGuard)
        {
            if (keepGuard && count <= 1)
            {
                return Array.Empty<float>();
            }

            var edges = new List<(int U, int V, float W)>(count * (count - 1) / 2);
            for (int i = 0; i < count; i++)
            {
                for (int j = i + 1; j < count; j++)
                {
                    edges.Add((i, j, 1f));
                }
            }

            int[] parent = new int[count];
            for (int i = 0; i < count; i++)
            {
                parent[i] = i;
            }

            var chosen = new List<float>();
            foreach (var e in edges)
            {
                if (parent[e.U] != parent[e.V])
                {
                    parent[e.V] = parent[e.U];
                    chosen.Add(e.W);
                }
            }

            return chosen.ToArray();
        }

        private static double RunTinyAngleSeries(double x, bool keepGuard)
        {
            const double hi = 1.5707963267948966d;
            const double lo = 6.123233995736766E-17d;
            const double p0 = 1.66666666666666657415e-01, p1 = -3.25565818622400915405e-01, p2 = 2.01212532134862925881e-01;
            const double p3 = -4.00555345006794114027e-02, p4 = 7.91534994289814532176e-04, p5 = 3.47933107596021167570e-05;
            const double q1 = -2.40339491173441421878e+00, q2 = 2.02094576023350569471e+00, q3 = -6.88283971605453293030e-01, q4 = 7.70381505559019352791e-02;
            int hx = (int)(BitConverter.DoubleToInt64Bits(x) >> 32) & 0x7fffffff;
            if (keepGuard && hx <= 0x3c600000)
            {
                return hi + lo;
            }

            double z = x * x;
            double num = z * (p0 + z * (p1 + z * (p2 + z * (p3 + z * (p4 + z * p5)))));
            double den = 1.0 + z * (q1 + z * (q2 + z * (q3 + z * q4)));
            return hi - (x - (lo - x * (num / den)));
        }

        private static long RunUpperMidpointSearch(int id, int factor, int elemSize, bool keepGuard)
        {
            static long Cost(int k) => k switch
            {
                53 or 54 => 118,
                55 or 56 or 57 or 58 => 236,
                _ => 0,
            };

            long limit = int.MaxValue / (elemSize * (long)factor);
            if (keepGuard && Cost(id) <= limit)
            {
                return int.MaxValue;
            }

            long lo = 1;
            long hi = int.MaxValue;
            while (lo < hi)
            {
                long mid = lo + ((hi - lo + 1) / 2);
                if (Cost(id) <= limit)
                {
                    lo = mid;
                }
                else
                {
                    hi = mid - 1;
                }
            }

            return lo;
        }

        private static float RunShortSpanDelegation(ReadOnlySpan<float> x, bool keepGuard)
        {
            int n = x.Length;
            if (keepGuard && n <= 1)
            {
                return float.NaN;
            }

            if (n <= 24)
            {
                return x.Length <= 1 ? float.NaN : 0f;
            }

            return 1f;
        }

        private static float RunPairwiseSlopes(ReadOnlySpan<float> x, ReadOnlySpan<float> y, bool keepGuard)
        {
            int pairs = checked((int)((long)x.Length * (x.Length - 1L) / 2L));
            if (keepGuard && pairs == 0)
            {
                return float.NaN;
            }

            Span<float> buf = new float[pairs];
            int count = 0;
            for (int i = 0; i < x.Length; i++)
            {
                for (int j = i + 1; j < x.Length; j++)
                {
                    buf[count++] = (y[j] - y[i]) / (x[j] - x[i]);
                }
            }

            return count == 0 ? float.NaN : buf[0];
        }

        private static void RunZeroSquareAccumulator(long[] chunks, ref int lowest, ref int highest, float x, bool keepGuard)
        {
            if (keepGuard && x == 0f)
            {
                return;
            }

            float mag = MathF.Abs(x);
            float scaled = mag < MathF.Pow(2f, -40) ? x * MathF.Pow(2f, 90) : x;
            float prod = scaled * scaled;
            float c = 4097f * scaled;
            float hi = c - (c - scaled);
            float lo = scaled - hi;
            float err = ((hi * hi - prod) + hi * lo + lo * hi) + lo * lo;
            AddIfNonZero(chunks, ref lowest, ref highest, prod);
            AddIfNonZero(chunks, ref lowest, ref highest, err);
        }

        private static void AddIfNonZero(long[] chunks, ref int lowest, ref int highest, float val)
        {
            if (val == 0f)
            {
                return;
            }

            lowest = 0;
            highest = 1;
            chunks[0] += 1;
        }

        private static void RunMergeSortWrapper<T>(T[] items, Comparison<T> cmp, bool keepGuard)
        {
            if (keepGuard && items.Length < 2)
            {
                return;
            }

            Span<T> src = items.AsSpan();
            Span<T> scratch = new T[items.Length].AsSpan();
            if (src.Length < 2)
            {
                return;
            }

            scratch[0] = cmp(src[0], src[1]) <= 0 ? src[0] : src[1];
        }

        private static void RunBackwardVectorScan(ReadOnlySpan<float> v1, ReadOnlySpan<bool> v2, ReadOnlySpan<float> v3, int[] dst, bool simdEnabled, bool keepGuard)
        {
            int len = v1.Length;
            int state = (len << 2) | 2;
            bool vec = simdEnabled && len > 4;
            int stop = vec ? len - (len % 4 == 0 ? 4 : len % 4) : 0;
            for (int i = len - 1; i >= stop; i--)
            {
                if (i == len - 1 || v3[i + 1] == 0f)
                {
                    state = ((i + 1) << 2) | 2;
                }

                if (!v2[i] || v1[i] != 0f)
                {
                    state = (i << 2) | (v2[i] ? 1 : 0);
                }

                dst[i] = state;
            }

            if (keepGuard && !vec)
            {
                return;
            }

            var offsets = Vector128.Create(0, 1, 2, 3);
            var carry = Vector128.Create(state);
            for (int pos = stop - 4; pos >= 0; pos -= 4)
            {
                (carry + offsets).CopyTo(dst.AsSpan(pos));
            }
        }

        private static float RunBinomialOverflow(long n, int k, bool keepGuard)
        {
            if (k < 0 || k > n)
            {
                return 0f;
            }

            k = (int)MathF.Min(k, n - k);
            if (k >= 600)
            {
                return float.PositiveInfinity;
            }

            float prod = 1f;
            for (int i = 1; i <= k; i++)
            {
                prod = prod * (float)(n - k + i) / i;
                if (keepGuard && float.IsInfinity(prod))
                {
                    break;
                }
            }

            if (float.IsPositiveInfinity(prod))
            {
                float fallback = 1f;
                for (int i = 1; i <= k; i++)
                {
                    fallback = fallback * ((float)(n - k + i) / i);
                }

                return fallback;
            }

            return prod;
        }

        private static uint RunZeroBitmaskSweep(byte[] mask, Vector128<float> vals, Vector128<float> maxV, bool keepGuard)
        {
            ref byte r = ref mask[0];
            bool zero = (Unsafe.ReadUnaligned<ulong>(ref r)
                | Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref r, 8))
                | Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref r, 16))
                | Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref r, 24))) == 0UL;
            if (keepGuard && zero)
            {
                return 0u;
            }

            uint total = 0;
            for (int off = 0; off < 32; off += 4)
            {
                uint m = Vector128.LessThanOrEqual(Vector128.Abs(vals), maxV).ExtractMostSignificantBits();
                ref byte p = ref Unsafe.Add(ref r, off);
                uint cur = Unsafe.ReadUnaligned<uint>(ref p);
                Unsafe.WriteUnaligned(ref p, cur & ((m * 0x00204081u) & 0x01010101u));
                total += (cur * 0x01010101u) >> 24;
            }

            return total;
        }

        private static (int Count, long Demand) RunBatchMinimumLoop(int rawMin, long reqDemand, int cap, bool keepGuard)
        {
            int minCount = keepGuard ? Math.Max(0, rawMin) : rawMin;
            int count = 0;
            long demand = 0;
            while (count < cap && (demand < reqDemand || count < minCount))
            {
                demand++;
                count++;
            }

            return (count, demand);
        }

        private static int[] RunZeroVectorMaskTally(bool keepGuard)
        {
            int[] acc = new int[5];
            Vector128<ushort> low = Vector128.Create((ushort)1);
            Vector128<ushort> high = Vector128.Create((ushort)1);
            Vector128<ushort> wLow = Vector128.Create((ushort)7);
            Vector128<ushort> wHigh = Vector128.Create((ushort)9);
            Vector128<ushort> target = Vector128.Create((ushort)2);
            Vector128<ushort> eqLow = Vector128.Equals(low, target);
            Vector128<ushort> eqHigh = Vector128.Equals(high, target);
            uint bits = Vector128.ExtractMostSignificantBits(eqLow)
                | (Vector128.ExtractMostSignificantBits(eqHigh) << Vector128<ushort>.Count);
            uint seen = 0;
            if (!(keepGuard && bits == 0))
            {
                seen |= bits;
                int pop = BitOperations.PopCount(bits);
                acc[0] += pop;
                acc[1] += pop;
                acc[2] += BitOperations.PopCount(bits & 0xFFFFu);
                acc[3] += Vector128.Sum((wLow & eqLow) + (wHigh & eqHigh));
            }

            acc[4] = (int)seen;
            return acc;
        }

        private sealed class RetentionNode
        {
            public RetentionNode? Next { get; init; }

            public nuint Bytes { get; init; }
        }

        private struct RetentionList
        {
            public RetentionNode? Head;
            public RetentionNode? Tail;
            public RetentionNode? Cursor;
        }

        private static void VerifyNullCursorRetentionEquivalence()
        {
            var n2 = new RetentionNode { Next = null, Bytes = 16 };
            var n1 = new RetentionNode { Next = n2, Bytes = 32 };
            var listA = new RetentionList { Head = n1, Tail = n2, Cursor = null };
            RetentionList listB = listA;
            long totalA = 48;
            long totalB = 48;
            RunRetentionSweep(ref listA, ref totalA, keepGuard: true);
            RunRetentionSweep(ref listB, ref totalB, keepGuard: false);
            Assert.Equal(totalA, totalB);
            Assert.True(ReferenceEquals(listA.Head, listB.Head) && ReferenceEquals(listA.Tail, listB.Tail) && ReferenceEquals(listA.Cursor, listB.Cursor));
        }

        private static void RunRetentionSweep(ref RetentionList list, ref long total, bool keepGuard)
        {
            RetentionNode? start = list.Cursor;
            if (keepGuard && start is null)
            {
                return;
            }

            RetentionNode? prev = null;
            for (RetentionNode? cur = list.Head; !ReferenceEquals(cur, start) && cur is not null; cur = cur.Next)
            {
                prev = cur;
            }

            _ = prev;
            for (RetentionNode? cur = start; cur is not null; cur = cur.Next)
            {
                total -= (long)cur.Bytes;
            }
        }

        [StructLayout(LayoutKind.Auto)]
        private readonly struct HashSlot
        {
            public uint Hash { get; init; }
        }

        private static void VerifyNullSlotRehashEquivalence()
        {
            HashSlot[] dstA = new HashSlot[8];
            HashSlot[] dstB = new HashSlot[8];
            RunRehash(oldSlots: null, oldCapacity: 0, dstA, keepGuard: true);
            RunRehash(oldSlots: null, oldCapacity: 0, dstB, keepGuard: false);
            Assert.Equal(dstA, dstB);
        }

        private static void RunRehash(HashSlot[]? oldSlots, int oldCapacity, HashSlot[] nextSlots, bool keepGuard)
        {
            if (keepGuard && oldSlots is null)
            {
                return;
            }

            for (int i = 0; i < oldCapacity; i++)
            {
                if (oldSlots![i].Hash != 0)
                {
                    nextSlots[i] = oldSlots[i];
                }
            }
        }

        private static void VerifyDirectoryWalkBreakEquivalence()
        {
            foreach (string raw in new[] { "/a/b/c", "/a", "/" })
            {
                string root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(raw));
                Assert.Equal(WalkAncestors(root, root, keepGuard: true), WalkAncestors(root, root, keepGuard: false));
            }
        }

        private static List<string> WalkAncestors(string start, string root, bool keepGuard)
        {
            var seen = new List<string>();
            string? current = start;
            while (!string.IsNullOrEmpty(current) && IsUnderOrEqual(current, root))
            {
                seen.Add(current);
                if (keepGuard && string.Equals(current, root, StringComparison.Ordinal))
                {
                    break;
                }

                current = Path.GetDirectoryName(current);
            }

            return seen;
        }

        private static bool IsUnderOrEqual(string? candidate, string root)
        {
            if (string.IsNullOrEmpty(candidate))
            {
                return false;
            }

            if (string.Equals(candidate, root, StringComparison.Ordinal))
            {
                return true;
            }

            return candidate.Length > root.Length
                && candidate.StartsWith(root, StringComparison.Ordinal)
                && (candidate[root.Length] == Path.DirectorySeparatorChar || candidate[root.Length] == Path.AltDirectorySeparatorChar);
        }

        [StructLayout(LayoutKind.Auto)]
        private readonly struct SlabPage
        {
            public SlabPage(nuint bytes, int first, int count)
            {
                Bytes = bytes;
                First = first;
                Count = count;
            }

            public nuint Bytes { get; }

            public int First { get; }

            public int Count { get; }
        }

        private static void VerifyRetiredPageSweepEquivalence()
        {
            int[] slabsA = { -1, -1, -1, -1 };
            int[] slabsB = { -1, -1, -1, -1 };
            SlabPage[] pagesA = { default, new SlabPage(64, 0, 4) };
            SlabPage[] pagesB = { default, new SlabPage(64, 0, 4) };
            Assert.Equal(RunPageSweep(slabsA, pagesA, keepGuard: true), RunPageSweep(slabsB, pagesB, keepGuard: false));
            Assert.Equal(slabsA, slabsB);
        }

        private static long RunPageSweep(int[] slabs, SlabPage[] pages, bool keepGuard)
        {
            long freed = 0;
            for (int i = 0; i < pages.Length; i++)
            {
                ref SlabPage page = ref pages[i];
                if (keepGuard && page.Bytes == 0)
                {
                    continue;
                }

                for (int s = page.First; s < page.First + page.Count; s++)
                {
                    slabs[s] = -2;
                }

                if (page.Bytes != 0)
                {
                    page = default;
                    freed++;
                }
            }

            return freed;
        }

        private static int RunEmptyParameterSetScan(string[] viewParams, bool keepGuard)
        {
            if (keepGuard && viewParams.Length == 0)
            {
                return 0;
            }

            int reports = 0;
            foreach (string id in new[] { "x", "y", "z" })
            {
                if (viewParams.Contains(id, StringComparer.Ordinal))
                {
                    reports++;
                }
            }

            return reports;
        }

        private static int RunEmptyCaptureArrayScan(string[] outerParams, string[] innerIds, bool keepGuard)
        {
            if (keepGuard && outerParams.Length == 0)
            {
                return 0;
            }

            return innerIds.FirstOrDefault(id => outerParams.Contains(id, StringComparer.Ordinal)) is not null ? 1 : 0;
        }
    }
}
