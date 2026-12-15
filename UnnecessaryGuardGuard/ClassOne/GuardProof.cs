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

            List<IOperation> ran = RanOperations(scope, part);
            FactState others = whenTrue;
            bool afterPart = false;
            foreach (FirePart other in remaining)
            {
                if (ReferenceEquals(other, part))
                {
                    afterPart = true;
                    continue;
                }

                if (afterPart && !StatementSafety.CanEvaluateInState(other.Source, context.Facts, others, ran))
                {
                    break;
                }

                others = other.Assume(context, others, truth: false);
                if (others.IsBottom)
                {
                    bool alone = (!afterPart || StatementSafety.CanEvaluateInState(other.Source, context.Facts, whenTrue, ran))
                        && other.Assume(context, whenTrue, truth: false).IsBottom;
                    return new ProofResult(ProofStatus.CoveredByParts, alone ? "'" + other.Text + "'" : "the other parts of this condition", start);
                }

                if (afterPart)
                {
                    ran.AddRange(other.Source.DescendantsAndSelf());
                }
            }

            (GuardSite Site, IBlockOperation List, int Index)? found = LaterCoveringGuard(context, scope, others, part);
            if (found is not { } later)
            {
                return new ProofResult(ProofStatus.Needed, coverer: null, start);
            }

            string coverer = "the guard '" + later.Site.ConditionText + "' at line " + Line(later.Site);

            // The later guard reads a value that does not exist, or is changed, at this point: it can't stand here.
            if (ReadsValueMadeBetween(later.List, scope.Index, later.Index, later.Site))
            {
                return new ProofResult(ProofStatus.CoveredByGuard, coverer, start);
            }

            // The later guard could stand here. When it catches nothing more, the earliest of the two stays and the later one
            // is judged by its own proof; when it catches more, it is the one to move up.
            return Equivalent(context, start, part, later.Site)
                ? new ProofResult(ProofStatus.Needed, coverer: null, start)
                : new ProofResult(ProofStatus.CoveredByMovableGuard, coverer, start);
        }

        // True when a condition of the later guard reads a local, parameter or field that a statement between the two guards
        // (the guard at index from, the later one at index to, in the same list) declares or assigns.
        private static bool ReadsValueMadeBetween(IBlockOperation list, int from, int to, GuardSite later)
        {
            var made = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            for (int index = from + 1; index < to; index++)
            {
                foreach (ISymbol symbol in StatementSafety.Writes(list.Operations[index]))
                {
                    made.Add(symbol);
                }
            }

            return FireParts.Build(later).Any(laterPart => laterPart.Source.DescendantsAndSelf()
                .Select(StatementSafety.SymbolOf)
                .Any(symbol => symbol is not null && made.Contains(symbol)));
        }

        // True when the later guard, firing, makes this part true: then the two catch the same here.
        private static bool Equivalent(ProofContext context, FactState start, FirePart part, GuardSite later)
        {
            ImmutableArray<FirePart> laterParts = FireParts.Build(later);
            return !laterParts.IsEmpty
                && laterParts.All(laterPart => part.Assume(context, laterPart.Assume(context, start, truth: true), truth: false).IsBottom);
        }

        private static ClassOneFinding? Check(ProofContext context, GuardScope scope, FactState start, FirePart part, IReadOnlyList<FirePart> remaining)
        {
            ProofResult result = Prove(context, scope, start, part, remaining);
            switch (result.Status)
            {
                case ProofStatus.Never:
                    return new ClassOneFinding(
                        DiagnosticIds.NeverFires,
                        part,
                        "'" + part.Text + "' is never true here: " + ProofText.Describe(start, context.Facts, new[] { part }) + ".");
                case ProofStatus.Needed:
                    return ArmAnalysis.Check(context, scope, part, remaining);
                case ProofStatus.CoveredByParts:
                case ProofStatus.CoveredByGuard:
                    return new ClassOneFinding(DiagnosticIds.CoveredByLaterCheck, part, CoveredMessage(part, result, scope.Parts, context.Facts.Context));
                case ProofStatus.CoveredByMovableGuard:
                    return new ClassOneFinding(
                        DiagnosticIds.CoveredByLaterCheck,
                        part,
                        "'" + part.Text + "' is covered by " + result.Coverer + ", which reads only values that exist here: move that guard up to this point and remove this one.");
                default:
                    throw new System.Diagnostics.UnreachableException("A ProofStatus member has no branch here.");
            }
        }

        /// <summary>The message of a part covered by another check.</summary>
        public static string CoveredMessage(FirePart part, ProofResult result, IEnumerable<FirePart> parts, FactContext context) =>
            "'" + part.Text + "' is covered by " + result.Coverer + ": when it is true, that one is true too (" + Carrier(result.Basis, context, parts, result.Status) + ").";

        private static string Carrier(FactState basis, FactContext context, IEnumerable<FirePart> parts, ProofStatus status)
        {
            if (status is ProofStatus.CoveredByGuard or ProofStatus.CoveredByMovableGuard)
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

        private static (GuardSite Site, IBlockOperation List, int Index)? LaterCoveringGuard(ProofContext context, GuardScope scope, FactState state, FirePart part)
        {
            GuardAction? action = GuardActions.Of(scope.Site);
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
                    if (!action.FallThroughTargets.IsEmpty && TouchesAny(guard.Operation, action.FallThroughTargets, ignoreGuardAction: guard))
                    {
                        return null;
                    }

                    FactState? passed = PassGuard(context, guard, action, current, ran, written);
                    if (passed is null)
                    {
                        return null;
                    }

                    if (passed.IsBottom)
                    {
                        return (guard, scope.List, index);
                    }

                    current = passed;
                    continue;
                }

                if ((!action.FallThroughTargets.IsEmpty && TouchesAny(statement, action.FallThroughTargets, ignoreGuardAction: null))
                    || !StatementSafety.IsCarriable(statement, context.Facts.Context, ran, written))
                {
                    return null;
                }

                current = context.Transfer(current, new[] { statement });
            }

            return null;
        }

        private static bool TouchesAny(IOperation operation, ImmutableArray<ISymbol> targets, GuardSite? ignoreGuardAction)
        {
            IOperation? ignoredBranch = ignoreGuardAction?.Operation is IConditionalOperation cond
                ? (ignoreGuardAction.FiresWhenConditionFalse ? cond.WhenFalse : cond.WhenTrue)
                : null;
            foreach (IOperation node in operation.DescendantsAndSelf())
            {
                if (ignoredBranch is not null && ignoredBranch.Syntax.Span.Contains(node.Syntax.Span))
                {
                    continue;
                }

                if (StatementSafety.SymbolOf(node) is { } sym && targets.Contains(sym, SymbolEqualityComparer.Default))
                {
                    return true;
                }
            }

            return false;
        }

        // The state after a later guard with the same action does not fire; null when the guard can't be passed this way.
        private static FactState? PassGuard(
            ProofContext context,
            GuardSite guard,
            GuardAction earlyAction,
            FactState state,
            IReadOnlyList<IOperation> ran,
            ISet<ISymbol> written)
        {
            GuardAction? laterAction = GuardActions.Of(guard);
            if (laterAction is null
                || !string.Equals(laterAction.Key, earlyAction.Key, System.StringComparison.Ordinal)
                || laterAction.ReadSymbols.Any(written.Contains)
                || !GuardActions.ContinuesImmediately(guard))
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
