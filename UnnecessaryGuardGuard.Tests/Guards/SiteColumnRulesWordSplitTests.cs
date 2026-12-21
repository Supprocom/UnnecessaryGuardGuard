using System.Collections.Generic;
using UnnecessaryGuardGuard.Guards;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// The word split reads the character just before and just after the one at index (IsWordStart: `name[index - 1]`, `name[index + 1]`).
    /// A capital after a lower-case letter starts a word, and so does a capital that ends a run of capitals before a lower-case one.
    /// These cases break when either distance is 2 instead of 1 (the evidence for the UGG7001 override on IsWordStart).
    /// </summary>
    public sealed class SiteColumnRulesWordSplitTests
    {
        [Theory]
        [InlineData("ILogger", "I|Logger")]
        [InlineData("FooBar", "Foo|Bar")]
        [InlineData("aBc", "a|Bc")]
        [InlineData("HTTPServer", "HTTP|Server")]
        public void ACapitalStartsAWordAfterALowerCaseLetterOrBeforeOne(string name, string expected) =>
            Assert.Equal(expected, string.Join("|", (IEnumerable<string>)SiteColumnRules.WordsOf(name)));
    }
}
