using System;
using System.Collections.Generic;
using System.Globalization;
using UnnecessaryGuardGuard.Facts;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Facts
{
    internal sealed class FloatOpsTests
    {
        private static readonly double[] DoubleSamples =
        {
            0.0, -0.0, double.Epsilon, -double.Epsilon, 2.2250738585072014E-308, -2.2250738585072014E-308,
            0.5, -0.5, 1.0, -1.0, 2.0, -2.0, 10.0, -10.0, double.MaxValue, -double.MaxValue, 1e308, -1e308,
            double.PositiveInfinity, double.NegativeInfinity, double.NaN,
        };

        private static readonly float[] SingleSamples =
        {
            0.0f, -0.0f, float.Epsilon, -float.Epsilon, 1.17549435E-38f, -1.17549435E-38f,
            0.5f, -0.5f, 1.0f, -1.0f, 2.0f, -2.0f, 10.0f, -10.0f, float.MaxValue, -float.MaxValue, 3e38f, -3e38f,
            float.PositiveInfinity, float.NegativeInfinity, float.NaN,
        };

        private static readonly Dictionary<string, Func<double, double>> RealUnaryDouble = new(StringComparer.Ordinal)
        {
            ["Negate"] = static a => -a,
            ["Abs"] = static a => Math.Abs(a),
            ["Sqrt"] = static a => Math.Sqrt(a),
            ["Log"] = static a => Math.Log(a),
            ["Floor"] = static a => Math.Floor(a),
            ["Round"] = static a => Math.Round(a),
            ["Sin"] = static a => Math.Sin(a),
            ["Cos"] = static a => Math.Cos(a),
            ["Exp"] = static a => Math.Exp(a),
            ["Atan"] = static a => Math.Atan(a),
            ["Tanh"] = static a => Math.Tanh(a),
            ["Copy"] = static a => a,
        };

        private static readonly Dictionary<string, Func<float, float>> RealUnarySingle = new(StringComparer.Ordinal)
        {
            ["Negate"] = static a => -a,
            ["Abs"] = static a => MathF.Abs(a),
            ["Sqrt"] = static a => MathF.Sqrt(a),
            ["Log"] = static a => MathF.Log(a),
            ["Floor"] = static a => MathF.Floor(a),
            ["Round"] = static a => MathF.Round(a),
            ["Sin"] = static a => MathF.Sin(a),
            ["Cos"] = static a => MathF.Cos(a),
            ["Exp"] = static a => MathF.Exp(a),
            ["Atan"] = static a => MathF.Atan(a),
            ["Tanh"] = static a => MathF.Tanh(a),
            ["Copy"] = static a => a,
        };

        private static readonly Dictionary<string, Func<double, double, double>> RealBinaryDouble = new(StringComparer.Ordinal)
        {
            ["Add"] = static (a, b) => a + b,
            ["Subtract"] = static (a, b) => a - b,
            ["Multiply"] = static (a, b) => a * b,
            ["Divide"] = static (a, b) => a / b,
            ["Pow"] = static (a, b) => Math.Pow(a, b),
            ["Min"] = static (a, b) => Math.Min(a, b),
            ["Max"] = static (a, b) => Math.Max(a, b),
            ["Remainder"] = static (a, b) => a % b,
        };

        private static readonly Dictionary<string, Func<float, float, float>> RealBinarySingle = new(StringComparer.Ordinal)
        {
            ["Add"] = static (a, b) => a + b,
            ["Subtract"] = static (a, b) => a - b,
            ["Multiply"] = static (a, b) => a * b,
            ["Divide"] = static (a, b) => a / b,
            ["Pow"] = static (a, b) => MathF.Pow(a, b),
            ["Min"] = static (a, b) => MathF.Min(a, b),
            ["Max"] = static (a, b) => MathF.Max(a, b),
            ["Remainder"] = static (a, b) => a % b,
        };

        private static readonly Dictionary<string, Func<FloatClass, FloatClass>> TableUnary = new(StringComparer.Ordinal)
        {
            ["Negate"] = FloatOps.Negate,
            ["Abs"] = FloatOps.Abs,
            ["Sqrt"] = FloatOps.Sqrt,
            ["Log"] = FloatOps.Log,
            ["Floor"] = FloatOps.Floor,
            ["Round"] = FloatOps.Round,
            ["Sin"] = FloatOps.Sin,
            ["Cos"] = FloatOps.Cos,
            ["Exp"] = FloatOps.Exp,
            ["Atan"] = FloatOps.Atan,
            ["Tanh"] = FloatOps.Tanh,
            ["Copy"] = FloatOps.Copy,
        };

        private static readonly Dictionary<string, Func<FloatClass, FloatClass, FloatClass>> TableBinary = new(StringComparer.Ordinal)
        {
            ["Add"] = FloatOps.Add,
            ["Subtract"] = FloatOps.Subtract,
            ["Multiply"] = FloatOps.Multiply,
            ["Divide"] = FloatOps.Divide,
            ["Pow"] = FloatOps.Pow,
            ["Min"] = FloatOps.Min,
            ["Max"] = FloatOps.Max,
            ["Remainder"] = FloatOps.Remainder,
        };

        [Theory]
        [InlineData("Negate")]
        [InlineData("Abs")]
        [InlineData("Sqrt")]
        [InlineData("Log")]
        [InlineData("Floor")]
        [InlineData("Round")]
        [InlineData("Sin")]
        [InlineData("Cos")]
        [InlineData("Exp")]
        [InlineData("Atan")]
        [InlineData("Tanh")]
        [InlineData("Copy")]
        public void UnaryTableContainsRealDoubleResult(string operation)
        {
            Func<double, double> real = RealUnaryDouble[operation];
            Func<FloatClass, FloatClass> table = TableUnary[operation];
            var failures = new List<string>();
            foreach (double a in DoubleSamples)
            {
                FloatClass actual = FloatClass.Of(real(a));
                FloatClass allowed = table(FloatClass.Of(a));
                if (!allowed.Contains(actual))
                {
                    failures.Add(Describe(operation, "double", Format(a), b: null, actual: actual, allowed: allowed));
                }
            }

            Assert.Empty(failures);
        }

        [Theory]
        [InlineData("Negate")]
        [InlineData("Abs")]
        [InlineData("Sqrt")]
        [InlineData("Log")]
        [InlineData("Floor")]
        [InlineData("Round")]
        [InlineData("Sin")]
        [InlineData("Cos")]
        [InlineData("Exp")]
        [InlineData("Atan")]
        [InlineData("Tanh")]
        [InlineData("Copy")]
        public void UnaryTableContainsRealSingleResult(string operation)
        {
            Func<float, float> real = RealUnarySingle[operation];
            Func<FloatClass, FloatClass> table = TableUnary[operation];
            var failures = new List<string>();
            foreach (float a in SingleSamples)
            {
                FloatClass actual = FloatClass.Of(real(a));
                FloatClass allowed = table(FloatClass.Of(a));
                if (!allowed.Contains(actual))
                {
                    failures.Add(Describe(operation, "float", Format(a), b: null, actual: actual, allowed: allowed));
                }
            }

            Assert.Empty(failures);
        }

        [Theory]
        [InlineData("Add")]
        [InlineData("Subtract")]
        [InlineData("Multiply")]
        [InlineData("Divide")]
        [InlineData("Pow")]
        [InlineData("Min")]
        [InlineData("Max")]
        [InlineData("Remainder")]
        public void BinaryTableContainsRealDoubleResult(string operation)
        {
            Func<double, double, double> real = RealBinaryDouble[operation];
            Func<FloatClass, FloatClass, FloatClass> table = TableBinary[operation];
            var failures = new List<string>();
            foreach (double a in DoubleSamples)
            {
                foreach (double b in DoubleSamples)
                {
                    FloatClass actual = FloatClass.Of(real(a, b));
                    FloatClass allowed = table(FloatClass.Of(a), FloatClass.Of(b));
                    if (!allowed.Contains(actual))
                    {
                        failures.Add(Describe(operation, "double", Format(a), Format(b), actual, allowed));
                    }
                }
            }

            Assert.Empty(failures);
        }

        [Theory]
        [InlineData("Add")]
        [InlineData("Subtract")]
        [InlineData("Multiply")]
        [InlineData("Divide")]
        [InlineData("Pow")]
        [InlineData("Min")]
        [InlineData("Max")]
        [InlineData("Remainder")]
        public void BinaryTableContainsRealSingleResult(string operation)
        {
            Func<float, float, float> real = RealBinarySingle[operation];
            Func<FloatClass, FloatClass, FloatClass> table = TableBinary[operation];
            var failures = new List<string>();
            foreach (float a in SingleSamples)
            {
                foreach (float b in SingleSamples)
                {
                    FloatClass actual = FloatClass.Of(real(a, b));
                    FloatClass allowed = table(FloatClass.Of(a), FloatClass.Of(b));
                    if (!allowed.Contains(actual))
                    {
                        failures.Add(Describe(operation, "float", Format(a), Format(b), actual, allowed));
                    }
                }
            }

            Assert.Empty(failures);
        }

        [Fact]
        public void MinAndMaxPropagateNaNInThisRuntime()
        {
            Assert.True(double.IsNaN(Math.Min(double.NaN, 1.0)));
            Assert.True(double.IsNaN(Math.Max(1.0, double.NaN)));
            Assert.True(float.IsNaN(MathF.Min(float.NaN, 1.0f)));
            Assert.True(float.IsNaN(MathF.Max(1.0f, float.NaN)));
        }

        [Fact]
        public void SubtractOfNonFiniteAndFiniteIsNonFinite()
        {
            Assert.True(FloatClass.NonFinite.Contains(FloatOps.Subtract(FloatClass.NonFinite, FloatClass.Finite)));
            Assert.True(FloatClass.NonFinite.Contains(FloatOps.Subtract(FloatClass.Finite, FloatClass.NonFinite)));
            Assert.True(FloatOps.Subtract(FloatClass.NonFinite, FloatClass.Finite).Intersect(FloatClass.Finite).IsEmpty);
        }

        [Fact]
        public void AddAndMultiplyOfNonFiniteAreNonFinite()
        {
            Assert.True(FloatClass.NonFinite.Contains(FloatOps.Add(FloatClass.NonFinite, FloatClass.Finite)));
            Assert.True(FloatClass.NonFinite.Contains(FloatOps.Add(FloatClass.Finite, FloatClass.NonFinite)));
            Assert.True(FloatClass.NonFinite.Contains(FloatOps.Multiply(FloatClass.NonFinite, FloatClass.Finite)));
            Assert.True(FloatClass.NonFinite.Contains(FloatOps.Multiply(FloatClass.Finite, FloatClass.NonFinite)));
        }

        [Fact]
        public void DivideOfNonFiniteNumeratorIsNonFiniteButNonFiniteDenominatorCanGiveZero()
        {
            Assert.True(FloatClass.NonFinite.Contains(FloatOps.Divide(FloatClass.NonFinite, FloatClass.Finite)));
            FloatClass finiteOverNonFinite = FloatOps.Divide(FloatClass.Finite, FloatClass.NonFinite);
            Assert.True(finiteOverNonFinite.Contains(FloatClass.Zero));
            Assert.False(FloatClass.NonFinite.Contains(finiteOverNonFinite));
        }

        [Fact]
        public void ExpOfNegativeInfinityContainsZero()
        {
            Assert.True(FloatOps.Exp(FloatClass.NegativeInfinity).Contains(FloatClass.Zero));
        }

        [Fact]
        public void PowWithZeroExponentContainsPositiveForEveryBase()
        {
            Assert.True(FloatOps.Pow(FloatClass.All, FloatClass.Zero).Contains(FloatClass.Positive));
            Assert.True(FloatOps.Pow(FloatClass.NaN, FloatClass.Zero).Contains(FloatClass.Positive));
            Assert.True(FloatOps.Pow(FloatClass.NonFinite, FloatClass.Zero).Contains(FloatClass.Positive));
        }

        [Fact]
        public void SingleValueRowsAreExact()
        {
            Assert.Equal(FloatClass.NaN, FloatOps.Divide(FloatClass.Zero, FloatClass.Zero));
            Assert.Equal(FloatClass.NaN, FloatOps.Multiply(FloatClass.Zero, FloatClass.PositiveInfinity));
            Assert.Equal(FloatClass.NaN, FloatOps.Subtract(FloatClass.PositiveInfinity, FloatClass.PositiveInfinity));
            Assert.Equal(FloatClass.NaN, FloatOps.Sqrt(FloatClass.Negative));
            Assert.Equal(FloatClass.NegativeInfinity, FloatOps.Log(FloatClass.Zero));
            Assert.Equal(FloatClass.Zero, FloatOps.Exp(FloatClass.NegativeInfinity));
            Assert.Equal(FloatClass.NaN, FloatOps.Min(FloatClass.NaN, FloatClass.Positive));
        }

        [Fact]
        public void EmptyOperandGivesEmptyResult()
        {
            Assert.True(FloatOps.Add(FloatClass.Empty, FloatClass.All).IsEmpty);
            Assert.True(FloatOps.Sqrt(FloatClass.Empty).IsEmpty);
        }

        [Fact]
        public void CastToIntegerGivesTheWholeTargetRangeEvenForNaN()
        {
            Interval range = Interval.Range(int.MinValue, int.MaxValue);
            Assert.Equal(range, FloatOps.CastToInteger(FloatClass.NaN, range));
            Assert.Equal(range, FloatOps.CastToInteger(FloatClass.Zero, range));
            Assert.True(FloatOps.CastToInteger(FloatClass.Empty, range).IsEmpty);
        }

        private static string Format(double value) => value.ToString("R", CultureInfo.InvariantCulture);

        private static string Format(float value) => value.ToString("R", CultureInfo.InvariantCulture);

        private static string Describe(string operation, string width, string a, string? b, FloatClass actual, FloatClass allowed)
        {
            string operands = b is null ? a : a + ", " + b;
            return operation + "(" + width + ": " + operands + ") gave " + actual + " but the table allows " + allowed;
        }
    }
}
