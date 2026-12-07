using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// The proof procedure of spec section 3, one guard at a time. For each part p of the fire condition, in source
    /// order: assume p true (an empty state is UGG1001); assume every other remaining part false, then carry the state
    /// to each later check with the same action and assume its fire condition false (an empty state is UGG1002).
    /// A part that is reported is removed before the next one is tried.
    /// </summary>
    internal static class GuardProof
    {
        /// <summary>The findings of one guard; none when the budget runs out.</summary>
        public static ImmutableArray<ClassOneFinding> Run(MethodFacts facts, GuardScope scope, FactState start)
        {
            var context = new ProofContext(facts);
            var findings = ImmutableArray.CreateBuilder<ClassOneFinding>();
            var remaining = scope.Parts.ToList();
            try
            {
                foreach (FirePart part in scope.Parts)
                {
                    ClassOneFinding? finding = Check(context, scope, start, part, remaining);
                    if (finding is not null)
                    {
                        findings.Add(finding);
                        remaining.Remove(part);
                    }
                }
            }
            catch (ProofBudgetException)
            {
                UnnecessaryGuardGuard.Analysis.Budgets.CountClassOneExhausted();
                return ImmutableArray<ClassOneFinding>.Empty;
            }

            return findings.ToImmutable();
        }

        /// <summary>Tests one part from a state: needed, never true, or covered.</summary>
        public static ProofResult Prove(ProofContext context, GuardScope scope, FactState start, FirePart part, IReadOnlyList<FirePart> remaining)
        {
            FactState whenTrue = part.Assume(context, start, truth: true);
            if (whenTrue.IsBottom)
            {
                return new ProofResult(ProofStatus.Never, coverer: null, start);
            }

            FactState others = whenTrue;
            foreach (FirePart other in remaining.Where(other => !ReferenceEquals(other, part)))
            {
                others = other.Assume(context, others, truth: false);
                if (others.IsBottom)
                {
                    bool alone = other.Assume(context, whenTrue, truth: false).IsBottom;
                    return new ProofResult(ProofStatus.CoveredByParts, alone ? "'" + other.Text + "'" : "the other parts of this condition", start);
                }
            }

            GuardSite? later = LaterCoveringGuard(context, scope, others, part);
            return later is null
                ? new ProofResult(ProofStatus.Needed, coverer: null, start)
                : new ProofResult(ProofStatus.CoveredByGuard, "the guard '" + later.ConditionText + "' at line " + Line(later), start);
        }

        private static ClassOneFinding? Check(ProofContext context, GuardScope scope, FactState start, FirePart part, IReadOnlyList<FirePart> remaining)
        {
            ProofResult result = Prove(context, scope, start, part, remaining);
            switch (result.Status)
            {
                case ProofStatus.Never:
                    return new ClassOneFinding(
                        DiagnosticIds.NeverFires,
                        part.Syntax,
                        "'" + part.Text + "' is never true here: " + ProofText.Describe(start, context.Facts.Context, new[] { part }) + ".");
                case ProofStatus.Needed:
                    return ArmAnalysis.Check(context, scope, part, remaining);
                case ProofStatus.CoveredByParts:
                case ProofStatus.CoveredByGuard:
                    return new ClassOneFinding(DiagnosticIds.CoveredByLaterCheck, part.Syntax, CoveredMessage(part, result, scope.Parts, context.Facts.Context));
                default:
                    throw new System.Diagnostics.UnreachableException("A ProofStatus member has no branch here.");
            }
        }

        /// <summary>The message of a part covered by another check.</summary>
        public static string CoveredMessage(FirePart part, ProofResult result, IEnumerable<FirePart> parts, FactContext context) =>
            "'" + part.Text + "' is covered by " + result.Coverer + ": when it is true, that one is true too (" + Carrier(result.Basis, context, parts, result.Status) + ").";

        private static string Carrier(FactState basis, FactContext context, IEnumerable<FirePart> parts, ProofStatus status)
        {
            if (status == ProofStatus.CoveredByGuard)
            {
                return "it fires with the same action";
            }

            var reads = new HashSet<TrackedValue>(parts.SelectMany(part => context.ReadsOf(part.Source)));
            foreach (KeyValuePair<TrackedValue, FactDefinition> definition in basis.Definitions)
            {
                if (reads.Contains(definition.Key) && Describe(definition.Value.Expression) is { } text)
                {
                    return text;
                }
            }

            return "the other conditions leave no value for which only this part is true";
        }

        private static string? Describe(IOperation expression)
        {
            if (expression is not IBinaryOperation { Type: { } type } binary || FactTypes.FamilyOf(type) != FactFamily.Float)
            {
                return null;
            }

            switch (binary.OperatorKind)
            {
                case BinaryOperatorKind.Add:
                    return "addition keeps a non-finite operand non-finite";
                case BinaryOperatorKind.Subtract:
                    return "subtraction keeps a non-finite operand non-finite";
                case BinaryOperatorKind.Multiply:
                    return "multiplication keeps a non-finite operand non-finite";
                case BinaryOperatorKind.Divide:
                    return "division keeps a non-finite numerator non-finite";
                case BinaryOperatorKind.Remainder:
                    return "a remainder keeps a non-finite dividend non-finite";
                default:
                    return null;
            }
        }

        private static string Line(GuardSite guard) =>
            (guard.Location.GetLineSpan().StartLinePosition.Line + 1).ToString(CultureInfo.InvariantCulture);

        private static GuardSite? LaterCoveringGuard(ProofContext context, GuardScope scope, FactState state, FirePart part)
        {
            string? action = GuardActions.KeyOf(scope.Site);
            if (action is null || scope.List is null || scope.Index < 0 || !GuardActions.ContinuesImmediately(scope.Site))
            {
                return null;
            }

            List<IOperation> ran = RanOperations(scope, part);
            var written = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            FactState current = state;
            for (int index = scope.Index + 1; index < scope.List.Operations.Length; index++)
            {
                IOperation statement = scope.List.Operations[index];
                if (scope.StatementGuards.TryGetValue(statement, out GuardSite? guard))
                {
                    FactState? passed = PassGuard(context, scope, guard, action, current, ran, written);
                    if (passed is null)
                    {
                        return null;
                    }

                    if (passed.IsBottom)
                    {
                        return guard;
                    }

                    current = passed;
                    continue;
                }

                if (!StatementSafety.IsCarriable(statement, context.Facts.Context, ran, written))
                {
                    return null;
                }

                current = context.Transfer(current, new[] { statement });
            }

            return null;
        }

        // The state after a later guard with the same action does not fire; null when the guard can't be passed this way.
        private static FactState? PassGuard(
            ProofContext context,
            GuardScope scope,
            GuardSite guard,
            string action,
            FactState state,
            IReadOnlyList<IOperation> ran,
            ISet<ISymbol> written)
        {
            if (!string.Equals(GuardActions.KeyOf(guard), action, System.StringComparison.Ordinal) || !GuardActions.ContinuesImmediately(guard))
            {
                return null;
            }

            ImmutableArray<FirePart> parts = FireParts.Build(guard);
            if (parts.IsEmpty || !parts.All(part => StatementSafety.IsQuietCondition(part.Source, ran, written)))
            {
                return null;
            }

            FactState current = state;
            foreach (FirePart part in parts)
            {
                current = part.Assume(context, current, truth: false);
            }

            return current;
        }

        private static List<IOperation> RanOperations(GuardScope scope, FirePart part)
        {
            int before = scope.Parts.TakeWhile(earlier => !ReferenceEquals(earlier, part)).Count();
            return scope.Parts.Take(before + 1).SelectMany(earlier => earlier.Source.DescendantsAndSelf()).ToList();
        }
    }
}
