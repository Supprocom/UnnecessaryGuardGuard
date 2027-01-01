using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>Configuration type discovery (spec 20.1): each loader, recursion, generic loaders, the marker, and a DTO property that reaches no bound.</summary>
    public sealed class DiscoveryTests
    {
        private const string Probe = """
            public sealed class Probe
            {
                public int V { get; set; } = 1;
                public int Other { get; set; }
            }

            public void Use(Probe p, IEnumerable<int> seq)
            {
                var r = seq.Take({|UGG7006:p.V|});
                p.V = {|UGG7003:5|};
                p.Other = 6;
            }

            """;

        private const string LoaderParameters =
            "IConfiguration c, IServiceCollection services, OptionsBuilder<Probe> b, IDeserializer d, Probe probe, "
            + "System.Text.Json.Serialization.Metadata.JsonTypeInfo<Probe> info";

        [Theory]
        [InlineData("var x = c.Get<Probe>();")]
        [InlineData("c.Bind(probe);")]
        [InlineData("var x = c.GetValue<Probe>(\"k\");")]
        [InlineData("services.Configure<Probe>(x => { });")]
        [InlineData("b.Bind(c);")]
        [InlineData("b.BindConfiguration(\"k\");")]
        public Task EachLoaderMakesItsTypeAConfigurationTypeAsync(string statement) => VerifyAsync(Probe + $$"""
            public void Load({{LoaderParameters}})
            {
                {{statement}}
            }
            """);

        // What a deserializer loads may be a setting or data, so nothing asks for a trace where the value is used.
        [Theory]
        [InlineData("var x = d.Deserialize<Probe>(\"\");")]
        [InlineData("var x = d.Deserialize(\"\", typeof(Probe));")]
        [InlineData("var x = JsonSerializer.Deserialize<Probe>(\"{}\") ?? throw new System.InvalidOperationException();")]
        [InlineData("var x = JsonSerializer.Deserialize(\"{}\", typeof(Probe));")]
        [InlineData("var x = JsonSerializer.Deserialize(\"{}\", info) ?? throw new System.InvalidOperationException();")]
        [InlineData("var x = JsonConvert.DeserializeObject<Probe>(\"\");")]
        public Task EachDeserializerMakesItsTypeAConfigurationTypeAsync(string statement) => VerifyAsync(Probe.Replace("{|UGG7006:p.V|}", "p.V", System.StringComparison.Ordinal) + $$"""
            public void Load({{LoaderParameters}})
            {
                {{statement}}
            }
            """);

        [Fact]
        public Task TypeNobodyLoadsIsNotAConfigurationTypeAsync() => VerifyAsync("""
            public sealed class Probe { public int V { get; set; } = 1; }

            public void Use(Probe p, IEnumerable<int> seq)
            {
                var r = seq.Take(p.V);
                p.V = 5;
            }
            """);

        [Fact]
        public Task PropertyTypesAndCollectionElementTypesAreConfigurationTypesToAsync() => VerifyAsync("""
            public sealed class Outer
            {
                public Inner In { get; set; } = new Inner();
                public List<Item> Items { get; set; } = new List<Item>();
                public Dictionary<string, Entry> Entries { get; set; } = new Dictionary<string, Entry>();
                public Stranger[] Many { get; set; } = Array.Empty<Stranger>();
            }

            public sealed class Inner { public int V { get; set; } }

            public sealed class Item { public int W { get; set; } }

            public sealed class Entry { public int X { get; set; } }

            public sealed class Stranger { public int Y { get; set; } }

            public sealed class Unrelated { public int Z { get; set; } }

            public void Load(IConfiguration c)
            {
                var x = c.Get<Outer>();
            }

            public void Use(Inner inner, Item item, Entry entry, Stranger stranger, Unrelated unrelated, IEnumerable<int> seq)
            {
                var a = seq.Take({|UGG7006:inner.V|});
                var b = seq.Take({|UGG7006:item.W|});
                var d = seq.Take({|UGG7006:entry.X|});
                var e = seq.Take({|UGG7006:stranger.Y|});
                var f = seq.Take(unrelated.Z);
                inner.V = {|UGG7003:1|};
                item.W = {|UGG7003:2|};
                entry.X = {|UGG7003:3|};
                stranger.Y = {|UGG7003:4|};
                unrelated.Z = 5;
            }
            """);

        [Fact]
        public Task GenericLoadersAreFollowedToTheirConcreteCallSitesAtAnyDepthAsync() => VerifyAsync("""
            public sealed class Probe { public int V { get; set; } = 1; }

            public static T? LoadOf<T>(IConfiguration c) where T : class => c.Get<T>();

            public static T? LoadDeep<T>(IConfiguration c) where T : class => LoadOf<T>(c);

            public void Start(IConfiguration c)
            {
                var x = LoadDeep<Probe>(c);
            }

            public void Use(Probe p, IEnumerable<int> seq)
            {
                var r = seq.Take({|UGG7006:p.V|});
                p.V = {|UGG7003:5|};
            }
            """);

        [Fact]
        public Task MarkerAttributeMakesATypeAConfigurationTypeAsync() => VerifyAsync("""
            [UnnecessaryGuardGuard.Configuration]
            public sealed class Marked { public int V { get; set; } = 1; }

            public void Use(Marked m, IEnumerable<int> seq)
            {
                var r = seq.Take({|UGG7006:m.V|});
                m.V = {|UGG7003:5|};
            }
            """);

        [Fact]
        public Task DefaultInitializerOfALimitPropertyIsNotFlaggedAsync() => VerifyAsync("""
            public sealed class Probe { public int V { get; set; } = 7; }

            public void Load(IConfiguration c)
            {
                var x = c.Get<Probe>();
            }

            public void Use(Probe p, IEnumerable<int> seq)
            {
                var r = seq.Take({|UGG7006:p.V|});
            }
            """);

        [Fact]
        public Task LimitPropertyReachedThroughALocalIsFoundAsync() => VerifyAsync("""
            public sealed class Probe { public int V { get; set; } = 1; }

            public void Load(IConfiguration c)
            {
                var x = c.Get<Probe>();
            }

            public void Use(Probe p, IEnumerable<int> seq)
            {
                var n = p.V * 2;
                var r = seq.Take({|UGG7006:n|});
                p.V = {|UGG7003:5|};
            }
            """);
    }
}
