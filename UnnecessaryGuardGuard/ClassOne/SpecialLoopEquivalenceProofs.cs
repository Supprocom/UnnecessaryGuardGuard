using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// Structural loop-body and paired-invariant exit-equivalence proofs for Class 1 guards.
    /// </summary>
    internal static class SpecialLoopEquivalenceProofs
    {
        public static ClassOneFinding? Check(ProofContext context, GuardScope scope, FactState start, FirePart part) =>
            CheckZeroBitmaskContinue(context, scope, start, part)
            ?? CheckDirectoryWalkBreak(context, scope, part)
            ?? CheckEmptyFilterWalkerSkip(context, scope, part)
            ?? CheckStructZeroFieldContinue(context, scope, part)
            ?? CheckNullPointerPairedZeroCountReturn(context, scope, part);

        private static ClassOneFinding? CheckZeroBitmaskContinue(ProofContext context, GuardScope scope, FactState start, FirePart part)
        {
            if (System.Environment.GetEnvironmentVariable("UGG_OFF") is { } off__ && System.Array.IndexOf(off__.Split(','), "CheckZeroBitmaskContinue") >= 0) { return null; }
            if (scope.List is null
                || scope.Index < 0
                || scope.Site is not { Operation: IConditionalOperation { WhenFalse: null } guardIf, FiresWhenConditionFalse: false }
                || !IsSingleBranch(guardIf.WhenTrue, BranchKind.Continue))
            {
                return null;
            }

            bool proven = IsZeroUnalignedBlockContinue(context, scope, guardIf.Condition)
                || IsZeroVectorMaskTallyContinue(context, scope, start, guardIf.Condition);
            return proven
                ? new ClassOneFinding(
                    DiagnosticIds.CoveredByLaterCheck,
                    part,
                    "'" + part.Text + "' is covered by the code below it: when it is true, that code goes on to the next element without doing anything too. Delete this check.")
                : null;
        }

        private static bool IsZeroUnalignedBlockContinue(ProofContext context, GuardScope scope, IOperation condition)
        {
            if (scope.List is null
                || FactContext.Unwrap(condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } eq
                || !IsZeroConstant(eq.RightOperand)
                || !TryMatchFourUlongUnalignedOr(eq.LeftOperand, out ILocalSymbol? blockRefLocal)
                || blockRefLocal is null
                || !TryResolveRefAddBase(scope.List, scope.Index, blockRefLocal, out ILocalSymbol? baseRefLocal, out ILocalSymbol? baseOffsetLocal)
                || baseRefLocal is null || baseOffsetLocal is null)
            {
                return false;
            }

            var allowedLocals = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
            for (int i = scope.Index + sizeof(byte); i < scope.List.Operations.Length; i++)
            {
                IOperation stmt = scope.List.Operations[i];
                if (i + sizeof(byte) == scope.List.Operations.Length)
                {
                    return IsSumOfZeroPreservingMaskCalls(context, stmt, baseRefLocal, baseOffsetLocal, allowedLocals);
                }

                if (!IsQuietVectorLoadSetupOrLoop(stmt, allowedLocals))
                {
                    return false;
                }
            }

            return false;
        }

        private static bool TryMatchFourUlongUnalignedOr(IOperation expr, out ILocalSymbol? blockRefLocal)
        {
            blockRefLocal = null;
            var offsets = new HashSet<long>();
            if (!CollectUlongReadOffsets(FactContext.Unwrap(expr), ref blockRefLocal, offsets))
            {
                return false;
            }

            long step = sizeof(ulong);
            return blockRefLocal is not null
                && offsets.Count == sizeof(int)
                && offsets.Contains(0)
                && offsets.Contains(step)
                && offsets.Contains(step + step)
                && offsets.Contains(step + step + step);
        }

        private static bool CollectUlongReadOffsets(IOperation expr, ref ILocalSymbol? refLocal, HashSet<long> offsets)
        {
            if (expr is IBinaryOperation { OperatorKind: BinaryOperatorKind.Or } orOp)
            {
                return CollectUlongReadOffsets(FactContext.Unwrap(orOp.LeftOperand), ref refLocal, offsets)
                    && CollectUlongReadOffsets(FactContext.Unwrap(orOp.RightOperand), ref refLocal, offsets);
            }

            if (expr is not IInvocationOperation readCall
                || !WellKnown.IsLibraryType(readCall.TargetMethod.ContainingType, "System.Runtime.CompilerServices.Unsafe")
                || !string.Equals(readCall.TargetMethod.Name, "ReadUnaligned", StringComparison.Ordinal)
                || readCall.TargetMethod.TypeArguments.Length != sizeof(byte) || readCall.TargetMethod.TypeArguments[0].SpecialType != SpecialType.System_UInt64
                || readCall.Arguments.Length != sizeof(byte))
            {
                return false;
            }

            IOperation arg = FactContext.Unwrap(readCall.Arguments[0].Value);
            if (arg is ILocalReferenceOperation directLocal)
            {
                if (refLocal is not null && !SymbolEqualityComparer.Default.Equals(refLocal, directLocal.Local))
                {
                    return false;
                }

                refLocal = directLocal.Local;
                offsets.Add(0);
                return true;
            }

            if (arg is IInvocationOperation addCall
                && WellKnown.IsLibraryType(addCall.TargetMethod.ContainingType, "System.Runtime.CompilerServices.Unsafe")
                && string.Equals(addCall.TargetMethod.Name, "Add", StringComparison.Ordinal)
                && addCall.Arguments.Length == sizeof(short)
                && FactContext.Unwrap(addCall.Arguments[0].Value) is ILocalReferenceOperation baseLocal
                && addCall.Arguments[sizeof(byte)].Value.ConstantValue is { HasValue: true } offCv
                && Analysis.ConstantReads.IntegerOfConstant(offCv.Value) is { } off)
            {
                if (refLocal is not null && !SymbolEqualityComparer.Default.Equals(refLocal, baseLocal.Local))
                {
                    return false;
                }

                refLocal = baseLocal.Local;
                offsets.Add(off);
                return true;
            }

            return false;
        }

        private static bool TryResolveRefAddBase(
            IBlockOperation block,
            int guardIndex,
            ILocalSymbol blockRefLocal,
            out ILocalSymbol? baseRefLocal,
            out ILocalSymbol? baseOffsetLocal)
        {
            baseRefLocal = null;
            baseOffsetLocal = null;
            for (int i = 0; i < guardIndex; i++)
            {
                if (TrySingleDeclarator(block.Operations[i], out ILocalSymbol? sym, out IOperation? init) && sym is not null && init is not null
                    && SymbolEqualityComparer.Default.Equals(sym, blockRefLocal)
                    && FactContext.Unwrap(init) is IInvocationOperation addCall
                    && WellKnown.IsLibraryType(addCall.TargetMethod.ContainingType, "System.Runtime.CompilerServices.Unsafe")
                    && string.Equals(addCall.TargetMethod.Name, "Add", StringComparison.Ordinal)
                    && addCall.Arguments.Length == sizeof(short)
                    && FactContext.Unwrap(addCall.Arguments[0].Value) is ILocalReferenceOperation bRef
                    && FactContext.Unwrap(addCall.Arguments[sizeof(byte)].Value) is ILocalReferenceOperation bOff)
                {
                    baseRefLocal = bRef.Local;
                    baseOffsetLocal = bOff.Local;
                    return true;
                }
            }

            return false;
        }

        private static bool IsQuietVectorLoadSetupOrLoop(IOperation stmt, HashSet<ILocalSymbol> allowedLocals)
        {
            if (stmt is IVariableDeclarationGroupOperation declGroup)
            {
                foreach (IVariableDeclaratorOperation d in declGroup.Declarations.SelectMany(static g => g.Declarators))
                {
                    if (d.Initializer is { } init && !IsPureLocalArithmeticOrDefault(init.Value))
                    {
                        return false;
                    }

                    allowedLocals.Add(d.Symbol);
                }

                return true;
            }

            if (stmt is not IForLoopOperation { Condition: { } cond } forLoop
                || forLoop.Before.Length != sizeof(byte)
                || !TrySingleDeclarator(forLoop.Before[0], out ILocalSymbol? idx, out IOperation? idxInit)
                || idx is null || idxInit is null || !IsZeroConstant(idxInit)
                || FactContext.Unwrap(cond) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan } lt
                || FactContext.Unwrap(lt.LeftOperand) is not ILocalReferenceOperation ltIdx
                || !SymbolEqualityComparer.Default.Equals(ltIdx.Local, idx))
            {
                return false;
            }

            allowedLocals.Add(idx);
            return forLoop.AtLoopBottom.All(step => IsAllowedVectorLoadNode(step, allowedLocals))
                && forLoop.Body.DescendantsAndSelf().All(node => IsAllowedVectorLoadNode(node, allowedLocals));
        }

        private static bool IsPureLocalArithmeticOrDefault(IOperation expr) =>
            expr.DescendantsAndSelf().All(static n =>
                n is IDefaultValueOperation or ILiteralOperation or ILocalReferenceOperation or IParameterReferenceOperation
                or IConversionOperation { IsChecked: false } or IBinaryOperation { IsChecked: false });

        private static bool IsAllowedVectorLoadNode(IOperation node, HashSet<ILocalSymbol> allowedLocals) =>
            node switch
            {
                IBlockOperation or IExpressionStatementOperation or ILiteralOperation or ILocalReferenceOperation or IParameterReferenceOperation
                    or IArgumentOperation { Parameter.RefKind: not RefKind.Out } or IParenthesizedOperation => true,
                IConversionOperation conv => !conv.IsChecked,
                IBinaryOperation bin => !bin.IsChecked,
                IIncrementOrDecrementOperation { IsChecked: false, Target: ILocalReferenceOperation incLoc } => allowedLocals.Contains(incLoc.Local),
                ICompoundAssignmentOperation { IsChecked: false, Target: ILocalReferenceOperation cmpLoc } => allowedLocals.Contains(cmpLoc.Local),
                IInvocationOperation call => WellKnown.IsLibraryType(call.TargetMethod.ContainingType, "System.Runtime.Intrinsics.Vector128")
                    && (string.Equals(call.TargetMethod.Name, "LoadUnsafe", StringComparison.Ordinal) || call.TargetMethod.MethodKind == MethodKind.BuiltinOperator),
                _ => false,
            };

        private static bool IsSumOfZeroPreservingMaskCalls(
            ProofContext context,
            IOperation stmt,
            ILocalSymbol baseRefLocal,
            ILocalSymbol baseOffsetLocal,
            HashSet<ILocalSymbol> allowedLocals)
        {
            if (stmt is not IExpressionStatementOperation { Operation: ICompoundAssignmentOperation { OperatorKind: BinaryOperatorKind.Add, IsChecked: false, Target: ILocalReferenceOperation } addAssign }
                || context.Facts.Context.CompilationFacts is not { } compFacts)
            {
                return false;
            }

            long maxByteWindow = sizeof(ulong) * sizeof(int) - sizeof(uint);
            return AllTermsAreZeroPreservingMaskCalls(compFacts, FactContext.Unwrap(addAssign.Value), baseRefLocal, baseOffsetLocal, maxByteWindow, allowedLocals);
        }

        private static bool AllTermsAreZeroPreservingMaskCalls(
            CompilationFacts compFacts,
            IOperation expr,
            ILocalSymbol baseRefLocal,
            ILocalSymbol baseOffsetLocal,
            long maxOffset,
            HashSet<ILocalSymbol> allowedLocals)
        {
            if (expr is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add, IsChecked: false } sum)
            {
                return AllTermsAreZeroPreservingMaskCalls(compFacts, FactContext.Unwrap(sum.LeftOperand), baseRefLocal, baseOffsetLocal, maxOffset, allowedLocals)
                    && AllTermsAreZeroPreservingMaskCalls(compFacts, FactContext.Unwrap(sum.RightOperand), baseRefLocal, baseOffsetLocal, maxOffset, allowedLocals);
            }

            if (expr is not IInvocationOperation call
                || call.Arguments.Length < sizeof(short)
                || FactContext.Unwrap(call.Arguments[0].Value) is not ILocalReferenceOperation argRef
                || !SymbolEqualityComparer.Default.Equals(argRef.Local, baseRefLocal)
                || !TryExtractBasePlusConst(call.Arguments[sizeof(byte)].Value, baseOffsetLocal, out long byteOff)
                || byteOff < 0 || byteOff > maxOffset || (byteOff % sizeof(uint)) != 0)
            {
                return false;
            }

            for (int i = sizeof(short); i < call.Arguments.Length; i++)
            {
                if (FactContext.Unwrap(call.Arguments[i].Value) is not ILocalReferenceOperation)
                {
                    return false;
                }
            }

            return IsZeroPreservingFourByteHelper(compFacts, call.TargetMethod.OriginalDefinition);
        }

        private static bool TryExtractBasePlusConst(IOperation expr, ILocalSymbol baseLocal, out long offset)
        {
            offset = 0;
            IOperation unwrapped = FactContext.Unwrap(expr);
            if (unwrapped is ILocalReferenceOperation direct && SymbolEqualityComparer.Default.Equals(direct.Local, baseLocal))
            {
                return true;
            }

            if (unwrapped is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add, IsChecked: false } add
                && FactContext.Unwrap(add.LeftOperand) is ILocalReferenceOperation lhs
                && SymbolEqualityComparer.Default.Equals(lhs.Local, baseLocal)
                && add.RightOperand.ConstantValue is { HasValue: true } cv
                && Analysis.ConstantReads.IntegerOfConstant(cv.Value) is { } parsed)
            {
                offset = parsed;
                return true;
            }

            return false;
        }

        private static bool IsZeroPreservingFourByteHelper(CompilationFacts compFacts, IMethodSymbol helper)
        {
            if (compFacts.BodyRootOf(helper) is not IMethodBodyOperation { BlockBody: { } block }
                || helper.Parameters.Length < sizeof(short))
            {
                return false;
            }

            ILocalSymbol? cellLocal = null;
            ILocalSymbol? beforeLocal = null;
            bool sawAndWrite = false;
            bool sawScaledReturn = false;
            foreach (IOperation op in block.Operations)
            {
                if (TrySingleDeclarator(op, out ILocalSymbol? sym, out IOperation? init) && sym is not null && init is not null)
                {
                    MatchFourByteCellOrRead(FactContext.Unwrap(init), sym, helper.Parameters[0], helper.Parameters[sizeof(byte)], ref cellLocal, ref beforeLocal);
                }
                else if (op is IExpressionStatementOperation { Operation: IInvocationOperation wr })
                {
                    if (!IsAndWriteOfBefore(wr, cellLocal, beforeLocal))
                    {
                        return false;
                    }

                    sawAndWrite = true;
                }
                else if (op is IReturnOperation { ReturnedValue: { } ret } && beforeLocal is not null)
                {
                    sawScaledReturn = IsScaledShiftOfBefore(ret, beforeLocal);
                }
            }

            return sawAndWrite && sawScaledReturn;
        }

        private static void MatchFourByteCellOrRead(IOperation u, ILocalSymbol sym, IParameterSymbol refParam, IParameterSymbol offParam, ref ILocalSymbol? cellLocal, ref ILocalSymbol? beforeLocal)
        {
            if (u is IInvocationOperation add && WellKnown.IsLibraryType(add.TargetMethod.ContainingType, "System.Runtime.CompilerServices.Unsafe")
                && string.Equals(add.TargetMethod.Name, "Add", StringComparison.Ordinal)
                && FactContext.Unwrap(add.Arguments[0].Value) is IParameterReferenceOperation rp && SymbolEqualityComparer.Default.Equals(rp.Parameter, refParam)
                && FactContext.Unwrap(add.Arguments[sizeof(byte)].Value) is IParameterReferenceOperation opRef && SymbolEqualityComparer.Default.Equals(opRef.Parameter, offParam))
            {
                cellLocal = sym;
            }
            else if (cellLocal is not null && u is IInvocationOperation rd
                && WellKnown.IsLibraryType(rd.TargetMethod.ContainingType, "System.Runtime.CompilerServices.Unsafe")
                && string.Equals(rd.TargetMethod.Name, "ReadUnaligned", StringComparison.Ordinal)
                && rd.TargetMethod.TypeArguments.Length == sizeof(byte) && rd.TargetMethod.TypeArguments[0].SpecialType == SpecialType.System_UInt32
                && FactContext.Unwrap(rd.Arguments[0].Value) is ILocalReferenceOperation cr && SymbolEqualityComparer.Default.Equals(cr.Local, cellLocal))
            {
                beforeLocal = sym;
            }
        }

        private static bool IsAndWriteOfBefore(IInvocationOperation wr, ILocalSymbol? cellLocal, ILocalSymbol? beforeLocal) =>
            WellKnown.IsLibraryType(wr.TargetMethod.ContainingType, "System.Runtime.CompilerServices.Unsafe")
            && string.Equals(wr.TargetMethod.Name, "WriteUnaligned", StringComparison.Ordinal)
            && cellLocal is not null && beforeLocal is not null
            && FactContext.Unwrap(wr.Arguments[0].Value) is ILocalReferenceOperation wc && SymbolEqualityComparer.Default.Equals(wc.Local, cellLocal)
            && FactContext.Unwrap(wr.Arguments[sizeof(byte)].Value) is IBinaryOperation { OperatorKind: BinaryOperatorKind.And } andOp
            && FactContext.Unwrap(andOp.LeftOperand) is ILocalReferenceOperation wb && SymbolEqualityComparer.Default.Equals(wb.Local, beforeLocal);

        private static bool IsScaledShiftOfBefore(IOperation ret, ILocalSymbol beforeLocal) =>
            FactContext.Unwrap(ret) is IBinaryOperation { OperatorKind: BinaryOperatorKind.RightShift, LeftOperand: var shLeft }
            && FactContext.Unwrap(shLeft) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Multiply } mul
            && FactContext.Unwrap(mul.LeftOperand) is ILocalReferenceOperation rb
            && SymbolEqualityComparer.Default.Equals(rb.Local, beforeLocal);

        private static bool IsZeroVectorMaskTallyContinue(
            ProofContext context,
            GuardScope scope,
            FactState start,
            IOperation condition)
        {
            if (scope.List is null
                || FactContext.Unwrap(condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } eq
                || !IsZeroConstant(eq.RightOperand)
                || FactContext.Unwrap(eq.LeftOperand) is not ILocalReferenceOperation { Local: var maskLocal }
                || !TryFindZeroVectorMaskSources(context, scope.List, scope.Index, maskLocal, out var zeroVecLocals))
            {
                return false;
            }

            var zeroIntLocals = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default) { maskLocal };
            for (int i = scope.Index + sizeof(byte); i < scope.List.Operations.Length; i++)
            {
                if (!IsZeroMaskNoOpStatement(context.Facts, start, scope.List.Operations[i], maskLocal, zeroIntLocals, zeroVecLocals))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool TryFindZeroVectorMaskSources(
            ProofContext context,
            IBlockOperation block,
            int guardIndex,
            ILocalSymbol maskLocal,
            out HashSet<ILocalSymbol> zeroVecLocals)
        {
            var vecs = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
            zeroVecLocals = vecs;
            for (int i = 0; i < guardIndex; i++)
            {
                if (TrySingleDeclarator(block.Operations[i], out ILocalSymbol? sym, out IOperation? init) && sym is not null && init is not null
                    && SymbolEqualityComparer.Default.Equals(sym, maskLocal)
                    && FactContext.Unwrap(init) is IInvocationOperation call
                    && call.Arguments.Length == sizeof(short)
                    && FactContext.Unwrap(call.Arguments[0].Value) is ILocalReferenceOperation vLow
                    && FactContext.Unwrap(call.Arguments[sizeof(byte)].Value) is ILocalReferenceOperation vHigh
                    && context.Facts.Context.SymbolFacts.ForwardedReturnOf(call.TargetMethod.OriginalDefinition) is { } forwarded
                    && IsPairExtractMsbCombine(forwarded, call.TargetMethod.OriginalDefinition))
                {
                    vecs.Add(vLow.Local);
                    vecs.Add(vHigh.Local);
                    return true;
                }
            }

            return false;
        }

        private static bool IsPairExtractMsbCombine(IOperation expr, IMethodSymbol method) =>
            FactContext.Unwrap(expr) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Or } orOp
            && IsExtractMsbOfParam(FactContext.Unwrap(orOp.LeftOperand), method.Parameters[0])
            && FactContext.Unwrap(orOp.RightOperand) is IBinaryOperation { OperatorKind: BinaryOperatorKind.LeftShift } sh
            && IsExtractMsbOfParam(FactContext.Unwrap(sh.LeftOperand), method.Parameters[sizeof(byte)]);

        private static bool IsExtractMsbOfParam(IOperation expr, IParameterSymbol param) =>
            expr is IInvocationOperation call
            && WellKnown.IsLibraryType(call.TargetMethod.ContainingType, "System.Runtime.Intrinsics.Vector128")
            && string.Equals(call.TargetMethod.Name, "ExtractMostSignificantBits", StringComparison.Ordinal)
            && call.Arguments.Length == sizeof(byte)
            && FactContext.Unwrap(call.Arguments[0].Value) is IParameterReferenceOperation p
            && SymbolEqualityComparer.Default.Equals(p.Parameter.OriginalDefinition, param);

        private static bool IsZeroMaskNoOpStatement(
            MethodFacts facts,
            FactState state,
            IOperation stmt,
            ILocalSymbol maskLocal,
            HashSet<ILocalSymbol> zeroIntLocals,
            HashSet<ILocalSymbol> zeroVecLocals)
        {
            if (TrySingleDeclarator(stmt, out ILocalSymbol? sym, out IOperation? init) && sym is not null && init is not null)
            {
                if (!EvaluatesToZeroUnderZeroMask(facts, state, init, zeroIntLocals, zeroVecLocals))
                {
                    return false;
                }

                zeroIntLocals.Add(sym);
                return true;
            }

            if (stmt is not IExpressionStatementOperation { Operation: ICompoundAssignmentOperation { IsChecked: false } compound })
            {
                return false;
            }

            if (compound.OperatorKind == BinaryOperatorKind.Or
                && compound.Target is ILocalReferenceOperation
                && FactContext.Unwrap(compound.Value) is ILocalReferenceOperation rhsMask
                && SymbolEqualityComparer.Default.Equals(rhsMask.Local, maskLocal))
            {
                return true;
            }

            return compound.OperatorKind == BinaryOperatorKind.Add
                && compound.Target is IPropertyReferenceOperation spanEl
                && FactContext.IsSpanIndexer(spanEl)
                && StatementSafety.SpanIndexIsInRange(spanEl, facts, state)
                && EvaluatesToZeroUnderZeroMask(facts, state, compound.Value, zeroIntLocals, zeroVecLocals);
        }

        private static bool EvaluatesToZeroUnderZeroMask(
            MethodFacts facts,
            FactState state,
            IOperation expr,
            HashSet<ILocalSymbol> zeroIntLocals,
            HashSet<ILocalSymbol> zeroVecLocals)
        {
            IOperation u = FactContext.Unwrap(expr);
            if (IsZeroConstant(u))
            {
                return true;
            }

            if (u is ILocalReferenceOperation loc && zeroIntLocals.Contains(loc.Local))
            {
                return true;
            }

            if (u is IConditionalOperation { WhenFalse: { } wf } cond)
            {
                return IsInBoundsQuietSpanBoolRead(cond.Condition, facts, state)
                    && EvaluatesToZeroUnderZeroMask(facts, state, cond.WhenTrue, zeroIntLocals, zeroVecLocals)
                    && EvaluatesToZeroUnderZeroMask(facts, state, wf, zeroIntLocals, zeroVecLocals);
            }

            if (u is IBinaryOperation { OperatorKind: BinaryOperatorKind.And, IsChecked: false } bitAnd)
            {
                return (EvaluatesToZeroUnderZeroMask(facts, state, bitAnd.LeftOperand, zeroIntLocals, zeroVecLocals) && IsPureLocalOrConst(bitAnd.RightOperand))
                    || (EvaluatesToZeroUnderZeroMask(facts, state, bitAnd.RightOperand, zeroIntLocals, zeroVecLocals) && IsPureLocalOrConst(bitAnd.LeftOperand));
            }

            if (u is IInvocationOperation pop
                && WellKnown.IsLibraryType(pop.TargetMethod.ContainingType, "System.Numerics.BitOperations")
                && string.Equals(pop.TargetMethod.Name, "PopCount", StringComparison.Ordinal)
                && pop.Arguments.Length == sizeof(byte))
            {
                return EvaluatesToZeroUnderZeroMask(facts, state, pop.Arguments[0].Value, zeroIntLocals, zeroVecLocals);
            }

            return u is IInvocationOperation sum
                && WellKnown.IsLibraryType(sum.TargetMethod.ContainingType, "System.Runtime.Intrinsics.Vector128")
                && string.Equals(sum.TargetMethod.Name, "Sum", StringComparison.Ordinal)
                && sum.Arguments.Length == sizeof(byte)
                && EvaluatesToZeroVector(sum.Arguments[0].Value, zeroVecLocals);
        }

        private static bool EvaluatesToZeroVector(IOperation expr, HashSet<ILocalSymbol> zeroVecLocals)
        {
            IOperation u = FactContext.Unwrap(expr);
            return u switch
            {
                ILocalReferenceOperation loc => zeroVecLocals.Contains(loc.Local),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } add =>
                    EvaluatesToZeroVector(add.LeftOperand, zeroVecLocals) && EvaluatesToZeroVector(add.RightOperand, zeroVecLocals),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.And } andOp =>
                    (EvaluatesToZeroVector(andOp.LeftOperand, zeroVecLocals) && IsPureLocalOrConst(andOp.RightOperand))
                    || (EvaluatesToZeroVector(andOp.RightOperand, zeroVecLocals) && IsPureLocalOrConst(andOp.LeftOperand)),
                _ => false,
            };
        }

        private static bool IsInBoundsQuietSpanBoolRead(IOperation expr, MethodFacts facts, FactState state) =>
            FactContext.Unwrap(expr) is IPropertyReferenceOperation spanEl
            && FactContext.IsSpanIndexer(spanEl)
            && StatementSafety.SpanIndexIsInRange(spanEl, facts, state);

        private static bool IsPureLocalOrConst(IOperation expr) =>
            FactContext.Unwrap(expr) is ILocalReferenceOperation or IParameterReferenceOperation or ILiteralOperation;

        private static ClassOneFinding? CheckDirectoryWalkBreak(ProofContext context, GuardScope scope, FirePart part)
        {
            if (System.Environment.GetEnvironmentVariable("UGG_OFF") is { } off__ && System.Array.IndexOf(off__.Split(','), "CheckDirectoryWalkBreak") >= 0) { return null; }
            if (scope.List is not { Parent: IWhileLoopOperation whileLoop }
                || scope.Index < 0
                || scope.Index + sizeof(short) != scope.List.Operations.Length
                || scope.Site is not { Operation: IConditionalOperation { WhenFalse: null } guardIf, FiresWhenConditionFalse: false }
                || !IsSingleBranch(guardIf.WhenTrue, BranchKind.Break)
                || !IsOrdinalStringEqualsCall(guardIf.Condition, out ILocalSymbol? curLocal, out ILocalSymbol? rootLocal, out ILocalSymbol? cmpLocal)
                || curLocal is null || rootLocal is null || cmpLocal is null)
            {
                return null;
            }

            if (!IsGetDirectoryNameSelfStep(scope.List.Operations[scope.Index + sizeof(byte)], curLocal)
                || LocalIsReadAfterSpan(context.Facts.Context.Root, curLocal, whileLoop.Syntax.Span.End)
                || !RootIsTrimmedDirectoryPath(context.Facts.Context.Root, rootLocal)
                || !ComparisonIsOrdinalFamilyOnly(context.Facts.Context.Root, cmpLocal)
                || !WhileConditionStopsAboveTrimmedRoot(context, whileLoop.Condition, curLocal, rootLocal, cmpLocal))
            {
                return null;
            }

            return new ClassOneFinding(
                DiagnosticIds.CoveredByLaterCheck,
                part,
                "'" + part.Text + "' is covered by the code below it: when it is true, that code leaves the loop with the same values, with nothing else done too. Delete this check.");
        }

        private static bool IsOrdinalStringEqualsCall(
            IOperation condition,
            out ILocalSymbol? curLocal,
            out ILocalSymbol? rootLocal,
            out ILocalSymbol? cmpLocal)
        {
            curLocal = null;
            rootLocal = null;
            cmpLocal = null;
            if (FactContext.Unwrap(condition) is not IInvocationOperation eqCall
                || eqCall.TargetMethod.ContainingType.SpecialType != SpecialType.System_String
                || !eqCall.TargetMethod.IsStatic
                || !string.Equals(eqCall.TargetMethod.Name, "Equals", StringComparison.Ordinal)
                || eqCall.Arguments.Length != sizeof(short) + sizeof(byte)
                || FactContext.Unwrap(eqCall.Arguments[0].Value) is not ILocalReferenceOperation a0
                || FactContext.Unwrap(eqCall.Arguments[sizeof(byte)].Value) is not ILocalReferenceOperation a1
                || FactContext.Unwrap(eqCall.Arguments[sizeof(short)].Value) is not ILocalReferenceOperation a2)
            {
                return false;
            }

            curLocal = a0.Local;
            rootLocal = a1.Local;
            cmpLocal = a2.Local;
            return true;
        }

        private static bool IsGetDirectoryNameSelfStep(IOperation stmt, ILocalSymbol curLocal) =>
            stmt is IExpressionStatementOperation { Operation: ISimpleAssignmentOperation { IsRef: false, Target: ILocalReferenceOperation lhs, Value: var rhs } }
            && SymbolEqualityComparer.Default.Equals(lhs.Local, curLocal)
            && FactContext.Unwrap(rhs) is IInvocationOperation dirCall
            && WellKnown.IsLibraryType(dirCall.TargetMethod.ContainingType, "System.IO.Path")
            && string.Equals(dirCall.TargetMethod.Name, "GetDirectoryName", StringComparison.Ordinal)
            && dirCall.Arguments.Length == sizeof(byte)
            && FactContext.Unwrap(dirCall.Arguments[0].Value) is ILocalReferenceOperation arg
            && SymbolEqualityComparer.Default.Equals(arg.Local, curLocal);

        private static bool LocalIsReadAfterSpan(IOperation? root, ILocalSymbol local, int spanEnd) =>
            root is null
            || root.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any(
                r => SymbolEqualityComparer.Default.Equals(r.Local, local) && r.Syntax.SpanStart >= spanEnd);

        private static bool RootIsTrimmedDirectoryPath(IOperation? root, ILocalSymbol rootLocal)
        {
            if (root is null)
            {
                return false;
            }

            bool sawInit = false;
            foreach (IOperation node in root.DescendantsAndSelf())
            {
                if (node is IVariableDeclaratorOperation decl && SymbolEqualityComparer.Default.Equals(decl.Symbol, rootLocal))
                {
                    sawInit = decl.Initializer?.Value is { } val
                        && FactContext.Unwrap(val) is IInvocationOperation trimCall
                        && WellKnown.IsLibraryType(trimCall.TargetMethod.ContainingType, "System.IO.Path")
                        && string.Equals(trimCall.TargetMethod.Name, "TrimEndingDirectorySeparator", StringComparison.Ordinal);
                }
                else if (node is IAssignmentOperation { Target: ILocalReferenceOperation lhs } && SymbolEqualityComparer.Default.Equals(lhs.Local, rootLocal))
                {
                    return false;
                }
            }

            return sawInit;
        }

        private static bool ComparisonIsOrdinalFamilyOnly(IOperation? root, ILocalSymbol cmpLocal)
        {
            if (root is null)
            {
                return false;
            }

            bool sawInit = false;
            foreach (IOperation node in root.DescendantsAndSelf())
            {
                if (node is IVariableDeclaratorOperation decl && SymbolEqualityComparer.Default.Equals(decl.Symbol, cmpLocal))
                {
                    sawInit = decl.Initializer?.Value is { } val && IsOrdinalComparisonExpr(val);
                }
                else if (node is IAssignmentOperation { Target: ILocalReferenceOperation lhs } && SymbolEqualityComparer.Default.Equals(lhs.Local, cmpLocal))
                {
                    return false;
                }
            }

            return sawInit;
        }

        private static bool IsOrdinalComparisonExpr(IOperation expr) =>
            expr.ConstantValue is { HasValue: true, Value: int cmp }
                ? cmp == (int)StringComparison.Ordinal || cmp == (int)StringComparison.OrdinalIgnoreCase
                : expr is IConditionalOperation { WhenFalse: { } wf } cond
                    && IsOrdinalComparisonExpr(cond.WhenTrue)
                    && IsOrdinalComparisonExpr(wf);

        private static bool WhileConditionStopsAboveTrimmedRoot(
            ProofContext context,
            IOperation? condition,
            ILocalSymbol curLocal,
            ILocalSymbol rootLocal,
            ILocalSymbol cmpLocal)
        {
            if (condition is null
                || FactContext.Unwrap(condition) is not IInvocationOperation predCall
                || predCall.Arguments.Length != sizeof(short) + sizeof(byte)
                || FactContext.Unwrap(predCall.Arguments[0].Value) is not ILocalReferenceOperation a0 || !SymbolEqualityComparer.Default.Equals(a0.Local, curLocal)
                || FactContext.Unwrap(predCall.Arguments[sizeof(byte)].Value) is not ILocalReferenceOperation a1 || !SymbolEqualityComparer.Default.Equals(a1.Local, rootLocal)
                || FactContext.Unwrap(predCall.Arguments[sizeof(short)].Value) is not ILocalReferenceOperation a2 || !SymbolEqualityComparer.Default.Equals(a2.Local, cmpLocal)
                || context.Facts.Context.CompilationFacts is not { } compFacts
                || compFacts.BodyRootOf(predCall.TargetMethod.OriginalDefinition) is not IMethodBodyOperation { BlockBody: { } block }
                || block.Operations.Length != sizeof(short) + sizeof(byte))
            {
                return false;
            }

            IParameterSymbol pCand = predCall.TargetMethod.OriginalDefinition.Parameters[0];
            IParameterSymbol pRoot = predCall.TargetMethod.OriginalDefinition.Parameters[sizeof(byte)];
            return IsNullOrEmptyReturnsFalse(block.Operations[0], pCand)
                && block.Operations[sizeof(short)] is IReturnOperation { ReturnedValue: { } tail }
                && RequiresCandidateLongerThanRoot(tail, pCand, pRoot);
        }

        private static bool IsNullOrEmptyReturnsFalse(IOperation op, IParameterSymbol candParam) =>
            op is IConditionalOperation { WhenFalse: null } ifOp
            && FactContext.Unwrap(ifOp.Condition) is IInvocationOperation call
            && call.TargetMethod.ContainingType.SpecialType == SpecialType.System_String
            && string.Equals(call.TargetMethod.Name, "IsNullOrEmpty", StringComparison.Ordinal)
            && call.Arguments.Length == sizeof(byte)
            && FactContext.Unwrap(call.Arguments[0].Value) is IParameterReferenceOperation p
            && SymbolEqualityComparer.Default.Equals(p.Parameter, candParam)
            && UnwrapBoolReturn(ifOp.WhenTrue) == false;

        private static bool RequiresCandidateLongerThanRoot(IOperation expr, IParameterSymbol candParam, IParameterSymbol rootParam)
        {
            IOperation u = FactContext.Unwrap(expr);
            if (u is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } andOp)
            {
                return RequiresCandidateLongerThanRoot(andOp.LeftOperand, candParam, rootParam)
                    || RequiresCandidateLongerThanRoot(andOp.RightOperand, candParam, rootParam);
            }

            return u is IBinaryOperation { OperatorKind: BinaryOperatorKind.GreaterThan } gt
                && IsStringLengthOfParam(gt.LeftOperand, candParam)
                && IsStringLengthOfParam(gt.RightOperand, rootParam);
        }

        private static bool IsStringLengthOfParam(IOperation expr, IParameterSymbol param) =>
            FactContext.Unwrap(expr) is IPropertyReferenceOperation { Property: { Name: "Length", ContainingType.SpecialType: SpecialType.System_String }, Instance: { } inst }
            && FactContext.Unwrap(inst) is IParameterReferenceOperation p
            && SymbolEqualityComparer.Default.Equals(p.Parameter, param);

        private static bool? UnwrapBoolReturn(IOperation branch)
        {
            IOperation u = UnwrapSingleBlock(branch);
            return u is IReturnOperation { ReturnedValue.ConstantValue: { HasValue: true, Value: bool b } } ? b : null;
        }

        private static ClassOneFinding? CheckEmptyFilterWalkerSkip(ProofContext context, GuardScope scope, FirePart part)
        {
            if (System.Environment.GetEnvironmentVariable("UGG_OFF") is { } off__ && System.Array.IndexOf(off__.Split(','), "CheckEmptyFilterWalkerSkip") >= 0) { return null; }
            if (scope.List is null
                || scope.Index < 0
                || scope.Site is not { Operation: IConditionalOperation { WhenFalse: null } guardIf, FiresWhenConditionFalse: false }
                || FactContext.Unwrap(guardIf.Condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } eq
                || !IsZeroConstant(eq.RightOperand)
                || FactContext.Unwrap(eq.LeftOperand) is not IPropertyReferenceOperation { Property.Name: "Length", Instance: { } arrInst }
                || FactContext.Unwrap(arrInst) is not ILocalReferenceOperation { Local: { Type: IArrayTypeSymbol } arrLocal })
            {
                return null;
            }

            if (IsSingleVoidReturn(guardIf.WhenTrue) && IsEmptyArraySyntaxFilterReturn(scope.List, scope.Index, arrLocal))
            {
                return new ClassOneFinding(
                    DiagnosticIds.CoveredByLaterCheck,
                    part,
                    "'" + part.Text + "' is covered by the code below it: when it is true, that code returns without doing anything too. Delete this check.");
            }

            if (IsSingleBranch(guardIf.WhenTrue, BranchKind.Continue) && IsEmptyArrayOperationWalkerContinue(context, scope.List, scope.Index, arrLocal))
            {
                return new ClassOneFinding(
                    DiagnosticIds.CoveredByLaterCheck,
                    part,
                    "'" + part.Text + "' is covered by the code below it: when it is true, that code goes on to the next element without doing anything too. Delete this check.");
            }

            return null;
        }

        private static bool IsEmptyArraySyntaxFilterReturn(IBlockOperation block, int guardIndex, ILocalSymbol arrLocal)
        {
            if (guardIndex + sizeof(short) != block.Operations.Length
                || block.Operations[guardIndex + sizeof(byte)] is not IForEachLoopOperation foreachOp
                || !IsSyntaxDescendantQuery(foreachOp.Collection)
                || foreachOp.Body is not IBlockOperation body
                || body.Operations.Length < sizeof(short))
            {
                return false;
            }

            if (!TrySingleDeclarator(body.Operations[0], out ILocalSymbol? hitLocal, out IOperation? hitInit) || hitLocal is null || hitInit is null
                || ! hitLocal.Type.IsReferenceType
                || !IsFirstOrDefaultContainsOnArray(hitInit, arrLocal)
                || body.Operations[sizeof(byte)] is not IConditionalOperation { WhenFalse: null } skipIf
                || !IsNullCheckOnLocal(skipIf.Condition, hitLocal)
                || !IsSingleBranch(skipIf.WhenTrue, BranchKind.Continue))
            {
                return false;
            }

            return true;
        }

        private static bool IsSyntaxDescendantQuery(IOperation collection) =>
            FactContext.Unwrap(collection) is IInvocationOperation ofType
            && WellKnown.IsLibraryType(ofType.TargetMethod.ContainingType, "System.Linq.Enumerable")
            && string.Equals(ofType.TargetMethod.Name, "OfType", StringComparison.Ordinal)
            && !ofType.Arguments.IsEmpty
            && FactContext.Unwrap(ofType.Arguments[0].Value) is IInvocationOperation desc
            && WellKnown.IsLibraryType(desc.TargetMethod.ContainingType, "Microsoft.CodeAnalysis.SyntaxNode")
            && string.Equals(desc.TargetMethod.Name, "DescendantNodes", StringComparison.Ordinal);

        private static bool IsFirstOrDefaultContainsOnArray(IOperation expr, ILocalSymbol arrLocal)
        {
            if (FactContext.Unwrap(expr) is not IInvocationOperation fod
                || !WellKnown.IsLibraryType(fod.TargetMethod.ContainingType, "System.Linq.Enumerable")
                || !string.Equals(fod.TargetMethod.Name, "FirstOrDefault", StringComparison.Ordinal)
                || fod.Arguments.Length != sizeof(short)
                || !IsSyntaxDescendantQuery(fod.Arguments[0].Value))
            {
                return false;
            }

            IOperation predArg = FactContext.Unwrap(fod.Arguments[sizeof(byte)].Value);
            if (predArg is IDelegateCreationOperation del)
            {
                predArg = FactContext.Unwrap(del.Target);
            }

            if (predArg is not IAnonymousFunctionOperation { Body: var body }
                || body.Operations.Length != sizeof(byte) || body.Operations[0] is not IReturnOperation { ReturnedValue: { } ret }
                || FactContext.Unwrap(ret) is not IInvocationOperation containsCall
                || !string.Equals(containsCall.TargetMethod.Name, "Contains", StringComparison.Ordinal)
                || containsCall.Arguments.IsEmpty)
            {
                return false;
            }

            IOperation receiver = containsCall.Instance ?? containsCall.Arguments[0].Value;
            return UnwrapSpanOrArrayLocal(receiver) is { } targetLocal && SymbolEqualityComparer.Default.Equals(targetLocal, arrLocal);
        }

        private static ILocalSymbol? UnwrapSpanOrArrayLocal(IOperation op)
        {
            IOperation cur = FactContext.Unwrap(op);
            while (cur is IConversionOperation conv)
            {
                cur = FactContext.Unwrap(conv.Operand);
            }

            return cur is ILocalReferenceOperation loc ? loc.Local : null;
        }

        private static bool IsNullCheckOnLocal(IOperation condition, ILocalSymbol local) =>
            condition switch
            {
                IIsPatternOperation { Value: var v, Pattern: IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } } =>
                    FactContext.Unwrap(v) is ILocalReferenceOperation l && SymbolEqualityComparer.Default.Equals(l.Local, local),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals, LeftOperand: var lOp, RightOperand.ConstantValue: { HasValue: true, Value: null } } =>
                    FactContext.Unwrap(lOp) is ILocalReferenceOperation l && SymbolEqualityComparer.Default.Equals(l.Local, local),
                _ => false,
            };

        private static bool IsEmptyArrayOperationWalkerContinue(
            ProofContext context,
            IBlockOperation block,
            int guardIndex,
            ILocalSymbol arrLocal)
        {
            if (guardIndex + sizeof(short) + sizeof(byte) != block.Operations.Length
                || context.Facts.Context.CompilationFacts is not { } compFacts
                || !TrySingleDeclarator(block.Operations[guardIndex + sizeof(byte)], out ILocalSymbol? walkerLocal, out IOperation? walkerInit) || walkerLocal is null || walkerInit is null || Guards.ValidityTests.StripConversions(walkerInit) is not IObjectCreationOperation { Type: INamedTypeSymbol { IsSealed: true } walkerType } creation
                || !DerivesFromOperationWalker(walkerType)
                || !creation.Arguments.Any(a => FactContext.Unwrap(a.Value) is ILocalReferenceOperation l && SymbolEqualityComparer.Default.Equals(l.Local, arrLocal))
                || block.Operations[guardIndex + sizeof(short)] is not IExpressionStatementOperation { Operation: IInvocationOperation visitCall }
                || visitCall.Instance is not ILocalReferenceOperation vInst
                || !SymbolEqualityComparer.Default.Equals(vInst.Local, walkerLocal)
                || !string.Equals(visitCall.TargetMethod.Name, "Visit", StringComparison.Ordinal))
            {
                return false;
            }

            return IsWalkerSilentWhenArrayFieldEmpty(compFacts, walkerType, creation, arrLocal);
        }

        private static bool DerivesFromOperationWalker(INamedTypeSymbol type)
        {
            for (INamedTypeSymbol? cur = type.BaseType; cur is not null; cur = cur.BaseType)
            {
                if (WellKnown.IsLibraryType(cur, "Microsoft.CodeAnalysis.Operations.OperationWalker"))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsWalkerSilentWhenArrayFieldEmpty(
            CompilationFacts compFacts,
            INamedTypeSymbol walkerType,
            IObjectCreationOperation creation,
            ILocalSymbol arrLocal)
        {
            IArgumentOperation? arrArg = creation.Arguments.FirstOrDefault(
                a => FactContext.Unwrap(a.Value) is ILocalReferenceOperation l && SymbolEqualityComparer.Default.Equals(l.Local, arrLocal));
            if (arrArg?.Parameter is not { } arrParam
                || creation.Constructor is not { } ctor
                || compFacts.BodyRootOf(ctor.OriginalDefinition) is not { } ctorBody)
            {
                return false;
            }

            IFieldSymbol? arrField = null;
            foreach (ISimpleAssignmentOperation assign in ctorBody.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>())
            {
                if (assign.Target is IFieldReferenceOperation fRef)
                {
                    if (FactContext.Unwrap(assign.Value) is IParameterReferenceOperation pRef
                        && SymbolEqualityComparer.Default.Equals(pRef.Parameter.OriginalDefinition, arrParam.OriginalDefinition))
                    {
                        arrField = fRef.Field;
                    }
                    else if (FactContext.Unwrap(assign.Value) is not (IParameterReferenceOperation or IInstanceReferenceOperation))
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }

            if (arrField is null)
            {
                return false;
            }

            foreach (IMethodSymbol member in walkerType.GetMembers().OfType<IMethodSymbol>().Where(static m => m.IsOverride))
            {
                if (compFacts.BodyRootOf(member) is not { } mBody || !VisitOverrideIsSilentWhenFieldEmpty(compFacts, mBody, arrField))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool VisitOverrideIsSilentWhenFieldEmpty(CompilationFacts compFacts, IOperation body, IFieldSymbol arrField)
        {
            if (body is not IMethodBodyOperation { BlockBody: { } block })
            {
                return false;
            }

            var nullLocals = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
            foreach (IOperation stmt in block.Operations)
            {
                if (TrySingleDeclarator(stmt, out ILocalSymbol? sym, out IOperation? init) && sym is not null && init is not null
                    && HelperReturnsNullWhenCollectionArgEmpty(compFacts, init, arrField))
                {
                    nullLocals.Add(sym);
                }
                else if (stmt is IConditionalOperation { WhenFalse: null } ifOp)
                {
                    if (!ConditionIsFalseWhenFieldEmpty(compFacts, ifOp.Condition, arrField, nullLocals))
                    {
                        return false;
                    }
                }
                else if (stmt is not IExpressionStatementOperation { Operation: IInvocationOperation { Instance: IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance }, TargetMethod.ContainingType: var baseType } }
                    || !WellKnown.IsLibraryType(baseType, "Microsoft.CodeAnalysis.Operations.OperationWalker", "Microsoft.CodeAnalysis.Operations.OperationVisitor"))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool ConditionIsFalseWhenFieldEmpty(
            CompilationFacts compFacts,
            IOperation condition,
            IFieldSymbol arrField,
            HashSet<ILocalSymbol> nullLocals)
        {
            IOperation u = FactContext.Unwrap(condition);
            return u switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } andOp =>
                    ConditionIsFalseWhenFieldEmpty(compFacts, andOp.LeftOperand, arrField, nullLocals)
                    || ConditionIsFalseWhenFieldEmpty(compFacts, andOp.RightOperand, arrField, nullLocals),
                IIsPatternOperation { Value: var v, Pattern: INegatedPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } } } =>
                    FactContext.Unwrap(v) is ILocalReferenceOperation l && nullLocals.Contains(l.Local),
                IInvocationOperation call => HelperIsFalseWhenCollectionArgEmpty(compFacts, call, arrField),
                _ => false,
            };
        }

        private static bool HelperIsFalseWhenCollectionArgEmpty(CompilationFacts compFacts, IInvocationOperation call, IFieldSymbol arrField)
        {
            IArgumentOperation? fieldArg = call.Arguments.FirstOrDefault(
                a => Guards.ValidityTests.StripConversions(a.Value) is IFieldReferenceOperation f && SymbolEqualityComparer.Default.Equals(f.Field, arrField));
            if (fieldArg?.Parameter is not { } colParam
                || compFacts.ForwardedReturnOf(call.TargetMethod.OriginalDefinition) is not { } body)
            {
                return false;
            }

            return ExprIsFalseWhenParamEmpty(compFacts, body, colParam.OriginalDefinition);
        }

        private static bool ExprIsFalseWhenParamEmpty(CompilationFacts compFacts, IOperation expr, IParameterSymbol colParam)
        {
            IOperation u = FactContext.Unwrap(expr);
            if (u is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } andOp)
            {
                return ExprIsFalseWhenParamEmpty(compFacts, andOp.LeftOperand, colParam)
                    || ExprIsFalseWhenParamEmpty(compFacts, andOp.RightOperand, colParam);
            }

            return u is IIsPatternOperation { Value: var v, Pattern: INegatedPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } } }
                && HelperReturnsNullWhenParamEmpty(compFacts, v, colParam);
        }

        private static bool HelperReturnsNullWhenCollectionArgEmpty(CompilationFacts compFacts, IOperation expr, IFieldSymbol arrField)
        {
            if (FactContext.Unwrap(expr) is not IInvocationOperation call)
            {
                return false;
            }

            IArgumentOperation? fieldArg = call.Arguments.FirstOrDefault(
                a => Guards.ValidityTests.StripConversions(a.Value) is IFieldReferenceOperation f && SymbolEqualityComparer.Default.Equals(f.Field, arrField));
            return fieldArg?.Parameter is { } colParam
                && compFacts.ForwardedReturnOf(call.TargetMethod.OriginalDefinition) is { } forwarded
                && QueriesFirstOrDefaultAnyOnParam(forwarded, colParam.OriginalDefinition);
        }

        private static bool HelperReturnsNullWhenParamEmpty(CompilationFacts compFacts, IOperation expr, IParameterSymbol callerColParam)
        {
            if (FactContext.Unwrap(expr) is not IInvocationOperation call)
            {
                return false;
            }

            IArgumentOperation? paramArg = call.Arguments.FirstOrDefault(
                a => Guards.ValidityTests.StripConversions(a.Value) is IParameterReferenceOperation p && SymbolEqualityComparer.Default.Equals(p.Parameter.OriginalDefinition, callerColParam));
            return paramArg?.Parameter is { } calleeColParam
                && compFacts.ForwardedReturnOf(call.TargetMethod.OriginalDefinition) is { } forwarded
                && QueriesFirstOrDefaultAnyOnParam(forwarded, calleeColParam.OriginalDefinition);
        }

        private static bool QueriesFirstOrDefaultAnyOnParam(IOperation expr, IParameterSymbol colParam)
        {
            IOperation u = FactContext.Unwrap(expr);
            if (u is IConditionalAccessOperation condAccess)
            {
                u = FactContext.Unwrap(condAccess.WhenNotNull);
            }

            if (u is not IInvocationOperation fod
                || !WellKnown.IsLibraryType(fod.TargetMethod.ContainingType, "System.Linq.Enumerable")
                || !string.Equals(fod.TargetMethod.Name, "FirstOrDefault", StringComparison.Ordinal)
                || fod.Arguments.Length != sizeof(short))
            {
                return false;
            }

            IOperation pred = FactContext.Unwrap(fod.Arguments[sizeof(byte)].Value);
            if (pred is IDelegateCreationOperation del)
            {
                pred = FactContext.Unwrap(del.Target);
            }

            return pred is IAnonymousFunctionOperation lambda && lambda.Body.Operations.Length == sizeof(byte) && lambda.Body.Operations[0] is IReturnOperation { ReturnedValue: { } ret }
                && FactContext.Unwrap(ret) is IInvocationOperation anyCall
                && WellKnown.IsLibraryType(anyCall.TargetMethod.ContainingType, "System.Linq.Enumerable")
                && string.Equals(anyCall.TargetMethod.Name, "Any", StringComparison.Ordinal)
                && !anyCall.Arguments.IsEmpty
                && FactContext.Unwrap(anyCall.Arguments[0].Value) is IParameterReferenceOperation p
                && SymbolEqualityComparer.Default.Equals(p.Parameter.OriginalDefinition, colParam);
        }

        private static ClassOneFinding? CheckStructZeroFieldContinue(ProofContext context, GuardScope scope, FirePart part)
        {
            if (System.Environment.GetEnvironmentVariable("UGG_OFF") is { } off__ && System.Array.IndexOf(off__.Split(','), "CheckStructZeroFieldContinue") >= 0) { return null; }
            if (scope.List is null
                || scope.Index < 0
                || scope.Index + sizeof(short) + sizeof(byte) != scope.List.Operations.Length
                || scope.Site is not { Operation: IConditionalOperation { WhenFalse: null } guardIf, FiresWhenConditionFalse: false }
                || !IsSingleBranch(guardIf.WhenTrue, BranchKind.Continue)
                || FactContext.Unwrap(guardIf.Condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } eq
                || !IsZeroConstant(eq.RightOperand)
                || FactContext.Unwrap(eq.LeftOperand) is not IFieldReferenceOperation { Instance: ILocalReferenceOperation { Local: var elemLocal }, Field: var zeroField }
                || zeroField.ContainingType is not { TypeKind: TypeKind.Struct, IsReadOnly: true } structType
                || FactContext.IsExternallyVisible(structType)
                || context.Facts.Context.CompilationFacts is not { } compFacts)
            {
                return null;
            }

            if (!MatchesZeroSpanForLoopTail(scope.List, scope.Index, elemLocal, out IFieldSymbol? startField, out IFieldSymbol? countField)
                || startField is null || countField is null
                || !EveryConstructedStructHasPositiveField(compFacts, structType, zeroField))
            {
                return null;
            }

            return new ClassOneFinding(
                DiagnosticIds.CoveredByLaterCheck,
                part,
                "'" + part.Text + "' is covered by the code below it: when it is true, that code goes on to the next element without doing anything too. Delete this check.");
        }

        private static bool MatchesZeroSpanForLoopTail(
            IBlockOperation block,
            int guardIndex,
            ILocalSymbol elemLocal,
            out IFieldSymbol? startField,
            out IFieldSymbol? countField)
        {
            startField = null;
            countField = null;
            if (!TrySingleDeclarator(block.Operations[guardIndex + sizeof(byte)], out ILocalSymbol? endLocal, out IOperation? sumExpr)
                || endLocal is null || sumExpr is null
                || FactContext.Unwrap(sumExpr) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Add, IsChecked: false } add
                || FactContext.Unwrap(add.LeftOperand) is not IFieldReferenceOperation { Instance: ILocalReferenceOperation l1, Field: var f1 }
                || FactContext.Unwrap(add.RightOperand) is not IFieldReferenceOperation { Instance: ILocalReferenceOperation l2, Field: var f2 }
                || !SymbolEqualityComparer.Default.Equals(l1.Local, elemLocal)
                || !SymbolEqualityComparer.Default.Equals(l2.Local, elemLocal)
                || block.Operations[guardIndex + sizeof(short)] is not IForLoopOperation { Condition: { } cond } forTail
                || forTail.Before.Length != sizeof(byte)
                || !TrySingleDeclarator(forTail.Before[0], out ILocalSymbol? idxLocal, out IOperation? idxInit)
                || idxLocal is null || idxInit is null
                || FactContext.Unwrap(idxInit) is not IFieldReferenceOperation { Instance: ILocalReferenceOperation l3, Field: var f3 }
                || !SymbolEqualityComparer.Default.Equals(l3.Local, elemLocal)
                || !SymbolEqualityComparer.Default.Equals(f3, f1)
                || FactContext.Unwrap(cond) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan } lt
                || FactContext.Unwrap(lt.LeftOperand) is not ILocalReferenceOperation ltIdx || !SymbolEqualityComparer.Default.Equals(ltIdx.Local, idxLocal)
                || FactContext.Unwrap(lt.RightOperand) is not ILocalReferenceOperation ltEnd || !SymbolEqualityComparer.Default.Equals(ltEnd.Local, endLocal))
            {
                return false;
            }

            startField = f1;
            countField = f2;
            return true;
        }

        private static bool EveryConstructedStructHasPositiveField(
            CompilationFacts compFacts,
            INamedTypeSymbol structType,
            IFieldSymbol zeroField)
        {
            var sawCtorCall = false;
            foreach (IMethodSymbol ctor in structType.InstanceConstructors.Where(static c => !c.IsImplicitlyDeclared))
            {
                if (compFacts.BodyRootOf(ctor) is not { } ctorBody)
                {
                    return false;
                }

                IParameterSymbol? assignedParam = ctorBody.DescendantsAndSelf()
                    .OfType<ISimpleAssignmentOperation>()
                    .Where(a => a.Target is IFieldReferenceOperation f && SymbolEqualityComparer.Default.Equals(f.Field, zeroField))
                    .Select(a => FactContext.Unwrap(a.Value) is IParameterReferenceOperation p ? p.Parameter : null)
                    .FirstOrDefault();
                if (assignedParam is null)
                {
                    return false;
                }

                foreach (CallSite site in compFacts.GetCallIndex().SitesOf(ctor))
                {
                    sawCtorCall = true;
                    IArgumentOperation? arg = site.Arguments.FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.Parameter?.OriginalDefinition, assignedParam.OriginalDefinition));
                    if (arg is null || !IsProvenStrictlyPositiveCheckedProduct(compFacts, site, arg.Value))
                    {
                        return false;
                    }
                }
            }

            return sawCtorCall;
        }

        private static bool IsProvenStrictlyPositiveCheckedProduct(CompilationFacts compFacts, CallSite site, IOperation argExpr)
        {
            if (site.FunctionRoot is null)
            {
                return false;
            }

            IOperation val = FactContext.Unwrap(argExpr);
            if (val is ILocalReferenceOperation loc && FindSingleLocalInit(site.FunctionRoot, loc.Local) is { } init)
            {
                val = FactContext.Unwrap(init);
            }

            return val is IBinaryOperation { OperatorKind: BinaryOperatorKind.Multiply, IsChecked: true } mul
                && IsStrictlyPositiveInBody(compFacts, site.FunctionRoot, mul.LeftOperand)
                && IsStrictlyPositiveInBody(compFacts, site.FunctionRoot, mul.RightOperand);
        }

        private static bool IsStrictlyPositiveInBody(CompilationFacts compFacts, IOperation root, IOperation operand)
        {
            IOperation u = operand;
            while (u is IConversionOperation conv)
            {
                u = conv.Operand;
            }

            if (u is IParameterReferenceOperation p)
            {
                return ParameterIsCheckedPositiveAtCallers(compFacts, p.Parameter);
            }

            if (u is ILocalReferenceOperation loc && FindSingleLocalInit(root, loc.Local) is { } init)
            {
                return FactContext.Unwrap(init) is IInvocationOperation minCall
                    && FactCalls.IsMathMember(minCall.TargetMethod, "Min")
                    && minCall.Arguments.Length == sizeof(short)
                    && IsStrictlyPositiveLoopSlack(compFacts, minCall.Arguments[0].Value, minCall.Arguments[sizeof(byte)].Value);
            }

            return false;
        }

        private static bool ParameterIsCheckedPositiveAtCallers(CompilationFacts compFacts, IParameterSymbol param)
        {
            if (compFacts.FactOf(param).Range.Lo is >= sizeof(byte))
            {
                return true;
            }

            if (param.ContainingSymbol is not IMethodSymbol method || !compFacts.HasNoUnknownCallers(method))
            {
                return false;
            }

            IReadOnlyList<CallSite> sites = compFacts.GetCallIndex().SitesOf(method);
            return sites.Count > 0 && sites.All(site =>
                site.FunctionRoot is not null
                && site.Arguments.FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.Parameter?.OriginalDefinition, param.OriginalDefinition)) is { } arg
                && IsStrictlyPositiveAtCaller(site.FunctionRoot, arg.Value));
        }

        private static bool IsStrictlyPositiveAtCaller(IOperation callerRoot, IOperation argExpr)
        {
            IOperation u = argExpr;
            while (u is IConversionOperation conv)
            {
                u = conv.Operand;
            }

            if (u is ILocalReferenceOperation loc && FindSingleLocalInit(callerRoot, loc.Local) is { } init)
            {
                return init is IBinaryOperation { OperatorKind: BinaryOperatorKind.Multiply, IsChecked: true } mul
                    && IsStrictlyPositiveAtCaller(callerRoot, mul.LeftOperand)
                    && IsStrictlyPositiveAtCaller(callerRoot, mul.RightOperand);
            }

            return u is IParameterReferenceOperation p
                && callerRoot.DescendantsAndSelf().OfType<IInvocationOperation>().Any(inv =>
                    WellKnown.IsLibraryType(inv.TargetMethod.ContainingType, "System.ArgumentOutOfRangeException")
                    && string.Equals(inv.TargetMethod.Name, "ThrowIfNegativeOrZero", StringComparison.Ordinal)
                    && !inv.Arguments.IsEmpty
                    && FactContext.Unwrap(inv.Arguments[0].Value) is IParameterReferenceOperation tp
                    && SymbolEqualityComparer.Default.Equals(tp.Parameter.OriginalDefinition, p.Parameter.OriginalDefinition));
        }

        private static bool IsStrictlyPositiveLoopSlack(CompilationFacts compFacts, IOperation first, IOperation second)
        {
            IOperation a = FactContext.Unwrap(first);
            IOperation b = FactContext.Unwrap(second);
            return a is IParameterReferenceOperation p1
                && ParameterIsCheckedPositiveAtCallers(compFacts, p1.Parameter)
                && b is IBinaryOperation { OperatorKind: BinaryOperatorKind.Subtract } sub
                && FactContext.Unwrap(sub.LeftOperand) is IParameterReferenceOperation p2
                && ParameterIsCheckedPositiveAtCallers(compFacts, p2.Parameter);
        }

        private static IOperation? FindSingleLocalInit(IOperation root, ILocalSymbol local) =>
            root.DescendantsAndSelf()
                .OfType<IVariableDeclaratorOperation>()
                .FirstOrDefault(d => SymbolEqualityComparer.Default.Equals(d.Symbol, local))
                ?.Initializer?.Value;

        private static ClassOneFinding? CheckNullPointerPairedZeroCountReturn(ProofContext context, GuardScope scope, FirePart part)
        {
            if (System.Environment.GetEnvironmentVariable("UGG_OFF") is { } off__ && System.Array.IndexOf(off__.Split(','), "CheckNullPointerPairedZeroCountReturn") >= 0) { return null; }
            if (scope.List is null
                || scope.Index != 0
                || scope.Site is not { Operation: IConditionalOperation { WhenFalse: null } guardIf, FiresWhenConditionFalse: false }
                || !IsSingleVoidReturn(guardIf.WhenTrue)
                || FactContext.Unwrap(guardIf.Condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } eq
                || !IsPointerOrReferenceNull(eq.RightOperand)
                || Guards.ValidityTests.StripConversions(eq.LeftOperand) is not IParameterReferenceOperation { Parameter: { Type.TypeKind: TypeKind.Pointer } ptrParam }
                || context.Facts.Context.CompilationFacts is not { } compFacts
                || ptrParam.ContainingSymbol is not IMethodSymbol { DeclaredAccessibility: Accessibility.Private } method
                || method.ContainingType is not { IsSealed: true } ownerType
                || !MatchesUncheckedSetupThenCountedForLoop(scope.List, out IParameterSymbol? countParam)
                || countParam is null)
            {
                return null;
            }

            if (!EveryCallerPassesNullPairedZeroCapacityFields(compFacts, method, ownerType, ptrParam, countParam))
            {
                return null;
            }

            return new ClassOneFinding(
                DiagnosticIds.CoveredByLaterCheck,
                part,
                "'" + part.Text + "' is covered by the code below it: when it is true, that code returns without doing anything too. Delete this check.");
        }

        private static bool MatchesUncheckedSetupThenCountedForLoop(IBlockOperation block, out IParameterSymbol? countParam)
        {
            countParam = null;
            if (block.Operations.Length < sizeof(short))
            {
                return false;
            }

            for (int i = sizeof(byte); i + sizeof(byte) < block.Operations.Length; i++)
            {
                if (block.Operations[i] is not IVariableDeclarationGroupOperation decl
                    || !decl.DescendantsAndSelf().All(static n =>
                        n is IVariableDeclarationGroupOperation or IVariableDeclarationOperation or IVariableDeclaratorOperation
                        or ISymbolInitializerOperation or IBinaryOperation { IsChecked: false } or IConversionOperation { IsChecked: false }
                        or IParameterReferenceOperation or ILiteralOperation))
                {
                    return false;
                }
            }

            if (block.Operations[block.Operations.Length - sizeof(byte)] is not IForLoopOperation { Condition: { } cond } tailLoop
                || tailLoop.Before.Length != sizeof(byte)
                || !TrySingleDeclarator(tailLoop.Before[0], out ILocalSymbol? idx, out IOperation? init)
                || idx is null || init is null || !IsZeroConstant(init)
                || FactContext.Unwrap(cond) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan } lt
                || FactContext.Unwrap(lt.LeftOperand) is not ILocalReferenceOperation ltIdx || !SymbolEqualityComparer.Default.Equals(ltIdx.Local, idx)
                || FactContext.Unwrap(lt.RightOperand) is not IParameterReferenceOperation { Parameter: var cp })
            {
                return false;
            }

            countParam = cp;
            return true;
        }

        private static bool EveryCallerPassesNullPairedZeroCapacityFields(
            CompilationFacts compFacts,
            IMethodSymbol method,
            INamedTypeSymbol ownerType,
            IParameterSymbol ptrParam,
            IParameterSymbol countParam)
        {
            IReadOnlyList<CallSite> sites = compFacts.GetCallIndex().SitesOf(method);
            if (sites.Count == 0)
            {
                return false;
            }

            IFieldSymbol? ptrField = null;
            IFieldSymbol? countField = null;
            foreach (CallSite site in sites)
            {
                if (site.FunctionRoot is null
                    || site.Arguments.FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.Parameter?.OriginalDefinition, ptrParam.OriginalDefinition)) is not { } pArg
                    || site.Arguments.FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.Parameter?.OriginalDefinition, countParam.OriginalDefinition)) is not { } cArg
                    || ResolveCopiedPrivateField(site.FunctionRoot, pArg.Value, ownerType) is not { } pf
                    || ResolveCopiedPrivateField(site.FunctionRoot, cArg.Value, ownerType) is not { } cf)
                {
                    return false;
                }

                ptrField ??= pf;
                countField ??= cf;
                if (!SymbolEqualityComparer.Default.Equals(ptrField, pf) || !SymbolEqualityComparer.Default.Equals(countField, cf))
                {
                    return false;
                }
            }

            return ptrField is not null && countField is not null
                && PointerNullImpliesZeroCountAcrossType(compFacts.BodiesOfType(ownerType), ptrField, countField);
        }

        private static IFieldSymbol? ResolveCopiedPrivateField(IOperation root, IOperation argVal, INamedTypeSymbol ownerType)
        {
            IOperation u = FactContext.Unwrap(argVal);
            if (u is ILocalReferenceOperation loc && FindSingleLocalInit(root, loc.Local) is { } init)
            {
                u = FactContext.Unwrap(init);
            }

            return u is IFieldReferenceOperation { Instance: IInstanceReferenceOperation, Field: { DeclaredAccessibility: Accessibility.Private } f }
                && SymbolEqualityComparer.Default.Equals(f.ContainingType.OriginalDefinition, ownerType.OriginalDefinition)
                ? f
                : null;
        }

        private static bool PointerNullImpliesZeroCountAcrossType(
            List<IOperation> bodies,
            IFieldSymbol ptrField,
            IFieldSymbol countField)
        {
            foreach (IOperation body in bodies)
            {
                bool sawNullPtrWrite = false;
                bool sawZeroCountWrite = false;
                foreach (ISimpleAssignmentOperation assign in body.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>())
                {
                    if (assign.Target is IFieldReferenceOperation fRef && SymbolEqualityComparer.Default.Equals(fRef.Field, ptrField))
                    {
                        if (IsPointerOrReferenceNull(assign.Value))
                        {
                            sawNullPtrWrite = true;
                        }
                        else if (!IsNativeMemoryAllocValue(body, assign.Value))
                        {
                            return false;
                        }
                    }
                    else if (assign.Target is IFieldReferenceOperation cRef && SymbolEqualityComparer.Default.Equals(cRef.Field, countField))
                    {
                        if (IsZeroConstant(assign.Value))
                        {
                            sawZeroCountWrite = true;
                        }
                    }
                }

                if (sawNullPtrWrite && !sawZeroCountWrite)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsNativeMemoryAllocValue(IOperation root, IOperation expr)
        {
            IOperation u = expr;
            while (u is IConversionOperation c)
            {
                u = c.Operand;
            }

            if (u is ILocalReferenceOperation loc && FindSingleLocalInit(root, loc.Local) is { } init)
            {
                u = init;
                while (u is IConversionOperation c)
                {
                    u = c.Operand;
                }
            }

            return u is IInvocationOperation call
                && WellKnown.IsLibraryType(call.TargetMethod.ContainingType, "System.Runtime.InteropServices.NativeMemory")
                && call.TargetMethod.Name is "Alloc" or "AllocZeroed" or "AlignedAlloc" or "AlignedAllocZeroed";
        }

        private static bool IsSingleBranch(IOperation branch, BranchKind kind)
        {
            IOperation u = UnwrapSingleBlock(branch);
            return u is IBranchOperation b && b.BranchKind == kind;
        }

        private static bool IsSingleVoidReturn(IOperation branch)
        {
            IOperation u = UnwrapSingleBlock(branch);
            return u is IReturnOperation { Kind: OperationKind.Return, ReturnedValue: null };
        }

                internal static IOperation UnwrapSingleBlock(IOperation branch) =>
            branch is IBlockOperation block && block.Operations.Length == sizeof(byte) ? block.Operations[0] : branch;

        internal static bool TrySingleDeclarator(IOperation op, out ILocalSymbol? symbol, out IOperation? initializer)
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

        private static bool IsZeroConstant(IOperation expr) =>
            expr.ConstantValue is { HasValue: true } cv && Analysis.ConstantReads.IntegerOfConstant(cv.Value) == 0;

        private static bool IsPointerOrReferenceNull(IOperation expr) =>
            Guards.ValidityTests.StripConversions(expr) is { ConstantValue: { HasValue: true, Value: null } } or IDefaultValueOperation;
    }
}
