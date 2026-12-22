#pragma warning disable
namespace UnnecessaryGuardGuard.Guards
{
    // SCRATCH (worker d10), never committed: environment switches for the trace and the rule-off run.
    internal static class D10Scratch
    {
        public static readonly string Filter = System.Environment.GetEnvironmentVariable("UGG_D10_TRACE") ?? "";
        public static readonly bool CheckedLossOff = System.Environment.GetEnvironmentVariable("UGG_D10_CHECKEDLOSS_OFF") == "1";
        public static readonly bool NoDeadRegion = System.Environment.GetEnvironmentVariable("UGG_D10_NO_DEADREGION") == "1";
        public static bool Matches(string name) => Filter.Length > 0 && name.Contains(Filter);
        public static void Log(string text)
        {
            var path = System.Environment.GetEnvironmentVariable("UGG_D10_LOG");
            if (!string.IsNullOrEmpty(path))
            {
                lock (Gate)
                {
                    System.IO.File.AppendAllText(path, "D10 " + text + "\n");
                }
            }
        }

        private static readonly object Gate = new object();
    }
}
