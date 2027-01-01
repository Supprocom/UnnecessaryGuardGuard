using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// One side of a test hands on a value read from what was tested, or a result carrying data of the run; the other puts a constant,
    /// an empty value or a default in its place. The same question for <c>?:</c>, a switch expression, an <c>if</c> and <c>else</c> that
    /// assign, and an early return. It is silent where the failing side is recorded, and where the constant is what the other side would
    /// have given for that input, or UGG can't work out what that is.
    /// </summary>
    internal static class ReplacedValues
    {
        public static IEnumerable<ReplacedValue> Find(Compilation compilation, IOperation body, Func<IOperation, bool> traces)
        {
            var reading = new Reading(compilation, body, traces);
            return body.DescendantsAndSelf().SelectMany(reading.Of).ToList();
        }

        private sealed class Reading
        {
            private readonly Compilation _compilation;
            private readonly IOperation _body;
            private readonly Func<IOperation, bool> _traces;
            private readonly Lazy<LocalIndex> _locals;

            public Reading(Compilation compilation, IOperation body, Func<IOperation, bool> traces)
            {
                _compilation = compilation;
                _body = body;
                _traces = traces;
                _locals = new Lazy<LocalIndex>(IndexLocals);
            }

            public IEnumerable<ReplacedValue> Of(IOperation operation) => operation switch
            {
                IConditionalOperation { Syntax: ConditionalExpressionSyntax, WhenFalse: { } otherwise } choice =>
                    Either(choice.Syntax, choice, choice.Condition, choice.WhenTrue, otherwise),
                IConditionalOperation { Syntax: IfStatementSyntax, WhenFalse: { } otherwise } choice => Assigned(choice, otherwise).Concat(Returned(choice)),
                IConditionalOperation { Syntax: IfStatementSyntax } choice => Returned(choice),
                ISwitchExpressionOperation dispatch => Arms(dispatch),
                _ => Enumerable.Empty<ReplacedValue>(),
            };

            // `c ? a : b`: whichever side is the constant one.
            private IEnumerable<ReplacedValue> Either(SyntaxNode node, IOperation choice, IOperation condition, IOperation whenTrue, IOperation whenFalse)
            {
                if (Replaces(condition, whenTrue, whenFalse, constantWhenTrue: true) is { } first)
                {
                    yield return new ReplacedValue(node, choice, condition, first, ConstantWhenFalse: false);
                }
                else if (Replaces(condition, whenFalse, whenTrue, constantWhenTrue: false) is { } second)
                {
                    yield return new ReplacedValue(node, choice, condition, second, ConstantWhenFalse: true);
                }
            }

            // `x switch { true => read, false => [] }`: two arms, the switched value the test.
            private IEnumerable<ReplacedValue> Arms(ISwitchExpressionOperation dispatch) =>
                dispatch.Arms.Length == 2 && dispatch.Value.Type?.SpecialType == SpecialType.System_Boolean && dispatch.Arms.All(arm => arm.Guard is null)
                    && dispatch.Arms[0].Pattern is IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: bool first } }
                    ? Either(dispatch.Syntax, dispatch, dispatch.Value, dispatch.Arms[first ? 0 : 1].Value, dispatch.Arms[first ? 1 : 0].Value)
                    : Enumerable.Empty<ReplacedValue>();

            private IEnumerable<ReplacedValue> Assigned(IConditionalOperation choice, IOperation otherwise)
            {
                if (LastAssignment(choice.WhenTrue) is not { } first || LastAssignment(otherwise) is not { } second
                    || SymbolOf(first.Target) is not { } target || !SymbolEqualityComparer.Default.Equals(target, SymbolOf(second.Target)))
                {
                    yield break;
                }

                if (Replaces(choice.Condition, first.Value, second.Value, constantWhenTrue: true) is { } yes && Unrecorded(choice.WhenTrue, target))
                {
                    yield return new ReplacedValue(choice.Syntax, choice, choice.Condition, yes, ConstantWhenFalse: false);
                }
                else if (Replaces(choice.Condition, second.Value, first.Value, constantWhenTrue: false) is { } no && Unrecorded(otherwise, target))
                {
                    yield return new ReplacedValue(choice.Syntax, choice, choice.Condition, no, ConstantWhenFalse: true);
                }
            }

            // `if (c) { return a; } return b;`, with whatever leads up to the second return, or `else { return b; }`.
            private IEnumerable<ReplacedValue> Returned(IConditionalOperation choice)
            {
                if (LastReturn(choice.WhenTrue) is not { } first)
                {
                    yield break;
                }

                var rest = choice.WhenFalse is { } otherwise
                    ? ImmutableArray.Create(otherwise)
                    : choice.Parent is IBlockOperation block
                        ? block.Operations.SkipWhile(other => !ReferenceEquals(other, choice)).Skip(count: 1).ToImmutableArray()
                        : ImmutableArray<IOperation>.Empty;
                var at = 0;
                while (at < rest.Length && LastReturn(rest[at]) is null)
                {
                    at++;
                }

                if (at == rest.Length || LastReturn(rest[at]) is not { } second)
                {
                    yield break;
                }

                if (Replaces(choice.Condition, first, second, constantWhenTrue: true) is { } yes && Unrecorded(choice.WhenTrue, target: null))
                {
                    yield return new ReplacedValue(choice.Syntax, choice, choice.Condition, yes, ConstantWhenFalse: false);
                }
                else if (at == 0 && Replaces(choice.Condition, second, first, constantWhenTrue: false) is { } no && Unrecorded(rest[0], target: null))
                {
                    yield return new ReplacedValue(choice.Syntax, choice, choice.Condition, no, ConstantWhenFalse: true);
                }
            }

            private static ISimpleAssignmentOperation? LastAssignment(IOperation? branch) => branch switch
            {
                IBlockOperation block => LastAssignment(block.Operations.LastOrDefault()),
                IExpressionStatementOperation { Operation: ISimpleAssignmentOperation assignment } => assignment,
                _ => null,
            };

            private static IOperation? LastReturn(IOperation? branch) => branch switch
            {
                IBlockOperation block => LastReturn(block.Operations.LastOrDefault()),
                IReturnOperation { Kind: OperationKind.Return } exit => exit.ReturnedValue,
                _ => null,
            };

            // The same walk as for a catch: a record counts where every path of the constant side runs it.
            private bool Unrecorded(IOperation side, ISymbol? target) =>
                ExceptionPaths.SomePathIsUnrecorded(side, ImmutableArray.Create(side), part => _traces(part) || WritesWhatIsReported(part, target));

            // A count or a reason set on this side that a log, a print or a throw takes, here or elsewhere. Putting a field back to
            // nothing says nothing of a value that was replaced.
            private bool WritesWhatIsReported(IOperation part, ISymbol? target) =>
                part.DescendantsAndSelf().Any(node => Written(node) is { } symbol
                    && !PutsNothing(node)
                    && !SymbolEqualityComparer.Default.Equals(symbol, target)
                    && SymbolReads.ReferencesTo(_compilation, symbol).Any(IsReportedRead));

            // `n = 0`, `name = null`, `list = []`, `x = default`. A false is an answer, so it is not among them.
            private static bool PutsNothing(IOperation node)
            {
                if (node is not ISimpleAssignmentOperation assignment)
                {
                    return false;
                }

                var value = Strip(assignment.Value);
                return value is IDefaultValueOperation || IsEmpty(value) || ConstantReads.IsNull(value) || ConstantReads.IsZero(value);
            }

            private static ISymbol? Written(IOperation node) => node switch
            {
                IAssignmentOperation assignment => SymbolOf(assignment.Target),
                IIncrementOrDecrementOperation step => SymbolOf(step.Target),
                _ => null,
            };

            private bool IsReportedRead(SimpleNameSyntax name)
            {
                foreach (var up in name.Ancestors())
                {
                    if (up is ThrowStatementSyntax or ThrowExpressionSyntax)
                    {
                        return true;
                    }

                    if (up is InvocationExpressionSyntax call
                        && CompilationModels.Of(_compilation, call.SyntaxTree).GetOperation(call) is IInvocationOperation invocation
                        && (SiteColumnRules.IsLogging(_compilation, invocation) || SiteColumnRules.IsDiagnosticReport(_compilation, invocation)
                            || _traces(invocation)))
                    {
                        return true;
                    }

                    if (up is StatementSyntax or MemberDeclarationSyntax)
                    {
                        break;
                    }
                }

                return false;
            }

            private static ISymbol? SymbolOf(IOperation node) => node switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                IFieldReferenceOperation field => field.Field,
                IPropertyReferenceOperation property => property.Property,
                _ => null,
            };

            // The constant of this side where it takes the place of data the other side has, else null.
            private IOperation? Replaces(IOperation condition, IOperation side, IOperation other, bool constantWhenTrue)
            {
                if (IsOfAnotherRule(condition))
                {
                    return null;
                }

                var constant = Strip(side);
                var data = Strip(other);
                if (constant is IObjectCreationOperation made && !IsEmpty(made))
                {
                    if (data is not IObjectCreationOperation full || !SymbolEqualityComparer.Default.Equals(made.Constructor, full.Constructor)
                        || !Reads(condition).Any())
                    {
                        return null;
                    }

                    var tested = Tested(condition, constantWhenTrue);
                    foreach (var argument in made.Arguments)
                    {
                        var value = Strip(argument.Value);
                        var normal = full.Arguments.FirstOrDefault(candidate => SymbolEqualityComparer.Default.Equals(candidate.Parameter, argument.Parameter))?.Value;
                        // A true or false in a result is the method telling the caller which way it went.
                        if (normal is not null && value.Type?.SpecialType != SpecialType.System_Boolean && IsConstant(value) && !IsConstant(Strip(normal))
                            && Differs(value, Strip(normal), tested))
                        {
                            return value;
                        }
                    }

                    return null;
                }

                return IsConstant(constant) && constant.Type?.SpecialType != SpecialType.System_Boolean && !IsConstant(data)
                    && IsReadFromWhatIsTested(condition, data) && Differs(constant, data, Tested(condition, constantWhenTrue))
                        ? constant
                        : null;
            }

            // A null test, a type test and a Try call have rules of their own.
            private static bool IsOfAnotherRule(IOperation condition) =>
                condition.DescendantsAndSelf().Any(node => node switch
                {
                    IIsTypeOperation or IIsPatternOperation => true,
                    IBinaryOperation binary => ConstantReads.IsNull(Strip(binary.LeftOperand)) || ConstantReads.IsNull(Strip(binary.RightOperand)),
                    IInvocationOperation call => call.TargetMethod.Parameters.Any(parameter => parameter.RefKind == RefKind.Out),
                    _ => false,
                });

            // A constant other than null and other than a negative number (the not-found answer), an empty value, or default.
            private static bool IsConstant(IOperation value)
            {
                if (IsEmpty(value))
                {
                    return true;
                }

                if (value is IDefaultValueOperation)
                {
                    return value.Type is { IsValueType: true };
                }

                return value.ConstantValue is { HasValue: true, Value: { } held } && !(AsNumber(held) is < 0);
            }

            private static bool IsEmpty(IOperation value) => value switch
            {
                ICollectionExpressionOperation collection => collection.Elements.IsEmpty,
                IObjectCreationOperation creation => creation.Arguments.IsEmpty && creation.Initializer is null or { Initializers.IsEmpty: true }
                    && creation.Type is INamedTypeSymbol type && type.AllInterfaces.Any(face => face.SpecialType == SpecialType.System_Collections_IEnumerable),
                IInvocationOperation { TargetMethod: { IsStatic: true, Name: "Empty", Parameters.IsEmpty: true } method } =>
                    method.ContainingType.SpecialType == SpecialType.System_Array || IsLinq(method),
                IFieldReferenceOperation { Field: { IsStatic: true, Name: "Empty", ContainingType.SpecialType: SpecialType.System_String } } => true,
                _ => value.ConstantValue is { HasValue: true, Value: string { Length: 0 } },
            };

            private static bool IsLinq(IMethodSymbol method) =>
                method.ContainingType is { Name: "Enumerable", ContainingNamespace: { Name: "Linq", ContainingNamespace.Name: "System" } };

            private static double? AsNumber(object held) => held switch
            {
                sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal =>
                    Convert.ToDouble(held, System.Globalization.CultureInfo.InvariantCulture),
                _ => null,
            };

            // `File.Exists(path) ? File.ReadAllBytes(path)`, `list.Count > 0 ? list[0]`: a call or a member of what the test asks about.
            private bool IsReadFromWhatIsTested(IOperation condition, IOperation data)
            {
                var asked = Strip(condition);
                while (asked is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation)
                {
                    asked = Strip(negation.Operand);
                }

                var isQuestion = asked is IInvocationOperation or IPropertyReferenceOperation
                    || (asked is IBinaryOperation binary && new[] { binary.LeftOperand, binary.RightOperand }.Any(side => Strip(side) is IPropertyReferenceOperation or IInvocationOperation));
                if (!isQuestion)
                {
                    return false;
                }

                var source = data is ILocalReferenceOperation local && Initializer(local.Local) is { } initial ? Strip(initial) : data;
                if (asked is IBinaryOperation comparison
                    && (SyntaxFactory.AreEquivalent(source.Syntax, Strip(comparison.LeftOperand).Syntax)
                        || SyntaxFactory.AreEquivalent(source.Syntax, Strip(comparison.RightOperand).Syntax)))
                {
                    return false;
                }

                var subjects = Reads(condition).ToImmutableHashSet<ISymbol>(SymbolEqualityComparer.Default);
                return source is IInvocationOperation or IPropertyReferenceOperation or IArrayElementReferenceOperation
                    && Reads(source).Any(subjects.Contains);
            }

            private static IEnumerable<ISymbol> Reads(IOperation operation) =>
                operation.DescendantsAndSelf().Select(node => node switch
                {
                    ILocalReferenceOperation local => (ISymbol?)local.Local,
                    IParameterReferenceOperation parameter => parameter.Parameter,
                    IFieldReferenceOperation { Field.IsConst: false } field => field.Field,
                    _ => null,
                }).OfType<ISymbol>();

            // What the test says about a value on the constant side: a number it equals, or that it holds nothing. Null: nothing of the kind.
            private static (ISymbol Symbol, Known Value)? Tested(IOperation condition, bool holds)
            {
                var operation = Strip(condition);
                switch (operation)
                {
                    case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation:
                        return Tested(negation.Operand, !holds);
                    case IBinaryOperation binary:
                        {
                            var (left, right) = (Strip(binary.LeftOperand), Strip(binary.RightOperand));
                            if (!right.ConstantValue.HasValue || right.ConstantValue.Value is not { } held || AsNumber(held) is not { } number)
                            {
                                return null;
                            }

                            var equal = (binary.OperatorKind == BinaryOperatorKind.Equals && holds) || (binary.OperatorKind == BinaryOperatorKind.NotEquals && !holds);
                            if (left is IPropertyReferenceOperation { Property.Name: "Length" or "Count", Instance: { } instance } && SymbolOf(Strip(instance)) is { } counted)
                            {
                                var none = number is 0
                                    ? equal || (binary.OperatorKind == BinaryOperatorKind.GreaterThan && !holds) || (binary.OperatorKind == BinaryOperatorKind.LessThanOrEqual && holds)
                                    : number is 1 && ((binary.OperatorKind == BinaryOperatorKind.LessThan && holds) || (binary.OperatorKind == BinaryOperatorKind.GreaterThanOrEqual && !holds));
                                return none ? (counted, Known.Nothing) : null;
                            }

                            return equal && SymbolOf(left) is { } symbol ? (symbol, Known.Of(number)) : null;
                        }

                    case IInvocationOperation call when IsLinq(call.TargetMethod) && string.Equals(call.TargetMethod.Name, "Any", StringComparison.Ordinal) && call.Arguments.Length == 1:
                        return !holds && SymbolOf(Strip(call.Arguments[0].Value)) is { } any ? (any, Known.Nothing) : null;
                    case IInvocationOperation { TargetMethod: { Name: "IsNullOrEmpty", ContainingType.SpecialType: SpecialType.System_String } } text:
                        return holds && SymbolOf(Strip(text.Arguments[0].Value)) is { } empty ? (empty, Known.Nothing) : null;
                    default:
                        return null;
                }
            }

            // Whether the normal path would not give the constant for the failing input. With nothing said about the input, or where the
            // normal value does not come from what the test is about, it would not; where it does, only a value worked out says so.
            private bool Differs(IOperation constant, IOperation normal, (ISymbol Symbol, Known Value)? tested)
            {
                if (tested is not { } fact || !DependsOn(normal, fact.Symbol, new HashSet<ISymbol>(SymbolEqualityComparer.Default)))
                {
                    return true;
                }

                var bound = new Dictionary<ISymbol, Known>(SymbolEqualityComparer.Default) { [fact.Symbol] = fact.Value };
                var given = Work(normal, bound, new HashSet<ISymbol>(SymbolEqualityComparer.Default));
                if (given.Throws)
                {
                    return true;
                }

                if (given.Empty)
                {
                    return !IsEmpty(constant);
                }

                return given.Number is { } number
                    && !(constant.ConstantValue is { HasValue: true, Value: { } held } && AsNumber(held) is { } own && own.Equals(number));
            }

            private bool DependsOn(IOperation value, ISymbol symbol, HashSet<ISymbol> seen) =>
                Reads(value).Any(read => SymbolEqualityComparer.Default.Equals(read, symbol)
                    || (read is ILocalSymbol local && seen.Add(local)
                        && (IsRewritten(local) || (Initializer(local) is { } initial && DependsOn(initial, symbol, seen)))));

            private bool IsRewritten(ILocalSymbol local) => _locals.Value.Rewritten.Contains(local);

            private IOperation? Initializer(ILocalSymbol local)
            {
                var locals = _locals.Value;
                return !locals.Rewritten.Contains(local) && locals.Initializers.TryGetValue(local, out var initial)
                    ? initial
                    : null;
            }

            private LocalIndex IndexLocals()
            {
                var rewritten = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
                var initializers = new Dictionary<ILocalSymbol, IOperation?>(SymbolEqualityComparer.Default);
                foreach (var node in _body.DescendantsAndSelf())
                {
                    if (node is IAssignmentOperation or IIncrementOrDecrementOperation && Written(node) is ILocalSymbol written)
                    {
                        rewritten.Add(written);
                    }
                    else if (node is IVariableDeclaratorOperation declarator && !initializers.ContainsKey(declarator.Symbol))
                    {
                        initializers.Add(declarator.Symbol, declarator.Initializer?.Value);
                    }
                }

                return new LocalIndex(rewritten, initializers);
            }

            // The normal value for the failing input, worked out from a few facts of .NET and from source methods that are one expression.
            private Known Work(IOperation value, Dictionary<ISymbol, Known> bound, HashSet<ISymbol> entered)
            {
                var operation = Strip(value);
                if (operation.ConstantValue is { HasValue: true, Value: { } held })
                {
                    return held is string { Length: 0 } ? Known.Nothing : AsNumber(held) is { } literal ? Known.Of(literal) : default;
                }

                if (IsEmpty(operation))
                {
                    return Known.Nothing;
                }

                if (SymbolOf(operation) is { } symbol && bound.TryGetValue(symbol, out var known))
                {
                    return known;
                }

                switch (operation)
                {
                    case ILocalReferenceOperation local when Initializer(local.Local) is { } initial:
                        return Work(initial, bound, entered);
                    case IPropertyReferenceOperation { Property.Name: "Length" or "Count", Instance: { } instance }:
                        return Work(instance, bound, entered).Empty ? Known.Of(0) : default;
                    case IArrayElementReferenceOperation element:
                        return Work(element.ArrayReference, bound, entered).Empty ? Known.Thrown : default;
                    case IBinaryOperation { OperatorMethod: null } binary:
                        {
                            var (left, right) = (Work(binary.LeftOperand, bound, entered).Number, Work(binary.RightOperand, bound, entered).Number);
                            return left is { } a && right is { } b
                                ? binary.OperatorKind switch
                                {
                                    BinaryOperatorKind.Add => Known.Of(a + b),
                                    BinaryOperatorKind.Subtract => Known.Of(a - b),
                                    BinaryOperatorKind.Multiply => Known.Of(a * b),
                                    _ => default,
                                }
                                : default;
                        }

                    case IInvocationOperation call:
                        return Called(call, bound, entered);
                    default:
                        return default;
                }
            }

            private Known Called(IInvocationOperation call, Dictionary<ISymbol, Known> bound, HashSet<ISymbol> entered)
            {
                var method = call.TargetMethod;
                var first = call.Instance ?? call.Arguments.FirstOrDefault()?.Value;
                if (IsLinq(method) && first is not null && Work(first, bound, entered).Empty)
                {
                    return method.Name switch
                    {
                        "Where" or "Select" or "SelectMany" or "Distinct" or "OrderBy" or "OrderByDescending" or "ToList" or "ToArray" => Known.Nothing,
                        "Count" or "LongCount" or "Sum" => Known.Of(0),
                        "First" or "Last" or "Single" or "Max" or "Min" or "Average" => Known.Thrown,
                        _ => default,
                    };
                }

                // Splitting an empty string gives no parts only where empty ones are removed.
                if (method is { Name: "Split", ContainingType.SpecialType: SpecialType.System_String })
                {
                    return call.Instance is { } text && Work(text, bound, entered).Empty
                        && call.Arguments.Any(argument => string.Equals(argument.Parameter?.Type.Name, "StringSplitOptions", StringComparison.Ordinal)
                            && argument.Value.ConstantValue is { HasValue: true, Value: int options } && (options & (int)StringSplitOptions.RemoveEmptyEntries) != 0)
                            ? Known.Nothing
                            : default;
                }

                if (!SiteColumnRules.CanInspectHelperBody(_compilation, method, out var body) || body is null || !entered.Add(method))
                {
                    return default;
                }

                var returns = SiteColumnRules.Nodes(body).OfType<IReturnOperation>().ToList();
                var answer = default(Known);
                if (returns is [{ ReturnedValue: { } returned }])
                {
                    var given = new Dictionary<ISymbol, Known>(SymbolEqualityComparer.Default);
                    foreach (var argument in call.Arguments)
                    {
                        if (argument.Parameter is { } parameter)
                        {
                            given[parameter.OriginalDefinition] = Work(argument.Value, bound, entered);
                        }
                    }

                    answer = Work(returned, given, entered);
                }

                entered.Remove(method);
                return answer;
            }

            private static IOperation Strip(IOperation operation) => ValidityTests.StripConversions(operation) ?? operation;

            private sealed class LocalIndex
            {
                public LocalIndex(HashSet<ILocalSymbol> rewritten, Dictionary<ILocalSymbol, IOperation?> initializers)
                {
                    Rewritten = rewritten;
                    Initializers = initializers;
                }

                public HashSet<ILocalSymbol> Rewritten { get; }

                public Dictionary<ILocalSymbol, IOperation?> Initializers { get; }
            }
        }

        // What is worked out of a value: a number, that it holds nothing, that getting it throws; the default is "not known".
        private readonly record struct Known(double? Number, bool Empty, bool Throws)
        {
            public static Known Nothing => new(null, Empty: true, Throws: false);

            public static Known Thrown => new(null, Empty: false, Throws: true);

            public static Known Of(double number) => new(number, Empty: false, Throws: false);
        }
    }
}
