using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>The words of the Class 1 messages: parts as written, and the facts that make the proof.</summary>
    internal static class ProofText
    {
        private const int MostValuesShown = 3;

        /// <summary>The source text of a node on one line.</summary>
        public static string Normalize(SyntaxNode node)
        {
            return string.Join(" ", node.ToString().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }

        /// <summary>The text of the negation of a part written as <paramref name="written"/>.</summary>
        public static string Negate(string written, IOperation operation) =>
            operation is IInvocationOperation or ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation or IPropertyReferenceOperation
                ? "!" + written
                : "!(" + written + ")";

        /// <summary>The C# operator of a comparison.</summary>
        public static string Symbol(BinaryOperatorKind kind) =>
            kind switch
            {
                BinaryOperatorKind.Equals => "==",
                BinaryOperatorKind.NotEquals => "!=",
                BinaryOperatorKind.LessThan => "<",
                BinaryOperatorKind.LessThanOrEqual => "<=",
                BinaryOperatorKind.GreaterThan => ">",
                BinaryOperatorKind.GreaterThanOrEqual => ">=",
                _ => "?",
            };

        /// <summary>"a", "a or b", "a, b or c".</summary>
        public static string List(IReadOnlyList<string> items)
        {
            if (items.Count == 0)
            {
                return string.Empty;
            }

            if (items.Count == 1)
            {
                return items[0];
            }

            return string.Join(", ", items.Take(items.Count - 1)) + " or " + items[items.Count - 1];
        }

        /// <summary>
        /// Seen by a test that checks the reasons the messages give: each reason as it is built. Null in a build of the analyzer.
        /// </summary>
        internal static System.Action<ProofReason>? Observer { get; set; }

        /// <summary>
        /// What makes the parts impossible: the fact of each operand the part compares or tests ("c.G is -1", "grown.Length is
        /// in [2, 3]"). The tracked values the part reads are named only for a part its operands' facts do not decide by
        /// themselves (a proof that needs a relation between two values).
        /// </summary>
        public static string Describe(FactState state, MethodFacts facts, IEnumerable<FirePart> parts)
        {
            var clauses = new List<string>();
            var seen = new HashSet<TrackedValue>();
            foreach (FirePart part in parts)
            {
                var named = new List<TrackedValue>();
                IEnumerable<IOperation>? deciding = part.Deciding(facts, state);
                foreach (IOperation operand in (deciding ?? part.Operands).Where(operand => !operand.ConstantValue.HasValue))
                {
                    string brief = Brief(operand.Type, OperandProof.FactOf(facts, state, operand));
                    string clause = Normalize(operand.Syntax) + " " + brief;
                    if (brief.Length > 0 && !clauses.Contains(clause))
                    {
                        clauses.Add(clause);
                    }

                    if (facts.Context.TryGetKey(operand) is { } key)
                    {
                        seen.Add(key);
                        if (brief.Length > 0)
                        {
                            named.Add(key);
                        }
                    }
                }

                bool decidedByOperands = deciding is not null;
                foreach (TrackedValue key in facts.Context.ReadsOf(part.Source).Where(key => !decidedByOperands && key.Kind != TrackedKind.Capture && seen.Add(key)))
                {
                    string brief = Brief(key.Type, state.Get(key));
                    if (brief.Length > 0)
                    {
                        clauses.Add(key + " " + brief);
                        named.Add(key);
                    }
                }

                Observer?.Invoke(new ProofReason(part, state, facts, decidedByOperands, named));
            }

            // UGG override: UGG7001
            // Why: the proof text shows a fixed number of clauses: a display format.
            return clauses.Count == 0
                ? "the facts at this point leave it no way to be true"
                : string.Join("; ", clauses.Take(MostValuesShown + 1));
        }

        /// <summary>The words for a fact beyond what its type says.</summary>
        public static string Brief(ITypeSymbol? type, ValueFact fact)
        {
            var words = new List<string>();
            if (fact.Nullness == NullState.NotNull && type is { IsValueType: false })
            {
                words.Add("is not null");
            }
            else if (fact.Nullness == NullState.Null)
            {
                words.Add("is null");
            }

            FactTypes.TryGetRange(type, out Interval typeRange);
            string range = RangeWords(fact.Range, typeRange);
            if (range.Length > 0)
            {
                words.Add(range);
            }

            if (FactTypes.FamilyOf(type) == FactFamily.Float && fact.Floats != FloatClass.All)
            {
                words.Add("is " + fact.Floats);
            }

            if (FactTypes.FamilyOf(type) == FactFamily.Float && !fact.FloatRange.IsTop && !fact.FloatRange.IsEmpty)
            {
                words.Add(fact.FloatRange.Lo == fact.FloatRange.Hi
                    ? "is " + FloatBound(fact.FloatRange.Lo)
                    : "is in [" + FloatBound(fact.FloatRange.Lo) + ", " + FloatBound(fact.FloatRange.Hi) + "]");
            }

            if (fact.Length != Interval.AtLeast(0))
            {
                words.Add("has length " + Span(fact.Length));
            }

            return string.Join(", ", words);
        }

        private static string FloatBound(double bound) =>
            double.IsNegativeInfinity(bound) ? "-inf" : double.IsPositiveInfinity(bound) ? "+inf" : bound.ToString("R", CultureInfo.InvariantCulture);

        /// <summary>An interval in words.</summary>
        public static string Span(Interval range)
        {
            if (range.IsPoint && range.Lo is { } point)
            {
                return point.ToString(CultureInfo.InvariantCulture);
            }

            string lo = range.Lo is { } l ? l.ToString(CultureInfo.InvariantCulture) : "-inf";
            string hi = range.Hi is { } h ? h.ToString(CultureInfo.InvariantCulture) : "+inf";
            return "[" + lo + ", " + hi + "]";
        }

        private static string Number(long? value) => value?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;

        private static string RangeWords(Interval range, Interval typeRange)
        {
            if (range.IsEmpty || range == typeRange || range.IsTop)
            {
                return string.Empty;
            }

            if (range.IsPoint && range.Lo is { } point)
            {
                return "is " + point.ToString(CultureInfo.InvariantCulture);
            }

            bool lowerKnown = range.Lo is { } lo && typeRange.Lo != lo;
            bool upperKnown = range.Hi is { } hi && typeRange.Hi != hi;
            if (lowerKnown && upperKnown)
            {
                return "is between " + Number(range.Lo) + " and " + Number(range.Hi);
            }

            if (lowerKnown)
            {
                return "is at least " + Number(range.Lo);
            }

            return upperKnown ? "is at most " + Number(range.Hi) : string.Empty;
        }
    }
}
