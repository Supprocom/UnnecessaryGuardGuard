using System;
using System.Globalization;
using System.Linq;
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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Whatever a reader thread throws is the result; left to escape it would end the test process.")]
        public void SolvedStatesThatManyThreadsReadAtOnceThrowNothing()
        {
            var body = string.Concat(Enumerable.Range(0, Stores).Select(i => string.Create(CultureInfo.InvariantCulture, $"int v{i} = a + {i}; ")));
            var probe = FactProbe.Create("static void M(int a) { " + body + "Probe(a); }");
            var call = probe.Root.DescendantsAndSelf().OfType<IInvocationOperation>().Single();
            var model = probe.Root.SemanticModel!;
            var facts = new CompilationFacts(model.Compilation, isPackable: false, AnalysisLimits.Defaults);
            var method = (IMethodSymbol)model.GetDeclaredSymbol(probe.Root.Syntax, TestContext.Current.CancellationToken)!;
            var solved = MethodFacts.Create(method, probe.Root, isPackable: false, facts)!;

            // A round is the solved states as another view of the facts takes them: engines of its own, nothing applied yet. The build
            // keeps such a view and every thread that asks under that view gets it.
            var wrong = Together.Rounds(Readers, Rounds, () => solved.ForOtherMode(facts)!, (_, view) =>
            {
                try
                {
                    return view.FactsBefore(call) is null ? "no state before the call" : null;
                }
                catch (Exception failure)
                {
                    return failure.GetType().Name + ": " + failure.Message;
                }
            });

            Assert.Null(wrong);
        }
    }
}
