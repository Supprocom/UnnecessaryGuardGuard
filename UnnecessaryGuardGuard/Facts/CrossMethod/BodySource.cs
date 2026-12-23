using System.Collections.Concurrent;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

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
        private readonly ConcurrentDictionary<SyntaxNode, (IOperation Operation, IMethodSymbol? Function)> _seededDeclarations = new();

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

        public bool TryGetSeededDeclaration(SyntaxNode declaration, out (IOperation Operation, IMethodSymbol? Function) seeded) =>
            _seededDeclarations.TryGetValue(declaration, out seeded);

        public void SeedOperationBlocks(ISymbol owningSymbol, ImmutableArray<IOperation> blocks)
        {
            for (int i = 0; i < blocks.Length; i++)
            {
                IOperation block = blocks[i];
                if (owningSymbol is IMethodSymbol method
                    && block is IMethodBodyOperation or IConstructorBodyOperation
                    && IsMethodBodySyntax(block.Syntax))
                {
                    _ = _seededDeclarations.TryAdd(block.Syntax, (block, method));
                    var root = new BodyRoot(block, block.SemanticModel, this, block.Syntax);
                    _ = _bodies.TryAdd(method.OriginalDefinition, root);
                    if (method.PartialDefinitionPart is { } partialDef)
                    {
                        _ = _bodies.TryAdd(partialDef.OriginalDefinition, root);
                    }
                }
                else
                // UGG override: UGG7001
                // Why: the 1 is the language: a C# field initializer initializes the one field it stands behind.
                if (owningSymbol is IFieldSymbol
                    && block is IFieldInitializerOperation { InitializedFields: [_] } fieldInit
                    && fieldInit.Syntax is EqualsValueClauseSyntax)
                {
                    _ = _seededDeclarations.TryAdd(fieldInit.Syntax, (fieldInit, null));
                }
                else if (owningSymbol is IPropertySymbol
                    && block is IPropertyInitializerOperation propInit
                    && propInit.Syntax is EqualsValueClauseSyntax)
                {
                    _ = _seededDeclarations.TryAdd(propInit.Syntax, (propInit, null));
                }
            }
        }

        private static bool IsMethodBodySyntax(SyntaxNode syntax) =>
            syntax is BaseMethodDeclarationSyntax
                or AccessorDeclarationSyntax
                or ArrowExpressionClauseSyntax { Parent: PropertyDeclarationSyntax or IndexerDeclarationSyntax };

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
                if (_compilation.ContainsSyntaxTree(node.SyntaxTree) && HasBody(node))
                {
                    if (_seededDeclarations.TryGetValue(node, out (IOperation Operation, IMethodSymbol? Function) seeded))
                    {
                        return new BodyRoot(seeded.Operation, seeded.Operation.SemanticModel, this, node);
                    }

                    var model = ModelOf(node.SyntaxTree);
                    var operation = model.GetOperation(node);
                    return operation is null ? null : new BodyRoot(operation, model, node);
                }
            }

            return null;
        }
    }
}
