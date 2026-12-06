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
    /// The analyzer inputs the targets file would pass in a build: the build properties, and the Compile-item mark on the
    /// project's own source files only (spec 2.7).
    /// </summary>
    internal sealed class ProjectOptionsProvider : AnalyzerConfigOptionsProvider
    {
        private readonly DictionaryOptions _global;
        private readonly DictionaryOptions _compileItem;
        private readonly DictionaryOptions _empty = new(ImmutableDictionary<string, string>.Empty);
        private readonly HashSet<string> _compileItemPaths;

        public ProjectOptionsProvider(bool isPackable, bool isTestProject, IEnumerable<string> compileItemPaths)
        {
            var global = ImmutableDictionary.CreateBuilder<string, string>(StringComparer.Ordinal);
            global[BuildProperties.TargetsVersionKey] = "0.1.0";
            global[BuildProperties.IsPackableKey] = isPackable ? "true" : "false";
            global[BuildProperties.IsTestProjectKey] = isTestProject ? "true" : "false";
            global[BuildProperties.ProjectReferenceAssembliesKey] = string.Empty;
            _global = new DictionaryOptions(global.ToImmutable());
            _compileItem = new DictionaryOptions(ImmutableDictionary<string, string>.Empty.Add(BuildProperties.CompileItemKey, "true"));
            _compileItemPaths = new HashSet<string>(compileItemPaths, StringComparer.Ordinal);
        }

        public override AnalyzerConfigOptions GlobalOptions => _global;

        public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) =>
            _compileItemPaths.Contains(tree.FilePath) ? _compileItem : _empty;

        public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => _empty;

        private sealed class DictionaryOptions : AnalyzerConfigOptions
        {
            private readonly ImmutableDictionary<string, string> _values;

            public DictionaryOptions(ImmutableDictionary<string, string> values) => _values = values;

            public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value) => _values.TryGetValue(key, out value);
        }
    }
}
