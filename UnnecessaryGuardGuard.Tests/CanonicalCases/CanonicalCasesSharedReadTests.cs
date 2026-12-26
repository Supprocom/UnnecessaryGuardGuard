using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.FactEngine;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// A body's solved states are kept and read by every thread of a build (CSharp2CUDA.Emulation 8e2f1e7: AD0001, "Operations that
    /// change non-concurrent collections must have exclusive access"). Reading a state applies the operations of its block, so what
    /// that writes is written by many threads at once.
    /// </summary>
    [Trait("Lane", "Race")]
    public sealed class CanonicalCasesSharedReadTests
    {
        private const int Stores = 2000;
        private const int Readers = 8;
        private const int Rounds = 20;

        [Fact(DisplayName = "CC-2302")]
        public void SolvedStatesThatManyThreadsReadAtOnceThrowNothing()
        {
            var body = string.Concat(Enumerable.Range(0, Stores).Select(i => string.Create(CultureInfo.InvariantCulture, $"int v{i} = a + {i}; ")));
            var probe = FactProbe.Create("static void M(int a) { " + body + "Probe(a); }");
            var call = probe.Root.DescendantsAndSelf().OfType<IInvocationOperation>().Single();
            var model = probe.Root.SemanticModel!;
            var facts = new CompilationFacts(model.Compilation, isPackable: false, AnalysisLimits.Defaults);
            var method = (IMethodSymbol)model.GetDeclaredSymbol(probe.Root.Syntax)!;
            var solved = MethodFacts.Create(method, probe.Root, isPackable: false, facts)!;
            var thrown = new ConcurrentQueue<string>();

            for (var round = 0; round < Rounds && thrown.IsEmpty; round++)
            {
                // The solved states as another view of the facts takes them: engines of its own, nothing applied yet. The build keeps
                // such a view and every thread that asks under that view gets it.
                var view = solved.ForOtherMode(facts);
                Assert.NotNull(view);
                using var start = new Barrier(Readers);
                var readers = Enumerable.Range(0, Readers).Select(_ => new Thread(() =>
                {
                    start.SignalAndWait();
                    try
                    {
                        Assert.NotNull(view.FactsBefore(call));
                    }
                    catch (Exception failure)
                    {
                        thrown.Enqueue(failure.GetType().Name + ": " + failure.Message);
                    }
                })).ToList();
                readers.ForEach(reader => reader.Start());
                readers.ForEach(reader => reader.Join());
            }

            Assert.Empty(thrown.Distinct(StringComparer.Ordinal));
        }
    }
}
