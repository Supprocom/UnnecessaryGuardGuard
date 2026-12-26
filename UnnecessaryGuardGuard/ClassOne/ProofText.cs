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

            // UGG override: UGG7001
            // Why: the source of the 1 is English conjunction grammar: a list of one item needs neither commas nor "or"; the count is of the items being formatted.
            if (items is [var only])
            {
                return only;
            }

            return string.Join(", ", items.Take(items.Count - 1)) + " or " + items[items.Count - 1];
        }

        /// <summary>
        /// What makes the parts impossible: the fact of each operand the part compares or tests ("c.G is -1", "grown.Length is
        /// in [2, 3]"). The tracked values the part reads are named only for a part its operands' facts do not decide by
        /// themselves (a proof that needs a relation between two values).
        /// </summary>
        public static string Describe(FactState state, MethodFacts facts, IEnumerable<FirePart> parts, bool observed = true)
        {
            var clauses = new List<string>();
            var seen = new HashSet<TrackedValue>();
            foreach (FirePart part in parts)
            {
                int clausesBefore = clauses.Count;
                var named = new List<TrackedValue>();
                IEnumerable<IOperation>? deciding = part.Deciding(facts, state);
                foreach (IOperation operand in (deciding ?? part.Operands).Where(operand => !operand.ConstantValue.HasValue))
                {
                    string brief = Brief(operand.Type, OperandProof.FactOf(facts, state, operand));
                    string clause = Normalize(operand.Syntax) + " " + brief + FactSources.Callers(facts, operand, brief);
                    if (brief.Length > 0 && !clauses.Contains(clause))
                    {
                        clauses.Add(clause);
                    }

                    if (OperandProof.KeyOf(facts, state, operand) is { } key)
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

                // The facts named above must decide the part by themselves; when only a relation between values (a definition, a bound
                // another value carries) decides it, they name nothing and the text is the general one.
                if (observed && named.Count > 0 && !decidedByOperands && !NamedFactsDecide(state, facts, part, named))
                {
                    clauses.RemoveRange(clausesBefore, clauses.Count - clausesBefore);
                    named.Clear();
                }

                if (observed)
                {
                    facts.Context.SymbolFacts.ProofObserver?.Invoke(new ProofReason(part, state, facts, decidedByOperands, named));
                }
            }

            if (clauses.Count > 0)
            {
                clauses.AddRange(FactSources.Constants(parts.SelectMany(part => part.Operands)).Distinct(StringComparer.Ordinal));
            }

            return clauses.Count == 0
                ? "the facts at this point leave it no way to be true"
                : string.Join("; ", clauses.Take(UnnecessaryGuardGuard.Analysis.AnalysisLimits.Current.ValuesShown + 1));
        }

        private static bool NamedFactsDecide(FactState state, MethodFacts facts, FirePart part, List<TrackedValue> named)
        {
            FactState only = named.Aggregate(FactState.Entry(facts.Context), (current, key) => current.With(key, state.Get(key)));
            return part.Assume(new ProofContext(facts), only, truth: true).IsBottom;
        }

        /// <summary>
        /// The reason when a comparison can't be true only because of its operand's type: the operand is above the type's
        /// <c>MaxValue</c> or below its <c>MinValue</c>. Null for any other part.
        /// </summary>
        public static string? TypeLimitReason(FirePart part)
        {
            if (part.Source is not IBinaryOperation binary)
            {
                return null;
            }

            IOperation left = Unwrap(binary.LeftOperand);
            IOperation right = Unwrap(binary.RightOperand);
            bool constantOnRight = right.ConstantValue.HasValue && !left.ConstantValue.HasValue;
            bool constantOnLeft = left.ConstantValue.HasValue && !right.ConstantValue.HasValue;
            if (!constantOnRight && !constantOnLeft)
            {
                return null;
            }

            IOperation value = constantOnRight ? left : right;
            IOperation constant = constantOnRight ? right : left;
            bool valueIsGreater = binary.OperatorKind == (constantOnRight ? BinaryOperatorKind.GreaterThan : BinaryOperatorKind.LessThan);
            bool valueIsLess = binary.OperatorKind == (constantOnRight ? BinaryOperatorKind.LessThan : BinaryOperatorKind.GreaterThan);
            if ((!valueIsGreater && !valueIsLess)
                || value.Type is not { } type
                || !SymbolEqualityComparer.Default.Equals(type, constant.Type)
                || !TryIntegerLiteral(constant, out var literal)
                || TypeBounds(type.SpecialType) is not var (name, minimum, maximum))
            {
                return null;
            }

            string article = name is "int" or "sbyte" ? "an" : "a";
            if (valueIsGreater && literal == maximum)
            {
                return Normalize(value.Syntax) + " is " + article + " " + name + ", and " + name + ".MaxValue is the largest " + name;
            }

            if (valueIsLess && literal == minimum)
            {
                return Normalize(value.Syntax) + " is " + article + " " + name + ", and " + name + ".MinValue is the smallest " + name;
            }

            return null;
        }

        private static IOperation Unwrap(IOperation operation)
        {
            while (operation is IConversionOperation { IsImplicit: true } conversion && !conversion.ConstantValue.HasValue)
            {
                operation = conversion.Operand;
            }

            return operation;
        }

        /// <summary>The value of an integer constant. The compiler gives it as an untyped object, and this is where it is read; any other constant is not an integer.</summary>
        [GuardBoundary]
        private static bool TryIntegerLiteral(IOperation constant, out System.Numerics.BigInteger value)
        {
            switch (constant.ConstantValue.Value)
            {
                case sbyte v:
                    value = v;
                    return true;
                case byte v:
                    value = v;
                    return true;
                case short v:
                    value = v;
                    return true;
                case ushort v:
                    value = v;
                    return true;
                case int v:
                    value = v;
                    return true;
                case uint v:
                    value = v;
                    return true;
                case long v:
                    value = v;
                    return true;
                case ulong v:
                    value = v;
                    return true;
                case char v:
                    value = v;
                    return true;
                default:
                    value = System.Numerics.BigInteger.Zero;
                    return false;
            }
        }

        private static (string Name, System.Numerics.BigInteger Minimum, System.Numerics.BigInteger Maximum)? TypeBounds(SpecialType type) =>
            type switch
            {
                SpecialType.System_SByte => ("sbyte", sbyte.MinValue, sbyte.MaxValue),
                SpecialType.System_Byte => ("byte", byte.MinValue, byte.MaxValue),
                SpecialType.System_Int16 => ("short", short.MinValue, short.MaxValue),
                SpecialType.System_UInt16 => ("ushort", ushort.MinValue, ushort.MaxValue),
                SpecialType.System_Int32 => ("int", int.MinValue, int.MaxValue),
                SpecialType.System_UInt32 => ("uint", uint.MinValue, uint.MaxValue),
                SpecialType.System_Int64 => ("long", long.MinValue, long.MaxValue),
                SpecialType.System_UInt64 => ("ulong", ulong.MinValue, ulong.MaxValue),
                SpecialType.System_Char => ("char", char.MinValue, char.MaxValue),
                _ => null,
            };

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
            bool isBoolean = type?.SpecialType == SpecialType.System_Boolean
                || (type is not null && fact.Nullness == NullState.NotNull && FactTypes.Unwrap(type).SpecialType == SpecialType.System_Boolean);
            string range = RangeWords(fact.Range, typeRange, isBoolean);
            if (range.Length > 0)
            {
                words.Add(range);
            }

            if (FactTypes.FamilyOf(type) == FactFamily.Float && DescribeFloat(fact.Floats, fact.FloatRange) is { Length: > 0 } floatWords)
            {
                words.Add(floatWords);
            }

            if (fact.Length != Interval.AtLeast(0))
            {
                words.Add("has length " + Span(fact.Length));
            }

            return string.Join(", ", words);
        }

        /// <summary>
        /// A float fact in words that cannot be misread: "positive" is the finite values above zero, so it is written
        /// "finite positive", and an infinity is written as one. The range is added when it is narrower than the classes imply.
        /// </summary>
        public static string DescribeFloat(FloatClass classes, FloatInterval range)
        {
            bool anyClass = classes == FloatClass.All;
            bool rangeKnown = !range.IsEmpty && !range.IsTop;
            if (anyClass && !rangeKnown)
            {
                return string.Empty;
            }

            var names = new List<string>();
            AddClass(names, classes, FloatClass.NaNBit, "NaN");
            AddClass(names, classes, FloatClass.NegativeInfinityBit, "-infinity");
            AddClass(names, classes, FloatClass.NegativeBit, "finite negative");
            AddClass(names, classes, FloatClass.ZeroBit, "zero");
            AddClass(names, classes, FloatClass.PositiveBit, "finite positive");
            AddClass(names, classes, FloatClass.PositiveInfinityBit, "+infinity");
            string text = anyClass ? string.Empty : "is " + string.Join(" or ", names);
            if (!rangeKnown || !NarrowerThanClasses(classes, range))
            {
                return text;
            }

            string span = range.Lo == range.Hi ? "is " + FloatBound(range.Lo) : "in [" + FloatBound(range.Lo) + ", " + FloatBound(range.Hi) + "]";
            return text.Length == 0 ? span : text + ", " + span;
        }

        private static bool NarrowerThanClasses(FloatClass classes, FloatInterval range)
        {
            double impliedLo = HasBit(classes, FloatClass.NegativeInfinityBit) ? double.NegativeInfinity
                : HasBit(classes, FloatClass.NegativeBit) ? -double.MaxValue
                : HasBit(classes, FloatClass.ZeroBit) ? 0
                : HasBit(classes, FloatClass.PositiveBit) ? double.Epsilon : double.PositiveInfinity;
            double impliedHi = HasBit(classes, FloatClass.PositiveInfinityBit) ? double.PositiveInfinity
                : HasBit(classes, FloatClass.PositiveBit) ? double.MaxValue
                : HasBit(classes, FloatClass.ZeroBit) ? 0
                : HasBit(classes, FloatClass.NegativeBit) ? -double.Epsilon : double.NegativeInfinity;
            return range.Lo > impliedLo || range.Hi < impliedHi;
        }

        private static bool HasBit(FloatClass classes, int bit) => (classes.Bits & bit) != 0;

        private static void AddClass(List<string> names, FloatClass classes, int bit, string name)
        {
            if (HasBit(classes, bit))
            {
                names.Add(name);
            }
        }

        private static string FloatBound(double bound) =>
            double.IsNegativeInfinity(bound) ? "-infinity" : double.IsPositiveInfinity(bound) ? "+infinity" : bound.ToString("R", CultureInfo.InvariantCulture);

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

        private static string RangeWords(Interval range, Interval typeRange, bool isBoolean)
        {
            if (range.IsEmpty || range == typeRange || range.IsTop)
            {
                return string.Empty;
            }

            // A settled boolean fact is written "is true" or "is false" rather than "is 1" or "is 0".
            if (range.IsPoint && range.Lo is { } point)
            {
                return isBoolean ? (point != 0 ? "is true" : "is false") : "is " + point.ToString(CultureInfo.InvariantCulture);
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
