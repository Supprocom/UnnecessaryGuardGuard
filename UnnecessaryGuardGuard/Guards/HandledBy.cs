namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>How other code handles what a skip bypasses (Overwatch ruling 1, exclusion (i); owner 15 Dec 12:02:10Z), each shown in the code.</summary>
    internal enum HandledBy
    {
        /// <summary>Nothing in the code handles it.</summary>
        None,

        /// <summary>The condition itself tests and fills a set (<c>!seen.Add(x)</c>).</summary>
        SetFilledByTheTest,

        /// <summary>An earlier pass: the condition tests a set, map, array, watermark or flag that the same method (or a callee) fills or advances.</summary>
        StateAdvancedByTheMethod,

        /// <summary>The condition's own call does the work on the input (a method that writes state, called with it).</summary>
        TheConditionDoesTheWork,

        /// <summary>The branch does its own work on the input before it leaves (reports, records, processes).</summary>
        BranchOwnWork,

        /// <summary>A later loop of the same method goes over the same collection and handles the member the condition tests.</summary>
        LaterLoopOverTheSame,

        /// <summary>The input was counted before the exit, and the count is read after the region.</summary>
        CountedBeforeTheExit,

        /// <summary>The condition tests a bit of a mask and the same method sets bits of that mask with <c>|</c> (a bitmask as the earlier-pass set).</summary>
        BitmaskSetByTheMethod,

        /// <summary>A later call in the same method is given the collection the loop goes over, and its callee loops over that parameter.</summary>
        LaterCallIteratesTheSame,

        /// <summary>Code before the loop writes the entries the loop skips (the condition compares the loop variable with an index that those writes use).</summary>
        EntriesWrittenExplicitly,

        /// <summary>Another method of the same type tests the same predicate the condition calls and handles it there (reports, throws, logs or writes).</summary>
        AnotherMethodHandlesTheKind,

        /// <summary>The method is only called from the analysed code, and every caller has already passed the same input to other calls before it calls this one.</summary>
        EveryCallerProcessedItFirst,

        /// <summary>Another loop, in this method or another method of the compilation, goes over the same collection and consumes the elements (emits, adds, writes, hands them on).</summary>
        AnotherLoopConsumesTheElements,
    }
}
