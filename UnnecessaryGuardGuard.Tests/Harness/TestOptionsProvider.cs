using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Tests.Harness
{
    /// <summary>Global build properties and per-tree metadata, as the targets file would pass them.</summary>
    internal sealed class TestOptionsProvider : AnalyzerConfigOptionsProvider
    {
        private readonly DictionaryOptions _global;
        private readonly DictionaryOptions _compileItem;
        private readonly DictionaryOptions _empty;
        private readonly HashSet<SyntaxTree> _generated;

        public TestOptionsProvider(ImmutableDictionary<string, string> global, ImmutableDictionary<string, string> compileItem, HashSet<SyntaxTree> generated, ImmutableDictionary<string, string> config)
        {
            _global = new DictionaryOptions(global.SetItems(config));
            _compileItem = new DictionaryOptions(compileItem.SetItems(config));
            _empty = new DictionaryOptions(config);
            _generated = generated;
        }

        public override AnalyzerConfigOptions GlobalOptions => _global;

        public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => _generated.Contains(tree) ? _empty : _compileItem;

        public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => _empty;

        private sealed class DictionaryOptions : AnalyzerConfigOptions
        {
            private readonly ImmutableDictionary<string, string> _values;

            public DictionaryOptions(ImmutableDictionary<string, string> values) => _values = values.WithComparers(System.StringComparer.OrdinalIgnoreCase);

            public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value) => _values.TryGetValue(key, out value);
        }
    }
}
