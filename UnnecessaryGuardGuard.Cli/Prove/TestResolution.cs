namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>The outcome of resolving one <c>Proof:</c> name: exactly one test, or the reported problem.</summary>
    internal sealed record TestResolution(string Name, ResolvedTest? Test)
    {
        public bool Resolved => Test is not null;

        /// <summary>The message for a name that resolved to none or to several methods.</summary>
        public string Problem => "Proof names no test: " + Name;
    }
}
