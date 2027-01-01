using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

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
        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<INamedTypeSymbol, bool>> RegistersOperationActionCache = new();
        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<INamedTypeSymbol, ImmutableArray<(IMethodSymbol Method, bool Reached, ImmutableArray<ISymbol> Kinds)>>> HandledKindsCache = new();
        /// <summary>The way other code handles the input the exit of <paramref name="conditional"/> skips, or <see cref="HandledBy.None"/>.</summary>
        /// <param name="compilation">The compilation, to follow callees.</param>
        /// <param name="conditional">The if whose branch exits.</param>
        /// <param name="exitingBranch">The branch (arm) that leaves: a return, continue or break, with whatever precedes it.</param>
        /// <param name="bypassedRegion">What the exit bypasses (<c>GuardWalker.RegionOf</c>).</param>
        public static HandledBy Find(Compilation compilation, IConditionalOperation conditional, IOperation exitingBranch, IReadOnlyList<IOperation> bypassedRegion) =>
            All(compilation, conditional, exitingBranch, bypassedRegion).FirstOrDefault();

        /// <summary>Every way other code handles the input, in the order <see cref="Find"/> tries them (empty when none does).</summary>
        public static IEnumerable<HandledBy> All(Compilation compilation, IConditionalOperation conditional, IOperation exitingBranch, IReadOnlyList<IOperation> bypassedRegion)
        {
            var scope = StateWrites.ScopeOf(conditional);
            var writes = StateWrites.Of(scope, conditional.Condition)
                .Where(write => !StateWrites.IsInside(write.Node, exitingBranch))
                .ToList();
            var shapes = new (HandledBy Shape, System.Func<bool> Holds)[]
            {
                (HandledBy.SetFilledByTheTest, () => TestsAndFillsASet(conditional)),
                (HandledBy.StateAdvancedByTheMethod, () => TestsStateTheMethodAdvances(compilation, conditional, exitingBranch, bypassedRegion, scope, writes)),
                (HandledBy.TheConditionDoesTheWork, () => ConditionDoesTheWork(compilation, conditional, exitingBranch)),
                (HandledBy.BranchOwnWork, () => BranchDoesOwnWork(compilation, conditional, exitingBranch)),
                (HandledBy.LaterLoopOverTheSame, () => LaterLoopHandles(conditional, scope)),
                (HandledBy.CountedBeforeTheExit, () => CountedBefore(compilation, conditional, scope, writes, bypassedRegion)),
                (HandledBy.BitmaskSetByTheMethod, () => TestsABitSetByTheMethod(conditional, scope)),
                (HandledBy.LaterCallIteratesTheSame, () => LaterCallIteratesTheSame(compilation, conditional, scope)),
                (HandledBy.EntriesWrittenExplicitly, () => EntriesWrittenBefore(conditional, scope, writes, bypassedRegion)),
                (HandledBy.AnotherMethodHandlesTheKind, () => AnotherMethodHandlesTheKind(compilation, conditional, exitingBranch)),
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
                            inner.DescendantsAndSelf().Any(node => node is IParameterReferenceOperation parameter && SymbolEqualityComparer.Default.Equals(parameter.Parameter.OriginalDefinition, argument.Parameter?.OriginalDefinition))))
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
        private static bool AnotherMethodHandlesTheKind(Compilation compilation, IConditionalOperation conditional, IOperation exitingBranch)
        {
            if (conditional.SemanticModel is not { } model)
            {
                return false;
            }

            var own = model.GetEnclosingSymbol(conditional.Syntax.SpanStart) as IMethodSymbol;
            var type = own?.ContainingType;
            if (own is null || type is null)
            {
                return false;
            }

            if (OperationWalkerHandlesSkippedArgumentKind(compilation, conditional, own, exitingBranch, type))
            {
                return true;
            }

            var exitsWhenTrue = ReferenceEquals(exitingBranch, conditional.WhenTrue);
            var predicates = PositiveKindsOnPath(compilation, conditional.Condition, whenTrue: exitsWhenTrue);
            if (predicates.Count == 0)
            {
                return false;
            }

            var map = HandledKindsCache.GetValue(
                compilation,
                static _ => new ConcurrentDictionary<INamedTypeSymbol, ImmutableArray<(IMethodSymbol Method, bool Reached, ImmutableArray<ISymbol> Kinds)>>(SymbolEqualityComparer.Default));
            var entries = map.GetOrAdd(type.OriginalDefinition, t => ComputeHandledKindsByType(compilation, t));
            foreach (var entry in entries)
            {
                if (!SymbolEqualityComparer.Default.Equals(entry.Method, own.OriginalDefinition)
                    && entry.Kinds.Any(kind => predicates.Contains(kind, SymbolEqualityComparer.Default)))
                {
                    return entry.Reached;
                }
            }

            return false;
        }

        private static ImmutableArray<(IMethodSymbol Method, bool Reached, ImmutableArray<ISymbol> Kinds)> ComputeHandledKindsByType(Compilation compilation, INamedTypeSymbol type)
        {
            var builder = ImmutableArray.CreateBuilder<(IMethodSymbol Method, bool Reached, ImmutableArray<ISymbol> Kinds)>();
            foreach (var syntaxReference in type.DeclarationsIn(compilation))
            {
                var declaration = syntaxReference.GetSyntax();
                if (!compilation.ContainsSyntaxTree(declaration.SyntaxTree))
                {
                    continue;
                }

                var otherModel = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, declaration.SyntaxTree);
                foreach (var member in declaration.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.BaseMethodDeclarationSyntax>())
                {
                    if (otherModel.GetDeclaredSymbol(member) is not IMethodSymbol method)
                    {
                        continue;
                    }

                    var body = otherModel.GetOperation(member);
                    if (body is null)
                    {
                        continue;
                    }

                    bool? reached = null;
                    foreach (var other in body.DescendantsAndSelf().OfType<IConditionalOperation>())
                    {
                        var kinds = ImmutableArray.CreateBuilder<ISymbol>();
                        if (!IsExitOnly(other.WhenTrue) && (BranchDoesOwnWork(compilation, other, other.WhenTrue) || !IsExitOnly(other)))
                        {
                            kinds.AddRange(PositiveKindsOnPath(compilation, other.Condition, whenTrue: true));
                        }

                        if (other.WhenFalse is not null && BranchDoesOwnWork(compilation, other, other.WhenFalse))
                        {
                            kinds.AddRange(PositiveKindsOnPath(compilation, other.Condition, whenTrue: false));
                        }

                        if (kinds.Count > 0)
                        {
                            reached ??= IsReached(compilation, type, method);
                            builder.Add((method.OriginalDefinition, reached.Value, kinds.ToImmutable()));
                        }
                    }
                }
            }

            return builder.ToImmutable();
        }

        private static bool IsExitOnly(IOperation branch) =>
            branch switch
            {
                IBranchOperation or IReturnOperation { ReturnedValue: null } => true,
                IBlockOperation when BlockShapes.LoneStatementOf(branch) is { } single => IsExitOnly(single),
                _ => false,
            };

        private static bool OperationWalkerHandlesSkippedArgumentKind(Compilation compilation, IConditionalOperation conditional, IMethodSymbol own, IOperation exitingBranch, INamedTypeSymbol type)
        {
            if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "Microsoft.CodeAnalysis.Operations.IArgumentOperation") is not { } argOpType)
            {
                return false;
            }

            var walkerBase = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "Microsoft.CodeAnalysis.Operations.OperationWalker");
            var visitorBase = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "Microsoft.CodeAnalysis.Operations.OperationVisitor");
            var isWalker = walkerBase is not null && InheritsFrom(type, walkerBase);
            if (!isWalker && !TypeRegistersOperationAction(compilation, type))
            {
                return false;
            }

            // In OperationWalker.VisitArgument(IArgumentOperation), an `out` argument of an invocation whose branch still delegates to base.VisitArgument is handled as an out-write on the invocation.
            if (isWalker
                && own.IsOverride
                && !own.Parameters.IsEmpty
                && own.Parameters.All(p => SymbolEqualityComparer.Default.Equals(p.Type, argOpType))
                && ReferenceEquals(exitingBranch, conditional.WhenTrue)
                && TopLevelAndRequiresRefKindOut(compilation, conditional.Condition, own.Parameters[0])
                && BranchCallsBaseVisit(exitingBranch, walkerBase, visitorBase))
            {
                return true;
            }

            var scope = StateWrites.ScopeOf(conditional);
            var loops = EnclosingLoops(conditional, scope);
            if (loops.Count == 0)
            {
                return false;
            }

            var innerIsArgLoop = loops[0] is IForEachLoopOperation directArgLoop
                && directArgLoop.Locals.Any(l => SymbolEqualityComparer.Default.Equals(l.Type, argOpType));
            var invSyntaxType = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "Microsoft.CodeAnalysis.CSharp.Syntax.InvocationExpressionSyntax");
            var innerIsCallbackInvocationLoopUnderArgLoop = !innerIsArgLoop
                && invSyntaxType is not null
                && loops[0] is IForEachLoopOperation innerInvLoop
                && innerInvLoop.Locals.Any(l => SymbolEqualityComparer.Default.Equals(l.Type, invSyntaxType))
                && loops.Where(l => !ReferenceEquals(l, loops[0])).OfType<IForEachLoopOperation>().Any(outer => outer.Locals.Any(l => SymbolEqualityComparer.Default.Equals(l.Type, argOpType)));
            if (!innerIsArgLoop && !innerIsCallbackInvocationLoopUnderArgLoop)
            {
                return false;
            }

            // A null check on a resolved local/symbol (`if (x is null) continue;`) is a failed lookup, not an argument-kind partition.
            if (IsPureNullCheck(conditional.Condition))
            {
                return false;
            }

            return true;
        }

        private static bool TopLevelAndRequiresRefKindOut(Compilation compilation, IOperation condition, IParameterSymbol argParam)
        {
            if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "Microsoft.CodeAnalysis.RefKind") is not { } refKindType)
            {
                return false;
            }

            var outField = refKindType.GetMembers("Out").OfType<IFieldSymbol>().FirstOrDefault();
            if (outField is null || !outField.HasConstantValue)
            {
                return false;
            }

            static ITypeSymbol? UnwrapNullable(ITypeSymbol? type) =>
                type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable
                    ? nullable.TypeArguments[0]
                    : type;

            bool Check(IOperation op)
            {
                switch (StateWrites.Strip(op))
                {
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } andOp:
                        return Check(andOp.LeftOperand) || Check(andOp.RightOperand);
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } eq:
                        var left = StateWrites.Strip(eq.LeftOperand);
                        var right = StateWrites.Strip(eq.RightOperand);
                        if (left is null || right is null)
                        {
                            return false;
                        }

                        return (SymbolEqualityComparer.Default.Equals(UnwrapNullable(left.Type), refKindType)
                                && UnnecessaryGuardGuard.Analysis.ConstantReads.EqualsFieldConstant(right, outField)
                                && StateWrites.Referenced(left).Contains(argParam, SymbolEqualityComparer.Default))
                            || (SymbolEqualityComparer.Default.Equals(UnwrapNullable(right.Type), refKindType)
                                && UnnecessaryGuardGuard.Analysis.ConstantReads.EqualsFieldConstant(left, outField)
                                && StateWrites.Referenced(right).Contains(argParam, SymbolEqualityComparer.Default));
                    default:
                        return false;
                }
            }

            return Check(condition);
        }

        private static bool BranchCallsBaseVisit(IOperation branch, INamedTypeSymbol? walkerBase, INamedTypeSymbol? visitorBase) =>
            branch.DescendantsAndSelf().OfType<IInvocationOperation>().Any(inv =>
                (walkerBase is not null && SymbolEqualityComparer.Default.Equals(inv.TargetMethod.ContainingType?.OriginalDefinition, walkerBase))
                || (visitorBase is not null && SymbolEqualityComparer.Default.Equals(inv.TargetMethod.ContainingType?.OriginalDefinition, visitorBase)));

        private static bool TypeRegistersOperationAction(Compilation compilation, INamedTypeSymbol type)
        {
            var map = RegistersOperationActionCache.GetValue(
                compilation,
                static _ => new ConcurrentDictionary<INamedTypeSymbol, bool>(SymbolEqualityComparer.Default));
            return map.GetOrAdd(type.OriginalDefinition, t => ComputeTypeRegistersOperationAction(compilation, t));
        }

        private static bool ComputeTypeRegistersOperationAction(Compilation compilation, INamedTypeSymbol type)
        {
            var analysisCtx = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "Microsoft.CodeAnalysis.Diagnostics.AnalysisContext");
            var compStartCtx = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "Microsoft.CodeAnalysis.Diagnostics.CompilationStartAnalysisContext");
            if (analysisCtx is null && compStartCtx is null)
            {
                return false;
            }

            foreach (var syntaxReference in type.DeclarationsIn(compilation))
            {
                var decl = syntaxReference.GetSyntax();
                if (!compilation.ContainsSyntaxTree(decl.SyntaxTree))
                {
                    continue;
                }

                var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, decl.SyntaxTree);
                foreach (var member in decl.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.BaseMethodDeclarationSyntax>())
                {
                    if (model.GetOperation(member) is { } memberOp
                        && memberOp.DescendantsAndSelf().OfType<IInvocationOperation>().Any(inv =>
                            string.Equals(inv.TargetMethod.Name, "RegisterOperationAction", System.StringComparison.Ordinal)
                            && ((analysisCtx is not null && SymbolEqualityComparer.Default.Equals(inv.TargetMethod.ContainingType?.OriginalDefinition, analysisCtx))
                                || (compStartCtx is not null && SymbolEqualityComparer.Default.Equals(inv.TargetMethod.ContainingType?.OriginalDefinition, compStartCtx)))))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool InheritsFrom(INamedTypeSymbol? type, INamedTypeSymbol baseType)
        {
            for (var current = type?.BaseType; current is not null; current = current.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, baseType))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsPureNullCheck(IOperation condition)
        {
            var stripped = StateWrites.Strip(condition);
            return stripped switch
            {
                IIsPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } } => true,
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } eq =>
                    eq.LeftOperand.ConstantValue is { HasValue: true, Value: null } || eq.RightOperand.ConstantValue is { HasValue: true, Value: null },
                _ => false,
            };
        }

        // The domain predicates or type tests that hold when `condition` evaluates to `whenTrue` (excluding SDK utility methods such as string.Equals).
        private static List<ISymbol> PositiveKindsOnPath(Compilation compilation, IOperation condition, bool whenTrue)
        {
            var kinds = new List<ISymbol>();
            CollectPositiveKinds(compilation, StateWrites.Strip(condition) ?? condition, whenTrue, kinds);
            return kinds;
        }

        private static void CollectPositiveKinds(Compilation compilation, IOperation operation, bool positive, List<ISymbol> kinds)
        {
            switch (StateWrites.Strip(operation))
            {
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, Operand: var operand }:
                    CollectPositiveKinds(compilation, operand, !positive, kinds);
                    break;
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } andOp when positive:
                    CollectPositiveKinds(compilation, andOp.LeftOperand, true, kinds);
                    CollectPositiveKinds(compilation, andOp.RightOperand, true, kinds);
                    break;
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } orOp:
                    CollectPositiveKinds(compilation, orOp.LeftOperand, positive, kinds);
                    CollectPositiveKinds(compilation, orOp.RightOperand, positive, kinds);
                    break;
                case IInvocationOperation call when positive
                    && call.TargetMethod.ReturnType.SpecialType == SpecialType.System_Boolean
                    && !UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(compilation, call.TargetMethod)
                    && !call.TargetMethod.DeclarationsIn(compilation).IsEmpty:
                    kinds.Add(call.TargetMethod.OriginalDefinition);
                    break;
                case IIsTypeOperation isType when positive:
                    kinds.Add(isType.TypeOperand.OriginalDefinition);
                    break;
                case IIsPatternOperation isPattern:
                    CollectPatternKinds(isPattern.Pattern, positive, kinds);
                    break;
                default:
                    break;
            }
        }

        private static void CollectPatternKinds(IPatternOperation pattern, bool positive, List<ISymbol> kinds)
        {
            switch (pattern)
            {
                case INegatedPatternOperation negated:
                    CollectPatternKinds(negated.Pattern, !positive, kinds);
                    break;
                case IDeclarationPatternOperation { MatchedType: { } declared } when positive:
                    kinds.Add(declared.OriginalDefinition);
                    break;
                case ITypePatternOperation typed when positive:
                    kinds.Add(typed.MatchedType.OriginalDefinition);
                    break;
                default:
                    break;
            }
        }

        // Reached from the type's entry points: a public, protected, internal or override member, or one some member of the type calls.
        private static bool IsReached(Compilation compilation, INamedTypeSymbol type, IMethodSymbol method)
        {
            if (method.DeclaredAccessibility is Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal or Accessibility.Internal || method.IsOverride)
            {
                return true;
            }

            foreach (var syntaxReference in type.DeclarationsIn(compilation))
            {
                var declaration = syntaxReference.GetSyntax();
                if (!compilation.ContainsSyntaxTree(declaration.SyntaxTree))
                {
                    continue;
                }

                var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, declaration.SyntaxTree);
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

        private static bool TestsStateTheMethodAdvances(
            Compilation compilation,
            IConditionalOperation conditional,
            IOperation exitingBranch,
            IReadOnlyList<IOperation> bypassedRegion,
            IOperation scope,
            List<StateWrite> writes)
        {
            var loops = EnclosingLoops(conditional, scope);
            var isConstructor = conditional.SemanticModel?.GetEnclosingSymbol(conditional.Syntax.SpanStart) is IMethodSymbol { MethodKind: MethodKind.Constructor };
            var exitsWhenTrue = ReferenceEquals(exitingBranch, conditional.WhenTrue);
            var arms = exitsWhenTrue ? SplitTopLevelOr(conditional.Condition) : new List<IOperation> { conditional.Condition };
            return arms.All(arm => ArmTestsStateTheMethodAdvances(compilation, conditional, exitingBranch, arm, bypassedRegion, scope, writes, loops, isConstructor));
        }

        private static List<IOperation> SplitTopLevelOr(IOperation condition)
        {
            var result = new List<IOperation>();
            void Collect(IOperation op)
            {
                if (StateWrites.Strip(op) is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } orOp)
                {
                    Collect(orOp.LeftOperand);
                    Collect(orOp.RightOperand);
                }
                else
                {
                    result.Add(op);
                }
            }

            Collect(condition);
            return result;
        }

        private static bool ArmTestsStateTheMethodAdvances(
            Compilation compilation,
            IConditionalOperation conditional,
            IOperation exitingBranch,
            IOperation arm,
            IReadOnlyList<IOperation> bypassedRegion,
            IOperation scope,
            List<StateWrite> writes,
            List<ILoopOperation> loops,
            bool isConstructor)
        {
            var loopLocals = new HashSet<ISymbol>(loops.SelectMany(l => l.Locals), SymbolEqualityComparer.Default);
            var tested = TestedSymbols(arm, scope, loopLocals);
            foreach (var symbol in tested)
            {
                if (loopLocals.Contains(symbol) || DiesWithTheReturn(symbol, exitingBranch, loops))
                {
                    continue;
                }

                if (writes.Any(write => SymbolEqualityComparer.Default.Equals(write.Symbol, symbol) && Persists(write, symbol, conditional, arm, bypassedRegion, loops, isConstructor, compilation))
                    || (!IsNonZeroCounterGate(arm, symbol) && CalleeWrites(compilation, scope, conditional.Condition, symbol)))
                {
                    return true;
                }
            }

            return false;
        }

        // A return from inside a loop ends the method and its locals with it: what the loop noted in a local that the returned value
        // does not read handles nothing that is left.
        private static bool DiesWithTheReturn(ISymbol symbol, IOperation exitingBranch, List<ILoopOperation> loops) =>
            symbol is ILocalSymbol
            && loops.Count > 0
            && GuardWalker.ReturnOf(exitingBranch) is { } exit
            && (exit.ReturnedValue is null || !StateWrites.Referenced(exit.ReturnedValue).Contains(symbol, SymbolEqualityComparer.Default));

        private static bool IsNonZeroCounterGate(IOperation arm, ISymbol symbol) =>
            StateWrites.Strip(arm) is IBinaryOperation { OperatorKind: BinaryOperatorKind.NotEquals } neq
            && ((IsZeroLiteral(neq.RightOperand) && StateWrites.Referenced(neq.LeftOperand).Contains(symbol, SymbolEqualityComparer.Default))
                || (IsZeroLiteral(neq.LeftOperand) && StateWrites.Referenced(neq.RightOperand).Contains(symbol, SymbolEqualityComparer.Default)));

        private static bool IsZeroLiteral(IOperation op) =>
            StateWrites.Strip(op) is { ConstantValue: { HasValue: true, Value: 0 or 0L or 0U or 0UL or (short)0 or (ushort)0 or (byte)0 or (sbyte)0 or 0f or 0d or 0m } };

        // The symbols the condition reads, followed through the locals it reads to the values written into them.
        internal static HashSet<ISymbol> TestedSymbols(IOperation condition, IOperation scope, HashSet<ISymbol>? stopLocals = null)
        {
            var result = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            var queue = new Queue<IOperation>();
            queue.Enqueue(condition);
            while (queue.Count != 0)
            {
                var current = queue.Dequeue();
                if (StateWrites.Strip(current) is IPropertyReferenceOperation { Instance: { } propInst }
                    && stopLocals is not null
                    && StateWrites.Strip(propInst) is ILocalReferenceOperation { Local: var baseLocal }
                    && stopLocals.Contains(baseLocal))
                {
                    result.Add(baseLocal);
                    continue;
                }

                if (StateWrites.Strip(current) is IFieldReferenceOperation { Instance: { } fieldInst }
                    && stopLocals is not null
                    && StateWrites.Strip(fieldInst) is ILocalReferenceOperation { Local: var baseFieldLocal }
                    && stopLocals.Contains(baseFieldLocal))
                {
                    result.Add(baseFieldLocal);
                    continue;
                }

                foreach (var symbol in StateWrites.Referenced(current))
                {
                    if (!result.Add(symbol) || symbol is not ILocalSymbol local || (stopLocals is not null && stopLocals.Contains(local)))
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
        private static bool Persists(
            StateWrite write,
            ISymbol symbol,
            IConditionalOperation conditional,
            IOperation arm,
            IReadOnlyList<IOperation> bypassedRegion,
            List<ILoopOperation> loops,
            bool isConstructor, Compilation compilation)
        {
            switch (symbol)
            {
                case IFieldSymbol or IPropertySymbol:
                    if (isConstructor && loops.Count == 0)
                    {
                        return false;
                    }

                    if (IsNonZeroCounterGate(arm, symbol) && loops.Count == 0 && write.Node.Syntax.SpanStart > conditional.Syntax.SpanStart)
                    {
                        return false;
                    }

                    return true;
                case IParameterSymbol parameter when write.Content || parameter.RefKind != RefKind.None:
                    if (loops.Count == 0
                        && parameter.RefKind == RefKind.None
                        && write.Content
                        && write.Node.Syntax.SpanStart > conditional.Syntax.SpanStart
                        && WrittenContentMember(write.Node) is { } writtenMember
                        && !StateWrites.Referenced(arm).Contains(writtenMember, SymbolEqualityComparer.Default))
                    {
                        return false;
                    }

                    return true;
                default:
                    break;
            }

            if (loops.Count == 0 && write.Content && write.Node.Syntax.SpanStart < conditional.Syntax.SpanStart)
            {
                return true;
            }

            var declared = symbol.DeclarationsIn(compilation).FirstOrDefault()?.Span ?? default;
            return loops.Any(loop => StateWrites.IsInside(write.Node, loop) && !loop.Syntax.Span.Contains(declared));
        }

        private static ISymbol? WrittenContentMember(IOperation writeNode)
        {
            IOperation? target = null;
            if (writeNode is IInvocationOperation invocation)
            {
                target = invocation.Instance;
            }
            else if (writeNode is IAssignmentOperation assignment)
            {
                target = assignment.Target;
            }
            else if (writeNode is IIncrementOrDecrementOperation increment)
            {
                target = increment.Target;
            }

            return StateWrites.Strip(target) switch
            {
                IPropertyReferenceOperation { Property: var prop } => prop,
                IFieldReferenceOperation { Field: var field } => field,
                _ => null,
            };
        }

        // The field or property is written by a method this method calls, however far down; each method is looked at once.
        private static bool CalleeWrites(Compilation compilation, IOperation scope, IOperation condition, ISymbol symbol)
        {
            if (symbol is not (IFieldSymbol or IPropertySymbol))
            {
                return false;
            }

            var visited = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            return scope.DescendantsAndSelf().OfType<IInvocationOperation>()
                .Where(call => !StateWrites.IsInside(call, condition))
                .Any(call => CalleeWrites(compilation, call.TargetMethod, symbol, visited));
        }

        private static bool CalleeWrites(Compilation compilation, IMethodSymbol method, ISymbol symbol, HashSet<IMethodSymbol> visited)
        {
            if (!visited.Add(method.OriginalDefinition)
                || !SiteColumnRules.CanInspectHelperBody(compilation, method, out var body)
                || body is null)
            {
                return false;
            }

            return StateWrites.Of(body, null).Any(write => SymbolEqualityComparer.Default.Equals(write.Symbol, symbol))
                || body.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call => Analysis.DeepStack.RunOnSufficientStack(() => CalleeWrites(compilation, call.TargetMethod, symbol, visited)));
        }

        // The condition calls a method that writes state, with a parameter or local of this method: the test is the processing (a TryAdopt).
        private static bool ConditionDoesTheWork(Compilation compilation, IConditionalOperation conditional, IOperation exitingBranch)
        {
            var exitsWhenTrue = ReferenceEquals(exitingBranch, conditional.WhenTrue);
            var arms = exitsWhenTrue ? SplitTopLevelOr(conditional.Condition) : new List<IOperation> { conditional.Condition };
            return arms.All(arm => arm.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call =>
                !StateWrites.ChangesItsReceiver(call)
                && (call.Arguments.Any(argument => argument.Value is not IDeclarationExpressionOperation && ReadsLocalOrParameter(argument.Value))
                    || (call.Instance is not null && ReadsLocalOrParameter(call.Instance)))
                && MutatesExternalState(compilation, call, call.TargetMethod, direct: true, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default))));
        }

        private static bool ReadsLocalOrParameter(IOperation operation) =>
            operation.DescendantsAndSelf().Any(node => node is ILocalReferenceOperation or IParameterReferenceOperation);

        private static bool MutatesExternalState(Compilation compilation, IInvocationOperation rootCall, IMethodSymbol method, bool direct, HashSet<IMethodSymbol> visited)
        {
            if (!visited.Add(method.OriginalDefinition)
                || !SiteColumnRules.CanInspectHelperBody(compilation, method, out var body)
                || body is null)
            {
                return false;
            }

            return StateWrites.Of(body, null).Any(write =>
                    write.Symbol is IFieldSymbol or IPropertySymbol
                    || (write.Symbol is IParameterSymbol parameter
                        && (write.Content
                            || (parameter.RefKind != RefKind.None
                                && !(direct
                                    && rootCall.Arguments.FirstOrDefault(a => a.Parameter?.Ordinal == parameter.Ordinal)?.Value is IDeclarationExpressionOperation)))))
                || body.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call => Analysis.DeepStack.RunOnSufficientStack(() => MutatesExternalState(compilation, rootCall, call.TargetMethod, direct: false, visited)));
        }

        // What precedes the exit in the branch: a call, or a write to something the branch did not declare. The returned value counts when it calls.
        private static bool BranchDoesOwnWork(Compilation compilation, IConditionalOperation outerConditional, IOperation branch)
        {
            var walkerType = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "Microsoft.CodeAnalysis.Operations.OperationWalker");
            var visitorType = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "Microsoft.CodeAnalysis.Operations.OperationVisitor");
            bool IsWalkerDispatch(IMethodSymbol m) =>
                (walkerType is not null && SymbolEqualityComparer.Default.Equals(m.ContainingType?.OriginalDefinition, walkerType))
                || (visitorType is not null && SymbolEqualityComparer.Default.Equals(m.ContainingType?.OriginalDefinition, visitorType));

            bool outerHasOr = outerConditional.Condition.DescendantsAndSelf().Any(n => n is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr });
            var statements = branch is IBlockOperation block ? block.Operations : System.Collections.Immutable.ImmutableArray.Create(branch);
            var returnsFromALoop = GuardWalker.ReturnOf(branch) is not null && EnclosingLoops(outerConditional, StateWrites.ScopeOf(outerConditional)).Count > 0;
            for (var i = 0; i < statements.Length; i++)
            {
                var statement = statements[i];
                var isLast = i == statements.Length - 1;
                if (isLast && statement is IBranchOperation or IReturnOperation { ReturnedValue: null })
                {
                    continue;
                }

                if ((outerHasOr && statement is IConditionalOperation { WhenFalse: null })
                    || (statement is IExpressionStatementOperation said && HandlesNothing(compilation, outerConditional, said.Operation))
                    || OnlyPreparesAHiddenReport(compilation, statement, branch))
                {
                    continue;
                }

                // A counter is a trace only where something prints, logs or throws on it, which the trace rule reads: it is no work here.
                if (statement is IExpressionStatementOperation counted
                    && SiteColumnRules.IsCount(compilation, counted.Operation)
                    && (returnsFromALoop || IsUnrecordedLocalCount(compilation, counted.Operation) || IsUnrecordedStep(compilation, outerConditional, counted.Operation)))
                {
                    continue;
                }

                var inspected = isLast && statement is IReturnOperation { ReturnedValue: { } returned } ? returned : statement;
                if (inspected is IExpressionStatementOperation { Operation: IInvocationOperation baseCall }
                    && IsWalkerDispatch(baseCall.TargetMethod))
                {
                    continue;
                }

                if (inspected.DescendantsAndSelf().Any(node => node is IObjectCreationOperation
                        || (node is IInvocationOperation inv && !IsWalkerDispatch(inv.TargetMethod)))
                    || StateWrites.Of(inspected, null).Any(write => !DeclaredInside(write.Symbol, branch)))
                {
                    return true;
                }
            }

            return false;
        }

        // A diagnostic made into a local that the branch only reports, and nobody sees it: as little work as the report itself.
        private static bool OnlyPreparesAHiddenReport(Compilation compilation, IOperation statement, IOperation branch) =>
            statement is IVariableDeclarationGroupOperation group
            && group.Declarations.SelectMany(static declaration => declaration.Declarators).All(declarator =>
                declarator.GetVariableInitializer() is { Value: { } value }
                && SiteColumnRules.OnlyMakesADiagnostic(compilation, value)
                && IsOnlyReportedHidden(compilation, declarator.Symbol, branch));

        private static bool IsOnlyReportedHidden(Compilation compilation, ILocalSymbol local, IOperation branch)
        {
            var uses = branch.DescendantsAndSelf().OfType<ILocalReferenceOperation>()
                .Where(use => SymbolEqualityComparer.Default.Equals(use.Local, local))
                .ToList();
            return uses.Count > 0
                && uses.All(use => use.Parent is IArgumentOperation { Parent: IInvocationOperation report }
                    && SiteColumnRules.ReportsOnlyHidden(compilation, report));
        }

        // A call that handles nothing of what is skipped: one left out of this build, a report nobody sees, or text handed to a writer
        // that the bypassed code doesn't use. Whether that text is on record is the trace rule's question.
        private static bool HandlesNothing(Compilation compilation, IConditionalOperation conditional, IOperation said)
        {
            var access = said as IConditionalAccessOperation;
            if ((access is null ? said : access.WhenNotNull) is not IInvocationOperation call)
            {
                return false;
            }

            if (SiteColumnRules.IsCompiledOut(compilation, call) || SiteColumnRules.ReportsOnlyHidden(compilation, call))
            {
                return true;
            }

            if ((access is null ? call.Instance : access.Operation) is not { } writer
                || !ConsoleWriters.IsTextWriterWrite(compilation, call.TargetMethod)
                || call.Arguments.Any(argument => argument.Value.DescendantsAndSelf().Any(node => node is IInvocationOperation or IObjectCreationOperation or IAssignmentOperation or IIncrementOrDecrementOperation)))
            {
                return false;
            }

            var symbols = StateWrites.Referenced(writer).ToList();
            return symbols.Count > 0 && !BypassedCodeUses(compilation, conditional, symbols);
        }

        // `_n++` on a private field that nothing prints, logs or throws on and that is a count, not a position the code works with: it is
        // only tested by an `if` or handed to a method that only stores it, and the bypassed code doesn't use it.
        private static bool IsUnrecordedStep(Compilation compilation, IConditionalOperation conditional, IOperation operation) =>
            operation is IIncrementOrDecrementOperation { Target: IFieldReferenceOperation { Field: { DeclaredAccessibility: Accessibility.Private } counter } }
            && SiteColumnRules.CountNodeOutcome(compilation, operation).Level == LoudLevel.ProvenSilent
            && !BypassedCodeUses(compilation, conditional, new List<ISymbol> { counter })
            && SymbolReads.ReferencesTo(compilation, counter)
                .Where(name => !SymbolReads.IsOnlyWritten(compilation, name))
                .All(name => IsInAnIfCondition(name) || IsOnlyStoredByACallee(compilation, name));

        private static bool IsInAnIfCondition(SyntaxNode name) =>
            name.AncestorsAndSelf().Any(static node => node.Parent is IfStatementSyntax branch && branch.Condition == node);

        private static bool IsOnlyStoredByACallee(Compilation compilation, SyntaxNode name) =>
            name.Parent is ArgumentSyntax argument
            && CompilationModels.Of(compilation, name.SyntaxTree).GetOperation(argument) is IArgumentOperation { Parameter: { } parameter, Parent: IInvocationOperation call }
            && SiteColumnRules.CanInspectHelperBody(compilation, call.TargetMethod, out var body)
            && body!.DescendantsAndSelf().OfType<IParameterReferenceOperation>()
                .Where(read => SymbolEqualityComparer.Default.Equals(read.Parameter.OriginalDefinition, parameter.OriginalDefinition))
                .All(static read => read.Parent is ISimpleAssignmentOperation stored && stored.Value == read);

        // In the bypassed statements, or in the body of a method they call.
        private static bool BypassedCodeUses(Compilation compilation, IConditionalOperation conditional, List<ISymbol> symbols)
        {
            var region = GuardWalker.RegionOf(conditional);
            var called = region
                .SelectMany(root => root.DescendantsAndSelf().OfType<IInvocationOperation>())
                .Select(call => SiteColumnRules.CanInspectHelperBody(compilation, call.TargetMethod, out var body) ? body : null)
                .OfType<IOperation>();
            return region.Concat(called).Any(root => StateWrites.Referenced(root).Any(symbol => symbols.Contains(symbol, SymbolEqualityComparer.Default)));
        }

        private static bool IsUnrecordedLocalCount(Compilation compilation, IOperation operation) =>
            SiteColumnRules.CountedTarget(operation) is ILocalReferenceOperation local
            && !RecordedCounter.Holds(compilation, operation, local.Local);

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
                && !SkippedElementFate.IsConditionallyGuardedRelativeTo(other, own, scope)
                && CollectionSymbols(other.Collection).SetEquals(collection)
                && StateWrites.Referenced(other.Body).Any(symbol => members.Contains(symbol, SymbolEqualityComparer.Default)));
        }

        private static HashSet<ISymbol> CollectionSymbols(IOperation collection) =>
            new(StateWrites.Referenced(collection), SymbolEqualityComparer.Default);

        // The statements before the if, in the blocks around it, count something (++, +=, Add) that lives outside the loop and is read
        // after the region: the skipped input was counted before it was passed over.
        private static bool CountedBefore(Compilation compilation, IConditionalOperation conditional, IOperation scope, List<StateWrite> writes, IReadOnlyList<IOperation> region)
        {
            var loops = EnclosingLoops(conditional, scope);
            foreach (var write in writes)
            {
                if (write.Node is not (IIncrementOrDecrementOperation or ICompoundAssignmentOperation)
                    || write.Node.Syntax.SpanStart >= conditional.Syntax.SpanStart
                    || !(write.Symbol is IFieldSymbol || loops.All(loop => !write.Symbol.DeclarationsIn(compilation).Any(reference => reference.SyntaxTree == loop.Syntax.SyntaxTree && loop.Syntax.Span.Contains(reference.Span))))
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
