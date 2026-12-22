using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// Pinning tests for the batch-1 OWED offset and override sites (Overwatch verdicts rows 1, 2, 5, 21, 24, 29):
    /// each test breaks when its corresponding single offset or override site is mutated.
    /// </summary>
    public sealed class OffsetAndOverrideProofTests
    {
        private static int LineOf(string source, string text) => source.Substring(0, source.IndexOf(text, StringComparison.Ordinal)).Count(c => c == '\n') + 1;

        // Row 1 (ArmAnalysis.cs:229 Skip(index + 1).Take(scope.Index - index - 1)):
        // A single non-straight-line statement between the local's definition and the guard prevents UGG1003; if Skip(index + 1) becomes Skip(index + 2),
        // that statement is skipped and UGG1003 falsely fires. A single straight-line statement between them still allows UGG1003.
        [Fact]
        public async Task ArmAnalysisChecksTheExactStatementsBetweenDefinitionAndGuardAsync()
        {
            const string blockedByBranchBetween = """
                public void M(bool pick, bool log)
                {
                    string? s = pick ? "ok" : null;
                    if (log) Console.WriteLine("branch");
                    if (s is null) throw new InvalidOperationException();
                }
                """;
            var blocked = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(blockedByBranchBetween)).ConfigureAwait(true);
            Assert.DoesNotContain(blocked, d => string.Equals(d.Id, "UGG1003", StringComparison.Ordinal));

            const string allowedAcrossStraightLine = """
                public void M(bool pick)
                {
                    string? s = pick ? "ok" : null;
                    int marker = 1;
                    if (s is null) throw new InvalidOperationException();
                    if (marker == 0) Console.WriteLine();
                }
                """;
            var allowed = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(allowedAcrossStraightLine)).ConfigureAwait(true);
            Assert.Single(allowed, d => string.Equals(d.Id, "UGG1003", StringComparison.Ordinal));
        }

        // Row 2 (GuardProof.cs:364 scope.Parts.Take(before + 1)):
        // In `if (s == null || s.Length == 0 || s == null) throw ...;`, when testing part 0 (`s == null`, before == 0),
        // `s.Length` (part 1) has NOT run yet, so part 0 is needed to prevent NullReferenceException in part 1 and only part 2 (`s == null`) is covered.
        // With Take(before + 2), `s.Length` is falsely treated as already evaluated and part 0 is falsely reported as covered too.
        [Fact]
        public async Task RanOperationsIncludesOnlyPartsUpToTheCurrentPartAsync()
        {
            const string members = """
                public void M(string? s)
                {
                    if (s == null || s.Length == 0 || s == null) throw new ArgumentException("bad");
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var covered = diagnostics.Where(d => d.Id is "UGG1002" or "UGG1003").ToList();
            Diagnostic only = Assert.Single(covered);
            int part2Start = Wrap(members).LastIndexOf("s == null", StringComparison.Ordinal);
            Assert.Equal(part2Start, only.Location.SourceSpan.Start);
        }

        // Row 5 (ProvenLoss.cs:30 `block.Operations.Length == 1 && OnlyLeaves(block.Operations[0])`):
        // A single-statement catch handler `{ return; }` in a void method is a proven leaf swallow (UGG3106 Warning).
        [Fact]
        public async Task SingleStatementCatchBlockIsProvenLeafSwallowAsync()
        {
            const string source = """
                using System;
                public static class C
                {
                    public static void RunOrIgnore(Action action)
                    {
                        try
                        {
                            action();
                        }
                        catch (InvalidOperationException)
                        {
                            return;
                        }
                    }
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => string.Equals(d.Id, "UGG3106", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning);
        }

        // Row 24 fresh-local (KeyUnionModel.cs:422 `declarations == 1`):
        // Mutating a fresh local dictionary created by `new()` inside the method does not invalidate the element maps.
        [Fact]
        public async Task MutatingAFreshLocalDictionaryStillAllowsKeyUnionProofAsync()
        {
            const string source = """
                using System;
                using System.Collections.Generic;
                using System.Linq;
                public sealed class Item { public int V; }
                public sealed class Box { public Dictionary<string, Item> Map { get; } = new(); }
                public static class C
                {
                    public static int M(IReadOnlyList<Box> boxes)
                    {
                        HashSet<string> Union<T>(Func<Box, Dictionary<string, T>> sel)
                        {
                            HashSet<string> set = new();
                            foreach (Box b in boxes) { set.UnionWith(sel(b).Keys); }
                            return set;
                        }
                        Dictionary<string, Item> scratch = new();
                        scratch.Remove("a");
                        int total = 0;
                        foreach (string k in Union(static b => b.Map))
                        {
                            Item[] found = Enumerable.ToArray(Enumerable.OfType<Item>(Enumerable.Select(boxes, b => b.Map.TryGetValue(k, out Item? v) ? v : null)));
                            if (found.Length == 0) { continue; }
                            total += found[0].V;
                        }
                        return total;
                    }
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            int guardLine = LineOf(source, "if (found.Length == 0)");
            Assert.Contains(diagnostics, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal) && d.Location.GetLineSpan().StartLinePosition.Line + 1 == guardLine);
        }

        // Row 24 (DotNetAssemblies.cs:37 `for (int i = 0; i + 1 < parts.Length; i++)`):
        // A path ending in `shared/Microsoft.NETCore.App/ProbeLib.dll` has its framework directory at index `parts.Length - 2`,
        // which requires `i + 1 < parts.Length` (breaks under `i + 2 < parts.Length`), while `shared/Microsoft.NETCore.App` (trailing) is false.
        [Fact]
        public void DotNetAssembliesRequiresTrailingSegmentsWithoutOutOfRangeAccess()
        {
            using var peStream = new MemoryStream();
            var dummyLib = AnalyzerHarness.Compile(HarnessOptions.Default with { AssemblyName = "ProbeLib" }, "public class P {}");
            Assert.True(dummyLib.Emit(peStream, cancellationToken: TestContext.Current.CancellationToken).Success);
            byte[] image = peStream.ToArray();

            var directSharedRef = MetadataReference.CreateFromImage(image, filePath: Path.Combine(Path.GetTempPath(), "shared", "Microsoft.NETCore.App", "ProbeLib.dll"));
            var truncatedSdkRef = MetadataReference.CreateFromImage(image, filePath: Path.Combine(Path.GetTempPath(), "dotnet", "sdk", "ProbeLib.dll"));
            var trailingFrameworkRef = MetadataReference.CreateFromImage(image, filePath: Path.Combine(Path.GetTempPath(), "shared", "Microsoft.NETCore.App"));

            var compShared = CSharpCompilation.Create("App1", Array.Empty<SyntaxTree>(), new[] { directSharedRef });
            var compTruncated = CSharpCompilation.Create("App2", Array.Empty<SyntaxTree>(), new[] { truncatedSdkRef });
            var compTrailing = CSharpCompilation.Create("App3", Array.Empty<SyntaxTree>(), new[] { trailingFrameworkRef });

            Assert.True(DotNetAssemblies.ShipsWithSdk(compShared, (IAssemblySymbol)compShared.GetAssemblyOrModuleSymbol(directSharedRef)!));
            Assert.False(DotNetAssemblies.ShipsWithSdk(compTruncated, (IAssemblySymbol)compTruncated.GetAssemblyOrModuleSymbol(truncatedSdkRef)!));
            Assert.False(DotNetAssemblies.ShipsWithSdk(compTrailing, (IAssemblySymbol)compTrailing.GetAssemblyOrModuleSymbol(trailingFrameworkRef)!));
        }

        // Row 24 sequence-slice (ExitModels.cs:64 `argumentCount == 1`):
        // `_seq = _seq.Slice(count)` (1-argument ReadOnlySequence<T>.Slice(long)) is a self-slice no-op when `count == 0`, so `if (count == 0) return;` is exit-equivalent.
        [Fact]
        public async Task SingleArgumentReadOnlySequenceSliceFromZeroIsSelfSliceNoOpAsync()
        {
            const string source = """
                using System.Buffers;
                public sealed class ReaderBox
                {
                    private ReadOnlySequence<byte> _seq;
                    public void Advance(long count)
                    {
                        if (count == 0)
                        {
                            return;
                        }
                        _seq = _seq.Slice(count);
                    }
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            int guardLine = LineOf(source, "if (count == 0)");
            Assert.Contains(diagnostics, d => d.Id is "UGG1001" or "UGG1002" && d.Location.GetLineSpan().StartLinePosition.Line + 1 == guardLine);
        }

        // Row 29 ToLong & IsZero (ProvenLoss.cs:531, 542):
        // ToLong drives IsClampInsideAcceptedRange (UGG3104 Warning on Math.Min(n, 50) after 0..100 check);
        // IsZero distinguishes Math.Max(Value, 0) (sign split: Info, not Warning) from Math.Max(Value, 5) (data clamp: Warning).
        [Fact]
        public async Task ProvenLossToLongAndIsZeroDistinguishClampInsideAcceptedRangeAndZeroFloorAsync()
        {
            const string source = """
                using System;
                public sealed class C
                {
                    public int Value;
                    public static int ClampAccepted(int n)
                    {
                        if (n < 0 || n > 100)
                        {
                            throw new ArgumentOutOfRangeException(nameof(n));
                        }
                        return Math.Min(n, 50);
                    }
                    public int ZeroFloor() => Math.Max(Value, 0);
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => string.Equals(d.Id, "UGG3104", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning && d.Location.GetLineSpan().StartLinePosition.Line == 10);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "UGG3104", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning && d.Location.GetLineSpan().StartLinePosition.Line == 12);
        }
    }
}
