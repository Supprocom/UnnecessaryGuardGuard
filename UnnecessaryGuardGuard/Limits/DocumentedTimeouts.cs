using System;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// The timeout parameters whose value 0 or -1 the documentation of the API defines, found by the symbol (the full name of the containing type, the
    /// method and the parameter) and never by a word in a name. Every entry cites its sentence (Microsoft Learn, read 19 Dec 2026). A value no sentence
    /// defines is a limit of the caller's own, and a finding.
    /// </summary>
    internal static class DocumentedTimeouts
    {
        // The value the documentation calls Infinite (Timeout.Infinite): a name for a state, tested only for identity.
        private const long Infinite = -1;

        private sealed record Entry(string Type, string Method, string Parameter, bool MinusOne, bool Zero);

        private static readonly Entry[] Entries =
        {
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.wait
            //   "The number of milliseconds to wait, or Infinite (-1) to wait indefinitely."   (no sentence for 0)
            new("System.Threading.Tasks.Task", "Wait", "millisecondsTimeout", MinusOne: true, Zero: false),
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitall   (same sentence; no sentence for 0)
            new("System.Threading.Tasks.Task", "WaitAll", "millisecondsTimeout", MinusOne: true, Zero: false),
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitany   (same sentence; no sentence for 0)
            new("System.Threading.Tasks.Task", "WaitAny", "millisecondsTimeout", MinusOne: true, Zero: false),
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.delay
            //   "The number of milliseconds to wait before completing the returned task, or -1 to wait indefinitely."   (no sentence for 0)
            new("System.Threading.Tasks.Task", "Delay", "millisecondsDelay", MinusOne: true, Zero: false),
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.waithandle.waitone
            //   "The number of milliseconds to wait, or Infinite (-1) to wait indefinitely."
            //   "If millisecondsTimeout is zero, the method does not block. It tests the state of the wait handle and returns immediately."
            new("System.Threading.WaitHandle", "WaitOne", "millisecondsTimeout", MinusOne: true, Zero: true),
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim.wait
            //   "The number of milliseconds to wait, Infinite (-1) to wait indefinitely, or zero to test the state of the wait handle and return immediately."
            new("System.Threading.SemaphoreSlim", "Wait", "millisecondsTimeout", MinusOne: true, Zero: true),
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.monitor.tryenter
            //   "If the millisecondsTimeout parameter equals Infinite, this method is equivalent to Enter(Object). If millisecondsTimeout equals 0, this method is equivalent to TryEnter(Object)."
            new("System.Threading.Monitor", "TryEnter", "millisecondsTimeout", MinusOne: true, Zero: true),
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.monitor.wait
            //   "If Infinite is specified for the millisecondsTimeout parameter, this method blocks indefinitely unless the holder of the lock calls Pulse or PulseAll.
            //    If millisecondsTimeout equals 0, the thread that calls Wait releases the lock and then immediately enters the ready queue in order to regain the lock."
            new("System.Threading.Monitor", "Wait", "millisecondsTimeout", MinusOne: true, Zero: true),
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.manualreseteventslim.wait
            //   "The number of milliseconds to wait, or Infinite (-1) to wait indefinitely."   (no sentence for 0)
            new("System.Threading.ManualResetEventSlim", "Wait", "millisecondsTimeout", MinusOne: true, Zero: false),
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.countdownevent.wait   (same sentence; no sentence for 0)
            new("System.Threading.CountdownEvent", "Wait", "millisecondsTimeout", MinusOne: true, Zero: false),
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.thread.join
            //   "If Timeout.Infinite is specified for the millisecondsTimeout parameter, this method behaves identically to the Join() method overload, except for the return value."
            new("System.Threading.Thread", "Join", "millisecondsTimeout", MinusOne: true, Zero: false),
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.thread.sleep
            //   "You can specify Timeout.Infinite for the millisecondsTimeout parameter to suspend the thread indefinitely."
            //   "If the value of the millisecondsTimeout argument is zero, the thread relinquishes the remainder of its time slice to any thread of equal priority that is ready to run."
            new("System.Threading.Thread", "Sleep", "millisecondsTimeout", MinusOne: true, Zero: true),
            // https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.process.waitforexit
            //   "A value of 0 specifies an immediate return, and a value of -1 specifies an infinite wait."
            new("System.Diagnostics.Process", "WaitForExit", "milliseconds", MinusOne: true, Zero: true),
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.timer.-ctor
            //   dueTime: "Specify Infinite to prevent the timer from starting. Specify zero (0) to start the timer immediately."
            //   period: "Specify Infinite to disable periodic signaling."
            new("System.Threading.Timer", ".ctor", "dueTime", MinusOne: true, Zero: true),
            new("System.Threading.Timer", ".ctor", "period", MinusOne: true, Zero: false),
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.timer.change
            //   dueTime: "Specify Infinite to prevent the timer from restarting. Specify zero (0) to restart the timer immediately."
            //   period: "If period is zero (0) or Timeout.Infinite, and dueTime is not Timeout.Infinite, the callback method is invoked once; the periodic behavior of the timer is disabled"
            new("System.Threading.Timer", "Change", "dueTime", MinusOne: true, Zero: true),
            new("System.Threading.Timer", "Change", "period", MinusOne: true, Zero: true),
        };

        /// <summary>True when the documentation of the .NET method that owns <paramref name="parameter"/> defines <paramref name="value"/> (0 or -1) for it.</summary>
        public static bool Defines(IParameterSymbol parameter, long value)
        {
            if (parameter.Type.SpecialType is not (SpecialType.System_Int32 or SpecialType.System_Int64)
                || parameter.ContainingSymbol is not IMethodSymbol { ContainingType: { } owner } method)
            {
                return false;
            }

            var ownerName = LimitNames.QualifiedName(owner);
            foreach (var entry in Entries)
            {
                if (string.Equals(entry.Type, ownerName, StringComparison.Ordinal)
                    && string.Equals(entry.Method, method.Name, StringComparison.Ordinal)
                    && string.Equals(entry.Parameter, parameter.Name, StringComparison.Ordinal)
                    && (value == 0 ? entry.Zero : value == Infinite && entry.MinusOne))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
