using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        // Static initializers run in the order they stand in, and before the static constructor: one that can see the member ahead
        // of its own initializer reads the default. Across the parts of a partial type the order is not defined.
        private bool AnEarlierInitializerSees(ISymbol member)
        {
            SyntaxNode? own = member.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax();
            bool initialized = own is VariableDeclaratorSyntax { Initializer: not null } or PropertyDeclarationSyntax { Initializer: not null };
            foreach (SyntaxReference reference in member.ContainingType.DeclaringSyntaxReferences)
            {
                if (reference.GetSyntax() is not TypeDeclarationSyntax declaration)
                {
                    continue;
                }

                SemanticModel model = CompilationModels.Of(_compilation, declaration.SyntaxTree);
                IEnumerable<EqualsValueClauseSyntax?> initializers = declaration.Members.SelectMany(static held => held switch
                {
                    FieldDeclarationSyntax field when field.Modifiers.Any(SyntaxKind.StaticKeyword) => field.Declaration.Variables.Select(static variable => variable.Initializer),
                    PropertyDeclarationSyntax property when property.Modifiers.Any(SyntaxKind.StaticKeyword) => new[] { property.Initializer },
                    _ => Enumerable.Empty<EqualsValueClauseSyntax?>(),
                });
                foreach (EqualsValueClauseSyntax initializer in initializers.OfType<EqualsValueClauseSyntax>())
                {
                    if (initialized && own!.Span.Contains(initializer.Span) && own.SyntaxTree == initializer.SyntaxTree)
                    {
                        continue;
                    }

                    bool later = initialized && own!.SyntaxTree == initializer.SyntaxTree && initializer.SpanStart > own.SpanStart;
                    if (!later && initializer.Value.DescendantNodesAndSelf().Any(node => Sees(model, node, member)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // The method or property a name calls or reads on the object the code runs on; null for anything else.
        private static ISymbol? CalledOnTheObject(SemanticModel model, SimpleNameSyntax name)
        {
            if (model.GetSymbolInfo(name).Symbol is not { IsStatic: false } called
                || called is not (IPropertySymbol or IMethodSymbol { MethodKind: MethodKind.Ordinary }))
            {
                return null;
            }

            return name.Parent is MemberAccessExpressionSyntax access && access.Name == name
                ? access.Expression is ThisExpressionSyntax or BaseExpressionSyntax ? called : null
                : name.Parent is MemberBindingExpressionSyntax or NameColonSyntax || name.Parent is AssignmentExpressionSyntax { Parent: InitializerExpressionSyntax }
                    ? null
                    : called;
        }

        // Code that can see the member on the object: a read of it, the object handed on, or a call that runs code that does either.
        private bool Sees(SemanticModel model, SyntaxNode node, ISymbol member, HashSet<ISymbol>? seen = null)
        {
            if (node is ThisExpressionSyntax self)
            {
                return self.Parent is not MemberAccessExpressionSyntax;
            }

            if (member.IsStatic && node is ObjectCreationExpressionSyntax or ImplicitObjectCreationExpressionSyntax)
            {
                return model.GetSymbolInfo(node).Symbol is IMethodSymbol made && Follow(made, member, seen ?? new HashSet<ISymbol>(SymbolEqualityComparer.Default));
            }

            if (node is not SimpleNameSyntax name || model.GetSymbolInfo(name).Symbol is not { } named
                || name.Ancestors().OfType<InvocationExpressionSyntax>().Any(call => call.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" } && model.GetSymbolInfo(call).Symbol is null))
            {
                return false;
            }

            if (SymbolEqualityComparer.Default.Equals(named.OriginalDefinition, member.OriginalDefinition))
            {
                ExpressionSyntax use = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
                return !(use.Parent is AssignmentExpressionSyntax assigned && assigned.Left == use && assigned.IsKind(SyntaxKind.SimpleAssignmentExpression));
            }

            ISymbol? followed = member.IsStatic
                ? named is IPropertySymbol or IMethodSymbol && !named.DeclaringSyntaxReferences.IsEmpty ? named : null
                : CalledOnTheObject(model, name);
            return followed is not null && Follow(followed, member, seen ?? new HashSet<ISymbol>(SymbolEqualityComparer.Default));
        }

        // Whether running the method or property, or an override of it, can see the member.
        private bool Follow(ISymbol called, ISymbol member, HashSet<ISymbol> seen)
        {
            if (!seen.Add(called.OriginalDefinition))
            {
                return false;
            }

            if (called.DeclaringSyntaxReferences.IsEmpty && !called.IsAbstract && !called.IsVirtual)
            {
                // Code of another assembly given the object can call back into it; what `object` declares does not.
                return !called.IsStatic && !called.IsImplicitlyDeclared && called.ContainingType.SpecialType != SpecialType.System_Object;
            }

            foreach (SyntaxReference reference in called.DeclaringSyntaxReferences)
            {
                SyntaxNode declaration = reference.GetSyntax();
                SemanticModel model = CompilationModels.Of(_compilation, declaration.SyntaxTree);
                if (declaration.DescendantNodes().Any(node => Sees(model, node, member, seen)))
                {
                    return true;
                }
            }

            return (called.IsVirtual || called.IsAbstract || called.IsOverride)
                && SourceNamedTypes()
                    .Where(type => IsOrDerivesFrom(type, called.ContainingType)
                        && (IsOrDerivesFrom(type, member.ContainingType) || IsOrDerivesFrom(member.ContainingType, type)))
                    .SelectMany(type => type.GetMembers(called.Name))
                    .Where(other => other.IsOverride)
                    .Any(other => Follow(other, member, seen));
        }

        private static bool IsOrDerivesFrom(INamedTypeSymbol type, INamedTypeSymbol ancestor)
        {
            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, ancestor.OriginalDefinition))
                {
                    return true;
                }
            }

            return false;
        }

        private IEnumerable<INamedTypeSymbol> SourceNamedTypes()
        {
            var pending = new Stack<INamespaceOrTypeSymbol>();
            pending.Push(_compilation.Assembly.GlobalNamespace);
            while (pending.Count > 0)
            {
                INamespaceOrTypeSymbol current = pending.Pop();
                foreach (INamespaceOrTypeSymbol member in current.GetMembers().OfType<INamespaceOrTypeSymbol>())
                {
                    pending.Push(member);
                }

                if (current is INamedTypeSymbol type)
                {
                    yield return type;
                }
            }
        }
    }
}
