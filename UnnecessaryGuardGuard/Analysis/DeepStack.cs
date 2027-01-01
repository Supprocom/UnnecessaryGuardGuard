using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// Runs work on the calling thread while the runtime reports sufficient execution stack, and hops onto a fresh background
    /// worker thread when stack space runs low. At most one idle worker thread is retained for reuse across hops; extra workers
    /// exit when their work finishes.
    /// </summary>
    internal static class DeepStack
    {
        private static readonly Func<bool> StackCheck = ResolveStackCheck();

        // At most one idle worker is kept for reuse across hops; extra workers exit once their work finishes.
        private static Worker? _idleWorker;

        [ThreadStatic]
        private static int _current;

        [ThreadStatic]
        private static bool _justHopped;

        /// <summary>The stack value carried by the running action, for work it hands to other threads; 0 where none was supplied.</summary>
        public static int Current => _current;

        /// <summary>True when <c>RuntimeHelpers.TryEnsureSufficientExecutionStack</c> was bound directly from the runtime.</summary>
        internal static bool UsesNativeTryEnsure => StackCheck.Method.DeclaringType == typeof(RuntimeHelpers);

        /// <summary>
        /// Returns 0 because execution stack sufficiency is checked dynamically at runtime via
        /// <c>RuntimeHelpers.TryEnsureSufficientExecutionStack</c> instead of estimated from syntax depth.
        /// </summary>
        public static int SizeFor(Compilation compilation)
        {
            if (compilation is null)
            {
                throw new ArgumentNullException(nameof(compilation));
            }

            return 0;
        }

        /// <summary>Runs <paramref name="action"/> while carrying <paramref name="size"/> as <see cref="Current"/>, hopping threads only if stack runs low.</summary>
        public static void Run(int size, Action action)
        {
            var outer = _current;
            _current = size;
            try
            {
                RunOnSufficientStack(action);
            }
            finally
            {
                _current = outer;
            }
        }

        /// <summary>Reports whether the current thread has enough execution stack to continue recursing.</summary>
        internal static bool HasSufficientExecutionStack()
        {
            var enough = StackCheck();
            if (enough && _justHopped)
            {
                // A fresh thread that got this far may hop again when its own stack runs low.
                _justHopped = false;
            }

            return enough;
        }

        /// <summary>Runs <paramref name="action"/> on the current thread when enough stack remains, or on a fresh worker thread otherwise.</summary>
        internal static void RunOnSufficientStack(Action action) => RunOnSufficientStack(action, StackCheck);

        /// <summary>Runs <paramref name="func"/> on the current thread when enough stack remains, or on a fresh worker thread otherwise.</summary>
        internal static TResult RunOnSufficientStack<TResult>(Func<TResult> func) => RunOnSufficientStack(func, StackCheck);

        /// <summary>Runs <paramref name="action"/> using <paramref name="checkStack"/> to decide whether to hop onto a fresh worker thread.</summary>
        internal static void RunOnSufficientStack(Action action, Func<bool> checkStack)
        {
            if (checkStack())
            {
                if (_justHopped)
                {
                    _justHopped = false;
                }

                action();
                return;
            }

            if (_justHopped)
            {
                throw new InsufficientExecutionStackException("A fresh thread still had insufficient execution stack to continue.");
            }

            RunOnWorker(action);
        }

        /// <summary>Runs <paramref name="func"/> using <paramref name="checkStack"/> to decide whether to hop onto a fresh worker thread.</summary>
        internal static TResult RunOnSufficientStack<TResult>(Func<TResult> func, Func<bool> checkStack)
        {
            ResultBox<TResult>? box = null;
            RunOnSufficientStack(
                () => { box = new ResultBox<TResult>(func()); },
                checkStack);
            return box is { } completed
                ? completed.Value
                : throw new System.Diagnostics.UnreachableException("RunOnSufficientStack always executes the callback before returning.");
        }

        /// <summary>Fallback stack check for runtimes without <c>RuntimeHelpers.TryEnsureSufficientExecutionStack</c>.</summary>
        internal static bool EnsureSufficientExecutionStackFallback()
        {
            try
            {
                RuntimeHelpers.EnsureSufficientExecutionStack();
                return true;
            }
            catch (InsufficientExecutionStackException)
            {
                return false;
            }
        }

        /// <summary>The deepest nesting of any tree of <paramref name="compilation"/>, measured with a stack of its own, not by recursion.</summary>
        internal static int DepthOf(Compilation compilation)
        {
            var deepest = 0;
            var pending = new Stack<(SyntaxNode Node, int Depth)>();
            foreach (var tree in compilation.SyntaxTrees)
            {
                pending.Push((tree.GetRoot(), 1));
                while (pending.Count > 0)
                {
                    var (node, depth) = pending.Pop();
                    deepest = Math.Max(deepest, depth);
                    foreach (var child in node.ChildNodes())
                    {
                        pending.Push((child, depth + 1));
                    }
                }
            }

            return deepest;
        }

        private static Func<bool> ResolveStackCheck()
        {
            MethodInfo? method = typeof(RuntimeHelpers).GetMethod(
                "TryEnsureSufficientExecutionStack",
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                types: Type.EmptyTypes,
                modifiers: null);
            return method is not null && method.ReturnType == typeof(bool)
                ? (Func<bool>)method.CreateDelegate(typeof(Func<bool>))
                : EnsureSufficientExecutionStackFallback;
        }

        private static void RunOnWorker(Action action)
        {
            var limits = AnalysisLimits.Current;
            var dials = DialHits.Current;
            var footprint = Footprint.Current;
            var receipt = SolveReceipt.Current;
            var current = _current;
            using ExecutionContext? executionContext = ExecutionContext.Capture();
            var engine = EngineThread.Capture();

            // The engine goes on where it was, and what it counted there comes back, so a hop changes no verdict.
            void Continued()
            {
                var own = EngineThread.Capture();
                engine.TakeOver();
                try
                {
                    action();
                }
                finally
                {
                    engine = EngineThread.Capture();
                    own.TakeOver();
                }
            }

            var work = new WorkItem(current, limits, dials, footprint, receipt, executionContext, Continued);
            var worker = Interlocked.Exchange(ref _idleWorker, null) ?? new Worker();
            try
            {
                worker.Run(work);
            }
            finally
            {
                engine.TakeOver();
                if (Interlocked.CompareExchange(ref _idleWorker, worker, null) is not null)
                {
                    worker.Stop();
                }
            }
        }

        // What the engine's classes keep per thread.
        private struct EngineThread
        {
            private FactAssumer.PerThread _assumer;
            private CompilationFacts.PerThread _facts;
            private Guards.ImpliedThrows.PerThread _throws;

            public static EngineThread Capture() => new()
            {
                _assumer = FactAssumer.PerThread.Capture(),
                _facts = CompilationFacts.PerThread.Capture(),
                _throws = Guards.ImpliedThrows.PerThread.Capture(),
            };

            public readonly void TakeOver()
            {
                _assumer.TakeOver();
                _facts.TakeOver();
                _throws.TakeOver();
            }
        }

        private sealed class ResultBox<TResult>
        {
            public ResultBox(TResult value) => Value = value;

            public TResult Value { get; }
        }

        private sealed class WorkItem
        {
            public WorkItem(
                int current,
                AnalysisLimits limits,
                DialHits? dials,
                Footprint? footprint,
                SolveReceipt.Builder? receipt,
                ExecutionContext? executionContext,
                Action action)
            {
                Current = current;
                Limits = limits;
                Dials = dials;
                Footprint = footprint;
                Receipt = receipt;
                ExecutionContext = executionContext;
                Action = action;
            }

            public int Current { get; }

            public AnalysisLimits Limits { get; }

            public DialHits? Dials { get; }

            public Footprint? Footprint { get; }

            public SolveReceipt.Builder? Receipt { get; }

            public ExecutionContext? ExecutionContext { get; }

            public Action Action { get; }
        }

        // One background thread and the work it is given. It holds nothing of an action once that has ended.
        private sealed class Worker
        {
            private readonly object _gate = new();
            private WorkItem? _pending;
            private ExceptionDispatchInfo? _failure;
            private bool _stopping;

            public Worker()
            {
                var thread = new Thread(Work) { IsBackground = true };
                thread.Start();
            }

            /// <summary>Runs <paramref name="work"/> on this thread and returns when it has ended.</summary>
            public void Run(WorkItem work)
            {
                ExceptionDispatchInfo? failure;
                lock (_gate)
                {
                    _pending = work;
                    Monitor.PulseAll(_gate);
                    while (_pending is not null)
                    {
                        _ = Monitor.Wait(_gate);
                    }

                    failure = _failure;
                    _failure = null;
                }

                failure?.Throw();
            }

            /// <summary>Signals this worker thread to exit once any pending work has finished.</summary>
            public void Stop()
            {
                lock (_gate)
                {
                    _stopping = true;
                    Monitor.PulseAll(_gate);
                }
            }

            private void Work()
            {
                lock (_gate)
                {
                    while (!_stopping || _pending is not null)
                    {
                        if (_pending is null)
                        {
                            _ = Monitor.Wait(_gate);
                            continue;
                        }

                        Execute(_pending);
                        _pending = null;
                        Monitor.PulseAll(_gate);
                    }
                }
            }

            private void Execute(WorkItem work)
            {
                try
                {
                    Invoke(work);
                }
#pragma warning disable CA1031 // Not swallowed: thrown again on the thread that asked.
                catch (Exception exception)
#pragma warning restore CA1031
                {
                    _failure = ExceptionDispatchInfo.Capture(exception);
                }
            }

            private static void Invoke(WorkItem work)
            {
                _justHopped = true;
                _current = work.Current;
                try
                {
                    if (work.ExecutionContext is { } context)
                    {
                        ExecutionContext.Run(
                            context,
                            static state =>
                            {
                                if (state is not WorkItem item)
                                {
                                    throw new System.Diagnostics.UnreachableException("ExecutionContext.Run always passes the WorkItem state argument.");
                                }

                                InvokeWithThreadState(item);
                            },
                            work);
                    }
                    else
                    {
                        InvokeWithThreadState(work);
                    }
                }
                finally
                {
                    _current = 0;
                    _justHopped = false;
                }
            }

            private static void InvokeWithThreadState(WorkItem work)
            {
                using var limitScope = AnalysisLimits.Enter(work.Limits);
                using var dialScope = work.Dials?.Enter();
                using var footprintScope = Footprint.Enter(work.Footprint);
                using var receiptScope = SolveReceipt.Enter(work.Receipt);
                work.Action();
            }
        }
    }
}
