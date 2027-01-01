using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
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
        private const string GeneralText = "This reads an untyped value without checking it. Check it where it is read, with a pattern or a Try* method, and on a mismatch throw or log it. Or move the read into a boundary. Only if neither is possible, explain it with '// UGG override: UGG4002' and Why:.";

        private const string PassedText = "'{0}' only passes on {1}, and nothing here checks it. Check it at this call, with a pattern or a test whose failing side throws or logs. Or move the read into a boundary. Only if neither is possible, explain it with '// UGG override: UGG4002' and Why:.";

        private const string DeserializeText = "JsonSerializer.Deserialize gives null for the word null, and nothing here tests for it. Add '?? throw', or test for null and on null throw or log. Or move the read into a boundary. Only if neither is possible, explain it with '// UGG override: UGG4002' and Why:.";

        private static readonly ImmutableArray<OperationKind> Kinds = ImmutableArray.Create(
            OperationKind.Conversion,
            OperationKind.IsType,
            OperationKind.IsPattern,
            OperationKind.Switch,
            OperationKind.SwitchExpression,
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
        private readonly ByteNumberFlow _numbers;
        private readonly KindFacts _kinds;
        private readonly Wrappers _wrappers;
        private readonly NullSources _nullSources;
        private readonly ImmutableHashSet<ISymbol> _throwIfNull;
        private readonly INamedTypeSymbol? _dictionary;
        private readonly INamedTypeSymbol? _entry;

        public UntypedReadRules(UggCompilationState state, TypingSymbols symbols, Carriers carriers, ForeignSignatures foreign)
        {
            _state = state;
            _symbols = symbols;
            _carriers = carriers;
            _foreign = foreign;
            _numbers = new ByteNumberFlow(state, symbols);
            _kinds = new KindFacts(state.Compilation);
            _wrappers = new Wrappers(state, symbols, carriers, _kinds);
            _kinds.PassedBy = _wrappers.Passed;
            _nullSources = new NullSources(state, _wrappers);
            var argumentNull = state.Compilation.GetTypeByMetadataName("System.ArgumentNullException");
            _throwIfNull = argumentNull is null
                ? ImmutableHashSet.Create<ISymbol>(SymbolEqualityComparer.Default)
                : argumentNull.GetMembers("ThrowIfNull").ToImmutableHashSet(SymbolEqualityComparer.Default);
            _dictionary = state.Compilation.GetTypeByMetadataName("System.Collections.IDictionary");
            _entry = state.Compilation.GetTypeByMetadataName("System.Collections.DictionaryEntry");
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

            if (_wrappers.IsJudgedAtItsCalls(context.ContainingSymbol))
            {
                return;
            }

            if (_wrappers.Passed(operation) is { } passed)
            {
                if (IsPassedUnanswered(operation, passed.Read, passed.Instance, context.Compilation, context.ContainingSymbol)
                    && CheckedReadTrace(operation, context.Compilation, context.ContainingSymbol) is var checkedTrace and not ReadTrace.Traced)
                {
                    Report(context.ReportDiagnostic, operation.Syntax, checkedTrace == ReadTrace.Unproven, PassedMessage(operation, passed.Read));
                }
                else if (passed.Read.Member is IMethodSymbol passedRead)
                {
                    _numbers.Judge(context, operation, passedRead);
                }

                return;
            }

            bool IsTested(IOperation value, ISymbol containing) => IsTestedForNull(value, context.Compilation, containing);
            if (_nullSources.IsSource(operation, IsTested))
            {
                if (!IsTested(operation, context.ContainingSymbol)
                    && !_nullSources.IsJudgedAtTheCallers(operation, context.ContainingSymbol, IsTested))
                {
                    Report(context.ReportDiagnostic, operation.Syntax, unproven: false, DeserializeText);
                }

                return;
            }

            if (!IsRead(operation) || IsDocumentWrite(operation))
            {
                return;
            }

            if (IsAnswered(operation, context.Compilation, context.ContainingSymbol))
            {
                if (operation is IInvocationOperation answered && !_symbols.IsRereadOfOwnBytes(answered))
                {
                    _numbers.Judge(context, answered, answered.TargetMethod);
                }
            }
            else if (CheckedReadTrace(operation, context.Compilation, context.ContainingSymbol) is var trace and not ReadTrace.Traced)
            {
                Report(context.ReportDiagnostic, ReportedNode(operation), trace == ReadTrace.Unproven);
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
            if (!IsEntryOfDictionary(collection, variable) && _carriers.Classify(collection) == CarrierKind.ObjectLike && _carriers.Classify(variable) != CarrierKind.ObjectLike)
            {
                // The loop variable's type is an explicit conversion of every untyped element.
                Report(context.ReportDiagnostic, loop.Expression, unproven: false);
            }
        }

        private static SyntaxNode ReportedNode(IOperation operation) =>
            operation switch
            {
                ISwitchOperation s => s.Value.Syntax,
                ISwitchExpressionOperation s => s.Value.Syntax,
                _ => operation.Syntax,
            };

        // IDictionary's own contract: its enumerator yields DictionaryEntry.
        private bool IsEntryOfDictionary(ITypeSymbol? collection, ITypeSymbol? variable) =>
            _dictionary is { } dictionary
            && SymbolEqualityComparer.Default.Equals(variable, _entry)
            && collection is not null
            && (SymbolEqualityComparer.Default.Equals(collection, dictionary)
                || (collection.TypeKind == TypeKind.Interface && collection.AllInterfaces.Contains(dictionary, SymbolEqualityComparer.Default)));

        private bool IsRead(IOperation operation) =>
            operation switch
            {
                IConversionOperation conversion => IsConversionRead(conversion),
                IIsTypeOperation isType => IsObjectLike(isType.ValueOperand) && !IsOwnTypeOfArrayClone(isType.ValueOperand, isType.TypeOperand, isType),
                IIsPatternOperation isPattern => IsObjectLike(isPattern.Value) && !IsOwnTypeOfArrayClone(isPattern.Value, TestedType(isPattern.Pattern), isPattern),
                ISwitchOperation statement => IsObjectLike(statement.Value),
                ISwitchExpressionOperation expression => IsObjectLike(expression.Value),
                IInvocationOperation invocation => IsInvocationRead(invocation),
                IMemberReferenceOperation reference => IsDocumentValue(reference.Instance),
                IObjectCreationOperation creation => _symbols.IsSpanFromPointer(creation.Constructor),
                _ => false,
            };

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

            if (!(read is IIsPatternOperation or IIsTypeOperation
                || read is IInvocationOperation { TargetMethod: { ReturnType.SpecialType: SpecialType.System_Boolean } tryMethod } tried
                    && tryMethod.Parameters.Any(parameter => parameter.RefKind == RefKind.Out)
                    && (_symbols.IsByteRead(tryMethod) || _carriers.Classify(Unwrap(tried.Instance)?.Type) == CarrierKind.Document)))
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
                return (IsHandedOn(read, _symbols), null);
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

            var passing = side == FailSide.WhenTrue ? conditional.WhenFalse : conditional.WhenTrue;
            return (IsTracedSide(conditional, failing, passing, directOnly, compilation, containing), failing);
        }

        // Whether the failing side of a check leaves a trace: it throws, logs or reports.
        private static bool IsTracedSide(IConditionalOperation conditional, IOperation failing, IOperation? passing, bool directOnly, Compilation compilation, ISymbol containing)
        {
            var returnType = GuardWalker.EffectiveReturnType(compilation, (containing as IMethodSymbol)?.ReturnType);

            // A ThrowIf helper throws only on its own condition, so a side that holds one is asked about way by way.
            if (!directOnly
                && SiteColumnRules.Nodes(failing).Any(node => NoticedPaths.IsThrowOnCondition(compilation, node))
                && !new NoticedPaths(compilation, returnType, conditional.Syntax is not StatementSyntax, static _ => false).Holds(SideStatements(failing, conditional)))
            {
                return false;
            }

            var returnedValue = ValidityTests.StripConversions(SiteColumnRules.ReturnedValueOf(failing));
            var failingKind = returnedValue is not null
                && ((returnType?.SpecialType == SpecialType.System_Boolean && ConstantReads.IsFalse(returnedValue))
                    || (GuardWalker.IsNullableReturnType(returnType) && (ValidityTests.IsNullConstant(returnedValue) || returnedValue is IDefaultValueOperation)))
                ? GuardKind.Reject
                : GuardKind.Skip;
            var trace = SiteColumnRules.TraceOf(compilation, failingKind, SiteColumnRules.Branch(failing), returnType, branchIsValue: conditional.Syntax is not StatementSyntax);
            return IsTracedFailure(compilation, trace, directOnly, failing, passing);
        }

        private static bool IsTracedFailure(Compilation compilation, string trace, bool directOnly, IOperation failing, IOperation? passing)
        {
            if (directOnly)
            {
                return IsDirectTrace(trace, failing);
            }

            return TraceRule.IsTrace(trace)
                && (!string.Equals(trace, "counts", StringComparison.Ordinal) || HasExclusiveLoudCount(compilation, failing, passing));
        }

        // A count updated on both branches is a shared total, not a record that the check failed.
        private static bool HasExclusiveLoudCount(Compilation compilation, IOperation failing, IOperation? passing)
        {
            if (passing is null)
            {
                return true;
            }

            var passingCounts = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (var node in SiteColumnRules.Nodes(passing))
            {
                if (CountedSymbol(compilation, node) is { } symbol)
                {
                    passingCounts.Add(symbol);
                }
            }

            return ContainsExclusiveLoudCount(compilation, failing, passingCounts);
        }

        private static bool ContainsExclusiveLoudCount(Compilation compilation, IOperation root, HashSet<ISymbol> passingCounts)
        {
            var pending = new List<IOperation> { root };
            while (pending.Count > 0)
            {
                int last = pending.Count - 1;
                var node = pending[last];
                pending.RemoveAt(last);
                var conditional = node as IConditionalOperation;
                var fixedValue = conditional is null ? null : SiteColumnRules.ConstantTruth(conditional.Condition);
                if (conditional is not null && fixedValue is null && !SiteColumnRules.IsConfigurationSwitch(compilation, conditional.Condition))
                {
                    if (CheckUnswitchedConditional(compilation, conditional, passingCounts))
                    {
                        return true;
                    }

                    continue;
                }

                if (CountedSymbol(compilation, node) is { } symbol
                    && !passingCounts.Contains(symbol)
                    && IsLoudCount(compilation, node, symbol))
                {
                    return true;
                }

                if (node.ChildOperations.Count > 0)
                {
                    PushLoudCountChildrenReversed(pending, node, conditional, fixedValue);
                }
            }

            return false;
        }

        private static bool CheckUnswitchedConditional(Compilation compilation, IConditionalOperation conditional, HashSet<ISymbol> passingCounts)
        {
            bool Evaluate() =>
                ContainsExclusiveLoudCount(compilation, conditional.Condition, passingCounts)
                || (conditional.WhenFalse is { } whenFalse
                    && ContainsExclusiveLoudCount(compilation, conditional.WhenTrue, passingCounts)
                    && ContainsExclusiveLoudCount(compilation, whenFalse, passingCounts));
            return DeepStack.HasSufficientExecutionStack()
                ? Evaluate()
                : DeepStack.RunOnSufficientStack(Evaluate);
        }

        private static void PushLoudCountChildrenReversed(List<IOperation> pending, IOperation node, IConditionalOperation? conditional, bool? fixedValue)
        {
            int start = pending.Count;
            foreach (var child in node.ChildOperations)
            {
                if (child is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    continue;
                }

                if (conditional is not null
                    && !ReferenceEquals(child, conditional.Condition)
                    && fixedValue is { } always
                    && ReferenceEquals(child, conditional.WhenTrue) != always)
                {
                    continue;
                }

                pending.Add(child);
            }

            for (int lo = start, hi = pending.Count - 1; lo < hi; lo++, hi--)
            {
                var temp = pending[lo];
                pending[lo] = pending[hi];
                pending[hi] = temp;
            }
        }

        private static ISymbol? CountedSymbol(Compilation compilation, IOperation node)
        {
            if (!SiteColumnRules.IsCount(compilation, node))
            {
                return null;
            }

            return node switch
            {
                IIncrementOrDecrementOperation increment => SiteColumnRules.SymbolOfCollection(increment.Target),
                IAssignmentOperation assignment => SiteColumnRules.SymbolOfCollection(assignment.Target),
                IInvocationOperation { Arguments.IsEmpty: false } call => SiteColumnRules.SymbolOfTarget(ValidityTests.StripConversions(call.Arguments[0].Value)),
                _ => null,
            };
        }

        private static bool IsLoudCount(Compilation compilation, IOperation node, ISymbol symbol) =>
            node is IInvocationOperation
                ? SymbolReads.EvaluateLoudSink(compilation, symbol, node.Syntax.FirstAncestorOrSelf<StatementSyntax>() ?? node.Syntax) == LoudSinkOutcome.ProvenLoud
                : SiteColumnRules.CountNodeOutcome(compilation, node) == LoudSinkOutcome.ProvenLoud;

        // The method returns a Try read of bytes, alone or in an &&: a false answer reaches the caller. A JSON Try read throws on
        // a value of another kind, so it needs its kind tested first.
        private static bool IsHandedOn(IOperation read, TypingSymbols symbols)
        {
            if (read is not IInvocationOperation { TargetMethod: var method } || !symbols.IsByteRead(method))
            {
                return false;
            }

            var current = read.Parent;
            while (current is IParenthesizedOperation or IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd })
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
        /// [DoesNotReturn] call) or logs or reports. A helper whose body throws is not looked into here.
        /// </summary>
        private static bool IsDirectTrace(string trace, IOperation failing) =>
            string.Equals(trace, "logs", StringComparison.Ordinal)
            || string.Equals(trace, "reason", StringComparison.Ordinal)
            || ThrowsDirectly(failing);

        // The branch throws on every path: a throw, a call to a [DoesNotReturn] method, a block holding one, or an if with both
        // arms doing so. A throw under a condition that may be false, as in a ThrowIf helper, or inside a helper that is only read,
        // is not one.
        private static bool ThrowsDirectly(IOperation? branch)
        {
            switch (ValidityTests.StripConversions(branch))
            {
                case IThrowOperation:
                    return true;
                case IExpressionStatementOperation { Operation: IInvocationOperation call }:
                    return GuardWalker.IsDoesNotReturn(call);
                case IInvocationOperation invocation:
                    return GuardWalker.IsDoesNotReturn(invocation);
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
                IReturnOperation exit => exit.Kind != OperationKind.YieldReturn,
                IBranchOperation or IThrowOperation => true,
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
            if (conversion.Type is IPointerTypeSymbol target && ChangesMemoryView(conversion.Operand.Type, target) && !IsNewMemory(Unwrap(conversion.Operand)))
            {
                return true;
            }

            var operand = Unwrap(conversion.Operand);
            if (operand is null || _foreign.IsForeignParameter(operand))
            {
                return false;
            }

            if (IsNewMemory(operand) || IsOwnTypeOfArrayClone(operand, conversion.Type, conversion) || IsOwnTypeOfMemberwiseClone(operand, conversion))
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

        // Memory .NET has just allocated has no type before this conversion.
        private bool IsNewMemory(IOperation? value) => value is IInvocationOperation call && _symbols.IsAllocation(call.TargetMethod);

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

        // The type a pattern asks the value to be, where it names one; a negation asks the same question.
        private static ITypeSymbol? TestedType(IPatternOperation pattern) =>
            pattern switch
            {
                IDeclarationPatternOperation declaration => declaration.MatchedType,
                ITypePatternOperation type => type.MatchedType,
                IRecursivePatternOperation recursive => recursive.MatchedType,
                INegatedPatternOperation negated => TestedType(negated.Pattern),
                _ => null,
            };

        // The code has already made sure of what the read claims, or the read cannot go wrong unnoticed.
        // The call of a wrapper is the read it passes on.
        private bool IsPassedUnanswered(IOperation call, PassedRead read, IOperation? instance, Compilation compilation, ISymbol containing) =>
            ((read.Member is IMethodSymbol method && _symbols.IsByteRead(method)) || IsDocumentValue(instance))
            && !IsAnsweredMember(call, read.Member, instance, read.Comparison is not null, compilation, containing);

        private bool IsAnswered(IOperation read, Compilation compilation, ISymbol containing)
        {
            var (member, instance) = read switch
            {
                IInvocationOperation call => ((ISymbol?)call.TargetMethod, call.Instance),
                IPropertyReferenceOperation property => (property.Property, property.Instance),
                _ => (null, null),
            };
            return member is not null && IsAnsweredMember(read, member, instance, isTest: false, compilation, containing);
        }

        private bool IsAnsweredMember(IOperation read, ISymbol member, IOperation? instance, bool isTest, Compilation compilation, ISymbol containing)
        {
            if (read is IInvocationOperation invocation && member is IMethodSymbol method)
            {
                if (_symbols.ThrowsWhenBytesAreMissing(method))
                {
                    return !IsSilentlyRejected(invocation, compilation, containing);
                }

                if (_symbols.IsSpanCast(method))
                {
                    return IsOfWholeElements(invocation, compilation, containing);
                }
            }

            return IsAnsweredJson(read, member, instance, isTest, compilation, containing);
        }

        // Where a reader is claims nothing; a kind read or Read() is answered where its other side is noticed, and a typed read
        // where every path to it has tested for its kind.
        private bool IsAnsweredJson(IOperation read, ISymbol member, IOperation? instance, bool isTest, Compilation compilation, ISymbol containing)
        {
            if (_kinds.TellsPosition(member) || _kinds.ClaimsNothing(member))
            {
                return true;
            }

            if (SubjectOf(read, instance) is not { } subject)
            {
                return false;
            }

            if (_kinds.IsKind(member))
            {
                return (!isTest && IsHandedOnKind(read)) || IsNoticedTest(read, subject, compilation, containing);
            }

            if (_kinds.IsNextToken(member))
            {
                return IsNoticedAnswer(read, subject, compilation, containing);
            }

            if (!_kinds.TryGetRequired(member, out var required))
            {
                return false;
            }

            var possible = PathConditions.Of(read)
                .Where(passed => PathConditions.StillHolds(passed.Condition, read, subject, _kinds))
                .Aggregate(_kinds.BySwitches(read, subject), (kinds, passed) => kinds & _kinds.Possible(passed.Condition, passed.Truth, subject));
            return (possible & ~required) == 0;
        }

        // The value a member is read from; inside a property pattern, the value the pattern tests.
        private static ISymbol? SubjectOf(IOperation read, IOperation? instance)
        {
            if (instance is not IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.PatternInput })
            {
                return KindFacts.Subject(instance);
            }

            for (var current = read.Parent; current is not null; current = current.Parent)
            {
                switch (current)
                {
                    case IIsPatternOperation test:
                        return KindFacts.Subject(test.Value);
                    case ISwitchExpressionOperation expression:
                        return KindFacts.Subject(expression.Value);
                    case ISwitchOperation statement:
                        return KindFacts.Subject(statement.Value);
                }
            }

            return null;
        }

        // The kind itself is returned, passed on or written into a text: nothing is decided on it here.
        private static bool IsHandedOnKind(IOperation read)
        {
            var child = read;
            while (child.Parent is IConversionOperation or IParenthesizedOperation)
            {
                child = child.Parent;
            }

            return child.Parent is IReturnOperation or IArgumentOperation or IInterpolationOperation
                or IBinaryOperation { OperatorKind: BinaryOperatorKind.Add, Type.SpecialType: SpecialType.System_String };
        }

        // ?? throw, a test for null whose null side is noticed, ThrowIfNull, or a local whose first use is one of these.
        private bool IsTestedForNull(IOperation value, Compilation compilation, ISymbol containing)
        {
            var child = value;
            while (child.Parent is IConversionOperation or IParenthesizedOperation or IAwaitOperation)
            {
                child = child.Parent;
            }

            return child.Parent switch
            {
                ICoalesceOperation coalesce when ReferenceEquals(coalesce.Value, child) =>
                    IsNoticed(coalesce.WhenNull, subject: null, compilation, containing, isValue: true),
                IIsPatternOperation or IBinaryOperation => IsNoticedNullTest(child.Parent, compilation, containing),
                IArgumentOperation { Parent: IInvocationOperation thrower } => _throwIfNull.Contains(thrower.TargetMethod.OriginalDefinition),
                IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator } => IsTestedFirst((declarator.Symbol, null), declarator, compilation, containing),
                ISimpleAssignmentOperation assignment when NamedBy(assignment.Target) is { } target => IsTestedFirst(target, assignment, compilation, containing),
                _ => false,
            };
        }

        // The test is the condition of an if or a ?:, or part of it; the side that null takes has to be noticed.
        private bool IsNoticedNullTest(IOperation test, Compilation compilation, ISymbol containing)
        {
            var nullWhenTrue = test switch
            {
                IIsPatternOperation pattern => IsNullWhenMatched(pattern.Pattern),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals, RightOperand.ConstantValue: { HasValue: true, Value: null } } => true,
                IBinaryOperation { OperatorKind: BinaryOperatorKind.NotEquals, RightOperand.ConstantValue: { HasValue: true, Value: null } } => false,
                _ => (bool?)null,
            };
            if (nullWhenTrue is not { } side)
            {
                return false;
            }

            var condition = test;
            while (condition.Parent is IUnaryOperation or IBinaryOperation or IParenthesizedOperation)
            {
                // Beside an && null reaches the true side only if the other operand lets it, and beside an || the false side.
                if (condition.Parent is IBinaryOperation { OperatorKind: var joined }
                    && joined == (side ? BinaryOperatorKind.ConditionalAnd : BinaryOperatorKind.ConditionalOr))
                {
                    return false;
                }

                side ^= condition.Parent is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not };
                condition = condition.Parent;
            }

            if (condition.Parent is not IConditionalOperation conditional || !ReferenceEquals(conditional.Condition, condition))
            {
                return false;
            }

            var taken = FailingBranchOf(side ? FailSide.WhenTrue : FailSide.WhenFalse, conditional);
            return taken is not null && IsNoticedSide(taken, conditional, subject: null, compilation, containing);
        }

        // null matches "null"; it matches "not x" where it doesn't match x, and no other pattern that names a type or a property.
        private static bool IsNullWhenMatched(IPatternOperation pattern) =>
            pattern switch
            {
                IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } => true,
                INegatedPatternOperation negated => !IsNullWhenMatched(negated.Pattern),
                IDeclarationPatternOperation { MatchesNull: true } or IDiscardPatternOperation => true,
                _ => false,
            };

        // A local or a parameter; a field or a property of this, of a local, of a parameter or of its type. Whose it is belongs to
        // the name: another object's member of the same name is another value.
        private static (ISymbol Given, ISymbol? Owner)? NamedBy(IOperation operation)
        {
            if (operation is not IMemberReferenceOperation member)
            {
                return KindFacts.Subject(operation) is { } variable ? (variable, null) : null;
            }

            var owner = member.Instance switch
            {
                null => null,
                IInstanceReferenceOperation => (ISymbol)member.Member.ContainingType,
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                _ => member.Member,
            };

            // Any other owner can't be told apart from the next one, so no use counts as the same value.
            return SymbolEqualityComparer.Default.Equals(owner, member.Member) ? null : (member.Member, owner);
        }

        private static bool IsSame((ISymbol Given, ISymbol? Owner)? named, (ISymbol Given, ISymbol? Owner) given) =>
            named is { } other
            && SymbolEqualityComparer.Default.Equals(other.Given, given.Given)
            && SymbolEqualityComparer.Default.Equals(other.Owner, given.Owner);

        // The first later statement that uses what was given the value, in its block or in one around it, tests it, and does so
        // whenever that statement runs; any other use lets null go on.
        private bool IsTestedFirst((ISymbol Given, ISymbol? Owner) given, IOperation from, Compilation compilation, ISymbol containing)
        {
            if (FirstUseAfter(given, from) is not { Use: var use, Statement: var later })
            {
                return false;
            }

            var child = use;
            while (child.Parent is IConversionOperation or IParenthesizedOperation)
            {
                child = child.Parent;
            }

            return child.Parent is IIsPatternOperation or IBinaryOperation or ICoalesceOperation or IArgumentOperation
                && AlwaysRuns(child.Parent, later)
                && IsTestedForNull(use, compilation, containing);
        }

        // The first use of what was given a value, in a later statement of its block or of one around it.
        private static (IOperation Use, IOperation Statement)? FirstUseAfter((ISymbol Given, ISymbol? Owner) given, IOperation from)
        {
            for (var statement = from; statement.Parent is not null; statement = statement.Parent)
            {
                // A lambda or a local function may run later or never: what stands after it says nothing about what it did.
                if (statement.Parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return null;
                }

                if (statement.Parent is not IBlockOperation block)
                {
                    continue;
                }

                foreach (var later in After(block, statement))
                {
                    var use = SiteColumnRules.Nodes(later)
                        .Where(node => IsSame(NamedBy(node), given))
                        .OrderBy(static node => node.Syntax.SpanStart)
                        .FirstOrDefault();
                    if (use is not null)
                    {
                        return (use, later);
                    }
                }
            }

            return null;
        }

        private static IEnumerable<IOperation> After(IBlockOperation block, IOperation statement) =>
            block.Operations.SkipWhile(other => !ReferenceEquals(other, statement)).Skip(1);

        // Where the value is kept in a new local: the local and its first use.
        private static (ILocalSymbol Local, IOperation Use, IOperation Statement)? KeptIn(IOperation value) =>
            value.Parent is IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator }
            && FirstUseAfter((declarator.Symbol, null), declarator) is { } first
                ? (declarator.Symbol, first.Use, first.Statement)
                : null;

        // A comparison with null beside && or || is judged with the side null takes; anything else mustn't sit behind one.
        private static bool AlwaysRuns(IOperation test, IOperation statement)
        {
            var isComparison = test is IIsPatternOperation or IBinaryOperation;
            for (var current = test; !ReferenceEquals(current, statement) && current.Parent is { } parent; current = parent)
            {
                var sometimes = parent switch
                {
                    IConditionalOperation conditional => !ReferenceEquals(conditional.Condition, current),
                    ICoalesceOperation coalesce => !ReferenceEquals(coalesce.Value, current),
                    ISwitchOperation choice => !ReferenceEquals(choice.Value, current),
                    ISwitchExpressionOperation choice => !ReferenceEquals(choice.Value, current),
                    ITryOperation attempt => !ReferenceEquals(attempt.Body, current) && !ReferenceEquals(attempt.Finally, current),
                    IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } joined =>
                        !isComparison && !ReferenceEquals(joined.LeftOperand, current),
                    ILoopOperation or IAnonymousFunctionOperation or ILocalFunctionOperation or IConditionalAccessOperation => true,
                    _ => false,
                };
                if (sometimes)
                {
                    return false;
                }
            }

            return true;
        }

        // MemoryMarshal.Cast drops the bytes that don't fill a last element, and that is all it can lose between plain number types. It
        // is answered where every path has found the span's length to hold whole elements of the target, and the other side is noticed.
        private bool IsOfWholeElements(IInvocationOperation cast, Compilation compilation, ISymbol containing)
        {
            var from = cast.TargetMethod.TypeArguments.First();
            var to = cast.TargetMethod.TypeArguments.Last();
            if (_symbols.SizeOfNumber(from) is not { } element
                || _symbols.SizeOfNumber(to) is not { } target
                || Unwrap(cast.Arguments.FirstOrDefault()?.Value) is not { } span
                || KindFacts.Subject(span) is not { } source
                || NamedBy(span) is not { } named)
            {
                return false;
            }

            bool IsWhole(IOperation measured, IOperation other) => IsWholeLength(measured, other, named, to, element.Least, target.Most);

            return PathConditions.Of(cast).Any(passed =>
                passed.Condition is IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } compare
                && (compare.OperatorKind == BinaryOperatorKind.Equals) == passed.Truth
                && (IsWhole(compare.LeftOperand, compare.RightOperand) || IsWhole(compare.RightOperand, compare.LeftOperand))
                && PathConditions.StillHolds(passed.Condition, cast, source, _kinds)
                && IsNoticedFailure(compare, passed.Truth, compilation, containing));
        }

        // What an equality says about the span's length: it is a whole number of targets, its remainder by one is zero, or the low
        // bits that a remainder by one would keep are zero.
        private static bool IsWholeLength(IOperation measured, IOperation other, (ISymbol Given, ISymbol? Owner) named, ITypeSymbol target, int elementSize, int targetSize) =>
            measured switch
            {
                IPropertyReferenceOperation length => IsLengthOf(length, named) && IsMultiple(other, target, elementSize, targetSize),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Remainder, LeftOperand: IPropertyReferenceOperation length } remainder =>
                    ConstantReads.IsZero(other) && IsLengthOf(length, named) && IsWholeOf(remainder.RightOperand, target, elementSize, targetSize),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.And } masked =>
                    ConstantReads.IsZero(other)
                    && (IsLowBits(masked.LeftOperand, masked.RightOperand, named, elementSize, targetSize)
                        || IsLowBits(masked.RightOperand, masked.LeftOperand, named, elementSize, targetSize)),
                _ => false,
            };

        private static bool IsLengthOf(IPropertyReferenceOperation length, (ISymbol Given, ISymbol? Owner) named) =>
            length.Instance is { } measured
            && string.Equals(length.Property.Name, nameof(Array.Length), StringComparison.Ordinal)
            && IsSame(NamedBy(measured), named);

        // A mask of the lowest bits keeps the remainder by the number after it, which has none of the mask's bits.
        private static bool IsLowBits(IOperation length, IOperation mask, (ISymbol Given, ISymbol? Owner) named, int elementSize, int targetSize)
        {
            if (length is not IPropertyReferenceOperation property
                || !IsLengthOf(property, named)
                || mask.ConstantValue is not { HasValue: true, Value: int bits })
            {
                return false;
            }

            var divisor = bits;
            divisor++;
            return (divisor & bits) == 0 && (divisor * elementSize) % targetSize == 0;
        }

        // A number of elements that holds whole targets: one that is whole itself, or a product with such a factor.
        private static bool IsMultiple(IOperation count, ITypeSymbol target, int elementSize, int targetSize) =>
            IsWholeOf(count, target, elementSize, targetSize)
            || (count is IBinaryOperation { OperatorKind: BinaryOperatorKind.Multiply } product
                && (IsMultiple(product.LeftOperand, target, elementSize, targetSize) || IsMultiple(product.RightOperand, target, elementSize, targetSize)));

        // A length that is a multiple of the divisor holds whole targets: the divisor is the target's own size, or so many elements
        // that their bytes are a multiple of it.
        private static bool IsWholeOf(IOperation divisor, ITypeSymbol target, int elementSize, int targetSize) =>
            (divisor is ISizeOfOperation size && SymbolEqualityComparer.Default.Equals(size.TypeOperand, target))
            || (divisor.ConstantValue is { HasValue: true, Value: int count } && (count * elementSize) % targetSize == 0);

        // The check is the whole condition of an if or a ?:, and the side it doesn't pass on throws, logs or reports.
        private static bool IsNoticedFailure(IOperation check, bool truth, Compilation compilation, ISymbol containing) =>
            check.Parent is IConditionalOperation conditional
            && ReferenceEquals(conditional.Condition, check)
            && FailingBranchOf(truth ? FailSide.WhenFalse : FailSide.WhenTrue, conditional) is { } failing
            && IsTracedSide(conditional, failing, truth ? conditional.WhenTrue : conditional.WhenFalse, directOnly: false, compilation, containing);

        // The read, or the local it is kept in, is compared with a constant, and the unequal side leaves the method with nothing
        // said: a wrong value goes unnoticed.
        private bool IsSilentlyRejected(IOperation read, Compilation compilation, ISymbol containing)
        {
            var child = Converted(read);
            var kept = KeptIn(child);
            if (kept is { } local)
            {
                child = Converted(local.Use);
            }

            if (child.Parent is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } compare
                || !(compare.LeftOperand.ConstantValue.HasValue || compare.RightOperand.ConstantValue.HasValue))
            {
                return false;
            }

            var unequalWhenTrue = compare.OperatorKind == BinaryOperatorKind.NotEquals;
            IOperation test = compare;
            while (test.Parent is IBinaryOperation or IUnaryOperation or IParenthesizedOperation)
            {
                unequalWhenTrue ^= test.Parent is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not };
                test = test.Parent;
            }

            if (test.Parent is not IConditionalOperation conditional || !ReferenceEquals(conditional.Condition, test))
            {
                return false;
            }

            var unequal = unequalWhenTrue ? conditional.WhenTrue : conditional.WhenFalse;
            return unequal is not null
                && SiteColumnRules.Nodes(unequal).Any(node => node is IReturnOperation { Kind: not OperationKind.YieldReturn })
                && !(kept is { } held && SiteColumnRules.Nodes(unequal).Any(node => IsSame(NamedBy(node), (held.Local, null))))
                && !IsNoticed(unequal, subject: null, compilation, containing, conditional.Syntax is not StatementSyntax);
        }

        // The outermost conversion or parentheses around a value.
        private static IOperation Converted(IOperation value)
        {
            var child = value;
            while (child.Parent is IConversionOperation or IParenthesizedOperation)
            {
                child = child.Parent;
            }

            return child;
        }

        // A kind test whose other side is noticed, one that only steers a loop, or a kind written into a thrown message. A kind kept
        // in a local is judged where the local is first used.
        private bool IsNoticedTest(IOperation read, ISymbol subject, Compilation compilation, ISymbol containing)
        {
            if (IsInThrow(read))
            {
                return true;
            }

            var child = Condition(read);
            if (KeptIn(child) is { } kept)
            {
                child = Condition(kept.Use);
                if (!AlwaysRuns(child, kept.Statement))
                {
                    return false;
                }
            }

            return child.Parent switch
            {
                ILoopOperation loop => IsConditionOf(loop, child),
                IConditionalOperation conditional when ReferenceEquals(conditional.Condition, child) => IsNoticedBranch(conditional, subject, compilation, containing),
                ISwitchExpressionOperation expression when ReferenceEquals(expression.Value, child) =>
                    IsNoticedDefault(expression, subject, compilation, containing),
                ISwitchOperation statement when ReferenceEquals(statement.Value, child) =>
                    IsNoticedDefault(statement, subject, compilation, containing),
                // A property pattern that names the kind, as an arm or a label: the same test, made on the switched value.
                ISwitchExpressionArmOperation { Parent: ISwitchExpressionOperation expression } arm when ReferenceEquals(arm.Pattern, child) =>
                    IsNoticedDefault(expression, subject, compilation, containing),
                IPatternCaseClauseOperation { Parent: ISwitchCaseOperation { Parent: ISwitchOperation statement } } clause when ReferenceEquals(clause.Pattern, child) =>
                    IsNoticedDefault(statement, subject, compilation, containing),
                _ => false,
            };
        }

        private bool IsNoticedDefault(ISwitchExpressionOperation expression, ISymbol subject, Compilation compilation, ISymbol containing) =>
            expression.Arms.Any(arm => arm.Pattern is IDiscardPatternOperation && IsNoticed(arm.Value, subject, compilation, containing, isValue: true));

        private bool IsNoticedDefault(ISwitchOperation statement, ISymbol subject, Compilation compilation, ISymbol containing) =>
            statement.Cases.Any(section => section.Clauses.Any(clause => clause.CaseKind == CaseKind.Default)
                && IsNoticed(section.Body, subject, compilation, containing, isValue: false));

        // Read() steering a loop, or one whose false answer is noticed; with a kind test beside it, the finding belongs to that test.
        private bool IsNoticedAnswer(IOperation read, ISymbol subject, Compilation compilation, ISymbol containing)
        {
            var child = Condition(read);
            if (child.Parent is ILoopOperation loop)
            {
                return IsConditionOf(loop, child);
            }

            if (child.Parent is not IConditionalOperation conditional || !ReferenceEquals(conditional.Condition, child))
            {
                return false;
            }

            if (SiteColumnRules.Nodes(child).Any(node => node is IPropertyReferenceOperation property && _kinds.IsKind(property.Property)))
            {
                return true;
            }

            var failing = read.Parent is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } ? conditional.WhenTrue : conditional.WhenFalse;
            return failing is not null && IsNoticed(failing, subject, compilation, containing, conditional.Syntax is not StatementSyntax);
        }

        private static bool IsInThrow(IOperation read)
        {
            for (var current = read.Parent; current is not null; current = current.Parent)
            {
                if (current is IThrowOperation)
                {
                    return true;
                }
            }

            return false;
        }

        // The whole condition or switch value the read is part of.
        private static IOperation Condition(IOperation read)
        {
            var child = read;
            while (child.Parent is IBinaryOperation or IUnaryOperation or IParenthesizedOperation or IConversionOperation or IIsPatternOperation
                or IPatternOperation or IPropertySubpatternOperation)
            {
                child = child.Parent;
            }

            return child;
        }

        private static bool IsConditionOf(ILoopOperation loop, IOperation child) =>
            loop switch
            {
                IWhileLoopOperation whileLoop => ReferenceEquals(whileLoop.Condition, child),
                IForLoopOperation forLoop => ReferenceEquals(forLoop.Condition, child),
                _ => false,
            };

        // The failing side is the one where the value may be of another kind: the side with more kinds left.
        private bool IsNoticedBranch(IConditionalOperation conditional, ISymbol subject, Compilation compilation, ISymbol containing)
        {
            var whenTrue = Count(_kinds.Possible(conditional.Condition, truth: true, subject));
            var whenFalse = Count(_kinds.Possible(conditional.Condition, truth: false, subject));
            if (whenTrue == whenFalse)
            {
                return false;
            }

            var side = whenTrue > whenFalse ? FailSide.WhenTrue : FailSide.WhenFalse;
            // A stored reason is noticed where the code that stops on it says so, not by being stored.
            if (side == FailSide.WhenTrue && PathConditions.LaterStop(conditional) is { } later)
            {
                return IsToldOf(later.Reason, later.Stop, compilation, containing);
            }

            if (FailingBranchOf(side, conditional) is { } failing)
            {
                return IsNoticedSide(failing, conditional, subject, compilation, containing);
            }

            // No else: where the branch leaves, the other kinds go on with the statements after it.
            return conditional.WhenFalse is null
                && conditional.Parent is IBlockOperation block
                && SiteColumnRules.Nodes(conditional.WhenTrue).Any(node => node is IReturnOperation { Kind: not OperationKind.YieldReturn } or IBranchOperation)
                && IsNoticed(After(block, conditional), subject, compilation, containing, isValue: false);
        }

        // The side that stops throws, logs or prints, or hands the reasons themselves on.
        private bool IsToldOf(ILocalSymbol reason, IConditionalOperation stop, Compilation compilation, ISymbol containing) =>
            IsNoticed(stop.WhenTrue, subject: null, compilation, containing, isValue: false)
            || SiteColumnRules.Nodes(stop.WhenTrue).Any(node => node is ILocalReferenceOperation local
                && SymbolEqualityComparer.Default.Equals(local.Local, reason)
                && Given(local) is IReturnOperation or IArgumentOperation);

        private static IOperation? Given(IOperation value)
        {
            var parent = value.Parent;
            while (parent is IConversionOperation or IParenthesizedOperation)
            {
                parent = parent.Parent;
            }

            return parent;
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

        // Where the failing side is what follows the if, it runs on to the end of the block.
        private bool IsNoticedSide(IOperation taken, IConditionalOperation conditional, ISymbol? subject, Compilation compilation, ISymbol containing)
        {
            return IsNoticed(SideStatements(taken, conditional), subject, compilation, containing, conditional.Syntax is not StatementSyntax);
        }

        private static IEnumerable<IOperation> SideStatements(IOperation taken, IConditionalOperation conditional)
        {
            var isArm = ReferenceEquals(taken, conditional.WhenTrue) || ReferenceEquals(taken, conditional.WhenFalse);
            return !isArm && conditional.Parent is IBlockOperation block ? After(block, conditional) : ImmutableArray.Create(taken);
        }

        private bool IsNoticed(IOperation side, ISymbol? subject, Compilation compilation, ISymbol containing, bool isValue) =>
            IsNoticed(ImmutableArray.Create(side), subject, compilation, containing, isValue);

        // Every way through the side throws, logs, stores a reason, or goes on to look at the value again.
        private bool IsNoticed(IEnumerable<IOperation> side, ISymbol? subject, Compilation compilation, ISymbol containing, bool isValue)
        {
            var returnType = GuardWalker.EffectiveReturnType(compilation, (containing as IMethodSymbol)?.ReturnType);
            return new NoticedPaths(compilation, returnType, isValue, node => subject is not null && ReadsAgain(node, subject)).Holds(side);
        }

        // Asking the kind again, a read that needs one, or one that takes any kind looks at the value again: skipping it doesn't.
        private bool ReadsAgain(IOperation node, ISymbol subject)
        {
            var (member, instance) = node switch
            {
                IInvocationOperation call => ((ISymbol?)call.TargetMethod, call.Instance),
                IPropertyReferenceOperation property => (property.Property, property.Instance),
                _ => (null, null),
            };
            if (_wrappers.Passed(node) is { } passed)
            {
                (member, instance) = (passed.Read.Member, passed.Instance);
            }

            return member is not null && instance is not null && (_kinds.IsKind(member) || _kinds.ClaimsNothing(member) || _kinds.TryGetRequired(member, out _))
                && SymbolEqualityComparer.Default.Equals(KindFacts.Subject(instance), subject);
        }

        // this.MemberwiseClone() is an object of this's own type, so a cast to that type can't fail.
        private static bool IsOwnTypeOfMemberwiseClone(IOperation value, IConversionOperation read) =>
            value is IInvocationOperation { Instance: { } instance, TargetMethod: var method }
            && TypingSymbols.IsMemberwiseClone(method)
            && Unwrap(instance) is IInstanceReferenceOperation { Type: { } type }
            && SymbolEqualityComparer.Default.Equals(type, read.Type);

        private bool IsInvocationRead(IInvocationOperation invocation)
        {
            if (_symbols.IsByteRead(invocation.TargetMethod))
            {
                return !_symbols.IsRereadOfOwnBytes(invocation);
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
                return !IsDocumentWriteCall(invocation.TargetMethod);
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

        private bool IsObjectLike(IOperation? value)
        {
            var unwrapped = Unwrap(value);
            return _carriers.Classify(unwrapped?.Type) == CarrierKind.ObjectLike && !_foreign.IsForeignParameter(unwrapped);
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

        private static string PassedMessage(IOperation operation, PassedRead read)
        {
            var wrapper = operation switch
            {
                IInvocationOperation invocation => invocation.TargetMethod.Name,
                IPropertyReferenceOperation property => property.Property.Name,
                _ => operation.Syntax.ToString(),
            };
            var member = read.Member.ContainingType is { } owner
                ? owner.Name + "." + read.Member.Name
                : read.Member.Name;
            return string.Format(CultureInfo.InvariantCulture, PassedText, wrapper, member);
        }

        private void Report(Action<Diagnostic> report, SyntaxNode node, bool unproven, string? message = null)
        {
            if (unproven)
            {
                var properties = ImmutableDictionary<string, string?>.Empty.Add(DiagnosticProperties.UnprovenMaybe, "true");
                _state.Sink.Report(
                    Diagnostic.Create(UggDescriptors.For(DiagnosticIds.UntypedRead, DiagnosticSeverity.Info), node.GetLocation(), properties, "UGG can't tell whether the failing side of this check throws: a helper it calls throws on some paths only. Consider checking the value where it is read, with a pattern or a Try* method, and on a mismatch throw or log it."),
                    report);
                return;
            }

            _state.Sink.Report(Diagnostic.Create(UggDescriptors.UntypedRead, node.GetLocation(), message ?? GeneralText), report);
        }
    }
}
