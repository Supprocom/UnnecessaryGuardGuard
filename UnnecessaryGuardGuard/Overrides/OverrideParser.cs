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

        private const string DocumentationPrefix = "///";

        private const string PlainPrefix = "////";

        private static readonly char[] IdSeparator = { ',' };

        /// <summary>
        /// Every override block of the tree, in source order. <paramref name="misplaced"/>, when given, gets every header that covers
        /// nothing because of where it stands: below another line of its comment block, or after code on its line.
        /// </summary>
        public static ImmutableArray<OverrideBlock> Parse(SyntaxTree tree, ImmutableArray<MisplacedHeader>.Builder? misplaced = null)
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
                        ScanLeadingTrivia(tree, token, lines, builder, misplaced);
                    }

                    if (misplaced is not null && token.HasTrailingTrivia)
                    {
                        misplaced.AddRange(token.TrailingTrivia.Where(IsHeader).Select(comment => new MisplacedHeader(tree, comment.Span, AfterCode: true)));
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

        private static bool IsHeader(SyntaxTrivia trivia) =>
            trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) && trivia.ToString().StartsWith(HeaderPrefix, StringComparison.Ordinal);

        private static bool IsDocumentationLine(SyntaxTrivia trivia)
        {
            var text = trivia.ToString();
            return text.StartsWith(DocumentationPrefix, StringComparison.Ordinal) && !text.StartsWith(PlainPrefix, StringComparison.Ordinal);
        }

        private static void ScanLeadingTrivia(
            SyntaxTree tree,
            SyntaxToken token,
            List<SyntaxTrivia> lines,
            ImmutableArray<OverrideBlock>.Builder builder,
            ImmutableArray<MisplacedHeader>.Builder? misplaced)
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
                    case SyntaxKind.SingleLineCommentTrivia when lines.Count == 0 && IsDocumentationLine(trivia):
                        // A build that writes no documentation file reads a /// line as a plain comment: it starts no block there either.
                        lineBreaks = 0;
                        break;
                    case SyntaxKind.SingleLineCommentTrivia:
                        // UGG override: UGG7001
                        // Why: the source of the 1 is the override syntax (spec): the comment block sits directly above its statement, so one line break (the end of the comment line) is allowed and a second one is a blank line that ends the block.
                        if (lines.Count > 0 && lineBreaks > 1)
                        {
                            AddBlock(tree, lines, null, builder, misplaced);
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
                            AddBlock(tree, lines, directive is null ? null : KeyOf(directive), builder, misplaced);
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
                AddBlock(tree, lines, lineBreaks <= 1 ? TargetOfToken(token) : null, builder, misplaced);
                lines.Clear();
            }
        }

        private static void AddBlock(
            SyntaxTree tree,
            List<SyntaxTrivia> lines,
            TargetKey? target,
            ImmutableArray<OverrideBlock>.Builder builder,
            ImmutableArray<MisplacedHeader>.Builder? misplaced)
        {
            var header = lines[0];
            if (!IsHeader(header))
            {
                // A header under another comment line is in the wrong place: it covers nothing, and is reported for that.
                builder.AddRange(lines.Where(IsHeader).Select(line => Block(tree, line, ImmutableArray<string>.Empty, null, misplaced: true)));
                return;
            }

            // Only the first line's IDs are read: a header further down in the block covers nothing.
            misplaced?.AddRange(lines.Skip(1).Where(IsHeader).Select(comment => new MisplacedHeader(tree, comment.Span, AfterCode: false, Second: true)));
            var rest = lines.Skip(1)
                .Where(line => !IsHeader(line))
                .Select(line =>
                {
                    var text = line.ToString();
                    return text.StartsWith(LinePrefix, StringComparison.Ordinal) ? text.Substring(LinePrefix.Length) : text;
                })
                .ToImmutableArray();
            builder.Add(Block(tree, header, rest, target, misplaced: false));
        }

        private static OverrideBlock Block(SyntaxTree tree, SyntaxTrivia header, ImmutableArray<string> rest, TargetKey? target, bool misplaced)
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

            return new OverrideBlock(tree, header.Span, ids.ToImmutableArray(), rest, target, misplaced);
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
