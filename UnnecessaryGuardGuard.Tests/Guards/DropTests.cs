using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class DropTests
    {
        [Fact]
        public Task ForeachContinueOnTheElementIsADropAsync() => VerifyAsync("""
            public void A(List<Row> rows)
            {
                foreach (var row in rows)
                {
                    if ({|UGG3002:row.IsPadding|}) continue;
                    Use();
                }
            }
            """);

        [Fact]
        // B is an existence search (a match returns 1, the end of the loop returns 0): the answer itself, no drop (owner, 15 Dec about 16:08Z).
        public Task ForeachBreakAndReturnOnTheElementAreDropsAsync() => VerifyAsync("""
            public void A(List<Row> rows)
            {
                foreach (var row in rows)
                {
                    if ({|UGG3002:row.IsPadding|}) break;
                }
            }

            public int B(List<Row> rows)
            {
                foreach (var row in rows)
                {
                    if (!row.IsPadding) return 1;
                }

                return 0;
            }
            """);

        [Fact]
        public Task ForLoopIndexedElementIsADropAsync() => VerifyAsync("""
            public void A(bool[] flags, List<bool> list)
            {
                for (int i = 0; i < flags.Length; i++)
                {
                    if ({|UGG3002:flags[i]|}) continue;
                }

                for (int k = 0; k < list.Count; k++)
                {
                    if ({|UGG3002:list[k]|}) break;
                }
            }
            """);

        [Fact]
        // Skip sites since the bypassed-code rule (12 Dec): the branches exit and pass over `flag` itself (a parameter) and, in B, `flags` (the loop's collection).
        public Task ConditionThatDoesNotReadTheElementIsNotADropAsync() => VerifyAsync("""
            public void A(List<Row> rows, bool flag)
            {
                foreach (var row in rows)
                {
                    {|UGG3105:if (flag)|} continue;
                    Use();
                }
            }

            public void B(bool[] flags, bool flag)
            {
                for (int i = 0; i < flags.Length; i++)
                {
                    {|UGG3105:if (flag)|} break;
                }
            }
            """);

        [Fact]
        public Task DropWithAValidityTestIsASkipGuardNotADropAsync() => VerifyAsync("""
            public void A(List<string?> list)
            {
                foreach (var s in list)
                {
                    {|UGG3105:if (s == null)|} continue;
                }
            }
            """);

        [Fact]
        public Task ThrowUnderAnElementConditionIsNotADropAsync() => VerifyAsync("""
            public void A(List<Row> rows)
            {
                foreach (var row in rows)
                {
                    if (row.IsPadding) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task ExitUnderAnElementConditionOutsideALoopIsNotADropAsync() => VerifyAsync("""
            public void A(Row row)
            {
                if (row.IsPadding) return;
            }
            """);

        [Fact]
        public async Task DropIsReportedWithDropPropertiesAsync()
        {
            var diagnostics = await GuardDiagnosticsAsync("""
                public void A(List<Row> rows)
                {
                    foreach (var row in rows)
                    {
                        if (row.IsPadding) continue;
                    }
                }
                """).ConfigureAwait(true);
            var drop = Assert.Single(diagnostics);
            Assert.Equal("UGG3002", drop.Id);
            Assert.Equal("drop", drop.Properties[DiagnosticProperties.SiteKind]);
            Assert.Equal(StableHash.OfCondition("row.IsPadding"), drop.Properties[DiagnosticProperties.SiteConditionHash]);
            Assert.Equal(
                "[silent narrowing] Nothing records this loop exit, but UGG can't show that anything is lost: it may be A's own answer, as this shape often is. Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: UGG3002' with Why:.",
                drop.GetMessage(CultureInfo.InvariantCulture));
        }

        private const string Items = "public sealed class Item { public string Region { get; set; } = \"\"; }\n"
            + "private static string? _saved;\n"
            + "private static int _stopped;\n"
            + "private static void Save(string? value) { _saved = value; }\n";

        private static string Regions(string returnType, string onDifference, string after) =>
            Items + "public " + returnType + " M(List<Item> items)\n{\n    string? shared = null;\n    foreach (var x in items)\n    {\n"
            + "        if (shared is null) shared = x.Region;\n        else if (shared != x.Region) " + onDifference + "\n    }\n    " + after + "\n}\n";

        private static string IndexedRegions(string returnType, string onDifference, string after) =>
            Items + "public " + returnType + " M(List<Item> items)\n{\n    string? shared = null;\n    for (var i = 0; i < items.Count; i++)\n    {\n"
            + "        if (shared is null) shared = items[i].Region;\n        else if (shared != items[i].Region) " + onDifference + "\n    }\n    " + after + "\n}\n";

        private static void AssertPassesTheInputOver(Diagnostic drop)
        {
            Assert.Equal("UGG3002", drop.Id);
            Assert.Equal(DiagnosticSeverity.Warning, drop.Severity);
            Assert.Contains("the input is passed over", drop.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        // The exit drops the whole collection and the work after the loop, silently. Every input is read, so no rule about unused
        // input applies: the silent skip is what remains. The local the condition compares with is one the loop itself set.
        [Theory]
        [InlineData("void", "return;", "Save(shared);")]
        [InlineData("void", "{ _stopped++; return; }", "Save(shared);")]
        [InlineData("void", "{ _stopped += 1; return; }", "Save(shared);")]
        [InlineData("void", "{ _stopped = _stopped + 1; return; }", "Save(shared);")]
        [InlineData("void", "{ System.Threading.Interlocked.Increment(ref _stopped); return; }", "Save(shared);")]
        public async Task ASilentReturnFromALoopIsAWarningAsync(string returnType, string onDifference, string after)
        {
            AssertPassesTheInputOver(Assert.Single(await GuardDiagnosticsAsync(Regions(returnType, onDifference, after)).ConfigureAwait(true)));
        }

        [Fact]
        public async Task ASilentReturnFromAnIndexedLoopIsAWarningAsync() =>
            AssertPassesTheInputOver(Assert.Single(await GuardDiagnosticsAsync(IndexedRegions("void", "return;", "Save(shared);")).ConfigureAwait(true)));

        // A returned false is a reject, in a loop as outside one: no Warning.
        [Fact]
        public async Task AReturnOfFalseFromALoopIsNoWarningAsync()
        {
            foreach (var members in new[]
            {
                Regions("bool", "return false;", "Save(shared); return true;"),
                IndexedRegions("bool", "return false;", "Save(shared); return true;"),
                Items + "private static bool Valid(Item item) => item.Region.Contains('-');\n"
                    + "public bool M(List<Item> items)\n{\n    foreach (var x in items)\n        if (!Valid(x)) return false;\n    Save(null);\n    return true;\n}\n",
            })
            {
                var diagnostics = await GuardDiagnosticsAsync(members).ConfigureAwait(true);
                Assert.DoesNotContain(diagnostics, d => d.Severity >= DiagnosticSeverity.Warning);
            }
        }

        [Fact]
        public async Task ASilentReturnFromALoopInALoopIsAWarningAsync()
        {
            var members = Items + "public void M(List<List<Item>> groups)\n{\n    string? shared = null;\n    foreach (var group in groups)\n    {\n"
                + "        foreach (var x in group)\n        {\n            if (shared is null) shared = x.Region;\n            else if (shared != x.Region) return;\n        }\n"
                + "    }\n    Save(shared);\n}\n";
            AssertPassesTheInputOver(Assert.Single(await GuardDiagnosticsAsync(members).ConfigureAwait(true)));
        }

        [Fact]
        // A break leaves the work after the loop to run: as before, it is no Warning.
        public async Task ABreakWithWorkAfterTheLoopIsNoWarningAsync()
        {
            var diagnostics = await GuardDiagnosticsAsync(Regions("void", "break;", "Save(shared);")).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Severity >= DiagnosticSeverity.Warning || string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
        }

        [Fact]
        public async Task AReturnThatLogsFirstIsTracedAsync() =>
            Assert.Empty(await GuardDiagnosticsAsync(Regions("void", "{ Console.WriteLine(x.Region); return; }", "Save(shared);")).ConfigureAwait(true));

        [Theory]
        // Whether all elements agree is the answer itself.
        [InlineData("public bool M(List<Item> items)\n{\n    foreach (var x in items)\n    {\n        if (x.Region != items[0].Region) return false;\n    }\n    return true;\n}\n")]
        // A search hands back the first hit, or a member of it.
        [InlineData("public Item? M(List<Item> items, string id)\n{\n    foreach (var x in items)\n    {\n        if (x.Region == id) return x;\n    }\n    return null;\n}\n")]
        [InlineData("public string? M(List<Item> items, string id)\n{\n    foreach (var x in items)\n    {\n        if (x.Region != id) return x.Region;\n    }\n    return null;\n}\n")]
        public async Task AnAnswerFromALoopIsNoNarrowingWarningAsync(string member)
        {
            var diagnostics = await GuardDiagnosticsAsync(Items + member).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Severity >= DiagnosticSeverity.Warning);
        }
    }
}
