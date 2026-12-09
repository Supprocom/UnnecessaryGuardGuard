using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// Combines a project's <see cref="AnalyzerConfigSet"/> (<c>.editorconfig</c>, <c>.globalconfig</c> and generated MSBuild
    /// editorconfig) with workspace overlays for unbuilt project references and <c>Compile</c>-item marks.
    /// </summary>
    internal sealed class WorkspaceOptionsProvider : AnalyzerConfigOptionsProvider
    {
        private static readonly DictionaryOptions Empty = new(ImmutableDictionary<string, string>.Empty);

        private readonly AnalyzerConfigSet _configs;
        private readonly DictionaryOptions _global;
        private readonly HashSet<string> _compileItemPaths;
        private readonly bool _markCompileItems;

        public WorkspaceOptionsProvider(
            AnalyzerConfigSet configs,
            ImmutableDictionary<string, string> globalOverlays,
            IEnumerable<string> compileItemPaths,
            bool markCompileItems)
        {
            _configs = configs;
            var mergedGlobal = configs.GlobalConfigOptions.AnalyzerOptions
                .WithComparers(StringComparer.OrdinalIgnoreCase)
                .SetItems(globalOverlays);
            _global = new DictionaryOptions(mergedGlobal);
            _compileItemPaths = new HashSet<string>(compileItemPaths, StringComparer.Ordinal);
            _markCompileItems = markCompileItems;
        }

        public override AnalyzerConfigOptions GlobalOptions => _global;

        public override AnalyzerConfigOptions GetOptions(SyntaxTree tree)
        {
            if (string.IsNullOrEmpty(tree.FilePath))
            {
                return Empty;
            }

            var values = _configs.GetOptionsForSourcePath(tree.FilePath).AnalyzerOptions
                .WithComparers(StringComparer.OrdinalIgnoreCase);
            if (_markCompileItems && _compileItemPaths.Contains(tree.FilePath))
            {
                values = values.SetItem(BuildProperties.CompileItemKey, "true");
            }

            return new DictionaryOptions(values);
        }

        public override AnalyzerConfigOptions GetOptions(AdditionalText textFile)
        {
            if (string.IsNullOrEmpty(textFile.Path))
            {
                return Empty;
            }

            return new DictionaryOptions(_configs.GetOptionsForSourcePath(textFile.Path).AnalyzerOptions);
        }

        private sealed class DictionaryOptions : AnalyzerConfigOptions
        {
            private readonly ImmutableDictionary<string, string> _values;

            public DictionaryOptions(ImmutableDictionary<string, string> values) =>
                _values = values.WithComparers(StringComparer.OrdinalIgnoreCase);

            public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value) =>
                _values.TryGetValue(key, out value);
        }
    }
}
