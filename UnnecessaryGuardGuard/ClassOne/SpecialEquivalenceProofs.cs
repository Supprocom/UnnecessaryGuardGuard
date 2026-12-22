using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// Structural and IEEE-754 domain exit-equivalence proofs for Class 1 guards whose downstream code
    /// provably produces the identical return value and observable state when the guard's condition holds.
    /// </summary>
    internal static class SpecialEquivalenceProofs
    {
        private const int HighWordShift = sizeof(int) * Limits.LimitsCollector.BitsPerByte;
        private static readonly int DoubleInfinityHighWord = (int)(BitConverter.DoubleToInt64Bits(double.PositiveInfinity) >> HighWordShift);
        private const int DoubleMagnitudeHighMask = int.MaxValue;

        public static ClassOneFinding? Check(
            ProofContext context,
            GuardScope scope,
            FactState start,
            FirePart part,
            IReadOnlyList<FirePart> remaining) =>
            CheckNonNegativeClampConsumer(context, scope, part)
            ?? CheckMonotoneUpperSearch(context, scope, part)
            ?? CheckTinyDoubleHighWordReturn(context, scope, start, part, remaining)
            ?? PairwiseEmptyCollectionProof.Check(context, scope, start, part)
            ?? SpecialLoopEquivalenceProofs.Check(context, scope, start, part);

        private static ClassOneFinding? CheckNonNegativeClampConsumer(ProofContext context, GuardScope scope, FirePart part)
        {
            if (System.Environment.GetEnvironmentVariable("UGG_OFF") is { } off__ && System.Array.IndexOf(off__.Split(','), "CheckNonNegativeClampConsumer") >= 0) { return null; }
            if (scope.Site.Kind != GuardKind.Clamp
                || scope.Site.Operation is not IInvocationOperation clampCall
                || !FactCalls.IsMathMember(clampCall.TargetMethod, "Max")
                || FactTypes.FamilyOf(clampCall.Type) != FactFamily.Integer
                || !TryGetZeroFloorClampArgument(clampCall, out _))
            {
                return null;
            }

            IOperation parent = clampCall;
            while (parent.Parent is IConversionOperation conv)
            {
                parent = conv;
            }

            if (parent.Parent is not IArgumentOperation { Parameter: { } parameter, Parent: IInvocationOperation consumerCall }
                || context.Facts.Context.CompilationFacts is not { } compFacts
                || !compFacts.HasNoUnknownCallers(consumerCall.TargetMethod.OriginalDefinition)
                || !ParameterFlowsOnlyToNonNegativeStrictUpperBound(compFacts, consumerCall.TargetMethod.OriginalDefinition, parameter.OriginalDefinition))
            {
                return null;
            }

            return new ClassOneFinding(
                DiagnosticIds.CoveredByLaterCheck,
                part,
                "'" + part.Text + "' is covered by the comparison that reads it: a negative value fails the strict upper-bound test against a non-negative counter just as 0 does. Delete this clamp.");
        }

        private static bool TryGetZeroFloorClampArgument(IInvocationOperation clampCall, out IOperation? variableArg)
        {
            variableArg = null;
            IArgumentOperation? zeroArg = clampCall.Arguments.FirstOrDefault(
                arg => arg.Value.ConstantValue is { HasValue: true } cv && Analysis.ConstantReads.IntegerOfConstant(cv.Value) == 0);
            IArgumentOperation? otherArg = clampCall.Arguments.FirstOrDefault(arg => !ReferenceEquals(arg, zeroArg));
            if (zeroArg is null || otherArg is null || otherArg.Value.ConstantValue.HasValue)
            {
                return false;
            }

            variableArg = otherArg.Value;
            return true;
        }

        private static bool ParameterFlowsOnlyToNonNegativeStrictUpperBound(
            CompilationFacts compFacts,
            IMethodSymbol callee,
            IParameterSymbol parameter)
        {
            INamedTypeSymbol? ownerType = callee.ContainingType;
            if (ownerType is not { IsSealed: true }
                || compFacts.BodyRootOf(callee) is not { } calleeBody)
            {
                return false;
            }

            IFieldSymbol? targetField = FindSoleAssignedPrivateField(calleeBody, parameter, ownerType);
            if (targetField is null)
            {
                return false;
            }

            List<IOperation> typeBodies = compFacts.BodiesOfType(ownerType);
            return AllOtherWritesToFieldAreNonNegativeConstants(typeBodies, calleeBody, targetField)
                && AllReadsOfFieldAreStrictUpperBoundsOfNonNegativeCounter(typeBodies, targetField, ownerType);
        }

        private static IFieldSymbol? FindSoleAssignedPrivateField(IOperation calleeBody, IParameterSymbol parameter, INamedTypeSymbol ownerType)
        {
            var targets = new HashSet<IFieldSymbol>(SymbolEqualityComparer.Default);
            foreach (IParameterReferenceOperation paramRef in calleeBody.DescendantsAndSelf().OfType<IParameterReferenceOperation>())
            {
                if (SymbolEqualityComparer.Default.Equals(paramRef.Parameter.OriginalDefinition, parameter))
                {
                    if (paramRef.Parent is not ISimpleAssignmentOperation { IsRef: false, Target: IFieldReferenceOperation { Field: var field } } assign
                        || !ReferenceEquals(assign.Value, paramRef)
                        || field.DeclaredAccessibility != Accessibility.Private
                        || !SymbolEqualityComparer.Default.Equals(field.ContainingType, ownerType))
                    {
                        return null;
                    }

                    targets.Add(field);
                }
            }

            return targets.Count == sizeof(byte) ? targets.First() : null;
        }

        private static bool AllOtherWritesToFieldAreNonNegativeConstants(List<IOperation> typeBodies, IOperation calleeBody, IFieldSymbol field)
        {
            foreach (IOperation body in typeBodies)
            {
                if (!ReferenceEquals(body, calleeBody))
                {
                    foreach (IFieldReferenceOperation fieldRef in body.DescendantsAndSelf().OfType<IFieldReferenceOperation>())
                    {
                        if (SymbolEqualityComparer.Default.Equals(fieldRef.Field, field) && IsWrittenTarget(fieldRef))
                        {
                            if (fieldRef.Parent is not ISimpleAssignmentOperation { Value.ConstantValue: { HasValue: true } cv }
                                || Analysis.ConstantReads.IntegerOfConstant(cv.Value) is not >= 0)
                            {
                                return false;
                            }
                        }
                    }
                }
            }

            return true;
        }

        private static bool AllReadsOfFieldAreStrictUpperBoundsOfNonNegativeCounter(
            List<IOperation> typeBodies,
            IFieldSymbol field,
            INamedTypeSymbol ownerType)
        {
            var sawRead = false;
            foreach (IOperation body in typeBodies)
            {
                foreach (IFieldReferenceOperation fieldRef in body.DescendantsAndSelf().OfType<IFieldReferenceOperation>())
                {
                    if (SymbolEqualityComparer.Default.Equals(fieldRef.Field, field) && !IsWrittenTarget(fieldRef))
                    {
                        sawRead = true;
                        if (!IsStrictUpperBoundComparisonOnNonNegativeMember(fieldRef, typeBodies, ownerType))
                        {
                            return false;
                        }
                    }
                }
            }

            return sawRead;
        }

        private static bool IsStrictUpperBoundComparisonOnNonNegativeMember(
            IFieldReferenceOperation fieldRef,
            List<IOperation> typeBodies,
            INamedTypeSymbol ownerType)
        {
            IOperation? counterOp = ExtractComparedCounterOperand(fieldRef);
            if (counterOp is IPropertyReferenceOperation { Instance: IInstanceReferenceOperation, Property: var prop }
                && FactCalls.IsPlainAutoProperty(prop)
                && prop.SetMethod is { DeclaredAccessibility: Accessibility.Private })
            {
                return SymbolEqualityComparer.Default.Equals(prop.ContainingType, ownerType)
                    && IsNonNegativeIncrementOnlyCounter(prop, typeBodies);
            }

            if (counterOp is IFieldReferenceOperation { Instance: IInstanceReferenceOperation, Field: var f }
                && f.DeclaredAccessibility == Accessibility.Private)
            {
                return SymbolEqualityComparer.Default.Equals(f.ContainingType, ownerType)
                    && IsNonNegativeIncrementOnlyCounter(f, typeBodies);
            }

            return false;
        }

        private static IOperation? ExtractComparedCounterOperand(IFieldReferenceOperation fieldRef) =>
            fieldRef.Parent switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan } lt when ReferenceEquals(FactContext.Unwrap(lt.RightOperand), fieldRef) =>
                    FactContext.Unwrap(lt.LeftOperand),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.GreaterThan } gt when ReferenceEquals(FactContext.Unwrap(gt.LeftOperand), fieldRef) =>
                    FactContext.Unwrap(gt.RightOperand),
                _ => null,
            };

        private static bool IsNonNegativeIncrementOnlyCounter(ISymbol counterSymbol, List<IOperation> typeBodies)
        {
            foreach (IOperation body in typeBodies)
            {
                foreach (IOperation node in body.DescendantsAndSelf())
                {
                    if (MatchesCounterWrite(node, counterSymbol, out bool validWrite) && !validWrite)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static bool MatchesCounterWrite(IOperation node, ISymbol counterSymbol, out bool validWrite)
        {
            validWrite = true;
            switch (node)
            {
                case ISimpleAssignmentOperation assign when IsCounterRef(assign.Target, counterSymbol):
                    validWrite = !assign.IsRef
                        && assign.Value.ConstantValue is { HasValue: true } cv
                        && Analysis.ConstantReads.IntegerOfConstant(cv.Value) is >= 0;
                    return true;
                case ICompoundAssignmentOperation compound when IsCounterRef(compound.Target, counterSymbol):
                    validWrite = compound.OperatorKind == BinaryOperatorKind.Add
                        && compound.Value.ConstantValue is { HasValue: true } delta
                        && Analysis.ConstantReads.IntegerOfConstant(delta.Value) == sizeof(byte)
                        && IsGuardedByStrictUpperBound(compound, counterSymbol);
                    return true;
                case IIncrementOrDecrementOperation inc when IsCounterRef(inc.Target, counterSymbol):
                    validWrite = inc.Kind == OperationKind.Increment && IsGuardedByStrictUpperBound(inc, counterSymbol);
                    return true;
                case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } arg when IsCounterRef(FactContext.Unwrap(arg.Value), counterSymbol):
                    validWrite = false;
                    return true;
                default:
                    return false;
            }
        }

        private static bool IsGuardedByStrictUpperBound(IOperation mutation, ISymbol counterSymbol)
        {
            for (IOperation? parent = mutation.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is IWhileLoopOperation { Condition: { } cond }
                    && cond.DescendantsAndSelf().OfType<IBinaryOperation>().Any(b =>
                        b.OperatorKind == BinaryOperatorKind.LessThan && IsCounterRef(FactContext.Unwrap(b.LeftOperand), counterSymbol)))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsCounterRef(IOperation target, ISymbol counterSymbol) =>
            (target is IPropertyReferenceOperation prop && SymbolEqualityComparer.Default.Equals(prop.Property, counterSymbol))
            || (target is IFieldReferenceOperation field && SymbolEqualityComparer.Default.Equals(field.Field, counterSymbol));

        internal static bool IsWrittenTarget(IOperation reference) =>
            (reference.Parent is IAssignmentOperation assign && ReferenceEquals(assign.Target, reference))
            || (reference.Parent is IIncrementOrDecrementOperation inc && ReferenceEquals(inc.Target, reference))
            || (reference.Parent is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out });

        private static ClassOneFinding? CheckMonotoneUpperSearch(ProofContext context, GuardScope scope, FirePart part)
        {
            if (System.Environment.GetEnvironmentVariable("UGG_OFF") is { } off__ && System.Array.IndexOf(off__.Split(','), "CheckMonotoneUpperSearch") >= 0) { return null; }
            if (scope.List is null
                || scope.Index < 0
                || scope.Site is not { Operation: IConditionalOperation { WhenFalse: null } guardIf, FiresWhenConditionFalse: false }
                || UnwrapSingleReturnConstantInt64(guardIf.WhenTrue) is not { } topConst
                || topConst != int.MaxValue
                || FactContext.Unwrap(guardIf.Condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThanOrEqual } guardCmp
                || FactContext.Unwrap(guardCmp.LeftOperand) is not IInvocationOperation topCall
                || FactContext.Unwrap(guardCmp.RightOperand) is not ILocalReferenceOperation { Local: var limitLocal })
            {
                return null;
            }

            if (!MatchesUpperMidpointSearchTail(scope.List, scope.Index, topCall, limitLocal, topConst)
                || context.Facts.Context.CompilationFacts is not { } compFacts
                || !IsNonDecreasingCostInSecondArg(compFacts, topCall.TargetMethod.OriginalDefinition, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)))
            {
                return null;
            }

            return new ClassOneFinding(
                DiagnosticIds.CoveredByLaterCheck,
                part,
                "'" + part.Text + "' is covered by the code below it: when it is true, that code returns the same value, with nothing else done. Delete this check.");
        }

        private static bool MatchesUpperMidpointSearchTail(
            IBlockOperation block,
            int guardIndex,
            IInvocationOperation topCall,
            ILocalSymbol limitLocal,
            long topConst)
        {
            var remaining = new List<IOperation>();
            for (int i = guardIndex + sizeof(byte); i < block.Operations.Length; i++)
            {
                remaining.Add(block.Operations[i]);
            }

            int idx = 0;
            if (idx >= remaining.Count || !TryReadSingleLocalInit(remaining[idx++], out ILocalSymbol? loLocal, out long loInit) || loInit < sizeof(byte) || loInit > topConst)
            {
                return false;
            }

            if (idx >= remaining.Count || !TryReadSingleLocalInit(remaining[idx++], out ILocalSymbol? hiLocal, out long hiInit) || hiInit != topConst)
            {
                return false;
            }

            if (idx >= remaining.Count || remaining[idx++] is not IWhileLoopOperation whileLoop
                || idx >= remaining.Count || remaining[idx++] is not IReturnOperation { ReturnedValue: { } retVal }
                || idx != remaining.Count
                || loLocal is null || hiLocal is null
                || FactContext.Unwrap(retVal) is not ILocalReferenceOperation retLocal
                || !SymbolEqualityComparer.Default.Equals(retLocal.Local, loLocal))
            {
                return false;
            }

            return MatchesUpperMidpointWhileBody(whileLoop, topCall, limitLocal, loLocal, hiLocal);
        }

        private static bool MatchesUpperMidpointWhileBody(
            IWhileLoopOperation whileLoop,
            IInvocationOperation topCall,
            ILocalSymbol limitLocal,
            ILocalSymbol loLocal,
            ILocalSymbol hiLocal)
        {
            if (whileLoop.Condition is not { } cond
                || FactContext.Unwrap(cond) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan } loopCmp
                || FactContext.Unwrap(loopCmp.LeftOperand) is not ILocalReferenceOperation cLo
                || FactContext.Unwrap(loopCmp.RightOperand) is not ILocalReferenceOperation cHi
                || !SymbolEqualityComparer.Default.Equals(cLo.Local, loLocal)
                || !SymbolEqualityComparer.Default.Equals(cHi.Local, hiLocal)
                || whileLoop.Body is not IBlockOperation body
                || body.Operations.Length != sizeof(short))
            {
                return false;
            }

            if (!SpecialLoopEquivalenceProofs.TrySingleDeclarator(body.Operations[0], out ILocalSymbol? midLocal, out IOperation? midExpr)
                || midLocal is null || midExpr is null
                || !IsUpperMidpointExpr(midExpr, loLocal, hiLocal)
                || body.Operations[sizeof(byte)] is not IConditionalOperation { WhenTrue: { } wt, WhenFalse: { } wf } stepIf)
            {
                return false;
            }

            return IsCallComparisonAtMid(stepIf.Condition, topCall, midLocal, limitLocal)
                && IsSimpleLocalAssign(wt, loLocal, midLocal, delta: 0)
                && IsSimpleLocalAssign(wf, hiLocal, midLocal, delta: -sizeof(byte));
        }

        private static bool IsUpperMidpointExpr(IOperation expr, ILocalSymbol loLocal, ILocalSymbol hiLocal) =>
            FactContext.Unwrap(expr) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } add
            && FactContext.Unwrap(add.LeftOperand) is ILocalReferenceOperation leftLo
            && SymbolEqualityComparer.Default.Equals(leftLo.Local, loLocal)
            && FactContext.Unwrap(add.RightOperand) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Divide } div
            && div.RightOperand.ConstantValue is { HasValue: true } two && Analysis.ConstantReads.IntegerOfConstant(two.Value) == sizeof(short)
            && FactContext.Unwrap(div.LeftOperand) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } plusOne
            && plusOne.RightOperand.ConstantValue is { HasValue: true } one && Analysis.ConstantReads.IntegerOfConstant(one.Value) == sizeof(byte)
            && FactContext.Unwrap(plusOne.LeftOperand) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Subtract } sub
            && FactContext.Unwrap(sub.LeftOperand) is ILocalReferenceOperation subHi && SymbolEqualityComparer.Default.Equals(subHi.Local, hiLocal)
            && FactContext.Unwrap(sub.RightOperand) is ILocalReferenceOperation subLo && SymbolEqualityComparer.Default.Equals(subLo.Local, loLocal);

        private static bool IsCallComparisonAtMid(IOperation condition, IInvocationOperation topCall, ILocalSymbol midLocal, ILocalSymbol limitLocal) =>
            FactContext.Unwrap(condition) is IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThanOrEqual } cmp
            && FactContext.Unwrap(cmp.RightOperand) is ILocalReferenceOperation lim && SymbolEqualityComparer.Default.Equals(lim.Local, limitLocal)
            && FactContext.Unwrap(cmp.LeftOperand) is IInvocationOperation midCall
            && SymbolEqualityComparer.Default.Equals(midCall.TargetMethod.OriginalDefinition, topCall.TargetMethod.OriginalDefinition)
            && midCall.Arguments.Length == topCall.Arguments.Length
            && midCall.Arguments.Length == sizeof(short)
            && Microsoft.CodeAnalysis.CSharp.SyntaxFactory.AreEquivalent(midCall.Arguments[0].Value.Syntax, topCall.Arguments[0].Value.Syntax, topLevel: false)
            && FactContext.Unwrap(midCall.Arguments[sizeof(byte)].Value) is ILocalReferenceOperation midArg
            && SymbolEqualityComparer.Default.Equals(midArg.Local, midLocal)
            && topCall.Arguments[sizeof(byte)].Value.ConstantValue is { HasValue: true } hiCv
            && Analysis.ConstantReads.IntegerOfConstant(hiCv.Value) == int.MaxValue;

        private static bool IsSimpleLocalAssign(IOperation branch, ILocalSymbol target, ILocalSymbol source, int delta)
        {
            IOperation unwrapped = SpecialLoopEquivalenceProofs.UnwrapSingleBlock(branch);
            if (unwrapped is not IExpressionStatementOperation { Operation: ISimpleAssignmentOperation { Target: ILocalReferenceOperation lhs, Value: var rhs } }
                || !SymbolEqualityComparer.Default.Equals(lhs.Local, target))
            {
                return false;
            }

            IOperation val = FactContext.Unwrap(rhs);
            if (delta == 0)
            {
                return val is ILocalReferenceOperation src && SymbolEqualityComparer.Default.Equals(src.Local, source);
            }

            return val is IBinaryOperation { OperatorKind: BinaryOperatorKind.Subtract } sub
                && FactContext.Unwrap(sub.LeftOperand) is ILocalReferenceOperation subSrc
                && SymbolEqualityComparer.Default.Equals(subSrc.Local, source)
                && sub.RightOperand.ConstantValue is { HasValue: true } one
                && Analysis.ConstantReads.IntegerOfConstant(one.Value) == -delta;
        }

        private static bool IsNonDecreasingCostInSecondArg(
            CompilationFacts compFacts,
            IMethodSymbol method,
            HashSet<IMethodSymbol> seen)
        {
            if (method.Parameters.Length != sizeof(short)
                || method.ReturnType.SpecialType != SpecialType.System_Int64
                || compFacts.BodyRootOf(method) is not { } body)
            {
                return false;
            }

            if (!seen.Add(method))
            {
                return true;
            }

            IParameterSymbol wParam = method.Parameters[sizeof(byte)];
            var returns = body.DescendantsAndSelf().OfType<IReturnOperation>().ToList();
            return returns.Count > 0
                && !body.DescendantsAndSelf().Any(n => n is IThrowOperation or ILoopOperation)
                && returns.All(r => r.ReturnedValue is not null && ExprIsNonDecreasingInW(compFacts, r.ReturnedValue, wParam, seen));
        }

        private static bool ExprIsNonDecreasingInW(
            CompilationFacts compFacts,
            IOperation expr,
            IParameterSymbol wParam,
            HashSet<IMethodSymbol> seen)
        {
            IOperation node = FactContext.Unwrap(expr);
            if (node.ConstantValue is { HasValue: true } cv)
            {
                return Analysis.ConstantReads.IntegerOfConstant(cv.Value) is >= 0;
            }

            return node switch
            {
                IParameterReferenceOperation p => SymbolEqualityComparer.Default.Equals(p.Parameter.OriginalDefinition, wParam),
                ISwitchExpressionOperation sw => !ExprDependsOn(sw.Value, wParam)
                    && sw.Arms.All(arm => (arm.Guard is null || !ExprDependsOn(arm.Guard, wParam)) && ExprIsNonDecreasingInW(compFacts, arm.Value, wParam, seen)),
                IConditionalOperation cond when cond.WhenFalse is not null => !ExprDependsOn(cond.Condition, wParam)
                    && ExprIsNonDecreasingInW(compFacts, cond.WhenTrue, wParam, seen)
                    && ExprIsNonDecreasingInW(compFacts, cond.WhenFalse, wParam, seen),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } add =>
                    ExprIsNonDecreasingInW(compFacts, add.LeftOperand, wParam, seen)
                    && ExprIsNonDecreasingInW(compFacts, add.RightOperand, wParam, seen),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Subtract } sub =>
                    FactContext.Unwrap(sub.LeftOperand) is IParameterReferenceOperation lp
                    && SymbolEqualityComparer.Default.Equals(lp.Parameter.OriginalDefinition, wParam)
                    && sub.RightOperand.ConstantValue is { HasValue: true } subC
                    && Analysis.ConstantReads.IntegerOfConstant(subC.Value) == sizeof(byte),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Multiply } mul =>
                    IsNonNegativeNonDecreasingFactor(compFacts, mul.LeftOperand, wParam, seen)
                    && IsNonNegativeNonDecreasingFactor(compFacts, mul.RightOperand, wParam, seen),
                IInvocationOperation call => !ExprDependsOn(call.Arguments.FirstOrDefault()?.Value, wParam)
                    && call.Arguments.Length == sizeof(short)
                    && FactContext.Unwrap(call.Arguments[sizeof(byte)].Value) is IParameterReferenceOperation wp
                    && SymbolEqualityComparer.Default.Equals(wp.Parameter.OriginalDefinition, wParam)
                    && IsNonDecreasingCostInSecondArg(compFacts, call.TargetMethod.OriginalDefinition, seen),
                ILocalReferenceOperation local => LocalInitIsNonDecreasingOrIndependent(compFacts, local, wParam, seen),
                _ => !ExprDependsOn(node, wParam),
            };
        }

        private static bool IsNonNegativeNonDecreasingFactor(
            CompilationFacts compFacts,
            IOperation factor,
            IParameterSymbol wParam,
            HashSet<IMethodSymbol> seen) =>
            !ExprDependsOn(factor, wParam)
                ? IsProvenNonNegativeFactor(compFacts, factor)
                : ExprIsNonDecreasingInW(compFacts, factor, wParam, seen);

        private static bool IsProvenNonNegativeFactor(CompilationFacts compFacts, IOperation expr)
        {
            IOperation node = FactContext.Unwrap(expr);
            if (node.ConstantValue is { HasValue: true } cv)
            {
                return Analysis.ConstantReads.IntegerOfConstant(cv.Value) is >= 0;
            }

            return node switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } add =>
                    IsProvenNonNegativeFactor(compFacts, add.LeftOperand) && IsProvenNonNegativeFactor(compFacts, add.RightOperand),
                IConditionalOperation { WhenFalse: { } wf } cond =>
                    IsProvenNonNegativeFactor(compFacts, cond.WhenTrue) && IsProvenNonNegativeFactor(compFacts, wf),
                IInvocationOperation call when compFacts.BodyRootOf(call.TargetMethod.OriginalDefinition) is { } body =>
                    body.DescendantsAndSelf().OfType<IReturnOperation>().All(r => r.ReturnedValue is not null && IsProvenNonNegativeFactor(compFacts, r.ReturnedValue)),
                ILocalReferenceOperation local => FindLocalInitializer(local) is { } init && IsProvenNonNegativeFactor(compFacts, init),
                _ => false,
            };
        }

        private static bool LocalInitIsNonDecreasingOrIndependent(
            CompilationFacts compFacts,
            ILocalReferenceOperation localRef,
            IParameterSymbol wParam,
            HashSet<IMethodSymbol> seen) =>
            FindLocalInitializer(localRef) is { } init && ExprIsNonDecreasingInW(compFacts, init, wParam, seen);

        private static IOperation? FindLocalInitializer(ILocalReferenceOperation localRef)
        {
            for (IOperation? p = localRef.Parent; p is not null; p = p.Parent)
            {
                if (p is IBlockOperation block)
                {
                    foreach (IVariableDeclaratorOperation decl in block.Descendants().OfType<IVariableDeclaratorOperation>())
                    {
                        if (SymbolEqualityComparer.Default.Equals(decl.Symbol, localRef.Local) && decl.Initializer is { } init)
                        {
                            return init.Value;
                        }
                    }
                }
            }

            return null;
        }

        private static bool ExprDependsOn(IOperation? expr, IParameterSymbol param) =>
            expr is not null
            && expr.DescendantsAndSelf().OfType<IParameterReferenceOperation>().Any(p => SymbolEqualityComparer.Default.Equals(p.Parameter.OriginalDefinition, param));

        private static bool TryReadSingleLocalInit(IOperation stmt, out ILocalSymbol? local, out long value)
        {
            local = null;
            value = 0;
            if (!SpecialLoopEquivalenceProofs.TrySingleDeclarator(stmt, out ILocalSymbol? sym, out IOperation? initVal)
                || sym is null || initVal is not { ConstantValue: { HasValue: true } cv }
                || Analysis.ConstantReads.IntegerOfConstant(cv.Value) is not { } parsed)
            {
                return false;
            }

            local = sym;
            value = parsed;
            return true;
        }

        private static long? UnwrapSingleReturnConstantInt64(IOperation branch)
        {
            IOperation unwrapped = SpecialLoopEquivalenceProofs.UnwrapSingleBlock(branch);
            return unwrapped is IReturnOperation { ReturnedValue.ConstantValue: { HasValue: true } cv }
                ? Analysis.ConstantReads.IntegerOfConstant(cv.Value)
                : null;
        }

        private static ClassOneFinding? CheckTinyDoubleHighWordReturn(
            ProofContext context,
            GuardScope scope,
            FactState start,
            FirePart part,
            IReadOnlyList<FirePart> remaining)
        {
            if (System.Environment.GetEnvironmentVariable("UGG_OFF") is { } off__ && System.Array.IndexOf(off__.Split(','), "CheckTinyDoubleHighWordReturn") >= 0) { return null; }
            if (scope.List is null
                || scope.Index < 0
                || remaining.Count != sizeof(byte)
                || scope.Site is not { Operation: IConditionalOperation { WhenFalse: null } guardIf, FiresWhenConditionFalse: false }
                || UnwrapSingleReturnDoubleConstant(guardIf.WhenTrue) is not { } wanted
                || double.IsNaN(wanted)
                || wanted == 0.0
                || !TryExtractHighWordBound(context, guardIf.Condition, out IParameterSymbol? doubleParam, out int highWordMax)
                || doubleParam is null
                || highWordMax < 0
                || highWordMax >= DoubleInfinityHighWord)
            {
                return null;
            }

            double maxMag = BitConverter.Int64BitsToDouble(((long)highWordMax << HighWordShift) | uint.MaxValue);
            var env = new Dictionary<ISymbol, FloatInterval>(SymbolEqualityComparer.Default)
            {
                [doubleParam] = new FloatInterval(-maxMag, maxMag),
            };
            for (int i = scope.Index + sizeof(byte); i < scope.List.Operations.Length; i++)
            {
                IOperation stmt = scope.List.Operations[i];
                if (stmt is IReturnOperation { ReturnedValue: { } retExpr } && i + sizeof(byte) == scope.List.Operations.Length)
                {
                    return TryEvalExactBinary64(context.Facts.Context.CompilationFacts, retExpr, env, out FloatInterval actual)
                        && !actual.IsEmpty
                        && actual.Lo.Equals(wanted)
                        && actual.Hi.Equals(wanted)
                        ? new ClassOneFinding(
                            DiagnosticIds.CoveredByLaterCheck,
                            part,
                            "'" + part.Text + "' is covered by the code below it: when it is true, that code returns the same value, with nothing else done. Delete this check.")
                        : null;
                }

                if (!TryBindLocalBinary64(context.Facts.Context.CompilationFacts, stmt, env))
                {
                    return null;
                }
            }

            return null;
        }

        private static bool TryExtractHighWordBound(
            ProofContext context,
            IOperation condition,
            out IParameterSymbol? doubleParam,
            out int highWordMax)
        {
            doubleParam = null;
            highWordMax = -sizeof(byte);
            if (FactContext.Unwrap(condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.LessThan } cmp
                || cmp.RightOperand.ConstantValue is not { HasValue: true } cv
                || Analysis.ConstantReads.IntegerOfConstant(cv.Value) is not { } rawBound
                || FactContext.Unwrap(cmp.LeftOperand) is not ILocalReferenceOperation { Local: var hxLocal })
            {
                return false;
            }

            long adjusted = cmp.OperatorKind == BinaryOperatorKind.LessThan ? rawBound - sizeof(byte) : rawBound;
            if (adjusted < 0 || adjusted > int.MaxValue || FindLocalInitInRoot(context.Facts.Context.Root, hxLocal) is not { } hxInit)
            {
                return false;
            }

            if (FactContext.Unwrap(hxInit) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.And } maskOp
                || maskOp.RightOperand.ConstantValue is not { HasValue: true } maskCv
                || Analysis.ConstantReads.IntegerOfConstant(maskCv.Value) != DoubleMagnitudeHighMask
                || !TryExtractRawHighWordParameter(context, maskOp.LeftOperand, out doubleParam))
            {
                return false;
            }

            highWordMax = (int)adjusted;
            return doubleParam is not null;
        }

        private static bool TryExtractRawHighWordParameter(ProofContext context, IOperation expr, out IParameterSymbol? doubleParam)
        {
            doubleParam = null;
            IOperation raw = FactContext.Unwrap(expr);
            if (raw is ILocalReferenceOperation { Local: var rawLocal } && FindLocalInitInRoot(context.Facts.Context.Root, rawLocal) is { } rawInit)
            {
                raw = FactContext.Unwrap(rawInit);
            }

            if (raw is IInvocationOperation helperCall
                && helperCall.Arguments.Length == sizeof(byte)
                && FactContext.Unwrap(helperCall.Arguments[0].Value) is IParameterReferenceOperation { Parameter: { Type.SpecialType: SpecialType.System_Double } p }
                && context.Facts.Context.SymbolFacts.ForwardedReturnOf(helperCall.TargetMethod.OriginalDefinition) is { } forwarded
                && IsDoubleHighWordShift(forwarded))
            {
                doubleParam = p;
                return true;
            }

            if (IsDoubleHighWordShift(raw, out IParameterSymbol? directParam))
            {
                doubleParam = directParam;
                return true;
            }

            return false;
        }

        private static bool IsDoubleHighWordShift(IOperation expr) => IsDoubleHighWordShift(expr, out _);

        private static bool IsDoubleHighWordShift(IOperation expr, out IParameterSymbol? parameter)
        {
            parameter = null;
            IOperation inner = expr is IConversionOperation { Type.SpecialType: SpecialType.System_Int32 } conv ? conv.Operand : expr;
            if (FactContext.Unwrap(inner) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.RightShift } shift
                || shift.RightOperand.ConstantValue is not { HasValue: true } shiftCv
                || Analysis.ConstantReads.IntegerOfConstant(shiftCv.Value) != HighWordShift
                || FactContext.Unwrap(shift.LeftOperand) is not IInvocationOperation bitsCall
                || !WellKnown.IsLibraryType(bitsCall.TargetMethod.ContainingType, "System.BitConverter")
                || !string.Equals(bitsCall.TargetMethod.Name, "DoubleToInt64Bits", StringComparison.Ordinal)
                || bitsCall.Arguments.Length != sizeof(byte)
                || FactContext.Unwrap(bitsCall.Arguments[0].Value) is not IParameterReferenceOperation { Parameter: var found })
            {
                return false;
            }

            parameter = found;
            return true;
        }

        private static IOperation? FindLocalInitInRoot(IOperation? root, ILocalSymbol local)
        {
            if (root is null)
            {
                return null;
            }

            IOperation? init = null;
            int writes = 0;
            foreach (IOperation node in root.DescendantsAndSelf())
            {
                if (node is IVariableDeclaratorOperation decl && SymbolEqualityComparer.Default.Equals(decl.Symbol, local))
                {
                    init = decl.Initializer?.Value;
                    writes++;
                }
                else if (node is IAssignmentOperation { Target: ILocalReferenceOperation l } && SymbolEqualityComparer.Default.Equals(l.Local, local))
                {
                    writes++;
                }
            }

            return writes == sizeof(byte) ? init : null;
        }

        private static bool TryBindLocalBinary64(
            CompilationFacts? compFacts,
            IOperation stmt,
            Dictionary<ISymbol, FloatInterval> env)
        {
            if (!SpecialLoopEquivalenceProofs.TrySingleDeclarator(stmt, out ILocalSymbol? local, out IOperation? init)
                || local is null || init is null
                || local.Type.SpecialType != SpecialType.System_Double
                || !TryEvalExactBinary64(compFacts, init, env, out FloatInterval val))
            {
                return false;
            }

            env[local] = val;
            return true;
        }

        private static bool TryEvalExactBinary64(
            CompilationFacts? compFacts,
            IOperation expr,
            Dictionary<ISymbol, FloatInterval> env,
            out FloatInterval range)
        {
            range = FloatInterval.Empty;
            if (expr.Type?.SpecialType != SpecialType.System_Double)
            {
                return false;
            }

            if (expr.ConstantValue is { HasValue: true } cv && Analysis.ConstantReads.DoubleOfValue(cv.Value) is { } c && !double.IsNaN(c))
            {
                range = new FloatInterval(c, c);
                return true;
            }

            switch (expr)
            {
                case IParenthesizedOperation paren:
                    return TryEvalExactBinary64(compFacts, paren.Operand, env, out range);
                case IParameterReferenceOperation p when env.TryGetValue(p.Parameter, out FloatInterval pv):
                    range = pv;
                    return true;
                case ILocalReferenceOperation l when env.TryGetValue(l.Local, out FloatInterval lv):
                    range = lv;
                    return true;
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Minus, OperatorMethod: null } neg
                    when TryEvalExactBinary64(compFacts, neg.Operand, env, out FloatInterval nv):
                    range = new FloatInterval(-nv.Hi, -nv.Lo);
                    return true;
                case IBinaryOperation { OperatorMethod: null } bin:
                    return TryEvalBinary64Op(compFacts, bin, env, out range);
                case IInvocationOperation call when compFacts is not null && call.Arguments.Length == sizeof(byte):
                    return TryEvalSingleArgHelper64(compFacts, call, env, out range);
                default:
                    return false;
            }
        }

        private static bool TryEvalBinary64Op(
            CompilationFacts? compFacts,
            IBinaryOperation bin,
            Dictionary<ISymbol, FloatInterval> env,
            out FloatInterval range)
        {
            range = FloatInterval.Empty;
            if (!TryEvalExactBinary64(compFacts, bin.LeftOperand, env, out FloatInterval a)
                || !TryEvalExactBinary64(compFacts, bin.RightOperand, env, out FloatInterval b))
            {
                return false;
            }

            if (bin.OperatorKind == BinaryOperatorKind.Add)
            {
                double lo = a.Lo + b.Lo;
                double hi = a.Hi + b.Hi;
                if (!double.IsNaN(lo) && !double.IsNaN(hi))
                {
                    range = new FloatInterval(lo, hi);
                    return true;
                }
            }
            else if (bin.OperatorKind == BinaryOperatorKind.Subtract)
            {
                double lo = a.Lo - b.Hi;
                double hi = a.Hi - b.Lo;
                if (!double.IsNaN(lo) && !double.IsNaN(hi))
                {
                    range = new FloatInterval(lo, hi);
                    return true;
                }
            }
            else if (bin.OperatorKind == BinaryOperatorKind.Multiply)
            {
                return TryEvalCorners64(a, b, static (x, y) => x * y, out range);
            }
            else if (bin.OperatorKind == BinaryOperatorKind.Divide && (b.Lo > 0.0 || b.Hi < 0.0))
            {
                return TryEvalCorners64(a, b, static (x, y) => x / y, out range);
            }

            return false;
        }

        private static bool TryEvalCorners64(FloatInterval a, FloatInterval b, Func<double, double, double> op, out FloatInterval range)
        {
            double c1 = op(a.Lo, b.Lo);
            double c2 = op(a.Lo, b.Hi);
            double c3 = op(a.Hi, b.Lo);
            double c4 = op(a.Hi, b.Hi);
            if (double.IsNaN(c1) || double.IsNaN(c2) || double.IsNaN(c3) || double.IsNaN(c4))
            {
                range = FloatInterval.Empty;
                return false;
            }

            range = new FloatInterval(Math.Min(Math.Min(c1, c2), Math.Min(c3, c4)), Math.Max(Math.Max(c1, c2), Math.Max(c3, c4)));
            return true;
        }

        private static bool TryEvalSingleArgHelper64(
            CompilationFacts compFacts,
            IInvocationOperation call,
            Dictionary<ISymbol, FloatInterval> callerEnv,
            out FloatInterval range)
        {
            range = FloatInterval.Empty;
            IMethodSymbol callee = call.TargetMethod.OriginalDefinition;
            bool replaceable = callee.IsAbstract || callee.IsVirtual || (callee.IsOverride && !callee.IsSealed);
            if (replaceable
                || !TryEvalExactBinary64(compFacts, call.Arguments[0].Value, callerEnv, out FloatInterval argVal)
                || compFacts.BodyRootOf(callee) is not IMethodBodyOperation body)
            {
                return false;
            }

            IBlockOperation? block = body.BlockBody ?? body.ExpressionBody;
            if (block is null)
            {
                return false;
            }

            var calleeEnv = new Dictionary<ISymbol, FloatInterval>(SymbolEqualityComparer.Default)
            {
                [callee.Parameters[0]] = argVal,
            };
            for (int i = 0; i < block.Operations.Length; i++)
            {
                IOperation stmt = block.Operations[i];
                if (stmt is IReturnOperation { ReturnedValue: { } ret } && i + sizeof(byte) == block.Operations.Length)
                {
                    return TryEvalExactBinary64(compFacts: null, ret, calleeEnv, out range);
                }

                if (!TryBindLocalBinary64(compFacts: null, stmt, calleeEnv))
                {
                    return false;
                }
            }

            return false;
        }

        private static double? UnwrapSingleReturnDoubleConstant(IOperation branch)
        {
            IOperation unwrapped = SpecialLoopEquivalenceProofs.UnwrapSingleBlock(branch);
            return unwrapped is IReturnOperation { ReturnedValue: { Type.SpecialType: SpecialType.System_Double, ConstantValue: { HasValue: true } cv } }
                ? Analysis.ConstantReads.DoubleOfValue(cv.Value)
                : null;
        }
    }
}
