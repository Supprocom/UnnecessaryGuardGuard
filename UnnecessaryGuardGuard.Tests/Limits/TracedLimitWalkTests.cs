using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Limits;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    public sealed class TracedLimitWalkTests
    {
        private const string RingSource = """"
            using System.IO;

            public static class RingOfTwelve
            {
                public static void Validate(int value)
                {
                    if (R0(value) is { } refusal)
                        throw new InvalidDataException(refusal);
                }

                private static string? R0(int value)
                {
                    if (value < 1) return "low";
                    if (value == 7) return null;
                    var next = R1(value - 2);
                    return next;
                }

                private static string? R1(int value)
                {
                    if (value < 1) return "low";
                    if (value == 7) return null;
                    var next = R2(value - 2);
                    return next;
                }

                private static string? R2(int value)
                {
                    if (value < 1) return "low";
                    if (value == 7) return null;
                    var next = R3(value - 2);
                    return next;
                }

                private static string? R3(int value)
                {
                    if (value < 1) return "low";
                    if (value == 7) return null;
                    var next = R4(value - 2);
                    return next;
                }

                private static string? R4(int value)
                {
                    if (value < 1) return "low";
                    if (value == 7) return null;
                    var next = R5(value - 2);
                    return next;
                }

                private static string? R5(int value)
                {
                    if (value < 1) return "low";
                    if (value == 7) return null;
                    var next = R6(value - 2);
                    return next;
                }

                private static string? R6(int value)
                {
                    if (value < 1) return "low";
                    if (value == 7) return null;
                    var next = R7(value - 2);
                    return next;
                }

                private static string? R7(int value)
                {
                    if (value < 1) return "low";
                    if (value == 7) return null;
                    var next = R8(value - 2);
                    return next;
                }

                private static string? R8(int value)
                {
                    if (value < 1) return "low";
                    if (value == 7) return null;
                    var next = R9(value - 2);
                    return next;
                }

                private static string? R9(int value)
                {
                    if (value < 1) return "low";
                    if (value == 7) return null;
                    var next = R10(value - 2);
                    return next;
                }

                private static string? R10(int value)
                {
                    if (value < 1) return "low";
                    if (value == 7) return null;
                    var next = R11(value - 2);
                    return next;
                }

                private static string? R11(int value)
                {
                    if (value < 1) return "low";
                    if (value == 7) return null;
                    var next = R0(value - 2);
                    return next;
                }
            }
            """";

        // Twelve methods that call each other in a ring, each with a limit: what is worked out once stays worked out.
        [Fact]
        public async Task ARingOfCallsIsWalkedOnceForAllItsLimitsAsync()
        {
            var asked = 0;
            void Count(ISymbol symbol)
            {
                if (string.Equals(symbol.ContainingType?.Name, "RingOfTwelve", StringComparison.Ordinal))
                {
                    Interlocked.Increment(ref asked);
                }
            }

            TracedLimits.Asking += Count;
            try
            {
                await AnalyzerHarness.RunAsync(RingSource).ConfigureAwait(true);
            }
            finally
            {
                TracedLimits.Asking -= Count;
            }

            // One question a method is 12; a walk for each limit would be 144.
            Assert.InRange(asked, 12, 36);
        }
    }
}
