using System.Collections.Generic;
using System.Linq;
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
        public static bool EveryCallerProcessedItFirst(Compilation compilation, IConditionalOperation conditional) =>
            conditional.SemanticModel?.GetEnclosingSymbol(conditional.Syntax.SpanStart) is IMethodSymbol own
            && CallersOf(compilation, conditional) is { Count: > 0 } calls
            && calls.All(call => ProcessedBefore(call.Model, call.Syntax, own));

        /// <summary>
        /// Every call of the method the conditional sits in, when all of them are known: the method cannot be reached from outside the
        /// compilation and is never used as anything but a called name. Null when it can be reached some other way.
        /// </summary>
        public static List<(SemanticModel Model, InvocationExpressionSyntax Syntax)>? CallersOf(Compilation compilation, IConditionalOperation conditional)
        {
            if (conditional.SemanticModel is not { } model
                || model.GetEnclosingSymbol(conditional.Syntax.SpanStart) is not IMethodSymbol { } own
                || !IsReachableOnlyFromTheAnalysedCode(own))
            {
                return null;
            }

            var calls = new List<(SemanticModel Model, InvocationExpressionSyntax Syntax)>();
            foreach (var tree in compilation.SyntaxTrees)
            {
                var treeModel = compilation.GetSemanticModel(tree);
                foreach (var identifier in tree.GetRoot().DescendantNodes().OfType<IdentifierNameSyntax>())
                {
                    if (!SymbolEqualityComparer.Default.Equals((treeModel.GetSymbolInfo(identifier).Symbol as IMethodSymbol)?.OriginalDefinition, own.OriginalDefinition))
                    {
                        continue;
                    }

                    // A use that is not a call (a delegate, a method group) could be reached from anywhere.
                    var invocation = identifier.AncestorsAndSelf().OfType<InvocationExpressionSyntax>().FirstOrDefault(candidate => candidate.Expression == identifier || candidate.Expression.DescendantNodesAndSelf().Contains(identifier));
                    if (invocation is null || !IsTheCalledName(invocation, identifier))
                    {
                        return null;
                    }

                    calls.Add((treeModel, invocation));
                }
            }

            bool hasNonRecursiveCaller = calls.Any(call =>
                !SymbolEqualityComparer.Default.Equals(
                    (call.Model.GetEnclosingSymbol(call.Syntax.SpanStart) as IMethodSymbol)?.OriginalDefinition,
                    own.OriginalDefinition));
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
                if (parent is IBlockOperation block)
                {
                    var index = block.Operations.IndexOf(StatementOf(current, block));
                    for (var i = 0; i < index; i++)
                    {
                        if (block.Operations[i].DescendantsAndSelf().OfType<IInvocationOperation>().Any(earlier =>
                                !SymbolEqualityComparer.Default.Equals(earlier.TargetMethod.OriginalDefinition, own.OriginalDefinition)
                                && earlier.Arguments.SelectMany(argument => StateWrites.RootsOf(argument.Value)).Concat(StateWrites.RootsOf(earlier.Instance)).Any(inputs.Contains)))
                        {
                            return true;
                        }
                    }
                }

                current = parent;
            }

            return false;
        }

        private static IOperation StatementOf(IOperation operation, IBlockOperation block)
        {
            var current = operation;
            while (current.Parent is { } parent && !ReferenceEquals(parent, block))
            {
                current = parent;
            }

            return current;
        }
    }
}
