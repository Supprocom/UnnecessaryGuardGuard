using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    internal static class TestAssert
    {
        /// <summary>Checks a sequence of strings against the expected ones, in order and ordinally.</summary>
        public static void SameStrings(IEnumerable<string> actual, params string[] expected) =>
            Assert.Equal(expected, actual.ToArray(), StringComparer.Ordinal);

        /// <summary>Checks that two strings differ, ordinally.</summary>
        public static void Different(string left, string right) =>
            Assert.False(string.Equals(left, right, StringComparison.Ordinal), "expected different strings, both were: " + left);

        /// <summary>The lines as a list, for tests that pass a sequence of strings.</summary>
        public static List<string> Lines(params string[] lines) => new(lines);
    }
}
