using System.Linq;
using UnnecessaryGuardGuard.Limits;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>The scan binds only calls under a loader's name; the symbol still decides what is a loader.</summary>
    public sealed class ConfigurationTypesScanTests
    {
        private const string Binder = """
            namespace Microsoft.Extensions.Configuration
            {
                public interface IConfiguration { }

                public static class ConfigurationBinder
                {
                    public static T? Get<T>(this IConfiguration configuration) => default;
                }
            }

            public sealed class Settings { public int Max { get; set; } }
            """;

        private static string[] ConfigurationTypesOf(string source)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            return ConfigurationTypes.Of(compilation).Select(type => type.Name).ToArray();
        }

        [Fact]
        public void ATypeArgumentPassedOnThroughOtherGenericMethodsIsFollowedToItsCall() => Assert.Equal(
            new[] { "Settings" },
            ConfigurationTypesOf("""
                using Microsoft.Extensions.Configuration;

                public static class Boot
                {
                    public static T? Read<T>(IConfiguration c) => c.Get<T>();

                    public static T? Deeper<T>(IConfiguration c) => Read<T>(c);

                    public static T? Deepest<T>(IConfiguration c) => Boot.Deeper<T>(c);

                    public static void Start(IConfiguration c) => _ = Deepest<Settings>(c);
                }

                """ + Binder));

        [Theory]
        [InlineData("_ = c.Get<Settings>();")]
        [InlineData("_ = Get<Settings>(c);")]
        [InlineData("_ = c?.Get<Settings>();")]
        [InlineData("_ = (Get<Settings>)(c);")]
        public void ALoaderCalledThroughAUsingStaticOrAsAnExtensionIsFound(string call) => Assert.Equal(
            new[] { "Settings" },
            ConfigurationTypesOf($$"""
                using Microsoft.Extensions.Configuration;
                using static Microsoft.Extensions.Configuration.ConfigurationBinder;

                public static class Boot
                {
                    public static void Start(IConfiguration c) { {{call}} }
                }

                """ + Binder));

        [Fact]
        public void AMethodOfTheAnalysedCodeUnderALoadersNameIsNotALoader() => Assert.Empty(
            ConfigurationTypesOf("""
                public sealed class Store
                {
                    public T? Get<T>() => default;

                    public void Start() => _ = Get<Settings>();
                }

                """ + Binder));
    }
}
