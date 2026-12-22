namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>One part of a guard that the proof found unnecessary.</summary>
    internal sealed class ClassOneFinding
    {
        /// <summary>Builds a finding.</summary>
        public ClassOneFinding(string id, FirePart part, string message, System.Collections.Immutable.ImmutableDictionary<string, string?>? properties = null, System.Collections.Immutable.ImmutableArray<Microsoft.CodeAnalysis.Location> additionalLocations = default)
        {
            AdditionalLocations = additionalLocations.IsDefault ? System.Collections.Immutable.ImmutableArray<Microsoft.CodeAnalysis.Location>.Empty : additionalLocations;
            Properties = properties ?? System.Collections.Immutable.ImmutableDictionary<string, string?>.Empty;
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

        /// <summary>The diagnostic properties of the finding (UGG1003: the C# condition of its covered and its needed arms).</summary>
        public System.Collections.Immutable.ImmutableDictionary<string, string?> Properties { get; }

        /// <summary>The code that never runs (UGG1005), as additional locations of the diagnostic; empty for the others.</summary>
        public System.Collections.Immutable.ImmutableArray<Microsoft.CodeAnalysis.Location> AdditionalLocations { get; }

        /// <summary>The message, with the proof.</summary>
        public string Message { get; }
    }
}
