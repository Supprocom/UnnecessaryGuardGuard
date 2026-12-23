using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch35Tests
    {
        private const string Source1558 =
            """"
            using System;
            using System.IO;
            namespace CanonicalCase_1558
            {
                // BEGIN_CITED
                public static class Writer
                {
                    public static void Write(string path, string text)
                    {
                        string? refused = null;
                        Visit(path, link => refused ??= link);
                        if (refused is not null)   // <- MUST-NOT-FIRE here
                            throw new InvalidOperationException(refused);
                        File.WriteAllText(path, text);
                    }

                    private static void Visit(string path, Action<string> onLink)
                    {
                        if (new FileInfo(path).LinkTarget is { } target)
                            onLink(target);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1558")]
        public Task CC1558Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1558",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1558);

        private const string Source1559 =
            """"
            using System;
            using System.Linq;
            namespace CanonicalCase_1559
            {
                internal static class Clusters
                {
                    // BEGIN_CITED
                    public static int[] Merge(int[] labelsNow, int[] rerun, int[] innerLabels, int bestClusters)
                    {
                        var merged = (int[])labelsNow.Clone();   // <- MUST-NOT-FIRE here
                        for (var position = 0; position < rerun.Length; position++)
                            merged[rerun[position]] = bestClusters + innerLabels[position];
                        return merged;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1559")]
        public Task CC1559Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1559",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1559);
    }
}
