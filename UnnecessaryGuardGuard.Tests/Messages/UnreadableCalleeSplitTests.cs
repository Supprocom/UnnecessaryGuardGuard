using System;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Messages
{
    /// <summary>
    /// Overwatch verdict, section 5 row 3: a non-logging API that ships with the SDK keeps the traceless Warning; a call into a library that
    /// does not ship with the SDK, whose body UGG can't read, makes it the "consider" Info (the approved Call text).
    /// </summary>
    public sealed class UnreadableCalleeSplitTests
    {
        private const string Override = " Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: UGG3105' with Why:.";

        private static readonly Lazy<PortableExecutableReference> Vendor = new(() =>
        {
            var options = HarnessOptions.Default with { AssemblyName = "VendorLibrary", OutputKind = OutputKind.DynamicallyLinkedLibrary };
            var compilation = AnalyzerHarness.Compile(options, "namespace Vendor { public static class Store { public static void Note(int value) { } } }");
            using var stream = new MemoryStream();
            Assert.True(compilation.Emit(stream).Success);
            return MetadataReference.CreateFromImage(stream.ToArray());
        });

        private static async Task<string> ReportedAsync(string branchCall, bool vendor)
        {
            string source = $$"""
                using System;
                using System.Collections.Generic;

                public static class Runs
                {
                    public static int RunAll(int? only, List<int> results)
                    {
                        int[] sizes = [16, 64, 1024];
                        int count = 0;
                        foreach (int size in sizes)
                        {
                            if (only is not null && only.Value != size)
                            {
                                {{branchCall}}
                                continue;
                            }

                            results.Add(size * 2);
                            count++;
                        }

                        return count;
                    }
                }
                """;
            var options = vendor ? HarnessOptions.Default with { ExtraReferences = ImmutableArray.Create<MetadataReference>(Vendor.Value) } : HarnessOptions.Default;
            var found = await AnalyzerHarness.RunAsync(options, null, source).ConfigureAwait(false);
            return string.Join("\n", found.Where(d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal)).OrderBy(d => d.Location.SourceSpan.Start).Select(d => d.Severity + " " + d.GetMessage(CultureInfo.InvariantCulture)));
        }

        [Fact]
        public async Task ACallIntoAnSdkApiThatDoesNotLogKeepsTheWarningAsync()
        {
            string actual = await ReportedAsync("GC.KeepAlive(size);", vendor: false).ConfigureAwait(true);
            Assert.StartsWith("Warning [silent narrowing] When this check fails, ", actual, StringComparison.Ordinal);
        }

        [Fact]
        public async Task ACallIntoALibraryThatDoesNotShipWithTheSdkMakesItTheConsiderInfoAsync()
        {
            string actual = await ReportedAsync("Vendor.Store.Note(size);", vendor: true).ConfigureAwait(true);
            Assert.Equal("Info [silent narrowing] UGG can't tell whether this check leaves a record, because the failure goes to Store.Note, which UGG can't see into." + Override, actual);
        }
    }
}
