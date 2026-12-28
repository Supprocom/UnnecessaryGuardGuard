using System.Collections.Generic;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class ProjectKindTests
    {
        private const string GuardedMembers = """
            public void M(string? s)
            {
                if (s == null) throw new InvalidOperationException();
            }
            """;

        [Fact]
        public Task SourceGeneratorOutputIsNotAnalyzedAsync() =>
            VerifyAsync(GuardedMembers, new HarnessOptions { GeneratedTrees = new List<int> { 0 } });

        [Fact]
        public Task TestProjectIsSkippedAsync() =>
            VerifyAsync(GuardedMembers, new HarnessOptions { IsTestProject = true });

        [Fact]
        public Task AnOverrideInATestProjectCoversNothingAsync() => VerifyAsync(
            """
            public void M1(string? s)
            {
                {|UGG3004:// UGG override: UGG3105|}
                // Why: the argument is checked by the caller.
                if (s == null) throw new InvalidOperationException();
            }

            public void M2(string? s)
            {
                // UGG override: UGG1001
                // Why: the argument is checked by the caller.
                if (s == null) throw new InvalidOperationException();
            }
            """,
            new HarnessOptions { IsTestProject = true });

        [Fact]
        public Task PackableProjectMarkedAsTestProjectIsStillAnalyzedAsync() => VerifyAsync(
            """
            public void M(string? s)
            {
                if (s == null) throw new InvalidOperationException();
            }
            """,
            new HarnessOptions { IsTestProject = true, IsPackable = true });

        [Fact]
        public Task OrdinaryProjectIsAnalyzedAsync() => VerifyAsync(
            """
            public void M(string? s)
            {
                if (s == null) throw new InvalidOperationException();
            }
            """);
    }
}
