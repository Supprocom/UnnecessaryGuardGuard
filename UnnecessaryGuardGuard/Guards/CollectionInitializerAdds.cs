using System;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>The <c>Add</c> methods that collection initializers call: no name stands in the source at such a call.</summary>
    internal static class CollectionInitializerAdds
    {
        private static readonly ConditionalWeakTable<Compilation, Lazy<ImmutableHashSet<IMethodSymbol>>> OfCompilation = new();

        /// <summary>True when a collection initializer of the compilation calls <paramref name="method"/>.</summary>
        public static bool Calls(IMethodSymbol method, UggCompilationState state) =>
            OfCompilation
                .GetValue(state.Compilation, _ => new Lazy<ImmutableHashSet<IMethodSymbol>>(() => Read(state), LazyThreadSafetyMode.ExecutionAndPublication))
                .Value
                .Contains(method);

        private static ImmutableHashSet<IMethodSymbol> Read(UggCompilationState state) =>
            state.Compilation.SyntaxTrees
                .SelectMany(tree => tree.GetRoot()
                    .DescendantNodes()
                    .OfType<InitializerExpressionSyntax>()
                    .Where(initializer => initializer.IsKind(SyntaxKind.CollectionInitializerExpression))
                    .SelectMany(initializer => initializer.Expressions)
                    .Select(element => state.GetSemanticModel(tree).GetCollectionInitializerSymbolInfo(element).Symbol))
                .OfType<IMethodSymbol>()
                .Select(add => (add.ReducedFrom ?? add).OriginalDefinition)
                .ToImmutableHashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
    }
}
