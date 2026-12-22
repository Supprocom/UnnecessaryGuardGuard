using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.NullSafety
{
    public sealed class DereferenceTests
    {
        private static Task CheckAsync(string body) => AnalyzerHarness.VerifyAsync(NullSafetySources.Preamble + body);

        [Fact]
        public async Task EveryKindOfDereferenceOfAMaybeNullValueIsFlagged()
        {
            await CheckAsync("""
                class Dereferences
                {
                    static int Member(string? text) => {|UGG5001:text|}.Length;

                    static string Call(string? text) => {|UGG5001:text|}.ToUpperInvariant();

                    static char Index(string? text) => {|UGG5001:text|}[0];

                    static int Element(int[]? values) => {|UGG5001:values|}[0];

                    static int Loop(List<int>? values)
                    {
                        var sum = 0;
                        foreach (var value in {|UGG5001:values|})
                        {
                            sum += value;
                        }

                        return sum;
                    }

                    static async Task Wait(Task? task)
                    {
                        await {|UGG5001:task|};
                    }

                    static void Locked(object? gate)
                    {
                        lock ({|UGG5001:gate|})
                        {
                        }
                    }

                    static void Throw(Exception? error)
                    {
                        throw {|UGG5001:error|};
                    }

                    static void Invoke(Action? action)
                    {
                        {|UGG5001:action|}();
                    }

                    static int Value(int? number) => {|UGG5001:number|}.Value;
                }
                """).ConfigureAwait(true);
        }

        // A dynamic argument binds the call late, so it is not an invocation operation. The compiler still names the delegate's Invoke.
        [Fact]
        public async Task ADelegateCalledWithADynamicArgumentIsStillADereference()
        {
            var (source, marks) = AnalyzerHarness.ParseMarkup(NullSafetySources.Preamble + """
                class LateBound
                {
                    static void Invoke(Action<object>? action, dynamic value)
                    {
                        {|UGG5001:action|}(value);
                    }
                }
                """);
            var found = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);

            Assert.Equal(marks.Select(mark => mark.Span), found.Where(diagnostic => diagnostic.Id == "UGG5001").Select(diagnostic => diagnostic.Location.SourceSpan));
        }

        [Fact]
        public async Task ValuesThatAreNotMaybeNullAreNotFlagged()
        {
            await CheckAsync("""
                static class Extensions
                {
                    public static int Size(this string? text) => 0;
                }

                class Safe
                {
                    static int Coalesced(string? text) => ({|UGG3103:text ?? string.Empty|}).Length;

                    static int? Conditional(string? text) => text?.Length;

                    static int Typed(string text) => text.Length;

                    static int Assigned()
                    {
                        string? text = "x";
                        return text.Length;
                    }

                    static int Extension(string? text) => text.Size();

                    static int Fallback(string? text)
                    {
                        var value = {|UGG3103:text ?? "x"|};
                        return value.Length;
                    }

                    static int Number(int? number) => {|UGG3103:number ?? {|UGG7001:0|}|};
                }
                """).ConfigureAwait(true);
        }
    }
}
