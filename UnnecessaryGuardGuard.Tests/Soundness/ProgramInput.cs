using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>One set of arguments for a generated program.</summary>
    internal sealed class ProgramInput
    {
        private static readonly double[] EdgeValues =
        {
            0.0, -0.0, double.Epsilon, -double.Epsilon, 2.2250738585072014E-308, -2.2250738585072014E-308, 1.0, -1.0, 0.5, -0.5, 2.0, 10.0,
            100.0, double.MaxValue, -double.MaxValue, 1e308, -1e308, 3e38, -3e38, 1e-40, double.PositiveInfinity, double.NegativeInfinity,
            double.NaN,
        };

        private static readonly int[] EdgeIntegers = { int.MinValue, -1, 0, 1, 5, int.MaxValue };

        private static readonly int[] EdgeOpcodes = { 2, 26, 47, 9, 0, 3, -1, -5 };

        public ProgramInput(double[] a, double[] b, int[] k, int op)
        {
            A = a;
            B = b;
            K = k;
            Op = op;
        }

        public double[] A { get; }

        public double[] B { get; }

        public int[] K { get; }

        public int Op { get; }

        public static IReadOnlyList<ProgramInput> Make(SoundnessRandom random, int count, int length)
        {
            var inputs = new List<ProgramInput>(count);
            if (count > 0)
            {
                inputs.Add(new ProgramInput(Array.Empty<double>(), Array.Empty<double>(), Array.Empty<int>(), -1));
            }

            if (count > 1)
            {
                inputs.Add(new ProgramInput(new[] { double.NaN }, new[] { -1.0 }, new[] { -1 }, 0));
            }

            while (inputs.Count < count)
            {
                int itemLength = random.Chance(0.1) ? 0 : random.Chance(0.15) ? 1 : length;
                inputs.Add(new ProgramInput(
                    Values(random, itemLength),
                    Values(random, itemLength),
                    Enumerable.Range(0, itemLength).Select(_ => random.Chance(0.7) ? random.Pick(EdgeIntegers) : random.Next(200) - 100).ToArray(),
                    random.Chance(0.8) ? random.Pick(EdgeOpcodes) : random.Next(80) - 20));
            }

            return inputs;
        }

        public override string ToString() =>
            "a=[" + Join(A) + "] b=[" + Join(B) + "] k=[" + string.Join(", ", K) + "] op=" + Op.ToString(CultureInfo.InvariantCulture);

        private static string Join(double[] values) => string.Join(", ", values.Select(value => value.ToString("R", CultureInfo.InvariantCulture)));

        private static double[] Values(SoundnessRandom random, int length)
        {
            var values = new double[length];
            for (int index = 0; index < length; index++)
            {
                values[index] = Value(random);
            }

            return values;
        }

        private static double Value(SoundnessRandom random)
        {
            int pick = random.Next(10);
            if (pick < 6)
            {
                return random.Pick(EdgeValues);
            }

            if (pick < 8)
            {
                return (random.NextUnit() - 0.5) * 200.0;
            }

            return pick < 9 ? BitConverter.Int64BitsToDouble((long)random.NextBits()) : Math.Round((random.NextUnit() - 0.5) * 20.0);
        }
    }
}
