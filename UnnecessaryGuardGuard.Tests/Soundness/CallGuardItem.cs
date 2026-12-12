namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A guard written as a statement that throws when it fails, such as <c>ArgumentNullException.ThrowIfNull(x)</c>; its one part is the whole call.</summary>
    internal sealed class CallGuardItem : ProgramItem
    {
        public CallGuardItem(string callText) => CallText = callText;

        public string CallText { get; }
    }
}
