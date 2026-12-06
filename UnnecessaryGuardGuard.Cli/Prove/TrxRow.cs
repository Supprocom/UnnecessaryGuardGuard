namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>One result of a TRX file, joined to its test definition.</summary>
    internal sealed record TrxRow(string ClassName, string MethodName, string Outcome);
}
