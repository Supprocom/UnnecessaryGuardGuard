using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;
using Verdict = UnnecessaryGuardGuard.Tests.CanonicalCases.CanonicalCaseHarness.Verdict;
using Expectation = UnnecessaryGuardGuard.Tests.CanonicalCases.CanonicalCaseHarness.Expectation;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>Pins the harness rule: a MUST-FIRE case fires at EACH marked line; a cited line never counts; only a declared "either" accepts one.</summary>
    public sealed class EveryMarkedLineTests
    {
        private const string TwoMarked = "class C\n{\n// BEGIN_CITED\n    int A = 1; // <- MUST-FIRE here\n    int B = 2; // <- MUST-FIRE here\n// END_CITED\n}\n";

        private const string OneMarkedOneCited = "class C\n{\n// BEGIN_CITED\n    int A = 1; // <- MUST-FIRE here\n    int B = 2;\n// END_CITED\n}\n";

        private static readonly IReadOnlySet<string> NoneListed = new HashSet<string>(StringComparer.Ordinal);

        private static ImmutableArray<Diagnostic> Finding(string source, int line)
        {
            var tree = CSharpSyntaxTree.ParseText(source);
            var span = tree.GetText().Lines[line - 1].Span;
            var descriptor = new DiagnosticDescriptor("UGG7001", "t", "m", "c", DiagnosticSeverity.Warning, true);
            return ImmutableArray.Create(Diagnostic.Create(descriptor, Location.Create(tree, span)));
        }

        private static void Conclude(string source, ImmutableArray<Diagnostic> diagnostics, bool either) =>
            CanonicalCaseHarness.Conclude("CC-9100", Verdict.MustFire, Expectation.LimitOrChoice, diagnostics, source, NoneListed, either);

        [Fact]
        public void TwoMarkedLinesFiringOnOneOnlyFails()
        {
            var ex = Assert.ThrowsAny<Exception>(() => Conclude(TwoMarked, Finding(TwoMarked, 4), either: false));
            Assert.Contains("EXPECTATION_FAILED", ex.Message, StringComparison.Ordinal);
            Assert.Contains("at marked line 5", ex.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void TwoMarkedLinesFiringOnBothPasses()
        {
            var both = Finding(TwoMarked, 4).AddRange(Finding(TwoMarked, 5));
            Conclude(TwoMarked, both, either: false);
        }

        [Fact]
        public void FindingOnACitedLineOnlyFails()
        {
            var ex = Assert.ThrowsAny<Exception>(() => Conclude(OneMarkedOneCited, Finding(OneMarkedOneCited, 5), either: false));
            Assert.Contains("EXPECTATION_FAILED", ex.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void FindingOnACitedLineDoesNotCountEvenWithEither()
        {
            var ex = Assert.ThrowsAny<Exception>(() => Conclude(OneMarkedOneCited, Finding(OneMarkedOneCited, 5), either: true));
            Assert.Contains("EXPECTATION_FAILED", ex.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void EitherFlagPassesWithOneMarkedLine()
        {
            Conclude(TwoMarked, Finding(TwoMarked, 4), either: true);
            Conclude(TwoMarked, Finding(TwoMarked, 5), either: true);
        }

        [Fact]
        public void EitherFlagFailsWithNoMarkedLine()
        {
            var ex = Assert.ThrowsAny<Exception>(() => Conclude(TwoMarked, ImmutableArray<Diagnostic>.Empty, either: true));
            Assert.Contains("EXPECTATION_FAILED", ex.Message, StringComparison.Ordinal);
        }
    }
}
