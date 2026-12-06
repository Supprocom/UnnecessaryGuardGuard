using System;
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

        /// <summary>Builds a part.</summary>
        /// <param name="syntax">Where the part is reported.</param>
        /// <param name="text">The part as written.</param>
        /// <param name="source">The operation whose operands the part reads.</param>
        /// <param name="assume">Narrows a state by the part being true or false.</param>
        public FirePart(SyntaxNode syntax, string text, IOperation source, Func<ProofContext, FactState, bool, FactState> assume)
        {
            Syntax = syntax;
            Text = text;
            Source = source;
            _assume = assume;
        }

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
