using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Limits;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Typing;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// A project declares UGG's configuration attribute itself, or takes it from a referenced library. Two libraries that each
    /// declare it, and a library with its own copy of a .NET type, are the canonical cases CC-2298 to CC-2301.
    /// </summary>
    public sealed class OwnAttributeCopiesTests
    {
        private const string Declaration = """
            namespace UnnecessaryGuardGuard
            {
                [System.AttributeUsage(System.AttributeTargets.Class | System.AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : System.Attribute { }
            }
            """;

        // A number written in code that bounds a value is a finding; the same number as the default of a configuration type is not.
        private const string Consumer = """
            MARK
            public sealed class Options
            {
                public int Max { get; init; } = 100;
            }

            public static class Use
            {
                public static int Run(Options options, int n) => System.Math.Min(n, options.Max);
            }
            """;

        private static MetadataReference Library(string name, bool shared) => InMemoryLibrary.Build(
            name,
            (shared ? "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"App\")]\n" : string.Empty) + Declaration);

        private static async Task<ImmutableArray<Diagnostic>> LimitsAsync(string marker, ImmutableArray<MetadataReference> references, string declaration = "")
        {
            var options = HarnessOptions.Default with { AssemblyName = "App", ExtraReferences = references };
            var all = await AnalyzerHarness.RunAsync(options, null, Consumer.Replace("MARK", marker, StringComparison.Ordinal), declaration).ConfigureAwait(true);
            return all.Where(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal)).ToImmutableArray();
        }

        [Fact]
        public async Task ATypeMarkedWithTheProjectsOwnDeclarationIsConfigurationAsync() =>
            Assert.Empty(await LimitsAsync("[UnnecessaryGuardGuard.Configuration]", ImmutableArray<MetadataReference>.Empty, Declaration).ConfigureAwait(true));

        [Fact]
        public async Task ATypeMarkedWithOneLibrarysDeclarationIsConfigurationAsync() =>
            Assert.Empty(await LimitsAsync("[UnnecessaryGuardGuard.Configuration]", ImmutableArray.Create(Library("First", shared: true))).ConfigureAwait(true));

        [Fact]
        public void ALibraryThatMarksItsTypeWithAnotherLibrarysDeclarationGivesAConfigurationType()
        {
            var declaring = InMemoryLibrary.Build("Declaring", "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"Marking\")]\n" + Declaration);
            var marking = InMemoryLibrary.Build("Marking", "[UnnecessaryGuardGuard.Configuration] public sealed class Settings { public int Max { get; set; } }", declaring);
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default with { ExtraReferences = new[] { declaring, marking } }, "class C { }");

            var found = ConfigurationTypes.Resolve(compilation, [], []);

            Assert.Equal("Settings", Assert.Single(found).Name);
        }
    }
}
