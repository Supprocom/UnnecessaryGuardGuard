using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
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
        private readonly List<IPropertySymbol> _writtenProperties = new();
        private bool _writesIndexer;
        private readonly HashSet<ITypeSymbol> _arrayElementTypes = new(SymbolEqualityComparer.Default);

        private Compilation? _compilation;

        private LoopWrites(UnnecessaryGuardGuard.Facts.Engine.ISymbolFacts? symbolFacts)
        {
            _symbolFacts = symbolFacts;
        }

        /// <summary>True when the loop contains a call or await that is not one of the <see cref="PureCalls"/>.</summary>
        public bool HasUnknownCall { get; private set; }

        /// <summary>The writes of one loop operation.</summary>
        public static LoopWrites Of(ILoopOperation loop, UnnecessaryGuardGuard.Facts.Engine.ISymbolFacts? symbolFacts = null)
        {
            var writes = new LoopWrites(symbolFacts) { _compilation = loop.SemanticModel?.Compilation };
            writes.Visit(loop);
            return writes;
        }

        /// <summary>
        /// True when the loop writes the local, parameter or field (generic types by their definition), or writes the
        /// property itself, a member it overrides or is overridden by, or one it implements or that implements it, or any
        /// indexer when the symbol is an indexer: a write through an interface or an overriding member is a write of the
        /// member it stands for.
        /// </summary>
        public bool Writes(ISymbol symbol) =>
            symbol is IPropertySymbol property ? WritesProperty(property) : _symbols.Contains(Normalize(symbol));

        /// <summary>True when the loop writes an element of an array of this element type (arrays may alias, so only the type counts).</summary>
        public bool WritesArrayElementOf(ITypeSymbol elementType) => _arrayElementTypes.Contains(elementType);

        private static ISymbol Normalize(ISymbol symbol) => symbol is IFieldSymbol ? symbol.OriginalDefinition : symbol;

        private bool WritesProperty(IPropertySymbol property) =>
            property.IsIndexer ? _writesIndexer : _writtenProperties.Exists(written => !written.IsIndexer && SameMember(written, property));

        // The same property, or one overrides the other, or one implements the other (an interface member and its implementation).
        private bool SameMember(IPropertySymbol first, IPropertySymbol second) =>
            SymbolEqualityComparer.Default.Equals(first.OriginalDefinition, second.OriginalDefinition)
            || OverridesChain(first, second)
            || OverridesChain(second, first)
            || Implements(first, second)
            || Implements(second, first);

        private static bool OverridesChain(IPropertySymbol member, IPropertySymbol target)
        {
            for (var current = member.OverriddenProperty; current is not null; current = current.OverriddenProperty)
            {
                if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, target.OriginalDefinition))
                {
                    return true;
                }
            }

            return false;
        }

        private bool Implements(IPropertySymbol implementation, IPropertySymbol contract) =>
            contract.ContainingType is { TypeKind: TypeKind.Interface }
            && implementation.ContainingType is { TypeKind: not TypeKind.Interface } owner
            && (SymbolEqualityComparer.Default.Equals(owner.FindImplementationForInterfaceMember(contract)?.OriginalDefinition, implementation.OriginalDefinition)
                || GivenByADerivedClass(implementation, contract));

        // class D : B, I gives I's property to B's, which B's own interfaces do not show.
        private bool GivenByADerivedClass(IPropertySymbol implementation, IPropertySymbol contract) =>
            _compilation is { } compilation
            && new[] { implementation.GetMethod, implementation.SetMethod }.Any(accessor => accessor is not null
                && InterfaceImplementations.MembersOf(compilation, accessor)
                    .Any(member => SymbolEqualityComparer.Default.Equals(member.AssociatedSymbol, contract.OriginalDefinition)));

        private void Visit(IOperation root)
        {
            var pending = new List<IOperation> { root };
            while (pending.Count > 0)
            {
                int last = pending.Count - 1;
                IOperation operation = pending[last];
                pending.RemoveAt(last);

                // What a throw evaluates happens once, as the loop is left, so it can't change a later iteration.
                if (operation is IThrowOperation)
                {
                    continue;
                }

                Collect(operation);
                if (operation.ChildOperations.Count > 0)
                {
                    OperationWalk.PushChildrenReversed(pending, operation);
                }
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
                    HasUnknownCall |= !PureCalls.IsAllowed(invocation, _symbolFacts, _compilation);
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
                    if (property.Property.IsIndexer)
                    {
                        _writesIndexer = true;
                    }
                    else
                    {
                        _writtenProperties.Add(property.Property);
                    }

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
