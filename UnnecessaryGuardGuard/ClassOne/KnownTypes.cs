using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// What a guard part that tests a value's type says about it when it is true: the value is an instance of one of the classes (or of a class
    /// derived from one). A later type test of the same value against a class that neither derives from one of them nor is derived from it is
    /// false by the single inheritance of classes, so its branch is never taken.
    /// </summary>
    internal sealed class KnownTypes
    {
        private readonly ISymbol _value;
        private readonly IReadOnlyList<INamedTypeSymbol> _classes;

        private KnownTypes(ISymbol value, IReadOnlyList<INamedTypeSymbol> classes)
        {
            _value = value;
            _classes = classes;
        }

        /// <summary>
        /// The types the part, when true, says the value has; null when it says none or something this does not read. The part must be a type
        /// test itself (not a test inside a comparison or a negation) of a guard that fires when its condition is true.
        /// </summary>
        public static KnownTypes? Of(FirePart part, bool firesWhenConditionFalse, SyntaxNode condition)
        {
            if (firesWhenConditionFalse || NegatedBetween(part.Syntax, condition))
            {
                return null;
            }

            var classes = new List<INamedTypeSymbol>();
            switch (part.Source)
            {
                case IIsPatternOperation test when StatementSafety.SymbolOf(test.Value) is { } value:
                    return Collect(test.Pattern, classes) && classes.Count > 0 && classes.All(IsClass) ? new KnownTypes(value, classes) : null;
                case IIsTypeOperation { IsNegated: false, TypeOperand: INamedTypeSymbol type } typeTest when StatementSafety.SymbolOf(typeTest.ValueOperand) is { } typed:
                    return IsClass(type) ? new KnownTypes(typed, new[] { type }) : null;
                default:
                    return null;
            }
        }

        // True when a logical not stands between the part and the condition (so the part being true means the test being false).
        private static bool NegatedBetween(SyntaxNode part, SyntaxNode condition)
        {
            for (SyntaxNode? node = part; node is not null && !ReferenceEquals(node, condition); node = node.Parent)
            {
                if (node.Parent is PrefixUnaryExpressionSyntax prefix && prefix.IsKind(SyntaxKind.LogicalNotExpression))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The blocks of the run the code can reach: the branch of a type test the types make false is not taken.</summary>
        public static IReadOnlyList<MethodFacts.ForwardBlock> Live(MethodFacts.ForwardRun run, int seedBlock, KnownTypes? known)
        {
            if (known is null || run.Reached.Any(block => WritesValue(block.Block, known._value)))
            {
                return run.Reached;
            }

            Dictionary<int, MethodFacts.ForwardBlock> byOrdinal = run.Reached.ToDictionary(block => block.Block.Ordinal);
            var live = new List<MethodFacts.ForwardBlock>();
            var seen = new HashSet<int>();
            var pending = new Stack<int>();
            pending.Push(seedBlock);
            while (pending.Count > 0)
            {
                int ordinal = pending.Pop();
                if (!seen.Add(ordinal) || !byOrdinal.TryGetValue(ordinal, out MethodFacts.ForwardBlock? block))
                {
                    continue;
                }

                live.Add(block);
                bool? decided = known.ConditionOf(block.Block);
                foreach (ControlFlowBranch? branch in new[] { block.Block.FallThroughSuccessor, block.Block.ConditionalSuccessor })
                {
                    bool isConditional = ReferenceEquals(branch, block.Block.ConditionalSuccessor);
                    bool skipped = decided is { } truth && isConditional != (truth == (block.Block.ConditionKind == ControlFlowConditionKind.WhenTrue));
                    if (branch?.Destination is { } destination && !skipped)
                    {
                        pending.Push(destination.Ordinal);
                    }
                }
            }

            return live;
        }

        private static bool WritesValue(BasicBlock block, ISymbol value)
        {
            IEnumerable<IOperation> operations = block.BranchValue is { } branchValue ? block.Operations.Append(branchValue) : block.Operations;
            return operations.Any(operation => StatementSafety.Writes(operation).Contains(value, SymbolEqualityComparer.Default));
        }

        // The value of the block's condition when it is a type test of the known value that the known types decide, else null.
        private bool? ConditionOf(BasicBlock block)
        {
            if (block.ConditionKind == ControlFlowConditionKind.None || block.BranchValue is not { } condition)
            {
                return null;
            }

            while (condition is IParenthesizedOperation parenthesized)
            {
                condition = parenthesized.Operand;
            }

            switch (condition)
            {
                case IIsPatternOperation test when SymbolEqualityComparer.Default.Equals(StatementSafety.SymbolOf(test.Value), _value):
                    return Decide(test.Pattern);
                case IIsTypeOperation { TypeOperand: INamedTypeSymbol type } typeTest when SymbolEqualityComparer.Default.Equals(StatementSafety.SymbolOf(typeTest.ValueOperand), _value):
                    return Excluded(type) ? typeTest.IsNegated : null;
                default:
                    return null;
            }
        }

        private bool? Decide(IPatternOperation pattern)
        {
            switch (pattern)
            {
                case INegatedPatternOperation negated:
                    return Decide(negated.Pattern) is { } inner ? !inner : null;
                case ITypePatternOperation { MatchedType: INamedTypeSymbol type }:
                    return Excluded(type) ? false : null;
                case IDeclarationPatternOperation { MatchedType: INamedTypeSymbol type }:
                    return Excluded(type) ? false : null;
                default:
                    return null;
            }
        }

        private bool Excluded(INamedTypeSymbol tested) => IsClass(tested) && _classes.All(known => !Related(known, tested) && !Related(tested, known));

        private static bool IsClass(INamedTypeSymbol type) => type.TypeKind == TypeKind.Class;

        // True when the first class is the second or derives from it.
        private static bool Related(INamedTypeSymbol derived, INamedTypeSymbol baseType)
        {
            for (INamedTypeSymbol? current = derived; current is not null; current = current.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, baseType.OriginalDefinition))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Collect(IPatternOperation pattern, List<INamedTypeSymbol> classes)
        {
            switch (pattern)
            {
                case IBinaryPatternOperation { OperatorKind: BinaryOperatorKind.Or } or:
                    return Collect(or.LeftPattern, classes) && Collect(or.RightPattern, classes);
                case ITypePatternOperation { MatchedType: INamedTypeSymbol type }:
                    classes.Add(type);
                    return true;
                case IDeclarationPatternOperation { MatchedType: INamedTypeSymbol type }:
                    classes.Add(type);
                    return true;
                default:
                    return false;
            }
        }
    }
}
