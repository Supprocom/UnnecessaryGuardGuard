using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// The models of the exit-equivalence proof (owner via Overwatch, R5 group C, 20 Dec): the few .NET-defined operations that change nothing and cannot throw in the state they run in. One rule each, each with its own test.
    /// <list type="bullet">
    /// <item><c>ReadOnlySequence&lt;T&gt;.Slice(0)</c> gives the sequence itself, so <c>x = x.Slice(0)</c> writes back what is there.</item>
    /// <item><c>ReadOnlySequence&lt;T&gt;.Slice(0, 0)</c> is an empty sequence and cannot throw, and <c>BuffersExtensions.CopyTo</c> into a span of an empty sequence copies nothing and cannot throw.</item>
    /// <item>A call of a method of the compilation whose body holds nothing but a return of a literal or <c>default</c> cannot write or throw (the value it returns comes from the facts).</item>
    /// </list>
    /// </summary>
    internal static class ExitModels
    {
        /// <summary>True when the assignment has the syntax shape of <see cref="IsSelfSlice"/> before state evaluation.</summary>
        internal static bool CanBeSelfSliceShape(ISimpleAssignmentOperation assignment) =>
            !assignment.IsRef
            && assignment.Target is IFieldReferenceOperation
            && FactContext.Unwrap(assignment.Value) is IInvocationOperation slice
            && IsSequenceSlice(slice, argumentCount: sizeof(byte));

        /// <summary>True when the call has the syntax/symbol shape of one of the modelled quiet calls before state evaluation.</summary>
        internal static bool CanBeQuietModelledCallShape(IInvocationOperation invocation, Compilation compilation) =>
            IsSequenceSlice(invocation, argumentCount: sizeof(byte))
            || IsSequenceSlice(invocation, argumentCount: sizeof(short))
            || FrameworkApi.Is(invocation.TargetMethod, "System.Buffers.BuffersExtensions.CopyTo<T>(in System.Buffers.ReadOnlySequence<T>, System.Span<T>)")
            || IsReturnOfTrivialValue(invocation, compilation);

        /// <summary>True when the node is one of the modelled operations, and does what the model says in the state.</summary>
        public static bool IsQuietModelled(IOperation node, MethodFacts facts, FactState state) =>
            node switch
            {
                ISimpleAssignmentOperation assignment => IsSelfSlice(assignment, facts, state),
                IInvocationOperation invocation => IsSliceFromZero(invocation, facts, state)
                    || IsEmptySlice(invocation, facts, state)
                    || IsCopyToOfEmpty(invocation, facts, state)
                    || IsReturnOfTrivialValue(invocation, facts.Context.Compilation),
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

        // UGG override: UGG7001
        // Why: the source of the 1 is the .NET signature: ReadOnlySequence<T>.Slice(long start) takes one argument, and Slice(start, length) takes two; the count is of the call's arguments.
        private static bool IsSequenceSlice(IInvocationOperation invocation, int argumentCount) =>
            invocation.Arguments.Length == argumentCount
            && (argumentCount == 1
                ? FrameworkApi.IsAny(invocation.TargetMethod, "System.Buffers.ReadOnlySequence<T>.Slice(int)", "System.Buffers.ReadOnlySequence<T>.Slice(long)")
                : FrameworkApi.IsAny(invocation.TargetMethod, "System.Buffers.ReadOnlySequence<T>.Slice(int, int)", "System.Buffers.ReadOnlySequence<T>.Slice(int, long)", "System.Buffers.ReadOnlySequence<T>.Slice(long, int)", "System.Buffers.ReadOnlySequence<T>.Slice(long, long)"));

        private static bool IsZero(IOperation value, MethodFacts facts, FactState state)
        {
            Interval range = facts.Evaluate(state, value).Range;
            return !range.IsEmpty && range is { Lo: 0, Hi: 0 };
        }

        // A method of the compilation whose body is `return <literal | default | default!>;` (a block or an expression body): kinds of syntax
        // that cannot write, call or throw. The value it returns comes from the facts of its return.
        private static bool IsReturnOfTrivialValue(IInvocationOperation invocation, Compilation compilation)
        {
            IMethodSymbol method = invocation.TargetMethod.OriginalDefinition;
            bool canBeOverridden = (method.IsVirtual || method.IsOverride) && !method.IsSealed && !method.ContainingType.IsSealed;
            if (method.MethodKind != MethodKind.Ordinary
                || invocation.Instance is not (null or IInstanceReferenceOperation)
                || method.IsAbstract || canBeOverridden || method.IsExtern || method.IsAsync
                || method.Parameters.Any(static parameter => parameter.RefKind != RefKind.None))
            {
                return false;
            }

            Microsoft.CodeAnalysis.CSharp.Syntax.MethodDeclarationSyntax? syntax = null;
            foreach (SyntaxReference declaration in method.DeclarationsIn(compilation))
            {
                if (declaration.GetSyntax() is Microsoft.CodeAnalysis.CSharp.Syntax.MethodDeclarationSyntax candidate
                    && (candidate.Body is not null || candidate.ExpressionBody is not null))
                {
                    syntax = candidate;
                    break;
                }
            }

            if (syntax is null)
            {
                return false;
            }

            Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax? returned = syntax switch
            {
                { ExpressionBody: { } arrow, Body: null } => arrow.Expression,
                { Body.Statements: [Microsoft.CodeAnalysis.CSharp.Syntax.ReturnStatementSyntax { Expression: { } expression }], ExpressionBody: null } => expression,
                _ => null,
            };
            while (returned is Microsoft.CodeAnalysis.CSharp.Syntax.PostfixUnaryExpressionSyntax { RawKind: (int)Microsoft.CodeAnalysis.CSharp.SyntaxKind.SuppressNullableWarningExpression } suppressed)
            {
                returned = suppressed.Operand;
            }

            return returned is Microsoft.CodeAnalysis.CSharp.Syntax.LiteralExpressionSyntax or Microsoft.CodeAnalysis.CSharp.Syntax.DefaultExpressionSyntax;
        }
    }
}
