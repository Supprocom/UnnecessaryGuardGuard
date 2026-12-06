using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>Writes generated programs as C#, remembering where each part of each guard stands.</summary>
    internal static class ProgramRenderer
    {
        private const string Prelude = """
            using System;
            using System.Text;

            public static class Generated
            {
                private static string Fmt(float[] values, int valid)
                {
                    var text = new StringBuilder();
                    text.Append(valid);
                    foreach (float value in values) { text.Append(',').Append(BitConverter.DoubleToInt64Bits(value)); }
                    return text.ToString();
                }

                private static string Fmt(double[] values, int valid)
                {
                    var text = new StringBuilder();
                    text.Append(valid);
                    foreach (double value in values) { text.Append(',').Append(BitConverter.DoubleToInt64Bits(value)); }
                    return text.ToString();
                }

            """;

        /// <summary>A class of several programs; <paramref name="spans"/> receives where each guard part stands.</summary>
        public static string RenderBatch(IReadOnlyList<ProgramSpec> programs, List<PartSpan> spans)
        {
            var text = new StringBuilder(Prelude);
            foreach (ProgramSpec program in programs)
            {
                Render(text, program, edit: null, spans);
            }

            text.Append("}\n");
            return text.ToString();
        }

        /// <summary>A class with one program, with one guard edited.</summary>
        public static string RenderSingle(ProgramSpec program, ProgramEdit edit)
        {
            var text = new StringBuilder(Prelude);
            Render(text, program, edit, spans: null);
            text.Append("}\n");
            return text.ToString();
        }

        private static void Render(StringBuilder text, ProgramSpec program, ProgramEdit? edit, List<PartSpan>? spans)
        {
            string type = program.ElementType;
            text.Append("    public static string ").Append(program.Name).Append('(').Append(type).Append("[] a, ").Append(type).Append("[] b, int[] k, int op)\n    {\n");
            text.Append("        int valid = 1;\n        ").Append(type).Append("[] result = new ").Append(type).Append("[a.Length];\n");
            text.Append("        for (int i = 0; i < a.Length; i++)\n        {\n");
            int guardIndex = 0;
            int clampIndex = 0;
            foreach (ProgramItem item in program.Items)
            {
                switch (item)
                {
                    case DeclareItem declare:
                        text.Append("            ").Append(type).Append(' ').Append(declare.Name).Append(" = ").Append(declare.Expression).Append(";\n");
                        break;
                    case OpcodeItem opcode:
                        RenderOpcode(text, type, opcode);
                        break;
                    case ClampItem clamp:
                        RenderClamp(text, program, clamp, clampIndex, edit, spans);
                        clampIndex++;
                        break;
                    case StoreItem store:
                        text.Append("            result[i] = ").Append(store.Name).Append(";\n");
                        break;
                    case GuardItem guard:
                        RenderGuard(text, program, guard, guardIndex, edit, spans);
                        guardIndex++;
                        break;
                    default:
                        break;
                }
            }

            text.Append("        }\n\n        return Fmt(result, valid);\n    }\n\n");
        }

        private static void RenderClamp(StringBuilder text, ProgramSpec program, ClampItem clamp, int clampIndex, ProgramEdit? edit, List<PartSpan>? spans)
        {
            text.Append("            ").Append(clamp.DeclaredType).Append(' ').Append(clamp.Name).Append(" = ");
            if (edit?.RemovedClamp == clampIndex)
            {
                text.Append(edit.RemovedClampSide switch
                {
                    ClampSide.Lower => clamp.WithoutLower,
                    ClampSide.Upper => clamp.WithoutUpper,
                    _ => clamp.OperandText,
                });
            }
            else
            {
                spans?.Add(new PartSpan(program, -1, clampIndex, text.Length, clamp.ClampText.Length));
                text.Append(clamp.ClampText);
            }

            text.Append(";\n");
        }

        private static void RenderOpcode(StringBuilder text, string type, OpcodeItem item)
        {
            text.Append("            ").Append(type).Append(' ').Append(item.Name).Append(" = op switch\n            {\n");
            for (int arm = 0; arm < item.Opcodes.Count; arm++)
            {
                text.Append("                ").Append(item.Opcodes[arm].ToString(CultureInfo.InvariantCulture)).Append(" => ").Append(item.Expressions[arm]).Append(",\n");
            }

            text.Append("                _ => throw new ArgumentException(\"op\"),\n            };\n");
        }

        private static void RenderGuard(StringBuilder text, ProgramSpec program, GuardItem guard, int guardIndex, ProgramEdit? edit, List<PartSpan>? spans)
        {
            bool edited = edit is not null && edit.GuardIndex == guardIndex;
            if (!edited || edit is null)
            {
                RenderCondition(text, program, guard, guardIndex, spans, kept: null);
                return;
            }

            var kept = Enumerable.Range(0, guard.Parts.Count).Where(index => !edit.RemovedParts.Contains(index)).ToList();
            if (edit.OnlyWhen is null)
            {
                if (kept.Count > 0)
                {
                    RenderCondition(text, program, guard, guardIndex, spans, kept);
                }

                return;
            }

            string all = string.Join(" || ", guard.Parts);
            string rest = string.Join(" || ", kept.Select(index => guard.Parts[index]));
            string condition = kept.Count == 0
                ? "!(" + edit.OnlyWhen + ") && (" + all + ")"
                : "(" + edit.OnlyWhen + ") ? (" + rest + ") : (" + all + ")";
            text.Append("            if (").Append(condition).Append(") ").Append(guard.Action).Append('\n');
        }

        private static void RenderCondition(StringBuilder text, ProgramSpec program, GuardItem guard, int guardIndex, List<PartSpan>? spans, List<int>? kept)
        {
            text.Append("            if (");
            IEnumerable<int> indexes = kept ?? Enumerable.Range(0, guard.Parts.Count).ToList();
            bool first = true;
            foreach (int index in indexes)
            {
                if (!first)
                {
                    text.Append(" || ");
                }

                first = false;
                spans?.Add(new PartSpan(program, guardIndex, index, text.Length, guard.Parts[index].Length));
                text.Append(guard.Parts[index]);
            }

            text.Append(") ").Append(guard.Action).Append('\n');
        }
    }
}
