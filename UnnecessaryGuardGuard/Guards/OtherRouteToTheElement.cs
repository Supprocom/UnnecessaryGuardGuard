using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// The skip passes over an element that other code may reach by a route UGG can see but not decide: an enclosing loop that re-runs
    /// the element, an earlier loop that writes the same outputs, a caller that loops to a fixpoint, another method that loops over the
    /// same collection. Overwatch, 21 Dec: where such a route shows, the finding is Info "consider", never a Warning.
    /// </summary>
    internal static class OtherRouteToTheElement
    {
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, System.Collections.Concurrent.ConcurrentDictionary<INamedTypeSymbol, System.Collections.Immutable.ImmutableArray<(IMethodSymbol Method, HashSet<ISymbol> CollectionRefs)>>> TypeForEachLoopsCache = new();
        public static OtherRoute Find(Compilation compilation, IConditionalOperation conditional, IReadOnlyList<IOperation> bypassedRegion)
        {
            var scope = StateWrites.ScopeOf(conditional);
            if (EnclosingLoopRerunsIt(compilation, conditional, scope))
            {
                return OtherRoute.EnclosingLoopRerunsIt;
            }

            if (EarlierLoopWritesTheSameOutputs(conditional, scope, bypassedRegion))
            {
                return OtherRoute.EarlierLoopWritesTheSameOutputs;
            }

            if (CallerLoopsToFixpoint(compilation, conditional))
            {
                return OtherRoute.CallerLoopsToFixpoint;
            }

            return LaterMethodReadsTheSameCollection(compilation, conditional, scope) ? OtherRoute.LaterMethodReadsTheSameCollection : OtherRoute.None;
        }

        // The condition compares the inner loop's element with a value that is new in each iteration of an outer loop: the outer loop
        // meets the same element again under another value.
        private static bool EnclosingLoopRerunsIt(Compilation compilation, IConditionalOperation conditional, IOperation scope)
        {
            var loops = StateWrites.EnclosingLoops(conditional, scope);
            // UGG override: UGG7001
            // Why: the 2 is the count of an inner and an outer loop: the element test needs a loop around the loop that holds the call, so fewer than two enclosing loops has no outer one.
            if (loops.Count < 2)
            {
                return false;
            }

            var inner = loops[0];
            var innerCollectionSymbols = inner is IForEachLoopOperation innerForEach
                ? StateWrites.Referenced(innerForEach.Collection).ToList()
                : new List<ISymbol>();
            var arms = SplitOrArms(conditional.Condition);
            foreach (var outer in loops.Where(loop => !ReferenceEquals(loop, inner)))
            {
                if (innerCollectionSymbols.Any(sym => sym.DeclarationsIn(compilation).Any(r => r.SyntaxTree == outer.Syntax.SyntaxTree && outer.Syntax.Span.Contains(r.Span) && !inner.Syntax.Span.Contains(r.Span))))
                {
                    continue;
                }

                var armHasElementAndOuter = arms.All(arm =>
                {
                    var tested = OtherCodeHandles.TestedSymbols(arm, scope);
                    var hasElement = tested.Any(symbol => symbol.DeclarationsIn(compilation).Any(reference => reference.SyntaxTree == inner.Syntax.SyntaxTree && inner.Syntax.Span.Contains(reference.Span)));
                    var hasOuter = tested.Any(symbol =>
                        symbol is ILocalSymbol or IParameterSymbol
                        && symbol.DeclarationsIn(compilation).Any(reference => reference.SyntaxTree == outer.Syntax.SyntaxTree && outer.Syntax.Span.Contains(reference.Span) && !inner.Syntax.Span.Contains(reference.Span)));
                    return hasElement && hasOuter;
                });
                if (armHasElementAndOuter)
                {
                    return true;
                }
            }

            return false;
        }

        private static List<IOperation> SplitOrArms(IOperation condition)
        {
            var list = new List<IOperation>();
            void Add(IOperation op)
            {
                if (StateWrites.Strip(op) is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } orOp)
                {
                    Add(orOp.LeftOperand);
                    Add(orOp.RightOperand);
                }
                else
                {
                    list.Add(op);
                }
            }

            Add(condition);
            return list;
        }

        // A loop before the skipping loop writes into a container the bypassed code writes into: the skipped range may be filled there.
        private static bool EarlierLoopWritesTheSameOutputs(IConditionalOperation conditional, IOperation scope, IReadOnlyList<IOperation> region)
        {
            var own = StateWrites.EnclosingLoops(conditional, scope).FirstOrDefault();
            if (own is null)
            {
                return false;
            }

            var regionOutputs = region.SelectMany(root => StateWrites.Of(root, null)).Where(write => write.Content).Select(write => write.Symbol).ToList();
            return regionOutputs.Count > 0 && scope.DescendantsAndSelf().OfType<ILoopOperation>().Any(other =>
                other.Syntax.Span.End <= own.Syntax.SpanStart
                && StateWrites.Of(other, null).Any(write => write.Content && regionOutputs.Contains(write.Symbol, SymbolEqualityComparer.Default)));
        }

        // Every caller of the method is in a loop that goes on while a flag the loop itself sets says something changed.
        private static bool CallerLoopsToFixpoint(Compilation compilation, IConditionalOperation conditional)
        {
            if (CallerProcessing.CallersOf(compilation, conditional) is not { Count: > 0 } calls)
            {
                return false;
            }

            return calls.All(call =>
            {
                var operation = call.Model.GetOperation(call.Syntax) ?? throw new System.Diagnostics.UnreachableException("A call found in a syntax tree has an operation in that tree's model.");
                var scope = StateWrites.ScopeOf(operation);
                var loops = StateWrites.EnclosingLoops(operation, scope);
                return loops.Any(loop => ConditionReadsAFlagTheLoopSets(loop));
            });
        }

        private static bool ConditionReadsAFlagTheLoopSets(ILoopOperation loop)
        {
            var condition = loop switch
            {
                IForLoopOperation forLoop => forLoop.Condition,
                IWhileLoopOperation whileLoop => whileLoop.Condition,
                _ => null,
            };
            if (condition is null)
            {
                return false;
            }

            var flags = StateWrites.Referenced(condition).Where(symbol => symbol is ILocalSymbol or IFieldSymbol).ToList();
            return flags.Count > 0 && StateWrites.Of(loop.Body, null).Any(write => !write.Content && flags.Contains(write.Symbol, SymbolEqualityComparer.Default));
        }

        // Another method of the same type loops over the same fields or properties as the skipping loop.
        private static bool LaterMethodReadsTheSameCollection(Compilation compilation, IConditionalOperation conditional, IOperation scope)
        {
            var own = StateWrites.EnclosingLoops(conditional, scope).OfType<IForEachLoopOperation>().FirstOrDefault();
            var members = own is null ? new List<ISymbol>() : StateWrites.Referenced(own.Collection).Where(symbol => symbol is IFieldSymbol or IPropertySymbol).ToList();
            if (members.Count == 0 || conditional.SemanticModel?.GetEnclosingSymbol(conditional.Syntax.SpanStart) is not IMethodSymbol { ContainingType: { } type } method)
            {
                return false;
            }

            var map = TypeForEachLoopsCache.GetValue(
                compilation,
                static _ => new System.Collections.Concurrent.ConcurrentDictionary<INamedTypeSymbol, System.Collections.Immutable.ImmutableArray<(IMethodSymbol Method, HashSet<ISymbol> CollectionRefs)>>(SymbolEqualityComparer.Default));
            var entries = map.GetOrAdd(type.OriginalDefinition, t => ComputeTypeForEachLoops(compilation, t));
            var ownDef = method.OriginalDefinition;
            foreach (var (otherMethod, refs) in entries)
            {
                if (!SymbolEqualityComparer.Default.Equals(otherMethod, ownDef)
                    && members.All(refs.Contains))
                {
                    return true;
                }
            }

            return false;
        }

        private static System.Collections.Immutable.ImmutableArray<(IMethodSymbol Method, HashSet<ISymbol> CollectionRefs)> ComputeTypeForEachLoops(Compilation compilation, INamedTypeSymbol type)
        {
            var builder = System.Collections.Immutable.ImmutableArray.CreateBuilder<(IMethodSymbol Method, HashSet<ISymbol> CollectionRefs)>();
            foreach (var syntaxReference in type.DeclarationsIn(compilation))
            {
                var declaration = syntaxReference.GetSyntax();
                if (!compilation.ContainsSyntaxTree(declaration.SyntaxTree))
                {
                    continue;
                }

                var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, declaration.SyntaxTree);
                foreach (var loop in declaration.DescendantNodes().OfType<ForEachStatementSyntax>())
                {
                    if (model.GetEnclosingSymbol(loop.SpanStart) is IMethodSymbol other
                        && model.GetOperation(loop) is IForEachLoopOperation otherLoop)
                    {
                        var refs = new HashSet<ISymbol>(StateWrites.Referenced(otherLoop.Collection), SymbolEqualityComparer.Default);
                        if (refs.Any(s => s is IFieldSymbol or IPropertySymbol))
                        {
                            builder.Add((other.OriginalDefinition, refs));
                        }
                    }
                }
            }

            return builder.ToImmutable();
        }
    }
}
