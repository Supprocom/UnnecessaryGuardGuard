using System;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// One part of the condition under which a guard fires: the guard fires when any of its parts is true. The
    /// part knows how to narrow a state by its own truth.
    /// </summary>
    internal sealed class FirePart
    {
        private readonly Func<ProofContext, FactState, bool, FactState> _assume;
        private readonly Func<MethodFacts, FactState, IEnumerable<IOperation>?>? _deciding;

        /// <summary>Builds a part.</summary>
        /// <param name="syntax">Where the part is reported.</param>
        /// <param name="text">The part as written.</param>
        /// <param name="source">The operation whose operands the part reads.</param>
        /// <param name="assume">Narrows a state by the part being true or false.</param>
        /// <param name="operands">The values the part compares or tests; the operation itself when it is none of those.</param>
        /// <param name="deciding">
        /// The operands whose facts alone make the part impossible, or null when they do not: a proof that needs the state's other
        /// facts (a relation between two values) is not one the operands decide.
        /// </param>
        public FirePart(
            SyntaxNode syntax,
            string text,
            IOperation source,
            Func<ProofContext, FactState, bool, FactState> assume,
            IReadOnlyList<IOperation>? operands = null,
            Func<MethodFacts, FactState, IEnumerable<IOperation>?>? deciding = null)
        {
            Syntax = syntax;
            Text = text;
            Source = source;
            _assume = assume;
            _deciding = deciding;
            Operands = operands ?? new[] { source };
        }

        /// <summary>The values the part compares or tests.</summary>
        public IReadOnlyList<IOperation> Operands { get; }

        /// <summary>The operands whose facts alone make the part impossible in a state, or null when they do not.</summary>
        public IEnumerable<IOperation>? Deciding(MethodFacts facts, FactState state) => _deciding?.Invoke(facts, state);

        /// <summary>Where the part is reported.</summary>
        public SyntaxNode Syntax { get; }

        /// <summary>The part as written.</summary>
        public string Text { get; }

        /// <summary>The operation whose operands the part reads.</summary>
        public IOperation Source { get; }

        /// <summary>The state when the part is true (<paramref name="truth"/>) or false.</summary>
        public FactState Assume(ProofContext context, FactState state, bool truth) => _assume(context, state, truth);
    }
}
