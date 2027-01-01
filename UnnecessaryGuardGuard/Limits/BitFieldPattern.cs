using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.Limits
{
    // `(value & mask) > field`, where the field is all of the mask's bits from some bit up: the masked value is never more than the mask,
    // so the comparison asks whether all of those bits are set, and the number is a pattern and no bound.
    internal static class BitFieldPattern
    {
        /// <summary>
        /// True when <paramref name="masked"/> is <c>value &amp; mask</c> and <paramref name="compared"/> is the mask without its
        /// lowest bits.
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

            var below = unchecked((bits & (~bits + 1)) - 1);
            return bits != 0 && below != 0 && (mask & ~below) == bits;
        }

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
