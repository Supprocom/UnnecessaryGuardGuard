using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// Structural exit-equivalence proof for an <c>if (input.Count &lt;= 1) return [];</c> guard followed by an
    /// upper-triangular pairwise edge builder (<c>0 &lt;= i &lt; n</c>, <c>i + 1 &lt;= j &lt; n</c>) and empty-preserving
    /// collection consumers that provably allocate zero-length outputs without throwing or mutating external state.
    /// </summary>
    internal static class PairwiseEmptyCollectionProof
    {
        public static ClassOneFinding? Check(ProofContext context, GuardScope scope, FactState start, FirePart part)
        {
            if (System.Environment.GetEnvironmentVariable("UGG_OFF") is { } off__ && System.Array.IndexOf(off__.Split(','), "Pairwise") >= 0) { return null; }
            if (scope.List is null
                || scope.Index < 0
                || context.Facts.Context.CompilationFacts is not { } compFacts
                || scope.Site is not { Operation: IConditionalOperation { WhenFalse: null } guardIf, FiresWhenConditionFalse: false }
                || SpecialLoopEquivalenceProofs.UnwrapSingleBlock(guardIf.WhenTrue) is not IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } guardRet }
                || !ExitEquivalence.IsEmptyArrayExpression(guardRet)
                || !TryMatchAtMostOneMeasureCondition(context.Facts, start, guardIf.Condition, out IParameterSymbol? inputParam)
                || inputParam is null)
            {
                return null;
            }

            if (!TailReturnsEmptyArrayWithoutEffects(compFacts, scope.List, scope.Index, inputParam))
            {
                return null;
            }

            return new ClassOneFinding(
                DiagnosticIds.CoveredByLaterCheck,
                part,
                "'" + part.Text + "' is covered by the code below it: when it is true, that code returns the same value, with nothing else done too. Delete this check.");
        }

        private static bool TryMatchAtMostOneMeasureCondition(
            MethodFacts facts,
            FactState start,
            IOperation condition,
            out IParameterSymbol? inputParam)
        {
            inputParam = null;
            if (FactContext.Unwrap(condition) is not IBinaryOperation cmp)
            {
                return false;
            }

            bool isAtMostOne = (cmp.OperatorKind == BinaryOperatorKind.LessThanOrEqual && IsIntConstant(cmp.RightOperand, sizeof(byte)))
                || (cmp.OperatorKind == BinaryOperatorKind.LessThan && IsIntConstant(cmp.RightOperand, sizeof(short)));
            if (!isAtMostOne
                || FactContext.Unwrap(cmp.LeftOperand) is not IPropertyReferenceOperation { Property: var prop, Instance: { } inst }
                || !WellKnown.IsMeasure(prop, inst.Type, facts.Context.Compilation)
                || FactContext.Unwrap(inst) is not IParameterReferenceOperation { Parameter: var param }
                || facts.Evaluate(start, inst).Nullness != NullState.NotNull)
            {
                return false;
            }

            inputParam = param;
            return true;
        }

        private static bool TailReturnsEmptyArrayWithoutEffects(
            CompilationFacts compFacts,
            IBlockOperation block,
            int guardIndex,
            IParameterSymbol inputParam)
        {
            var emptyLocals = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
            for (int i = guardIndex + sizeof(byte); i < block.Operations.Length; i++)
            {
                IOperation stmt = block.Operations[i];
                if (i + sizeof(byte) == block.Operations.Length)
                {
                    return stmt is IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } ret }
                        && FactContext.Unwrap(ret) is ILocalReferenceOperation { Local: { Type: IArrayTypeSymbol } retLoc }
                        && emptyLocals.Contains(retLoc);
                }

                if (!ProcessPairwiseTailStatement(compFacts, stmt, inputParam, emptyLocals))
                {
                    return false;
                }
            }

            return false;
        }

        private static bool ProcessPairwiseTailStatement(
            CompilationFacts compFacts,
            IOperation stmt,
            IParameterSymbol inputParam,
            HashSet<ILocalSymbol> emptyLocals)
        {
            if (SpecialLoopEquivalenceProofs.TrySingleDeclarator(stmt, out ILocalSymbol? loc, out IOperation? init)
                && loc is not null
                && init is not null)
            {
                if (IsEmptyListAllocForZeroOrOne(init, inputParam)
                    || IsEmptyArrayOfEmptyLocalMeasure(init, emptyLocals)
                    || IsEmptyPreservingCall(compFacts, init, inputParam, emptyLocals))
                {
                    emptyLocals.Add(loc);
                    return true;
                }

                return false;
            }

            return IsStrictUpperTriangleLoopOnParam(stmt, inputParam)
                || IsZeroTripForLoopOverEmptySet(stmt, emptyLocals)
                || IsNoOpVoidSortOnEmptyLocal(compFacts, stmt, emptyLocals);
        }

        private static bool IsEmptyListAllocForZeroOrOne(IOperation expr, IParameterSymbol inputParam)
        {
            if (FactContext.Unwrap(expr) is not IObjectCreationOperation { Type: var type } create
                || !WellKnown.IsLibraryType(type, "System.Collections.Generic.List`1")
                || (create.Initializer is not null && !create.Initializer.Initializers.IsEmpty))
            {
                return false;
            }

            if (create.Arguments.IsEmpty)
            {
                return true;
            }

            return create.Arguments.Length == sizeof(byte)
                && EvalMeasurePolynomial(create.Arguments[0].Value, inputParam, 0) is >= 0
                && EvalMeasurePolynomial(create.Arguments[0].Value, inputParam, sizeof(byte)) is >= 0;
        }

        private static long? EvalMeasurePolynomial(IOperation expr, IParameterSymbol inputParam, long countValue)
        {
            IOperation u = FactContext.Unwrap(expr);
            if (u.ConstantValue is { HasValue: true } cv && Analysis.ConstantReads.IntegerOfConstant(cv.Value) is { } c)
            {
                return c;
            }

            if (IsMeasureOfSymbol(u, inputParam))
            {
                return countValue;
            }

            if (u is not IBinaryOperation { IsChecked: false } bin
                || EvalMeasurePolynomial(bin.LeftOperand, inputParam, countValue) is not { } lhs
                || EvalMeasurePolynomial(bin.RightOperand, inputParam, countValue) is not { } rhs)
            {
                return null;
            }

            return bin.OperatorKind switch
            {
                BinaryOperatorKind.Add => lhs + rhs,
                BinaryOperatorKind.Subtract => lhs - rhs,
                BinaryOperatorKind.Multiply => lhs * rhs,
                BinaryOperatorKind.Divide when rhs != 0 => lhs / rhs,
                _ => null,
            };
        }

        private static bool IsEmptyArrayOfEmptyLocalMeasure(IOperation expr, HashSet<ILocalSymbol> emptyLocals) =>
            FactContext.Unwrap(expr) is IArrayCreationOperation { DimensionSizes: var dims }
            && dims.Length == sizeof(byte)
            && IsMeasureOfAnyLocal(dims[0], emptyLocals);

        private static bool IsStrictUpperTriangleLoopOnParam(IOperation stmt, IParameterSymbol inputParam)
        {
            if (!TryMatchCountingUpFromZero(stmt, out ILocalSymbol? outerIdx, out IOperation? outerBound, out IOperation? outerBody)
                || outerIdx is null || outerBound is null || outerBody is null
                || !IsMeasureOfSymbol(outerBound, inputParam)
                || SpecialLoopEquivalenceProofs.UnwrapSingleBlock(outerBody) is not IForLoopOperation { Before: var b2, Condition: { } c2 }
                || b2.Length != sizeof(byte)
                || !SpecialLoopEquivalenceProofs.TrySingleDeclarator(b2[0], out ILocalSymbol? innerIdx, out IOperation? innerInit)
                || innerIdx is null || innerInit is null)
            {
                return false;
            }

            bool startsAtOuterPlusOne = FactContext.Unwrap(innerInit) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add, IsChecked: false } add
                && FactContext.Unwrap(add.LeftOperand) is ILocalReferenceOperation l && SymbolEqualityComparer.Default.Equals(l.Local, outerIdx)
                && IsIntConstant(add.RightOperand, sizeof(byte));
            bool boundedByInput = FactContext.Unwrap(c2) is IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan } lt
                && FactContext.Unwrap(lt.LeftOperand) is ILocalReferenceOperation il && SymbolEqualityComparer.Default.Equals(il.Local, innerIdx)
                && IsMeasureOfSymbol(lt.RightOperand, inputParam);
            return startsAtOuterPlusOne && boundedByInput;
        }

        private static bool IsZeroTripForLoopOverEmptySet(IOperation stmt, HashSet<ILocalSymbol> emptyLocals) =>
            TryMatchCountingUpFromZero(stmt, out _, out IOperation? bound, out _)
            && bound is not null
            && IsMeasureOfAnyLocal(bound, emptyLocals);

        private static bool IsNoOpVoidSortOnEmptyLocal(CompilationFacts compFacts, IOperation stmt, HashSet<ILocalSymbol> emptyLocals)
        {
            if (stmt is not IExpressionStatementOperation { Operation: IInvocationOperation { Instance: null } call }
                || IsReplaceable(call.TargetMethod)
                || compFacts.BodyRootOf(call.TargetMethod.OriginalDefinition) is not IMethodBodyOperation { BlockBody: { } body }
                || body.Operations.IsEmpty)
            {
                return false;
            }

            IArgumentOperation? emptyArg = call.Arguments.FirstOrDefault(
                a => FactContext.Unwrap(a.Value) is ILocalReferenceOperation l && emptyLocals.Contains(l.Local));
            return emptyArg?.Parameter is { } param
                && IsImmediateReturnWhenMeasureBelowAtLeastOne(body.Operations[0], param.OriginalDefinition);
        }

        private static bool IsImmediateReturnWhenMeasureBelowAtLeastOne(IOperation firstStmt, IParameterSymbol param) =>
            firstStmt is IConditionalOperation { WhenFalse: null } guard
            && SpecialLoopEquivalenceProofs.UnwrapSingleBlock(guard.WhenTrue) is IReturnOperation { Kind: OperationKind.Return, ReturnedValue: null }
            && FactContext.Unwrap(guard.Condition) is IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual } cmp
            && IsMeasureOfSymbol(cmp.LeftOperand, param)
            && cmp.RightOperand.ConstantValue is { HasValue: true } cv
            && Analysis.ConstantReads.IntegerOfConstant(cv.Value) is { } bound
            && (cmp.OperatorKind == BinaryOperatorKind.LessThan ? bound >= sizeof(byte) : bound >= 0);

        private static bool IsEmptyPreservingCall(
            CompilationFacts compFacts,
            IOperation expr,
            IParameterSymbol inputParam,
            HashSet<ILocalSymbol> callerEmptyLocals)
        {
            if (FactContext.Unwrap(expr) is not IInvocationOperation { Instance: null } call
                || IsReplaceable(call.TargetMethod)
                || compFacts.BodyRootOf(call.TargetMethod.OriginalDefinition) is not IMethodBodyOperation { BlockBody: { } body })
            {
                return false;
            }

            var nonNegParams = new HashSet<IParameterSymbol>(SymbolEqualityComparer.Default);
            var emptyColParams = new HashSet<IParameterSymbol>(SymbolEqualityComparer.Default);
            foreach (IArgumentOperation arg in call.Arguments)
            {
                if (arg.Parameter is { RefKind: RefKind.None } p)
                {
                    if (IsMeasureOfSymbol(arg.Value, inputParam))
                    {
                        nonNegParams.Add(p.OriginalDefinition);
                    }
                    else if (FactContext.Unwrap(arg.Value) is ILocalReferenceOperation l && callerEmptyLocals.Contains(l.Local))
                    {
                        emptyColParams.Add(p.OriginalDefinition);
                    }
                }
            }

            return CalleeReturnsEmptyLocalWithoutEffects(compFacts, body, nonNegParams, emptyColParams);
        }

        private static bool CalleeReturnsEmptyLocalWithoutEffects(
            CompilationFacts compFacts,
            IBlockOperation body,
            HashSet<IParameterSymbol> nonNegParams,
            HashSet<IParameterSymbol> emptyColParams)
        {
            var calleeEmptyLocals = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
            for (int i = 0; i < body.Operations.Length; i++)
            {
                IOperation stmt = body.Operations[i];
                if (i + sizeof(byte) == body.Operations.Length)
                {
                    return stmt is IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } ret }
                        && FactContext.Unwrap(ret) is ILocalReferenceOperation retLoc
                        && calleeEmptyLocals.Contains(retLoc.Local);
                }

                if (!ProcessCalleeStatement(compFacts, stmt, nonNegParams, emptyColParams, calleeEmptyLocals))
                {
                    return false;
                }
            }

            return false;
        }

        private static bool ProcessCalleeStatement(
            CompilationFacts compFacts,
            IOperation stmt,
            HashSet<IParameterSymbol> nonNegParams,
            HashSet<IParameterSymbol> emptyColParams,
            HashSet<ILocalSymbol> calleeEmptyLocals)
        {
            if (SpecialLoopEquivalenceProofs.TrySingleDeclarator(stmt, out ILocalSymbol? loc, out IOperation? init)
                && loc is not null && init is not null)
            {
                IOperation u = FactContext.Unwrap(init);
                if (u is IObjectCreationOperation { Type: var t, Arguments.IsEmpty: true } oc
                    && WellKnown.IsLibraryType(t, "System.Collections.Generic.List`1")
                    && (oc.Initializer is null || oc.Initializer.Initializers.IsEmpty))
                {
                    calleeEmptyLocals.Add(loc);
                    return true;
                }

                if (IsFreshArrayOfNonNegParam(u, nonNegParams) || IsIdentityArrayInitHelper(compFacts, u, nonNegParams))
                {
                    return true;
                }

                if (IsEmptyCopySortHelper(compFacts, u, emptyColParams))
                {
                    calleeEmptyLocals.Add(loc);
                    return true;
                }

                return false;
            }

            return IsZeroTripForLoopOverEmptySet(stmt, calleeEmptyLocals);
        }

        private static bool IsFreshArrayOfNonNegParam(IOperation expr, HashSet<IParameterSymbol> nonNegParams) =>
            expr is IArrayCreationOperation { DimensionSizes: var dims }
            && dims.Length == sizeof(byte)
            && FactContext.Unwrap(dims[0]) is IParameterReferenceOperation p
            && nonNegParams.Contains(p.Parameter.OriginalDefinition);

        private static bool IsIdentityArrayInitHelper(CompilationFacts compFacts, IOperation expr, HashSet<IParameterSymbol> nonNegParams)
        {
            if (expr is not IInvocationOperation { Instance: null, Arguments: var args } call
                || args.Length != sizeof(byte)
                || FactContext.Unwrap(args[0].Value) is not IParameterReferenceOperation argP
                || !nonNegParams.Contains(argP.Parameter.OriginalDefinition)
                || IsReplaceable(call.TargetMethod)
                || compFacts.BodyRootOf(call.TargetMethod.OriginalDefinition) is not IMethodBodyOperation { BlockBody: { } body }
                || body.Operations.Length != sizeof(short) + sizeof(byte))
            {
                return false;
            }

            IParameterSymbol p = call.TargetMethod.OriginalDefinition.Parameters[0];
            var singleSet = new HashSet<IParameterSymbol>(SymbolEqualityComparer.Default) { p };
            return SpecialLoopEquivalenceProofs.TrySingleDeclarator(body.Operations[0], out ILocalSymbol? arrLoc, out IOperation? arrInit)
                && arrLoc is not null && arrInit is not null && IsFreshArrayOfNonNegParam(FactContext.Unwrap(arrInit), singleSet)
                && TryMatchCountingUpFromZero(body.Operations[sizeof(byte)], out ILocalSymbol? idx, out IOperation? bound, out IOperation? loopBody)
                && idx is not null && bound is not null && loopBody is not null
                && FactContext.Unwrap(bound) is IParameterReferenceOperation bp && SymbolEqualityComparer.Default.Equals(bp.Parameter, p)
                && IsSelfIndexStore(SpecialLoopEquivalenceProofs.UnwrapSingleBlock(loopBody), arrLoc, idx)
                && body.Operations[sizeof(short)] is IReturnOperation { ReturnedValue: { } ret }
                && FactContext.Unwrap(ret) is ILocalReferenceOperation rl && SymbolEqualityComparer.Default.Equals(rl.Local, arrLoc);
        }

        private static bool IsSelfIndexStore(IOperation bodyStmt, ILocalSymbol arrLoc, ILocalSymbol idxLoc) =>
            bodyStmt is IExpressionStatementOperation { Operation: ISimpleAssignmentOperation { IsRef: false, Target: IArrayElementReferenceOperation el, Value: var val } }
            && FactContext.Unwrap(el.ArrayReference) is ILocalReferenceOperation al && SymbolEqualityComparer.Default.Equals(al.Local, arrLoc)
            && el.Indices.Length == sizeof(byte)
            && FactContext.Unwrap(el.Indices[0]) is ILocalReferenceOperation il && SymbolEqualityComparer.Default.Equals(il.Local, idxLoc)
            && FactContext.Unwrap(val) is ILocalReferenceOperation vl && SymbolEqualityComparer.Default.Equals(vl.Local, idxLoc);

        private static bool IsEmptyCopySortHelper(CompilationFacts compFacts, IOperation expr, HashSet<IParameterSymbol> emptyColParams)
        {
            if (expr is not IInvocationOperation { Instance: null } call
                || IsReplaceable(call.TargetMethod)
                || compFacts.BodyRootOf(call.TargetMethod.OriginalDefinition) is not IMethodBodyOperation { BlockBody: { } body }
                || body.Operations.Length != sizeof(int))
            {
                return false;
            }

            IArgumentOperation? emptyArg = call.Arguments.FirstOrDefault(
                a => FactContext.Unwrap(a.Value) is IParameterReferenceOperation p && emptyColParams.Contains(p.Parameter.OriginalDefinition));
            if (emptyArg?.Parameter is not { OriginalDefinition: var colParam })
            {
                return false;
            }

            if (!SpecialLoopEquivalenceProofs.TrySingleDeclarator(body.Operations[0], out ILocalSymbol? arrLoc, out IOperation? arrInit)
                || arrLoc is null || arrInit is null
                || FactContext.Unwrap(arrInit) is not IArrayCreationOperation { DimensionSizes: var dims }
                || dims.Length != sizeof(byte)
                || !IsMeasureOfSymbol(dims[0], colParam)
                || !TryMatchCountingUpFromZero(body.Operations[sizeof(byte)], out _, out IOperation? bound, out _)
                || bound is null || !IsMeasureOfSymbol(bound, colParam))
            {
                return false;
            }

            var emptySet = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default) { arrLoc };
            return IsNoOpVoidSortOnEmptyLocal(compFacts, body.Operations[sizeof(short)], emptySet)
                && body.Operations[sizeof(short) + sizeof(byte)] is IReturnOperation { ReturnedValue: { } ret }
                && FactContext.Unwrap(ret) is ILocalReferenceOperation rl
                && SymbolEqualityComparer.Default.Equals(rl.Local, arrLoc);
        }

        private static bool TryMatchCountingUpFromZero(
            IOperation stmt,
            out ILocalSymbol? indexLocal,
            out IOperation? upperBound,
            out IOperation? body)
        {
            indexLocal = null;
            upperBound = null;
            body = null;
            if (stmt is not IForLoopOperation { Before: var before, Condition: { } cond, AtLoopBottom: var step, Body: var loopBody }
                || before.Length != sizeof(byte)
                || step.Length != sizeof(byte)
                || !SpecialLoopEquivalenceProofs.TrySingleDeclarator(before[0], out ILocalSymbol? idx, out IOperation? init)
                || idx is null || init is null || !IsIntConstant(init, 0)
                || FactContext.Unwrap(cond) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan } lt
                || FactContext.Unwrap(lt.LeftOperand) is not ILocalReferenceOperation ltIdx
                || !SymbolEqualityComparer.Default.Equals(ltIdx.Local, idx)
                || step[0] is not IExpressionStatementOperation { Operation: IIncrementOrDecrementOperation { Kind: OperationKind.Increment, IsChecked: false, Target: ILocalReferenceOperation incIdx } }
                || !SymbolEqualityComparer.Default.Equals(incIdx.Local, idx))
            {
                return false;
            }

            indexLocal = idx;
            upperBound = lt.RightOperand;
            body = loopBody;
            return true;
        }

        private static bool IsMeasureOfAnyLocal(IOperation expr, HashSet<ILocalSymbol> locals) =>
            FactContext.Unwrap(expr) is IPropertyReferenceOperation { Property: var prop, Instance: { } inst }
            && WellKnown.IsMeasure(prop, inst.Type, WellKnown.CompilationOf(expr))
            && FactContext.Unwrap(inst) is ILocalReferenceOperation loc
            && locals.Contains(loc.Local);

        private static bool IsMeasureOfSymbol(IOperation expr, ISymbol symbol) =>
            FactContext.Unwrap(expr) is IPropertyReferenceOperation { Property: var prop, Instance: { } inst }
            && WellKnown.IsMeasure(prop, inst.Type, WellKnown.CompilationOf(expr))
            && FactContext.Unwrap(inst) is IParameterReferenceOperation p
            && SymbolEqualityComparer.Default.Equals(p.Parameter.OriginalDefinition, symbol.OriginalDefinition);

        private static bool IsIntConstant(IOperation expr, long expected) =>
            expr.ConstantValue is { HasValue: true } cv && Analysis.ConstantReads.IntegerOfConstant(cv.Value) == expected;

        private static bool IsReplaceable(IMethodSymbol method) =>
            method.IsAbstract || method.IsVirtual || (method.IsOverride && !method.IsSealed)
            || method.ContainingType is not { } owner || owner.TypeKind == TypeKind.Interface;
    }
}
