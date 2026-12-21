using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Exclusion (i) of the skip rule, "other code handles what it skips": is what the exit bypasses handled by an earlier pass of the
    /// same method (a set, map, array, watermark or flag it fills or advances and the condition tests), by the condition's own call, by
    /// the branch's own work before it leaves, by a later loop over the same collection, or by a count taken before the exit? Each
    /// answer is read in the code; nothing is assumed from a name.
    /// </summary>
    internal static class OtherCodeHandles
    {
        /// <summary>The way other code handles the input the exit of <paramref name="conditional"/> skips, or <see cref="HandledBy.None"/>.</summary>
        /// <param name="compilation">The compilation, to follow callees to the cross-method depth.</param>
        /// <param name="conditional">The if whose branch exits.</param>
        /// <param name="exitingBranch">The branch (arm) that leaves: a return, continue or break, with whatever precedes it.</param>
        /// <param name="bypassedRegion">What the exit bypasses (<c>GuardWalker.RegionOf</c>).</param>
        public static HandledBy Find(Compilation compilation, IConditionalOperation conditional, IOperation exitingBranch, IReadOnlyList<IOperation> bypassedRegion) =>
            All(compilation, conditional, exitingBranch, bypassedRegion).FirstOrDefault();

        /// <summary>Every way other code handles the input, in the order <see cref="Find"/> tries them (empty when none does).</summary>
        public static IEnumerable<HandledBy> All(Compilation compilation, IConditionalOperation conditional, IOperation exitingBranch, IReadOnlyList<IOperation> bypassedRegion)
        {
            var scope = StateWrites.ScopeOf(conditional);
            var writes = StateWrites.Of(scope, conditional.Condition);
            var shapes = new (HandledBy Shape, System.Func<bool> Holds)[]
            {
                (HandledBy.SetFilledByTheTest, () => TestsAndFillsASet(conditional)),
                (HandledBy.StateAdvancedByTheMethod, () => TestsStateTheMethodAdvances(compilation, conditional, scope, writes)),
                (HandledBy.TheConditionDoesTheWork, () => ConditionDoesTheWork(compilation, conditional.Condition)),
                (HandledBy.BranchOwnWork, () => BranchDoesOwnWork(exitingBranch)),
                (HandledBy.LaterLoopOverTheSame, () => LaterLoopHandles(conditional, scope)),
                (HandledBy.CountedBeforeTheExit, () => CountedBefore(conditional, scope, writes, bypassedRegion)),
                (HandledBy.BitmaskSetByTheMethod, () => TestsABitSetByTheMethod(conditional, scope)),
                (HandledBy.LaterCallIteratesTheSame, () => LaterCallIteratesTheSame(compilation, conditional, scope)),
                (HandledBy.EntriesWrittenExplicitly, () => EntriesWrittenBefore(conditional, scope, writes, bypassedRegion)),
                (HandledBy.AnotherMethodHandlesTheKind, () => AnotherMethodHandlesTheKind(compilation, conditional)),
                (HandledBy.EveryCallerProcessedItFirst, () => CallerProcessing.EveryCallerProcessedItFirst(compilation, conditional)),
                (HandledBy.AnotherLoopConsumesTheElements, () => OwnLoopIsConsumedElsewhere(compilation, conditional, scope)),
            };
            foreach (var (shape, holds) in shapes)
            {
                if (holds())
                {
                    yield return shape;
                }
            }
        }

        // `mask & bit`, `(mask >> n) & 1` in the condition, and `mask | bit` or `mask |= bit` elsewhere in the method.
        private static bool TestsABitSetByTheMethod(IConditionalOperation conditional, IOperation scope)
        {
            var masks = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (var and in conditional.Condition.DescendantsAndSelf().OfType<IBinaryOperation>().Where(binary => binary.OperatorKind == BinaryOperatorKind.And))
            {
                foreach (var side in new[] { and.LeftOperand, and.RightOperand })
                {
                    var stripped = StateWrites.Strip(side);
                    if (stripped is IBinaryOperation { OperatorKind: BinaryOperatorKind.RightShift or BinaryOperatorKind.LeftShift } shift)
                    {
                        stripped = StateWrites.Strip(shift.LeftOperand) is ILiteralOperation ? StateWrites.Strip(shift.RightOperand) : StateWrites.Strip(shift.LeftOperand);
                    }

                    if (stripped is ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation)
                    {
                        masks.UnionWith(StateWrites.Referenced(stripped));
                    }
                }
            }

            if (masks.Count == 0)
            {
                return false;
            }

            return scope.DescendantsAndSelf().Any(node =>
                !StateWrites.IsInside(node, conditional.Condition)
                && ((node is IBinaryOperation { OperatorKind: BinaryOperatorKind.Or } orOperation
                        && (StateWrites.Referenced(orOperation.LeftOperand).Any(masks.Contains) || StateWrites.Referenced(orOperation.RightOperand).Any(masks.Contains)))
                    || (node is ICompoundAssignmentOperation { OperatorKind: BinaryOperatorKind.Or } compound && StateWrites.Referenced(compound.Target).Any(masks.Contains))));
        }

        // A call after the loop is given the collection the loop goes over, and the callee goes over that parameter in a loop of its own.
        private static bool LaterCallIteratesTheSame(Compilation compilation, IConditionalOperation conditional, IOperation scope)
        {
            var loop = EnclosingLoops(conditional, scope).FirstOrDefault();
            if (loop is null)
            {
                return false;
            }

            var collections = loop is IForEachLoopOperation forEach
                ? StateWrites.Referenced(forEach.Collection).ToList()
                : StateWrites.Referenced(loop.Body).Where(IsIndexable).ToList();
            foreach (var call in scope.DescendantsAndSelf().OfType<IInvocationOperation>().Where(call => call.Syntax.SpanStart >= loop.Syntax.Span.End))
            {
                foreach (var argument in call.Arguments.Where(argument => StateWrites.Referenced(argument.Value).Any(symbol => collections.Contains(symbol, SymbolEqualityComparer.Default)) && argument.Parameter is not null))
                {
                    if (SiteColumnRules.CanInspectHelperBody(compilation, call.TargetMethod, out var body)
                        && body is not null
                        && body.DescendantsAndSelf().OfType<ILoopOperation>().Any(inner =>
                            inner.DescendantsAndSelf().Any(node => node is IParameterReferenceOperation parameter && SymbolEqualityComparer.Default.Equals(parameter.Parameter.OriginalDefinition, argument.Parameter!.OriginalDefinition))))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool IsIndexable(ISymbol symbol)
        {
            var type = symbol switch
            {
                ILocalSymbol local => local.Type,
                IParameterSymbol parameter => parameter.Type,
                IFieldSymbol field => field.Type,
                IPropertySymbol property => property.Type,
                _ => null,
            };
            return type is IPointerTypeSymbol or IArrayTypeSymbol
                || (type is not null && type.SpecialType != SpecialType.System_String && type.AllInterfaces.Any(contract => contract.SpecialType == SpecialType.System_Collections_IEnumerable));
        }

        // The condition says `i == k`; before the loop the method writes an element of a container with an index that uses k, and the loop's bypassed code writes that container too.
        private static bool EntriesWrittenBefore(IConditionalOperation conditional, IOperation scope, List<StateWrite> writes, IReadOnlyList<IOperation> region)
        {
            var loop = EnclosingLoops(conditional, scope).FirstOrDefault();
            if (loop is null)
            {
                return false;
            }

            var loopVariables = new HashSet<ISymbol>(loop.Locals, SymbolEqualityComparer.Default);
            var keys = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (var equals in conditional.Condition.DescendantsAndSelf().OfType<IBinaryOperation>().Where(binary => binary.OperatorKind == BinaryOperatorKind.Equals))
            {
                var left = StateWrites.Referenced(equals.LeftOperand).ToList();
                var right = StateWrites.Referenced(equals.RightOperand).ToList();
                if (left.Any(loopVariables.Contains))
                {
                    keys.UnionWith(right.Where(symbol => !loopVariables.Contains(symbol)));
                }
                else if (right.Any(loopVariables.Contains))
                {
                    keys.UnionWith(left.Where(symbol => !loopVariables.Contains(symbol)));
                }
            }

            if (keys.Count == 0)
            {
                return false;
            }

            var regionContainers = region.SelectMany(root => StateWrites.Of(root, null)).Where(write => write.Content).Select(write => write.Symbol).ToList();
            return writes.Any(write =>
                write.Content
                && write.Node.Syntax.Span.End <= loop.Syntax.SpanStart
                && regionContainers.Contains(write.Symbol, SymbolEqualityComparer.Default)
                && write.Node is IAssignmentOperation { Target: { } target }
                && IndexOf(target) is { } index
                && StateWrites.Referenced(index).Any(keys.Contains));
        }

        private static IOperation? IndexOf(IOperation target) =>
            StateWrites.Strip(target) switch
            {
                IArrayElementReferenceOperation element => element.Indices.FirstOrDefault(),
                IPropertyReferenceOperation { Property.IsIndexer: true } indexer => indexer.Arguments.FirstOrDefault()?.Value,
                _ => null,
            };

        // Another method of the same type tests the same predicate the condition calls, and its branch reports, throws, logs or writes.
        private static bool AnotherMethodHandlesTheKind(Compilation compilation, IConditionalOperation conditional)
        {
            var predicates = KindsTested(conditional.Condition);
            if (predicates.Count == 0 || conditional.SemanticModel is not { } model)
            {
                return false;
            }

            var own = model.GetEnclosingSymbol(conditional.Syntax.SpanStart) as IMethodSymbol;
            var type = own?.ContainingType;
            if (own is null || type is null)
            {
                return false;
            }

            foreach (var syntaxReference in type.DeclaringSyntaxReferences)
            {
                var declaration = syntaxReference.GetSyntax();
                var otherModel = compilation.GetSemanticModel(declaration.SyntaxTree);
                foreach (var member in declaration.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.BaseMethodDeclarationSyntax>())
                {
                    if (otherModel.GetDeclaredSymbol(member) is not IMethodSymbol method || SymbolEqualityComparer.Default.Equals(method.OriginalDefinition, own.OriginalDefinition))
                    {
                        continue;
                    }

                    var body = otherModel.GetOperation(member);
                    if (body is null)
                    {
                        continue;
                    }

                    foreach (var other in body.DescendantsAndSelf().OfType<IConditionalOperation>())
                    {
                        if (KindsTested(other.Condition).Any(kind => predicates.Contains(kind, SymbolEqualityComparer.Default))
                            && (BranchDoesOwnWork(other.WhenTrue) || (other.WhenFalse is not null && BranchDoesOwnWork(other.WhenFalse))))
                        {
                            return IsReached(compilation, type, method);
                        }
                    }
                }
            }

            return false;
        }

        // What a condition tests the input for: the boolean helpers it calls and the types it asks about (is T, is T x).
        private static List<ISymbol> KindsTested(IOperation condition)
        {
            var kinds = new List<ISymbol>();
            foreach (var node in condition.DescendantsAndSelf())
            {
                switch (node)
                {
                    case IInvocationOperation call when call.TargetMethod.ReturnType.SpecialType == SpecialType.System_Boolean:
                        kinds.Add(call.TargetMethod.OriginalDefinition);
                        break;
                    case IIsTypeOperation isType:
                        kinds.Add(isType.TypeOperand.OriginalDefinition);
                        break;
                    case IDeclarationPatternOperation { MatchedType: { } declared }:
                        kinds.Add(declared.OriginalDefinition);
                        break;
                    case ITypePatternOperation typed:
                        kinds.Add(typed.MatchedType.OriginalDefinition);
                        break;
                    default:
                        break;
                }
            }

            return kinds;
        }

        // Reached from the type's entry points: a public, protected, internal or override member, or one some member of the type calls.
        private static bool IsReached(Compilation compilation, INamedTypeSymbol type, IMethodSymbol method)
        {
            if (method.DeclaredAccessibility is Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal or Accessibility.Internal || method.IsOverride)
            {
                return true;
            }

            foreach (var syntaxReference in type.DeclaringSyntaxReferences)
            {
                var declaration = syntaxReference.GetSyntax();
                var model = compilation.GetSemanticModel(declaration.SyntaxTree);
                if (declaration.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.InvocationExpressionSyntax>()
                    .Any(call => SymbolEqualityComparer.Default.Equals((model.GetSymbolInfo(call).Symbol as IMethodSymbol)?.OriginalDefinition, method.OriginalDefinition)))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool OwnLoopIsConsumedElsewhere(Compilation compilation, IConditionalOperation conditional, IOperation scope) =>
            StateWrites.EnclosingLoops(conditional, scope).OfType<IForEachLoopOperation>().FirstOrDefault() is { } own
            && SkippedElementFate.ConsumedByAnotherLoop(compilation, own);

        // `!seen.Add(x)`: the test is the fill.
        private static bool TestsAndFillsASet(IConditionalOperation conditional) =>
            conditional.Condition.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call =>
                call.Instance is not null && StateWrites.AddsAndSaysSo(call));

        private static bool TestsStateTheMethodAdvances(Compilation compilation, IConditionalOperation conditional, IOperation scope, List<StateWrite> writes)
        {
            var tested = TestedSymbols(conditional.Condition, scope);
            var loops = EnclosingLoops(conditional, scope);
            foreach (var symbol in tested)
            {
                if (writes.Any(write => SymbolEqualityComparer.Default.Equals(write.Symbol, symbol) && Persists(write, symbol, conditional, loops))
                    || CalleeWrites(compilation, scope, conditional.Condition, symbol))
                {
                    return true;
                }
            }

            return false;
        }

        // The symbols the condition reads, followed through the locals it reads to the values written into them.
        internal static HashSet<ISymbol> TestedSymbols(IOperation condition, IOperation scope)
        {
            var result = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            var queue = new Queue<IOperation>();
            queue.Enqueue(condition);
            while (queue.Count != 0)
            {
                foreach (var symbol in StateWrites.Referenced(queue.Dequeue()))
                {
                    if (!result.Add(symbol) || symbol is not ILocalSymbol local)
                    {
                        continue;
                    }

                    foreach (var node in scope.DescendantsAndSelf())
                    {
                        switch (node)
                        {
                            case IVariableDeclaratorOperation { Initializer: { } initializer } declarator when SymbolEqualityComparer.Default.Equals(declarator.Symbol, local):
                                queue.Enqueue(initializer.Value);
                                break;
                            case IAssignmentOperation { Target: ILocalReferenceOperation target } assignment when SymbolEqualityComparer.Default.Equals(target.Local, local):
                                queue.Enqueue(assignment.Value);
                                break;
                            case IForEachLoopOperation loop when loop.Locals.Contains(local, SymbolEqualityComparer.Default):
                                queue.Enqueue(loop.Collection);
                                break;
                            default:
                                break;
                        }
                    }
                }
            }

            return result;
        }

        private static List<ILoopOperation> EnclosingLoops(IOperation operation, IOperation scope) => StateWrites.EnclosingLoops(operation, scope);

        // A write that can run before the test: state outside the method (a field, a property, a ref or out parameter, the content of a
        // parameter) any time; a local only when written before the if, or in a loop around it that the local is declared outside of.
        private static bool Persists(StateWrite write, ISymbol symbol, IConditionalOperation conditional, List<ILoopOperation> loops)
        {
            switch (symbol)
            {
                case IFieldSymbol or IPropertySymbol:
                    return true;
                case IParameterSymbol parameter when write.Content || parameter.RefKind != RefKind.None:
                    return true;
                default:
                    break;
            }

            if (write.Content && write.Node.Syntax.SpanStart < conditional.Syntax.SpanStart)
            {
                return true;
            }

            var declared = symbol.DeclaringSyntaxReferences.FirstOrDefault()?.Span ?? default;
            return loops.Any(loop => StateWrites.IsInside(write.Node, loop) && !loop.Syntax.Span.Contains(declared));
        }

        // The field or property is written by a method this method calls (followed to the cross-method depth).
        private static bool CalleeWrites(Compilation compilation, IOperation scope, IOperation condition, ISymbol symbol)
        {
            if (symbol is not (IFieldSymbol or IPropertySymbol))
            {
                return false;
            }

            var visited = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            return scope.DescendantsAndSelf().OfType<IInvocationOperation>()
                .Where(call => !StateWrites.IsInside(call, condition))
                .Any(call => CalleeWrites(compilation, call.TargetMethod, symbol, 0, visited));
        }

        private static bool CalleeWrites(Compilation compilation, IMethodSymbol method, ISymbol symbol, int depth, HashSet<IMethodSymbol> visited)
        {
            if (depth >= Analysis.AnalysisLimits.Current.CrossMethodDepth
                || !visited.Add(method.OriginalDefinition)
                || !SiteColumnRules.CanInspectHelperBody(compilation, method, out var body)
                || body is null)
            {
                return false;
            }

            return StateWrites.Of(body, null).Any(write => SymbolEqualityComparer.Default.Equals(write.Symbol, symbol))
                || body.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call => CalleeWrites(compilation, call.TargetMethod, symbol, depth + 1, visited));
        }

        // The condition calls a method that writes state, with a parameter or local of this method: the test is the processing (a TryAdopt).
        private static bool ConditionDoesTheWork(Compilation compilation, IOperation condition) =>
            condition.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call =>
                !StateWrites.ChangesItsReceiver(call)
                && (call.Arguments.Any(argument => ReadsLocalOrParameter(argument.Value)) || (call.Instance is not null && ReadsLocalOrParameter(call.Instance)))
                && MutatesState(compilation, call.TargetMethod, 0, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)));

        private static bool ReadsLocalOrParameter(IOperation operation) =>
            operation.DescendantsAndSelf().Any(node => node is ILocalReferenceOperation or IParameterReferenceOperation);

        private static bool MutatesState(Compilation compilation, IMethodSymbol method, int depth, HashSet<IMethodSymbol> visited)
        {
            if (depth >= Analysis.AnalysisLimits.Current.CrossMethodDepth
                || !visited.Add(method.OriginalDefinition)
                || !SiteColumnRules.CanInspectHelperBody(compilation, method, out var body)
                || body is null)
            {
                return false;
            }

            return StateWrites.Of(body, null).Any(write => write.Symbol is IFieldSymbol or IPropertySymbol || (write.Symbol is IParameterSymbol parameter && (write.Content || parameter.RefKind != RefKind.None)))
                || body.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call => MutatesState(compilation, call.TargetMethod, depth + 1, visited));
        }

        // What precedes the exit in the branch: a call, or a write to something the branch did not declare. The returned value counts when it calls.
        private static bool BranchDoesOwnWork(IOperation branch)
        {
            var statements = branch is IBlockOperation block ? block.Operations : System.Collections.Immutable.ImmutableArray.Create(branch);
            for (var i = 0; i < statements.Length; i++)
            {
                var statement = statements[i];
                var isLast = i == statements.Length - 1;
                if (isLast && statement is IBranchOperation or IReturnOperation { ReturnedValue: null })
                {
                    continue;
                }

                var inspected = isLast && statement is IReturnOperation { ReturnedValue: { } returned } ? returned : statement;
                if (inspected.DescendantsAndSelf().Any(node => node is IInvocationOperation or IObjectCreationOperation)
                    || StateWrites.Of(inspected, null).Any(write => !DeclaredInside(write.Symbol, branch)))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool DeclaredInside(ISymbol symbol, IOperation branch) =>
            symbol is ILocalSymbol && symbol.DeclaringSyntaxReferences.Any(reference => branch.Syntax.Span.Contains(reference.Span));

        // Another loop of the method, over the same collection as the loop the if sits in, that reads a member the condition tests.
        private static bool LaterLoopHandles(IConditionalOperation conditional, IOperation scope)
        {
            var own = EnclosingLoops(conditional, scope).OfType<IForEachLoopOperation>().FirstOrDefault();
            if (own is null)
            {
                return false;
            }

            var collection = CollectionSymbols(own.Collection);
            var members = StateWrites.Referenced(conditional.Condition).Where(symbol => symbol is IFieldSymbol or IPropertySymbol).ToList();
            if (collection.Count == 0 || members.Count == 0)
            {
                return false;
            }

            return scope.DescendantsAndSelf().OfType<IForEachLoopOperation>().Any(other =>
                !ReferenceEquals(other, own)
                && !StateWrites.IsInside(other, own)
                && !StateWrites.IsInside(own, other)
                && CollectionSymbols(other.Collection).SetEquals(collection)
                && StateWrites.Referenced(other.Body).Any(symbol => members.Contains(symbol, SymbolEqualityComparer.Default)));
        }

        private static HashSet<ISymbol> CollectionSymbols(IOperation collection) =>
            new(StateWrites.Referenced(collection).Where(symbol => symbol is not ILocalSymbol), SymbolEqualityComparer.Default);

        // The statements before the if, in the blocks around it, count something (++, +=, Add) that lives outside the loop and is read
        // after the region: the skipped input was counted before it was passed over.
        private static bool CountedBefore(IConditionalOperation conditional, IOperation scope, List<StateWrite> writes, IReadOnlyList<IOperation> region)
        {
            var loops = EnclosingLoops(conditional, scope);
            foreach (var write in writes)
            {
                if (write.Node is not (IIncrementOrDecrementOperation or ICompoundAssignmentOperation)
                    || write.Node.Syntax.SpanStart >= conditional.Syntax.SpanStart
                    || !(write.Symbol is IFieldSymbol || loops.All(loop => !loop.Syntax.Span.Contains(write.Symbol.DeclaringSyntaxReferences.FirstOrDefault()?.Span ?? default)))
                    || !loops.Any(loop => StateWrites.IsInside(write.Node, loop)))
                {
                    continue;
                }

                var reads = scope.DescendantsAndSelf().Any(node =>
                    IsRead(node, write.Symbol)
                    && !StateWrites.IsInside(node, write.Node)
                    && !StateWrites.IsInside(node, conditional)
                    && !region.Any(root => StateWrites.IsInside(node, root))
                    && !loops.Any(loop => StateWrites.IsInside(node, loop) && node.Syntax.SpanStart < conditional.Syntax.SpanStart));
                if (reads)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsRead(IOperation node, ISymbol symbol) =>
            (node is ILocalReferenceOperation local && SymbolEqualityComparer.Default.Equals(local.Local, symbol))
            || (node is IFieldReferenceOperation field && SymbolEqualityComparer.Default.Equals(field.Field, symbol))
            || (node is IParameterReferenceOperation parameter && SymbolEqualityComparer.Default.Equals(parameter.Parameter, symbol));
    }
}
