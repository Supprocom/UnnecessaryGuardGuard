using System.Globalization;

namespace UnnecessaryGuardGuard.Tests.PublicExamples
{
    /// <summary>One diagnostic of a build, as the build's SARIF error log has it.</summary>
    internal sealed record BuiltFinding(string Id, string Severity, int Line, string Message, string File)
    {
        /// <summary>The line the README shows: ID, severity, line and message.</summary>
        public string PageLine => Id + " " + Severity + " line " + Line.ToString(CultureInfo.InvariantCulture) + ": " + Message;
    }
}
