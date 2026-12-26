using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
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

                if (findings.Count == 0 && TryProveValidityMaskCovering(context, scope, start) is { } maskFindings)
                {
                    return maskFindings;
                }
            }
            catch (ProofBudgetException)
            {
                UnnecessaryGuardGuard.Analysis.Budgets.CountClassOneExhausted(scope.Site.Operation.Syntax);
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

            GuardScope.RanOperationsList ran = scope.CreateRanUpTo(part);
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
                    ran.AddPart(other);
                }
            }

            return ProveLaterGuard(context, scope, start, part, others);
        }

        private static ProofResult ProveLaterGuard(ProofContext context, GuardScope scope, FactState start, FirePart part, FactState others)
        {
            (GuardSite Site, IBlockOperation List, int Index, bool Adjacent)? found = LaterCoveringGuard(context, scope, others, part);
            if (found is not { } later)
            {
                return new ProofResult(ProofStatus.Needed, coverer: null, start);
            }

            // When nothing stands between the two guards and the later condition holds this part again beside others, the repeat there is what is dead, so this one stays.
            if (later.Adjacent && RepeatedAmongOthers(context, start, part, later.Site))
            {
                return new ProofResult(ProofStatus.Needed, coverer: null, start, later.Site);
            }

            string coverer = "the guard '" + later.Site.ConditionText + "' at line " + Line(later.Site);

            // The later guard reads a value that does not exist, or is changed, at this point: it can't stand here.
            if (ReadsValueMadeBetween(later.List, scope.Index, later.Index, later.Site))
            {
                return new ProofResult(ProofStatus.CoveredByGuard, coverer, start, later.Site);
            }

            // The later guard could stand here. When it catches nothing more, the earliest of the two stays and the later one
            // is judged by its own proof; when it catches more, it is the one to move up.
            return Equivalent(context, start, part, later.Site)
                ? new ProofResult(ProofStatus.Needed, coverer: null, start)
                : new ProofResult(ProofStatus.CoveredByMovableGuard, coverer, start, later.Site);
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

            if (made.Count == 0)
            {
                return false;
            }

            foreach (FirePart laterPart in FireParts.Build(later))
            {
                if (ContainsAnySymbol(laterPart.Source, made))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ContainsAnySymbol(IOperation root, HashSet<ISymbol> symbols)
        {
            var state = new SymbolHitState(symbols);
            OperationWalk.Visit(root, ref state, VisitSymbolHit);
            return state.Found;
        }

        private static bool VisitSymbolHit(IOperation node, ref SymbolHitState state)
        {
            if (StatementSafety.SymbolOf(node) is { } symbol && state.Symbols.Contains(symbol))
            {
                state.Found = true;
                return false;
            }

            return true;
        }

        private struct SymbolHitState
        {
            public SymbolHitState(HashSet<ISymbol> symbols)
            {
                Symbols = symbols;
                Found = false;
            }

            public HashSet<ISymbol> Symbols { get; }

            public bool Found { get; set; }
        }

        // True when the later guard, firing, makes this part true: then the two catch the same here.
        private static bool Equivalent(ProofContext context, FactState start, FirePart part, GuardSite later)
        {
            ImmutableArray<FirePart> laterParts = FireParts.Build(later);
            return !laterParts.IsEmpty
                && laterParts.All(laterPart => part.Assume(context, laterPart.Assume(context, start, truth: true), truth: false).IsBottom);
        }

        // Some part of the later guard can be true only when this part is, and another of its parts can be true without it.
        private static bool RepeatedAmongOthers(ProofContext context, FactState start, FirePart part, GuardSite later)
        {
            ImmutableArray<FirePart> laterParts = FireParts.Build(later);
            return !Equivalent(context, start, part, later)
                && laterParts.Any(laterPart => part.Assume(context, laterPart.Assume(context, start, truth: true), truth: false).IsBottom);
        }

        private static ClassOneFinding? Check(ProofContext context, GuardScope scope, FactState start, FirePart part, IReadOnlyList<FirePart> remaining)
        {
            ProofResult result = Prove(context, scope, start, part, remaining);
            switch (result.Status)
            {
                case ProofStatus.Never:
                    return NeverTrue(context, start, part);
                case ProofStatus.Needed:
                    return AlwaysTrue(context, scope, start, part)
                        // The code below ends the same way because of that repeat, so it says nothing about this part.
                        ?? (result.Guard is null ? ExitEquivalence.Check(context, scope, start, part, remaining) : null)
                        ?? ArmAnalysis.Check(context, scope, part, remaining);
                case ProofStatus.CoveredByParts:
                case ProofStatus.CoveredByGuard:
                    return new ClassOneFinding(DiagnosticIds.CoveredByLaterCheck, part, CoveredMessage(part, result, scope.Parts, context.Facts.Context), Removal.Delete,
                        kept: new KeptTest(result.Guard ?? scope.Site, Removed(scope, part, remaining), result.Guard is null ? null : scope.Site.Node));
                case ProofStatus.CoveredByMovableGuard:
                    return new ClassOneFinding(
                        DiagnosticIds.CoveredByLaterCheck,
                        part,
                        "'" + part.Text + "' is covered by " + result.Coverer + ", which reads only values that exist here.",
                        Removal.MoveAndDelete,
                        kept: result.Guard is null ? null : new KeptTest(result.Guard, Removed(scope, part, remaining)));
                default:
                    throw new System.Diagnostics.UnreachableException("A ProofStatus member has no branch here.");
            }
        }

        // This part and the parts that earlier findings of the guard take out.
        private static List<Microsoft.CodeAnalysis.SyntaxNode> Removed(GuardScope scope, FirePart part, IReadOnlyList<FirePart> remaining)
        {
            if (remaining.Count == scope.Parts.Length)
            {
                return new List<Microsoft.CodeAnalysis.SyntaxNode> { part.Syntax };
            }

            var kept = new HashSet<FirePart>(remaining);
            var removed = new List<Microsoft.CodeAnalysis.SyntaxNode>();
            foreach (FirePart other in scope.Parts)
            {
                if (ReferenceEquals(other, part) || !kept.Contains(other))
                {
                    removed.Add(other.Syntax);
                }
            }

            return removed;
        }

        // A type limit says why by itself and asks for nothing to be deleted.
        private static ClassOneFinding NeverTrue(ProofContext context, FactState start, FirePart part)
        {
            if (!start.IsBottom && ProofText.TypeLimitReason(part) is { } typeLimit)
            {
                return new ClassOneFinding(DiagnosticIds.NeverFires, part, "'" + part.Text + "' is never true here: " + typeLimit + ".");
            }

            var reason = start.IsBottom
                ? "'" + part.Text + "' is never reached: the facts before it leave no way to get here."
                : "'" + part.Text + "' is never true here: " + ProofText.Describe(start, context.Facts, new[] { part }) + ".";
            return new ClassOneFinding(DiagnosticIds.NeverFires, part, reason, Removal.Delete);
        }

        // True when the branch the guard takes ends in a jump (return, throw, break, continue, goto) or the guard is a throw helper or a `?? throw`: only
        // then "the code after it never runs" is said of an always-true part.
        private static bool Leaves(GuardSite site) =>
            site.Operation switch
            {
                IConditionalOperation conditional when site.Node is IfStatementSyntax => EndsInJump(site.FiresWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue),
                ICoalesceOperation coalesce => coalesce.WhenNull is IThrowOperation,
                IInvocationOperation => site.Kind == GuardKind.Refuse,
                _ => false,
            };

        private static bool EndsInJump(IOperation? branch)
        {
            IOperation? last = branch is IBlockOperation { Operations: { Length: > 0 } statements } ? statements[statements.Length - 1] : branch;
            return last switch
            {
                IReturnOperation or IThrowOperation or IBranchOperation => true,
                IExpressionStatementOperation { Operation: IThrowOperation } => true,
                _ => false,
            };
        }

        // The mirror of "never true": the part is true in every state that reaches it, so as a check it decides nothing and the code after the
        // guard never runs. The text never advises deleting the guard: removing an always-true `if (...) return` would run the dead code.
        private static ClassOneFinding? AlwaysTrue(ProofContext context, GuardScope scope, FactState start, FirePart part)
        {
            if (!Leaves(scope.Site) || start.IsBottom || !part.Assume(context, start, truth: false).IsBottom)
            {
                return null;
            }

            return new ClassOneFinding(
                DiagnosticIds.AlwaysTrue,
                part,
                "'" + part.Text + "' is always true here: " + ProofText.Describe(start, context.Facts, new[] { part }, observed: false)
                    + ". The code after it never runs.",
                Removal.Unconditional);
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

        private static (GuardSite Site, IBlockOperation List, int Index, bool Adjacent)? LaterCoveringGuard(ProofContext context, GuardScope scope, FactState state, FirePart part)
        {
            GuardAction? action = GuardActions.Of(scope.Site, context.Facts.Context.Compilation);
            if (action is null || scope.List is null || scope.Index < 0 || !GuardActions.ContinuesImmediately(scope.Site))
            {
                return null;
            }

            IReadOnlyList<IOperation> ran = scope.OperationsUpTo(part);
            var written = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            FactState current = state;
            bool adjacent = true;
            for (int index = scope.Index + 1; index < scope.List.Operations.Length; index++)
            {
                IOperation statement = scope.List.Operations[index];
                if (scope.StatementGuards.TryGetValue(statement, out GuardSite? guard))
                {
                    Microsoft.CodeAnalysis.Text.TextSpan guardCondSpan = guard.Node is IfStatementSyntax remIf ? remIf.Condition.Span : guard.Node.Span;
                    if (!context.Facts.IsRemovedConditionSpan(guardCondSpan))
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
                            return (guard, scope.List, index, adjacent);
                        }

                        current = passed;
                        adjacent = false;
                    }

                    continue;
                }

                if ((!action.FallThroughTargets.IsEmpty && TouchesAny(statement, action.FallThroughTargets, ignoreGuardAction: null))
                    || !StatementSafety.IsCarriable(statement, context.Facts.Context, ran, written))
                {
                    return null;
                }

                current = context.Transfer(current, new[] { statement });
                adjacent = false;
            }

            return null;
        }

        private static bool TouchesAny(IOperation operation, ImmutableArray<ISymbol> targets, GuardSite? ignoreGuardAction)
        {
            IOperation? ignoredBranch = ignoreGuardAction?.Operation is IConditionalOperation cond
                ? (ignoreGuardAction.FiresWhenConditionFalse ? cond.WhenFalse : cond.WhenTrue)
                : null;
            var state = new TouchesState(targets, ignoredBranch);
            OperationWalk.Visit(operation, ref state, VisitTouchesTarget);
            return state.Found;
        }

        private static bool VisitTouchesTarget(IOperation node, ref TouchesState state)
        {
            if (state.IgnoredBranch is not null && state.IgnoredBranch.Syntax.Span.Contains(node.Syntax.Span))
            {
                return true;
            }

            if (StatementSafety.SymbolOf(node) is { } sym && state.Targets.Contains(sym, SymbolEqualityComparer.Default))
            {
                state.Found = true;
                return false;
            }

            return true;
        }

        private struct TouchesState
        {
            public TouchesState(ImmutableArray<ISymbol> targets, IOperation? ignoredBranch)
            {
                Targets = targets;
                IgnoredBranch = ignoredBranch;
                Found = false;
            }

            public ImmutableArray<ISymbol> Targets { get; }

            public IOperation? IgnoredBranch { get; }

            public bool Found { get; set; }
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
            GuardAction? laterAction = GuardActions.Of(guard, context.Facts.Context.Compilation);
            if (laterAction is null
                || !string.Equals(laterAction.Key, earlyAction.Key, System.StringComparison.Ordinal)
                || laterAction.ReadSymbols.Any(written.Contains)
                || !GuardActions.ContinuesImmediately(guard))
            {
                return null;
            }

            ImmutableArray<FirePart> parts = FireParts.Build(guard);
            if (parts.IsEmpty || !parts.All(part => StatementSafety.IsQuietCondition(part.Source, ran, written, context.Facts.Context.Compilation)))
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

        private static ImmutableArray<ClassOneFinding>? TryProveValidityMaskCovering(ProofContext context, GuardScope scope, FactState start)
        {
            if (scope.Parts.IsEmpty
                || scope.List is not { Parent: IForLoopOperation forLoop }
                || scope.Index < 0
                || scope.Site.Operation is not IConditionalOperation conditional
                || !GuardActions.ContinuesImmediately(scope.Site)
                || !scope.Parts.All(part => IsPureFloatConditionPart(part.Source)))
            {
                return null;
            }

            IOperation? branch = scope.Site.FiresWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
            if (!TryExtractEarlyMaskContinue(branch, out ISymbol? maskSymbol, out IOperation? maskIndex, out bool maskConstant)
                || maskSymbol is null
                || maskIndex is null
                || StatementSafety.SymbolOf(FactContext.Unwrap(maskIndex)) is not { } indexSymbol)
            {
                return null;
            }

            IReadOnlyList<IOperation> allGuardOps = scope.AllPartOperations;
            if (!TryFindLaterMaskAssignment(scope, context.Facts.Context, allGuardOps, maskSymbol, maskIndex, out int maskStmtIndex, out IOperation? maskExpr, out HashSet<ISymbol> writtenBeforeMask)
                || maskExpr is null
                || !TrailingOutputWritesAreSafe(scope, maskStmtIndex, forLoop, context.Facts, start, allGuardOps, maskSymbol, maskIndex, indexSymbol, writtenBeforeMask))
            {
                return null;
            }

            long expectedBit = maskConstant ? 1 : 0;
            if (!EveryPartImpliesMaskValue(context, scope, start, maskStmtIndex, maskExpr, expectedBit))
            {
                return null;
            }

            string line = (scope.List.Operations[maskStmtIndex].Syntax.GetLocation().GetLineSpan().StartLinePosition.Line + 1).ToString(CultureInfo.InvariantCulture);
            return scope.Parts
                .Select(part => new ClassOneFinding(
                    DiagnosticIds.CoveredByLaterCheck,
                    part,
                    "'" + part.Text + "' is covered by the assignment at line " + line + ": when it is true, that assignment writes the same validity value.",
                    Removal.Delete))
                .ToImmutableArray();
        }

        private static bool IsPureFloatConditionPart(IOperation part)
        {
            var state = new PureFloatConditionState(isPure: true);
            OperationWalk.Visit(part, ref state, VisitPureFloatConditionNode);
            return state.IsPure && state.HasFloat;
        }

        private static bool VisitPureFloatConditionNode(IOperation node, ref PureFloatConditionState state)
        {
            bool pure = node switch
            {
                IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } => true,
                IInvocationOperation call => call.TargetMethod.ContainingType.SpecialType is SpecialType.System_Double or SpecialType.System_Single
                    && call.TargetMethod.Name is "IsFinite" or "IsNaN" or "IsInfinity" or "IsPositiveInfinity" or "IsNegativeInfinity",
                IBinaryOperation cmp when FactRelations.IsComparison(cmp.OperatorKind) =>
                    FactTypes.FamilyOf(cmp.LeftOperand.Type) == FactFamily.Float && FactTypes.FamilyOf(cmp.RightOperand.Type) == FactFamily.Float,
                _ => true,
            };
            if (!pure)
            {
                state.IsPure = false;
                return false;
            }

            if (!state.HasFloat
                && ((node is IInvocationOperation c && FactTypes.FamilyOf(c.Arguments.FirstOrDefault()?.Value.Type) == FactFamily.Float)
                    || (node is IBinaryOperation b && FactTypes.FamilyOf(b.LeftOperand.Type) == FactFamily.Float)))
            {
                state.HasFloat = true;
            }

            return true;
        }

        private struct PureFloatConditionState
        {
            public PureFloatConditionState(bool isPure)
            {
                IsPure = isPure;
                HasFloat = false;
            }

            public bool IsPure { get; set; }

            public bool HasFloat { get; set; }
        }

        private static bool TryExtractEarlyMaskContinue(IOperation? branch, out ISymbol? maskSymbol, out IOperation? maskIndex, out bool maskConstant)
        {
            maskSymbol = null;
            maskIndex = null;
            maskConstant = false;
            if (branch is not IBlockOperation { Operations: [IExpressionStatementOperation { Operation: ISimpleAssignmentOperation assign }, IBranchOperation { BranchKind: BranchKind.Continue }] }
                || assign.Value.ConstantValue is not { HasValue: true, Value: bool constantBool }
                || !TryExtractElementAccess(assign.Target, out maskSymbol, out maskIndex))
            {
                return false;
            }

            maskConstant = constantBool;
            return true;
        }

        private static bool TryExtractElementAccess(IOperation target, out ISymbol? containerSymbol, out IOperation? indexExpr)
        {
            containerSymbol = null;
            indexExpr = null;
            switch (FactContext.Unwrap(target))
            {
                case IArrayElementReferenceOperation { ArrayReference.Type: IArrayTypeSymbol { IsSZArray: true } } arrayEl:
                    containerSymbol = StatementSafety.SymbolOf(FactContext.Unwrap(arrayEl.ArrayReference));
                    indexExpr = arrayEl.Indices[0];
                    return containerSymbol is not null;
                case IPropertyReferenceOperation spanEl when FactContext.IsSpanIndexer(spanEl) && spanEl.Instance is { } inst:
                    containerSymbol = StatementSafety.SymbolOf(FactContext.Unwrap(inst));
                    indexExpr = spanEl.Arguments[0].Value;
                    return containerSymbol is not null;
                default:
                    return false;
            }
        }

        private static bool TryFindLaterMaskAssignment(
            GuardScope scope,
            FactContext factContext,
            IReadOnlyList<IOperation> allGuardOps,
            ISymbol maskSymbol,
            IOperation maskIndex,
            out int maskStmtIndex,
            out IOperation? maskExpr,
            out HashSet<ISymbol> written)
        {
            maskStmtIndex = -1;
            maskExpr = null;
            var seenWrites = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            written = seenWrites;
            if (scope.List is null)
            {
                return false;
            }

            for (int i = scope.Index + 1; i < scope.List.Operations.Length; i++)
            {
                IOperation stmt = scope.List.Operations[i];
                if (stmt is IExpressionStatementOperation { Operation: ISimpleAssignmentOperation assign }
                    && TryExtractElementAccess(assign.Target, out ISymbol? targetContainer, out IOperation? targetIndex)
                    && SymbolEqualityComparer.Default.Equals(targetContainer, maskSymbol)
                    && targetIndex is not null
                    && Microsoft.CodeAnalysis.CSharp.SyntaxFactory.AreEquivalent(targetIndex.Syntax, maskIndex.Syntax, topLevel: false))
                {
                    if (seenWrites.Contains(maskSymbol)
                        || (seenWrites.Count > 0 && ContainsAnySymbol(maskIndex, seenWrites))
                        || !StatementSafety.IsQuietCondition(assign.Value, allGuardOps, seenWrites, factContext.Compilation))
                    {
                        return false;
                    }

                    maskStmtIndex = i;
                    maskExpr = assign.Value;
                    return true;
                }

                if (!StatementSafety.IsCarriable(stmt, factContext, allGuardOps, seenWrites))
                {
                    return false;
                }
            }

            return false;
        }

        private static bool TrailingOutputWritesAreSafe(
            GuardScope scope,
            int maskStmtIndex,
            IForLoopOperation forLoop,
            MethodFacts facts,
            FactState start,
            IReadOnlyList<IOperation> allGuardOps,
            ISymbol maskSymbol,
            IOperation maskIndex,
            ISymbol indexSymbol,
            HashSet<ISymbol> writtenBeforeMask)
        {
            if (scope.List is null || writtenBeforeMask.Contains(indexSymbol) || facts.Evaluate(start, maskIndex).Range.Lo is not >= 0)
            {
                return false;
            }

            var guardReadSymbols = new HashSet<ISymbol>(
                allGuardOps.Select(StatementSafety.SymbolOf).Where(s => s is not null).OfType<ISymbol>(),
                SymbolEqualityComparer.Default);
            var written = new HashSet<ISymbol>(writtenBeforeMask, SymbolEqualityComparer.Default);
            for (int i = maskStmtIndex + 1; i < scope.List.Operations.Length; i++)
            {
                if (scope.List.Operations[i] is not IExpressionStatementOperation { Operation: ISimpleAssignmentOperation assign }
                    || !TryExtractElementAccess(assign.Target, out ISymbol? outSymbol, out IOperation? outIndex)
                    || outSymbol is null
                    || outIndex is null
                    || SymbolEqualityComparer.Default.Equals(outSymbol, maskSymbol)
                    || guardReadSymbols.Contains(outSymbol)
                    || written.Contains(outSymbol)
                    || !Microsoft.CodeAnalysis.CSharp.SyntaxFactory.AreEquivalent(outIndex.Syntax, maskIndex.Syntax, topLevel: false)
                    || !StatementSafety.IsQuietCondition(assign.Value, allGuardOps, written, context.Facts.Context.Compilation)
                    || !IsNonNullAndBoundedByLoop(forLoop, assign.Target, outSymbol, indexSymbol, facts, start))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsNonNullAndBoundedByLoop(
            IForLoopOperation forLoop,
            IOperation targetElement,
            ISymbol outSymbol,
            ISymbol indexSymbol,
            MethodFacts facts,
            FactState start)
        {
            IOperation? container = FactContext.Unwrap(targetElement) switch
            {
                IArrayElementReferenceOperation arr => arr.ArrayReference,
                IPropertyReferenceOperation prop => prop.Instance,
                _ => null,
            };
            return container is not null
                && (container.Type is not { IsValueType: false } || facts.Evaluate(start, container).Nullness == NullState.NotNull)
                && LoopConditionBoundsIndex(forLoop.Condition, indexSymbol, outSymbol);
        }

        private static bool LoopConditionBoundsIndex(IOperation? condition, ISymbol indexSymbol, ISymbol containerSymbol)
        {
            if (condition is null)
            {
                return false;
            }

            IOperation unwrapped = FactContext.Unwrap(condition);
            if (unwrapped is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } andOp)
            {
                return LoopConditionBoundsIndex(andOp.LeftOperand, indexSymbol, containerSymbol)
                    || LoopConditionBoundsIndex(andOp.RightOperand, indexSymbol, containerSymbol);
            }

            if (unwrapped is not IBinaryOperation cmp)
            {
                return false;
            }

            return (cmp.OperatorKind == BinaryOperatorKind.LessThan && IsSymbolRef(cmp.LeftOperand, indexSymbol) && IsLengthOf(cmp.RightOperand, containerSymbol))
                || (cmp.OperatorKind == BinaryOperatorKind.GreaterThan && IsLengthOf(cmp.LeftOperand, containerSymbol) && IsSymbolRef(cmp.RightOperand, indexSymbol));
        }

        private static bool IsSymbolRef(IOperation operand, ISymbol expected) =>
            StatementSafety.SymbolOf(FactContext.Unwrap(operand)) is { } actual && SymbolEqualityComparer.Default.Equals(actual, expected);

        private static bool IsLengthOf(IOperation operand, ISymbol containerSymbol) =>
            FactContext.Unwrap(operand) is IPropertyReferenceOperation { Instance: { } inst } lengthProperty
            && WellKnown.IsMeasure(lengthProperty.Property, inst.Type ?? operand.Type, WellKnown.CompilationOf(operand), countToo: false)
            && IsSymbolRef(inst, containerSymbol);

        private static bool EveryPartImpliesMaskValue(
            ProofContext context,
            GuardScope scope,
            FactState start,
            int maskStmtIndex,
            IOperation maskExpr,
            long expectedBit)
        {
            if (scope.List is null)
            {
                return false;
            }

            FactState priorFalse = start;
            foreach (FirePart part in scope.Parts)
            {
                FactState current = part.Assume(context, priorFalse, truth: true);
                if (!current.IsBottom)
                {
                    for (int i = scope.Index + 1; i < maskStmtIndex; i++)
                    {
                        current = context.Transfer(current, new[] { scope.List.Operations[i] });
                    }

                    Interval evaluated = context.Facts.Evaluate(current, maskExpr).Range;
                    if (!evaluated.IsPoint || evaluated.Lo != expectedBit)
                    {
                        return false;
                    }
                }

                priorFalse = part.Assume(context, priorFalse, truth: false);
            }

            return true;
        }
    }
}
