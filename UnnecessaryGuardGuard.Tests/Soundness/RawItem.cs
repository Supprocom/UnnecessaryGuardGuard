namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A statement written out as it stands.</summary>
    internal sealed class RawItem : ProgramItem
    {
        public RawItem(string text) => Text = text;

        public string Text { get; }
    }
}
