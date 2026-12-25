using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>UGG4002: an untyped value is read outside a boundary.</summary>
    internal sealed class UntypedReadRules
    {
        private static readonly ImmutableArray<OperationKind> Kinds = ImmutableArray.Create(
            OperationKind.Conversion,
            OperationKind.Invocation,
            OperationKind.PropertyReference,
            OperationKind.FieldReference,
            OperationKind.MethodReference,
            OperationKind.EventReference,
            OperationKind.ObjectCreation);

        private readonly UggCompilationState _state;
        private readonly TypingSymbols _symbols;
        private readonly Carriers _carriers;
        private readonly ForeignSignatures _foreign;
        private readonly KindFacts _kinds;

        public UntypedReadRules(UggCompilationState state, TypingSymbols symbols, Carriers carriers, ForeignSignatures foreign)
        {
            _state = state;
            _symbols = symbols;
            _carriers = carriers;
            _foreign = foreign;
            _kinds = new KindFacts(state.Compilation);
        }

        public void Register(CompilationStartAnalysisContext context)
        {
            context.RegisterOperationAction(AnalyzeOperation, Kinds);
            context.RegisterSyntaxNodeAction(AnalyzeForEach, SyntaxKind.ForEachStatement);
        }

        private void AnalyzeOperation(OperationAnalysisContext context)
        {
            var operation = context.Operation;
            if (!_state.IsAnalyzed(operation.Syntax.SyntaxTree) || Boundaries.IsInsideBoundary(context.ContainingSymbol))
            {
                return;
            }

            if (operation is IPropertyReferenceOperation kind && _kinds.IsKind(kind.Property))
            {
                if (IsDocumentValue(kind.Instance) && IsSilentKindTest(kind, context.Compilation, context.ContainingSymbol))
                {
                    Report(context.ReportDiagnostic, kind.Syntax, unproven: false);
                }

                return;
            }

            if (IsRead(operation) && !IsDocumentWrite(operation) && !IsAnswered(operation) && CheckedReadTrace(operation, context.Compilation, context.ContainingSymbol) is var trace and not ReadTrace.Traced)
            {
                Report(context.ReportDiagnostic, operation.Syntax, trace == ReadTrace.Unproven);
            }
        }

        private void AnalyzeForEach(SyntaxNodeAnalysisContext context)
        {
            var loop = (ForEachStatementSyntax)context.Node;
            if (loop.Type.IsVar || !_state.IsAnalyzed(loop.SyntaxTree) || Boundaries.IsInsideBoundary(context.ContainingSymbol))
            {
                return;
            }

            var model = context.SemanticModel;
            var collection = model.GetTypeInfo(loop.Expression, context.CancellationToken).Type;
            var variable = model.GetTypeInfo(loop.Type, context.CancellationToken).Type;
            if (_carriers.Classify(collection) == CarrierKind.ObjectLike && _carriers.Classify(variable) != CarrierKind.ObjectLike)
            {
                // The loop variable's type is an explicit conversion of every untyped element.
                Report(context.ReportDiagnostic, loop.Expression, unproven: false);
            }
        }

        // A test (is, a pattern, a switch) makes no claim: it can't fail. A read takes the value as something.
        private bool IsRead(IOperation operation) =>
            operation switch
            {
                IConversionOperation conversion => IsConversionRead(conversion),
                IInvocationOperation invocation => IsInvocationRead(invocation),
                IMemberReferenceOperation reference => IsDocumentValue(reference.Instance) && !_kinds.ClaimsNothing(reference.Member),
                IObjectCreationOperation creation => _symbols.IsSpanFromPointer(creation.Constructor),
                _ => false,
            };

        // The code has already made sure of what the read claims: the kind of the JSON value, or that the bytes fill whole elements.
        private bool IsAnswered(IOperation read)
        {
            var (member, instance) = read switch
            {
                IInvocationOperation call => ((ISymbol?)call.TargetMethod, call.Instance),
                IPropertyReferenceOperation property => (property.Property, property.Instance),
                _ => (null, null),
            };
            if (member is not null && _kinds.TryGetRequired(member, out var required) && KindFacts.Subject(instance) is { } subject)
            {
                var possible = PathConditions.Of(read)
                    .Where(passed => PathConditions.StillHolds(passed.Condition, read, subject, _kinds))
                    .Aggregate(~0L, (kinds, passed) => kinds & _kinds.Possible(passed.Condition, passed.Truth, subject));
                return (possible & ~required) == 0;
            }

            return read is IInvocationOperation cast && _symbols.IsSpanCast(cast.TargetMethod) && IsOfWholeElements(cast);
        }

        // source.Length % size == 0 on every path to MemoryMarshal.Cast(source).
        private bool IsOfWholeElements(IInvocationOperation cast) =>
            KindFacts.Subject(cast.Arguments.FirstOrDefault()?.Value) is { } source
            && PathConditions.Of(cast).Any(passed =>
                passed.Condition is IBinaryOperation
                {
                    OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals,
                    LeftOperand: IBinaryOperation { OperatorKind: BinaryOperatorKind.Remainder, LeftOperand: IPropertyReferenceOperation length },
                } compare
                && (compare.OperatorKind == BinaryOperatorKind.Equals) == passed.Truth
                && ConstantReads.IsZero(compare.RightOperand)
                && SymbolEqualityComparer.Default.Equals(KindFacts.Subject(length.Instance), source)
                && PathConditions.StillHolds(passed.Condition, cast, source, _kinds));

        /// <summary>
        /// A kind read that decides a branch whose other side goes on with nothing said. Reading the kind for a value, a message or a
        /// loop, or to choose between ways that each look at the value again, claims nothing.
        /// </summary>
        private bool IsSilentKindTest(IPropertyReferenceOperation kind, Compilation compilation, ISymbol containing)
        {
            if (KindFacts.Subject(kind.Instance) is not { } subject)
            {
                return false;
            }

            IOperation child = kind;
            while (child.Parent is IBinaryOperation or IUnaryOperation or IParenthesizedOperation or IConversionOperation or IIsPatternOperation
                or IPatternOperation or IPropertySubpatternOperation)
            {
                child = child.Parent;
            }

            return child.Parent switch
            {
                IConditionalOperation conditional when ReferenceEquals(conditional.Condition, child) => IsSilentBranch(conditional, subject, compilation, containing),
                ISwitchExpressionOperation expression when ReferenceEquals(expression.Value, child) =>
                    !expression.Arms.Any(arm => arm.Pattern is IDiscardPatternOperation && IsNoticed(arm.Value, subject, compilation, containing, isValue: true)),
                ISwitchOperation statement when ReferenceEquals(statement.Value, child) =>
                    !statement.Cases.Any(section => section.Clauses.Any(clause => clause.CaseKind == CaseKind.Default)
                        && section.Body.Any(body => IsNoticed(body, subject, compilation, containing, isValue: false))),
                _ => false,
            };
        }

        // The failing side is the one where the value may be of another kind: the side with more kinds left.
        private bool IsSilentBranch(IConditionalOperation conditional, ISymbol subject, Compilation compilation, ISymbol containing)
        {
            var whenTrue = Count(_kinds.Possible(conditional.Condition, truth: true, subject));
            var whenFalse = Count(_kinds.Possible(conditional.Condition, truth: false, subject));
            if (whenTrue == whenFalse)
            {
                return false;
            }

            var failing = FailingBranchOf(whenTrue > whenFalse ? FailSide.WhenTrue : FailSide.WhenFalse, conditional);
            return failing is null || !IsNoticed(failing, subject, compilation, containing, conditional.Syntax is not StatementSyntax);
        }

        private static int Count(long kinds)
        {
            var count = 0;
            for (var rest = kinds; rest != 0; rest &= rest - 1)
            {
                count++;
            }

            return count;
        }

        // The side throws, logs, stores a reason, returns nothing usable, or goes on to look at the value again.
        private static bool IsNoticed(IOperation side, ISymbol subject, Compilation compilation, ISymbol containing, bool isValue) =>
            TraceRule.IsTrace(TraceOfSide(side, compilation, containing, isValue))
            || SiteColumnRules.Nodes(side).Any(node => node is IThrowOperation || ReadsAgain(node, subject));

        private static bool ReadsAgain(IOperation node, ISymbol subject)
        {
            var instance = node switch
            {
                IInvocationOperation call => call.Instance,
                IMemberReferenceOperation member => member.Instance,
                _ => null,
            };
            return instance is not null && SymbolEqualityComparer.Default.Equals(KindFacts.Subject(instance), subject);
        }

        private static string TraceOfSide(IOperation side, Compilation compilation, ISymbol containing, bool isValue)
        {
            var returnType = GuardWalker.EffectiveReturnType(compilation, (containing as IMethodSymbol)?.ReturnType);
            var returnedValue = ValidityTests.StripConversions(isValue ? side : SiteColumnRules.ReturnedValueOf(side));
            var failingKind = returnedValue is not null
                && ((returnType?.SpecialType == SpecialType.System_Boolean && ConstantReads.IsFalse(returnedValue))
                    || (GuardWalker.IsNullableReturnType(returnType) && (ValidityTests.IsNullConstant(returnedValue) || returnedValue is IDefaultValueOperation)))
                ? GuardKind.Reject
                : GuardKind.Skip;
            return SiteColumnRules.TraceOf(compilation, failingKind, SiteColumnRules.Branch(side), returnType, isValue);
        }

        private static bool IsDocumentWriteCall(IMethodSymbol method) =>
            string.Equals(method.Name, "Add", StringComparison.Ordinal) || string.Equals(method.Name, "ToJsonString", StringComparison.Ordinal);

        /// <summary>
        /// A set of a document member (an indexer set, in an initializer too) is a write of typed data, not a read. A compound
        /// assignment reads the member first, so it stays a read.
        /// </summary>
        private static bool IsDocumentWrite(IOperation operation) =>
            operation is IPropertyReferenceOperation { Parent: ISimpleAssignmentOperation assignment }
            && ReferenceEquals(assignment.Target, operation);

        /// <summary>
        /// Spec 6, 5.1: a pattern or <c>Try*</c> read in the condition of an if or a conditional whose failing side leaves a trace
        /// (the trace rule of spec 2.2: throws, logs, or counts or stores a reason that the code then logs, prints or throws on)
        /// gives the value its type on the spot and says what happens when it does not fit. A failing side that is unknown, or traceless, reports.
        /// </summary>
        private enum ReadTrace
        {
            /// <summary>The failing side throws, logs or reports: no diagnostic.</summary>
            Traced,

            /// <summary>The failing side calls a helper that throws on some paths only: not proven, an Info.</summary>
            Unproven,

            /// <summary>Nothing on the failing side, or no failing side: an Error.</summary>
            None,
        }

        private ReadTrace CheckedReadTrace(IOperation read, Compilation compilation, ISymbol containing)
        {
            var (traced, failing) = CheckedReadWithFailingSide(read, compilation, containing);
            if (traced)
            {
                return ReadTrace.Traced;
            }

            return failing is not null && SiteColumnRules.Nodes(failing).Any(node => SiteColumnRules.ThrowsOnSomePathsHelper(compilation, node) is not null)
                ? ReadTrace.Unproven
                : ReadTrace.None;
        }

        private (bool Traced, IOperation? Failing) CheckedReadWithFailingSide(IOperation read, Compilation compilation, ISymbol containing)
        {
            if (read is IConversionOperation { IsTryCast: true })
            {
                return IsTryCastWithTracedNullSide(read, compilation, containing);
            }

            if (read is not IInvocationOperation { TargetMethod: { ReturnType.SpecialType: SpecialType.System_Boolean } tryMethod } tried
                || !tryMethod.Parameters.Any(parameter => parameter.RefKind == RefKind.Out)
                || !(_symbols.IsByteRead(tryMethod) || _carriers.Classify(Unwrap(tried.Instance)?.Type) == CarrierKind.Document))
            {
                return (false, null);
            }

            IConditionalOperation? conditional = null;
            for (var child = read; child.Parent is { } parent && parent is not (IAnonymousFunctionOperation or ILocalFunctionOperation); child = parent)
            {
                if (parent is IConditionalOperation candidate && ReferenceEquals(candidate.Condition, child))
                {
                    conditional = candidate;
                    break;
                }
            }

            if (conditional is null)
            {
                return (IsHandedOn(read), null);
            }

            var side = ValidityTests.FailingSide(conditional.Condition);
            var directOnly = false;
            if (side == FailSide.Unknown)
            {
                side = SideOfReadInCondition(read, conditional.Condition);
                directOnly = true;
            }

            if (FailingBranchOf(side, conditional) is not { } failing)
            {
                return (false, null);
            }

            var trace = TraceOfSide(failing, compilation, containing, conditional.Syntax is not StatementSyntax);
            return (directOnly ? IsDirectTrace(trace, failing) : TraceRule.IsTrace(trace), failing);
        }

        // The method returns the Try read's own answer: the caller gets it with the value.
        private static bool IsHandedOn(IOperation read)
        {
            var current = read.Parent;
            while (current is IParenthesizedOperation or IUnaryOperation { OperatorKind: UnaryOperatorKind.Not }
                or IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr })
            {
                current = current.Parent;
            }

            return current is IReturnOperation;
        }

        private static IOperation? FailingBranchOf(FailSide side, IConditionalOperation conditional) =>
            side switch
            {
                FailSide.WhenTrue => conditional.WhenTrue,
                FailSide.WhenFalse => conditional.WhenFalse ?? (ExitsFlow(conditional.WhenTrue) ? StatementAfter(conditional) : null),
                _ => null,
            };

        /// <summary>
        /// A trace of the failing side that needs no look into a helper: the branch itself throws (a throw statement or expression, or a
        /// <c>ThrowIf*</c> or [DoesNotReturn] call) or logs or reports. A helper whose body throws is not looked into here.
        /// </summary>
        private static bool IsDirectTrace(string trace, IOperation failing) =>
            string.Equals(trace, "logs", StringComparison.Ordinal)
            || string.Equals(trace, "reason", StringComparison.Ordinal)
            || ThrowsDirectly(failing);

        // The branch throws on every path: a throw, a call to a ThrowIf* or [DoesNotReturn] method, a block holding one, or an
        // if with both arms doing so. A throw under a condition that may be false, or inside a helper that is only read, is not one.
        private static bool ThrowsDirectly(IOperation? branch)
        {
            switch (ValidityTests.StripConversions(branch))
            {
                case IThrowOperation:
                    return true;
                case IExpressionStatementOperation { Operation: IInvocationOperation call }:
                    return GuardWalker.IsThrowHelper(call) || GuardWalker.IsDoesNotReturn(call);
                case IInvocationOperation invocation:
                    return GuardWalker.IsThrowHelper(invocation) || GuardWalker.IsDoesNotReturn(invocation);
                case IBlockOperation block:
                    return block.Operations.Any(ThrowsDirectly);
                case IConditionalOperation { WhenFalse: { } whenFalse } conditional:
                    return ThrowsDirectly(conditional.WhenTrue) && ThrowsDirectly(whenFalse);
                default:
                    return false;
            }
        }

        /// <summary>
        /// The side of the condition the read itself fails on: the read's own failing side, carried up through negations and the
        /// logical operators that pass it on (a failing <c>||</c> operand makes the condition true, a failing <c>&amp;&amp;</c> operand
        /// makes it false), whatever the other operands test.
        /// </summary>
        private static FailSide SideOfReadInCondition(IOperation read, IOperation condition)
        {
            var side = ValidityTests.FailingSide(read);
            for (var child = read; side != FailSide.Unknown && !ReferenceEquals(child, condition) && child.Parent is { } parent; child = parent)
            {
                switch (parent)
                {
                    case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not }:
                        side = side == FailSide.WhenTrue ? FailSide.WhenFalse : FailSide.WhenTrue;
                        break;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr or BinaryOperatorKind.Or }:
                        side = side == FailSide.WhenTrue ? side : FailSide.Unknown;
                        break;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.And }:
                        side = side == FailSide.WhenFalse ? side : FailSide.Unknown;
                        break;
                    case IParenthesizedOperation or IConversionOperation:
                        break;
                    default:
                        return FailSide.Unknown;
                }
            }

            return side;
        }

        /// <summary>
        /// An <c>as</c> read whose null side is the right operand of a <c>??</c>: that operand is the failing side, and it is traced
        /// when it throws, logs or reports.
        /// </summary>
        private static (bool Traced, IOperation? Failing) IsTryCastWithTracedNullSide(IOperation read, Compilation compilation, ISymbol containing)
        {
            var child = read;
            while (child.Parent is IParenthesizedOperation parenthesized)
            {
                child = parenthesized;
            }

            if (child.Parent is not ICoalesceOperation coalesce || !ReferenceEquals(coalesce.Value, child))
            {
                return (false, null);
            }

            var returnType = GuardWalker.EffectiveReturnType(compilation, (containing as IMethodSymbol)?.ReturnType);
            var trace = SiteColumnRules.TraceOf(compilation, GuardKind.Skip, SiteColumnRules.Branch(coalesce.WhenNull), returnType, branchIsValue: true);
            return (IsDirectTrace(trace, coalesce.WhenNull), coalesce.WhenNull);
        }

        private static bool ExitsFlow(IOperation? branch) =>
            branch switch
            {
                IReturnOperation or IBranchOperation or IThrowOperation => true,
                IBlockOperation block => ExitsFlow(block.Operations.LastOrDefault()),
                _ => false,
            };

        private static IOperation? StatementAfter(IConditionalOperation statement)
        {
            if (statement.Parent is not IBlockOperation block)
            {
                return null;
            }

            var index = block.Operations.IndexOf(statement);
            // UGG override: UGG7001
            // Why: the source of the 1 is position arithmetic: the statement after the one at index is at index + 1, and the length bounds the block's operations.
            return index >= 0 && index + 1 < block.Operations.Length ? block.Operations[index + 1] : null;
        }

        private bool IsConversionRead(IConversionOperation conversion)
        {
            if (conversion.Type is IPointerTypeSymbol target && ChangesMemoryView(conversion.Operand.Type, target))
            {
                return true;
            }

            var operand = Unwrap(conversion.Operand);
            if (operand is null || _foreign.IsForeignParameter(operand))
            {
                return false;
            }

            if (IsOwnTypeOfArrayClone(operand, conversion.Type, conversion) || IsOwnTypeOfMemberwiseClone(operand, conversion))
            {
                return false;
            }

            if (conversion.IsTryCast)
            {
                return _carriers.Classify(operand.Type) == CarrierKind.ObjectLike;
            }

            // A conversion out of dynamic is a dynamic use, reported once as UGG4001.
            return !conversion.IsImplicit
                && _carriers.Classify(operand.Type) == CarrierKind.ObjectLike
                && conversion.Conversion.Exists
                && !conversion.Conversion.IsImplicit;
        }

        // Array.Clone() returns an array of the type it is called on. A check of the result for that type, or for one it converts to
        // without a check, can't fail: the array's static type says what the value is.
        private static bool IsOwnTypeOfArrayClone(IOperation value, ITypeSymbol? tested, IOperation read)
        {
            var call = Unwrap(value) switch
            {
                IConditionalAccessOperation access => Unwrap(access.WhenNotNull),
                var other => other,
            };
            if (tested is null
                || call is not IInvocationOperation { Instance: { } instance, TargetMethod: { ContainingType.SpecialType: SpecialType.System_Array, Parameters.IsEmpty: true } method }
                || !string.Equals(method.Name, nameof(Array.Clone), StringComparison.Ordinal)
                || Unwrap(instance)?.Type is not IArrayTypeSymbol array
                || read.SemanticModel is not { } model)
            {
                return false;
            }

            var conversion = model.Compilation.ClassifyCommonConversion(array, tested);
            return conversion.IsIdentity || (conversion is { IsImplicit: true, IsUserDefined: false } && tested.IsReferenceType);
        }

        // this.MemberwiseClone() is an object of this's own type: a cast to that type, or to one it converts to, can't fail.
        private static bool IsOwnTypeOfMemberwiseClone(IOperation value, IConversionOperation read) =>
            value is IInvocationOperation { Instance: { } instance, TargetMethod: var method }
            && TypingSymbols.IsMemberwiseClone(method)
            && Unwrap(instance) is IInstanceReferenceOperation { Type: { } type }
            && read.Type is { } target
            && read.SemanticModel is { } model
            && model.Compilation.ClassifyCommonConversion(type, target) is { IsImplicit: true, IsUserDefined: false };

        private bool IsInvocationRead(IInvocationOperation invocation)
        {
            if (_symbols.IsByteRead(invocation.TargetMethod))
            {
                return !_symbols.ThrowsWhenBytesAreMissing(invocation.TargetMethod);
            }

            var instance = Unwrap(invocation.Instance);
            var kind = _carriers.Classify(instance?.Type);
            if (kind == CarrierKind.None || _foreign.IsForeignParameter(instance))
            {
                return false;
            }

            if (kind == CarrierKind.Document)
            {
                // Spec 6, 5.1: typed data written into a document is the mirror of typed data written out as bytes.
                return !IsDocumentWriteCall(invocation.TargetMethod) && !_kinds.ClaimsNothing(invocation.TargetMethod);
            }

            var method = invocation.TargetMethod;
            return method.Parameters.IsEmpty && IsObjectGetTypeOrToString(method);
        }

        // object.GetType() or object.ToString() itself, or an override that reaches it: the member of System.Object by symbol, not any method of that name.
        private static bool IsObjectGetTypeOrToString(IMethodSymbol method)
        {
            for (var current = method.OriginalDefinition; current is not null; current = current.OverriddenMethod?.OriginalDefinition)
            {
                if (current.ContainingType?.SpecialType == SpecialType.System_Object
                    && (string.Equals(current.Name, "GetType", StringComparison.Ordinal) || string.Equals(current.Name, "ToString", StringComparison.Ordinal)))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsDocumentValue(IOperation? value)
        {
            var unwrapped = Unwrap(value);
            return _carriers.Classify(unwrapped?.Type) == CarrierKind.Document && !_foreign.IsForeignParameter(unwrapped);
        }

        /// <summary>Memory viewed through another typed pointer type. A pointer to void or byte keeps or writes bytes.</summary>
        private static bool ChangesMemoryView(ITypeSymbol? from, IPointerTypeSymbol to)
        {
            var target = to.PointedAtType;
            if (target.SpecialType == SpecialType.System_Void || target.SpecialType == SpecialType.System_Byte)
            {
                return false;
            }

            if (from is IPointerTypeSymbol source)
            {
                var origin = source.PointedAtType;
                if (SymbolEqualityComparer.Default.Equals(origin, target))
                {
                    return false;
                }

                return true;
            }

            return from is not null && from.SpecialType == SpecialType.System_IntPtr;
        }

        private static IOperation? Unwrap(IOperation? operation)
        {
            var current = operation;
            while (true)
            {
                switch (current)
                {
                    case IConversionOperation { IsImplicit: true } conversion:
                        current = conversion.Operand;
                        break;
                    case IParenthesizedOperation parenthesized:
                        current = parenthesized.Operand;
                        break;
                    default:
                        return current;
                }
            }
        }

        private void Report(Action<Diagnostic> report, SyntaxNode node, bool unproven)
        {
            var message = "This reads an untyped value without checking it. Check it where it is read, with a pattern or a Try* method, and on a mismatch throw or log it. Or move the read into a boundary. Only if neither is possible, explain it with '// UGG override: UGG4002' and Why:.";
            if (unproven)
            {
                var properties = System.Collections.Immutable.ImmutableDictionary<string, string?>.Empty.Add(DiagnosticProperties.UnprovenMaybe, "true");
                _state.Sink.Report(
                    Diagnostic.Create(UggDescriptors.For(DiagnosticIds.UntypedRead, DiagnosticSeverity.Info), node.GetLocation(), properties, "UGG can't tell whether the failing side of this check throws: a helper it calls throws on some paths only. Consider checking the value where it is read, with a pattern or a Try* method, and on a mismatch throw or log it."),
                    report);
                return;
            }

            _state.Sink.Report(Diagnostic.Create(UggDescriptors.UntypedRead, node.GetLocation(), message), report);
        }
    }
}
