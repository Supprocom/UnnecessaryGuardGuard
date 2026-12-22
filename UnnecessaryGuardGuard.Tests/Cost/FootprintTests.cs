using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>A footprint gathers its reads once; a read added afterwards would be missed, so it throws.</summary>
    public sealed class FootprintTests
    {
        [Fact]
        public void NothingCanBeReadIntoAFootprintOnceItsReadsWereGathered()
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

            Assert.Throws<InvalidOperationException>(() => outer.Read(tree, new TextSpan(6, 2), removed: null));
            Assert.Throws<InvalidOperationException>(() => outer.Add(inner));
        }
    }
}
