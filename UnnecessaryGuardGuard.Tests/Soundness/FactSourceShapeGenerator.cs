using System;
using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// Programs for the fact sources the other shapes leave out (spec section 3): small sets of enums and bools, null
    /// state, lengths and counts, the facts that calls, writes and atomic operations remove, and the contract attributes
    /// other than a parameter range (a finite or non-empty parameter, a range on a return value and on a field).
    /// </summary>
    internal sealed class FactSourceShapeGenerator
    {
        private static readonly string[] Actions = { "valid = 0;", "continue;", "throw new InvalidOperationException();" };
        private static readonly string[] StaticValues = { "5", "MIX(5)", "MIX(-3)", "3" };
        private static readonly string[] ChainedValues = { "a < 0 ? 0 : a", "MIX(a)", "a < 0 ? 0 : (a > 5 ? 5 : a)", "3" };
        private static readonly string[] ChainArguments = { "3", "-1", "a > 3 ? 3 : -1", "a" };
        private static readonly string[] FirstArms = { "k[i] > 0 ? a[i] + b[i] : a[i] * HALF", "k[i] > 3 ? a[i] : b[i]", "k[i] > 0 ? a[i] - b[i] : a[i] / b[i]" };
        private static readonly string[] SecondArms = { "k[i] > 3 ? v1 : MATH.Abs(a[i])", "k[i] > 0 ? v1 * HALF : v1 + b[i]", "k[i] > 5 ? MATH.Min(v1, b[i]) : v1" };
        private static readonly string[] ForeignFunctions = { "Cbrt", "Asinh", "Atanh", "Tan", "Exp" };
        private static readonly string[] FirstMembers = { "A", "B" };
        private static readonly string[] SecondMembers = { "B", "C" };
        private static readonly string[] FiniteArguments = { "2.0", "double.IsFinite(a[i]) ? a[i] : 0.0", "0.5 * k[i]" };
        private static readonly string[] NonEmptyArguments = { "new int[2 + (k[i] & 1)]", "new int[] { k[i] }", "k" };
        private static readonly string[] LibraryArguments = { "a[i]", "b[i]", "a[i] + b[i]", "a[i] / b[i]", "a[i] * k[i]" };
        private static readonly string[] LibraryCounts = { "k[i]", "k[i] + 5", "k[i] * 3", "k[i] & 15" };

        private readonly SoundnessRandom _random;

        public FactSourceShapeGenerator(SoundnessRandom random) => _random = random;

        public ProgramSpec SmallSet(string name, string type)
        {
            string enumName = name + "_E";
            string members = "    public enum " + enumName + " { A, B, C, D }\n\n";
            string first = _random.Pick(FirstMembers);
            string second = _random.Pick(SecondMembers);
            var items = new List<ProgramItem>
            {
                new RawItem("var e = k[i] > 0 ? " + enumName + "." + first + " : (k[i] < -3 ? " + enumName + "." + second + " : " + enumName + "." + first + ");"),
                new RawItem("bool flag = k[i] > 3;"),
                new RawItem("bool both = flag && k[i] > 5;"),
                new RawItem("int small = k[i] > 0 ? 2 : 4;"),
                Guard(
                    "e == " + enumName + ".D", "e == " + enumName + ".A", "e != " + enumName + ".B", "(int)e > 2", "(int)e == 1", "e == " + enumName + ".C",
                    "flag", "!flag", "both && !flag", "both && k[i] < 4", "small == 3", "small == 2", "small > 4", "small < 2"),
                new NestedItem(
                    "switch (e)",
                    new List<ProgramItem>
                    {
                        new RawItem("case " + enumName + "." + first + ": result[i] = (" + type + ")(small + 1); break;"),
                        new RawItem("default: result[i] = (" + type + ")small; break;"),
                    },
                    string.Empty),
                Guard("e == " + enumName + ".D", "flag", "both", "small == 4", "small == 3", "(int)e > 1"),
            };
            return new ProgramSpec(name, type, items) { Shape = "small-set", Members = members };
        }

        public ProgramSpec NullState(string name, string type)
        {
            string maker = name + "_Make";
            string members = "    private static string " + maker + "(int x) => x > 0 ? \"a\" : \"bb\";\n\n"
                + "    private static string? " + maker + "N(int x) => x > 0 ? \"a\" : null;\n\n";
            var items = new List<ProgramItem>
            {
                new RawItem("string? s = k[i] > 0 ? \"a\" : null;"),
                new RawItem("string t = \"x\" + k[i];"),
                new RawItem("string u = " + maker + "(k[i]);"),
                new RawItem("string? w = " + maker + "N(k[i]);"),
                new RawItem("object? o = k[i] > 3 ? new object() : null;"),
                new RawItem("int[]? arr = k[i] == 0 ? null : new int[2];"),
                new RawItem("int[] made = new int[k[i] & 3];"),
                Guard(
                    "t is null", "t == null", "u is null", "u == null", "made is null", "s is null", "s == null", "w is null", "o is null", "arr == null",
                    "s is not null", "o is not null", "t is not null", "arr is not null", "s?.Length == 0", "w?.Length > 1", "u.Length == 0", "t.Length < 1"),
                Store(type, "t.Length + u.Length + made.Length + ObserveString(s) + ObserveString(w)"),
                Guard("t is null", "u is null", "made is null", "s is null", "w is null", "s == null", "arr is null", "o == null"),
            };
            return new ProgramSpec(name, type, items) { Shape = "null-state", Members = members };
        }

        public ProgramSpec LengthCount(string name, string type)
        {
            var items = new List<ProgramItem>
            {
                new RawItem("var list = new List<int>();"),
                new RawItem("list.Add(k[i]);"),
                new RawItem(_random.Chance(0.5) ? "if (k[i] > 0) list.Add(1);" : "list.Add(2);"),
                new RawItem("string text = new string('x', k[i] & 3);"),
                new RawItem("int[] grown = new int[2 + (k[i] & 1)];"),
                Guard(
                    "list.Count == 0", "list.Count < 1", "list.Count > 2", "list.Count == 2", "list.Count == 1", "list.Count < 0",
                    "text.Length > 3", "text.Length < 0", "text.Length == 0", "text.Length == 3", "string.IsNullOrEmpty(text)",
                    "grown.Length < 2", "grown.Length > 3", "grown.Length == 2", "grown.Length == 0"),
                Store(type, "list.Count + text.Length + grown.Length"),
                Guard("list.Count == 0", "list.Count > 1", "text.Length > 2", "grown.Length > 2", "grown.Length < 1"),
            };
            return new ProgramSpec(name, type, items) { Shape = "length-count" };
        }

        public ProgramSpec FactRemoval(string name, string type)
        {
            string box = name + "_Box";
            string bump = name + "_Bump";
            string members = "    public sealed class " + box + "\n    {\n        public int N;\n        public volatile int V;\n        public int[] Items = new int[3];\n    }\n\n"
                + "    private static int " + name + "_Static;\n\n"
                + "    private static void " + bump + "(" + box + " b) { b.N = -5; b.V = -5; " + name + "_Static = -5; b.Items = new int[0]; }\n\n";
            var items = new List<ProgramItem>
            {
                new RawItem("var bx = new " + box + " { N = 3, V = 3 };"),
                new RawItem(name + "_Static = 3;"),
                new RawItem(_random.Pick(new[]
                {
                    bump + "(bx);",
                    "if (k[i] > 0) " + bump + "(bx);",
                    "System.Threading.Interlocked.Exchange(ref bx.N, k[i] > 0 ? -5 : 3);",
                    "lock (bx) { bx.N = k[i] > 0 ? -5 : 3; }",
                    "bx.N = k[i] > 0 ? 3 : 4;",
                    "bx.Items = k[i] > 0 ? new int[3] : new int[1];",
                })),
                Guard("bx.N < 0", "bx.N > 3", "bx.N == 3", "bx.V < 0", "bx.V == 3", name + "_Static < 0", name + "_Static == 3", "bx.Items.Length < 3", "bx.Items.Length == 3", "bx.Items.Length > 3"),
                Store(type, "bx.N + bx.V + " + name + "_Static + bx.Items.Length"),
                Guard("bx.N < 0", "bx.V < 0", name + "_Static < 0", "bx.Items.Length == 0"),
            };
            return new ProgramSpec(name, type, items) { Shape = "fact-removal", Members = members };
        }

        public ProgramSpec ContractKinds(string name, string type)
        {
            string finite = name + "_Fin";
            string nonEmpty = name + "_Ne";
            string ranged = name + "_Rng";
            string holder = name + "_Cell";
            string members = "    [return: UnnecessaryGuardGuard.InRange(0, 10)] private static int " + ranged + "(int x) => Math.Clamp(x, 0, 10);\n\n"
                + "    public sealed class " + holder + "\n    {\n        [UnnecessaryGuardGuard.InRange(0, 10)] public int F;\n\n        public " + holder + "(int a) { F = Math.Clamp(a, 0, 10); }\n    }\n\n";
            var helpers = new List<HelperSpec>
            {
                new(
                    "private static double " + finite + "([UnnecessaryGuardGuard.Finite] double d)",
                    new List<ProgramItem>
                    {
                        GuardDoing("return -1;", "double.IsNaN(d)", "double.IsInfinity(d)", "!double.IsFinite(d)", "d > 1e300", "double.IsPositiveInfinity(d)"),
                        new RawItem("return d;"),
                    }),
                new(
                    "private static int " + nonEmpty + "([UnnecessaryGuardGuard.NotEmpty] int[] xs)",
                    new List<ProgramItem>
                    {
                        GuardDoing("return -1;", "xs.Length == 0", "xs.Length < 1", "xs.Length > 5", "xs.Length == 1", "xs is null"),
                        new RawItem("return xs.Length;"),
                    }),
            };
            string finiteArgument = _random.Pick(FiniteArguments);
            string nonEmptyArgument = _random.Pick(NonEmptyArguments);
            var items = new List<ProgramItem>
            {
                new RawItem("double fin = " + finite + "(" + finiteArgument + ");"),
                new RawItem("int ne = " + nonEmpty + "(" + nonEmptyArgument + ");"),
                new RawItem("int rv = " + ranged + "(k[i]);"),
                new RawItem("var cell = new " + holder + "(k[i]);"),
                Guard("rv < 0", "rv > 10", "rv > 9", "rv == 11", "rv < 1", "cell.F < 0", "cell.F > 10", "cell.F == 11", "cell.F > 5", "cell.F < rv"),
                Store(type, "fin + ne + rv + cell.F"),
                Guard("rv < 0", "rv > 5", "cell.F < 0", "cell.F > 9", "!double.IsFinite(fin)", "ne < 1", "ne > 3"),
            };
            return new ProgramSpec(name, type, items) { Shape = "contract-kinds", Members = members, Helpers = helpers };
        }

        public ProgramSpec ReferencedContract(string name, string type)
        {
            var items = new List<ProgramItem>
            {
                new RawItem("double mf = UggMarkedLib.Finite(" + _random.Pick(LibraryArguments) + ");"),
                new RawItem("double uf = UggUnmarkedLib.Finite(" + _random.Pick(LibraryArguments) + ");"),
                new RawItem("int mr = UggMarkedLib.Ranged(" + _random.Pick(LibraryCounts) + ");"),
                new RawItem("int ur = UggUnmarkedLib.Ranged(" + _random.Pick(LibraryCounts) + ");"),
                Guard("!double.IsFinite(mf)", "double.IsNaN(mf)", "double.IsInfinity(mf)", "!double.IsFinite(uf)", "double.IsNaN(uf)", "mr < 0", "mr > 10", "mr == 11", "ur < 0", "ur > 10", "mf > 1000", "uf < 0"),
                Store(type, "mf + uf + mr + ur"),
                Guard("!double.IsFinite(mf)", "mr < 0", "mr > 10", "!double.IsFinite(uf)", "ur < 0", "ur > 10"),
            };
            return new ProgramSpec(name, type, items) { Shape = "referenced-contract" };
        }

        public ProgramSpec ConstructorChainStatic(string name, string type)
        {
            string holder = name + "_Chain";
            string mix = name + "_Mix";
            // The clamp of the helper is a guard of the scaffold, not a generated part: it is called from a public member too, so a value this program does
            // not pass can reach it and no report on it is a finding about the program's own guards.
            string members = "    private static int " + mix + "(int x) => x < 0 ? 0 : x;\n\n"
                + "    public static int " + mix + "Open(int x) => " + mix + "(x);\n\n"
                + "    public sealed class " + holder + "\n    {\n"
                + "        public static readonly int S;\n        public readonly int F;\n        public int G { get; }\n\n"
                + "        static " + holder + "() { S = " + _random.Pick(StaticValues).Replace("MIX", mix, StringComparison.Ordinal) + "; }\n\n"
                + "        public " + holder + "(int a, int b) { F = " + _random.Pick(ChainedValues).Replace("MIX", mix, StringComparison.Ordinal) + "; G = b; }\n\n"
                + "        public " + holder + "(int a) : this(a, " + _random.Pick(ChainArguments) + ") { }\n    }\n\n";
            var items = new List<ProgramItem>
            {
                new RawItem("var c = new " + holder + "(k[i]);"),
                Guard("c.F < 0", "c.F > 5", "c.F == 0", "c.G < -1", "c.G < 0", "c.G > 3", "c.G == 3", "c.G == -1", holder + ".S < 0", holder + ".S == 5", holder + ".S > 5", "c.F < c.G"),
                Store(type, "c.F + c.G + " + holder + ".S"),
                Guard("c.F < 0", "c.G < -1", holder + ".S < 0", "c.G > 4"),
            };
            return new ProgramSpec(name, type, items) { Shape = "constructor-chain-static", Members = members };
        }

        public ProgramSpec ConditionalArms(string name, string type)
        {
            string math = string.Equals(type, "float", StringComparison.Ordinal) ? "MathF" : "Math";
            string half = string.Equals(type, "float", StringComparison.Ordinal) ? "0.5f" : "0.5";
            var items = new List<ProgramItem>
            {
                new DeclareItem("v1", _random.Pick(FirstArms).Replace("HALF", half, StringComparison.Ordinal)),
                new DeclareItem("v2", _random.Pick(SecondArms).Replace("MATH", math, StringComparison.Ordinal).Replace("HALF", half, StringComparison.Ordinal)),
                GuardDoing(
                    _random.Pick(Actions),
                    "!" + type + ".IsFinite(a[i])", "!" + type + ".IsFinite(b[i])", "!" + type + ".IsFinite(v1)", "!" + type + ".IsFinite(v2)",
                    type + ".IsNaN(v1)", type + ".IsInfinity(v2)", "k[i] > 5", "v1 > 1000", "v2 < 0"),
                new StoreItem("v2"),
                GuardDoing(_random.Pick(Actions), "!" + type + ".IsFinite(v1)", "!" + type + ".IsFinite(v2)", "!" + type + ".IsFinite(b[i])"),
            };
            return new ProgramSpec(name, type, items) { Shape = "conditional-arms" };
        }

        public ProgramSpec FloatHelpers(string name, string type)
        {
            string math = string.Equals(type, "float", StringComparison.Ordinal) ? "MathF" : "Math";
            string twice = name + "_Twice";
            string scale = name + "_Scale";
            string tail = name + "_Tail";
            string members = "    private static " + type + " " + twice + "(" + type + " x) => x + x;\n\n"
                + "    private static " + type + " " + scale + "([UnnecessaryGuardGuard.PropagatesNonFinite] " + type + " x) => " + math + ".Floor(x);\n\n"
                + "    private static " + type + " " + tail + "(" + type + " x) => x > 0 ? x : " + math + ".Abs(x);\n\n";
            var items = new List<ProgramItem>
            {
                new DeclareItem("t1", twice + "(a[i])"),
                new DeclareItem("t2", scale + "(b[i])"),
                new DeclareItem("t3", tail + "(a[i])"),
                new DeclareItem("t4", math + "." + _random.Pick(ForeignFunctions) + "(a[i])"),
                GuardDoing(
                    _random.Pick(Actions),
                    "!" + type + ".IsFinite(a[i])", "!" + type + ".IsFinite(b[i])", "!" + type + ".IsFinite(t1)", "!" + type + ".IsFinite(t2)",
                    "!" + type + ".IsFinite(t3)", "!" + type + ".IsFinite(t4)", type + ".IsNaN(t1)", type + ".IsInfinity(t2)"),
                new StoreItem("t1"),
                GuardDoing(_random.Pick(Actions), "!" + type + ".IsFinite(t1)", "!" + type + ".IsFinite(t2)", "!" + type + ".IsFinite(t3)", "!" + type + ".IsFinite(t4)"),
            };
            return new ProgramSpec(name, type, items) { Shape = "float-helpers", Members = members };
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
