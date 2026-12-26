using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.PublicExamples
{
    /// <summary>Every example of <see cref="PublicExamplesTests"/>, built once for all of its tests.</summary>
#pragma warning disable CA1515 // xUnit hands it to a public test class, so it has to be public.
    public sealed class BuiltExamples : IAsyncLifetime
#pragma warning restore CA1515
    {
        // An example whose page no longer holds what it is made from fails the tests that read it, and no others.
        private readonly Dictionary<string, ExceptionDispatchInfo> _unmade = new(StringComparer.Ordinal);

        private IReadOnlyDictionary<string, BuiltProject> _built = new Dictionary<string, BuiltProject>(StringComparer.Ordinal);

        public async ValueTask InitializeAsync()
        {
            var examples = new Dictionary<string, Example>(StringComparer.Ordinal);
            foreach (var (name, make) in PublicExamplesTests.Examples)
            {
                try
                {
                    examples[name] = make();
                }
#pragma warning disable CA1031 // Not swallowed: thrown again in the test that reads the example.
                catch (Exception exception)
#pragma warning restore CA1031
                {
                    _unmade[name] = ExceptionDispatchInfo.Capture(exception);
                }
            }

            _built = await PackedConsumer.BuildAllAsync(examples).ConfigureAwait(false);
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;

        internal Task<BuiltProject> OfAsync(string name)
        {
            if (_unmade.TryGetValue(name, out var failure))
            {
                failure.Throw();
            }

            return Task.FromResult(_built[name]);
        }
    }
}
