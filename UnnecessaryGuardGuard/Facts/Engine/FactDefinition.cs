using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// How a tracked value was computed: the expression assigned to it and the tracked values the expression reads.
    /// While none of the reads is written, narrowing a read narrows the value too.
    /// </summary>
    internal sealed class FactDefinition
    {
        /// <summary>Builds a definition.</summary>
        public FactDefinition(IOperation expression, ImmutableArray<TrackedValue> reads, bool nonFiniteOnly = false)
        {
            Expression = expression;
            Reads = reads;
            NonFiniteOnly = nonFiniteOnly;
        }

        /// <summary>The assigned expression.</summary>
        public IOperation Expression { get; }

        /// <summary>The tracked values the expression reads, including the arrays and indexes of elements.</summary>
        public ImmutableArray<TrackedValue> Reads { get; }

        /// <summary>True when only IEEE 754 non-finiteness propagates from operands to the defined value (e.g. after a potentially aliasing span store).</summary>
        public bool NonFiniteOnly { get; }

        /// <summary>A copy of this definition restricted to propagating non-finite float classes only.</summary>
        public FactDefinition AsNonFiniteOnly() => NonFiniteOnly ? this : new FactDefinition(Expression, Reads, nonFiniteOnly: true);
    }
}
