using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Defer
{
    /// <summary>The code a finding speaks of, as another rule would see it.</summary>
    internal sealed record Place(SemanticModel Model, SyntaxNode Code, SyntaxNode Found);
}
