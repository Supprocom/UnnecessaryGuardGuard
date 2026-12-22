using System;
using System.Collections.Generic;
using System.Linq;
using UnnecessaryGuardGuard.Facts.Engine;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CrossMethod
{
    /// <summary>
    /// A kept solve is given to another view of the facts, so every question a solve can ask must be kept with it and compared,
    /// stop it from being kept, or have one answer under every set of removed checks. A new member of the interface fails here
    /// until it is put in one of the three.
    /// </summary>
    public sealed class SymbolFactsReceiptCoverageTests
    {
        private static readonly string[] KeptAndCompared =
        {
            nameof(ISymbolFacts.FactOf),
            nameof(ISymbolFacts.CutsOfFact),
            nameof(ISymbolFacts.MemberFactOf),
            nameof(ISymbolFacts.IsPure),
            nameof(ISymbolFacts.CutsOfPure),
            nameof(ISymbolFacts.IsShared),
            nameof(ISymbolFacts.ThrowHelperOf),
        };

        // ElementFactOf is Top under every view when the compilation has no contract attributes, and stops the keeping otherwise.
        private static readonly string[] StopsTheKeeping =
        {
            nameof(ISymbolFacts.ReturnFactOfCall),
            nameof(ISymbolFacts.ElementFactOf),
        };

        // Read from declarations, attributes and syntax, or no answer about the code at all.
        private static readonly string[] SameUnderEveryView =
        {
            nameof(ISymbolFacts.PropagatesNonFinite),
            nameof(ISymbolFacts.ForwardedReturnOf),
            nameof(ISymbolFacts.ProofObserver),
            nameof(ISymbolFacts.UnderlyingCompilationFacts),
            nameof(ISymbolFacts.SeedsFields),
        };

        [Fact]
        public void EveryMemberASolveCanAskIsAccountedFor()
        {
            Type facts = typeof(ISymbolFacts);
            IEnumerable<string> members = facts.GetProperties().Select(property => property.Name)
                .Concat(facts.GetMethods().Where(method => !method.IsSpecialName).Select(method => method.Name));

            Assert.Equal(
                KeptAndCompared.Concat(StopsTheKeeping).Concat(SameUnderEveryView).Order(StringComparer.Ordinal),
                members.Order(StringComparer.Ordinal));
        }
    }
}
