using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// The .NET time limits that end in an exception, so reaching one is thrown (ruling of 23 Dec): each by its exact symbol, with the
    /// sentence of its documentation. A time limit that only returns false or cancels a token is not here.
    /// </summary>
    internal static class ThrowingTimeouts
    {
        public static bool Takes(IMethodSymbol method, IParameterSymbol parameter)
        {
            var type = method.ContainingType;

            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync
            //   "The timeout after which the Task should be faulted with a TimeoutException if it hasn't otherwise completed."
            var waited = method.Name is "WaitAsync" && parameter.Name is "timeout"
                && WellKnown.IsLibraryType(type, "System.Threading.Tasks.Task", "System.Threading.Tasks.Task`1");

            // https://learn.microsoft.com/en-us/dotnet/api/system.text.regularexpressions.regex.matchtimeout
            //   "The regular expression engine throws a RegexMatchTimeoutException exception during its next timing check after the time-out
            //   interval has elapsed."
            var matched = parameter.Name is "matchTimeout" && WellKnown.IsLibraryType(type, "System.Text.RegularExpressions.Regex");
            var generated = parameter.Name is "matchTimeoutMilliseconds"
                && WellKnown.IsLibraryType(type, "System.Text.RegularExpressions.GeneratedRegexAttribute");
            return waited || matched || generated;
        }

        // https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getasync (the request that the property limits)
        //   "TaskCanceledException: .NET Core and .NET 5 and later only: The request failed due to timeout."
        public static bool Is(IPropertySymbol property) =>
            property.Name is "Timeout" && WellKnown.IsLibraryType(property.ContainingType, "System.Net.Http.HttpClient");

        /// <summary>A wait that answers false when its time is up: its false side is where the limit is reached.</summary>
        public static bool AnswersFalse(IMethodSymbol method, IParameterSymbol parameter) =>
            method.ReturnType.SpecialType == SpecialType.System_Boolean
            && parameter.Name is "timeout" or "millisecondsTimeout" or "milliseconds"
            && WellKnown.IsLibraryType(
                method.ContainingType,
                "System.Threading.WaitHandle",
                "System.Threading.SemaphoreSlim",
                "System.Threading.Tasks.Task",
                "System.Threading.Monitor",
                "System.Threading.Thread",
                "System.Threading.ManualResetEventSlim",
                "System.Threading.CountdownEvent",
                "System.Diagnostics.Process");
    }
}
