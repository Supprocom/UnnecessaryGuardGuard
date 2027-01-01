using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCaseFiles00Tests : CanonicalCaseShard
    {
        public static IEnumerable<TheoryDataRow<string>> Rows => RowsOf(0);

        [Theory]
        [MemberData(nameof(Rows))]
        public Task CaseAsync(string number) => VerifyCaseAsync(number);
    }
}
