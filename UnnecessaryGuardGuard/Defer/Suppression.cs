using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.Defer
{
    /// <summary>A rule's <c>#pragma warning disable</c> or <c>[SuppressMessage]</c> at a place: it is not shown there.</summary>
    internal static class Suppression
    {
        public static bool At(Compilation compilation, Location location, string id) =>
            location.SourceTree is { } tree
            && (ByPragma(tree, location.SourceSpan.Start, id) || ByAttribute(compilation, tree, location.SourceSpan.Start, id));

        private static bool ByPragma(SyntaxTree tree, int position, string id)
        {
            var last = tree.GetRoot().DescendantTrivia()
                .Where(trivia => trivia.IsKind(SyntaxKind.PragmaWarningDirectiveTrivia) && trivia.SpanStart < position)
                .Select(trivia => trivia.GetStructure())
                .OfType<PragmaWarningDirectiveTriviaSyntax>()
                .LastOrDefault(pragma => pragma.IsActive && (!pragma.ErrorCodes.Any() || pragma.ErrorCodes.Any(code => Names(code.ToString(), id))));
            return last is not null && last.DisableOrRestoreKeyword.IsKind(SyntaxKind.DisableKeyword);
        }

        private static bool ByAttribute(Compilation compilation, SyntaxTree tree, int position, string id)
        {
            var node = tree.GetRoot().FindToken(position).Parent;
            var declared = node?.AncestorsAndSelf()
                .Where(ancestor => ancestor is MemberDeclarationSyntax or AccessorDeclarationSyntax)
                .SelectMany(ancestor => ancestor.DescendantNodes().OfType<AttributeSyntax>().Where(attribute => attribute.Parent?.Parent == ancestor))
                .Any(attribute => attribute.ArgumentList?.Arguments is [_, var check, ..]
                    && attribute.Name.ToString().Contains("SuppressMessage", StringComparison.Ordinal)
                    && check.Expression is LiteralExpressionSyntax literal
                    && Names(literal.Token.ValueText, id)) == true;
            return declared || compilation.Assembly.GetAttributes().Concat(compilation.SourceModule.GetAttributes()).Any(attribute =>
                string.Equals(attribute.AttributeClass?.ToDisplayString(), "System.Diagnostics.CodeAnalysis.SuppressMessageAttribute", StringComparison.Ordinal)
                && attribute.ConstructorArguments is [_, { Value: string check }]
                && Names(check, id)
                && attribute.NamedArguments.All(argument => !string.Equals(argument.Key, "Target", StringComparison.Ordinal)));
        }

        // "CA1062", or "CA1062:Title".
        private static bool Names(string written, string id) =>
            written.StartsWith(id, StringComparison.OrdinalIgnoreCase)
            && (written.Length == id.Length || written[id.Length] == ':');
    }
}
