using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>UGG8001: a main path that throws away all its work, and the same code with one of the five points broken.</summary>
    public sealed class ThrownAwayWorkTests
    {
        private const string Template = """
            using System;
            using System.Collections.Generic;
            using System.Threading.Tasks;

            public sealed class Item
            {
                public string Name { get; set; } = string.Empty;
                public string Kind { get; set; } = string.Empty;
            }

            public sealed class C
            {
                private IReadOnlyList<Item> _held = Array.Empty<Item>();
                private string? _last;
                private float[]? _kept;
                private int _count;

                private void Store(string name, float[] data)
                {
                    _last = name;
                    _kept = data;
                }

                MEMBERS
            }
            """;

        private const string Base =
            "public void M(IReadOnlyList<Item> items, float[] data, string wanted) { string? first = null; "
            + "foreach (var item in items) { if (first is null) first = item.Name; else if (first != item.Name) return; } "
            + "if (first is not null) Store(first, data); }";

        private static async Task<string[]> IdsAsync(string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Template.Replace("MEMBERS", members, StringComparison.Ordinal)).ConfigureAwait(false);
            return diagnostics.Select(d => d.Id).ToArray();
        }

        private static string Changed(string from, string to)
        {
            var changed = Base.Replace(from, to, StringComparison.Ordinal);
            Assert.NotEqual(Base, changed, StringComparer.Ordinal);
            return changed;
        }

        // It fires alone: no reject, skip or drop stands beside it.
        [Fact]
        public async Task TheExitThatThrowsAwayTheWorkIsReportedAloneAsync()
        {
            var ids = await IdsAsync(Base).ConfigureAwait(true);
            Assert.Contains("UGG8001", ids);
            Assert.DoesNotContain(ids, id => id is "UGG3102" or "UGG3105" or "UGG3002");
        }

        [Theory]
        // Point 1: the collection is a field, not something the method was given.
        [InlineData("in items)", "in _held)")]
        // Point 2: the element is compared with a parameter, which is a check.
        [InlineData("first != item.Name", "wanted != item.Name")]
        // Point 2: the two sides are different reads.
        [InlineData("first != item.Name", "first != item.Kind")]
        // Point 2: the local is also given something that is no element.
        [InlineData("string? first = null; ", "string? first = null; if (data.Length > 0) first = wanted; ")]
        // Point 3: a field is written before the exit can be taken.
        [InlineData("string? first = null; ", "string? first = null; _last = null; ")]
        // Point 3: there is no effect to bypass.
        [InlineData("Store(first, data);", "_ = data.Length;")]
        // Point 4: everything the bypassed code reads is read before the exit too.
        [InlineData("string? first = null; ", "string? first = null; if (data.Length == 0) throw new ArgumentException(nameof(data)); ")]
        // Point 5: the exit is logged.
        [InlineData("return; }", "{ Console.WriteLine(first); return; } }")]
        // Point 5: the count of the exits is printed.
        [InlineData("return; } if (first is not null) Store(first, data); }", "{ _count++; return; } } if (first is not null) Store(first, data); } public void Show() => Console.WriteLine(_count);")]
        public async Task WithOnePointBrokenNothingIsThrownAwayAsync(string from, string to) =>
            Assert.DoesNotContain("UGG8001", await IdsAsync(Changed(from, to)).ConfigureAwait(true));

        [Theory]
        // A count nothing reads is no record.
        [InlineData("public void M(IReadOnlyList<Item> items, float[] data) { string? first = null; foreach (var item in items) { if (first is null) first = item.Name; else if (first != item.Name) { _count++; return; } } if (first is not null) Store(first, data); }")]
        // A for loop over the collection's Count, with the first element kept before it.
        [InlineData("public void M(IReadOnlyList<Item> items, float[] data) { var first = items[0].Name; for (var i = 1; i < items.Count; i++) { if (items[i].Name != first) return; } Store(first, data); }")]
        // A loop in a loop: the inner loop is the one whose elements differ.
        [InlineData("public void M(IReadOnlyList<Item> items, float[] data, int[] rounds) { string? first = null; foreach (var round in rounds) { foreach (var item in items) { if (first is null) first = item.Name; else if (first != item.Name) return; } } if (first is not null) Store(first, data); }")]
        // A flag the loop sets, asked after it beside a second alternative.
        [InlineData("public void M(IReadOnlyList<Item> items, float[] data) { string? first = null; var mixed = false; foreach (var item in items) { if (first is null) first = item.Name; else if (first != item.Name) mixed = true; } if (mixed || first is null) return; Store(first, data); }")]
        // An async method.
        [InlineData("public async Task M(IReadOnlyList<Item> items, float[] data) { string? first = null; foreach (var item in items) { if (first is null) first = item.Name; else if (first != item.Name) return; } if (first is not null) { await Task.Yield(); Store(first, data); } }")]
        public async Task EveryShapeOfTheLoopIsReportedAsync(string member) =>
            Assert.Contains("UGG8001", await IdsAsync(member).ConfigureAwait(true));

        private static string Overridden(string ids) =>
            Changed("return; } if (first is not null)", "\n{\n// UGG override: " + ids + "\n// Why: test\nreturn;\n}\n} if (first is not null)");

        // An override of a narrowing UGG8001 stands for is not stale there: UGG8001 alone is reported.
        [Theory]
        [InlineData("UGG3105")]
        [InlineData("UGG3002")]
        [InlineData("UGG3102")]
        public async Task AnOldOverrideAtTheExitGivesNoSecondReportAsync(string id)
        {
            var ids = await IdsAsync(Overridden(id)).ConfigureAwait(true);
            Assert.Contains("UGG8001", ids);
            Assert.DoesNotContain("UGG3004", ids);
            Assert.DoesNotContain(id, ids);
        }

        [Theory]
        [InlineData("UGG3105")]
        [InlineData("UGG3002")]
        [InlineData("UGG3102")]
        public async Task AnOverrideOfUgg8001AnswersItAndTheOldOneBesideItIsNotStaleAsync(string id)
        {
            var ids = await IdsAsync(Overridden("UGG8001, " + id)).ConfigureAwait(true);
            Assert.DoesNotContain("UGG8001", ids);
            Assert.DoesNotContain("UGG3004", ids);
        }

        // Another ID in the same comment, and the same ID away from the exit, are stale as before.
        [Fact]
        public async Task AnOverrideUgg8001DoesNotStandForIsStaleAsBeforeAsync()
        {
            Assert.Contains("UGG3004", await IdsAsync(Overridden("UGG1001")).ConfigureAwait(true));
            var away = Changed("string? first = null; ", "\n// UGG override: UGG3102\n// Why: test\nstring? first = null; ");
            var ids = await IdsAsync(away).ConfigureAwait(true);
            Assert.Contains("UGG8001", ids);
            Assert.Contains("UGG3004", ids);
        }

        [Fact]
        public async Task LockedModeKeepsUgg8001AtLeastAWarningAsync()
        {
            var options = new HarnessOptions { NarrowingLocked = true, AnalyzerConfig = "dotnet_analyzer_diagnostic.severity = none" };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Template.Replace("MEMBERS", Base, StringComparison.Ordinal)).ConfigureAwait(true);
            var found = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG8001", StringComparison.Ordinal));
            Assert.Equal(Microsoft.CodeAnalysis.DiagnosticSeverity.Warning, found.Severity);
        }
    }
}
