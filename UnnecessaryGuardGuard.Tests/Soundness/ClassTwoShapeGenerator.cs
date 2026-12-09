using System.Collections.Generic;
using System.Globalization;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// Generated programs for Class 2 (spec section 4, Answer 3): UGG2001 loop-invariant guards (zero-trip loops, proven
    /// non-empty loops, and loops whose condition reads what the body changes), UGG2002 same guard on every path (in-method
    /// with side effects between the dominator and the guards, and across calls), and UGG2003 guards outside boundaries
    /// (boundary-only types and types also created once outside a boundary).
    /// </summary>
    internal sealed class ClassTwoShapeGenerator
    {
        private readonly SoundnessRandom _random;

        public ClassTwoShapeGenerator(SoundnessRandom random) => _random = random;

        public ProgramSpec LoopZeroAndNonEmpty(string name, string type)
        {
            bool allowZeroTrips = _random.Chance(0.5);
            int loopKind = _random.Next(4);
            int guardFlavor = _random.Next(5);
            string body = BuildLoopZeroAndNonEmptyBody(type, allowZeroTrips, loopKind, guardFlavor);
            return new ProgramSpec(name, type, new List<ProgramItem>())
            {
                Shape = "class2-loop-zero-and-nonempty",
                CustomBody = body,
            };
        }

        public ProgramSpec LoopConditionMutated(string name, string type)
        {
            bool useField = _random.Chance(0.3);
            bool includeTrueInvariant = _random.Chance(0.55);
            string fieldName = name + "_Rem";
            string members = useField ? "    private static int " + fieldName + ";\n\n" : string.Empty;
            string remVar = useField ? fieldName : "rem";
            string setup = useField
                ? "        " + fieldName + " = k.Length == 0 ? (op & 3) : ((k[0] & 3) - 1);\n"
                : "        int rem = k.Length == 0 ? (op & 3) : ((k[0] & 3) - 1);\n";
            string proveEntry = includeTrueInvariant ? "        if (" + remVar + " <= 0) return \"skip\";\n" : string.Empty;
            string invariantLine = includeTrueInvariant
                ? "            if (op < 0) throw new InvalidOperationException();\n"
                : string.Empty;
            string mutatedCheck = _random.Chance(0.5)
                ? "            if (" + remVar + " == 1) throw new ArgumentException();\n"
                : "            if (" + remVar + " > 2) return \"hi\";\n";
            string body = setup
                + proveEntry
                + "        int acc = 0;\n"
                + "        while (" + remVar + " > 0)\n"
                + "        {\n"
                + invariantLine
                + "            Step(\"tick\");\n"
                + mutatedCheck
                + "            acc += " + remVar + ";\n"
                + "            " + remVar + "--;\n"
                + "        }\n"
                + "        return acc.ToString(System.Globalization.CultureInfo.InvariantCulture);\n";
            return new ProgramSpec(name, type, new List<ProgramItem>())
            {
                Shape = "class2-loop-condition-mutated",
                Members = members,
                CustomBody = body,
            };
        }

        public ProgramSpec SameGuardInMethod(string name, string type)
        {
            bool useSwitch = _random.Chance(0.4);
            bool positive = _random.Chance(0.6);
            int twist = positive ? _random.Next(4) : 4 + _random.Next(5);
            string body = BuildInMethodBody(useSwitch, twist);
            return new ProgramSpec(name, type, new List<ProgramItem>())
            {
                Shape = "class2-same-guard-in-method",
                CustomBody = body,
            };
        }

        public ProgramSpec SameGuardAcrossCalls(string name, string type)
        {
            bool positive = _random.Chance(0.6);
            int variant = positive ? _random.Next(3) : 3 + _random.Next(4);
            (string members, string body) = BuildCrossCallProgram(name, variant);
            return new ProgramSpec(name, type, new List<ProgramItem>())
            {
                Shape = "class2-same-guard-across-calls",
                Members = members,
                CustomBody = body,
            };
        }

        public ProgramSpec BoundaryOnly(string name, string type)
        {
            int typeFlavor = _random.Next(3);
            bool twoBoundaries = _random.Chance(0.4);
            bool clampGuard = _random.Chance(0.35);
            (string members, string body) = BuildBoundaryProgram(name, typeFlavor, twoBoundaries, clampGuard, outsideVariant: -1);
            return new ProgramSpec(name, type, new List<ProgramItem>())
            {
                Shape = "class2-boundary-only",
                Members = members,
                CustomBody = body,
            };
        }

        public ProgramSpec BoundaryAndOutside(string name, string type)
        {
            int outsideVariant = _random.Next(4);
            int typeFlavor = outsideVariant switch
            {
                1 => 1, // record with-expression outside boundary
                2 => 2, // readonly struct default / array outside boundary
                _ => 0, // class new outside boundary or mutable computed property
            };
            (string members, string body) = BuildBoundaryProgram(name, typeFlavor, twoBoundaries: false, clampGuard: false, outsideVariant);
            return new ProgramSpec(name, type, new List<ProgramItem>())
            {
                Shape = "class2-boundary-and-outside",
                Members = members,
                CustomBody = body,
            };
        }

        private string BuildLoopZeroAndNonEmptyBody(string type, bool allowZeroTrips, int loopKind, int guardFlavor)
        {
            string header = "        int n = k.Length == 0 ? 0 : (k[0] & 3);\n"
                + "        string? s = (op & 2) == 0 ? null : \"ok\";\n"
                + "        " + type + " x = a.Length == 0 ? (" + type + ")op : a[0];\n"
                + "        int valid = 1;\n"
                + "        int sum = 0;\n";
            if (!allowZeroTrips && loopKind == 0)
            {
                header += "        if (n <= 0) return \"empty\";\n";
            }
            else if (!allowZeroTrips && loopKind == 1)
            {
                header += "        bool go = n > 0;\n        if (!go) return \"empty\";\n";
            }
            else if (allowZeroTrips && loopKind == 1)
            {
                header += "        bool go = n > 0;\n";
            }

            string guardLine = guardFlavor switch
            {
                0 => "            if (op < 0) throw new InvalidOperationException();\n",
                1 => "            if (!" + type + ".IsFinite(x)) return \"nan\";\n",
                2 => "            ArgumentNullException.ThrowIfNull(s);\n",
                3 => "            if (op < 0) valid = 0;\n",
                _ => (!allowZeroTrips && _random.Chance(0.25))
                    ? "            if (op < 0) continue;\n"
                    : "            sum += Math.Clamp(op, 0, 1);\n",
            };
            bool addBypass = !allowZeroTrips && guardFlavor < 3 && _random.Chance(0.2);
            string bypassLine = addBypass ? "            if ((op & 4) != 0) break;\n" : string.Empty;
            string loopBlock = WrapInLoop(loopKind, allowZeroTrips, bypassLine + guardLine + "            Step(\"iter\");\n            sum++;\n");
            return header + loopBlock + "        return sum.ToString(System.Globalization.CultureInfo.InvariantCulture) + \":\" + valid.ToString(System.Globalization.CultureInfo.InvariantCulture);\n";
        }

        private static string WrapInLoop(int loopKind, bool allowZeroTrips, string inner)
        {
            if (loopKind == 0)
            {
                return "        for (int j = 0; j < n; j++)\n        {\n" + inner + "        }\n";
            }

            if (loopKind == 1)
            {
                return "        while (go)\n        {\n" + inner + "            go = false;\n        }\n";
            }

            if (loopKind == 2 && !allowZeroTrips)
            {
                return "        do\n        {\n" + inner + "            n--;\n        }\n        while (n > 0);\n";
            }

            string source = allowZeroTrips ? "(n <= 0 ? Array.Empty<int>() : new int[] { 1, 2 })" : "new int[] { 1, 2 }";
            return "        foreach (int item in " + source + ")\n        {\n" + inner + "            sum += item;\n        }\n";
        }

        private static string BuildInMethodBody(bool useSwitch, int twist)
        {
            string setup = "        Step(\"entry\");\n"
                + "        int x = (k.Length == 0 ? op : k[0]) + 1;\n"
                + "        string? s = x < 0 ? null : \"v\";\n"
                + "        int valid = 1;\n";
            (string arm0Pre, string arm0Guard, string arm1Pre, string arm1Guard) = twist switch
            {
                0 => ("Step(\"L\");", "if (x < 0) throw new InvalidOperationException();", "Step(\"R\");", "if (x < 0) throw new InvalidOperationException();"),
                1 => ("Step(\"L\");", "if (x < 0) return \"bad\";", "Step(\"R\");", "if (x < 0) return \"bad\";"),
                2 => ("Step(\"L\");", "ArgumentNullException.ThrowIfNull(s);", "Step(\"R\");", "ArgumentNullException.ThrowIfNull(s);"),
                3 => ("Step(\"L\");", "if (x < 0) valid = 0;", "Step(\"R\");", "if (x < 0) valid = 0;"),
                4 => ("Step(\"L\");", "if (x < 0) return \"bad1\";", "Step(\"R\");", "if (x < 0) return \"bad2\";"),
                5 => ("Step(\"L\");", "if (x < 0) throw new InvalidOperationException();", "Step(\"R\");", "if (x < 0) throw new ArgumentException();"),
                6 => ("if (a.Length == 0) return \"early\"; Step(\"L\");", "if (x < 0) throw new InvalidOperationException();", "Step(\"R\");", "if (x < 0) throw new InvalidOperationException();"),
                7 => ("if (a.Length == 0) throw new ArgumentException(); Step(\"L\");", "if (x < 0) throw new InvalidOperationException();", "Step(\"R\");", "if (x < 0) throw new InvalidOperationException();"),
                _ => ("Step(\"L\");", "try { if (x < 0) throw new InvalidOperationException(); } catch (InvalidOperationException) { return \"caught\"; }", "Step(\"R\");", "if (x < 0) throw new InvalidOperationException();"),
            };
            string branch = useSwitch
                ? "        switch (op & 1)\n        {\n            case 0:\n                " + arm0Pre + "\n                " + arm0Guard + "\n                Step(\"L2\");\n                break;\n            default:\n                " + arm1Pre + "\n                " + arm1Guard + "\n                Step(\"R2\");\n                break;\n        }\n"
                : "        if ((op & 1) == 0)\n        {\n            " + arm0Pre + "\n            " + arm0Guard + "\n            Step(\"L2\");\n        }\n        else\n        {\n            " + arm1Pre + "\n            " + arm1Guard + "\n            Step(\"R2\");\n        }\n";
            return setup + branch + "        return x.ToString(System.Globalization.CultureInfo.InvariantCulture) + \":\" + valid.ToString(System.Globalization.CultureInfo.InvariantCulture);\n";
        }

        private static (string Members, string Body) BuildCrossCallProgram(string name, int variant)
        {
            string f1 = name + "_F1";
            string f2 = name + "_F2";
            if (variant == 3)
            {
                // Non-throwing return guards across calls: must not flag UGG2002.
                string nonThrowMembers = "    private static int " + f1 + "(int x)\n    {\n        if (x < 0) return -1;\n        Step(\"f1\");\n        return x + 1;\n    }\n\n"
                    + "    private static int " + f2 + "(int x)\n    {\n        if (x < 0) return -1;\n        Step(\"f2\");\n        return x + 2;\n    }\n\n";
                string nonThrowBody = "        int v = k.Length == 0 ? op : k[0];\n"
                    + "        int sum = " + f1 + "(v) + " + f2 + "(v);\n"
                    + "        return sum.ToString(System.Globalization.CultureInfo.InvariantCulture);\n";
                return (nonThrowMembers, nonThrowBody);
            }

            string f1Prefix = variant == 6 ? "        if (p == -999) throw new ArgumentException();\n" : string.Empty;
            string pGuard = variant == 1
                ? "        if (p > 20) throw new ArgumentOutOfRangeException();\n"
                : "        if (p < 0) throw new InvalidOperationException();\n";
            string qGuard = variant == 1
                ? "        if (q > 20) throw new ArgumentOutOfRangeException();\n"
                : "        if (q < 0) throw new InvalidOperationException();\n";
            string extraCaller = variant == 5
                ? "    public static int " + name + "_Other(int w) => " + f1 + "(w);\n\n"
                : string.Empty;
            string members = "    private static int " + f1 + "(int p)\n    {\n" + f1Prefix + pGuard + "        Step(\"f1\");\n        return p + 1;\n    }\n\n"
                + "    private static int " + f2 + "(int q)\n    {\n" + qGuard + "        Step(\"f2\");\n        return q + 2;\n    }\n\n"
                + extraCaller;

            string body = variant switch
            {
                0 => "        int v = k.Length == 0 ? op : k[0];\n        int r;\n        if ((op & 1) == 0) { Step(\"pre1\"); r = " + f1 + "(v); }\n        else { Step(\"pre2\"); r = " + f2 + "(v); }\n        return r.ToString(System.Globalization.CultureInfo.InvariantCulture);\n",
                1 => "        Step(\"pre\");\n        int r = " + f1 + "(op) + " + f2 + "(op);\n        return r.ToString(System.Globalization.CultureInfo.InvariantCulture);\n",
                2 => "        int v = op + 1;\n        int r = (a.Length == 0) ? " + f1 + "(v) : (" + f2 + "(v) + " + f1 + "(v));\n        return r.ToString(System.Globalization.CultureInfo.InvariantCulture);\n",
                4 => "        int v = k.Length == 0 ? op : k[0];\n        if (a.Length == 0) return \"skip\";\n        int r = ((op & 1) == 0) ? " + f1 + "(v) : " + f2 + "(v);\n        return r.ToString(System.Globalization.CultureInfo.InvariantCulture);\n",
                _ => "        int v = k.Length == 0 ? op : k[0];\n        try { return (" + f1 + "(v) + " + f2 + "(v)).ToString(System.Globalization.CultureInfo.InvariantCulture); }\n        catch (InvalidOperationException) { return \"caught\"; }\n",
            };
            return (members, body);
        }

        private static (string Members, string Body) BuildBoundaryProgram(string name, int typeFlavor, bool twoBoundaries, bool clampGuard, int outsideVariant)
        {
            string boxType = name + "_Box";
            string make2 = twoBoundaries
                ? "\n        [UnnecessaryGuardGuard.GuardBoundary]\n        public static " + boxType + " MakeAlt(int v) => new " + boxType + "(v);\n"
                : string.Empty;
            string typeDecl;
            if (outsideVariant == 3)
            {
                typeDecl = "    public sealed class " + boxType + "\n    {\n        public int Limit { get; }\n        public int Used { get; set; }\n        public int Effective => Limit - Used;\n        public " + boxType + "(int limit) { Limit = limit; }\n        [UnnecessaryGuardGuard.GuardBoundary]\n        public static " + boxType + " Make(int v) => new " + boxType + "(v);\n    }\n\n";
            }
            else if (typeFlavor == 1)
            {
                typeDecl = "    public sealed record " + boxType + "(int Limit)\n    {\n        [UnnecessaryGuardGuard.GuardBoundary]\n        public static " + boxType + " Make(int v) => new " + boxType + "(v);" + make2 + "\n    }\n\n";
            }
            else if (typeFlavor == 2)
            {
                typeDecl = "    public readonly struct " + boxType + "\n    {\n        public readonly int Limit;\n        public " + boxType + "(int limit) { Limit = limit; }\n        [UnnecessaryGuardGuard.GuardBoundary]\n        public static " + boxType + " Make(int v) => new " + boxType + "(v);" + make2 + "\n    }\n\n";
            }
            else
            {
                typeDecl = "    public sealed class " + boxType + "\n    {\n        public int Limit { get; init; }\n        public " + boxType + "(int limit) { Limit = limit; }\n        [UnnecessaryGuardGuard.GuardBoundary]\n        public static " + boxType + " Make(int v) => new " + boxType + "(v);" + make2 + "\n    }\n\n";
            }

            string createLine = outsideVariant switch
            {
                0 => "        var box = (op & 1) == 0 ? " + boxType + ".Make(raw) : new " + boxType + "(raw);\n",
                1 => "        var box = (op & 1) == 0 ? " + boxType + ".Make(raw) : (" + boxType + ".Make(1) with { Limit = raw });\n",
                2 => "        var box = (op & 1) == 0 ? " + boxType + ".Make(raw) : ((op & 2) == 0 ? default(" + boxType + ") : (new " + boxType + "[1])[0]);\n",
                3 => "        var box = " + boxType + ".Make(10);\n        if ((op & 1) != 0) box.Used = 20;\n",
                _ => twoBoundaries
                    ? "        var box = (op & 1) == 0 ? " + boxType + ".Make(raw) : " + boxType + ".MakeAlt(raw);\n"
                    : "        var box = " + boxType + ".Make(raw);\n",
            };
            string testedMember = outsideVariant == 3 ? "box.Effective" : "box.Limit";
            string testSection = clampGuard
                ? "        Step(\"after\");\n        int used = Math.Clamp(" + testedMember + ", 0, 1);\n        return used.ToString(System.Globalization.CultureInfo.InvariantCulture);\n"
                : "        Step(\"after\");\n        if (" + testedMember + " <= 0) throw new InvalidOperationException();\n        return " + testedMember + ".ToString(System.Globalization.CultureInfo.InvariantCulture);\n";
            string body = "        int raw = k.Length == 0 ? op : k[0];\n" + createLine + testSection;
            return (typeDecl, body);
        }
    }
}
