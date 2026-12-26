using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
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
            if (method.IsVirtual || method.IsOverride || method.IsAbstract || method.IsAsync
                || method.DeclarationsIn(compilation).Length != 1 || !asked.Add(method.OriginalDefinition))
            {
                return false;
            }

            var syntax = method.DeclarationsIn(compilation)[0].GetSyntax();
            if (CompilationModels.Of(compilation, syntax.SyntaxTree).GetOperation(syntax) is not { } body
                || body.DescendantsAndSelf().OfType<IReturnOperation>().Any(exit => exit.Kind != OperationKind.Return))
            {
                return false;
            }

            var exits = body.DescendantsAndSelf().OfType<IReturnOperation>()
                .Where(exit => ReferenceEquals(FunctionOf(exit), FunctionOf(body)))
                .ToList();
            var answer = exits.Count > 0 && exits.All(exit => exit.ReturnedValue is { } value
                && (Recorded(exit, traces) || NeverEmpty(compilation, value, traces, asked)));
            asked.Remove(method.OriginalDefinition);
            return answer;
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
                ILocalReferenceOperation local => WrittenValues(local) is { Count: > 0 } written
                    && written.TrueForAll(part => NeverEmpty(compilation, part, traces, asked)),
                _ => false,
            };
        }

        // What the local is given, or nothing when it is also written in a way that gives no value to look at.
        private static List<IOperation> WrittenValues(ILocalReferenceOperation reference)
        {
            IOperation top = reference;
            while (top.Parent is { } parent)
            {
                top = parent;
            }

            var values = new List<IOperation>();
            foreach (var node in top.DescendantsAndSelf())
            {
                switch (node)
                {
                    case IVariableDeclaratorOperation declarator when SymbolEqualityComparer.Default.Equals(declarator.Symbol, reference.Local):
                        if (declarator.Initializer is { } initializer)
                        {
                            values.Add(initializer.Value);
                        }
                        else if (declarator.Parent?.Parent is not IVariableDeclarationGroupOperation)
                        {
                            return new List<IOperation>();
                        }

                        break;
                    case ILocalReferenceOperation use when SymbolEqualityComparer.Default.Equals(use.Local, reference.Local):
                        if (use.Parent is ISimpleAssignmentOperation write && ReferenceEquals(write.Target, use))
                        {
                            values.Add(write.Value);
                        }
                        else if (use.IsDeclaration
                            || use.Parent is ICompoundAssignmentOperation or ICoalesceAssignmentOperation or ITupleOperation
                            || use.Parent is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out })
                        {
                            return new List<IOperation>();
                        }

                        break;
                    default:
                        break;
                }
            }

            return values;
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

        // Zero is a DllImportResolver's answer for "not mine": the runtime then searches as it does without a resolver.
        public static bool AnswersNotMine(Compilation compilation, ISymbol containing, IOperation site, IOperation value)
        {
            var answer = Stripped(value);
            var zero = ConstantReads.IsZero(answer)
                || answer is IFieldReferenceOperation { Field: { Name: nameof(IntPtr.Zero), ContainingType.SpecialType: SpecialType.System_IntPtr } };
            if (!zero)
            {
                return false;
            }

            for (var up = site.Parent; up is not null; up = up.Parent)
            {
                if (up is IAnonymousFunctionOperation lambda)
                {
                    return IsResolver(compilation, lambda.Parent);
                }

                if (up is ILocalFunctionOperation local)
                {
                    return AnswersResolversOnly(compilation, local.Symbol, new HashSet<ISymbol>(SymbolEqualityComparer.Default));
                }
            }

            return containing is IMethodSymbol method && AnswersResolversOnly(compilation, method, new HashSet<ISymbol>(SymbolEqualityComparer.Default));
        }

        private static bool IsResolver(Compilation compilation, IOperation? made) =>
            made is IDelegateCreationOperation { Type: { } type }
            && WellKnown.IsSdkType(compilation, type, "System.Runtime.InteropServices.DllImportResolver");

        // Nobody outside can ask the method, and every use makes it a resolver or hands its answer on as a resolver's own.
        private static bool AnswersResolversOnly(Compilation compilation, IMethodSymbol method, HashSet<ISymbol> asked)
        {
            if (method.MethodKind != MethodKind.LocalFunction && method.DeclaredAccessibility != Accessibility.Private)
            {
                return false;
            }

            if (!asked.Add(method.OriginalDefinition))
            {
                return true;
            }

            IEnumerable<SimpleNameSyntax> names = ProgramIndex.Of(compilation).Names.TryGetValue(method.Name, out var found) ? found : Enumerable.Empty<SimpleNameSyntax>();
            var used = false;
            foreach (var name in names.Where(name => !name.IsPartOfStructuredTrivia()))
            {
                var model = CompilationModels.Of(compilation, name.SyntaxTree);
                var info = model.GetSymbolInfo(name);
                var named = info.Symbol ?? info.CandidateSymbols.FirstOrDefault();
                if (!SymbolEqualityComparer.Default.Equals(named?.OriginalDefinition, method.OriginalDefinition))
                {
                    continue;
                }

                SyntaxNode node = name.Parent is MemberAccessExpressionSyntax access && ReferenceEquals(access.Name, name) ? access : name;
                if (node.Parent is InvocationExpressionSyntax invocation && ReferenceEquals(invocation.Expression, node))
                {
                    if (model.GetOperation(invocation) is not { } call || !HandedToResolver(compilation, model, call, asked))
                    {
                        return false;
                    }
                }
                else if (!IsResolver(compilation, model.GetOperation(node)?.Parent))
                {
                    return false;
                }

                used = true;
            }

            return used;
        }

        // The answer is returned unchanged by a resolver, or by a method that is one in the same sense.
        private static bool HandedToResolver(Compilation compilation, SemanticModel model, IOperation call, HashSet<ISymbol> asked)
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
                    return IsResolver(compilation, lambda.Parent);
                }
            }

            return model.GetEnclosingSymbol(call.Syntax.SpanStart) is IMethodSymbol outer && AnswersResolversOnly(compilation, outer, asked);
        }

        // `items.Where(x => filter?.Invoke(x) ?? true)`: without a filter every item stays. Where the answer goes decides which
        // constant keeps: true in Enumerable.Where, false in List<T>.RemoveAll.
        public static bool KeepsEveryItem(Compilation compilation, ICoalesceOperation coalesce)
        {
            if (Stripped(coalesce.WhenNull).ConstantValue is not { HasValue: true, Value: bool constant }
                || coalesce.Value is not IConditionalAccessOperation { Operation: IParameterReferenceOperation { Parameter: { HasExplicitDefaultValue: true, ExplicitDefaultValue: null, Type.TypeKind: TypeKind.Delegate } }, WhenNotNull: IInvocationOperation { TargetMethod: { MethodKind: MethodKind.DelegateInvoke, ReturnType.SpecialType: SpecialType.System_Boolean } } }
                || coalesce.Parent is not IReturnOperation { Parent: IBlockOperation { Operations.Length: 1, Parent: IAnonymousFunctionOperation { Parent: IDelegateCreationOperation { Parent: IArgumentOperation { Parent: IInvocationOperation asks } } } } })
            {
                return false;
            }

            var method = asks.TargetMethod.ReducedFrom ?? asks.TargetMethod;
            return constant
                ? string.Equals(method.Name, nameof(Enumerable.Where), StringComparison.Ordinal) && WellKnown.IsLibraryType(method.ContainingType, "System.Linq.Enumerable")
                : string.Equals(method.Name, "RemoveAll", StringComparison.Ordinal) && WellKnown.IsSdkType(compilation, method.ContainingType.OriginalDefinition, "System.Collections.Generic.List`1");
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
