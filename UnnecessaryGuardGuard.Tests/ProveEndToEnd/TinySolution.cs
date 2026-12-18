using System;
using System.IO;
using System.Linq;
using System.Text;

namespace UnnecessaryGuardGuard.Tests.ProveEndToEnd
{
    /// <summary>A one-library, one-test-project solution in a fresh temporary folder; deleted on dispose.</summary>
    internal sealed class TinySolution : IDisposable
    {
        private const string GateWithBothProofs = """
            using System;

            namespace E2E;

            public static class Gate
            {
                public static int Needed(string? s)
                {
                    // UGG override: UGG3103
                    // Guard: replaces null with zero.
                    // From: callers.
                    // Not fixed there: unknown callers.
                    // Proof: GateTests.NeededReplacesNull
                    // Trace: none; callers read the zero as an empty input.
                    if (s == null) return 0;
                    return s.Length;
                }

                public static int Redundant(string? s)
                {
                    // UGG override: UGG3103
                    // Guard: replaces null with zero.
                    // From: callers.
                    // Not fixed there: unknown callers.
                    // Proof: GateTests.RedundantStillPasses
                    // Trace: none; callers read the zero as an empty input.
                    if (s == null) return 0;
                    return 1;
                }
            }
            """;

        private const string GateWithOneProof = """
            using System;

            namespace E2E;

            public static class Gate
            {
                public static int Needed(string? s)
                {
                    // UGG override: UGG3103
                    // Guard: replaces null with zero.
                    // From: callers.
                    // Not fixed there: unknown callers.
                    // Proof: GateTests.NeededReplacesNull
                    // Trace: none; callers read the zero as an empty input.
                    if (s == null) return 0;
                    return s.Length;
                }

                public static int Redundant(string? s)
                {
                    if (s == null) throw new ArgumentNullException(nameof(s));
                    return 1;
                }
            }
            """;

        public TinySolution(FrameworkSpec framework)
        {
            Root = Path.Combine(Path.GetTempPath(), "ugg-e2e-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(Root, "Lib"));
            Directory.CreateDirectory(Path.Combine(Root, "Tests"));
            File.WriteAllText(
                Path.Combine(Root, "Lib", "Lib.csproj"),
                "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable><ImplicitUsings>disable</ImplicitUsings></PropertyGroup></Project>\n");
            File.WriteAllText(Path.Combine(Root, "Tests", "Tests.csproj"), TestProject(framework));
            File.WriteAllText(Path.Combine(Root, "Tests", "GateTests.cs"), framework.TestSource);
            File.WriteAllText(
                Path.Combine(Root, "Tiny.slnx"),
                "<Solution>\n  <Project Path=\"Lib/Lib.csproj\" />\n  <Project Path=\"Tests/Tests.csproj\" />\n</Solution>\n");
            File.WriteAllText(Path.Combine(Root, "global.json"), GlobalJson(framework));
            UseBothProofs();
        }

        public string Root { get; }

        public string SolutionPath => Path.Combine(Root, "Tiny.slnx");

        public string LibDirectory => Path.Combine(Root, "Lib");

        /// <summary>Both guards carry a complete override with a Proof: line.</summary>
        public void UseBothProofs() => File.WriteAllText(Path.Combine(Root, "Lib", "Gate.cs"), GateWithBothProofs);

        /// <summary>Only the needed guard has an override; the redundant one is left without (no longer a proof guard).</summary>
        public void UseOnlyTheNeededProof() => File.WriteAllText(Path.Combine(Root, "Lib", "Gate.cs"), GateWithOneProof);

        /// <summary>Moves the solution folder's global.json into the test project's folder, as <c>dotnet new xunit3</c> writes it (only the test runner).</summary>
        public void UseTheTemplateGlobalJson()
        {
            File.Delete(Path.Combine(Root, "global.json"));
            File.WriteAllText(Path.Combine(Root, "Tests", "global.json"), "{\n  \"test\": {\n    \"runner\": \"Microsoft.Testing.Platform\"\n  }\n}\n");
        }

        /// <summary>Deletes every global.json, so the SDK default (VSTest) applies.</summary>
        public void DeleteGlobalJson() => File.Delete(Path.Combine(Root, "global.json"));

        /// <summary>Replaces the library's one source file.</summary>
        public void WriteLibrary(string source) => File.WriteAllText(Path.Combine(Root, "Lib", "Gate.cs"), source);

        /// <summary>Replaces the test project's one source file.</summary>
        public void WriteTests(string source) => File.WriteAllText(Path.Combine(Root, "Tests", "GateTests.cs"), source);

        public string DeletionCacheFile => Path.Combine(LibDirectory, "obj", "UnnecessaryGuardGuard", "deletions.txt");

        public string CacheFile => Path.Combine(LibDirectory, "obj", "UnnecessaryGuardGuard", "proofs.txt");

        public void Dispose()
        {
            try
            {
                Directory.Delete(Root, recursive: true);
            }
            catch (IOException)
            {
                // A leftover temporary folder is harmless.
            }
        }

        private static string GlobalJson(FrameworkSpec framework)
        {
            var text = new StringBuilder("{\n  \"sdk\": { \"version\": \"10.0.100\", \"rollForward\": \"latestFeature\" }");
            if (framework.MicrosoftTestingPlatform)
            {
                text.Append(",\n  \"test\": { \"runner\": \"Microsoft.Testing.Platform\" }");
            }

            return text.Append("\n}\n").ToString();
        }

        private static string TestProject(FrameworkSpec framework)
        {
            var packages = string.Concat(framework.Packages.Select(p => $"    <PackageReference Include=\"{p.Id}\" Version=\"{p.Version}\" />\n"));
            var output = framework.MicrosoftTestingPlatform ? "    <OutputType>Exe</OutputType>\n" : string.Empty;
            return "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>net10.0</TargetFramework>\n    <Nullable>enable</Nullable>\n"
                + output
                + "  </PropertyGroup>\n  <ItemGroup>\n" + packages + "  </ItemGroup>\n  <ItemGroup>\n    <ProjectReference Include=\"../Lib/Lib.csproj\" />\n  </ItemGroup>\n</Project>\n";
        }
    }
}
