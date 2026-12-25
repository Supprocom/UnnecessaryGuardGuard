using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.Overrides
{
    /// <summary>Finds the override blocks of one syntax tree (spec section 5).</summary>
    internal static class OverrideParser
    {
        public const string HeaderPrefix = "// UGG override:";

        private const string LinePrefix = "// ";

        private static readonly char[] IdSeparator = { ',' };

        /// <summary>Every override block of the tree, in source order.</summary>
        public static ImmutableArray<OverrideBlock> Parse(SyntaxTree tree)
        {
            var builder = ImmutableArray.CreateBuilder<OverrideBlock>();
            var text = tree.GetText().ToString();
            var found = text.IndexOf(HeaderPrefix, StringComparison.Ordinal);
            if (found < 0)
            {
                return builder.ToImmutable();
            }

            // A block can only start where the header text is: look at the tokens that own those positions instead of every token.
            var root = tree.GetRoot();
            var lines = new List<SyntaxTrivia>();
            var last = default(SyntaxToken);
            while (found >= 0)
            {
                var token = root.FindToken(found, findInsideTrivia: true);
                if (token != last)
                {
                    last = token;
                    if (token.HasLeadingTrivia)
                    {
                        ScanLeadingTrivia(tree, token, lines, builder);
                    }
                }

                found = text.IndexOf(HeaderPrefix, found + HeaderPrefix.Length, StringComparison.Ordinal);
            }

            return builder.ToImmutable();
        }

        /// <summary>
        /// The key of the node a diagnostic at <paramref name="position"/> belongs to: the innermost statement, member
        /// declaration or directive that holds it. Null when none does.
        /// </summary>
        public static TargetKey? InnermostTarget(SyntaxNode root, int position)
        {
            var token = root.FindToken(position, findInsideTrivia: true);
            for (var node = token.Parent; node is not null; node = node.Parent)
            {
                if (node is DirectiveTriviaSyntax or MemberDeclarationSyntax)
                {
                    return KeyOf(node);
                }

                if (node is StatementSyntax)
                {
                    // A top-level statement is wrapped in a member declaration of the same span.
                    return KeyOf(node.Parent is GlobalStatementSyntax global ? global : node);
                }
            }

            return null;
        }

        private static void ScanLeadingTrivia(SyntaxTree tree, SyntaxToken token, List<SyntaxTrivia> lines, ImmutableArray<OverrideBlock>.Builder builder)
        {
            lines.Clear();
            var lineBreaks = 0;
            foreach (var trivia in token.LeadingTrivia)
            {
                switch (trivia.Kind())
                {
                    case SyntaxKind.WhitespaceTrivia:
                        break;
                    case SyntaxKind.EndOfLineTrivia:
                        lineBreaks++;
                        break;
                    case SyntaxKind.SingleLineCommentTrivia:
                        // UGG override: UGG7001
                        // Why: the source of the 1 is the override syntax (spec): the comment block sits directly above its statement, so one line break (the end of the comment line) is allowed and a second one is a blank line that ends the block.
                        if (lines.Count > 0 && lineBreaks > 1)
                        {
                            AddBlock(tree, lines, null, builder);
                            lines.Clear();
                        }

                        lines.Add(trivia);
                        lineBreaks = 0;
                        break;
                    default:
                        if (lines.Count > 0)
                        {
                            // UGG override: UGG7001
                            // Why: the source of the 1 is the override syntax (spec): the comment block sits directly above its target, so one line break (the end of the comment line) is allowed between them and no more.
                            var directive = trivia.IsDirective && lineBreaks <= 1 ? trivia.GetStructure() : null;
                            AddBlock(tree, lines, directive is null ? null : KeyOf(directive), builder);
                            lines.Clear();
                        }

                        lineBreaks = 0;
                        break;
                }
            }

            if (lines.Count > 0)
            {
                // UGG override: UGG7001
                // Why: the source of the 1 is the override syntax (spec): the comment block sits directly above its target, so one line break (the end of the comment line) is allowed between them and no more.
                AddBlock(tree, lines, lineBreaks <= 1 ? TargetOfToken(token) : null, builder);
                lines.Clear();
            }
        }

        private static void AddBlock(SyntaxTree tree, List<SyntaxTrivia> lines, TargetKey? target, ImmutableArray<OverrideBlock>.Builder builder)
        {
            // A header under another comment line is in the wrong place: it covers nothing, and is reported for that.
            if (!IsHeader(lines[0]))
            {
                builder.AddRange(lines.Where(IsHeader)
                    .Select(line => Block(tree, line, ImmutableArray<string>.Empty, null))
                    .Where(block => block.Ids.All(id => UggDescriptors.Find(id) is not null)));
                return;
            }

            // A header inside the run starts a block of its own, so that each override is judged by what it covers. Headers with
            // nothing between them share the lines under the last one.
            var blocks = new List<OverrideBlock>();
            var shared = ImmutableArray<string>.Empty;
            var rest = new List<string>();
            foreach (var line in Enumerable.Reverse(lines))
            {
                var text = line.ToString();
                if (!IsHeader(line))
                {
                    rest.Insert(0, text.StartsWith(LinePrefix, StringComparison.Ordinal) ? text.Substring(LinePrefix.Length) : text);
                    continue;
                }

                if (rest.Any())
                {
                    shared = rest.ToImmutableArray();
                    rest.Clear();
                }

                blocks.Add(Block(tree, line, shared, target));
            }

            builder.AddRange(Enumerable.Reverse(blocks));
        }

        private static bool IsHeader(SyntaxTrivia line) => line.ToString().StartsWith(HeaderPrefix, StringComparison.Ordinal);

        private static OverrideBlock Block(SyntaxTree tree, SyntaxTrivia header, ImmutableArray<string> rest, TargetKey? target)
        {
            var ids = new List<string>();
            foreach (var part in header.ToString().Substring(HeaderPrefix.Length).Split(IdSeparator))
            {
                var id = part.Trim();
                if (!ids.Contains(id, StringComparer.Ordinal))
                {
                    ids.Add(id);
                }
            }

            return new OverrideBlock(tree, header.Span, ids.ToImmutableArray(), rest, target);
        }

        /// <summary>The outermost statement or member declaration whose first token is <paramref name="token"/>.</summary>
        private static TargetKey? TargetOfToken(SyntaxToken token)
        {
            TargetKey? result = null;
            for (var node = token.Parent; node is not null && node.GetFirstToken() == token; node = node.Parent)
            {
                if (node is StatementSyntax or MemberDeclarationSyntax)
                {
                    result = KeyOf(node);
                }
            }

            return result;
        }

        private static TargetKey KeyOf(SyntaxNode node) => new(node.Span.Start, node.Span.End, node.RawKind);
    }
}
