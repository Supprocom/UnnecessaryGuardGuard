using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// A named constant is not a limit when it is .NET-defined (its value is written as a .NET-named member), or when every use of it
    /// is an identity use (==, !=, a switch or pattern, stored as a tag). An ordering use keeps the finding.
    /// </summary>
    public sealed class NamedIdentityTests
    {
        private static async Task<string[]> LimitTextsAsync(string source)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all
                .Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning)
                .Select(d => d.Location.SourceTree!.GetText(TestContext.Current.CancellationToken).ToString(d.Location.SourceSpan))
                .ToArray();
        }

        [Fact]
        public async Task AConstWrittenAsADotNetNamedMemberIsNotAFindingAsync()
        {
            var texts = await LimitTextsAsync("""
                using System.Linq;
                using System.Collections.Generic;
                using System.Security.Cryptography;

                public static class C
                {
                    private const int Size = SHA256.HashSizeInBytes;

                    public static IEnumerable<int> Run(IEnumerable<int> seq) => seq.Take(Size);
                }
                """).ConfigureAwait(true);

            Assert.Empty(texts);
        }

        [Fact]
        public async Task AConstWhoseEveryUseIsIdentityIsNotAFindingAsync()
        {
            var texts = await LimitTextsAsync("""
                public static class C
                {
                    private const int Pending = 1;

                    public static int Next(int state)
                    {
                        if (state == Pending)
                        {
                            return 0;
                        }

                        switch (state)
                        {
                            case Pending:
                                return 2;
                            default:
                                return state;
                        }
                    }

                    public static void Reset(ref int state) { state = Pending; }

                    public static int Tag(int state) => state != 0 ? Pending : 0;
                }
                """).ConfigureAwait(true);

            Assert.Empty(texts);
        }

        [Fact]
        public async Task AnExternalEnumMemberWhoseEveryUseIsIdentityIsNotAFindingAsync()
        {
            var texts = await LimitTextsAsync("""
                using System;

                public static class C
                {
                    public static string Name(DayOfWeek day) => day == DayOfWeek.Sunday ? "rest" : day switch { DayOfWeek.Saturday => "rest", _ => "work" };
                }
                """).ConfigureAwait(true);

            Assert.Empty(texts);
        }

        [Fact]
        public async Task AConstThatIsAlsoOrderedKeepsItsFindingAsync()
        {
            var texts = await LimitTextsAsync("""
                using System.Linq;
                using System.Collections.Generic;

                public static class C
                {
                    private const int Level = 3;

                    public static bool Same(int state) => state == Level;

                    public static IEnumerable<int> Run(IEnumerable<int> seq) => seq.Take(Level);
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(texts);
        }
    }
}
