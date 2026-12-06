using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Walks one member body and collects its guards and drops (spec 2.2 and 2.3).</summary>
    internal sealed class GuardWalker
    {
        private readonly ISymbolFacts? _symbolFacts;
        private readonly SemanticModel _model;
        private readonly ISymbol _containing;
        private readonly bool _insideBoundary;
        private readonly ITypeSymbol? _returnType;
        private readonly ImmutableArray<GuardSite>.Builder _guards = ImmutableArray.CreateBuilder<GuardSite>();
        private readonly ImmutableArray<DropSite>.Builder _drops = ImmutableArray.CreateBuilder<DropSite>();

        public GuardWalker(SemanticModel model, ISymbol containing, bool insideBoundary, ISymbolFacts? symbolFacts = null)
        {
            _symbolFacts = symbolFacts;
            _model = model;
            _containing = containing;
            _insideBoundary = insideBoundary;
            _returnType = (containing as IMethodSymbol)?.ReturnType;
        }

        public ImmutableArray<GuardSite> Guards => _guards.ToImmutable();

        public ImmutableArray<DropSite> Drops => _drops.ToImmutable();

        /// <summary>The exception type a throw operation throws, when known (a rethrow has none).</summary>
        public static ITypeSymbol? ThrownType(IThrowOperation thrown) => ValidityTests.StripConversions(thrown.Exception)?.Type;

        public void Walk(IOperation body) => Visit(body, ImmutableArray<LoopContext>.Empty);

        private static bool HasAttribute(ISymbol symbol, string fullName) =>
            symbol.GetAttributes().Any(attribute => attribute.AttributeClass is { } type && string.Equals(type.ToDisplayString(), fullName, StringComparison.Ordinal));

        private static bool IsDoesNotReturn(IMethodSymbol method) =>
            HasAttribute(method, "System.Diagnostics.CodeAnalysis.DoesNotReturnAttribute");

        private static bool HasDoesNotReturnIf(IMethodSymbol method) =>
            method.Parameters.Any(parameter => HasAttribute(parameter, "System.Diagnostics.CodeAnalysis.DoesNotReturnIfAttribute"));

        private static bool DerivesFromException(ITypeSymbol? type)
        {
            for (var current = type; current is not null; current = current.BaseType)
            {
                if (string.Equals(current.ToDisplayString(), "System.Exception", StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>True for a static <c>ThrowIf*</c> method of an exception type.</summary>
        public static bool IsThrowHelper(IMethodSymbol method) =>
            method.IsStatic
            && method.Name.StartsWith("ThrowIf", StringComparison.Ordinal)
            && DerivesFromException(method.ContainingType);

        private static bool IsDebugAssert(IMethodSymbol method) =>
            method.ContainingType is { } owner && string.Equals(owner.ToDisplayString(), "System.Diagnostics.Debug", StringComparison.Ordinal);

        private static bool IsClampOwner(INamedTypeSymbol owner) =>
            string.Equals(owner.ToDisplayString(), "System.Math", StringComparison.Ordinal)
            || string.Equals(owner.ToDisplayString(), "System.MathF", StringComparison.Ordinal)
            || ValidityTests.IsNumeric(owner)
            || ValidityTests.IsNumberInterface(owner);

        private static bool IsClamp(IInvocationOperation invocation)
        {
            var method = invocation.TargetMethod;
            if (!method.IsStatic || method.ContainingType is not { } owner || !IsClampOwner(owner))
            {
                return false;
            }

            if (string.Equals(method.Name, "Clamp", StringComparison.Ordinal))
            {
                return true;
            }

            return (string.Equals(method.Name, "Min", StringComparison.Ordinal) || string.Equals(method.Name, "Max", StringComparison.Ordinal))
                && invocation.Arguments.Any(argument => argument.Value.ConstantValue.HasValue);
        }

        private static bool IsNullableType(ITypeSymbol? type) =>
            type is not null
            && (type.NullableAnnotation == NullableAnnotation.Annotated || type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T);

        private static ImmutableArray<IOperation> Flatten(IOperation? condition)
        {
            var parts = ImmutableArray.CreateBuilder<IOperation>();
            AddParts(condition, parts);
            return parts.ToImmutable();
        }

        private static void AddParts(IOperation? condition, ImmutableArray<IOperation>.Builder parts)
        {
            var stripped = ValidityTests.StripConversions(condition);
            if (stripped is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } or)
            {
                AddParts(or.LeftOperand, parts);
                AddParts(or.RightOperand, parts);
            }
            else if (stripped is not null)
            {
                parts.Add(stripped);
            }
        }

        private static bool IsWrite(IOperation statement)
        {
            if (statement is not IExpressionStatementOperation expression)
            {
                return false;
            }

            switch (expression.Operation)
            {
                case IAssignmentOperation:
                case IIncrementOrDecrementOperation:
                    return true;
                case IInvocationOperation invocation:
                    return invocation.Arguments.Any(argument => argument.Parameter is { RefKind: RefKind.Ref or RefKind.Out });
                default:
                    return false;
            }
        }

        private static bool HoldsOnlyWrites(IOperation branch)
        {
            var statements = branch is IBlockOperation block ? block.Operations : ImmutableArray.Create(branch);
            return statements.Length > 0 && statements.All(IsWrite);
        }

        private static IReturnOperation? FindReturn(IOperation operation)
        {
            if (operation is IAnonymousFunctionOperation or ILocalFunctionOperation)
            {
                return null;
            }

            if (operation is IReturnOperation { Kind: OperationKind.Return } returned)
            {
                return returned;
            }

            foreach (var child in operation.ChildOperations)
            {
                if (FindReturn(child) is { } found)
                {
                    return found;
                }
            }

            return null;
        }

        private static bool ReferencesAny(IOperation operation, LoopContext loop) =>
            operation.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any(reference => loop.Declares(reference.Local));

        private static bool ReadsLoopElement(IOperation condition, ImmutableArray<LoopContext> loops)
        {
            foreach (var operation in condition.DescendantsAndSelf())
            {
                foreach (var loop in loops)
                {
                    if (loop.IsForEach)
                    {
                        if (operation is ILocalReferenceOperation reference && loop.Declares(reference.Local))
                        {
                            return true;
                        }
                    }
                    else if (operation is IArrayElementReferenceOperation element)
                    {
                        if (element.Indices.Any(index => ReferencesAny(index, loop)))
                        {
                            return true;
                        }
                    }
                    else if (operation is IPropertyReferenceOperation { Property.IsIndexer: true } indexer
                        && indexer.Arguments.Any(argument => ReferencesAny(argument.Value, loop)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool SameValue(object? first, object? second)
        {
            if (Equals(first, second))
            {
                return true;
            }

            return IsNumberValue(first) && IsNumberValue(second)
                && Convert.ToDouble(first, System.Globalization.CultureInfo.InvariantCulture)
                    .Equals(Convert.ToDouble(second, System.Globalization.CultureInfo.InvariantCulture));
        }

        private static bool IsNumberValue(object? value) =>
            value is sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal;

        private void Visit(IOperation operation, ImmutableArray<LoopContext> loops)
        {
            var childLoops = loops;
            switch (operation)
            {
                case IConditionalOperation conditional:
                    if (conditional.Syntax is IfStatementSyntax ifStatement)
                    {
                        VisitIf(conditional, ifStatement, loops);
                    }
                    else
                    {
                        VisitConditionalExpression(conditional);
                    }

                    break;
                case ICoalesceOperation coalesce:
                    VisitCoalesce(coalesce);
                    break;
                case IInvocationOperation invocation:
                    VisitInvocation(invocation);
                    break;
                case ITryOperation tryOperation:
                    VisitTry(tryOperation);
                    break;
                case IForEachLoopOperation forEach:
                    childLoops = loops.Add(new LoopContext(forEach.Locals, isForEach: true));
                    break;
                case IForLoopOperation forLoop:
                    childLoops = loops.Add(new LoopContext(forLoop.Locals, isForEach: false));
                    break;
                case IAnonymousFunctionOperation:
                case ILocalFunctionOperation:
                    childLoops = ImmutableArray<LoopContext>.Empty;
                    break;
                default:
                    break;
            }

            foreach (var child in operation.ChildOperations)
            {
                Visit(child, childLoops);
            }
        }

        private void AddGuard(
            SyntaxNode node,
            IOperation operation,
            Location location,
            string conditionText,
            GuardKind kind,
            ImmutableArray<IOperation> parts,
            bool firesWhenConditionFalse,
            ITypeSymbol? exceptionType,
            ThrowHelperSummary? helper = null) =>
            _guards.Add(new GuardSite(node, operation, location, conditionText, kind, parts, firesWhenConditionFalse, exceptionType, _containing, _insideBoundary, exempt: false, helper));

        private ExitInfo? ExitOf(IOperation? operation)
        {
            switch (operation)
            {
                case IBlockOperation block:
                    return block.Operations.IsEmpty ? null : ExitOf(block.Operations[block.Operations.Length - 1]);
                case IExpressionStatementOperation statement:
                    return ExitOf(statement.Operation);
                case IThrowOperation thrown:
                    return new ExitInfo(GuardKind.Refuse, ThrownType(thrown));
                case IReturnOperation returned:
                    return ExitOfReturn(returned);
                case IBranchOperation { BranchKind: BranchKind.Break or BranchKind.Continue }:
                    return new ExitInfo(GuardKind.Skip, exceptionType: null);
                case IInvocationOperation invocation:
                    return ExitOfInvocation(invocation);
                default:
                    return null;
            }
        }

        private static ExitInfo? ExitOfInvocation(IInvocationOperation invocation)
        {
            var method = invocation.TargetMethod;
            if (IsDoesNotReturn(method))
            {
                return new ExitInfo(GuardKind.Refuse, exceptionType: null);
            }

            return IsThrowHelper(method) ? new ExitInfo(GuardKind.Refuse, method.ContainingType) : null;
        }

        private ExitInfo? ExitOfReturn(IReturnOperation returned)
        {
            if (returned.Kind == OperationKind.YieldReturn)
            {
                return null;
            }

            var value = ValidityTests.StripConversions(returned.ReturnedValue);
            if (value is null)
            {
                return new ExitInfo(GuardKind.Skip, exceptionType: null);
            }

            var returnsFalse = _returnType?.SpecialType == SpecialType.System_Boolean
                && value.ConstantValue.HasValue
                && value.ConstantValue.Value is false;
            var returnsNothing = IsNullableType(_returnType) && (ValidityTests.IsNullConstant(value) || value is IDefaultValueOperation);
            return new ExitInfo(returnsFalse || returnsNothing ? GuardKind.Reject : GuardKind.Replace, exceptionType: null);
        }

        private void VisitIf(IConditionalOperation conditional, IfStatementSyntax ifStatement, ImmutableArray<LoopContext> loops)
        {
            var condition = conditional.Condition;
            var thenExit = ExitOf(conditional.WhenTrue);
            var elseExit = conditional.WhenFalse is null ? null : ExitOf(conditional.WhenFalse);
            if (ValidityTests.HoldsValidityTest(condition))
            {
                VisitValidityIf(conditional, ifStatement, thenExit, elseExit);
                return;
            }

            if (loops.IsEmpty || !ReadsLoopElement(condition, loops))
            {
                return;
            }

            if (IsDropExit(thenExit) || IsDropExit(elseExit))
            {
                _drops.Add(new DropSite(
                    ifStatement,
                    conditional,
                    ifStatement.Condition.GetLocation(),
                    ifStatement.Condition.ToString(),
                    Flatten(condition),
                    _containing,
                    _insideBoundary));
            }
        }

        private static bool IsDropExit(ExitInfo? exit) => exit is not null && exit.Kind != GuardKind.Refuse;

        private void VisitValidityIf(IConditionalOperation conditional, IfStatementSyntax ifStatement, ExitInfo? thenExit, ExitInfo? elseExit)
        {
            ExitInfo? firing = null;
            var firesWhenConditionFalse = false;
            if (thenExit is not null && elseExit is null)
            {
                firing = thenExit;
            }
            else if (thenExit is null && elseExit is not null)
            {
                firing = elseExit;
                firesWhenConditionFalse = true;
            }
            else if (thenExit is null && conditional.WhenFalse is null && HoldsOnlyWrites(conditional.WhenTrue))
            {
                firing = new ExitInfo(GuardKind.Replace, exceptionType: null);
            }

            if (firing is null)
            {
                return;
            }

            var span = TextSpan.FromBounds(ifStatement.IfKeyword.SpanStart, ifStatement.CloseParenToken.Span.End);
            AddGuard(
                ifStatement,
                conditional,
                Location.Create(ifStatement.SyntaxTree, span),
                ifStatement.Condition.ToString(),
                firing.Kind,
                Flatten(conditional.Condition),
                firesWhenConditionFalse,
                firing.ExceptionType);
        }

        private void VisitConditionalExpression(IConditionalOperation conditional)
        {
            if (conditional.Syntax is not ConditionalExpressionSyntax syntax)
            {
                return;
            }

            var whenTrue = ValidityTests.StripConversions(conditional.WhenTrue);
            var whenFalse = ValidityTests.StripConversions(conditional.WhenFalse);
            if (ValidityTests.HoldsValidityTest(conditional.Condition) && (whenTrue is IThrowOperation) != (whenFalse is IThrowOperation))
            {
                var thrown = whenTrue as IThrowOperation ?? whenFalse as IThrowOperation;
                if (thrown is not null)
                {
                    AddGuard(
                        syntax,
                        conditional,
                        thrown.Syntax.GetLocation(),
                        syntax.Condition.ToString(),
                        GuardKind.Refuse,
                        Flatten(conditional.Condition),
                        whenFalse is IThrowOperation,
                        ThrownType(thrown));
                }

                return;
            }

            if (IsConditionalClamp(conditional, whenTrue, whenFalse))
            {
                AddGuard(
                    syntax,
                    conditional,
                    syntax.GetLocation(),
                    syntax.ToString(),
                    GuardKind.Clamp,
                    Flatten(conditional.Condition),
                    firesWhenConditionFalse: false,
                    exceptionType: null);
            }
        }

        private static bool IsConditionalClamp(IConditionalOperation conditional, IOperation? whenTrue, IOperation? whenFalse)
        {
            if (ValidityTests.StripConversions(conditional.Condition) is not IBinaryOperation
                {
                    OperatorKind: BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual,
                } comparison
                || whenTrue is null
                || whenFalse is null)
            {
                return false;
            }

            var left = ValidityTests.StripConversions(comparison.LeftOperand);
            var right = ValidityTests.StripConversions(comparison.RightOperand);
            if (left is null || right is null || left.ConstantValue.HasValue == right.ConstantValue.HasValue)
            {
                return false;
            }

            var constant = left.ConstantValue.HasValue ? left : right;
            var variable = left.ConstantValue.HasValue ? right : left;
            return (IsConstantArm(whenTrue, constant) && IsVariableArm(whenFalse, variable))
                || (IsConstantArm(whenFalse, constant) && IsVariableArm(whenTrue, variable));
        }

        private static bool IsConstantArm(IOperation arm, IOperation constant) =>
            arm.ConstantValue.HasValue && SameValue(arm.ConstantValue.Value, constant.ConstantValue.Value);

        private static bool IsVariableArm(IOperation arm, IOperation variable) =>
            !arm.ConstantValue.HasValue && SyntaxFactory.AreEquivalent(arm.Syntax, variable.Syntax, topLevel: false);

        private void VisitCoalesce(ICoalesceOperation coalesce)
        {
            if (ValidityTests.StripConversions(coalesce.WhenNull) is IThrowOperation thrown)
            {
                AddGuard(
                    coalesce.Syntax,
                    coalesce,
                    thrown.Syntax.GetLocation(),
                    coalesce.Syntax.ToString(),
                    GuardKind.Refuse,
                    ImmutableArray.Create(coalesce.Value),
                    firesWhenConditionFalse: false,
                    ThrownType(thrown));
            }
        }

        private void VisitInvocation(IInvocationOperation invocation)
        {
            var method = invocation.TargetMethod;
            if (IsDebugAssert(method))
            {
                return;
            }

            if (IsThrowHelper(method) || HasDoesNotReturnIf(method))
            {
                AddGuard(
                    invocation.Syntax,
                    invocation,
                    invocation.Syntax.GetLocation(),
                    invocation.Syntax.ToString(),
                    GuardKind.Refuse,
                    ImmutableArray.Create<IOperation>(invocation),
                    firesWhenConditionFalse: false,
                    IsThrowHelper(method) ? method.ContainingType : null);
            }
            else if (_symbolFacts?.ThrowHelperOf(method) is { } helper)
            {
                AddGuard(
                    invocation.Syntax,
                    invocation,
                    invocation.Syntax.GetLocation(),
                    invocation.Syntax.ToString(),
                    GuardKind.Refuse,
                    ImmutableArray.Create<IOperation>(invocation),
                    firesWhenConditionFalse: false,
                    helper.ExceptionType,
                    helper);
            }
            else if (IsClamp(invocation))
            {
                AddGuard(
                    invocation.Syntax,
                    invocation,
                    invocation.Syntax.GetLocation(),
                    invocation.Syntax.ToString(),
                    GuardKind.Clamp,
                    ImmutableArray.Create<IOperation>(invocation),
                    firesWhenConditionFalse: false,
                    exceptionType: null);
            }
        }

        private void VisitTry(ITryOperation tryOperation)
        {
            foreach (var clause in tryOperation.Catches)
            {
                if (clause.Syntax is not CatchClauseSyntax syntax || ExitOfCatch(clause) is not { } exit)
                {
                    continue;
                }

                var end = syntax.Declaration?.Span.End ?? syntax.CatchKeyword.Span.End;
                var span = TextSpan.FromBounds(syntax.CatchKeyword.SpanStart, end);
                AddGuard(
                    syntax,
                    clause,
                    Location.Create(syntax.SyntaxTree, span),
                    syntax.SyntaxTree.GetText().ToString(span),
                    exit.Kind,
                    ImmutableArray<IOperation>.Empty,
                    firesWhenConditionFalse: false,
                    exceptionType: null);
            }
        }

        private ExitInfo? ExitOfCatch(ICatchClauseOperation clause)
        {
            if (clause.Handler.Syntax is not BlockSyntax block)
            {
                return null;
            }

            if (_model.AnalyzeControlFlow(block) is { EndPointIsReachable: true })
            {
                return new ExitInfo(GuardKind.Swallow, exceptionType: null);
            }

            if (FindReturn(clause.Handler) is { } returned)
            {
                return ExitOfReturn(returned);
            }

            var last = ExitOf(clause.Handler);
            return last is { Kind: GuardKind.Skip } ? last : null;
        }
    }
}
