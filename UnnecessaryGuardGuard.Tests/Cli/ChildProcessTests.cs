using System;
using System.Collections.Generic;
using System.Linq;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    /// <summary>
    /// A child dotnet must not inherit where MSBuildLocator pointed this process: it picks its own SDK, and with another one's
    /// MSBUILD_EXE_PATH a restore fails without an error. Whether that is why six Rebuild tests failed on GitHub is not proven.
    /// </summary>
    public sealed class ChildProcessTests
    {
        private static readonly string[] VersionArguments = { "--version" };

        [Fact]
        public void TheLocatorsVariablesStayInThisProcess()
        {
            MsBuildRegistration.EnsureRegistered();
            Assert.NotNull(Environment.GetEnvironmentVariable("MSBUILD_EXE_PATH"));
            var info = ProcessRunner.StartInfo("dotnet", VersionArguments, environment: null);
            Assert.False(info.Environment.ContainsKey("MSBUILD_EXE_PATH"));
            Assert.False(info.Environment.ContainsKey("MSBuildSDKsPath"));
            Assert.False(info.Environment.ContainsKey("MSBuildExtensionsPath"));
        }

        [Fact]
        public void WhatTheCallerSetsAndEverythingElseReachTheChild()
        {
            MsBuildRegistration.EnsureRegistered();
            var environment = new Dictionary<string, string>(StringComparer.Ordinal) { ["MSBuildSDKsPath"] = "asked for" };
            var info = ProcessRunner.StartInfo("dotnet", VersionArguments, environment);
            Assert.Equal("asked for", info.Environment["MSBuildSDKsPath"]);
            Assert.True(info.Environment.ContainsKey("PATH"));
        }

        [Fact]
        public void AFailedRestoreShowsTheReportedReasonBehindManyCodes()
        {
            var codes = string.Join("\n", Enumerable.Range(1000, 30).Select(static code => "NoWarn = 1701;MSB" + code));
            var output = codes + "\n   Errors: MSB4276: the reason\n" + new string('x', 20000) + "\nBuild FAILED.";
            var shown = ChildDotnet.FailureOf(output);
            Assert.Contains("MSB4276: the reason", shown, StringComparison.Ordinal);
            Assert.DoesNotContain("NoWarn", shown, StringComparison.Ordinal);
            Assert.EndsWith("Build FAILED.", shown, StringComparison.Ordinal);
        }

        [Fact]
        public void ReasonsLeftOutAreCounted()
        {
            var output = string.Join("\n", Enumerable.Range(1000, 25).Select(static code => "a.proj : error MSB" + code + ": no"));
            Assert.Contains("(5 more such lines left out)", ChildDotnet.FailureOf(output), StringComparison.Ordinal);
        }
    }
}
