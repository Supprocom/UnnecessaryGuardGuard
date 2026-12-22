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
                    case IVariableDeclaratorOperation { Symbol.RefKind: RefKind.Ref, Initializer: { } initializer }:
                        AddAliasedStorage(initializer.Value, untracked);
                        break;
                    case ISimpleAssignmentOperation { IsRef: true } assignment
                        when assignment.Target is not ILocalReferenceOperation { Local.RefKind: RefKind.In }:
                        AddAliasedStorage(assignment.Value, untracked);
                        break;
                    case IAddressOfOperation address:
                        AddAliasedStorage(address.Reference, untracked);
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
                                AddAliasedStorage(argument.Value, untracked);
                            }
                        }

                        break;
                    case IObjectCreationOperation { Type.IsRefLikeType: true } creation:
                        foreach (IArgumentOperation argument in creation.Arguments)
                        {
                            if (argument.Parameter?.RefKind is not (null or RefKind.None))
                            {
                                AddAliasedStorage(argument.Value, untracked);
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
            WellKnown.IsLibraryType(method.ContainingType, "System.Threading.Interlocked");

        private static void AddWrites(IOperation function, HashSet<ISymbol> untracked)
        {
            foreach (IOperation node in function.DescendantsAndSelf())
            {
                switch (node)
                {
                    case ISimpleAssignmentOperation assignment:
                        AddAliasedStorage(assignment.Target, untracked);
                        break;
                    case ICompoundAssignmentOperation compound:
                        AddAliasedStorage(compound.Target, untracked);
                        break;
                    case IIncrementOrDecrementOperation increment:
                        AddAliasedStorage(increment.Target, untracked);
                        break;
                    case IDeconstructionAssignmentOperation deconstruction:
                        AddReferences(deconstruction.Target, untracked);
                        break;
                    case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument:
                        AddAliasedStorage(argument.Value, untracked);
                        break;
                }
            }
        }

        private static void AddAliasedStorage(IOperation operation, HashSet<ISymbol> untracked)
        {
            switch (operation)
            {
                case ILocalReferenceOperation local:
                    untracked.Add(local.Local);
                    break;
                case IParameterReferenceOperation parameter:
                    untracked.Add(parameter.Parameter);
                    break;
                case IFieldReferenceOperation field:
                    untracked.Add(field.Field);
                    if (field.Instance is { Type.IsValueType: true } structInst)
                    {
                        AddAliasedStorage(structInst, untracked);
                    }

                    break;
                case IConversionOperation conversion:
                    AddAliasedStorage(conversion.Operand, untracked);
                    break;
                case IParenthesizedOperation parenthesized:
                    AddAliasedStorage(parenthesized.Operand, untracked);
                    break;
                case IArrayElementReferenceOperation arrayEl:
                    AddAliasedStorage(arrayEl.ArrayReference, untracked);
                    break;
                case IPropertyReferenceOperation prop:
                    if (prop.Instance is { } inst)
                    {
                        AddAliasedStorage(inst, untracked);
                    }

                    AddRefArguments(prop.Arguments, untracked);
                    break;
                case IInvocationOperation inv when ReturnsAlias(inv.TargetMethod):
                    if (inv.Instance is { } invInst)
                    {
                        AddAliasedStorage(invInst, untracked);
                    }

                    AddRefArguments(inv.Arguments, untracked);
                    break;
                case IConditionalOperation cond:
                    AddAliasedStorage(cond.WhenTrue, untracked);
                    if (cond.WhenFalse is { } wf)
                    {
                        AddAliasedStorage(wf, untracked);
                    }

                    break;
                default:
                    AddReferences(operation, untracked);
                    break;
            }
        }

        private static void AddRefArguments(System.Collections.Immutable.ImmutableArray<IArgumentOperation> arguments, HashSet<ISymbol> untracked)
        {
            foreach (IArgumentOperation arg in arguments)
            {
                if (arg.Parameter?.RefKind is not (null or RefKind.None))
                {
                    AddAliasedStorage(arg.Value, untracked);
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
