using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCaseFiles05Tests : CanonicalCaseShard
    {
        public static IEnumerable<TheoryDataRow<string>> Rows => RowsOf(5);

        [Theory]
        [MemberData(nameof(Rows))]
        public Task CaseAsync(string number) => VerifyCaseAsync(number);
    }
}
