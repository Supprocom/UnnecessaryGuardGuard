using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>The locals, parameters, fields and properties a body may write: assignment targets, increments, <c>ref</c>/<c>out</c> arguments, addresses and per-iteration bindings.</summary>
    internal static class WrittenSymbols
    {
        public static HashSet<ISymbol> Of(IOperation root, ISet<IOperation>? ignored = null)
        {
            var written = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            Visit(root, ignored, written);
            return written;
        }

        private static void Visit(IOperation root, ISet<IOperation>? ignored, HashSet<ISymbol> written)
        {
            var pending = new List<IOperation> { root };
            while (pending.Count > 0)
            {
                int last = pending.Count - 1;
                IOperation operation = pending[last];
                pending.RemoveAt(last);
                if (ignored is not null && ignored.Contains(operation))
                {
                    continue;
                }

                Collect(operation, written);
                if (operation.ChildOperations.Count > 0)
                {
                    OperationWalk.PushChildrenReversed(pending, operation);
                }
            }
        }

        private static void Collect(IOperation operation, HashSet<ISymbol> written)
        {
            switch (operation)
            {
                case IAssignmentOperation assignment:
                    AddReads(assignment.Target, written);
                    break;
                case IIncrementOrDecrementOperation increment:
                    AddReads(increment.Target, written);
                    break;
                case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument:
                    AddReads(argument.Value, written);
                    break;
                case IAddressOfOperation address:
                    AddReads(address.Reference, written);
                    break;
                case IForEachLoopOperation forEach:
                    foreach (var local in forEach.Locals)
                    {
                        written.Add(local);
                    }

                    break;
                case ICatchClauseOperation catchClause:
                    foreach (var local in catchClause.Locals)
                    {
                        written.Add(local);
                    }

                    break;
                case IDeclarationPatternOperation { DeclaredSymbol: { } declared }:
                    written.Add(declared);
                    break;
                case IRecursivePatternOperation { DeclaredSymbol: { } recursiveDeclared }:
                    written.Add(recursiveDeclared);
                    break;
                default:
                    break;
            }
        }

        private static void AddReads(IOperation target, HashSet<ISymbol> written)
        {
            foreach (var node in target.DescendantsAndSelf())
            {
                switch (node)
                {
                    case ILocalReferenceOperation local:
                        written.Add(local.Local);
                        break;
                    case IParameterReferenceOperation parameter:
                        written.Add(parameter.Parameter);
                        break;
                    case IFieldReferenceOperation field:
                        written.Add(field.Field.OriginalDefinition);
                        break;
                    case IPropertyReferenceOperation property:
                        written.Add(property.Property.OriginalDefinition);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
