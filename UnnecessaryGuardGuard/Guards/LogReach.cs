using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// How far each method of one compilation reaches a logging sink, solved once. A method's level is <see cref="CallSink.Some"/> when one
    /// of its calls is above <see cref="CallSink.None"/>, and <see cref="CallSink.Every"/> when no path from its entry to its exit avoids the
    /// blocks of the calls that are <see cref="CallSink.Every"/>. Methods that call each other are solved together, callees first, in rounds:
    /// all start at None, and a round reads what the rounds before it left. Levels only go up, so the answer is the least one: it depends on
    /// no walk order, thread or depth. No step here recurses, so a chain of any length is followed.
    /// </summary>
    internal sealed class LogReach
    {
        private static readonly ConditionalWeakTable<Compilation, LogReach> Tables = new();

        private readonly Compilation _compilation;
        private readonly ConcurrentDictionary<IMethodSymbol, Lazy<Summary>> _summaries = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<IMethodSymbol, CallSinkResult> _answers = new(SymbolEqualityComparer.Default);

        // One group is solved and kept whole before another thread asks which of its methods still have no answer.
        private readonly object _solving = new();
        private long _steps;

        private LogReach(Compilation compilation) => _compilation = compilation;

        public static LogReach Of(Compilation compilation) => Tables.GetValue(compilation, static key => new LogReach(key));

        /// <summary>The work done so far: methods and calls read, raised levels handed to a caller, flow graph blocks walked.</summary>
        internal long Steps => Interlocked.Read(ref _steps);

        /// <summary>What <paramref name="method"/>, whose body UGG can read, reaches, and the chain to it.</summary>
        public CallSinkResult Answer(IMethodSymbol method)
        {
            var asked = method.OriginalDefinition;
            if (_answers.TryGetValue(asked, out var known))
            {
                return known;
            }

            // The bodies are read before the lock, so that threads read them side by side.
            var seen = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default) { asked };
            var pending = new Stack<IMethodSymbol>();
            pending.Push(asked);
            while (pending.Count > 0)
            {
                foreach (var call in SummaryOf(pending.Pop()).Calls)
                {
                    if (call.Callee is { } callee && !_answers.ContainsKey(callee) && seen.Add(callee))
                    {
                        pending.Push(callee);
                    }
                }
            }

            lock (_solving)
            {
                if (!_answers.ContainsKey(asked))
                {
                    SolveFrom(asked);
                }

                return _answers[asked];
            }
        }

        // Tarjan's strongly connected components with a stack of its own: a group comes out after every group it calls.
        private void SolveFrom(IMethodSymbol root)
        {
            var visits = new Dictionary<IMethodSymbol, Visit>(SymbolEqualityComparer.Default);
            var open = new Stack<Visit>();
            var walk = new Stack<Visit>();
            Enter(root);
            while (walk.Count > 0)
            {
                var visit = walk.Peek();
                if (visit.Next < visit.Summary.Calls.Count)
                {
                    if (visit.Summary.Calls[visit.Next++].Callee is { } callee && !_answers.ContainsKey(callee))
                    {
                        if (!visits.TryGetValue(callee, out var reached))
                        {
                            Enter(callee);
                        }
                        else if (reached.Open)
                        {
                            visit.Low = Math.Min(visit.Low, reached.Index);
                        }
                    }

                    continue;
                }

                walk.Pop();
                if (walk.Count > 0)
                {
                    walk.Peek().Low = Math.Min(walk.Peek().Low, visit.Low);
                }

                if (visit.Low != visit.Index)
                {
                    continue;
                }

                var group = new List<Visit>();
                Visit member;
                do
                {
                    member = open.Pop();
                    member.Open = false;
                    group.Add(member);
                }
                while (!ReferenceEquals(member, visit));

                SolveGroup(group);
            }

            void Enter(IMethodSymbol method)
            {
                var visit = new Visit(method, SummaryOf(method), visits.Count);
                visits.Add(method, visit);
                open.Push(visit);
                walk.Push(visit);
            }
        }

        private void SolveGroup(List<Visit> group)
        {
            var members = new Dictionary<IMethodSymbol, Member>(SymbolEqualityComparer.Default);
            foreach (var visit in group)
            {
                members.Add(visit.Method, new Member(visit.Method, visit.Summary));
            }

            var round = new List<Member>(members.Values);
            foreach (var member in round)
            {
                Seed(member, members);
            }

            var raised = new List<(Member Member, CallSink Level)>();
            var queued = new HashSet<Member>();
            while (round.Count > 0)
            {
                raised.Clear();
                foreach (var member in round)
                {
                    var level = LevelOf(member);
                    if (level > member.Level)
                    {
                        raised.Add((member, level));
                    }
                }

                // The chain is taken as the level first rises, from what earlier rounds left, so it never runs in a circle.
                foreach (var (member, level) in raised)
                {
                    if (member.Level == CallSink.None)
                    {
                        member.Chain = new ChainLink(member.Summary.Place, member.FirstChain());
                    }

                    member.Level = level;
                }

                round = new List<Member>();
                queued.Clear();
                foreach (var (member, level) in raised)
                {
                    foreach (var (caller, site) in member.Callers)
                    {
                        Interlocked.Increment(ref _steps);
                        caller.Set(site, level, member.Chain);
                        if (caller.Level != CallSink.Every && queued.Add(caller))
                        {
                            round.Add(caller);
                        }
                    }
                }
            }

            foreach (var member in members.Values)
            {
                _answers[member.Method] = member.Level == CallSink.None ? CallSinkResult.None : new CallSinkResult(member.Level, member.Chain);
            }
        }

        // What a member's calls reach before the first round: the logging APIs and the methods already answered. A call inside the group
        // waits for the method it calls.
        private void Seed(Member member, Dictionary<IMethodSymbol, Member> members)
        {
            for (var site = 0; site < member.Summary.Calls.Count; site++)
            {
                var call = member.Summary.Calls[site];
                if (call.Callee is not { } callee)
                {
                    member.Set(site, call.Sink, call.Chain);
                }
                else if (_answers.TryGetValue(callee, out var answered))
                {
                    member.Set(site, answered.Level, answered.Chain);
                }
                else
                {
                    members[callee].Callers.Add((member, site));
                }
            }
        }

        private CallSink LevelOf(Member member)
        {
            if (!member.Any)
            {
                return CallSink.None;
            }

            if (!member.BlockedMore)
            {
                return CallSink.Some;
            }

            member.BlockedMore = false;
            return member.Summary.Successors is { } successors && !ExitAvoiding(successors, member.Summary.Exit, member.Blocked)
                ? CallSink.Every
                : CallSink.Some;
        }

        // True when the exit can be reached from the entry without passing through a blocked block (a throw ends a path).
        private bool ExitAvoiding(int[][] successors, int exit, HashSet<int> blocked)
        {
            var seen = new HashSet<int>();
            var pending = new Stack<int>();
            pending.Push(0);
            while (pending.Count > 0)
            {
                var block = pending.Pop();
                if (blocked.Contains(block) || !seen.Add(block))
                {
                    continue;
                }

                Interlocked.Increment(ref _steps);
                if (block == exit)
                {
                    return true;
                }

                foreach (var next in successors[block])
                {
                    pending.Push(next);
                }
            }

            return false;
        }

        private Summary SummaryOf(IMethodSymbol method) =>
            _summaries.GetOrAdd(method, key => new Lazy<Summary>(() => Read(key), LazyThreadSafetyMode.ExecutionAndPublication)).Value;

        // The flow graph of one method, reduced to its blocks, their edges and what each call in them is, in the order of the blocks.
        private Summary Read(IMethodSymbol method)
        {
            Interlocked.Increment(ref _steps);
            if (!SiteColumnRules.CanInspectHelperBody(_compilation, method, out var body) || body is not { } inspected)
            {
                return new Summary(string.Empty, null, 0, Array.Empty<Call>());
            }

            var graph = inspected switch
            {
                IMethodBodyOperation whole => ControlFlowGraph.Create(whole),
                IBlockOperation block => ControlFlowGraph.Create(block),
                _ => null,
            };
            var found = graph is null
                ? SiteColumnRules.Nodes(inspected).OfType<IInvocationOperation>().Select(inner => (Block: -1, Inner: inner))
                : graph.Blocks.SelectMany(block => block.Operations.Concat(block.BranchValue is { } value ? new[] { value } : Array.Empty<IOperation>())
                    .SelectMany(operation => operation.DescendantsAndSelf()).OfType<IInvocationOperation>().Select(inner => (Block: block.Ordinal, Inner: inner)));
            var calls = new List<Call>();
            foreach (var (block, inner) in found)
            {
                Interlocked.Increment(ref _steps);
                if (SiteColumnRules.IsCompiledOut(_compilation, inner))
                {
                    continue;
                }

                if (SiteColumnRules.IsKnownLoggingApi(_compilation, inner))
                {
                    if (!SiteColumnRules.IsBelowInformation(_compilation, inner))
                    {
                        calls.Add(new Call(block, null, CallSink.Every, new ChainLink(SiteColumnRules.PlaceOf(inner.Syntax.GetLocation()), null)));
                    }
                }
                else if (SiteColumnRules.CanInspectHelperBody(_compilation, inner.TargetMethod, out _))
                {
                    calls.Add(new Call(block, inner.TargetMethod.OriginalDefinition, CallSink.None, null));
                }
            }

            var successors = graph?.Blocks.Select(block => new[] { block.FallThroughSuccessor?.Destination, block.ConditionalSuccessor?.Destination }
                .OfType<BasicBlock>().Select(next => next.Ordinal).ToArray()).ToArray();
            var exit = graph?.Blocks.First(block => block.Kind == BasicBlockKind.Exit).Ordinal ?? 0;
            return new Summary(SiteColumnRules.PlaceOf(method.Locations.FirstOrDefault(location => location.IsInSource)), successors, exit, calls);
        }

        /// <summary>One call: a logging API (<c>Callee</c> null, with its chain of one place), or a method whose body UGG can read.</summary>
        private sealed record Call(int Block, IMethodSymbol? Callee, CallSink Sink, ChainLink? Chain);

        private sealed record Summary(string Place, int[][]? Successors, int Exit, IReadOnlyList<Call> Calls);

        private sealed class Visit
        {
            public Visit(IMethodSymbol method, Summary summary, int index)
            {
                Method = method;
                Summary = summary;
                Index = index;
                Low = index;
            }

            public IMethodSymbol Method { get; }

            public Summary Summary { get; }

            public int Index { get; }

            public int Low { get; set; }

            public int Next { get; set; }

            public bool Open { get; set; } = true;
        }

        // One method of the group being solved: what each of its calls reaches so far.
        private sealed class Member
        {
            private int _first = int.MaxValue;
            private ChainLink? _firstChain;

            public Member(IMethodSymbol method, Summary summary)
            {
                Method = method;
                Summary = summary;
            }

            public IMethodSymbol Method { get; }

            public Summary Summary { get; }

            public List<(Member Caller, int Site)> Callers { get; } = new();

            public HashSet<int> Blocked { get; } = new();

            public bool Any => _first != int.MaxValue;

            public bool BlockedMore { get; set; }

            public CallSink Level { get; set; }

            public ChainLink? Chain { get; set; }

            // The first call in the order of the blocks that is above None, and its chain.
            public ChainLink? FirstChain() => _firstChain;

            public void Set(int site, CallSink level, ChainLink? chain)
            {
                if (level == CallSink.None)
                {
                    return;
                }

                if (site < _first)
                {
                    _first = site;
                    _firstChain = chain;
                }

                var block = Summary.Calls[site].Block;
                if (level == CallSink.Every && block >= 0 && Blocked.Add(block))
                {
                    BlockedMore = true;
                }
            }
        }
    }
}
