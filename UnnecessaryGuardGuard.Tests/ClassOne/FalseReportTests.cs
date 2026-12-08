using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>Class 1 reports found false when UGG ran on its own source; each test is a minimal copy of the shape.</summary>
    public sealed class FalseReportTests
    {
        [Fact]
        public async Task AnIndexSetInAConstructorFromAForeignCallCanBeNegativeAsync()
        {
            string ids = await ClassOneIdsAsync("""
                public sealed class Scope
                {
                    public Scope(System.Collections.Immutable.ImmutableArray<object> list, object? statement)
                    {
                        List = list;
                        Index = statement is null ? -1 : list.IndexOf(statement);
                    }

                    public System.Collections.Immutable.ImmutableArray<object> List { get; }

                    public int Index { get; }
                }

                public object? M(Scope scope)
                {
                    if (scope.List.IsDefault || scope.Index < 0)
                    {
                        return null;
                    }

                    return scope;
                }
                """).ConfigureAwait(true);

            Assert.True(ids.Length == 0, ids);
        }

        [Fact]
        public async Task TwoLocalsFromTwoMethodsAreUnrelatedAsync()
        {
            string ids = await ClassOneIdsAsync("""
                private sealed class Source { }

                private sealed class Key { }

                private static Source? FindSource(int a, string b)
                {
                    if (a < 0 || b.Length == 0)
                    {
                        return null;
                    }

                    return new Source();
                }

                private static Key? KeyOf(string b) => b.Length > 3 ? new Key() : null;

                public object? M(int a, string local)
                {
                    Source? source = FindSource(a, local);
                    Key? key = KeyOf(local);
                    if (source is null || key is null)
                    {
                        return null;
                    }

                    return source;
                }
                """).ConfigureAwait(true);

            Assert.True(ids.Length == 0, ids);
        }

        private static async Task<string> ClassOneIdsAsync(string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            return string.Join(
                " ",
                diagnostics.Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003").Select(d => d.Id + ":" + d.GetMessage(System.Globalization.CultureInfo.InvariantCulture)));
        }
    }
}
