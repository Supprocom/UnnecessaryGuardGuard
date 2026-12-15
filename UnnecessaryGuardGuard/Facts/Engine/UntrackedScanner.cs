using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// Finds the variables a method body cannot track: a variable written inside a lambda or local function (a call
    /// may run it), a variable another name can reach (a <c>ref</c> local, an address), and the target of an
    /// <c>Interlocked</c> call.
    /// </summary>
    internal static class UntrackedScanner
    {
        /// <summary>The symbols the body must not track.</summary>
        public static HashSet<ISymbol> Scan(IOperation root)
        {
            var untracked = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (IOperation node in root.DescendantsAndSelf())
            {
                switch (node)
                {
                    case IAnonymousFunctionOperation or ILocalFunctionOperation when !ReferenceEquals(node, root):
                        AddWrites(node, untracked);
                        break;
                    case IVariableDeclaratorOperation { Symbol.RefKind: not RefKind.None, Initializer: { } initializer }:
                        AddReferences(initializer.Value, untracked);
                        break;
                    case ISimpleAssignmentOperation { IsRef: true } assignment:
                        AddReferences(assignment.Value, untracked);
                        break;
                    case IAddressOfOperation address:
                        AddReferences(address.Reference, untracked);
                        break;
                    case IInvocationOperation invocation when IsInterlocked(invocation.TargetMethod):
                        foreach (IArgumentOperation argument in invocation.Arguments)
                        {
                            AddReferences(argument.Value, untracked);
                        }

                        break;
                    case IInvocationOperation invocation when ReturnsAlias(invocation.TargetMethod):
                        foreach (IArgumentOperation argument in invocation.Arguments)
                        {
                            if (argument.Parameter?.RefKind is not (null or RefKind.None))
                            {
                                AddReferences(argument.Value, untracked);
                            }
                        }

                        break;
                    case IObjectCreationOperation { Type.IsRefLikeType: true } creation:
                        foreach (IArgumentOperation argument in creation.Arguments)
                        {
                            if (argument.Parameter?.RefKind is not (null or RefKind.None))
                            {
                                AddReferences(argument.Value, untracked);
                            }
                        }

                        break;
                }
            }

            return untracked;
        }

        private static bool ReturnsAlias(IMethodSymbol method) =>
            method.ReturnsByRef
            || method.ReturnsByRefReadonly
            || method.ReturnType.IsRefLikeType
            || method.ReturnType is IPointerTypeSymbol;

        private static bool IsInterlocked(IMethodSymbol method) =>
            FactCalls.NameIs(method.ContainingType.Name, "Interlocked") && FactTypes.IsInSystemNamespace(method.ContainingType);

        private static void AddWrites(IOperation function, HashSet<ISymbol> untracked)
        {
            foreach (IOperation node in function.DescendantsAndSelf())
            {
                switch (node)
                {
                    case ISimpleAssignmentOperation assignment:
                        AddReferences(assignment.Target, untracked);
                        break;
                    case ICompoundAssignmentOperation compound:
                        AddReferences(compound.Target, untracked);
                        break;
                    case IIncrementOrDecrementOperation increment:
                        AddReferences(increment.Target, untracked);
                        break;
                    case IDeconstructionAssignmentOperation deconstruction:
                        AddReferences(deconstruction.Target, untracked);
                        break;
                    case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument:
                        AddReferences(argument.Value, untracked);
                        break;
                }
            }
        }

        private static void AddReferences(IOperation operation, HashSet<ISymbol> untracked)
        {
            foreach (IOperation node in operation.DescendantsAndSelf())
            {
                switch (node)
                {
                    case ILocalReferenceOperation local:
                        untracked.Add(local.Local);
                        break;
                    case IParameterReferenceOperation parameter:
                        untracked.Add(parameter.Parameter);
                        break;
                    case IFieldReferenceOperation field:
                        untracked.Add(field.Field);
                        break;
                }
            }
        }
    }
}
