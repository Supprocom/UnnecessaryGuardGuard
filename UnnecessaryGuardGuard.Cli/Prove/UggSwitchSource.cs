namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>The file added to each rewritten project: <c>UggSwitch.Off(N)</c> is true only when <c>UGG_SWITCH_OFF</c> equals N.</summary>
    internal static class UggSwitchSource
    {
        public const string FileName = "UggSwitch.g.cs";

        public const string Text =
            "// Added by 'ugg prove' to a temporary copy. Never part of the repository.\n"
            + "internal static class UggSwitch\n"
            + "{\n"
            + "    private static readonly int Selected = Read();\n"
            + "\n"
            + "    internal static bool Off(int number) => Selected == number;\n"
            + "\n"
            + "    private static int Read() =>\n"
            + "        int.TryParse(global::System.Environment.GetEnvironmentVariable(\"UGG_SWITCH_OFF\"), global::System.Globalization.NumberStyles.Integer, global::System.Globalization.CultureInfo.InvariantCulture, out var value) ? value : -1;\n"
            + "}\n";
    }
}
