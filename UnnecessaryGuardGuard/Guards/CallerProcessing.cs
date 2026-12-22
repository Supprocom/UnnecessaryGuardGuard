using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// A helper whose every caller is in the analysed code and has already processed the input before calling it (exclusion (i), the
    /// caller handles the same input): the call is the last step of a sequence that has already dealt with the operation, so what the
    /// helper skips is an extra on top of work done.
    /// </summary>
    internal static class CallerProcessing
    {
        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<IMethodSymbol, List<(SemanticModel Model, InvocationExpressionSyntax Syntax)>?>> CallersCache = new();
        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<IMethodSymbol, bool>> ProcessedFirstCache = new();

        public static bool EveryCallerProcessedItFirst(Compilation compilation, IConditionalOperation conditional)
        {
            if (conditional.SemanticModel?.GetEnclosingSymbol(conditional.Syntax.SpanStart) is not IMethodSymbol own)
            {
                return false;
            }

            var map = ProcessedFirstCache.GetValue(compilation, static _ => new ConcurrentDictionary<IMethodSymbol, bool>(SymbolEqualityComparer.Default));
            return map.GetOrAdd(
                own.OriginalDefinition,
                method => CallersOfMethod(compilation, method) is { Count: > 0 } calls
                    && calls.All(call => ProcessedBefore(call.Model, call.Syntax, method)));
        }

        /// <summary>
        /// Every call of the method the conditional sits in, when all of them are known: the method cannot be reached from outside the
        /// compilation and is never used as anything but a called name. Null when it can be reached some other way.
        /// </summary>
        public static List<(SemanticModel Model, InvocationExpressionSyntax Syntax)>? CallersOf(Compilation compilation, IConditionalOperation conditional)
        {
            if (conditional.SemanticModel is not { } model
                || model.GetEnclosingSymbol(conditional.Syntax.SpanStart) is not IMethodSymbol own)
            {
                return null;
            }

            return CallersOfMethod(compilation, own);
        }

        private static List<(SemanticModel Model, InvocationExpressionSyntax Syntax)>? CallersOfMethod(Compilation compilation, IMethodSymbol own)
        {
            var definition = own.OriginalDefinition;
            if (!IsReachableOnlyFromTheAnalysedCode(definition))
            {
                return null;
            }

            var map = CallersCache.GetValue(
                compilation,
                static _ => new ConcurrentDictionary<IMethodSymbol, List<(SemanticModel Model, InvocationExpressionSyntax Syntax)>?>(SymbolEqualityComparer.Default));
            return map.GetOrAdd(definition, method => ComputeCallersOfMethod(compilation, method));
        }

        private static List<(SemanticModel Model, InvocationExpressionSyntax Syntax)>? ComputeCallersOfMethod(Compilation compilation, IMethodSymbol definition)
        {
            var calls = new List<(SemanticModel Model, InvocationExpressionSyntax Syntax)>();
            foreach (var identifier in SymbolReads.ReferencesTo(compilation, definition))
            {
                // A use that is not a call (a delegate, a method group) could be reached from anywhere.
                var invocation = identifier.AncestorsAndSelf().OfType<InvocationExpressionSyntax>().FirstOrDefault(candidate => candidate.Expression == identifier || candidate.Expression.DescendantNodesAndSelf().Contains(identifier));
                if (invocation is null || !IsTheCalledName(invocation, identifier))
                {
                    return null;
                }

                calls.Add((UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, identifier.SyntaxTree), invocation));
            }

            bool hasNonRecursiveCaller = calls.Any(call =>
                !SymbolEqualityComparer.Default.Equals(
                    (call.Model.GetEnclosingSymbol(call.Syntax.SpanStart) as IMethodSymbol)?.OriginalDefinition,
                    definition));
            return hasNonRecursiveCaller ? calls : null;
        }

        private static bool IsTheCalledName(InvocationExpressionSyntax invocation, IdentifierNameSyntax identifier) =>
            invocation.Expression == identifier
            || (invocation.Expression is MemberAccessExpressionSyntax member && member.Name == identifier);

        // Not public to the outside, not virtual, not the implementation of an interface member: nobody outside the compilation can call it.
        internal static bool IsReachableOnlyFromTheAnalysedCode(IMethodSymbol method) =>
            method.MethodKind == MethodKind.LocalFunction
            || (method.DeclaredAccessibility is Accessibility.Private or Accessibility.Internal or Accessibility.ProtectedAndInternal
                && !method.IsVirtual && !method.IsOverride && !method.IsAbstract
                && method.ContainingType.AllInterfaces.SelectMany(contract => contract.GetMembers()).All(member => !SymbolEqualityComparer.Default.Equals(method.ContainingType.FindImplementationForInterfaceMember(member), method)));

        // Some statement before the call, in a block around it, hands one of the call's inputs to another call.
        private static bool ProcessedBefore(SemanticModel model, InvocationExpressionSyntax syntax, IMethodSymbol own)
        {
            if (model.GetOperation(syntax) is not IInvocationOperation call)
            {
                return false;
            }

            var inputs = new HashSet<ISymbol>(
                call.Arguments.SelectMany(argument => StateWrites.RootsOf(argument.Value)).Concat(StateWrites.RootsOf(call.Instance)).Where(symbol => symbol is ILocalSymbol or IParameterSymbol),
                SymbolEqualityComparer.Default);
            if (inputs.Count == 0)
            {
                return false;
            }

            var current = (IOperation)call;
            while (current.Parent is { } parent)
            {
                System.Collections.Immutable.ImmutableArray<IOperation> statements = parent switch
                {
                    IBlockOperation block => block.Operations,
                    ISwitchCaseOperation switchCase => switchCase.Body,
                    _ => default,
                };
                if (!statements.IsDefault)
                {
                    var index = statements.IndexOf(StatementOf(current, parent));
                    for (var i = 0; i < statements.Length; i++)
                    {
                        if (i == index)
                        {
                            continue;
                        }

                        if (i > index && HasUnconditionalExitBetween(statements, index, i))
                        {
                            break;
                        }

                        if (statements[i].DescendantsAndSelf().OfType<IInvocationOperation>().Any(sibling =>
                                !SymbolEqualityComparer.Default.Equals(sibling.TargetMethod.OriginalDefinition, own.OriginalDefinition)
                                && sibling.Arguments.SelectMany(argument => StateWrites.RootsOf(argument.Value)).Concat(StateWrites.RootsOf(sibling.Instance)).Any(inputs.Contains)))
                        {
                            return true;
                        }
                    }
                }

                current = parent;
            }

            return false;
        }

        private static bool HasUnconditionalExitBetween(System.Collections.Immutable.ImmutableArray<IOperation> statements, int from, int to)
        {
            for (var k = from; k < to; k++)
            {
                if (statements[k] is IReturnOperation or IThrowOperation or IBranchOperation
                    or IExpressionStatementOperation { Operation: IThrowOperation })
                {
                    return true;
                }
            }

            return false;
        }

        private static IOperation StatementOf(IOperation operation, IOperation container)
        {
            var current = operation;
            while (current.Parent is { } parent && !ReferenceEquals(parent, container))
            {
                current = parent;
            }

            return current;
        }
    }
}
