using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        private static readonly ConditionalWeakTable<IOperation, Dictionary<ISymbol, IOperation[]>> SourcesByRoot = new();

        /// <summary>
        /// True when what flows into <paramref name="value"/> comes through a chain of helpers longer than
        /// <c>ugg_limit_cross_method_depth</c>, so that a proof about it stopped before the end of the chain: the calls in the
        /// value and in the writes, under <paramref name="root"/>, of what it reads, and in each helper the same for what it
        /// returns or writes back. A recursive helper is such a chain.
        /// </summary>
        public bool HelperChainPassesDepth(IOperation value, IOperation root)
        {
            var maxChain = new Dictionary<ISymbol, int>(SymbolEqualityComparer.Default);
            var visiting = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            var frames = new Stack<ChainFrame>();
            if (TryPushFrame(frames, new[] { value }, SourcesFor(root), owner: null, depth: 0, visiting))
            {
                return true;
            }

            while (frames.Count > 0)
            {
                var frame = frames.Peek();
                if (frame.Index >= frame.Callees.Count)
                {
                    frames.Pop();
                    if (frame.Owner is { } finished)
                    {
                        visiting.Remove(finished);
                        maxChain[finished] = frame.Height;
                        if (frames.Count > 0)
                        {
                            frames.Peek().NoteChild(frame.Height);
                        }
                    }

                    continue;
                }

                var (helper, nextRoot) = frame.Callees[frame.Index++];
                if (visiting.Contains(helper))
                {
                    return true;
                }

                if (maxChain.TryGetValue(helper, out int known))
                {
                    if (known >= _limits.CrossMethodDepth - frame.Depth)
                    {
                        return true;
                    }

                    frame.NoteChild(known);
                    continue;
                }

                Dictionary<ISymbol, IOperation[]> nextSources = SourcesFor(nextRoot);
                if (TryPushFrame(frames, HandedOut(helper, nextRoot, nextSources), nextSources, helper, frame.Depth + 1, visiting))
                {
                    return true;
                }
            }

            return false;
        }

        private bool TryPushFrame(
            Stack<ChainFrame> frames,
            IEnumerable<IOperation> values,
            Dictionary<ISymbol, IOperation[]> sources,
            IMethodSymbol? owner,
            int depth,
            HashSet<ISymbol> visiting)
        {
            var callees = new List<(IMethodSymbol Helper, IOperation Root)>();
            var seen = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (var call in CallsInto(values, sources))
            {
                var helper = call.TargetMethod.OriginalDefinition;
                if (!seen.Add(helper) || !IsFollowedHelper(helper) || _bodies.BodyOf(helper) is null)
                {
                    continue;
                }

                IMethodSymbol end = helper;
                ImmutableArray<ValueFact> unknown = helper.Parameters.Select(static _ => ValueFact.Top).ToImmutableArray();
                if (!FollowPassThrough(ref end, ref unknown) || _bodies.BodyOf(end) is not { } next)
                {
                    return true;
                }

                if (depth >= _limits.CrossMethodDepth)
                {
                    return true;
                }

                callees.Add((end, next.Root));
            }

            if (owner is not null)
            {
                visiting.Add(owner);
            }

            frames.Push(new ChainFrame(owner, depth, callees));
            return false;
        }

        // Goes from a helper to the end of the helpers that only pass the call on, in a loop, and gives the arguments that
        // arrive there. False when they come back to a helper already passed.
        private bool FollowPassThrough(ref IMethodSymbol helper, ref ImmutableArray<ValueFact> arguments)
        {
            var passed = new HashSet<ISymbol>(SymbolEqualityComparer.Default) { helper };
            while (PassedOnBy(helper) is { } step)
            {
                if (!passed.Add(step.Next))
                {
                    return false;
                }

                ImmutableArray<ValueFact> arriving = arguments;
                arguments = step.From.Select(ordinal => arriving[ordinal]).ToImmutableArray();
                helper = step.Next;
            }

            return true;
        }

        // The helper whose whole body returns one call that hands its own parameters on unchanged, with the ordinal of the
        // parameter behind each argument of that call.
        private (IMethodSymbol Next, ImmutableArray<int> From)? PassedOnBy(IMethodSymbol helper)
        {
            if (ForwardedReturnOf(helper) is not IInvocationOperation { Instance: null or IInstanceReferenceOperation } call
                || call.Arguments.IsEmpty)
            {
                return null;
            }

            IMethodSymbol next = call.TargetMethod.OriginalDefinition;
            if (!IsFollowedHelper(next) || next.ReturnsVoid || next.Parameters.Length != call.Arguments.Length
                || _bodies.BodyOf(next) is null)
            {
                return null;
            }

            var from = new int[call.Arguments.Length];
            foreach (IArgumentOperation argument in call.Arguments)
            {
                if (argument is not { Parameter: { RefKind: RefKind.None } target, Value: IParameterReferenceOperation { Parameter: var source } }
                    || !SymbolEqualityComparer.Default.Equals(source.ContainingSymbol, helper))
                {
                    return null;
                }

                from[target.Ordinal] = source.Ordinal;
            }

            return (next, from.ToImmutableArray());
        }

        private static IEnumerable<IOperation> HandedOut(IMethodSymbol helper, IOperation root, Dictionary<ISymbol, IOperation[]> sources) =>
            GetReturnInfo(root).ValueOperations
                .Concat(helper.Parameters.Where(IsWrittenBack).SelectMany(parameter => SourcesOf(parameter, sources)));

        // Whether the helper is as deep as the setting allows, so that it isn't read; where it could have been, that is recorded.
        private bool DepthReached(IMethodSymbol definition)
        {
            NoteHelperMargin(_limits.CrossMethodDepth);
            if (_helperEvalDepth < _limits.CrossMethodDepth)
            {
                return false;
            }

            Analysis.DialHits.Note(Analysis.DialKind.CrossMethodDepth, definition.DeclarationsIn(_compilation).FirstOrDefault()?.GetSyntax());
            return true;
        }

        // The calls in the values, and in every write of what they read, transitively.
        private static IEnumerable<IInvocationOperation> CallsInto(IEnumerable<IOperation> values, Dictionary<ISymbol, IOperation[]> sources)
        {
            var read = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            var pending = new Stack<IOperation>(values);
            var visited = new HashSet<IOperation>();
            while (pending.Count > 0)
            {
                foreach (var node in pending.Pop().DescendantsAndSelf())
                {
                    if (!visited.Add(node))
                    {
                        continue;
                    }

                    if (node is IInvocationOperation call)
                    {
                        yield return call;
                    }

                    if (ReadOrWritten(node) is { } symbol && read.Add(symbol))
                    {
                        foreach (var source in SourcesOf(symbol, sources))
                        {
                            pending.Push(source);
                        }
                    }
                }
            }
        }

        private static ISymbol? ReadOrWritten(IOperation node) =>
            node switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                IFieldReferenceOperation field => field.Field,
                IPropertyReferenceOperation property => property.Property,
                _ => null,
            };

        private static Dictionary<ISymbol, IOperation[]> SourcesFor(IOperation root) =>
            SourcesByRoot.GetValue(root, static r => BuildSourceIndex(r));

        // What a value of the symbol can come from: what is assigned or matched into it, and a call that takes it by reference.
        private static IOperation[] SourcesOf(ISymbol symbol, Dictionary<ISymbol, IOperation[]> sources) =>
            sources.TryGetValue(symbol, out var found) ? found : Array.Empty<IOperation>();

        private static Dictionary<ISymbol, IOperation[]> BuildSourceIndex(IOperation root)
        {
            var buckets = new Dictionary<ISymbol, List<IOperation>>(SymbolEqualityComparer.Default);
            var seenInNode = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (var node in root.DescendantsAndSelf())
            {
                switch (node)
                {
                    case IVariableDeclaratorOperation declarator:
                        if (declarator.GetVariableInitializer()?.Value is { } initial)
                        {
                            AddSource(buckets, declarator.Symbol, initial);
                        }

                        break;
                    case IAssignmentOperation write:
                        AddNamedSources(buckets, write.Target, write.Value, seenInNode);
                        break;
                    case IForEachLoopOperation loop:
                        seenInNode.Clear();
                        foreach (var local in loop.Locals)
                        {
                            if (seenInNode.Add(local))
                            {
                                AddSource(buckets, local, loop.Collection);
                            }
                        }

                        break;
                    case IDeclarationPatternOperation declarationPattern:
                        AddPatternSource(buckets, declarationPattern, declarationPattern.DeclaredSymbol);
                        break;
                    case IRecursivePatternOperation recursivePattern:
                        AddPatternSource(buckets, recursivePattern, recursivePattern.DeclaredSymbol);
                        break;
                    case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument:
                        if (argument.Parent is { } parent)
                        {
                            AddNamedSources(buckets, argument.Value, parent, seenInNode);
                        }

                        break;
                    default:
                        break;
                }
            }

            var result = new Dictionary<ISymbol, IOperation[]>(buckets.Count, SymbolEqualityComparer.Default);
            foreach (var entry in buckets)
            {
                result.Add(entry.Key, entry.Value.ToArray());
            }

            return result;
        }

        private static void AddNamedSources(
            Dictionary<ISymbol, List<IOperation>> buckets,
            IOperation target,
            IOperation source,
            HashSet<ISymbol> seenInNode)
        {
            if (target is ILocalReferenceOperation local)
            {
                AddSource(buckets, local.Local, source);
                return;
            }

            if (target is IParameterReferenceOperation parameter)
            {
                AddSource(buckets, parameter.Parameter, source);
                return;
            }

            seenInNode.Clear();
            foreach (var node in target.DescendantsAndSelf())
            {
                if (ReadOrWritten(node) is { } symbol && seenInNode.Add(symbol))
                {
                    AddSource(buckets, symbol, source);
                }
            }
        }

        private static void AddPatternSource(
            Dictionary<ISymbol, List<IOperation>> buckets,
            IOperation pattern,
            ISymbol? declared)
        {
            if (declared is not null && Matched(pattern) is { } matched)
            {
                AddSource(buckets, declared, matched);
            }
        }

        private static void AddSource(Dictionary<ISymbol, List<IOperation>> buckets, ISymbol symbol, IOperation source)
        {
            if (!buckets.TryGetValue(symbol, out var list))
            {
                list = new List<IOperation>();
                buckets[symbol] = list;
            }

            list.Add(source);
        }

        private static IOperation? Matched(IOperation pattern)
        {
            for (var current = pattern.Parent; current is not null; current = current.Parent)
            {
                switch (current)
                {
                    case IIsPatternOperation test:
                        return test.Value;
                    case ISwitchExpressionOperation choice:
                        return choice.Value;
                    case ISwitchOperation choice:
                        return choice.Value;
                    default:
                        break;
                }
            }

            return null;
        }

        private static bool IsWrittenBack(IParameterSymbol parameter) => parameter.RefKind is RefKind.Ref or RefKind.Out;

        // A call that can't run another body, and that hands out a value: what it returns, or what it writes back.
        private static bool IsFollowedHelper(IMethodSymbol definition) =>
            !(definition.IsAbstract || definition.IsVirtual || (definition.IsOverride && !definition.IsSealed)
                || definition.ContainingType is not { } owner || owner.TypeKind == TypeKind.Interface)
            && definition.MethodKind is MethodKind.Ordinary
            && !definition.IsAsync && !definition.IsExtern && definition.RefKind == RefKind.None
            && (!definition.ReturnsVoid || definition.Parameters.Any(IsWrittenBack));

        private sealed class ChainFrame
        {
            public ChainFrame(IMethodSymbol? owner, int depth, List<(IMethodSymbol Helper, IOperation Root)> callees)
            {
                Owner = owner;
                Depth = depth;
                Callees = callees;
            }

            public IMethodSymbol? Owner { get; }

            public int Depth { get; }

            public List<(IMethodSymbol Helper, IOperation Root)> Callees { get; }

            public int Index { get; set; }

            public int Height { get; set; }

            public void NoteChild(int childHeight)
            {
                int candidate = childHeight + 1;
                if (candidate > Height)
                {
                    Height = candidate;
                }
            }
        }
    }
}
