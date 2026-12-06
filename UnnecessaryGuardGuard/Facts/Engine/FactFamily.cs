namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>The kind of numbers a type holds, for the facts that apply to it.</summary>
    internal enum FactFamily
    {
        /// <summary>Anything else: no numeric facts.</summary>
        Other,

        /// <summary>Integers, characters, booleans (0 and 1) and enums.</summary>
        Integer,

        /// <summary>float and double.</summary>
        Float,
    }
}
