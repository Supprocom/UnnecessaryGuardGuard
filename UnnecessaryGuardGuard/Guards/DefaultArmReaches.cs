using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    internal static class DefaultArmReaches
    {
        internal static DefaultArmReach Of(ISwitchExpressionOperation dispatch, ISwitchExpressionArmOperation fallback, ISymbolFacts? symbolFacts)
        {
            var type = dispatch.Value.Type;
            if (type is null)
            {
                return DefaultArmReach.NotComputable;
            }

            if (type.SpecialType is SpecialType.System_Single or SpecialType.System_Double)
            {
                return DefaultArmReach.Unlisted;
            }

            var enumType = type.TypeKind == TypeKind.Enum && type is INamedTypeSymbol declared ? declared : null;
            var integer = enumType?.EnumUnderlyingType ?? type;
            if (!TryRange(integer, out var min, out var max))
            {
                return type.SpecialType == SpecialType.System_String && AllConstantArms(dispatch, fallback) ? DefaultArmReach.Unlisted : DefaultArmReach.NotComputable;
            }

            if (KeyRange(dispatch.Value, min, max, symbolFacts) is { } keyRange)
            {
                (min, max) = keyRange;
            }

            if (CoveredBefore(dispatch, fallback, min, max) is not { } covered)
            {
                return DefaultArmReach.NotComputable;
            }

            var named = dispatch.Arms.TakeWhile(arm => !ReferenceEquals(arm, fallback)).SelectMany(arm => NamedConstants(arm.Pattern)).ToList();
            return Reach(type, enumType, covered, (min, max), named);
        }

        internal static DefaultArmReach OfStatement(ISwitchOperation dispatch, ISwitchCaseOperation defaultSection, ISymbolFacts? symbolFacts)
        {
            var type = dispatch.Value.Type;
            if (type is null)
            {
                return DefaultArmReach.NotComputable;
            }

            if (type.SpecialType is SpecialType.System_Single or SpecialType.System_Double)
            {
                return DefaultArmReach.Unlisted;
            }

            var enumType = type.TypeKind == TypeKind.Enum && type is INamedTypeSymbol declared ? declared : null;
            var integer = enumType?.EnumUnderlyingType ?? type;
            if (!TryRange(integer, out var min, out var max))
            {
                return type.SpecialType == SpecialType.System_String && AllConstantSections(dispatch, defaultSection) ? DefaultArmReach.Unlisted : DefaultArmReach.NotComputable;
            }

            if (KeyRange(dispatch.Value, min, max, symbolFacts) is { } keyRange)
            {
                (min, max) = keyRange;
            }

            if (CoveredBeforeSection(dispatch, defaultSection, min, max) is not { } covered)
            {
                return DefaultArmReach.NotComputable;
            }

            var named = NamedConstantsOfSections(dispatch, defaultSection).ToList();
            return Reach(type, enumType, covered, (min, max), named);
        }

        private static DefaultArmReach Reach(ITypeSymbol type, INamedTypeSymbol? enumType, List<(BigInteger Lo, BigInteger Hi)> covered, (BigInteger Min, BigInteger Max) keys, List<IFieldSymbol> named)
        {
            var (min, max) = keys;
            if (enumType is not null)
            {
                var members = enumType.GetMembers().OfType<IFieldSymbol>().Select(ConstantReads.BigIntegerOfField).OfType<BigInteger>().ToList();
                return members.All(member => Contains(covered, member)) ? DefaultArmReach.EveryMemberListed : DefaultArmReach.UnlistedMembers;
            }

            if (NamesUnlistedConstants(named, type, covered))
            {
                return DefaultArmReach.UnlistedMembers;
            }

            var uncovered = Complement(covered, min, max);
            if (uncovered.Count == 0)
            {
                return DefaultArmReach.NotComputable;
            }

            // UGG override: UGG7001
            // Why: the source of the 1 is the definition of an open range tail: complement leaves exactly one contiguous uncovered interval [Lo..max] above the covered keys.
            return covered.Count > 0 && uncovered.Count == 1 && uncovered[0].Hi == max && uncovered[0].Lo > min ? DefaultArmReach.RangeTail : DefaultArmReach.Unlisted;
        }

        private static (BigInteger Min, BigInteger Max)? KeyRange(IOperation key, BigInteger min, BigInteger max, ISymbolFacts? symbolFacts)
        {
            var stripped = ValidityTests.StripConversions(key);
            if (stripped is IParameterReferenceOperation { Parameter: var parameter } && symbolFacts is not null)
            {
                var fact = symbolFacts.FactOf(parameter);
                if (!fact.Range.IsEmpty && (fact.Range.Lo.HasValue || fact.Range.Hi.HasValue))
                {
                    var paramLo = fact.Range.Lo.HasValue ? BigInteger.Max(fact.Range.Lo.Value, min) : min;
                    var paramHi = fact.Range.Hi.HasValue ? BigInteger.Min(fact.Range.Hi.Value, max) : max;
                    return (paramLo, paramHi);
                }
            }

            if (stripped is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Remainder } remainder
                || ConstantReads.BigIntegerOfOperation(remainder.RightOperand) is not { } step
                || remainder.LeftOperand.Type is not { } dividendType
                || !TryRange(dividendType, out var lo, out var hi)
                || hi > long.MaxValue
                || step.IsZero
                || BigInteger.Abs(step) > long.MaxValue)
            {
                return null;
            }

            var range = FactArithmetic.RemainderRange(Facts.Interval.Range((long)lo, (long)hi), Facts.Interval.Point((long)step));
            return range.Lo is { } rlo && range.Hi is { } rhi ? (BigInteger.Max(rlo, min), BigInteger.Min(rhi, max)) : null;
        }

        private static List<(BigInteger Lo, BigInteger Hi)>? CoveredBefore(ISwitchExpressionOperation dispatch, ISwitchExpressionArmOperation fallback, BigInteger min, BigInteger max)
        {
            var covered = new List<(BigInteger Lo, BigInteger Hi)>();
            foreach (var arm in dispatch.Arms.TakeWhile(arm => !ReferenceEquals(arm, fallback)).Where(arm => arm.Guard is null))
            {
                if (Cover(arm.Pattern, min, max) is not { } set)
                {
                    return null;
                }

                covered = Union(covered, set);
            }

            return covered;
        }

        private static List<(BigInteger Lo, BigInteger Hi)>? CoveredBeforeSection(ISwitchOperation dispatch, ISwitchCaseOperation defaultSection, BigInteger min, BigInteger max)
        {
            var covered = new List<(BigInteger Lo, BigInteger Hi)>();
            foreach (var section in dispatch.Cases.TakeWhile(section => !ReferenceEquals(section, defaultSection)))
            {
                foreach (var clause in section.Clauses)
                {
                    switch (clause)
                    {
                        case ISingleValueCaseClauseOperation single when ConstantReads.BigIntegerOfOperation(single.Value) is { } val:
                            covered = Union(covered, new() { (val, val) });
                            break;
                        case IPatternCaseClauseOperation { Guard: null } pat when Cover(pat.Pattern, min, max) is { } set:
                            covered = Union(covered, set);
                            break;
                        default:
                            return null;
                    }
                }
            }

            return covered;
        }

        private static bool NamesUnlistedConstants(List<IFieldSymbol> named, ITypeSymbol type, List<(BigInteger Lo, BigInteger Hi)> covered)
        {
            var owners = named.Select(field => field.ContainingType).Distinct(SymbolEqualityComparer.Default).ToList();
            // UGG override: UGG7001
            // Why: the source of the 1 is "constants of one owner type": only when every named arm comes from the same declaring type do that type's other constants define the domain.
            return owners.Count == 1 && owners[0] is INamedTypeSymbol owner
                && owner.GetMembers().OfType<IFieldSymbol>().Any(field =>
                    field.IsConst
                    && SymbolEqualityComparer.Default.Equals(field.Type, type)
                    && ConstantReads.BigIntegerOfField(field) is { } val
                    && !Contains(covered, val));
        }

        private static IEnumerable<IFieldSymbol> NamedConstantsOfSections(ISwitchOperation dispatch, ISwitchCaseOperation defaultSection)
        {
            foreach (var section in dispatch.Cases.TakeWhile(section => !ReferenceEquals(section, defaultSection)))
            {
                foreach (var clause in section.Clauses)
                {
                    if (clause is ISingleValueCaseClauseOperation { Value: IFieldReferenceOperation { Field.IsConst: true } fieldRef })
                    {
                        yield return fieldRef.Field;
                    }
                    else if (clause is IPatternCaseClauseOperation { Guard: null } pat)
                    {
                        foreach (var f in NamedConstants(pat.Pattern))
                        {
                            yield return f;
                        }
                    }
                }
            }
        }

        private static IEnumerable<IFieldSymbol> NamedConstants(IPatternOperation pattern) => pattern switch
        {
            IConstantPatternOperation { Value: IFieldReferenceOperation { Field.IsConst: true } reference } => new[] { reference.Field },
            IBinaryPatternOperation { OperatorKind: BinaryOperatorKind.Or } or => NamedConstants(or.LeftPattern).Concat(NamedConstants(or.RightPattern)),
            _ => Enumerable.Empty<IFieldSymbol>(),
        };

        private static bool AllConstantArms(ISwitchExpressionOperation dispatch, ISwitchExpressionArmOperation fallback)
        {
            foreach (var arm in dispatch.Arms)
            {
                if (ReferenceEquals(arm, fallback))
                {
                    return true;
                }

                if (arm.Guard is null && !IsConstantPattern(arm.Pattern))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool AllConstantSections(ISwitchOperation dispatch, ISwitchCaseOperation defaultSection)
        {
            foreach (var section in dispatch.Cases)
            {
                if (ReferenceEquals(section, defaultSection))
                {
                    return true;
                }

                foreach (var clause in section.Clauses)
                {
                    bool ok = clause switch
                    {
                        ISingleValueCaseClauseOperation { Value.ConstantValue.HasValue: true } => true,
                        IPatternCaseClauseOperation { Guard: null } pat => IsConstantPattern(pat.Pattern),
                        _ => false,
                    };
                    if (!ok)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static bool IsConstantPattern(IPatternOperation pattern) => pattern switch
        {
            IConstantPatternOperation { Value.ConstantValue.HasValue: true } => true,
            IBinaryPatternOperation { OperatorKind: BinaryOperatorKind.Or } or => IsConstantPattern(or.LeftPattern) && IsConstantPattern(or.RightPattern),
            _ => false,
        };

        private static bool TryRange(ITypeSymbol type, out BigInteger min, out BigInteger max)
        {
            switch (type.SpecialType)
            {
                case SpecialType.System_SByte: (min, max) = (sbyte.MinValue, sbyte.MaxValue); return true;
                case SpecialType.System_Byte: (min, max) = (byte.MinValue, byte.MaxValue); return true;
                case SpecialType.System_Int16: (min, max) = (short.MinValue, short.MaxValue); return true;
                case SpecialType.System_UInt16: (min, max) = (ushort.MinValue, ushort.MaxValue); return true;
                case SpecialType.System_Char: (min, max) = (char.MinValue, char.MaxValue); return true;
                case SpecialType.System_Int32: (min, max) = (int.MinValue, int.MaxValue); return true;
                case SpecialType.System_UInt32: (min, max) = (uint.MinValue, uint.MaxValue); return true;
                case SpecialType.System_Int64: (min, max) = (long.MinValue, long.MaxValue); return true;
                case SpecialType.System_UInt64: (min, max) = (ulong.MinValue, ulong.MaxValue); return true;
                default: (min, max) = (BigInteger.Zero, BigInteger.Zero); return false;
            }
        }

        private static List<(BigInteger Lo, BigInteger Hi)>? Cover(IPatternOperation pattern, BigInteger min, BigInteger max)
        {
            switch (pattern)
            {
                case IDiscardPatternOperation:
                    return new() { (min, max) };
                case IConstantPatternOperation constantOp when ConstantReads.BigIntegerOfOperation(constantOp.Value) is { } value:
                    return new() { (value, value) };
                case IRelationalPatternOperation relational when ConstantReads.BigIntegerOfOperation(relational.Value) is { } edge:
                    return relational.OperatorKind switch
                    {
                        BinaryOperatorKind.LessThan => edge > min ? new() { (min, edge - 1) } : new(),
                        BinaryOperatorKind.LessThanOrEqual => new() { (min, edge) },
                        BinaryOperatorKind.GreaterThan => edge < max ? new() { (edge + 1, max) } : new(),
                        BinaryOperatorKind.GreaterThanOrEqual => new() { (edge, max) },
                        _ => null,
                    };
                case IBinaryPatternOperation binary:
                    if (Cover(binary.LeftPattern, min, max) is not { } left || Cover(binary.RightPattern, min, max) is not { } right)
                    {
                        return null;
                    }

                    return binary.OperatorKind switch
                    {
                        BinaryOperatorKind.Or => Union(left, right),
                        BinaryOperatorKind.And => Intersect(left, right),
                        _ => null,
                    };
                case INegatedPatternOperation negated:
                    return Cover(negated.Pattern, min, max) is { } inner ? Complement(inner, min, max) : null;
                default:
                    return null;
            }
        }

        private static List<(BigInteger Lo, BigInteger Hi)> Union(List<(BigInteger Lo, BigInteger Hi)> first, List<(BigInteger Lo, BigInteger Hi)> second)
        {
            var merged = new List<(BigInteger Lo, BigInteger Hi)>();
            foreach (var range in first.Concat(second).OrderBy(range => range.Lo))
            {
                if (merged.Count > 0 && range.Lo <= merged[merged.Count - 1].Hi + BigInteger.One)
                {
                    merged[merged.Count - 1] = (merged[merged.Count - 1].Lo, BigInteger.Max(merged[merged.Count - 1].Hi, range.Hi));
                }
                else
                {
                    merged.Add(range);
                }
            }

            return merged;
        }

        private static List<(BigInteger Lo, BigInteger Hi)> Intersect(List<(BigInteger Lo, BigInteger Hi)> first, List<(BigInteger Lo, BigInteger Hi)> second)
        {
            var common = new List<(BigInteger Lo, BigInteger Hi)>();
            foreach (var a in first)
            {
                foreach (var b in second)
                {
                    var lo = BigInteger.Max(a.Lo, b.Lo);
                    var hi = BigInteger.Min(a.Hi, b.Hi);
                    if (lo <= hi)
                    {
                        common.Add((lo, hi));
                    }
                }
            }

            return Union(common, new());
        }

        private static List<(BigInteger Lo, BigInteger Hi)> Complement(List<(BigInteger Lo, BigInteger Hi)> set, BigInteger min, BigInteger max)
        {
            var gaps = new List<(BigInteger Lo, BigInteger Hi)>();
            var next = min;
            foreach (var range in set)
            {
                if (range.Lo > next)
                {
                    gaps.Add((next, range.Lo - 1));
                }

                next = range.Hi + 1;
            }

            if (next <= max)
            {
                gaps.Add((next, max));
            }

            return gaps;
        }

        private static bool Contains(List<(BigInteger Lo, BigInteger Hi)> set, BigInteger value) => set.Any(range => range.Lo <= value && value <= range.Hi);
    }
}
