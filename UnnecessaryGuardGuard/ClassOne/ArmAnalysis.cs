using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// UGG1003 (spec section 3). When a value the guard reads was made by a conditional or switch expression on a
    /// discriminator, the proof is run once per arm, with the discriminator narrowed to the arm's values and the value
    /// defined by the arm's expression. A part covered on every arm is reported as UGG1001 or UGG1002; a part covered on
    /// some arms only is UGG1003, naming both sets of arms.
    /// </summary>
    internal static class ArmAnalysis
    {
        private static int MostArms => UnnecessaryGuardGuard.Analysis.AnalysisLimits.Current.PathCap;

        /// <summary>The finding for a part that the plain proof could not cover, or null.</summary>
        public static ClassOneFinding? Check(ProofContext context, GuardScope scope, FirePart part, IReadOnlyList<FirePart> remaining)
        {
            if (scope.List is null || scope.Index < 0)
            {
                return null;
            }

            IEnumerable<ILocalSymbol> locals = scope.Parts
                .SelectMany(each => each.Source.DescendantsAndSelf().OfType<ILocalReferenceOperation>())
                .Select(reference => reference.Local)
                .Distinct(SymbolEqualityComparer.Default)
                .OfType<ILocalSymbol>();
            foreach (ILocalSymbol local in locals)
            {
                if (CheckLocal(context, scope, part, remaining, local) is { } finding)
                {
                    return finding;
                }
            }

            return null;
        }

        private static ClassOneFinding? CheckLocal(ProofContext context, GuardScope scope, FirePart part, IReadOnlyList<FirePart> remaining, ILocalSymbol local)
        {
            ArmSource? source = FindSource(scope, local);
            TrackedValue? key = context.Facts.Context.KeyOfLocal(local);
            if (source is null || key is null)
            {
                return null;
            }

            FactState? before = context.Facts.FactsBefore(source.Statement);
            ArmSet? arms = ArmsOf(source.Value);
            if (before is null || before.IsBottom || arms is null)
            {
                return null;
            }

            var outcomes = new List<ArmOutcome>();
            foreach (Arm arm in arms.Arms)
            {
                FactState state = arm.Narrow(context, before);
                if (state.IsBottom)
                {
                    continue;
                }

                state = context.AssignKey(state, key, arm.Value);
                state = context.Transfer(state, source.Between);
                if (IsDecidedByEarlierPart(context, scope, part, state))
                {
                    continue;
                }

                outcomes.Add(new ArmOutcome(arm, GuardProof.Prove(context, scope, state, part, remaining)));
            }

            return Classify(context, scope, part, arms, outcomes);
        }

        /// <summary>
        /// True when the part is not evaluated in the arm: the guard fires when any part is true, parts are tested in source
        /// order, and an earlier part that is already true in the arm ends the test (a || b skips b where a is true; a &amp;&amp; b negated
        /// skips the test of b where a is false). Such a part is neither covered nor needed in the arm.
        /// </summary>
        private static bool IsDecidedByEarlierPart(ProofContext context, GuardScope scope, FirePart part, FactState state)
        {
            FactState reached = state;
            foreach (FirePart earlier in scope.Parts)
            {
                if (ReferenceEquals(earlier, part))
                {
                    return false;
                }

                reached = earlier.Assume(context, reached, truth: false);
                if (reached.IsBottom)
                {
                    return true;
                }
            }

            return false;
        }

        private static ClassOneFinding? Classify(ProofContext context, GuardScope scope, FirePart part, ArmSet arms, List<ArmOutcome> outcomes)
        {
            List<ArmOutcome> covered = outcomes.Where(outcome => outcome.Result.Status != ProofStatus.Needed).ToList();
            List<ArmOutcome> needed = outcomes.Where(outcome => outcome.Result.Status == ProofStatus.Needed).ToList();
            if (covered.Count == 0)
            {
                return null;
            }

            if (needed.Count > 0)
            {
                string message = "'" + part.Text + "' is covered when " + Words(arms, covered) + "; needed when " + Words(arms, needed) + ".";
                return new ClassOneFinding(DiagnosticIds.CoveredInSomeCases, part, message);
            }

            if (covered.All(outcome => outcome.Result.Status == ProofStatus.Never))
            {
                string facts = ProofText.Describe(covered[0].Result.Basis, context.Facts, new[] { part });
                return new ClassOneFinding(DiagnosticIds.NeverFires, part, "'" + part.Text + "' is never true here, in every case of " + arms.Subject + ": " + facts + ". Delete this check.");
            }

            ProofResult first = covered.First(outcome => outcome.Result.Status != ProofStatus.Never).Result;
            string text = GuardProof.CoveredMessage(part, first, scope.Parts, context.Facts.Context);
            return new ClassOneFinding(DiagnosticIds.CoveredByLaterCheck, part, text.Substring(0, text.Length - " Delete this check.".Length).TrimEnd('.') + ", in every case of " + arms.Subject + ". Delete this check.");
        }

        private static string Words(ArmSet arms, List<ArmOutcome> outcomes)
        {
            List<string> labels = outcomes.Select(outcome => outcome.Arm.Label).ToList();
            return arms.Subject.Length == 0 ? ProofText.List(labels) : arms.Subject + " is " + ProofText.List(labels);
        }

        private static ArmSource? FindSource(GuardScope scope, ILocalSymbol local)
        {
            IBlockOperation? list = scope.List;
            if (list is null)
            {
                return null;
            }

            for (int index = scope.Index - 1; index >= 0; index--)
            {
                IOperation statement = list.Operations[index];
                if (!StatementSafety.Writes(statement).Any(symbol => SymbolEqualityComparer.Default.Equals(symbol, local)))
                {
                    continue;
                }

                IOperation? value = DefinedValue(statement, local);
                ImmutableArray<IOperation> between = ImmutableArray.CreateRange(list.Operations.Skip(index + 1).Take(scope.Index - index - 1));
                return value is null || !between.All(StatementSafety.IsStraightLine) ? null : new ArmSource(statement, value, between);
            }

            return null;
        }

        private static IOperation? DefinedValue(IOperation statement, ILocalSymbol local)
        {
            IOperation? value = null;
            switch (statement)
            {
                case IVariableDeclarationGroupOperation { Declarations.Length: 1 } group
                    when group.Declarations[0].Declarators.Length == 1
                        && SymbolEqualityComparer.Default.Equals(group.Declarations[0].Declarators[0].Symbol, local):
                    value = group.Declarations[0].Declarators[0].Initializer?.Value;
                    break;
                case IExpressionStatementOperation { Operation: ISimpleAssignmentOperation { Target: ILocalReferenceOperation target } assignment }
                    when SymbolEqualityComparer.Default.Equals(target.Local, local):
                    value = assignment.Value;
                    break;
                default:
                    break;
            }

            IOperation? stripped = ValidityTests.StripConversions(value);
            bool conditional = stripped is IConditionalOperation { Syntax: ConditionalExpressionSyntax };
            return conditional || stripped is ISwitchExpressionOperation ? stripped : null;
        }

        private static ArmSet? ArmsOf(IOperation value)
        {
            switch (value)
            {
                case ISwitchExpressionOperation switchExpression:
                    return SwitchArms(switchExpression);
                case IConditionalOperation conditional:
                    return ChainArms(conditional);
                default:
                    return null;
            }
        }

        private static bool Throws(IOperation? value) => ValidityTests.StripConversions(value) is IThrowOperation;

        private static ArmSet? SwitchArms(ISwitchExpressionOperation expression)
        {
            ImmutableArray<ISwitchExpressionArmOperation> all = expression.Arms;
            if (all.Length > MostArms)
            {
                UnnecessaryGuardGuard.Analysis.Budgets.CountPathCapHit();
                return null;
            }

            var arms = new List<Arm>();
            for (int position = 0; position < all.Length; position++)
            {
                ISwitchExpressionArmOperation current = all[position];
                if (Throws(current.Value))
                {
                    continue;
                }

                int index = position;
                arms.Add(new Arm(
                    current.Pattern is IDiscardPatternOperation ? "any other value" : ProofText.Normalize(current.Pattern.Syntax),
                    current.Value,
                    (context, state) => NarrowSwitch(context, state, expression, index)));
            }

            return arms.Count == 0 ? null : new ArmSet(ProofText.Normalize(expression.Value.Syntax), arms);
        }

        private static FactState NarrowSwitch(ProofContext context, FactState state, ISwitchExpressionOperation expression, int index)
        {
            FactState current = state;
            for (int earlier = 0; earlier < index; earlier++)
            {
                // An arm with a "when" can fail after its pattern matched: the pattern alone says nothing.
                if (expression.Arms[earlier].Guard is null)
                {
                    current = context.AssumePattern(current, expression.Value, expression.Arms[earlier].Pattern, truth: false);
                }
            }

            return context.AssumePattern(current, expression.Value, expression.Arms[index].Pattern, truth: true);
        }

        private static ArmSet? ChainArms(IConditionalOperation first)
        {
            var arms = new List<Arm>();
            var tests = new List<IOperation>();
            IConditionalOperation current = first;
            while (arms.Count <= MostArms)
            {
                IOperation[] before = tests.ToArray();
                IOperation test = current.Condition;
                if (!Throws(current.WhenTrue))
                {
                    arms.Add(new Arm(ProofText.Normalize(test.Syntax), current.WhenTrue, (context, state) => NarrowChain(context, state, before, test)));
                }

                tests.Add(test);
                if (current.WhenFalse is null)
                {
                    return null;
                }

                if (ValidityTests.StripConversions(current.WhenFalse) is IConditionalOperation { Syntax: ConditionalExpressionSyntax } next)
                {
                    current = next;
                    continue;
                }

                IOperation[] all = tests.ToArray();
                if (!Throws(current.WhenFalse))
                {
                    arms.Add(new Arm("none of the tests holds", current.WhenFalse, (context, state) => NarrowChain(context, state, all, test: null)));
                }

                if (arms.Count > MostArms)
                {
                    UnnecessaryGuardGuard.Analysis.Budgets.CountPathCapHit();
                }

                return arms.Count == 0 || arms.Count > MostArms ? null : new ArmSet(string.Empty, arms);
            }

            return null;
        }

        private static FactState NarrowChain(ProofContext context, FactState state, IOperation[] falseTests, IOperation? test)
        {
            FactState current = state;
            foreach (IOperation earlier in falseTests)
            {
                current = context.Assume(current, earlier, truth: false);
            }

            return test is null ? current : context.Assume(current, test, truth: true);
        }

        private sealed class Arm
        {
            public Arm(string label, IOperation value, Func<ProofContext, FactState, FactState> narrow)
            {
                Label = label;
                Value = value;
                Narrow = narrow;
            }

            public string Label { get; }

            public IOperation Value { get; }

            public Func<ProofContext, FactState, FactState> Narrow { get; }
        }

        private sealed class ArmSet
        {
            public ArmSet(string subject, List<Arm> arms)
            {
                Subject = subject;
                Arms = arms;
            }

            public string Subject { get; }

            public List<Arm> Arms { get; }
        }

        private sealed class ArmOutcome
        {
            public ArmOutcome(Arm arm, ProofResult result)
            {
                Arm = arm;
                Result = result;
            }

            public Arm Arm { get; }

            public ProofResult Result { get; }
        }

        private sealed class ArmSource
        {
            public ArmSource(IOperation statement, IOperation value, ImmutableArray<IOperation> between)
            {
                Statement = statement;
                Value = value;
                Between = between;
            }

            public IOperation Statement { get; }

            public IOperation Value { get; }

            public ImmutableArray<IOperation> Between { get; }
        }
    }
}
