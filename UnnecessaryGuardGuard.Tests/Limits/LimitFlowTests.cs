using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>Limits across methods (spec 20.4): literals through parameters, and values from limit properties through parameters and copying properties.</summary>
    public sealed class LimitFlowTests
    {
        private const string Settings = """
            public sealed class SearchSettings { public int MaximumOperations { get; set; } = 3; }

            public sealed class SearchOptions { public int MaximumOperations { get; init; } }

            """;

        [Fact]
        public Task LiteralPassedToAPrivateMethodWhoseParameterIsABoundIsFlaggedAtTheCallerAsync() => VerifyAsync("""
            private void Cut(IEnumerable<int> seq, int n)
            {
                var r = seq.Take(n);
            }

            public void Run(IEnumerable<int> seq)
            {
                Cut(seq, {|UGG7001:16|});
            }
            """);

        [Fact]
        public Task OnlyTheCallersLiteralsAreFlaggedAsync() => VerifyAsync("""
            private void Cut(IEnumerable<int> seq, int n)
            {
                var r = seq.Take(n);
            }

            public void Run(IEnumerable<int> seq, List<int> list)
            {
                Cut(seq, {|UGG7001:16|});
                Cut(seq, list.Count);
            }
            """);

        [Fact]
        public Task LiteralFollowsAChainOfParametersAsync() => VerifyAsync("""
            private void Outer(IEnumerable<int> seq, int n)
            {
                Inner(seq, n);
            }

            private void Inner(IEnumerable<int> seq, int n)
            {
                var r = seq.Take(n);
            }

            public void Run(IEnumerable<int> seq)
            {
                Outer(seq, {|UGG7001:16|});
            }
            """);

        [Fact]
        public Task LiteralPassedThroughALocalAndAConstantIsFlaggedAtTheCallerAsync() => VerifyAsync("""
            private const int Large = 4096;

            private void Cut(IEnumerable<int> seq, int n)
            {
                var r = seq.Take(n);
            }

            public void Run(IEnumerable<int> seq)
            {
                var k = {|UGG7001:8|};
                Cut(seq, k);
                Cut(seq, {|UGG7001:Large|});
            }
            """);

        [Fact]
        public Task PublicMethodOfAPackableProjectIsTheCallersChoiceAsync() => VerifyAsync(
            """
            public void Cut(IEnumerable<int> seq, int n)
            {
                var r = seq.Take(n);
            }

            public void Run(IEnumerable<int> seq)
            {
                Cut(seq, 16);
            }
            """,
            new HarnessOptions { IsPackable = true });

        [Fact]
        public Task PublicMethodOfAnApplicationIsCheckedAtItsCallersAsync() => VerifyAsync("""
            public void Cut(IEnumerable<int> seq, int n)
            {
                var r = seq.Take(n);
            }

            public void Run(IEnumerable<int> seq)
            {
                Cut(seq, {|UGG7001:16|});
            }
            """);

        [Fact]
        public Task MethodUsedAsADelegateHasUnknownCallersAsync() => VerifyAsync("""
            private void Cut(IEnumerable<int> seq, int n)
            {
                var r = seq.Take(n);
            }

            public void Run(IEnumerable<int> seq)
            {
                Cut(seq, 16);
                Action<IEnumerable<int>, int> action = Cut;
            }
            """);

        [Fact]
        public Task SettingsCopiedIntoAnOptionsObjectAndPassedAsParametersAreFourRefusalsOfOneLimitAsync() => VerifyAsync(Settings + """
            public void Wire(IDeserializer d, IEnumerable<int> seq)
            {
                var settings = d.Deserialize<SearchSettings>("");
                var options = new SearchOptions { MaximumOperations = settings.MaximumOperations };
                {|UGG3001:Build(options.MaximumOperations)|};
                {|UGG3001:Policy(options.MaximumOperations)|};
                {|UGG3001:Kernel(options.MaximumOperations)|};
                {|UGG3001:Guardrail(options.MaximumOperations)|};
                var r = seq.Take(options.MaximumOperations);
            }

            private void Build(int maximum)
            {
                {|UGG7005:{|UGG3001:if (maximum is < 1 or > 6)|}|} throw new InvalidOperationException();
            }

            private void Policy(int maximum)
            {
                {|UGG7005:{|UGG3001:if (maximum is < 1 or > 6)|}|} throw new InvalidOperationException();
            }

            private void Kernel(int maximum)
            {
                {|UGG7005:{|UGG3001:if (maximum > 8)|}|} throw new InvalidOperationException();
            }

            private void Guardrail(int maximum)
            {
                {|UGG7005:{|UGG3001:if (maximum > 4)|}|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task OptionsWrittenWithALiteralSomewhereAreNotACopyOfTheSettingAsync() => VerifyAsync(Settings + """
            public void Wire(IDeserializer d, IEnumerable<int> seq)
            {
                var settings = d.Deserialize<SearchSettings>("");
                var options = new SearchOptions { MaximumOperations = settings.MaximumOperations };
                var other = new SearchOptions { MaximumOperations = 5 };
                {|UGG3001:Build(options.MaximumOperations)|};
                {|UGG3001:Policy(other.MaximumOperations)|};
                var r = seq.Take(options.MaximumOperations);
            }

            private void Build(int maximum)
            {
                {|UGG3001:if (maximum > 6)|} throw new InvalidOperationException();
            }

            private void Policy(int maximum)
            {
                {|UGG3001:if (maximum > 8)|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task ParameterWithACallerThatPassesADataValueIsNotFromTheSettingAsync() => VerifyAsync(Settings + """
            public void Wire(IDeserializer d, IEnumerable<int> seq, List<int> list)
            {
                var settings = d.Deserialize<SearchSettings>("");
                {|UGG3001:Build(settings.MaximumOperations)|};
                {|UGG3001:Build(list.Count)|};
                {|UGG3001:Policy(settings.MaximumOperations)|};
                var r = seq.Take(settings.MaximumOperations);
            }

            private void Build(int maximum)
            {
                {|UGG3001:if (maximum > 6)|} throw new InvalidOperationException();
            }

            private void Policy(int maximum)
            {
                {|UGG3001:if (maximum > 8)|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task RefusalsOfAParameterOfAPublicMethodInAPackableProjectAreNotCountedAsync() => VerifyAsync(
            Settings + """
            public void Wire(IDeserializer d, IEnumerable<int> seq)
            {
                var settings = d.Deserialize<SearchSettings>("");
                {|UGG3001:Build(settings.MaximumOperations)|};
                {|UGG3001:Policy(settings.MaximumOperations)|};
                var r = seq.Take(settings.MaximumOperations);
            }

            public void Build(int maximum)
            {
                {|UGG3001:if (maximum > 6)|} throw new InvalidOperationException();
            }

            public void Policy(int maximum)
            {
                {|UGG3001:if (maximum > 8)|} throw new InvalidOperationException();
            }
            """,
            new HarnessOptions { IsPackable = true });
    }
}
