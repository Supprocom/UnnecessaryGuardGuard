using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>
    /// The deletion test's cache (spec 10.3), one line per defended branch in <c>obj/UnnecessaryGuardGuard/deletions.txt</c> of
    /// the branch's project: <c>identity TAB method hash TAB test;test;...</c>, a test as <c>project|class|method|hash</c>.
    /// </summary>
    internal sealed class DeletionCache
    {
        private const char Field = '\t';
        private const char TestSeparator = ';';
        private const char PartSeparator = '|';
        private readonly Dictionary<string, DeletionEntry> _entries;

        private DeletionCache(Dictionary<string, DeletionEntry> entries, IReadOnlyList<int> malformed, string path)
        {
            _entries = entries;
            Malformed = malformed;
            SourcePath = path;
        }

        /// <summary>The 1-based numbers of the lines that are not in the shape <see cref="Serialize"/> writes. Their sites are not cached: they are tested again.</summary>
        public IReadOnlyList<int> Malformed { get; }

        /// <summary>The file the cache was read from (empty for a cache read from text).</summary>
        public string SourcePath { get; }

        public static string PathFor(string projectDirectory) =>
            Path.Combine(projectDirectory, "obj", "UnnecessaryGuardGuard", "deletions.txt");

        public static DeletionCache Load(string projectDirectory)
        {
            var path = PathFor(projectDirectory);
            return Parse(File.Exists(path) ? File.ReadAllText(path) : string.Empty, path);
        }

        public static DeletionCache Parse(string text, string path = "")
        {
            var entries = new Dictionary<string, DeletionEntry>(StringComparer.Ordinal);
            var malformed = new List<int>();
            foreach (var (number, line) in text.Split('\n').Select((l, i) => (Number: i + 1, Line: l.TrimEnd('\r'))).Where(l => l.Line.Length > 0))
            {
                var fields = line.Split(Field);

                // UGG override: UGG7001
                // Why: the field count Serialize writes (identity, method hash, tests: DeletionCache.cs:98); round-trip test DeletionCacheTests.ASavedCacheReadsBackWithNoMalformedLine
                if (fields.Length != 3)
                {
                    malformed.Add(number);
                    continue;
                }

                var red = ImmutableArray.CreateBuilder<RedTest>();
                var wellFormed = true;
                foreach (var test in fields[2].Split(TestSeparator, StringSplitOptions.RemoveEmptyEntries))
                {
                    var parts = test.Split(PartSeparator);
                    if (parts.Length == 4)
                    {
                        red.Add(new RedTest(parts[0], parts[1], parts[2], parts[3]));
                    }
                    else
                    {
                        wellFormed = false;
                    }
                }

                if (wellFormed)
                {
                    entries[fields[0]] = new DeletionEntry(fields[0], fields[1], red.ToImmutable());
                }
                else
                {
                    malformed.Add(number);
                }
            }

            return new DeletionCache(entries, malformed, path);
        }

        public DeletionEntry? Find(string identity) => _entries.TryGetValue(identity, out var entry) ? entry : null;

        /// <summary>Replaces the whole content: only the given entries stay.</summary>
        public void ReplaceAll(IEnumerable<DeletionEntry> entries)
        {
            _entries.Clear();
            foreach (var entry in entries)
            {
                _entries[entry.Identity] = entry;
            }
        }

        public string Serialize() => string.Concat(_entries.Values
            .OrderBy(e => e.Identity, StringComparer.Ordinal)
            .Select(e => string.Join(Field, e.Identity, e.MethodHash, string.Join(TestSeparator, e.Red.Select(t => string.Join(PartSeparator, t.Project, t.ClassName, t.MethodName, t.Hash)))) + "\n"));

        public void Save(string projectDirectory)
        {
            var directory = Path.Combine(projectDirectory, "obj", "UnnecessaryGuardGuard");
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "deletions.txt"), Serialize());
        }

        /// <summary>
        /// The tests a cached branch reruns: those that went red last time and whose method is unchanged, provided the
        /// branch's containing method is unchanged too. Empty means the branch runs the whole referencing test projects: it is
        /// new, changed, undefended last time, or none of its red tests is left as it was.
        /// </summary>
        /// <param name="entry">The cached entry for the branch's identity, if any.</param>
        /// <param name="methodHash">The hash of the branch's containing method now.</param>
        /// <param name="currentTestHash">The hash of a test method now, or null when it no longer exists.</param>
        public static ImmutableArray<RedTest> SelectTests(DeletionEntry? entry, string methodHash, Func<RedTest, string?> currentTestHash)
        {
            if (entry is null || !string.Equals(entry.MethodHash, methodHash, StringComparison.Ordinal))
            {
                return ImmutableArray<RedTest>.Empty;
            }

            return entry.Red.Where(test => string.Equals(currentTestHash(test), test.Hash, StringComparison.Ordinal)).ToImmutableArray();
        }
    }
}
