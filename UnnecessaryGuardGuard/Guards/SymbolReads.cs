using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Answers whether what a branch writes (a counter, a reason field, a collection) is observed: read somewhere else in the
    /// compilation, or visible outside the assembly.
    /// </summary>
    internal static class SymbolReads
    {
        private static readonly ConditionalWeakTable<Compilation, Lazy<Dictionary<string, List<IdentifierNameSyntax>>>> Indexes = new();

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<ISymbol, List<SyntaxNode>>> Reads = new();

        /// <summary>True when <paramref name="symbol"/> is read outside <paramref name="writingStatement"/> or is visible outside the assembly.</summary>
        public static bool IsObserved(Compilation compilation, ISymbol symbol, SyntaxNode writingStatement) =>
            IsVisibleOutside(symbol)
            || ReadsOf(compilation, symbol).Any(read => !(read.SyntaxTree == writingStatement.SyntaxTree && writingStatement.Span.Contains(read.Span)));

        private static bool IsVisibleOutside(ISymbol symbol)
        {
            if (symbol is IParameterSymbol { RefKind: RefKind.Out or RefKind.Ref })
            {
                return true;
            }

            for (ISymbol? current = symbol; current is not null and not INamespaceSymbol; current = current.ContainingType)
            {
                if (current.DeclaredAccessibility is not (Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal))
                {
                    return false;
                }
            }

            return symbol is IFieldSymbol or IPropertySymbol;
        }

        private static List<SyntaxNode> ReadsOf(Compilation compilation, ISymbol symbol)
        {
            var cache = Reads.GetValue(compilation, _ => new ConcurrentDictionary<ISymbol, List<SyntaxNode>>(SymbolEqualityComparer.Default));
            return cache.GetOrAdd(symbol, key => FindReads(compilation, key));
        }

        private static List<SyntaxNode> FindReads(Compilation compilation, ISymbol symbol)
        {
            var index = Indexes.GetValue(compilation, key => new Lazy<Dictionary<string, List<IdentifierNameSyntax>>>(() => BuildIndex(key))).Value;
            var reads = new List<SyntaxNode>();
            foreach (var name in index.TryGetValue(symbol.Name, out var candidates) ? candidates : new List<IdentifierNameSyntax>())
            {
                var referenced = compilation.GetSemanticModel(name.SyntaxTree).GetSymbolInfo(name).Symbol;
                if (SymbolEqualityComparer.Default.Equals(referenced?.OriginalDefinition, symbol.OriginalDefinition) && !IsOnlyWritten(name))
                {
                    reads.Add(name);
                }
            }

            return reads;
        }

        private static Dictionary<string, List<IdentifierNameSyntax>> BuildIndex(Compilation compilation)
        {
            var index = new Dictionary<string, List<IdentifierNameSyntax>>(StringComparer.Ordinal);
            foreach (var tree in compilation.SyntaxTrees)
            {
                foreach (var name in tree.GetRoot().DescendantNodes().OfType<IdentifierNameSyntax>())
                {
                    if (!index.TryGetValue(name.Identifier.ValueText, out var list))
                    {
                        list = new List<IdentifierNameSyntax>();
                        index[name.Identifier.ValueText] = list;
                    }

                    list.Add(name);
                }
            }

            return index;
        }

        // A use that only writes the symbol (the assigned target, a counted operand, an out argument) or feeds it (the receiver of
        // Add, Enqueue or Push) is not a read.
        private static bool IsOnlyWritten(IdentifierNameSyntax name)
        {
            SyntaxNode node = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
            return node.Parent switch
            {
                AssignmentExpressionSyntax assignment => assignment.Left == node,
                PrefixUnaryExpressionSyntax prefix => prefix.IsKind(SyntaxKind.PreIncrementExpression) || prefix.IsKind(SyntaxKind.PreDecrementExpression),
                PostfixUnaryExpressionSyntax postfix => postfix.IsKind(SyntaxKind.PostIncrementExpression) || postfix.IsKind(SyntaxKind.PostDecrementExpression),
                ArgumentSyntax argument => argument.RefKindKeyword.IsKind(SyntaxKind.OutKeyword),
                MemberAccessExpressionSyntax receiver => receiver.Expression == node && receiver.Name.Identifier.ValueText is "Add" or "Enqueue" or "Push",
                _ => false,
            };
        }
    }
}
