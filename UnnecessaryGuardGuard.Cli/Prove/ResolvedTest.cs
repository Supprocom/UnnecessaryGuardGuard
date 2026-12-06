using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>A test method found in a test project.</summary>
    /// <param name="ProjectName">The test project.</param>
    /// <param name="ClassName">The class as <c>Ns.Class</c>, nested classes as <c>Ns.Outer+Inner</c>.</param>
    /// <param name="MethodName">The method.</param>
    /// <param name="Declaration">The method's declaration.</param>
    internal sealed record ResolvedTest(string ProjectName, string ClassName, string MethodName, SyntaxNode Declaration);
}
