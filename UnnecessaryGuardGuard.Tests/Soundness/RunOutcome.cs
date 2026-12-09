using System;
using System.Collections.Generic;
using System.Linq;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>The result of running one generated program on one input, with its recorded side effects and guard probe.</summary>
    internal sealed class RunOutcome
    {
        public RunOutcome(string? exceptionType, string returnValue, IReadOnlyList<string> sideEffects, bool guardFired)
        {
            ExceptionType = exceptionType;
            ReturnValue = returnValue;
            SideEffects = sideEffects;
            GuardFired = guardFired;
        }

        public string? ExceptionType { get; }

        public string ReturnValue { get; }

        public IReadOnlyList<string> SideEffects { get; }

        public bool GuardFired { get; }

        /// <summary>
        /// Answer 3 Class 2 check:
        /// (a) when the original completes without the guard failing, the fixed program completes with identical side effects and return value;
        /// (b) when the original's guard fails, the fixed program fails the same way (same exception type, or same refused/replaced/clamped return value),
        /// and side effects before failure may only be a prefix (fewer because the guard fails earlier).
        /// </summary>
        public bool SatisfiedByClassTwoFix(RunOutcome fixedOutcome, bool guardFailedInOriginal)
        {
            if (!string.Equals(ExceptionType, fixedOutcome.ExceptionType, StringComparison.Ordinal)
                || !string.Equals(ReturnValue, fixedOutcome.ReturnValue, StringComparison.Ordinal))
            {
                return false;
            }

            if (!guardFailedInOriginal)
            {
                return ExceptionType is not null
                    ? IsPrefix(fixedOutcome.SideEffects, SideEffects)
                    : SideEffects.SequenceEqual(fixedOutcome.SideEffects, StringComparer.Ordinal);
            }

            return IsPrefix(fixedOutcome.SideEffects, SideEffects);
        }

        public override string ToString()
        {
            string main = ExceptionType is null ? "return " + ReturnValue : "throws " + ExceptionType;
            return main + " [trace: " + string.Join("->", SideEffects) + "]";
        }

        private static bool IsPrefix(IReadOnlyList<string> candidate, IReadOnlyList<string> full)
        {
            if (candidate.Count > full.Count)
            {
                return false;
            }

            for (int index = 0; index < candidate.Count; index++)
            {
                if (!string.Equals(candidate[index], full[index], StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
