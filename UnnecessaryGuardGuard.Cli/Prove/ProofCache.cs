using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>The proofs that passed, one key per line, in <c>obj/UnnecessaryGuardGuard/proofs.txt</c> of the guard's project.</summary>
    internal sealed class ProofCache
    {
        private readonly HashSet<string> _passed;

        private ProofCache(HashSet<string> passed) => _passed = passed;

        public static string PathFor(string projectDirectory) =>
            Path.Combine(projectDirectory, "obj", "UnnecessaryGuardGuard", "proofs.txt");

        public static ProofCache Load(string projectDirectory)
        {
            var path = PathFor(projectDirectory);
            return Parse(File.Exists(path) ? File.ReadAllText(path) : string.Empty);
        }

        public static ProofCache Parse(string text) =>
            new(new HashSet<string>(text.Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0), StringComparer.Ordinal));

        public bool IsProven(string key) => _passed.Contains(key);

        public void RecordPass(string key) => _passed.Add(key);

        public string Serialize() => string.Concat(_passed.OrderBy(key => key, StringComparer.Ordinal).Select(key => key + "\n"));

        public void Save(string projectDirectory)
        {
            var directory = Path.Combine(projectDirectory, "obj", "UnnecessaryGuardGuard");
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "proofs.txt"), Serialize());
        }
    }
}
