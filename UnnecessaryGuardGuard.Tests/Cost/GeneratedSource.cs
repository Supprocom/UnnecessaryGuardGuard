using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>A generated code base and what is in it.</summary>
    /// <param name="Files">The source text of each file.</param>
    /// <param name="Lines">Total lines.</param>
    /// <param name="Guards">Guard-shaped constructs emitted (a throw, return, clamp, <c>?? throw</c>, skip or drop under a test).</param>
    /// <param name="Overrides">Override blocks emitted.</param>
    /// <param name="Methods">Methods and constructors emitted.</param>
    internal sealed record GeneratedSource(IReadOnlyList<string> Files, int Lines, int Guards, int Overrides, int Methods);
}
