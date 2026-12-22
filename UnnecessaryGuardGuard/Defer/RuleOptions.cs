using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Defer
{
    /// <summary>A .NET analyzer rule's own <c>dotnet_code_quality</c> options, the most specific form first.</summary>
    internal static class RuleOptions
    {
        public static string? Value(AnalyzerConfigOptionsProvider options, SyntaxTree tree, OtherRule rule, string option)
        {
            string[] keys =
            {
                "dotnet_code_quality." + rule.Id + "." + option,
                "dotnet_code_quality." + rule.Category + "." + option,
                "dotnet_code_quality." + option,
            };
            foreach (var key in keys)
            {
                if (options.GetOptions(tree).TryGetValue(key, out var value) || options.GlobalOptions.TryGetValue(key, out value))
                {
                    return value.Trim();
                }
            }

            return null;
        }

        /// <summary>The entries of a symbol list option (<c>a|b|T:N.C|N.*</c>).</summary>
        public static ImmutableArray<string> Names(AnalyzerConfigOptionsProvider options, SyntaxTree tree, OtherRule rule, string option) =>
            Value(options, tree, rule, option) is { } value
                ? value.Split('|').Select(entry => entry.Trim()).Where(entry => entry.Length > 0).ToImmutableArray()
                : ImmutableArray<string>.Empty;

        /// <summary>True when an entry names the symbol: by its name, its documentation ID, or that ID without its kind.</summary>
        public static bool Matches(ImmutableArray<string> entries, ISymbol symbol)
        {
            if (entries.IsEmpty)
            {
                return false;
            }

            var names = new List<string> { symbol.Name };
            if (symbol.OriginalDefinition.GetDocumentationCommentId() is { } id)
            {
                names.Add(id);
                names.Add(id.Substring(id.IndexOf(':')).TrimStart(':'));
            }

            return entries.Any(entry => names.Any(name => entry.EndsWith("*", StringComparison.Ordinal)
                ? name.StartsWith(entry.TrimEnd('*'), StringComparison.Ordinal)
                : string.Equals(name, entry, StringComparison.Ordinal)));
        }
    }
}
