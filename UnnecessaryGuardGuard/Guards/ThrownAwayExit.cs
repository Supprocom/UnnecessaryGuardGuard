using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>One exit that throws away all its method's work.</summary>
    /// <param name="Exit">The return statement.</param>
    /// <param name="Narrowings">The check the exit hangs on, up to the end of its branch: no narrowing is reported there beside UGG8001.</param>
    /// <param name="Collection">The collection whose elements differ.</param>
    internal sealed record ThrownAwayExit(SyntaxNode Exit, TextSpan Narrowings, IParameterSymbol Collection);
}
