using System;
using System.Collections.Generic;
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
    /// Following a call to a logging sink costs work that grows with the methods and the calls, not with the paths through them: work is
    /// counted in steps (bodies, calls and blocks read), never in seconds.
    /// </summary>
    public sealed class LogReachTests
    {
        private const int StepsForEach = 6;

        // Every method calls all the others; the first also writes a line when asked to log.
        private static (string Source, int Methods, int Calls) Group(int count, bool logs)
        {
            var source = new StringBuilder("using System;\npublic static class T\n{\n    public static int Read(string? s) { if (s is null) { V0(1); return 0; } return s.Length; }\n");
            for (var method = 0; method < count; method++)
            {
                source.Append("    private static void V").Append(method).Append("(int d) {");
                if (logs && method == count - 1)
                {
                    source.Append(" Console.WriteLine(d);");
                }

                for (var other = 0; other < count; other++)
                {
                    if (other != method)
                    {
                        source.Append(" if (d > ").Append(other).Append(") V").Append(other).Append("(d - 1);");
                    }
                }

                source.Append(" }\n");
            }

            return (source.Append("}\n").ToString(), count + 1, (count * (count - 1)) + 1 + (logs ? 1 : 0));
        }

        private static (Compilation Compilation, List<IInvocationOperation> Calls) Read(string source)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            var tree = compilation.SyntaxTrees.First();
            var model = compilation.GetSemanticModel(tree);
            var calls = tree.GetRoot().DescendantNodes().OfType<InvocationExpressionSyntax>()
                .Select(call => model.GetOperation(call)).OfType<IInvocationOperation>().ToList();
            return (compilation, calls);
        }

        [Theory]
        [InlineData(7, false)]
        [InlineData(7, true)]
        [InlineData(50, false)]
        [InlineData(50, true)]
        public void MethodsThatAllCallEachOtherAreReadOnce(int count, bool logs)
        {
            var (source, methods, size) = Group(count, logs);
            var (compilation, calls) = Read(source);
            foreach (var call in calls)
            {
                _ = SiteColumnRules.FollowCall(compilation, call);
            }

            var steps = LogReach.Of(compilation).Steps;
            Assert.True(steps <= StepsForEach * (methods + size), steps + " steps for " + methods + " methods and " + size + " calls");
        }

        [Theory]
        [InlineData(7)]
        [InlineData(50)]
        public async Task TheAnalysisOfMethodsThatAllCallEachOtherEndsAsync(int count)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Group(count, logs: false).Source);
            var found = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, new UggAnalyzer()).ConfigureAwait(true);
            Assert.DoesNotContain(found, diagnostic => string.Equals(diagnostic.Id, "AD0001", StringComparison.Ordinal));
        }

        [Fact]
        public void AChainOfTenThousandHelpersIsFollowedOnASmallStack()
        {
            const int helpers = 10_000;
            var source = new StringBuilder("using System;\npublic static class T\n{\n    public static void Top() { H0(); }\n");
            for (var helper = 0; helper < helpers; helper++)
            {
                source.Append("    private static void H").Append(helper).Append("() { ")
                    .Append(helper == helpers - 1 ? "Console.WriteLine();" : "H" + (helper + 1) + "();").Append(" }\n");
            }

            var (compilation, calls) = Read(source.Append("}\n").ToString());
            CallSinkResult found = default;
            var thread = new Thread(() => found = SiteColumnRules.FollowCall(compilation, calls[0]), maxStackSize: 1536 * 1024);
            thread.Start();
            thread.Join();
            Assert.Equal(CallSink.Every, found.Level);
            Assert.Equal(helpers + 1, found.Chain!.ToString().Split(" > ").Length);
        }

        // The answer and its chain don't depend on which method of a group is asked first.
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void AChainThroughAGroupDoesNotRunInACircle(bool askedBackwards)
        {
            var (compilation, calls) = Read(
                "using System;\npublic static class T\n{\n    public static void Top() { A(1); B(1); }\n"
                + "    private static void A(int d) { if (d > 0) B(d - 1); }\n"
                + "    private static void B(int d) { if (d > 0) A(d - 1); Console.WriteLine(d); }\n}\n");
            var asked = calls.Take(2).ToList();
            if (askedBackwards)
            {
                asked.Reverse();
            }

            var found = asked.ToDictionary(call => call.TargetMethod.Name, call => SiteColumnRules.FollowCall(compilation, call), StringComparer.Ordinal);
            Assert.Equal(CallSink.Some, found["A"].Level);
            Assert.Equal(CallSink.Every, found["B"].Level);
            Assert.Equal(3, found["A"].Chain!.ToString().Split(" > ").Length);
            Assert.Equal(2, found["B"].Chain!.ToString().Split(" > ").Length);
        }
    }
}
