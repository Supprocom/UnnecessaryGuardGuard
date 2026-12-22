using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>One drop found in a member body (spec 2.3).</summary>
    internal sealed class DropSite
    {
        public DropSite(
            SyntaxNode node,
            IOperation operation,
            Location location,
            string conditionText,
            ImmutableArray<IOperation> conditionParts,
            ISymbol containingSymbol,
            bool insideBoundary,
            SiteColumns columns,
            bool leavesTheMethod)
        {
            Columns = columns;
            LeavesTheMethod = leavesTheMethod;
            Node = node;
            Operation = operation;
            Location = location;
            ConditionText = conditionText;
            ConditionParts = conditionParts;
            ContainingSymbol = containingSymbol;
            InsideBoundary = insideBoundary;
        }

        /// <summary>The <c>if</c> statement.</summary>
        public SyntaxNode Node { get; }

        public IOperation Operation { get; }

        /// <summary>The <c>if</c> statement's condition.</summary>
        public Location Location { get; }

        public string ConditionText { get; }

        /// <summary>The top-level <c>||</c> parts of the condition.</summary>
        public ImmutableArray<IOperation> ConditionParts { get; }

        public ISymbol ContainingSymbol { get; }

        public bool InsideBoundary { get; }

        /// <summary>The branch returns: the rest of the collection is dropped too, not the current element only.</summary>
        public bool LeavesTheMethod { get; }

        /// <summary>The failing, trace and value columns of <c>ugg report --sites</c>.</summary>
        public SiteColumns Columns { get; }
    }
}
