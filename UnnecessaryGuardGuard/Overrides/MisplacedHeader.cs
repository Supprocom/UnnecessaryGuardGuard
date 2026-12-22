using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace UnnecessaryGuardGuard.Overrides
{
    /// <summary>An override header that covers nothing because of where it stands.</summary>
    internal sealed record MisplacedHeader(SyntaxTree Tree, TextSpan Span, bool AfterCode, bool Second = false);
}
