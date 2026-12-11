using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>One guard found in a member body (spec 2.2).</summary>
    internal sealed class GuardSite
    {
        public GuardSite(
            SyntaxNode node,
            IOperation operation,
            Location location,
            string conditionText,
            GuardKind kind,
            ImmutableArray<IOperation> fireConditionParts,
            bool firesWhenConditionFalse,
            ITypeSymbol? exceptionType,
            ISymbol containingSymbol,
            bool insideBoundary,
            bool exempt,
            SiteColumns columns,
            ThrowHelperSummary? throwHelper = null)
        {
            Columns = columns;
            ThrowHelper = throwHelper;
            Node = node;
            Operation = operation;
            Location = location;
            ConditionText = conditionText;
            Kind = kind;
            FireConditionParts = fireConditionParts;
            FiresWhenConditionFalse = firesWhenConditionFalse;
            ExceptionType = exceptionType;
            ContainingSymbol = containingSymbol;
            InsideBoundary = insideBoundary;
            Exempt = exempt;
        }

        /// <summary>The guard's statement or expression.</summary>
        public SyntaxNode Node { get; }

        /// <summary>The guard's operation (the <c>if</c>, the coalesce, the conditional, the invocation or the catch clause).</summary>
        public IOperation Operation { get; }

        /// <summary>Where UGG3101-UGG3106 is reported.</summary>
        public Location Location { get; }

        /// <summary>The text the site hash is made from (the site's identity in <c>ugg report --sites</c>).</summary>
        public string ConditionText { get; }

        public GuardKind Kind { get; }

        /// <summary>
        /// The top-level <c>||</c> parts of the condition under which the diverting branch runs. When
        /// <see cref="FiresWhenConditionFalse"/> is set these are the parts of the original condition. For a coalesce, a
        /// helper call or a clamp call the parts hold the value operand or the invocation; for a catch they are empty.
        /// </summary>
        public ImmutableArray<IOperation> FireConditionParts { get; }

        /// <summary>True when the diverting branch runs on the false side of the condition.</summary>
        public bool FiresWhenConditionFalse { get; }

        /// <summary>The thrown exception type of a refuse guard, when known.</summary>
        public ITypeSymbol? ExceptionType { get; }

        /// <summary>The member whose body holds the guard.</summary>
        public ISymbol ContainingSymbol { get; }

        public bool InsideBoundary { get; }

        /// <summary>The failing, trace and value columns of <c>ugg report --sites</c>.</summary>
        public SiteColumns Columns { get; }

        /// <summary>
        /// For a call of a user throw helper, the helper's summary: its conditions are over the helper's parameters and
        /// <see cref="ThrowHelperSummary.CanFire"/> substitutes the call's arguments. Null for every other guard.
        /// </summary>
        public ThrowHelperSummary? ThrowHelper { get; }

        /// <summary>True when UGG3101-UGG3106 is not raised for this guard (spec 5, "No override needed").</summary>
        public bool Exempt { get; }

        /// <summary>A copy with the exemption decision set.</summary>
        public GuardSite WithExemption(bool exempt) => new(
            Node, Operation, Location, ConditionText, Kind, FireConditionParts, FiresWhenConditionFalse, ExceptionType, ContainingSymbol, InsideBoundary, exempt, Columns, ThrowHelper);
    }
}
