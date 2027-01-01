using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;
using Verdict = UnnecessaryGuardGuard.Tests.CanonicalCases.CanonicalCaseHarness.Verdict;
using Expectation = UnnecessaryGuardGuard.Tests.CanonicalCases.CanonicalCaseHarness.Expectation;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    public sealed class RecordedMissMechanismTests
    {
        private const string Source = "class C\n{\n// BEGIN_CITED\n    void M(int x) { if (x > 5) { } } // <- MUST-FIRE here\n// END_CITED\n}\n";

        private const string SourceMustNotFire = "class C\n{\n// BEGIN_CITED\n    void M(int x) { if (x > 5) { } } // <- MUST-NOT-FIRE here\n// END_CITED\n}\n";

        private static readonly IReadOnlySet<string> Listed = new HashSet<string>(StringComparer.Ordinal) { "CC-9001" };

        private static ImmutableArray<Diagnostic> Finding(string id, DiagnosticSeverity severity, int line)
        {
            var tree = CSharpSyntaxTree.ParseText(Source);  // line numbers are the same in both sources
            var span = tree.GetText().Lines[line - 1].Span;
            var descriptor = new DiagnosticDescriptor(id, "t", "m", "c", severity, true);
            return ImmutableArray.Create(Diagnostic.Create(descriptor, Location.Create(tree, span)));
        }

        [Fact]
        public void ListedMissPasses()
        {
            CanonicalCaseHarness.Conclude("CC-9001", Verdict.MustFire, Expectation.LimitOrChoice, ImmutableArray<Diagnostic>.Empty, Source, Listed);
            Assert.Contains(CanonicalCaseHarness.ExpectedMisses, id => string.Equals(id, "CC-9001", StringComparison.Ordinal));
        }

        [Fact]
        public void ListedCaseThatFiresFails()
        {
            var ex = Assert.ThrowsAny<Exception>(() =>
                CanonicalCaseHarness.Conclude("CC-9001", Verdict.MustFire, Expectation.LimitOrChoice, Finding("UGG7001", DiagnosticSeverity.Error, 4), Source, Listed));
            Assert.Contains("CC-9001 is listed as a recorded miss but now fires: remove it from RecordedMisses.txt", ex.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void UnlistedMissFails()
        {
            var ex = Assert.ThrowsAny<Exception>(() =>
                CanonicalCaseHarness.Conclude("CC-9002", Verdict.MustFire, Expectation.LimitOrChoice, ImmutableArray<Diagnostic>.Empty, Source, Listed));
            Assert.Contains("EXPECTATION_FAILED", ex.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void ListedMustNotFireBreachStillFails()
        {
            var ex = Assert.ThrowsAny<Exception>(() =>
                CanonicalCaseHarness.Conclude("CC-9001", Verdict.MustNotFire, Expectation.NoErrorOrWarning, Finding("UGG7001", DiagnosticSeverity.Error, 4), SourceMustNotFire, Listed));
            Assert.Contains("EXPECTATION_FAILED", ex.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void EveryListedIdIsACanonicalCase()
        {
            Type[] types;
            try
            {
                types = typeof(CanonicalCaseHarness).Assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(t => t is not null).ToArray()!;
            }

            var ids = types
                .Where(t => string.Equals(t.Namespace, typeof(CanonicalCaseHarness).Namespace, StringComparison.Ordinal))
                .SelectMany(t => t.GetMethods())
                .SelectMany(m => m.GetCustomAttributes<FactAttribute>())
                .Select(a => a.DisplayName)
                .Where(n => n is not null && n.StartsWith("CC-", StringComparison.Ordinal))
                .ToHashSet(StringComparer.Ordinal);
            // The cases above stay in their classes; the others are files.
            var unknown = CanonicalCaseHarness.RecordedMissIds.Value
                .Where(id => !ids.Contains(id) && !CanonicalCaseFolder.Output.Contains(id.Replace("CC-", string.Empty, StringComparison.Ordinal)))
                .ToList();
            Assert.Empty(unknown);
        }
    }
}
