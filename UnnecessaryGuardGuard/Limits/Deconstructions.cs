using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// The places of the analysed code that take a record apart by position: <c>var (a, b) = record</c>, <c>foreach (var (a, b) in records)</c>
    /// and <c>record is (var a, _)</c>.
    /// </summary>
    internal sealed class Deconstructions
    {
        // For each record, the parts of each place: the local a part lands in, null where it can't be followed, and no entry for a discard.
        private readonly ILookup<ISymbol, (int Ordinal, ISymbol? Holder)> _parts;

        private Deconstructions(ILookup<ISymbol, (int Ordinal, ISymbol? Holder)> parts) => _parts = parts;

        public static Deconstructions Of(Compilation compilation, Func<SyntaxTree, SemanticModel> modelOf) =>
            new(compilation.SyntaxTrees
                .SelectMany(tree => tree.GetRoot().DescendantNodes().SelectMany(node => PartsOf(node, modelOf)))
                .ToLookup(part => part.Record, part => (part.Ordinal, part.Holder), SymbolEqualityComparer.Default));

        /// <summary>What the parts at the place of <paramref name="property"/> in the primary constructor land in.</summary>
        public IEnumerable<ISymbol?> HoldersOf(INamedTypeSymbol record, IPropertySymbol property)
        {
            var ordinals = record.InstanceConstructors
                .SelectMany(constructor => constructor.Parameters)
                .Where(parameter => string.Equals(parameter.Name, property.Name, StringComparison.Ordinal))
                .Select(parameter => parameter.Ordinal)
                .ToList();
            return _parts[record.OriginalDefinition].Where(part => ordinals.Contains(part.Ordinal)).Select(part => part.Holder);
        }

        private static IEnumerable<(ISymbol Record, int Ordinal, ISymbol? Holder)> PartsOf(SyntaxNode node, Func<SyntaxTree, SemanticModel> modelOf) => node switch
        {
            AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) =>
                Designated(assignment.Left, () => modelOf(node.SyntaxTree).GetTypeInfo(assignment.Right).Type, modelOf(node.SyntaxTree)),
            ForEachVariableStatementSyntax each =>
                Designated(each.Variable, () => modelOf(node.SyntaxTree).GetForEachStatementInfo(each).ElementType, modelOf(node.SyntaxTree)),
            PositionalPatternClauseSyntax { Parent: RecursivePatternSyntax pattern } clause => Matched(pattern, clause, modelOf(node.SyntaxTree)),
            _ => Enumerable.Empty<(ISymbol, int, ISymbol?)>(),
        };

        // The left side of a deconstruction; the type is asked only where there is one.
        private static IEnumerable<(ISymbol Record, int Ordinal, ISymbol? Holder)> Designated(ExpressionSyntax left, Func<ITypeSymbol?> typeOf, SemanticModel model)
        {
            IEnumerable<(bool Discarded, SyntaxNode Part)> parts = left switch
            {
                DeclarationExpressionSyntax { Designation: ParenthesizedVariableDesignationSyntax list } =>
                    list.Variables.Select(part => (part is DiscardDesignationSyntax, (SyntaxNode)part)),
                TupleExpressionSyntax tuple => tuple.Arguments.Select(argument => (IsDiscard(argument.Expression, model), (SyntaxNode)argument.Expression)),
                _ => Enumerable.Empty<(bool, SyntaxNode)>(),
            };
            var listed = parts.ToList();
            return listed.Count > 0 && typeOf() is INamedTypeSymbol { IsRecord: true } record
                ? listed.Select((part, ordinal) => (part, ordinal))
                    .Where(entry => !entry.part.Discarded)
                    .Select(entry => ((ISymbol)record.OriginalDefinition, entry.ordinal, HolderOf(entry.part.Part, model)))
                : Enumerable.Empty<(ISymbol, int, ISymbol?)>();
        }

        private static IEnumerable<(ISymbol Record, int Ordinal, ISymbol? Holder)> Matched(RecursivePatternSyntax pattern, PositionalPatternClauseSyntax clause, SemanticModel model) =>
            model.GetOperation(pattern) is IRecursivePatternOperation { MatchedType: INamedTypeSymbol { IsRecord: true } record }
                ? clause.Subpatterns.Select((part, ordinal) => (part.Pattern, ordinal))
                    .Where(entry => entry.Pattern is not (DiscardPatternSyntax or VarPatternSyntax { Designation: DiscardDesignationSyntax }))
                    .Select(entry => ((ISymbol)record.OriginalDefinition, entry.ordinal,
                        entry.Pattern is VarPatternSyntax named ? HolderOf(named.Designation, model) : null))
                : Enumerable.Empty<(ISymbol, int, ISymbol?)>();

        private static bool IsDiscard(ExpressionSyntax expression, SemanticModel model) =>
            expression is DeclarationExpressionSyntax { Designation: DiscardDesignationSyntax }
            || model.GetSymbolInfo(expression).Symbol is IDiscardSymbol;

        private static ISymbol? HolderOf(SyntaxNode part, SemanticModel model) => part switch
        {
            SingleVariableDesignationSyntax single => model.GetDeclaredSymbol(single),
            DeclarationExpressionSyntax { Designation: SingleVariableDesignationSyntax single } => model.GetDeclaredSymbol(single),
            IdentifierNameSyntax name => model.GetSymbolInfo(name).Symbol as ILocalSymbol,
            _ => null,
        };
    }
}
