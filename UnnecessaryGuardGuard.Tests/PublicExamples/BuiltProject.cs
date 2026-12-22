using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.PublicExamples
{
    internal sealed record BuiltProject(int ExitCode, string Log, IReadOnlyList<BuiltFinding> Findings, IReadOnlyList<string> CompilerErrors);
}
