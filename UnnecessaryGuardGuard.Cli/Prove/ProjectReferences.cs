using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>Which test projects reference a project, directly or through others.</summary>
    internal static class ProjectReferences
    {
        public static ImmutableArray<LoadedProject> TestProjectsReferencing(LoadedProject project, IReadOnlyList<LoadedProject> all)
        {
            var byAssembly = all
                .GroupBy(p => p.Compilation.AssemblyName ?? p.Name, StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
            var memo = new Dictionary<string, bool>(StringComparer.Ordinal);
            var target = project.Compilation.AssemblyName ?? project.Name;
            return all
                .Where(p => p.Packages.IsTestProject && Reaches(p, target, byAssembly, memo, new HashSet<string>(StringComparer.Ordinal)))
                .ToImmutableArray();
        }

        private static bool Reaches(LoadedProject from, string target, Dictionary<string, LoadedProject> byAssembly, Dictionary<string, bool> memo, HashSet<string> path)
        {
            var name = from.Compilation.AssemblyName ?? from.Name;
            if (memo.TryGetValue(name, out var known))
            {
                return known;
            }

            if (!path.Add(name))
            {
                return false;
            }

            var result = false;
            foreach (var reference in from.Compilation.References.OfType<CompilationReference>())
            {
                var dependency = reference.Compilation.AssemblyName ?? string.Empty;
                if (string.Equals(dependency, target, StringComparison.Ordinal)
                    || (byAssembly.TryGetValue(dependency, out var next) && Reaches(next, target, byAssembly, memo, path)))
                {
                    result = true;
                    break;
                }
            }

            path.Remove(name);
            memo[name] = result;
            return result;
        }
    }
}
