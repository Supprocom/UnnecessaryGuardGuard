using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// The models of the exit-equivalence proof (owner via Overwatch, R5 group C, 20 Dec): the few .NET-defined operations, and the one
    /// shape of swap, that change nothing and cannot throw in the state they run in. One rule each, each with its own test.
    /// <list type="bullet">
    /// <item><c>ReadOnlySequence&lt;T&gt;.Slice(0)</c> gives the sequence itself, so <c>x = x.Slice(0)</c> writes back what is there.</item>
    /// <item><c>ReadOnlySequence&lt;T&gt;.Slice(0, 0)</c> is an empty sequence and cannot throw, and <c>BuffersExtensions.CopyTo</c> into a span of an empty sequence copies nothing and cannot throw.</item>
    /// <item>A call of a method of the compilation whose body holds nothing but a return of a literal, <c>default</c> or a parameter cannot write or throw (the value it returns comes from the facts).</item>
    /// <item><c>(a[i], a[j]) = (a[j], a[i])</c> with <c>i</c> and <c>j</c> the same value in the state is the identity on one element.</item>
    /// </list>
    /// </summary>
    internal static class ExitModels
    {
        /// <summary>True when the node is one of the modelled operations, and does what the model says in the state.</summary>
        public static bool IsQuietModelled(IOperation node, MethodFacts facts, FactState state) =>
            node switch
            {
                ISimpleAssignmentOperation assignment => IsSelfSlice(assignment, facts, state),
                IInvocationOperation invocation => IsSliceFromZero(invocation, facts, state)
                    || IsEmptySlice(invocation, facts, state)
                    || IsCopyToOfEmpty(invocation, facts, state)
                    || IsReturnOfTrivialValue(invocation),
                IDeconstructionAssignmentOperation swap => IsSwapOfEqualIndices(swap, facts, state),
                _ => false,
            };

        // Rule ReadOnlySequence.Slice(start): the sequence itself when start is 0, and no exception.
        public static bool IsSliceFromZero(IInvocationOperation invocation, MethodFacts facts, FactState state) =>
            IsSequenceSlice(invocation, argumentCount: 1)
            && IsZero(invocation.Arguments[0].Value, facts, state);

        // Rule ReadOnlySequence.Slice(start, length): an empty sequence when both are 0, and no exception.
        public static bool IsEmptySlice(IInvocationOperation invocation, MethodFacts facts, FactState state) =>
            IsSequenceSlice(invocation, argumentCount: 2)
            && IsZero(invocation.Arguments[0].Value, facts, state)
            && IsZero(invocation.Arguments[1].Value, facts, state);

        // Rule BuffersExtensions.CopyTo(sequence, span): nothing is copied and nothing thrown when the sequence is empty.
        public static bool IsCopyToOfEmpty(IInvocationOperation invocation, MethodFacts facts, FactState state) =>
            FrameworkApi.Is(invocation.TargetMethod, "System.Buffers.BuffersExtensions.CopyTo<T>(in System.Buffers.ReadOnlySequence<T>, System.Span<T>)")
            && invocation.Arguments is [{ Value: var source }, _]
            && FactContext.Unwrap(source) is IInvocationOperation slice
            && IsEmptySlice(slice, facts, state);

        // x = x.Slice(0), with x the same field of the same receiver: the field is given the value it holds.
        public static bool IsSelfSlice(ISimpleAssignmentOperation assignment, MethodFacts facts, FactState state) =>
            !assignment.IsRef
            && assignment.Target is IFieldReferenceOperation target
            && FactContext.Unwrap(assignment.Value) is IInvocationOperation slice
            && IsSliceFromZero(slice, facts, state)
            && slice.Instance is IFieldReferenceOperation source
            && SymbolEqualityComparer.Default.Equals(source.Field, target.Field)
            && (target.Instance is null or IInstanceReferenceOperation) == (source.Instance is null or IInstanceReferenceOperation)
            && (target.Instance is null or IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance });

        private static bool IsSequenceSlice(IInvocationOperation invocation, int argumentCount) =>
            invocation.Arguments.Length == argumentCount
            && (argumentCount == 1
                ? FrameworkApi.IsAny(invocation.TargetMethod, "System.Buffers.ReadOnlySequence<T>.Slice(int)", "System.Buffers.ReadOnlySequence<T>.Slice(long)")
                : FrameworkApi.IsAny(invocation.TargetMethod, "System.Buffers.ReadOnlySequence<T>.Slice(int, int)", "System.Buffers.ReadOnlySequence<T>.Slice(long, long)"));

        private static bool IsZero(IOperation value, MethodFacts facts, FactState state)
        {
            Interval range = facts.Evaluate(state, value).Range;
            return !range.IsEmpty && range is { Lo: 0, Hi: 0 };
        }

        // A method of the compilation whose body is `return <literal | default | parameter>;` (a block or an expression body).
        private static bool IsReturnOfTrivialValue(IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod.OriginalDefinition;
            if (method.MethodKind != MethodKind.Ordinary
                || method.IsAbstract || method.IsVirtual || method.IsOverride || method.IsExtern || method.IsAsync
                || method.Parameters.Any(static parameter => parameter.RefKind != RefKind.None)
                || method.DeclaringSyntaxReferences is not [var declaration]
                || invocation.SemanticModel?.Compilation is not { } compilation
                || !compilation.ContainsSyntaxTree(declaration.SyntaxTree)
                || compilation.GetSemanticModel(declaration.SyntaxTree).GetOperation(declaration.GetSyntax()) is not { } body)
            {
                return false;
            }

            return body.DescendantsAndSelf().All(static node => node is IMethodBodyOperation or IBlockOperation or IReturnOperation or ILiteralOperation
                or IDefaultValueOperation or IParameterReferenceOperation or IParenthesizedOperation
                || node is IConversionOperation { OperatorMethod: null, IsChecked: false }
                || node is IUnaryOperation { OperatorKind: UnaryOperatorKind.Minus or UnaryOperatorKind.Plus, IsChecked: false, OperatorMethod: null });
        }

        // Rule swap of one element: with i the same value as j in the state, (a[i], a[j]) = (a[j], a[i]) stores into the element what it holds.
        private static bool IsSwapOfEqualIndices(IDeconstructionAssignmentOperation swap, MethodFacts facts, FactState state)
        {
            if (FactContext.Unwrap(swap.Target) is not ITupleOperation { Elements: [IArrayElementReferenceOperation first, IArrayElementReferenceOperation second] }
                || FactContext.Unwrap(swap.Value) is not ITupleOperation { Elements: [var third, var fourth] }
                || FactContext.Unwrap(third) is not IArrayElementReferenceOperation crossFirst
                || FactContext.Unwrap(fourth) is not IArrayElementReferenceOperation crossSecond)
            {
                return false;
            }

            return SameElement(first, second, facts, state)
                && SameElement(first, crossFirst, facts, state)
                && SameElement(first, crossSecond, facts, state);
        }

        private static bool SameElement(IArrayElementReferenceOperation a, IArrayElementReferenceOperation b, MethodFacts facts, FactState state) =>
            FactContext.Unwrap(a.ArrayReference) is { } left
            && FactContext.Unwrap(b.ArrayReference) is { } right
            && SameVariable(left, right)
            && a.Indices.Length == b.Indices.Length
            && a.Indices.Zip(b.Indices, (x, y) => SameValue(x, y, facts, state)).All(static same => same);

        private static bool SameVariable(IOperation a, IOperation b) =>
            (a, b) switch
            {
                (IParameterReferenceOperation x, IParameterReferenceOperation y) => SymbolEqualityComparer.Default.Equals(x.Parameter, y.Parameter),
                (ILocalReferenceOperation x, ILocalReferenceOperation y) => SymbolEqualityComparer.Default.Equals(x.Local, y.Local),
                _ => false,
            };

        // Two pure expressions of the same shape whose variables are, pair by pair, the same variable or two the state says are equal.
        private static bool SameValue(IOperation a, IOperation b, MethodFacts facts, FactState state)
        {
            IOperation left = FactContext.Unwrap(a);
            IOperation right = FactContext.Unwrap(b);
            switch (left, right)
            {
                case (ILiteralOperation x, ILiteralOperation y):
                    return x.ConstantValue.HasValue && y.ConstantValue.HasValue && Equals(x.ConstantValue.Value, y.ConstantValue.Value);
                case (IParameterReferenceOperation or ILocalReferenceOperation, IParameterReferenceOperation or ILocalReferenceOperation):
                    return SameVariable(left, right)
                        || (left.Type?.SpecialType == right.Type?.SpecialType
                            && FactTypes.FamilyOf(left.Type) == FactFamily.Integer
                            && facts.AssumeRelation(state, left, BinaryOperatorKind.NotEquals, right, truth: true).IsBottom);
                case (IBinaryOperation x, IBinaryOperation y):
                    return x.OperatorKind == y.OperatorKind
                        && x.IsChecked == y.IsChecked
                        && x.OperatorMethod is null
                        && SameValue(x.LeftOperand, y.LeftOperand, facts, state)
                        && SameValue(x.RightOperand, y.RightOperand, facts, state);
                default:
                    return false;
            }
        }
    }
}
