using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli.Prove;

namespace UnnecessaryGuardGuard.Tests.ProveEndToEnd
{
    /// <summary>Runs the real <c>dotnet</c> and remembers each command's first argument (build, test, restore) and its output.</summary>
    internal sealed class RecordingRunner : IDotnetRunner
    {
        private readonly ProcessDotnetRunner _inner;
        private readonly List<string> _verbs = new();

        public RecordingRunner(TextWriter log) => _inner = new ProcessDotnetRunner(log);

        public IReadOnlyList<string> Verbs => _verbs;

        public int Count(string verb) => _verbs.Count(v => string.Equals(v, verb, System.StringComparison.Ordinal));

        public void Reset() => _verbs.Clear();

        public Task<int> RunAsync(string workingDirectory, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
        {
            _verbs.Add(arguments[0]);
            return _inner.RunAsync(workingDirectory, arguments, cancellationToken);
        }
    }
}
