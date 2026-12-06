using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>The cache key of one guard's proof (spec 10.3): its method and its tests, trivia removed.</summary>
    internal static class ProofKey
    {
        private const char TokenSeparator = '\u0001';

        /// <summary>Hash of a node's tokens; comments, white space and line breaks do not count.</summary>
        public static string HashWithoutTrivia(SyntaxNode node)
        {
            var text = new StringBuilder();
            foreach (var token in node.DescendantTokens())
            {
                text.Append(token.Text).Append(TokenSeparator);
            }

            return StableHash.OfCondition(text.ToString());
        }

        /// <summary>The method's hash, then the hashes of the named test methods in ordinal order, joined by <c>+</c>.</summary>
        public static string For(SyntaxNode containingMethod, IEnumerable<SyntaxNode> testMethods)
        {
            var tests = testMethods.Select(HashWithoutTrivia).OrderBy(hash => hash, StringComparer.Ordinal);
            return HashWithoutTrivia(containingMethod) + "+" + string.Join("+", tests);
        }
    }
}
