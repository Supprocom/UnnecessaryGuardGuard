using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>A test that went red without a branch, with its method's hash (trivia removed) when it did.</summary>
    internal sealed record RedTest(string Project, string ClassName, string MethodName, string Hash);
}
