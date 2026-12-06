using System;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>Thrown inside the proof of one guard when its budget of steps is spent; the guard is then unproven.</summary>
    public sealed class ProofBudgetException : Exception
    {
        /// <summary>Builds the exception.</summary>
        public ProofBudgetException()
        {
        }

        /// <summary>Builds the exception with a message.</summary>
        public ProofBudgetException(string message)
            : base(message)
        {
        }

        /// <summary>Builds the exception with a message and the exception that caused it.</summary>
        public ProofBudgetException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
