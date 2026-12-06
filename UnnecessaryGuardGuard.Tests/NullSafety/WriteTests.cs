using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.NullSafety
{
    public sealed class WriteTests
    {
        private static Task Verify(string body) => AnalyzerHarness.VerifyAsync(NullSafetySources.Preamble + body);

        [Fact]
        public async Task AssignmentsArgumentsAndLocalsAreFlagged()
        {
            await Verify("""
                class Writes
                {
                    private string _field = string.Empty;
                    private string Property { get; set; } = string.Empty;

                    private static void Take(string value) { }

                    void Assignment(string? text)
                    {
                        string local = string.Empty;
                        local = {|UGG5002:text|};
                        _field = {|UGG5002:text|};
                        Property = {|UGG5002:text|};
                        local = {|UGG5002:null|};
                        Take({|UGG5002:text|});
                        string declared = {|UGG5002:text|};
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ReturnsAreFlagged()
        {
            await Verify("""
                class Returns
                {
                    static string Return(string? text)
                    {
                        return {|UGG5002:text|};
                    }

                    static string Arrow(string? text) => {|UGG5002:text|};

                    static async Task<string> Async(string? text)
                    {
                        await Task.Yield();
                        return {|UGG5002:text|};
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task OutArgumentsAreFlagged()
        {
            await Verify("""
                class Outs
                {
                    private static void Make(out string? value)
                    {
                        value = null;
                    }

                    static void Run()
                    {
                        string value = string.Empty;
                        Make(out {|UGG5002:value|});
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task InitializersAreFlagged()
        {
            await Verify("""
                class Initializers
                {
                    private static string? Maybe() => null;

                    private string _field = {|UGG5002:Maybe()|};

                    private string Property { get; } = {|UGG5002:Maybe()|};

                    static void Defaults(string value = {|UGG5002:null|}) { }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task CollectionElementsAreFlagged()
        {
            await Verify("""
                class Collections
                {
                    static void Run(string? text)
                    {
                        var list = new List<string> { {|UGG5002:text|} };
                        string[] array = { {|UGG5002:text|} };
                        string[] expression = [{|UGG5002:text|}];
                        array[0] = {|UGG5002:text|};
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task WritesIntoNullableDeclarationsOrOfNonNullValuesAreNotFlagged()
        {
            await Verify("""
                class Fine
                {
                    [AllowNull]
                    private string AllowNullProperty { get; set; } = string.Empty;

                    private static void TakeNullable(string? value) { }

                    static string? ReturnNullable(string? text) => text;

                    static int Number(int? number) => number ?? 0;

                    static T Same<T>(T value) => value;

                    void Run(string? text)
                    {
                        string? nullable = text;
                        var inferred = text;
                        string coalesced = text ?? string.Empty;
                        string literal = "x";
                        TakeNullable(text);
                        List<string?> list = new List<string?> { text };
                        string?[] array = { text };
                        AllowNullProperty = text;
                    }
                }
                """).ConfigureAwait(true);
        }
    }
}
