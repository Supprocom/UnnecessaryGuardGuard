using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// What "declared in this compilation" means, for every reader of a body, an initializer or a declaration. A symbol of a
    /// referenced project (a project reference: what <c>ugg report</c> and an editor hand the analyzer) has syntax and source
    /// locations too, but its trees belong to the other compilation: no model of this one reads them, and a build that sees the
    /// same project as a dll has none of them. So to this compilation such a symbol is as foreign as one from a dll.
    /// </summary>
    internal static class Declarations
    {
        public static bool IsDeclaredIn(this ISymbol symbol, Compilation compilation)
        {
            // The syntax decides where there is some (a tuple element's assembly is the tuple type's); the assembly where there is none.
            var references = symbol.DeclaringSyntaxReferences;
            return references.IsEmpty
                ? SymbolEqualityComparer.Default.Equals(symbol.ContainingAssembly, compilation.Assembly)
                : compilation.ContainsSyntaxTree(references[0].SyntaxTree);
        }

        /// <summary>The symbol's declarations in this compilation: none for a symbol declared anywhere else.</summary>
        public static ImmutableArray<SyntaxReference> DeclarationsIn(this ISymbol symbol, Compilation compilation) =>
            symbol.IsDeclaredIn(compilation) ? symbol.DeclaringSyntaxReferences : ImmutableArray<SyntaxReference>.Empty;

        /// <summary>
        /// True for a property of this compilation that has a backing field. A dll shows no private field, so a property declared
        /// anywhere else is not known to have one, whatever the reference.
        /// </summary>
        public static bool HasBackingFieldIn(this IPropertySymbol property, Compilation? compilation) =>
            compilation is not null
            && property.IsDeclaredIn(compilation)
            && property.OriginalDefinition.ContainingType.GetMembers().OfType<IFieldSymbol>()
                .Any(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property.OriginalDefinition));
    }
}
