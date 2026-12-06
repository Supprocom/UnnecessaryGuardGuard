using System.Threading;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// The work limits of the analyzer (spec 14). They are constants of a release, not settings: a setting would let a project
    /// lower them to zero and switch Class 1 off. A limit that is reached never makes an error; the guard is then unproven
    /// and needs its UGG3001 override. The counters tell how often that happened; they are read by tests and measurements only.
    /// </summary>
    internal static class Budgets
    {
        /// <summary>Steps one guard may spend on its Class 1 proof (spec section 3).</summary>
        public const int ClassOneSteps = 5000;

        /// <summary>Most arms of one discriminator (a switch or a chain of tests) the arm analysis follows.</summary>
        public const int PathCap = 64;

        /// <summary>Steps one question to the cross-method facts may use (see <c>CompilationFacts</c>).</summary>
        public const int CrossMethodSteps = 100000;

        private static int _classOneExhausted;
        private static int _pathCapHit;

        /// <summary>Guards whose Class 1 proof ran out of steps, in this process.</summary>
        public static int ClassOneExhausted => Volatile.Read(ref _classOneExhausted);

        /// <summary>Discriminators with more arms than <see cref="PathCap"/>, in this process.</summary>
        public static int PathCapHit => Volatile.Read(ref _pathCapHit);

        public static void CountClassOneExhausted() => Interlocked.Increment(ref _classOneExhausted);

        public static void CountPathCapHit() => Interlocked.Increment(ref _pathCapHit);
    }
}
