using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>
    /// Puts guards behind <c>UggSwitch.Off(N)</c> (spec 10.3), or deletes them, in the source of a copy. Guards are found by
    /// the start and kind of their node in the original tree.
    /// </summary>
    internal sealed class SwitchRewriter : CSharpSyntaxRewriter
    {
        private readonly Dictionary<(int Start, int Kind), SwitchSpec> _specs = new();
        private readonly HashSet<int> _applied = new();

        private SwitchRewriter(IEnumerable<SwitchSpec> specs)
        {
            foreach (var spec in specs)
            {
                _specs[(spec.NodeStart, spec.NodeRawKind)] = spec;
            }
        }

        /// <summary>Rewrites one tree. Guards of shapes the rewriter has no rule for come back in <see cref="RewriteResult.Unsupported"/>.</summary>
        public static RewriteResult Rewrite(SyntaxTree tree, IEnumerable<SwitchSpec> specs)
        {
            var list = specs.ToList();
            var rewriter = new SwitchRewriter(list);
            var text = rewriter.Visit(tree.GetRoot()).ToFullString();
            return new RewriteResult(text, list.Where(s => !rewriter._applied.Contains(s.Number)).Select(s => s.Number).ToImmutableArray());
        }

        public override SyntaxNode? VisitIfStatement(IfStatementSyntax node)
        {
            var visited = (IfStatementSyntax)base.VisitIfStatement(node)!;
            if (!TryGet(node, out var spec))
            {
                return visited;
            }

            _applied.Add(spec.Number);
            return visited.WithCondition(FireCondition(visited.Condition, spec, firesWhenFalse: spec.FiresWhenConditionFalse).WithTriviaFrom(visited.Condition));
        }

        public override SyntaxNode? VisitConditionalExpression(ConditionalExpressionSyntax node)
        {
            var visited = (ConditionalExpressionSyntax)base.VisitConditionalExpression(node)!;
            if (!TryGet(node, out var spec))
            {
                return visited;
            }

            if (spec.Kind == GuardKind.Clamp)
            {
                return ClampReplacement(node, visited, spec);
            }

            if (node.WhenTrue is ThrowExpressionSyntax)
            {
                _applied.Add(spec.Number);
                return visited.WithCondition(FireCondition(visited.Condition, spec, firesWhenFalse: false).WithTriviaFrom(visited.Condition));
            }

            if (node.WhenFalse is ThrowExpressionSyntax)
            {
                _applied.Add(spec.Number);
                return visited.WithCondition(FireCondition(visited.Condition, spec, firesWhenFalse: true).WithTriviaFrom(visited.Condition));
            }

            return visited;
        }

        public override SyntaxNode? VisitBinaryExpression(BinaryExpressionSyntax node)
        {
            var visited = (BinaryExpressionSyntax)base.VisitBinaryExpression(node)!;
            if (!TryGet(node, out var spec) || !visited.IsKind(SyntaxKind.CoalesceExpression) || visited.Right is not ThrowExpressionSyntax thrown)
            {
                return visited;
            }

            _applied.Add(spec.Number);
            ExpressionSyntax replacement = spec.Mode == SwitchMode.Delete
                ? DefaultLiteral()
                : SyntaxFactory.ParenthesizedExpression(SyntaxFactory.ConditionalExpression(OffCall(spec.Number), DefaultLiteral(), thrown));
            return visited.WithRight(replacement.WithTriviaFrom(visited.Right));
        }

        public override SyntaxNode? VisitInvocationExpression(InvocationExpressionSyntax node)
        {
            var visited = (InvocationExpressionSyntax)base.VisitInvocationExpression(node)!;
            return TryGet(node, out var spec) && spec.Kind == GuardKind.Clamp ? ClampReplacement(node, visited, spec) : visited;
        }

        public override SyntaxNode? VisitExpressionStatement(ExpressionStatementSyntax node)
        {
            var visited = (ExpressionStatementSyntax)base.VisitExpressionStatement(node)!;
            if (!TryGet(node.Expression, out var spec) || spec.Kind == GuardKind.Clamp || node.Expression is not InvocationExpressionSyntax)
            {
                return visited;
            }

            // A throw helper: the call runs only when its switch is not off. A block keeps an enclosing else binding.
            _applied.Add(spec.Number);
            if (spec.Mode == SwitchMode.Delete)
            {
                return SyntaxFactory.Block().WithTriviaFrom(visited);
            }

            var guarded = SyntaxFactory.IfStatement(
                SyntaxFactory.PrefixUnaryExpression(SyntaxKind.LogicalNotExpression, OffCall(spec.Number)),
                visited.WithoutLeadingTrivia());
            return SyntaxFactory.Block(guarded).WithLeadingTrivia(visited.GetLeadingTrivia()).WithTrailingTrivia(visited.GetTrailingTrivia());
        }

        public override SyntaxNode? VisitCatchClause(CatchClauseSyntax node)
        {
            var visited = (CatchClauseSyntax)base.VisitCatchClause(node)!;
            if (!TryGet(node, out var spec))
            {
                return visited;
            }

            _applied.Add(spec.Number);
            ExpressionSyntax filter;
            if (spec.Mode == SwitchMode.Delete)
            {
                filter = SyntaxFactory.LiteralExpression(SyntaxKind.FalseLiteralExpression);
            }
            else
            {
                var notOff = SyntaxFactory.PrefixUnaryExpression(SyntaxKind.LogicalNotExpression, OffCall(spec.Number));
                filter = visited.Filter is { } existing
                    ? SyntaxFactory.BinaryExpression(SyntaxKind.LogicalAndExpression, Parenthesized(existing.FilterExpression), notOff)
                    : notOff;
            }

            return visited.WithFilter(SyntaxFactory.CatchFilterClause(filter).WithTrailingTrivia(SyntaxFactory.Space).WithLeadingTrivia(SyntaxFactory.Space));
        }

        private bool TryGet(SyntaxNode original, out SwitchSpec spec) => _specs.TryGetValue((original.SpanStart, original.RawKind), out spec!);

        private static ExpressionSyntax FireCondition(ExpressionSyntax condition, SwitchSpec spec, bool firesWhenFalse)
        {
            if (spec.Mode == SwitchMode.Delete)
            {
                return SyntaxFactory.LiteralExpression(firesWhenFalse ? SyntaxKind.TrueLiteralExpression : SyntaxKind.FalseLiteralExpression);
            }

            var off = OffCall(spec.Number);
            return firesWhenFalse
                ? SyntaxFactory.ParenthesizedExpression(SyntaxFactory.BinaryExpression(SyntaxKind.LogicalOrExpression, Parenthesized(condition), off))
                : SyntaxFactory.ParenthesizedExpression(SyntaxFactory.BinaryExpression(SyntaxKind.LogicalAndExpression, Parenthesized(condition), SyntaxFactory.PrefixUnaryExpression(SyntaxKind.LogicalNotExpression, off)));
        }

        private ExpressionSyntax ClampReplacement(ExpressionSyntax original, ExpressionSyntax visited, SwitchSpec spec)
        {
            var input = spec.InputStart < 0
                ? null
                : original.DescendantNodesAndSelf().OfType<ExpressionSyntax>().FirstOrDefault(n => n.SpanStart == spec.InputStart && n.Span.End == spec.InputEnd);
            if (input is null || ReferenceEquals(input, original))
            {
                return visited;
            }

            _applied.Add(spec.Number);
            var rewrittenInput = (ExpressionSyntax)Visit(input)!;
            ExpressionSyntax result = spec.Mode == SwitchMode.Delete
                ? Parenthesized(rewrittenInput)
                : SyntaxFactory.ParenthesizedExpression(SyntaxFactory.ConditionalExpression(OffCall(spec.Number), Parenthesized(rewrittenInput), Parenthesized(visited)));
            return result.WithTriviaFrom(visited);
        }

        private static ParenthesizedExpressionSyntax Parenthesized(ExpressionSyntax expression) =>
            SyntaxFactory.ParenthesizedExpression(expression.WithoutTrivia());

        private static LiteralExpressionSyntax DefaultLiteral() => SyntaxFactory.LiteralExpression(SyntaxKind.DefaultLiteralExpression);

        private static InvocationExpressionSyntax OffCall(int number) =>
            SyntaxFactory.InvocationExpression(
                SyntaxFactory.MemberAccessExpression(
                    SyntaxKind.SimpleMemberAccessExpression,
                    SyntaxFactory.AliasQualifiedName(SyntaxFactory.IdentifierName(SyntaxFactory.Token(SyntaxKind.GlobalKeyword)), SyntaxFactory.IdentifierName("UggSwitch")),
                    SyntaxFactory.IdentifierName("Off")),
                SyntaxFactory.ArgumentList(SyntaxFactory.SingletonSeparatedList(
                    SyntaxFactory.Argument(SyntaxFactory.LiteralExpression(
                        SyntaxKind.NumericLiteralExpression,
                        SyntaxFactory.Literal(number.ToString(CultureInfo.InvariantCulture), number))))));
    }
}
