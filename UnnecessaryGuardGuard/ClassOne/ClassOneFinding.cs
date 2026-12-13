namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>One part of a guard that the proof found unnecessary.</summary>
    internal sealed class ClassOneFinding
    {
        /// <summary>Builds a finding.</summary>
        public ClassOneFinding(string id, FirePart part, string message)
        {
            Id = id;
            Part = part;
            Message = message;
        }

        /// <summary>UGG1001, UGG1002 or UGG1003.</summary>
        public string Id { get; }

        /// <summary>The part of the guard.</summary>
        public FirePart Part { get; }

        /// <summary>The part, where the finding is reported.</summary>
        public Microsoft.CodeAnalysis.SyntaxNode Syntax => Part.Syntax;

        /// <summary>The message, with the proof.</summary>
        public string Message { get; }
    }
}
