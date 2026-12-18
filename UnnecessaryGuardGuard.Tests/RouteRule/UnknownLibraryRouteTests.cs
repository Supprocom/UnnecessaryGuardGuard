using System;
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
            }
            """;

        private static string Code(string use) => """
            using System;
            using System.Collections.Generic;
            using System.Linq;

            internal sealed class Settings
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

        [Fact]
        public async Task AFrameworkGenericCallIsNotARouteAsync() =>
            Assert.True(await ReportsClassOneAsync("new List<Settings>().Add(s); Enumerable.Empty<Settings>();").ConfigureAwait(true));
    }
}
