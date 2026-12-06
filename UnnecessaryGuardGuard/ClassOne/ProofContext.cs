using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// The engine calls of the proof of one guard, counted: a guard has a budget of <see cref="Budget"/> steps (spec section 3), one for
    /// every assumption, evaluation and transferred operation. When the budget runs out the proof of the guard is
    /// abandoned, and nothing is reported for the guard.
    /// </summary>
    internal sealed class ProofContext
    {
        /// <summary>Steps a guard may spend.</summary>
        public const int Budget = UnnecessaryGuardGuard.Analysis.Budgets.ClassOneSteps;

        private int _steps;

        /// <summary>Starts the budget of one guard.</summary>
        public ProofContext(MethodFacts facts) => Facts = facts;

        /// <summary>The engine of the method that holds the guard.</summary>
        public MethodFacts Facts { get; }

        /// <summary>The state when the condition has the given truth.</summary>
        public FactState Assume(FactState state, IOperation condition, bool truth)
        {
            Spend();
            return Facts.Assume(state, condition, truth);
        }

        /// <summary>The state when <c>left op right</c> has the given truth.</summary>
        public FactState AssumeRelation(FactState state, IOperation left, BinaryOperatorKind kind, IOperation right, bool truth)
        {
            Spend();
            return Facts.AssumeRelation(state, left, kind, right, truth);
        }

        /// <summary>The state when <c>operand op other</c> has the given truth.</summary>
        public FactState AssumeAgainst(FactState state, IOperation operand, BinaryOperatorKind kind, ValueFact other, bool truth)
        {
            Spend();
            return Facts.AssumeAgainst(state, operand, kind, other, truth);
        }

        /// <summary>The state when the operand is (or is not) null.</summary>
        public FactState AssumeNull(FactState state, IOperation operand, bool wantNull)
        {
            Spend();
            return Facts.AssumeNull(state, operand, wantNull);
        }

        /// <summary>The state when the string test (IsNullOrEmpty, IsNullOrWhiteSpace) has the given truth.</summary>
        public FactState AssumeString(FactState state, IOperation argument, string name, bool truth)
        {
            Spend();
            return Facts.AssumeStringTest(state, argument, name, truth);
        }

        /// <summary>The state when the value matches (or does not match) the pattern.</summary>
        public FactState AssumePattern(FactState state, IOperation value, IPatternOperation pattern, bool truth)
        {
            Spend();
            return Facts.AssumePattern(state, value, pattern, truth);
        }

        /// <summary>The state after a tracked value was assigned an expression.</summary>
        public FactState AssignKey(FactState state, TrackedValue key, IOperation value)
        {
            Spend();
            return Facts.AssignKey(state, key, value);
        }

        /// <summary>The state after straight-line operations ran.</summary>
        public FactState Transfer(FactState state, IEnumerable<IOperation> operations)
        {
            FactState current = state;
            foreach (IOperation operation in operations)
            {
                Spend();
                current = Facts.TransferThrough(current, ImmutableArray.Create(operation));
            }

            return current;
        }

        /// <summary>Charges one step to the budget, for work the engine does outside this class.</summary>
        public void Charge() => Spend();

        private void Spend()
        {
            _steps++;
            if (_steps > Budget)
            {
                throw new ProofBudgetException();
            }
        }
    }
}
