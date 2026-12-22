using System;

namespace UnnecessaryGuardGuard.Facts
{
    /// <summary>
    /// The sound forward table for float operations (spec section 3). Each operation takes the class sets of its
    /// operands and returns a set containing the class of the real result for every pair of values in those sets.
    /// The rules are the same for double and float: overflow, underflow and the special cases do not depend on the
    /// width at the level of classes, so one entry point serves both (the tests run both widths against it).
    /// Min and Max assume the .NET behaviour: a NaN operand gives NaN.
    /// </summary>
    internal static class FloatOps
    {
        private const int Nan = FloatClass.NaNBit;
        private const int NegInf = FloatClass.NegativeInfinityBit;
        private const int Neg = FloatClass.NegativeBit;
        private const int Zero = FloatClass.ZeroBit;
        private const int Pos = FloatClass.PositiveBit;
        private const int PosInf = FloatClass.PositiveInfinityBit;
        private const int Everything = FloatClass.AllBits;

        /// <summary><c>a + b</c>.</summary>
        public static FloatClass Add(FloatClass a, FloatClass b) => Lift(a, b, AddPair);

        /// <summary><c>a - b</c>.</summary>
        public static FloatClass Subtract(FloatClass a, FloatClass b) => Lift(a, b, SubtractPair);

        /// <summary><c>a * b</c>.</summary>
        public static FloatClass Multiply(FloatClass a, FloatClass b) => Lift(a, b, MultiplyPair);

        /// <summary><c>a / b</c>.</summary>
        public static FloatClass Divide(FloatClass a, FloatClass b) => Lift(a, b, DividePair);

        /// <summary><c>-a</c>.</summary>
        public static FloatClass Negate(FloatClass a) => Lift(a, NegateClass);

        /// <summary><c>Abs(a)</c>.</summary>
        public static FloatClass Abs(FloatClass a) => Lift(a, AbsPair);

        /// <summary><c>Sqrt(a)</c>.</summary>
        public static FloatClass Sqrt(FloatClass a) => Lift(a, SqrtPair);

        /// <summary><c>Log(a)</c>.</summary>
        public static FloatClass Log(FloatClass a) => Lift(a, LogPair);

        /// <summary><c>Floor(a)</c>.</summary>
        public static FloatClass Floor(FloatClass a) => Lift(a, FloorPair);

        /// <summary><c>Ceiling(a)</c>.</summary>
        public static FloatClass Ceiling(FloatClass a) => Lift(a, CeilingPair);

        /// <summary><c>Round(a)</c>.</summary>
        public static FloatClass Round(FloatClass a) => Lift(a, RoundPair);

        /// <summary><c>Sin(a)</c>.</summary>
        public static FloatClass Sin(FloatClass a) => Lift(a, SinPair);

        /// <summary><c>Cos(a)</c>.</summary>
        public static FloatClass Cos(FloatClass a) => Lift(a, CosPair);

        /// <summary><c>Exp(a)</c>.</summary>
        public static FloatClass Exp(FloatClass a) => Lift(a, ExpPair);

        /// <summary><c>Pow(x, y)</c>.</summary>
        public static FloatClass Pow(FloatClass x, FloatClass y) => Lift(x, y, PowPair);

        /// <summary><c>Min(a, b)</c>.</summary>
        public static FloatClass Min(FloatClass a, FloatClass b) => Lift(a, b, MinPair);

        /// <summary><c>Max(a, b)</c>.</summary>
        public static FloatClass Max(FloatClass a, FloatClass b) => Lift(a, b, MaxPair);

        /// <summary><c>Atan(a)</c>.</summary>
        public static FloatClass Atan(FloatClass a) => Lift(a, SaturatePair);

        /// <summary><c>Tanh(a)</c>.</summary>
        public static FloatClass Tanh(FloatClass a) => Lift(a, SaturatePair);

        /// <summary><c>a % b</c>.</summary>
        public static FloatClass Remainder(FloatClass a, FloatClass b) => Lift(a, b, RemainderPair);

        /// <summary>A copy, a store or a load: the class is unchanged.</summary>
        public static FloatClass Copy(FloatClass a) => a;

        /// <summary>
        /// A cast to an integer type. Out-of-range values and NaN give an unspecified integer, so any operand gives
        /// the whole range of the target type (<paramref name="targetRange"/>); no operand gives no value.
        /// </summary>
        public static Interval CastToInteger(FloatClass operand, Interval targetRange) =>
            operand.IsEmpty ? Interval.Empty : targetRange;

        private static FloatClass Lift(FloatClass a, Func<int, int> single)
        {
            int result = 0;
            foreach (int x in FloatClass.EachBit)
            {
                if ((a.Bits & x) != 0)
                {
                    result |= single(x);
                }
            }

            return FloatClass.FromBits(result);
        }

        private static FloatClass Lift(FloatClass a, FloatClass b, Func<int, int, int> pair)
        {
            int result = 0;
            foreach (int x in FloatClass.EachBit)
            {
                if ((a.Bits & x) == 0)
                {
                    continue;
                }

                foreach (int y in FloatClass.EachBit)
                {
                    if ((b.Bits & y) != 0)
                    {
                        result |= pair(x, y);
                    }
                }
            }

            return FloatClass.FromBits(result);
        }

        private static bool IsInfinite(int c) => c == NegInf || c == PosInf;

        private static bool IsNegativeSide(int c) => c == NegInf || c == Neg;

        private static int NegateClass(int c) =>
            c switch
            {
                NegInf => PosInf,
                PosInf => NegInf,
                Neg => Pos,
                Pos => Neg,
                _ => c,
            };

        private static int AddPair(int a, int b)
        {
            if (a == Nan || b == Nan)
            {
                return Nan;
            }

            if (a == NegInf)
            {
                return b == PosInf ? Nan : NegInf;
            }

            if (a == PosInf)
            {
                return b == NegInf ? Nan : PosInf;
            }

            if (b == NegInf || b == PosInf || a == Zero)
            {
                return b;
            }

            if (b == Zero)
            {
                return a;
            }

            if (a == b)
            {
                return a == Neg ? Neg | NegInf : Pos | PosInf;
            }

            return Neg | Zero | Pos;
        }

        private static int SubtractPair(int a, int b) => AddPair(a, NegateClass(b));

        private static int MultiplyPair(int a, int b)
        {
            if (a == Nan || b == Nan)
            {
                return Nan;
            }

            if ((IsInfinite(a) && b == Zero) || (IsInfinite(b) && a == Zero))
            {
                return Nan;
            }

            if (a == Zero || b == Zero)
            {
                return Zero;
            }

            bool negative = IsNegativeSide(a) != IsNegativeSide(b);
            if (IsInfinite(a) || IsInfinite(b))
            {
                return negative ? NegInf : PosInf;
            }

            return negative ? Neg | NegInf | Zero : Pos | PosInf | Zero;
        }

        private static int DividePair(int a, int b)
        {
            if (a == Nan || b == Nan || (IsInfinite(a) && IsInfinite(b)))
            {
                return Nan;
            }

            if (a == Zero)
            {
                return b == Zero ? Nan : Zero;
            }

            if (b == Zero)
            {
                return NegInf | PosInf;
            }

            if (IsInfinite(b))
            {
                return Zero;
            }

            bool negative = IsNegativeSide(a) != IsNegativeSide(b);
            if (IsInfinite(a))
            {
                return negative ? NegInf : PosInf;
            }

            return negative ? Neg | NegInf | Zero : Pos | PosInf | Zero;
        }

        private static int AbsPair(int c) =>
            c switch
            {
                NegInf or PosInf => PosInf,
                Neg or Pos => Pos,
                _ => c,
            };

        private static int SqrtPair(int c) =>
            c switch
            {
                Zero => Zero,
                Pos => Pos,
                PosInf => PosInf,
                NegInf or Neg or Nan => Nan,
                _ => throw new System.Diagnostics.UnreachableException(),
            };

        private static int LogPair(int c) =>
            c switch
            {
                Zero => NegInf,
                Pos => Neg | Zero | Pos,
                PosInf => PosInf,
                NegInf or Neg or Nan => Nan,
                _ => throw new System.Diagnostics.UnreachableException(),
            };

        private static int FloorPair(int c) => c == Pos ? Zero | Pos : c;

        private static int CeilingPair(int c) => c == Neg ? Neg | Zero : c;

        private static int RoundPair(int c) =>
            c switch
            {
                Neg => Neg | Zero,
                Pos => Zero | Pos,
                _ => c,
            };

        private static int SinPair(int c) =>
            c switch
            {
                Zero => Zero,
                Neg or Pos => Neg | Zero | Pos,
                NegInf or PosInf or Nan => Nan,
                _ => throw new System.Diagnostics.UnreachableException(),
            };

        private static int CosPair(int c) =>
            c switch
            {
                Neg or Zero or Pos => Neg | Zero | Pos,
                NegInf or PosInf or Nan => Nan,
                _ => throw new System.Diagnostics.UnreachableException(),
            };

        private static int ExpPair(int c) =>
            c switch
            {
                Nan => Nan,
                NegInf => Zero,
                Neg => Zero | Pos,
                Zero => Pos,
                Pos => Pos | PosInf,
                PosInf => PosInf,
                _ => throw new System.Diagnostics.UnreachableException(),
            };

        private static int SaturatePair(int c) =>
            c switch
            {
                NegInf => Neg,
                PosInf => Pos,
                _ => c,
            };

        private static int PowPair(int x, int y)
        {
            if (y == Zero)
            {
                return Pos;
            }

            if (y == Nan)
            {
                // pow(1, NaN) is 1, so a base that can be 1 can give a positive result.
                return x == Neg || x == Pos ? Nan | Pos : Nan;
            }

            return x switch
            {
                Nan => Nan,
                Zero => PowZeroBase(y),
                NegInf => PowNegativeInfinityBase(y),
                PosInf => y == Pos || y == PosInf ? PosInf : Zero,
                Neg => PowNegativeBase(y),
                Pos => Pos | Zero | PosInf,
                _ => throw new System.Diagnostics.UnreachableException(),
            };
        }

        private static int PowZeroBase(int y) =>
            y switch
            {
                Pos or PosInf => Zero,
                NegInf => PosInf,
                Neg => NegInf | PosInf,
                _ => throw new System.Diagnostics.UnreachableException(),
            };

        private static int PowNegativeInfinityBase(int y) =>
            y switch
            {
                PosInf => PosInf,
                Pos => NegInf | PosInf,
                NegInf or Neg => Zero,
                _ => throw new System.Diagnostics.UnreachableException(),
            };

        private static int PowNegativeBase(int y) =>
            y switch
            {
                PosInf => PosInf | Zero | Pos,
                NegInf => Zero | PosInf | Pos,
                Pos or Neg => Everything,
                _ => throw new System.Diagnostics.UnreachableException(),
            };

        private enum FloatOrder
        {
            NegInf,
            Neg,
            Zero,
            Pos,
            PosInf,
        }

        private static FloatOrder Order(int c) =>
            c switch
            {
                NegInf => FloatOrder.NegInf,
                Neg => FloatOrder.Neg,
                Zero => FloatOrder.Zero,
                Pos => FloatOrder.Pos,
                PosInf => FloatOrder.PosInf,
                _ => throw new System.Diagnostics.UnreachableException(),
            };

        private static int MinPair(int a, int b)
        {
            if (a == Nan || b == Nan)
            {
                return Nan;
            }

            return Order(a) <= Order(b) ? a : b;
        }

        private static int MaxPair(int a, int b)
        {
            if (a == Nan || b == Nan)
            {
                return Nan;
            }

            return Order(a) >= Order(b) ? a : b;
        }

        private static int RemainderPair(int a, int b)
        {
            if (a == Nan || b == Nan || IsInfinite(a) || b == Zero)
            {
                return Nan;
            }

            if (IsInfinite(b) || a == Zero)
            {
                return a;
            }

            return a == Neg ? Neg | Zero : Pos | Zero;
        }
    }
}
