using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Emit;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// kill.await by execution: a task the code starts writes a field between the check and the use. The code is compiled and run, and the
    /// guard UGG would drop is shown to be needed by the run: with the guard the method returns -1, without it the method returns the other value.
    /// </summary>
    [Trait("Area", "KillAwait")]
    public sealed class KillAwaitExecutionTests
    {
        private const string WithGuard = """
            using System.Threading.Tasks;
            public sealed class Racer
            {
                private int _f;
                private async Task WriteLaterAsync() { await Task.Yield(); _f = 2; }
                public async Task<int> RunAsync()
                {
                    _f = 1;
                    Task writer = WriteLaterAsync();
                    await writer;
                    if (_f != 1) { return -1; }
                    return _f * 10;
                }
            }
            """;

        private static readonly string WithoutGuard = WithGuard.Replace("if (_f != 1) { return -1; }", string.Empty, StringComparison.Ordinal);

        private const string NoAwaitNoCall = """
            public sealed class Straight
            {
                private int _f;
                public int Run()
                {
                    _f = 1;
                    if (_f != 1) { return -1; }
                    return _f * 10;
                }
            }
            """;

        [Fact]
        public async Task TheGuardAfterAnAwaitOfATaskThatWritesTheFieldGetsNoClassOneFindingAndTheRunNeedsItAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, WithGuard).ConfigureAwait(true);

            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005");
            Assert.Equal(-1, await RunAsync(WithGuard).ConfigureAwait(true));
            Assert.Equal(20, await RunAsync(WithoutGuard).ConfigureAwait(true));
        }

        [Fact]
        public async Task TheSameGuardWithNoTaskAndNoAwaitIsReportedAndTheRunDoesNotNeedItAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, NoAwaitNoCall).ConfigureAwait(true);

            Assert.Contains(diagnostics, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
            Assert.Equal(10, RunStraight(NoAwaitNoCall.Replace("if (_f != 1) { return -1; }", string.Empty, StringComparison.Ordinal)));
            Assert.Equal(10, RunStraight(NoAwaitNoCall));
        }

        private static async Task<int> RunAsync(string source)
        {
            object result = Invoke(source, "Racer", "RunAsync");
            return await ((Task<int>)result).ConfigureAwait(true);
        }

        private static int RunStraight(string source) => (int)Invoke(source, "Straight", "Run");

        private static object Invoke(string source, string typeName, string methodName)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            using var stream = new MemoryStream();
            EmitResult emitted = compilation.Emit(stream);
            Assert.True(emitted.Success, string.Join("\n", emitted.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error)));
            stream.Position = 0;
            var context = new AssemblyLoadContext("killawait", isCollectible: true);
            Assembly assembly = context.LoadFromStream(stream);
            Type type = assembly.GetType(typeName) ?? throw new InvalidOperationException("No type " + typeName);
            object instance = Activator.CreateInstance(type) ?? throw new InvalidOperationException("No instance of " + typeName);
            return type.GetMethod(methodName)!.Invoke(instance, null) ?? throw new InvalidOperationException("No result");
        }
    }
}
