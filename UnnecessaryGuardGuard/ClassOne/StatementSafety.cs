using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// Which statements the proof may carry a state through. Between a part and the check that covers it there may be
    /// no exit, no call outside the operation table, no write except to locals, and no operation that can throw unless
    /// the same operation already ran before the part (spec section 3).
    /// </summary>
    internal static class StatementSafety
    {
        /// <summary>
        /// True for a statement with no branch, loop, short-circuit, conditional expression or exit inside, so that the
        /// effects of its operations all happen, in order.
        /// </summary>
        public static bool IsStraightLine(IOperation statement)
        {
            if (statement is not (IExpressionStatementOperation or IVariableDeclarationGroupOperation))
            {
                return false;
            }

            foreach (IOperation node in statement.DescendantsAndSelf())
            {
                bool breaksLine = node.Kind is OperationKind.Conditional or OperationKind.Coalesce or OperationKind.CoalesceAssignment
                    or OperationKind.ConditionalAccess or OperationKind.SwitchExpression or OperationKind.Switch or OperationKind.Try
                    or OperationKind.Lock or OperationKind.Using or OperationKind.UsingDeclaration or OperationKind.AnonymousFunction
                    or OperationKind.LocalFunction or OperationKind.Throw or OperationKind.Return or OperationKind.YieldReturn
                    or OperationKind.Branch or OperationKind.Await or OperationKind.Labeled
                    || node is ILoopOperation
                    || node is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr };
                if (breaksLine)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// True when a statement is an assignment, an increment or a declaration of locals, from expressions that call
        /// nothing outside the operation table and create nothing. The statement may throw only where the same operation
        /// ran before the part (<paramref name="ran"/>) and nothing it reads was written since (<paramref name="written"/>).
        /// </summary>
        public static bool IsCarriable(IOperation statement, FactContext context, IReadOnlyList<IOperation> ran, ISet<ISymbol> written)
        {
            if (!IsStraightLine(statement))
            {
                return false;
            }

            var writes = new List<ISymbol>();
            foreach (IOperation node in statement.DescendantsAndSelf())
            {
                if (node is IAssignmentOperation or IIncrementOrDecrementOperation or IVariableDeclaratorOperation or IVariableDeclarationOperation or IVariableDeclarationGroupOperation or IExpressionStatementOperation)
                {
                    // UGG override: UGG3002
                    // Why: a write that carries no fact stops the scan of the statement; the statement is then not safe, so the part that follows it is proven without its facts: UGG says less, never more
                    if (!CarriableWrite(node, context, writes))
                    {
                        return false;
                    }

                    continue;
                }

                // UGG override: UGG3002
                // Why: an impure node stops the scan of the statement; the statement is then not safe, so the part that follows it is proven without its facts: UGG says less, never more
                if (!IsPureNode(node, context.Compilation) || (CanThrow(node) && !RanBefore(node, ran, written)))
                {
                    return false;
                }
            }

            foreach (ISymbol symbol in writes)
            {
                written.Add(symbol);
            }

            return true;
        }

        private const byte QuietAlways = 0;
        private const byte QuietNever = 1;
        private const byte QuietNeedsRanCheck = 2;

        private static readonly StrongBox<byte> QuietAlwaysBox = new(QuietAlways);
        private static readonly StrongBox<byte> QuietNeverBox = new(QuietNever);
        private static readonly StrongBox<byte> QuietNeedsRanCheckBox = new(QuietNeedsRanCheck);

        // Whether a condition is quiet whatever ran before it, never quiet (impure or writes), or needs the ran-before check.
        private static readonly ConditionalWeakTable<Compilation, ConditionalWeakTable<IOperation, StrongBox<byte>>> ConditionQuietCache = new();
        private static readonly HashSet<ISymbol> EmptySymbols = new(SymbolEqualityComparer.Default);

        /// <summary>
        /// True when every operation of a condition is pure and can throw only where the same operation already ran.
        /// </summary>
        public static bool IsQuietCondition(IOperation condition, IReadOnlyList<IOperation> ran, ISet<ISymbol> written, Compilation compilation)
        {
            ConditionalWeakTable<IOperation, StrongBox<byte>> byCondition =
                ConditionQuietCache.GetValue(compilation, static _ => new ConditionalWeakTable<IOperation, StrongBox<byte>>());
            byte kind = byCondition.TryGetValue(condition, out var cached)
                ? cached.Value
                : byCondition.GetValue(condition, key => BoxForQuietKind(ClassifyCondition(key, compilation))).Value;
            if (kind != QuietNeedsRanCheck)
            {
                return kind == QuietAlways;
            }

            if (ran.Count == 0)
            {
                return false;
            }

            var state = new QuietCheckState(ran, written);
            OperationWalk.Visit(condition, ref state, VisitQuietCheckNode);
            return state.IsQuiet;
        }

        private static StrongBox<byte> BoxForQuietKind(byte kind) =>
            kind switch
            {
                QuietAlways => QuietAlwaysBox,
                QuietNever => QuietNeverBox,
                _ => QuietNeedsRanCheckBox,
            };

        private static byte ClassifyCondition(IOperation condition, Compilation compilation)
        {
            var state = new ConditionClassifyState(compilation);
            OperationWalk.Visit(condition, ref state, VisitClassifyConditionNode);
            return state.NotQuiet ? QuietNever : state.MayThrow ? QuietNeedsRanCheck : QuietAlways;
        }

        private static bool VisitClassifyConditionNode(IOperation node, ref ConditionClassifyState state)
        {
            if (!IsPureNode(node, state.Compilation) || HasWrite(node))
            {
                state.NotQuiet = true;
                return false;
            }

            if (CanThrow(node))
            {
                state.MayThrow = true;
            }

            return true;
        }

        private static bool VisitQuietCheckNode(IOperation node, ref QuietCheckState state)
        {
            if (CanThrow(node) && !RanBefore(node, state.Ran, state.Written))
            {
                state.IsQuiet = false;
                return false;
            }

            return true;
        }

        private struct ConditionClassifyState
        {
            public ConditionClassifyState(Compilation compilation)
            {
                Compilation = compilation;
                NotQuiet = false;
                MayThrow = false;
            }

            public Compilation Compilation { get; }

            public bool NotQuiet { get; set; }

            public bool MayThrow { get; set; }
        }

        private struct QuietCheckState
        {
            public QuietCheckState(IReadOnlyList<IOperation> ran, ISet<ISymbol> written)
            {
                Ran = ran;
                Written = written;
                IsQuiet = true;
            }

            public IReadOnlyList<IOperation> Ran { get; }

            public ISet<ISymbol> Written { get; }

            public bool IsQuiet { get; set; }
        }

        /// <summary>
        /// True when a later short-circuited clause of the same guard condition can be evaluated safely in <paramref name="state"/>
        /// without side effects or introducing an exception that <paramref name="ran"/> did not already risk.
        /// </summary>
        public static bool CanEvaluateInState(IOperation condition, MethodFacts facts, FactState state, IReadOnlyList<IOperation> ran)
        {
            var scan = new EvaluateInStateScan(facts, state, ran);
            OperationWalk.Visit(condition, ref scan, VisitEvaluateInStateNode);
            return scan.CanEvaluate;
        }

        private static bool VisitEvaluateInStateNode(IOperation node, ref EvaluateInStateScan scan)
        {
            if (!IsPureNode(node, scan.Facts.Context.Compilation)
                || HasWrite(node)
                || node is IThrowOperation or IAwaitOperation
                || HasProvenNullReceiver(node, scan.Facts, scan.State)
                || (CanThrowInState(node, scan.Facts, scan.State) && !RanBefore(node, scan.Ran, EmptySymbols)))
            {
                scan.CanEvaluate = false;
                return false;
            }

            return true;
        }

        private struct EvaluateInStateScan
        {
            public EvaluateInStateScan(MethodFacts facts, FactState state, IReadOnlyList<IOperation> ran)
            {
                Facts = facts;
                State = state;
                Ran = ran;
                CanEvaluate = true;
            }

            public MethodFacts Facts { get; }

            public FactState State { get; }

            public IReadOnlyList<IOperation> Ran { get; }

            public bool CanEvaluate { get; set; }
        }

        /// <summary>The symbols a statement writes: assigned and incremented values and declared locals.</summary>
        public static IEnumerable<ISymbol> Writes(IOperation statement)
        {
            foreach (IOperation node in statement.DescendantsAndSelf())
            {
                foreach (IOperation target in WriteTargets.AssignedBy(node))
                {
                    if (SymbolOf(target) is { } written)
                    {
                        yield return written;
                    }
                }

                if (node is IVariableDeclaratorOperation declarator)
                {
                    yield return declarator.Symbol;
                }
            }
        }

        /// <summary>The local, parameter or field an operation refers to, or null.</summary>
        public static ISymbol? SymbolOf(IOperation? operation) =>
            operation switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                IFieldReferenceOperation field => field.Field,
                _ => null,
            };

        /// <summary>True when the operation can raise an exception (or leave) when it runs.</summary>
        public static bool CanThrow(IOperation node)
        {
            switch (node)
            {
                case IArrayElementReferenceOperation:
                case IObjectCreationOperation:
                case IArrayCreationOperation:
                case IAwaitOperation:
                case IThrowOperation:
                    return true;
                case IBinaryOperation binary:
                    return binary.IsChecked || (IsIntegerDivision(binary) && !binary.ConstantValue.HasValue);
                case IUnaryOperation unary:
                    return unary.IsChecked;
                case IConversionOperation conversion:
                    return !IsSpanImplicitConversion(conversion)
                        && (conversion.IsChecked || (!conversion.Conversion.IsImplicit && !conversion.Conversion.IsNumeric && !conversion.Conversion.IsIdentity));
                case IInvocationOperation invocation:
                    return !IsQuietCall(invocation);
                case IFieldReferenceOperation field:
                    return field.Instance is not null and not IInstanceReferenceOperation;
                case IPropertyReferenceOperation property:
                    return property.Instance is not null and not IInstanceReferenceOperation;
                default:
                    return false;
            }
        }

        private static bool IsIntegerDivision(IBinaryOperation binary) =>
            binary.OperatorKind is BinaryOperatorKind.Divide or BinaryOperatorKind.Remainder
            && FactTypes.FamilyOf(binary.Type) == FactFamily.Integer;

        private static readonly string[] QuietFloatMathMembers =
        {
            "Abs",
            "Acos",
            "Acosh",
            "Asin",
            "Asinh",
            "Atan",
            "Atan2",
            "Atanh",
            "BitDecrement",
            "BitIncrement",
            "Cbrt",
            "Ceiling",
            "CopySign",
            "Cos",
            "Cosh",
            "Exp",
            "Floor",
            "FusedMultiplyAdd",
            "IEEERemainder",
            "Log",
            "Log10",
            "Log2",
            "Max",
            "MaxMagnitude",
            "MaxMagnitudeNumber",
            "MaxNumber",
            "Min",
            "MinMagnitude",
            "MinMagnitudeNumber",
            "MinNumber",
            "Pow",
            "ReciprocalEstimate",
            "ReciprocalSqrtEstimate",
            "ScaleB",
            "Sin",
            "Sinh",
            "Sqrt",
            "Tan",
            "Tanh",
            "Truncate",
        };

        private static readonly string[] QuietFloatPredicates =
        {
            "IsEvenInteger",
            "IsFinite",
            "IsInfinity",
            "IsInteger",
            "IsNaN",
            "IsNegative",
            "IsNegativeInfinity",
            "IsNormal",
            "IsOddInteger",
            "IsPositive",
            "IsPositiveInfinity",
            "IsPow2",
            "IsRealNumber",
            "IsSubnormal",
            "IsZero",
        };

        private static bool IsQuietCall(IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (Guards.ClampCalls.IsClamp(invocation))
            {
                return false;
            }

            INamedTypeSymbol type = method.ContainingType;
            if (FactCalls.IsMathType(type) && (WellKnown.CompilationOf(invocation) is not { } compilation || DotNetAssemblies.ShipsWithSdk(compilation, type)))
            {
                return IsQuietFloatMathMethod(method);
            }

            if (type.SpecialType is SpecialType.System_Single or SpecialType.System_Double)
            {
                return IsQuietFloatTypeMethod(method, type.SpecialType);
            }

            return type.SpecialType == SpecialType.System_String
                && method.IsStatic
                && (string.Equals(method.Name, "IsNullOrEmpty", System.StringComparison.Ordinal)
                    || string.Equals(method.Name, "IsNullOrWhiteSpace", System.StringComparison.Ordinal));
        }

        private static bool IsQuietFloatMathMethod(IMethodSymbol method)
        {
            if (FactTypes.FamilyOf(method.ReturnType) != FactFamily.Float)
            {
                return false;
            }

            if (string.Equals(method.Name, "Round", System.StringComparison.Ordinal))
            {
                return !method.Parameters.IsEmpty && method.Parameters.All(static parameter => FactTypes.FamilyOf(parameter.Type) == FactFamily.Float);
            }

            return System.Array.IndexOf(QuietFloatMathMembers, method.Name) >= 0;
        }

        private static bool IsQuietFloatTypeMethod(IMethodSymbol method, SpecialType ownerSpecialType)
        {
            if (System.Array.IndexOf(QuietFloatPredicates, method.Name) >= 0)
            {
                return method.ReturnType.SpecialType == SpecialType.System_Boolean
                    && !method.Parameters.IsEmpty
                    && method.Parameters.All(parameter => parameter.Type.SpecialType == ownerSpecialType);
            }

            if (string.Equals(method.Name, "Equals", System.StringComparison.Ordinal))
            {
                return !method.IsStatic && method.ReturnType.SpecialType == SpecialType.System_Boolean;
            }

            if (string.Equals(method.Name, "GetHashCode", System.StringComparison.Ordinal) || string.Equals(method.Name, "ToString", System.StringComparison.Ordinal))
            {
                return !method.IsStatic && method.Parameters.IsEmpty;
            }

            if (string.Equals(method.Name, "CompareTo", System.StringComparison.Ordinal))
            {
                return !method.IsStatic && !method.Parameters.IsEmpty && method.Parameters.All(parameter => parameter.Type.SpecialType == ownerSpecialType);
            }

            return IsQuietFloatMathMethod(method);
        }

        private static bool IsPureNode(IOperation node, Compilation compilation) =>
            node switch
            {
                IInvocationOperation invocation => FactCalls.IsOperationTable(invocation.TargetMethod),
                IObjectCreationOperation or IArrayCreationOperation or IAwaitOperation or IAnonymousFunctionOperation => false,
                IBinaryOperation binary => binary.OperatorMethod is null || FactCalls.IsOperationTable(binary.OperatorMethod),
                IConversionOperation conversion => conversion.OperatorMethod is null || IsSpanImplicitConversion(conversion),
                IPropertyReferenceOperation property => FactCalls.IsLibraryProperty(property.Property, WellKnown.CompilationOf(property)) || FactCalls.IsPlainAutoProperty(property.Property, compilation),
                _ => true,
            };

        private static bool HasWrite(IOperation node) =>
            node is IAssignmentOperation or IIncrementOrDecrementOperation || (node is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out });

        private static bool CarriableWrite(IOperation node, FactContext context, List<ISymbol> writes)
        {
            switch (node)
            {
                case IAssignmentOperation assignment:
                    return NoteLocalWrite(assignment.Target, context, writes);
                case IIncrementOrDecrementOperation increment:
                    return NoteLocalWrite(increment.Target, context, writes);
                case IVariableDeclaratorOperation declarator:
                    if (context.KeyOfLocal(declarator.Symbol) is null)
                    {
                        return false;
                    }

                    writes.Add(declarator.Symbol);
                    return true;
                default:
                    return true;
            }
        }

        private static bool NoteLocalWrite(IOperation target, FactContext context, List<ISymbol> writes)
        {
            if (target is not ILocalReferenceOperation local || context.TryGetKey(local) is null)
            {
                return false;
            }

            writes.Add(local.Local);
            return true;
        }

        private static bool HasProvenNullReceiver(IOperation node, MethodFacts facts, FactState state)
        {
            IOperation? receiver = node switch
            {
                IFieldReferenceOperation { Instance: { } inst } => inst,
                IPropertyReferenceOperation { Instance: { } inst } => inst,
                IInvocationOperation { Instance: { } inst } => inst,
                IArrayElementReferenceOperation { ArrayReference: var arr } => arr,
                _ => null,
            };
            return receiver is not null and not IInstanceReferenceOperation
                && facts.Evaluate(state, receiver).Nullness == NullState.Null;
        }

        private static bool CanThrowInState(IOperation node, MethodFacts facts, FactState state)
        {
            switch (node)
            {
                case IBinaryOperation binary when FactTypes.FamilyOf(binary.Type) == FactFamily.Integer:
                    return CanIntegerBinaryThrow(binary, facts, state);
                case IUnaryOperation { IsChecked: true } unary:
                    return !(unary.OperatorKind == UnaryOperatorKind.Minus
                        && FactTypes.FamilyOf(unary.Type) == FactFamily.Integer
                        && FactTypes.FitsInType(facts.Evaluate(state, unary.Operand).Range.Negate(), unary.Type));
                case IConversionOperation conversion:
                    if (IsSpanImplicitConversion(conversion))
                    {
                        return false;
                    }

                    if (conversion.IsChecked)
                    {
                        return !(FactTypes.FamilyOf(conversion.Operand.Type) == FactFamily.Integer
                            && FactTypes.FamilyOf(conversion.Type) == FactFamily.Integer
                            && FactTypes.FitsInType(facts.Evaluate(state, conversion.Operand).Range, conversion.Type));
                    }

                    return !conversion.Conversion.IsImplicit && !conversion.Conversion.IsNumeric && !conversion.Conversion.IsIdentity;
                case IArrayElementReferenceOperation element:
                    ValueFact arrayFact = facts.Evaluate(state, element.ArrayReference);
                    if (arrayFact.Length.Hi is { } maxLen)
                    {
                        Interval validIndex = maxLen <= 0 ? Interval.Empty : Interval.Range(0, maxLen - 1);
                        if (element.Indices.Any(idx => facts.Evaluate(state, idx).Range.Meet(validIndex).IsEmpty))
                        {
                            return true;
                        }
                    }

                    return false;
                case IInvocationOperation invocation:
                    return !IsQuietCallInState(invocation, facts, state);
                default:
                    return false;
            }
        }

        /// <summary>True when the operation might raise an exception in the state: a division by zero, a checked overflow, a cast that can fail, a call outside the quiet ones.</summary>
        public static bool MayThrowInState(IOperation node, MethodFacts facts, FactState state) =>
            node is IArrayElementReferenceOperation element ? !IndexIsInRange(element, facts, state) : CanThrowInState(node, facts, state);

        internal static bool IsSpanImplicitConversion(IConversionOperation conversion) =>
            FactEvaluator.IsImplicitSpanConversion(conversion);

        /// <summary>True when <paramref name="spanIndexer"/> is a <c>Span&lt;T&gt;</c> or <c>ReadOnlySpan&lt;T&gt;</c> element access whose index is proven in bounds.</summary>
        internal static bool SpanIndexIsInRange(IPropertyReferenceOperation spanIndexer, MethodFacts facts, FactState state)
        {
            if (!FactContext.IsSpanIndexer(spanIndexer) || spanIndexer.Instance is not { } inst || spanIndexer.Arguments.IsEmpty)
            {
                return false;
            }

            Interval spanLen = facts.Evaluate(state, inst).Length;
            if (spanLen.Lo is not { } minLength || minLength <= 0)
            {
                return false;
            }

            Interval idxRange = facts.Evaluate(state, spanIndexer.Arguments[0].Value).Range;
            Interval valid = Interval.Range(0, minLength - 1);
            return !idxRange.IsEmpty && idxRange.Lo is { } lo && idxRange.Hi is { } hi && valid.Contains(lo) && valid.Contains(hi);
        }

        /// <summary>True when the array is known not to be null and every index is within the length the facts guarantee.</summary>
        public static bool IndexIsInRange(IArrayElementReferenceOperation element, MethodFacts facts, FactState state)
        {
            ValueFact array = facts.Evaluate(state, element.ArrayReference);
            return array.Nullness == NullState.NotNull
                && array.Length.Lo is { } minLength
                && minLength > 0
                && AllIndicesWithin(element, facts, state, Interval.Range(0, minLength - 1));
        }

        private static bool AllIndicesWithin(IArrayElementReferenceOperation element, MethodFacts facts, FactState state, Interval valid) =>
            element.Indices.All(index =>
            {
                Interval range = facts.Evaluate(state, index).Range;
                return !range.IsEmpty && range.Lo is { } lo && range.Hi is { } hi && valid.Contains(lo) && valid.Contains(hi);
            });

        private static bool CanIntegerBinaryThrow(IBinaryOperation binary, MethodFacts facts, FactState state)
        {
            Interval a = facts.Evaluate(state, binary.LeftOperand).Range;
            Interval b = facts.Evaluate(state, binary.RightOperand).Range;
            if (binary.OperatorKind is BinaryOperatorKind.Divide or BinaryOperatorKind.Remainder)
            {
                bool signedOverflow = FactTypes.TryGetRange(binary.Type, out Interval tr)
                    && tr.Lo is < 0
                    && b.Contains(-1)
                    && a.Contains(tr.Lo.Value);
                return b.Contains(0) || signedOverflow;
            }

            if (!binary.IsChecked)
            {
                return false;
            }

            Interval? mathematical = binary.OperatorKind switch
            {
                BinaryOperatorKind.Add => a.Add(b),
                BinaryOperatorKind.Subtract => a.Subtract(b),
                BinaryOperatorKind.Multiply => a.Multiply(b),
                _ => null,
            };
            return mathematical is not { } result || !FactTypes.FitsInType(result, binary.Type);
        }

        private static bool IsQuietCallInState(IInvocationOperation invocation, MethodFacts facts, FactState state)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (IsQuietCall(invocation) || NoOpUpdate.IsCountOrSum(invocation))
            {
                return true;
            }

            INamedTypeSymbol type = method.ContainingType;
            if (FactCalls.IsMathMember(method, "Min", "Max"))
            {
                return true;
            }

            if (FactCalls.IsMathMember(method, "Abs")
                && !invocation.Arguments.IsEmpty
                && FactTypes.FamilyOf(method.ReturnType) == FactFamily.Integer
                && FactTypes.TryGetRange(method.ReturnType, out Interval tr))
            {
                return tr.Lo is not < 0 || !facts.Evaluate(state, invocation.Arguments[0].Value).Range.Contains(tr.Lo.Value);
            }

            if (type.SpecialType == SpecialType.System_String
                && method.IsStatic
                && string.Equals(method.Name, "Equals", System.StringComparison.Ordinal))
            {
                // UGG override: UGG7001
                // Why: the source of the 2 and the 3 is the .NET signatures: string.Equals(a, b) takes two arguments and string.Equals(a, b, comparison) takes three.
                return invocation.Arguments.Length == 2
                    || (invocation.Arguments.Length == 3
                        && invocation.Arguments[2].Value.ConstantValue is { HasValue: true, Value: int cmp }
                        && cmp is >= 0 and <= (int)StringComparison.OrdinalIgnoreCase);
            }

            if (WellKnown.IsLibraryType(type, "System.MemoryExtensions") && FactCalls.NameIs(method.Name, "AsSpan"))
            {
                return invocation.Arguments.Length == 1;
            }

            if (WellKnown.IsLibraryType(type, "System.BitConverter")
                && method.Name is "SingleToInt32Bits" or "Int32BitsToSingle" or "DoubleToInt64Bits" or "Int64BitsToDouble")
            {
                return invocation.Arguments.Length == 1;
            }

            if (WellKnown.IsLibraryType(type, "System.Runtime.Intrinsics.Vector128") && FactCalls.NameIs(method.Name, "Create"))
            {
                return !method.Parameters.Any(p => FactContext.IsSpanType(p.Type, facts.Context.Compilation));
            }

            // It only marks its argument as still in use: it runs no code of it and cannot throw.
            return WellKnown.IsLibraryType(type, "System.GC") && FactCalls.NameIs(method.Name, "KeepAlive");
        }

        private static bool RanBefore(IOperation node, IReadOnlyList<IOperation> ran, ISet<ISymbol> written)
        {
            if (ran.Count == 0)
            {
                return false;
            }

            bool equivalent = false;
            SyntaxNode nodeSyntax = node.Syntax;
            for (int i = 0; i < ran.Count; i++)
            {
                SyntaxNode otherSyntax = ran[i].Syntax;
                if (ReferenceEquals(nodeSyntax, otherSyntax)
                    || (nodeSyntax.RawKind == otherSyntax.RawKind
                        && SyntaxFactory.AreEquivalent(nodeSyntax, otherSyntax, topLevel: false)))
                {
                    equivalent = true;
                    break;
                }
            }

            if (!equivalent || written.Count == 0)
            {
                return equivalent;
            }

            var state = new WrittenSymbolState(written);
            OperationWalk.Visit(node, ref state, VisitWrittenSymbol);
            return !state.Found;
        }

        private static bool VisitWrittenSymbol(IOperation inner, ref WrittenSymbolState state)
        {
            if (SymbolOf(inner) is { } symbol && state.Written.Contains(symbol))
            {
                state.Found = true;
                return false;
            }

            return true;
        }

        private struct WrittenSymbolState
        {
            public WrittenSymbolState(ISet<ISymbol> written)
            {
                Written = written;
                Found = false;
            }

            public ISet<ISymbol> Written { get; }

            public bool Found { get; set; }
        }
    }
}
