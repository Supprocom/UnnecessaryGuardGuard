using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// UGG2002 inside one method: two or more guards with the same condition on the same values, where every path from
    /// their nearest common dominator reaches one of them.
    /// </summary>
    internal static class SameGuardInMethod
    {
        public static void Run(GuardBlock block, HashSet<GuardSite> reported, Action<GuardSite, string> report)
        {
            var names = new Dictionary<ISymbol, string>(SymbolEqualityComparer.Default);
            string Name(ISymbol symbol)
            {
                if (!names.TryGetValue(symbol, out var name))
                {
                    name = "v" + names.Count.ToString(CultureInfo.InvariantCulture);
                    names.Add(symbol, name);
                }

                return name;
            }

            // UGG override: UGG7001
            // Why: two guards are the least that can repeat: the meaning of "same guard again".
            var groups = block.Guards
                .Where(guard => !GuardBlock.IsNested(guard) && IsStatementGuard(guard))
                .Select(guard => (Guard: guard, Shape: GuardShape.Of(guard, Name)))
                .Where(item => item.Shape is not null)
                .GroupBy(item => item.Shape, StringComparer.Ordinal)
                .Where(group => group.Count() >= 2)
                .ToList();
            if (groups.Count == 0)
            {
                return;
            }

            var flow = GuardFlow.Create(block.Block);
            if (flow is null)
            {
                return;
            }

            var written = WrittenSymbols.Of(block.Block);
            foreach (var group in groups)
            {
                Check(block.Block, group.Select(item => item.Guard).ToList(), flow, written, reported, report);
            }
        }

        internal static bool IsStatementGuard(GuardSite guard) =>
            guard.Node is IfStatementSyntax
            || guard.Operation is IInvocationOperation { Parent: IExpressionStatementOperation };

        internal static SyntaxNode? ProtectedRegionOf(SyntaxNode node)
        {
            for (SyntaxNode? current = node; current is not null; current = current.Parent)
            {
                if (current is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax)
                {
                    return null;
                }

                if (current is CatchClauseSyntax or FinallyClauseSyntax)
                {
                    return current;
                }

                if (current.Parent is TryStatementSyntax tryStatement && ReferenceEquals(tryStatement.Block, current))
                {
                    return current;
                }
            }

            return null;
        }

        internal static bool LocalIsInScopeAt(ILocalSymbol local, SyntaxNode target)
        {
            if (local.DeclaringSyntaxReferences.Length == 0)
            {
                return false;
            }

            SyntaxNode declaration = local.DeclaringSyntaxReferences[0].GetSyntax();
            if (declaration.Span.End > target.SpanStart)
            {
                return false;
            }

            for (SyntaxNode? scope = declaration.Parent; scope is not null; scope = scope.Parent)
            {
                if (scope is BlockSyntax or BaseMethodDeclarationSyntax or LocalFunctionStatementSyntax or AnonymousFunctionExpressionSyntax)
                {
                    return scope.Span.Contains(target.Span);
                }
            }

            return false;
        }

        private static void Check(
            IOperation root,
            List<GuardSite> guards,
            GuardFlow flow,
            HashSet<ISymbol> written,
            HashSet<GuardSite> reported,
            Action<GuardSite, string> report)
        {
            var groupOperations = new HashSet<IOperation>(guards.Select(guard => guard.Operation));
            HashSet<ISymbol>? writtenOutsideGroup = null;
            if (!guards.All(guard => IsStable(root, guard, groupOperations, written, ref writtenOutsideGroup)))
            {
                return;
            }

            var places = guards.Select(guard => flow.BlockOf(GuardBlock.ConditionSpan(guard))).ToList();
            var stops = new HashSet<int>();
            foreach (var place in places)
            {
                if (place is not { } block)
                {
                    return;
                }

                stops.Add(block);
            }

            // UGG override: UGG7001
            // Why: two guards are the least that can repeat: the meaning of "same guard again".
            if (stops.Count < 2 || flow.NearestCommonDominator(stops.ToList()) is not { } dominator || stops.Contains(dominator)
                || flow.CanFinishAvoiding(dominator, stops))
            {
                return;
            }

            SyntaxNode targetNode = flow.BranchPointOf(dominator);
            if (!CanPlaceAt(root, guards, targetNode))
            {
                return;
            }

            var point = PlacementArea.Where(targetNode);
            foreach (var guard in guards)
            {
                if (reported.Add(guard))
                {
                    var others = string.Join(", ", guards.Where(other => other != guard).Select(other => PlacementArea.Where(other.Location)));
                    report(guard, string.Format(
                        CultureInfo.InvariantCulture,
                        "The same test stands at {0}, and every path from {1} reaches one of them. One test at {1} does the work of all.",
                        others,
                        point));
                }
            }
        }

        private static bool CanPlaceAt(IOperation root, List<GuardSite> guards, SyntaxNode targetNode)
        {
            SyntaxNode? targetRegion = ProtectedRegionOf(targetNode);
            foreach (var guard in guards)
            {
                // UGG override: UGG3002
                // Drop: a duplicate guard in a different try, catch or finally region than the target is not merged.
                // Trace: moving it across a protected region changes which handler sees its throw; it stays and is reported as it is today, and UGG says less, never more.
                if (!ReferenceEquals(ProtectedRegionOf(guard.Node), targetRegion))
                {
                    return false;
                }

                if (GuardShape.BranchTargetSpan(guard) is { } branchTarget && !branchTarget.Contains(targetNode.Span))
                {
                    return false;
                }

                foreach (var symbol in SymbolsUsedByGuard(guard))
                {
                    if (symbol is ILocalSymbol local && !LocalIsInScopeAt(local, targetNode))
                    {
                        return false;
                    }
                }

                if (HasPreGuardSideEffect(guard, targetNode))
                {
                    return false;
                }
            }

            if (AssignmentTargetOf(guards[0]) is { } assignedTarget)
            {
                int maxGuardEnd = guards.Max(guard => guard.Node.Span.End);
                var groupOperations = new HashSet<IOperation>(guards.Select(guard => guard.Operation));
                foreach (var node in root.DescendantsAndSelf())
                {
                    // UGG override: UGG3002
                    // Drop: reads inside the duplicate guards themselves are not counted as reads of the assigned target.
                    // Trace: the merge removes those guards, so a read inside one is gone after it; only reads outside them can see the value early.
                    if (groupOperations.Any(op => op.Syntax.Span.Contains(node.Syntax.Span)))
                    {
                        continue;
                    }

                    if (node.Syntax.SpanStart >= targetNode.SpanStart
                        && node.Syntax.Span.End <= maxGuardEnd
                        && SymbolOf(node) is { } read
                        && SymbolEqualityComparer.Default.Equals(read, assignedTarget))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static bool HasPreGuardSideEffect(GuardSite guard, SyntaxNode targetNode)
        {
            for (IOperation? current = guard.Operation;
                current is not null && targetNode.Span.Contains(current.Syntax.Span) && current.Syntax.Span != targetNode.Span;
                current = current.Parent)
            {
                if (current.Parent is IBlockOperation block)
                {
                    foreach (IOperation sibling in block.Operations)
                    {
                        if (ReferenceEquals(sibling, current) || sibling.Syntax.SpanStart >= current.Syntax.SpanStart)
                        {
                            break;
                        }

                        if (!UnnecessaryGuardGuard.ClassOne.StatementSafety.IsStraightLine(sibling) || StatementHasSideEffectOrThrow(sibling))
                        {
                            return true;
                        }
                    }
                }
                else if (current.Parent is ISwitchCaseOperation switchCase)
                {
                    foreach (IOperation sibling in switchCase.Body)
                    {
                        if (ReferenceEquals(sibling, current) || sibling.Syntax.SpanStart >= current.Syntax.SpanStart)
                        {
                            break;
                        }

                        if (!UnnecessaryGuardGuard.ClassOne.StatementSafety.IsStraightLine(sibling) || StatementHasSideEffectOrThrow(sibling))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static bool StatementHasSideEffectOrThrow(IOperation statement)
        {
            foreach (IOperation node in statement.DescendantsAndSelf())
            {
                if (UnnecessaryGuardGuard.ClassOne.StatementSafety.CanThrow(node))
                {
                    return true;
                }

                switch (node)
                {
                    case IInvocationOperation invocation when !PureCalls.IsAllowed(invocation):
                    case IObjectCreationOperation or IArrayCreationOperation or IDynamicInvocationOperation or IDynamicObjectCreationOperation:
                    case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out }:
                        return true;
                    case IAssignmentOperation assignment when assignment.Target is not ILocalReferenceOperation:
                    case IIncrementOrDecrementOperation increment when increment.Target is not ILocalReferenceOperation:
                        return true;
                    default:
                        break;
                }
            }

            return false;
        }

        // The condition and action have no side effect and read only values nothing in the method writes.
        private static bool IsStable(
            IOperation root,
            GuardSite guard,
            HashSet<IOperation> groupOperations,
            HashSet<ISymbol> written,
            ref HashSet<ISymbol>? writtenOutsideGroup)
        {
            var reads = ConditionReads.Of(guard);
            if (!reads.IsPure || reads.ReadsFieldOrProperty || reads.Symbols.Any(written.Contains) || reads.ArrayElementTypes.Count != 0)
            {
                return false;
            }

            ISymbol? assignedTarget = AssignmentTargetOf(guard);
            if (assignedTarget is not null)
            {
                writtenOutsideGroup ??= WrittenSymbols.Of(root, groupOperations);
                if (writtenOutsideGroup.Contains(assignedTarget))
                {
                    return false;
                }
            }

            foreach (var symbol in ActionReadSymbols(guard))
            {
                if (symbol is IFieldSymbol { IsReadOnly: false } or IPropertySymbol)
                {
                    return false;
                }

                // UGG override: UGG3002
                // Drop: a guard whose action reads a symbol that is written elsewhere in the method is not merged.
                // Trace: at the new place the action could read a different value; the guards stay and are reported as they are today, and UGG says less, never more.
                if (written.Contains(symbol))
                {
                    return false;
                }
            }

            return true;
        }

        private static ISymbol? AssignmentTargetOf(GuardSite guard) =>
            guard.Kind == GuardKind.Replace
            && GuardShape.DivertingStatement(guard) is IExpressionStatementOperation { Operation: ISimpleAssignmentOperation assignment }
                ? SymbolOf(assignment.Target)
                : null;

        private static IEnumerable<ISymbol> SymbolsUsedByGuard(GuardSite guard)
        {
            foreach (var symbol in ConditionReads.Of(guard).Symbols)
            {
                yield return symbol;
            }

            if (AssignmentTargetOf(guard) is { } target)
            {
                yield return target;
            }

            foreach (var symbol in ActionReadSymbols(guard))
            {
                yield return symbol;
            }
        }

        private static IEnumerable<ISymbol> ActionReadSymbols(GuardSite guard)
        {
            IOperation? actionValue = GuardShape.DivertingStatement(guard) switch
            {
                IReturnOperation { ReturnedValue: { } returned } => returned,
                IExpressionStatementOperation { Operation: ISimpleAssignmentOperation assignment } => assignment.Value,
                IThrowOperation { Exception: { } exception } => exception,
                _ => null,
            };
            if (actionValue is null)
            {
                yield break;
            }

            foreach (var node in actionValue.DescendantsAndSelf())
            {
                if (!node.ConstantValue.HasValue && SymbolOf(node) is { } symbol)
                {
                    yield return symbol;
                }
            }
        }

        private static ISymbol? SymbolOf(IOperation operation) =>
            operation switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                IFieldReferenceOperation field => field.Field.OriginalDefinition,
                IPropertyReferenceOperation property => property.Property.OriginalDefinition,
                _ => null,
            };
    }
}
