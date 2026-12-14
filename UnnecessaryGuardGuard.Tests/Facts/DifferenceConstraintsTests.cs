using UnnecessaryGuardGuard.Facts;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Facts
{
    public sealed class DifferenceConstraintsTests
    {
        private const int X = 1;
        private const int Y = 2;
        private const int Z = 3;

        [Fact]
        public void EmptyStoreIsFeasible()
        {
            var store = new DifferenceConstraints();
            Assert.False(store.IsInfeasible);
            Assert.False(store.HasDroppedConstraints);
        }

        [Fact]
        public void TwoStepNegativeCycleIsInfeasible()
        {
            var store = new DifferenceConstraints();
            Assert.True(store.Add(X, Y, -1));
            Assert.True(store.Add(Y, X, -1));
            Assert.True(store.IsInfeasible);
        }

        [Fact]
        public void ThreeStepNegativeCycleIsInfeasible()
        {
            var store = new DifferenceConstraints();
            store.Add(X, Y, -1);
            store.Add(Y, Z, -1);
            store.Add(Z, X, 1);
            Assert.True(store.IsInfeasible);
        }

        [Fact]
        public void SatisfiableSetsStayFeasible()
        {
            var tight = new DifferenceConstraints();
            tight.Add(X, Y, 1);
            tight.Add(Y, X, 1);
            Assert.False(tight.IsInfeasible);

            var zeroCycle = new DifferenceConstraints();
            zeroCycle.Add(X, Y, -1);
            zeroCycle.Add(Y, X, 1);
            Assert.False(zeroCycle.IsInfeasible);

            var chain = new DifferenceConstraints();
            chain.Add(X, Y, -1);
            chain.Add(Y, Z, -1);
            Assert.False(chain.IsInfeasible);
        }

        [Fact]
        public void SelfConstraintIsInfeasibleOnlyWhenNegative()
        {
            var negative = new DifferenceConstraints();
            negative.Add(X, X, -1);
            Assert.True(negative.IsInfeasible);

            var zero = new DifferenceConstraints();
            zero.Add(X, X, 0);
            Assert.False(zero.IsInfeasible);
        }

        [Fact]
        public void ContradictingSingleVariableBoundsAreInfeasible()
        {
            var contradiction = new DifferenceConstraints();
            contradiction.AddUpperBound(X, 5);
            contradiction.AddLowerBound(X, 7);
            Assert.True(contradiction.IsInfeasible);

            var touching = new DifferenceConstraints();
            touching.AddUpperBound(X, 5);
            touching.AddLowerBound(X, 5);
            Assert.False(touching.IsInfeasible);
        }

        [Fact]
        public void BoundOnAPairContradictsSingleVariableBounds()
        {
            // x <= 3, y >= 10 and x >= y - 0 cannot all hold: y - x <= 0 with y >= 10 forces x >= 10.
            var store = new DifferenceConstraints();
            store.AddUpperBound(X, 3);
            store.AddLowerBound(Y, 10);
            store.Add(Y, X, 0);
            Assert.True(store.IsInfeasible);
        }

        [Fact]
        public void ClosureDerivesTransitiveBounds()
        {
            var store = new DifferenceConstraints();
            store.Add(X, Y, 1);
            store.Add(Y, Z, 2);
            Assert.Equal(3, store.GetBound(X, Z));
            Assert.Null(store.GetBound(Z, X));
            Assert.Null(store.GetBound(X, 99));
            Assert.Equal(1, store.GetBound(X, Y));
        }

        [Fact]
        public void TighterConstraintReplacesALooserOne()
        {
            var store = new DifferenceConstraints();
            store.Add(X, Y, 5);
            store.Add(X, Y, 2);
            store.Add(X, Y, 9);
            Assert.Equal(2, store.GetBound(X, Y));
        }

        [Fact]
        public void BeyondThirtyTwoVariablesConstraintsAreDroppedAndTheStoreStaysSound()
        {
            var store = new DifferenceConstraints();
            for (int id = 1; id <= UnnecessaryGuardGuard.Analysis.AnalysisLimits.Defaults.DifferenceVariables; id++)
            {
                Assert.True(store.Add(id, id + 1, 1) || id == UnnecessaryGuardGuard.Analysis.AnalysisLimits.Defaults.DifferenceVariables);
            }

            Assert.True(store.HasDroppedConstraints);
            Assert.True(store.VariableCount <= UnnecessaryGuardGuard.Analysis.AnalysisLimits.Defaults.DifferenceVariables);
            Assert.False(store.IsInfeasible);
            Assert.Equal(1, store.GetBound(1, 2));
        }

        [Fact]
        public void DroppedConstraintCannotCreateAFalseInfeasibility()
        {
            var store = new DifferenceConstraints();
            for (int id = 1; id <= UnnecessaryGuardGuard.Analysis.AnalysisLimits.Defaults.DifferenceVariables; id++)
            {
                store.Add(id, id, 0);
            }

            Assert.False(store.Add(100, 101, -5));
            Assert.False(store.Add(101, 100, -5));
            Assert.True(store.HasDroppedConstraints);
            Assert.False(store.IsInfeasible);
        }

        [Fact]
        public void LowerBoundAtTheSmallestLongStoresNothing()
        {
            var store = new DifferenceConstraints();
            Assert.True(store.AddLowerBound(X, long.MinValue));
            Assert.Equal(0, store.VariableCount);
            Assert.False(store.IsInfeasible);
        }

        [Fact]
        public void ExtremeBoundsDoNotOverflowIntoAFalseAnswer()
        {
            var store = new DifferenceConstraints();
            store.Add(X, Y, long.MinValue);
            store.Add(Y, Z, long.MinValue);
            Assert.False(store.IsInfeasible);
            Assert.Equal(long.MinValue, store.GetBound(X, Z));

            var large = new DifferenceConstraints();
            large.Add(X, Y, long.MaxValue - 1);
            large.Add(Y, Z, long.MaxValue - 1);
            Assert.Null(large.GetBound(X, Z));
            Assert.False(large.IsInfeasible);
        }

        [Fact]
        public void CloneIsIndependent()
        {
            var store = new DifferenceConstraints();
            store.Add(X, Y, 1);
            DifferenceConstraints copy = store.Clone();
            copy.Add(Y, X, -5);
            Assert.True(copy.IsInfeasible);
            Assert.False(store.IsInfeasible);
            Assert.Null(store.GetBound(Y, X));
        }

        [Fact]
        public void JoinKeepsOnlyWhatBothStoresImply()
        {
            var left = new DifferenceConstraints();
            left.Add(X, Y, 1);
            left.Add(Y, Z, 2);
            var right = new DifferenceConstraints();
            right.Add(X, Y, 4);

            DifferenceConstraints joined = left.Join(right);
            Assert.Equal(4, joined.GetBound(X, Y));
            Assert.Null(joined.GetBound(Y, Z));
            Assert.Null(joined.GetBound(X, Z));
            Assert.False(joined.IsInfeasible);
        }

        [Fact]
        public void JoinWithAnInfeasibleStoreGivesTheOther()
        {
            var feasible = new DifferenceConstraints();
            feasible.Add(X, Y, 1);
            var impossible = new DifferenceConstraints();
            impossible.Add(X, Y, -1);
            impossible.Add(Y, X, -1);

            Assert.True(feasible.Join(impossible).SameAs(feasible));
            Assert.True(impossible.Join(feasible).SameAs(feasible));
        }

        [Fact]
        public void RemoveForgetsAVariableButKeepsWhatItImplied()
        {
            var store = new DifferenceConstraints();
            store.Add(X, Y, 1);
            store.Add(Y, Z, 2);
            store.Remove(Y);
            Assert.Equal(2, store.VariableCount);
            Assert.Equal(3, store.GetBound(X, Z));
            Assert.Null(store.GetBound(X, Y));
            store.Remove(99);
            Assert.Equal(2, store.VariableCount);
        }

        [Fact]
        public void SameAsComparesClosedConstraints()
        {
            var first = new DifferenceConstraints();
            first.Add(X, Y, 1);
            first.Add(Y, Z, 2);
            var second = new DifferenceConstraints();
            second.Add(Y, Z, 2);
            second.Add(X, Y, 1);
            second.Add(X, Z, 3);
            Assert.True(first.SameAs(second));

            second.Add(X, Z, 2);
            Assert.False(first.SameAs(second));
        }
    }
}
