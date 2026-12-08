using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace UnnecessaryGuardGuard.Tests.Harness
{
    /// <summary>
    /// Timings of two variants measured in rotation (A B A B ...), so a disturbance on a shared machine falls on both sides of
    /// a pair alike. Each pair is compared within itself: the lanes judge the median of the per-pair figures, and the report
    /// shows the plain minimum of each side, the process CPU time beside the wall time, and the load average of each round.
    /// </summary>
    internal sealed class TimedPairs
    {
        private readonly List<Round> _rounds = new();

        public int Count => _rounds.Count;

        /// <summary>The one-minute load average where the system reports one (Linux), or null.</summary>
        public static double? LoadAverage()
        {
            const string path = "/proc/loadavg";
            return File.Exists(path) && double.TryParse(File.ReadAllText(path).Split(' ')[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double load) ? load : null;
        }

        /// <summary>
        /// The CPU seconds (user and system) of this process's finished child processes where the system reports them
        /// (Linux, <c>/proc/self/stat</c> fields cutime and cstime, in clock ticks of 1/100 s), or null.
        /// </summary>
        public static double? ChildCpuSeconds()
        {
            const string path = "/proc/self/stat";
            if (!File.Exists(path))
            {
                return null;
            }

            string stat = File.ReadAllText(path);
            string[] fields = stat.Substring(stat.LastIndexOf(')') + 2).Split(' ');
            return (long.Parse(fields[13], CultureInfo.InvariantCulture) + long.Parse(fields[14], CultureInfo.InvariantCulture)) / 100.0;
        }

        /// <summary>The CPU seconds this process has used, over all its threads.</summary>
        public static double OwnCpuSeconds() => System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

        public void Add(double aWall, double bWall, double? aCpu, double? bCpu) =>
            _rounds.Add(new Round(aWall, bWall, aCpu, bCpu, LoadAverage()));

        /// <summary>The median, over the pairs, of a figure computed within each pair.</summary>
        public double MedianOf(Func<double, double, double> perPair) => Median(_rounds.Select(round => perPair(round.AWall, round.BWall)).ToList());

        public double MinimumA => _rounds.Min(round => round.AWall);

        public double MinimumB => _rounds.Min(round => round.BWall);

        /// <summary>The rounds and the summary, one line each.</summary>
        public string Describe(string a, string b)
        {
            var text = new StringBuilder();
            for (int index = 0; index < _rounds.Count; index++)
            {
                Round round = _rounds[index];
                text.AppendLine(CultureInfo.InvariantCulture, $"round {index + 1}: {a} wall {round.AWall:F2} s, CPU {Number(round.ACpu)}; {b} wall {round.BWall:F2} s, CPU {Number(round.BCpu)}; wall ratio {b}/{a} {round.BWall / round.AWall:F2}; load {Number(round.Load)}");
            }

            text.AppendLine(CultureInfo.InvariantCulture, $"{_rounds.Count} rotated pairs: median of per-pair wall ratios {b}/{a} {MedianOf((x, y) => y / x):F2}; minimum wall {a} {MinimumA:F2} s, {b} {MinimumB:F2} s");
            return text.ToString();
        }

        private static string Number(double? value) => value is { } known ? known.ToString("F2", CultureInfo.InvariantCulture) : "not reported by this system";

        private static double Median(List<double> values)
        {
            values.Sort();
            return values.Count % 2 == 1 ? values[values.Count / 2] : (values[(values.Count / 2) - 1] + values[values.Count / 2]) / 2;
        }

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Auto)]
        private readonly record struct Round(double AWall, double BWall, double? ACpu, double? BCpu, double? Load);
    }
}
