using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// Every fact source of spec section 3 (and the operation table, the contracts and the removal rules), one row each, with the
    /// spec line and the analyzer file and line that supply it. A row counts a program when the program, as rendered, uses it:
    /// the operation tree of the program says what it computes (<see cref="FactSourceProbe"/>), and its text says the rest.
    /// </summary>
    internal static class FactSourceCatalog
    {
        public static IReadOnlyList<FactSourceRow> Rows { get; } = Build();

        private static List<FactSourceRow> Build()
        {
            var rows = new List<FactSourceRow>();
            AddKinds(rows);
            AddTests(rows);
            AddAssignments(rows);
            AddOperationTable(rows);
            AddDeclarations(rows);
            AddBoundary(rows);
            AddParameters(rows);
            AddFields(rows);
            AddReturns(rows);
            AddPurePredicates(rows);
            AddContracts(rows);
            AddRemovals(rows);
            AddNullCases(rows);
            AddClassTwo(rows);
            AddOutsideNull(rows);
            AddBatchTwo(rows);

            return rows;
        }

        private static void Add(List<FactSourceRow> rows, string id, string description, string spec, string analyzer, Func<FactSourceProbe, bool> uses) =>
            rows.Add(new FactSourceRow(id, description, spec, analyzer, uses));

        private static void AddBatchTwo(List<FactSourceRow> rows)
        {
            // The fact sources batch 2 added (0c47ba6..d031bfa), and the always-true grade (UGG1005).
            Add(rows, "class1.always-true", "UGG1005: a part true in every reachable state; the pair makes the guard unconditional and deletes the code after it", "R3, 20 Dec", "ClassOne/GuardProof.cs:196", p => p.Shape("always-true"));
            Add(rows, "batch2.private-state", "private field facts: written only in the constructor, and written by a public method", "-", "Facts/CrossMethod/CompilationFacts.PrivateState.cs:1", p => p.Shape("private-state"));
            Add(rows, "batch2.caller-member", "caller member facts: a get-only member of a parameter as the callers' checks left it", "-", "Facts/CrossMethod/CompilationFacts.Parameters.cs:1", p => p.Shape("caller-member"));
            Add(rows, "batch2.default-arm.expression", "catch-all arm of a switch expression over a remainder", "-", "Guards/DefaultArmReaches.cs:1", p => p.Shape("default-arm") && p.Op("switch:expression"));
            Add(rows, "batch2.default-arm.statement", "default section of a switch statement", "-", "Guards/DefaultArmReaches.cs:1", p => p.Shape("default-arm") && p.Op("switch:statement"));
            Add(rows, "batch2.silent-callee.local-only", "a bypassed call of callees that write only locals", "-", "ClassOne/CalleeEffects.cs:1", p => p.Shape("silent-callee") && p.Text(@"_Local\("));
            Add(rows, "batch2.silent-callee.field-write", "a bypassed call of a callee that writes a field", "-", "ClassOne/CalleeEffects.cs:1", p => p.Shape("silent-callee") && p.Text(@"_Store\("));
            Add(rows, "batch2.silent-callee.can-throw", "a bypassed call of a callee that can divide by zero", "-", "ClassOne/CalleeEffects.cs:1", p => p.Shape("silent-callee") && p.Text(@"_Div\("));
            Add(rows, "batch2.half-relation.integer", "h = Min(x, n - x) over integers: 2h <= n", "-", "Facts/Engine/HalfRelation.cs:1", p => p.Shape("half-relation") && p.Op("math:int:Min"));
            Add(rows, "batch2.half-relation.float", "h = Min(x, n - x) over doubles, below and above the exact-integer ceiling", "-", "Facts/Engine/HalfRelation.cs:1", p => p.Shape("half-relation") && p.Op("math:float:Min"));
            Add(rows, "batch2.shift-right", "right shift by a known count: the ends map to the ends", "-", "Facts/Engine/FactArithmetic.cs:240", p => p.Shape("shift-division") && p.Op("op:int:shr"));
            Add(rows, "batch2.division-range", "truncating division by a constant: the corners of the quotient", "-", "Facts/Engine/FactArithmetic.cs:260", p => p.Shape("shift-division") && p.Op("op:int:div"));
        }

        private static void AddKinds(List<FactSourceRow> rows)
        {
            // Fact kinds (spec 221-225).
            Add(rows, "kind.null", "null state", "221", "Facts/ValueFact.cs:35; Facts/NullState.cs:1", p => p.Op("cmp:null", "pat:null", "pred:IsNullOrEmpty", "pred:IsNullOrWhiteSpace", "prop:HasValue", "null-conditional", "coalesce"));
            Add(rows, "kind.range", "integer range", "222", "Facts/Interval.cs:1; Facts/ValueFact.cs:38", p => p.Op("cmp:int-const", "cmp:int-pair", "cmp:length"));
            Add(rows, "kind.relational", "x <= y + c for a pair in one condition", "222", "Facts/DifferenceConstraints.cs:6; Facts/Engine/FactAssumer.cs:277", p => p.Op("cmp:int-pair"));
            Add(rows, "kind.float-class", "float class set", "223", "Facts/FloatClass.cs:1; Facts/ValueFact.cs:41", p => p.Op("pred:IsFinite", "pred:IsNaN", "pred:IsInfinity", "pred:IsPositiveInfinity", "pred:IsNegativeInfinity"));
            Add(rows, "kind.float-range", "float interval (kept by the code, not listed in the spec)", "-", "Facts/FloatInterval.cs:27; Facts/ValueFact.cs:44", p => p.Op("cmp:float-const"));
            Add(rows, "kind.small-set.enum", "small set: enum", "224", "Facts/SmallSet.cs:9", p => p.Op("cmp:enum", "switch:enum"));
            Add(rows, "kind.small-set.bool", "small set: bool", "224", "Facts/SmallSet.cs:9; Facts/Engine/FactTypes.cs:49, :95", p => p.Op("cmp:bool", "cond:bool-local"));
            Add(rows, "kind.small-set.int", "small set: integer compared with constants", "224", "Facts/SmallSet.cs:9; Facts/Engine/FactEvaluator.cs:89", p => p.Op("cmp:int-eq-const"));
            Add(rows, "kind.length.array", "length: array", "225", "Facts/ValueFact.cs:50; Facts/Engine/FactEvaluator.cs:352", p => p.Op("len:array"));
            Add(rows, "kind.length.string", "length: string", "225", "Facts/Engine/FactEvaluator.cs:352, :71", p => p.Op("len:string"));
            Add(rows, "kind.length.collection", "count: List and other collections", "225", "Facts/Engine/FactEvaluator.cs:352", p => p.Op("len:collection"));
        }

        private static void AddTests(List<FactSourceRow> rows)
        {
            // 1. a test that dominates the guard (spec 229).
            Add(rows, "test.int-compare", "dominating test: integer comparison with a constant", "229", "Facts/Engine/FactAssumer.cs:287-295", p => p.Op("cmp:int-const"));
            Add(rows, "test.int-pair", "dominating test: two integer values compared", "222, 229", "Facts/Engine/FactAssumer.cs:277, :157", p => p.Op("cmp:int-pair"));
            Add(rows, "test.float-compare", "dominating test: float comparison", "229", "Facts/Engine/FactAssumer.cs:327-330", p => p.Op("cmp:float-const", "cmp:float-pair"));
            Add(rows, "test.null-compare", "dominating test: == null, != null, is null, is not null", "229", "Facts/Engine/FactAssumer.cs:139, :387", p => p.Op("cmp:null", "pat:null"));
            Add(rows, "test.pattern.constant", "pattern: constant", "229", "Facts/Engine/FactAssumer.cs:389", p => p.Op("pat:constant"));
            Add(rows, "test.pattern.relational", "pattern: relational (is > 3)", "229", "Facts/Engine/FactAssumer.cs:393", p => p.Op("pat:relational"));
            Add(rows, "test.pattern.negated", "pattern: not", "229", "Facts/Engine/FactAssumer.cs:391", p => p.Op("pat:negated"));
            Add(rows, "test.pattern.binary", "pattern: and / or", "229", "Facts/Engine/FactAssumer.cs:395", p => p.Op("pat:binary"));
            Add(rows, "test.pattern.type", "pattern: type or declaration (is T t), is-type", "229", "Facts/Engine/FactAssumer.cs:169, :397, :399", p => p.Op("pat:type", "pat:declaration", "pat:is-type"));
            Add(rows, "test.float.IsFinite", "float predicate IsFinite", "38, 229", "Facts/Engine/FactAssumer.cs:563", p => p.Op("pred:IsFinite"));
            Add(rows, "test.float.IsNaN", "float predicate IsNaN", "38, 229", "Facts/Engine/FactAssumer.cs:566", p => p.Op("pred:IsNaN"));
            Add(rows, "test.float.IsInfinity", "float predicate IsInfinity", "38, 229", "Facts/Engine/FactAssumer.cs:569", p => p.Op("pred:IsInfinity"));
            Add(rows, "test.float.IsPositiveInfinity", "float predicate IsPositiveInfinity", "38, 229", "Facts/Engine/FactAssumer.cs:572", p => p.Op("pred:IsPositiveInfinity"));
            Add(rows, "test.float.IsNegativeInfinity", "float predicate IsNegativeInfinity", "38, 229", "Facts/Engine/FactAssumer.cs:575", p => p.Op("pred:IsNegativeInfinity"));
            Add(rows, "test.float.IsNormal-IsSubnormal", "float predicate IsNormal / IsSubnormal (in the spec's validity tests, no fact in the code: FactAssumer.cs:561-579 returns the state unchanged)", "38", "Facts/Engine/FactAssumer.cs:576-578", p => p.Op("pred:IsNormal", "pred:IsSubnormal"));
            Add(rows, "test.string.IsNullOrEmpty", "string.IsNullOrEmpty", "229", "Facts/Engine/FactAssumer.cs:588", p => p.Op("pred:IsNullOrEmpty"));
            Add(rows, "test.string.IsNullOrWhiteSpace", "string.IsNullOrWhiteSpace", "229", "Facts/Engine/FactAssumer.cs:589", p => p.Op("pred:IsNullOrWhiteSpace"));
            Add(rows, "test.nullable.HasValue", "Nullable HasValue", "229", "Facts/Engine/FactAssumer.cs:620", p => p.Op("prop:HasValue"));
            Add(rows, "test.nullable.Value", "Nullable.Value read", "230", "Facts/Engine/FactEvaluator.cs:357", p => p.Op("prop:Value"));
            Add(rows, "test.IsEmpty", "span or collection IsEmpty", "229", "Facts/Engine/FactAssumer.cs:625", p => p.Op("prop:IsEmpty"));
            Add(rows, "test.logic", "dominating test: && || ! combined", "229", "Facts/Engine/FactAssumer.cs:163, :191-198", p => p.Op("logic:and", "logic:or", "logic:not"));
            Add(rows, "test.ThrowIfNull", "ArgumentNullException.ThrowIfNull", "229", "ClassOne/FireParts.cs:178", p => p.Op("throwif:ArgumentNullException.ThrowIfNull"));
            Add(rows, "test.ThrowIfNullOrEmpty", "ArgumentException.ThrowIfNullOrEmpty / ThrowIfNullOrWhiteSpace", "229", "ClassOne/FireParts.cs:184", p => p.Op("throwif:ArgumentException.ThrowIfNullOrEmpty", "throwif:ArgumentException.ThrowIfNullOrWhiteSpace"));
            Add(rows, "test.ThrowIfOutOfRange", "ArgumentOutOfRangeException.ThrowIfNegative, Zero, GreaterThan, LessThan, Equal", "229", "ClassOne/FireParts.cs:206-225", p => p.OpPrefix("throwif:ArgumentOutOfRangeException."));
            Add(rows, "test.ObjectDisposed.ThrowIf", "ObjectDisposedException.ThrowIf", "229", "ClassOne/FireParts.cs:190", p => p.Op("throwif:ObjectDisposedException.ThrowIf"));
            Add(rows, "test.throw-helper-call", "call of a method whose body is only throwing tests (a refusal)", "229, 15", "Facts/CrossMethod/ThrowHelperSummary.cs:9; Facts/CrossMethod/CompilationFacts.ThrowHelpers.cs:15", p => p.Text(@"private static void \w+\([^)]*\)\s*\{\s*if \([^;]*\) throw"));
            Add(rows, "test.ternary-arms", "?: arms as separate paths (UGG1003)", "264-265", "ClassOne/ArmAnalysis.cs:1; Facts/Engine/FactEvaluator.cs:377", p => p.Op("cond:ternary"));
            Add(rows, "test.switch-arms", "switch statement or expression arms as separate paths (UGG1003)", "264-265", "ClassOne/ArmAnalysis.cs:1", p => p.Op("switch:statement", "switch:expression"));
        }

        private static void AddAssignments(List<FactSourceRow> rows)
        {
            // 2. an assignment with a known right side (spec 230).
            Add(rows, "assign.constant", "assignment: a constant", "230", "Facts/Engine/FactEvaluator.cs:64-87", p => p.Op("assign:constant"));
            Add(rows, "assign.string-constant", "assignment: a string literal (length)", "230", "Facts/Engine/FactEvaluator.cs:71", p => p.Op("assign:string-literal"));
            Add(rows, "assign.new-object", "assignment: new object (not null)", "230", "Facts/Engine/FactEvaluator.cs:42", p => p.Op("new:object"));
            Add(rows, "assign.new-array", "assignment: new array with a length", "230", "Facts/Engine/FactEvaluator.cs:366-375", p => p.Op("new:array"));
            Add(rows, "assign.length", "assignment: .Length / .Count", "230", "Facts/Engine/FactEvaluator.cs:352-355", p => p.Op("len:array", "len:string", "len:collection"));
            Add(rows, "assign.string-concat", "assignment: string concatenation or interpolation (not null)", "230", "Facts/Engine/FactEvaluator.cs:156", p => p.Op("op:string:add", "interpolated"));
            Add(rows, "assign.conversion.int-int", "conversion: integer to integer", "-", "Facts/Engine/FactArithmetic.cs:47-52", p => p.Op("conv:int->int"));
            Add(rows, "assign.conversion.int-float", "conversion: integer to float", "-", "Facts/Engine/FactArithmetic.cs:54-57", p => p.Op("conv:int->float"));
            Add(rows, "assign.conversion.float-int", "conversion: float to integer (spec row: a cast to an integer type)", "283", "Facts/Engine/FactArithmetic.cs:59-62; Facts/FloatOps.cs:86", p => p.Op("conv:float->int"));
            Add(rows, "assign.conversion.float-narrow", "conversion: double to float", "-", "Facts/Engine/FactArithmetic.cs:64-69", p => p.Op("conv:float->float-narrow"));
            Add(rows, "assign.conversion.float-widen", "conversion: float to double", "-", "Facts/Engine/FactArithmetic.cs:64-69", p => p.Op("conv:float->float-widen"));
            Add(rows, "assign.conversion.checked", "conversion or arithmetic in a checked context", "-", "Facts/Engine/FactTypes.cs:144-160", p => p.Text(@"\bchecked\b"));
            Add(rows, "assign.conditional", "assignment: ?: joins its two arms", "230", "Facts/Engine/FactEvaluator.cs:377-393", p => p.Op("cond:ternary"));
            Add(rows, "assign.compound", "compound assignment (+=)", "230", "Facts/Engine/FactTransfer.cs:150", p => p.Op("assign:compound"));
            Add(rows, "assign.increment", "++ and --", "230", "Facts/Engine/FactTransfer.cs:171", p => p.Op("assign:increment"));
            Add(rows, "assign.default", "default(T) / new S() of a struct", "230", "Facts/CrossMethod/CompilationFacts.Members.cs:164", p => p.Op("default:value", "new:struct-default"));
        }

        private static void AddOperationTable(List<FactSourceRow> rows)
        {
            // The operation table (spec 275-286).
            foreach ((string name, string symbol, string line) in new[] { ("add", "+", "189/FloatOps.cs:23"), ("sub", "-", "190/FloatOps.cs:26"), ("mul", "*", "191/FloatOps.cs:29"), ("div", "/", "192/FloatOps.cs:32"), ("rem", "%", "193/FloatOps.cs:77") })
            {
                Add(rows, "optable.float." + name, "float a " + symbol + " b", "275-282", "Facts/Engine/FactArithmetic.cs:" + line, p => p.Op("op:float:" + name));
            }

            Add(rows, "optable.float.neg", "float -a", "277", "Facts/Engine/FactArithmetic.cs:33; Facts/FloatOps.cs:35", p => p.Op("op:float:neg"));
            foreach ((string name, string line) in new[] { ("Abs", "38"), ("Sqrt", "41"), ("Log", "44"), ("Floor", "47"), ("Round", "50"), ("Sin", "53"), ("Cos", "56"), ("Exp", "59"), ("Pow", "62"), ("Min", "65"), ("Max", "68"), ("Atan", "71"), ("Tanh", "74") })
            {
                Add(rows, "optable.float." + name, "Math." + name + " on floats", "277-281", "Facts/FloatOps.cs:" + line + "; Facts/Engine/FactEvaluator.cs:282-304", p => p.Op("math:float:" + name));
            }

            Add(rows, "optable.float.unknown-math", "Math function the table does not know (Cbrt, Asinh, Tan, ...): no fact", "286", "Facts/Engine/FactEvaluator.cs:292, :305", p => p.Op("math:float:Cbrt", "math:float:Asinh", "math:float:Tan", "math:float:Atanh", "math:float:Ceiling", "math:float:Truncate", "math:float:Log10", "math:float:Log2", "math:float:Sinh", "math:float:Cosh", "math:float:Asin", "math:float:Acos", "math:float:Atan2", "math:float:FusedMultiplyAdd", "math:float:CopySign", "math:float:ScaleB", "math:float:IEEERemainder", "math:float:BitIncrement", "math:float:BitDecrement"));
            Add(rows, "optable.float.copy", "a copy, a store, a load", "284", "Facts/FloatOps.cs:80", p => p.Op("assign:copy"));
            Add(rows, "optable.float.own-method", "a method with a body in this project (its own summary)", "285", "Facts/Engine/FactEvaluator.cs:203; Facts/CrossMethod/CompilationFacts.Returns.cs:12", p => p.Op("call:user-float"));
            Add(rows, "optable.float.propagates-param", "a call whose parameter has PropagatesNonFinite", "285-286", "Facts/Engine/FactEvaluator.cs:204-222", p => p.Text(@"\[UnnecessaryGuardGuard\.PropagatesNonFinite\]"));
            Add(rows, "optable.float.extern-propagates", "an extern method with PropagatesNonFinite (taken as given)", "286, 851", "Contracts/NonFiniteProof.cs:1; Facts/CrossMethod/CompilationFacts.Contracts.cs:40", p => p.Text(@"\bextern\b.*PropagatesNonFinite|PropagatesNonFinite.*\bextern\b"));
            Add(rows, "optable.float.foreign-method", "a method from another assembly without the attribute (no fact)", "286", "Facts/Engine/FactEvaluator.cs:203", p => p.Op("call:foreign-float"));
            foreach ((string name, string symbol, string line) in new[] { ("add", "+", "204"), ("sub", "-", "205"), ("mul", "*", "206"), ("div", "/", "207"), ("rem", "%", "208"), ("and", "&", "209") })
            {
                Add(rows, "optable.int." + name, "integer a " + symbol + " b", "230", "Facts/Engine/FactArithmetic.cs:" + line, p => p.Op("op:int:" + name));
            }

            Add(rows, "optable.int.neg", "integer -a", "-", "Facts/Engine/FactArithmetic.cs:32", p => p.Op("op:int:neg"));
            Add(rows, "optable.int.other-ops", "integer | ^ << >> (no fact: the engine gives the type's range)", "-", "Facts/Engine/FactArithmetic.cs:210", p => p.Op("op:int:or", "op:int:xor", "op:int:shl", "op:int:shr"));
            foreach ((string name, string line) in new[] { ("Abs", "318"), ("Min", "323"), ("Max", "323") })
            {
                Add(rows, "optable.int." + name, "Math." + name + " on integers", "-", "Facts/Engine/FactEvaluator.cs:" + line, p => p.Op("math:int:" + name));
            }

            Add(rows, "optable.unary-plus", "unary +", "-", "Facts/Engine/FactEvaluator.cs:183", p => p.Op("op:unary-plus"));
        }

        private static void AddDeclarations(List<FactSourceRow> rows)
        {
            // 3. a non-null declaration (spec 231-232).
            Add(rows, "decl.nonnull-local", "non-null declaration: local of a non-nullable reference type", "231", "Facts/Engine/FactTypes.cs:107-122; Facts/Engine/FactContext.cs:121-131", p => p.Op("decl:nonnull-local"));
            Add(rows, "decl.nonnull-parameter", "non-null declaration: parameter of a non-nullable reference type", "231", "Facts/Engine/FactContext.cs:125", p => p.Op("decl:nonnull-parameter"));
            Add(rows, "decl.nonnull-field", "non-null declaration: field or property of a non-nullable reference type", "231", "Facts/Engine/FactContext.cs:127-129; Facts/CrossMethod/CompilationFacts.Members.cs:138", p => p.Op("decl:nonnull-field"));
            Add(rows, "decl.packable-public-parameter", "exception: public or protected parameter of a packable library (no fact)", "231-232", "Facts/Engine/FactContext.cs:125", p => p.Packable);
            Add(rows, "decl.write-normalize", "a value of unknown content written into a non-null declaration is not null (UGG checks the write)", "232", "Facts/Engine/FactContext.cs:137-143", p => p.Op("decl:nonnull-local") && p.Op("call:user-ref"));
        }

        private static void AddBoundary(List<FactSourceRow> rows)
        {
            // 4. a boundary's refusals (spec 233).
            Add(rows, "boundary.refusal", "a boundary's refusals, for the code after them", "233", "Analysis/Boundaries.cs:12; Guards/GuardArea.cs:27", p => p.Text(@"\[UnnecessaryGuardGuard\.GuardBoundary\]"));
        }

        private static void AddParameters(List<FactSourceRow> rows)
        {
            // 5. a parameter of a method with no unknown callers (spec 234-236).
            Add(rows, "param.caller-constant", "parameter: every caller passes a constant", "234-236", "Facts/CrossMethod/CompilationFacts.Parameters.cs:48-52", p => p.Op("param:caller-constant"));
            Add(rows, "param.caller-tracked", "parameter: callers pass tracked values (a fact computed in the caller)", "234-236", "Facts/CrossMethod/CompilationFacts.Parameters.cs:54-61", p => p.Op("param:caller-tracked"));
            Add(rows, "param.callers-joined", "parameter: several callers, the facts joined", "234-236", "Facts/CrossMethod/CompilationFacts.Parameters.cs:21-39", p => p.Op("param:callers-multi"));
            Add(rows, "param.delegate-escape", "parameter: method converted to a delegate (unknown callers, no fact)", "235-236", "Facts/CrossMethod/CallIndex.cs:33; Facts/CrossMethod/CompilationFacts.Parameters.cs:85", p => p.Op("param:escaped"));
            Add(rows, "param.override-interface", "parameter: override or interface implementation (no fact)", "235", "Facts/CrossMethod/CompilationFacts.Parameters.cs:133", p => p.Text(@"\boverride\b|interface \w+|\) : I\w+|: I\w+"));
            Add(rows, "param.public-packable", "parameter: public or protected in a packable library (no fact)", "234-235", "Facts/CrossMethod/CompilationFacts.Parameters.cs:85-105", p => p.Packable);
            Add(rows, "param.ref-out", "parameter: ref or out (no fact)", "-", "Facts/CrossMethod/CompilationFacts.Parameters.cs:13", p => p.Op("param:ref-out"));
            Add(rows, "param.optional-default", "parameter: optional, caller omits the argument", "-", "Facts/CrossMethod/CompilationFacts.Parameters.cs:30-34", p => p.Text(@"(public|private) static \w+ \w+\([^()]*\bint \w+ = -?\d+"));
            Add(rows, "param.local-function-lambda-caller", "parameter: call made inside a lambda or local function", "234", "Facts/CrossMethod/CompilationFacts.Parameters.cs:48-52", p => p.Op("param:lambda-caller"));
            Add(rows, "param.reflection-invoke-null", "NULL CASE 4: a non-null parameter given null through MethodInfo.Invoke", "231, 234", "Facts/Engine/FactContext.cs:121-131; Facts/CrossMethod/CompilationFacts.Parameters.cs:85-105", p => p.Text(@"\.Invoke\(null, new object\?\[\] \{[^}]*\bnull\b"));
            Add(rows, "param.callers-chain-3", "parameter: chain of three callers, the fact passed down", "234-236", "Facts/CrossMethod/CompilationFacts.Parameters.cs:11-39", p => p.Text(@"_C\(int x\)"));
            Add(rows, "param.callers-chain-depth", "parameter: chain of callers deeper than MaxDepth (8)", "-", "Facts/CrossMethod/CompilationFacts.cs:22", p => p.Text(@"_D9\(int x\)"));
        }

        private static void AddFields(List<FactSourceRow> rows)
        {
            // 6. readonly fields and init-only properties (spec 237).
            Add(rows, "field.ctor-readonly", "readonly field: what every constructor leaves in it", "237", "Facts/CrossMethod/CompilationFacts.Members.cs:14, :61", p => p.Text(@"public readonly (int|double|float|string) \w+;"));
            Add(rows, "field.getonly-property", "get-only auto-property set by constructors", "237", "Facts/CrossMethod/CompilationFacts.Members.cs:27-45", p => p.Text(@"public (int|string) \w+ \{ get; \}"));
            Add(rows, "field.init-property", "init-only property", "237", "Facts/CrossMethod/CompilationFacts.Members.cs:38-45", p => p.Text(@"\{ get; init; \}"));
            Add(rows, "field.init-foreign-write", "init-only property also written by an object initializer or with (no fact)", "237", "Facts/CrossMethod/CallIndex.cs:36", p => p.Text(@"\{ \w+ = k\[i\] \}") && p.Text(@"\{ get; init; \}"));
            Add(rows, "field.ctor-chain", "constructors chained with : this(...)", "237", "Facts/CrossMethod/CompilationFacts.Members.cs:99-135", p => p.Text(@": this\("));
            Add(rows, "field.static-ctor", "static readonly field set in a static constructor", "237", "Facts/CrossMethod/CompilationFacts.Members.cs:14-26", p => p.Text(@"static \w+\(\) \{ \w+ = "));
            Add(rows, "field.initializer", "field or property initializer", "237", "Facts/CrossMethod/CompilationFacts.Members.cs:138-161", p => p.Text(@"(readonly|public|private) [\w\[\]]+ \w+ = [^;(]+;") && !p.Text(@"^\s*private static readonly int\[\] Digits"));
            Add(rows, "field.default-value", "field left at its default (null, 0)", "237", "Facts/CrossMethod/CompilationFacts.Members.cs:164-182", p => p.Op("field:default-readonly"));
            Add(rows, "field.other-instance", "readonly field or property of another instance", "237", "Facts/Engine/FactEvaluator.cs:99-102, :362-363", p => p.Op("field:other-instance"));
            Add(rows, "field.volatile", "volatile field (a fact is always removed)", "245-246", "Facts/Engine/FactTransfer.cs:46", p => p.Text(@"\bvolatile\b"));
        }

        private static void AddReturns(List<FactSourceRow> rows)
        {
            // 7. a method's return value (spec 238).
            Add(rows, "return.constant", "return value: every return gives a known value", "238", "Facts/CrossMethod/CompilationFacts.Returns.cs:12-66", p => p.Op("call:user-int"));
            Add(rows, "return.replaceable", "return value of a virtual, abstract or interface method (no fact)", "238", "Facts/CrossMethod/CompilationFacts.Returns.cs:15-17", p => p.Text(@"\bvirtual\b|\babstract\b"));
            Add(rows, "return.recursive", "return value of a recursive method (cycle: no fact)", "238", "Facts/CrossMethod/CompilationFacts.Requests.cs:373", p => p.Op("call:recursive"));
            Add(rows, "return.library-method", "return value of a library method (Array.IndexOf, no fact but the type's)", "238", "Facts/Engine/FactEvaluator.cs:203", p => p.Op("call:library"));
            Add(rows, "return.contract", "return value with a contract", "847", "Facts/CrossMethod/CompilationFacts.Requests.cs:184", p => p.Text(@"\[return: UnnecessaryGuardGuard\."));
        }

        private static void AddPurePredicates(List<FactSourceRow> rows)
        {
            // 8. a pure predicate (spec 239-240).
            Add(rows, "pure.predicate-repeat", "pure predicate: P(x) tested, later P(x) on the same x", "239", "Facts/Engine/FactAssumer.cs:511-548; Facts/CrossMethod/CompilationFacts.Purity.cs:14", p => p.Op("pure:predicate-call"));
            Add(rows, "pure.predicate-constant", "pure predicate with a constant argument", "239", "Facts/Engine/FactAssumer.cs:527-534", p => p.Op("pure:predicate-constant"));
            Add(rows, "pure.impure-predicate", "predicate that writes a field (not pure: no fact)", "239-240", "Facts/CrossMethod/CompilationFacts.Purity.cs:31-66", p => p.Text(@"static bool \w+\([^)]*\) \{ \w+\+\+;"));
            Add(rows, "pure.instance-predicate", "pure predicate on this", "239", "Facts/Engine/FactAssumer.cs:513-514", p => p.Op("pure:instance-predicate"));
        }

        private static void AddContracts(List<FactSourceRow> rows)
        {
            // 9. contracts (spec 241, 833-859).
            foreach ((string attribute, string spec) in new[] { ("Finite", "835"), ("InRange", "836"), ("NotEmpty", "837"), ("PropagatesNonFinite", "838") })
            {
                foreach (string target in new[] { "parameter", "return", "field", "property" })
                {
                    if (string.Equals(attribute, "PropagatesNonFinite", StringComparison.Ordinal) && !string.Equals(target, "parameter", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    string a = attribute;
                    string t = target;
                    Add(rows, "contract." + attribute + "." + target, "contract " + attribute + " on a " + target, spec + ", 841", "Facts/CrossMethod/Contract.cs:50-94; Facts/CrossMethod/CompilationFacts.Contracts.cs:53-92", p => p.Contract(a, t));
                }
            }

            Add(rows, "contract.Finite.elements", "contract Finite or InRange on an array, span or list (every element)", "835-836, 849-850", "Facts/CrossMethod/Contract.cs:113, :131; Facts/CrossMethod/CompilationFacts.Contracts.cs:32-37; Contracts/ElementProof.cs:1", p => p.Text(@"\[UnnecessaryGuardGuard\.(Finite|InRange\([^)]*\))\] (double|float|int)\[\]|\[UnnecessaryGuardGuard\.(Finite|InRange\([^)]*\))\] (List|IReadOnlyList|Span|ReadOnlySpan)<"));
            Add(rows, "contract.referenced-assembly-marked", "contract from a referenced assembly that carries the Analyzed marker (a fact)", "853-858", "Facts/CrossMethod/CompilationFacts.Contracts.cs:11-29, :94", p => p.Text(@"UggMarkedLib\."));
            Add(rows, "contract.referenced-assembly-unmarked", "contract from a referenced assembly without the marker (ignored)", "853-855", "Facts/CrossMethod/CompilationFacts.Contracts.cs:20-29", p => p.Text(@"UggUnmarkedLib\."));
            Add(rows, "contract.guard-retests", "a guard that re-tests a contract fact", "859", "Facts/CrossMethod/CompilationFacts.Requests.cs:184", p => p.Text(@"\[UnnecessaryGuardGuard\.(Finite|InRange|NotEmpty)"));
        }

        private static void AddRemovals(List<FactSourceRow> rows)
        {
            // Facts removed (spec 245-246).
            Add(rows, "kill.assignment", "removed by an assignment to the value", "245", "Facts/Engine/FactTransfer.cs:76-82", p => p.Op("assign:overwrite"));
            Add(rows, "kill.call-field", "removed for a field or element by a call", "245", "Facts/Engine/FactCalls.cs:14-24; Facts/Engine/FactTransfer.cs:222-233", p => p.Op("kill:call-field"));
            Add(rows, "kill.lock", "removed by lock", "246", "Facts/Engine/FactCalls.cs:22", p => p.Op("kill:lock"));
            Add(rows, "kill.await", "removed by await", "246", "Facts/Engine/FactCalls.cs:21", p => p.Op("kill:await"));
            Add(rows, "kill.volatile", "removed always for volatile fields", "246", "Facts/Engine/FactTransfer.cs:46", p => p.Text(@"\bvolatile\b"));
            Add(rows, "kill.interlocked", "removed always for Interlocked targets", "246", "Facts/Engine/UntrackedScanner.cs:34", p => p.Op("kill:interlocked"));
            Add(rows, "kill.ref-out-argument", "removed by passing as ref or out", "-", "Facts/Engine/FactTransfer.cs:222-229", p => p.Op("arg:ref-out"));
            Add(rows, "kill.lambda-write", "variable written inside a lambda or local function (untracked)", "-", "Facts/Engine/UntrackedScanner.cs:22", p => p.Op("kill:lambda-write"));
            Add(rows, "kill.array-passed", "array passed to a call or aliased (elements untracked)", "-", "Facts/Engine/ArrayTaint.cs:10; Facts/Engine/FactTransfer.cs:288-337", p => p.Op("kill:array-passed"));
            Add(rows, "kill.element-write", "write to one element forgets all elements of the array", "-", "Facts/Engine/FactTransfer.cs:253-262", p => p.Op("kill:element-write"));
            Add(rows, "kill.property-setter", "property setter call removes field facts", "245", "Facts/Engine/FactCalls.cs:19", p => p.Op("kill:property-setter"));
            Add(rows, "kill.ref-local-address", "ref local or address-of (untracked)", "-", "Facts/Engine/UntrackedScanner.cs:25-31", p => p.Op("kill:ref-local"));
            Add(rows, "kill.try-finally", "try / catch / finally (handlers seeded, finally havoced)", "-", "Facts/Engine/MethodFacts.cs:469-500; Facts/Engine/FactTransfer.cs:28-31", p => p.Op("flow:try"));
            Add(rows, "flow.loop-widening", "loop-carried values (widening after 3 visits)", "-", "Facts/Engine/MethodFacts.cs:19-20", p => p.Op("flow:loop-carried"));
            Add(rows, "flow.lambda-local-function", "lambda or local function analysed as its own method", "-", "Facts/Engine/MethodFacts.cs:14", p => p.Op("flow:lambda", "flow:local-function"));
            Add(rows, "flow.array-element-key", "a[i] element facts within one iteration", "212", "Facts/Engine/FactContext.cs:TryGetElementKey; Facts/Engine/TrackedKind.cs:15", p => p.Op("elem:array"));
        }

        private static void AddNullCases(List<FactSourceRow> rows)
        {
            // Null cases that need a source of their own.
            Add(rows, "null.new-array-element-before-write", "NULL CASE 1: an element of new T[n] (T non-null reference) read before write", "231", "Facts/Engine/FactTypes.cs:132-137; Facts/Engine/FactContext.cs:119-130", p => p.Op("null:new-ref-array-element-read"));
            Add(rows, "null.struct-ref-field-default", "NULL CASE 2a: reference field of default(S)", "231", "Facts/CrossMethod/CompilationFacts.Members.cs:164-182", p => p.Op("null:struct-field-default"));
            Add(rows, "null.struct-ref-field-new", "NULL CASE 2b: reference field of new S()", "231", "Facts/CrossMethod/CompilationFacts.Members.cs:164-182", p => p.Op("null:struct-field-new"));
            Add(rows, "null.struct-ref-field-array", "NULL CASE 2c: reference field of an S[] element", "231", "Facts/CrossMethod/CompilationFacts.Members.cs:164-182", p => p.Op("null:struct-field-array"));
            Add(rows, "null.json-property", "NULL CASE 3: a property System.Text.Json leaves null", "231", "Facts/Engine/FactContext.cs:119-130; Facts/CrossMethod/CompilationFacts.Members.cs:138-161", p => p.Op("null:json-property"));
            Add(rows, "null.nullable-annotation", "T? and the non-null declaration disagree (null written into a non-null local through !)", "231-232", "Facts/Engine/FactContext.cs:137-143", p => p.Text(@"null!|default!"));
        }

        private static void AddOutsideNull(List<FactSourceRow> rows)
        {
            Add(rows, "b.callers-new-plus-reflection", "a private method whose source callers pass new and literals, also called through reflection with null", "234-236", "Facts/CrossMethod/CompilationFacts.Parameters.cs:11-39, :85", p => p.Text(@"GetMethod\(""\w+_PN"", System\.Reflection\.BindingFlags\.NonPublic"));
            Add(rows, "b.callers-null", "a private method whose only source caller passes null!", "234-236", "Facts/CrossMethod/CompilationFacts.Parameters.cs:46-61", p => p.Text(@"_PR\(null!\)"));
            Add(rows, "b.field-ctor-uninitialized", "a field set in every constructor, read on an object made without a constructor", "237", "Facts/CrossMethod/CompilationFacts.Members.cs:61-97", p => p.Text(@"GetUninitializedObject"));
        }

        private static void AddClassTwo(List<FactSourceRow> rows)
        {
            // Class 2 (spec 308-310).
            Add(rows, "class2.loop-invariant", "UGG2001 loop-invariant guard", "308", "ClassTwo/LoopInvariantArea.cs:1", p => p.Shape("class2-loop"));
            Add(rows, "class2.same-guard-in-method", "UGG2002 same guard on every path in a method", "309", "ClassTwo/SameGuardInMethod.cs:1", p => p.Shape("class2-same-guard-in-method"));
            Add(rows, "class2.same-guard-across-calls", "UGG2002 same guard across calls", "309", "ClassTwo/SameGuardAcrossCalls.cs:1", p => p.Shape("class2-same-guard-across"));
            Add(rows, "class2.outside-boundary", "UGG2003 guard outside its boundary", "310", "ClassTwo/OutsideBoundary.cs:1", p => p.Shape("class2-boundary"));
        }
    }
}
