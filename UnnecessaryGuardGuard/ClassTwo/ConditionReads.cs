using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// What a guard's fire condition reads, and whether reading it is free of side effects (spec 4, UGG2001). A condition
    /// is pure when it has no assignment, increment, await, <c>ref</c> or <c>out</c> argument, object creation, lambda,
    /// <c>?.</c> to a method, no call except the <see cref="PureCalls"/>, and reads no <c>volatile</c> field.
    /// </summary>
    internal sealed class ConditionReads
    {
        private readonly ISymbolFacts? _symbolFacts;
        private readonly List<ISymbol> _symbols = new();
        private readonly List<ITypeSymbol> _arrayElementTypes = new();

        private ConditionReads(ISymbolFacts? symbolFacts)
        {
            _symbolFacts = symbolFacts;
        }

        /// <summary>False when the condition has a side effect or reads a volatile field.</summary>
        public bool IsPure { get; private set; } = true;

        /// <summary>The locals, parameters, fields and properties the condition reads (generic members by their definition).</summary>
        public IReadOnlyList<ISymbol> Symbols => _symbols;

        /// <summary>The element types of the arrays whose elements the condition reads.</summary>
        public IReadOnlyList<ITypeSymbol> ArrayElementTypes => _arrayElementTypes;

        /// <summary>
        /// True when a field or property is read that a call in the loop could change: not a readonly field, and not a
        /// get-only auto-property, which only a constructor can write.
        /// </summary>
        public bool ReadsFieldOrProperty { get; private set; }

        /// <summary>
        /// Reads the guard's fire condition. For a call guard (a throw helper or a clamp) the condition is the call's
        /// arguments and the call itself is the guard.
        /// </summary>
        public static ConditionReads Of(GuardSite guard, ISymbolFacts? symbolFacts = null)
        {
            var reads = new ConditionReads(symbolFacts);
            foreach (var part in guard.FireConditionParts)
            {
                if (part is IInvocationOperation call && ReferenceEquals(call, guard.Operation))
                {
                    reads.VisitCallGuard(call);
                }
                else
                {
                    reads.Visit(part);
                }
            }

            return reads;
        }

        private static ISymbol Normalize(ISymbol symbol) => symbol is IFieldSymbol or IPropertySymbol ? symbol.OriginalDefinition : symbol;

        private void VisitCallGuard(IInvocationOperation call)
        {
            if (call.Instance is { } instance)
            {
                Visit(instance);
            }

            foreach (var argument in call.Arguments)
            {
                Visit(argument);
            }
        }

        private void Visit(IOperation operation)
        {
            ConditionReads self = this;
            OperationWalk.Visit(operation, ref self, VisitNode);
        }

        private static bool VisitNode(IOperation node, ref ConditionReads reads)
        {
            reads.Inspect(node);
            return true;
        }

        private void Inspect(IOperation operation)
        {
            switch (operation)
            {
                case ILocalReferenceOperation local:
                    _symbols.Add(local.Local);
                    break;
                case IParameterReferenceOperation parameter:
                    _symbols.Add(parameter.Parameter);
                    break;
                case IFieldReferenceOperation field:
                    ReadField(field);
                    break;
                case IPropertyReferenceOperation property:
                    _symbols.Add(Normalize(property.Property));
                    ReadsFieldOrProperty |= !IsGetOnlyAutoProperty(property.Property);
                    break;
                case IArrayElementReferenceOperation { ArrayReference.Type: IArrayTypeSymbol array }:
                    _arrayElementTypes.Add(array.ElementType);
                    break;
                case IInvocationOperation invocation:
                    IsPure &= PureCalls.IsAllowed(invocation, _symbolFacts, invocation.SemanticModel?.Compilation);
                    break;
                case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out }:
                case IAssignmentOperation:
                case IIncrementOrDecrementOperation:
                case IAwaitOperation:
                case IObjectCreationOperation:
                case IAnonymousFunctionOperation:
                case IDynamicInvocationOperation:
                case IDynamicObjectCreationOperation:
                    IsPure = false;
                    break;
                case IConditionalAccessOperation access:
                    IsPure &= !CallsAMethod(access.WhenNotNull);
                    break;
                default:
                    break;
            }
        }

        private void ReadField(IFieldReferenceOperation field)
        {
            if (field.ConstantValue.HasValue)
            {
                return;
            }

            if (field.Field.IsVolatile)
            {
                IsPure = false;
            }

            _symbols.Add(Normalize(field.Field));
            ReadsFieldOrProperty |= !field.Field.IsReadOnly;
        }

        // The backing field of a get-only auto-property is readonly: only a constructor can write it.
        private static bool IsGetOnlyAutoProperty(IPropertySymbol property) =>
            property.SetMethod is null
            && property.ContainingType is { } owner
            && owner.GetMembers().OfType<IFieldSymbol>().Any(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property));

        private static bool CallsAMethod(IOperation operation)
        {
            foreach (var descendant in operation.DescendantsAndSelf())
            {
                if (descendant is IInvocationOperation or IDynamicInvocationOperation)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
