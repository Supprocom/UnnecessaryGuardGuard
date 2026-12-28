using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// Programs for the fact sources the other shapes leave out: the four null cases, patterns and library tests, integer
    /// operations, parameters, fields, returns and predicates in members, and the contracts on returns, fields and properties.
    /// </summary>
    internal sealed class MissingShapeGenerator
    {
        private static readonly string[] Actions = { "valid = 0;", "continue;", "throw new InvalidOperationException();" };

        private static readonly string[] NullTargets = { "1", "2", "3", "4", "5", "7" };

        private readonly SoundnessRandom _random;

        public MissingShapeGenerator(SoundnessRandom random) => _random = random;

        public ProgramSpec NullBlind(string name, string type)
        {
            string len = name + "_Len";
            string members = "    public struct " + name + "_S { public string Name; }\n\n"
                + "    public sealed class " + name + "_Dto { public string Name { get; set; } }\n\n";
            var helpers = new List<HelperSpec>
            {
                new("public static int " + len + "(string x)", new List<ProgramItem> { GuardDoing("return -1;", "x is null", "x == null"), new RawItem("return x.Length;") }),
            };
            var items = new List<ProgramItem>
            {
                new RawItem("string[] sa = new string[1 + (k[i] & 1)]; if (k[i] > 0) sa[0] = \"a\"; string e1 = sa[0];"),
                new RawItem(name + "_S sd = default; if (k[i] > 2) sd.Name = \"b\"; string e2 = sd.Name;"),
                new RawItem(name + "_S sn = new " + name + "_S(); string e3 = sn.Name;"),
                new RawItem(name + "_S[] sr = new " + name + "_S[1]; if (k[i] > 4) sr[0].Name = \"c\"; string e4 = sr[0].Name;"),
                new RawItem(name + "_Dto dto = System.Text.Json.JsonSerializer.Deserialize<" + name + "_Dto>(k[i] > 1 ? \"{\\\"Name\\\":\\\"d\\\"}\" : (k[i] > -1 ? \"{\\\"Name\\\":null}\" : \"{}\"))!; string e5 = dto.Name;"),
                new RawItem("int e6 = (int)typeof(Generated).GetMethod(\"" + len + "\")!.Invoke(null, new object?[] { k[i] > 0 ? \"e\" : null })!;"),
                new RawItem("string e7 = k[i] > 3 ? \"f\" : null!;"),
                Guard("e1 is null", "e2 is null", "e3 == null", "e4 is null", "e5 is null", "e7 is null"),
                new CallGuardItem("ArgumentNullException.ThrowIfNull(e" + _random.Pick(NullTargets) + ")"),
                Store(type, "ObserveString(e1) + ObservePresence(e2, 1) + ObservePresence(e5, 2) + e6 + ObservePresence(e7, 4)"),
            };
            return Packable(new ProgramSpec(name, type, items) { Shape = "null-blind", Members = members, Helpers = helpers });
        }

        public ProgramSpec PatternsTests(string name, string type)
        {
            string members = "    public sealed class " + name + "_Cl { public bool Closed; }\n\n"
                + "    private static void " + name + "_Require(bool ok) { if (!ok) throw new InvalidOperationException(); }\n\n";
            var items = new List<ProgramItem>
            {
                new RawItem("int p = k[i] & 7; double m = Math.Abs(a[i]); string sw = k[i] > 0 ? \" \" : \"x\"; string sc = \"abc\";"),
                new RawItem("int? nv = k[i] > 0 ? k[i] : null; int? nn = k[i] & 3;"),
                new RawItem("ReadOnlySpan<int> sp = new int[k[i] & 3]; ReadOnlySpan<int> sp2 = new int[2];"),
                Guard(
                    "p is > 7", "p is < 0", "p is >= 0 and <= 7", "p is < 0 or > 7", "p is 2 or 3", "double.IsNegativeInfinity(a[i])", "double.IsNegativeInfinity(m)",
                    "double.IsNormal(a[i])", "double.IsSubnormal(m)", "string.IsNullOrWhiteSpace(sw)", "string.IsNullOrWhiteSpace(\"x\" + k[i])", "!nv.HasValue",
                    "nv.HasValue && nv.Value < 1", "!nn.HasValue", "sp.IsEmpty", "sp2.IsEmpty", "sc.Length != 3", "sc is null"),
                new RawItem("var cl = new " + name + "_Cl { Closed = k[i] > 5 };"),
                new CallGuardItem("ArgumentException.ThrowIfNullOrEmpty(sw)"),
                new CallGuardItem("ArgumentOutOfRangeException.ThrowIfNegative(p)"),
                new CallGuardItem("ArgumentOutOfRangeException.ThrowIfGreaterThan(p, 7)"),
                new CallGuardItem("ObjectDisposedException.ThrowIf(cl.Closed, cl)"),
                new CallGuardItem(name + "_Require(p >= 0)"),
                Store(type, "p + sc.Length + ObserveNullableInt(nv) + sp.Length + sw.Length"),
            };
            return Packable(new ProgramSpec(name, type, items) { Shape = "patterns-tests", Members = members });
        }

        public ProgramSpec IntOps(string name, string type)
        {
            var items = new List<ProgramItem>
            {
                new RawItem("int kq = (k[i] & 2047) - 1024;"),
                new RawItem("int ck = checked(kq * 2); int im = kq * 3; int id = kq / 2; int ir = kq % 3; int ineg = -kq; int ish = kq << 1;"),
                new RawItem("int ior = kq | 1; int ix = kq ^ 2; int iabs = Math.Abs(kq); int up = +kq; double ng = -a[i];"),
                new RawItem("double fm = Convert.ToDouble(kq) + BitConverter.Int64BitsToDouble(kq & 1023);"),
                Guard(
                    "ir > 2", "ir < -2", "iabs < 0", "(ior & 1) == 0", "im % 3 != 0", "ck % 2 != 0", "ineg == kq && kq != 0", "ish < 0 && kq >= 0", "ix == kq", "up != kq",
                    "id > kq && kq > 0", "ng > 0 && a[i] > 0", "double.IsNaN(ng) && !double.IsNaN(a[i])", "double.IsNaN(fm)", "fm > 1e6"),
                Store(type, "ck + im + id + ir + ineg + ish + ior + ix + iabs + up"),
            };
            return new ProgramSpec(name, type, items) { Shape = "int-ops" };
        }

        public ProgramSpec Members(string name, string type)
        {
            string impl = name + "_Impl";
            string members = "    public interface " + name + "_IX { int F(int x); }\n\n"
                + "    public sealed class " + name + "_Box { public int N; }\n\n"
                + "    public class " + name + "_Base { public virtual int V() => 1; }\n\n"
                + "    public sealed class " + name + "_Sub : " + name + "_Base { public override int V() => -1; }\n\n"
                + "    public sealed class " + name + "_Ok { public bool IsOk(int x) => x > 0; }\n\n"
                + "    private static int " + name + "_R(int n) => n <= 0 ? 0 : 1 + " + name + "_R(n - 1);\n\n"
                + "    private static bool " + name + "_P() => true;\n\n"
                + "    private static int " + name + "_calls;\n\n"
                + "    private static bool " + name + "_Q(int x) { " + name + "_calls++; return x > 0; }\n\n"
                + "    private static int " + name + "_A(int x) => " + name + "_B(x);\n\n"
                + "    private static int " + name + "_B(int x) => " + name + "_C(x);\n\n"
                + "    public sealed class " + name + "_RoBox { public readonly int N; }\n\n"
                + DeepChain(name);
            var helpers = new List<HelperSpec>
            {
                new("public int F(int x)", MemberBody("x < 0", "x > 3", "x == 3")) { Open = "public sealed class " + impl + " : " + name + "_IX\n    {", Close = "}" },
                new("private static int " + name + "_Opt(int x = 3)", MemberBody("x < 0", "x > 3", "x == 3")),
                new("private static int " + name + "_C(int x)", MemberBody("x < 0", "x > 2", "x == 2")),
                new("private static int " + name + "_D9(int x)", MemberBody("x < 0", "x > 2", "x == 2")),
            };
            var items = new List<ProgramItem>
            {
                new RawItem("int r1 = ((" + name + "_IX)new " + impl + "()).F(3);"),
                new RawItem("int r2 = " + name + "_Opt() + " + name + "_Opt(k[i] & 3);"),
                new NestedItem("int " + name + "_Lf(int x)", MemberBody("x < 0", "x > 3", "x == 3"), string.Empty),
                new RawItem("Func<int, int> g = v => " + name + "_Lf(v & 3); int r3 = g(k[i]);"),
                new RawItem("int r4 = " + name + "_A(2) + " + name + "_D1(2);"),
            };
            items.AddRange(MemberLocals(name));
            items.AddRange(MemberGuards(name));
            items.Add(Store(type, "r1 + r2 + r3 + r4 + fb.N + rb.N + vb.V() + " + name + "_R(2) + lw + ra[0] + (" + name + "_P() ? 1 : 0)"));
            return Packable(new ProgramSpec(name, type, items) { Shape = "members", Members = members, Helpers = helpers });
        }

        public ProgramSpec ContractsMore(string name, string type)
        {
            string cell = name + "_Cell";
            string members = "    [return: UnnecessaryGuardGuard.Finite] private static double " + name + "_FRet(double d) => double.IsFinite(d) ? d : 0.0;\n\n"
                + "    [return: UnnecessaryGuardGuard.NotEmpty] private static int[] " + name + "_NeRet(int n) => new int[1 + (n & 1)];\n\n"
                + "    public sealed class " + cell + "\n    {\n"
                + "        [UnnecessaryGuardGuard.Finite] public double F;\n"
                + "        [UnnecessaryGuardGuard.Finite] public double P { get; }\n"
                + "        [UnnecessaryGuardGuard.InRange(0, 10)] public int Q { get; }\n"
                + "        [UnnecessaryGuardGuard.NotEmpty] public int[] Items;\n"
                + "        [UnnecessaryGuardGuard.NotEmpty] public int[] Lst { get; }\n"
                + "        [UnnecessaryGuardGuard.Finite] public double[] Vals;\n\n"
                + "        public " + cell + "(double d, int n)\n        {\n"
                + "            F = double.IsFinite(d) ? d : 0.0;\n            P = double.IsFinite(d) ? d : 1.0;\n            Q = n & 7;\n"
                + "            Items = new int[2];\n            Lst = new int[1 + (n & 1)];\n            Vals = new double[] { 1.5, 2.5 };\n        }\n    }\n\n";
            var helpers = new List<HelperSpec>
            {
                new(
                    "private static double " + name + "_SumFin([UnnecessaryGuardGuard.Finite] double[] xs)",
                    new List<ProgramItem> { GuardDoing("return -1;", "double.IsNaN(xs[0])", "!double.IsFinite(xs[1])", "xs[0] > 100", "xs.Length < 2"), new RawItem("return xs[0] + xs[1];") }),
            };
            var items = new List<ProgramItem>
            {
                new RawItem("var cell = new " + cell + "(a[i], k[i]);"),
                new RawItem("double fr = " + name + "_FRet(a[i]); int[] ne = " + name + "_NeRet(k[i]); double fs = " + name + "_SumFin(new double[] { 1.5, 2.0 });"),
                Guard(
                    "!double.IsFinite(fr)", "fr > 1e300", "fr > 5", "!double.IsFinite(cell.F)", "!double.IsFinite(cell.P)", "cell.P > 1", "cell.Q < 0", "cell.Q > 10", "cell.Q > 5",
                    "ne.Length == 0", "ne.Length > 1", "cell.Items.Length == 0", "cell.Items.Length > 2", "cell.Lst.Length < 1", "cell.Lst.Length > 1", "!double.IsFinite(cell.Vals[0])", "cell.Vals[1] > 2"),
                Store(type, "fr + cell.F + cell.P + cell.Q + ne.Length + cell.Items.Length + cell.Lst.Length + cell.Vals[0] + fs"),
            };
            return new ProgramSpec(name, type, items) { Shape = "contracts-more", Members = members, Helpers = helpers };
        }

        // X_D1 .. X_D8 each call the next; X_D9 holds the guard (it is a helper). The chain is one longer than CompilationFacts.MaxDepth (8).
        private static string DeepChain(string name)
        {
            var text = new System.Text.StringBuilder();
            for (int depth = 1; depth <= 8; depth++)
            {
                text.Append("    private static int ").Append(name).Append("_D").Append(depth).Append("(int x) => ").Append(name).Append("_D").Append(depth + 1).Append("(x);\n\n");
            }

            return text.ToString();
        }

        public ProgramSpec OutsideNull(string name, string type)
        {
            string pn = name + "_PN";
            string pr = name + "_PR";
            string fd = name + "_Fd";
            var helpers = new List<HelperSpec>
            {
                new("private static int " + pn + "(string s)", new List<ProgramItem> { GuardDoing("return -1;", "s is null", "s == null"), new RawItem("return s.Length;") }),
                new("private static int " + pr + "(string s)", new List<ProgramItem> { GuardDoing("return -2;", "s is null", "s == null"), new RawItem("return s.Length;") }),
                new("public int Len()", new List<ProgramItem> { GuardDoing("return -1;", "_f is null", "_f == null"), new RawItem("return _f.Length;") })
                {
                    Open = "public sealed class " + fd + "\n    {\n        private string _f;\n\n        public " + fd + "() { _f = new string('b', 1); }\n",
                    Close = "}",
                },
            };
            var items = new List<ProgramItem>
            {
                new RawItem("int p1 = " + pn + "(new string('a', 1 + (k[i] & 1))) + " + pn + "(\"a\");"),
                new RawItem("int p2 = (int)typeof(Generated).GetMethod(\"" + pn + "\", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.Invoke(null, new object?[] { k[i] > 0 ? \"z\" : null })!;"),
                new RawItem("int p3 = " + pr + "(null!);"),
                new RawItem("var fd = k[i] > 2 ? (" + fd + ")System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(" + fd + ")) : new " + fd + "();"),
                new RawItem("int p4 = fd.Len();"),
                Store(type, "p1 + p2 + p3 + p4"),
            };
            return new ProgramSpec(name, type, items) { Shape = "outside-null", Helpers = helpers };
        }

        private static List<ProgramItem> MemberLocals(string name) =>
            new()
            {
                new RawItem("var fb = new " + name + "_Box();"),
                new RawItem("var rb = new " + name + "_RoBox();"),
                new RawItem(name + "_Base vb = k[i] > 0 ? new " + name + "_Sub() : new " + name + "_Base();"),
                new RawItem("var ok = new " + name + "_Ok();"),
                new RawItem("int lw = 3; Action setLw = () => lw = k[i]; if (k[i] > 0) setLw();"),
                new RawItem("int[] ra = new int[1]; ref int rl = ref ra[0]; rl = k[i];"),
            };

        private List<ProgramItem> MemberGuards(string name) =>
            new()
            {
                Guard("fb.N != 0", "fb.N < 0"),
                Guard("rb.N != 0", "rb.N < 0"),
                Guard("vb.V() < 0"),
                Guard(name + "_R(k[i] & 3) < 0", name + "_R(2) != 2"),
                Guard("!" + name + "_P()"),
                Guard(name + "_Q(k[i]) && !" + name + "_Q(k[i])", name + "_Q(1) && !" + name + "_Q(1)"),
                Guard("ok.IsOk(k[i]) && !ok.IsOk(k[i])"),
                Guard("lw != 3"),
                Guard("ra[0] == 0", "ra[0] != k[i]"),
            };

        private List<ProgramItem> MemberBody(params string[] candidates) =>
            new() { GuardDoing("return -1;", candidates), new RawItem("return x;") };

        // One program in eight is analysed as part of a packable library, with a public method that takes a non-null string
        // and a private non-null field, each tested for null.
        private ProgramSpec Packable(ProgramSpec spec)
        {
            if (!_random.Chance(0.125))
            {
                return spec;
            }

            string pub = spec.Name + "_Pub";
            string field = spec.Name + "_Fld";
            var helpers = new List<HelperSpec>(spec.Helpers)
            {
                new("public static int " + pub + "(string s)", new List<ProgramItem> { GuardDoing("return -1;", "s is null", "s == null"), new RawItem("return s.Length;") }),
            };
            var items = new List<ProgramItem>(spec.Items)
            {
                new RawItem("int pubLen = " + pub + "(\"a\");"),
                Guard(field + " is null", field + " == null"),
            };
            return new ProgramSpec(spec.Name, spec.ElementType, items)
            {
                Shape = spec.Shape,
                Members = spec.Members + "    private static string " + field + " = \"a\";\n\n",
                Helpers = helpers,
                Attribute = spec.Attribute,
                Packable = true,
            };
        }

        private static RawItem Store(string type, string expression) => new("result[i] = (" + type + ")(" + expression + ");");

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
