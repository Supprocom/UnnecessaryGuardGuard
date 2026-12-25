using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.SelfCheck
{
    /// <summary>
    /// A fresh copy of the repository's source, built once with UGG injected. Both checks of the lane read it: building and analyzing
    /// the same source a second time only to list its sites cost as much again.
    /// </summary>
#pragma warning disable CA1515 // xUnit hands it to a public test class, so it has to be public.
    public sealed class BuiltOwnSource : IAsyncLifetime
#pragma warning restore CA1515
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "ugg-self-" + Guid.NewGuid().ToString("N"));

        public int Exit { get; private set; }

        public string Report { get; private set; } = string.Empty;

        public string Errors { get; private set; } = string.Empty;

        internal List<ReportFinding> Findings { get; } = new();

        public async ValueTask InitializeAsync()
        {
            UnnecessaryGuardGuard.Tests.Targets.MsBuildRegistration.EnsureRegistered();
            SelfCheckLaneTests.CopySource(SelfCheckLaneTests.RepositoryRoot(), Root);
            using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);
            Exit = await ReportCommand.RunAsync(Path.Combine(Root, SelfCheckLaneTests.SolutionFile), inject: true, output, error, CancellationToken.None, Findings).ConfigureAwait(false);
            Report = output.ToString();
            Errors = error.ToString();
        }

        public ValueTask DisposeAsync()
        {
            SelfCheckLaneTests.TryDelete(Root);
            return ValueTask.CompletedTask;
        }
    }
}
