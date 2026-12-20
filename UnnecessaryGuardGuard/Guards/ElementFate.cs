namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>What becomes of a loop element that a <c>continue</c> skips (drop rules D1/D2, exclusion (i); Overwatch ruling 18:48Z).</summary>
    internal enum ElementFate
    {
        /// <summary>Nothing consumes it and nothing counts it into a print, log or throw: a loss.</summary>
        Lost,

        /// <summary>The skipping branch itself emits, adds, stores or writes the element.</summary>
        ConsumedByTheBranch,

        /// <summary>A sibling statement or arm of the same loop body consumes it.</summary>
        ConsumedBySibling,

        /// <summary>Another loop of the method, or another method of the compilation, goes over the same collection and consumes its elements.</summary>
        ConsumedByAnotherLoop,

        /// <summary>Counted, logged or stored, then printed, logged or thrown (the 15 Dec count rule).</summary>
        TracedByCount,
    }
}
