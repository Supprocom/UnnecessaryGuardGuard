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
        public FactDefinition(IOperation expression, ImmutableArray<TrackedValue> reads)
        {
            Expression = expression;
            Reads = reads;
        }

        /// <summary>The assigned expression.</summary>
        public IOperation Expression { get; }

        /// <summary>The tracked values the expression reads, including the arrays and indexes of elements.</summary>
        public ImmutableArray<TrackedValue> Reads { get; }
    }
}
