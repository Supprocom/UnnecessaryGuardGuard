using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Contracts.ContractTestSupport;

namespace UnnecessaryGuardGuard.Tests.Messages
{
    public sealed class ApprovedContractTests
    {
        private static async Task<string> MessageAsync(string id, string members)
        {
            var found = await AnalyzerHarness.RunAsync(Wrap(members)).ConfigureAwait(true);
            return Assert.Single(found.Where(d => string.Equals(d.Id, id, StringComparison.Ordinal))).GetMessage(CultureInfo.InvariantCulture);
        }

        [Fact]
        public async Task AnArgumentNothingProvesNamesTheContractAndTheValueSource()
        {
            var message = await MessageAsync("UGG6001", """
                static void Take([Finite] float v) { }

                public void A(float x)
                {
                    Take(x);
                }
                """);

            Assert.Equal("The argument for 'v' of 'Take' must meet [Finite], and nothing here proves it. Make the value meet it where it comes from.", message);
        }

        [Fact]
        public async Task AReturnNothingProvesNamesTheContract()
        {
            var message = await MessageAsync("UGG6002", """
                [return: Finite] static float G(float x) { return x; }
                """);

            Assert.Equal("This return of 'G' must meet [Finite], and nothing here proves it.", message);
        }

        [Fact]
        public async Task AWriteNothingProvesNamesTheMember()
        {
            var message = await MessageAsync("UGG6002", """
                [Finite] float _f;

                public void A(float x)
                {
                    _f = x;
                }
                """);

            Assert.Equal("This write into '_f' must meet [Finite], and nothing here proves it.", message);
        }
    }
}
