namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>One part of a guard that the proof found unnecessary.</summary>
    internal sealed class ClassOneFinding
    {
        /// <summary>Builds a finding.</summary>
        public ClassOneFinding(string id, FirePart part, string reason, Removal removal = Removal.None, System.Collections.Immutable.ImmutableDictionary<string, string?>? properties = null, KeptTest? kept = null)
        {
            Properties = properties ?? System.Collections.Immutable.ImmutableDictionary<string, string?>.Empty;
            Id = id;
            Part = part;
            Reason = reason;
            Removal = removal;
            Kept = kept;
        }

        /// <summary>UGG1001, UGG1002 or UGG1003.</summary>
        public string Id { get; }

        /// <summary>The part of the guard.</summary>
        public FirePart Part { get; }

        /// <summary>The part, where the finding is reported.</summary>
        public Microsoft.CodeAnalysis.SyntaxNode Syntax => Part.Syntax;

        /// <summary>The diagnostic properties of the finding (UGG1003: the C# condition of its covered and its needed arms).</summary>
        public System.Collections.Immutable.ImmutableDictionary<string, string?> Properties { get; }

        /// <summary>The message's proof, without what to do about it.</summary>
        public string Reason { get; }

        /// <summary>What the message tells the user to take out.</summary>
        public Removal Removal { get; }

        /// <summary>The guard that still makes a test after the removal, or null.</summary>
        public KeptTest? Kept { get; }
    }
}
