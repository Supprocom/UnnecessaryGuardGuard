using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>An <c>if</c> statement in a test method whose branch ends early without calling anything.</summary>
    internal readonly record struct TestProjectEarlyExitSite(IfStatementSyntax Syntax, Location Location, bool IsContinue);
}
