using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// Stack-safe iterative traversal helpers over <see cref="IOperation"/> trees so deep left-deep
    /// binary chains do not recurse per operand or allocate iterator state machines.
    /// </summary>
    internal static class OperationWalk
    {
        /// <summary>Visitor callback invoked in pre-order; return <see langword="false"/> to stop early.</summary>
        public delegate bool Visitor<TState>(IOperation node, ref TState state);

        /// <summary>Visits <paramref name="root"/> and its descendants in left-to-right pre-order without recursion.</summary>
        public static void Visit<TState>(IOperation root, ref TState state, Visitor<TState> visitor)
        {
            if (root.ChildOperations.Count == 0)
            {
                _ = visitor(root, ref state);
                return;
            }

            var stack = new List<IOperation> { root };
            while (stack.Count > 0)
            {
                int last = stack.Count - 1;
                IOperation node = stack[last];
                stack.RemoveAt(last);
                if (!visitor(node, ref state))
                {
                    return;
                }

                if (node.ChildOperations.Count > 0)
                {
                    PushChildrenReversed(stack, node);
                }
            }
        }

        /// <summary>Appends <paramref name="node"/>'s children to <paramref name="stack"/> in reverse order so popping visits left-to-right.</summary>
        public static void PushChildrenReversed(List<IOperation> stack, IOperation node)
        {
            int start = stack.Count;
            foreach (IOperation child in node.ChildOperations)
            {
                stack.Add(child);
            }

            for (int lo = start, hi = stack.Count - 1; lo < hi; lo++, hi--)
            {
                IOperation temp = stack[lo];
                stack[lo] = stack[hi];
                stack[hi] = temp;
            }
        }
    }
}
