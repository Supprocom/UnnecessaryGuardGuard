using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Execution;
using Microsoft.Build.Framework;
using Microsoft.Build.Locator;

namespace UnnecessaryGuardGuard.Tests.Targets
{
    /// <summary>What a build of an in-memory project reported.</summary>
    internal sealed record BuildOutcome(bool Success, IReadOnlyList<(string Code, string Message)> Errors, IReadOnlyList<(string Code, string Message)> Warnings, ProjectInstance Project)
    {
        public IReadOnlyList<string> ErrorCodes => Errors.Select(e => e.Code).ToList();

        public IReadOnlyList<string> WarningCodes => Warnings.Select(w => w.Code).ToList();
    }
}
