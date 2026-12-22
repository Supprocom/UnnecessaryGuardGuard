using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// Gives the operation tree of any method of the compilation, found from its declaration. Semantic models and bodies
    /// are cached; the class is safe to use from several threads.
    /// </summary>
    internal sealed class BodySource
    {
        private readonly Compilation _compilation;
        private readonly ConcurrentDictionary<SyntaxTree, SemanticModel> _models;
        private readonly ConcurrentDictionary<ISymbol, BodyRoot?> _bodies = new(SymbolEqualityComparer.Default);

        public BodySource(Compilation compilation)
        {
            _compilation = compilation;
            _models = Analysis.CompilationModels.MapOf(compilation);
        }

        public SemanticModel ModelOf(SyntaxTree tree) =>
            _models.TryGetValue(tree, out SemanticModel? existing)
                ? existing
                : _models.GetOrAdd(tree, key => _compilation.GetSemanticModel(key));

        /// <summary>The body of a method declared in this compilation, or null when it has none here.</summary>
        public BodyRoot? BodyOf(IMethodSymbol method) => _bodies.GetOrAdd(method.OriginalDefinition, Find);

        private static bool HasBody(SyntaxNode node) =>
            node switch
            {
                BaseMethodDeclarationSyntax declaration => declaration.Body is not null || declaration.ExpressionBody is not null,
                LocalFunctionStatementSyntax local => local.Body is not null || local.ExpressionBody is not null,
                AccessorDeclarationSyntax accessor => accessor.Body is not null || accessor.ExpressionBody is not null,
                ArrowExpressionClauseSyntax => true,
                _ => false,
            };

        private BodyRoot? Find(ISymbol symbol)
        {
            var method = symbol as IMethodSymbol;
            method = method?.PartialImplementationPart ?? method;
            if (method is null)
            {
                return null;
            }

            foreach (var reference in method.DeclaringSyntaxReferences)
            {
                var node = reference.GetSyntax();
                if (!_compilation.ContainsSyntaxTree(node.SyntaxTree) || !HasBody(node))
                {
                    continue;
                }

                var model = ModelOf(node.SyntaxTree);
                var operation = model.GetOperation(node);
                return operation is null ? null : new BodyRoot(operation, model, node);
            }

            return null;
        }
    }
}
