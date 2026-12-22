using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>A kept solve is asked again in the order it first asked, so the order is kept with the answers.</summary>
    public sealed class SolveReceiptOrderTests
    {
        private static readonly (SolveReceipt.Query Kind, int Index)[] Expected =
        {
            (SolveReceipt.Query.Shared, 0), (SolveReceipt.Query.Fact, 0), (SolveReceipt.Query.Shared, 1),
        };

        [Fact]
        public void EachQueryIsKeptOnceInTheOrderItWasFirstAsked()
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, "class C { int first; int second; }");
            var fields = compilation.GetTypeByMetadataName("C")!.GetMembers().OfType<IFieldSymbol>().ToArray();
            var builder = new SolveReceipt.Builder();

            builder.RecordShared(fields[1], isShared: true);
            builder.RecordFact(fields[0], ValueFact.Top, DialCuts.None);
            builder.RecordShared(fields[1], isShared: true);
            builder.RecordShared(fields[0], isShared: false);
            var receipt = builder.Build();

            Assert.Equal(Expected, receipt.Order.Select(query => (query.Kind, query.Index)));
        }

        [Fact]
        public void ReceiptsAreTheSameOnlyWhenEveryAnswerIs()
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, "class C { int first; }");
            var field = compilation.GetTypeByMetadataName("C")!.GetMembers().OfType<IFieldSymbol>().Single();

            SolveReceipt Told(bool shared)
            {
                var builder = new SolveReceipt.Builder();
                builder.RecordShared(field, shared);
                return builder.Build();
            }

            Assert.True(Told(shared: true).SameAnswers(Told(shared: true)));
            Assert.False(Told(shared: true).SameAnswers(Told(shared: false)));
            Assert.False(Told(shared: true).SameAnswers(SolveReceipt.Empty));
        }
    }
}
