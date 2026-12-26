using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Limits;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassTwo
{
    public sealed class DefiniteClassTwoAndSevenInfoTests
    {
        private static ImmutableHashSet<INamedTypeSymbol> EmptyTypes { get; } =
            ImmutableHashSet.Create<INamedTypeSymbol>(SymbolEqualityComparer.Default);

        private static INamedTypeSymbol RequireType(Compilation compilation, string metadataName) =>
            compilation.GetTypeByMetadataName(metadataName)
                ?? throw new InvalidOperationException("Missing type: " + metadataName);

        private static Microsoft.CodeAnalysis.CSharp.CSharpCompilation CompileSource(string source, bool isPackable = false) =>
            AnalyzerHarness.Compile(HarnessOptions.Default with { IsPackable = isPackable }, source);

        private static async Task<Diagnostic[]> OutsideBoundaryDiagnosticsAsync(string members, HarnessOptions? options = null)
        {
            ImmutableArray<Diagnostic> all = await AnalyzerHarness.RunAsync(options ?? HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            return all.Where(static d => string.Equals(d.Id, DiagnosticIds.OutsideItsBoundary, StringComparison.Ordinal)).ToArray();
        }

        // Row 5 (UGG7002): DeserializerRecordCheck helper tests.

        [Fact]
        public void TypeOnlyDeserializedIsNotAStoredRecord()
        {
            Compilation compilation = CompileSource("""
                using System.Text.Json;

                public sealed class Settings
                {
                    public int Step { get; }

                    public Settings(int step = 4) { Step = step; }
                }

                public static class Loader
                {
                    public static Settings? Read(string json) => JsonSerializer.Deserialize<Settings>(json);
                }
                """);
            INamedTypeSymbol settings = RequireType(compilation, "Settings");
            IMethodSymbol ctor = settings.InstanceConstructors.Single();
            ImmutableHashSet<INamedTypeSymbol> configTypes = ConfigurationTypes.Of(compilation);

            Assert.False(DeserializerRecordCheck.IsStoredRecordType(compilation, settings));
            Assert.False(DeserializerRecordCheck.IsStoredRecord(compilation, ctor, configTypes, EmptyTypes));
        }

        [Fact]
        public void TypeReadAndWrittenWithSameJsonSerializerIsAStoredRecord()
        {
            Compilation compilation = CompileSource("""
                using System.Text.Json;

                public sealed class StoredRecord
                {
                    public int Step { get; }

                    public StoredRecord(int step = 4) { Step = step; }
                }

                public static class Store
                {
                    public static StoredRecord? Read(string json) => JsonSerializer.Deserialize<StoredRecord>(json);

                    public static string Write(StoredRecord record) => JsonSerializer.Serialize(record);
                }
                """);
            INamedTypeSymbol recordType = RequireType(compilation, "StoredRecord");
            IMethodSymbol ctor = recordType.InstanceConstructors.Single();
            ImmutableHashSet<INamedTypeSymbol> configTypes = ConfigurationTypes.Of(compilation);

            Assert.True(DeserializerRecordCheck.IsStoredRecordType(compilation, recordType));
            Assert.True(DeserializerRecordCheck.IsStoredRecord(compilation, ctor, configTypes, EmptyTypes));
        }

        [Fact]
        public void TypeReadWithJsonAndWrittenWithYamlIsNotAStoredRecord()
        {
            Compilation compilation = CompileSource("""
                using System.Text.Json;

                namespace YamlDotNet.Serialization
                {
                    public interface ISerializer
                    {
                        string Serialize(object? graph);
                    }

                    public sealed class Serializer : ISerializer
                    {
                        public string Serialize(object? graph) => string.Empty;
                    }
                }

                public sealed class MixedRecord
                {
                    public int Step { get; }

                    public MixedRecord(int step = 4) { Step = step; }
                }

                public static class Store
                {
                    public static MixedRecord? Read(string json) => JsonSerializer.Deserialize<MixedRecord>(json);

                    public static string Write(YamlDotNet.Serialization.ISerializer serializer, MixedRecord record) => serializer.Serialize(record);
                }
                """);
            INamedTypeSymbol recordType = RequireType(compilation, "MixedRecord");
            IMethodSymbol ctor = recordType.InstanceConstructors.Single();
            ImmutableHashSet<INamedTypeSymbol> configTypes = ConfigurationTypes.Of(compilation);

            Assert.False(DeserializerRecordCheck.IsStoredRecordType(compilation, recordType));
            Assert.False(DeserializerRecordCheck.IsStoredRecord(compilation, ctor, configTypes, EmptyTypes));
        }

        [Fact]
        public void TypeMarkedAsConfigurationIsNotTreatedAsStoredRecordEvenWhenSerialized()
        {
            Compilation compilation = CompileSource("""
                using System;
                using System.Text.Json;

                namespace UnnecessaryGuardGuard
                {
                    [AttributeUsage(AttributeTargets.Class)]
                    public sealed class ConfigurationAttribute : Attribute { }
                }

                [UnnecessaryGuardGuard.Configuration]
                public sealed class Settings
                {
                    public int Step { get; }

                    public Settings(int step = 4) { Step = step; }
                }

                public static class Store
                {
                    public static Settings? Read(string json) => JsonSerializer.Deserialize<Settings>(json);

                    public static string Write(Settings settings) => JsonSerializer.Serialize(settings);
                }
                """);
            INamedTypeSymbol settings = RequireType(compilation, "Settings");
            IMethodSymbol ctor = settings.InstanceConstructors.Single();
            ImmutableHashSet<INamedTypeSymbol> configTypes = ConfigurationTypes.Of(compilation);
            ImmutableHashSet<INamedTypeSymbol> provenTypes = ImmutableHashSet.Create<INamedTypeSymbol>(SymbolEqualityComparer.Default, settings);

            Assert.False(DeserializerRecordCheck.IsStoredRecord(compilation, ctor, configTypes, provenTypes));
        }

        [Fact]
        public void TypeReadAndWrittenThroughGenericHelpersIsAStoredRecord()
        {
            Compilation compilation = CompileSource("""
                using System.Text.Json;

                public sealed class SavedItem
                {
                    public int Step { get; }

                    public SavedItem(int step = 4) { Step = step; }
                }

                public static class Io
                {
                    public static T? Load<T>(string json) => JsonSerializer.Deserialize<T>(json);

                    public static string Save<T>(T value) => JsonSerializer.Serialize(value);

                    public static void RoundTrip(string json)
                    {
                        SavedItem? item = Load<SavedItem>(json);
                        if (item is not null)
                        {
                            _ = Save(item);
                        }
                    }
                }
                """);
            INamedTypeSymbol savedItem = RequireType(compilation, "SavedItem");
            IMethodSymbol ctor = savedItem.InstanceConstructors.Single();
            ImmutableHashSet<INamedTypeSymbol> configTypes = ConfigurationTypes.Of(compilation);

            Assert.True(DeserializerRecordCheck.IsStoredRecordType(compilation, savedItem));
            Assert.True(DeserializerRecordCheck.IsStoredRecord(compilation, ctor, configTypes, EmptyTypes));
        }

        // Row 7 (UGG2003): non-packable project boundary checks.

        [Fact]
        public async Task NonPackableBoundaryTypeWithUncheckedFactoryReportsWarningAsync()
        {
            Diagnostic[] found = await OutsideBoundaryDiagnosticsAsync("""
                public sealed class Widget
                {
                    public int Limit { get; }

                    public Widget(int limit) { Limit = limit; }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Widget Make(int limit) => new Widget(limit);
                }

                public void B(Widget w)
                {
                    if (w.Limit > 100) throw new InvalidOperationException();
                }
                """).ConfigureAwait(true);

            Diagnostic diagnostic = Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Warning, diagnostic.Severity);
            Assert.False(diagnostic.Properties.ContainsKey(DiagnosticProperties.UnprovenMaybe));
        }

        [Fact]
        public async Task NonPackableBoundaryTypeWithUncheckedFactorySaysOnlyMadeInsideAsync()
        {
            Diagnostic[] found = await OutsideBoundaryDiagnosticsAsync("""
                public sealed class Widget
                {
                    public int Limit { get; }

                    public Widget(int limit) { Limit = limit; }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Widget Make(int limit) => new Widget(limit);
                }

                public void B(Widget w)
                {
                    if (w.Limit > 100) throw new InvalidOperationException();
                }
                """).ConfigureAwait(true);

            Diagnostic diagnostic = Assert.Single(found);
            Assert.Contains("values of Widget are only made inside", diagnostic.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task NonPackableBoundaryTypeWhereFactoryChecksSameBoundHasNoOutsideBoundaryFindingAsync()
        {
            Diagnostic[] found = await OutsideBoundaryDiagnosticsAsync("""
                public sealed class Widget
                {
                    public int Limit { get; }

                    public Widget(int limit) { Limit = limit; }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Widget Make(int limit)
                    {
                        if (limit > 100) throw new ArgumentOutOfRangeException(nameof(limit));
                        return new Widget(limit);
                    }
                }

                public void B(Widget w)
                {
                    if (w.Limit > 100) throw new InvalidOperationException();
                }
                """).ConfigureAwait(true);

            Assert.Empty(found);
        }

        [Fact]
        public async Task NonPackableBoundaryTypeWhereOneOfTwoFactoriesSkipsCheckReportsWarningAsync()
        {
            Diagnostic[] found = await OutsideBoundaryDiagnosticsAsync("""
                public sealed class Widget
                {
                    public int Limit { get; }

                    public Widget(int limit) { Limit = limit; }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Widget MakeChecked(int limit)
                    {
                        if (limit > 100) throw new ArgumentOutOfRangeException(nameof(limit));
                        return new Widget(limit);
                    }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Widget MakeUnchecked(int limit) => new Widget(limit);
                }

                public void B(Widget w)
                {
                    if (w.Limit > 100) throw new InvalidOperationException();
                }
                """).ConfigureAwait(true);

            Diagnostic diagnostic = Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Warning, diagnostic.Severity);
        }

        [Fact]
        public async Task NonPackableBoundaryTypeWhereFactoryChecksDifferentBoundReportsWarningAsync()
        {
            Diagnostic[] found = await OutsideBoundaryDiagnosticsAsync("""
                public sealed class Widget
                {
                    public int Limit { get; }

                    public Widget(int limit) { Limit = limit; }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Widget Make(int limit)
                    {
                        if (limit < 0) throw new ArgumentOutOfRangeException(nameof(limit));
                        return new Widget(limit);
                    }
                }

                public void B(Widget w)
                {
                    if (w.Limit <= 0) throw new InvalidOperationException();
                }
                """).ConfigureAwait(true);

            Diagnostic diagnostic = Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Warning, diagnostic.Severity);
        }

        [Fact]
        public async Task NonPackableRecordBoundaryWhereFactoryChecksBoundHasNoOutsideBoundaryFindingAsync()
        {
            Diagnostic[] found = await OutsideBoundaryDiagnosticsAsync("""
                public sealed record Token(int Limit)
                {
                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Token Make(int limit)
                    {
                        if (limit <= 0) throw new ArgumentOutOfRangeException(nameof(limit));
                        return new Token(limit);
                    }
                }

                public void B(Token token)
                {
                    if (token.Limit <= 0) throw new InvalidOperationException();
                }
                """).ConfigureAwait(true);

            Assert.Empty(found);
        }

        [Fact]
        public async Task NonPackableObjectInitializerBoundaryWhereFactoryChecksBoundHasNoOutsideBoundaryFindingAsync()
        {
            Diagnostic[] found = await OutsideBoundaryDiagnosticsAsync("""
                public sealed class Cfg
                {
                    public int Limit { get; init; }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Cfg Make(int limit)
                    {
                        if (limit <= 0) throw new ArgumentOutOfRangeException(nameof(limit));
                        return new Cfg { Limit = limit };
                    }
                }

                public void B(Cfg cfg)
                {
                    if (cfg.Limit <= 0) throw new InvalidOperationException();
                }
                """).ConfigureAwait(true);

            Assert.Empty(found);
        }

        [Fact]
        public async Task NonPackableNullCheckBoundaryWhereFactoryChecksNullHasNoOutsideBoundaryFindingAsync()
        {
            Diagnostic[] found = await OutsideBoundaryDiagnosticsAsync("""
                public sealed class Item
                {
                    public string? Name { get; }

                    public Item(string? name) { Name = name; }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Item Make(string? name)
                    {
                        if (name is null) throw new ArgumentNullException(nameof(name));
                        return new Item(name);
                    }
                }

                public void B(Item item)
                {
                    if (item.Name == null) throw new InvalidOperationException();
                }
                """).ConfigureAwait(true);

            Assert.Empty(found);
        }

        [Fact]
        public async Task NonPackableBoundaryTypeWithInternalsVisibleToStaysInfoAsync()
        {
            const string source = """
                using System;
                using System.Runtime.CompilerServices;

                [assembly: InternalsVisibleTo("Friend")]

                namespace UnnecessaryGuardGuard
                {
                    [AttributeUsage(AttributeTargets.All)]
                    public sealed class GuardBoundaryAttribute : Attribute { }
                }

                public sealed class Widget
                {
                    public int Limit { get; }

                    public Widget(int limit) { Limit = limit; }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Widget Make(int limit) => new Widget(limit);
                }

                public static class Use
                {
                    public static void B(Widget w)
                    {
                        if (w.Limit > 100) throw new InvalidOperationException();
                    }
                }
                """;
            ImmutableArray<Diagnostic> all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            Diagnostic diagnostic = Assert.Single(all, static d => string.Equals(d.Id, DiagnosticIds.OutsideItsBoundary, StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Info, diagnostic.Severity);
        }

        [Fact]
        public async Task PackableBoundaryTypeWithPublicConstructorStaysSilentAsync()
        {
            Diagnostic[] found = await OutsideBoundaryDiagnosticsAsync(
                """
                public sealed class Widget
                {
                    public int Limit { get; }

                    public Widget(int limit) { Limit = limit; }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Widget Make(int limit) => new Widget(limit);
                }

                public void B(Widget w)
                {
                    if (w.Limit > 100) throw new InvalidOperationException();
                }
                """,
                HarnessOptions.Default with { IsPackable = true }).ConfigureAwait(true);

            Assert.Empty(found);
        }

        // Row 10 (UGG1004): RouteDefiniteness helper tests.

        [Fact]
        public void HasResolvedWriteDetectsResolvedReflectionWriteAndIgnoresUnreachedField()
        {
            Compilation compilation = CompileSource("""
                using System.Reflection;

                public sealed class Box
                {
                    public int Reached;
                    public int Untouched;
                }

                public static class Mutator
                {
                    public static void Write(Box box, int value)
                    {
                        typeof(Box).GetField("Reached", BindingFlags.Public | BindingFlags.Instance)!.SetValue(box, value);
                    }
                }
                """);
            var facts = new CompilationFacts(compilation, isPackable: false);
            INamedTypeSymbol box = RequireType(compilation, "Box");
            IFieldSymbol reached = box.GetMembers("Reached").OfType<IFieldSymbol>().Single();
            IFieldSymbol untouched = box.GetMembers("Untouched").OfType<IFieldSymbol>().Single();

            Assert.True(RouteDefiniteness.HasResolvedWrite(facts, reached));
            Assert.False(RouteDefiniteness.HasResolvedWrite(facts, untouched));
        }

        [Fact]
        public void ClassifyUnresolvedSeparatesResolvedWriteFromAllResolvedNoneWrites()
        {
            Compilation compilation = CompileSource("""
                public sealed class Target
                {
                    private int _value = 1;

                    public int Check(int x)
                    {
                        if (x < 0) return -1;
                        return _value + x;
                    }
                }
                """);
            SyntaxTree tree = compilation.SyntaxTrees.Single();
            SemanticModel model = compilation.GetSemanticModel(tree);
            ExpressionSyntax condition = tree.GetRoot(TestContext.Current.CancellationToken)
                .DescendantNodes()
                .OfType<IfStatementSyntax>()
                .Single()
                .Condition;
            IOperation conditionOp = model.GetOperation(condition, TestContext.Current.CancellationToken)
                ?? throw new InvalidOperationException("Expected bound condition.");

            var part = new FirePart(condition, "x < 0", conditionOp, static (_, state, _) => state);
            var candidate = ImmutableArray.Create(new ClassOneFinding(DiagnosticIds.NeverFires, part, "test"));
            var strictFacts = new CompilationFacts(compilation, isPackable: false);
            CompilationFacts assumedFacts = strictFacts.ForMode(RouteMode.AssumeUnresolvedMiss);
            var empty = new QueriedSymbols();

            RouteDefiniteness.RouteOutcome needed = RouteDefiniteness.ClassifyUnresolved(
                strictFacts,
                assumedFacts,
                empty,
                empty,
                ImmutableArray<ClassOneFinding>.Empty,
                ImmutableArray<ClassOneFinding>.Empty);
            Assert.Equal(RouteDefiniteness.RouteVerdict.ResolvedWrite, needed.Verdict);
            Assert.Empty(needed.Findings);

            RouteDefiniteness.RouteOutcome definite = RouteDefiniteness.ClassifyUnresolved(
                strictFacts,
                assumedFacts,
                empty,
                empty,
                ImmutableArray<ClassOneFinding>.Empty,
                candidate);
            Assert.Equal(RouteDefiniteness.RouteVerdict.AllResolvedNoneWrites, definite.Verdict);
            Assert.Equal(DiagnosticIds.NeverFires, Assert.Single(definite.Findings).Id);
        }

        [Fact]
        public void ClassifyEntriesKeepsOpenEntryAsUnresolvedOrOpen()
        {
            Compilation compilation = CompileSource("""
                [assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Friend")]

                public sealed class Entry
                {
                    public int Check(int x)
                    {
                        if (x < 0) return -1;
                        return x;
                    }
                }
                """);
            SyntaxTree tree = compilation.SyntaxTrees.Single();
            SemanticModel model = compilation.GetSemanticModel(tree);
            ExpressionSyntax condition = tree.GetRoot(TestContext.Current.CancellationToken)
                .DescendantNodes()
                .OfType<IfStatementSyntax>()
                .Single()
                .Condition;
            IOperation conditionOp = model.GetOperation(condition, TestContext.Current.CancellationToken)
                ?? throw new InvalidOperationException("Expected bound condition.");

            INamedTypeSymbol entry = RequireType(compilation, "Entry");
            IMethodSymbol method = entry.GetMembers("Check").OfType<IMethodSymbol>().Single();
            IParameterSymbol parameter = method.Parameters.Single();
            var queried = new QueriedSymbols();
            queried.RecordFact(parameter);

            var part = new FirePart(condition, "x < 0", conditionOp, static (_, state, _) => state);
            var candidate = ImmutableArray.Create(new ClassOneFinding(DiagnosticIds.NeverFires, part, "test"));
            var strictFacts = new CompilationFacts(compilation, isPackable: false);
            CompilationFacts closedFacts = strictFacts.ForMode(RouteMode.AssumeEntriesClosed);

            RouteDefiniteness.RouteOutcome outcome = RouteDefiniteness.ClassifyEntries(
                strictFacts,
                closedFacts,
                queried,
                queried,
                ImmutableArray<ClassOneFinding>.Empty,
                candidate);

            Assert.Equal(RouteDefiniteness.RouteVerdict.UnresolvedOrOpen, outcome.Verdict);
            Assert.NotEmpty(outcome.OpenEntries);
        }
    }
}
