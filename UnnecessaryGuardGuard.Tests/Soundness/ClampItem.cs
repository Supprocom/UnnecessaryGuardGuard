namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A local declared from a clamp: <c>Math.Min(x, bound)</c>, <c>Math.Max</c> or <c>Math.Clamp</c>.</summary>
    internal sealed class ClampItem : ProgramItem
    {
        public ClampItem(string declaredType, string name, string clampText, string operandText, string? withoutLower = null, string? withoutUpper = null)
        {
            WithoutLower = withoutLower ?? operandText;
            WithoutUpper = withoutUpper ?? operandText;
            DeclaredType = declaredType;
            Name = name;
            ClampText = clampText;
            OperandText = operandText;
        }

        public string DeclaredType { get; }

        public string Name { get; }

        /// <summary>The whole clamp call, as written.</summary>
        public string ClampText { get; }

        /// <summary>What the declaration holds when the clamp is removed.</summary>
        public string OperandText { get; }

        /// <summary>What the declaration holds when only the lower side of a Clamp is removed.</summary>
        public string WithoutLower { get; }

        /// <summary>What the declaration holds when only the upper side of a Clamp is removed.</summary>
        public string WithoutUpper { get; }
    }
}
