using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// Whether a call throws, throws on some paths or reports a diagnostic is solved once per compilation: work that grows with the methods
    /// and the calls, in circles of calls too, and no chain of helpers overflows a compiler thread.
    /// </summary>
    public sealed class CallWalkTests
    {
        private const int StepsForEach = 6;

        private const int Throws = 0;
        private const int SomePaths = 1;
        private const int Reports = 2;

        // Every method calls all the others. For Throws no end point is reachable, so the "no" has to be worked out through the circle.
        [Theory]
        [InlineData(Throws)]
        [InlineData(SomePaths)]
        [InlineData(Reports)]
        public void FiftyMethodsThatAllCallEachOtherAreReadOnce(int walk)
        {
            const int count = 50;
            var source = new StringBuilder("using System;\nnamespace Microsoft.CodeAnalysis { public class Diagnostic { } }\npublic static class T\n{\n    public static void Top() { V0(1); }\n");
            for (var method = 0; method < count; method++)
            {
                source.Append("    private static void V").Append(method).Append("(int d) {").Append(walk == Throws ? " while (true) {" : string.Empty);
                for (var other = 0; other < count; other++)
                {
                    if (other != method)
                    {
                        source.Append(" if (d > ").Append(other).Append(") V").Append(other).Append("(d - 1);");
                    }
                }

                source.Append(walk == Throws ? " } }\n" : " }\n");
            }

            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source.Append("}\n").ToString());
            var tree = compilation.SyntaxTrees.First();
            var model = compilation.GetSemanticModel(tree);
            var calls = tree.GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<InvocationExpressionSyntax>()
                .Select(call => model.GetOperation(call)).OfType<IInvocationOperation>().ToList();
            foreach (var call in calls)
            {
                var yes = walk switch
                {
                    Throws => SiteColumnRules.IsThrowing(compilation, call),
                    SomePaths => SiteColumnRules.ThrowsOnSomePathsHelper(compilation, call) is not null,
                    _ => SiteColumnRules.IsDiagnosticReport(compilation, call),
                };
                Assert.False(yes);
            }

            var size = (count * (count - 1)) + 1;
            var steps = SiteColumnRules.CallWalks.Of(compilation).Steps;
            Assert.True(steps > 0 && steps <= StepsForEach * (count + 1 + size), steps + " steps for " + count + " methods and " + size + " calls");
        }

        [Theory]
        [InlineData("throw new InvalidOperationException();")]
        [InlineData("Console.WriteLine();")]
        public async Task AChainOfTenThousandHelpersGoesThroughTheAnalyzerOnASmallStackAsync(string end)
        {
            const int helpers = 10_000;
            var source = new StringBuilder("using System;\npublic static class T\n{\n    public static int Read(string? s) { if (s is null) { H0(); return 0; } return s.Length; }\n");
            for (var helper = 0; helper < helpers; helper++)
            {
                source.Append("    private static void H").Append(helper).Append("() { ")
                    .Append(helper == helpers - 1 ? end : "H" + (helper + 1) + "();").Append(" }\n");
            }

            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source.Append("}\n").ToString());
            var done = new TaskCompletionSource<bool>();
            var thread = new Thread(
                () =>
                {
                    var found = AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, new UggAnalyzer()).GetAwaiter().GetResult();
                    done.SetResult(found.Any(diagnostic => string.Equals(diagnostic.Id, "AD0001", StringComparison.Ordinal)));
                },
                maxStackSize: 1536 * 1024);
            thread.Start();
            Assert.False(await done.Task.ConfigureAwait(true));
        }
    }
}
