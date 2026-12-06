using System;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>The ugg command: report, baseline, prove.</summary>
    internal static class Program
    {
        private static int Main(string[] args)
        {
            Console.Error.WriteLine("usage: ugg report|baseline|prove <path>");
            _ = args;
            return 2;
        }
    }
}
