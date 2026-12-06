using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>The guards found in one operation block of a member.</summary>
    internal sealed class GuardBlock
    {
        public GuardBlock(IOperation block, ISymbol owner, ImmutableArray<GuardSite> guards)
        {
            Block = block;
            Owner = owner;
            Guards = guards;
        }

        public IOperation Block { get; }

        public ISymbol Owner { get; }

        public ImmutableArray<GuardSite> Guards { get; }

        /// <summary>The span of the condition a guard tests, or of the guard itself when it has no separate condition.</summary>
        public static Microsoft.CodeAnalysis.Text.TextSpan ConditionSpan(GuardSite guard) =>
            guard.Operation is IConditionalOperation conditional ? conditional.Condition.Syntax.Span : guard.Node.Span;

        /// <summary>True when the guard is inside a lambda or local function of the block (a body of its own).</summary>
        public static bool IsNested(GuardSite guard)
        {
            for (var parent = guard.Operation.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
