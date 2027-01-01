using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// The runner of the case files. xUnit runs classes at the same time and the cases of one class one after the other, so the cases
    /// are spread over one class for each remainder of their number.
    /// </summary>
    public abstract class CanonicalCaseShard
    {
        private readonly CanonicalCaseFolder _folder = CanonicalCaseFolder.Output;

        protected static IEnumerable<TheoryDataRow<string>> RowsOf(int remainder) => CanonicalCaseFolder.Output.Rows(remainder);

        protected Task VerifyCaseAsync(string number) => _folder.VerifyAsync(number);
    }
}
