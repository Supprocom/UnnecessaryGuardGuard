using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Whether a member says in its XML documentation what it does: a summary with text in it, or an inheritdoc that leads to one.
    /// The comments are read as written, because a build that writes no documentation file doesn't parse them.
    /// </summary>
    internal static class FilterDocumentation
    {
        private const string SummaryStart = "<summary>";

        private const string SummaryEnd = "</summary>";

        private const string InheritDoc = "<inheritdoc";

        private static readonly char[] Exterior = { '/', '*', ' ', '\t', '\r' };

        public static bool Has(ISymbol member, Compilation compilation) =>
            Has(member, compilation, new HashSet<ISymbol>(SymbolEqualityComparer.Default));

        private static bool Has(ISymbol member, Compilation compilation, HashSet<ISymbol> seen)
        {
            var documented = member is IMethodSymbol { AssociatedSymbol: { } owner } ? owner : member;
            if (!seen.Add(documented))
            {
                return false;
            }

            return documented.DeclarationsIn(compilation)
                .Any(reference => Says(CommentsOf(reference.GetSyntax()), documented, compilation, seen));
        }

        private static bool Says(string comments, ISymbol member, Compilation compilation, HashSet<ISymbol> seen)
        {
            var start = comments.IndexOf(SummaryStart, StringComparison.Ordinal);
            var end = comments.IndexOf(SummaryEnd, StringComparison.Ordinal);
            if (start >= 0 && end > start)
            {
                return comments.Substring(start + SummaryStart.Length, end - start - SummaryStart.Length).Any(c => !char.IsWhiteSpace(c));
            }

            var inherits = comments.IndexOf(InheritDoc, StringComparison.Ordinal);
            if (inherits < 0)
            {
                return false;
            }

            // A cref names its source, and the compiler reports one that leads nowhere. Documentation of a referenced assembly is taken as there.
            return comments.IndexOf("cref=", inherits, StringComparison.Ordinal) >= 0
                || BasesOf(member).Any(inherited => inherited.DeclarationsIn(compilation).IsEmpty || Has(inherited, compilation, seen));
        }

        private static string CommentsOf(SyntaxNode declaration)
        {
            var owner = declaration.FirstAncestorOrSelf<SyntaxNode>(node => node is MemberDeclarationSyntax or LocalFunctionStatementSyntax) ?? declaration;
            var lines = owner.GetLeadingTrivia()
                .Where(trivia => trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                    || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia)
                    || trivia.ToString().StartsWith("///", StringComparison.Ordinal)
                    || trivia.ToString().StartsWith("/**", StringComparison.Ordinal))
                .SelectMany(trivia => trivia.ToFullString().Split('\n'))
                .Select(line => line.Trim(Exterior));
            return string.Join("\n", lines);
        }

        private static IEnumerable<ISymbol> BasesOf(ISymbol member)
        {
            ISymbol? overridden = member switch
            {
                IMethodSymbol method => method.OverriddenMethod,
                IPropertySymbol property => property.OverriddenProperty,
                _ => null,
            };
            if (overridden is not null)
            {
                yield return overridden;
            }

            if (member.ContainingType is not { } type)
            {
                yield break;
            }

            foreach (var declared in type.AllInterfaces.SelectMany(implemented => implemented.GetMembers())
                .Where(declared => SymbolEqualityComparer.Default.Equals(type.FindImplementationForInterfaceMember(declared), member)))
            {
                yield return declared;
            }
        }
    }
}
