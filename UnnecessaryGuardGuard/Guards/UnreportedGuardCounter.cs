using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.ClassOne;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Finds the guards by the principle that 0.1.0 does not report yet (spec 2.2), for <c>ugg report</c>. It reports nothing and
    /// raises no diagnostic; it counts them and lists them.
    /// </summary>
    internal static class UnreportedGuardCounter
    {
        /// <summary>
        /// Counts them in every tree of the compilation that <paramref name="isAnalyzed"/> accepts (the project's Compile items).
        /// A site that <paramref name="isReported"/> accepts has a finding, so it is not counted here as well.
        /// </summary>
        public static UnreportedGuards Count(Compilation compilation, Func<SyntaxTree, bool> isAnalyzed, Func<UnreportedSite, bool>? isReported = null)
        {
            int coalesce = 0, access = 0, where = 0, lazy = 0;
            foreach (var site in Sites(compilation, isAnalyzed))
            {
                if (isReported is not null && isReported(site))
                {
                    continue;
                }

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
                // Why: a tree that is not one of the project's analyzed files is not counted (spec 2.7); generated code is outside analyzed code, so its guards are not the project's to count; nothing needs to show it.
                if (!isAnalyzed(tree))
                {
                    continue;
                }

                var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, tree);
                foreach (var node in tree.GetRoot().DescendantNodes())
                {
                    switch (node)
                    {
                        case BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.CoalesceExpression) && binary.Right is not ThrowExpressionSyntax:
                            yield return new UnreportedSite(node, UnreportedForm.Coalesce, binary.Right, Counted(ValueOf(model, binary.Right)));
                            break;
                        case AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.CoalesceAssignmentExpression):
                            yield return new UnreportedSite(node, UnreportedForm.CoalesceAssignment, assignment.Right, Counted(ValueOf(model, assignment.Right)));
                            break;
                        case ConditionalAccessExpressionSyntax access:
                            yield return new UnreportedSite(node, UnreportedForm.ConditionalAccess, access.WhenNotNull, Counted("none"));
                            break;
                        case IfStatementSyntax ifStatement when IsLazyInit(model, ifStatement):
                            yield return new UnreportedSite(node, UnreportedForm.LazyInit, ifStatement.Statement, Counted(LazyValue(model, ifStatement)));
                            break;
                        case InvocationExpressionSyntax invocation when IsWhere(model, invocation):
                            yield return new UnreportedSite(node, UnreportedForm.Where, invocation.ArgumentList, Counted("none"));
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// What tells that a finding is about the null test of <paramref name="site"/>: the start of its message, or null for a
        /// form that tests no value for null.
        /// </summary>
        public static string? FindingStart(UnreportedSite site) =>
            // A lazy initialization is the null test as written.
            site.Node is IfStatementSyntax lazy ? "'" + ProofText.Normalize(lazy.Condition) + "' is never true here: "
            : TestedBy(site.Node) is { } value ? "'" + ProofText.Normalize(value) + " is null' is never true here: " : null;

        /// <summary>The value the site tests for null, or null for a form that tests none.</summary>
        public static SyntaxNode? TestedBy(SyntaxNode site) => site switch
        {
            BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.CoalesceExpression) => binary.Left,
            AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.CoalesceAssignmentExpression) => assignment.Left,
            ConditionalAccessExpressionSyntax access => access.Expression,
            _ => null,
        };

        // A site that is only counted: its failing side is known, nothing is traced, and the value is what it puts in place.
        private static SiteColumns Counted(string value) => new("known", "none", value);

        private static string ValueOf(SemanticModel model, SyntaxNode node) =>
            model.GetOperation(node) is { } operation ? SiteColumnRules.Classify(operation) : "computed";

        private static string LazyValue(SemanticModel model, IfStatementSyntax ifStatement) =>
            model.GetOperation(ifStatement) is IConditionalOperation conditional
            && conditional.WhenTrue.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>().FirstOrDefault() is { } assignment
                ? SiteColumnRules.Classify(assignment.Value)
                : "computed";

        // "if (x == null) x = Create();" is the shape of "x ??= Create();" (spec 2.2); the guard finder's own detection decides.
        private static bool IsLazyInit(SemanticModel model, IfStatementSyntax ifStatement) =>
            ifStatement.Else is null
            && ifStatement.Condition is BinaryExpressionSyntax or IsPatternExpressionSyntax
            && model.GetOperation(ifStatement) is IConditionalOperation conditional
            && GuardWalker.IsLazyInit(conditional);

        private static bool IsWhere(SemanticModel model, InvocationExpressionSyntax invocation)
        {
            // The written name only narrows which calls the semantic model is asked about; what decides is the symbol, below.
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
                && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType((method.ReducedFrom ?? method).ContainingType, "System.Linq.Enumerable", "System.Linq.Queryable");
        }
    }
}
