using System.Globalization;
using System.Threading.Tasks;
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
            Assert.Equal("Drop:;Trace:", drop.Properties[DiagnosticProperties.RequiredLines]);
            Assert.Equal("drop", drop.Properties[DiagnosticProperties.SiteKind]);
            Assert.Equal(StableHash.OfCondition("row.IsPadding"), drop.Properties[DiagnosticProperties.SiteConditionHash]);
            Assert.Equal(
                "[silent narrowing] Nothing records this loop exit, but UGG can't show that anything is lost: it may be A's own answer, as this shape often is. Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: UGG3002' with Drop: and Trace:.",
                drop.GetMessage(CultureInfo.InvariantCulture));
        }
    }
}
