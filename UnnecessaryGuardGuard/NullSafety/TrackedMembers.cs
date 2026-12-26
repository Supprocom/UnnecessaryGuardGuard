using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.NullSafety
{
    /// <summary>
    /// The members of a type a constructor has to set (spec 7, UGG5003): instance fields and auto-properties of a non-null
    /// reference type that are not required and have no initializer.
    /// </summary>
    internal sealed class TrackedMembers
    {
        private readonly Dictionary<ISymbol, int> _index = new(SymbolEqualityComparer.Default);

        private TrackedMembers(ImmutableArray<ISymbol> members)
        {
            Members = members;
            for (var i = 0; i < members.Length; i++)
            {
                _index[members[i]] = i;
            }
        }

        public ImmutableArray<ISymbol> Members { get; }

        public static TrackedMembers Of(INamedTypeSymbol type, Compilation compilation)
        {
            var builder = ImmutableArray.CreateBuilder<ISymbol>();
            foreach (var member in type.GetMembers())
            {
                if (IsTracked(member, compilation))
                {
                    builder.Add(member);
                }
            }

            return new TrackedMembers(builder.ToImmutable());
        }

        /// <summary>The index of a field or property in <see cref="Members"/>, or -1.</summary>
        public int IndexOf(ISymbol? symbol) =>
            symbol is not null && _index.TryGetValue(symbol.OriginalDefinition, out var index) ? index : -1;

        /// <summary>The indexes of the tracked members with this name.</summary>
        public IEnumerable<int> IndexesNamed(string name)
        {
            for (var i = 0; i < Members.Length; i++)
            {
                if (string.Equals(Members[i].Name, name, System.StringComparison.Ordinal))
                {
                    yield return i;
                }
            }
        }

        private static bool IsTracked(ISymbol member, Compilation compilation)
        {
            switch (member)
            {
                case IFieldSymbol field:
                    return !field.IsStatic
                        && !field.IsConst
                        && !field.IsImplicitlyDeclared
                        && !field.IsRequired
                        && NullFlow.IsNonNullDeclaration(field.Type, field.NullableAnnotation)
                        && field.DeclarationsIn(compilation) is [var fieldDeclared, ..]
                        && fieldDeclared.GetSyntax() is VariableDeclaratorSyntax { Initializer: null };
                case IPropertySymbol property:
                    return !property.IsStatic
                        && !property.IsIndexer
                        && !property.IsAbstract
                        && !property.IsRequired
                        && property.ExplicitInterfaceImplementations.IsEmpty
                        && NullFlow.IsNonNullDeclaration(property.Type, property.NullableAnnotation)
                        && property.DeclarationsIn(compilation) is [var propertyDeclared, ..]
                        && propertyDeclared.GetSyntax() is PropertyDeclarationSyntax { Initializer: null } declaration
                        && IsAutoProperty(declaration);
                default:
                    return false;
            }
        }

        private static bool IsAutoProperty(PropertyDeclarationSyntax declaration)
        {
            if (declaration.ExpressionBody is not null || declaration.AccessorList is null)
            {
                return false;
            }

            foreach (var accessor in declaration.AccessorList.Accessors)
            {
                if (accessor.Body is not null || accessor.ExpressionBody is not null)
                {
                    return false;
                }
            }

            return !declaration.Modifiers.Any(SyntaxKind.ExternKeyword);
        }
    }
}
