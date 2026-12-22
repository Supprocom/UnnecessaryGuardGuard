using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Typing
{
    public sealed class ArrayCloneReadTests
    {
        private static Task CheckAsync(string body) => AnalyzerHarness.VerifyAsync(TypingSources.Preamble + body);

        [Fact]
        public async Task ACloneReadAsItsOwnTypeIsNoUntypedReadAsync()
        {
            await CheckAsync("""
                class Copies
                {
                    static int[] Vector(int[] a) => (int[])a.Clone();
                    static double[,] Matrix(double[,] matrix) => (double[,])matrix.Clone();
                    static T[] Generic<T>(T[] a) => (T[])a.Clone();
                    static object[] Covariant(string[] a) => (object[])a.Clone();
                    static int[]? Conditional(int[]? a) => (int[]?)a?.Clone();
                    static int[]? As(int[] a) => a.Clone() as int[];
                    static bool Is(int[] a) => a.Clone() is int[];
                    static bool Declared(int[] a) => a.Clone() is int[] b && b.Length > 0;
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ACloneReadAsAnotherTypeIsStillFlaggedAsync()
        {
            await CheckAsync("""
                class Own
                {
                    public object Clone() => new int[0];
                }

                class Copies
                {
                    static string[] Narrower(object[] a) => {|UGG4002:(string[])a.Clone()|};
                    static int[] Untyped(ICloneable x) => {|UGG4002:(int[])x.Clone()|};
                    static int[] Unknown(Array a) => {|UGG4002:(int[])a.Clone()|};
                    static int[] Users(Own own) => {|UGG4002:(int[])own.Clone()|};
                    static string[]? As(object[] a) => {|UGG4002:a.Clone() as string[]|};
                    static bool Is(object[] a) => {|UGG4002:a.Clone() is string[]|};
                }
                """).ConfigureAwait(true);
        }
    }
}
