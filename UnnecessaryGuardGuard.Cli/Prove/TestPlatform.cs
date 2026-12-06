namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>How <c>dotnet test</c> runs a test project, which decides the filter and the TRX option (spec 10.4).</summary>
    internal enum TestPlatform
    {
        /// <summary>VSTest (the .NET 10 SDK default): <c>--filter</c>, <c>--logger trx</c>.</summary>
        VsTest,

        /// <summary>Microsoft.Testing.Platform with MSTest or NUnit: <c>--filter</c> (the VSTest bridge), <c>--report-trx</c>.</summary>
        MicrosoftTestingPlatform,

        /// <summary>Microsoft.Testing.Platform with xUnit v3: <c>--filter-query</c>, <c>--report-xunit-trx</c>.</summary>
        MicrosoftTestingPlatformXunitV3,
    }
}
