using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CrossMethod
{
    /// <summary>A symbol of a referenced project is no more declared here than one of its dll: the findings are the same.</summary>
    public sealed class DeclaredHereTests
    {
        [Fact]
        public async Task AReferencedConstantIsNamedTheSameForBothReferencesAsync()
        {
            var findings = await FindingsOfBothAsync(
                "namespace Lib { public static class Bounds { public const int Max = 10; } }",
                """
                using System;
                using Lib;

                namespace App
                {
                    public static class C
                    {
                        public static void M()
                        {
                            var n = 4;
                            if (n > Bounds.Max) throw new InvalidOperationException();
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(findings);
        }

        [Fact]
        public async Task AReferencedRecordsPropertyIsTestedTheSameForBothReferencesAsync()
        {
            var findings = await FindingsOfBothAsync(
                "namespace Lib { public sealed record Cap(int Limit); }",
                """
                using System;
                using Lib;

                namespace UnnecessaryGuardGuard
                {
                    internal sealed class GuardBoundaryAttribute : Attribute { }
                }

                namespace App
                {
                    public sealed record Own(int Limit);

                    public static class C
                    {
                        [UnnecessaryGuardGuard.GuardBoundary]
                        public static Cap Make() => new Cap(3);

                        [UnnecessaryGuardGuard.GuardBoundary]
                        public static Own MakeOwn() => new Own(3);

                        public static void Referenced(Cap r)
                        {
                            if (r.Limit > 100) throw new InvalidOperationException();
                        }

                        public static void Declared(Own o)
                        {
                            if (o.Limit > 100) throw new InvalidOperationException();
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.Single(findings, line => line.StartsWith("UGG2003", StringComparison.Ordinal));
        }

        [Fact]
        public async Task AReferencedWriterIsFollowedTheSameForBothReferencesAsync()
        {
            var findings = await FindingsOfBothAsync(
                """
                [assembly: System.Runtime.CompilerServices.InternalsVisibleTo("TestAssembly")]

                namespace Lib
                {
                    internal static class Log
                    {
                        public static System.IO.TextWriter Writer { get; } = System.Console.Out;
                    }
                }
                """,
                """
                using Lib;

                namespace App
                {
                    public static class C
                    {
                        private static void Use() { }

                        public static void Run(int x)
                        {
                            if (x < 0) { Log.Writer.WriteLine(x); return; }
                            Use();
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.Contains(findings, line => line.StartsWith("UGG3105", StringComparison.Ordinal));
        }

        [Fact]
        public async Task InheritedReferencedDocumentationCountsTheSameForBothReferencesAsync()
        {
            var findings = await FindingsOfBothAsync(
                "namespace Lib { public interface IKeys { System.Collections.Generic.List<string> Of(System.Collections.Generic.IEnumerable<string> lines); } }",
                """
                using System;
                using System.Collections.Generic;
                using Lib;

                namespace App
                {
                    public sealed class Keys : IKeys
                    {
                        /// <inheritdoc/>
                        public List<string> Of(IEnumerable<string> lines)
                        {
                            var keys = new List<string>();
                            foreach (var line in lines) { if (!line.StartsWith("key:", StringComparison.Ordinal)) continue; keys.Add(line.Substring(4)); }
                            return keys;
                        }

                        public List<string> Undocumented(IEnumerable<string> lines)
                        {
                            var keys = new List<string>();
                            foreach (var line in lines) { if (!line.StartsWith("key:", StringComparison.Ordinal)) continue; keys.Add(line.Substring(4)); }
                            return keys;
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.Single(findings, line => line.StartsWith("UGG3105", StringComparison.Ordinal));
        }

        [Fact]
        public async Task AReferencedGetOnlyPropertyInACheckReadsTheSameForBothReferencesAsync()
        {
            var findings = await FindingsOfBothAsync(
                "namespace Lib { public sealed class Settings { public int Limit { get; } = 3; } }",
                """
                using System;
                using Lib;

                namespace App
                {
                    public sealed class Own { public int Limit { get; } = 3; }

                    public static class C
                    {
                        public static void Referenced(Settings s, Action step)
                        {
                            for (var i = 0; i < 3; i++) { if (s.Limit > 10) throw new InvalidOperationException(); step(); }
                        }

                        public static void Declared(Own o, Action step)
                        {
                            for (var i = 0; i < 3; i++) { if (o.Limit > 10) throw new InvalidOperationException(); step(); }
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.Single(findings, line => line.StartsWith("UGG2001", StringComparison.Ordinal));
        }

        [Fact]
        public async Task AReferencedGetOnlyPropertyInAThrowReadsTheSameForBothReferencesAsync()
        {
            var findings = await FindingsOfBothAsync(
                "namespace Lib { public sealed class Settings { public string Text { get; } = \"t\"; } }",
                """
                using System;
                using Lib;

                namespace App
                {
                    public sealed class Own { public string Text { get; } = "t"; }

                    public static class C
                    {
                        public static void Referenced(Settings s, int n, Action step)
                        {
                            for (var i = 0; i < 3; i++) { if (n > 10) throw new InvalidOperationException(s.Text); step(); }
                        }

                        public static void Declared(Own o, int n, Action step)
                        {
                            for (var i = 0; i < 3; i++) { if (n > 10) throw new InvalidOperationException(o.Text); step(); }
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.Single(findings, line => line.StartsWith("UGG2001", StringComparison.Ordinal));
        }

        [Fact]
        public async Task ACatchThatWritesAReferencedPropertyIsJudgedTheSameForBothReferencesAsync()
        {
            var findings = await FindingsOfBothAsync(
                "namespace Lib { public sealed class Tally { public int Count { get; set; } } }",
                """
                using System;
                using Lib;

                namespace App
                {
                    public static class C
                    {
                        public static string? Run(Tally t, Action step)
                        {
                            try { step(); return "ok"; }
                            catch (Exception) { t.Count = 0; }
                            return null;
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.NotEmpty(findings);
        }

        [Fact]
        public async Task AReferencedCollectionsCountIsNeverNegativeForBothReferencesAsync()
        {
            var findings = await FindingsOfBothAsync(
                """
                using System.Collections;
                using System.Collections.Generic;

                namespace Lib
                {
                    public sealed class Bag : IReadOnlyCollection<int>
                    {
                        public int Count => 0;
                        public IEnumerator<int> GetEnumerator() { yield break; }
                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                }
                """,
                """
                using System;
                using Lib;

                namespace App
                {
                    public static class C
                    {
                        public static void M(Bag b)
                        {
                            if (b.Count < 0) throw new InvalidOperationException();
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.Contains(findings, line => line.StartsWith("UGG1", StringComparison.Ordinal));
        }

        [Fact]
        public async Task AReferencedTypeUnderADotNetNameIsNotDotNetsForEitherReferenceAsync()
        {
            var findings = await FindingsOfBothAsync(
                "namespace Microsoft.CodeAnalysis { public sealed class SyntaxNode { private int _n; public string? Parent => _n++ > 0 ? null : \"p\"; } }",
                """
                using System;
                using Microsoft.CodeAnalysis;

                namespace App
                {
                    public static class C
                    {
                        public static void M(SyntaxNode node)
                        {
                            if (node.Parent == null) return;
                            if (node.Parent == null) throw new InvalidOperationException();
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.DoesNotContain(findings, line => line.StartsWith("UGG1", StringComparison.Ordinal));
        }

        // The findings of the application with the library as a project reference, which are those with it as a dll.
        private static async Task<string[]> FindingsOfBothAsync(string librarySource, string application)
        {
            var library = AnalyzerHarness.Compile(HarnessOptions.Default with { AssemblyName = "Lib" }, librarySource);
            Assert.Empty(AnalyzerHarness.CompilerErrors(library));
            using var image = new MemoryStream();
            Assert.True(library.Emit(image, cancellationToken: TestContext.Current.CancellationToken).Success);

            var asDll = await FindingsAsync(MetadataReference.CreateFromImage(image.ToArray()), application).ConfigureAwait(true);
            var asProject = await FindingsAsync(library.ToMetadataReference(), application).ConfigureAwait(true);

            Assert.Equal(asDll, asProject);
            return asProject;
        }

        private static async Task<string[]> FindingsAsync(MetadataReference library, string application)
        {
            var options = HarnessOptions.Default with { ExtraReferences = new List<MetadataReference> { library } };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, application).ConfigureAwait(true);
            return diagnostics.Where(found => !string.Equals(found.Id, "UGG0001", StringComparison.Ordinal))
                .Select(found => found.Id + " " + found.Location.GetLineSpan().StartLinePosition + " " + found.GetMessage(CultureInfo.InvariantCulture))
                .OrderBy(line => line, StringComparer.Ordinal)
                .ToArray();
        }
    }
}
