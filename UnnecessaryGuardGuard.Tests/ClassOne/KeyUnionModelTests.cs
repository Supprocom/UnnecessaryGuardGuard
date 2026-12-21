using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// The model of UnionWith over Keys, TryGetValue, Select, OfType and ToArray (owner via Overwatch, R4, 20 Dec): the first four tests run the real .NET
    /// method of each rule; the others show the analyzer reports the guard only when every rule applies, and keeps it when one does not.
    /// </summary>
    [Trait("Area", "KeyUnionModel")]
    public sealed class KeyUnionModelTests
    {
        private sealed class Box
        {
            public Dictionary<string, string> Map { get; } = new(StringComparer.Ordinal);
        }

        private static readonly string[] Probes = { "a", "b", "c", string.Empty };
        private static readonly int[] Counts = { 0, 1, 2, 7 };

        // Rule UnionWith: every key of the dictionary is a member of the set afterwards, and no other member is added.
        [Fact]
        public void UnionWithOverKeysAddsExactlyTheKeys()
        {
            var maps = new[] { new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "1", ["b"] = "2" }, new Dictionary<string, string>(StringComparer.Ordinal), new Dictionary<string, string>(StringComparer.Ordinal) { ["b"] = "3", ["c"] = "4" } };
            var set = new HashSet<string>(StringComparer.Ordinal);
            foreach (var map in maps)
            {
                set.UnionWith(map.Keys);
            }

            Assert.True(set.SetEquals(maps.SelectMany(map => map.Keys)));
        }

        // Rule TryGetValue: true exactly when the key is in the dictionary, and the value out is the stored one.
        [Fact]
        public void TryGetValueFindsExactlyTheKeys()
        {
            var map = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "1", ["b"] = "2" };
            foreach (var key in Probes)
            {
                bool found = map.TryGetValue(key, out var value);
                Assert.Equal(map.ContainsKey(key), found);
                Assert.Equal(found ? map[key] : null, value);
            }
        }

        // Rule Select: one result for each element, in order.
        [Fact]
        public void SelectKeepsTheCount()
        {
            foreach (int count in Counts)
            {
                var source = Enumerable.Range(0, count).ToList();
                Assert.Equal(count, source.Select(static x => x == 0 ? null : (string?)"v").Count());
            }
        }

        private static readonly string[] NonNull = { "a", "b", string.Empty };

        // Rule OfType: drops exactly the nulls of a sequence of one reference type.
        [Fact]
        public void OfTypeDropsExactlyTheNulls()
        {
            string?[] values = { "a", null, "b", null, null, "" };
            Assert.Equal(NonNull, values.OfType<string>().ToArray());
        }

        // The rules together, on real data: for every key of the union, the array is not empty.
        [Fact]
        public void TheChainGivesAtLeastOneElementForEveryKeyOfTheUnion()
        {
            var boxes = new List<Box> { new(), new(), new() };
            boxes[0].Map["a"] = "x";
            boxes[2].Map["a"] = "y";
            boxes[2].Map["b"] = "z";
            var union = new HashSet<string>(StringComparer.Ordinal);
            foreach (var box in boxes)
            {
                union.UnionWith(box.Map.Keys);
            }

            foreach (var key in union)
            {
                Assert.NotEmpty(boxes.Select(box => box.Map.TryGetValue(key, out var v) ? v : null).OfType<string>().ToArray());
            }
        }

        private const string Types = """
            public sealed class Item { public int V; }
            public static void Touch(Box b) { b.Map.Clear(); }
            public static int Quiet(Box b) { return 1; }
            public sealed class Derived { public int V; }
            public static readonly List<List<List<List<List<List<int>>>>>> DeepInt = new();
            public static readonly List<List<List<List<List<List<Box>>>>>> DeepBoxes = new();
            public sealed class Box
            {
                public Dictionary<string, Item> Map { get; } = new();
                public Dictionary<string, Item> Other { get; } = new();
                public Dictionary<string, Item?> Loose { get; } = new();
                public Dictionary<string, Item> Settable { get; set; } = new();
            }
            """;

        private static string Method(string select, string guard, string union = "static b => b.Map", string unionSource = "boxes", string extra = "") => Types + $$"""

            public static int M(IReadOnlyList<Box> boxes, IReadOnlyList<Box> others)
            {
                HashSet<string> Union<T>(Func<Box, Dictionary<string, T>> sel)
                {
                    HashSet<string> set = new();
                    foreach (Box b in {{unionSource}}) { set.UnionWith(sel(b).Keys); }
                    return set;
                }

                var total = 0;
                {{extra}}
                foreach (string k in Union({{union}}))
                {
                    {{select}}
                    {{guard}}
                    total += found[0].V;
                }

                return total;
            }
            """;

        private static string ChainOf(string array, string type, string select, string source = "boxes") =>
            $"{array}[] found = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.OfType<{type}>(System.Linq.Enumerable.Select({source}, {select})));";

        private static readonly string Chain = ChainOf("Item", "Item", "b => b.Map.TryGetValue(k, out Item? v) ? v : null");
        private const string Guard = "if ({|UGG1001:found.Length == 0|}) { continue; }";
        private const string PlainGuard = "if (found.Length == 0) { continue; }";

        private static async Task AssertKeptAsync(string source)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(source)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public Task AnEmptyCheckOfTheKeyChainIsReportedAsNeverTrueAsync() => VerifyAsync(Method(Chain, Guard));

        // UnionWith: the union of another map than the one TryGetValue reads.
        [Fact]
        public Task AUnionOfAnotherMapKeepsTheCheckAsync() => AssertKeptAsync(Method(Chain, PlainGuard, union: "static b => b.Other"));

        // UnionWith: the union is built from another source than the one Select runs over.
        [Fact]
        public Task AUnionOverAnotherSequenceKeepsTheCheckAsync() => AssertKeptAsync(Method(Chain, PlainGuard, unionSource: "others"));

        // TryGetValue: a key that is not the loop's key.
        [Fact]
        public Task ATryGetValueOfAnotherKeyKeepsTheCheckAsync() => AssertKeptAsync(Method(
            ChainOf("Item", "Item", "b => b.Map.TryGetValue(\"x\", out Item? v) ? v : null"), PlainGuard));

        // Select: only the elements of another sequence are counted.
        [Fact]
        public Task ASelectOverAnotherSequenceKeepsTheCheckAsync() => AssertKeptAsync(Method(
            ChainOf("Item", "Item", "b => b.Map.TryGetValue(k, out Item? v) ? v : null", source: "others"), PlainGuard));

        // OfType: a type the values are not, drops every one of them.
        [Fact]
        public Task AnOfTypeOfAnotherTypeKeepsTheCheckAsync() => AssertKeptAsync(Method(
            ChainOf("Derived", "Derived", "b => b.Map.TryGetValue(k, out Item? v) ? v : null"), PlainGuard));

        // OfType: a map whose values may be null (annotated), which OfType drops.
        [Fact]
        public Task AMapWithNullableValuesKeepsTheCheckAsync() => AssertKeptAsync(Method(
            ChainOf("Item", "Item", "b => b.Loose.TryGetValue(k, out Item? v) ? v : null"), PlainGuard, union: "static b => b.Loose"));

        // TryGetValue: the lambda gives something else when the key is found.
        [Fact]
        public Task ALambdaThatDropsTheFoundValueKeepsTheCheckAsync() => AssertKeptAsync(Method(
            ChainOf("Item", "Item", "b => b.Map.TryGetValue(k, out Item? v) ? null : v"), PlainGuard));

        // The map's property can be replaced: not the same dictionary at every read.
        [Fact]
        public Task APropertyWithASetterKeepsTheCheckAsync() => AssertKeptAsync(Method(
            ChainOf("Item", "Item", "b => b.Settable.TryGetValue(k, out Item? v) ? v : null"), PlainGuard, union: "static b => b.Settable"));

        // The method changes a dictionary of an element between the union and the lookup.
        [Fact]
        public Task ARemoveFromAnElementsMapKeepsTheCheckAsync() => AssertKeptAsync(Method(
            Chain, PlainGuard, extra: "boxes[0].Map.Remove(\"a\");"));

        // A call of the program in the loop whose effects are not proven (it clears the map of an element): the model declines.
        [Fact]
        public Task AnOpaqueCallInTheLoopKeepsTheCheckAsync() => AssertKeptAsync(Method("Touch(boxes[0]);\n" + Chain, PlainGuard));

        // A call in the loop that the pure-method fact proves changes nothing: the model still applies.
        [Fact]
        public Task APureCallInTheLoopStillReportsTheCheckAsync() => VerifyAsync(Method("Quiet(boxes[0]);\n" + Chain, Guard));

        // A call of a package (not the SDK) with the box as an argument: it can clear the map, so the model declines.
        [Fact]
        public async Task APackageCallTakingTheBoxKeepsTheCheckAsync()
        {
            var library = Microsoft.CodeAnalysis.CSharp.CSharpCompilation.Create(
                "PackageLib",
                new[] { Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText("public static class Lib { public static void Touch(object o) { } }", cancellationToken: TestContext.Current.CancellationToken) },
                AnalyzerHarness.Compile(HarnessOptions.Default, "class X {}").References,
                new Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions(Microsoft.CodeAnalysis.OutputKind.DynamicallyLinkedLibrary));
            using var stream = new System.IO.MemoryStream();
            Assert.True(library.Emit(stream, cancellationToken: TestContext.Current.CancellationToken).Success);
            var reference = Microsoft.CodeAnalysis.MetadataReference.CreateFromImage(stream.ToArray());
            var options = HarnessOptions.Default with { ExtraReferences = new[] { reference } };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Wrap(Method("Lib.Touch(boxes[0]);\n" + Chain, PlainGuard))).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
            var control = await AnalyzerHarness.RunAsync(options, null, Wrap(Method(Chain, PlainGuard))).ConfigureAwait(true);
            Assert.Contains(control, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }

        // A call of the SDK that is given the map as an argument: any method taking the dictionary may change it, so the model declines.
        [Fact]
        public Task AnSdkCallTakingTheMapKeepsTheCheckAsync() => AssertKeptAsync(Method("var count = System.Linq.Enumerable.Count(boxes[0].Map);\n" + Chain, PlainGuard));

        // A call of the SDK that takes neither the box nor the map: the model still applies.
        [Fact]
        public Task AnSdkCallTakingNeitherStillReportsTheCheckAsync() => VerifyAsync(Method("var text = string.Concat(\"a\", \"b\");\n" + Chain, Guard));

        // Overwatch verdict row 25: 6 levels of nested generic types holding int (> old depth > 4 cap) do not reach Box or Map, so the model applies and terminates.
        [Fact]
        public Task AnSdkCallTakingSixLevelsOfNestedNonReachingGenericsStillReportsTheCheckAsync() =>
            VerifyAsync(Method(
                "var d = System.Linq.Enumerable.Count(DeepInt);\n" + Chain,
                Guard));

        // Twin at depth 6: 6 levels of nested generic types holding Box do reach the element type, so the model declines.
        [Fact]
        public Task AnSdkCallTakingSixLevelsOfNestedBoxesKeepsTheCheckAsync() =>
            AssertKeptAsync(Method(
                "var d = System.Linq.Enumerable.Count(DeepBoxes);\n" + Chain,
                PlainGuard));
    }
}
