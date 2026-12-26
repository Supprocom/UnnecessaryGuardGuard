using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// The analyzer walks code by recursion in many places, and a compiler thread on Windows has 1.5 MB of stack, so deeply nested
    /// code overflowed it and ended the compiler process. Where a compilation holds code deeper than that stack takes, every action
    /// runs on another thread whose stack is sized to the code. The thread is taken at the start of an action, before the action
    /// sets anything of the thread (limits, dial counter, footprint), so nothing has to be carried over. A thread that has ended an
    /// action waits for the next one: starting a thread for every action cost more than the actions. There are as many as actions
    /// run at once. <c>Measure</c> says up to which depth this holds.
    /// </summary>
    internal static class DeepStack
    {
        // UGG override: UGG7001
        // Why: the source of the 200 is the stack of a compiler thread on Windows, 1.5 MB: code this shallow leaves over 7 KB of it for every level. It only chooses the thread an action runs on; no finding depends on it.
        private const int ShallowLevels = 200;

        // Room for the walkers' frames of one level of a tree; the stack is reserved, and only the used part takes memory. It only
        // multiplies the measured depth and bounds no finding.
        private const int BytesPerLevel = 16 * 1024;

        private static readonly ConditionalWeakTable<Compilation, Lazy<int>> Sizes = new();

        // The threads that wait for an action; locked for every use.
        private static readonly List<Worker> Idle = new();

        [ThreadStatic]
        private static int _current;

        [ThreadStatic]
        private static bool _onDeepThread;

        /// <summary>The stack the running action was given, for work it hands to other threads; 0 where any thread will do.</summary>
        public static int Current => _current;

        /// <summary>The stack an action of <paramref name="compilation"/> needs; 0 where any thread will do.</summary>
        public static int SizeFor(Compilation compilation) =>
            Sizes.GetValue(compilation, static key => new Lazy<int>(() => Measure(key), LazyThreadSafetyMode.ExecutionAndPublication)).Value;

        /// <summary>Runs <paramref name="action"/> with at least <paramref name="size"/> bytes of stack.</summary>
        public static void Run(int size, Action action)
        {
            var outer = _current;
            _current = size;
            try
            {
                if (size == 0 || _onDeepThread)
                {
                    action();
                    return;
                }

                var worker = Take(size);
                try
                {
                    worker.Run(size, action);
                }
                finally
                {
                    lock (Idle)
                    {
                        Idle.Add(worker);
                    }
                }
            }
            finally
            {
                _current = outer;
            }
        }

        // A waiting thread with enough stack (best fit), or a new one. If none is big enough, the smallest waiting thread ends, so that there are no more threads than have run at once.
        private static Worker Take(int size)
        {
            Worker? smaller = null;
            lock (Idle)
            {
                if (Idle.Count > 0)
                {
                    Worker? best = null;
                    int bestIndex = 0;
                    Worker smallest = Idle[0];
                    int smallestIndex = 0;
                    for (int i = 0; i < Idle.Count; i++)
                    {
                        Worker candidate = Idle[i];
                        if (candidate.Size < smallest.Size)
                        {
                            smallest = candidate;
                            smallestIndex = i;
                        }

                        if (candidate.Size >= size && (best is null || candidate.Size < best.Size))
                        {
                            best = candidate;
                            bestIndex = i;
                        }
                    }

                    if (best is not null)
                    {
                        Idle.RemoveAt(bestIndex);
                        return best;
                    }

                    smaller = smallest;
                    Idle.RemoveAt(smallestIndex);
                }
            }

            smaller?.End();
            return new Worker(size);
        }

        private static int Measure(Compilation compilation)
        {
            var depth = DepthOf(compilation);

            // A stack size is an int. Past it, 131,071 levels at 16 KB a level, the checked conversion throws inside the action; the
            // compiler reports that as AD0001, a warning: the findings are missing, and the build does not fail by that alone. The code
            // is never walked on a stack smaller than asked for.
            return depth <= ShallowLevels ? 0 : checked((int)((long)depth * BytesPerLevel));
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

        // One thread and the action it is given. It holds nothing of an action once that has ended.
        private sealed class Worker
        {
            private readonly object _gate = new();
            private Action? _action;
            private ExceptionDispatchInfo? _failure;
            private int _asked;
            private bool _ended;

            public Worker(int size)
            {
                Size = size;
                // UGG override: UGG7001
                // Why: the size is the measured depth of the code times 16 KB a level (BytesPerLevel), room for the walkers' frames; it bounds no finding. A size past int.MaxValue throws where it is computed and the compiler reports AD0001; if a level needs more than 16 KB, the stack overflows, which can't be caught and ends the compiler.
                var thread = new Thread(Work, size) { IsBackground = true };
                thread.Start();
            }

            public int Size { get; }

            /// <summary>Runs <paramref name="action"/> on this thread and returns when it has ended.</summary>
            public void Run(int size, Action action)
            {
                ExceptionDispatchInfo? failure;
                lock (_gate)
                {
                    _asked = size;
                    _action = action;
                    Monitor.PulseAll(_gate);
                    while (_action is not null)
                    {
                        _ = Monitor.Wait(_gate);
                    }

                    failure = _failure;
                    _failure = null;
                }

                failure?.Throw();
            }

            public void End()
            {
                lock (_gate)
                {
                    _ended = true;
                    Monitor.PulseAll(_gate);
                }
            }

            private void Work()
            {
                _onDeepThread = true;
                lock (_gate)
                {
                    while (!_ended)
                    {
                        if (_action is null)
                        {
                            _ = Monitor.Wait(_gate);
                            continue;
                        }

                        _current = _asked;
                        try
                        {
                            _action();
                        }
#pragma warning disable CA1031 // Not swallowed: thrown again on the thread that asked.
                        catch (Exception exception)
#pragma warning restore CA1031
                        {
                            _failure = ExceptionDispatchInfo.Capture(exception);
                        }

                        _action = null;
                        Monitor.PulseAll(_gate);
                    }
                }
            }
        }
    }
}
