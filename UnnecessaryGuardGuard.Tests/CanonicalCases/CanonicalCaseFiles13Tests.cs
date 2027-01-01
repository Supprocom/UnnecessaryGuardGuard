using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCaseFiles13Tests : CanonicalCaseShard
    {
        public static IEnumerable<TheoryDataRow<string>> Rows => RowsOf(13);

        [Theory]
        [MemberData(nameof(Rows))]
        public Task CaseAsync(string number) => VerifyCaseAsync(number);
    }
}
