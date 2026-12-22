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
        private readonly ConcurrentDictionary<SyntaxTree, SemanticModel> _models = new();
        private readonly ConcurrentDictionary<ISymbol, BodyRoot?> _bodies = new(SymbolEqualityComparer.Default);

        private readonly ConcurrentDictionary<IOperation, ImmutableArray<IOperation>> _operations = new();
        private readonly ConcurrentDictionary<IOperation, ImmutableArray<IReturnOperation>?> _returns = new();

        public BodySource(Compilation compilation) => _compilation = compilation;

        /// <summary><c>root.DescendantsAndSelf()</c>, walked once per root: the same bodies are asked about again and again.</summary>
        public ImmutableArray<IOperation> OperationsOf(IOperation root) =>
            _operations.GetOrAdd(root, static key => key.DescendantsAndSelf().ToImmutableArray());

        /// <summary>
        /// The returns of a body outside its nested functions, or null when it has a return of another kind or a <c>yield break</c>: what
        /// it gives back can't be read from its returns then.
        /// </summary>
        public ImmutableArray<IReturnOperation>? ValueReturnsOf(IOperation root) => _returns.GetOrAdd(root, FindReturns);

        private static ImmutableArray<IReturnOperation>? FindReturns(IOperation root)
        {
            var returns = ImmutableArray.CreateBuilder<IReturnOperation>();
            foreach (IOperation operation in CompilationFacts.OwnOperations(root))
            {
                if (operation.Kind == OperationKind.YieldBreak || (operation is IReturnOperation && operation.Kind != OperationKind.Return))
                {
                    return null;
                }

                if (operation is IReturnOperation returned)
                {
                    returns.Add(returned);
                }
            }

            return returns.ToImmutable();
        }

        public SemanticModel ModelOf(SyntaxTree tree) => _models.GetOrAdd(tree, key => _compilation.GetSemanticModel(key));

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
