using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>An <c>if</c> statement in a test method whose branch ends early without calling anything.</summary>
    internal readonly record struct TestProjectEarlyExitSite(IfStatementSyntax Syntax, Location Location, bool IsContinue);

    /// <summary>Finds early <c>return</c> and <c>continue</c> branches in test-project entry methods (UGG3105).</summary>
    internal static class TestProjectEarlyExits
    {
        /// <summary>Diagnostic message for an early <c>return</c> in a test method.</summary>
        public const string ReturnMessage =
            "[silent narrowing] The method ends here, the test still passes, and nothing shows that the rest never ran. Make it visible: fail or throw; or call your test framework's own skip. Only if this branch really can't do any of these, explain it with '// UGG override: UGG3105' and Why:.";

        /// <summary>Diagnostic message for an early <c>continue</c> in a test method loop.</summary>
        public const string ContinueMessage =
            "[silent narrowing] The rest of the loop is passed over, the test still passes, and nothing shows it. Make it visible: fail or throw; or call your test framework's own skip. Only if this branch really can't do any of these, explain it with '// UGG override: UGG3105' and Why:.";

        /// <summary>Returns every qualifying early-exit <c>if</c> statement directly inside <paramref name="block"/>.</summary>
        public static ImmutableArray<TestProjectEarlyExitSite> Find(IOperation block, IMethodSymbol method, UggCompilationState state)
        {
            Compilation compilation = state.Compilation;
            if (!IsCandidateEntryMethod(method, compilation) || !HasDirectIfStatement(block.Syntax))
            {
                return ImmutableArray<TestProjectEarlyExitSite>.Empty;
            }

            ImmutableArray<TestProjectEarlyExitSite>.Builder candidates = CollectCandidates(block, compilation);
            if (candidates.Count == 0 || IsCalledOrTakenAsDelegate(method, state))
            {
                return ImmutableArray<TestProjectEarlyExitSite>.Empty;
            }

            return candidates.ToImmutable();
        }

        private static bool IsCandidateEntryMethod(IMethodSymbol method, Compilation compilation) =>
            method.MethodKind == MethodKind.Ordinary
            && method.DeclaredAccessibility == Accessibility.Public
            && !method.GetAttributes().IsEmpty
            && (method.ReturnsVoid
                || (method.ReturnType is INamedTypeSymbol { IsGenericType: false } returnType
                    && (WellKnown.IsSdkType(compilation, returnType, "System.Threading.Tasks.Task")
                        || WellKnown.IsSdkType(compilation, returnType, "System.Threading.Tasks.ValueTask"))));

        private static bool HasDirectIfStatement(SyntaxNode syntax) =>
            syntax.DescendantNodes(static node => node is not (LambdaExpressionSyntax or AnonymousMethodExpressionSyntax or LocalFunctionStatementSyntax))
                .OfType<IfStatementSyntax>()
                .Any();

        private static ImmutableArray<TestProjectEarlyExitSite>.Builder CollectCandidates(IOperation block, Compilation compilation)
        {
            var candidates = ImmutableArray.CreateBuilder<TestProjectEarlyExitSite>();
            var stack = new List<IOperation> { block };
            while (stack.Count > 0)
            {
                int last = stack.Count - 1;
                IOperation current = stack[last];
                stack.RemoveAt(last);
                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    continue;
                }

                if (current is IConditionalOperation conditional && conditional.Syntax is IfStatementSyntax ifSyntax)
                {
                    TryAddCandidate(conditional, ifSyntax, compilation, candidates);
                }

                if (current.ChildOperations.Count > 0)
                {
                    OperationWalk.PushChildrenReversed(stack, current);
                }
            }

            return candidates;
        }

        private static void TryAddCandidate(
            IConditionalOperation conditional,
            IfStatementSyntax ifSyntax,
            Compilation compilation,
            ImmutableArray<TestProjectEarlyExitSite>.Builder candidates)
        {
            bool trueMatches = TryMatchEarlyExitBranch(conditional.WhenTrue, compilation, out bool trueContinue);
            bool falseContinue = false;
            bool falseMatches = conditional.WhenFalse is not null
                && TryMatchEarlyExitBranch(conditional.WhenFalse, compilation, out falseContinue);
            if (!trueMatches && !falseMatches)
            {
                return;
            }

            if (trueMatches && HasCallInOtherBranchOrAfter(conditional, conditional.WhenFalse, trueContinue))
            {
                candidates.Add(new TestProjectEarlyExitSite(ifSyntax, LocationOf(ifSyntax), trueContinue));
                return;
            }

            if (falseMatches && HasCallInOtherBranchOrAfter(conditional, conditional.WhenTrue, falseContinue))
            {
                candidates.Add(new TestProjectEarlyExitSite(ifSyntax, LocationOf(ifSyntax), falseContinue));
            }
        }

        private static bool TryMatchEarlyExitBranch(IOperation branch, Compilation compilation, out bool isContinue)
        {
            isContinue = false;
            List<IOperation> statements = CollectStatements(branch);
            if (statements.Count == 0 || !IsAllowedExit(statements[statements.Count - 1], compilation, out isContinue))
            {
                return false;
            }

            for (int i = 0; i < statements.Count - 1; i++)
            {
                if (!IsAllowedPrecedingStatement(statements[i]) || ContainsForbiddenOperation(statements[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static List<IOperation> CollectStatements(IOperation branch)
        {
            var statements = new List<IOperation>();
            var stack = new List<IOperation> { branch };
            while (stack.Count > 0)
            {
                int last = stack.Count - 1;
                IOperation current = stack[last];
                stack.RemoveAt(last);
                if (current is IBlockOperation block)
                {
                    for (int i = block.Operations.Length - 1; i >= 0; i--)
                    {
                        stack.Add(block.Operations[i]);
                    }
                }
                else
                {
                    statements.Add(current);
                }
            }

            return statements;
        }

        private static bool IsAllowedPrecedingStatement(IOperation statement) =>
            statement switch
            {
                IVariableDeclarationGroupOperation or IEmptyOperation => true,
                IExpressionStatementOperation { Operation: ISimpleAssignmentOperation simple } =>
                    !simple.IsRef && IsLocalAssignmentTarget(simple.Target),
                IExpressionStatementOperation { Operation: ICompoundAssignmentOperation compound } =>
                    IsLocalAssignmentTarget(compound.Target),
                IExpressionStatementOperation { Operation: ICoalesceAssignmentOperation coalesce } =>
                    IsLocalAssignmentTarget(coalesce.Target),
                IExpressionStatementOperation { Operation: IDeconstructionAssignmentOperation deconstruction } =>
                    IsLocalAssignmentTarget(deconstruction.Target),
                _ => false,
            };

        private static bool IsLocalAssignmentTarget(IOperation target)
        {
            var stack = new List<IOperation> { target };
            while (stack.Count > 0)
            {
                int last = stack.Count - 1;
                IOperation current = stack[last];
                stack.RemoveAt(last);
                switch (current)
                {
                    case ILocalReferenceOperation { Local.RefKind: RefKind.None }:
                        break;
                    case IDeclarationExpressionOperation declaration:
                        stack.Add(declaration.Expression);
                        break;
                    case ITupleOperation { Elements.IsEmpty: false } tuple:
                        for (int i = 0; i < tuple.Elements.Length; i++)
                        {
                            stack.Add(tuple.Elements[i]);
                        }

                        break;
                    default:
                        return false;
                }
            }

            return true;
        }

        private static bool ContainsForbiddenOperation(IOperation root)
        {
            var stack = new List<IOperation> { root };
            while (stack.Count > 0)
            {
                int last = stack.Count - 1;
                IOperation current = stack[last];
                stack.RemoveAt(last);
                if (current is INameOfOperation)
                {
                    continue;
                }

                if (IsForbiddenOperation(current))
                {
                    return true;
                }

                if (current.ChildOperations.Count > 0)
                {
                    OperationWalk.PushChildrenReversed(stack, current);
                }
            }

            return false;
        }

        private static bool IsForbiddenOperation(IOperation operation) =>
            operation is IInvocationOperation
                or IDynamicInvocationOperation
                or IFunctionPointerInvocationOperation
                or IRaiseEventOperation
                or IObjectCreationOperation
                or IAnonymousObjectCreationOperation
                or IArrayCreationOperation
                or ICollectionExpressionOperation
                or IDelegateCreationOperation
                or ITypeParameterObjectCreationOperation
                or IDynamicObjectCreationOperation
                or IAwaitOperation
                or IThrowOperation;

        private static bool IsAllowedExit(IOperation statement, Compilation compilation, out bool isContinue)
        {
            if (statement is IBranchOperation { BranchKind: BranchKind.Continue })
            {
                isContinue = true;
                return true;
            }

            isContinue = false;
            if (statement is not IReturnOperation { Kind: OperationKind.Return, IsImplicit: false } returnOperation)
            {
                return false;
            }

            if (returnOperation.ReturnedValue is null)
            {
                return true;
            }

            IOperation value = UnwrapValue(returnOperation.ReturnedValue);
            return value is IDefaultValueOperation || IsCompletedTask(value, compilation);
        }

        private static IOperation UnwrapValue(IOperation operation)
        {
            IOperation current = operation;
            while (true)
            {
                if (current is IParenthesizedOperation parenthesized)
                {
                    current = parenthesized.Operand;
                }
                else if (current is IConversionOperation { OperatorMethod: null } conversion)
                {
                    current = conversion.Operand;
                }
                else
                {
                    return current;
                }
            }
        }

        private static bool IsCompletedTask(IOperation operation, Compilation compilation) =>
            operation is IPropertyReferenceOperation
            {
                Property: { IsStatic: true, Name: "CompletedTask", ContainingType: { } owner },
            }
            && (WellKnown.IsSdkType(compilation, owner, "System.Threading.Tasks.Task")
                || WellKnown.IsSdkType(compilation, owner, "System.Threading.Tasks.ValueTask"));

        private static bool HasCallInOtherBranchOrAfter(IConditionalOperation conditional, IOperation? otherBranch, bool isContinue)
        {
            if (otherBranch is not null && ContainsCall(otherBranch))
            {
                return true;
            }

            IOperation current = conditional;
            while (current.Parent is { } parent)
            {
                switch (parent)
                {
                    case IAnonymousFunctionOperation or ILocalFunctionOperation or IMethodBodyBaseOperation:
                        return false;
                    case IBlockOperation parentBlock:
                        if (HasCallAfter(parentBlock.Operations, current))
                        {
                            return true;
                        }

                        break;
                    case ISwitchCaseOperation switchCase:
                        if (HasCallAfter(switchCase.Body, current))
                        {
                            return true;
                        }

                        break;
                    case ITryOperation { Finally: { } finallyBlock } tryOperation when ReferenceEquals(tryOperation.Body, current):
                        if (ContainsCall(finallyBlock))
                        {
                            return true;
                        }

                        break;
                    case ILoopOperation:
                        if (isContinue)
                        {
                            return false;
                        }

                        break;
                    default:
                        break;
                }

                current = parent;
            }

            return false;
        }

        private static bool HasCallAfter(ImmutableArray<IOperation> statements, IOperation target)
        {
            bool seen = false;
            for (int i = 0; i < statements.Length; i++)
            {
                if (seen)
                {
                    if (ContainsCall(statements[i]))
                    {
                        return true;
                    }
                }
                else if (ReferenceEquals(statements[i], target))
                {
                    seen = true;
                }
            }

            return false;
        }

        private static bool ContainsCall(IOperation root)
        {
            var stack = new List<IOperation> { root };
            while (stack.Count > 0)
            {
                int last = stack.Count - 1;
                IOperation current = stack[last];
                stack.RemoveAt(last);
                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation or INameOfOperation)
                {
                    continue;
                }

                if (current is IInvocationOperation or IDynamicInvocationOperation or IFunctionPointerInvocationOperation)
                {
                    return true;
                }

                if (current.ChildOperations.Count > 0)
                {
                    OperationWalk.PushChildrenReversed(stack, current);
                }
            }

            return false;
        }

        private static Location LocationOf(IfStatementSyntax ifSyntax)
        {
            int end = ifSyntax.CloseParenToken.IsMissing || ifSyntax.CloseParenToken.RawKind == 0
                ? ifSyntax.Condition.Span.End
                : ifSyntax.CloseParenToken.Span.End;
            return Location.Create(ifSyntax.SyntaxTree, TextSpan.FromBounds(ifSyntax.IfKeyword.SpanStart, end));
        }

        private static bool IsCalledOrTakenAsDelegate(IMethodSymbol method, UggCompilationState state)
        {
            HashSet<IMethodSymbol> targets = CollectTargetMethods(method);
            var namesToCheck = new HashSet<string>(StringComparer.Ordinal);
            foreach (IMethodSymbol target in targets)
            {
                _ = namesToCheck.Add(target.Name);
            }

            Dictionary<string, List<SimpleNameSyntax>> index = ProgramIndex.Of(state.Compilation).Names;
            foreach (string memberName in namesToCheck)
            {
                if (!index.TryGetValue(memberName, out List<SimpleNameSyntax>? occurrences))
                {
                    continue;
                }

                for (int i = 0; i < occurrences.Count; i++)
                {
                    if (IsReferenceToTarget(occurrences[i], targets, state))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static HashSet<IMethodSymbol> CollectTargetMethods(IMethodSymbol method)
        {
            var targets = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            for (IMethodSymbol? current = method.OriginalDefinition; current is not null; current = current.OverriddenMethod?.OriginalDefinition)
            {
                if (!targets.Add(current))
                {
                    break;
                }
            }

            if (method.ContainingType is { TypeKind: not TypeKind.Interface } owner)
            {
                IMethodSymbol original = method.OriginalDefinition;
                ImmutableArray<INamedTypeSymbol> interfaces = owner.AllInterfaces;
                for (int i = 0; i < interfaces.Length; i++)
                {
                    ImmutableArray<ISymbol> members = interfaces[i].GetMembers(original.Name);
                    for (int j = 0; j < members.Length; j++)
                    {
                        if (members[j] is IMethodSymbol interfaceMethod
                            && SymbolEqualityComparer.Default.Equals(owner.FindImplementationForInterfaceMember(interfaceMethod)?.OriginalDefinition, original))
                        {
                            _ = targets.Add(interfaceMethod.OriginalDefinition);
                        }
                    }
                }
            }

            return targets;
        }

        private static bool IsReferenceToTarget(SimpleNameSyntax name, HashSet<IMethodSymbol> targets, UggCompilationState state)
        {
            if (name.IsPartOfStructuredTrivia())
            {
                return false;
            }

            SyntaxNode node = NodeForReference(name);
            SemanticModel model = state.GetSemanticModel(name.SyntaxTree);
            if (IsInsideNameOf(node, model))
            {
                return false;
            }

            if (node.Parent is InvocationExpressionSyntax invocation && ReferenceEquals(invocation.Expression, node))
            {
                return model.GetOperation(invocation) is IInvocationOperation call
                    && targets.Contains((call.TargetMethod.ReducedFrom ?? call.TargetMethod).OriginalDefinition);
            }

            return model.GetOperation(node) switch
            {
                IMethodReferenceOperation methodRef => targets.Contains((methodRef.Method.ReducedFrom ?? methodRef.Method).OriginalDefinition),
                IDelegateCreationOperation { Target: IMethodReferenceOperation delegateTarget } =>
                    targets.Contains((delegateTarget.Method.ReducedFrom ?? delegateTarget.Method).OriginalDefinition),
                _ => false,
            };
        }

        private static SyntaxNode NodeForReference(SimpleNameSyntax name) =>
            name.Parent switch
            {
                MemberAccessExpressionSyntax access when ReferenceEquals(access.Name, name) => access,
                MemberBindingExpressionSyntax binding when ReferenceEquals(binding.Name, name) => binding,
                _ => name,
            };

        private static bool IsInsideNameOf(SyntaxNode node, SemanticModel model)
        {
            SyntaxNode current = node;
            while (current.Parent is MemberAccessExpressionSyntax or QualifiedNameSyntax or AliasQualifiedNameSyntax or MemberBindingExpressionSyntax)
            {
                current = current.Parent;
            }

            return current.Parent is ArgumentSyntax argument
                && argument.Parent is ArgumentListSyntax argumentList
                && argumentList.Parent is InvocationExpressionSyntax invocation
                && model.GetOperation(invocation) is INameOfOperation;
        }
    }
}
