using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>What an operation writes: the one list of the kinds of writes.</summary>
    internal static class WriteTargets
    {
        /// <summary>
        /// What an assignment (<c>=</c>, <c>op=</c>, <c>??=</c>, a deconstruction: every name in its target) or an increment or decrement
        /// writes. An event subscription writes nothing the code can read, and a reference taken (<c>&amp;x</c>, <c>ref</c> local) is not a write.
        /// </summary>
        public static IEnumerable<IOperation> AssignedBy(IOperation node) =>
            node switch
            {
                IDeconstructionAssignmentOperation deconstruction => Parts(deconstruction.Target),
                IAssignmentOperation assignment => new[] { assignment.Target },
                IIncrementOrDecrementOperation increment => new[] { increment.Target },
                _ => Array.Empty<IOperation>(),
            };

        /// <summary><see cref="AssignedBy"/>, and what a <c>ref</c> or <c>out</c> argument hands to the callee to write.</summary>
        public static IEnumerable<IOperation> TargetsOf(IOperation node) =>
            node is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument ? new[] { argument.Value } : AssignedBy(node);

        /// <summary>
        /// The whole expression that names <paramref name="name"/>, which an assignment has as its target: <c>x.f</c>, the <c>.f</c> of
        /// <c>x?.f</c>, or the name alone.
        /// </summary>
        public static ExpressionSyntax Naming(SimpleNameSyntax name) =>
            name.Parent switch
            {
                MemberAccessExpressionSyntax access when access.Name == name => access,
                MemberBindingExpressionSyntax binding when binding.Name == name => binding,
                _ => name,
            };

        /// <summary>The values or targets a tuple holds, one by one; anything else is one.</summary>
        public static IEnumerable<IOperation> Parts(IOperation operation) =>
            operation switch
            {
                ITupleOperation tuple => tuple.Elements.SelectMany(Parts),
                IDeclarationExpressionOperation declaration => Parts(declaration.Expression),
                IConversionOperation { Operand: ITupleOperation tuple } => Parts(tuple),
                _ => new[] { operation },
            };

        /// <summary>True when <paramref name="reference"/> itself is written where it stands.</summary>
        public static bool IsTarget(IOperation reference)
        {
            IOperation child = reference;
            IOperation? parent = reference.Parent;
            while (parent is ITupleOperation or IDeclarationExpressionOperation or IConversionOperation or IParenthesizedOperation)
            {
                child = parent;
                parent = parent.Parent;
            }

            return parent switch
            {
                IAssignmentOperation assignment => assignment.Target == child,
                IIncrementOrDecrementOperation => true,
                IArgumentOperation argument => argument.Parameter is { RefKind: RefKind.Ref or RefKind.Out },
                _ => false,
            };
        }
    }
}
