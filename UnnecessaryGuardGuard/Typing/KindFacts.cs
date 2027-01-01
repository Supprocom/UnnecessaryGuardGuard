using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>
    /// What .NET's JSON types say about themselves, by symbol: the member that tells what kind a value is, the kinds each read is
    /// valid for, and the members that only tell where a reader is or move it past a value.
    /// </summary>
    internal sealed class KindFacts
    {
        // .NET's own reads of a number, and of the values it writes as a JSON string.
        private static readonly string[] NumberReads =
        {
            "GetByte", "GetSByte", "GetInt16", "GetUInt16", "GetInt32", "GetUInt32", "GetInt64", "GetUInt64", "GetSingle", "GetDouble", "GetDecimal",
            "TryGetByte", "TryGetSByte", "TryGetInt16", "TryGetUInt16", "TryGetInt32", "TryGetUInt32", "TryGetInt64", "TryGetUInt64", "TryGetSingle",
            "TryGetDouble", "TryGetDecimal",
        };

        private static readonly string[] TextReads =
        {
            "GetGuid", "GetDateTime", "GetDateTimeOffset", "GetBytesFromBase64", "TryGetGuid", "TryGetDateTime", "TryGetDateTimeOffset", "TryGetBytesFromBase64",
        };

        private readonly Dictionary<ISymbol, long> _required = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<ISymbol, long> _every = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _claimNothing = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _position = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _reads = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _advances = new(SymbolEqualityComparer.Default);

        /// <summary>What a call passes on, where it is a wrapper of a read.</summary>
        public Func<IOperation, (PassedRead Read, IOperation? Instance)?>? PassedBy { get; set; }

        public KindFacts(Compilation compilation)
        {
            var element = compilation.GetTypeByMetadataName("System.Text.Json.JsonElement");
            var reader = compilation.GetTypeByMetadataName("System.Text.Json.Utf8JsonReader");
            AddElement(element, compilation.GetTypeByMetadataName("System.Text.Json.JsonValueKind"));
            AddReader(reader, compilation.GetTypeByMetadataName("System.Text.Json.JsonTokenType"));
            var document = compilation.GetTypeByMetadataName("System.Text.Json.JsonDocument");
            AddMembers(_claimNothing, element, "GetRawText", "Clone", "WriteTo", "ToString");
            AddMembers(_claimNothing, document, "RootElement", "WriteTo");
            AddMembers(_position, reader, "Skip", "TrySkip", "TokenStartIndex", "BytesConsumed", "CurrentDepth", "CurrentState");
            AddMembers(_reads, reader, "Read");
            AddMembers(_advances, reader, "Read", "Skip", "TrySkip");
        }

        /// <summary>
        /// The kinds <paramref name="subject"/> can have at <paramref name="read"/> by the switches on its kind: the arm or section
        /// the read is in, and each switch statement before it that only some kinds get past.
        /// </summary>
        public long BySwitches(IOperation read, ISymbol subject)
        {
            var possible = ~0L;
            for (var child = read; child.Parent is { } parent; child = parent)
            {
                switch (parent)
                {
                    case ISwitchExpressionOperation expression when child is ISwitchExpressionArmOperation arm && KindOf(expression.Value, subject) is { } kind
                        && PathConditions.StillHolds(expression.Value, read, subject, this):
                        possible &= InArm(expression, arm, _every[kind]);
                        break;
                    case ISwitchExpressionOperation expression when child is ISwitchExpressionArmOperation arm
                        && SymbolEqualityComparer.Default.Equals(Subject(expression.Value), subject)
                        && PathConditions.StillHolds(expression.Value, read, subject, this):
                        possible &= ByProperties(arm.Pattern);
                        break;
                    case ISwitchOperation statement when child is ISwitchCaseOperation section && KindOf(statement.Value, subject) is { } kind
                        && PathConditions.StillHolds(statement.Value, read, subject, this):
                        possible &= InSection(statement, section, _every[kind]);
                        break;
                    case IBlockOperation block:
                        foreach (var earlier in block.Operations.TakeWhile(statement => !ReferenceEquals(statement, child)).OfType<ISwitchOperation>())
                        {
                            if (KindOf(earlier.Value, subject) is { } tested && PathConditions.StillHolds(earlier.Value, read, subject, this))
                            {
                                possible &= After(earlier, _every[tested]);
                            }
                        }

                        break;
                }
            }

            return possible;
        }

        private static long InArm(ISwitchExpressionOperation expression, ISwitchExpressionArmOperation arm, long every) =>
            arm.Pattern is IDiscardPatternOperation
                ? every & ~expression.Arms.TakeWhile(earlier => !ReferenceEquals(earlier, arm))
                    .Aggregate(0L, (named, earlier) => named | (earlier.Guard is null ? Matches(earlier.Pattern, every) ?? 0L : 0L))
                : Matches(arm.Pattern, every) ?? every;

        // The kinds a section is entered with: those of its labels, and of every section that gets to it by goto case or goto default.
        private static long InSection(ISwitchOperation statement, ISwitchCaseOperation section, long every)
        {
            var entries = new List<ISwitchCaseOperation> { section };
            var possible = 0L;
            for (var index = 0; index < entries.Count; index++)
            {
                possible |= ByLabels(statement, entries[index], every);
                var entry = entries[index];
                entries.AddRange(statement.Cases.Where(other => !entries.Contains(other) && GoesTo(statement, other, entry, every)));
            }

            return possible;
        }

        private static bool GoesTo(ISwitchOperation statement, ISwitchCaseOperation from, ISwitchCaseOperation to, long every) =>
            from.Body.SelectMany(Guards.SiteColumnRules.Nodes).Any(node => node is IBranchOperation { BranchKind: BranchKind.GoTo } jump
                && jump.Syntax is GotoStatementSyntax syntax
                && (syntax.CaseOrDefaultKeyword.IsKind(SyntaxKind.DefaultKeyword)
                    ? to.Clauses.Any(static clause => clause.CaseKind == CaseKind.Default)
                    : syntax.Expression is { } label && jump.SemanticModel?.GetConstantValue(label) is { HasValue: true, Value: { } value }
                        && (Named(to, every, sure: true) & Bit(value)) != 0));

        // The kinds a section's labels name; the default section takes what no other section names.
        private static long ByLabels(ISwitchOperation statement, ISwitchCaseOperation section, long every)
        {
            if (!section.Clauses.Any(static clause => clause.CaseKind == CaseKind.Default))
            {
                return Named(section, every, sure: false);
            }

            var others = statement.Cases.Where(other => !ReferenceEquals(other, section))
                .Aggregate(0L, (named, other) => named | Named(other, every, sure: true));
            return every & (~others | Named(section, every, sure: false));
        }

        // The kinds a section's labels name. Where only the sure ones count, a label with a when names nothing: a value of its kind
        // goes on where the when is false.
        private static long Named(ISwitchCaseOperation section, long every, bool sure) =>
            section.Clauses.Aggregate(0L, (named, clause) => named | clause switch
            {
                IPatternCaseClauseOperation { Guard: not null } when sure => 0L,
                ISingleValueCaseClauseOperation single => Bit(single.Value) ?? every,
                IPatternCaseClauseOperation pattern => Matches(pattern.Pattern, every) ?? every,
                _ => 0L,
            });

        // The kinds that get past a switch statement: those of the sections that don't leave, and without a default those no section names.
        private static long After(ISwitchOperation statement, long every)
        {
            var through = statement.Cases.Where(section => CanFinish(statement, section))
                .Aggregate(0L, (kinds, section) => kinds | InSection(statement, section, every));
            return statement.Cases.Any(static section => section.Clauses.Any(static clause => clause.CaseKind == CaseKind.Default))
                ? through
                : through | (every & ~statement.Cases.Aggregate(0L, (named, section) => named | Named(section, every, sure: true)));
        }

        // A section goes on behind its switch where a break of that switch is in it. A goto may lead to one.
        private static bool CanFinish(ISwitchOperation statement, ISwitchCaseOperation section) =>
            section.Body.SelectMany(Guards.SiteColumnRules.Nodes).Any(node => node is IBranchOperation branch
                && (branch.BranchKind == BranchKind.GoTo || SymbolEqualityComparer.Default.Equals(branch.Target, statement.ExitLabel)));

        /// <summary>True for the property that tells a value's kind (<c>JsonElement.ValueKind</c>, <c>Utf8JsonReader.TokenType</c>).</summary>
        public bool IsKind(ISymbol member) => _every.ContainsKey(member.OriginalDefinition);

        public bool ClaimsNothing(ISymbol member) => _claimNothing.Contains(member.OriginalDefinition);

        /// <summary>True for a member that only tells where a reader is, or moves it past a value.</summary>
        public bool TellsPosition(ISymbol member) => _position.Contains(member.OriginalDefinition);

        /// <summary>True for <c>Utf8JsonReader.Read</c>, whose false answer says there was no token.</summary>
        public bool IsNextToken(ISymbol member) => _reads.Contains(member.OriginalDefinition);

        /// <summary>True for a call that moves a reader to another token.</summary>
        public bool Advances(IMethodSymbol method) => _advances.Contains(method.OriginalDefinition);

        /// <summary>The kinds a read is valid for, one bit for each; false where .NET says nothing about them.</summary>
        public bool TryGetRequired(ISymbol member, out long kinds) => _required.TryGetValue(member.OriginalDefinition, out kinds);

        /// <summary>
        /// The kinds <paramref name="subject"/> can have where <paramref name="condition"/> is <paramref name="truth"/>. A condition that
        /// says nothing about its kind leaves every bit set.
        /// </summary>
        public long Possible(IOperation condition, bool truth, ISymbol subject)
        {
            switch (condition)
            {
                case IParenthesizedOperation parenthesized:
                    return Possible(parenthesized.Operand, truth, subject);
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not:
                    return Possible(not.Operand, !truth, subject);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } logical:
                    var left = Possible(logical.LeftOperand, truth, subject);
                    var right = Possible(logical.RightOperand, truth, subject);
                    return (logical.OperatorKind == BinaryOperatorKind.ConditionalAnd) == truth ? left & right : left | right;
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } compare:
                    return PossibleOfComparison(compare, truth, subject);
                case IIsPatternOperation test:
                    return PossibleOfPattern(test, truth, subject);
                case IInvocationOperation or IPropertyReferenceOperation:
                    return PossibleOfTest(condition, truth, subject);
                default:
                    return ~0L;
            }
        }

        /// <summary>The variable a read is made on: a local, a parameter or a field; null for any other expression.</summary>
        public static ISymbol? Subject(IOperation? instance) =>
            instance switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                IFieldReferenceOperation field => field.Field,
                IParenthesizedOperation parenthesized => Subject(parenthesized.Operand),
                IConversionOperation { IsImplicit: true } conversion => Subject(conversion.Operand),
                _ => null,
            };

        private long PossibleOfComparison(IBinaryOperation compare, bool truth, ISymbol subject)
        {
            var kind = KindOf(compare.LeftOperand, subject) ?? KindOf(compare.RightOperand, subject);
            var constant = compare.LeftOperand.ConstantValue.HasValue ? compare.LeftOperand : compare.RightOperand;
            if (kind is null || Bit(constant) is not { } bit)
            {
                return ~0L;
            }

            return (compare.OperatorKind == BinaryOperatorKind.Equals) == truth ? bit : _every[kind] & ~bit;
        }

        // A call of a method that only returns a kind test is that test.
        private long PossibleOfTest(IOperation call, bool truth, ISymbol subject)
        {
            if (PassedBy?.Invoke(call) is not { Read: { Comparison: { } compare } read, Instance: var instance }
                || !SymbolEqualityComparer.Default.Equals(Subject(instance), subject))
            {
                return ~0L;
            }

            var constant = compare.RightOperand.ConstantValue.HasValue ? compare.RightOperand : compare.LeftOperand;
            if (Bit(constant) is not { } bit)
            {
                return ~0L;
            }

            return (compare.OperatorKind == BinaryOperatorKind.Equals) == truth ? bit : _every[read.Member.OriginalDefinition] & ~bit;
        }

        private long PossibleOfPattern(IIsPatternOperation test, bool truth, ISymbol subject)
        {
            if (KindOf(test.Value, subject) is { } kind)
            {
                if (Matches(test.Pattern, _every[kind]) is not { } set)
                {
                    return ~0L;
                }

                return truth ? set : _every[kind] & ~set;
            }

            // value is { ValueKind: JsonValueKind.String }, or its negation: only a match says what the kind is.
            var tested = test.Pattern;
            while (tested is INegatedPatternOperation negation)
            {
                tested = negation.Pattern;
                truth = !truth;
            }

            return truth && SymbolEqualityComparer.Default.Equals(Subject(test.Value), subject) ? ByProperties(tested) : ~0L;
        }

        // The kinds a value that matches a property pattern can have.
        private long ByProperties(IPatternOperation pattern) =>
            pattern is IRecursivePatternOperation recursive
                ? recursive.PropertySubpatterns
                    .Select(part => part.Member is IPropertyReferenceOperation member && IsKind(member.Property)
                        ? Matches(part.Pattern, _every[member.Property.OriginalDefinition]) ?? ~0L
                        : ~0L)
                    .Aggregate(~0L, (kinds, next) => kinds & next)
                : ~0L;

        // The kinds a pattern on the kind accepts, or null where it isn't made of constants.
        private static long? Matches(IPatternOperation pattern, long every)
        {
            switch (pattern)
            {
                case IConstantPatternOperation constant:
                    return Bit(constant.Value);
                case INegatedPatternOperation negated:
                    return Matches(negated.Pattern, every) is { } inner ? every & ~inner : null;
                case IBinaryPatternOperation binary:
                    var left = Matches(binary.LeftPattern, every);
                    var right = Matches(binary.RightPattern, every);
                    if (left is null || right is null)
                    {
                        return null;
                    }

                    return binary.OperatorKind == BinaryOperatorKind.Or ? left | right : left & right;
                default:
                    return null;
            }
        }

        private ISymbol? KindOf(IOperation operand, ISymbol subject)
        {
            var current = operand;
            while (current is IConversionOperation conversion)
            {
                current = conversion.Operand;
            }

            if (current is ILocalReferenceOperation kept)
            {
                // A kind kept in a local is that kind while neither the local nor the value changes.
                return InitialValue(kept) is { } initial && KindOf(initial, subject) is { } held && PathConditions.StillHolds(initial, operand, subject, this)
                    ? held
                    : null;
            }

            if (PassedBy?.Invoke(current) is { Read: { Comparison: null } passed, Instance: var handed })
            {
                return IsKind(passed.Member) && SymbolEqualityComparer.Default.Equals(Subject(handed), subject) ? passed.Member.OriginalDefinition : null;
            }

            return current is IPropertyReferenceOperation read && IsKind(read.Property) && SymbolEqualityComparer.Default.Equals(Subject(read.Instance), subject)
                ? read.Property.OriginalDefinition
                : null;
        }

        /// <summary>The value a local is declared with, where nothing writes it afterwards; null otherwise.</summary>
        internal static IOperation? InitialValue(ILocalReferenceOperation reference)
        {
            var nodes = PathConditions.Root(reference).DescendantsAndSelf().ToList();
            var declarator = nodes.OfType<IVariableDeclaratorOperation>()
                .FirstOrDefault(declared => SymbolEqualityComparer.Default.Equals(declared.Symbol, reference.Local));
            var written = nodes.SelectMany(WriteTargets.TargetsOf)
                .Any(target => SymbolEqualityComparer.Default.Equals(Subject(target), reference.Local));
            return written ? null : declarator?.Initializer?.Value;
        }

        // A constant of one of the two JSON kind enums, as a bit.
        private static long? Bit(IOperation constant) =>
            constant.ConstantValue is { HasValue: true, Value: { } value } ? Bit(value) : null;

        private static long Bit(object value) => 1L << Convert.ToInt32(value, System.Globalization.CultureInfo.InvariantCulture);

        private void AddElement(INamedTypeSymbol? element, INamedTypeSymbol? kinds)
        {
            if (element is null || kinds is null)
            {
                return;
            }

            var number = Named(kinds, "Number");
            var text = Named(kinds, "String");
            AddMembers(_every, element, Bits(kinds, _ => true), "ValueKind");
            AddMembers(_required, element, Named(kinds, "Array"), "GetArrayLength", "EnumerateArray", "this[]");
            AddMembers(_required, element, Named(kinds, "Object"), "EnumerateObject", "GetProperty", "GetPropertyCount", "TryGetProperty");
            AddMembers(_required, element, text | Named(kinds, "Null"), "GetString");
            AddMembers(_required, element, Named(kinds, "True") | Named(kinds, "False"), "GetBoolean");
            AddMembers(_required, element, number, NumberReads);
            AddMembers(_required, element, text, TextReads);
        }

        private void AddReader(INamedTypeSymbol? reader, INamedTypeSymbol? kinds)
        {
            if (reader is null || kinds is null)
            {
                return;
            }

            var number = Named(kinds, "Number");
            var text = Named(kinds, "String") | Named(kinds, "PropertyName");
            AddMembers(_every, reader, Bits(kinds, _ => true), "TokenType");
            AddMembers(_required, reader, text | Named(kinds, "Null"), "GetString");
            AddMembers(_required, reader, Named(kinds, "True") | Named(kinds, "False"), "GetBoolean");
            AddMembers(_required, reader, number, NumberReads);
            AddMembers(_required, reader, text, TextReads);
        }

        private static long Named(INamedTypeSymbol kinds, string name) => Bits(kinds, field => string.Equals(field.Name, name, StringComparison.Ordinal));

        private static long Bits(INamedTypeSymbol kinds, Func<IFieldSymbol, bool> wanted) =>
            kinds.GetMembers().OfType<IFieldSymbol>().Where(field => field.HasConstantValue && wanted(field))
                .Aggregate(
                    0L,
                    (bits, field) => bits | Bit(field.ConstantValue ?? throw new System.Diagnostics.UnreachableException("JSON kind enum members have non-null constant values.")));

        private static void AddMembers(HashSet<ISymbol> into, INamedTypeSymbol? type, params string[] names)
        {
            foreach (var member in names.SelectMany(name => type?.GetMembers(name) ?? System.Collections.Immutable.ImmutableArray<ISymbol>.Empty))
            {
                into.Add(member);
            }
        }

        private static void AddMembers(Dictionary<ISymbol, long> into, INamedTypeSymbol type, long kinds, params string[] names)
        {
            foreach (var member in names.SelectMany(name => type.GetMembers(name)))
            {
                into[member] = kinds;
            }
        }
    }
}
