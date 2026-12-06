using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// Generates a deterministic code base for the cost lane: classes of mixed method shapes, about one guard per 60 lines,
    /// a few override blocks. The same seed gives the same text.
    /// </summary>
    internal static class CostSourceGenerator
    {
        private const string OverrideBlock =
            "        // UGG override: UGG3103\n"
            + "        // Guard: refuses null.\n"
            + "        // From: callers.\n"
            + "        // Not fixed there: unknown callers.\n"
            + "        // Proof: Tests.Proves\n"
            + "        // Trace: none.\n";

        private const string CommonFile =
            "namespace Gen\n{\n    public sealed class Row\n    {\n        public bool IsPadding { get; set; }\n\n        public int Value { get; set; }\n    }\n}\n";

        public static GeneratedSource Generate(ulong seed, int fileCount, int linesPerFile)
        {
            var random = new SplitMix64(seed);
            var templates = MethodTemplates.All;
            var totalWeight = templates.Sum(t => t.Weight);
            var files = new List<string> { CommonFile };
            var lines = CountLines(CommonFile);
            int guards = 0, overrides = 0, methods = 0, number = 0;
            for (var f = 0; f < fileCount - 1; f++)
            {
                var file = new StringBuilder();
                file.Append("namespace Gen.F").Append(f).Append("\n{\n");
                var fileLines = 2;
                for (var c = 0; fileLines < linesPerFile; c++)
                {
                    var type = new StringBuilder();
                    var typeName = "C" + f + "x" + c;
                    type.Append("    public sealed class ").Append(typeName).Append("\n    {\n");
                    type.Append("        private readonly string _name;\n        private int _count;\n\n");
                    methods++;
                    guards += AppendConstructor(type, typeName, random);

                    for (var m = 0; m < 12; m++)
                    {
                        var template = Pick(templates, totalWeight, random);
                        var text = template.Text.Replace("{n}", (number++).ToString(System.Globalization.CultureInfo.InvariantCulture), System.StringComparison.Ordinal);
                        var block = string.Empty;
                        if (text.Contains("{OV}", System.StringComparison.Ordinal) && random.Next(20) == 0)
                        {
                            block = OverrideBlock;
                            overrides++;
                        }

                        text = text.Replace("{OV}", block, System.StringComparison.Ordinal);
                        type.Append('\n').Append(text).Append('\n');
                        guards += template.Guards;
                        methods++;
                    }

                    type.Append("    }\n\n");
                    file.Append(type);
                    fileLines += CountLines(type.ToString());
                }

                file.Append("}\n");
                var text2 = file.ToString();
                files.Add(text2);
                lines += CountLines(text2);
            }

            return new GeneratedSource(files, lines, guards, overrides, methods);
        }

        /// <summary>Appends a constructor, a guarded one in a third of the classes; returns the guards it holds.</summary>
        private static int AppendConstructor(StringBuilder type, string typeName, SplitMix64 random)
        {
            if (random.Next(3) == 0)
            {
                type.Append("        public ").Append(typeName).Append("(string? name, int count)\n        {\n");
                type.Append("            _name = name ?? throw new System.ArgumentNullException(nameof(name));\n");
                type.Append("            if (count < 0) throw new System.ArgumentOutOfRangeException(nameof(count));\n");
                type.Append("            _count = count;\n        }\n");
                return 2;
            }

            type.Append("        public ").Append(typeName).Append("(string name, int count)\n        {\n");
            type.Append("            _name = name;\n            _count = count;\n        }\n");
            return 0;
        }

        private static MethodTemplate Pick(IReadOnlyList<MethodTemplate> templates, int totalWeight, SplitMix64 random)
        {
            var roll = random.Next(totalWeight);
            foreach (var template in templates)
            {
                roll -= template.Weight;
                if (roll < 0)
                {
                    return template;
                }
            }

            return templates[templates.Count - 1];
        }

        private static int CountLines(string text)
        {
            var count = 0;
            foreach (var c in text)
            {
                if (c == '\n')
                {
                    count++;
                }
            }

            return count;
        }
    }
}
