using System;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>The operation tree of a method body, with the semantic model it came from.</summary>
    internal sealed class BodyRoot
    {
        private readonly BodySource? _source;
        private SemanticModel? _model;

        public BodyRoot(IOperation root, SemanticModel model, SyntaxNode declaration)
        {
            Root = root;
            _model = model;
            Declaration = declaration;
        }

        public BodyRoot(IOperation root, SemanticModel? model, BodySource source, SyntaxNode declaration)
        {
            Root = root;
            _model = model;
            _source = source;
            Declaration = declaration;
        }

        /// <summary>The method body, constructor body or local function operation.</summary>
        public IOperation Root { get; }

        public SemanticModel Model =>
            _model ??= _source?.ModelOf(Declaration.SyntaxTree) ?? throw new InvalidOperationException("No semantic model source.");

        /// <summary>The declaration syntax of the method.</summary>
        public SyntaxNode Declaration { get; }
    }
}
