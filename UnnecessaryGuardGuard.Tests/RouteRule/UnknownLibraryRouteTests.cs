using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Typing;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RouteRule
{
    /// <summary>A call into a library this analysis cannot see may create or fill the type it is given: that is a route, so the type's property default no longer proves a guard.</summary>
    [Trait("Area", "RouteRule")]
    public sealed class UnknownLibraryRouteTests
    {
        private const string Library = """
            namespace ThirdParty.Yaml
            {
                public sealed class Deserializer { public T Deserialize<T>(string s) => default!; }
                public static class Binder { public static void Bind(object o) { } }
                public interface IConfigured { }
                public static class Registry { public static void Add(IConfigured c) { } }
            }
            """;

        private static string Code(string use) => """
            using System;
            using System.Collections.Generic;
            using System.Linq;

            internal sealed class Settings : ThirdParty.Yaml.IConfigured
            {
                public int Slots { get; init; } = 2;

                public void Validate()
                {
                    if (Slots is < 1 or > 32) throw new InvalidOperationException();
                }
            }

            internal static class Loader
            {
                public static void Load(string text, Settings s)
                {
            """ + use + """

                }
            }
            """;

        private static async Task<bool> ReportsClassOneAsync(string use)
        {
            var options = new HarnessOptions { ExtraReferences = new[] { InMemoryLibrary.Build("ThirdParty.Yaml", Library) } };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Code(use)).ConfigureAwait(true);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }

        [Fact]
        public async Task ATypeArgumentGivenToALibraryIsAnUninvitedTypeAsync() =>
            Assert.False(await ReportsClassOneAsync("new ThirdParty.Yaml.Deserializer().Deserialize<Settings>(text);").ConfigureAwait(true));

        [Fact]
        public async Task AnInstanceGivenToALibraryAsObjectIsAnUninvitedTypeAsync() =>
            Assert.False(await ReportsClassOneAsync("ThirdParty.Yaml.Binder.Bind(s);").ConfigureAwait(true));

        [Fact]
        public async Task ATypeNeverGivenToALibraryStillProvesTheGuardAsync() =>
            Assert.True(await ReportsClassOneAsync("Console.WriteLine(text);").ConfigureAwait(true));

        // The exemption of the framework is the assembly shipping with the SDK, not the namespace: a package that declares namespace System.Fake gets none (Overwatch ruling b434cc0b7, item 3).
        [Fact]
        public async Task APackageThatDeclaresASystemNamespaceIsStillAnUnknownLibraryAsync()
        {
            const string systemNamed = """
                namespace System.Fake
                {
                    public static class Binder { public static void Bind(object o) { } }
                }
                """;
            var options = new HarnessOptions { ExtraReferences = new[] { InMemoryLibrary.Build("ThirdParty.Yaml", Library), InMemoryLibrary.Build("Fake.System", systemNamed) } };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Code("System.Fake.Binder.Bind(s);")).ConfigureAwait(true);

            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }

        [Fact]
        public async Task AFrameworkGenericCallIsNotARouteAsync() =>
            Assert.True(await ReportsClassOneAsync("new List<Settings>().Add(s); Enumerable.Empty<Settings>();").ConfigureAwait(true));

        [Fact]
        public async Task AnInstanceGivenToALibraryAsItsInterfaceIsAnUninvitedTypeAsync() =>
            Assert.False(await ReportsClassOneAsync("ThirdParty.Yaml.Registry.Add(s);").ConfigureAwait(true));

        [Fact]
        public async Task AReflectedInitAccessorBreaksThePropertyDefaultAsync() =>
            Assert.False(await ReportsClassOneAsync("typeof(Settings).GetMethod(\"set_Slots\")!.Invoke(s, new object[] { -1 });").ConfigureAwait(true));

        [Fact]
        public async Task ATypeParameterBoundAtTheCallSiteIsAnUninvitedTypeAsync()
        {
            var options = new HarnessOptions { ExtraReferences = new[] { InMemoryLibrary.Build("ThirdParty.Yaml", Library) } };
            string source = Code("Load<Settings>(text);").Replace("internal static class Loader\n", "internal static class Loader\n", StringComparison.Ordinal)
                .Replace("public static void Load(string text, Settings s)", "public static T Load<T>(string s) => new ThirdParty.Yaml.Deserializer().Deserialize<T>(s);\n    public static void Run(string text, Settings s)", StringComparison.Ordinal);
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }

        [Theory]
        [InlineData("typeof(Settings).GetProperty(\"Slots\")!.SetValue(s, -1);")]
        [InlineData("typeof(Settings).GetField(\"<Slots>k__BackingField\", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.SetValue(s, -1);")]
        [InlineData("var o = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Settings));")]
        [InlineData("var o = System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(Settings));")]
        public async Task AFrameworkReflectionOrConstructorSkippingFormBreaksTheFactAsync(string use) =>
            Assert.False(await ReportsClassOneAsync(use).ConfigureAwait(true));

        private const string ParameterFactClasses = """
            internal sealed class Param
            {
                public int Slots { get; }
                public Param(int slots) { Slots = slots; }
                public void Validate() { if (Slots < 1) throw new InvalidOperationException(); }
            }

            internal static class Checker
            {
                public static void Check(int n) { if (n < 1) throw new InvalidOperationException(); }
            }
            """;

        private static async Task<bool> ReportsOnParameterFactAsync(string use)
        {
            string source = "using System;\n" + ParameterFactClasses + "\ninternal static class Loader\n{\n    public static void Load()\n    {\n        new Param(3).Validate(); Checker.Check(3);\n        " + use + "\n    }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            bool param = source.Contains("Param", StringComparison.Ordinal) && use.Contains("Param", StringComparison.Ordinal);
            string guard = param ? "Slots < 1" : "n < 1";
            int at = source.IndexOf(guard, StringComparison.Ordinal);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal) && d.Location.SourceSpan.Contains(at));
        }

        private static async Task<bool> ReportsGuardAsync(string guard)
        {
            string source = "using System;\n" + ParameterFactClasses + "\ninternal static class Loader\n{\n    public static void Load()\n    {\n        new Param(3).Validate(); Checker.Check(3);\n    }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            int at = source.IndexOf(guard, StringComparison.Ordinal);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal) && d.Location.SourceSpan.Contains(at));
        }

        [Fact]
        public async Task TheParameterFactGuardsAreReportedWhenNoRouteReachesThemAsync()
        {
            Assert.True(await ReportsGuardAsync("Slots < 1").ConfigureAwait(true));
            Assert.True(await ReportsGuardAsync("n < 1").ConfigureAwait(true));
        }

        [Theory]
        [InlineData("typeof(Checker).GetMethod(\"Check\")!.Invoke(null, new object[] { -1 });")]
        [InlineData("Activator.CreateInstance(typeof(Param), -1);")]
        [InlineData("Activator.CreateInstance(Type.GetType(\"Param\")!, -1);")]
        public async Task AFrameworkReflectionFormBreaksAParameterFactAsync(string use) =>
            Assert.False(await ReportsOnParameterFactAsync(use).ConfigureAwait(true));

        [Fact]
        public async Task ALibraryRouteIsReportedLikeAFrameworkDeserializerRouteAsync()
        {
            var options = new HarnessOptions { ExtraReferences = new[] { InMemoryLibrary.Build("ThirdParty.Yaml", Library) } };
            var framework = await AnalyzerHarness.RunAsync(options, null, Code("System.Text.Json.JsonSerializer.Deserialize<Settings>(text);")).ConfigureAwait(true);
            var library = await AnalyzerHarness.RunAsync(options, null, Code("new ThirdParty.Yaml.Deserializer().Deserialize<Settings>(text);")).ConfigureAwait(true);
            string Describe(System.Collections.Immutable.ImmutableArray<Microsoft.CodeAnalysis.Diagnostic> all) =>
                string.Join("\n", all.Select(d => d.Id + " " + d.Severity + " " + d.GetMessage(System.Globalization.CultureInfo.InvariantCulture)));
            // JsonSerializer.Deserialize also gives null for the word null, which is its own finding and says nothing of the route.
            Assert.Single(framework, d => string.Equals(d.Id, "UGG4002", StringComparison.Ordinal));
            Assert.Equal(Describe(framework.Where(d => !string.Equals(d.Id, "UGG4002", StringComparison.Ordinal)).ToImmutableArray()), Describe(library));
        }
    }
}
