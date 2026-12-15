using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// What one loop writes: every local, parameter, field, property, indexer and array element written anywhere in the
    /// loop (condition, increment, body, nested loops and lambdas), the variables the loop declares, and whether the loop
    /// makes a call that could write any field or property (spec 4, UGG2001).
    /// </summary>
    internal sealed class LoopWrites
    {
        private readonly UnnecessaryGuardGuard.Facts.Engine.ISymbolFacts? _symbolFacts;
        private readonly HashSet<ISymbol> _symbols = new(SymbolEqualityComparer.Default);
        private readonly HashSet<string> _memberNames = new(System.StringComparer.Ordinal);
        private readonly HashSet<ITypeSymbol> _arrayElementTypes = new(SymbolEqualityComparer.Default);

        private LoopWrites(UnnecessaryGuardGuard.Facts.Engine.ISymbolFacts? symbolFacts)
        {
            _symbolFacts = symbolFacts;
        }

        /// <summary>True when the loop contains a call or await that is not one of the <see cref="PureCalls"/>.</summary>
        public bool HasUnknownCall { get; private set; }

        /// <summary>The writes of one loop operation.</summary>
        public static LoopWrites Of(ILoopOperation loop, UnnecessaryGuardGuard.Facts.Engine.ISymbolFacts? symbolFacts = null)
        {
            var writes = new LoopWrites(symbolFacts);
            writes.Visit(loop, insideThrow: false);
            return writes;
        }

        /// <summary>
        /// True when the loop writes the local, parameter or field (generic types by their definition), or writes any
        /// property with the property's name, or any indexer when the symbol is an indexer: a write through an interface or
        /// an overriding member is a write of every member of that name.
        /// </summary>
        public bool Writes(ISymbol symbol) =>
            symbol is IPropertySymbol property ? _memberNames.Contains(PropertyKey(property)) : _symbols.Contains(Normalize(symbol));

        /// <summary>True when the loop writes an element of an array of this element type (arrays may alias, so only the type counts).</summary>
        public bool WritesArrayElementOf(ITypeSymbol elementType) => _arrayElementTypes.Contains(elementType);

        private static ISymbol Normalize(ISymbol symbol) => symbol is IFieldSymbol ? symbol.OriginalDefinition : symbol;

        private static string PropertyKey(IPropertySymbol property) => property.IsIndexer ? "this[]" : property.Name;

        private void Visit(IOperation operation, bool insideThrow)
        {
            // What a throw evaluates happens once, as the loop is left, so it can't change a later iteration.
            var inThrow = insideThrow || operation is IThrowOperation;
            if (!inThrow)
            {
                Collect(operation);
            }

            foreach (var child in operation.ChildOperations)
            {
                Visit(child, inThrow);
            }
        }

        private void Collect(IOperation operation)
        {
            switch (operation)
            {
                case IAssignmentOperation assignment:
                    AddTarget(assignment.Target);
                    break;
                case IIncrementOrDecrementOperation increment:
                    AddTarget(increment.Target);
                    break;
                case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument:
                    AddTarget(argument.Value);
                    break;
                case IInvocationOperation invocation:
                    HasUnknownCall |= !PureCalls.IsAllowed(invocation, _symbolFacts);
                    break;
                case IObjectCreationOperation:
                case IAwaitOperation:
                case IDynamicInvocationOperation:
                case IDynamicObjectCreationOperation:
                    HasUnknownCall = true;
                    break;
                case IVariableDeclaratorOperation declarator:
                    _symbols.Add(declarator.Symbol);
                    break;
                case ILocalReferenceOperation { IsDeclaration: true } declaration:
                    _symbols.Add(declaration.Local);
                    break;
                case IDeclarationPatternOperation { DeclaredSymbol: { } declared }:
                    _symbols.Add(declared);
                    break;
                case IRecursivePatternOperation { DeclaredSymbol: { } declared }:
                    _symbols.Add(declared);
                    break;
                default:
                    break;
            }

            AddDeclaredLocals(operation);
        }

        private void AddDeclaredLocals(IOperation operation)
        {
            switch (operation)
            {
                case IBlockOperation block:
                    AddAll(block.Locals);
                    break;
                case ILoopOperation loop:
                    AddAll(loop.Locals);
                    break;
                case ICatchClauseOperation clause:
                    AddAll(clause.Locals);
                    break;
                case ISwitchOperation switchOperation:
                    AddAll(switchOperation.Locals);
                    break;
                case ISwitchCaseOperation switchCase:
                    AddAll(switchCase.Locals);
                    break;
                case IUsingOperation usingOperation:
                    AddAll(usingOperation.Locals);
                    break;
                default:
                    break;
            }
        }

        private void AddAll(IEnumerable<ILocalSymbol> locals)
        {
            foreach (var local in locals)
            {
                _symbols.Add(local);
            }
        }

        private void AddTarget(IOperation? target)
        {
            switch (ValidityTests.StripConversions(target))
            {
                case ILocalReferenceOperation local:
                    _symbols.Add(local.Local);
                    break;
                case IParameterReferenceOperation parameter:
                    _symbols.Add(parameter.Parameter);
                    break;
                case IFieldReferenceOperation field:
                    _symbols.Add(Normalize(field.Field));
                    AddValueTypeInstance(field.Instance);
                    break;
                case IPropertyReferenceOperation property:
                    _memberNames.Add(PropertyKey(property.Property));
                    AddValueTypeInstance(property.Instance);
                    break;
                case IArrayElementReferenceOperation { ArrayReference.Type: IArrayTypeSymbol array }:
                    _arrayElementTypes.Add(array.ElementType);
                    break;
                case ITupleOperation tuple:
                    foreach (var element in tuple.Elements)
                    {
                        AddTarget(element);
                    }

                    break;
                case IDeclarationExpressionOperation declaration:
                    AddTarget(declaration.Expression);
                    break;
                default:
                    break;
            }
        }

        // Writing a member of a struct writes the struct.
        private void AddValueTypeInstance(IOperation? instance)
        {
            if (instance is { Type.IsValueType: true })
            {
                AddTarget(instance);
            }
        }
    }
}
