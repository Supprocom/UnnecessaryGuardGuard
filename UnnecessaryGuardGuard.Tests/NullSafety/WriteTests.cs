using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.NullSafety
{
    public sealed class WriteTests
    {
        private static Task CheckAsync(string body) => AnalyzerHarness.VerifyAsync(NullSafetySources.Preamble + body);

        [Fact]
        public async Task AssignmentsArgumentsAndLocalsAreFlagged()
        {
            await CheckAsync("""
                class Writes
                {
                    private string _field = string.Empty;
                    private string Property { get; set; } = string.Empty;

                    private static void Take(string value) { }

                    void Assignment(string? first, string? second, string? third, string? fourth, string? fifth)
                    {
                        string local = string.Empty;
                        local = {|UGG5002:first|};
                        _field = {|UGG5002:second|};
                        Property = {|UGG5002:third|};
                        local = {|UGG5002:null|};
                        Take({|UGG5002:fourth|});
                        string declared = {|UGG5002:fifth|};
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ReturnsAreFlagged()
        {
            await CheckAsync("""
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
        public async Task TheReceiverOfAConditionalExtensionCallIsThereAsync()
        {
            await CheckAsync("""
                sealed class Box
                {
                    public Box? Value => null;
                }

                static class Extensions
                {
                    public static Box? Inner(this Box box) => box.Value;

                    public static Box Same(this Box box) => box;
                }

                class Calls
                {
                    static Box? Arrow(Box? box) => box?.Same();

                    static Box? Choose(Box? box, bool skip) => skip ? null : box?.Same();

                    static Box? Chain(Box? box, bool skip)
                    {
                        return skip ? null : box?.Inner()?.Value;
                    }

                    static Box? Plain(Box? box) => {|UGG5002:box|}.Same();

                    static Box Result(Box? box)
                    {
                        Box same = {|UGG5002:box?.Same()|};
                        return {|UGG5002:same|};
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task OutArgumentsAreFlagged()
        {
            await CheckAsync("""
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
            await CheckAsync("""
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
            await CheckAsync("""
                class Collections
                {
                    static void Run(string? first, string? second, string? third, string? fourth)
                    {
                        var list = new List<string> { {|UGG5002:first|} };
                        string[] array = { {|UGG5002:second|} };
                        string[] expression = [{|UGG5002:third|}];
                        array[0] = {|UGG5002:fourth|};
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task IteratorLambdaAndLocalFunctionReturnsAreFlagged()
        {
            await CheckAsync("""
                class Functions
                {
                    static IEnumerable<string> Yield(string? text)
                    {
                        yield return {|UGG5002:text|};
                    }

                    static IEnumerable<string?> YieldNullable(string? text)
                    {
                        yield return text;
                    }

                    static Func<string> Lambda(string? text) => () => {|UGG5002:text|};

                    static Func<string?> NullableLambda(string? text) => () => text;

                    static string Local(string? text)
                    {
                        string Inner() => {|UGG5002:text|};
                        return Inner();
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task WritesIntoNullableDeclarationsOrOfNonNullValuesAreNotFlagged()
        {
            await CheckAsync("""
                class Fine
                {
                    [AllowNull]
                    private string AllowNullProperty { get; set; } = string.Empty;

                    private static void TakeNullable(string? value) { }

                    static string? ReturnNullable(string? text) => text;

                    static int Number(int? number) => {|UGG3103:number ?? {|UGG7001:0|}|};

                    static T Same<T>(T value) => value;

                    void Run(string? text)
                    {
                        string? nullable = text;
                        var inferred = text;
                        string coalesced = {|UGG3103:text ?? string.Empty|};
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
