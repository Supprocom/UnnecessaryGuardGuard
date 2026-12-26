using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// The logging methods a code base names itself (<c>ugg_logger_methods</c>), each by its documentation ID, so that a call to one
    /// is a trace as a call to <c>ILogger</c> is. Nothing is matched by a part of a name.
    /// </summary>
    internal static class DeclaredLoggers
    {
        public const string Key = "ugg_logger_methods";

        private static readonly ConditionalWeakTable<Compilation, ImmutableHashSet<ISymbol>> ByCompilation = new();

        private const string MethodPrefix = "M:";

        private static readonly char[] Separators = { '|', ' ', '\t' };

        /// <summary>
        /// Reads the setting from the global options and from the options of every tree; a method named anywhere counts in the whole
        /// compilation. An entry that can only be a mistake in this project is added to <paramref name="problems"/>: it is no method's
        /// documentation ID, or its type is here and has no such method. A type that isn't here is the ordinary case of a
        /// configuration shared between projects.
        /// </summary>
        public static void Declare(Compilation compilation, AnalyzerConfigOptionsProvider provider, ICollection<LimitProblem> problems)
        {
            var entries = compilation.SyntaxTrees.Select(provider.GetOptions)
                .Append(provider.GlobalOptions)
                .SelectMany(EntriesOf)
                .Distinct(StringComparer.Ordinal);
            var methods = ImmutableHashSet.CreateBuilder<ISymbol>(SymbolEqualityComparer.Default);
            foreach (var entry in entries)
            {
                var named = DocumentationCommentId.GetSymbolsForDeclarationId(entry, compilation).OfType<IMethodSymbol>().ToList();
                if (named.Count == 0 && !IsAboutAnotherProject(entry, compilation))
                {
                    problems.Add(new LimitProblem(Key, string.Format(CultureInfo.InvariantCulture, "'{0}' names '{1}', which is not the documentation ID of a method, or names a method its type does not have; the entry is ignored. Write the method's documentation ID, such as 'M:Serilog.Log.Warning(System.String)', and separate entries with '|'.", Key, entry)));
                }

                methods.UnionWith(named);
            }

            var declared = methods.ToImmutable();
            ByCompilation.GetValue(compilation, _ => declared);
        }

        /// <summary>True when the code base named the method called, or the definition it was made from, as a logger.</summary>
        public static bool Names(Compilation compilation, IMethodSymbol method) =>
            ByCompilation.TryGetValue(compilation, out var declared)
            && declared.Contains((method.ReducedFrom ?? method).OriginalDefinition);

        // A method's ID, whose type this compilation does not have. The type is what stands before the last dot of the name.
        private static bool IsAboutAnotherProject(string entry, Compilation compilation)
        {
            if (!entry.StartsWith(MethodPrefix, StringComparison.Ordinal))
            {
                return false;
            }

            var name = entry.Substring(MethodPrefix.Length).Split('(').First();
            var dot = name.LastIndexOf('.');
            return dot > 0 && DocumentationCommentId.GetSymbolsForDeclarationId("T:" + name.Substring(0, dot), compilation).IsEmpty;
        }

        private static IEnumerable<string> EntriesOf(AnalyzerConfigOptions options) =>
            options.TryGetValue(Key, out var text)
                ? text.Split(Separators, StringSplitOptions.RemoveEmptyEntries)
                : Enumerable.Empty<string>();
    }
}
