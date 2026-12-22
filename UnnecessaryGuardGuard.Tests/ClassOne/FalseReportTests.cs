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

        private const string ScopeWalkMembers = """
                public sealed class Statement { public object? Parent { get; init; } }

                public sealed class Block { public System.Collections.Immutable.ImmutableArray<object> Operations { get; init; } }

                public sealed class Scope
                {
                    public Scope(object site)
                    {
                        Statement = StatementOf(site);
                        List = Statement?.Parent as Block;
                        Index = List is null || Statement is null ? -1 : List.Operations.IndexOf(Statement);
                    }

                    public Statement? Statement { get; }

                    public Block? List { get; }

                    public int Index { get; }

                    private static Statement? StatementOf(object site) =>
                        site switch
                        {
                            Statement statement => statement,
                            _ => site as Statement,
                        };
                }

                private sealed class Source { public Source(object statement) => Statement = statement; public object Statement { get; } }

                private sealed class Key { }

                private static object? Defined(object statement, string local) => statement.ToString() == local ? statement : null;

                private static Source? FindSource(Scope scope, string local)
                {
                    Block? list = scope.List;
                    if (list is null)
                    {
                        return null;
                    }

                    for (int index = scope.Index - 1; index >= 0; index--)
                    {
                        object statement = list.Operations[index];
                        object? value = Defined(statement, local);
                        return value is null ? null : new Source(statement);
                    }

                    return null;
                }

                private static Key? KeyOf(string local) => local.Length > 3 ? new Key() : null;

                public object? M(Scope scope, string local)
                {
                    Source? source = FindSource(scope, local);
                    Key? key = KeyOf(local);
                    if (source is null || key is null)
                    {
                        return null;
                    }

                    return source;
                }
                """;

        [Fact]
        public async Task TheSourceAndKeyOfAScopeWalkAreUnrelatedAsync()
        {
            // ArmAnalysis.CheckLocal and GuardScope as they stood on 6 Dec: a scope whose properties are set in the
            // constructor from calls, a walk back from the scope's index that finds a source or none, and a key.
            string ids = await ClassOneIdsAsync(ScopeWalkMembers).ConfigureAwait(true);

            Assert.True(ids.Length == 0, ids);
        }

        [Fact]
        public async Task ALaterShortCircuitedPartIsNotCountedAsAlreadyRunAsync()
        {
            string ids = await ClassOneIdsAsync("""
                public int M(int divisor)
                {
                    if (divisor == 0 || (10 / divisor) * divisor == 0)
                    {
                        return 0;
                    }

                    return 10 / divisor;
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
