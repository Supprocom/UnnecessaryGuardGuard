namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Another route to the element a skip passes over that UGG cannot decide (Overwatch ruling 21 Dec): the skip is then no proven
    /// loss, so the finding is an Info "consider", not a Warning.
    /// </summary>
    internal enum OtherRoute
    {
        /// <summary>No other route is shown in the code.</summary>
        None,

        /// <summary>An enclosing loop re-runs the skipping loop under a value that changes per outer iteration and that the condition compares with the element.</summary>
        EnclosingLoopRerunsIt,

        /// <summary>An earlier loop of the same method writes the same output containers the bypassed code writes.</summary>
        EarlierLoopWritesTheSameOutputs,

        /// <summary>Every caller calls the method inside a loop that runs until a flag set in the loop stays unchanged.</summary>
        CallerLoopsToFixpoint,

        /// <summary>Another method of the same type loops over the same collection (the same fields and properties).</summary>
        LaterMethodReadsTheSameCollection,
    }
}
