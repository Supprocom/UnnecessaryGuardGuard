using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// The code that never runs after a guard whose branch always leaves (UGG1005): the branch the guard never takes (the else of an if),
    /// and the statements after the guard in its own block or switch section. Statements after an enclosing construct are left out: they run
    /// when that construct is skipped. A labelled statement ends the region (a goto can reach it); a local function is no run code.
    /// </summary>
    internal static class DeadRegion
    {
        /// <summary>One location per run of dead statements, in source order; empty when nothing is dead.</summary>
        public static ImmutableArray<Location> Of(GuardSite site)
        {
            if (UnnecessaryGuardGuard.Guards.D10Scratch.NoDeadRegion)
            {
                return ImmutableArray<Location>.Empty;
            }

            var regions = ImmutableArray.CreateBuilder<Location>();
            StatementSyntax? statement;
            switch (site.Node)
            {
                case IfStatementSyntax ifStatement:
                    StatementSyntax? neverTaken = site.FiresWhenConditionFalse ? ifStatement.Statement : ifStatement.Else?.Statement;
                    if (neverTaken is not null)
                    {
                        regions.Add(neverTaken.GetLocation());
                    }

                    statement = ifStatement;
                    break;
                default:
                    statement = EvaluatedStatement(site.Node);
                    break;
            }

            if (statement is not null)
            {
                Following(statement, regions);
            }

            return regions.ToImmutable();
        }

        // The statement whose evaluation always reaches the node: the node is the whole expression statement, or the value of a declaration or assignment.
        private static StatementSyntax? EvaluatedStatement(SyntaxNode node)
        {
            SyntaxNode? parent = node.Parent;
            while (parent is ParenthesizedExpressionSyntax)
            {
                node = parent;
                parent = parent.Parent;
            }

            return parent switch
            {
                ExpressionStatementSyntax expression when expression.Expression == node => expression,
                AssignmentExpressionSyntax { Parent: ExpressionStatementSyntax assigned } assignment when assignment.Right == node => assigned,
                EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax { Parent: LocalDeclarationStatementSyntax declaration } declarators } }
                    when declarators.Variables.Count == 1 => declaration,
                _ => null,
            };
        }

        private static void Following(StatementSyntax statement, ImmutableArray<Location>.Builder regions)
        {
            SyntaxList<StatementSyntax> siblings = statement.Parent switch
            {
                BlockSyntax block => block.Statements,
                SwitchSectionSyntax section => section.Statements,
                _ => default,
            };
            int index = siblings.IndexOf(statement);
            if (index < 0)
            {
                return;
            }

            StatementSyntax? first = null;
            StatementSyntax? last = null;
            for (int i = index + 1; i < siblings.Count; i++)
            {
                StatementSyntax next = siblings[i];
                if (next is LabeledStatementSyntax)
                {
                    break;
                }

                if (next is LocalFunctionStatementSyntax)
                {
                    Flush(first, last, regions);
                    first = null;
                    last = null;
                    continue;
                }

                first ??= next;
                last = next;
            }

            Flush(first, last, regions);
        }

        private static void Flush(StatementSyntax? first, StatementSyntax? last, ImmutableArray<Location>.Builder regions)
        {
            if (first is not null && last is not null)
            {
                regions.Add(Location.Create(first.SyntaxTree, TextSpan.FromBounds(first.SpanStart, last.Span.End)));
            }
        }
    }
}
