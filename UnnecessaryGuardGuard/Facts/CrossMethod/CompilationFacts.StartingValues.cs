using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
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

        // The finalizers that run on an instance of the type: its own, its bases' and those of the types derived from it.
        private IEnumerable<IMethodSymbol> FinalizersRunOn(INamedTypeSymbol owner) =>
            SourceNamedTypes()
                .Where(type => IsOrDerivesFrom(type, owner) || IsOrDerivesFrom(owner, type))
                .SelectMany(static type => type.GetMembers().OfType<IMethodSymbol>())
                .Where(static method => method.MethodKind == MethodKind.Destructor);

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

        private INamedTypeSymbol[]? _sourceNamedTypes;

        // Listed once: the walks ask for them again at every virtual member they follow.
        private IReadOnlyList<INamedTypeSymbol> SourceNamedTypes() => _sourceNamedTypes ??= ListSourceNamedTypes().ToArray();

        private IEnumerable<INamedTypeSymbol> ListSourceNamedTypes()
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
