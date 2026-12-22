using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Typing
{
    public sealed class TracedCheckedReadTests
    {
        private static async Task<Diagnostic[]> UntypedReadsAsync(string body)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), TypingSources.Preamble + body).ConfigureAwait(true);
            return all.Where(d => string.Equals(d.Id, "UGG4002", StringComparison.Ordinal)).ToArray();
        }

        [Fact]
        public async Task NullTestInAnOrConditionWhoseTrueSideThrowsIsTracedAsync()
        {
            var found = await UntypedReadsAsync("""
                class Reader
                {
                    static void Take(object? payload, byte kind)
                    {
                        if (payload is null || kind == 0)
                        {
                            throw new InvalidOperationException("missing");
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.Empty(found);
        }

        [Fact]
        public async Task NullTestInAnOrConditionWhoseTrueSideIsSilentStillReportsAsync()
        {
            var found = await UntypedReadsAsync("""
                class Reader
                {
                    static int Take(object? payload, byte kind)
                    {
                        if (payload is null || kind == 0)
                        {
                            return 0;
                        }

                        return 1;
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

        [Fact]
        public async Task AsReadWhoseNullSideThrowsIsTracedAsync()
        {
            var found = await UntypedReadsAsync("""
                class Reader
                {
                    static string Take(object payload) =>
                        payload as string ?? throw new InvalidOperationException("not text");
                }
                """).ConfigureAwait(true);

            Assert.Empty(found);
        }

        [Fact]
        public async Task AsReadWhoseNullSideIsSilentStillReportsAsync()
        {
            var found = await UntypedReadsAsync("""
                class Reader
                {
                    static string Take(object payload) => payload as string ?? "";
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

        [Fact]
        public async Task ReadWhoseFailingSideCallsAHelperStillReportsAsync()
        {
            var found = await UntypedReadsAsync("""
                class Reader
                {
                    static void Fail()
                    {
                        throw new InvalidOperationException("no");
                    }

                    static string Take(object payload, bool ok)
                    {
                        if (ok && payload is string text)
                        {
                            return text;
                        }

                        Fail();
                        return "";
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

        [Fact]
        public async Task ReadWhoseFailingSideThrowsOnlyUnderAConditionStillReportsAsync()
        {
            var found = await UntypedReadsAsync("""
                class Reader
                {
                    static string Take(object payload, bool ok)
                    {
                        if (ok && payload is string text)
                        {
                            return text;
                        }

                        if (ok)
                        {
                            throw new InvalidOperationException("no");
                        }

                        return "";
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(found);
        }

        [Fact]
        public async Task ReadWhoseFailingSideCallsAHelperThrowingOnSomePathsIsInfoAsync()
        {
            var found = await UntypedReadsAsync("""
                class Reader
                {
                    static void Note(bool ok) { if (!ok) { throw new InvalidOperationException("no"); } }

                    static string Take(object payload, bool ok)
                    {
                        if (ok && payload is string text)
                        {
                            return text;
                        }

                        Note(ok);
                        return "";
                    }
                }
                """).ConfigureAwait(true);

            var read = Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Info, read.Severity);
        }

        [Fact]
        public async Task ReadWhoseFailingSideCallsAHelperThatNeverThrowsIsAWarningAsync()
        {
            var found = await UntypedReadsAsync("""
                class Reader
                {
                    static void Note(bool ok) { _ = ok; }

                    static string Take(object payload, bool ok)
                    {
                        if (ok && payload is string text)
                        {
                            return text;
                        }

                        Note(ok);
                        return "";
                    }
                }
                """).ConfigureAwait(true);

            var read = Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Warning, read.Severity);
        }
    }
}
