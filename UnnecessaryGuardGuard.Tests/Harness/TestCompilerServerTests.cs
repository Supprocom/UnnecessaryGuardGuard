using System.IO;
using System.Text.Json;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Harness
{
    public sealed class TestCompilerServerTests
    {
        [Fact]
        public void SdkVersionFromDirectoryExtractsAndSanitizesVersion()
        {
            var sdkRoot = Path.Combine(Path.GetTempPath(), "dotnet", "sdk");
            var separator = Path.DirectorySeparatorChar;

            Assert.Equal("10.0.405", TestCompilerServer.SdkVersionFromDirectory(Path.Combine(sdkRoot, "10.0.405")));
            Assert.Equal("10.0.405", TestCompilerServer.SdkVersionFromDirectory(Path.Combine(sdkRoot, "10.0.405") + separator));
            Assert.Equal("10.0.405", TestCompilerServer.SdkVersionFromDirectory(Path.Combine(sdkRoot, "10.0.405") + separator + separator));
            Assert.Equal("11.0.100-preview.1abcdef", TestCompilerServer.SdkVersionFromDirectory(Path.Combine(sdkRoot, "11.0.100-preview.1+abc def") + separator));
            Assert.Equal("unknown", TestCompilerServer.SdkVersionFromDirectory(string.Empty));
            Assert.Equal("unknown", TestCompilerServer.SdkVersionFromDirectory("   "));
            Assert.Equal("unknown", TestCompilerServer.SdkVersionFromDirectory(new string(separator, 2)));
            Assert.Equal("unknown", TestCompilerServer.SdkVersionFromDirectory(Path.Combine(sdkRoot, "!@#")));
        }

        [Fact]
        public void BuildPipeNameProducesDistinctSafeNamesPerSdkVersion()
        {
            var sdkRoot = Path.Combine(Path.GetTempPath(), "dotnet", "sdk");
            var separator = Path.DirectorySeparatorChar;

            var first = TestCompilerServer.BuildPipeName(Path.Combine(sdkRoot, "10.0.405") + separator, 1234, "abc123");
            var second = TestCompilerServer.BuildPipeName(Path.Combine(sdkRoot, "11.0.100") + separator, 1234, "abc123");
            var sanitized = TestCompilerServer.BuildPipeName(Path.Combine(sdkRoot, "11.0.100+build meta") + separator, 1234, "abc123");

            Assert.NotEqual(first, second, System.StringComparer.Ordinal);
            Assert.Equal("ugg-tests-10.0.405-1234-abc123", first);
            Assert.Equal("ugg-tests-11.0.100-1234-abc123", second);
            Assert.Equal("ugg-tests-11.0.100buildmeta-1234-abc123", sanitized);
            foreach (var ch in sanitized)
            {
                Assert.True(
                    ch is (>= 'A' and <= 'Z') or (>= 'a' and <= 'z') or (>= '0' and <= '9') or '.' or '_' or '-',
                    "Unexpected pipe character: " + ch);
            }
        }

        [Fact]
        public void WriteSdkGlobalJsonWritesRunningSdkVersionWithRollForwardDisabled()
        {
            var root = Directory.CreateTempSubdirectory("ugg-global-json-").FullName;
            try
            {
                var workspace = Path.Combine(root, "workspace");
                ChildDotnet.WriteSdkGlobalJson(workspace);

                var path = Path.Combine(workspace, "global.json");
                Assert.True(File.Exists(path));
                using var document = JsonDocument.Parse(File.ReadAllText(path));
                var sdk = document.RootElement.GetProperty("sdk");
                Assert.Equal(TestCompilerServer.SdkVersionFromDirectory(MsBuildRegistration.SdkDirectory), sdk.GetProperty("version").GetString());
                Assert.Equal("disable", sdk.GetProperty("rollForward").GetString());
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        [Fact]
        public void WriteSdkGlobalJsonDoesNotOverwriteExistingFile()
        {
            var root = Directory.CreateTempSubdirectory("ugg-global-json-").FullName;
            try
            {
                const string Existing = "{\"sdk\":{\"version\":\"9.0.100\"}}\n";
                var path = Path.Combine(root, "global.json");
                File.WriteAllText(path, Existing);

                ChildDotnet.WriteSdkGlobalJson(root);

                Assert.Equal(Existing, File.ReadAllText(path));
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }
    }
}
