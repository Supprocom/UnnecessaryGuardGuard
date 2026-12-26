using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Harness
{
    /// <summary>
    /// Compiles C# sources in memory and runs an analyzer over them. Nothing touches the file system.
    /// Markup for <see cref="VerifyAsync(string, HarnessOptions?, DiagnosticAnalyzer?)"/>: <c>{|UGG1002:text|}</c> marks a
    /// span where exactly that diagnostic is expected. Every reported diagnostic of the analyzer under test must be
    /// marked, and every mark must be reported.
    /// </summary>
    internal static class AnalyzerHarness
    {
        private const int ParallelParseThreshold = 8;

        private static readonly Lazy<ImmutableArray<MetadataReference>> FrameworkReferences = new(LoadFrameworkReferences);

        private static readonly Lazy<string[]> FrameworkReferencePaths = new(LoadFrameworkReferencePaths);

        private static readonly Lazy<AnalyzerConfigOptionsResult> EmptyConfig = new(() => ParseConfigText(string.Empty));

        private static readonly ConcurrentDictionary<string, AnalyzerConfigOptionsResult> ParsedConfigs = new(StringComparer.Ordinal);

        // One compilation per assembly name that binds the framework references once. Every test compilation derives from it, so its
        // metadata symbols and what they have looked up are made once for the whole run, not once per test.
        private static readonly ConcurrentDictionary<string, Lazy<CSharpCompilation>> Bases = new(StringComparer.Ordinal);

        private static readonly char[] OptionSeparators = { ';', ',' };

        public static CSharpCompilation Compile(HarnessOptions options, params string[] sources)
        {
            var parseOptions = new CSharpParseOptions(LanguageVersion.Latest);
            var trees = new SyntaxTree[sources.Length];
            if (sources.Length >= ParallelParseThreshold)
            {
                _ = Parallel.For(0, sources.Length, index =>
                {
                    trees[index] = CSharpSyntaxTree.ParseText(sources[index], parseOptions, path: $"/src/File{index}.cs", encoding: Encoding.UTF8);
                });
            }
            else
            {
                for (var index = 0; index < sources.Length; index++)
                {
                    trees[index] = CSharpSyntaxTree.ParseText(sources[index], parseOptions, path: $"/src/File{index}.cs", encoding: Encoding.UTF8);
                }
            }

            return CompileTrees(options, trees);
        }

        public static CSharpCompilation CompileTrees(HarnessOptions options, IReadOnlyList<SyntaxTree> trees)
        {
            var generalOption = options.GeneralDiagnosticOption == ReportDiagnostic.Default && options.TreatWarningsAsErrors
                ? ReportDiagnostic.Error
                : options.GeneralDiagnosticOption;
            var specific = BuildSpecificOptions(options, generalOption);
            var compilationOptions = new CSharpCompilationOptions(options.OutputKind, nullableContextOptions: options.Nullable, allowUnsafe: true)
                .WithGeneralDiagnosticOption(generalOption)
                .WithWarningLevel(options.WarningLevel)
                .WithSpecificDiagnosticOptions(specific)
                .WithSyntaxTreeOptionsProvider(new TestSyntaxTreeOptions(ParseConfig(options).TreeOptions));
            if (options.FrameworkReferences is not null)
            {
                return CSharpCompilation.Create(options.AssemblyName, trees, options.FrameworkReferences.Concat(options.ExtraReferences), compilationOptions);
            }

            if (options.OwnReferences)
            {
                return CSharpCompilation.Create(options.AssemblyName, trees, LoadFrameworkReferences().AddRange(options.ExtraReferences), compilationOptions);
            }

            var framework = BaseFor(options.AssemblyName).WithOptions(compilationOptions);
            var referenced = options.ExtraReferences.Count == 0 ? framework : framework.AddReferences(options.ExtraReferences);
            return referenced.AddSyntaxTrees(trees);
        }

        private static CSharpCompilation BaseFor(string assemblyName) =>
            Bases.GetOrAdd(assemblyName, static name => new Lazy<CSharpCompilation>(() =>
            {
                var compilation = CSharpCompilation.Create(name, null, FrameworkReferences.Value, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
                _ = compilation.GetSpecialType(SpecialType.System_Object);
                return compilation;
            })).Value;

        private static Dictionary<string, ReportDiagnostic> BuildSpecificOptions(HarnessOptions options, ReportDiagnostic generalOption)
        {
            var specific = new Dictionary<string, ReportDiagnostic>(options.SpecificDiagnosticOptions, StringComparer.Ordinal);
            if (!string.IsNullOrWhiteSpace(options.WarningsAsErrors))
            {
                foreach (var id in options.WarningsAsErrors.Split(OptionSeparators, StringSplitOptions.RemoveEmptyEntries))
                {
                    specific.TryAdd(id.Trim(), ReportDiagnostic.Error);
                }
            }

            if (generalOption == ReportDiagnostic.Error && !string.IsNullOrWhiteSpace(options.WarningsNotAsErrors))
            {
                foreach (var id in options.WarningsNotAsErrors.Split(OptionSeparators, StringSplitOptions.RemoveEmptyEntries))
                {
                    specific.TryAdd(id.Trim(), ReportDiagnostic.Warn);
                }
            }

            return specific;
        }

        private static AnalyzerConfigOptionsResult ParseConfig(HarnessOptions options) =>
            string.IsNullOrEmpty(options.AnalyzerConfig)
                ? EmptyConfig.Value
                : ParsedConfigs.GetOrAdd(options.AnalyzerConfig, ParseConfigText);

        private static AnalyzerConfigOptionsResult ParseConfigText(string analyzerConfig)
        {
            var config = AnalyzerConfig.Parse("is_global = true\n" + analyzerConfig, "/src/.globalconfig");
            return AnalyzerConfigSet.Create(new[] { config }).GlobalConfigOptions;
        }

        /// <summary>The compilation's own compiler errors, so a test can't pass on code that doesn't compile.</summary>
        public static ImmutableArray<Diagnostic> CompilerErrors(Compilation compilation) =>
            compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToImmutableArray();

        public static Task<ImmutableArray<Diagnostic>> RunAsync(params string[] sources) => RunAsync(HarnessOptions.Default, null, sources);

        public static Task<ImmutableArray<Diagnostic>> RunAsync(HarnessOptions options, DiagnosticAnalyzer? analyzer, params string[] sources) =>
            RunAsync(options, ImmutableArray.Create(analyzer ?? new UggAnalyzer()), sources);

        public static async Task<ImmutableArray<Diagnostic>> RunAsync(HarnessOptions options, ImmutableArray<DiagnosticAnalyzer> analyzers, params string[] sources)
        {
            var (errors, diagnostics) = await CompileAndAnalyzeAsync(Compile(options, sources), options, analyzers).ConfigureAwait(false);
            Assert.True(errors.IsEmpty, "Test source does not compile:\n" + string.Join("\n", errors));
            FailOnAnalyzerCrash(diagnostics);
            return diagnostics;
        }

        /// <summary>
        /// The compiler's errors and the analyzers' diagnostics from one pass, so that the error check binds nothing the analysis binds
        /// again. The caller checks the errors first and then <see cref="FailOnAnalyzerCrash"/>.
        /// </summary>
        public static async Task<(ImmutableArray<Diagnostic> Errors, ImmutableArray<Diagnostic> Diagnostics)> CompileAndAnalyzeAsync(
            Compilation compilation, HarnessOptions options, ImmutableArray<DiagnosticAnalyzer> analyzers)
        {
            var withAnalyzers = compilation.WithAnalyzers(analyzers, AnalyzerOptionsFor(compilation, options));
            var all = await withAnalyzers.GetAllDiagnosticsAsync(CancellationToken.None).ConfigureAwait(false);
            var errors = all.Where(d => IsCompilers(d) && d.Severity == DiagnosticSeverity.Error).ToImmutableArray();
            return (errors, InSourceOrder(all.Where(d => !IsCompilers(d))));
        }

        private static bool IsCompilers(Diagnostic diagnostic) => diagnostic.Id.StartsWith("CS", StringComparison.Ordinal);

        private static ImmutableArray<Diagnostic> InSourceOrder(IEnumerable<Diagnostic> diagnostics) =>
            diagnostics
                .OrderBy(d => d.Location.SourceTree?.FilePath, StringComparer.Ordinal)
                .ThenBy(d => d.Location.SourceSpan.Start)
                .ThenBy(d => d.Id, StringComparer.Ordinal)
                .ToImmutableArray();

        public static Task<ImmutableArray<Diagnostic>> RunOnAsync(Compilation compilation, HarnessOptions options, DiagnosticAnalyzer analyzer) =>
            RunOnAsync(compilation, options, ImmutableArray.Create(analyzer));

        /// <summary>The analyzer inputs a build with these options would give the compilation (build properties, Compile-item marks, configuration).</summary>
        public static AnalyzerOptions AnalyzerOptionsFor(Compilation compilation, HarnessOptions options)
        {
            var global = ImmutableDictionary.CreateBuilder<string, string>(StringComparer.Ordinal);
            if (options.TargetsImported)
            {
                global[BuildProperties.TargetsVersionKey] = "0.1.0";
            }

            global[BuildProperties.IsPackableKey] = options.IsPackable ? "true" : "false";
            global[BuildProperties.IsTestProjectKey] = options.IsTestProject ? "true" : "false";
            global[BuildProperties.ProjectReferenceAssembliesKey] = string.Join(";", options.ProjectReferences);
            global[BuildProperties.NarrowingLockedKey] = options.NarrowingLocked ? "true" : "false";
            global[BuildProperties.InjectedLockKey] = options.InjectedLock ? "true" : "false";
            global[BuildProperties.TreatWarningsAsErrorsKey] = options.TreatWarningsAsErrors ? "true" : "false";
            global[BuildProperties.WarningsAsErrorsKey] = options.WarningsAsErrors;
            global[BuildProperties.WarningsNotAsErrorsKey] = options.WarningsNotAsErrors;

            var compileItem = ImmutableDictionary<string, string>.Empty;
            if (options.TargetsImported)
            {
                compileItem = compileItem.Add(BuildProperties.CompileItemKey, "true");
            }

            var trees = compilation.SyntaxTrees.ToList();
            var generated = new HashSet<SyntaxTree>(options.GeneratedTrees.Select(index => trees[index]));
            var provider = new TestOptionsProvider(global.ToImmutable(), compileItem, generated, ParseConfig(options).AnalyzerOptions);

            var additional = ImmutableArray<AdditionalText>.Empty;
            return new AnalyzerOptions(additional, provider);
        }

        public static async Task<ImmutableArray<Diagnostic>> RunOnAsync(Compilation compilation, HarnessOptions options, ImmutableArray<DiagnosticAnalyzer> analyzers)
        {
            var analyzerOptions = AnalyzerOptionsFor(compilation, options);
            var withAnalyzers = compilation.WithAnalyzers(analyzers, analyzerOptions);
            var diagnostics = await withAnalyzers.GetAnalyzerDiagnosticsAsync(CancellationToken.None).ConfigureAwait(false);
            FailOnAnalyzerCrash(diagnostics);
            return InSourceOrder(diagnostics);
        }

        /// <summary>
        /// Fails when an analyzer of UGG threw (AD0001 or AD0002): a method it crashed on reports nothing, so a test that expects no
        /// diagnostic would pass for the wrong reason. The exception's message is quoted.
        /// </summary>
        public static void FailOnAnalyzerCrash(ImmutableArray<Diagnostic> diagnostics)
        {
            var crashes = diagnostics
                .Where(d => (string.Equals(d.Id, "AD0001", StringComparison.Ordinal) || string.Equals(d.Id, "AD0002", StringComparison.Ordinal))
                    && d.GetMessage(CultureInfo.InvariantCulture).Contains("UnnecessaryGuardGuard", StringComparison.Ordinal))
                .Select(d => d.GetMessage(CultureInfo.InvariantCulture))
                .ToList();
            if (crashes.Count > 0)
            {
                Assert.Fail("UGG's analyzer threw on " + crashes.Count + " item(s); the findings are incomplete:\n" + string.Join("\n", crashes.Select(message => message.Length > 900 ? message[..900] : message)));
            }
        }

        /// <summary>Checks one source written with <c>{|ID:text|}</c> marks. UGG0001 is ignored unless marked.</summary>
        public static Task VerifyAsync(string markup, HarnessOptions? options = null, DiagnosticAnalyzer? analyzer = null) =>
            // The Information for a .NET value stands on so many sources that are about another rule that only that rule's own tests compare it.
            VerifyAsync(markup, options, analyzer, d => !d.Properties.ContainsKey(DiagnosticProperties.DotNetValue));

        /// <summary><see cref="VerifyAsync(string, HarnessOptions?, DiagnosticAnalyzer?)"/> with every finding compared.</summary>
        public static Task VerifyStrictAsync(string markup, HarnessOptions? options = null) =>
            VerifyAsync(markup, options, analyzer: null, _ => true);

        private static async Task VerifyAsync(string markup, HarnessOptions? options, DiagnosticAnalyzer? analyzer, Func<Diagnostic, bool> compared)
        {
            var (source, expected) = ParseMarkup(markup);
            var actual = await RunAsync(options ?? HarnessOptions.Default, analyzer, source).ConfigureAwait(false);
            var actualSet = actual
                .Where(compared)
                .Where(d => !string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal) || expected.Any(e => string.Equals(e.Id, DiagnosticIds.Summary, StringComparison.Ordinal)))
                .Select(d => (d.Id, Start: d.Location.SourceSpan.Start, End: d.Location.SourceSpan.End))
                .ToList();
            var expectedSet = expected.Select(e => (e.Id, e.Span.Start, e.Span.End)).ToList();

            var missing = expectedSet.Except(actualSet).ToList();
            var unexpected = actualSet.Except(expectedSet).ToList();
            if (missing.Count > 0 || unexpected.Count > 0)
            {
                var report = new StringBuilder();
                foreach (var (id, start, end) in missing)
                {
                    report.AppendLine(CultureInfo.InvariantCulture, $"missing    {id} at [{start}..{end}) '{source.AsSpan(start, end - start)}'");
                }

                foreach (var (id, start, end) in unexpected)
                {
                    var message = actual.First(d => string.Equals(d.Id, id, StringComparison.Ordinal) && d.Location.SourceSpan.Start == start).GetMessage(CultureInfo.InvariantCulture);
                    report.AppendLine(CultureInfo.InvariantCulture, $"unexpected {id} at [{start}..{end}) '{source.AsSpan(start, end - start)}': {message}");
                }

                Assert.Fail(report.ToString());
            }
        }

        /// <summary>Removes <c>{|ID:...|}</c> marks and returns the plain source with the marked spans.</summary>
        public static (string Source, ImmutableArray<(string Id, TextSpan Span)> Marks) ParseMarkup(string markup)
        {
            var output = new StringBuilder(markup.Length);
            var marks = ImmutableArray.CreateBuilder<(string, TextSpan)>();
            var open = new Stack<(string Id, int Start)>();
            for (var i = 0; i < markup.Length; i++)
            {
                if (markup[i] == '{' && i + 1 < markup.Length && markup[i + 1] == '|')
                {
                    var colon = markup.IndexOf(':', i + 2);
                    open.Push((markup.Substring(i + 2, colon - i - 2), output.Length));
                    i = colon;
                }
                else if (markup[i] == '|' && i + 1 < markup.Length && markup[i + 1] == '}' && open.Count > 0)
                {
                    var (id, start) = open.Pop();
                    marks.Add((id, TextSpan.FromBounds(start, output.Length)));
                    i++;
                }
                else
                {
                    output.Append(markup[i]);
                }
            }

            Assert.Empty(open);
            return (output.ToString(), marks.ToImmutable());
        }

        private static string[] LoadFrameworkReferencePaths() =>
            ((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? string.Empty)
                .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                .Where(path => Path.GetFileName(path).StartsWith("System.", StringComparison.Ordinal)
                    || Path.GetFileName(path) is "mscorlib.dll" or "netstandard.dll")
                .ToArray();

        private static ImmutableArray<MetadataReference> LoadFrameworkReferences() =>
            FrameworkReferencePaths.Value
                .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
                .ToImmutableArray();
    }
}
