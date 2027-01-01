using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>Looks at one member's bodies and stores what the limits rules need (spec 20). Nothing is reported here.</summary>
    internal sealed class LimitsCollector
    {
        // UGG override: UGG7001
        // Why: the source of the 8 is the definition of an octet (8 bits per byte) used with sizeof(T) to compute a type's bit width; .NET netstandard2.0 exposes no named constant or API for bits per byte.
        internal const int BitsPerByte = 8;

        private readonly UggCompilationState _state;
        private readonly LimitsStore _store;

        public LimitsCollector(UggCompilationState state, LimitsStore store)
        {
            _state = state;
            _store = store;
        }

        public void Collect(OperationBlockAnalysisContext context) =>
            CollectBlocks(context.OwningSymbol, context.OperationBlocks);

        public void CollectBlocks(ISymbol owningSymbol, ImmutableArray<IOperation> memberBlocks)
        {
            ValueFlow? memberFlow = null;
            var recordedMember = false;
            foreach (var block in memberBlocks)
            {
                if (_state.IsAnalyzed(block.Syntax.SyntaxTree) && block.SemanticModel is { } model)
                {
                    var flow = new ValueFlow(new[] { block }, _state.Compilation);
                    if (!recordedMember)
                    {
                        memberFlow = memberBlocks.Length == 1 ? flow : new ValueFlow(memberBlocks, _state.Compilation);
                        DotNetMeaning.CollectMemberParameterFacts(owningSymbol, memberBlocks, memberFlow, _state.Compilation, _store);
                        recordedMember = true;
                    }

                    var found = _state.FindAll(block, model, owningSymbol);
                    var allGuards = found.NarrowingOnly.IsDefault ? found.Guards : found.Guards.AddRange(found.NarrowingOnly);
                    var guardNodes = new HashSet<SyntaxNode>(allGuards.Select(guard => guard.Node));
                    foreach (var operation in block.DescendantsAndSelf())
                    {
                        Visit(operation, block, memberBlocks, flow, owningSymbol, guardNodes);
                    }

                    foreach (var guard in allGuards)
                    {
                        Guard(guard, memberBlocks, flow, owningSymbol);
                    }
                }
            }
        }

        private static bool IsNumberLike(IOperation operation) => Literals.IsQuantityType(operation.Type);

        private static IEnumerable<IOperation> Flatten(IOperation operation)
        {
            var pending = new List<IOperation> { operation };
            while (pending.Count > 0)
            {
                int last = pending.Count - 1;
                var stripped = ValidityTests.StripConversions(pending[last]);
                pending.RemoveAt(last);
                switch (stripped)
                {
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } logical:
                        pending.Add(logical.RightOperand);
                        pending.Add(logical.LeftOperand);
                        break;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } boolEq
                        when boolEq.LeftOperand.Type?.SpecialType == SpecialType.System_Boolean
                            && boolEq.RightOperand.Type?.SpecialType == SpecialType.System_Boolean:
                        pending.Add(boolEq.RightOperand);
                        pending.Add(boolEq.LeftOperand);
                        break;
                    case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation:
                        pending.Add(negation.Operand);
                        break;
                    case IConditionalOperation { WhenFalse: { } whenFalse } ternary:
                        pending.Add(whenFalse);
                        pending.Add(ternary.WhenTrue);
                        pending.Add(ternary.Condition);
                        break;
                    case IInvocationOperation invocation when TryGetLinqQuantifierBody(invocation) is { } lambdaBody:
                        pending.Add(lambdaBody);
                        break;
                    case null:
                        break;
                    default:
                        yield return stripped;
                        break;
                }
            }
        }

        // Every (value, bound) pair a condition part compares: binary comparisons, and the constants of relational and constant patterns.
        private static IEnumerable<(IOperation Left, IOperation Right)> Comparisons(IOperation part) =>
            ComparisonsWithOperator(part).Select(item => (item.Left, item.Right));

        private static IEnumerable<(IOperation Left, IOperation Right, bool IsEquality)> ComparisonsWithOperator(IOperation part)
        {
            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET `ArgumentOutOfRangeException.ThrowIf*(value, other, ...)` signatures, whose first two arguments are the tested value and the bound.
            switch (part)
            {
                case IBinaryOperation binary when binary.OperatorKind is BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual
                    or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual or BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals:
                    yield return (binary.LeftOperand, binary.RightOperand, binary.OperatorKind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals);
                    break;
                case IInvocationOperation { Arguments: [var comparedArgument, var boundArgument, ..] } helper when IsComparingThrowHelper(helper.TargetMethod):
                    yield return (comparedArgument.Value, boundArgument.Value, helper.TargetMethod.Name is "ThrowIfEqual" or "ThrowIfNotEqual");
                    break;
                case IIsPatternOperation isPattern:
                    foreach (var (target, constant, isEquality) in PatternComparisons(isPattern.Value, isPattern.Pattern))
                    {
                        yield return (target, constant, isEquality);
                    }

                    break;
                default:
                    break;
            }
        }

        private static IOperation? TryGetLinqQuantifierBody(IInvocationOperation invocation)
        {
            if (invocation.TargetMethod.Name is not ("Any" or "All")
                || !UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(invocation.TargetMethod.ContainingType, "System.Linq.Enumerable", "System.Linq.Queryable"))
            {
                return null;
            }

            foreach (var arg in invocation.Arguments)
            {
                var fn = ValidityTests.StripConversions(arg.Value);
                if (fn is IDelegateCreationOperation { Target: { } target })
                {
                    fn = target;
                }

                if (fn is IAnonymousFunctionOperation { Body: var body })
                {
                    return body.Operations is [IReturnOperation { ReturnedValue: { } retVal }]
                        ? retVal
                        : body;
                }
            }

            return null;
        }

        private static IEnumerable<(IOperation Target, IOperation Constant, bool IsEquality)> PatternComparisons(IOperation initialSubject, IPatternOperation initialPattern)
        {
            var pending = new List<(IOperation Subject, IPatternOperation Pattern)> { (initialSubject, initialPattern) };
            while (pending.Count > 0)
            {
                int last = pending.Count - 1;
                var (subject, pattern) = pending[last];
                pending.RemoveAt(last);
                switch (pattern)
                {
                    case IRelationalPatternOperation relational:
                        yield return (subject, relational.Value, false);
                        break;
                    case IConstantPatternOperation constant:
                        yield return (subject, constant.Value, true);
                        break;
                    case INegatedPatternOperation negated:
                        pending.Add((subject, negated.Pattern));
                        break;
                    case IBinaryPatternOperation binary:
                        pending.Add((subject, binary.RightPattern));
                        pending.Add((subject, binary.LeftPattern));
                        break;
                    case IRecursivePatternOperation recursive:
                        PushRecursivePatternSubpatternsReversed(pending, subject, recursive);
                        break;
                    case IListPatternOperation listPattern:
                        if (Literals.CountOfListPattern(listPattern) is { } count)
                        {
                            // [_] is Length == 1 and [_, _, ..] is Length >= 2 (owner, 20 Dec): the count is judged as the comparison it equals.
                            yield return (subject, listPattern, count.IsEquality);
                            break;
                        }

                        for (int i = listPattern.Patterns.Length - 1; i >= 0; i--)
                        {
                            pending.Add((subject, listPattern.Patterns[i]));
                        }

                        break;
                    default:
                        break;
                }
            }
        }

        private static void PushRecursivePatternSubpatternsReversed(
            List<(IOperation Subject, IPatternOperation Pattern)> pending,
            IOperation subject,
            IRecursivePatternOperation recursive)
        {
            for (int i = recursive.DeconstructionSubpatterns.Length - 1; i >= 0; i--)
            {
                pending.Add((subject, recursive.DeconstructionSubpatterns[i]));
            }

            for (int i = recursive.PropertySubpatterns.Length - 1; i >= 0; i--)
            {
                var sub = recursive.PropertySubpatterns[i];
                pending.Add((sub.Member ?? subject, sub.Pattern));
            }
        }

        // ArgumentOutOfRangeException.ThrowIfGreaterThan(value, other) and its kin refuse a value against another. The one-argument
        // ThrowIfNegative, ThrowIfZero and ThrowIfNegativeOrZero compare with zero, which E3 leaves out.
        private static bool IsComparingThrowHelper(IMethodSymbol method) =>
            UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(method.ContainingType, "System.ArgumentOutOfRangeException")
            && method.Name is "ThrowIfGreaterThan" or "ThrowIfGreaterThanOrEqual" or "ThrowIfLessThan" or "ThrowIfLessThanOrEqual" or "ThrowIfEqual" or "ThrowIfNotEqual";

        private void Visit(IOperation operation, IOperation root, ImmutableArray<IOperation> memberBlocks, ValueFlow flow, ISymbol owner, HashSet<SyntaxNode> guardNodes)
        {
            switch (operation)
            {
                case IInvocationOperation invocation:
                    VisitInvocation(invocation, root, flow, owner);
                    GetValueOrDefaultFallback(invocation, flow, root, owner);
                    break;
                case IObjectCreationOperation creation:
                    InlineTimeSpanCreation(creation, root, flow, owner);
                    break;
                case IBinaryOperation binary:
                    VisitBinary(binary, memberBlocks, flow, owner, guardNodes);
                    break;
                case ICollectionExpressionOperation or IArrayCreationOperation:
                    TwoDimensionalChoiceGrid(operation, flow);
                    break;
                case IIsPatternOperation isPattern:
                    RecursionBound(isPattern, flow);
                    StandaloneIsPatternBounds(isPattern, memberBlocks, flow, owner);
                    break;
                case ISwitchExpressionOperation switchExpression:
                    VisitSwitchExpression(switchExpression, memberBlocks, flow, owner);
                    break;
                case ISwitchOperation switchStatement:
                    VisitSwitchStatement(switchStatement, memberBlocks, flow, owner);
                    break;
                case ICoalesceOperation coalesce:
                    CoalesceFallback(coalesce, flow, root, owner);
                    break;
                case IConditionalOperation { Syntax: ConditionalExpressionSyntax } conditional:
                    ConditionalFallback(conditional, flow);
                    if (!guardNodes.Contains(conditional.Syntax))
                    {
                        DecisionComparisonParts(conditional.Condition, conditional.Syntax.GetLocation(), memberBlocks, flow, owner);
                    }

                    break;
                case IConditionalOperation { Syntax: IfStatementSyntax ifSyntax } ifOperation when !guardNodes.Contains(ifSyntax):
                    VisitNonGuardIf(ifOperation, ifSyntax, memberBlocks, flow, owner);
                    break;
                case IVariableDeclaratorOperation { Symbol: { IsConst: true } localConst, Initializer.Value: { } localConstInit } declarator
                    when Literals.IsQuantityType(localConst.Type)
                        && !Literals.IsZero(localConstInit)
                        && ContainsLiteralOrBareSize(localConstInit)
                        && IsLiteralInitializer(localConstInit):
                    var localConstText = ConstantReads.DisplayOfOperationConstant(localConstInit) ?? localConstInit.Syntax.ToString();
                    var localAt = declarator.Syntax is VariableDeclaratorSyntax varDecl ? varDecl.Identifier.GetLocation() : declarator.Syntax.GetLocation();
                    _store.DeclaredConstants.Add(new DeclaredConstantSite(localConst.OriginalDefinition, localAt, localConstText, localConstInit));
                    break;
                default:
                    VisitMutation(operation, flow, owner);
                    break;
            }

            foreach (var candidate in BoundPositions.Of(operation, root, flow))
            {
                _store.BoundValues.Add(candidate.Value.Syntax);
                Bound(candidate, flow);
            }
        }

        // A number written in code that is kept or returned is used where what keeps it is read.
        private void KeptNumber(IOperation operation, ISymbol owner)
        {
            (ISymbol? holder, IOperation? value) = operation switch
            {
                ISimpleAssignmentOperation assignment => (KeptIn(assignment.Target), assignment.Value),
                IFieldInitializerOperation { InitializedFields: { Length: 1 } fields } field when !fields[0].IsStatic => (fields[0], field.Value),
                IPropertyInitializerOperation { InitializedProperties: { Length: 1 } properties } property
                    when !properties[0].IsStatic && properties[0].SetMethod is null => (properties[0], property.Value),
                IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } returned } => (ReturnedBy(operation, owner), returned),
                _ => (default(ISymbol), default(IOperation)),
            };
            if (holder is not null && value is not null)
            {
                RecordKeptNumber(holder, value, isOneOfSeveral: operation is IReturnOperation && !IsOnlyAnswer(operation, value));
            }
        }

        // A method that returns this number whatever happens gives a fixed number. One that returns several tells its caller which of
        // them holds (an order, a rank, a place or none, a status).
        private static bool IsOnlyAnswer(IOperation returned, IOperation value)
        {
            var body = returned;
            while (body.Parent is { } parent && body is not ILocalFunctionOperation)
            {
                body = parent;
            }

            return value.ConstantValue is { HasValue: true, Value: { } number }
                && ReturnsOf(body).All(other => other.ReturnedValue?.ConstantValue is { HasValue: true, Value: { } also } && number.Equals(also));
        }

        // The returns of a body itself, without those of the functions inside it.
        private static IEnumerable<IReturnOperation> ReturnsOf(IOperation body)
        {
            var pending = new Stack<IOperation>(body.ChildOperations);
            while (pending.Count > 0)
            {
                var node = pending.Pop();
                if (node is IReturnOperation { Kind: OperationKind.Return } exit)
                {
                    yield return exit;
                }

                if (node is not (IAnonymousFunctionOperation or ILocalFunctionOperation))
                {
                    foreach (var child in node.ChildOperations)
                    {
                        pending.Push(child);
                    }
                }
            }
        }

        // What a constructor hands on by ": this(..)" or ": base(..)" is kept where that constructor keeps its parameter.
        private void HandedOnNumbers(IInvocationOperation invocation)
        {
            if (invocation.TargetMethod.MethodKind != MethodKind.Constructor)
            {
                return;
            }

            foreach (var argument in invocation.Arguments)
            {
                if (argument.Parameter is { } parameter && argument.ArgumentKind != ArgumentKind.DefaultValue)
                {
                    RecordKeptNumber(parameter, argument.Value, isOneOfSeveral: false);
                }
            }
        }

        // A size about bytes or bits is the source of the value; any other number is one somebody chose, as a constant's is.
        private void RecordKeptNumber(ISymbol holder, IOperation value, bool isOneOfSeveral)
        {
            var number = ValidityTests.StripConversions(value) ?? value;
            var isSize = SizeofBound.IsFixed(value)
                && SizeofBound.FixedSizes(value).Any()
                && !Literals.ContainsNamedSource(value, _state.Compilation);
            if (!IsNumberLike(number)
                || (!isSize && (isOneOfSeveral || Literals.IsZero(number) || !ContainsLiteralOrBareSize(number) || !IsLiteralInitializer(number))))
            {
                return;
            }

            if (holder is IMethodSymbol method
                && Literals.IntegerValue(number) is { } returned
                && DotNetMeaning.DefinesReturnLiteral(method, returned, _state.Compilation))
            {
                _store.DotNetValues.Add(value);
                return;
            }

            var text = ConstantReads.DisplayOfOperationConstant(value) ?? value.Syntax.ToString();
            _store.KeptNumbers.Add((holder.OriginalDefinition, value.Syntax.GetLocation(), text, value));
        }

        // A field, or a property only its constructor sets.
        private static ISymbol? KeptIn(IOperation target) =>
            target switch
            {
                IFieldReferenceOperation field => field.Field,
                IPropertyReferenceOperation { Property: { IsIndexer: false, SetMethod: null } property } => property,
                _ => null,
            };

        // The method, local function or property whose value a return gives; a lambda's is not followed.
        private static ISymbol? ReturnedBy(IOperation returned, ISymbol owner)
        {
            for (var parent = returned.Parent; parent is not null; parent = parent.Parent)
            {
                switch (parent)
                {
                    case IAnonymousFunctionOperation:
                        return null;
                    case ILocalFunctionOperation local:
                        return local.Symbol;
                }
            }

            return owner switch
            {
                IMethodSymbol { MethodKind: MethodKind.PropertyGet, AssociatedSymbol: { } property } => property,
                IMethodSymbol { MethodKind: MethodKind.Ordinary } method => method,
                IPropertySymbol property => property,
                _ => null,
            };
        }

        private void VisitBinary(
            IBinaryOperation binary,
            ImmutableArray<IOperation> memberBlocks,
            ValueFlow flow,
            ISymbol owner,
            HashSet<SyntaxNode> guardNodes)
        {
            RecursionBound(binary, flow);
            RecordOrderingComparedMembers(binary);
            CheckedAffineSizeBound(binary, flow);
            SubWidthBitmaskBound(binary, flow);
            StandaloneComparisonBound(binary, memberBlocks, flow, owner, guardNodes);
        }

        private void VisitMutation(IOperation operation, ValueFlow flow, ISymbol owner)
        {
            RecordLaterWrite(operation, owner);
            KeptNumber(operation, owner);
            switch (operation)
            {
                case IConditionalOperation { Syntax: IfStatementSyntax } stored:
                    ConditionalFallback(stored, flow);
                    break;
                case ISimpleAssignmentOperation assignment:
                    LiteralWrite(assignment, flow);
                    RecordPropertyWrite(assignment.Target, assignment.Value, flow);
                    ObjectInitializerBoolChoice(assignment);
                    RecordCtorMemberAssignment(assignment, flow, owner);
                    break;
                case IAssignmentOperation assignment:
                    RecordPropertyWrite(assignment.Target, null, flow);
                    RecordCompoundChange(owner, assignment);
                    break;
                case IIncrementOrDecrementOperation increment:
                    RecordPropertyWrite(increment.Target, null, flow);
                    RecordMemberChange(owner, increment.Target);
                    break;
                case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument:
                    RecordPropertyWrite(argument.Value, null, flow);
                    break;
                case IPropertyInitializerOperation initializer:
                    foreach (var property in initializer.InitializedProperties)
                    {
                        _store.PropertyWrites.Add(new PropertyWriteSite(property.OriginalDefinition, initializer.Value, flow));
                    }

                    break;
                default:
                    break;
            }
        }

        private void VisitNonGuardIf(IConditionalOperation conditional, IfStatementSyntax syntax, ImmutableArray<IOperation> memberBlocks, ValueFlow flow, ISymbol owner)
        {
            ConditionalFallback(conditional, flow);
            var location = Location.Create(syntax.SyntaxTree, Microsoft.CodeAnalysis.Text.TextSpan.FromBounds(syntax.IfKeyword.SpanStart, syntax.CloseParenToken.Span.End));
            if (IsDirectNonAssertionThrow(conditional.WhenTrue) != IsDirectNonAssertionThrow(conditional.WhenFalse))
            {
                RefusalParts(new[] { conditional.Condition }, location, memberBlocks, flow, owner);
            }
            else
            {
                DecisionComparisonParts(conditional.Condition, location, memberBlocks, flow, owner);
            }
        }

        private void DecisionComparisonParts(IOperation condition, Location guardLocation, ImmutableArray<IOperation> memberBlocks, ValueFlow flow, ISymbol owner)
        {
            var containingType = owner.ContainingType?.OriginalDefinition;
            foreach (var part in Flatten(condition))
            {
                foreach (var (left, right, isEquality) in ComparisonsWithOperator(part))
                {
                    RecordComparisonPartBound(left, right, isEquality, "comparison", guardLocation, containingType, memberBlocks, flow);
                }
            }
        }

        // A value that .NET gives a meaning is not the finding it would be, and is not passed over either: it is kept for an Information.
        private bool DefinedByDotNet(bool defined, IOperation origin)
        {
            if (defined)
            {
                _store.DotNetValues.Add(origin);
            }

            return defined;
        }

        private void NoteDotNetNamed(IOperation? operand)
        {
            foreach (var named in Literals.DotNetValuesIn(operand))
            {
                // .NET gives TimeSpan.Zero a meaning only in some places; BoundByTimeTarget notes it there.
                var unwrapped = ValidityTests.StripConversions(named)
                    ?? throw new System.Diagnostics.UnreachableException("DotNetValuesIn yields field or property references, so StripConversions cannot return null.");
                if (!Literals.IsZeroTimeSpanValue(unwrapped))
                {
                    _store.DotNetValues.Add(named);
                }
            }
        }

        // TimeSpan.Zero has a meaning as the UTC offset of a time, and as a time limit that .NET documents; anywhere else it is just a value.
        private void NoteZeroTimeSpanMeaning(BoundCandidate candidate, ISymbol? target, bool canBeLimit)
        {
            if (ValidityTests.StripConversions(candidate.Value) is IFieldReferenceOperation zero
                && Literals.IsZeroTimeSpanValue(zero)
                && (TimeLimitFlow.IsUtcOffset(target)
                    || (canBeLimit && ZeroMakesAChoice(candidate.Position) && DotNetMeaning.IsDirectDotNetBound(candidate.Value, zero, _state.Compilation))))
            {
                _store.DotNetValues.Add(zero);
            }
        }

        // A zero that bounds an integer from the side where indexes start.
        private void NoteIndexStart(IOperation value, IOperation origin)
        {
            // What is compared with the result of a bitwise & tests bits and is no index.
            if (Literals.IsZero(origin) && IsIntegerType(value.Type) && IsBareIntegerLiteralOrigin(origin)
                && ValidityTests.StripConversions(value) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.And })
            {
                _store.IndexStarts.Add(origin);
            }
        }

        private void RecordComparisonPartBound(
            IOperation left,
            IOperation right,
            bool isEquality,
            string position,
            Location? guardLocation,
            INamedTypeSymbol? containingType,
            ImmutableArray<IOperation> memberBlocks,
            ValueFlow flow)
        {
            if (TrySplit((left, right), flow, out var value, out var valueProvenance, out var bound)
                && bound is { IsLiteral: true, Origin: { } origin })
            {
                var boundOperand = ReferenceEquals(value, left) ? right : left;
                // The number that a sum or a difference adds to a measured value is a limit beside whatever the other side names.
                if (!isEquality && IsOffsetOfMeasuredValue(value) && TryExtractCompositeLiteralBound(value, flow, out var offset))
                {
                    AddCompositeBound(offset, position, guardLocation);
                }

                var allowedKind = isEquality
                    ? IsBareIntegerLiteralOrigin(origin)
                    : (Literals.IsCountListPattern(origin) || IsRefusalBoundType(value, boundOperand, isEquality: false));
                var (zeroExempt, zeroUnproven) = ZeroBound(value, origin, isEquality, left.Parent ?? left);
                if (!allowedKind
                    || zeroExempt
                    || MatchesDeclaredInRangeContract(value, origin)
                    || DefinedByDotNet(DotNetMeaning.IsDefinedComparison(value, origin, flow, memberBlocks, _state.Compilation, out var comparedParameter, out var comparedLiteral), origin))
                {
                    return;
                }

                _store.LiteralBounds.Add(new LiteralBoundSite(
                    ComparisonSiteLocation(origin, boundOperand, isEquality),
                    Literals.TextOf(origin),
                    position,
                    bound.PendingFields,
                    valueProvenance,
                    guardLocation,
                    WrittenProperty: null,
                    IsRefusal: false,
                    ContainingType: containingType,
                    Origin: origin,
                    ComparedParameter: comparedParameter,
                    LiteralValue: comparedLiteral,
                    IsEquality: isEquality,
                    IsUnprovenChoice: zeroUnproven));
                return;
            }

            if (!isEquality && TryExtractCompositeBoundAgainst(left, right, flow, out var composite))
            {
                AddCompositeBound(composite, position, guardLocation);
            }
        }

        private void AddCompositeBound(Provenance composite, string position, Location? guardLocation)
        {
            if (composite.Origin is { } origin)
            {
                _store.LiteralBounds.Add(new LiteralBoundSite(
                    origin.Syntax.GetLocation(),
                    Literals.TextOf(origin),
                    position,
                    composite.PendingFields,
                    Provenance.Unknown,
                    guardLocation,
                    WrittenProperty: null,
                    Origin: origin));
            }
        }

        private Location ComparisonSiteLocation(IOperation origin, IOperation boundOperand, bool isEquality) =>
            isEquality
                && IsSizeDisguise(origin, _state.Compilation)
                && ValidityTests.StripConversions(boundOperand) is ILocalReferenceOperation
                    ? boundOperand.Syntax.GetLocation()
                    : origin.Syntax.GetLocation();

        private static bool IsDirectNonAssertionThrow(IOperation? branch)
        {
            var last = branch is IBlockOperation block ? block.Operations.LastOrDefault() : branch;
            var thrown = last as IThrowOperation ?? (last as IExpressionStatementOperation)?.Operation as IThrowOperation;
            if (thrown is null)
            {
                return false;
            }

            return !UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(GuardWalker.ThrownType(thrown), "System.Diagnostics.UnreachableException", "System.Runtime.CompilerServices.SwitchExpressionException");
        }

        // B6, recursion depth: a parameter, field or property compared with a literal or a constant. Whether it is a depth (the method
        // recurses on the parameter, or a method under recursion steps the field) is decided at the end of the compilation.
        private void RecursionBound(IOperation operation, ValueFlow flow)
        {
            foreach (var (left, right) in Comparisons(operation))
            {
                foreach (var (value, bound) in new[] { (left, right), (right, left) })
                {
                    if (IsNumberLike(bound) && flow.Classify(bound) is { IsLiteral: true, Origin: { } origin } literal && !Literals.IsZero(origin))
                    {
                        var at = origin.Syntax.GetLocation();
                        var text = Literals.TextOf(origin);
                        foreach (var parameter in ParametersOf(value))
                        {
                            _store.RecursionBounds.Add(new RecursionBoundSite(parameter.OriginalDefinition, at, text, literal.PendingFields, origin));
                        }

                        foreach (var member in MembersOf(value))
                        {
                            _store.MemberBounds.Add(new MemberBoundSite(member, at, text, literal.PendingFields, origin));
                        }
                    }
                }
            }
        }

        private void StandaloneComparisonBound(
            IBinaryOperation binary,
            ImmutableArray<IOperation> memberBlocks,
            ValueFlow flow,
            ISymbol owner,
            HashSet<SyntaxNode> guardNodes)
        {
            if (binary.OperatorKind is not (BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual
                    or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual
                    or BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals))
            {
                return;
            }

            bool isEquality = binary.OperatorKind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals;
            if (!isEquality
                && !binary.Syntax.AncestorsAndSelf().Any(node => guardNodes.Contains(node) || node is ForStatementSyntax or WhileStatementSyntax)
                && TryRecordLegacyCharQuantityBound(binary, flow))
            {
                return;
            }

            if (IsInsideHandledCondition(binary.Syntax, binary.SemanticModel))
            {
                return;
            }

            if (IsDeclaredNullableBoolNotEqualsLiteral(binary, out var boolLiteral))
            {
                _store.LiteralBounds.Add(new LiteralBoundSite(
                    boolLiteral.Syntax.GetLocation(),
                    Literals.TextOf(boolLiteral),
                    "nullable flag default",
                    ImmutableArray<IFieldSymbol>.Empty,
                    Provenance.Unknown,
                    GuardLocation: null,
                    WrittenProperty: null,
                    Origin: boolLiteral));
                return;
            }

            var containingType = owner.ContainingType?.OriginalDefinition;
            RecordComparisonPartBound(binary.LeftOperand, binary.RightOperand, isEquality, "comparison", guardLocation: null, containingType, memberBlocks, flow);
        }

        private bool TryRecordLegacyCharQuantityBound(IBinaryOperation binary, ValueFlow flow)
        {
            if (!TrySplit((binary.LeftOperand, binary.RightOperand), flow, out var value, out _, out var bound)
                || bound is not { IsLiteral: true, Origin: { } origin }
                || origin.Type?.SpecialType != SpecialType.System_Char
                || !IsQuantity(value, binary))
            {
                return false;
            }

            _store.LiteralBounds.Add(new LiteralBoundSite(
                (SizeofBound.CastEnum(origin) is not null ? ValidityTests.StripConversions(origin) ?? origin : origin).Syntax.GetLocation(),
                Literals.TextOf(origin),
                "quantity check",
                bound.PendingFields,
                Provenance.Unknown,
                GuardLocation: null,
                WrittenProperty: null,
                Origin: origin));
            return true;
        }

        private void StandaloneIsPatternBounds(IIsPatternOperation isPattern, ImmutableArray<IOperation> memberBlocks, ValueFlow flow, ISymbol owner)
        {
            if (IsInsideHandledCondition(isPattern.Syntax, isPattern.SemanticModel))
            {
                return;
            }

            var containingType = owner.ContainingType?.OriginalDefinition;
            foreach (var (target, constant, isEquality) in PatternComparisons(isPattern.Value, isPattern.Pattern))
            {
                RecordComparisonPartBound(target, constant, isEquality, "comparison", guardLocation: null, containingType, memberBlocks, flow);
            }
        }

        private void VisitSwitchExpression(ISwitchExpressionOperation switchExpression, ImmutableArray<IOperation> memberBlocks, ValueFlow flow, ISymbol owner)
        {
            var containingType = owner.ContainingType?.OriginalDefinition;
            var methodOwner = owner is IMethodSymbol m && m.ReturnType.TypeKind != TypeKind.Enum && Literals.IsQuantityType(m.ReturnType) && IsReturnedSwitchExpression(switchExpression)
                ? m.OriginalDefinition
                : null;
            foreach (var arm in switchExpression.Arms)
            {
                foreach (var (target, constant, isEquality) in PatternComparisons(switchExpression.Value, arm.Pattern))
                {
                    RecordComparisonPartBound(target, constant, isEquality, "switch", guardLocation: null, containingType, memberBlocks, flow);
                }

                if (arm.Guard is { } whenGuard)
                {
                    DecisionComparisonParts(whenGuard, arm.Syntax.GetLocation(), memberBlocks, flow, owner);
                }

                if (methodOwner is not null
                    && ValidityTests.StripConversions(arm.Value) is { } armVal
                    && Literals.IsConstant(armVal)
                    && !Literals.IsZero(armVal)
                    && !Literals.ContainsNamedSource(armVal, _state.Compilation))
                {
                    _store.MethodReturnLiterals.Add((methodOwner, armVal.Syntax.GetLocation(), Literals.TextOf(armVal), armVal));
                }
            }
        }

        private static bool IsReturnedSwitchExpression(ISwitchExpressionOperation switchExpression)
        {
            IOperation? current = switchExpression.Parent;
            while (current is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            return current is IReturnOperation;
        }

        private void VisitSwitchStatement(ISwitchOperation switchStatement, ImmutableArray<IOperation> memberBlocks, ValueFlow flow, ISymbol owner)
        {
            var containingType = owner.ContainingType?.OriginalDefinition;
            foreach (var clause in switchStatement.Cases.SelectMany(switchCase => switchCase.Clauses))
            {
                switch (clause)
                {
                    case IPatternCaseClauseOperation patternClause:
                        foreach (var (target, constant, isEquality) in PatternComparisons(switchStatement.Value, patternClause.Pattern))
                        {
                            RecordComparisonPartBound(target, constant, isEquality, "switch", guardLocation: null, containingType, memberBlocks, flow);
                        }

                        if (patternClause.Guard is { } whenGuard)
                        {
                            DecisionComparisonParts(whenGuard, patternClause.Syntax.GetLocation(), memberBlocks, flow, owner);
                        }

                        break;
                    case ISingleValueCaseClauseOperation singleClause:
                        RecordComparisonPartBound(switchStatement.Value, singleClause.Value, isEquality: true, "switch", guardLocation: null, containingType, memberBlocks, flow);
                        break;
                    case IRelationalCaseClauseOperation relationalClause:
                        RecordComparisonPartBound(switchStatement.Value, relationalClause.Value, isEquality: false, "switch", guardLocation: null, containingType, memberBlocks, flow);
                        break;
                    default:
                        break;
                }
            }
        }

        private static bool IsInsideHandledCondition(SyntaxNode syntax, SemanticModel? model)
        {
            for (var child = syntax; child.Parent is { } parent; child = parent)
            {
                switch (parent)
                {
                    case IfStatementSyntax ifSyntax when ifSyntax.Condition == child:
                    case ConditionalExpressionSyntax condSyntax when condSyntax.Condition == child:
                    case ForStatementSyntax forSyntax when forSyntax.Condition == child:
                    case WhileStatementSyntax whileSyntax when whileSyntax.Condition == child:
                    case DoStatementSyntax doSyntax when doSyntax.Condition == child:
                    case WhenClauseSyntax whenSyntax when whenSyntax.Condition == child:
                        return true;
                    case SwitchExpressionArmSyntax armSyntax when armSyntax.Pattern == child:
                    case CasePatternSwitchLabelSyntax casePattern when casePattern.Pattern == child:
                        return true;
                    case AnonymousFunctionExpressionSyntax lambda:
                        if (!IsLinqQuantifierLambdaSyntax(lambda, model))
                        {
                            return false;
                        }

                        break;
                    case StatementSyntax or MemberDeclarationSyntax:
                        return false;
                    default:
                        break;
                }
            }

            return false;
        }

        // The lambda is an argument of Enumerable, Queryable or AsyncEnumerable Any or All, resolved by symbol.
        private static bool IsLinqQuantifierLambdaSyntax(AnonymousFunctionExpressionSyntax lambda, SemanticModel? model) =>
            model is not null
            && lambda.Parent is ArgumentSyntax { Parent: ArgumentListSyntax { Parent: InvocationExpressionSyntax invocation } }
            && model.GetSymbolInfo(invocation).Symbol is IMethodSymbol { Name: "Any" or "All" } quantifier
            && IdentityUse.IsMetadataType(quantifier.ContainingType, model.Compilation, "System.Linq.Enumerable", "System.Linq.Queryable", "System.Linq.AsyncEnumerable");

        private static IEnumerable<IParameterSymbol> ParametersOf(IOperation? operation)
        {
            if (ValidityTests.StripConversions(operation) is IParameterReferenceOperation parameter)
            {
                yield return parameter.Parameter;
            }
        }

        // The field or the property (not an indexer) an operation reads or writes, as its original definition.
        private static IEnumerable<ISymbol> MembersOf(IOperation? operation)
        {
            var stripped = ValidityTests.StripConversions(operation);
            if (stripped is IFieldReferenceOperation field)
            {
                yield return field.Field.OriginalDefinition;
            }

            if (stripped is IPropertyReferenceOperation { Property.IsIndexer: false } property)
            {
                yield return property.Property.OriginalDefinition;
            }
        }

        // A local function or a lambda is part of the method that holds it.
        private static IMethodSymbol Containing(IMethodSymbol method) =>
            method.MethodKind is MethodKind.LocalFunction or MethodKind.AnonymousFunction && method.ContainingSymbol is IMethodSymbol outer
                ? Containing(outer)
                : method.OriginalDefinition;

        private void RecordCall(ISymbol owner, IInvocationOperation invocation)
        {
            if (owner is IMethodSymbol from)
            {
                _store.CallEdges.Add(new CallEdge(Containing(from), Containing(invocation.TargetMethod)));
            }
        }

        private void RecordMemberChange(ISymbol owner, IOperation? target)
        {
            if (owner is IMethodSymbol from)
            {
                foreach (var member in MembersOf(target))
                {
                    _store.MemberChanges.Add(new MemberChange(Containing(from), member));
                }
            }
        }

        // x += c and x -= c, with a constant c, step the depth like x++ and x--.
        private void RecordCompoundChange(ISymbol owner, IAssignmentOperation assignment)
        {
            if (assignment is ICompoundAssignmentOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract, Value.ConstantValue.HasValue: true } compound)
            {
                RecordMemberChange(owner, compound.Target);
            }
        }

        // An argument that is the caller's parameter as it is, or plus or minus a constant, or incremented or decremented.
        private void RecordDepthEdges(IInvocationOperation invocation)
        {
            foreach (var argument in invocation.Arguments)
            {
                if (argument.Parameter is { } callee)
                {
                    foreach (var (caller, steps) in PassedParameters(argument.Value))
                    {
                        _store.DepthEdges.Add(new DepthEdge(caller.OriginalDefinition, callee.OriginalDefinition, steps));
                    }
                }
            }
        }

        private static IEnumerable<(IParameterSymbol Parameter, bool Steps)> PassedParameters(IOperation value)
        {
            var stripped = ValidityTests.StripConversions(value);
            foreach (var passed in ParametersOf(stripped))
            {
                yield return (passed, false);
            }

            foreach (var stepped in SteppedParameters(stripped))
            {
                yield return (stepped, true);
            }
        }

        private static IEnumerable<IParameterSymbol> SteppedParameters(IOperation? operation)
        {
            if (operation is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } sum)
            {
                foreach (var parameter in ParametersBesideConstant(sum.LeftOperand, sum.RightOperand).Concat(ParametersBesideConstant(sum.RightOperand, sum.LeftOperand)))
                {
                    yield return parameter;
                }
            }
            else if (operation is IBinaryOperation { OperatorKind: BinaryOperatorKind.Subtract } difference)
            {
                foreach (var parameter in ParametersBesideConstant(difference.LeftOperand, difference.RightOperand))
                {
                    yield return parameter;
                }
            }

            if (operation is IIncrementOrDecrementOperation increment)
            {
                foreach (var parameter in ParametersOf(increment.Target))
                {
                    yield return parameter;
                }
            }
        }

        private static IEnumerable<IParameterSymbol> ParametersBesideConstant(IOperation parameterSide, IOperation constantSide) =>
            ValidityTests.StripConversions(constantSide) is { ConstantValue.HasValue: true } ? ParametersOf(parameterSide) : Enumerable.Empty<IParameterSymbol>();

        private void VisitInvocation(IInvocationOperation invocation, IOperation root, ValueFlow flow, ISymbol owner)
        {
            HandedOnNumbers(invocation);
            RecordCall(owner, invocation);
            RecordDepthEdges(invocation);
            RecursionBound(invocation, flow);
            SteppedClampWindow(invocation, flow);
            ConfiguredClampBounds(invocation, flow);
            InlineTimeSpanFactory(invocation, root, flow, owner);

            // GetValue<T>(key, K): a literal default passed to a configuration read.
            var method = invocation.TargetMethod;
            if (string.Equals(method.Name, "GetValue", StringComparison.Ordinal)
                && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsType(method.ContainingType, invocation.SemanticModel?.Compilation, "Microsoft.Extensions.Configuration.ConfigurationBinder")
                && invocation.Arguments.FirstOrDefault(argument => string.Equals(argument.Parameter?.Name, "defaultValue", StringComparison.Ordinal))?.Value is { } defaultValue
                && IsNumberLike(defaultValue)
                && flow.Classify(defaultValue) is { IsLiteral: true, Origin: { } origin } literal)
            {
                _store.LiteralDefaults.Add(new LiteralDefaultSite(origin.Syntax.GetLocation(), Literals.TextOf(origin), literal.PendingFields));
            }

            if (ConfigurationTypes.LoadedType(invocation, out var deserializer) is { } loaded)
            {
                _store.Loaders.Add(loaded is ITypeParameterSymbol { ContainingSymbol: IMethodSymbol } parameter
                    ? new LoaderCall(null, parameter, deserializer)
                    : new LoaderCall(loaded, null, deserializer));
            }

            if (invocation.TargetMethod.IsGenericMethod)
            {
                _store.GenericCalls.Add(new GenericCall(invocation.TargetMethod.OriginalDefinition, invocation.TargetMethod.TypeArguments));
            }
        }

        private void Bound(BoundCandidate candidate, ValueFlow flow)
        {
            // An omitted argument holds no literal: a chosen default is reported at the parameter (CollectParameter and its uses).
            if (IsOmittedArgument(candidate.Value))
            {
                return;
            }

            NoteDotNetNamed(candidate.Value);
            var provenance = flow.Classify(candidate.Value);
            if (!provenance.Parameters.IsEmpty)
            {
                _store.ParameterBounds.Add(new ParameterBoundSite(provenance, candidate.Position, candidate.Value.Syntax.GetLocation()));
            }

            if (BoundByTimeTarget(candidate, provenance))
            {
                return;
            }

            if (provenance.DefaultOf is { } parameter)
            {
                _store.ParameterDefaults.Add(new ParameterDefaultSite(parameter, candidate.Position));
                AddReached(provenance);
            }
            else if (provenance.IsLiteral && provenance.Origin is { } origin)
            {
                RecordLiteralBound(candidate, provenance, origin);
            }
            else
            {
                AddReached(provenance);
                AddConfiguredLimitCandidate(candidate.Value, provenance);
                RecordCompositeLiteralBound(candidate, provenance, flow);
            }
        }

        private void RecordLiteralBound(BoundCandidate candidate, Provenance provenance, IOperation origin)
        {
            // A range's end is converted to Index, so the number is looked for under the conversion too.
            var isNumber = IsNumberLike(candidate.Value) || ValidityTests.StripConversions(candidate.Value) is { } inner && IsNumberLike(inner);
            if (!isNumber
                || (Literals.IsZero(origin) && !ZeroMakesAChoice(candidate.Position))
                || DefinedByDotNet(DotNetMeaning.IsDirectDotNetBound(candidate.Value, origin, _state.Compilation), origin))
            {
                return;
            }

            _store.LiteralBounds.Add(new LiteralBoundSite(
                (SizeofBound.CastEnum(origin) is not null ? ValidityTests.StripConversions(origin) ?? origin : origin).Syntax.GetLocation(),
                Literals.TextOf(origin),
                candidate.Position,
                provenance.PendingFields,
                Provenance.Unknown,
                GuardLocation: null,
                candidate.WrittenProperty,
                Origin: origin));
        }

        private void RecordCompositeLiteralBound(BoundCandidate candidate, Provenance provenance, ValueFlow flow)
        {
            if (!provenance.IsFromProperty && !IsWordCountCeiling(candidate.Value) && TryExtractCompositeLiteralBound(candidate.Value, flow, out var subLiteral) && subLiteral.Origin is { } subOrigin)
            {
                _store.LiteralBounds.Add(new LiteralBoundSite(
                    subOrigin.Syntax.GetLocation(),
                    Literals.TextOf(subOrigin),
                    candidate.Position,
                    subLiteral.PendingFields,
                    Provenance.Unknown,
                    GuardLocation: null,
                    candidate.WrittenProperty,
                    Origin: subOrigin));
            }
        }

        private static bool IsOmittedArgument(IOperation value)
        {
            var current = value;
            while (current.Parent is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            return current.Parent is IArgumentOperation { ArgumentKind: ArgumentKind.DefaultValue };
        }

        // "timeout" is the position of any TimeSpan by its type: whether it is a time limit depends on what takes it. Returns true when
        // the candidate is a zero of a TimeSpan, or a parameter whose default is one, and nothing more is to be done with it here.
        private bool BoundByTimeTarget(BoundCandidate candidate, Provenance provenance)
        {
            var target = string.Equals(candidate.Position, "timeout", StringComparison.Ordinal) ? TimeLimitFlow.TargetOf(candidate.Value) : null;
            var ownTarget = target is not null && TimeLimitFlow.IsOwn(target, _state.Compilation);
            var canBeLimit = target is null || TimeLimitFlow.CanBeTimeLimit(target, _state.Compilation);
            NoteZeroTimeSpanMeaning(candidate, target, canBeLimit);
            if (ZeroTimeSpanBound(candidate) is { } zeroTimeSpan)
            {
                if (ownTarget && canBeLimit)
                {
                    _store.OwnTimeZeros.Add((target ?? throw new System.Diagnostics.UnreachableException("An own target is not null."), ZeroTimeSpanSite(candidate, zeroTimeSpan), null));
                }
                else if (canBeLimit)
                {
                    _store.LiteralBounds.Add(ZeroTimeSpanSite(candidate, zeroTimeSpan));
                }

                return true;
            }

            if ((ownTarget || !canBeLimit) && provenance.DefaultOf is { } parameter && IsZeroTimeSpanDefault(parameter))
            {
                if (canBeLimit)
                {
                    _store.OwnTimeZeros.Add((target ?? throw new System.Diagnostics.UnreachableException("A target that can be no limit, or an own one, is not null."), null, new ParameterDefaultSite(parameter, candidate.Position)));
                }

                AddReached(provenance);
                return true;
            }

            return false;
        }

        // TimeSpan.Zero and default(TimeSpan) as a time limit where zero makes a choice and no documentation gives it a meaning: a limit of the caller's own.
        // (They are .NET-named values, so they never reach the literal branch of Bound.)
        private IOperation? ZeroTimeSpanBound(BoundCandidate candidate)
        {
            var stripped = ValidityTests.StripConversions(candidate.Value);
            return stripped is not null
                && Literals.IsZeroTimeSpanValue(stripped)
                && ZeroMakesAChoice(candidate.Position)
                && !DotNetMeaning.IsDirectDotNetBound(candidate.Value, stripped, _state.Compilation)
                    ? stripped
                    : null;
        }

        private static LiteralBoundSite ZeroTimeSpanSite(BoundCandidate candidate, IOperation origin) =>
            new(
                origin.Syntax.GetLocation(),
                Literals.TextOf(origin),
                candidate.Position,
                ImmutableArray<IFieldSymbol>.Empty,
                Provenance.Unknown,
                GuardLocation: null,
                candidate.WrittenProperty,
                Origin: origin);

        // `TimeSpan t = default`: the zero of a TimeSpan written as a parameter default.
        private static bool IsZeroTimeSpanDefault(IParameterSymbol parameter) =>
            parameter is { HasExplicitDefaultValue: true, ExplicitDefaultValue: null }
            && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(parameter.Type, "System.TimeSpan");

        private void SteppedClampWindow(IInvocationOperation invocation, ValueFlow flow)
        {
            var method = invocation.TargetMethod;
            if (!method.IsStatic
                || method.Name is not ("Min" or "Max" or "Clamp")
                || !UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(method.ContainingType, MathClampOwners)
                || invocation.Arguments.Any(arg => flow.Classify(arg.Value).IsLiteral))
            {
                return;
            }

            foreach (var argument in invocation.Arguments)
            {
                if (ValidityTests.StripConversions(argument.Value) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } stepOp)
                {
                    continue;
                }

                var left = flow.Classify(stepOp.LeftOperand);
                var right = flow.Classify(stepOp.RightOperand);
                var step = right.IsLiteral && !left.IsLiteral
                    ? right
                    : (stepOp.OperatorKind == BinaryOperatorKind.Add && left.IsLiteral && !right.IsLiteral ? left : Provenance.Unknown);
                if (step is { IsLiteral: true, Origin: { } stepOrigin }
                    && !Literals.IsZero(stepOrigin))
                {
                    _store.LiteralBounds.Add(new LiteralBoundSite(
                        stepOrigin.Syntax.GetLocation(),
                        Literals.TextOf(stepOrigin),
                        "clamp",
                        step.PendingFields,
                        Provenance.Unknown,
                        GuardLocation: null,
                        WrittenProperty: null,
                        Origin: stepOrigin));
                }
            }
        }

        private static readonly string[] MathClampOwners =
        {
            "System.Math", "System.MathF", "System.Int32", "System.Int64", "System.UInt32", "System.UInt64", "System.Single", "System.Double",
        };

        private void InlineTimeSpanFactory(IInvocationOperation invocation, IOperation root, ValueFlow flow, ISymbol owner)
        {
            if (owner is IMethodSymbol && Literals.IsTimeSpanFactory(invocation.TargetMethod))
            {
                RecordInlineTimeSpan(invocation, root, flow);
            }
        }

        private void InlineTimeSpanCreation(IObjectCreationOperation creation, IOperation root, ValueFlow flow, ISymbol owner)
        {
            if (owner is IMethodSymbol && creation.Constructor is { } ctor && Literals.IsTimeSpanConstructor(ctor))
            {
                RecordInlineTimeSpan(creation, root, flow);
            }
        }

        private void RecordInlineTimeSpan(IOperation timeSpanOp, IOperation root, ValueFlow flow)
        {
            if (Literals.IsZero(timeSpanOp)
                || IsDirectBoundOrComparisonTimeSpan(timeSpanOp, root, flow)
                || flow.Classify(timeSpanOp) is not { IsLiteral: true, Origin: { } origin })
            {
                return;
            }

            _store.LiteralBounds.Add(new LiteralBoundSite(
                (SizeofBound.CastEnum(origin) is not null ? ValidityTests.StripConversions(origin) ?? origin : origin).Syntax.GetLocation(),
                Literals.TextOf(origin),
                "duration",
                flow.Classify(timeSpanOp).PendingFields,
                Provenance.Unknown,
                GuardLocation: null,
                WrittenProperty: null,
                Origin: origin));
        }

        private static bool IsDirectBoundOrComparisonTimeSpan(IOperation timeSpanOp, IOperation root, ValueFlow flow)
        {
            var current = timeSpanOp;
            while (current.Parent is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            return current.Parent switch
            {
                IBinaryOperation or ICoalesceOperation or IPatternOperation => true,
                IInvocationOperation outerCall when Literals.IsTimeSpanFactory(outerCall.TargetMethod) => true,
                IArgumentOperation { Parent: IInvocationOperation parentCall } =>
                    BoundPositions.Of(parentCall, root, flow).Any(c => ReferenceEquals(ValidityTests.StripConversions(c.Value), timeSpanOp)),
                IArgumentOperation { Parent: IObjectCreationOperation parentCtor } =>
                    BoundPositions.Of(parentCtor, root, flow).Any(c => ReferenceEquals(ValidityTests.StripConversions(c.Value), timeSpanOp)),
                ISimpleAssignmentOperation parentAssign =>
                    ValidityTests.StripConversions(parentAssign.Target) is IPropertyReferenceOperation { Property.IsIndexer: false }
                    || BoundPositions.Of(parentAssign, root, flow).Any(c => ReferenceEquals(ValidityTests.StripConversions(c.Value), timeSpanOp)),
                _ => false,
            };
        }

        private static bool TryExtractCompositeBoundAgainst(IOperation left, IOperation right, ValueFlow flow, out Provenance composite)
        {
            if (CanHoldBound(left, right) && TryExtractCompositeLiteralBound(left, flow, out composite))
            {
                return true;
            }

            if (CanHoldBound(right, left) && TryExtractCompositeLiteralBound(right, flow, out composite))
            {
                return true;
            }

            composite = Provenance.Unknown;
            return false;
        }

        // A factor or a divisor of what is compared with a fixed compile-time bound (x * Scale > double.Epsilon) belongs to the value
        // being tested. A literal added to or taken from a value that isn't fixed moves the limit, whatever is on the other side.
        private static bool CanHoldBound(IOperation composite, IOperation other) =>
            !SizeofBound.IsFixed(other) || IsOffsetOfMeasuredValue(composite);

        private static bool IsOffsetOfMeasuredValue(IOperation value) =>
            ValidityTests.StripConversions(value) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract }
            && !SizeofBound.IsFixed(value);

        private static bool TryExtractCompositeLiteralBound(IOperation expression, ValueFlow flow, out Provenance literal)
        {
            literal = Provenance.Unknown;
            if (ValidityTests.StripConversions(expression) is not IBinaryOperation binary)
            {
                return false;
            }

            switch (binary.OperatorKind)
            {
                case BinaryOperatorKind.Multiply:
                    return TryExtractMultiplyBound(binary, flow, out literal);
                case BinaryOperatorKind.Divide:
                    var divisor = flow.Classify(binary.RightOperand);
                    if (divisor is { IsLiteral: true } && IsDirectOperand(divisor.Origin, binary))
                    {
                        literal = divisor;
                        return true;
                    }

                    return false;
                case BinaryOperatorKind.Subtract:
                    var minuend = flow.Classify(binary.LeftOperand);
                    if (minuend is { IsLiteral: true } && IsDirectOperand(minuend.Origin, binary))
                    {
                        literal = minuend;
                        return true;
                    }

                    var subtrahend = flow.Classify(binary.RightOperand);
                    if (subtrahend is { IsLiteral: true } && IsDirectOperand(subtrahend.Origin, binary))
                    {
                        literal = subtrahend;
                        return true;
                    }

                    return false;
                case BinaryOperatorKind.Add:
                    if (TryExtractAffineAddBound(binary, flow, out literal))
                    {
                        return true;
                    }

                    var addend = flow.Classify(binary.LeftOperand) is { IsLiteral: true } leftAddend ? leftAddend : flow.Classify(binary.RightOperand);
                    if (addend is { IsLiteral: true } && IsDirectOperand(addend.Origin, binary))
                    {
                        literal = addend;
                        return true;
                    }

                    return false;
                default:
                    return false;
            }
        }

        // The literal is written as the operand itself (through parentheses and conversions), not reached through a "?? 0" or a local.
        private static bool IsDirectOperand(IOperation? origin, IBinaryOperation binary)
        {
            var current = origin?.Parent;
            var operand = origin;
            while (current is IParenthesizedOperation or IConversionOperation)
            {
                operand = current;
                current = current.Parent;
            }

            return ReferenceEquals(current, binary) && operand is not null;
        }

        private static bool TryExtractMultiplyBound(IBinaryOperation binary, ValueFlow flow, out Provenance literal)
        {
            if (SizeofBound.IsBitsPerByteMultiplication(binary))
            {
                literal = Provenance.Unknown;
                return false;
            }

            var left = flow.Classify(binary.LeftOperand);
            var right = flow.Classify(binary.RightOperand);
            var candidate = left.IsLiteral ? left : (right.IsLiteral ? right : Provenance.Unknown);
            if (candidate is { IsLiteral: true, Origin: { } mulOrigin }
                && IsDirectOperand(mulOrigin, binary))
            {
                literal = candidate;
                return true;
            }

            return TryExtractCompositeLiteralBound(binary.LeftOperand, flow, out literal)
                || TryExtractCompositeLiteralBound(binary.RightOperand, flow, out literal);
        }

        private static bool TryExtractAffineAddBound(IBinaryOperation binary, ValueFlow flow, out Provenance literal)
        {
            literal = Provenance.Unknown;
            foreach (var (term, offsetSide) in new[] { (binary.LeftOperand, binary.RightOperand), (binary.RightOperand, binary.LeftOperand) })
            {
                var offset = flow.Classify(offsetSide);
                if (offset is { IsLiteral: true }
                    && ValidityTests.StripConversions(term) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Multiply } mul
                    && (flow.Classify(mul.LeftOperand).IsLiteral || flow.Classify(mul.RightOperand).IsLiteral))
                {
                    literal = offset;
                    return true;
                }
            }

            return false;
        }

        private void AddReached(Provenance provenance)
        {
            if (provenance.IsFromProperty)
            {
                _store.ReachedValues.Add(provenance);
            }
        }

        private void ConfiguredClampBounds(IInvocationOperation invocation, ValueFlow flow)
        {
            if (Guards.ClampCalls.IsClamp(invocation) && invocation.Arguments is [_, var low, var high])
            {
                AddConfiguredLimitCandidate(low.Value, flow.Classify(low.Value));
                AddConfiguredLimitCandidate(high.Value, flow.Classify(high.Value));
                return;
            }

            if (Guards.ClampCalls.TryGetMinMaxOperands(invocation, out var first, out var second))
            {
                var firstProvenance = flow.Classify(first.Value);
                var secondProvenance = flow.Classify(second.Value);
                if (firstProvenance.IsLiteral == secondProvenance.IsLiteral)
                {
                    AddConfiguredLimitCandidate(first.Value, firstProvenance);
                    AddConfiguredLimitCandidate(second.Value, secondProvenance);
                }
            }
        }

        private void AddConfiguredLimitCandidate(IOperation value, Provenance provenance)
        {
            if (provenance.IsFromProperty)
            {
                _store.ConfiguredLimitCandidates.Add((value.Syntax.GetLocation(), provenance));
            }
        }

        // Every write of a property in the compilation, to tell which properties are copies of others (spec 20.4). A write that is
        // not a plain value (compound assignment, increment, ref or out argument, deconstruction) is recorded without a value.
        private void RecordPropertyWrite(IOperation? target, IOperation? value, ValueFlow flow)
        {
            switch (ValidityTests.StripConversions(target))
            {
                case IPropertyReferenceOperation { Property.IsIndexer: false } property:
                    _store.PropertyWrites.Add(new PropertyWriteSite(property.Property.OriginalDefinition, value, flow));
                    break;
                case ITupleOperation tuple:
                    foreach (var element in tuple.Elements)
                    {
                        RecordPropertyWrite(element, null, flow);
                    }

                    break;
                default:
                    break;
            }
        }

        private void LiteralWrite(ISimpleAssignmentOperation assignment, ValueFlow flow)
        {
            if (ValidityTests.StripConversions(assignment.Target) is IPropertyReferenceOperation { Property.IsIndexer: false } target
                && !BoundPositions.IsTimeoutProperty(target.Property, _state.Compilation)
                && IsNumberLike(assignment.Value)
                && flow.Classify(assignment.Value) is { IsLiteral: true, Origin: { } origin } provenance)
            {
                _store.LiteralWrites.Add(new LiteralWriteSite(target.Property.OriginalDefinition, origin.Syntax.GetLocation(), Literals.TextOf(origin), provenance.PendingFields, origin));
            }
        }

        private void CoalesceFallback(ICoalesceOperation coalesce, ValueFlow flow, IOperation root, ISymbol owner)
        {
            var from = flow.Classify(coalesce.Value);
            if (IsNumberLike(coalesce.WhenNull))
            {
                NoteDotNetNamed(coalesce.WhenNull);
            }

            if (flow.ClassifyKeepingDotNetNamedValues(coalesce.WhenNull) is { IsLiteral: true, Origin: { } origin } literal && IsNumberLike(coalesce.WhenNull))
            {
                var (zeroExempt, zeroUnproven) = Literals.IsZero(origin) ? ZeroFallbackKind(coalesce, root, owner) : (false, false);
                if (from.IsFromProperty)
                {
                    _store.Narrowings.Add(new NarrowingSite(origin.Syntax.GetLocation(), Literals.TextOf(origin), "?? fallback", literal.PendingFields, from, origin, coalesce.Syntax.GetLocation(), zeroExempt, zeroUnproven));
                }
                else if (flow.Classify(coalesce.WhenNull).IsLiteral && !IsNamedZero(origin) && !zeroExempt && !IsAddedSentinelConstant(coalesce, origin))
                {
                    // A fallback whose every operand clears (a .NET-named value such as double.NaN) is not a literal bound (owner, 15 Dec 13:47:45Z)
                    _store.LiteralBounds.Add(new LiteralBoundSite(origin.Syntax.GetLocation(), Literals.TextOf(origin), "?? fallback", literal.PendingFields, Provenance.Unknown, GuardLocation: null, WrittenProperty: null, Origin: origin, IsUnprovenChoice: zeroUnproven));
                }
            }
            else if (TryNonZeroNumericCollectionFallback(coalesce.WhenNull, flow, out var collectionOrigin, out var pendingFields))
            {
                _store.LiteralBounds.Add(new LiteralBoundSite(collectionOrigin.Syntax.GetLocation(), Literals.TextOf(collectionOrigin), "?? fallback", pendingFields, Provenance.Unknown, GuardLocation: null, WrittenProperty: null, Origin: collectionOrigin));
            }
            else if (ValidityTests.StripConversions(coalesce.WhenNull) is IConditionalOperation condFallback && IsNumberLike(coalesce.WhenNull))
            {
                RecordConditionalCoalesceFallback(condFallback, from, coalesce.Syntax.GetLocation(), flow);
            }
        }

        private bool IsAddedSentinelConstant(ICoalesceOperation coalesce, IOperation origin) =>
            ValidityTests.StripConversions(origin) is IFieldReferenceOperation { Field.IsConst: true }
            && IsCollectionAddElement(coalesce, _state.Compilation);

        internal static bool IsCollectionAddElement(IOperation value, Compilation compilation)
        {
            var current = value;
            while (current.Parent is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            return current.Parent is IArgumentOperation { Parent: IInvocationOperation { TargetMethod: { Name: "Add", ReturnsVoid: true, Parameters.Length: 1 } method } }
                && UnnecessaryGuardGuard.Facts.Engine.WellKnown.ImplementsSdkInterface(compilation, method, "System.Collections.Generic.ICollection`1");
        }

        private void RecordConditionalCoalesceFallback(IOperation armOp, Provenance from, Location coalesceLocation, ValueFlow flow)
        {
            var stripped = ValidityTests.StripConversions(armOp);
            if (stripped is IConditionalOperation nested)
            {
                RecordConditionalCoalesceFallback(nested.WhenTrue, from, coalesceLocation, flow);
                if (nested.WhenFalse is not null)
                {
                    RecordConditionalCoalesceFallback(nested.WhenFalse, from, coalesceLocation, flow);
                }

                return;
            }

            if (stripped is not null
                && flow.Classify(stripped) is { IsLiteral: true, Origin: { } armOrigin } armLit
                && !IsNamedZero(armOrigin)
                && !Literals.IsZero(armOrigin))
            {
                if (from.IsFromProperty)
                {
                    _store.Narrowings.Add(new NarrowingSite(armOrigin.Syntax.GetLocation(), Literals.TextOf(armOrigin), "?? fallback", armLit.PendingFields, from, armOrigin, coalesceLocation, ZeroExempt: false, ZeroUnproven: false));
                }
                else
                {
                    _store.LiteralBounds.Add(new LiteralBoundSite(armOrigin.Syntax.GetLocation(), Literals.TextOf(armOrigin), "?? fallback", armLit.PendingFields, Provenance.Unknown, GuardLocation: null, WrittenProperty: null, Origin: armOrigin));
                }
            }
        }

        private void RecordOrderingComparedMembers(IBinaryOperation binary)
        {
            if (binary.OperatorKind is BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual
                or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual)
            {
                foreach (var member in MembersOf(binary.LeftOperand).Concat(MembersOf(binary.RightOperand)))
                {
                    _store.OrderingComparedMembers.Add(member);
                }
            }
        }

        private void RecordCtorMemberAssignment(ISimpleAssignmentOperation assignment, ValueFlow flow, ISymbol owner)
        {
            if (owner is not IMethodSymbol { MethodKind: MethodKind.Constructor, ContainingType: { } ctorType })
            {
                return;
            }

            var targetMember = ValidityTests.StripConversions(assignment.Target) switch
            {
                IFieldReferenceOperation { Field: { IsReadOnly: true } f } when SymbolEqualityComparer.Default.Equals(f.ContainingType.OriginalDefinition, ctorType.OriginalDefinition) => (ISymbol)f.OriginalDefinition,
                IPropertyReferenceOperation { Property: { IsIndexer: false, SetMethod: null } p } when SymbolEqualityComparer.Default.Equals(p.ContainingType.OriginalDefinition, ctorType.OriginalDefinition) => p.OriginalDefinition,
                _ => null,
            };
            if (targetMember is null
                || ValidityTests.StripConversions(assignment.Value) is not IParameterReferenceOperation { Parameter: var param }
                || flow.IsParameterWritten(param)
                || !IsNumericOrTimeSpan(param.Type))
            {
                return;
            }

            _store.CtorMemberAssignments.Add((targetMember, param.OriginalDefinition));
        }

        private void ObjectInitializerBoolChoice(ISimpleAssignmentOperation assignment)
        {
            if (assignment.Parent is not IObjectOrCollectionInitializerOperation { Parent: IObjectCreationOperation }
                || assignment.Syntax.AncestorsAndSelf().Any(static node => node is AttributeSyntax or AttributeArgumentSyntax)
                || ValidityTests.StripConversions(assignment.Value) is not ILiteralOperation { Type.SpecialType: SpecialType.System_Boolean } boolLit
                || MembersOf(assignment.Target).FirstOrDefault() is not { } member
                || member.DeclaredAccessibility == Accessibility.Private
                || UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(_state.Compilation, member))
            {
                return;
            }

            _store.LiteralBounds.Add(new LiteralBoundSite(
                boolLit.Syntax.GetLocation(),
                Literals.TextOf(boolLit),
                "choice",
                ImmutableArray<IFieldSymbol>.Empty,
                Provenance.Unknown,
                GuardLocation: null,
                WrittenProperty: null,
                ContainingType: member.ContainingType?.OriginalDefinition,
                Origin: boolLit,
                InitializedMember: member));
        }

        // A member the code writes again after the object is made holds a state, which the initializer only starts.
        private void RecordLaterWrite(IOperation operation, ISymbol owner)
        {
            (IOperation? target, IOperation? value) = operation switch
            {
                ISimpleAssignmentOperation assignment => (assignment.Target, assignment.Value),
                IAssignmentOperation assignment => (assignment.Target, null),
                IIncrementOrDecrementOperation increment => (increment.Target, null),
                IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument => (argument.Value, null),
                _ => (default(IOperation), default(IOperation)),
            };
            if (target is null || operation.Parent is IObjectOrCollectionInitializerOperation || IsConstructing(operation, owner))
            {
                return;
            }

            var written = value?.ConstantValue is { HasValue: true, Value: bool constant } ? constant : default(bool?);
            foreach (var member in MembersWritten(target))
            {
                _store.LaterWrites.Add((member, written));
            }
        }

        // The members a write target names; a deconstruction names one by each element.
        private static IEnumerable<ISymbol> MembersWritten(IOperation target) =>
            ValidityTests.StripConversions(target) is ITupleOperation tuple ? tuple.Elements.SelectMany(MembersWritten) : MembersOf(target);

        // Code a constructor runs itself: a lambda or a local function it holds may run at any later time.
        private static bool IsConstructing(IOperation operation, ISymbol owner)
        {
            if (owner is not IMethodSymbol { MethodKind: MethodKind.Constructor or MethodKind.StaticConstructor })
            {
                return false;
            }

            for (var parent = operation.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return false;
                }
            }

            return true;
        }

        private void CheckedAffineSizeBound(IBinaryOperation binary, ValueFlow flow)
        {
            if (binary.OperatorKind != BinaryOperatorKind.Add
                || !binary.IsChecked
                || IsInsideHandledCondition(binary.Syntax, binary.SemanticModel))
            {
                return;
            }

            foreach (var (term, offsetSide) in new[] { (binary.LeftOperand, binary.RightOperand), (binary.RightOperand, binary.LeftOperand) })
            {
                var offset = flow.Classify(offsetSide);
                if (offset is not { IsLiteral: true, Origin: { } offsetOrigin }
                    || Literals.IsZero(offsetOrigin)
                    || ValidityTests.StripConversions(term) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Multiply } mul)
                {
                    continue;
                }

                var mulLeft = flow.Classify(mul.LeftOperand);
                var mulRight = flow.Classify(mul.RightOperand);
                var mulLit = mulLeft.IsLiteral && !mulRight.IsLiteral ? mulLeft : (mulRight.IsLiteral && !mulLeft.IsLiteral ? mulRight : Provenance.Unknown);
                if (mulLit is { IsLiteral: true, Origin: { } mulOrigin } && !Literals.IsZero(mulOrigin))
                {
                    _store.LiteralBounds.Add(new LiteralBoundSite(
                        offsetOrigin.Syntax.GetLocation(),
                        Literals.TextOf(offsetOrigin),
                        "size",
                        Provenance.Union(offset.PendingFields, mulLit.PendingFields),
                        Provenance.Unknown,
                        GuardLocation: null,
                        WrittenProperty: null,
                        Origin: offsetOrigin));
                    return;
                }
            }
        }

        private static bool IsWordCountCeiling(IOperation value)
        {
            var current = value;
            while (current.Parent is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            if (current.Parent is not IArrayCreationOperation { Type: IArrayTypeSymbol array, DimensionSizes.Length: 1 })
            {
                return false;
            }

            var elementBitWidth = IntegerBitWidth(array.ElementType);
            if (elementBitWidth <= 0
                || ValidityTests.StripConversions(value) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Divide } divide
                || Literals.IntegerValue(divide.RightOperand) != elementBitWidth
                || ValidityTests.StripConversions(divide.LeftOperand) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } add)
            {
                return false;
            }

            var bias = elementBitWidth - 1;
            return (Literals.IntegerValue(add.RightOperand) == bias && !add.LeftOperand.ConstantValue.HasValue)
                || (Literals.IntegerValue(add.LeftOperand) == bias && !add.RightOperand.ConstantValue.HasValue);
        }

        private void SubWidthBitmaskBound(IBinaryOperation binary, ValueFlow flow)
        {
            if (binary.OperatorKind != BinaryOperatorKind.And)
            {
                return;
            }

            var parent = binary.Parent;
            while (parent is IParenthesizedOperation or IConversionOperation)
            {
                parent = parent.Parent;
            }

            // A mask whose result is only compared is an operand, not a limit, in every comparison.
            if (parent is IIsPatternOperation
                || parent is IBinaryOperation
                {
                    OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals or BinaryOperatorKind.LessThan
                        or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual,
                })
            {
                return;
            }

            foreach (var (valSide, maskSide) in new[] { (binary.LeftOperand, binary.RightOperand), (binary.RightOperand, binary.LeftOperand) })
            {
                if (ValidityTests.StripConversions(maskSide) is not ILiteralOperation { ConstantValue.HasValue: true } maskLit
                    || !TryUnsignedMaskBits(maskLit.ConstantValue.Value, out var maskBits, out var maskVal)
                    || maskVal <= byte.MaxValue
                    || IsFloatBitsExtraction(valSide, flow, visited: null))
                {
                    continue;
                }

                var rawVal = ValidityTests.StripConversions(valSide);
                var valBitWidth = IntegerBitWidth(rawVal?.Type);
                if (valBitWidth > maskBits)
                {
                    _store.LiteralBounds.Add(new LiteralBoundSite(
                        maskLit.Syntax.GetLocation(),
                        Literals.TextOf(maskLit),
                        "cap",
                        ImmutableArray<IFieldSymbol>.Empty,
                        Provenance.Unknown,
                        GuardLocation: null,
                        WrittenProperty: null,
                        Origin: maskLit));
                    return;
                }
            }
        }

        private static bool IsFloatBitsExtraction(IOperation value, ValueFlow flow, HashSet<ILocalSymbol>? visited)
        {
            switch (ValidityTests.StripConversions(value))
            {
                case IInvocationOperation { TargetMethod: { Name: "DoubleToInt64Bits" or "DoubleToUInt64Bits" or "SingleToInt32Bits" or "SingleToUInt32Bits" or "HalfToInt16Bits" or "HalfToUInt16Bits", ContainingType: { } owner } }:
                    return UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(owner, "System.BitConverter");
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.RightShift } shift:
                    return IsFloatBitsExtraction(shift.LeftOperand, flow, visited);
                case ILocalReferenceOperation local:
                    visited ??= new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
                    if (!visited.Add(local.Local))
                    {
                        return false;
                    }

                    var assignments = flow.AssignmentsOf(local.Local);
                    return assignments.Count > 0 && assignments.All(assigned => assigned is not null && IsFloatBitsExtraction(assigned, flow, visited));
                default:
                    return false;
            }
        }

        [GuardBoundary]
        private static bool TryUnsignedMaskBits(object? value, out int bits, out ulong maskValue)
        {
            bits = 0;
            ulong mask = value switch
            {
                int v when v > 0 => (ulong)v,
                uint v when v > 0 => v,
                long v when v > 0 => (ulong)v,
                ulong v when v > 0 && v < ulong.MaxValue => v,
                _ => 0UL,
            };
            maskValue = mask;
            if (mask == 0UL || (mask & (mask + 1UL)) != 0UL)
            {
                return false;
            }

            while (mask != 0UL)
            {
                bits++;
                mask &= mask - 1UL;
            }

            return true;
        }

        internal static int IntegerBitWidth(ITypeSymbol? type) =>
            type?.SpecialType switch
            {
                SpecialType.System_Byte or SpecialType.System_SByte => sizeof(byte) * BitsPerByte,
                SpecialType.System_Int16 or SpecialType.System_UInt16 => sizeof(short) * BitsPerByte,
                SpecialType.System_Int32 or SpecialType.System_UInt32 => sizeof(int) * BitsPerByte,
                SpecialType.System_Int64 or SpecialType.System_UInt64 => sizeof(long) * BitsPerByte,
                _ => 0,
            };

        private void TwoDimensionalChoiceGrid(IOperation operation, ValueFlow flow)
        {
            if (operation.Type is not IArrayTypeSymbol { ElementType: IArrayTypeSymbol { ElementType: var leafType } }
                || !IsNumericOrTimeSpan(leafType))
            {
                return;
            }

            var parent = operation.Parent;
            while (parent is IConversionOperation or IParenthesizedOperation)
            {
                parent = parent.Parent;
            }

            if (parent is not (ISimpleAssignmentOperation or IPropertyInitializerOperation or IArgumentOperation))
            {
                return;
            }

            var rows = operation switch
            {
                ICollectionExpressionOperation coll => coll.Elements,
                IArrayCreationOperation { Initializer: { } init } => init.ElementValues,
                _ => ImmutableArray<IOperation>.Empty,
            };
            if (!rows.IsEmpty && TryCollectGridLiterals(rows, flow, out var pending))
            {
                _store.LiteralBounds.Add(new LiteralBoundSite(
                    operation.Syntax.GetLocation(),
                    Literals.TextOf(operation),
                    "table",
                    pending,
                    Provenance.Unknown,
                    GuardLocation: null,
                    WrittenProperty: null,
                    Origin: operation));
            }
        }

        private static bool TryCollectGridLiterals(ImmutableArray<IOperation> rows, ValueFlow flow, out ImmutableArray<IFieldSymbol> pending)
        {
            pending = ImmutableArray<IFieldSymbol>.Empty;
            var hasNonZero = false;
            foreach (var row in rows)
            {
                var cells = ValidityTests.StripConversions(row) switch
                {
                    ICollectionExpressionOperation rColl => rColl.Elements,
                    IArrayCreationOperation { Initializer: { } rInit } => rInit.ElementValues,
                    _ => ImmutableArray<IOperation>.Empty,
                };
                if (cells.IsEmpty)
                {
                    return false;
                }

                foreach (var cell in cells)
                {
                    if (flow.Classify(cell) is not { IsLiteral: true, Origin: { } cellOrigin } cellProv)
                    {
                        return false;
                    }

                    hasNonZero |= !Literals.IsZero(cellOrigin);
                    pending = Provenance.Union(pending, cellProv.PendingFields);
                }
            }

            return hasNonZero;
        }

        // x.GetValueOrDefault() is x ?? 0 (owner, 20 Dec): it gets the verdict and the exemptions of that fallback.
        private void GetValueOrDefaultFallback(IInvocationOperation invocation, ValueFlow flow, IOperation root, ISymbol owner)
        {
            if (!Literals.IsParameterlessGetValueOrDefault(invocation) || invocation.Instance is not { } receiver || !IsNumberLike(invocation))
            {
                return;
            }

            var from = flow.Classify(receiver);
            var (zeroExempt, zeroUnproven) = ZeroFallbackKind(receiver, invocation, root, owner, coalesce: null);
            var at = invocation.Syntax.GetLocation();
            var text = Literals.TextOf(invocation);
            if (from.IsFromProperty)
            {
                _store.Narrowings.Add(new NarrowingSite(at, text, "?? fallback", ImmutableArray<IFieldSymbol>.Empty, from, invocation, at, zeroExempt, zeroUnproven));
            }
            else if (!zeroExempt)
            {
                _store.LiteralBounds.Add(new LiteralBoundSite(at, text, "?? fallback", ImmutableArray<IFieldSymbol>.Empty, Provenance.Unknown, GuardLocation: null, WrittenProperty: null, Origin: invocation, IsUnprovenChoice: zeroUnproven));
            }
        }

        private static bool TryNonZeroNumericCollectionFallback(
            IOperation whenNull,
            ValueFlow flow,
            out IOperation collectionOrigin,
            out ImmutableArray<IFieldSymbol> pendingFields)
        {
            collectionOrigin = whenNull;
            pendingFields = ImmutableArray<IFieldSymbol>.Empty;
            var stripped = ValidityTests.StripConversions(whenNull);
            if (stripped is null)
            {
                return false;
            }

            var elements = stripped switch
            {
                ICollectionExpressionOperation collection => collection.Elements,
                IArrayCreationOperation { Initializer: { } initializer } => initializer.ElementValues,
                _ => ImmutableArray<IOperation>.Empty,
            };
            if (elements.IsEmpty || !IsNumericOrTimeSpan(CollectionElementType(whenNull.Type ?? stripped.Type)))
            {
                return false;
            }

            var hasNonZeroLiteral = false;
            foreach (var element in elements)
            {
                if (flow.Classify(element) is { IsLiteral: true, Origin: { } elOrigin } elProv && !Literals.IsZero(elOrigin))
                {
                    hasNonZeroLiteral = true;
                    pendingFields = Provenance.Union(pendingFields, elProv.PendingFields);
                }
            }

            collectionOrigin = stripped;
            return hasNonZeroLiteral;
        }

        // UGG override: UGG7001
        // Why: the source of the 1 is the arity of a single-element generic collection type (`T` in `IEnumerable<T>`, `List<T>`, `HashSet<T>`), as opposed to multi-parameter map types.
        private static ITypeSymbol? CollectionElementType(ITypeSymbol? type) =>
            type switch
            {
                IArrayTypeSymbol array => array.ElementType,
                INamedTypeSymbol { TypeArguments: [var elementType] } => elementType,
                _ => null,
            };

        // x == 0 ? K : x, x <= 0 ? K : x, x ?? K and the mirror forms. The compared zero is exempt (E3), the replacement K never.
        private void ConditionalFallback(IConditionalOperation conditional, ValueFlow flow)
        {
            NoteDotNetNamedArms(conditional);
            if (conditional.Syntax is not ConditionalExpressionSyntax)
            {
                return;
            }

            ConditionalLiteralChoice(conditional, flow);
            var whenTrue = ValidityTests.StripConversions(conditional.WhenTrue);
            var whenFalse = ValidityTests.StripConversions(conditional.WhenFalse);
            if (whenTrue is null || whenFalse is null || ValidityTests.StripConversions(conditional.Condition) is not IBinaryOperation comparison)
            {
                return;
            }

            foreach (var (literalArm, valueArm) in new[] { (whenTrue, whenFalse), (whenFalse, whenTrue) })
            {
                var literal = flow.Classify(literalArm);
                var value = flow.Classify(valueArm);
                if (!literal.IsLiteral || literal.Origin is not { } origin || !value.IsFromProperty || !IsNumberLike(literalArm) || IsNamedZero(origin))
                {
                    continue;
                }

                // UGG override: UGG3002
                // Why: the arms of a conditional that are not a zero fallback of a property are not reported as narrowings; a zero fallback is the only conditional arm shape E3 turns into a narrowing site; the other arms are replacements reported at their own literal
                if (ComparesWithZero(comparison, valueArm))
                {
                    _store.Narrowings.Add(new NarrowingSite(origin.Syntax.GetLocation(), Literals.TextOf(origin), "zero fallback", literal.PendingFields, value, origin));
                    return;
                }
            }
        }

        // A value .NET names that a conditional hands out, as an arm or as what a branch stores, is named where it stands, as after ??. One that the
        // condition itself names is named there.
        private void NoteDotNetNamedArms(IConditionalOperation conditional)
        {
            var asked = Literals.DotNetValuesIn(conditional.Condition).OfType<IMemberReferenceOperation>().Select(named => named.Member).ToList();
            foreach (var handed in HandedOut(conditional, conditional.WhenTrue).Concat(HandedOut(conditional, conditional.WhenFalse)))
            {
                var repeated = Literals.DotNetValuesIn(handed).OfType<IMemberReferenceOperation>()
                    .Any(named => asked.Contains(named.Member, SymbolEqualityComparer.Default));
                if (!repeated && IsNumberLike(handed))
                {
                    NoteDotNetNamed(handed);
                }
            }
        }

        // The arm of a ?:, or the values that the statements of an if's branch store.
        private static IEnumerable<IOperation> HandedOut(IConditionalOperation conditional, IOperation? branch)
        {
            if (branch is null)
            {
                return Enumerable.Empty<IOperation>();
            }

            if (conditional.Syntax is ConditionalExpressionSyntax)
            {
                return new[] { branch };
            }

            var statements = branch is IBlockOperation block ? block.Operations : ImmutableArray.Create(branch);
            return statements.OfType<IExpressionStatementOperation>()
                .Select(statement => statement.Operation)
                .OfType<ISimpleAssignmentOperation>()
                .Select(assignment => assignment.Value);
        }

        private void ConditionalLiteralChoice(IConditionalOperation conditional, ValueFlow flow)
        {
            var whenTrue = ValidityTests.StripConversions(conditional.WhenTrue);
            var whenFalse = ValidityTests.StripConversions(conditional.WhenFalse);
            if (whenTrue is null
                || whenFalse is null
                || !IsBareNonZeroNumericLiteral(whenTrue)
                || !IsBareNonZeroNumericLiteral(whenFalse))
            {
                return;
            }

            if (flow.Classify(whenTrue) is { IsLiteral: true, Origin: { } trueOrigin } trueLit)
            {
                _store.LiteralBounds.Add(new LiteralBoundSite(
                    trueOrigin.Syntax.GetLocation(),
                    Literals.TextOf(trueOrigin),
                    "choice",
                    trueLit.PendingFields,
                    Provenance.Unknown,
                    GuardLocation: null,
                    WrittenProperty: null,
                    Origin: trueOrigin));
            }
        }

        private static bool IsBareNonZeroNumericLiteral(IOperation operation)
        {
            var stripped = ValidityTests.StripConversions(operation);
            if (stripped is IUnaryOperation { OperatorKind: UnaryOperatorKind.Minus or UnaryOperatorKind.Plus } unary)
            {
                stripped = ValidityTests.StripConversions(unary.Operand);
            }

            return stripped is ILiteralOperation literal
                && ValidityTests.IsNumeric(literal.Type)
                && !Literals.IsZero(operation);
        }

        private static bool ComparesWithZero(IBinaryOperation comparison, IOperation value)
        {
            var left = ValidityTests.StripConversions(comparison.LeftOperand);
            var right = ValidityTests.StripConversions(comparison.RightOperand);
            return left is not null && right is not null
                && ((SyntaxFactory.AreEquivalent(left.Syntax, value.Syntax, topLevel: false) && Literals.IsZero(right))
                    || (SyntaxFactory.AreEquivalent(right.Syntax, value.Syntax, topLevel: false) && Literals.IsZero(left)));
        }

        private void Guard(GuardSite guard, ImmutableArray<IOperation> memberBlocks, ValueFlow flow, ISymbol owner)
        {
            switch (guard.Kind)
            {
                case GuardKind.Clamp:
                    Clamp(guard, flow);
                    break;
                case GuardKind.Skip:
                    Compare(guard, memberBlocks, flow, owner, isSkip: true);
                    break;
                case GuardKind.Replace:
                    Replace(guard, memberBlocks, flow);
                    break;
                case GuardKind.Refuse:
                    Refusal(guard, memberBlocks, flow, owner);
                    break;
                case GuardKind.Reject:
                    Compare(guard, memberBlocks, flow, owner, isSkip: false);
                    break;
                case GuardKind.Swallow:
                    break;
                default:
                    throw new System.Diagnostics.UnreachableException("A GuardKind member has no branch here.");
            }
        }

        private void Clamp(GuardSite guard, ValueFlow flow)
        {
            var bounds = new List<IOperation>();
            IOperation? value = null;
            ITypeSymbol? operandType = null;
            switch (guard.Operation)
            {
                case IInvocationOperation invocation:
                    value = CollectInvocationClampBounds(invocation, flow, bounds, out operandType);
                    break;
                case IConditionalOperation conditional when ValidityTests.StripConversions(conditional.Condition) is IBinaryOperation comparison:
                    var left = ValidityTests.StripConversions(comparison.LeftOperand);
                    var right = ValidityTests.StripConversions(comparison.RightOperand);
                    if (left is not null && right is not null && left.ConstantValue.HasValue != right.ConstantValue.HasValue)
                    {
                        bounds.Add(left.ConstantValue.HasValue ? left : right);
                        value = left.ConstantValue.HasValue ? right : left;
                    }

                    break;
                default:
                    break;
            }

            operandType ??= value?.Type;
            var narrowedFrom = flow.Classify(value);
            foreach (var bound in bounds)
            {
                NoteDotNetNamed(bound);
                if (value is not null)
                {
                    NoteIndexStart(value, bound);
                }

                BoundOfGuard(guard, flow.Classify(bound), narrowedFrom, "clamp");
            }
        }

        private IOperation? CollectInvocationClampBounds(IInvocationOperation invocation, ValueFlow flow, List<IOperation> bounds, out ITypeSymbol? operandType)
        {
            var arguments = invocation.Arguments.Select(argument => argument.Value).ToList();
            operandType = invocation.TargetMethod.Parameters.Length > 0 ? invocation.TargetMethod.Parameters[0].Type : null;
            // UGG override: UGG7001
            // Why: the source of the 3 is the .NET signature of `Math.Clamp(value, min, max)`, which takes three arguments.
            if (Guards.ClampCalls.IsClamp(invocation) && arguments is [var clampValue, var clampLow, var clampHigh])
            {
                bounds.Add(clampLow);
                bounds.Add(clampHigh);
                return clampValue;
            }

            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET signatures of `Math.Min(a, b)` and `Math.Max(a, b)`, which take two arguments.
            if (!Guards.ClampCalls.IsClamp(invocation)
                && arguments is [var leftArgument, var rightArgument]
                && (flow.Classify(leftArgument).IsLiteral != flow.Classify(rightArgument).IsLiteral
                    || Literals.DotNetValuesIn(leftArgument).Any() || Literals.DotNetValuesIn(rightArgument).Any()))
            {
                // A literal side is the bound; a side written by a .NET name is the bound only when the other is no literal.
                var firstIsLiteral = flow.Classify(leftArgument).IsLiteral
                    || (!flow.Classify(rightArgument).IsLiteral && Literals.DotNetValuesIn(leftArgument).Any());
                NoteDotNetNamed(leftArgument);
                NoteDotNetNamed(rightArgument);
                bounds.Add(firstIsLiteral ? leftArgument : rightArgument);
                return firstIsLiteral ? rightArgument : leftArgument;
            }

            return null;
        }

        private void BoundOfGuard(GuardSite guard, Provenance bound, Provenance narrowedFrom, string position)
        {
            if (bound.DefaultOf is { } parameter)
            {
                _store.ParameterDefaults.Add(new ParameterDefaultSite(parameter, position));
            }
            else if (bound.IsLiteral && bound.Origin is { } origin)
            {
                if (!Literals.IsZero(origin))
                {
                    _store.LiteralBounds.Add(new LiteralBoundSite(
                        origin.Syntax.GetLocation(),
                        Literals.TextOf(origin),
                        position,
                        bound.PendingFields,
                        narrowedFrom,
                        guard.Location,
                        WrittenProperty: null,
                        Origin: origin));
                }
            }
            else
            {
                AddReached(bound);
            }
        }

        // A value is a quantity when it is a Count, Length or LongLength, an index or loop counter, an elapsed time or a TimeSpan (20.2, B5).
        internal static bool IsQuantity(IOperation value, IOperation guardOperation)
        {
            var operation = ValidityTests.StripConversions(value);
            if (operation?.SemanticModel?.Compilation is not { } compilation)
            {
                return false;
            }

            bool IsTimeSpan(ITypeSymbol? type) => type is not null && IdentityUse.IsMetadataType(type, compilation, "System.TimeSpan");
            switch (operation)
            {
                case IIncrementOrDecrementOperation increment:
                    return IsQuantity(increment.Target, guardOperation);
                case ICompoundAssignmentOperation compound:
                    return IsQuantity(compound.Target, guardOperation);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Multiply or BinaryOperatorKind.Divide } arithmetic:
                    return IsQuantity(arithmetic.LeftOperand, guardOperation) || IsQuantity(arithmetic.RightOperand, guardOperation);
                case IPropertyReferenceOperation property:
                    return IdentityUse.PropertyFact(property.Property, property.Instance?.Type, compilation) is not null
                        || IsStopwatchElapsed(property.Property, compilation)
                        || IsTimeSpan(property.Type);
                case IInvocationOperation { TargetMethod: { Name: "Count" or "LongCount", ContainingType: { } countOwner } }
                    when IdentityUse.IsMetadataType(countOwner, compilation, "System.Linq.Enumerable", "System.Linq.Queryable"):
                    return true;
                case ISizeOfOperation:
                    return true;
                case ILocalReferenceOperation local:
                    return IsTimeSpan(local.Type) || IsLoopCounter(local.Local, guardOperation);
                default:
                    return IsTimeSpan(operation.Type);
            }
        }

        // A zero count or timeout is a chosen limit (Take(0), a retry count of 0, a timeout of 0); a zero where indexes start (Skip(0), SetLength(0), a range, Parallel.For) is not.
        private static bool ZeroMakesAChoice(string position) =>
            position is "extern argument" or "Take" or "TakeLast" or "Chunk" or "retry count" or "retry loop" or "CancelAfter" or "WaitForExit" or "Task.Delay" or "Task.Delay in WhenAny" or "timeout"
            || position.StartsWith("new ", StringComparison.Ordinal)
            || position.StartsWith("Timer ", StringComparison.Ordinal);

        // Stopwatch.ElapsedMilliseconds and its siblings, by the owner type.
        internal static bool IsStopwatchElapsed(IPropertySymbol property, Compilation compilation) =>
            property.Name is "Elapsed" or "ElapsedMilliseconds" or "ElapsedTicks"
            && IdentityUse.IsMetadataType(property.ContainingType, compilation, "System.Diagnostics.Stopwatch");

        /// <summary>
        /// A literal zero compared with <paramref name="value"/>. A zero in an ordering is a bound where indexes start and is exempt; in an
        /// equality it is exempt when the value is proven a quantity, a finding when it is proven not one (an enum, or a field or local
        /// only ever compared with constants), and otherwise an Info (not proven either way).
        /// </summary>
        private (bool Exempt, bool Unproven) ZeroBound(IOperation value, IOperation origin, bool isEquality, IOperation guardOperation)
        {
            if (!Literals.IsZero(origin))
            {
                return (false, false);
            }

            if (!isEquality)
            {
                NoteIndexStart(value, origin);
                return (true, false);
            }

            if (!IsBareIntegerLiteralOrigin(origin))
            {
                return (true, false);
            }

            return ClassifyZeroValue(value, guardOperation, _state.Compilation);
        }

        /// <summary>
        /// The one classifier of a value that a literal zero is compared with or stands in for (<c>value == 0</c>, <c>value ?? 0</c>): exempt when the
        /// value is a proven quantity, a finding when it is proven not one, an Info when neither is proven.
        /// </summary>
        internal static (bool Exempt, bool Unproven) ClassifyZeroValue(IOperation value, IOperation guardOperation, Compilation compilation)
        {
            if (IsQuantity(value, guardOperation) || IsBitTest(value) || IsConfiguredLimit(value, compilation) || IsUsedInArithmetic(value, guardOperation))
            {
                return (true, false);
            }

            return IsProvenNonQuantity(value, compilation) ? (false, false) : (false, true);
        }

        // (flags & mask) != 0, (x >> i) & 1 != 0: a bit test, not a choice.
        private static bool IsBitTest(IOperation value) =>
            ValidityTests.StripConversions(value) is IBinaryOperation { OperatorKind: BinaryOperatorKind.And or BinaryOperatorKind.Or or BinaryOperatorKind.ExclusiveOr or BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift };

        /// <summary>
        /// The zero of <c>value ?? 0</c>. A conditional access on a missing object whose member is a proven quantity by symbol
        /// (<c>items?.Length ?? 0</c>, <c>children?.Count ?? 0</c>) is the count of nothing: no limit. A parameter's own nullable value, or a copy of it
        /// by data flow (the parameter-root logic of UGG3103), is a parameter default of 0 written at the use: a finding. Any other value goes through
        /// the classifier of an equality with zero (<see cref="ClassifyZeroValue"/>): a nullable field or property is an Info.
        /// </summary>
        private (bool Exempt, bool Unproven) ZeroFallbackKind(ICoalesceOperation coalesce, IOperation root, ISymbol owner) =>
            ZeroFallbackKind(coalesce.Value, coalesce, root, owner, coalesce);

        // The same judgement for x.GetValueOrDefault() (valueOperand is x, node the call, no coalesce): the same trace test as the coalesce.
        private (bool Exempt, bool Unproven) ZeroFallbackKind(IOperation valueOperand, IOperation node, IOperation root, ISymbol owner, ICoalesceOperation? coalesce)
        {
            var value = ValidityTests.StripConversions(valueOperand);
            if (value is IConditionalAccessOperation access && ValidityTests.StripConversions(access.WhenNotNull) is { } member && IsQuantity(member, node))
            {
                return (true, false);
            }

            if (node.SemanticModel is { } model && new GuardWalker(model, owner, false, _state.Build.IsPackable).WithBody(root).OperandRootIsParameter(valueOperand))
            {
                // Unless Class 3 finds this fallback recorded (a trace that throws, logs, counts or gives a reason): then it is no silent default.
                var columns = coalesce is not null
                    ? SiteColumnRules.OfCoalesce(model.Compilation, coalesce, ValidityTests.StripConversions(coalesce.WhenNull) ?? coalesce.WhenNull, (owner as IMethodSymbol)?.ReturnType, _state.Build.IsPackable)
                    : SiteColumnRules.OfNullableFallback(model.Compilation, node, valueOperand, node, ConstantFold.Folded.OfConstant(node.Type, new Optional<object?>(0)), (owner as IMethodSymbol)?.ReturnType, _state.Build.IsPackable);
                return TraceRule.IsTrace(columns.Trace) ? (true, false) : (false, false);
            }

            var inner = value is IConditionalAccessOperation conditional ? ValidityTests.StripConversions(conditional.WhenNotNull) : value;
            return inner is null ? (false, true) : ClassifyZeroValue(inner, node, _state.Compilation);
        }

        // A zero written as a named constant or enum member names a kind or a state: it is not a bare literal.
        private static bool IsNamedZero(IOperation origin) =>
            Literals.IsZero(origin) && ValidityTests.StripConversions(origin) is IFieldReferenceOperation;

        // A property of a configuration type is a limit, and a limit is a quantity.
        private static bool IsConfiguredLimit(IOperation value, Compilation compilation) =>
            ValidityTests.StripConversions(value) is IPropertyReferenceOperation property
            && ConfigurationTypes.IsMemberOf(property.Property, ConfigurationTypes.Of(compilation));

        private static ISymbol? LocalOrParameterSymbolOf(IOperation value) =>
            ValidityTests.StripConversions(value) switch
            {
                IParameterReferenceOperation parameter => parameter.Parameter,
                ILocalReferenceOperation local => local.Local,
                _ => null,
            };

        // A parameter or local that is added to, subtracted from, scaled or stepped in its method is a quantity: n == 0 as the base case of Down(n - 1).
        private static bool IsUsedInArithmetic(IOperation value, IOperation guardOperation)
        {
            if (LocalOrParameterSymbolOf(value) is not { } symbol)
            {
                return false;
            }

            var root = guardOperation;
            while (root.Parent is not null)
            {
                root = root.Parent;
            }

            bool IsSymbol(IOperation? operation) =>
                ValidityTests.StripConversions(operation) is { } stripped
                && (stripped is IParameterReferenceOperation { Parameter: var p } && SymbolEqualityComparer.Default.Equals(p, symbol)
                    || stripped is ILocalReferenceOperation { Local: var l } && SymbolEqualityComparer.Default.Equals(l, symbol));
            return root.DescendantsAndSelf().Any(node => node switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Multiply or BinaryOperatorKind.Divide } arithmetic =>
                    IsSymbol(arithmetic.LeftOperand) || IsSymbol(arithmetic.RightOperand),
                IIncrementOrDecrementOperation step => IsSymbol(step.Target),
                ICompoundAssignmentOperation compound => IsSymbol(compound.Target),
                _ => false,
            });
        }

        private bool ZeroExemptOrNote(IOperation value, IOperation origin, bool isEquality, IOperation guardOperation, ref bool unproven)
        {
            var (exempt, zeroUnproven) = ZeroBound(value, origin, isEquality, guardOperation);
            unproven = zeroUnproven;
            return exempt;
        }

        private static bool IsProvenNonQuantity(IOperation value, Compilation compilation) =>
            ValidityTests.StripConversions(value) switch
            {
                { Type.TypeKind: TypeKind.Enum } => true,
                IFieldReferenceOperation field => IdentityUse.For(compilation).IsOnlyComparedWithConstants(field.Field),
                ILocalReferenceOperation local => IdentityUse.For(compilation).IsOnlyComparedWithConstants(local.Local),
                _ => false,
            };

        private static bool IsLoopCounter(ILocalSymbol local, IOperation guardOperation)
        {
            for (var current = guardOperation.Parent; current is not null; current = current.Parent)
            {
                if (current is ILoopOperation loop)
                {
                    foreach (var operation in loop.DescendantsAndSelf())
                    {
                        var target = operation switch
                        {
                            IIncrementOrDecrementOperation increment => increment.Target,
                            ICompoundAssignmentOperation compound => compound.Target,
                            _ => null,
                        };
                        if (ValidityTests.StripConversions(target) is ILocalReferenceOperation reference && SymbolEqualityComparer.Default.Equals(reference.Local, local))
                        {
                            return true;
                        }
                    }

                    if (loop.Locals.Contains(local, SymbolEqualityComparer.Default))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // Splits a comparison into the value and the bound: the literal side is the bound, else the side read from a property.
        private bool TrySplit(
            (IOperation Left, IOperation Right) comparison,
            ValueFlow flow,
            out IOperation value,
            out Provenance valueProvenance,
            out Provenance bound)
        {
            NoteDotNetNamed(comparison.Left);
            NoteDotNetNamed(comparison.Right);
            var left = flow.Classify(comparison.Left);
            var right = flow.Classify(comparison.Right);
            value = comparison.Left;
            valueProvenance = left;
            bound = right;
            if (right.IsLiteral && !left.IsLiteral)
            {
                return true;
            }

            if (left.IsLiteral && !right.IsLiteral)
            {
                (value, valueProvenance, bound) = (comparison.Right, right, left);
                return true;
            }

            if (right.IsFromProperty && !left.IsFromProperty && !left.IsLiteral)
            {
                return true;
            }

            if (left.IsFromProperty && !right.IsFromProperty && !right.IsLiteral)
            {
                (value, valueProvenance, bound) = (comparison.Right, right, left);
                return true;
            }

            return false;
        }

        private void Compare(GuardSite guard, ImmutableArray<IOperation> memberBlocks, ValueFlow flow, ISymbol owner, bool isSkip)
        {
            var position = isSkip ? "skip" : "reject";
            var containingType = owner.ContainingType?.OriginalDefinition;
            foreach (var part in guard.FireConditionParts.SelectMany(Flatten))
            {
                foreach (var (left, right, isEquality) in ComparisonsWithOperator(part))
                {
                    CompareSinglePart(guard, left, right, isEquality, position, containingType, memberBlocks, flow);
                }
            }
        }

        private void CompareSinglePart(
            GuardSite guard,
            IOperation left,
            IOperation right,
            bool isEquality,
            string position,
            INamedTypeSymbol? containingType,
            ImmutableArray<IOperation> memberBlocks,
            ValueFlow flow)
        {
            if (TrySplit((left, right), flow, out var value, out var valueProvenance, out var bound))
            {
                var quantity = IsQuantity(value, guard.Operation);
                if (bound is { IsLiteral: true, Origin: { } origin })
                {
                    if (!isEquality && IsOffsetOfMeasuredValue(value) && TryExtractCompositeLiteralBound(value, flow, out var offset))
                    {
                        AddCompositeBound(offset, position, guard.Location);
                    }

                    var (zeroExempt, zeroUnproven) = ZeroBound(value, origin, isEquality, guard.Operation);
                    if (zeroExempt)
                    {
                        return;
                    }

                    var boundOp = ReferenceEquals(value, left) ? right : left;
                    var isDirectLimit = quantity
                        || Literals.IsCountListPattern(origin)
                        || (!isEquality && IsRefusalBoundType(value, boundOp, isEquality: false))
                        || (isEquality && IsBareIntegerLiteralOrigin(origin));
                    if (isDirectLimit)
                    {
                        if (!MatchesDeclaredInRangeContract(value, origin)
                            && !DefinedByDotNet(DotNetMeaning.IsDefinedComparison(value, origin, flow, memberBlocks, _state.Compilation, out var comparedParam, out var comparedLit), origin))
                        {
                            _store.LiteralBounds.Add(new LiteralBoundSite(
                                origin.Syntax.GetLocation(),
                                Literals.TextOf(origin),
                                position,
                                bound.PendingFields,
                                valueProvenance,
                                guard.Location,
                                WrittenProperty: null,
                                ContainingType: containingType,
                                Origin: origin,
                                ComparedParameter: comparedParam,
                                LiteralValue: comparedLit,
                                IsUnprovenChoice: zeroUnproven));
                        }

                        return;
                    }

                    if (valueProvenance.IsFromProperty)
                    {
                        _store.Narrowings.Add(new NarrowingSite(origin.Syntax.GetLocation(), Literals.TextOf(origin), position, bound.PendingFields, valueProvenance, origin));
                    }

                    return;
                }

                if (quantity && bound.IsFromProperty)
                {
                    AddReached(bound);
                }
            }

            if (!isEquality
                && (TryExtractCompositeLiteralBound(left, flow, out var composite) || TryExtractCompositeLiteralBound(right, flow, out composite))
                && composite.Origin is { } compOrigin)
            {
                _store.LiteralBounds.Add(new LiteralBoundSite(compOrigin.Syntax.GetLocation(), Literals.TextOf(compOrigin), position, composite.PendingFields, Provenance.Unknown, guard.Location, WrittenProperty: null, Origin: compOrigin));
            }
        }

        // A replace of a value from a property: reported at the replacement literal, or else at the compared literal.
        private void Replace(GuardSite guard, ImmutableArray<IOperation> memberBlocks, ValueFlow flow)
        {
            var replacement = ReplacementLiteral(guard, flow);
            var computedBranch = string.Equals(guard.Columns.Value, "computed", StringComparison.Ordinal);
            foreach (var part in guard.FireConditionParts.SelectMany(Flatten))
            {
                foreach (var (left, right, isEquality) in ComparisonsWithOperator(part))
                {
                    if (!TrySplit((left, right), flow, out var value, out var valueProvenance, out var bound))
                    {
                        continue;
                    }

                    var isIfClamp = SameNumericConstant(replacement?.Origin, bound.Origin);
                    var isQuantityBound = IsQuantity(value, guard.Operation);
                    var isOrderingOrBareIdentity = !isEquality || (bound.Origin is { } eqSite && IsBareIntegerLiteralOrigin(eqSite));
                    IParameterSymbol? comparedParam = null;
                    long? comparedLit = null;
                    var zeroUnprovenBound = false;
                    var reportsDirectBound = (isIfClamp || isQuantityBound || isOrderingOrBareIdentity)
                        && bound.IsLiteral
                        && bound.Origin is { } boundSite
                        && !ZeroExemptOrNote(value, boundSite, isEquality, guard.Operation, ref zeroUnprovenBound)
                        && (IsNumericOrTimeSpan(boundSite.Type) || Literals.IsCountListPattern(boundSite))
                        && !MatchesDeclaredInRangeContract(value, boundSite)
                        && !DefinedByDotNet(DotNetMeaning.IsDefinedComparison(value, boundSite, flow, memberBlocks, _state.Compilation, out comparedParam, out comparedLit), boundSite);
                    if (reportsDirectBound && bound.Origin is { } directOrigin)
                    {
                        _store.LiteralBounds.Add(new LiteralBoundSite(
                            directOrigin.Syntax.GetLocation(),
                            Literals.TextOf(directOrigin),
                            (isIfClamp || isQuantityBound) ? "replace" : (computedBranch ? "comparison" : "replace"),
                            bound.PendingFields,
                            valueProvenance,
                            guard.Location,
                            WrittenProperty: null,
                            Origin: directOrigin,
                            ComparedParameter: comparedParam,
                            LiteralValue: comparedLit,
                            IsUnprovenChoice: zeroUnprovenBound));
                    }

                    if (!valueProvenance.IsFromProperty)
                    {
                        continue;
                    }

                    var literal = replacement is { Origin: not null } && !Literals.IsZero(replacement.Origin)
                        ? replacement
                        : bound.IsLiteral && bound.Origin is { } compared && !Literals.IsZero(compared) ? bound : null;
                    if (literal?.Origin is { } site)
                    {
                        _store.Narrowings.Add(new NarrowingSite(site.Syntax.GetLocation(), Literals.TextOf(site), "replace", literal.PendingFields, valueProvenance, site));
                        return;
                    }
                }
            }
        }

        // Both values come from IOperation.ConstantValue, an untyped object; this is where they are read and compared.
        [GuardBoundary]
        private static bool SameNumericConstant(IOperation? first, IOperation? second) =>
            first is { ConstantValue.HasValue: true }
            && second is { ConstantValue.HasValue: true }
            && TryToDouble(first.ConstantValue.Value, out var a)
            && TryToDouble(second.ConstantValue.Value, out var b)
            && a.Equals(b);

        private static Provenance? ReplacementLiteral(GuardSite guard, ValueFlow flow)
        {
            if (guard.Operation is not IConditionalOperation conditional)
            {
                return null;
            }

            var branch = guard.FiresWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
            var last = branch is IBlockOperation block ? block.Operations.LastOrDefault() : branch;
            var value = last switch
            {
                IExpressionStatementOperation { Operation: ISimpleAssignmentOperation assignment } => assignment.Value,
                IReturnOperation returned => returned.ReturnedValue,
                _ => null,
            };
            var provenance = flow.Classify(value);
            return provenance.IsLiteral && value is not null && IsNumberLike(value) ? provenance : null;
        }

        private void Refusal(GuardSite guard, ImmutableArray<IOperation> memberBlocks, ValueFlow flow, ISymbol owner) =>
            RefusalParts(guard.FireConditionParts, guard.Location, memberBlocks, flow, owner);

        private void RefusalParts(IEnumerable<IOperation> conditionParts, Location guardLocation, ImmutableArray<IOperation> memberBlocks, ValueFlow flow, ISymbol owner)
        {
            var containingType = owner.ContainingType?.OriginalDefinition;
            foreach (var part in conditionParts.SelectMany(Flatten))
            {
                foreach (var (left, right, isEquality) in ComparisonsWithOperator(part))
                {
                    if (TrySplit((left, right), flow, out var value, out var valueProvenance, out var bound)
                        && IsRefusalBoundType(value, ReferenceEquals(value, left) ? right : left, isEquality))
                    {
                        RecordRefusalBound(value, valueProvenance, bound, ReferenceEquals(value, left) ? right : left, isEquality, memberBlocks, flow, guardLocation, containingType);
                    }
                    else if (!isEquality
                        && (TryExtractCompositeLiteralBound(left, flow, out var compBound) || TryExtractCompositeLiteralBound(right, flow, out compBound))
                        && compBound.Origin is { } compOrigin)
                    {
                        _store.LiteralBounds.Add(new LiteralBoundSite(compOrigin.Syntax.GetLocation(), Literals.TextOf(compOrigin), "refusal", compBound.PendingFields, Provenance.Unknown, guardLocation, WrittenProperty: null, IsRefusal: true, ContainingType: containingType, Origin: compOrigin));
                    }
                    else
                    {
                        NoteRefusalParameterDefault(left, right, isEquality, flow);
                    }
                }
            }
        }

        // TrySplit returns false when both sides are from properties or parameters (for example a.Length > max),
        // which would otherwise skip a named-source parameter default that CollectParameter leaves to its bound uses.
        private void NoteRefusalParameterDefault(IOperation left, IOperation right, bool isEquality, ValueFlow flow)
        {
            if (!IsRefusalBoundType(left, right, isEquality))
            {
                return;
            }

            var leftProvenance = flow.Classify(left);
            var rightProvenance = flow.Classify(right);
            IParameterSymbol? parameter = null;
            if (rightProvenance.DefaultOf is { } rightDefault && leftProvenance.DefaultOf is null && !leftProvenance.IsLiteral)
            {
                parameter = rightDefault.OriginalDefinition;
            }
            else if (leftProvenance.DefaultOf is { } leftDefault && rightProvenance.DefaultOf is null && !rightProvenance.IsLiteral)
            {
                parameter = leftDefault.OriginalDefinition;
            }

            if (parameter is not null && HasNamedParameterDefault(parameter))
            {
                _store.ParameterDefaults.Add(new ParameterDefaultSite(parameter, "refusal"));
            }
        }

        private bool HasNamedParameterDefault(IParameterSymbol parameter) =>
            IsNumericOrTimeSpan(UnwrapNullableType(parameter.Type))
            && parameter.DeclarationsIn(_state.Compilation).FirstOrDefault()?.GetSyntax() is ParameterSyntax { Default.Value: { } value }
            && _state.IsAnalyzed(value.SyntaxTree)
            && _state.GetSemanticModel(value.SyntaxTree).GetOperation(value) is { } defaultOp
            && !ConstantReads.IsNull(defaultOp)
            && !IsDefaultNotZeroNumber(defaultOp)
            && !IsNamedZero(defaultOp)
            && !IsLiteralInitializer(defaultOp, dotNetNamedClears: !ConfigurationTypes.IsMemberOf(parameter.ContainingSymbol, ConfigurationTypes.Of(_state.Compilation)));

        private void RecordRefusalBound(
            IOperation valueOperation,
            Provenance valueProvenance,
            Provenance bound,
            IOperation boundOperation,
            bool isEquality,
            ImmutableArray<IOperation> memberBlocks,
            ValueFlow flow,
            Location guardLocation,
            INamedTypeSymbol? containingType)
        {
            if (!bound.Parameters.IsEmpty)
            {
                _store.ParameterBounds.Add(new ParameterBoundSite(bound, "refusal", boundOperation.Syntax.GetLocation()));
            }

            if (bound.DefaultOf is { } parameter)
            {
                _store.ParameterDefaults.Add(new ParameterDefaultSite(parameter, "refusal"));
                AddReached(bound);
            }
            else if (bound.IsLiteral && bound.Origin is { } origin)
            {
                if (!isEquality)
                {
                    NoteIndexStart(valueOperation, origin);
                }

                if (Literals.IsZero(origin)
                    || MatchesDeclaredInRangeContract(valueOperation, origin)
                    || DefinedByDotNet(DotNetMeaning.IsDefinedComparison(valueOperation, origin, flow, memberBlocks, _state.Compilation, out var comparedParameter, out var comparedLiteral), origin))
                {
                    return;
                }

                _store.LiteralBounds.Add(new LiteralBoundSite(
                    origin.Syntax.GetLocation(),
                    Literals.TextOf(origin),
                    "refusal",
                    bound.PendingFields,
                    valueProvenance,
                    guardLocation,
                    WrittenProperty: null,
                    IsRefusal: true,
                    ContainingType: containingType,
                    Origin: origin,
                    ComparedParameter: comparedParameter,
                    LiteralValue: comparedLiteral));
            }
            else
            {
                AddReached(bound);
                if (!isEquality
                    && (TryExtractCompositeLiteralBound(boundOperation, flow, out var subBound)
                        || TryExtractCompositeLiteralBound(valueOperation, flow, out subBound))
                    && subBound.Origin is { } subOrigin)
                {
                    _store.LiteralBounds.Add(new LiteralBoundSite(subOrigin.Syntax.GetLocation(), Literals.TextOf(subOrigin), "refusal", subBound.PendingFields, valueProvenance, guardLocation, WrittenProperty: null, IsRefusal: true, ContainingType: containingType, Origin: subOrigin));
                }
            }
        }

        private static bool MatchesDeclaredInRangeContract(IOperation valueOperation, IOperation literalOrigin)
        {
            var symbol = ValidityTests.StripConversions(valueOperation) switch
            {
                IParameterReferenceOperation parameter => (ISymbol)parameter.Parameter,
                IFieldReferenceOperation field => field.Field,
                IPropertyReferenceOperation { Property.IsIndexer: false } property => property.Property,
                _ => null,
            };
            if (Contract.Of(symbol) is not { HasRange: true } contract || !literalOrigin.ConstantValue.HasValue)
            {
                return false;
            }

            if (!TryToDouble(literalOrigin.ConstantValue.Value, out var boundValue))
            {
                return false;
            }

            return (contract.Minimum is { } min && boundValue.Equals(min))
                || (contract.Maximum is { } max && boundValue.Equals(max));
        }

        // The value comes from IOperation.ConstantValue, an untyped object; this is where its numeric type is read.
        [GuardBoundary]
        private static bool TryToDouble(object? value, out double result)
        {
            switch (value)
            {
                case sbyte v: result = v; return true;
                case byte v: result = v; return true;
                case short v: result = v; return true;
                case ushort v: result = v; return true;
                case int v: result = v; return true;
                case uint v: result = v; return true;
                case long v: result = v; return true;
                case ulong v: result = v; return true;
                case float v: result = v; return true;
                case double v: result = v; return true;
                default: result = 0; return false;
            }
        }

        private static bool IsRefusalBoundType(IOperation value, IOperation boundOperation, bool isEquality)
        {
            var valueType = ValidityTests.StripConversions(value)?.Type ?? value.Type;
            var boundType = ValidityTests.StripConversions(boundOperation)?.Type ?? boundOperation.Type;
            if (isEquality && (valueType?.SpecialType == SpecialType.System_Char || boundType?.SpecialType == SpecialType.System_Char))
            {
                return false;
            }

            if (IsNumericOrTimeSpan(valueType) || IsNumericOrTimeSpan(boundType))
            {
                return true;
            }

            return !isEquality
                && (valueType?.TypeKind == TypeKind.Enum
                    || boundType?.TypeKind == TypeKind.Enum
                    || valueType?.SpecialType == SpecialType.System_Char
                    || boundType?.SpecialType == SpecialType.System_Char);
        }

        private static bool IsNumericOrTimeSpan(ITypeSymbol? type) =>
            type is not null
            && (ValidityTests.IsNumeric(type) || UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(type, "System.TimeSpan"));

        private static ITypeSymbol? UnwrapNullableType(ITypeSymbol? type) =>
            type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, TypeArguments.IsEmpty: false } nullable
                ? nullable.TypeArguments[0]
                : type;

        private bool IsBareIntegerLiteralOrigin(IOperation origin)
        {
            var stripped = ValidityTests.StripConversions(origin);
            if (stripped is IUnaryOperation { OperatorKind: UnaryOperatorKind.Minus or UnaryOperatorKind.Plus } unary)
            {
                stripped = ValidityTests.StripConversions(unary.Operand);
            }

            return stripped is not null
                && ((stripped is ILiteralOperation && IsIntegerType(stripped.Type))
                    || Literals.IsCountListPattern(stripped)
                    || (IsIntegerType(stripped.Type) && IsSizeDisguise(stripped, _state.Compilation)));
        }

        private static bool IsSizeDisguise(IOperation operation, Compilation compilation, HashSet<ISymbol>? visited = null)
        {
            var stripped = ValidityTests.StripConversions(operation);
            if (stripped is null)
            {
                return false;
            }

            if (SizeofBound.IsSize(stripped))
            {
                return true;
            }

            if (stripped is IFieldReferenceOperation { Field: { IsConst: true } field }
                && field.OriginalDefinition.DeclarationsIn(compilation).FirstOrDefault()?.GetSyntax() is VariableDeclaratorSyntax { Initializer.Value: { } initValue })
            {
                visited ??= new HashSet<ISymbol>(SymbolEqualityComparer.Default);
                if (!visited.Add(field.OriginalDefinition))
                {
                    return false;
                }

                var initOp = CompilationModels.Of(compilation, initValue.SyntaxTree).GetOperation(initValue);
                return initOp is not null && initOp.DescendantsAndSelf().Any(node => IsSizeDisguise(node, compilation, visited));
            }

            return false;
        }

        internal static bool IsIntegerType(ITypeSymbol? type) =>
            type is not null
            && (type.SpecialType is SpecialType.System_SByte or SpecialType.System_Byte
                    or SpecialType.System_Int16 or SpecialType.System_UInt16
                    or SpecialType.System_Int32 or SpecialType.System_UInt32
                    or SpecialType.System_Int64 or SpecialType.System_UInt64
                    or SpecialType.System_IntPtr or SpecialType.System_UIntPtr
                || UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(type, "System.Int128", "System.UInt128"));

        private static bool IsDeclaredNullableBoolNotEqualsLiteral(IBinaryOperation binary, out IOperation literalSite)
        {
            literalSite = binary;
            if (binary.OperatorKind != BinaryOperatorKind.NotEquals)
            {
                return false;
            }

            foreach (var (candidate, other) in new[] { (binary.LeftOperand, binary.RightOperand), (binary.RightOperand, binary.LeftOperand) })
            {
                var strippedLiteral = ValidityTests.StripConversions(other);
                if (strippedLiteral is ILiteralOperation { Type.SpecialType: SpecialType.System_Boolean }
                    && IsDeclaredNullableBoolRead(candidate))
                {
                    literalSite = strippedLiteral;
                    return true;
                }
            }

            return false;
        }

        private static bool IsDeclaredNullableBoolRead(IOperation operation)
        {
            var current = operation;
            while (current is IParenthesizedOperation paren)
            {
                current = paren.Operand;
            }

            if (current is IConditionalAccessOperation conditionalAccess)
            {
                current = conditionalAccess.WhenNotNull;
            }

            ITypeSymbol? declaredType = current switch
            {
                IPropertyReferenceOperation prop => prop.Property.Type,
                IFieldReferenceOperation field => field.Field.Type,
                ILocalReferenceOperation local => local.Local.Type,
                IParameterReferenceOperation param => param.Parameter.Type,
                _ => null,
            };
            return declaredType is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, TypeArguments: [{ SpecialType: SpecialType.System_Boolean }] };
        }

        /// <summary>
        /// True for a <c>default</c> that is not the number 0. <c>= default</c> of a number is <c>= 0</c> (owner, 20 Dec) and gets its verdict;
        /// the <c>default</c> of any other type (a <c>TimeSpan</c> is <c>TimeSpan.Zero</c>, named) is not a number written in the code.
        /// </summary>
        internal static bool IsDefaultNotZeroNumber(IOperation defaultOp) =>
            ValidityTests.StripConversions(defaultOp) is IDefaultValueOperation { Type: { } type }
            && !(Literals.IsConstant(defaultOp) && IsNumberLike(defaultOp) && type.OriginalDefinition.SpecialType != SpecialType.System_Nullable_T);

        /// <summary>Records non-zero numeric or <c>TimeSpan</c> optional parameter defaults.</summary>
        public void CollectParameter(SyntaxNodeAnalysisContext context)
        {
            var syntax = (ParameterSyntax)context.Node;
            if (syntax.Default?.Value is null
                || !_state.IsAnalyzed(syntax.SyntaxTree)
                || context.SemanticModel.GetDeclaredSymbol(syntax, context.CancellationToken) is not IParameterSymbol parameter
                || !IsNumericOrTimeSpan(UnwrapNullableType(parameter.Type))
                || context.SemanticModel.GetOperation(syntax.Default.Value, context.CancellationToken) is not { } defaultOp
                || ConstantReads.IsNull(defaultOp)
                || IsDefaultNotZeroNumber(defaultOp)
                || IsNamedZero(defaultOp)
                || !IsLiteralInitializer(defaultOp, dotNetNamedClears: !ConfigurationTypes.IsMemberOf(parameter.ContainingSymbol, ConfigurationTypes.Of(_state.Compilation))))
            {
                return;
            }

            _store.ParameterDefaults.Add(new ParameterDefaultSite(parameter.OriginalDefinition, "default"));
        }

        /// <summary>Records <c>static readonly</c> fields initialized from a literal (spec 20.4), from a field declaration.</summary>
        public void CollectField(SyntaxNodeAnalysisContext context)
        {
            var declaration = (FieldDeclarationSyntax)context.Node;
            if (!_state.IsAnalyzed(declaration.SyntaxTree))
            {
                return;
            }

            foreach (var variable in declaration.Declaration.Variables)
            {
                if (variable.Initializer is { } constInitializer
                    && context.SemanticModel.GetDeclaredSymbol(variable, context.CancellationToken) is IFieldSymbol { IsConst: true } constant
                    && Literals.IsQuantityType(constant.Type)
                    && context.SemanticModel.GetOperation(constInitializer.Value, context.CancellationToken) is { } constOperation
                    && !Literals.IsZero(constOperation)
                    && ContainsLiteralOrBareSize(constOperation)
                    && IsLiteralInitializer(constOperation))
                {
                    var constText = ConstantReads.DisplayOfOperationConstant(constOperation) ?? constInitializer.Value.ToString();
                    _store.DeclaredConstants.Add(new DeclaredConstantSite(constant.OriginalDefinition, FieldDeclarationLocation(variable), constText, constOperation));
                }

                if (variable.Initializer is { } tableInitializer
                    && context.SemanticModel.GetDeclaredSymbol(variable, context.CancellationToken) is IFieldSymbol { IsStatic: true, IsReadOnly: true, IsConst: false } table)
                {
                    RecordLiteralTable(table, FieldDeclarationLocation(variable), tableInitializer.Value, context.SemanticModel, context.CancellationToken);
                }

                if (variable.Initializer is { } initializer
                    && context.SemanticModel.GetDeclaredSymbol(variable, context.CancellationToken) is IFieldSymbol field
                    && Literals.IsStaticReadonly(field)
                    && context.SemanticModel.GetOperation(initializer.Value, context.CancellationToken) is { } operation
                    && IsLiteralInitializer(operation))
                {
                    var display = ConstantReads.DisplayOfOperationConstant(operation) ?? initializer.Value.ToString();
                    _store.LiteralFields.TryAdd(field.OriginalDefinition, display);
                }
            }
        }

        /// <summary>Records a get-only <c>static</c> auto-property initialized from a table of literals, and literal property initializers.</summary>
        public void CollectProperty(SyntaxNodeAnalysisContext context)
        {
            var declaration = (PropertyDeclarationSyntax)context.Node;
            if (!_state.IsAnalyzed(declaration.SyntaxTree)
                || context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) is not IPropertySymbol property)
            {
                return;
            }

            if (declaration.Initializer is { } initializer)
            {
                var spanAt = Location.Create(declaration.SyntaxTree, Microsoft.CodeAnalysis.Text.TextSpan.FromBounds(declaration.Identifier.SpanStart, initializer.Value.Span.End));
                if (property is { IsStatic: true, SetMethod: null })
                {
                    RecordLiteralTable(property, spanAt, initializer.Value, context.SemanticModel, context.CancellationToken);
                }

                if (IsNumericOrTimeSpan(UnwrapNullableType(property.Type))
                    && context.SemanticModel.GetOperation(initializer.Value, context.CancellationToken) is { } initOp
                    && !ConstantReads.IsNull(initOp)
                    && !IsDefaultNotZeroNumber(initOp)
                    && !Literals.IsZero(initOp)
                    && ContainsLiteralOrBareSize(initOp)
                    && IsLiteralInitializer(initOp))
                {
                    var text = ConstantReads.DisplayOfOperationConstant(initOp) ?? initializer.Value.ToString();
                    _store.PropertyInitializers.Add((property.OriginalDefinition, spanAt, text, initOp, IsStaticForwarding: false));
                }
            }
            else if (declaration.ExpressionBody is { Expression: { } arrowExpr }
                && property is { IsStatic: true, SetMethod: null }
                && IsNumericOrTimeSpan(property.Type)
                && context.SemanticModel.GetOperation(arrowExpr, context.CancellationToken) is { } arrowOp
                && ValidityTests.StripConversions(arrowOp) is IPropertyReferenceOperation { Property: { IsStatic: true, SetMethod: null } })
            {
                var spanAt = Location.Create(declaration.SyntaxTree, Microsoft.CodeAnalysis.Text.TextSpan.FromBounds(declaration.Identifier.SpanStart, arrowExpr.Span.End));
                _store.PropertyInitializers.Add((property.OriginalDefinition, spanAt, arrowExpr.ToString(), arrowOp, IsStaticForwarding: true));
            }
        }

        // A static readonly array/list/dictionary (or get-only static property) whose elements are all numeric literals is a table of tuning values: a site at its declaration.
        private void RecordLiteralTable(ISymbol symbol, Location at, ExpressionSyntax value, SemanticModel model, System.Threading.CancellationToken token)
        {
            var type = symbol is IFieldSymbol field ? field.Type : ((IPropertySymbol)symbol).Type;
            if (model.GetOperation(value, token) is not { } operation)
            {
                return;
            }

            if (TryGetSequenceTableElement(type) is { } seqElement && Literals.IsQuantityType(seqElement))
            {
                var unwrapped = ValidityTests.StripConversions(operation);
                if (unwrapped is IInvocationOperation { TargetMethod: { Name: "AsReadOnly" } asReadOnly, Arguments: [var wrappedArg] }
                    && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(asReadOnly.ContainingType, "System.Array"))
                {
                    unwrapped = ValidityTests.StripConversions(wrappedArg.Value);
                }

                var elements = unwrapped switch
                {
                    IArrayCreationOperation { Initializer: { } init } => init.ElementValues,
                    ICollectionExpressionOperation collection => collection.Elements,
                    _ => default,
                };
                if (!elements.IsDefaultOrEmpty
                    && elements.All(item => IsLiteralInitializer(item))
                    && (type is IArrayTypeSymbol || elements.Any(item => !Literals.IsZero(item))))
                {
                    _store.DeclaredConstants.Add(new DeclaredConstantSite(symbol.OriginalDefinition, at, value.ToString(), operation));
                }

                return;
            }

            RecordDictionaryLiteralTable(symbol, type, at, value, operation);
        }

        private static ITypeSymbol? TryGetSequenceTableElement(ITypeSymbol type)
        {
            if (type is IArrayTypeSymbol { ElementType: var arrayEl })
            {
                return arrayEl;
            }

            if (type is INamedTypeSymbol { TypeArguments.IsEmpty: false } namedSeq
                && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(
                    namedSeq,
                    "System.Collections.Generic.IReadOnlyList`1",
                    "System.Collections.Generic.IReadOnlyCollection`1",
                    "System.Collections.Generic.IList`1",
                    "System.Collections.Generic.ICollection`1",
                    "System.Collections.Generic.IEnumerable`1",
                    "System.Collections.ObjectModel.ReadOnlyCollection`1"))
            {
                return namedSeq.TypeArguments[0];
            }

            return null;
        }

        private void RecordDictionaryLiteralTable(ISymbol symbol, ITypeSymbol type, Location at, ExpressionSyntax value, IOperation operation)
        {
            if (type is not INamedTypeSymbol { TypeArguments.IsEmpty: false } dictType
                || !UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(
                    dictType,
                    "System.Collections.Generic.Dictionary`2",
                    "System.Collections.Generic.IReadOnlyDictionary`2",
                    "System.Collections.Generic.IDictionary`2")
                || !Literals.IsQuantityType(dictType.TypeArguments.Last())
                || ValidityTests.StripConversions(operation) is not IObjectCreationOperation { Initializer.Initializers: { Length: > 0 } inits })
            {
                return;
            }

            var hasNonZero = false;
            foreach (var init in inits)
            {
                var mapped = init switch
                {
                    ISimpleAssignmentOperation assign => assign.Value,
                    IInvocationOperation { TargetMethod.Name: "Add", Arguments: { Length: > 0 } args } => args[args.Length - 1].Value,
                    _ => null,
                };
                if (mapped is null || !IsLiteralInitializer(mapped))
                {
                    return;
                }

                hasNonZero |= !Literals.IsZero(mapped);
            }

            if (hasNonZero)
            {
                _store.DeclaredConstants.Add(new DeclaredConstantSite(symbol.OriginalDefinition, at, value.ToString(), operation));
            }
        }

        private static Location FieldDeclarationLocation(VariableDeclaratorSyntax variable)
        {
            var span = variable.GetLocation().GetLineSpan();
            return span.StartLinePosition.Line == span.EndLinePosition.Line
                ? variable.Identifier.GetLocation()
                : variable.GetLocation();
        }

        private static bool ContainsLiteralOrBareSize(IOperation operation) =>
            operation.DescendantsAndSelf().Any(node => node is ILiteralOperation)
            || (ValidityTests.StripConversions(operation) is { } stripped && SizeofBound.IsSize(stripped));

        private bool IsLiteralInitializer(IOperation operation, bool dotNetNamedClears = true)
        {
            var stripped = ValidityTests.StripConversions(operation);
            if (Literals.ContainsNamedSource(stripped, _state.Compilation, modelProvider: null, dotNetNamedClears))
            {
                return false;
            }

            switch (stripped)
            {
                case null:
                    return false;
                case IInvocationOperation invocation when Literals.IsTimeSpanFactory(invocation.TargetMethod):
                    return invocation.Arguments.All(argument => IsLiteralInitializer(argument.Value, dotNetNamedClears));
                case IObjectCreationOperation { Constructor: { } constructor } creation when Literals.IsTimeSpanConstructor(constructor):
                    return creation.Arguments.All(argument => IsLiteralInitializer(argument.Value));
                default:
                    return Literals.IsConstant(stripped);
            }
        }
    }
}
