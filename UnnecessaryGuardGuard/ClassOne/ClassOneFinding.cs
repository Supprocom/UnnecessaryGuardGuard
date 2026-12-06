using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>One part of a guard that the proof found unnecessary.</summary>
    internal sealed class ClassOneFinding
    {
        /// <summary>Builds a finding.</summary>
        public ClassOneFinding(string id, SyntaxNode syntax, string message)
        {
            Id = id;
            Syntax = syntax;
            Message = message;
        }

        /// <summary>UGG1001, UGG1002 or UGG1003.</summary>
        public string Id { get; }

        /// <summary>The part, where the finding is reported.</summary>
        public SyntaxNode Syntax { get; }

        /// <summary>The message, with the proof.</summary>
        public string Message { get; }
    }
}
