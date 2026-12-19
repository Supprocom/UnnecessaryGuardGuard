using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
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
            // UGG override: UGG4003
            // Why: base is Roslyn's generated CSharpSyntaxRewriter, which returns the node it updated (node.Update(...)) of the same kind, and never null for the non-null node it is given.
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
            // UGG override: UGG4003
            // Why: base is Roslyn's generated CSharpSyntaxRewriter, which returns the node it updated (node.Update(...)) of the same kind, and never null for the non-null node it is given.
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
            // UGG override: UGG4003
            // Why: base is Roslyn's generated CSharpSyntaxRewriter, which returns the node it updated (node.Update(...)) of the same kind, and never null for the non-null node it is given.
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
            // UGG override: UGG4003
            // Why: base is Roslyn's generated CSharpSyntaxRewriter, which returns the node it updated (node.Update(...)) of the same kind, and never null for the non-null node it is given.
            var visited = (InvocationExpressionSyntax)base.VisitInvocationExpression(node)!;
            return TryGet(node, out var spec) && spec.Kind == GuardKind.Clamp ? ClampReplacement(node, visited, spec) : visited;
        }

        public override SyntaxNode? VisitExpressionStatement(ExpressionStatementSyntax node)
        {
            // UGG override: UGG4003
            // Why: base is Roslyn's generated CSharpSyntaxRewriter, which returns the node it updated (node.Update(...)) of the same kind, and never null for the non-null node it is given.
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
            // UGG override: UGG4003
            // Why: base is Roslyn's generated CSharpSyntaxRewriter, which returns the node it updated (node.Update(...)) of the same kind, and never null for the non-null node it is given.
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

        public override SyntaxNode? VisitSwitchStatement(SwitchStatementSyntax node)
        {
            // UGG override: UGG4003
            // Why: base is Roslyn's generated CSharpSyntaxRewriter, which returns the node it updated (node.Update(...)) of the same kind, and never null for the non-null node it is given.
            var visited = (SwitchStatementSyntax)base.VisitSwitchStatement(node)!;
            var changed = false;
            var sections = new List<SwitchSectionSyntax>(visited.Sections.Count + 1);
            for (var i = 0; i < node.Sections.Count; i++)
            {
                if (TryGet(node.Sections[i], out var sectionSpec) && TryAddRewrittenDefaultSection(sections, visited.Sections[i], sectionSpec))
                {
                    _applied.Add(sectionSpec.Number);
                    changed = true;
                }
                else
                {
                    sections.Add(visited.Sections[i]);
                }
            }

            if (TryGet(node, out var switchSpec))
            {
                _applied.Add(switchSpec.Number);
                changed = true;
                sections.Add(MissingDefaultSection(switchSpec));
            }

            return changed ? visited.WithSections(SyntaxFactory.List(sections)) : visited;
        }

        public override SyntaxNode? VisitSwitchExpression(SwitchExpressionSyntax node)
        {
            // UGG override: UGG4003
            // Why: base is Roslyn's generated CSharpSyntaxRewriter, which returns the node it updated (node.Update(...)) of the same kind, and never null for the non-null node it is given.
            var visited = (SwitchExpressionSyntax)base.VisitSwitchExpression(node)!;
            var changed = false;
            var arms = new List<SwitchExpressionArmSyntax>(visited.Arms.Count + 1);
            for (var i = 0; i < node.Arms.Count; i++)
            {
                if (TryGet(node.Arms[i], out var spec))
                {
                    _applied.Add(spec.Number);
                    changed = true;
                    AddRewrittenArm(arms, visited.Arms[i], spec);
                }
                else
                {
                    arms.Add(visited.Arms[i]);
                }
            }

            return changed ? visited.WithArms(SyntaxFactory.SeparatedList(arms)) : visited;
        }

        private bool TryGet(SyntaxNode original, [NotNullWhen(true)] out SwitchSpec? spec) =>
            _specs.TryGetValue((original.SpanStart, original.RawKind), out spec);

        private static ExpressionSyntax FireCondition(ExpressionSyntax condition, SwitchSpec spec, bool firesWhenFalse)
        {
            var variables = DeclaredVariables(condition);
            if (spec.Mode == SwitchMode.Delete && variables.Count == 0)
            {
                return SyntaxFactory.LiteralExpression(firesWhenFalse ? SyntaxKind.TrueLiteralExpression : SyntaxKind.FalseLiteralExpression);
            }

            ExpressionSyntax off = spec.Mode == SwitchMode.Delete
                ? SyntaxFactory.LiteralExpression(SyntaxKind.TrueLiteralExpression)
                : OffCall(spec.Number);
            foreach (var name in variables)
            {
                off = SyntaxFactory.BinaryExpression(SyntaxKind.LogicalAndExpression, off, DefaultCall(name));
            }

            ExpressionSyntax right = variables.Count > 0 ? SyntaxFactory.ParenthesizedExpression(off) : off;
            return firesWhenFalse
                ? SyntaxFactory.ParenthesizedExpression(SyntaxFactory.BinaryExpression(SyntaxKind.LogicalOrExpression, Parenthesized(condition), right))
                : SyntaxFactory.ParenthesizedExpression(SyntaxFactory.BinaryExpression(SyntaxKind.LogicalAndExpression, Parenthesized(condition), SyntaxFactory.PrefixUnaryExpression(SyntaxKind.LogicalNotExpression, right)));
        }

        private static List<string> DeclaredVariables(SyntaxNode condition)
        {
            var names = new List<string>();
            CollectDeclaredVariables(condition, names);
            return names;
        }

        private static void CollectDeclaredVariables(SyntaxNode node, List<string> names)
        {
            foreach (var child in node.ChildNodes())
            {
                if (child is not AnonymousFunctionExpressionSyntax and not QueryExpressionSyntax)
                {
                    if (child is SingleVariableDesignationSyntax designation
                        && !string.Equals(designation.Identifier.ValueText, "_", System.StringComparison.Ordinal)
                        && !names.Contains(designation.Identifier.ValueText, System.StringComparer.Ordinal))
                    {
                        names.Add(designation.Identifier.ValueText);
                    }

                    CollectDeclaredVariables(child, names);
                }
            }
        }

        private static InvocationExpressionSyntax DefaultCall(string variableName) =>
            SyntaxFactory.InvocationExpression(
                SyntaxFactory.MemberAccessExpression(
                    SyntaxKind.SimpleMemberAccessExpression,
                    SyntaxFactory.AliasQualifiedName(SyntaxFactory.IdentifierName(SyntaxFactory.Token(SyntaxKind.GlobalKeyword)), SyntaxFactory.IdentifierName("UggSwitch")),
                    SyntaxFactory.IdentifierName("Default")),
                SyntaxFactory.ArgumentList(SyntaxFactory.SingletonSeparatedList(
                    SyntaxFactory.Argument(
                        nameColon: null,
                        SyntaxFactory.Token(SyntaxKind.OutKeyword).WithTrailingTrivia(SyntaxFactory.Space),
                        SyntaxFactory.IdentifierName(variableName)))));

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
            var rewrittenInput = (ExpressionSyntax)Visit(input);
            ExpressionSyntax result = spec.Mode == SwitchMode.Delete
                ? Parenthesized(rewrittenInput)
                : SyntaxFactory.ParenthesizedExpression(SyntaxFactory.ConditionalExpression(OffCall(spec.Number), Parenthesized(rewrittenInput), Parenthesized(visited)));
            return result.WithTriviaFrom(visited);
        }

        /// <summary>
        /// Rewrites the section that holds the <c>default</c> label. A section that shares its body with constant case labels
        /// keeps the body once: the default label moves to a section of its own that jumps to the first case label with
        /// <c>goto case</c>, so locals declared in the shared body are declared once. Returns false, with nothing added, for
        /// a shared section that has no constant case label to jump to.
        /// </summary>
        private static bool TryAddRewrittenDefaultSection(List<SwitchSectionSyntax> sections, SwitchSectionSyntax section, SwitchSpec spec)
        {
            var defaultLabel = section.Labels.OfType<DefaultSwitchLabelSyntax>().FirstOrDefault();
            if (defaultLabel is null)
            {
                return false;
            }

            if (section.Labels.Count == 1)
            {
                var statements = spec.Mode == SwitchMode.Delete
                    ? SyntaxFactory.SingletonList<StatementSyntax>(ThrowUnhandledStatement())
                    : section.Statements.Insert(0, IfOffThrowUnhandled(spec.Number));
                sections.Add(section.WithStatements(statements));
                return true;
            }

            var target = section.Labels.OfType<CaseSwitchLabelSyntax>().FirstOrDefault();
            if (target is null)
            {
                return false;
            }

            var defaultStatements = spec.Mode == SwitchMode.Delete
                ? SyntaxFactory.SingletonList<StatementSyntax>(ThrowUnhandledStatement())
                : SyntaxFactory.List(new StatementSyntax[]
                {
                    IfOffThrowUnhandled(spec.Number),
                    SyntaxFactory.GotoStatement(
                        SyntaxKind.GotoCaseStatement,
                        SyntaxFactory.Token(SyntaxKind.GotoKeyword).WithTrailingTrivia(SyntaxFactory.Space),
                        SyntaxFactory.Token(SyntaxKind.CaseKeyword).WithTrailingTrivia(SyntaxFactory.Space),
                        target.Value.WithoutTrivia(),
                        SyntaxFactory.Token(SyntaxKind.SemicolonToken)),
                });
            sections.Add(SyntaxFactory.SwitchSection(SyntaxFactory.SingletonList<SwitchLabelSyntax>(defaultLabel), defaultStatements));
            sections.Add(section.WithLabels(SyntaxFactory.List(section.Labels.Where(l => !ReferenceEquals(l, defaultLabel)))));
            return true;
        }

        private static SwitchSectionSyntax MissingDefaultSection(SwitchSpec spec)
        {
            var statements = spec.Mode == SwitchMode.Delete
                ? SyntaxFactory.SingletonList<StatementSyntax>(ThrowUnhandledStatement())
                : SyntaxFactory.List(new StatementSyntax[] { IfOffThrowUnhandled(spec.Number), SyntaxFactory.BreakStatement() });
            return SyntaxFactory.SwitchSection(
                SyntaxFactory.SingletonList<SwitchLabelSyntax>(SyntaxFactory.DefaultSwitchLabel()),
                statements);
        }

        private static void AddRewrittenArm(List<SwitchExpressionArmSyntax> arms, SwitchExpressionArmSyntax arm, SwitchSpec spec)
        {
            if (spec.Mode == SwitchMode.Delete)
            {
                arms.Add(arm.WithExpression(ThrowUnhandledExpression().WithTriviaFrom(arm.Expression)));
                return;
            }

            var whenOff = SyntaxFactory.WhenClause(
                SyntaxFactory.Token(SyntaxKind.WhenKeyword).WithTrailingTrivia(SyntaxFactory.Space),
                OffCall(spec.Number)).WithTrailingTrivia(SyntaxFactory.Space);
            arms.Add(SyntaxFactory.SwitchExpressionArm(
                SyntaxFactory.DiscardPattern().WithTrailingTrivia(SyntaxFactory.Space),
                whenOff,
                SyntaxFactory.Token(SyntaxKind.EqualsGreaterThanToken).WithTrailingTrivia(SyntaxFactory.Space),
                ThrowUnhandledExpression()));
            arms.Add(arm);
        }

        private static IfStatementSyntax IfOffThrowUnhandled(int number) =>
            SyntaxFactory.IfStatement(OffCall(number), ThrowUnhandledStatement());

        private static ThrowStatementSyntax ThrowUnhandledStatement() =>
            SyntaxFactory.ThrowStatement(
                SyntaxFactory.Token(SyntaxKind.ThrowKeyword).WithTrailingTrivia(SyntaxFactory.Space),
                UnhandledCall(),
                SyntaxFactory.Token(SyntaxKind.SemicolonToken));

        private static ThrowExpressionSyntax ThrowUnhandledExpression() =>
            SyntaxFactory.ThrowExpression(
                SyntaxFactory.Token(SyntaxKind.ThrowKeyword).WithTrailingTrivia(SyntaxFactory.Space),
                UnhandledCall());

        private static InvocationExpressionSyntax UnhandledCall() =>
            SyntaxFactory.InvocationExpression(
                SyntaxFactory.MemberAccessExpression(
                    SyntaxKind.SimpleMemberAccessExpression,
                    SyntaxFactory.AliasQualifiedName(SyntaxFactory.IdentifierName(SyntaxFactory.Token(SyntaxKind.GlobalKeyword)), SyntaxFactory.IdentifierName("UggSwitch")),
                    SyntaxFactory.IdentifierName("Unhandled")));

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
