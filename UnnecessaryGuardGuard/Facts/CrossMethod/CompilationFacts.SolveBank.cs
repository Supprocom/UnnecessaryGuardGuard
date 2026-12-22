using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        internal static bool SupportsSolveBank(ISymbolFacts symbolFacts) =>
            symbolFacts is NoSymbolFacts
                or CompilationFacts
                or OpenParameterFacts
                or SeededFacts
                or SnapshotThisFieldSeededFacts;

        internal static bool TryMatchAndReplaySolveReceipt(
            ISymbolFacts symbolFacts,
            SolveReceipt receipt,
            bool exactNeeded,
            out Footprint? replayReads)
        {
            replayReads = null;
            CompilationFacts? compFacts = symbolFacts.UnderlyingCompilationFacts;
            Request? running = compFacts?.CurrentRequest;
            if (!exactNeeded && !CanConsiderSuperset(compFacts, running, receipt))
            {
                return false;
            }

            if (!receipt.IsEmpty && !CanMatchSolveReceipt(symbolFacts, compFacts, running, receipt, exactNeeded))
            {
                return false;
            }

            using SolveReceipt.Scope suspended = SolveReceipt.Suspend();
            using Footprint.Recording recording = Footprint.Record(out Footprint reads);
            if (!receipt.IsEmpty && !ReplaySolveReceipt(symbolFacts, compFacts, receipt))
            {
                recording.Discard();
                return false;
            }

            if (!exactNeeded)
            {
                running?.MarkUpperBoundReuse();
            }

            replayReads = reads;
            return true;
        }

        /// <summary>
        /// Asks what a kept solve of the same needed blocks asked, in the order it asked, and stops at the first other answer. A solve asks
        /// the same next question as long as it gets the same answers, so up to there these are the questions a new solve would ask, and
        /// asking them computes nothing it would not. This serves where an answer was not known yet, so that looking could not compare it.
        /// </summary>
        internal static bool TryAskSolveReceipt(ISymbolFacts symbolFacts, SolveReceipt receipt, out Footprint? replayReads)
        {
            replayReads = null;
            CompilationFacts? compFacts = symbolFacts.UnderlyingCompilationFacts;
            if (receipt.IsEmpty || (compFacts is null && !(receipt.Calls.IsEmpty && receipt.OutCalls.IsEmpty && receipt.ValidatorsWithoutFacts.IsEmpty)))
            {
                return false;
            }

            using SolveReceipt.Scope suspended = SolveReceipt.Suspend();
            using Footprint.Recording recording = Footprint.Record(out Footprint reads);
            foreach ((SolveReceipt.Query kind, int index) in receipt.Order)
            {
                if (!AnswersAsKept(symbolFacts, compFacts, receipt, kind, index))
                {
                    recording.Discard();
                    return false;
                }
            }

            replayReads = reads;
            return true;
        }

        private static bool AnswersAsKept(ISymbolFacts symbolFacts, CompilationFacts? compFacts, SolveReceipt receipt, SolveReceipt.Query kind, int index)
        {
            switch (kind)
            {
                case SolveReceipt.Query.Fact:
                    (ISymbol symbol, ValueFact fact, DialCuts factCuts) = receipt.Facts[index];
                    return SolveReceipt.EffectiveFactOf(symbol, symbolFacts.FactOf(symbol)).SameAs(fact) && symbolFacts.CutsOfFact(symbol) == factCuts;
                case SolveReceipt.Query.Pure:
                    (IMethodSymbol method, bool pure, DialCuts pureCuts) = receipt.Pure[index];
                    return symbolFacts.IsPure(method) == pure && symbolFacts.CutsOfPure(method) == pureCuts;
                case SolveReceipt.Query.Shared:
                    (IFieldSymbol field, bool shared) = receipt.SharedFields[index];
                    return symbolFacts.IsShared(field) == shared;
                case SolveReceipt.Query.Member:
                    (IParameterSymbol parameter, IPropertySymbol member, ValueFact memberFact) = receipt.MemberFacts[index];
                    return SolveReceipt.EffectiveFactOf(member, symbolFacts.MemberFactOf(parameter, member)).SameAs(memberFact);
                case SolveReceipt.Query.Call:
                    (IMethodSymbol called, ImmutableArray<ValueFact> arguments, ValueFact? returned) = receipt.Calls[index];
                    return SolveReceipt.SameNullableFact(compFacts!.EvaluateCallWithArguments(called, arguments, compFacts), returned);
                case SolveReceipt.Query.OutCall:
                    (IMethodSymbol filled, ImmutableArray<ValueFact> inArguments, ImmutableDictionary<int, ValueFact>? outFacts) = receipt.OutCalls[index];
                    return SolveReceipt.SameOutFacts(compFacts!.OutFactsOfCall(filled, inArguments), outFacts);
                case SolveReceipt.Query.Validator:
                    return compFacts!.ValidatorPostFactsOf(receipt.ValidatorsWithoutFacts[index]).IsDefaultOrEmpty;
                default:
                    (IMethodSymbol helper, ImmutableArray<SyntaxNode> conditions) = receipt.ThrowHelpers[index];
                    return SolveReceipt.SameConditions(conditions, symbolFacts.ThrowHelperOf(helper));
            }
        }

        private static bool CanConsiderSuperset(CompilationFacts? compFacts, Request? running, SolveReceipt receipt)
        {
            if (running is not null)
            {
                return running.AllowUpperBoundReuse && receipt.IsLocalOnly;
            }

            return compFacts is null || AreAllTopLevelQueriesCached(compFacts, receipt);
        }

        private static bool AreAllTopLevelQueriesCached(CompilationFacts compFacts, SolveReceipt receipt)
        {
            for (int i = 0; i < receipt.Facts.Length; i++)
            {
                ISymbol key = receipt.Facts[i].Symbol;
                bool known = compFacts.IsProvablyTopSymbolFact(key)
                    || (compFacts._topFacts.TryGetValue(key, out SharedOnce<TopFactEntry>? lazy) && lazy.IsValueCreated)
                    || compFacts._across.TopFacts.Find(key, compFacts._mode, compFacts._removedByTree) is not null;
                if (!known)
                {
                    return false;
                }
            }

            for (int i = 0; i < receipt.Pure.Length; i++)
            {
                IMethodSymbol key = receipt.Pure[i].Method;
                bool known = (compFacts._topPure.TryGetValue(key, out SharedOnce<TopPureEntry>? lazy) && lazy.IsValueCreated)
                    || compFacts._across.TopPure.Find(key, compFacts._mode, compFacts._removedByTree) is not null;
                if (!known)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool CanMatchSolveReceipt(
            ISymbolFacts symbolFacts,
            CompilationFacts? compFacts,
            Request? running,
            SolveReceipt receipt,
            bool exactNeeded)
        {
            using SolveReceipt.Scope suspended = SolveReceipt.Suspend();
            using Footprint.Recording discarded = Footprint.Record(out _);
            discarded.Discard();
            long projectedSteps = running?.Steps ?? 0;
            return MatchSharedAndMembers(symbolFacts, compFacts, receipt)
                && MatchCallsAndOutCalls(compFacts, receipt)
                && MatchPureQueries(symbolFacts, running, receipt, exactNeeded, ref projectedSteps)
                && MatchFactQueries(symbolFacts, running, receipt, exactNeeded, ref projectedSteps);
        }

        private static bool MatchSharedAndMembers(ISymbolFacts symbolFacts, CompilationFacts? compFacts, SolveReceipt receipt)
        {
            for (int i = 0; i < receipt.SharedFields.Length; i++)
            {
                (IFieldSymbol field, bool expectedShared) = receipt.SharedFields[i];
                if (PeekSharedOnWrapper(symbolFacts, compFacts, field) != expectedShared)
                {
                    return false;
                }
            }

            for (int i = 0; i < receipt.MemberFacts.Length; i++)
            {
                (IParameterSymbol parameter, IPropertySymbol member, ValueFact expectedEffective) = receipt.MemberFacts[i];
                if (!TryPeekMemberFactOnWrapper(symbolFacts, compFacts, parameter, member, out ValueFact actualRaw)
                    || !SolveReceipt.EffectiveFactOf(member, actualRaw).SameAs(expectedEffective))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool PeekSharedOnWrapper(ISymbolFacts symbolFacts, CompilationFacts? compFacts, IFieldSymbol field)
        {
            if (symbolFacts is NoSymbolFacts)
            {
                return false;
            }

            if (symbolFacts is SnapshotThisFieldSeededFacts snap && snap.IsSeededField(field))
            {
                return false;
            }

            return compFacts is not null && compFacts.PeekIsSharedField(field);
        }

        private static bool TryPeekMemberFactOnWrapper(
            ISymbolFacts symbolFacts,
            CompilationFacts? compFacts,
            IParameterSymbol parameter,
            IPropertySymbol member,
            out ValueFact fact)
        {
            if (symbolFacts is NoSymbolFacts or SnapshotThisFieldSeededFacts)
            {
                fact = ValueFact.Top;
                return true;
            }

            if (symbolFacts is OpenParameterFacts open && open.IsOwnParameterSymbol(parameter))
            {
                fact = ValueFact.Top;
                return true;
            }

            if (compFacts is null)
            {
                fact = ValueFact.Top;
                return false;
            }

            return compFacts.TryPeekCachedMemberFact(parameter, member, out fact);
        }

        private bool TryPeekCachedMemberFact(IParameterSymbol parameter, IPropertySymbol member, out ValueFact fact)
        {
            var key = ((ISymbol)parameter.OriginalDefinition, (ISymbol)member.OriginalDefinition);
            if (_memberFacts.TryGetValue(key, out Lazy<Tracked<MemberFactAnswer>>? existing) && existing.IsValueCreated)
            {
                fact = existing.Value.Value.Fact;
                return true;
            }

            if (_across.MemberFacts.Find(key, _mode, _removedByTree) is { } acrossHit)
            {
                fact = acrossHit.Value.Fact;
                return true;
            }

            fact = MemberFactOf(parameter, member);
            return true;
        }

        private static bool MatchCallsAndOutCalls(CompilationFacts? compFacts, SolveReceipt receipt)
        {
            if (receipt.Calls.IsEmpty && receipt.OutCalls.IsEmpty)
            {
                return true;
            }

            if (compFacts is null)
            {
                return false;
            }

            for (int i = 0; i < receipt.Calls.Length; i++)
            {
                (IMethodSymbol method, ImmutableArray<ValueFact> args, ValueFact? expected) = receipt.Calls[i];
                if (!compFacts.TryPeekCallReturn(method, args, out ValueFact? actual)
                    || !SolveReceipt.SameNullableFact(actual, expected))
                {
                    return false;
                }
            }

            for (int i = 0; i < receipt.OutCalls.Length; i++)
            {
                (IMethodSymbol method, ImmutableArray<ValueFact> args, ImmutableDictionary<int, ValueFact>? expected) = receipt.OutCalls[i];
                if (!compFacts.TryPeekOutCallReturn(method, args, out ImmutableDictionary<int, ValueFact>? actual)
                    || !SolveReceipt.SameOutFacts(actual, expected))
                {
                    return false;
                }
            }

            return true;
        }

        private bool TryPeekCallReturn(IMethodSymbol definition, ImmutableArray<ValueFact> arguments, out ValueFact? returned)
        {
            if (_helperEvalDepth >= sizeof(short) + sizeof(byte))
            {
                returned = null;
                return true;
            }

            if (TryPeekPureCall(definition, arguments, out returned))
            {
                return true;
            }

            if (CurrentRequest is null && !IsAnswering)
            {
                var callKey = new CallKey(definition, arguments, Backing: null, _helperEvalDepth);
                if (_callReturns.TryGetValue(callKey, out Lazy<Tracked<ValueFact?>>? cached) && cached.IsValueCreated)
                {
                    returned = cached.Value.Value;
                    return true;
                }

                if (_across.CallReturns.Find(callKey, _mode, _removedByTree) is { } acrossHit)
                {
                    returned = acrossHit.Value;
                    return true;
                }
            }

            returned = null;
            return false;
        }

        private bool TryPeekOutCallReturn(
            IMethodSymbol definition,
            ImmutableArray<ValueFact> arguments,
            out ImmutableDictionary<int, ValueFact>? outFacts)
        {
            if (_helperEvalDepth >= sizeof(short))
            {
                outFacts = null;
                return true;
            }

            var key = new CallKey(definition, arguments, Backing: null, _helperEvalDepth);
            if (!_pureOutCallFacts.TryGetValue(key, out Tracked<PureOutCallEntry>? hit))
            {
                hit = _across.PureOutCallFacts.Find(key, _mode, _removedByTree);
            }

            if (hit is not null && CanPeekPureReceipt(hit.Value.Receipt))
            {
                outFacts = hit.Value.Facts;
                return true;
            }

            outFacts = null;
            return false;
        }

        private bool CanPeekPureReceipt(PureCallReceipt receipt)
        {
            if (receipt.IsEmpty)
            {
                return true;
            }

            if (CurrentRequest is { } running)
            {
                return CanReplayReceiptInRequest(running, receipt);
            }

            return ExecuteReceiptReplay(this, receipt);
        }

        private static bool MatchPureQueries(
            ISymbolFacts symbolFacts,
            Request? running,
            SolveReceipt receipt,
            bool exactNeeded,
            ref long projectedSteps)
        {
            for (int i = 0; i < receipt.Pure.Length; i++)
            {
                (IMethodSymbol method, bool expectedPure, DialCuts expectedCuts) = receipt.Pure[i];
                if (!TryPeekPureOnWrapper(symbolFacts, running, method, exactNeeded, ref projectedSteps, out bool actualPure, out DialCuts actualCuts)
                    || actualPure != expectedPure
                    || actualCuts != expectedCuts)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool TryPeekPureOnWrapper(
            ISymbolFacts symbolFacts,
            Request? running,
            IMethodSymbol method,
            bool allowTopCompute,
            ref long projectedSteps,
            out bool actualPure,
            out DialCuts actualCuts)
        {
            if (symbolFacts is NoSymbolFacts)
            {
                actualPure = false;
                actualCuts = DialCuts.None;
                return true;
            }

            if (symbolFacts.UnderlyingCompilationFacts is not { } compFacts)
            {
                actualPure = false;
                actualCuts = DialCuts.None;
                return false;
            }

            if (running is not null)
            {
                return compFacts.TryPeekPureValueInRequest(running, method.OriginalDefinition, ref projectedSteps, out actualPure, out actualCuts);
            }

            return compFacts.TryPeekTopPure(method.OriginalDefinition, allowTopCompute, out actualPure, out actualCuts);
        }

        private bool TryPeekTopPure(IMethodSymbol key, bool allowCompute, out bool isPure, out DialCuts cuts)
        {
            if (_topPure.TryGetValue(key, out SharedOnce<TopPureEntry>? existing) && existing.IsValueCreated)
            {
                isPure = existing.Value.IsPure;
                cuts = existing.Value.Cuts;
                return true;
            }

            if (_across.TopPure.Find(key, _mode, _removedByTree) is { } acrossHit)
            {
                isPure = acrossHit.IsPure;
                cuts = acrossHit.Cuts;
                return true;
            }

            if (!allowCompute)
            {
                isPure = false;
                cuts = DialCuts.None;
                return false;
            }

            TopPureEntry computed = GetTopPure(key);
            isPure = computed.IsPure;
            cuts = computed.Cuts;
            return true;
        }

        private bool TryPeekPureValueInRequest(
            Request running,
            ISymbol key,
            ref long projectedSteps,
            out bool actualPure,
            out DialCuts actualCuts)
        {
            if (running.Pure.TryGetValue(key, out Entry<bool>? seen))
            {
                actualPure = seen.Value;
                actualCuts = seen.Cuts;
                return true;
            }

            if (!_pureSlot.Shared.TryGetValue(key, out Shared<bool>? shared))
            {
                shared = _pureSlot.Across?.Find(key, _mode, _removedByTree) is { } fromAcross
                    ? _pureSlot.Shared.GetOrAdd(key, fromAcross)
                    : null;
            }

            if (shared is not null && running.CanReuseAtSteps(shared, projectedSteps))
            {
                projectedSteps += shared.Cost;
                actualPure = shared.Value;
                actualCuts = DialCuts.None;
                return true;
            }

            if (running.Depth >= _limits.CrossMethodDepth
                || (projectedSteps < _limits.CrossMethodSteps && running.Active.Contains(ClosureKey.OfSymbol(KindPure, key))))
            {
                actualPure = false;
                actualCuts = running.Cuts;
                return true;
            }

            actualPure = false;
            actualCuts = DialCuts.None;
            return false;
        }

        private static bool MatchFactQueries(
            ISymbolFacts symbolFacts,
            Request? running,
            SolveReceipt receipt,
            bool exactNeeded,
            ref long projectedSteps)
        {
            for (int i = 0; i < receipt.Facts.Length; i++)
            {
                (ISymbol symbol, ValueFact expectedEffective, DialCuts expectedCuts) = receipt.Facts[i];
                if (!TryPeekFactOnWrapper(symbolFacts, running, symbol, exactNeeded, ref projectedSteps, out ValueFact actualRaw, out DialCuts actualCuts)
                    || !SolveReceipt.EffectiveFactOf(symbol, actualRaw).SameAs(expectedEffective)
                    || actualCuts != expectedCuts)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool TryPeekFactOnWrapper(
            ISymbolFacts symbolFacts,
            Request? running,
            ISymbol symbol,
            bool allowTopCompute,
            ref long projectedSteps,
            out ValueFact actualRaw,
            out DialCuts actualCuts)
        {
            switch (symbolFacts)
            {
                case NoSymbolFacts:
                    actualRaw = ValueFact.Top;
                    actualCuts = DialCuts.None;
                    return true;
                case OpenParameterFacts open when open.TryPeekOwnParameter(symbol, out ValueFact argFact):
                    actualRaw = argFact;
                    actualCuts = DialCuts.None;
                    return true;
                case OpenParameterFacts open:
                    return TryPeekFactOnWrapper(open.InnerFacts, running, symbol, allowTopCompute, ref projectedSteps, out actualRaw, out actualCuts);
                case SnapshotThisFieldSeededFacts snap when snap.TryPeekSeeded(symbol, out ValueFact snapFact):
                    actualRaw = snapFact;
                    actualCuts = DialCuts.None;
                    return true;
                case SeededFacts seeded when seeded.TryPeekSeeded(symbol, out ValueFact seedFact):
                    actualRaw = seedFact;
                    actualCuts = DialCuts.None;
                    return true;
                default:
                    break;
            }

            if (symbolFacts.UnderlyingCompilationFacts is not { } compFacts)
            {
                actualRaw = ValueFact.Top;
                actualCuts = DialCuts.None;
                return false;
            }

            ISymbol key = symbol.OriginalDefinition;
            return running is not null
                ? compFacts.TryPeekFactValueInRequest(running, key, ref projectedSteps, out actualRaw, out actualCuts)
                : compFacts.TryPeekTopFact(key, allowTopCompute, out actualRaw, out actualCuts);
        }

        private bool TryPeekTopFact(ISymbol key, bool allowCompute, out ValueFact fact, out DialCuts cuts)
        {
            if (key is not (IParameterSymbol or IFieldSymbol or IPropertySymbol or IMethodSymbol))
            {
                fact = ValueFact.Top;
                cuts = DialCuts.None;
                return true;
            }

            if (IsProvablyTopSymbolFact(key) && _limits.CrossMethodSteps > sizeof(byte) && _limits.CrossMethodDepth > 0)
            {
                fact = ValueFact.Top;
                cuts = DialCuts.None;
                return true;
            }

            if (_topFacts.TryGetValue(key, out SharedOnce<TopFactEntry>? existing) && existing.IsValueCreated)
            {
                fact = existing.Value.Fact;
                cuts = existing.Value.Cuts;
                return true;
            }

            if (_across.TopFacts.Find(key, _mode, _removedByTree) is { } acrossHit)
            {
                fact = acrossHit.Fact;
                cuts = acrossHit.Cuts;
                return true;
            }

            if (!allowCompute)
            {
                fact = ValueFact.Top;
                cuts = DialCuts.None;
                return false;
            }

            TopFactEntry computed = GetTopFact(key);
            fact = computed.Fact;
            cuts = computed.Cuts;
            return true;
        }

        private bool TryPeekFactValueInRequest(
            Request running,
            ISymbol key,
            ref long projectedSteps,
            out ValueFact actualRaw,
            out DialCuts actualCuts)
        {
            if (running.Facts.TryGetValue(key, out Entry<ValueFact>? seen))
            {
                actualRaw = seen.Value;
                actualCuts = seen.Cuts;
                return true;
            }

            if (!_factSlot.Shared.TryGetValue(key, out Shared<ValueFact>? shared))
            {
                shared = _factSlot.Across?.Find(key, _mode, _removedByTree) is { } fromAcross
                    ? _factSlot.Shared.GetOrAdd(key, fromAcross)
                    : null;
            }

            if (shared is not null && running.CanReuseAtSteps(shared, projectedSteps))
            {
                projectedSteps += shared.Cost;
                actualRaw = shared.Value;
                actualCuts = DialCuts.None;
                return true;
            }

            if (projectedSteps == running.Steps
                && _factSlot.SharedAtDepth.TryGetValue((key, running.Depth), out SharedAtDepth<ValueFact>? depthCached)
                && running.CanReuseAtDepth(depthCached))
            {
                projectedSteps += running.ProjectedCostAtDepth(depthCached);
                actualRaw = depthCached.Value;
                actualCuts = depthCached.SubCuts;
                return true;
            }

            return TryPeekCutOrImmediateFactValue(running, key, ref projectedSteps, out actualRaw, out actualCuts);
        }

        private bool TryPeekCutOrImmediateFactValue(
            Request running,
            ISymbol key,
            ref long projectedSteps,
            out ValueFact actualRaw,
            out DialCuts actualCuts)
        {
            var closureId = ClosureKey.OfSymbol(KindFact, key);
            if (!_hasContractAttributes
                && (running.Depth >= _limits.CrossMethodDepth
                    || (projectedSteps < _limits.CrossMethodSteps && running.Active.Contains(closureId))))
            {
                actualRaw = ValueFact.Top;
                actualCuts = running.Cuts;
                return true;
            }

            if (running.Depth < _limits.CrossMethodDepth
                && projectedSteps + sizeof(byte) < _limits.CrossMethodSteps
                && !running.Active.Contains(closureId)
                && TryPeekImmediateRequestFact(key, out ValueFact immediateFact))
            {
                projectedSteps += sizeof(byte);
                actualRaw = immediateFact;
                actualCuts = DialCuts.None;
                return true;
            }

            actualRaw = ValueFact.Top;
            actualCuts = DialCuts.None;
            return false;
        }

        private static bool ReplaySolveReceipt(ISymbolFacts symbolFacts, CompilationFacts? compFacts, SolveReceipt receipt)
        {
            for (int i = 0; i < receipt.Facts.Length; i++)
            {
                (ISymbol symbol, ValueFact expectedEffective, DialCuts expectedCuts) = receipt.Facts[i];
                ValueFact raw = symbolFacts.FactOf(symbol);
                if (!SolveReceipt.EffectiveFactOf(symbol, raw).SameAs(expectedEffective) || symbolFacts.CutsOfFact(symbol) != expectedCuts)
                {
                    return false;
                }
            }

            for (int i = 0; i < receipt.Pure.Length; i++)
            {
                (IMethodSymbol method, bool expectedPure, DialCuts expectedCuts) = receipt.Pure[i];
                if (symbolFacts.IsPure(method) != expectedPure || symbolFacts.CutsOfPure(method) != expectedCuts)
                {
                    return false;
                }
            }

            for (int i = 0; i < receipt.SharedFields.Length; i++)
            {
                (IFieldSymbol field, bool expectedShared) = receipt.SharedFields[i];
                if (symbolFacts.IsShared(field) != expectedShared)
                {
                    return false;
                }
            }

            return ReplayMembersHelpersAndCalls(symbolFacts, compFacts, receipt);
        }

        private static bool ReplayMembersHelpersAndCalls(ISymbolFacts symbolFacts, CompilationFacts? compFacts, SolveReceipt receipt)
        {
            for (int i = 0; i < receipt.MemberFacts.Length; i++)
            {
                (IParameterSymbol parameter, IPropertySymbol member, ValueFact expectedEffective) = receipt.MemberFacts[i];
                if (!SolveReceipt.EffectiveFactOf(member, symbolFacts.MemberFactOf(parameter, member)).SameAs(expectedEffective))
                {
                    return false;
                }
            }

            for (int i = 0; i < receipt.ThrowHelpers.Length; i++)
            {
                (IMethodSymbol method, ImmutableArray<SyntaxNode> conditions) = receipt.ThrowHelpers[i];
                if (!SolveReceipt.SameConditions(conditions, symbolFacts.ThrowHelperOf(method)))
                {
                    return false;
                }
            }

            if (compFacts is not null)
            {
                for (int i = 0; i < receipt.ValidatorsWithoutFacts.Length; i++)
                {
                    if (!compFacts.ValidatorPostFactsOf(receipt.ValidatorsWithoutFacts[i]).IsDefaultOrEmpty)
                    {
                        return false;
                    }
                }

                for (int i = 0; i < receipt.Calls.Length; i++)
                {
                    (IMethodSymbol method, ImmutableArray<ValueFact> args, ValueFact? expected) = receipt.Calls[i];
                    if (!SolveReceipt.SameNullableFact(compFacts.EvaluateCallWithArguments(method, args, compFacts), expected))
                    {
                        return false;
                    }
                }

                for (int i = 0; i < receipt.OutCalls.Length; i++)
                {
                    (IMethodSymbol method, ImmutableArray<ValueFact> args, ImmutableDictionary<int, ValueFact>? expected) = receipt.OutCalls[i];
                    if (!SolveReceipt.SameOutFacts(compFacts.OutFactsOfCall(method, args), expected))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
