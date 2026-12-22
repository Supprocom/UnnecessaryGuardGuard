using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>The outcome of testing one part from one state.</summary>
    internal sealed class ProofResult
    {
        /// <summary>Builds a result.</summary>
        /// <param name="status">What was found.</param>
        /// <param name="coverer">The words naming what covers the part, when it is covered.</param>
        /// <param name="basis">The state the part was tested from.</param>
        /// <param name="guard">The later guard that covers the part, when one does.</param>
        public ProofResult(ProofStatus status, string? coverer, FactState basis, Guards.GuardSite? guard = null)
        {
            Status = status;
            Coverer = coverer ?? string.Empty;
            Basis = basis;
            Guard = guard;
        }

        /// <summary>What was found.</summary>
        public ProofStatus Status { get; }

        /// <summary>The words naming what covers the part.</summary>
        public string Coverer { get; }

        /// <summary>The state the part was tested from.</summary>
        public FactState Basis { get; }

        /// <summary>The later guard that covers the part, or null.</summary>
        public Guards.GuardSite? Guard { get; }
    }
}
