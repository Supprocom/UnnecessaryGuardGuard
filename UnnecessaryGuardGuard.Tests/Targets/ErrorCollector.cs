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
    internal sealed class ErrorCollector : ILogger
    {
        public List<(string Code, string Message)> Errors { get; } = new();

        public List<(string Code, string Message)> Warnings { get; } = new();

        public LoggerVerbosity Verbosity { get; set; }

        public string? Parameters { get; set; }

        public void Initialize(IEventSource eventSource)
        {
            eventSource.ErrorRaised += (_, e) => Errors.Add((e.Code ?? string.Empty, e.Message ?? string.Empty));
            eventSource.WarningRaised += (_, e) => Warnings.Add((e.Code ?? string.Empty, e.Message ?? string.Empty));
        }

        public void Shutdown()
        {
        }
    }
}
