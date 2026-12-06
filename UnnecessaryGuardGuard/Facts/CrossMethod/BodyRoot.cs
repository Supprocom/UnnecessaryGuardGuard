using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>The operation tree of a method body, with the semantic model it came from.</summary>
    internal sealed class BodyRoot
    {
        public BodyRoot(IOperation root, SemanticModel model, SyntaxNode declaration)
        {
            Root = root;
            Model = model;
            Declaration = declaration;
        }

        /// <summary>The method body, constructor body or local function operation.</summary>
        public IOperation Root { get; }

        public SemanticModel Model { get; }

        /// <summary>The declaration syntax of the method.</summary>
        public SyntaxNode Declaration { get; }
    }
}
