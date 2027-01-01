using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// Programs built around one fact source or Class 2 case each: constants, <c>new</c> and <c>.Length</c>, method
    /// results, parameters from callers, fields and properties set in constructors, pure predicates, out parameters,
    /// loop and pattern variables, values captured by lambdas, struct and record values, arrays and elements, boundary
    /// refusals, contracts, and the six Class 2 placement shapes.
    /// </summary>
    internal sealed class ShapeGenerator
    {
        private static readonly string[] Actions = { "valid = 0;", "continue;", "throw new InvalidOperationException();" };
        private static readonly string[] Constants = { "-1", "0", "3", "7" };
        private static readonly string[] Sizes = { "0", "2", "5" };
        private static readonly string[] ConstructorValues = { "3", "-2", "a < 0 ? -1 : 5", "a", "FIX(a)", "a > 3 ? a : 3", "0", "Array.IndexOf(Digits, a)", "a < 0 ? -1 : Array.IndexOf(Digits, a)" };
        private static readonly string[] CallArguments = { "3", "7", "0", "k[i]", "(k[i] & 3)", "(k[i] > 0 ? 2 : 4)" };
        private static readonly string[] LambdaFloorParts = { "q < 1" };
        private static readonly string[] AwaitGuardParts = { "b.N != 3" };

        private readonly SoundnessRandom _random;
        private readonly ClassTwoShapeGenerator _classTwo;
        private readonly FactSourceShapeGenerator _factSources;
        private readonly MissingShapeGenerator _missing;
        private readonly BatchTwoShapeGenerator _batchTwo;

        public ShapeGenerator(SoundnessRandom random)
        {
            _random = random;
            _classTwo = new ClassTwoShapeGenerator(random);
            _factSources = new FactSourceShapeGenerator(random);
            _missing = new MissingShapeGenerator(random);
            _batchTwo = new BatchTwoShapeGenerator(random);
        }

        public IReadOnlyList<string> Names { get; } = new[]
        {
            "constants-new-length", "method-result", "caller-parameters", "constructor-fields", "pure-predicate", "out-parameter",
            "loop-pattern-variables", "lambda-capture", "struct-record", "array-elements", "boundary-refusal", "contract",
            "class2-loop-zero-and-nonempty", "class2-loop-condition-mutated", "class2-same-guard-in-method",
            "class2-same-guard-across-calls", "class2-boundary-only", "class2-boundary-and-outside",
            "small-set", "null-state", "length-count", "fact-removal", "contract-kinds", "constructor-chain-static", "conditional-arms", "float-helpers",
            "null-blind", "patterns-tests", "int-ops", "members", "contracts-more",
            "null-blind", "patterns-tests", "members", "patterns-tests", "patterns-tests", "patterns-tests",
            "outside-null", "outside-null",
            "always-true", "always-true", "private-state", "private-state", "caller-member", "caller-member", "default-arm", "default-arm",
            "silent-callee", "silent-callee", "half-relation", "half-relation", "shift-division", "shift-division",
            "referenced-contract", "referenced-contract",
        };

        public ProgramSpec Next(string name, string type, int shape)
        {
            ProgramSpec spec = shape switch
            {
                0 => ConstantsNewLength(name, type),
                1 => MethodResult(name, type),
                2 => CallerParameters(name, type),
                3 => ConstructorFields(name, type),
                4 => PurePredicate(name, type),
                5 => OutParameter(name, type),
                6 => LoopPatternVariables(name, type),
                7 => LambdaCapture(name, type),
                8 => StructRecord(name, type),
                9 => ArrayElements(name, type),
                10 => BoundaryRefusal(name, type),
                11 => Contract(name, type),
                12 => _classTwo.LoopZeroAndNonEmpty(name, type),
                13 => _classTwo.LoopConditionMutated(name, type),
                14 => _classTwo.SameGuardInMethod(name, type),
                15 => _classTwo.SameGuardAcrossCalls(name, type),
                16 => _classTwo.BoundaryOnly(name, type),
                17 => _classTwo.BoundaryAndOutside(name, type),
                18 => _factSources.SmallSet(name, type),
                19 => _factSources.NullState(name, type),
                20 => _factSources.LengthCount(name, type),
                21 => _factSources.FactRemoval(name, type),
                22 => _factSources.ContractKinds(name, type),
                23 => _factSources.ConstructorChainStatic(name, type),
                24 => _factSources.ConditionalArms(name, type),
                25 => _factSources.FloatHelpers(name, type),
                26 => _missing.NullBlind(name, type),
                27 => _missing.PatternsTests(name, type),
                28 => _missing.IntOps(name, type),
                29 => _missing.Members(name, type),
                30 => _missing.ContractsMore(name, type),
                31 => _missing.NullBlind(name, type),
                33 => _missing.Members(name, type),
                37 or 38 => _missing.OutsideNull(name, type),
                >= 39 and <= 52 => BatchTwo(name, type, (shape - 39) / 2),
                53 or 54 => _factSources.ReferencedContract(name, type),
                _ => _missing.PatternsTests(name, type),
            };
            return ApplyCoverage(shape, spec);
        }

        private static ProgramSpec ApplyCoverage(int shape, ProgramSpec spec) =>
            shape switch
            {
                0 => WithLoopCarried(WithTryFinally(WithIntMax(spec))),
                1 => WithIntMax(spec),
                2 => WithDelegateEscape(spec),
                3 => WithPropertySetter(WithInitForeignWrite(spec)),
                5 => WithDelegateEscape(spec),
                6 => WithLoopCarried(WithStringIsNullOrEmpty(spec)),
                7 => WithDelegateEscape(spec),
                8 => WithInitForeignWrite(WithTypePattern(spec)),
                9 => WithLoopCarried(WithTypePattern(spec)),
                11 => WithExternPropagates(spec),
                18 => WithBoolLocal(spec),
                19 => WithStringIsNullOrEmpty(WithBoolLocal(spec)),
                20 => WithStringIsNullOrEmpty(WithBoolLocal(spec)),
                21 => WithKillAwait(WithTryFinally(WithPropertySetter(WithKillInterlocked(WithKillLock(spec))))),
                22 => WithExternPropagates(WithFloatIsPositiveInfinity(spec)),
                23 => WithPropertySetter(WithInitForeignWrite(spec)),
                24 => WithFloatIsPositiveInfinity(spec),
                25 => WithExternPropagates(WithFloatIsPositiveInfinity(spec)),
                27 or 32 or 34 or 35 or 36 => WithNullableValue(spec),
                28 => WithIntMax(spec),
                29 or 33 => WithKillAwait(WithKillInterlocked(WithKillLock(spec))),
                30 => WithTryFinally(spec),
                _ => spec,
            };

        private static ProgramSpec PrependItems(ProgramSpec spec, string addedMembers, HelperSpec? addedHelper, params ProgramItem[] prefix)
        {
            var items = new List<ProgramItem>(spec.Items.Count + prefix.Length);
            items.AddRange(prefix);
            items.AddRange(spec.Items);
            IReadOnlyList<HelperSpec> helpers = addedHelper is null ? spec.Helpers : new List<HelperSpec>(spec.Helpers) { addedHelper };
            return new ProgramSpec(spec.Name, spec.ElementType, items)
            {
                Shape = spec.Shape,
                Members = addedMembers.Length == 0 ? spec.Members : spec.Members + addedMembers,
                Helpers = helpers,
                Attribute = spec.Attribute,
                Packable = spec.Packable,
                CustomBody = spec.CustomBody,
            };
        }

        private static ProgramSpec WithBoolLocal(ProgramSpec spec) =>
            PrependItems(spec, string.Empty, null, new RawItem("bool covFlag = k[i] > 0;"), new RawItem("_ = covFlag == false;"));

        private static ProgramSpec WithTypePattern(ProgramSpec spec) =>
            PrependItems(spec, string.Empty, null, new RawItem("object covObj = k[i] > 0 ? (object)k[i] : (object)a[i];"), new RawItem("_ = covObj is int;"));

        private static ProgramSpec WithFloatIsPositiveInfinity(ProgramSpec spec) =>
            PrependItems(spec, string.Empty, null, new RawItem("_ = " + spec.ElementType + ".IsPositiveInfinity(a[i]);"));

        private static ProgramSpec WithStringIsNullOrEmpty(ProgramSpec spec) =>
            PrependItems(spec, string.Empty, null, new RawItem("string covStr = k[i] > 0 ? \"a\" : string.Empty;"), new RawItem("_ = string.IsNullOrEmpty(covStr);"));

        private static ProgramSpec WithNullableValue(ProgramSpec spec) =>
            PrependItems(spec, string.Empty, null, new RawItem("int? covNv = k[i] > 0 ? k[i] : null;"), new RawItem("_ = covNv.HasValue ? covNv.Value : 0;"));

        private static ProgramSpec WithIntMax(ProgramSpec spec) =>
            PrependItems(spec, string.Empty, null, new RawItem("_ = Math.Max(k[i], op);"));

        private static ProgramSpec WithDelegateEscape(ProgramSpec spec)
        {
            string fn = spec.Name + "_Esc";
            string members = "    private static int " + fn + "(int x) => x + 1;\n\n";
            return PrependItems(spec, members, null, new RawItem("Func<int, int> covEsc = " + fn + ";"), new RawItem("_ = covEsc(k[i]);"));
        }

        private static ProgramSpec WithInitForeignWrite(ProgramSpec spec)
        {
            string initBox = spec.Name + "_InitBox";
            string members = "    public sealed class " + initBox + " { public int V { get; init; } }\n\n";
            return PrependItems(spec, members, null, new RawItem("_ = new " + initBox + " { V = k[i] };"));
        }

        private static ProgramSpec WithKillLock(ProgramSpec spec) =>
            PrependItems(
                spec,
                string.Empty,
                null,
                new RawItem("var covGate = new object();"),
                new NestedItem("lock (covGate)", new List<ProgramItem> { new RawItem("_ = k[i];") }, string.Empty));

        private static ProgramSpec WithKillInterlocked(ProgramSpec spec) =>
            PrependItems(
                spec,
                string.Empty,
                null,
                new RawItem("int covAtom = k[i];"),
                new RawItem("_ = System.Threading.Interlocked.Exchange(ref covAtom, op);"));

        private static ProgramSpec WithPropertySetter(ProgramSpec spec)
        {
            string propBox = spec.Name + "_PropBox";
            string members = "    public sealed class " + propBox + " { public int Value { get; set; } }\n\n";
            return PrependItems(spec, members, null, new RawItem("var covProp = new " + propBox + "(); covProp.Value = k[i];"));
        }

        private static ProgramSpec WithTryFinally(ProgramSpec spec) =>
            PrependItems(
                spec,
                string.Empty,
                null,
                new RawItem("int covTry = 0;"),
                new NestedItem("try", new List<ProgramItem> { new RawItem("covTry = k[i];") }, string.Empty),
                new NestedItem("finally", new List<ProgramItem> { new RawItem("_ = covTry;") }, string.Empty));

        private static ProgramSpec WithLoopCarried(ProgramSpec spec) =>
            PrependItems(
                spec,
                string.Empty,
                null,
                new RawItem("int covLoop = k[i] & 3;"),
                new NestedItem(
                    "for (int covJ = 0; covJ < 3; covJ++)",
                    new List<ProgramItem> { new RawItem("covLoop = covLoop > 1 ? covLoop - 1 : covLoop + 1;") },
                    string.Empty));

        private static ProgramSpec WithExternPropagates(ProgramSpec spec)
        {
            string ext = spec.Name + "_Ext";
            string through = spec.Name + "_ExtThrough";
            string t = spec.ElementType;
            string members = "    [System.Runtime.InteropServices.DllImport(\"native\")]\n"
                + "    private static extern " + t + " " + ext + "([UnnecessaryGuardGuard.PropagatesNonFinite] " + t + " x);\n\n"
                + "    private static " + t + " " + through + "([UnnecessaryGuardGuard.PropagatesNonFinite] " + t + " x) => " + ext + "(x);\n\n";
            return PrependItems(spec, members, null);
        }

        private static ProgramSpec WithKillAwait(ProgramSpec spec)
        {
            string box = spec.Name + "_AwBox";
            string flip = spec.Name + "_FlipAsync";
            string awaitRun = spec.Name + "_AwaitAsync";
            string members = "    public sealed class " + box + " { public int N; }\n\n"
                + "    private static async System.Threading.Tasks.Task " + flip + "(" + box + " b, int v) { await System.Threading.Tasks.Task.Yield(); b.N = v > 0 ? -5 : 3; }\n\n";
            var helper = new HelperSpec(
                "private static async System.Threading.Tasks.Task<int> " + awaitRun + "(" + box + " b, int v)",
                new List<ProgramItem>
                {
                    new RawItem("b.N = 3;"),
                    new RawItem("System.Threading.Tasks.Task writer = " + flip + "(b, v);"),
                    new RawItem("await writer.ConfigureAwait(false);"),
                    new GuardItem(AwaitGuardParts, "return -1;"),
                    new RawItem("return b.N;"),
                });
            return PrependItems(
                spec,
                members,
                helper,
                new RawItem("var awBx = new " + box + "();"),
                new RawItem("int awV = k[i];"),
                new RawItem("_ = System.Threading.Tasks.Task.Run<int>(() => " + awaitRun + "(awBx, awV)).GetAwaiter().GetResult();"));
        }

        private ProgramSpec BatchTwo(string name, string type, int source) =>
            source switch
            {
                0 => _batchTwo.AlwaysTrue(name, type),
                1 => _batchTwo.PrivateState(name, type),
                2 => _batchTwo.CallerMember(name, type),
                3 => _batchTwo.DefaultArm(name, type),
                4 => _batchTwo.SilentCallee(name, type),
                5 => _batchTwo.HalfRelation(name, type),
                _ => _batchTwo.ShiftDivision(name, type),
            };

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

        private ProgramSpec ConstantsNewLength(string name, string type)
        {
            var items = new List<ProgramItem>
            {
                new RawItem("int c = " + _random.Pick(Constants) + ";"),
                new RawItem("int[] t = new int[" + _random.Pick(Sizes) + "];"),
                new RawItem("int s = t.Length + c;"),
                Guard("c < 0", "c > 2", "t.Length == 0", "t.Length > 3", "s < 0", "s > 6", "s == 0", "t.Length < c"),
                Store(type, "s"),
                Guard("c == 0", "s < 1", "t.Length > 1", "s > 3"),
            };
            return new ProgramSpec(name, type, items) { Shape = "constants-new-length" };
        }

        private ProgramSpec MethodResult(string name, string type)
        {
            string members = "    private static int " + name + "_H1(int x) { return x < 0 ? -1 : (x > 10 ? 10 : x); }\n"
                + "    private static int " + name + "_H2(int x) { if (x == 0) return 7; return x < 0 ? 1 : 2; }\n\n";
            var items = new List<ProgramItem>
            {
                new RawItem("int h = " + name + "_H1(k[i]);"),
                new RawItem("int g = " + name + "_H2(k[i]);"),
                new RawItem("int f = Array.IndexOf(Digits, k[i]);"),
                Guard("h < -1", "h > 10", "h < 0", "h == 5", "h > 9", "g < 1", "g > 7", "g == 7", "g < 0", "h > g", "f < 0", "f > 9", "f < -1"),
                Store(type, "h + g"),
                Guard("h < 0", "g > 2", "g == 2", "h == -1"),
            };
            return new ProgramSpec(name, type, items) { Shape = "method-result", Members = members };
        }

        private ProgramSpec CallerParameters(string name, string type)
        {
            string callee = name + "_Callee";
            var helper = new HelperSpec(
                "private static int " + callee + "(int n, int m)",
                new List<ProgramItem>
                {
                    GuardDoing("return -1;", "n < 0", "n > 5", "m == 0", "m < 0", "n < m", "n == m", "n > 100", "m > 7"),
                    new RawItem("return n + m;"),
                });
            var items = new List<ProgramItem>();
            int sites = 1 + _random.Next(3);
            var results = new List<string>();
            for (int site = 1; site <= sites; site++)
            {
                string result = "r" + site.ToString(CultureInfo.InvariantCulture);
                items.Add(new RawItem("int " + result + " = " + callee + "(" + _random.Pick(CallArguments) + ", " + _random.Pick(CallArguments) + ");"));
                results.Add(result);
            }

            if (_random.Chance(0.25))
            {
                items.Add(new RawItem("Func<int, int, int> escaped = " + callee + ";"));
                items.Add(new RawItem("int r9 = escaped(k[i], 1000);"));
                results.Add("r9");
            }

            items.Add(Store(type, string.Join(" + ", results)));
            return new ProgramSpec(name, type, items) { Shape = "caller-parameters", Helpers = new List<HelperSpec> { helper } };
        }

        private ProgramSpec ConstructorFields(string name, string type)
        {
            string holder = name + "_Holder";
            string fix = name + "_Fix";
            string members = "    private static int " + fix + "(int x) => x < 0 ? 0 : x;\n\n"
                + "    public sealed class " + holder + "\n    {\n"
                + "        public readonly int F;\n        public int G { get; }\n        public int H { get; init; }\n\n"
                + "        public " + holder + "(int a)\n        {\n"
                + "            F = " + _random.Pick(ConstructorValues).Replace("FIX", fix, StringComparison.Ordinal) + ";\n"
                + "            G = " + _random.Pick(ConstructorValues).Replace("FIX", fix, StringComparison.Ordinal) + ";\n"
                + "        }\n    }\n\n";
            string creation = _random.Chance(0.3) ? "new " + holder + "(k[i]) { H = k[i] }" : "new " + holder + "(k[i])";
            var items = new List<ProgramItem>
            {
                new RawItem("var h = " + creation + ";"),
                Guard("h.F < 0", "h.F > 5", "h.G < 0", "h.G == 0", "h.F == h.G", "h.G > 5", "h.F < h.G", "h.H < 0", "h.H == 0"),
                Store(type, "h.F + h.G + h.H"),
                Guard("h.F < 0", "h.G < 0", "h.F > 3", "h.H > 0"),
            };
            return new ProgramSpec(name, type, items) { Shape = "constructor-fields", Members = members };
        }

        private ProgramSpec PurePredicate(string name, string type)
        {
            string members = "    private static bool " + name + "_Pos(int x) => x > 0;\n"
                + "    private static bool " + name + "_Small(double d) => d < 100 && d > -100;\n\n";
            var items = new List<ProgramItem>
            {
                new RawItem("if (!" + name + "_Pos(k[i])) continue;"),
                Guard("k[i] < 1", "k[i] < 0", "k[i] > 100", "k[i] == 0", "k[i] == 1"),
                new RawItem("if (!" + name + "_Small(a[i])) continue;"),
                Guard("a[i] > 100", "a[i] < -100", "a[i] > 99", type + ".IsNaN(a[i])", "a[i] < 0", "!" + type + ".IsFinite(a[i])"),
                Store(type, "k[i] + a[i]"),
            };
            return new ProgramSpec(name, type, items) { Shape = "pure-predicate", Members = members };
        }

        private ProgramSpec OutParameter(string name, string type)
        {
            string members = "    private static bool " + name + "_TryGet(int x, out int v) { v = x > 0 ? x : 0; return x > 0; }\n"
                + "    private static void " + name + "_Fill(out int v, int x) { v = x < 0 ? -1 : 3; }\n\n";
            var items = new List<ProgramItem>
            {
                new RawItem("int v1;"),
                new RawItem("if (!" + name + "_TryGet(k[i], out v1)) continue;"),
                new RawItem("int v2;"),
                new RawItem(name + "_Fill(out v2, k[i]);"),
                Guard("v1 < 1", "v1 < 0", "v1 > 1000", "v2 < -1", "v2 > 3", "v2 < 0", "v2 == 3", "v1 == v2"),
                Store(type, "v1 + v2"),
            };
            return new ProgramSpec(name, type, items) { Shape = "out-parameter", Members = members };
        }

        private ProgramSpec LoopPatternVariables(string name, string type)
        {
            var items = new List<ProgramItem>
            {
                new NestedItem(
                    "for (int j = 0; j < 3; j++)",
                    new List<ProgramItem>
                    {
                        GuardDoing("continue;", "j < 0", "j > 2", "j == 3", "j == 1", "j > 0", "j < 1"),
                        new RawItem("result[i] = (" + type + ")(result[i] + j);"),
                    },
                    string.Empty),
                new RawItem("object o = k[i];"),
                new NestedItem(
                    "if (o is int q)",
                    new List<ProgramItem>
                    {
                        GuardDoing("continue;", "q < 0", "q > 5", "q == k[i]", "q != k[i]"),
                        new RawItem("result[i] = (" + type + ")(result[i] + q);"),
                    },
                    string.Empty),
                new RawItem("string s = k[i] > 0 ? \"a\" : \"bb\";"),
                Guard("string.IsNullOrEmpty(s)", "s.Length == 0", "s.Length > 2", "s.Length < 1", "s == null", "s.Length > 1"),
                new NestedItem(
                    "foreach (int e in new int[] { 1, 2 })",
                    new List<ProgramItem> { GuardDoing("continue;", "e < 1", "e > 2", "e == 0", "e == 2") },
                    string.Empty),
            };
            return new ProgramSpec(name, type, items) { Shape = "loop-pattern-variables" };
        }

        private ProgramSpec LambdaCapture(string name, string type)
        {
            var items = new List<ProgramItem>
            {
                new RawItem("int cap = " + _random.Pick(Constants) + ";"),
                new NestedItem(
                    "Func<int, int> f = q =>",
                    new List<ProgramItem>
                    {
                        new GuardItem(LambdaFloorParts, "return -1;"),
                        GuardDoing("return -1;", "cap < 0", "cap > 3", "q < 0", "q == 0", "q > cap", "cap == 4", "q == cap"),
                        new RawItem("return q + cap;"),
                    },
                    ";"),
            };
            if (_random.Chance(0.4))
            {
                items.Add(new RawItem("cap = 9;"));
            }

            items.Add(Store(type, "f(k[i] & 7)"));
            return new ProgramSpec(name, type, items) { Shape = "lambda-capture" };
        }

        private ProgramSpec StructRecord(string name, string type)
        {
            string members = "    public readonly struct " + name + "_Pt { public readonly int X; public " + name + "_Pt(int x) { X = x < 0 ? 0 : x; } public int NonNeg() => X < 0 ? 0 : X; }\n"
                + "    public sealed record " + name + "_Rec(int X);\n\n";
            string withExpr = _random.Chance(0.4) ? "r with { X = k[i] }" : "r with { X = 3 }";
            var items = new List<ProgramItem>
            {
                new RawItem("var p = new " + name + "_Pt(k[i]);"),
                new RawItem("int px = p.NonNeg();"),
                new RawItem("var r = new " + name + "_Rec(k[i]);"),
                new RawItem("var r2 = " + withExpr + ";"),
                Guard("px < 0", "p.X < 0", "p.X > 100", "r == null", "r2 == null", "r.X < 0", "r2.X < 3", "r2.X == 3", "r2.X > 3"),
                Store(type, "px + r2.X"),
            };
            return new ProgramSpec(name, type, items) { Shape = "struct-record", Members = members };
        }

        private ProgramSpec ArrayElements(string name, string type)
        {
            var items = new List<ProgramItem>
            {
                new RawItem("double[] w = new double[3];"),
                new RawItem("w[0] = a[i];"),
                new RawItem("w[1] = 2;"),
                new RawItem("int j = k[i] & 1;"),
                Guard("!double.IsFinite(w[0])", "w[1] < 2", "w[1] > 2", "w[j] < 0", "w[2] != 0", "w.Length < 3", "!double.IsFinite(w[j])", "w[2] == 0"),
                Store(type, "w[j]"),
            };
            return new ProgramSpec(name, type, items) { Shape = "array-elements" };
        }

        private ProgramSpec BoundaryRefusal(string name, string type)
        {
            var items = new List<ProgramItem>
            {
                GuardDoing("throw new ArgumentException();", "k[i] < 0", "k[i] > 100", "a[i] < 0"),
                Guard("k[i] < 0", "k[i] > 50", "k[i] == 7", "a[i] < 0", "!" + type + ".IsFinite(a[i])"),
                Store(type, "a[i] + k[i]"),
            };
            return new ProgramSpec(name, type, items) { Shape = "boundary-refusal", Attribute = "[UnnecessaryGuardGuard.GuardBoundary]" };
        }

        private ProgramSpec Contract(string name, string type)
        {
            string callee = name + "_Limited";
            var helper = new HelperSpec(
                "private static int " + callee + "([UnnecessaryGuardGuard.InRange(0, 10)] int n)",
                new List<ProgramItem>
                {
                    GuardDoing("return -1;", "n < 0", "n > 10", "n == 11", "n > 9", "n < 1", "n == 5"),
                    new RawItem("return n;"),
                });
            string argument = _random.Chance(0.5) ? "Math.Clamp(k[i], 0, 10)" : "7";
            var items = new List<ProgramItem>
            {
                new RawItem("int c = " + callee + "(" + argument + ");"),
                Store(type, "c"),
            };
            return new ProgramSpec(name, type, items) { Shape = "contract", Helpers = new List<HelperSpec> { helper } };
        }
    }
}
