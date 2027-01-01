using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.Limits
{
    // A number kept, returned or handed on is a limit only where it reaches the bound itself: unchanged, or with something added or
    // taken away. Once it is calculated with in any other way it counts only where the result sizes an allocation.
    internal sealed partial class BoundUse
    {
        // Every: the uses of a constant. Kept: the uses of a kept number. Sizes: the uses of what was calculated from a kept number.
        private enum Counting
        {
            Every,
            Kept,
            Sizes,
        }

        private static readonly (string Type, string[] Members)[] AllocatingApis =
        {
            ("System.Buffers.ArrayPool`1", new[] { "Rent" }),
            ("System.Array", new[] { "Resize" }),
        };

        private readonly Counting _counting;
        private readonly BoundUse? _sizes;

        private BoundUse(BoundUse from, Counting counting, BoundUse? sizes)
            : this(from._compilation, from._modelOf, from._isClassOneLocation)
        {
            _counting = counting;
            _sizes = sizes;
        }

        /// <summary>The same question for a number that is kept, returned or handed on.</summary>
        public BoundUse ForKeptNumbers() => new(this, Counting.Kept, new BoundUse(this, Counting.Sizes, sizes: null));

        /// <summary>Whether code anywhere computes the next value of <paramref name="symbol"/> from the one it has.</summary>
        public bool IsChangedFromItself(ISymbol symbol) =>
            UsesOf(symbol.OriginalDefinition).Any(use => use.Node.Parent switch
            {
                PrefixUnaryExpressionSyntax step => step.IsKind(SyntaxKind.PreIncrementExpression) || step.IsKind(SyntaxKind.PreDecrementExpression),
                PostfixUnaryExpressionSyntax step => step.IsKind(SyntaxKind.PostIncrementExpression) || step.IsKind(SyntaxKind.PostDecrementExpression),
                AssignmentExpressionSyntax assignment when ReferenceEquals(assignment.Left, use.Node) =>
                    !assignment.IsKind(SyntaxKind.CoalesceAssignmentExpression)
                    && (!assignment.IsKind(SyntaxKind.SimpleAssignmentExpression)
                        || assignment.Right.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(name => Names(name, use.Model, symbol))),
                _ => false,
            });

        // Changed from its own value by something other than adding or taking away.
        private bool IsRemixed(ISymbol symbol) =>
            UsesOf(symbol).Any(use => use.Node.Parent is AssignmentExpressionSyntax assignment && ReferenceEquals(assignment.Left, use.Node)
                && (assignment.IsKind(SyntaxKind.SimpleAssignmentExpression)
                    ? assignment.Right.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>()
                        .Any(name => Names(name, use.Model, symbol) && IsMixedWithin(name, assignment.Right))
                    : Calculates(assignment)));

        private static bool IsMixedWithin(SyntaxNode name, SyntaxNode value) =>
            name.AncestorsAndSelf()
                .TakeWhile(node => node != value.Parent)
                .OfType<BinaryExpressionSyntax>()
                .Any(binary => (IsArithmetic(binary) || IsBitwise(binary)) && !IsAddition(binary));

        private static bool IsAddition(BinaryExpressionSyntax binary) =>
            binary.IsKind(SyntaxKind.AddExpression) || binary.IsKind(SyntaxKind.SubtractExpression);

        // A compound assignment that does more than add or take away.
        private static bool Calculates(AssignmentExpressionSyntax assignment) =>
            !assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) && !assignment.IsKind(SyntaxKind.CoalesceAssignmentExpression)
            && !assignment.IsKind(SyntaxKind.AddAssignmentExpression) && !assignment.IsKind(SyntaxKind.SubtractAssignmentExpression);

        // Two reads of the same member rank one against the other. Compared with a constant, the constant is the limit, unless the
        // number is counted to it.
        private bool IsLimitingComparison(BinaryExpressionSyntax comparison, SyntaxNode node, SemanticModel model)
        {
            var other = ReferenceEquals(comparison.Left, node) ? comparison.Right : comparison.Left;
            return !(node is ExpressionSyntax own && model.GetSymbolInfo(own).Symbol is { } compared && Names(other, model, compared))
                && (!model.GetConstantValue(other).HasValue || IsCounted(node, model));
        }

        // A value that is tested against a constant before it is used as a place says which one it is (none, the first), not how many.
        private BoundAnswer AtIndex(SyntaxNode node, SemanticModel model) =>
            _counting != Counting.Every && node is ExpressionSyntax place && model.GetSymbolInfo(place).Symbol is { } held
                && UsesOf(held.OriginalDefinition).Any(use => IsComparedWithAConstant(use.Node, use.Model))
                    ? default
                    : Bound("index");

        private static bool IsComparedWithAConstant(SyntaxNode use, SemanticModel model)
        {
            var node = Read(use);
            return node.Parent is BinaryExpressionSyntax binary && !IsArithmetic(binary) && !IsBitwise(binary)
                && model.GetConstantValue(ReferenceEquals(binary.Left, node) ? binary.Right : binary.Left).HasValue;
        }

        // The same walk, with its own record of what it has visited.
        private static Walk Afresh(Walk walk) => walk with { Visits = new[] { Seen.New(), Seen.New(), Seen.New() } };
    }
}
