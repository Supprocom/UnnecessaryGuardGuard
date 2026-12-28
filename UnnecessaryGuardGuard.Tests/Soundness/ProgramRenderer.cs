using System;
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
            using System.Collections.Generic;
            using System.Text;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.All)] public sealed class GuardBoundaryAttribute : Attribute { }

                [AttributeUsage(AttributeTargets.All)] public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double lo, double hi) { } }

                [AttributeUsage(AttributeTargets.All)] public sealed class NotEmptyAttribute : Attribute { }

                [AttributeUsage(AttributeTargets.All)] public sealed class FiniteAttribute : Attribute { }

                [AttributeUsage(AttributeTargets.All)] public sealed class PropagatesNonFiniteAttribute : Attribute { }
            }

            public static class Generated
            {
                public static readonly List<string> Trace = new();

                public static bool GuardFired;

                public static readonly HashSet<int> Hits = new();

                public static readonly Dictionary<int, int> HitCounts = new();

                public static readonly Dictionary<int, int> FireCounts = new();

                private static void Hit(int id)
                {
                    Hits.Add(id);
                    HitCounts[id] = HitCounts.GetValueOrDefault(id) + 1;
                }

                private static void FireHit(int id) => FireCounts[id] = FireCounts.GetValueOrDefault(id) + 1;

                private static readonly int[] Digits = { 3, 1, 4, 1, 5, 9, 2, 6 };

                private static void Step(string tag) => Trace.Add(tag);

                private static T ClampProbe<T>(T raw, Func<T> evaluate)
                {
                    try
                    {
                        T clamped = evaluate();
                        if (!EqualityComparer<T>.Default.Equals(raw, clamped))
                        {
                            GuardFired = true;
                        }

                        return clamped;
                    }
                    catch
                    {
                        GuardFired = true;
                        throw;
                    }
                }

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

                public static int ObserveString(string? value) => value is null ? 0 : value.Length;

                public static int ObservePresence(object? value, int score) => value is null ? 0 : score;

                public static int ObserveNullableInt(int? value) => value ?? 0;

                public static int ObserveProbe(bool present) =>
                    ObserveString(present ? "a" : null) + ObservePresence(present ? "b" : null, present ? 1 : 0) + ObserveNullableInt(present ? (int?)1 : null);

            """;

        public static int PreludeLength => Prelude.Length;

        public static int SingleProgramStartLine { get; } = CountLinesBefore(Prelude);

        /// <summary>A class of several programs; <paramref name="spans"/> receives where each guard part stands.</summary>
        public static string RenderBatch(IReadOnlyList<ProgramSpec> programs, List<PartSpan> spans, List<ProgramSpan>? programSpans = null, IReadOnlyDictionary<ProgramSpec, HashSet<(int Guard, int Part)>>? removed = null, bool instrument = false)
        {
            var text = new StringBuilder(Prelude);
            int currentLine = SingleProgramStartLine;
            foreach (ProgramSpec program in programs)
            {
                int start = text.Length;
                int startLine = currentLine;
                Render(text, program, edit: null, spans, removed is not null && removed.TryGetValue(program, out HashSet<(int Guard, int Part)>? parts) ? parts : null, instrument);
                int length = text.Length - start;
                if (programSpans is not null)
                {
                    programSpans.Add(new ProgramSpan(program, start, length, startLine));
                }

                for (int index = start; index < text.Length; index++)
                {
                    if (text[index] == '\n')
                    {
                        currentLine++;
                    }
                }
            }

            text.Append("}\n");
            return text.ToString();
        }

        /// <summary>A class with one program, optionally with one Class 1 guard edited.</summary>
        public static string RenderSingle(ProgramSpec program, ProgramEdit? edit, HashSet<(int Guard, int Part)>? removed = null, bool instrument = false)
        {
            var text = new StringBuilder(Prelude);
            Render(text, program, edit, spans: null, removed, instrument);
            text.Append("}\n");
            return text.ToString();
        }

        private static int CountLinesBefore(string prefix)
        {
            int line = 1;
            foreach (char ch in prefix)
            {
                if (ch == '\n')
                {
                    line++;
                }
            }

            return line;
        }

        private static void Render(StringBuilder text, ProgramSpec program, ProgramEdit? edit, List<PartSpan>? spans, HashSet<(int Guard, int Part)>? removed, bool instrument)
        {
            string type = program.ElementType;
            var state = new RenderState(program, edit, spans) { Removed = removed, Instrument = instrument };
            text.Append(program.Members);
            foreach (HelperSpec helper in program.Helpers)
            {
                if (helper.Open.Length > 0)
                {
                    text.Append("    ").Append(helper.Open).Append('\n');
                }

                text.Append("    ").Append(helper.Header).Append("\n    {\n");
                RenderItems(text, helper.Items, "        ", state);
                text.Append("    }\n");
                if (helper.Close.Length > 0)
                {
                    text.Append("    ").Append(helper.Close).Append('\n');
                }

                text.Append('\n');
            }

            if (program.Attribute is { } attribute)
            {
                text.Append("    ").Append(attribute).Append('\n');
            }

            text.Append("    public static string ").Append(program.Name).Append('(').Append(type).Append("[] a, ").Append(type).Append("[] b, int[] k, int op)\n    {\n");
            if (program.CustomBody is { } customBody)
            {
                text.Append(customBody);
                text.Append("    }\n\n");
                return;
            }

            text.Append("        int valid = 1;\n        ").Append(type).Append("[] result = new ").Append(type).Append("[a.Length];\n");
            text.Append("        for (int i = 0; i < a.Length; i++)\n        {\n");
            RenderItems(text, program.Items, "            ", state);
            text.Append("        }\n\n        return Fmt(result, valid);\n    }\n\n");
        }

        private static void RenderItems(StringBuilder text, IReadOnlyList<ProgramItem> items, string indent, RenderState state)
        {
            string type = state.Program.ElementType;
            foreach (ProgramItem item in items)
            {
                switch (item)
                {
                    case DeclareItem declare:
                        text.Append(indent).Append(type).Append(' ').Append(declare.Name).Append(" = ").Append(declare.Expression).Append(";\n");
                        break;
                    case OpcodeItem opcode:
                        RenderOpcode(text, type, opcode, indent);
                        break;
                    case ClampItem clamp:
                        RenderClamp(text, clamp, indent, state);
                        state.ClampIndex++;
                        break;
                    case StoreItem store:
                        text.Append(indent).Append("result[i] = ").Append(store.Name).Append(";\n");
                        break;
                    case RawItem raw:
                        text.Append(indent).Append(raw.Text).Append('\n');
                        break;
                    case NestedItem nested:
                        text.Append(indent).Append(nested.Header).Append('\n').Append(indent).Append("{\n");
                        RenderItems(text, nested.Items, indent + "    ", state);
                        text.Append(indent).Append('}').Append(nested.Footer).Append('\n');
                        break;
                    case GuardItem guard:
                        RenderGuard(text, guard, indent, state);
                        if (EndsList(state))
                        {
                            return;
                        }

                        state.GuardIndex++;
                        break;
                    case CallGuardItem callGuard:
                        RenderCallGuard(text, callGuard, indent, state);
                        if (EndsList(state))
                        {
                            return;
                        }

                        state.GuardIndex++;
                        break;
                    default:
                        break;
                }
            }
        }

        // The edit that makes a guard unconditional deletes the dead region: what follows the guard in its own block.
        private static bool EndsList(RenderState state) => state.Edit is { Unconditional: true } edit && edit.GuardIndex == state.GuardIndex;

        private static void RenderClamp(StringBuilder text, ClampItem clamp, string indent, RenderState state)
        {
            RenderHit(text, indent, state, 1000 + state.ClampIndex);
            text.Append(indent).Append(clamp.DeclaredType).Append(' ').Append(clamp.Name).Append(" = ");
            if (state.Edit?.RemovedClamp == state.ClampIndex)
            {
                text.Append(state.Edit.RemovedClampSide switch
                {
                    ClampSide.Lower => clamp.WithoutLower,
                    ClampSide.Upper => clamp.WithoutUpper,
                    _ => clamp.OperandText,
                });
            }
            else
            {
                state.Spans?.Add(new PartSpan(state.Program, -1, state.ClampIndex, text.Length, clamp.ClampText.Length));
                text.Append(clamp.ClampText);
            }

            text.Append(";\n");
        }

        private static void RenderOpcode(StringBuilder text, string type, OpcodeItem item, string indent)
        {
            text.Append(indent).Append(type).Append(' ').Append(item.Name).Append(" = op switch\n").Append(indent).Append("{\n");
            for (int arm = 0; arm < item.Opcodes.Count; arm++)
            {
                text.Append(indent).Append("    ").Append(item.Opcodes[arm].ToString(CultureInfo.InvariantCulture)).Append(" => ").Append(item.Expressions[arm]).Append(",\n");
            }

            text.Append(indent).Append("    _ => throw new ArgumentException(\"op\"),\n").Append(indent).Append("};\n");
        }

        private static void RenderCallGuard(StringBuilder text, CallGuardItem guard, string indent, RenderState state)
        {
            RenderHit(text, indent, state, state.GuardIndex);
            text.Append(indent);
            if (state.Removed?.Contains((state.GuardIndex, 0)) == true || (state.Edit is { } edit && edit.GuardIndex == state.GuardIndex && edit.RemovedParts.Contains(0)))
            {
                text.Append(";\n");
                return;
            }

            state.Spans?.Add(new PartSpan(state.Program, state.GuardIndex, 0, text.Length, guard.CallText.Length, isCall: true));
            text.Append(guard.CallText).Append(";\n");
        }

        private static void RenderHit(StringBuilder text, string indent, RenderState state, int id)
        {
            if (state.Instrument)
            {
                text.Append(indent).Append("Hit(").Append(id.ToString(CultureInfo.InvariantCulture)).Append(");\n");
            }
        }

        private static void RenderGuard(StringBuilder text, GuardItem guard, string indent, RenderState state)
        {
            RenderHit(text, indent, state, state.GuardIndex);
            ProgramEdit? edit = state.Edit;
            if (edit is { Unconditional: true } && edit.GuardIndex == state.GuardIndex)
            {
                text.Append(indent).Append("{ ").Append(guard.Action).Append(" }\n");
                return;
            }

            var baseKept = Enumerable.Range(0, guard.Parts.Count).Where(index => state.Removed?.Contains((state.GuardIndex, index)) != true).ToList();
            if (edit is null || edit.GuardIndex != state.GuardIndex)
            {
                if (baseKept.Count > 0)
                {
                    RenderCondition(text, guard, indent, state, baseKept);
                }

                return;
            }

            List<string> kept = KeptPartTexts(guard, baseKept, edit);
            if (edit.OnlyWhen is null)
            {
                if (kept.Count > 0)
                {
                    RenderConditionTexts(text, guard, indent, state, kept);
                }

                return;
            }

            string all = string.Join(" || ", baseKept.Select(index => guard.Parts[index]));
            string rest = string.Join(" || ", kept);
            string condition = kept.Count == 0
                ? "!(" + edit.OnlyWhen + ") && (" + all + ")"
                : "(" + edit.OnlyWhen + ") ? (" + rest + ") : (" + all + ")";
            text.Append(indent).Append("if (").Append(condition).Append(") ").Append(ActionText(guard, state)).Append('\n');
        }

        private static List<string> KeptPartTexts(GuardItem guard, List<int> baseKept, ProgramEdit edit) =>
            edit.SubPartIndex is not null || edit.ConditionalQuestionOffset is not null
                ? baseKept.Select(index => ReplacePart(guard.Parts[index], index, edit)).OfType<string>().ToList()
                : baseKept.Where(index => !edit.RemovedParts.Contains(index)).Select(index => guard.Parts[index]).ToList();

        private static string? ReplacePart(string part, int index, ProgramEdit edit)
        {
            if (edit.ConditionalQuestionOffset is { } questionOffset && edit.RemovedParts.Contains(index))
            {
                if (questionOffset < 0 || questionOffset + 1 >= part.Length || part[questionOffset] != '?' || part[questionOffset + 1] != '.')
                {
                    throw new InvalidOperationException("Conditional-access offset is out of range for guard part: " + part);
                }

                return part.Remove(questionOffset, 1);
            }

            if (edit.SubPartIndex is not { } subIndex || !edit.RemovedParts.Contains(index))
            {
                return part;
            }

            List<(int Offset, int Length)> conjuncts = SplitConjuncts(part);
            if (subIndex < 0 || subIndex >= conjuncts.Count)
            {
                throw new InvalidOperationException("Sub-part index is out of range for guard part: " + part);
            }

            if (edit.SubPartValue)
            {
                var remaining = new List<string>(conjuncts.Count - 1);
                for (int i = 0; i < conjuncts.Count; i++)
                {
                    if (i != subIndex)
                    {
                        remaining.Add(part.Substring(conjuncts[i].Offset, conjuncts[i].Length));
                    }
                }

                return remaining.Count == 0 ? "true" : string.Join(" && ", remaining);
            }

            if (subIndex == 0)
            {
                return null;
            }

            var replaced = new List<string>(conjuncts.Count);
            for (int i = 0; i < conjuncts.Count; i++)
            {
                replaced.Add(i == subIndex ? "false" : part.Substring(conjuncts[i].Offset, conjuncts[i].Length));
            }

            return string.Join(" && ", replaced);
        }

        private static List<(int Offset, int Length)> SplitConjuncts(string part)
        {
            var conjuncts = new List<(int Offset, int Length)>();
            if (!part.Contains(" && ", StringComparison.Ordinal))
            {
                return conjuncts;
            }

            int start = 0;
            int depth = 0;
            int i = 0;
            while (i <= part.Length - 4)
            {
                char ch = part[i];
                if (ch == '(')
                {
                    depth++;
                    i++;
                }
                else if (ch == ')')
                {
                    depth--;
                    i++;
                }
                else if (depth == 0 && ch == ' ' && part[i + 1] == '&' && part[i + 2] == '&' && part[i + 3] == ' ')
                {
                    conjuncts.Add((start, i - start));
                    i += 4;
                    start = i;
                }
                else
                {
                    i++;
                }
            }

            if (conjuncts.Count > 0)
            {
                conjuncts.Add((start, part.Length - start));
            }

            return conjuncts;
        }

        private static void RenderCondition(StringBuilder text, GuardItem guard, string indent, RenderState state, List<int> kept)
        {
            text.Append(indent).Append("if (");
            bool first = true;
            foreach (int index in kept)
            {
                if (!first)
                {
                    text.Append(" || ");
                }

                first = false;
                string part = guard.Parts[index];
                if (state.Spans is not null)
                {
                    int partStart = text.Length;
                    state.Spans.Add(new PartSpan(state.Program, state.GuardIndex, index, partStart, part.Length));
                    AddSubPartSpans(state, index, part, partStart);
                }

                text.Append(part);
            }

            text.Append(") ").Append(ActionText(guard, state)).Append('\n');
        }

        private static void RenderConditionTexts(StringBuilder text, GuardItem guard, string indent, RenderState state, List<string> kept)
        {
            text.Append(indent).Append("if (");
            for (int i = 0; i < kept.Count; i++)
            {
                if (i > 0)
                {
                    text.Append(" || ");
                }

                text.Append(kept[i]);
            }

            text.Append(") ").Append(ActionText(guard, state)).Append('\n');
        }

        private static void AddSubPartSpans(RenderState state, int partIndex, string part, int partStart)
        {
            List<(int Offset, int Length)> conjuncts = SplitConjuncts(part);
            for (int sub = 0; sub < conjuncts.Count; sub++)
            {
                state.Spans?.Add(new PartSpan(state.Program, state.GuardIndex, partIndex, partStart + conjuncts[sub].Offset, conjuncts[sub].Length, isCall: false, subPartIndex: sub));
            }

            AddConditionalAccessSpans(state, partIndex, part, partStart, conjuncts);
        }

        private static void AddConditionalAccessSpans(RenderState state, int partIndex, string part, int partStart, List<(int Offset, int Length)> conjuncts)
        {
            if (state.Spans is null)
            {
                return;
            }

            int pos = 0;
            while (pos < part.Length - 1)
            {
                char ch = part[pos];
                if (ch is '"' or '\'')
                {
                    pos = SkipQuotedLiteral(part, pos, ch);
                    continue;
                }

                if (ch == '?' && part[pos + 1] == '.')
                {
                    TryAddConditionalAccessSpan(state, partIndex, part, partStart, pos, conjuncts);
                    pos += 2;
                    continue;
                }

                pos++;
            }
        }

        private static void TryAddConditionalAccessSpan(RenderState state, int partIndex, string part, int partStart, int questionOffset, List<(int Offset, int Length)> conjuncts)
        {
            int exprStart = ScanLeftOperandStart(part, questionOffset);
            if (exprStart >= questionOffset)
            {
                return;
            }

            int afterDot = questionOffset + 2;
            int exprEnd = ScanRightOperandEnd(part, afterDot);
            if (exprEnd <= afterDot)
            {
                return;
            }

            int exprLength = exprEnd - exprStart;
            if ((exprStart == 0 && exprLength == part.Length) || conjuncts.Contains((exprStart, exprLength)))
            {
                return;
            }

            state.Spans?.Add(new PartSpan(state.Program, state.GuardIndex, partIndex, partStart + exprStart, exprLength, isCall: false, subPartIndex: -1, conditionalQuestionOffset: questionOffset));
        }

        private static int ScanLeftOperandStart(string part, int questionIndex)
        {
            int pos = questionIndex;
            while (true)
            {
                int segEnd = pos;
                while (pos > 0 && IsIdentifierPart(part[pos - 1]))
                {
                    pos--;
                }

                if (pos == segEnd || !IsIdentifierStart(part[pos]))
                {
                    return questionIndex;
                }

                if (pos > 0 && part[pos - 1] == '.')
                {
                    pos--;
                    continue;
                }

                return pos;
            }
        }

        private static int ScanRightOperandEnd(string part, int start)
        {
            if (start >= part.Length || !IsIdentifierStart(part[start]))
            {
                return start;
            }

            int pos = ScanIdentifierEnd(part, start);
            while (pos < part.Length)
            {
                char ch = part[pos];
                if (ch == '.' && pos + 1 < part.Length && IsIdentifierStart(part[pos + 1]))
                {
                    pos = ScanIdentifierEnd(part, pos + 1);
                }
                else if (ch == '?' && pos + 2 < part.Length && part[pos + 1] == '.' && IsIdentifierStart(part[pos + 2]))
                {
                    pos = ScanIdentifierEnd(part, pos + 2);
                }
                else if (ch is '(' or '[')
                {
                    int close = ScanBalancedEnd(part, pos, ch, ch == '(' ? ')' : ']');
                    if (close <= pos)
                    {
                        break;
                    }

                    pos = close;
                }
                else
                {
                    break;
                }
            }

            return pos;
        }

        private static int ScanIdentifierEnd(string part, int start)
        {
            int pos = start;
            while (pos < part.Length && IsIdentifierPart(part[pos]))
            {
                pos++;
            }

            return pos;
        }

        private static int ScanBalancedEnd(string part, int start, char open, char close)
        {
            int depth = 0;
            int pos = start;
            while (pos < part.Length)
            {
                char ch = part[pos];
                if (ch is '"' or '\'')
                {
                    pos = SkipQuotedLiteral(part, pos, ch);
                }
                else if (ch == open)
                {
                    depth++;
                    pos++;
                }
                else if (ch == close)
                {
                    depth--;
                    pos++;
                    if (depth == 0)
                    {
                        return pos;
                    }
                }
                else
                {
                    pos++;
                }
            }

            return start;
        }

        private static int SkipQuotedLiteral(string part, int start, char quote)
        {
            int pos = start + 1;
            while (pos < part.Length)
            {
                char ch = part[pos];
                if (ch == '\\' && pos + 1 < part.Length)
                {
                    pos += 2;
                }
                else if (ch == quote)
                {
                    return pos + 1;
                }
                else
                {
                    pos++;
                }
            }

            return part.Length;
        }

        private static bool IsIdentifierStart(char ch) => ch == '_' || char.IsAsciiLetter(ch);

        private static bool IsIdentifierPart(char ch) => ch == '_' || char.IsAsciiLetterOrDigit(ch);

        // With instrumentation the exit of a guard records that it was taken, in the original and in every variant alike.
        private static string ActionText(GuardItem guard, RenderState state) =>
            state.Instrument ? "{ FireHit(" + state.GuardIndex.ToString(CultureInfo.InvariantCulture) + "); " + guard.Action + " }" : guard.Action;

        private sealed class RenderState
        {
            public RenderState(ProgramSpec program, ProgramEdit? edit, List<PartSpan>? spans)
            {
                Program = program;
                Edit = edit;
                Spans = spans;
            }

            public ProgramSpec Program { get; }

            public ProgramEdit? Edit { get; }

            public List<PartSpan>? Spans { get; }

            /// <summary>Parts (guard index, part index) taken out of the program before this edit: they passed their check in an earlier round.</summary>
            public HashSet<(int Guard, int Part)>? Removed { get; init; }

            /// <summary>True when each guard and clamp is preceded by a call that records that it was reached (guard index, or 1000 + clamp index).</summary>
            public bool Instrument { get; init; }

            public int GuardIndex { get; set; }

            public int ClampIndex { get; set; }
        }
    }
}
