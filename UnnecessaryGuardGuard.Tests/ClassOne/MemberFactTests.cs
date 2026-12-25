using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>A get-only property of a parameter is as every caller's own check left it, for a method whose every call is in the code.</summary>
    [Trait("Area", "MemberFacts")]
    public sealed class MemberFactTests
    {
        private const string Target = """
            public readonly struct Target
            {
                public Target(string? symbol) { Symbol = symbol; }
                public string? Symbol { get; }
            }
            """;

        [Fact]
        public Task ANullCheckOfAMemberEveryCallerAlreadyMadeIsReportedAsync() => VerifyAsync(Target + """
            private readonly System.Collections.Generic.HashSet<string> _seen = new();
            private void Register(Target target)
            {
                if ({|UGG1001:target.Symbol is null|})
                {
                    return;
                }

                _seen.Add(target.Symbol);
            }
            public void A(Target target) { {|UGG3105:if (target.Symbol is not null)|} { Register(target); } }
            public void B(Target target) { {|UGG3105:if (target.Symbol is null)|} return; Register(target); }
            """);

        [Fact]
        public async Task ANullCheckOfAMemberOneCallerDoesNotMakeIsKeptAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Target + """
            private readonly System.Collections.Generic.HashSet<string> _seen = new();
            private void Register(Target target)
            {
                if (target.Symbol is null)
                {
                    return;
                }

                _seen.Add(target.Symbol);
            }
            public void A(Target target) { if (target.Symbol is not null) { Register(target); } }
            public void B(Target target) { Register(target); }
            """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public async Task ANullCheckOfAMemberInAMethodThatCodeOutsideMayCallIsKeptAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Target + """
            private readonly System.Collections.Generic.HashSet<string> _seen = new();
            public void Register(Target target)
            {
                if (target.Symbol is null)
                {
                    return;
                }

                _seen.Add(target.Symbol);
            }
            public void A(Target target) { if (target.Symbol is not null) { Register(target); } }
            """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public async Task ANullCheckOfAMemberAfterTheCallerReassignedTheArgumentIsKeptAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Target + """
            private readonly System.Collections.Generic.HashSet<string> _seen = new();
            private void Register(Target target)
            {
                if (target.Symbol is null)
                {
                    return;
                }

                _seen.Add(target.Symbol);
            }
            public void A(Target target, Target other) { if (target.Symbol is not null) { target = other; Register(target); } }
            """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }
    }
}
