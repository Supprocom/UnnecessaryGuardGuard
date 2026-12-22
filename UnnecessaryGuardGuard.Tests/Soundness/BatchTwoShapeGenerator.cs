using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// Programs for the fact sources batch 2 added (0c47ba6..d031bfa): always-true parts (UGG1005), private-state facts, caller member
    /// facts, catch-all default arms, silent callees, half relations, and shift and division ranges. Every program holds every variant of
    /// its source, so the row of each variant counts every program of the shape. Each guard mixes parts the facts decide with parts they do not.
    /// </summary>
    internal sealed class BatchTwoShapeGenerator
    {
        private static readonly string[] LeavingActions = { "continue;", "throw new InvalidOperationException();", "return \"early\";" };
        private static readonly string[] Actions = { "valid = 0;", "continue;", "throw new InvalidOperationException();" };
        private static readonly string[] TrueParts = { "n <= 7", "n == 0", "m < 4", "m >= 0", "(int)e < 3", "(int)e >= 0", "s.Length > 1", "w.Length >= 2", "!(n > 0)", "n + m < 4" };
        private static readonly string[] OtherParts = { "m > 5", "n > 0", "k[i] < 0", "a[i] < 0", "m == 2", "(int)e == 1", "s.Length > 3", "w.Length > 2" };
        private static readonly int[] Thresholds = { 3, 5 };
        private static readonly int[] OffsetsPastThreshold = { 3, 3, 20, 40 };
        private static readonly int[] Divisors = { 24, 7, 4 };

        private readonly SoundnessRandom _random;

        public BatchTwoShapeGenerator(SoundnessRandom random) => _random = random;

        /// <summary>A guard with an always-true part: its code after it never runs. Half the programs hold the guard in a block, so what follows the block still runs.</summary>
        public ProgramSpec AlwaysTrue(string name, string type)
        {
            string en = name + "_E";
            string members = "    public enum " + en + " { A, B, C }\n\n";
            var guarded = new List<ProgramItem>
            {
                Leaving(1 + _random.Next(2)),
                new RawItem("Step(\"dead\");"),
                new RawItem("result[i] = (" + type + ")(a[i] + n);"),
                GuardDoing(_random.Pick(Actions), "n > 0", "m > 5", "k[i] > 3", "a[i] < 0"),
            };
            var items = new List<ProgramItem>
            {
                new RawItem("int n = k[i] & 0;"),
                new RawItem("int m = k[i] & 3;"),
                new RawItem("var e = k[i] > 0 ? " + en + ".A : " + en + ".B;"),
                new RawItem("string s = \"ab\" + (k[i] & 1);"),
                new RawItem("double[] w = new double[2 + (k[i] & 1)];"),
            };
            if (_random.Chance(0.5))
            {
                items.Add(new NestedItem("if (k[i] != 7)", guarded, string.Empty));
                items.Add(new RawItem("result[i] = (" + type + ")(m + 1);"));
            }
            else
            {
                items.AddRange(guarded);
            }

            return new ProgramSpec(name, type, items) { Shape = "always-true", Members = members };
        }

        /// <summary>Private fields read in a class: one written only in the constructor (its facts hold), one also written by a public method (they do not).</summary>
        public ProgramSpec PrivateState(string name, string type)
        {
            string fixedBox = name + "_Fixed";
            string mutableBox = name + "_Mutable";
            string fixedOpen = "public sealed class " + fixedBox + "\n    {\n        private int _n;\n        private string? _s;\n\n        public " + fixedBox + "(int v) { _n = v & 3; _s = \"ab\"; }\n";
            string mutableOpen = "public sealed class " + mutableBox + "\n    {\n        private int _n;\n        private string? _s;\n\n        public " + mutableBox
                + "(int v) { _n = v & 3; _s = \"ab\"; }\n\n        public void Reset(int v, string? s) { _n = v; _s = s; }\n";
            var helpers = new List<HelperSpec>
            {
                new("public int Read()", new List<ProgramItem> { GuardDoing("return -1;", "_n < 0", "_n > 3", "_n == 2", "_n == 7", "_s is null", "_s.Length == 0", "_s.Length > 2"), new RawItem("return _n + _s.Length;") })
                {
                    Open = fixedOpen,
                    Close = "}",
                },
                new("public int Read()", new List<ProgramItem> { GuardDoing("return -1;", "_n < 0", "_n > 3", "_n == 2", "_n == 7", "_s is null", "_s.Length == 0", "_s.Length > 2"), new RawItem("return _n + _s.Length;") })
                {
                    Open = mutableOpen,
                    Close = "}",
                },
            };
            var items = new List<ProgramItem>
            {
                new RawItem("var fx = new " + fixedBox + "(k[i]);"),
                new RawItem("var mu = new " + mutableBox + "(k[i]);"),
                new RawItem("if (op > 20) mu.Reset(k[i] > 0 ? 9 : -4, k[i] > 3 ? null : \"\");"),
                new RawItem("result[i] = (" + type + ")(fx.Read() + mu.Read());"),
            };
            return new ProgramSpec(name, type, items) { Shape = "private-state", Helpers = helpers };
        }

        /// <summary>A get-only member of a parameter: every caller's own check leaves it as the method sees it, unless one caller does not check or reassigns the argument.</summary>
        public ProgramSpec CallerMember(string name, string type)
        {
            string target = name + "_T";
            string register = name + "_Reg";
            string members = "    public readonly struct " + target + " { public " + target + "(string? s) { Symbol = s; } public string? Symbol { get; } }\n\n";
            var helpers = new List<HelperSpec>
            {
                new(
                    "private static int " + register + "(" + target + " t)",
                    new List<ProgramItem>
                    {
                        GuardDoing("return -1;", "t.Symbol is null", "t.Symbol == null", "t.Symbol is not null && t.Symbol.Length == 0", "t.Symbol is not null && t.Symbol.Length > 2"),
                        new RawItem("return t.Symbol.Length;"),
                    }),
            };
            var items = new List<ProgramItem>
            {
                new RawItem("var t = new " + target + "(k[i] > 0 ? \"ab\" : null);"),
                new RawItem("int r1 = 0;"),
                new NestedItem("if (t.Symbol is not null)", new List<ProgramItem> { new RawItem("r1 = " + register + "(t);") }, string.Empty),
                _random.Chance(0.5)
                    ? new NestedItem("if (op > 20)", new List<ProgramItem> { new RawItem("r1 += " + register + "(t);") }, string.Empty)
                    : new NestedItem("if (t.Symbol is not null)", new List<ProgramItem> { new RawItem("t = new " + target + "(null);"), new RawItem("r1 += " + register + "(t);") }, string.Empty),
                new RawItem("result[i] = (" + type + ")r1;"),
            };
            return new ProgramSpec(name, type, items) { Shape = "caller-member", Members = members, Helpers = helpers };
        }

        /// <summary>A catch-all arm over a remainder of a signed and of an unsigned dividend, in a switch expression and a switch statement.</summary>
        public ProgramSpec DefaultArm(string name, string type)
        {
            var items = new List<ProgramItem>
            {
                new RawItem("int r = (k[i] % 6) switch { 0 => 0, 1 => 1, 2 => 2, 3 => 2, 4 => 3, _ => 9 };"),
                new RawItem("uint u = (uint)(k[i] & 0x7fffffff);"),
                new RawItem("int q = (u % 6u) switch { 0u => 0, 1u => 1, 2u => 2, 3u => 2, 4u => 3, _ => 9 };"),
                new RawItem("int t = 0;"),
                new NestedItem(
                    "switch (k[i] & 7)",
                    new List<ProgramItem>
                    {
                        new RawItem("case 0: t = 1; break;"),
                        new RawItem("case 1: t = 2; break;"),
                        new RawItem("case 2: t = 3; break;"),
                        new RawItem("case 3: t = 4; break;"),
                        new RawItem("case 4: t = 5; break;"),
                        new RawItem("case 5: t = 6; break;"),
                        new RawItem("default: t = 9; break;"),
                    },
                    string.Empty),
                Guard("r > 8", "r < 0", "r == 9", "r == 3", "q > 8", "q == 9", "q < 4", "q == 3", "t > 8", "t == 9", "t < 1", "t == 3"),
                new RawItem("result[i] = (" + type + ")(r + q + t);"),
                Guard("r > 8", "r == 9", "q == 9", "t > 8", "t == 9"),
            };
            return new ProgramSpec(name, type, items) { Shape = "default-arm" };
        }

        /// <summary>Callees that write only locals (a guard before them may go), one that writes a field and one that can divide by zero (it may not).</summary>
        public ProgramSpec SilentCallee(string name, string type)
        {
            string count = name + "_count";
            string members = "    private static float " + name + "_Twice(float x) { return x * 2f; }\n\n"
                + "    private static void " + name + "_Split(float x, out float lo, out float hi) { lo = x; hi = 0f; }\n\n"
                + "    private static void " + name + "_Nothing(float a, float b) { }\n\n"
                + "    private static int " + count + ";\n\n"
                + "    private static void " + name + "_Store(float x) { " + count + "++; }\n\n"
                + "    private static int " + name + "_Div(int p, int q) { return p / q; }\n\n";
            var helpers = new List<HelperSpec>
            {
                new(
                    "private static void " + name + "_Local(double v)",
                    new List<ProgramItem>
                    {
                        GuardDoing("return;", "v == 0", "v == 1", "!double.IsFinite(v)", "v < 0"),
                        new RawItem("var tw = " + name + "_Twice((float)v);"),
                        new RawItem(name + "_Split(tw, out var lo, out var hi);"),
                        new RawItem(name + "_Nothing(lo, hi);"),
                    }),
                new(
                    "private static void " + name + "_Field(double v)",
                    new List<ProgramItem>
                    {
                        GuardDoing("return;", "v == 0", "v == 1", "!double.IsFinite(v)", "v < 0"),
                        new RawItem(name + "_Store((float)v);"),
                    }),
                new(
                    "private static void " + name + "_Divide(int n, int d)",
                    new List<ProgramItem>
                    {
                        GuardDoing("return;", "n == 0", "n == 1", "d == 0", "n < 0", "n == d"),
                        new RawItem(name + "_Div(n, d);"),
                    }),
            };
            var items = new List<ProgramItem>
            {
                new RawItem("if (i == 0) " + count + " = 0;"),
                new RawItem("result[i] = (" + type + ")" + count + ";"),
                new RawItem(name + "_Local(a[i]);"),
                new RawItem(name + "_Field(a[i]);"),
                new RawItem(name + "_Divide(k[i], k[i] - 1);"),
            };
            return new ProgramSpec(name, type, items) { Shape = "silent-callee", Members = members, Helpers = helpers };
        }

        /// <summary>The relation 2h &lt;= n that <c>h = Min(x, n - x)</c> leaves, over integers, over doubles below 2^53 and over doubles that may pass it.</summary>
        public ProgramSpec HalfRelation(string name, string type)
        {
            var items = new List<ProgramItem>
            {
                new RawItem("int n = k[i] & 15;"),
                new RawItem("int x = (k[i] >> 2) & 15;"),
                new RawItem("int h = Math.Min(x, n - x);"),
                new RawItem("double dn = (double)(k[i] & 1023);"),
                new RawItem("double dx = (double)((k[i] >> 3) & 1023);"),
                new RawItem("double dh = Math.Min(dx, dn - dx);"),
                new RawItem("double bn = (double)(k[i] & 0x7fffffff) * 4294967296.0;"),
                new RawItem("double bx = (double)((k[i] >> 1) & 0x7fffffff) * 4294967296.0;"),
                new RawItem("double bh = Math.Min(bx, bn - bx);"),
                Guard("h + h > n", "h * 2 > n", "h + h < n", "h + h == n", "h < 0", "h > n", "h > x", "h > n - x", "h + h > n + 1"),
                Guard("dh + dh > dn", "dh + dh == dn", "dh + dh < dn", "dh < 0", "dh > dn", "dh > dx"),
                Guard("bh + bh > bn", "bh + bh == bn", "bh + bh < bn", "bh < 0", "bh > bn"),
                new RawItem("result[i] = (" + type + ")(h + dh + bh);"),
            };
            return new ProgramSpec(name, type, items) { Shape = "half-relation" };
        }

        /// <summary>A right shift by a known count and a division by a constant of a value with a known lower bound, signed and unsigned.</summary>
        public ProgramSpec ShiftDivision(string name, string type)
        {
            int threshold = _random.Pick(Thresholds);
            int offset = threshold + _random.Pick(OffsetsPastThreshold);
            int divisor = _random.Pick(Divisors);
            string shift = threshold.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var inside = new List<ProgramItem>
            {
                new RawItem("int e0 = (ix >> 20) - " + offset.ToString(System.Globalization.CultureInfo.InvariantCulture) + ";"),
                new RawItem("int jv = (e0 - 3) / " + divisor.ToString(System.Globalization.CultureInfo.InvariantCulture) + ";"),
                Guard("jv < 0", "jv > 0", "jv == 0", "e0 < 0", "e0 < -3", "(ix >> 20) < " + shift, "jv < -1"),
                new RawItem("result[i] = (" + type + ")jv;"),
            };
            var items = new List<ProgramItem>
            {
                new RawItem("int ix = (k[i] << 20) | (op & 1023);"),
                new NestedItem("if (ix >= (" + shift + " << 20))", inside, string.Empty),
                new RawItem("uint ux = (uint)ix;"),
                new RawItem("uint sh = ux >> 28;"),
                new RawItem("int sg = ix >> 31;"),
                new RawItem("long lv = ((long)ix << 4) >> 8;"),
                new RawItem("int q4 = ix / -4;"),
                Guard("sh > 15", "sh > 7", "sg > 0", "sg < -1", "sg == 0", "lv > 134217728L", "lv < -134217729L", "q4 > 536870912", "q4 < -536870912", "q4 == 0"),
                new RawItem("result[i] = (" + type + ")(result[i] + sh + sg + (int)lv + q4);"),
            };
            return new ProgramSpec(name, type, items) { Shape = "shift-division" };
        }

        // A guard that takes its exit with a part the facts decide as true, among others they do not.
        private GuardItem Leaving(int others)
        {
            var parts = new List<string> { _random.Pick(TrueParts) };
            for (int index = 0; index < others; index++)
            {
                string part = _random.Pick(_random.Chance(0.6) ? OtherParts : TrueParts);
                if (!parts.Contains(part))
                {
                    parts.Insert(_random.Next(parts.Count + 1), part);
                }
            }

            return new GuardItem(parts, _random.Pick(LeavingActions));
        }

        private GuardItem Guard(params string[] candidates) => GuardDoing(_random.Pick(Actions), candidates);

        private GuardItem GuardDoing(string action, params string[] candidates)
        {
            int count = 1 + _random.Next(4);
            var parts = new List<string>();
            for (int index = 0; index < count; index++)
            {
                string part = _random.Pick(candidates);
                if (!parts.Contains(part))
                {
                    parts.Add(part);
                }
            }

            return new GuardItem(parts, action);
        }
    }
}
