using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Finds the guards by the principle that 0.1.0 does not report yet (spec 2.2), for <c>ugg report</c>. It reports nothing and
    /// raises no diagnostic; it only counts.
    /// </summary>
    internal static class UnreportedGuardCounter
    {
        /// <summary>Counts them in every tree of the compilation that <paramref name="isAnalyzed"/> accepts (the project's Compile items).</summary>
        public static UnreportedGuards Count(Compilation compilation, Func<SyntaxTree, bool> isAnalyzed)
        {
            var total = UnreportedGuards.None;
            foreach (var tree in compilation.SyntaxTrees)
            {
                if (isAnalyzed(tree))
                {
                    total += CountTree(compilation.GetSemanticModel(tree), tree);
                }
            }

            return total;
        }

        private static UnreportedGuards CountTree(SemanticModel model, SyntaxTree tree)
        {
            int coalesce = 0, access = 0, where = 0;
            foreach (var node in tree.GetRoot().DescendantNodes())
            {
                switch (node)
                {
                    case BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.CoalesceExpression) && binary.Right is not ThrowExpressionSyntax:
                        coalesce++;
                        break;
                    case ConditionalAccessExpressionSyntax:
                        access++;
                        break;
                    case InvocationExpressionSyntax invocation when IsWhere(model, invocation):
                        where++;
                        break;
                    default:
                        break;
                }
            }

            return new UnreportedGuards(coalesce, access, where);
        }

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
