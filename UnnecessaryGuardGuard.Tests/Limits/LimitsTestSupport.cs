using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// Wraps member code in a class <c>C</c> with stand-ins for the five loader families (matched by full name, so source
    /// declarations work) and a configuration type <c>Settings</c> that the stand-in loader loads.
    /// </summary>
    internal static class LimitsTestSupport
    {
        private const string Header =
            "using System;\n"
            + "using System.Collections.Generic;\n"
            + "using System.Diagnostics;\n"
            + "using System.IO;\n"
            + "using System.Linq;\n"
            + "using System.Numerics;\n"
            + "using System.Runtime.CompilerServices;\n"
            + "using System.Runtime.InteropServices;\n"
            + "using System.Text;\n"
            + "using System.Text.Json;\n"
            + "using System.Threading;\n"
            + "using System.Threading.Tasks;\n"
            + "using Microsoft.Extensions.Configuration;\n"
            + "using Microsoft.Extensions.DependencyInjection;\n"
            + "using Microsoft.Extensions.Options;\n"
            + "using Newtonsoft.Json;\n"
            + "using Polly;\n"
            + "using YamlDotNet.Serialization;\n";

        private const string Footer = """

            public sealed class Settings
            {
                public int Max { get; set; } = 3;
                public int? Cap { get; set; }
                public int Limit { get; set; } = 2;
                public TimeSpan Wait { get; set; } = TimeSpan.FromSeconds(5);
                public int Other { get; set; }
            }

            public static class Boot
            {
                public static Settings Load(IConfiguration configuration)
                {
                    var loaded = configuration.Get<Settings>();
                    return loaded ?? new Settings();
                }
            }

            public sealed class Client { public int ConnectTimeoutSeconds { get; set; } }

            public static class Net
            {
                public static void Fetch(int timeoutMs) { }

                public static void Fetch(TimeSpan connectTimeout) { }
            }

            public enum Sizes { Small = 4, Big = 4096 }

            [InlineArray(4)]
            public struct Four { private int _first; }

            namespace Microsoft.Extensions.Configuration
            {
                public interface IConfiguration { }

                public static class ConfigurationBinder
                {
                    public static T? Get<T>(this IConfiguration configuration) => default;

                    public static void Bind(this IConfiguration configuration, object instance) { }

                    public static T? GetValue<T>(this IConfiguration configuration, string key) => default;

                    public static T? GetValue<T>(this IConfiguration configuration, string key, T defaultValue) => defaultValue;
                }
            }

            namespace Microsoft.Extensions.DependencyInjection
            {
                public interface IServiceCollection { }

                public static class OptionsServiceCollectionExtensions
                {
                    public static IServiceCollection Configure<T>(this IServiceCollection services, Action<T> configure) where T : class => services;
                }
            }

            namespace Microsoft.Extensions.Options
            {
                public sealed class OptionsBuilder<TOptions> where TOptions : class
                {
                    public OptionsBuilder<TOptions> Bind(Microsoft.Extensions.Configuration.IConfiguration configuration) => this;

                    public OptionsBuilder<TOptions> BindConfiguration(string path) => this;
                }
            }

            namespace YamlDotNet.Serialization
            {
                public interface IDeserializer
                {
                    T Deserialize<T>(string input);

                    object? Deserialize(string input, Type type);
                }
            }

            namespace Newtonsoft.Json
            {
                public static class JsonConvert
                {
                    public static T? DeserializeObject<T>(string value) => default;
                }
            }

            namespace Polly
            {
                public sealed class PolicyBuilder { }

                public static class RetrySyntax
                {
                    public static PolicyBuilder Retry(this PolicyBuilder builder, int retryCount) => builder;
                }
            }

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                public sealed class ConfigurationAttribute : Attribute { }
            }
            """;

        private const string MethodParameters =
            "Settings o, IEnumerable<int> seq, List<int> list, int[] a, byte[] bytes, byte[] dst, int[] dst2, string s, Span<byte> sp, "
            + "StringBuilder sb, Stream st, CancellationTokenSource cts, Task t, Process p, PolicyBuilder pb, Client client";

        /// <summary>The full source for members of class <c>C</c>, with the stand-ins.</summary>
        public static string Wrap(string members) => Header + "public class C\n{\n" + members + "\n}\n" + Footer;

        /// <summary>A method <c>M</c> with the parameters the templates use and the given statements as its body.</summary>
        public static string Method(string statements) => "public void M(" + MethodParameters + ")\n{\n" + statements + "\n}";

        /// <summary>Checks the diagnostics of the members; marks are <c>{|UGG7001:text|}</c>.</summary>
        public static Task VerifyAsync(string members, HarnessOptions? options = null) =>
            AnalyzerHarness.VerifyAsync(Wrap(members), options);

        /// <summary>All diagnostics of the members, without UGG0001.</summary>
        public static async Task<ImmutableArray<Diagnostic>> RunAsync(string members, HarnessOptions? options = null)
        {
            var all = await AnalyzerHarness.RunAsync(options ?? HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(false);
            return all.Where(d => !string.Equals(d.Id, DiagnosticIds.Summary, System.StringComparison.Ordinal)).ToImmutableArray();
        }
    }
}
