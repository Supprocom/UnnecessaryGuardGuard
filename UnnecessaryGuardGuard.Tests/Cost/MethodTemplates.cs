using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>The method shapes: mostly plain arithmetic and string code, some guards, a few loops with skips and drops, some untyped reads and dereferences.</summary>
    internal static class MethodTemplates
    {
        public static IReadOnlyList<MethodTemplate> All { get; } = new List<MethodTemplate>
        {
            // Plain code with no guard.
            new(
                """
                    public int Calc{n}(int a, int b)
                    {
                        var x = a * 31 + b;
                        for (var i = 0; i < 8; i++)
                        {
                            x = (x << 1) ^ (x >> 3) ^ (i + b);
                        }

                        return x + _count;
                    }
                """,
                22,
                0),
            new(
                """
                    public string Text{n}(string prefix, int number)
                    {
                        var builder = new System.Text.StringBuilder(prefix);
                        builder.Append(':');
                        builder.Append(number);
                        builder.Append(_name);
                        return builder.ToString();
                    }
                """,
                20,
                0),
            new(
                """
                    public long Sum{n}(int[] values)
                    {
                        long total = 0;
                        for (var i = 0; i < values.Length; i++)
                        {
                            total += values[i] * (long)(i + 1);
                        }

                        return total;
                    }
                """,
                20,
                0),
            new(
                """
                    public double Mix{n}(double a, double b, double c)
                    {
                        var m = a * b + c;
                        var n = m * 0.5 - a;
                        return (m + n) / (1.0 + c * c);
                    }
                """,
                12,
                0),
            new(
                """
                    public int Words{n}(string text)
                    {
                        var count = 0;
                        foreach (var part in text.Split(' '))
                        {
                            count += part.Length;
                        }

                        return count + _name.Length;
                    }
                """,
                10,
                0),

            // Guards: if-throw, range, if-return, clamp, ?? throw.
            new(
                """
                    public int Len{n}(string? s)
                    {
                {OV}        if (s == null) throw new System.ArgumentNullException(nameof(s));
                        return s.Length + _count;
                    }
                """,
                4,
                1),
            new(
                """
                    public int Range{n}(int x)
                    {
                        if (x < 0 || x > 1000) throw new System.ArgumentOutOfRangeException(nameof(x));
                        return x * 3 + _count;
                    }
                """,
                3,
                1),
            new(
                """
                    public double Finite{n}(double v)
                    {
                        if (double.IsNaN(v) || double.IsInfinity(v)) return 0.0;
                        return v * 0.5;
                    }
                """,
                3,
                1),
            new(
                """
                    public int Clamp{n}(int x)
                    {
                        return System.Math.Clamp(x, 0, 255) + _count;
                    }
                """,
                1,
                1),
            new(
                """
                    public string Trim{n}(string? s)
                    {
                        var value = s ?? throw new System.ArgumentNullException(nameof(s));
                        return value.Trim();
                    }
                """,
                2,
                1),

            // Loops with a skip (a guard) and a drop (not a guard).
            new(
                """
                    public int CountNonNull{n}(string?[] items)
                    {
                        var count = 0;
                        foreach (var item in items)
                        {
                            if (item == null) continue;
                            count += item.Length;
                        }

                        return count;
                    }
                """,
                1,
                1),
            new(
                """
                    public int Rows{n}(Row[] rows)
                    {
                        var total = 0;
                        foreach (var row in rows)
                        {
                            if (row.IsPadding) continue;
                            total += row.Value;
                        }

                        return total;
                    }
                """,
                2,
                0),

            // Untyped reads and nullable dereferences.
            new(
                """
                    public int Obj{n}(object o)
                    {
                        var s = (string)o;
                        return s.Length;
                    }
                """,
                1,
                0),
            new(
                """
                    public int Forgive{n}(string? s)
                    {
                        return s!.Length + _count;
                    }
                """,
                1,
                0),
            new(
                """
                    public int Deref{n}(string? s)
                    {
                        return s.Length;
                    }
                """,
                1,
                0),
        };
    }
}
