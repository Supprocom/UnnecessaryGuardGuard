using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>Short source text of a node for use in a diagnostic message.</summary>
    internal static class SyntaxSnippet
    {
        private const int MaxLength = 60;

        private static readonly char[] LineBreaks = { '\r', '\n' };

        public static string Of(SyntaxNode node)
        {
            var text = node.ToString();
            var cut = false;
            var newline = text.IndexOfAny(LineBreaks);
            if (newline >= 0)
            {
                text = text.Substring(0, newline);
                cut = true;
            }

            if (text.Length > MaxLength)
            {
                // UGG override: UGG7001
                // Why: the display width of a snippet in a message is a fixed format.
                text = text.Substring(0, MaxLength);
                cut = true;
            }

            return cut ? text + "..." : text;
        }
    }
}
