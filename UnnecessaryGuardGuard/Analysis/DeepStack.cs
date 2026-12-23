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
    /// sets anything of the thread (limits, dial counter, footprint), so nothing has to be carried over. Nothing is left out at any
    /// depth.
    /// </summary>
    internal static class DeepStack
    {
        // UGG override: UGG7001
        // Why: the source of the 200 is the stack of a compiler thread on Windows, 1.5 MB: code this shallow leaves over 7 KB of it for every level. It only chooses the thread an action runs on; no finding depends on it.
        private const int ShallowLevels = 200;

        // UGG override: UGG7001
        // Why: the source of the 16 is room for the walkers' frames of one level of a tree, many times what the deepest takes; the stack is reserved, and only the used part takes memory. No finding depends on it.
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

            // A stack size is an int. Past it (about 2 GB, a tree millions of levels deep) the conversion throws, and the build fails
            // with that error: the code is never walked on too small a stack and never left out.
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
