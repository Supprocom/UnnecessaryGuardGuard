using System;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CrossMethod
{
    public sealed class CrossMethodFactTests
    {
        private static readonly Interval FullInt = Interval.Range(int.MinValue, int.MaxValue);

        // What the cross-method facts say alone when they know nothing; the engine meets it with the declared range.
        private static readonly Interval Unknown = Interval.Top;

        // Fact 5: parameters.

        [Fact]
        public void ParameterTakesTheArgumentOfItsOnlyCaller()
        {
            var probe = CrossProbe.Create("static void Callee(int x) { Probe(x); } static void Caller() { Callee(5); }");
            Assert.Equal(Interval.Point(5), probe.Parameter("Callee").Range);
            Assert.Equal(Interval.Point(5), probe.At("Callee", 0).Range);
        }

        [Fact]
        public void ParameterJoinsTheArgumentsOfSeveralCallers()
        {
            var probe = CrossProbe.Create("static void Callee(int x) { } static void A() { Callee(3); } static void B(int y) { if (y > 0) Callee(7); } static void D() { Callee(5); }");
            Assert.Equal(Interval.Range(3, 7), probe.Parameter("Callee").Range);
        }

        [Fact]
        public void ParameterJoinsAFactFromTheCallersOwnTests()
        {
            var probe = CrossProbe.Create("static void Callee(int x) { } static void A(int y) { if (y < 0) return; Callee(y); } static void B(int z) { if (z < 10) return; Callee(z); }");
            Assert.Equal(Interval.Range(0, int.MaxValue), probe.Parameter("Callee").Range);
        }

        [Fact]
        public void OneUnknownArgumentMakesTheParameterUnknown()
        {
            var probe = CrossProbe.Create("static void Callee(int x) { } static void A() { Callee(3); } static void B(int y) { Callee(y); }");
            Assert.Equal(FullInt, probe.Parameter("Callee").Range);
        }

        [Fact]
        public void MethodWithNoCallSiteHasNoFact()
        {
            var probe = CrossProbe.Create("static void Callee(int x) { }");
            Assert.Equal(Unknown, probe.Parameter("Callee").Range);
        }

        [Fact]
        public void NamedAndOptionalArgumentsAreMatchedToTheirParameters()
        {
            var probe = CrossProbe.Create("static void Callee(int a, int b = 9) { } static void A() { Callee(b: 4, a: 1); Callee(2); }");
            Assert.Equal(Interval.Range(1, 2), probe.Parameter("Callee", 0).Range);
            Assert.Equal(Interval.Range(4, 9), probe.Parameter("Callee", 1).Range);
        }

        [Fact]
        public void PublicMethodGetsNoCallerFactsWhileInternalDoes()
        {
            const string Members = "public static void Callee(int x) { } internal static void InternalCallee(int x) { } static void Caller() { Callee(5); InternalCallee(5); }";
            Assert.Equal(Unknown, CrossProbe.Create(Members, isPackable: true).Parameter("Callee").Range);
            Assert.Equal(Unknown, CrossProbe.Create(Members, isPackable: false).Parameter("Callee").Range);
            Assert.Equal(Interval.Point(5), CrossProbe.Create(Members, isPackable: false).Parameter("InternalCallee").Range);
        }

        [Fact]
        public void PrivateMethodOfAPackableProjectGetsCallerFacts()
        {
            var probe = CrossProbe.Create("static void Callee(int x) { } static void Caller() { Callee(5); }", isPackable: true);
            Assert.Equal(Interval.Point(5), probe.Parameter("Callee").Range);
        }

        [Fact]
        public void OverrideGetsNoCallerFacts()
        {
            var probe = CrossProbe.Create(
                "public class B { public virtual void M(int x) { } } public class D : B { public override void M(int x) { } } static void Caller() { new D().M(5); }");
            var derived = probe.Compilation.GetTypeByMetadataName("C+D")!;
            var method = (Microsoft.CodeAnalysis.IMethodSymbol)derived.GetMembers("M")[0];
            Assert.Equal(Unknown, probe.Facts.FactOf(method.Parameters[0]).Range);
        }

        [Fact]
        public void InterfaceImplementationGetsNoCallerFacts()
        {
            var probe = CrossProbe.Create("interface IFoo { void Run(int x); } class Foo : IFoo { public void Run(int x) { } } static void Caller() { new Foo().Run(5); }");
            var foo = probe.Compilation.GetTypeByMetadataName("C+Foo")!;
            var method = (Microsoft.CodeAnalysis.IMethodSymbol)foo.GetMembers("Run")[0];
            Assert.Equal(Unknown, probe.Facts.FactOf(method.Parameters[0]).Range);
        }

        [Fact]
        public void MethodConvertedToADelegateGetsNoCallerFacts()
        {
            var probe = CrossProbe.Create("static void Callee(int x) { } static void Caller() { Callee(5); Action<int> a = Callee; a(900); }");
            Assert.Equal(Unknown, probe.Parameter("Callee").Range);
        }

        [Fact]
        public void ExternMethodGetsNoCallerFacts()
        {
            var probe = CrossProbe.Create("[System.Runtime.InteropServices.DllImport(\"x\")] static extern void Callee(int x); static void Caller() { Callee(5); }");
            Assert.Equal(Unknown, probe.Parameter("Callee").Range);
        }

        [Fact]
        public void ConstructorParameterTakesTheArgumentsOfItsCalls()
        {
            var probe = CrossProbe.Create("class K { public K(int n) { } } static void A() { new K(2); new K(8); }");
            var constructor = (Microsoft.CodeAnalysis.IMethodSymbol)probe.Compilation.GetTypeByMetadataName("C+K")!.GetMembers(".ctor")[0];
            Assert.Equal(Interval.Range(2, 8), probe.Facts.FactOf(constructor.Parameters[0]).Range);
        }

        // Fact 6: readonly fields and write-once properties.

        [Fact]
        public void ReadonlyFieldJoinsWhatEveryConstructorLeaves()
        {
            var probe = CrossProbe.Create("readonly int _n; public C() { _n = 1; } public C(bool b) { _n = 5; } int M() { Probe(_n); return 0; }");
            Assert.Equal(Interval.Range(1, 5), probe.Facts.FactOf(probe.Field("_n")).Range);
            Assert.Equal(Interval.Range(1, 5), probe.At("M", 0).Range);
        }

        [Fact]
        public void ReadonlyFieldNotWrittenByAConstructorKeepsItsInitializer()
        {
            var probe = CrossProbe.Create("readonly int _n = 7; public C() { } public C(bool b) { }");
            Assert.Equal(Interval.Point(7), probe.Facts.FactOf(probe.Field("_n")).Range);
        }

        [Fact]
        public void ReadonlyFieldNeverWrittenIsItsDefaultWhenNoRouteReachesIt()
        {
            var probe = CrossProbe.Create("readonly int _n; readonly string? _s; public C() { }");
            Assert.Equal(Interval.Point(0), probe.Facts.FactOf(probe.Field("_n")).Range);
            Assert.Equal(NullState.Null, probe.Facts.FactOf(probe.Field("_s")).Nullness);
        }

        [Fact]
        public void ReadonlyFieldNeverWrittenCanHoldAValueWhenReflectionWritesIt()
        {
            var probe = CrossProbe.Create(
                "readonly int _n; readonly string? _s; public C() { } "
                + "static void Poke(C c) { typeof(C).GetField(\"_s\", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.SetValue(c, \"x\"); }");
            Assert.Equal(Interval.Point(0), probe.Facts.FactOf(probe.Field("_n")).Range);
            Assert.Equal(NullState.Either, probe.Facts.FactOf(probe.Field("_s")).Nullness);
        }

        [Fact]
        public void ConstructorChainingToThisTakesTheChainedResult()
        {
            var probe = CrossProbe.Create("readonly int _n; private C(int k) { _n = 10; } public C() : this(1) { }");
            Assert.Equal(Interval.Point(10), probe.Facts.FactOf(probe.Field("_n")).Range);
        }

        [Fact]
        public void ConstructorWithAConditionalWriteJoinsItsExits()
        {
            var probe = CrossProbe.Create("readonly int _n; public C(bool b) { if (b) { _n = 3; return; } _n = 4; }");
            Assert.Equal(Interval.Range(3, 4), probe.Facts.FactOf(probe.Field("_n")).Range);
        }

        [Fact]
        public void ReadonlyFieldFromAConstructorParameterUsesTheCallers()
        {
            var probe = CrossProbe.Create("readonly int _n; C(int a) { _n = a; } static void Make() { new C(6); new C(2); }");
            Assert.Equal(Interval.Range(2, 6), probe.Facts.FactOf(probe.Field("_n")).Range);
        }

        [Fact]
        public void MutableFieldHasNoFact()
        {
            var probe = CrossProbe.Create("int _n; public C() { _n = 1; }");
            Assert.Equal(Unknown, probe.Facts.FactOf(probe.Field("_n")).Range);
        }

        [Fact]
        public void GetOnlyAutoPropertyJoinsWhatEveryConstructorLeaves()
        {
            var probe = CrossProbe.Create("public int P { get; } public C() { P = 2; } public C(bool b) { P = 9; } int M() { Probe(P); return 0; } static int N(C other) { Probe(other.P); return 0; }");
            Assert.Equal(Interval.Range(2, 9), probe.Facts.FactOf(probe.Property("P")).Range);
            Assert.Equal(Interval.Range(2, 9), probe.At("M", 0).Range);
            Assert.Equal(Interval.Range(2, 9), probe.At("N", 0).Range);
        }

        [Fact]
        public void InitOnlyPropertyUsesConstructorsWhenNothingElseWritesIt()
        {
            var probe = CrossProbe.Create("int P { get; init; } public C() { P = 4; }");
            Assert.Equal(Interval.Point(4), probe.Facts.FactOf(probe.Property("P")).Range);
        }

        [Fact]
        public void InitOnlyPropertySetByAnObjectInitializerHasNoFact()
        {
            var probe = CrossProbe.Create("int P { get; init; } public C() { P = 4; } static C Make() => new C { P = 99 };");
            Assert.Equal(Unknown, probe.Facts.FactOf(probe.Property("P")).Range);
        }

        [Fact]
        public void PublicInitOnlyPropertyHasNoFactWhileInternalDoes()
        {
            const string Members = "public int P { get; init; } internal int Q { get; init; } public C() { P = 4; Q = 4; }";
            var packable = CrossProbe.Create(Members, isPackable: true);
            Assert.Equal(Unknown, packable.Facts.FactOf(packable.Property("P")).Range);
            var probe = CrossProbe.Create(Members, isPackable: false);
            Assert.Equal(Unknown, probe.Facts.FactOf(probe.Property("P")).Range);
            Assert.Equal(Interval.Point(4), probe.Facts.FactOf(probe.Property("Q")).Range);
        }

        // Fact 7: return values.

        [Fact]
        public void ReturnFactJoinsEveryReturn()
        {
            var probe = CrossProbe.Create("static int F(int x) { if (x > 0) return 1; return 2; } static void M(int a) { Probe(F(a)); }");
            Assert.Equal(Interval.Range(1, 2), probe.At("M", 0).Range);
        }

        [Fact]
        public void ReturnFactOfAnExpressionBody()
        {
            var probe = CrossProbe.Create("static string? F() => \"abc\"; static void M() { Probe(F()); }");
            Assert.Equal(NullState.NotNull, probe.At("M", 0).Nullness);
            Assert.Equal(Interval.Point(3), probe.At("M", 0).Length);
        }

        [Fact]
        public void ReturnFactSkipsUnreachableReturns()
        {
            var probe = CrossProbe.Create("static int F(int x) { if (x > 0) { if (x < 0) return 100; return 1; } return 2; } static void M(int a) { Probe(F(a)); }");
            Assert.Equal(Interval.Range(1, 2), probe.At("M", 0).Range);
        }

        [Fact]
        public void VirtualMethodHasNoReturnFact()
        {
            var probe = CrossProbe.Create("public virtual int F() => 1; static void M(C c) { Probe(c.F()); }");
            Assert.Equal(FullInt, probe.At("M", 0).Range);
        }

        [Fact]
        public void InterfaceMethodHasNoReturnFact()
        {
            var probe = CrossProbe.Create("interface IFoo { int Get(); } class Foo : IFoo { public int Get() => 1; } static void M(IFoo f) { Probe(f.Get()); }");
            Assert.Equal(FullInt, probe.At("M", 0).Range);
        }

        [Fact]
        public void IteratorHasNoReturnFact()
        {
            var probe = CrossProbe.Create("static IEnumerable<int> F() { yield return 1; } static void M() { Probe(F()); }");
            Assert.Equal(NullState.Either, probe.At("M", 0).Nullness);
        }

        // Recursion, depth and the time cap.

        [Fact]
        public void RecursionThatEndsWithinTheDepthIsRead()
        {
            var probe = CrossProbe.Create("static int R(int n) { if (n <= 0) return 1; return R(n - 1); } static void M() { Probe(R(3)); }");
            Assert.Equal(Interval.Point(1), probe.At("M", 0).Range);
        }

        [Fact]
        public void MutualRecursionThatEndsWithinTheDepthIsRead()
        {
            var probe = CrossProbe.Create("static int A(int n) => n > 0 ? B(n) : 1; static int B(int n) => A(n - 1); static void M() { Probe(A(3)); }");
            Assert.Equal(Interval.Point(1), probe.At("M", 0).Range);
        }

        [Fact]
        public void RecursionDeeperThanTheSettingGivesNoKnowledge()
        {
            var probe = CrossProbe.Create("static int R(int n) { if (n <= 0) return 1; return R(n - 1); } static void M() { Probe(R(100)); }");
            Assert.Equal(FullInt, probe.At("M", 0).Range);
        }

        // What the recursive call returns is changed on the way out: the answer is unknown or holds the value the program gets.
        [Theory]
        [InlineData("static int R(int n) { if (n <= 0) return 1; return R(n - 1) + 1; }", 4)]
        [InlineData("static int R(int n) { if (n <= 0) return 1; return -R(n - 1); }", -1)]
        [InlineData("static int R(int n) => n > 0 ? B(n) : 1; static int B(int n) => R(n - 1) + 1;", 4)]
        [InlineData("static int R(int n) { if (n <= 0) return 1; int result = R(n - 1); result++; return result; }", 4)]
        public void AChangedRecursiveResultIsNeverReadAsTheBaseValue(string members, int value)
        {
            var probe = CrossProbe.Create(members + " static void M() { Probe(R(3)); }");
            var range = probe.At("M", 0).Range;
            Assert.True(range.Equals(FullInt) || range.Equals(Interval.Point(value)), range.ToString());
        }

        [Fact]
        public void RecursionInTheArgumentsGivesNoKnowledge()
        {
            var probe = CrossProbe.Create("static void R(int n) { Probe(n); if (n > 0) R(n - 1); } static void Start() { R(5); }");
            Assert.Equal(FullInt, probe.At("R", 0).Range);
        }

        [Fact]
        public void ShortChainOfReturnsIsKnown()
        {
            var probe = CrossProbe.Create("static int A() => B(); static int B() => C1(); static int C1() => 3; static void M() { Probe(A()); }");
            Assert.Equal(Interval.Point(3), probe.At("M", 0).Range);
        }

        [Fact]
        public void ChainDeeperThanEightGivesNoKnowledge()
        {
            var probe = CrossProbe.Create(
                "static int F0() => F1(); static int F1() => F2(); static int F2() => F3(); static int F3() => F4(); static int F4() => F5(); static int F5() => F6(); static int F6() => F7(); static int F7() => F8(); static int F8() => F9(); static int F9() => 3; static void M() { Probe(F0()); }");
            Assert.Equal(FullInt, probe.At("M", 0).Range);
            Assert.Equal(Interval.Point(3), probe.Facts.FactOf(probe.Method("F9")).Range);
        }

        [Fact]
        public void AfterTheStepBudgetEveryAnswerIsTop()
        {
            const string Members = "static void Callee(int x) { } static void Caller() { Callee(5); }";
            Assert.Equal(Interval.Point(5), CrossProbe.Create(Members).Parameter("Callee").Range);
            var capped = CrossProbe.Create(Members, stepBudget: 0);
            Assert.Equal(Unknown, capped.Parameter("Callee").Range);
        }

        [Fact]
        public void TheDefaultBudgetAndDepthAreTheShippedValues()
        {
            Assert.Equal(20000, UnnecessaryGuardGuard.Analysis.AnalysisLimits.Defaults.CrossMethodSteps);
            Assert.Equal(8, UnnecessaryGuardGuard.Analysis.AnalysisLimits.Defaults.CrossMethodDepth);
        }

        // Fact 8: pure predicates.

        [Fact]
        public void PureTestThatThrowsMakesALaterRetestKnownTrue()
        {
            var probe = CrossProbe.Create(
                "static bool Ok(int x) => x > 0 && x < 100; static void M(int x) { if (!Ok(x)) throw new ArgumentException(); Probe(Ok(x)); }");
            Assert.Equal(Interval.Point(1), probe.At("M", 0).Range);
        }

        [Fact]
        public void AFailedPureTestMakesTheRetestKnownFalse()
        {
            var probe = CrossProbe.Create(
                "static bool Ok(int x) => x > 0; static void M(int x) { if (Ok(x)) return; Probe(Ok(x)); }");
            Assert.Equal(Interval.Point(0), probe.At("M", 0).Range);
        }

        [Fact]
        public void PureTestThatReturnsMakesALaterRetestKnownTrue()
        {
            var probe = CrossProbe.Create(
                "static bool Ok(double x) => double.IsFinite(Math.Sqrt(x)); static void M(double x) { if (!Ok(x)) return; Probe(Ok(x)); }");
            Assert.Equal(Interval.Point(1), probe.At("M", 0).Range);
        }

        [Fact]
        public void PureCallsAndLocalsAreAllowedInAPureMethod()
        {
            var probe = CrossProbe.Create(
                "static bool Inner(int x) => x != 0; static bool Ok(int x) { int y = x * 2; y++; return Inner(y) && Math.Abs(y) > 3; } static void M(int x) { if (!Ok(x)) throw new ArgumentException(); Probe(Ok(x)); }");
            Assert.Equal(Interval.Point(1), probe.At("M", 0).Range);
        }

        [Fact]
        public void ImpurePredicateIsNotKnown()
        {
            var probe = CrossProbe.Create(
                "static int _calls; static bool Bad(int x) { _calls++; return x > 0; } static void M(int x) { if (!Bad(x)) throw new ArgumentException(); Probe(Bad(x)); }");
            Assert.Equal(Interval.Range(0, 1), probe.At("M", 0).Range);
        }

        [Fact]
        public void PredicateThatReadsMutableStateIsNotPure()
        {
            var probe = CrossProbe.Create(
                "static int _limit = 5; static bool Under(int x) => x < _limit; static void M(int x) { if (!Under(x)) throw new ArgumentException(); Probe(Under(x)); }");
            Assert.Equal(Interval.Range(0, 1), probe.At("M", 0).Range);
        }

        [Fact]
        public void PredicateThatCallsAnImpureMethodIsNotPure()
        {
            var probe = CrossProbe.Create(
                "static int _calls; static void Count() { _calls++; } static bool Bad(int x) { Count(); return x > 0; } static void M(int x) { if (!Bad(x)) throw new ArgumentException(); Probe(Bad(x)); }");
            Assert.Equal(Interval.Range(0, 1), probe.At("M", 0).Range);
        }

        [Fact]
        public void WritingTheArgumentForgetsThePredicate()
        {
            var probe = CrossProbe.Create(
                "static bool Ok(int x) => x > 0; static void M(int x) { if (!Ok(x)) throw new ArgumentException(); x = Math.Abs(x) - 5; Probe(Ok(x)); }");
            Assert.Equal(Interval.Range(0, 1), probe.At("M", 0).Range);
        }

        [Fact]
        public void ADifferentArgumentIsADifferentPredicate()
        {
            var probe = CrossProbe.Create(
                "static bool Ok(int x) => x > 0; static void M(int x, int y) { if (!Ok(x)) throw new ArgumentException(); Probe(Ok(y)); }");
            Assert.Equal(Interval.Range(0, 1), probe.At("M", 0).Range);
        }

        [Fact]
        public void PredicateKnownOnOnePathOnlyIsNotKnownAfterTheJoin()
        {
            var probe = CrossProbe.Create(
                "static bool Ok(int x) => x > 0; static void M(int x, bool b) { if (b) { if (!Ok(x)) throw new ArgumentException(); } Probe(Ok(x)); }");
            Assert.Equal(Interval.Range(0, 1), probe.At("M", 0).Range);
        }

        [Fact]
        public void PredicateOfAMutableFieldIsForgottenAtACall()
        {
            var probe = CrossProbe.Create(
                "int _v; static bool Ok(int x) => x > 0; static void Other() { } void M() { if (!Ok(_v)) throw new ArgumentException(); Other(); Probe(Ok(_v)); }");
            Assert.Equal(Interval.Range(0, 1), probe.At("M", 0).Range);
        }
    }
}
