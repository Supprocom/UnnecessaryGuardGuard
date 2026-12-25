using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    public sealed class FactEngineTests
    {
        private static readonly long[] OneAndFive = { 1, 5 };

        private static readonly Interval FullInt = Interval.Range(int.MinValue, int.MaxValue);

        [Fact]
        public void DominatingThrowGivesNonNegative()
        {
            var probe = FactProbe.Create("static void M(int x) { Probe(x); if (x < 0) throw new ArgumentException(); Probe(x); }");
            Assert.Equal(FullInt, probe.At(0).Range);
            Assert.Equal(Interval.Range(0, int.MaxValue), probe.At(1).Range);
        }

        [Fact]
        public void NullCheckAndReturnGivesNotNull()
        {
            var probe = FactProbe.Create("static void M(string? s) { Probe(s); if (s == null) return; Probe(s); }");
            Assert.Equal(NullState.Either, probe.At(0).Nullness);
            Assert.Equal(NullState.NotNull, probe.At(1).Nullness);
        }

        [Fact]
        public void IsNullPatternNarrowsBothWays()
        {
            var probe = FactProbe.Create("static void M(string? s) { if (s is null) Probe(s); else Probe(s); if (s is not null) Probe(s); }");
            Assert.Equal(NullState.Null, probe.At(0).Nullness);
            Assert.Equal(NullState.NotNull, probe.At(1).Nullness);
            Assert.Equal(NullState.NotNull, probe.At(2).Nullness);
        }

        [Fact]
        public void IsFiniteNarrowsBothTruths()
        {
            var probe = FactProbe.Create("static void M(double x) { if (double.IsFinite(x)) Probe(x); else Probe(x); }");
            Assert.Equal(FloatClass.Finite, probe.At(0).Floats);
            Assert.Equal(FloatClass.NonFinite, probe.At(1).Floats);
        }

        [Fact]
        public void IsNaNAndIsInfinityNarrow()
        {
            var probe = FactProbe.Create("static void M(float x) { if (float.IsNaN(x)) Probe(x); else if (float.IsInfinity(x)) Probe(x); else Probe(x); }");
            Assert.Equal(FloatClass.NaN, probe.At(0).Floats);
            Assert.Equal(FloatClass.NegativeInfinity.Union(FloatClass.PositiveInfinity), probe.At(1).Floats);
            Assert.Equal(FloatClass.Finite, probe.At(2).Floats);
        }

        [Fact]
        public void FloatComparisonWithConstantRespectsNaN()
        {
            var probe = FactProbe.Create("static void M(double x) { if (x > 0) Probe(x); else Probe(x); }");
            Assert.Equal(FloatClass.Positive.Union(FloatClass.PositiveInfinity), probe.At(0).Floats);
            Assert.Equal(
                FloatClass.Negative.Union(FloatClass.Zero).Union(FloatClass.NegativeInfinity).Union(FloatClass.NaN),
                probe.At(1).Floats);
        }

        [Fact]
        public void HotLoopOperandAndResultChecksAreRedundantForSubtraction()
        {
            var probe = HotLoop("-");
            List<IOperation> parts = GuardParts(probe);
            FactState start = probe.State(0);
            FactState before = Assert.IsType<FactState>(probe.Facts.FactsBefore(parts[0]));
            Assert.False(before.IsBottom);
            Assert.False(start.IsBottom);

            Assert.True(OnlyThisPartCanFire(probe, before, parts, 0).IsBottom);
            Assert.True(OnlyThisPartCanFire(probe, before, parts, 1).IsBottom);
        }

        [Fact]
        public void HotLoopSecondOperandCheckIsNeededForDivision()
        {
            var probe = HotLoop("/");
            List<IOperation> parts = GuardParts(probe);
            FactState before = Assert.IsType<FactState>(probe.Facts.FactsBefore(parts[0]));
            Assert.True(OnlyThisPartCanFire(probe, before, parts, 0).IsBottom);
            Assert.False(OnlyThisPartCanFire(probe, before, parts, 1).IsBottom);
        }

        [Fact]
        public void IntegerOverflowWrapsToTheFullRange()
        {
            var probe = FactProbe.Create("static void M(int x) { int y = x + 1; Probe(y); if (x < 10) { int z = x + 1; Probe(z); } }");
            Assert.Equal(FullInt, probe.At(0).Range);
            Assert.Equal(Interval.Range(int.MinValue + 1, 10), probe.At(1).Range);
        }

        [Fact]
        public void CheckedArithmeticKeepsTheNonOverflowingPart()
        {
            var probe = FactProbe.Create("static void M(int x) { if (x > 0) { int y = checked(x + 1); Probe(y); } }");
            Assert.Equal(Interval.Range(2, int.MaxValue), probe.At(0).Range);
        }

        [Fact]
        public void LoopCounterWidensAndTheEngineTerminates()
        {
            var probe = FactProbe.Create("static void M(int n) { for (int i = 0; i < n; i++) { Probe(i); } Probe(n); }");
            Assert.True(probe.Facts.Converged);
            Assert.Equal(Interval.Range(0, int.MaxValue - 1), probe.At(0).Range);
        }

        [Fact]
        public void NestedLoopCountersKeepTheirLowerBound()
        {
            var probe = FactProbe.Create("static void M(int n, int m) { for (int i = 0; i < n; i++) { Probe(i); for (int j = 0; j < m; j++) { Probe(i); Probe(j); } Probe(i); } Probe(n); }");
            Assert.True(probe.Facts.Converged);
            Assert.Equal(Interval.Range(0, int.MaxValue - 1), probe.At(0).Range);
            Assert.Equal(Interval.Range(0, int.MaxValue - 1), probe.At(1).Range);
            Assert.Equal(Interval.Range(0, int.MaxValue - 1), probe.At(3).Range);
        }

        [Fact]
        public void BooleanLocalsDefinedFromConditionsOnEachOtherTerminate()
        {
            var probe = FactProbe.Create(
                "static void M(int x, int y) { bool a = x < y; bool b = a && x > 0; bool c = b || y > 5; if (a) { Probe(x); } if (c) { Probe(y); } }");
            Assert.True(probe.Facts.Converged);
            Assert.False(probe.IsUnreachable(0));
        }

        /// <summary>
        /// Each boolean comparison of the nest is assumed both ways by its parent; without the per-state truth of each
        /// expression the work doubles with every level (20 levels took minutes), with it the nest is linear.
        /// </summary>
        // It has a time limit on the clock: nothing runs beside it.
        [Fact(Timeout = 60000, DisableParallelization = true)]
        public async Task SixtyNestedBooleanComparisonsAreAnalyzedInLinearWorkAsync()
        {
            string expression = "(x < 0)";
            for (int level = 1; level < 60; level++)
            {
                expression = "(" + expression + " == (x < " + level + "))";
            }

            var probe = await Task.Run(() => FactProbe.Create("static void M(int x) { bool r = " + expression + "; if (r) { Probe(x); } }"), TestContext.Current.CancellationToken).ConfigureAwait(true);
            Assert.True(probe.Facts.Converged);
            Assert.False(probe.IsUnreachable(0));
        }

        [Fact]
        public void LoopWithAnUnknownBoundTerminates()
        {
            var probe = FactProbe.Create("static void M(int n) { int s = 0; while (n > 0) { s += n; n--; } Probe(s); Probe(n); }");
            Assert.True(probe.Facts.Converged);
            Assert.True(probe.At(1).Range.Hi is <= 0);
        }

        [Fact]
        public void FieldFactDiesAfterACallButLocalFactSurvives()
        {
            var probe = FactProbe.Create(
                "int f; static void Other() { }\n"
                + "void M(int local) { if (f < 0) throw new Exception(); if (local < 0) throw new Exception();"
                + " int fBefore = f; int localBefore = local; Other(); int fAfter = f; int localAfter = local;"
                + " Probe(fBefore); Probe(localBefore); Probe(fAfter); Probe(localAfter); }");
            Assert.Equal(Interval.Range(0, int.MaxValue), probe.At(0).Range);
            Assert.Equal(Interval.Range(0, int.MaxValue), probe.At(1).Range);
            Assert.Equal(FullInt, probe.At(2).Range);
            Assert.Equal(Interval.Range(0, int.MaxValue), probe.At(3).Range);
        }

        [Fact]
        public void ReadonlyFieldFactSurvivesACall()
        {
            var probe = FactProbe.Create(
                "readonly int f = 3; static void Other() { }\n"
                + "void M() { if (f < 0) throw new Exception(); Other(); int after = f; Probe(after); }");
            Assert.Equal(Interval.Range(0, int.MaxValue), probe.At(0).Range);
        }

        [Fact]
        public void VolatileFieldIsNeverTracked()
        {
            var probe = FactProbe.Create("volatile int v; void M() { if (v < 0) throw new Exception(); Probe(v); }");
            Assert.Equal(FullInt, probe.At(0).Range);
        }

        [Fact]
        public void InterlockedTargetIsNeverTracked()
        {
            var probe = FactProbe.Create("static void M() { int x = 0; Interlocked.Increment(ref x); Probe(x); }");
            Assert.Equal(FullInt, probe.At(0).Range);
        }

        [Fact]
        public void ConditionalExpressionJoinsBothArms()
        {
            var probe = FactProbe.Create("static void M(bool c) { int y = c ? 1 : 5; Probe(y); }");
            ValueFact fact = probe.At(0);
            Assert.Equal(Interval.Range(1, 5), fact.Range);
            Assert.Equal(OneAndFive, fact.Set.Values);
        }

        [Fact]
        public void BranchJoinKeepsTheHullOfBothAssignments()
        {
            var probe = FactProbe.Create("static void M(bool c) { int y; if (c) y = 1; else y = 9; Probe(y); }");
            Assert.Equal(Interval.Range(1, 9), probe.At(0).Range);
        }

        [Fact]
        public void ReferenceParameterCarriesNoDeclaredNullFact()
        {
            const string source = "public static void M(string s) { Probe(s); }";
            Assert.Equal(NullState.Either, FactProbe.Create(source, isPackable: true).At(0).Nullness);
            Assert.Equal(NullState.Either, FactProbe.Create(source, isPackable: false).At(0).Nullness);
            Assert.Equal(NullState.Either, FactProbe.Create("static void M(string s) { Probe(s); }", isPackable: true).At(0).Nullness);
        }

        [Fact]
        public void DifferenceConstraintProvesTheOrdering()
        {
            var guarded = FactProbe.Create("static void M(int a, int b) { if (b < a) throw new Exception(); bool t = a <= b; Probe(t); }");
            Assert.Equal(Interval.Point(1), guarded.At(0).Range);

            var open = FactProbe.Create("static void M(int a, int b) { bool t = a <= b; Probe(t); }");
            Assert.Equal(Interval.Range(0, 1), open.At(0).Range);
        }

        [Fact]
        public void ContradictoryConditionMakesTheCodeUnreachable()
        {
            var probe = FactProbe.Create("static void M(int x) { if (x > 5) { if (x < 3) Probe(x); Probe(x); } }");
            Assert.True(probe.IsUnreachable(0));
            Assert.False(probe.IsUnreachable(1));
        }

        [Fact]
        public void OutArgumentAndDeconstructionForgetTheValue()
        {
            var probe = FactProbe.Create(
                "static void Fill(out int v) { v = -5; }\n"
                + "static void M(int x, int y) { if (x < 0) throw new Exception(); Probe(x); Fill(out x); Probe(x);"
                + " if (y < 0) throw new Exception(); (y, x) = (1, 2); Probe(y); }");
            Assert.Equal(Interval.Range(0, int.MaxValue), probe.At(0).Range);
            Assert.Equal(FullInt, probe.At(1).Range);
            Assert.Equal(FullInt, probe.At(2).Range);
        }

        [Fact]
        public void CompoundAssignmentAndIncrementAreComputed()
        {
            var probe = FactProbe.Create("static void M() { int i = 0; i += 5; i++; Probe(i); }");
            Assert.Equal(Interval.Point(6), probe.At(0).Range);
        }

        [Fact]
        public void MathFunctionsUseTheFloatTable()
        {
            var probe = FactProbe.Create("static void M(double x) { double s = Math.Abs(x); Probe(s); if (x > 0) { Probe(Math.Sqrt(x)); } }");
            Assert.Equal(
                FloatClass.NaN.Union(FloatClass.Zero).Union(FloatClass.Positive).Union(FloatClass.PositiveInfinity),
                probe.At(0).Floats);
            Assert.Equal(FloatClass.Positive.Union(FloatClass.PositiveInfinity), probe.At(1).Floats);
        }

        [Fact]
        public void ConversionsFollowTheTypes()
        {
            var probe = FactProbe.Create(
                "static void M(int i, double d) { double a = i; Probe(a); Probe((int)d); long l = i; Probe(l); Probe((byte)i); }");
            Assert.Equal(FloatClass.Finite, probe.At(0).Floats);
            Assert.Equal(FullInt, probe.At(1).Range);
            Assert.Equal(FullInt, probe.At(2).Range);
            Assert.Equal(Interval.Range(0, 255), probe.At(3).Range);
        }

        [Fact]
        public void ArrayLengthIsTrackedFromCreationAndComparison()
        {
            var created = FactProbe.Create("static void M() { int[] a = new int[5]; Probe(a.Length); Probe(a); }");
            Assert.Equal(Interval.Point(5), created.At(0).Range);
            Assert.Equal(NullState.NotNull, created.At(1).Nullness);

            var compared = FactProbe.Create("static void M(int[] a) { if (a.Length == 0) return; Probe(a.Length); }");
            Assert.Equal(Interval.Range(1, int.MaxValue), compared.At(0).Range);
        }

        [Fact]
        public void StringIsNullOrEmptyNarrows()
        {
            var probe = FactProbe.Create("static void M(string? s) { if (string.IsNullOrEmpty(s)) return; Probe(s); Probe(s.Length); }");
            Assert.Equal(NullState.NotNull, probe.At(0).Nullness);
            Assert.Equal(Interval.Range(1, int.MaxValue), probe.At(1).Range);
        }

        [Fact]
        public void EqualityWithConstantsNarrowsTheSmallSet()
        {
            var probe = FactProbe.Create("static void M(int x) { if (x == 3) Probe(x); if (x != 3) Probe(x); }");
            Assert.Equal(Interval.Point(3), probe.At(0).Range);
            Assert.Equal(FullInt, probe.At(1).Range);
        }

        [Fact]
        public void SwitchCaseNarrowsTheDiscriminator()
        {
            var probe = FactProbe.Create(
                "static void M(int op) { switch (op) { case 2: Probe(op); break; case 3: Probe(op); break; default: Probe(op); break; } }");
            Assert.Equal(Interval.Point(2), probe.At(0).Range);
            Assert.Equal(Interval.Point(3), probe.At(1).Range);
            Assert.False(probe.IsUnreachable(2));
        }

        [Fact]
        public void ElementFactDiesWhenAnElementOfTheSameArrayIsWritten()
        {
            var probe = FactProbe.Create(
                "static void M(float[] a, int i, int j) { if (a[i] < 0) throw new Exception();"
                + " float before = a[i]; a[j] = 1f; float after = a[i]; Probe(before); Probe(after); }");
            Assert.False(probe.At(0).Floats.Contains(FloatClass.Negative));
            Assert.True(probe.At(1).Floats.Contains(FloatClass.Negative));
        }

        [Fact]
        public void ElementFactDiesWhenTheIndexIsWritten()
        {
            var probe = FactProbe.Create(
                "static void M(float[] a, int i) { if (a[i] < 0) throw new Exception();"
                + " float before = a[i]; i++; float after = a[i]; Probe(before); Probe(after); }");
            Assert.False(probe.At(0).Floats.Contains(FloatClass.Negative));
            Assert.True(probe.At(1).Floats.Contains(FloatClass.Negative));
        }

        [Fact]
        public void ElementFactSurvivesAWriteToAnotherArrayAndDiesAtACall()
        {
            var other = FactProbe.Create(
                "static void M(float[] a, float[] b, int i) { if (a[i] < 0) throw new Exception();"
                + " b[i] = 1f; float after = a[i]; Probe(after); }");
            Assert.False(other.At(0).Floats.Contains(FloatClass.Negative));

            var call = FactProbe.Create(
                "static void Other() { }\n"
                + "static void M(float[] a, int i) { if (a[i] < 0) throw new Exception();"
                + " Other(); float after = a[i]; Probe(after); }");
            Assert.True(call.At(0).Floats.Contains(FloatClass.Negative));
        }

        [Fact]
        public void VariableWrittenInALambdaIsNeverTracked()
        {
            var probe = FactProbe.Create(
                "static void M() { int x = 0; Action f = () => { x = 5; }; f(); Probe(x); }");
            Assert.Equal(FullInt, probe.At(0).Range);
        }

        [Fact]
        public void LambdaBodyIsAnalysedAsAMethodOfItsOwn()
        {
            var probe = FactProbe.CreateForNested(
                "static void M() { int outer = 1; Func<int, int> f = p => { if (p < 0) throw new Exception(); Probe(p); Probe(outer); return p; }; }");
            Assert.Equal(Interval.Range(0, int.MaxValue), probe.At(0).Range);
            Assert.Equal(FullInt, probe.At(1).Range);
        }

        [Fact]
        public void LocalFunctionBodyIsAnalysedAsAMethodOfItsOwn()
        {
            var probe = FactProbe.CreateForNested(
                "static void M() { int Local(int p) { if (p > 7) { Probe(p); } return p; } Local(1); }");
            Assert.Equal(Interval.Range(8, int.MaxValue), probe.At(0).Range);
        }

        [Fact]
        public void CatchBlockStartsWithDeclarationsOnly()
        {
            var probe = FactProbe.Create(
                "static void Other() { }\n"
                + "static void M() { int x = 5; try { x = 6; Other(); } catch (Exception) { Probe(x); } Probe(x); }");
            Assert.Equal(FullInt, probe.At(0).Range);
            Assert.True(probe.At(0).Range.Contains(5));
            Assert.True(probe.At(0).Range.Contains(6));
        }

        [Fact]
        public void FinallyBlockWritesAreForgottenAfterTheTry()
        {
            var probe = FactProbe.Create(
                "static void M() { int x = 5; try { x = 6; } finally { x = 9; } Probe(x); }");
            Assert.True(probe.At(0).Range.Contains(9));
        }

        private static FactProbe HotLoop(string op)
        {
            return FactProbe.Create(
                "static void M(float[] a, float[] b, float[] result, int i)\n{\n"
                + "    int valid = 1;\n"
                + "    float value = a[i] " + op + " b[i];\n"
                + "    result[i] = value;\n"
                + "    if (!float.IsFinite(a[i]) || !float.IsFinite(b[i]) || !float.IsFinite(value)) valid = 0;\n"
                + "    Probe(valid);\n}");
        }

        private static List<IOperation> GuardParts(FactProbe probe)
        {
            IConditionalOperation guard = probe.Root.DescendantsAndSelf().OfType<IConditionalOperation>().First();
            var parts = new List<IOperation>();
            Flatten(guard.Condition, parts);
            return parts;
        }

        private static void Flatten(IOperation condition, List<IOperation> parts)
        {
            if (condition is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } or)
            {
                Flatten(or.LeftOperand, parts);
                Flatten(or.RightOperand, parts);
            }
            else
            {
                parts.Add(condition);
            }
        }

        // The proof procedure of spec section 3 for part number `index`: the part is true, every other part is false.
        private static FactState OnlyThisPartCanFire(FactProbe probe, FactState start, List<IOperation> parts, int index)
        {
            FactState state = start;
            for (int i = 0; i < parts.Count; i++)
            {
                state = probe.Facts.Assume(state, parts[i], truth: i == index);
            }

            return state;
        }
    }
}
