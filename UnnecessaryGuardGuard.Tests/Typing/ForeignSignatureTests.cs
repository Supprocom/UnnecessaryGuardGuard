using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Typing
{
    public sealed class ForeignSignatureTests
    {
        private static Task CheckAsync(string body, HarnessOptions? options = null) =>
            AnalyzerHarness.VerifyAsync(TypingSources.Preamble + body, options);

        [Fact]
        public async Task OverridesAndInterfaceImplementationsMayReadTheirForeignParameters()
        {
            await CheckAsync("""
                class Order : IComparable
                {
                    public int Id;

                    public override bool Equals(object? obj) => obj is Order other && other.Id == Id;

                    public override int GetHashCode() => Id;

                    public int CompareTo(object? obj) => obj is Order other ? Id.CompareTo(other.Id) : 0;
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ReadingACopyOfAForeignParameterIsFlagged()
        {
            await CheckAsync("""
                class Local
                {
                    public int Id;

                    static bool Same(object value) => {|UGG4002:value is Local|};

                    public override bool Equals(object? obj)
                    {
                        object? copy = obj;
                        return {|UGG4002:copy is Local|};
                    }

                    public override int GetHashCode() => Id;
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ATypeArgumentChosenByTheUserDoesNotFixTheParameter()
        {
            await CheckAsync("""
                class Generic : IComparable<object>
                {
                    public int CompareTo(object? other) => {|UGG4002:other is string|} ? 0 : 1;
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task LambdasConvertedToAForeignDelegateMayReadTheirParameters()
        {
            await CheckAsync("""
                class Lambdas
                {
                    delegate void Own(object state);

                    static void Run()
                    {
                        System.Threading.WaitCallback foreign = state => { var text = state as string; };
                        Own own = state => { var text = {|UGG4002:state as string|}; };
                        Func<object, string?> generic = value => {|UGG4002:value as string|};
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task AForeignBaseClassMethodFixesTheReaderParameter()
        {
            await CheckAsync("""
                class IntConverter : System.Text.Json.Serialization.JsonConverter<int>
                {
                    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                    {
                        reader.Read();
                        return reader.GetInt32();
                    }

                    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options) => writer.WriteNumberValue(value);
                }

                class Own
                {
                    static bool Advance(ref Utf8JsonReader reader) => {|UGG4002:reader.Read()|};
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task AnInterfaceFromAProjectReferenceDoesNotFixTheParameter()
        {
            var contracts = InMemoryLibrary.Build("Contracts", """
                namespace Lib
                {
                    public interface IHandler
                    {
                        void Handle(object payload);
                    }
                }
                """);
            var options = new HarnessOptions
            {
                ProjectReferences = new[] { "Contracts" },
                ExtraReferences = new[] { contracts },
            };
            await CheckAsync("""
                class Handler : Lib.IHandler
                {
                    public void Handle(object payload)
                    {
                        var text = {|UGG4002:payload as string|};
                    }
                }
                """, options).ConfigureAwait(true);
        }

        [Fact]
        public async Task AnInterfaceFromAnotherAssemblyFixesTheParameter()
        {
            var contracts = InMemoryLibrary.Build("Contracts", """
                namespace Lib
                {
                    public interface IHandler
                    {
                        void Handle(object payload);
                    }
                }
                """);
            var options = new HarnessOptions { ExtraReferences = new[] { contracts } };
            await CheckAsync("""
                class Handler : Lib.IHandler
                {
                    public void Handle(object payload)
                    {
                        var text = payload as string;
                    }
                }
                """, options).ConfigureAwait(true);
        }
    }
}
