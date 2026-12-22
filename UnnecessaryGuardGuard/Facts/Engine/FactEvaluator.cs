using System;
using System.Collections.Immutable;
using System.Linq;
using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>Computes what is known about the value of an expression in a given state.</summary>
    internal sealed class FactEvaluator
    {
        private static readonly Interval LengthRange = Interval.Range(0, int.MaxValue);

        private readonly FactContext _context;
        private FactAssumer? _assumer;

        /// <summary>Builds an evaluator for one method.</summary>
        public FactEvaluator(FactContext context) => _context = context;

        private FactAssumer Assumer => _assumer ?? throw new InvalidOperationException();

        /// <summary>The fact of an expression. Anything the engine does not model is Top of its type.</summary>
        public ValueFact Evaluate(FactState state, IOperation operation)
        {
            if (operation.ConstantValue.HasValue)
            {
                return FromConstant(operation.Type, operation.ConstantValue.Value);
            }

            return operation switch
            {
                ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation
                    or IArrayElementReferenceOperation or IFlowCaptureReferenceOperation => EvaluateReference(state, operation),
                IInstanceReferenceOperation => NotNullOf(operation.Type),
                IConversionOperation conversion => EvaluateConversion(state, conversion),
                IParenthesizedOperation parenthesized => Evaluate(state, parenthesized.Operand),
                IBinaryOperation binary => EvaluateBinary(state, binary),
                IUnaryOperation unary => EvaluateUnary(state, unary),
                IInvocationOperation invocation => EvaluateInvocation(state, invocation),
                IPropertyReferenceOperation property => EvaluateProperty(state, property),
                IObjectCreationOperation creation => EvaluateObjectCreation(creation),
                ICollectionExpressionOperation collection => EvaluateCollectionExpression(collection),
                IAnonymousObjectCreationOperation or IDelegateCreationOperation
                    or IInterpolatedStringOperation or ITypeOfOperation => NotNullOf(operation.Type),
                _ when operation.Syntax is Microsoft.CodeAnalysis.CSharp.Syntax.StackAllocArrayCreationExpressionSyntax
                    or Microsoft.CodeAnalysis.CSharp.Syntax.ImplicitStackAllocArrayCreationExpressionSyntax => EvaluateStackAlloc(state, operation),
                IArrayCreationOperation array => EvaluateArrayCreation(state, array),
                IConditionalOperation conditional => EvaluateConditional(state, conditional),
                ISwitchExpressionOperation switchExpression => EvaluateSwitchExpression(state, switchExpression),
                ISimpleAssignmentOperation assignment => ValueOfTarget(state, assignment.Target, operation.Type),
                ICompoundAssignmentOperation compound => ValueOfTarget(state, compound.Target, operation.Type),
                IIncrementOrDecrementOperation { IsPostfix: false } increment => ValueOfTarget(state, increment.Target, operation.Type),
                IIsPatternOperation => EvaluateBool(state, operation),
                _ => FactTypes.TopOfExpression(operation.Type),
            };
        }

        /// <summary>The fact of a boolean expression: 1 when it cannot be false, 0 when it cannot be true.</summary>
        public ValueFact EvaluateBool(FactState state, IOperation operation) => Assumer.TruthOf(state, operation);

        /// <summary>Connects the assumer, which evaluates the operands of comparisons.</summary>
        internal void Attach(FactAssumer assumer) => _assumer = assumer;

        /// <summary>Assumes a condition from inside a transfer step (such as a single-condition user throw helper).</summary>
        internal FactState AssumeInTransfer(FactState state, IOperation condition, bool truth) => Assumer.Assume(state, condition, truth);

        private static ValueFact EvaluateObjectCreation(IObjectCreationOperation creation)
        {
            ValueFact result = NotNullOf(creation.Type);
            bool emptyInit = creation.Initializer is null || creation.Initializer.Initializers.IsEmpty;
            if (emptyInit
                && WellKnown.IsLibraryType(creation.Type, "System.Collections.Generic.List`1")
                && (creation.Arguments.IsEmpty
                    || (creation.Arguments.Length == sizeof(byte) && creation.Arguments[0].Parameter?.Type.SpecialType == SpecialType.System_Int32)))
            {
                return result.WithLength(Interval.Point(0));
            }

            return result;
        }

        private static ValueFact EvaluateCollectionExpression(ICollectionExpressionOperation collection) =>
            collection.Elements.All(static el => el is not ISpreadOperation)
                ? NotNullOf(collection.Type).WithLength(Interval.Point(collection.Elements.Length))
                : NotNullOf(collection.Type);

        private ValueFact EvaluateStackAlloc(FactState state, IOperation alloc)
        {
            if (alloc.Syntax is Microsoft.CodeAnalysis.CSharp.Syntax.StackAllocArrayCreationExpressionSyntax { Type: Microsoft.CodeAnalysis.CSharp.Syntax.ArrayTypeSyntax { RankSpecifiers: var ranks } }
                && ranks.Count == sizeof(byte)
                && ranks[0].Sizes.Count == sizeof(byte))
            {
                SyntaxNode sizeSyntax = ranks[0].Sizes[0];
                IOperation? countOp = alloc.Descendants().FirstOrDefault(child => child.Syntax == sizeSyntax)
                    ?? (alloc.ChildOperations.Count == sizeof(byte) ? alloc.ChildOperations.First() : null);
                if (countOp is not null)
                {
                    return NotNullOf(alloc.Type).WithLength(Evaluate(state, countOp).Range.Meet(LengthRange));
                }
            }

            if (alloc.Syntax is Microsoft.CodeAnalysis.CSharp.Syntax.ImplicitStackAllocArrayCreationExpressionSyntax { Initializer.Expressions: var exprs })
            {
                return NotNullOf(alloc.Type).WithLength(Interval.Point(exprs.Count));
            }

            return NotNullOf(alloc.Type);
        }

        private static ValueFact NotNullOf(ITypeSymbol? type) => FactTypes.TopOfExpression(type).WithNullness(NullState.NotNull);

        /// <summary>The fact of a constant of the given type. The value comes from IOperation.ConstantValue, an untyped object, and this is where it is read.</summary>
        [GuardBoundary]
        internal static ValueFact FromConstant(ITypeSymbol? type, object? value)
        {
            ValueFact typed = FactTypes.TopOfExpression(type);
            switch (value)
            {
                case null:
                    return typed.WithNullness(NullState.Null);
                case string text:
                    return typed.WithNullness(NullState.NotNull).WithLength(Interval.Point(text.Length));
                case bool flag:
                    return Integer(typed, flag ? 1 : 0);
                case char character:
                    return Integer(typed, character);
                case float or double:
                    var number = System.Convert.ToDouble(value, CultureInfo.InvariantCulture);
                    return typed.WithNullness(NullState.NotNull).WithFloats(FloatClass.Of(number)).WithFloatRange(FloatInterval.Point(number));
                case sbyte or byte or short or ushort or int or uint or long:
                    return Integer(typed, System.Convert.ToInt64(value, CultureInfo.InvariantCulture));
                case ulong big:
                    return big <= long.MaxValue ? Integer(typed, (long)big) : typed.WithNullness(NullState.NotNull).WithRange(Interval.AtLeast(long.MaxValue));
                default:
                    return typed.WithNullness(NullState.NotNull);
            }
        }

        private static ValueFact Integer(ValueFact typed, long value) =>
            typed.WithNullness(NullState.NotNull).WithRange(Interval.Point(value)).WithSet(SmallSet.Of(value));

        private ValueFact EvaluateReference(FactState state, IOperation operation)
        {
            if (operation is IFieldReferenceOperation { Field: { IsStatic: true, IsReadOnly: true, Type: IArrayTypeSymbol } staticArrayField }
                && TryReadStaticArrayFieldLength(staticArrayField) is { } fixedLen)
            {
                return NotNullOf(operation.Type).WithLength(Interval.Point(fixedLen));
            }

            if (_context.TryGetKey(operation) is { } key)
            {
                return state.Get(key);
            }

            // A readonly field of another instance: what every constructor leaves in it.
            return operation is IFieldReferenceOperation { Field.IsReadOnly: true } field
                ? FactTypes.TopOfExpression(operation.Type).Meet(_context.SymbolFacts.FactOf(field.Field))
                : FactTypes.TopOfExpression(operation.Type);
        }

        private int? TryReadStaticArrayFieldLength(IFieldSymbol field)
        {
            if (_context.Compilation is not { } compilation)
            {
                return null;
            }

            foreach (SyntaxReference syntaxRef in field.DeclaringSyntaxReferences)
            {
                if (compilation.ContainsSyntaxTree(syntaxRef.SyntaxTree)
                    && syntaxRef.GetSyntax() is Microsoft.CodeAnalysis.CSharp.Syntax.VariableDeclaratorSyntax { Initializer.Value: { } initSyntax })
                {
                    IOperation? initOp = Guards.ValidityTests.StripConversions(compilation.GetSemanticModel(syntaxRef.SyntaxTree).GetOperation(initSyntax));
                    if (initOp is IArrayCreationOperation { Initializer: { } arrInit } && arrInit.ElementValues.Length > 0)
                    {
                        return arrInit.ElementValues.Length;
                    }

                    if (initOp is ICollectionExpressionOperation col && col.Elements.All(static e => e is not ISpreadOperation))
                    {
                        return col.Elements.Length;
                    }
                }
            }

            return null;
        }

        private ValueFact ValueOfTarget(FactState state, IOperation target, ITypeSymbol? type) =>
            _context.TryGetKey(target) is { } key ? state.Get(key) : FactTypes.TopOfExpression(type);

        private ValueFact EvaluateConversion(FactState state, IConversionOperation conversion)
        {
            ITypeSymbol? to = conversion.Type;
            ITypeSymbol? from = conversion.Operand.Type;
            if (to is null || from is null || conversion.IsTryCast)
            {
                return FactTypes.TopOfExpression(to);
            }

            if (IsImplicitSpanConversion(conversion))
            {
                ValueFact spanSource = Evaluate(state, conversion.Operand);
                return NotNullOf(to).WithLength(spanSource.Length);
            }

            if (conversion.Conversion.IsUserDefined || conversion.OperatorMethod is not null)
            {
                return FactTypes.TopOfExpression(to);
            }

            ValueFact source = Evaluate(state, conversion.Operand);
            ValueFact converted = FactTypes.FamilyOf(from) != FactFamily.Other && FactTypes.FamilyOf(to) != FactFamily.Other
                ? FactArithmetic.Convert(source, from, to, conversion.IsChecked)
                : FactTypes.TopOfExpression(to).WithLength(source.Length);
            return converted.WithNullness(ConvertedNullness(source, from, to, conversion.Conversion));
        }

        internal static bool IsImplicitSpanConversion(IConversionOperation conversion) =>
            !conversion.IsTryCast
            && conversion.OperatorMethod is { Name: "op_Implicit", ContainingType: { } owner }
            && WellKnown.IsLibraryType(owner, "System.Span`1", "System.ReadOnlySpan`1");

        private static NullState ConvertedNullness(ValueFact source, ITypeSymbol from, ITypeSymbol to, CommonConversion conversion)
        {
            if (FactTypes.IsNullableValue(to))
            {
                return FactTypes.IsNullableValue(from) ? source.Nullness : NullState.NotNull;
            }

            if (to.IsValueType)
            {
                return NullState.NotNull;
            }

            if (conversion.IsIdentity || conversion.IsReference)
            {
                return source.Nullness;
            }

            return from.IsValueType && !FactTypes.IsNullableValue(from) ? NullState.NotNull : NullState.Either;
        }

        private ValueFact EvaluateBinary(FactState state, IBinaryOperation binary)
        {
            if (binary.Type?.SpecialType == SpecialType.System_Boolean && IsLogical(binary.OperatorKind))
            {
                return EvaluateBool(state, binary);
            }

            if (binary.OperatorMethod is { } method && !FactCalls.IsOperationTable(method))
            {
                return FactTypes.TopOfExpression(binary.Type);
            }

            if (binary.OperatorKind == BinaryOperatorKind.Add && binary.Type?.SpecialType == SpecialType.System_String)
            {
                return NotNullOf(binary.Type);
            }

            if (binary.OperatorKind == BinaryOperatorKind.Divide
                && FactTypes.FamilyOf(binary.Type) == FactFamily.Float
                && IsPartitionConservationUnitRatio(state, binary))
            {
                double unitRatio = sizeof(byte);
                return NotNullOf(binary.Type).WithFloats(FloatClass.Of(unitRatio)).WithFloatRange(FloatInterval.Point(unitRatio));
            }

            ValueFact left = Evaluate(state, binary.LeftOperand);
            ValueFact right = Evaluate(state, binary.RightOperand);
            ValueFact result = FactArithmetic.Binary(binary.OperatorKind, left, right, binary.Type, binary.IsChecked);
            if (binary.OperatorKind == BinaryOperatorKind.Subtract && HalfRelation.DifferenceFloor(_context, this, state, binary) is { } floor)
            {
                return result.WithRange(result.Range.Meet(floor));
            }

            return binary.OperatorKind == BinaryOperatorKind.Add && HalfRelation.SumRange(_context, this, state, binary) is { } sumRange
                ? result.WithRange(result.Range.Meet(sumRange))
                : result;
        }

        private static bool IsLogical(BinaryOperatorKind kind) =>
            FactRelations.IsComparison(kind)
            || kind is BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr or BinaryOperatorKind.And or BinaryOperatorKind.Or;

        private ValueFact EvaluateUnary(FactState state, IUnaryOperation unary)
        {
            if (unary.OperatorMethod is { } method && !FactCalls.IsOperationTable(method))
            {
                return FactTypes.TopOfExpression(unary.Type);
            }

            switch (unary.OperatorKind)
            {
                case UnaryOperatorKind.Not when unary.Type?.SpecialType == SpecialType.System_Boolean:
                    return EvaluateBool(state, unary);
                case UnaryOperatorKind.Minus:
                    return FactArithmetic.Negate(Evaluate(state, unary.Operand), unary.Type, unary.IsChecked);
                case UnaryOperatorKind.Plus:
                    return Evaluate(state, unary.Operand);
                default:
                    return FactTypes.TopOfExpression(unary.Type);
            }
        }

        private ValueFact EvaluateInvocation(FactState state, IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (KeyUnionModel.MinimumLength(invocation, _context.Root, _context.SymbolFacts, _context.Compilation) is { } minimumLength)
            {
                return NotNullOf(invocation.Type).WithLength(Interval.AtLeast(minimumLength));
            }

            if (KeyUnionModel.CountPreservingSource(invocation, _context.Root, _context.Compilation) is { } preservedSource)
            {
                Interval sourceLength = Evaluate(state, preservedSource).Length;
                if (sourceLength.Lo.HasValue || sourceLength.Hi.HasValue)
                {
                    return NotNullOf(invocation.Type).WithLength(sourceLength);
                }
            }

            if (invocation.Type?.SpecialType == SpecialType.System_Boolean)
            {
                return EvaluateBool(state, invocation);
            }

            if (FactCalls.IsMathType(method.ContainingType))
            {
                return EvaluateMath(state, invocation);
            }

            if (FactCalls.Log2Width(invocation) is { } log2Width)
            {
                // System.Numerics.BitOperations.Log2: the index of the highest set bit, 0 for 0 (documented), so 0 to width - 1.
                return FactTypes.TopOfExpression(invocation.Type).WithRange(Interval.Range(0, log2Width - 1));
            }

            if (TryEvaluateSdkSpecialInvocation(state, invocation) is { } sdkResult)
            {
                return sdkResult;
            }

            ValueFact result = FactTypes.TopOfExpression(invocation.Type).Meet(_context.SymbolFacts.FactOf(method));
            if (invocation.Instance is IInstanceReferenceOperation
                && _context.CompilationFacts is { } compFacts
                && compFacts.InstanceFieldBasedReturnFact(method, state) is { } instReturned)
            {
                result = result.Meet(instReturned);
            }
            else if (TryEvaluatePrivateStaticCallWithNarrowedArgs(state, invocation) is { } staticReturned)
            {
                result = result.Meet(staticReturned);
            }

            return FactTypes.FamilyOf(invocation.Type) == FactFamily.Float && PropagatesNonFiniteArgument(state, invocation)
                ? result.WithFloats(result.Floats.Intersect(FloatClass.NonFinite))
                : result;
        }

        private ValueFact? TryEvaluatePrivateStaticCallWithNarrowedArgs(FactState state, IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (invocation.Instance is not null
                || method.DeclaredAccessibility != Accessibility.Private
                || method.ReturnsVoid
                || !method.ReturnType.IsValueType
                || invocation.Arguments.IsEmpty
                || _context.CompilationFacts is not { } compFacts)
            {
                return null;
            }

            IMethodSymbol def = method.OriginalDefinition;
            var args = new ValueFact[def.Parameters.Length];
            for (int i = 0; i < args.Length; i++)
            {
                args[i] = FactTypes.TopOf(def.Parameters[i].Type);
            }

            bool narrowed = false;
            foreach (IArgumentOperation arg in invocation.Arguments)
            {
                if (arg.Parameter is { RefKind: RefKind.None } param && param.Ordinal < args.Length)
                {
                    ValueFact evaluated = Evaluate(state, arg.Value);
                    args[param.Ordinal] = evaluated;
                    if (!evaluated.SameAs(FactTypes.TopOf(param.Type)))
                    {
                        narrowed = true;
                    }
                }
            }

            return narrowed ? compFacts.EvaluateCallWithArguments(def, ImmutableArray.Create(args), compFacts) : null;
        }

        private ValueFact? TryEvaluateSdkSpecialInvocation(FactState state, IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            INamedTypeSymbol? owner = method.ContainingType;
            if (owner is null)
            {
                return null;
            }

            if (WellKnown.IsLibraryType(owner, "System.MemoryExtensions")
                && FactCalls.NameIs(method.Name, "AsSpan")
                && invocation.Arguments.Length == sizeof(byte))
            {
                return NotNullOf(invocation.Type).WithLength(Evaluate(state, invocation.Arguments[0].Value).Length);
            }

            if (!WellKnown.IsLibraryType(owner, "System.BitConverter") || invocation.Arguments.Length != sizeof(byte))
            {
                return null;
            }

            ValueFact argFact = Evaluate(state, invocation.Arguments[0].Value);
            if (FactCalls.NameIs(method.Name, "SingleToInt32Bits") && argFact.Floats == FloatClass.Zero)
            {
                return FactTypes.TopOfExpression(invocation.Type)
                    .WithRange(Interval.Range(int.MinValue, 0))
                    .WithSet(SmallSet.Of(0).Join(SmallSet.Of(int.MinValue)));
            }

            if (FactCalls.NameIs(method.Name, "Int32BitsToSingle") && argFact.Range.IsPoint && argFact.Range.Lo is { } bits)
            {
                float converted = BitConverter.ToSingle(BitConverter.GetBytes(unchecked((int)bits)), 0);
                return FromConstant(invocation.Type, converted);
            }

            return null;
        }

        private bool IsPartitionConservationUnitRatio(FactState state, IBinaryOperation divide)
        {
            if (_context.Root is not { } root
                || divide.LeftOperand is not IConversionOperation { Operand: var numOp }
                || divide.RightOperand is not IConversionOperation { Operand: var denOp }
                || FactContext.Unwrap(denOp) is not IPropertyReferenceOperation { Instance: { } srcInst, Property: var countProp }
                || !WellKnown.IsMeasure(countProp, srcInst.Type, _context.Compilation)
                || Evaluate(state, denOp).Range.Lo is not > 0)
            {
                return false;
            }

            ISymbol? srcSymbol = FactContext.Unwrap(srcInst) switch
            {
                IParameterReferenceOperation p => p.Parameter,
                ILocalReferenceOperation l => l.Local,
                _ => null,
            };
            if (srcSymbol is null || !TryExtractPartitionNumerator(state, numOp, out ILocalSymbol? counterLocal, out ILocalSymbol? listLocal))
            {
                return false;
            }

            return counterLocal is not null && listLocal is not null && VerifyPartitionLoopInRoot(root, srcSymbol, counterLocal, listLocal);
        }

        private bool TryExtractPartitionNumerator(
            FactState state,
            IOperation numOp,
            out ILocalSymbol? counterLocal,
            out ILocalSymbol? listLocal)
        {
            counterLocal = null;
            listLocal = null;
            IOperation core = FactContext.Unwrap(numOp);
            if (core is IBinaryOperation { OperatorKind: BinaryOperatorKind.Subtract } sub)
            {
                if (!Evaluate(state, sub.RightOperand).Range.Equals(Interval.Point(0)))
                {
                    return false;
                }

                core = FactContext.Unwrap(sub.LeftOperand);
            }

            if (core is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } add
                || FactContext.Unwrap(add.LeftOperand) is not ILocalReferenceOperation counterRef
                || FactContext.Unwrap(add.RightOperand) is not IPropertyReferenceOperation { Instance: { } listInst, Property: var listProp }
                || !WellKnown.IsMeasure(listProp, listInst.Type, _context.Compilation)
                || FactContext.Unwrap(listInst) is not ILocalReferenceOperation listRef
                || !Evaluate(state, add.RightOperand).Range.Equals(Interval.Point(0)))
            {
                return false;
            }

            counterLocal = counterRef.Local;
            listLocal = listRef.Local;
            return true;
        }

        private bool VerifyPartitionLoopInRoot(IOperation root, ISymbol srcSymbol, ILocalSymbol counterLocal, ILocalSymbol listLocal)
        {
            bool counterZeroInit = false;
            bool listEmptyInit = false;
            IForLoopOperation? partitionLoop = null;
            foreach (IOperation node in root.DescendantsAndSelf())
            {
                if (node is IVariableDeclaratorOperation decl)
                {
                    if (SymbolEqualityComparer.Default.Equals(decl.Symbol, counterLocal))
                    {
                        counterZeroInit = decl.Initializer?.Value.ConstantValue is { HasValue: true, Value: 0 };
                    }
                    else if (SymbolEqualityComparer.Default.Equals(decl.Symbol, listLocal))
                    {
                        listEmptyInit = decl.Initializer?.Value is IObjectCreationOperation oc && EvaluateObjectCreation(oc).Length.Equals(Interval.Point(0));
                    }
                }
                else if (node is IForLoopOperation loop && LoopCountsSourceMeasure(loop, srcSymbol))
                {
                    if (partitionLoop is not null)
                    {
                        return false;
                    }

                    partitionLoop = loop;
                }
            }

            return counterZeroInit
                && listEmptyInit
                && partitionLoop is not null
                && LoopPartitionsEveryStep(root, partitionLoop, counterLocal, listLocal);
        }

        private bool LoopCountsSourceMeasure(IForLoopOperation loop, ISymbol srcSymbol) =>
            loop.Before.Length == sizeof(byte)
            && loop.AtLoopBottom.Length == sizeof(byte)
            && TrySingleDeclarator(loop.Before[0], out ILocalSymbol? idx, out IOperation? init)
            && idx is not null && init is { ConstantValue: { HasValue: true, Value: 0 } }
            && loop.Condition is { } cond
            && FactContext.Unwrap(cond) is IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan } lt
            && FactContext.Unwrap(lt.LeftOperand) is ILocalReferenceOperation cIdx && SymbolEqualityComparer.Default.Equals(cIdx.Local, idx)
            && FactContext.Unwrap(lt.RightOperand) is IPropertyReferenceOperation { Instance: { } inst, Property: var prop }
            && WellKnown.IsMeasure(prop, inst.Type, _context.Compilation)
            && SymbolMatches(FactContext.Unwrap(inst), srcSymbol)
            && loop.AtLoopBottom[0] is IExpressionStatementOperation { Operation: IIncrementOrDecrementOperation { Kind: OperationKind.Increment, Target: ILocalReferenceOperation incIdx } }
            && SymbolEqualityComparer.Default.Equals(incIdx.Local, idx);

        private static bool TrySingleDeclarator(IOperation op, out ILocalSymbol? symbol, out IOperation? initializer)
        {
            symbol = null;
            initializer = null;
            if (op is not IVariableDeclarationGroupOperation group
                || group.Declarations.Length != sizeof(byte)
                || group.Declarations[0].Declarators.Length != sizeof(byte))
            {
                return false;
            }

            IVariableDeclaratorOperation decl = group.Declarations[0].Declarators[0];
            symbol = decl.Symbol;
            initializer = decl.Initializer?.Value;
            return true;
        }

        private static bool SymbolMatches(IOperation op, ISymbol expected) =>
            (op is IParameterReferenceOperation p && SymbolEqualityComparer.Default.Equals(p.Parameter, expected))
            || (op is ILocalReferenceOperation l && SymbolEqualityComparer.Default.Equals(l.Local, expected));

        private static bool LoopPartitionsEveryStep(IOperation root, IForLoopOperation loop, ILocalSymbol counterLocal, ILocalSymbol listLocal)
        {
            if (loop.Body is not IBlockOperation body || body.Operations.Length < sizeof(short))
            {
                return false;
            }

            IOperation last = body.Operations[body.Operations.Length - sizeof(byte)];
            IOperation penult = body.Operations[body.Operations.Length - sizeof(short)];
            bool validBody = last is IExpressionStatementOperation { Operation: IInvocationOperation { TargetMethod.Name: "Add", Instance: ILocalReferenceOperation addRecv } addCall }
                && addCall.Arguments.Length == sizeof(byte)
                && SymbolEqualityComparer.Default.Equals(addRecv.Local, listLocal)
                && penult is IConditionalOperation { WhenFalse: null, WhenTrue: IBlockOperation { Operations: var ifOps } } branchIf
                && ifOps.Length == sizeof(short)
                && ifOps[0] is IExpressionStatementOperation { Operation: IIncrementOrDecrementOperation { Kind: OperationKind.Increment, Target: ILocalReferenceOperation incTarget } }
                && SymbolEqualityComparer.Default.Equals(incTarget.Local, counterLocal)
                && ifOps[sizeof(byte)] is IBranchOperation { BranchKind: BranchKind.Continue }
                && !body.Descendants().Any(static n => n is IReturnOperation or ILoopOperation or IBranchOperation { BranchKind: BranchKind.Break });
            if (!validBody)
            {
                return false;
            }

            int counterMutations = root.DescendantsAndSelf().Count(n =>
                (n is IIncrementOrDecrementOperation { Target: ILocalReferenceOperation l1 } && SymbolEqualityComparer.Default.Equals(l1.Local, counterLocal))
                || (n is IAssignmentOperation { Target: ILocalReferenceOperation l2 } && SymbolEqualityComparer.Default.Equals(l2.Local, counterLocal)));
            int listCalls = root.DescendantsAndSelf().OfType<IInvocationOperation>().Count(c =>
                c.Instance is ILocalReferenceOperation lr && SymbolEqualityComparer.Default.Equals(lr.Local, listLocal));
            return counterMutations == sizeof(byte) && listCalls == sizeof(byte);
        }

        // A call of a method whose parameter is marked PropagatesNonFinite, with a value for it that cannot be finite.
        private bool PropagatesNonFiniteArgument(FactState state, IInvocationOperation invocation)
        {
            foreach (IArgumentOperation argument in invocation.Arguments)
            {
                if (argument.Parameter is { } parameter
                    && _context.SymbolFacts.PropagatesNonFinite(parameter)
                    && Evaluate(state, argument.Value).Floats.Intersect(FloatClass.Finite).IsEmpty)
                {
                    return true;
                }
            }

            return false;
        }

        private ValueFact EvaluateMath(FactState state, IInvocationOperation invocation)
        {
            ValueFact typed = FactTypes.TopOfExpression(invocation.Type);
            switch (FactTypes.FamilyOf(invocation.TargetMethod.ReturnType))
            {
                case FactFamily.Float:
                    return typed.WithFloats(FloatMath(state, invocation)).WithFloatRange(FloatRangeMath(state, invocation));
                case FactFamily.Integer:
                    return typed.WithRange(IntegerMath(state, invocation));
                case FactFamily.Other:
                    return typed;
                default:
                    throw new System.Diagnostics.UnreachableException("A FactFamily member has no branch here.");
            }
        }

        // The range of Abs, Min, Max and Sqrt; every other function gives the whole range of its classes.
        private FloatInterval FloatRangeMath(FactState state, IInvocationOperation invocation)
        {
            ImmutableArray<IArgumentOperation> arguments = invocation.Arguments;
            string name = invocation.TargetMethod.Name;
            bool single = FactTypes.IsSingle(invocation.Type);
            // UGG override: UGG7001
            // Why: the source of the 1 is the .NET unary System.Math / System.MathF signatures (`Abs(x)`, `Sqrt(x)`), which take one argument; the count is of the call's arguments.
            if (arguments is [var onlyArgument] && FactTypes.FamilyOf(onlyArgument.Value.Type) == FactFamily.Float)
            {
                FloatInterval a = Evaluate(state, onlyArgument.Value).FloatRange;
                return name switch
                {
                    "Abs" => FloatInterval.Abs(a),
                    "Ceiling" => FloatInterval.Ceiling(a),
                    "Sqrt" => FloatInterval.Sqrt(a, single),
                    _ => FloatInterval.Top,
                };
            }

            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET binary System.Math / System.MathF signatures (`Min(a, b)`, `Max(a, b)`), which take two arguments; the count is of the call's arguments.
            if (arguments is [var firstArgument, var secondArgument] && arguments.All(argument => FactTypes.FamilyOf(argument.Value.Type) == FactFamily.Float))
            {
                FloatInterval a = Evaluate(state, firstArgument.Value).FloatRange;
                FloatInterval b = Evaluate(state, secondArgument.Value).FloatRange;
                return name switch
                {
                    "Min" => FloatInterval.Min(a, b),
                    "Max" => FloatInterval.Max(a, b),
                    _ => FloatInterval.Top,
                };
            }

            return FloatInterval.Top;
        }

        private FloatClass FloatMath(FactState state, IInvocationOperation invocation)
        {
            ImmutableArray<IArgumentOperation> arguments = invocation.Arguments;
            string name = invocation.TargetMethod.Name;
            // UGG override: UGG7001
            // Why: the source of the 1 is the .NET unary System.Math / System.MathF signatures (`Abs`, `Sqrt`, `Log`, `Floor`, `Round`, `Sin`, `Cos`, `Exp`, `Atan`, `Tanh`), which take one argument.
            if (arguments is [var onlyArgument])
            {
                FloatClass a = Evaluate(state, onlyArgument.Value).Floats;
                return name switch
                {
                    "Abs" => FloatOps.Abs(a),
                    "Ceiling" => FloatOps.Ceiling(a),
                    "Sqrt" => FloatOps.Sqrt(a),
                    "Log" => FloatOps.Log(a),
                    "Floor" => FloatOps.Floor(a),
                    "Round" => FloatOps.Round(a),
                    "Sin" => FloatOps.Sin(a),
                    "Cos" => FloatOps.Cos(a),
                    "Exp" => FloatOps.Exp(a),
                    "Atan" => FloatOps.Atan(a),
                    "Tanh" => FloatOps.Tanh(a),
                    _ => FloatClass.All,
                };
            }

            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET binary System.Math / System.MathF signatures (`Pow(x, y)`, `Min(a, b)`, `Max(a, b)`), which take two arguments.
            if (arguments is [var firstArgument, var secondArgument])
            {
                FloatClass a = Evaluate(state, firstArgument.Value).Floats;
                FloatClass b = Evaluate(state, secondArgument.Value).Floats;
                return name switch
                {
                    "Pow" => FloatOps.Pow(a, b),
                    "Min" => FloatOps.Min(a, b),
                    "Max" => FloatOps.Max(a, b),
                    _ => FloatClass.All,
                };
            }

            return FloatClass.All;
        }

        private Interval IntegerMath(FactState state, IInvocationOperation invocation)
        {
            ImmutableArray<IArgumentOperation> arguments = invocation.Arguments;
            string name = invocation.TargetMethod.Name;
            ITypeSymbol returnType = invocation.TargetMethod.ReturnType;
            FactTypes.TryGetRange(returnType, out Interval typeRange);
            // UGG override: UGG7001
            // Why: the source of the 1 is the .NET signature of `System.Math.Abs(x)`, which takes one argument.
            if (arguments is [var onlyArgument] && FactCalls.NameIs(name, "Abs"))
            {
                return FactArithmetic.AbsRange(Evaluate(state, onlyArgument.Value).Range).Meet(typeRange);
            }

            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET signatures of `System.Math.Min(a, b)` and `Max(a, b)`, which take two arguments.
            if (arguments is [var firstArgument, var secondArgument] && name is "Min" or "Max")
            {
                Interval a = Evaluate(state, firstArgument.Value).Range;
                Interval b = Evaluate(state, secondArgument.Value).Range;
                return (FactCalls.NameIs(name, "Min") ? FactArithmetic.MinRange(a, b) : FactArithmetic.MaxRange(a, b)).Meet(typeRange);
            }

            return typeRange;
        }

        private ValueFact EvaluateProperty(FactState state, IPropertyReferenceOperation reference)
        {
            IPropertySymbol property = reference.Property;
            if (_context.TryGetKey(reference) is { } key)
            {
                ValueFact held = state.Get(key);
                return IsNonNullableMetadataReadOnlyProperty(property) && IsUnconditionalInstanceAccess(reference)
                    ? held.WithNullness(held.Nullness.Meet(NullState.NotNull))
                    : held;
            }

            ValueFact typed = FactTypes.TopOfExpression(property.Type);
            if (property.Type.SpecialType == SpecialType.System_Boolean
                && (WellKnown.IsNullableProperty(property, "HasValue") || WellKnown.IsEmptiness(property, _context.Compilation)))
            {
                return EvaluateBool(state, reference);
            }

            if (reference.Instance is not { } instance)
            {
                return typed;
            }

            // The length of a sequence of buffers is the sum of the lengths of its segments: never negative.
            if (FrameworkApi.Is(property, "System.Buffers.ReadOnlySequence<T>.Length"))
            {
                return typed.WithRange(Evaluate(state, instance).Length.Meet(typed.Range).Meet(Interval.AtLeast(0)));
            }

            if (property.Type.SpecialType == SpecialType.System_Int32
                && WellKnown.IsMeasure(property, instance.Type, _context.Compilation))
            {
                return typed.WithRange(Evaluate(state, instance).Length.Meet(LengthRange));
            }

            if (WellKnown.IsNullableProperty(property, "Value") && FactTypes.IsNullableValue(instance.Type))
            {
                return Evaluate(state, instance).WithNullness(NullState.NotNull);
            }

            if (IsNonNullableMetadataReadOnlyProperty(property) && IsUnconditionalInstanceAccess(reference))
            {
                return typed.WithNullness(NullState.NotNull);
            }

            // A get-only or init-only auto-property of another instance: what every constructor leaves in it.
            return property.Parameters.IsEmpty ? typed.Meet(_context.SymbolFacts.FactOf(property)) : typed;
        }

        private static bool IsNonNullableMetadataReadOnlyProperty(IPropertySymbol property) =>
            !property.Locations.Any(static l => l.IsInSource)
            && property.SetMethod is null
            && property.Type.IsReferenceType
            && property.NullableAnnotation == NullableAnnotation.NotAnnotated;

        private static bool IsUnconditionalInstanceAccess(IPropertyReferenceOperation reference)
        {
            if (reference.Instance is null or IConditionalAccessInstanceOperation)
            {
                return false;
            }

            for (IOperation? anc = reference.Parent; anc is not null and not IBlockOperation; anc = anc.Parent)
            {
                if (anc is IConditionalAccessOperation)
                {
                    return false;
                }
            }

            return true;
        }

        private ValueFact EvaluateArrayCreation(FactState state, IArrayCreationOperation creation)
        {
            ValueFact result = NotNullOf(creation.Type);
            // UGG override: UGG7001
            // Why: the source of the 1 is the dimensionality of a single-dimensional array allocation (`new T[n]`), whose `Length` equals its lone dimension size.
            if (creation.DimensionSizes is not [var onlySize])
            {
                return result;
            }

            return result.WithLength(Evaluate(state, onlySize).Range.Meet(LengthRange));
        }

        // The join of the values of the arms, each read in the state before the switch (a weaker state than the arm's own, so the answer is
        // never narrower than the truth); a switch no arm matches throws, so no other value comes out.
        private ValueFact EvaluateSwitchExpression(FactState state, ISwitchExpressionOperation switchExpression)
        {
            ValueFact? joined = null;
            foreach (ISwitchExpressionArmOperation arm in switchExpression.Arms)
            {
                ValueFact value = Evaluate(state, arm.Value);
                joined = joined is null ? value : joined.Join(value);
            }

            return joined ?? FactTypes.TopOfExpression(switchExpression.Type);
        }

        private ValueFact EvaluateConditional(FactState state, IConditionalOperation conditional)
        {
            if (conditional.WhenFalse is null)
            {
                return FactTypes.TopOfExpression(conditional.Type);
            }

            FactState whenTrue = Assumer.Assume(state, conditional.Condition, truth: true);
            FactState whenFalse = Assumer.Assume(state, conditional.Condition, truth: false);
            if (whenTrue.IsBottom)
            {
                return whenFalse.IsBottom ? FactTypes.TopOfExpression(conditional.Type) : Evaluate(whenFalse, conditional.WhenFalse);
            }

            ValueFact first = Evaluate(whenTrue, conditional.WhenTrue);
            return whenFalse.IsBottom ? first : first.Join(Evaluate(whenFalse, conditional.WhenFalse));
        }
    }
}
