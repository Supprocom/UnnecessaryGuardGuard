using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.Limits
{
    // One block of a masked value's bits, such as the exponent of a float, is a pattern to test for and no bound.
    internal static class BitFieldPattern
    {
        /// <summary>
        /// True when <paramref name="masked"/> is <c>value &amp; mask</c> and <paramref name="compared"/> is one run of set bits of
        /// that mask that starts above the lowest bit.
        /// </summary>
        public static bool Is(SyntaxNode masked, SyntaxNode compared, SemanticModel? model)
        {
            while (masked is ParenthesizedExpressionSyntax parenthesized)
            {
                masked = parenthesized.Expression;
            }

            if (model is null
                || masked is not BinaryExpressionSyntax binary
                || !binary.IsKind(SyntaxKind.BitwiseAndExpression)
                || BitsOf(compared, model) is not { } bits
                || (BitsOf(binary.Right, model) ?? BitsOf(binary.Left, model)) is not { } mask)
            {
                return false;
            }

            return bits != 0 && (bits & 1) == 0 && (bits & ~mask) == 0 && IsOneRun(bits);
        }

        // Adding the lowest set bit carries through one run and leaves none of it.
        private static bool IsOneRun(ulong bits) => (unchecked(bits + (bits & (~bits + 1))) & bits) == 0;

        private static ulong? BitsOf(SyntaxNode node, SemanticModel model) =>
            model.GetConstantValue(node).Value switch
            {
                ulong value => value,
                uint value => value,
                long value when value >= 0 => (ulong)value,
                int value when value >= 0 => (ulong)value,
                _ => null,
            };
    }
}
