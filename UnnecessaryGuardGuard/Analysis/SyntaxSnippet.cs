using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>Short source text of a node for use in a diagnostic message.</summary>
    internal static class SyntaxSnippet
    {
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

            if (text.Length > AnalysisLimits.Current.SnippetLength)
            {
                text = text.Substring(0, AnalysisLimits.Current.SnippetLength);
                cut = true;
            }

            return cut ? text + "..." : text;
        }
    }
}
