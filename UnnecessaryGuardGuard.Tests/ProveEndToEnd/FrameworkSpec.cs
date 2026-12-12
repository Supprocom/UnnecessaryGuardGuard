using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.ProveEndToEnd
{
    /// <summary>One test framework a tiny solution is written for.</summary>
    /// <param name="Name">Shown in failure messages.</param>
    /// <param name="Packages">The test project's package references, id and version.</param>
    /// <param name="TestSource">C# of the test class <c>E2E.GateTests</c>, with methods NeededReplacesNull and RedundantStillPasses.</param>
    /// <param name="MicrosoftTestingPlatform">True when the solution's global.json selects Microsoft.Testing.Platform and the test project is an executable.</param>
    internal sealed record FrameworkSpec(
        string Name,
        IReadOnlyList<(string Id, string Version)> Packages,
        string TestSource,
        bool MicrosoftTestingPlatform);
}
