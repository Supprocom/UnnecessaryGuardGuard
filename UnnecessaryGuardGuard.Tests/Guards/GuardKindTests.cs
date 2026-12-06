using System.Globalization;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class GuardKindTests
    {
        [Fact]
        public async Task ThrowIsRefuseAsync()
        {
            var kinds = await KindsAsync("""
                public void M(string? s)
                {
                    if (s == null) throw new InvalidOperationException();
                }
                """).ConfigureAwait(true);
            Assert.Equal("refuse", string.Join(",", kinds));
        }

        [Fact]
        public async Task DoesNotReturnCallAsLastStatementIsRefuseAsync()
        {
            var kinds = await KindsAsync("""
                public void M(string? s)
                {
                    if (s == null) { Use(); Fail(); }
                }
                """).ConfigureAwait(true);
            Assert.Equal("refuse", string.Join(",", kinds));
        }

        [Fact]
        public async Task ReturnFalseFromBoolMethodIsRejectAsync()
        {
            var kinds = await KindsAsync("""
                public bool M(string? s)
                {
                    if (s == null) return false;
                    return true;
                }
                """).ConfigureAwait(true);
            Assert.Equal("reject", string.Join(",", kinds));
        }

        [Fact]
        public async Task ReturnNullOrDefaultFromNullableMethodIsRejectAsync()
        {
            var kinds = await KindsAsync("""
                public string? M(string? s)
                {
                    if (s == null) return null;
                    return s;
                }

                public int? N(int i)
                {
                    if (i < 0) return default;
                    return i;
                }
                """).ConfigureAwait(true);
            Assert.Equal("reject,reject", string.Join(",", kinds));
        }

        [Fact]
        public async Task OtherReturnedValueIsReplaceAsync()
        {
            var kinds = await KindsAsync("""
                public int M(int i)
                {
                    if (i < 0) return 0;
                    return i;
                }

                public string? N(string? s)
                {
                    if (s == null) return "";
                    return s;
                }

                public bool O(string? s)
                {
                    if (s == null) return true;
                    return false;
                }
                """).ConfigureAwait(true);
            Assert.Equal("replace,replace,replace", string.Join(",", kinds));
        }

        [Fact]
        public async Task WritesOnlyIsReplaceAsync()
        {
            var kinds = await KindsAsync("""
                public void M(int i)
                {
                    if (i < 0) i = 0;
                }
                """).ConfigureAwait(true);
            Assert.Equal("replace", string.Join(",", kinds));
        }

        [Fact]
        public async Task ContinueBreakAndBareReturnAreSkipAsync()
        {
            var kinds = await KindsAsync("""
                public void M(List<string?> list)
                {
                    foreach (var s in list)
                    {
                        if (s == null) continue;
                        if (s.Length == 0) break;
                        if (s == null) return;
                    }
                }
                """).ConfigureAwait(true);
            Assert.Equal("skip,skip,skip", string.Join(",", kinds));
        }

        [Fact]
        public async Task BlockExitIsItsLastStatementsAsync()
        {
            var kinds = await KindsAsync("""
                public bool M(string? s)
                {
                    if (s == null)
                    {
                        Use();
                        return false;
                    }

                    return true;
                }
                """).ConfigureAwait(true);
            Assert.Equal("reject", string.Join(",", kinds));
        }

        [Fact]
        public async Task ElseBranchExitGivesTheKindAsync()
        {
            var kinds = await KindsAsync("""
                public int M(int i)
                {
                    if (i >= 0) { Use(); } else { return 1; }
                    return i;
                }
                """).ConfigureAwait(true);
            Assert.Equal("replace", string.Join(",", kinds));
        }

        [Fact]
        public async Task ClampsAreClampKindAsync()
        {
            var kinds = await KindsAsync("""
                private static int Hi = 5;

                public int M(int i) => Math.Clamp(i, 0, Hi);
                """).ConfigureAwait(true);
            Assert.Equal("clamp", string.Join(",", kinds));
        }

        [Fact]
        public async Task CatchKindsFollowTheExitAsync()
        {
            var kinds = await KindsAsync("""
                public void M()
                {
                    try { Use(); } catch (InvalidOperationException) { }
                }

                public bool N()
                {
                    try { Use(); return true; } catch (InvalidOperationException) { return false; }
                }

                public int O()
                {
                    try { Use(); return 1; } catch (InvalidOperationException) { return 0; }
                }
                """).ConfigureAwait(true);
            Assert.Equal("swallow,reject,replace", string.Join(",", kinds));
        }

        [Fact]
        public async Task GuardCarriesItsPropertiesAndMessageAsync()
        {
            var diagnostics = await GuardDiagnosticsAsync("""
                public int M(int i)
                {
                    if (i < 0) return 0;
                    return i;
                }

                public void N(string? s)
                {
                    if (s == null) throw new InvalidOperationException();
                }
                """).ConfigureAwait(true);

            Assert.Equal(2, diagnostics.Length);
            var replace = diagnostics[0];
            Assert.Equal("Guard:;From:;Not fixed there:;Proof:;Trace:", replace.Properties[DiagnosticProperties.RequiredLines]);
            Assert.Equal("C.M(int)", replace.Properties[DiagnosticProperties.BaselineMember]);
            Assert.Equal(StableHash.OfCondition("i < 0"), replace.Properties[DiagnosticProperties.BaselineConditionHash]);
            Assert.Equal(
                "[silent narrowing] This replace guard needs its explanation: '// UGG override: UGG3103' with Guard:, From:, Not fixed there:, Proof:, Trace:.",
                replace.GetMessage(CultureInfo.InvariantCulture));

            var refuse = diagnostics[1];
            Assert.Equal("Guard:;From:;Not fixed there:;Proof:", refuse.Properties[DiagnosticProperties.RequiredLines]);
            Assert.Equal(
                "[loud narrowing] This refuse guard needs its explanation: '// UGG override: UGG3101' with Guard:, From:, Not fixed there:, Proof:.",
                refuse.GetMessage(CultureInfo.InvariantCulture));
        }

        [Fact]
        public void KindNamesAndTraceNeedsMatchTheSpec()
        {
            Assert.Equal("refuse", GuardKinds.Name(GuardKind.Refuse));
            Assert.Equal("swallow", GuardKinds.Name(GuardKind.Swallow));
            Assert.False(GuardKinds.NeedsTrace(GuardKind.Refuse));
            Assert.False(GuardKinds.NeedsTrace(GuardKind.Reject));
            Assert.True(GuardKinds.NeedsTrace(GuardKind.Replace));
            Assert.True(GuardKinds.NeedsTrace(GuardKind.Clamp));
            Assert.True(GuardKinds.NeedsTrace(GuardKind.Skip));
            Assert.True(GuardKinds.NeedsTrace(GuardKind.Swallow));
        }
    }
}
