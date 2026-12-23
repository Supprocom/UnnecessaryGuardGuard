using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>
    /// A netstandard2.0 build resolves .NET from the NETStandard.Library package: every rule answers there as it does on the
    /// framework the tests run on. One source per rule that answered differently on 0.1.0.
    /// </summary>
    public sealed class NetStandardReferenceTests
    {
        private const string Source1001 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1589
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static int Run() => Mark(new Dictionary<string, int>());

                    private static int Mark(Dictionary<string, int> seen)
                    {
                        if (seen.Count != 0)
                            return 0;
                        seen["first"] = 1;
                        if (seen.Count > 0)   // <- MUST-NOT-FIRE here
                            return 1;
                        return 2;
                    }
                }
                // END_CITED
            }
            """";

        private const string Source2001 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Runtime.CompilerServices;
            using System.Threading.Tasks;
            namespace CanonicalCase_0353
            {
                internal sealed class Name1 { }
                internal readonly struct TaskWrap
                {
                    private readonly Task<int> _t;
                    public TaskWrap(Task<int> t) => _t = t;
                    public ConfiguredTaskAwaitable<int> Name3(bool continueOnCapturedContext) => _t.ConfigureAwait(continueOnCapturedContext);
                }
                internal static class Holder
                {
                    private static TaskWrap Name2(Name1 a, int b, int c) => new(Task.FromResult(b + c));
                    internal static async Task<int> RunAsync(IEnumerable<int> value2, IEnumerable<Name1> value4, int value6)
                    {
                        int value5 = 0;
            // BEGIN_CITED
            foreach (int value1 in value2)
            {
                foreach (Name1 value3 in value4)
                {
                    value5 = await Name2(value3, value1, Math.Min(value6, 200)).Name3(false);   // <- MUST-FIRE here
                }
            }
            // END_CITED
                        return value5;
                    }
                }
            }
            """";

        private const string Source3002 =
            """"
            using System;
            namespace CanonicalCase_0394
            {
                internal sealed class OpEntry { public string Name5 = string.Empty; }
                internal sealed class Catalog3 { public OpEntry[] Name4 = []; }
                internal static class Name2 { public static readonly Catalog3 Name3 = new(); }
                internal static class Holder
                {
            // BEGIN_CITED
            private static void Name1(string value1)
            {
                foreach (var value2 in Name2.Name3.Name4)
                {
                    if (string.Equals(value2.Name5, value1, StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                        return;
                }
                throw new ArgumentException($"…1", nameof(value1));
            }
            // END_CITED
                }
            }
            """";

        private const string Source3102 =
            """"
            using System;
            namespace CanonicalCase_1734
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static bool First(System.Collections.BitArray bits)
                    {
                        if (bits.Count == 0)
                            return false;
                        bits.Length = 0;
                        if (bits.Count == 0)   // <- MUST-NOT-FIRE here
                            return false;
                        return bits[0];
                    }
                }
                // END_CITED
            }
            """";

        private const string Source3103 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0439
            {
                public static class Holder
                {
            // BEGIN_CITED
            public static IReadOnlyList<string> Name1 { get; } = Array.AsReadOnly(
            [
                "…",
                "…",
                "…"
            ]);
            // END_CITED
            // BEGIN_CITED
            public static IReadOnlyList<string> Name2(IReadOnlyList<string>? value1) => value1 ?? Name1;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source3104 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_0316
            {
                public sealed class EntryItem { public int Group; public string[] Parts = []; }
                public sealed class JoinSettings { public int JoinParts { get; set; } }
                public static class Holder
                {
                    public static List<EntryItem> Run(List<EntryItem>[][] buckets, EntryItem entry, JoinSettings settings)
                    {
            // BEGIN_CITED
            var list = buckets[entry.Group][Math.Min(entry.Parts.Length, settings.JoinParts) - 1];   // <- MUST-FIRE here
            // END_CITED
                        return list;
                    }

                    // The join: one part is added to an entry taken from a list that has no part-count bound (the associated formulas), so the joined entry can have
                    // more parts than JoinParts. It is then filed with Run: the clamp puts a 3-part entry (JoinParts 2) in the 2-part bucket; without it the index is 2.
                    public static EntryItem Join(EntryItem fromUnboundedList, string partner) =>
                        new EntryItem { Group = fromUnboundedList.Group, Parts = [.. fromUnboundedList.Parts, partner] };

                    public static void JoinAndFile(List<EntryItem>[][] buckets, List<EntryItem> unbounded, string partner, JoinSettings settings)
                    {
                        foreach (var chosen in unbounded.ToArray())
                        {
                            var joined = Join(chosen, partner);
                            Run(buckets, joined, settings).Add(joined);
                        }
                    }
                }
            }
            """";

        private const string Source3105 =
            """"
            using System.Collections.Generic;
            using System.Threading;
            namespace CanonicalCase_0322
            {
                internal sealed class Holder
                {
                    private readonly HashSet<ulong> seen = [];
                    private int saturated;
                    private long distinct;
            // BEGIN_CITED
            internal const int MaximumKeys = 8_000_000;
            // END_CITED
            // BEGIN_CITED
            private bool Note((ulong First, ulong Second) formula, ulong position)
            {
                unchecked
                {
                    var key = (formula.First ^ (formula.Second * 0x9E3779B97F4A7C15UL)) + (position * 0xC2B2AE3D27D4EB4FUL);
                    if (seen.Count >= MaximumKeys)   // <- MUST-FIRE here
                    {
                        Interlocked.Exchange(ref saturated, 1);
                        return !seen.Contains(key);
                    }
                    if (!seen.Add(key))
                        return false;
                    Interlocked.Increment(ref distinct);
                    return true;
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source3106 =
            """"
            using System;

            namespace CanonicalCase_1512
            {
                public static class Holder
                {
            // BEGIN_CITED
                    public static int Doubled(int a, int b)
                    {
                        int v;
                        try
                        {
                            v = checked(a * 2);
                        }
                        catch (OverflowException)   // <- MUST-FIRE here
                        {
                            v = b;
                        }

                        return v;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source7001 =
            """"
            using System.Collections.Concurrent;

            namespace CanonicalCase_1396
            {
                internal static class Name1
                {
            // BEGIN_CITED
                    internal static bool Name2(BlockingCollection<int> value1, out int value2)
                    {
                        return value1.TryTake(out value2, 0);   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source7002 =
            """"
            using System.Threading.Tasks;
            namespace CanonicalCase_0109
            {
                public sealed class Name2 { }
                internal sealed class Box { public Name2 Name4 = new(); }
                public sealed class Name0
                {
                    private readonly ParallelOptions value2;
                    private static readonly Box value3 = new();
            // BEGIN_CITED
            public Name0(int value1 = -1)
            {
            // END_CITED
            // BEGIN_CITED
                Name1 = value1;
                value2 = new ParallelOptions { MaxDegreeOfParallelism = value1 };   // <- MUST-NOT-FIRE here
            }
            public static Name2 Name3 => value3.Name4;
            public int Name1 { get; }
            // END_CITED
                }
            }
            """";

        [Theory]
        [InlineData("UGG1001", Source1001)]
        [InlineData("UGG2001", Source2001)]
        [InlineData("UGG3002", Source3002)]
        [InlineData("UGG3102", Source3102)]
        [InlineData("UGG3103", Source3103)]
        [InlineData("UGG3104", Source3104)]
        [InlineData("UGG3105", Source3105)]
        [InlineData("UGG3106", Source3106)]
        [InlineData("UGG7001", Source7001)]
        [InlineData("UGG7002", Source7002)]
        public async Task ARuleAnswersTheSameOnNetStandardAsync(string rule, string source)
        {
            var current = await FindingsAsync(HarnessOptions.Default, source).ConfigureAwait(true);
            var standard = await FindingsAsync(HarnessOptions.Default with { FrameworkReferences = NetStandard() }, source).ConfigureAwait(true);

            Assert.True(current.SequenceEqual(standard, StringComparer.Ordinal), rule + ": on this framework " + string.Join(", ", current) + "; on netstandard2.0 " + string.Join(", ", standard));
        }

        [Theory]
        [InlineData(true, "netstandard.library/2.0.3/build/netstandard2.0/ref")]
        [InlineData(true, "packs/NETStandard.Library.Ref/2.1.0/ref/netstandard2.1")]
        [InlineData(false, "netstandard.library.netframework/2.0.1/build/netstandard2.0/ref")]
        [InlineData(false, "netstandard.library/2.0.3/lib/netstandard2.0")]
        [InlineData(false, "someone.netstandard.library/1.0.0/build/netstandard2.0/ref")]
        [InlineData(false, "netstandard.library/1.0.0/lib/netstandard2.0/ref")]
        public void DotNetStandardIsKnownByWhereItWasResolvedFrom(bool shipped, string folder)
        {
            using var image = new MemoryStream();
            Assert.True(AnalyzerHarness.Compile(HarnessOptions.Default with { AssemblyName = "netstandard" }, "public class Item { }").Emit(image, cancellationToken: TestContext.Current.CancellationToken).Success);
            var reference = MetadataReference.CreateFromImage(image.ToArray(), filePath: Path.Combine(Path.GetTempPath(), folder, "netstandard.dll"));
            var user = AnalyzerHarness.Compile(HarnessOptions.Default with { ExtraReferences = new[] { reference } }, "class C { }");

            Assert.Equal(shipped, DotNetAssemblies.ShipsWithSdk(user, user.GetAssemblyOrModuleSymbol(reference) as IAssemblySymbol));
        }

        private static async Task<List<string>> FindingsAsync(HarnessOptions options, string source)
        {
            var compilation = AnalyzerHarness.Compile(options, source);
            Assert.DoesNotContain(compilation.GetDiagnostics(TestContext.Current.CancellationToken), one => one.Severity == DiagnosticSeverity.Error);
            var found = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(false);
            return found.Where(one => !string.Equals(one.Id, DiagnosticIds.Summary, StringComparison.Ordinal))
                .Select(one => one.Id + " " + one.Severity + " line " + one.Location.GetLineSpan().StartLinePosition.Line)
                .Order(StringComparer.Ordinal)
                .ToList();
        }

        // The analyzer project targets netstandard2.0, so its build has restored the package.
        private static MetadataReference[] NetStandard()
        {
            var packages = Environment.GetEnvironmentVariable("NUGET_PACKAGES")
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages");
            var folder = Path.Combine(packages, "netstandard.library", "2.0.3", "build", "netstandard2.0", "ref");
            return Directory.GetFiles(folder, "*.dll").Select(path => (MetadataReference)MetadataReference.CreateFromFile(path)).ToArray();
        }
    }
}
