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

            internal sealed class SearchOptions { public int MaximumOperations { get; init; } }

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
        public Task LiteralPassedThroughALocalIsFlaggedAtTheCallerAndAConstantAtItsDefinitionAsync() => VerifyAsync("""
            private const int {|UGG7001:Large|} = 4096;

            private void Cut(IEnumerable<int> seq, int n)
            {
                var r = seq.Take(n);
            }

            public void Run(IEnumerable<int> seq)
            {
                var k = {|UGG7001:8|};
                Cut(seq, k);
                Cut(seq, Large);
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
        public Task PublicMethodOfAnApplicationIsOpenWhileInternalIsCheckedAtItsCallersAsync() => VerifyAsync("""
            public void PublicCut(IEnumerable<int> seq, int n)
            {
                var r = seq.Take(n);
            }

            internal void Cut(IEnumerable<int> seq, int n)
            {
                var r = seq.Take(n);
            }

            public void Run(IEnumerable<int> seq)
            {
                PublicCut(seq, 16);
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
        public Task SettingsCopiedIntoAnOptionsObjectAndRefusedByThrowingOnlyInformAtTheRefusedNumbersAsync() => VerifyAsync(Settings + """
            public void Wire(IDeserializer d, IEnumerable<int> seq)
            {
                var settings = d.Deserialize<SearchSettings>("");
                var options = new SearchOptions { MaximumOperations = settings.MaximumOperations };
                Build(options.MaximumOperations);
                Policy(options.MaximumOperations);
                Kernel(options.MaximumOperations);
                Guardrail(options.MaximumOperations);
                var r = seq.Take(options.MaximumOperations);
            }

            private void Build(int maximum)
            {
                if (maximum is < {|UGG7006:1|} or > {|UGG7006:6|}) throw new InvalidOperationException();
            }

            private void Policy(int maximum)
            {
                if (maximum is < {|UGG7006:1|} or > {|UGG7006:6|}) throw new InvalidOperationException();
            }

            private void Kernel(int maximum)
            {
                if (maximum > {|UGG7006:8|}) throw new InvalidOperationException();
            }

            private void Guardrail(int maximum)
            {
                if (maximum > {|UGG7006:4|}) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task OptionsWrittenWithALiteralSomewhereAreNotACopyOfTheSettingAsync() => VerifyAsync(Settings + """
            public void Wire(IDeserializer d, IEnumerable<int> seq)
            {
                var settings = d.Deserialize<SearchSettings>("");
                var options = new SearchOptions { MaximumOperations = settings.MaximumOperations };
                var other = new SearchOptions { MaximumOperations = 5 };
                Build(options.MaximumOperations);
                Policy(other.MaximumOperations);
                var r = seq.Take(options.MaximumOperations);
            }

            private void Build(int maximum)
            {
                if (maximum > {|UGG7006:6|}) throw new InvalidOperationException();
            }

            private void Policy(int maximum)
            {
                if (maximum > {|UGG7006:8|}) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task ParameterWithACallerThatPassesADataValueIsNotFromTheSettingAsync() => VerifyAsync(Settings + """
            public void Wire(IDeserializer d, IEnumerable<int> seq, List<int> list)
            {
                var settings = d.Deserialize<SearchSettings>("");
                {|UGG1004:Build(settings.MaximumOperations)|};
                Build(list.Count);
                {|UGG1004:Policy(settings.MaximumOperations)|};
                var r = seq.Take(settings.MaximumOperations);
            }

            private void Build(int maximum)
            {
                if (maximum > {|UGG7006:6|}) throw new InvalidOperationException();
            }

            private void Policy(int maximum)
            {
                if (maximum > {|UGG7006:8|}) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task RefusalsOfAParameterOfAPublicMethodInAPackableProjectAreNotCountedAsync() => VerifyAsync(
            Settings + """
            public void Wire(IDeserializer d, IEnumerable<int> seq)
            {
                var settings = d.Deserialize<SearchSettings>("");
                Build(settings.MaximumOperations);
                Policy(settings.MaximumOperations);
                var r = seq.Take(settings.MaximumOperations);
            }

            public void Build(int maximum)
            {
                if (maximum > {|UGG7006:6|}) throw new InvalidOperationException();
            }

            public void Policy(int maximum)
            {
                if (maximum > {|UGG7006:8|}) throw new InvalidOperationException();
            }
            """,
            new HarnessOptions { IsPackable = true });
    }
}
