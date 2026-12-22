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
            if (scope.List is not { } list || scope.Index < 0)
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
                if (CheckLocal(context, scope, list, part, remaining, local) is { } finding)
                {
                    return finding;
                }
            }

            return null;
        }

        private static ClassOneFinding? CheckLocal(ProofContext context, GuardScope scope, IBlockOperation list, FirePart part, IReadOnlyList<FirePart> remaining, ILocalSymbol local)
        {
            ArmSource? source = FindSource(scope, list, local);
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

            return Classify(context, scope, part, arms, outcomes, local, key, source.Value);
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

        private static ClassOneFinding? Classify(ProofContext context, GuardScope scope, FirePart part, ArmSet arms, List<ArmOutcome> outcomes, ILocalSymbol local, TrackedValue key, IOperation sourceValue)
        {
            List<ArmOutcome> covered = outcomes.Where(outcome => outcome.Result.Status != ProofStatus.Needed).ToList();
            List<ArmOutcome> needed = outcomes.Where(outcome => outcome.Result.Status == ProofStatus.Needed).ToList();
            if (covered.Count == 0)
            {
                return null;
            }

            if (needed.Count > 0)
            {
                if (IsOrderedMinOrMaxTernary(sourceValue))
                {
                    return null;
                }

                (string coveredWords, string neededWords) = CaseWords(arms, covered, needed, local, key);
                string message = "'" + part.Text + "' is covered when " + coveredWords + ", and needed when " + neededWords + ".";
                var properties = System.Collections.Immutable.ImmutableDictionary<string, string?>.Empty
                    .Add(UnnecessaryGuardGuard.Analysis.DiagnosticProperties.CoveredWhen, ConditionOf(covered, needed))
                    .Add(UnnecessaryGuardGuard.Analysis.DiagnosticProperties.NeededWhen, ConditionOf(needed, covered));
                return new ClassOneFinding(DiagnosticIds.CoveredInSomeCases, part, message, Removal.None, properties);
            }

            if (covered.All(outcome => outcome.Result.Status == ProofStatus.Never))
            {
                string facts = ProofText.Describe(covered[0].Result.Basis, context.Facts, new[] { part });
                return new ClassOneFinding(DiagnosticIds.NeverFires, part, "'" + part.Text + "' is never true here, in every case of " + arms.Subject + ": " + facts + ".", Removal.Delete);
            }

            ProofResult first = covered.First(outcome => outcome.Result.Status != ProofStatus.Never).Result;
            string text = GuardProof.CoveredMessage(part, first, scope.Parts, context.Facts.Context);
            return new ClassOneFinding(DiagnosticIds.CoveredByLaterCheck, part, text.TrimEnd('.') + ", in every case of " + arms.Subject + ".", Removal.Delete);
        }

        /// <summary>
        /// The two case lists of the message, "x is cases" for each. A switch names its subject and the patterns of its arms. In a
        /// chain of conditionals, x is the local the chain defined when the facts say a C# pattern of it in every arm ("name is null",
        /// "name is not null"); otherwise each arm is its test said as a case ("family is not X", "flag is true").
        /// </summary>
        private static (string Covered, string Needed) CaseWords(ArmSet arms, List<ArmOutcome> covered, List<ArmOutcome> needed, ILocalSymbol local, TrackedValue key)
        {
            if (arms.Subject.Length > 0)
            {
                return (arms.Subject + " is " + ProofText.List(covered.Select(outcome => outcome.Arm.Label).ToList()), arms.Subject + " is " + ProofText.List(needed.Select(outcome => outcome.Arm.Label).ToList()));
            }

            List<string>? coveredCases = CasesOf(covered, local, key);
            List<string>? neededCases = CasesOf(needed, local, key);
            if (coveredCases is not null && neededCases is not null && !coveredCases.Intersect(neededCases, StringComparer.Ordinal).Any())
            {
                return (local.Name + " " + Joined(coveredCases), local.Name + " " + Joined(neededCases));
            }

            return (string.Join(" or ", covered.Select(outcome => outcome.Arm.Label)), string.Join(" or ", needed.Select(outcome => outcome.Arm.Label)));
        }

        /// <summary>The C# condition of the arms in <paramref name="these"/>; an arm that takes what the others leave is "not any of the other arms".</summary>
        private static string ConditionOf(List<ArmOutcome> these, List<ArmOutcome> others) =>
            these.Any(outcome => outcome.Arm.Condition is null)
                ? "!(" + string.Join(" || ", others.Select(outcome => outcome.Arm.Condition ?? throw new System.Diagnostics.UnreachableException("Only one arm takes what the others leave, and it is on the other side."))) + ")"
                : string.Join(" || ", these.Select(outcome => outcome.Arm.Condition));

        /// <summary>"is 1 or 2" for the cases "is 1" and "is 2": the "is" is said once when every case starts with it.</summary>
        private static string Joined(List<string> cases) =>
            cases.All(text => text.StartsWith("is ", StringComparison.Ordinal))
                ? "is " + ProofText.List(cases.Select(text => text.Substring("is ".Length)).ToList())
                : ProofText.List(cases);

        // The compiler's own flow state of the arm's value: a pattern variable (o is string text) is not null where it is in scope.
        private static bool IsNotNullByFlow(IOperation value) =>
            value.SemanticModel is { } model && model.GetTypeInfo(value.Syntax).Nullability.FlowState == NullableFlowState.NotNull;

        // A case is said as a C# pattern after "is", so that "x is null", "x is not null" and "x is 5" can be read back as code.
        private static bool IsPatternCase(string brief) =>
            string.Equals(brief, "is null", StringComparison.Ordinal)
            || string.Equals(brief, "is not null", StringComparison.Ordinal)
            || (brief.StartsWith("is ", StringComparison.Ordinal) && long.TryParse(brief.Substring("is ".Length), System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture, out _));

        private static List<string>? CasesOf(List<ArmOutcome> outcomes, ILocalSymbol local, TrackedValue key)
        {
            var cases = new List<string>();
            foreach (ArmOutcome outcome in outcomes)
            {
                string brief = ProofText.Brief(local.Type, outcome.Result.Basis.Get(key));
                if (brief.Length == 0 && local.Type is { IsValueType: false } && IsNotNullByFlow(outcome.Arm.Value))
                {
                    brief = "is not null";
                }

                if (!IsPatternCase(brief))
                {
                    return null;
                }

                if (!cases.Contains(brief, StringComparer.Ordinal))
                {
                    cases.Add(brief);
                }
            }

            return cases;
        }

        private static ArmSource? FindSource(GuardScope scope, IBlockOperation list, ILocalSymbol local)
        {
            for (int index = scope.Index - 1; index >= 0; index--)
            {
                IOperation statement = list.Operations[index];
                if (!StatementSafety.Writes(statement).Any(symbol => SymbolEqualityComparer.Default.Equals(symbol, local)))
                {
                    continue;
                }

                IOperation? value = DefinedValue(statement, local);
// UGG override: UGG7001
// Why: the source of the 1 is the position arithmetic of a statement list: Skip(index + 1) starts after the statement that defines the local and Take(scope.Index - index - 1) stops before the guard's own statement, so each 1 is the distance to the next or previous element of the same sequence.
                ImmutableArray<IOperation> between = ImmutableArray.CreateRange(list.Operations.Skip(index + 1).Take(scope.Index - index - 1));
                return value is null || !between.All(StatementSafety.IsStraightLine) ? null : new ArmSource(statement, value, between);
            }

            return null;
        }

        private static IOperation? DefinedValue(IOperation statement, ILocalSymbol local)
        {
            IOperation? value = null;
            // UGG override: UGG7001
            // Why: the source of the 1 is the AST shape of a single-variable declaration statement (`var x = expr;`), which holds one declaration with one declarator; no .NET symbol or configuration setting defines this AST shape.
            switch (statement)
            {
                case IVariableDeclarationGroupOperation { Declarations: [{ Declarators: [var declarator] }] }
                    when SymbolEqualityComparer.Default.Equals(declarator.Symbol, local):
                    value = declarator.Initializer?.Value;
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

        private static bool IsOrderedMinOrMaxTernary(IOperation value)
        {
            if (ValidityTests.StripConversions(value) is not IConditionalOperation { Condition: var cond, WhenTrue: var wt, WhenFalse: { } wf }
                || ValidityTests.StripConversions(wf) is IConditionalOperation
                || FactContext.Unwrap(cond) is not IBinaryOperation
                {
                    OperatorKind: BinaryOperatorKind.LessThan
                        or BinaryOperatorKind.LessThanOrEqual
                        or BinaryOperatorKind.GreaterThan
                        or BinaryOperatorKind.GreaterThanOrEqual
                } cmp)
            {
                return false;
            }

            IOperation uL = ValidityTests.StripConversions(cmp.LeftOperand) ?? cmp.LeftOperand;
            IOperation uR = ValidityTests.StripConversions(cmp.RightOperand) ?? cmp.RightOperand;
            IOperation uT = ValidityTests.StripConversions(wt) ?? wt;
            IOperation uF = ValidityTests.StripConversions(wf) ?? wf;
            return (Microsoft.CodeAnalysis.CSharp.SyntaxFactory.AreEquivalent(uL.Syntax, uT.Syntax) && Microsoft.CodeAnalysis.CSharp.SyntaxFactory.AreEquivalent(uR.Syntax, uF.Syntax))
                || (Microsoft.CodeAnalysis.CSharp.SyntaxFactory.AreEquivalent(uL.Syntax, uF.Syntax) && Microsoft.CodeAnalysis.CSharp.SyntaxFactory.AreEquivalent(uR.Syntax, uT.Syntax));
        }

        private static bool Throws(IOperation? value) => ValidityTests.StripConversions(value) is IThrowOperation;

        /// <summary>The arms of a switch expression that give a value; an arm that throws is not one of them.</summary>
        private static ArmSet? SwitchArms(ISwitchExpressionOperation expression)
        {
            ImmutableArray<ISwitchExpressionArmOperation> all = expression.Arms;
            if (all.Length > MostArms)
            {
                UnnecessaryGuardGuard.Analysis.Budgets.CountPathCapHit(expression.Syntax);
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
                bool discard = current.Pattern is IDiscardPatternOperation;
                string pattern = discard ? "any other value" : PatternOfSwitchArm(all, position);
                arms.Add(new Arm(
                    pattern,
                    discard ? null : "(" + ProofText.Normalize(expression.Value.Syntax) + " is " + pattern + ")",
                    current.Value,
                    (context, state) => NarrowSwitch(context, state, expression, index)));
            }

            return arms.Count == 0 ? null : new ArmSet(ProofText.Normalize(expression.Value.Syntax), arms);
        }

        /// <summary>
        /// The case of a switch arm: the arm is reached where every earlier arm without a "when" did not match, and the case says it
        /// ("not &gt; 5 and &gt; 3"), because the proof narrows the arm by the same patterns. Two different constants cannot both match, so
        /// an earlier constant says nothing about a later constant.
        /// </summary>
        private static string PatternOfSwitchArm(ImmutableArray<ISwitchExpressionArmOperation> all, int position)
        {
            ISwitchExpressionArmOperation current = all[position];
            var parts = new List<string>();
            for (int earlier = 0; earlier < position; earlier++)
            {
                IPatternOperation before = all[earlier].Pattern;
                bool disjoint = before is IConstantPatternOperation && current.Pattern is IConstantPatternOperation;
                if (all[earlier].Guard is null && !disjoint && before is not IDiscardPatternOperation)
                {
                    parts.Add("not " + ProofText.Normalize(before.Syntax));
                }
            }

            parts.Add(ProofText.Normalize(current.Pattern.Syntax));
            return string.Join(" and ", parts);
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
                    arms.Add(new Arm(LabelOfChainArm(before, test), ConditionOfChainArm(before, test), current.WhenTrue, (context, state) => NarrowChain(context, state, before, test)));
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
                    arms.Add(new Arm(string.Join(" and ", all.Select(test => PhraseOf(test, truth: false))), null, current.WhenFalse, (context, state) => NarrowChain(context, state, all, test: null)));
                }

                if (arms.Count > MostArms)
                {
                    UnnecessaryGuardGuard.Analysis.Budgets.CountPathCapHit(first.Syntax);
                }

                return arms.Count == 0 || arms.Count > MostArms ? null : new ArmSet(string.Empty, arms);
            }

            return null;
        }

        /// <summary>
        /// The case of a chain arm: the arm is reached where every test before it failed and its own test holds, and the case says all of
        /// it ("a is false and b is true"), because the proof narrows the arm by the same tests. The words of the own test alone name a
        /// wider set of inputs than the arm covers.
        /// </summary>
        private static string LabelOfChainArm(IOperation[] failed, IOperation test) =>
            string.Join(" and ", failed.Select(earlier => PhraseOf(earlier, truth: false)).Append(PhraseOf(test, truth: true)));

        /// <summary>The C# condition of a chain arm: the tests before it negated, and its own test.</summary>
        private static string ConditionOfChainArm(IOperation[] failed, IOperation test) =>
            failed.Length == 0
                ? "(" + ProofText.Normalize(test.Syntax) + ")"
                : "(" + string.Join(" && ", failed.Select(earlier => "!(" + ProofText.Normalize(earlier.Syntax) + ")")) + " && (" + ProofText.Normalize(test.Syntax) + "))";

        /// <summary>
        /// A test of a chain said as its case: a comparison with a constant is "x is C" or "x is not C" (the operand and the constant
        /// as written), any other test T is "T is true" or "T is false".
        /// </summary>
        private static string PhraseOf(IOperation test, bool truth)
        {
            IOperation stripped = ValidityTests.StripConversions(test) ?? test;
            if (stripped is IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } comparison)
            {
                IOperation? operand = comparison.RightOperand.ConstantValue.HasValue && !comparison.LeftOperand.ConstantValue.HasValue ? comparison.LeftOperand
                    : comparison.LeftOperand.ConstantValue.HasValue && !comparison.RightOperand.ConstantValue.HasValue ? comparison.RightOperand
                    : null;
                if (operand is not null)
                {
                    IOperation constant = ReferenceEquals(operand, comparison.LeftOperand) ? comparison.RightOperand : comparison.LeftOperand;
                    bool equal = (comparison.OperatorKind == BinaryOperatorKind.Equals) == truth;
                    return ProofText.Normalize(operand.Syntax) + (equal ? " is " : " is not ") + ProofText.Normalize(constant.Syntax);
                }
            }

            return ProofText.Normalize(test.Syntax) + (truth ? " is true" : " is false");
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
            public Arm(string label, string? condition, IOperation value, Func<ProofContext, FactState, FactState> narrow)
            {
                Label = label;
                Condition = condition;
                Value = value;
                Narrow = narrow;
            }

            /// <summary>The case in words: a pattern of a switch, a test of a chain said as its case.</summary>
            public string Label { get; }

            /// <summary>The C# condition of the arm, or null for the arm that takes what the others leave.</summary>
            public string? Condition { get; }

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
