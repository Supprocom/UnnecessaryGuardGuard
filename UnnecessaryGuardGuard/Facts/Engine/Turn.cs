namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>One piece of work that one thread does while others may wait for it (<see cref="Turns"/>).</summary>
    internal class Turn
    {
        /// <summary>The thread doing the work (<see cref="Turns.Me"/>), or null while nobody does. Read and written under the lock of <see cref="Turns"/>.</summary>
        public object? Owner { get; set; }

        /// <summary>True once the work is over, whether it gave a result or threw.</summary>
        public bool Done { get; set; }
    }
}
