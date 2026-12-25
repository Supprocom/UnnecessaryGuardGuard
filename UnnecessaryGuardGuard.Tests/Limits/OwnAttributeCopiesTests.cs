using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Limits;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Typing;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// A project declares UGG's configuration attribute itself, so several referenced libraries may each hold one, and a library may
    /// bring its own copy of a .NET type. Which type is meant is read from the assembly that holds it, never from the name alone.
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

        private static ImmutableArray<MetadataReference> TwoLibraries() => ImmutableArray.Create(Library("First", shared: true), Library("Second", shared: false));

        [Fact]
        public async Task ATypeMarkedWithOneOfTwoLibrariesCopiesIsConfigurationAsync() =>
            Assert.Empty(await LimitsAsync("[UnnecessaryGuardGuard.Configuration]", TwoLibraries()).ConfigureAwait(true));

        [Fact]
        public async Task TheSameTypeWithoutTheMarkKeepsItsLimitFindingAsync() =>
            Assert.NotEmpty(await LimitsAsync(string.Empty, TwoLibraries()).ConfigureAwait(true));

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

        [Fact]
        public void ADotNetTypeALibraryBringsACopyOfIsStillTheOneThatShipsWithTheSdk()
        {
            const string name = "System.Diagnostics.CodeAnalysis.DoesNotReturnAttribute";
            var copy = InMemoryLibrary.Build("Copy", "namespace System.Diagnostics.CodeAnalysis { public sealed class DoesNotReturnAttribute : System.Attribute { } }");
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default with { ExtraReferences = new[] { copy } }, "class C { }");

            var found = WellKnown.ResolveSdkType(compilation, name);

            Assert.NotNull(found);
            Assert.NotEqual("Copy", found.ContainingAssembly.Name);
            Assert.NotNull(WellKnown.ResolveType(compilation, name));
        }
    }
}
