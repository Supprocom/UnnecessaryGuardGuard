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
    /// runs on a thread of its own whose stack is sized to the code. The thread is taken at the start of an action, before the action
    /// sets anything of the thread (limits, dial counter, footprint), so nothing has to be carried over. <c>Measure</c> says up to
    /// which depth this holds.
    /// </summary>
    internal static class DeepStack
    {
        // UGG override: UGG7001
        // Why: the source of the 200 is the stack of a compiler thread on Windows, 1.5 MB: code this shallow leaves over 7 KB of it for every level. What a level takes: not measured yet. It only chooses the thread an action runs on; no finding depends on it.
        private const int ShallowLevels = 200;

        // Room for the walkers' frames of one level of a tree; the stack is reserved, and only the used part takes memory. It only
        // multiplies the measured depth and bounds no finding.
        // What the walkers use of it per level: not measured yet.
        private const int BytesPerLevel = 16 * 1024;

        private static readonly ConditionalWeakTable<Compilation, StrongBox<int>> Sizes = new();

        [ThreadStatic]
        private static int _current;

        [ThreadStatic]
        private static bool _onDeepThread;

        /// <summary>The stack the running action was given, for work it hands to other threads; 0 where any thread will do.</summary>
        public static int Current => _current;

        /// <summary>The stack an action of <paramref name="compilation"/> needs; 0 where any thread will do.</summary>
        public static int SizeFor(Compilation compilation) => Sizes.GetValue(compilation, Measure).Value;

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

                ExceptionDispatchInfo? failure = null;
                var thread = new Thread(
                    () =>
                    {
                        _onDeepThread = true;
                        _current = size;
                        try
                        {
                            action();
                        }
#pragma warning disable CA1031 // Not swallowed: thrown again on the thread that asked.
                        catch (Exception exception)
#pragma warning restore CA1031
                        {
                            failure = ExceptionDispatchInfo.Capture(exception);
                        }
                    },
                    size);
                thread.Start();
                thread.Join();
                failure?.Throw();
            }
            finally
            {
                _current = outer;
            }
        }

        private static StrongBox<int> Measure(Compilation compilation)
        {
            var depth = DepthOf(compilation);

            // A stack size is an int. Past it, 131,071 levels at 16 KB a level, the checked conversion throws inside the action; the
            // compiler reports that as AD0001, a warning: the findings are missing, and the build does not fail by that alone. The code
            // is never walked on a stack smaller than asked for.
            return new StrongBox<int>(depth <= ShallowLevels ? 0 : checked((int)((long)depth * BytesPerLevel)));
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
    }
}
