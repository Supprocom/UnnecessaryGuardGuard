using System;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Finds the guards by the principle that 0.1.0 does not report yet (spec 2.2), for <c>ugg report</c>. It reports nothing and
    /// raises no diagnostic; it counts them and lists them.
    /// </summary>
    internal static class UnreportedGuardCounter
    {
        /// <summary>Counts them in every tree of the compilation that <paramref name="isAnalyzed"/> accepts (the project's Compile items).</summary>
        public static UnreportedGuards Count(Compilation compilation, Func<SyntaxTree, bool> isAnalyzed)
        {
            int coalesce = 0, access = 0, where = 0, lazy = 0;
            foreach (var site in Sites(compilation, isAnalyzed))
            {
                switch (site.Form)
                {
                    case UnreportedForm.Coalesce:
                    case UnreportedForm.CoalesceAssignment:
                        coalesce++;
                        break;
                    case UnreportedForm.ConditionalAccess:
                        access++;
                        break;
                    case UnreportedForm.Where:
                        where++;
                        break;
                    case UnreportedForm.LazyInit:
                        lazy++;
                        break;
                    default:
                        throw new System.Diagnostics.UnreachableException("An UnreportedForm member has no branch here.");
                }
            }

            return new UnreportedGuards(coalesce, access, where, lazy);
        }

        /// <summary>The sites themselves, tree by tree in the compilation's order and in source order within a tree.</summary>
        public static IEnumerable<UnreportedSite> Sites(Compilation compilation, Func<SyntaxTree, bool> isAnalyzed)
        {
            foreach (var tree in compilation.SyntaxTrees)
            {
                // UGG override: UGG3002
                // Drop: source-generator and SDK-generated trees outside the project's Compile items are not counted (spec 2.7).
                // Trace: generator files not analyzed are reported in UGG0001 instead of counted as project source guards.
                if (!isAnalyzed(tree))
                {
                    continue;
                }

                var model = compilation.GetSemanticModel(tree);
                foreach (var node in tree.GetRoot().DescendantNodes())
                {
                    switch (node)
                    {
                        case BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.CoalesceExpression) && binary.Right is not ThrowExpressionSyntax:
                            yield return new UnreportedSite(node, UnreportedForm.Coalesce, binary.Right);
                            break;
                        case AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.CoalesceAssignmentExpression):
                            yield return new UnreportedSite(node, UnreportedForm.CoalesceAssignment, assignment.Right);
                            break;
                        case ConditionalAccessExpressionSyntax access:
                            yield return new UnreportedSite(node, UnreportedForm.ConditionalAccess, access.WhenNotNull);
                            break;
                        case IfStatementSyntax ifStatement when IsLazyInit(model, ifStatement):
                            yield return new UnreportedSite(node, UnreportedForm.LazyInit, ifStatement.Statement);
                            break;
                        case InvocationExpressionSyntax invocation when IsWhere(model, invocation):
                            yield return new UnreportedSite(node, UnreportedForm.Where, invocation.ArgumentList);
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        // "if (x == null) x = Create();" is the shape of "x ??= Create();" (spec 2.2); the guard finder's own detection decides.
        private static bool IsLazyInit(SemanticModel model, IfStatementSyntax ifStatement) =>
            ifStatement.Else is null
            && ifStatement.Condition is BinaryExpressionSyntax or IsPatternExpressionSyntax
            && model.GetOperation(ifStatement) is IConditionalOperation conditional
            && GuardWalker.IsLazyInit(conditional);

        private static bool IsWhere(SemanticModel model, InvocationExpressionSyntax invocation)
        {
            // The name is checked first, so the semantic model is asked only about calls that could be Where.
            var name = invocation.Expression switch
            {
                MemberAccessExpressionSyntax member => member.Name.Identifier.ValueText,
                MemberBindingExpressionSyntax binding => binding.Name.Identifier.ValueText,
                IdentifierNameSyntax identifier => identifier.Identifier.ValueText,
                _ => null,
            };
            if (!string.Equals(name, "Where", StringComparison.Ordinal))
            {
                return false;
            }

            return model.GetSymbolInfo(invocation).Symbol is IMethodSymbol method
                && (method.ReducedFrom ?? method).ContainingType is { Name: "Enumerable" or "Queryable", ContainingNamespace: { Name: "Linq", ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true } } };
        }
    }
}
