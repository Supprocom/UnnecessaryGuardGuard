using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Robustness
{
    public sealed class DeepStackRuntimeCheckTests
    {
        [Fact]
        public void HasSufficientExecutionStackUsesNativeTryEnsureOnNetRuntime()
        {
            Assert.True(DeepStack.UsesNativeTryEnsure);
            Assert.True(DeepStack.HasSufficientExecutionStack());
        }

        [Fact]
        public void EnsureSufficientExecutionStackFallbackReturnsTrueOnShallowStack()
        {
            Assert.True(DeepStack.EnsureSufficientExecutionStackFallback());
        }

        [Fact]
        public void SizeForReturnsZeroAndValidatesNull()
        {
            var compilation = CSharpCompilation.Create("Empty");
            Assert.Equal(0, DeepStack.SizeFor(compilation));
            _ = Assert.Throws<ArgumentNullException>(() => DeepStack.SizeFor(null!));
        }

        [Fact]
        public void ShallowFastPathRunsOnCallingThread()
        {
            var callerThread = Environment.CurrentManagedThreadId;
            var observedThread = DeepStack.RunOnSufficientStack(
                static () => Environment.CurrentManagedThreadId,
                static () => true);
            Assert.Equal(callerThread, observedThread);
        }

        [Fact]
        public void RunStaysOnCallingThreadWhenStackIsSufficient()
        {
            var callerThread = Environment.CurrentManagedThreadId;
            var observedThread = 0;
            DeepStack.Run(0, () => observedThread = Environment.CurrentManagedThreadId);
            Assert.Equal(callerThread, observedThread);
        }

        [Fact]
        public void LowStackHopsToAnotherThreadAndReturnsValue()
        {
            var callerThread = Environment.CurrentManagedThreadId;
            var (observedThread, value) = DeepStack.RunOnSufficientStack(
                static () => (Environment.CurrentManagedThreadId, "ok"),
                static () => false);
            Assert.NotEqual(callerThread, observedThread);
            Assert.Equal("ok", value);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void RunOnSufficientStackFuncInvokesCheckAndFuncOnceWithoutRecursing(bool hasSufficientStack)
        {
            var checkCalls = 0;
            var funcCalls = 0;
            var callerThread = Environment.CurrentManagedThreadId;

            var (observedThread, value) = DeepStack.RunOnSufficientStack(
                () =>
                {
                    funcCalls++;
                    return (Environment.CurrentManagedThreadId, "result");
                },
                () =>
                {
                    checkCalls++;
                    return hasSufficientStack;
                });

            Assert.Equal(1, checkCalls);
            Assert.Equal(1, funcCalls);
            if (hasSufficientStack)
            {
                Assert.Equal(callerThread, observedThread);
            }
            else
            {
                Assert.NotEqual(callerThread, observedThread);
            }

            Assert.Equal("result", value);
        }

        [Fact]
        public void HopPreservesThreadStateAndAsyncLocal()
        {
            var callerThread = Environment.CurrentManagedThreadId;
            var limits = AnalysisLimits.Defaults with { PathCap = AnalysisLimits.Defaults.PathCap + 1 };
            var dials = new DialHits();
            var asyncLocal = new AsyncLocal<string?> { Value = "carried" };
            var expectedCurrent = limits.PathCap;
            var observedThread = 0;
            AnalysisLimits? observedLimits = null;
            DialHits? observedDials = null;
            var observedCurrent = 0;
            string? observedAsyncLocal = null;

            DeepStack.Run(expectedCurrent, () =>
            {
                using var limitScope = AnalysisLimits.Enter(limits);
                using var dialScope = dials.Enter();
                DeepStack.RunOnSufficientStack(
                    () =>
                    {
                        observedThread = Environment.CurrentManagedThreadId;
                        observedLimits = AnalysisLimits.Current;
                        observedDials = DialHits.Current;
                        observedCurrent = DeepStack.Current;
                        observedAsyncLocal = asyncLocal.Value;
                    },
                    static () => false);
            });

            Assert.NotEqual(callerThread, observedThread);
            Assert.Same(limits, observedLimits);
            Assert.Same(dials, observedDials);
            Assert.Equal(expectedCurrent, observedCurrent);
            Assert.Equal("carried", observedAsyncLocal);
        }

        [Fact]
        public void HopPreservesFootprintAndSolveReceipt()
        {
            var callerThread = Environment.CurrentManagedThreadId;
            var expectedReceipt = new SolveReceipt.Builder();
            var observedThread = 0;
            Footprint? observedFootprint = null;
            SolveReceipt.Builder? observedReceipt = null;
            Footprint? expectedFootprint;

            using (Footprint.Record(out expectedFootprint))
            using (SolveReceipt.Enter(expectedReceipt))
            {
                DeepStack.RunOnSufficientStack(
                    () =>
                    {
                        observedThread = Environment.CurrentManagedThreadId;
                        observedFootprint = Footprint.Current;
                        observedReceipt = SolveReceipt.Current;
                    },
                    static () => false);
            }

            Assert.NotEqual(callerThread, observedThread);
            Assert.Same(expectedFootprint, observedFootprint);
            Assert.Same(expectedReceipt, observedReceipt);
            Assert.Null(Footprint.Current);
            Assert.Null(SolveReceipt.Current);
        }

        [Fact]
        public void HopPropagatesExceptionWithOriginalStackFrame()
        {
            var caught = Assert.Throws<InvalidOperationException>(() =>
                DeepStack.RunOnSufficientStack<int>(ThrowingLeaf, static () => false));
            Assert.Equal("hop failure", caught.Message);
            Assert.NotNull(caught.StackTrace);
            Assert.Contains(nameof(ThrowingLeaf), caught.StackTrace, StringComparison.Ordinal);
        }

        [Fact]
        public void HopPropagatesOperationCanceledExceptionWithToken()
        {
            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();
            var caught = Assert.Throws<OperationCanceledException>(() =>
                DeepStack.RunOnSufficientStack(
                    () => throw new OperationCanceledException(cancellation.Token),
                    static () => false));
            Assert.Equal(cancellation.Token, caught.CancellationToken);
        }

        [Fact]
        public void HopPropagatesInsufficientExecutionStackExceptionFromAction()
        {
            var caught = Assert.Throws<InsufficientExecutionStackException>(() =>
                DeepStack.RunOnSufficientStack(
                    static () => throw new InsufficientExecutionStackException("action failure"),
                    static () => false));
            Assert.Equal("action failure", caught.Message);
        }

        [Fact]
        public void DeepChainingHopsAcrossDistinctThreadsAndUnwindsResults()
        {
            const int RequestedHops = 3;
            var hopsRemaining = RequestedHops;
            var visitedThreads = new List<int>();
            var lastThreadId = Environment.CurrentManagedThreadId;

            bool CheckStack()
            {
                var current = Environment.CurrentManagedThreadId;
                if (lastThreadId != current)
                {
                    lastThreadId = current;
                    return true;
                }

                if (hopsRemaining > 0)
                {
                    hopsRemaining--;
                    return false;
                }

                return true;
            }

            int Chain(int depth)
            {
                visitedThreads.Add(Environment.CurrentManagedThreadId);
                if (depth == 0)
                {
                    return 0;
                }

                return DeepStack.RunOnSufficientStack(
                    () => depth + DeepStack.RunOnSufficientStack(() => Chain(depth - 1), CheckStack),
                    CheckStack);
            }

            var result = Chain(RequestedHops);
            Assert.Equal(Enumerable.Range(1, RequestedHops).Sum(), result);
            Assert.Equal(0, hopsRemaining);
            Assert.Equal(RequestedHops + 1, visitedThreads.Count);
            Assert.Equal(RequestedHops + 1, visitedThreads.Distinct().Count());
        }

        [Fact]
        public void AlwaysLowStackThrowsAfterSingleHopInsteadOfLoopingForever()
        {
            var attempts = 0;

            void Recurse()
            {
                attempts++;
                DeepStack.RunOnSufficientStack(Recurse, static () => false);
            }

            _ = Assert.Throws<InsufficientExecutionStackException>(() =>
                DeepStack.RunOnSufficientStack(Recurse, static () => false));
            Assert.Equal(1, attempts);
        }

        private static int ThrowingLeaf() => throw new InvalidOperationException("hop failure");
    }
}
