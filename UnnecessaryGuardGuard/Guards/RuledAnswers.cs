using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Narrowings that lose nothing, each by a fact about the whole program: a skipped value that was recorded where it was made, a
    /// zero that answers "not mine" to the runtime, and a constant for an optional filter that keeps every item. What can't be shown
    /// stays a finding.
    /// </summary>
    internal static class RuledAnswers
    {
        // Keyed by (compilation, method.OriginalDefinition): the sole caller supplies GuardWalker.IsRecording, which depends only on compilation and the operation.
        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<IMethodSymbol, bool>> EmptyOnlyRecordedCache = new();
        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<IMethodSymbol, bool>> ResolversOnlyCache = new();
        private static readonly ConditionalWeakTable<IOperation, Dictionary<ILocalSymbol, ImmutableArray<IOperation>>> LocalWritesCache = new();

        // The test passes over an empty text, and the method that made the text gives an empty one only after it has said so.
        public static bool SkipsOnlyWhatWasRecorded(Compilation compilation, IConditionalOperation skip, bool firesWhenConditionFalse, Func<IOperation, bool> traces)
        {
            if (firesWhenConditionFalse
                || Stripped(skip.Condition) is not IInvocationOperation { TargetMethod: { Name: nameof(string.IsNullOrEmpty) or nameof(string.IsNullOrWhiteSpace), ContainingType.SpecialType: SpecialType.System_String } } test
                || test.Arguments.Length != 1)
            {
                return false;
            }

            var tested = Stripped(test.Arguments[0].Value);
            var source = tested as IInvocationOperation
                ?? (tested is ILocalReferenceOperation local && WrittenValues(local) is [var only] ? Stripped(only) as IInvocationOperation : null);
            return source is not null && AnswersEmptyOnlyRecorded(compilation, source.TargetMethod, traces, new HashSet<ISymbol>(SymbolEqualityComparer.Default));
        }

        // Every value the method returns is never empty, or comes after a log, a print or a throw in its own block.
        private static bool AnswersEmptyOnlyRecorded(Compilation compilation, IMethodSymbol method, Func<IOperation, bool> traces, HashSet<ISymbol> asked)
        {
            if (method.IsVirtual || method.IsOverride || method.IsAbstract || method.IsAsync)
            {
                return false;
            }

            var declarations = method.DeclarationsIn(compilation);
            if (declarations.Length != 1)
            {
                return false;
            }

            var key = method.OriginalDefinition;
            var cache = EmptyOnlyRecordedCache.GetValue(compilation, static _ => new ConcurrentDictionary<IMethodSymbol, bool>(SymbolEqualityComparer.Default));
            if (cache.TryGetValue(key, out var cached))
            {
                return cached;
            }

            // Pure AND-conjunctive recursion with cycle answer false: a node reaching an active ancestor is false from any root.
            if (!asked.Add(key))
            {
                return false;
            }

            var answer = ComputeAnswersEmptyOnlyRecorded(compilation, declarations[0], traces, asked);
            asked.Remove(key);
            cache.TryAdd(key, answer);
            return answer;
        }

        private static bool ComputeAnswersEmptyOnlyRecorded(Compilation compilation, SyntaxReference declaration, Func<IOperation, bool> traces, HashSet<ISymbol> asked)
        {
            var syntax = declaration.GetSyntax();
            if (CompilationModels.Of(compilation, syntax.SyntaxTree).GetOperation(syntax) is not { } body)
            {
                return false;
            }

            var bodyFunction = FunctionOf(body);
            var exits = new List<IReturnOperation>();
            foreach (var node in body.DescendantsAndSelf())
            {
                if (node is not IReturnOperation exit)
                {
                    continue;
                }

                if (exit.Kind != OperationKind.Return)
                {
                    return false;
                }

                if (ReferenceEquals(FunctionOf(exit), bodyFunction))
                {
                    exits.Add(exit);
                }
            }

            if (exits.Count == 0)
            {
                return false;
            }

            foreach (var exit in exits)
            {
                if (exit.ReturnedValue is not { } value
                    || (!Recorded(exit, traces) && !NeverEmpty(compilation, value, traces, asked)))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool NeverEmpty(Compilation compilation, IOperation value, Func<IOperation, bool> traces, HashSet<ISymbol> asked)
        {
            var stripped = Stripped(value);
            if (stripped.ConstantValue is { HasValue: true, Value: string text })
            {
                return !string.IsNullOrWhiteSpace(text);
            }

            return stripped switch
            {
                IThrowOperation => true,
                IInvocationOperation { TargetMethod: { Name: nameof(System.IO.Path.GetFullPath) } full }
                    when WellKnown.IsLibraryType(full.ContainingType, "System.IO.Path") => true,
                IInvocationOperation call => AnswersEmptyOnlyRecorded(compilation, call.TargetMethod, traces, asked),
                IConditionalOperation { WhenFalse: { } otherwise } choice =>
                    NeverEmpty(compilation, choice.WhenTrue, traces, asked) && NeverEmpty(compilation, otherwise, traces, asked),
                ISwitchExpressionOperation choice => choice.Arms.All(arm => NeverEmpty(compilation, arm.Value, traces, asked)),
                ILocalReferenceOperation local => AllNeverEmpty(compilation, WrittenValues(local), traces, asked),
                _ => false,
            };
        }

        private static bool AllNeverEmpty(Compilation compilation, ImmutableArray<IOperation> written, Func<IOperation, bool> traces, HashSet<ISymbol> asked)
        {
            if (written.Length == 0)
            {
                return false;
            }

            for (var i = 0; i < written.Length; i++)
            {
                if (!NeverEmpty(compilation, written[i], traces, asked))
                {
                    return false;
                }
            }

            return true;
        }

        // What the local is given, or nothing when it is also written in a way that gives no value to look at.
        private static ImmutableArray<IOperation> WrittenValues(ILocalReferenceOperation reference)
        {
            IOperation top = reference;
            while (top.Parent is { } parent)
            {
                top = parent;
            }

            var writes = LocalWritesCache.GetValue(top, BuildLocalWrites);
            return writes.TryGetValue(reference.Local, out var values) ? values : ImmutableArray<IOperation>.Empty;
        }

        private static Dictionary<ILocalSymbol, ImmutableArray<IOperation>> BuildLocalWrites(IOperation top)
        {
            var collected = new Dictionary<ILocalSymbol, List<IOperation>?>(SymbolEqualityComparer.Default);
            foreach (var node in top.DescendantsAndSelf())
            {
                RecordLocalWrite(collected, node);
            }

            var result = new Dictionary<ILocalSymbol, ImmutableArray<IOperation>>(collected.Count, SymbolEqualityComparer.Default);
            foreach (var entry in collected)
            {
                if (entry.Value is { Count: > 0 } values)
                {
                    result[entry.Key] = values.ToImmutableArray();
                }
            }

            return result;
        }

        private static void RecordLocalWrite(Dictionary<ILocalSymbol, List<IOperation>?> collected, IOperation node)
        {
            switch (node)
            {
                case IVariableDeclaratorOperation declarator:
                    if (declarator.Initializer is { } initializer)
                    {
                        AddLocalWrite(collected, declarator.Symbol, initializer.Value);
                    }
                    else if (declarator.Parent?.Parent is not IVariableDeclarationGroupOperation)
                    {
                        collected[declarator.Symbol] = null;
                    }

                    break;
                case ILocalReferenceOperation use:
                    if (use.Parent is ISimpleAssignmentOperation write && ReferenceEquals(write.Target, use))
                    {
                        AddLocalWrite(collected, use.Local, write.Value);
                    }
                    else if (use.IsDeclaration
                        || use.Parent is ICompoundAssignmentOperation or ICoalesceAssignmentOperation or ITupleOperation
                        || use.Parent is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out })
                    {
                        collected[use.Local] = null;
                    }

                    break;
                default:
                    break;
            }
        }

        private static void AddLocalWrite(Dictionary<ILocalSymbol, List<IOperation>?> collected, ILocalSymbol local, IOperation value)
        {
            if (!collected.TryGetValue(local, out var values))
            {
                collected[local] = new List<IOperation> { value };
            }
            else if (values is not null)
            {
                values.Add(value);
            }
        }

        // A statement that runs on the way to the exit, in the same block, logs, prints or throws.
        private static bool Recorded(IReturnOperation exit, Func<IOperation, bool> traces) =>
            exit.Parent is IBlockOperation block
            && block.Operations.TakeWhile(other => !ReferenceEquals(other, exit)).Any(other => other is IExpressionStatementOperation && traces(other));

        private static IOperation? FunctionOf(IOperation operation)
        {
            for (var up = operation; up is not null; up = up.Parent)
            {
                if (up is IAnonymousFunctionOperation or ILocalFunctionOperation or IMethodBodyBaseOperation)
                {
                    return up;
                }
            }

            return null;
        }

        // Zero is a DllImportResolver's answer for "not mine": the runtime then searches as it does without a resolver. Only what the
        // resolver returns is that answer.
        public static bool AnswersNotMine(Compilation compilation, ISymbol containing, IOperation site, IOperation value)
        {
            var answer = Stripped(value);
            var zero = ConstantReads.IsZero(answer)
                || answer is IFieldReferenceOperation { Field: { Name: nameof(IntPtr.Zero), ContainingType.SpecialType: SpecialType.System_IntPtr } };
            if (!zero || !IsReturned(value))
            {
                return false;
            }

            var resolverType = WellKnown.ResolveSdkType(compilation, "System.Runtime.InteropServices.DllImportResolver");
            for (var up = site.Parent; up is not null; up = up.Parent)
            {
                if (up is IAnonymousFunctionOperation lambda)
                {
                    return IsResolver(resolverType, lambda.Parent);
                }

                if (up is ILocalFunctionOperation local)
                {
                    return AnswersResolversOnly(compilation, resolverType, local.Symbol);
                }
            }

            return containing is IMethodSymbol method && AnswersResolversOnly(compilation, resolverType, method);
        }

        // The value leaves the function as its result, as it is or as the side a choice takes: not stored, compared or passed on first.
        private static bool IsReturned(IOperation value)
        {
            var current = value;
            while (current.Parent is { } parent && HandsOn(parent, current))
            {
                current = parent;
            }

            return current.Parent is IReturnOperation { Kind: OperationKind.Return };
        }

        private static bool HandsOn(IOperation parent, IOperation part) =>
            parent switch
            {
                IConversionOperation { OperatorMethod: null } or IParenthesizedOperation or ICoalesceOperation => true,
                ISwitchExpressionArmOperation arm => ReferenceEquals(arm.Value, part),
                ISwitchExpressionOperation => part is ISwitchExpressionArmOperation,
                IConditionalOperation { Type: not null } choice => !ReferenceEquals(choice.Condition, part),
                _ => false,
            };

        private static bool IsResolver(INamedTypeSymbol? resolverType, IOperation? made) =>
            resolverType is not null
            && made is IDelegateCreationOperation { Type: { } type }
            && SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, resolverType);

        private static bool CanBeResolverHelper(IMethodSymbol method) =>
            method.MethodKind == MethodKind.LocalFunction || method.DeclaredAccessibility == Accessibility.Private;

        // Nobody outside can ask the method, and every use makes it a resolver or hands its answer on as a resolver's own.
        private static bool AnswersResolversOnly(Compilation compilation, INamedTypeSymbol? resolverType, IMethodSymbol method)
        {
            if (!CanBeResolverHelper(method))
            {
                return false;
            }

            var cache = ResolversOnlyCache.GetValue(compilation, static _ => new ConcurrentDictionary<IMethodSymbol, bool>(SymbolEqualityComparer.Default));
            var key = method.OriginalDefinition;
            if (cache.TryGetValue(key, out var cached))
            {
                return cached;
            }

            var search = new ResolverSearch(compilation, resolverType, cache);
            var hitCycle = false;
            var answer = search.Check(method, ref hitCycle);
            if (answer)
            {
                search.CommitTrue();
            }

            return answer;
        }

        private sealed class ResolverSearch
        {
            private readonly Compilation _compilation;
            private readonly INamedTypeSymbol? _resolverType;
            private readonly ConcurrentDictionary<IMethodSymbol, bool> _cache;
            private readonly HashSet<IMethodSymbol> _active = new(SymbolEqualityComparer.Default);
            private readonly HashSet<IMethodSymbol> _provisionalTrue = new(SymbolEqualityComparer.Default);

            public ResolverSearch(Compilation compilation, INamedTypeSymbol? resolverType, ConcurrentDictionary<IMethodSymbol, bool> cache)
            {
                _compilation = compilation;
                _resolverType = resolverType;
                _cache = cache;
            }

            public bool Check(IMethodSymbol method, ref bool hitCycle)
            {
                if (!CanBeResolverHelper(method))
                {
                    return false;
                }

                var key = method.OriginalDefinition;
                if (_cache.TryGetValue(key, out var cached))
                {
                    return cached;
                }

                if (_provisionalTrue.Contains(key) || !_active.Add(key))
                {
                    hitCycle = true;
                    return true;
                }

                var localHitCycle = false;
                var answer = CheckAllUses(method, key, ref localHitCycle);
                _active.Remove(key);
                if (!answer)
                {
                    _cache.TryAdd(key, value: false);
                    return false;
                }

                if (localHitCycle)
                {
                    _provisionalTrue.Add(key);
                    hitCycle = true;
                }
                else
                {
                    _cache.TryAdd(key, value: true);
                }

                return true;
            }

            public void CommitTrue()
            {
                foreach (var symbol in _provisionalTrue)
                {
                    _cache.TryAdd(symbol, value: true);
                }
            }

            private bool CheckAllUses(IMethodSymbol method, IMethodSymbol key, ref bool hitCycle)
            {
                var names = CandidateNames(method);
                if (names.Count == 0)
                {
                    return false;
                }

                var used = false;
                foreach (var name in names)
                {
                    if (name.IsPartOfStructuredTrivia())
                    {
                        continue;
                    }

                    var model = CompilationModels.Of(_compilation, name.SyntaxTree);
                    var info = model.GetSymbolInfo(name);
                    var named = info.Symbol ?? info.CandidateSymbols.FirstOrDefault();
                    if (!SymbolEqualityComparer.Default.Equals(named?.OriginalDefinition, key))
                    {
                        continue;
                    }

                    SyntaxNode node = name.Parent is MemberAccessExpressionSyntax access && ReferenceEquals(access.Name, name) ? access : name;
                    if (node.Parent is InvocationExpressionSyntax invocation && ReferenceEquals(invocation.Expression, node))
                    {
                        if (model.GetOperation(invocation) is not { } call || !HandedToResolver(model, call, ref hitCycle))
                        {
                            return false;
                        }
                    }
                    else if (!IsResolver(_resolverType, model.GetOperation(node)?.Parent))
                    {
                        return false;
                    }

                    used = true;
                }

                return used;
            }

            private IReadOnlyList<SimpleNameSyntax> CandidateNames(IMethodSymbol method)
            {
                var index = ProgramIndex.Of(_compilation);
                if (method.MethodKind == MethodKind.LocalFunction)
                {
                    var declarations = method.DeclarationsIn(_compilation);
                    if (!declarations.IsEmpty && ReferenceEquals(declarations[0], declarations[declarations.Length - 1]))
                    {
                        return index.NamesInTree(declarations[0].SyntaxTree, method.Name);
                    }
                }

                return index.Names.TryGetValue(method.Name, out var found) ? found : Array.Empty<SimpleNameSyntax>();
            }

            // The answer is returned unchanged by a resolver, or by a method that is one in the same sense.
            private bool HandedToResolver(SemanticModel model, IOperation call, ref bool hitCycle)
            {
                var current = call;
                while (current.Parent is IConversionOperation or IParenthesizedOperation)
                {
                    current = current.Parent;
                }

                if (current.Parent is not IReturnOperation returned)
                {
                    return false;
                }

                for (var up = returned.Parent; up is not null; up = up.Parent)
                {
                    if (up is IAnonymousFunctionOperation lambda)
                    {
                        return IsResolver(_resolverType, lambda.Parent);
                    }
                }

                return model.GetEnclosingSymbol(call.Syntax.SpanStart) is IMethodSymbol outer && Check(outer, ref hitCycle);
            }
        }

        // `items.Where(x => filter?.Invoke(x) ?? true)`: without a filter every item stays. Where the answer goes decides which
        // constant keeps: true in Enumerable.Where, false in List<T>.RemoveAll. A filter that is assigned can be null for another reason
        // than that none was given.
        public static bool KeepsEveryItem(Compilation compilation, ICoalesceOperation coalesce)
        {
            if (Stripped(coalesce.WhenNull).ConstantValue is not { HasValue: true, Value: bool constant }
                || coalesce.Value is not IConditionalAccessOperation { Operation: IParameterReferenceOperation { Parameter: { HasExplicitDefaultValue: true, ExplicitDefaultValue: null, Type.TypeKind: TypeKind.Delegate } filter }, WhenNotNull: IInvocationOperation { TargetMethod: { MethodKind: MethodKind.DelegateInvoke, ReturnType.SpecialType: SpecialType.System_Boolean } } }
                || coalesce.Parent is not IReturnOperation { Parent: IBlockOperation { Operations.Length: 1, Parent: IAnonymousFunctionOperation { Parent: IDelegateCreationOperation { Parent: IArgumentOperation { Parent: IInvocationOperation asks } } } } }
                || IsAssigned(compilation, filter))
            {
                return false;
            }

            var method = asks.TargetMethod.ReducedFrom ?? asks.TargetMethod;
            return constant
                ? string.Equals(method.Name, nameof(Enumerable.Where), StringComparison.Ordinal) && WellKnown.IsLibraryType(method.ContainingType, "System.Linq.Enumerable")
                : string.Equals(method.Name, "RemoveAll", StringComparison.Ordinal) && WellKnown.IsSdkType(compilation, method.ContainingType.OriginalDefinition, "System.Collections.Generic.List`1");
        }

        // The declared default speaks for a parameter only as long as nothing assigns it. A primary constructor's parameter can be
        // assigned anywhere in its type.
        private static bool IsAssigned(Compilation compilation, IParameterSymbol parameter)
        {
            var owner = parameter.ContainingSymbol is IMethodSymbol { MethodKind: MethodKind.Constructor } constructor
                ? constructor.ContainingType
                : parameter.ContainingSymbol;
            return owner.DeclarationsIn(compilation).Any(declaration => declaration.GetSyntax().DescendantNodes()
                .OfType<IdentifierNameSyntax>()
                .Any(name => string.Equals(name.Identifier.ValueText, parameter.Name, StringComparison.Ordinal)
                    && CompilationFacts.IsWriteOrAlias(name)
                    && SymbolEqualityComparer.Default.Equals(CompilationModels.Of(compilation, name.SyntaxTree).GetSymbolInfo(name).Symbol, parameter)));
        }

        private static IOperation Stripped(IOperation value)
        {
            var current = ValidityTests.StripConversions(value) ?? value;
            while (current is IParenthesizedOperation parenthesized)
            {
                current = ValidityTests.StripConversions(parenthesized.Operand) ?? parenthesized.Operand;
            }

            return current;
        }
    }
}
