using System;
using System.Globalization;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>Canonical cases and twins for small analyzer gaps (CC-2323 through CC-2341).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesSmallGapsTests
    {
        // CC-2323: p3a — derived class D implements IComparer via B.Compare, so both casts in B have a foreign signature.
        private const string Source2323 =
            """"
            #nullable enable
            using System.Collections;

            namespace CanonicalCase_2323
            {
                // BEGIN_CITED
                internal class B { public int Compare(object? x, object? y) => ((string)x!).Length - ((string)y!).Length; }   // <- MUST-NOT-FIRE here
                internal sealed class D : B, IComparer { }
                internal sealed class Direct : IComparer { public int Compare(object? x, object? y) => ((string)x!).Length - ((string)y!).Length; }   // <- MUST-NOT-FIRE here
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2323")]
        public Task CC2323Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2323", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2323);

        // CC-2324: Twin of CC-2323 — B without D has no foreign signature, so UGG4002 stays on B.Compare.
        private const string Source2324 =
            """"
            #nullable enable

            namespace CanonicalCase_2324
            {
                // BEGIN_CITED
                internal class B { public int Compare(object? x, object? y) => ((string)x!).Length - ((string)y!).Length; }   // <- MUST-FIRE here
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2324")]
        public Task CC2324Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2324", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2324);

        // CC-2325: p3b — B.IndexOf serves IList<int>.IndexOf through derived class D, so -1 is the interface's sentinel.
        private const string Source2325 =
            """"
            #nullable enable
            using System.Collections;
            using System.Collections.Generic;

            namespace CanonicalCase_2325
            {
                // BEGIN_CITED
                internal class B : IEnumerable<int>
                {
                    public int IndexOf(int item) => -1;
                    public int this[int index] { get => 0; set { } }
                    public void Insert(int index, int item) { }
                    public void RemoveAt(int index) { }
                    public void Add(int item) { }
                    public void Clear() { }
                    public bool Contains(int item) => false;
                    public void CopyTo(int[] array, int arrayIndex) { }
                    public bool Remove(int item) => false;
                    public int Count => 0;
                    public bool IsReadOnly => true;
                    public IEnumerator<int> GetEnumerator() { yield break; }
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                }

                internal sealed class D : B, IList<int> { }

                internal static class Use { public static bool Missing(B b) => b.IndexOf(1) == -1; }   // <- MUST-NOT-FIRE here
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2325")]
        public Task CC2325Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2325", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity, Source2325);

        // CC-2326: Twin of CC-2325 — IndexOf serving no .NET interface keeps UGG7001 on the -1 comparison.
        private const string Source2326 =
            """"
            #nullable enable

            namespace CanonicalCase_2326
            {
                // BEGIN_CITED
                internal class B
                {
                    public int IndexOf(int item) => -1;
                }

                internal static class Use { public static bool Missing(B b) => b.IndexOf(1) == -1; }   // <- MUST-FIRE here
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2326")]
        public Task CC2326Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2326", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2326);

        // CC-2327: p3bt — B implementing IList<int> directly keeps b.IndexOf(1) == -1 silent.
        private const string Source2327 =
            """"
            #nullable enable
            using System.Collections;
            using System.Collections.Generic;

            namespace CanonicalCase_2327
            {
                // BEGIN_CITED
                internal sealed class B : IList<int>
                {
                    public int IndexOf(int item) => -1;
                    public int this[int index] { get => 0; set { } }
                    public void Insert(int index, int item) { }
                    public void RemoveAt(int index) { }
                    public void Add(int item) { }
                    public void Clear() { }
                    public bool Contains(int item) => false;
                    public void CopyTo(int[] array, int arrayIndex) { }
                    public bool Remove(int item) => false;
                    public int Count => 0;
                    public bool IsReadOnly => true;
                    public IEnumerator<int> GetEnumerator() { yield break; }
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                }

                internal static class Use { public static bool Missing(B b) => b.IndexOf(1) == -1; }   // <- MUST-NOT-FIRE here
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2327")]
        public Task CC2327Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2327", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity, Source2327);

        // CC-2328: p3c — i.Wait(5000) through an internal interface implemented via D : B, I reaches Thread.Sleep.
        private const string Source2328 =
            """"
            #nullable enable

            namespace CanonicalCase_2328
            {
                // BEGIN_CITED
                internal interface I { void Wait(int ms); }
                internal class B { public void Wait(int ms) => System.Threading.Thread.Sleep(ms); }
                internal sealed class D : B, I { }
                internal static class Use { public static void Run(I i) => i.Wait(5000); }   // <- MUST-FIRE here
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2328")]
        public Task CC2328Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2328", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2328);

        // CC-2329: p3ct — i.Wait(5000) through an internal interface implemented directly by B reaches Thread.Sleep.
        private const string Source2329 =
            """"
            #nullable enable

            namespace CanonicalCase_2329
            {
                // BEGIN_CITED
                internal interface I { void Wait(int ms); }
                internal sealed class B : I { public void Wait(int ms) => System.Threading.Thread.Sleep(ms); }
                internal static class Use { public static void Run(I i) => i.Wait(5000); }   // <- MUST-FIRE here
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2329")]
        public Task CC2329Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2329", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2329);

        // CC-2330: Twin of CC-2328 — passing a configured value through i.Wait stays silent.
        private const string Source2330 =
            """"
            #nullable enable
            using System;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                public sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2330
            {
                // BEGIN_CITED
                [UnnecessaryGuardGuard.Configuration]
                internal sealed class WaitSettings { public int WaitMs { get; set; } }
                internal interface I { void Wait(int ms); }
                internal class B { public void Wait(int ms) => System.Threading.Thread.Sleep(ms); }
                internal sealed class D : B, I { }
                internal static class Use { public static void Run(I i, WaitSettings settings) => i.Wait(settings.WaitMs); }   // <- MUST-NOT-FIRE here
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2330")]
        public Task CC2330Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2330", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity, Source2330);

        // CC-2331: p6a — auto-generated file with an override covering UGG3105 suppresses the finding (and listing emits UGGO3105 below).
        private const string Source2331 =
            """"
            // <auto-generated/>
            public static class G
            {
                // BEGIN_CITED
                public static int Count(int[] rows)
                {
                    var n = 0;
                    foreach (var row in rows)
                    {
                        // UGG override: UGG3105
                        // Why: negative rows are not counted.
                        if (row < 0) { continue; }   // <- MUST-NOT-FIRE here
                        n++;
                    }
                    return n;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2331")]
        public Task CC2331Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2331", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2331);

        // CC-2332: p6b — ordinary file twin of CC-2331.
        private const string Source2332 =
            """"
            public static class G
            {
                // BEGIN_CITED
                public static int Count(int[] rows)
                {
                    var n = 0;
                    foreach (var row in rows)
                    {
                        // UGG override: UGG3105
                        // Why: negative rows are not counted.
                        if (row < 0) { continue; }   // <- MUST-NOT-FIRE here
                        n++;
                    }
                    return n;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2332")]
        public Task CC2332Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2332", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2332);

        // CC-2333: rate ?? 5m on a foreach variable iterating over a parameter gives UGG3103 Warning.
        private const string Source2333 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2333
            {
                // BEGIN_CITED
                internal static class Rates
                {
                    private static void Use(decimal value) => Console.WriteLine(value);

                    public static void Many(decimal?[] rates)
                    {
                        foreach (var rate in rates)
                        {
                            var r = rate ?? 5m;   // <- MUST-FIRE here
                            Use(r);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2333")]
        public Task CC2333Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2333", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentReplace, Source2333);

        // CC-2334: rate ?? 5m on a direct parameter gives UGG3103 Warning.
        private const string Source2334 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2334
            {
                // BEGIN_CITED
                internal static class Rates
                {
                    private static void Use(decimal value) => Console.WriteLine(value);

                    public static void One(decimal? rate)
                    {
                        var r = rate ?? 5m;   // <- MUST-FIRE here
                        Use(r);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2334")]
        public Task CC2334Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2334", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentReplace, Source2334);

        // CC-2335: Twin of CC-2333 — a plain loop counter initialized to 0 and returned stays silent.
        private const string Source2335 =
            """"
            #nullable enable

            namespace CanonicalCase_2335
            {
                // BEGIN_CITED
                internal static class Counter
                {
                    public static int Count(int[] items)
                    {
                        var n = 0;   // <- MUST-NOT-FIRE here
                        foreach (var item in items)
                        {
                            n++;   // <- MUST-NOT-FIRE here
                        }

                        return n;   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2335")]
        public Task CC2335Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2335", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity, Source2335);

        // CC-2336: O0100 — wrapper returning Utf8JsonReader.CurrentState claims no value type, so its call is silent.
        private const string Source2336 =
            """"
            #nullable enable
            using System.Text.Json;

            namespace CanonicalCase_2336
            {
                // BEGIN_CITED
                internal static class ReaderState
                {
                    private static JsonReaderState State(ref Utf8JsonReader r) => r.CurrentState;

                    public static JsonReaderState Read(byte[] data)
                    {
                        var reader = new Utf8JsonReader(data);
                        return State(ref reader);   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2336")]
        public Task CC2336Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2336", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2336);

        // CC-2337: Twin of CC-2336 — wrapper returning Utf8JsonReader.GetString without a token-type check reports UGG4002 at its call.
        private const string Source2337 =
            """"
            #nullable enable
            using System.Text.Json;

            namespace CanonicalCase_2337
            {
                // BEGIN_CITED
                internal static class ReaderText
                {
                    private static string? Text(ref Utf8JsonReader r) => r.GetString();

                    public static string? Read(byte[] data)
                    {
                        var reader = new Utf8JsonReader(data);
                        return Text(ref reader);   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2337")]
        public Task CC2337Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2337", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2337);

        // CC-2338: Twin of CC-2246 — validating the element before storing the array in the object field settles the byte reads.
        private const string Source2338 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2338
            {
                internal static class Holder
                {
                    // BEGIN_CITED
                    private static int[] Ints(ReadOnlySpan<byte> bytes, int count)
                    {
                        var result = new int[count];
                        for (var i = 0; i < count; i++)
                            result[i] = BinaryPrimitives.ReadInt32LittleEndian(bytes[(i * sizeof(int))..]);   // <- MUST-NOT-FIRE here
                        return result;
                    }

                    public sealed class Plan
                    {
                        private readonly int[] _offsets;

                        public Plan(int[] offsets)
                        {
                            if (offsets[0] < 0) throw new ArgumentException("offset");
                            _offsets = offsets;
                        }

                        public int At(int[] table) => table[_offsets[0]];
                    }

                    public static Plan FromImage(ReadOnlySpan<byte> bytes, int count) => new(Ints(bytes, count));
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2338")]
        public Task CC2338Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2338", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2338);

        // CC-2339: Wrapper passing on JsonElement.GetString reports UGG4002 at its call with the wrapper-specific message.
        private const string Source2339 =
            """"
            #nullable enable
            using System.Text.Json;

            namespace CanonicalCase_2339
            {
                // BEGIN_CITED
                internal static class Host
                {
                    private static string? Text(JsonElement value) => value.GetString();

                    public static string? Name(JsonElement value) => Text(value);   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2339")]
        public Task CC2339Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2339", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2339);

        // CC-2340: JsonSerializer.Deserialize<Settings>(text) without a null test reports UGG4002 with the Deserialize message.
        private const string Source2340 =
            """"
            #nullable enable
            using System.Text.Json;

            namespace CanonicalCase_2340
            {
                internal sealed class Settings { }

                // BEGIN_CITED
                internal static class Host
                {
                    public static void Load(string text, Settings?[] stored)
                    {
                        var settings = JsonSerializer.Deserialize<Settings>(text);   // <- MUST-FIRE here
                        stored[0] = settings;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2340")]
        public Task CC2340Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2340", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2340);

        // CC-2341: Twin of CC-2339 and CC-2340 — direct JsonElement.GetString without a check keeps the general UGG4002 message.
        private const string Source2341 =
            """"
            #nullable enable
            using System.Text.Json;

            namespace CanonicalCase_2341
            {
                // BEGIN_CITED
                internal static class Host
                {
                    public static string? Name(JsonElement value) => value.GetString();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2341")]
        public Task CC2341Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2341", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2341);

        [Fact]
        public async Task AutoGeneratedOverrideEmitsListingAsync()
        {
            var generated = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new OverrideListingAnalyzer(), Source2331).ConfigureAwait(true);
            var ordinary = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new OverrideListingAnalyzer(), Source2332).ConfigureAwait(true);

            Assert.Single(generated, d => string.Equals(d.Id, "UGGO3105", StringComparison.Ordinal));
            Assert.Single(ordinary, d => string.Equals(d.Id, "UGGO3105", StringComparison.Ordinal));
        }

        [Fact]
        public async Task UntypedReadUsesSpecificMessagesForWrappersAndDeserializeAsync()
        {
            var wrapped = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), Source2339).ConfigureAwait(true);
            var deserialized = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), Source2340).ConfigureAwait(true);
            var direct = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), Source2341).ConfigureAwait(true);

            Assert.Equal(
                "'Text' only passes on JsonElement.GetString, and nothing here checks it. Check it at this call, with a pattern or a test whose failing side throws or logs. Or move the read into a boundary. Only if neither is possible, explain it with '// UGG override: UGG4002' and Why:.",
                Assert.Single(wrapped, d => string.Equals(d.Id, DiagnosticIds.UntypedRead, StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture));
            Assert.Equal(
                "JsonSerializer.Deserialize gives null for the word null, and nothing here tests for it. Add '?? throw', or test for null and on null throw or log. Or move the read into a boundary. Only if neither is possible, explain it with '// UGG override: UGG4002' and Why:.",
                Assert.Single(deserialized, d => string.Equals(d.Id, DiagnosticIds.UntypedRead, StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture));
            Assert.Equal(
                "This reads an untyped value without checking it. Check it where it is read, with a pattern or a Try* method, and on a mismatch throw or log it. Or move the read into a boundary. Only if neither is possible, explain it with '// UGG override: UGG4002' and Why:.",
                Assert.Single(direct, d => string.Equals(d.Id, DiagnosticIds.UntypedRead, StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture));
        }
    }
}
