using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>A footprint gathers its reads once; a read that arrives afterwards cannot join them, so nothing is kept on it.</summary>
    [Collection(LateReadsAreCounted)]
    public sealed class FootprintTests
    {
        /// <summary>The collection of the tests that read the process's count of late reads; they run one at a time.</summary>
        public const string LateReadsAreCounted = "late footprint reads";

        [Fact]
        public void AReadAfterTheReadsWereGatheredIsCountedAndKeepsTheAnswerFromBeingKept()
        {
            SyntaxTree tree = CSharpSyntaxTree.ParseText("class C { }", cancellationToken: TestContext.Current.CancellationToken);
            var removed = new Dictionary<SyntaxTree, ImmutableArray<TextSpan>> { [tree] = ImmutableArray<TextSpan>.Empty };
            Footprint inner;
            using (Footprint.Record(out inner))
            {
                inner.Read(tree, new TextSpan(0, 5), removed: null);
            }

            Footprint outer;
            using (Footprint.Record(out outer))
            {
                outer.Add(inner);
            }

            Assert.True(outer.Holds(removed));

            var before = Footprint.LateReads;
            var receipt = new SolveReceipt.Builder();

            // What a pure call, field return or out call asks before it keeps its answer.
            var pureReceipt = new PureCallReceipt.Builder();
            var touches = CompilationFacts.UntrackedTouches;
            Assert.True(CompilationFacts.CanKeep(pureReceipt, touches));
            using (SolveReceipt.Enter(receipt))
            {
                outer.Read(tree, new TextSpan(6, 2), removed: null);
                outer.Add(inner);
            }

            Assert.Equal(before + 2, Footprint.LateReads);
            Assert.True(receipt.Uncacheable);
            Assert.False(CompilationFacts.CanKeep(pureReceipt, touches));
            Assert.False(outer.Holds(removed));
            Assert.False(outer.Holds(null));
        }

        [Fact]
        public void AFootprintHeldByReferenceThatMissedAReadKeepsTheOneAroundItFromHolding()
        {
            SyntaxTree tree = CSharpSyntaxTree.ParseText("class C { }", cancellationToken: TestContext.Current.CancellationToken);
            var removed = new Dictionary<SyntaxTree, ImmutableArray<TextSpan>> { [tree] = ImmutableArray<TextSpan>.Empty };
            Footprint child;
            using (Footprint.Record(out child))
            {
                child.Read(tree, new TextSpan(0, 5), removed: null);
            }

            Footprint parent;
            using (Footprint.Record(out parent))
            {
                parent.Add(child);
            }

            Assert.True(child.Holds(removed));
            Assert.True(parent.Holds(removed));

            child.Read(tree, new TextSpan(6, 2), removed: null);

            Assert.False(parent.Holds(removed));
            Assert.False(parent.Holds(null));
        }

        [Fact]
        public void AReadOfAFootprintThatOnlyTheOneAroundItGatheredIsLateToo()
        {
            SyntaxTree tree = CSharpSyntaxTree.ParseText("class C { }", cancellationToken: TestContext.Current.CancellationToken);
            var removed = new Dictionary<SyntaxTree, ImmutableArray<TextSpan>> { [tree] = ImmutableArray<TextSpan>.Empty };
            Footprint child;
            using (Footprint.Record(out child))
            {
                child.Read(tree, new TextSpan(0, 5), removed: null);
            }

            Footprint parent;
            using (Footprint.Record(out parent))
            {
                parent.Add(child);
            }

            Assert.True(parent.Holds(removed));

            child.Read(tree, new TextSpan(6, 2), removed: null);

            Assert.False(parent.Holds(removed));
        }
    }
}
