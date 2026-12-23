using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>
    /// The one creation leaves Size at 50 whenever Mode is under 5. That says nothing of a struct, which default(T) and an array
    /// element also make, with both at zero; a class has no instance but the created ones.
    /// </summary>
    public sealed class StructSiblingPropertyTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        private const string Check = "if (c.Size != 50) { return -1; }";

        private static string Source(string kind, string run, string body = "Mode = mode; Size = size;") =>
            $$"""
            internal {{kind}} Cfg
            {
                internal int Mode { get; }
                internal int Size { get; }
                internal bool Big => Mode < 5;
                internal Cfg(int mode, int size) { {{body}} }
            }
            internal sealed class Src { internal int Level { get; init; } }
            internal static Cfg Make(Src s) => new Cfg(s.Level, s.Level < 5 ? 50 : 10);
            internal static int Use(Cfg c)
            {
                if (c.Big)
                {
                    {{Check}}
                    return 1;
                }
                return 0;
            }
            public static int Run() => {{run}};
            """;

        // Use(default(Cfg)) is the call that makes the check matter: Mode is 0, so Big, and Size is 0.
        [Theory]
        [InlineData("readonly struct", "Use(Make(new Src { Level = 1 })) + Use(default(Cfg))", false)]
        [InlineData("sealed class", "Use(Make(new Src { Level = 1 }))", true)]
        public async Task TheSecondPropertyIsKnownOnlyOfAClassAsync(string kind, string run, bool reported)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Source(kind, run))).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => ErrorIds.Contains(d.Id, System.StringComparer.Ordinal) && LineOf(d).Contains(Check, System.StringComparison.Ordinal)));
        }

        // The constructor hands the object on ahead of the second write: what the first says of the second holds only after it.
        [Theory]
        [InlineData("Mode = mode; _ = Use(this); Size = size;", false)]
        [InlineData("Mode = mode; Size = size; _ = Use(this);", true)]
        public async Task TheSecondPropertyIsNotKnownAheadOfItsWriteAsync(string body, bool reported)
        {
            var source = Source("sealed class", "Use(Make(new Src { Level = 1 }))", body);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(source)).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => ErrorIds.Contains(d.Id, System.StringComparer.Ordinal) && LineOf(d).Contains(Check, System.StringComparison.Ordinal)));
        }

        private static string LineOf(Diagnostic diagnostic) =>
            diagnostic.Location.SourceTree!.GetText().Lines[diagnostic.Location.GetLineSpan().StartLinePosition.Line].ToString();
    }
}
