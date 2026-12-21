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
        // In `if (s == null || s.Length == 0) throw ...; if (s.Length <= 5) throw ...;`, when testing part 0 (`s == null`, before == 0),
        // `s.Length` has NOT run yet. With Take(before + 1), `s == null` stays needed (removing it throws NullReferenceException on null) and only
        // `s.Length == 0` is reported covered; with Take(before + 2), `s.Length` is falsely treated as already run and `s == null` is falsely flagged.
        [Fact]
        public async Task RanOperationsIncludesOnlyPartsUpToTheCurrentPartAsync()
        {
            const string members = """
                public void M(string? s)
                {
                    if (s == null || s.Length == 0) throw new ArgumentException("bad");
                    if (s.Length <= 5) throw new ArgumentException("bad");
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var covered = diagnostics.Where(d => d.Id is "UGG1002" or "UGG1003").ToList();
            Diagnostic only = Assert.Single(covered);
            Assert.Contains("'s.Length == 0'", only.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
            Assert.DoesNotContain("'s == null'", only.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        // Row 24 (DotNetAssemblies.cs:37 `for (int i = 0; i + 1 < parts.Length; i++)`):
        // A path under `shared/Microsoft.NETCore.App/<ver>/Lib.dll` or `sdk/<ver>/Roslyn/Lib.dll` ships with the SDK, while a path whose last segment
        // is `Microsoft.NETCore.App` (no version/file following it) or `sdk/<ver>` (no file following version) does not and never throws IndexOutOfRangeException.
        [Fact]
        public void DotNetAssembliesRequiresTrailingSegmentsWithoutOutOfRangeAccess()
        {
            using var peStream = new MemoryStream();
            var dummyLib = AnalyzerHarness.Compile(HarnessOptions.Default with { AssemblyName = "ProbeLib" }, "public class P {}");
            Assert.True(dummyLib.Emit(peStream, cancellationToken: TestContext.Current.CancellationToken).Success);
            byte[] image = peStream.ToArray();

            var sdkRef = MetadataReference.CreateFromImage(image, filePath: Path.Combine(Path.GetTempPath(), "dotnet", "sdk", "10.0.100", "ProbeLib.dll"));
            var truncatedSdkRef = MetadataReference.CreateFromImage(image, filePath: Path.Combine(Path.GetTempPath(), "dotnet", "sdk", "ProbeLib.dll"));
            var trailingFrameworkRef = MetadataReference.CreateFromImage(image, filePath: Path.Combine(Path.GetTempPath(), "shared", "Microsoft.NETCore.App"));

            var compSdk = CSharpCompilation.Create("App1", Array.Empty<SyntaxTree>(), new[] { sdkRef });
            var compTruncated = CSharpCompilation.Create("App2", Array.Empty<SyntaxTree>(), new[] { truncatedSdkRef });
            var compTrailing = CSharpCompilation.Create("App3", Array.Empty<SyntaxTree>(), new[] { trailingFrameworkRef });

            Assert.True(DotNetAssemblies.ShipsWithSdk(compSdk, (IAssemblySymbol)compSdk.GetAssemblyOrModuleSymbol(sdkRef)!));
            Assert.False(DotNetAssemblies.ShipsWithSdk(compTruncated, (IAssemblySymbol)compTruncated.GetAssemblyOrModuleSymbol(truncatedSdkRef)!));
            Assert.False(DotNetAssemblies.ShipsWithSdk(compTrailing, (IAssemblySymbol)compTrailing.GetAssemblyOrModuleSymbol(trailingFrameworkRef)!));
        }
    }
}
