using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>Copies a solution's folder to a fresh temporary folder, so rewrites never touch the original (spec 10.3).</summary>
    internal static class SolutionCopy
    {
        private static readonly HashSet<string> SkippedFolders = new(StringComparer.OrdinalIgnoreCase) { "bin", "obj", ".git" };

        /// <summary>Creates a new empty folder under the system temp directory and returns its path.</summary>
        public static string NewTemporaryFolder() =>
            Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "ugg-prove-" + Guid.NewGuid().ToString("N"))).FullName;

        /// <summary>Copies every file under <paramref name="source"/> except those below a <c>bin</c>, <c>obj</c> or <c>.git</c> folder.</summary>
        public static void Copy(string source, string destination)
        {
            foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
            {
                var relative = Path.GetRelativePath(source, file);
                if (IsSkipped(relative))
                {
                    continue;
                }

                var target = Path.Combine(destination, relative);
                Directory.CreateDirectory(Path.GetFullPath(Path.Combine(target, "..")));
                File.Copy(file, target, overwrite: true);
            }
        }

        /// <summary>
        /// Copies the global.json the SDK finds from <paramref name="solutionDirectory"/> into the root of the copy when it lies above that
        /// folder (a repository root's global.json), so the SDK, which walks up from the copy, reads the same file as it does from the original.
        /// </summary>
        public static void CopyGoverningGlobalJson(string solutionDirectory, string destination)
        {
            for (var directory = new DirectoryInfo(solutionDirectory); directory is not null; directory = directory.Parent)
            {
                var path = Path.Combine(directory.FullName, "global.json");
                if (File.Exists(path))
                {
                    if (!string.Equals(Path.TrimEndingDirectorySeparator(directory.FullName), Path.TrimEndingDirectorySeparator(Path.GetFullPath(solutionDirectory)), StringComparison.Ordinal))
                    {
                        File.Copy(path, Path.Combine(destination, "global.json"), overwrite: true);
                    }

                    return;
                }
            }
        }

        /// <summary>True when a relative path has a skipped folder among its directories.</summary>
        // UGG override: UGG7001
        // Why: drops the file name from a path: path structure, not a bound
        public static bool IsSkipped(string relativePath) =>
            relativePath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).SkipLast(1).Any(SkippedFolders.Contains);
    }
}
