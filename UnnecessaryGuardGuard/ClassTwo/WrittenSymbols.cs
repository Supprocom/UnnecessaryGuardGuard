using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>The locals, parameters, fields and properties a body may write: assignment targets, increments, <c>ref</c>/<c>out</c> arguments, addresses.</summary>
    internal static class WrittenSymbols
    {
        public static HashSet<ISymbol> Of(IOperation root)
        {
            var written = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (var node in root.DescendantsAndSelf())
            {
                switch (node)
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
                    default:
                        break;
                }
            }

            return written;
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
