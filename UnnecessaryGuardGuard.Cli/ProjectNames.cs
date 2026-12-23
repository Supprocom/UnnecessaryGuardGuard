using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// How <c>ugg report</c> tells projects of one name apart. Inside the report a project is its full path; its build files and
    /// folders are named <see cref="Key"/>; the user reads the project's name, or its path where another project has the same name.
    /// </summary>
    internal static class ProjectNames
    {
        /// <summary>The MSBuild expression for a project's own file and folder name: its name and a hash of its full path.</summary>
        public const string Key = "$(MSBuildProjectName)-$([MSBuild]::StableStringHash($(MSBuildProjectFullPath)).ToString(\"X8\"))";

        /// <summary>The extension of the file beside a SARIF file that holds the project's full path.</summary>
        public const string PathExtension = ".project";

        /// <summary>The project a SARIF file of the report build is for: its full path, or the name in the file name when no path file is beside it.</summary>
        public static string Of(string sarifFile)
        {
            var pathFile = Path.ChangeExtension(sarifFile, PathExtension);
            return File.Exists(pathFile) ? Path.GetFullPath(File.ReadAllText(pathFile).Trim()) : SarifReader.ProjectOf(sarifFile);
        }

        /// <summary>The <c>project@framework</c> of a SARIF file, with the project as <see cref="Of"/> gives it.</summary>
        public static string CompilationOf(string sarifFile)
        {
            var name = SarifReader.CompilationKeyOf(sarifFile);
            var separator = name.LastIndexOf(SarifReader.FrameworkSeparator);
            return separator < 0 ? Of(sarifFile) : Of(sarifFile) + name.Substring(separator);
        }

        /// <summary>What the user reads for each of these projects. A project given as a name stays that name.</summary>
        public static IReadOnlyDictionary<string, string> Labels(IEnumerable<string> projects, string solutionFolder)
        {
            var labels = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var sameName in projects.Distinct(StringComparer.Ordinal).GroupBy(NameOf, StringComparer.OrdinalIgnoreCase))
            {
                var first = sameName.First();
                var shared = sameName.Any(project => !string.Equals(project, first, StringComparison.Ordinal));
                foreach (var project in sameName)
                {
                    labels[project] = shared && Path.IsPathRooted(project)
                        ? Path.GetRelativePath(solutionFolder, project).Replace('\\', '/')
                        : sameName.Key;
                }
            }

            return labels;
        }

        private static string NameOf(string project) => Path.IsPathRooted(project) ? Path.GetFileNameWithoutExtension(project) : project;
    }
}
