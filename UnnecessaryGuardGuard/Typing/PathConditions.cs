using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>The conditions every path to an operation has passed, each with the value it had.</summary>
    internal static class PathConditions
    {
        public static IEnumerable<(IOperation Condition, bool Truth)> Of(IOperation read) =>
            Whole(read).SelectMany(static passed => Operands(passed.Condition, passed.Truth));

        // A true && and a false || say the same of both operands. Each is a condition of its own: one may test another object.
        private static IEnumerable<(IOperation Condition, bool Truth)> Operands(IOperation condition, bool truth) =>
            condition switch
            {
                IParenthesizedOperation parenthesized => Operands(parenthesized.Operand, truth),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } logical
                    when (logical.OperatorKind == BinaryOperatorKind.ConditionalAnd) == truth =>
                    Operands(logical.LeftOperand, truth).Concat(Operands(logical.RightOperand, truth)),
                _ => new[] { (condition, truth) },
            };

        private static IEnumerable<(IOperation Condition, bool Truth)> Whole(IOperation read)
        {
            for (var child = read; child.Parent is { } parent && parent is not (IAnonymousFunctionOperation or ILocalFunctionOperation); child = parent)
            {
                switch (parent)
                {
                    case IConditionalOperation conditional when !ReferenceEquals(conditional.Condition, child):
                        yield return (conditional.Condition, ReferenceEquals(conditional.WhenTrue, child));
                        break;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } logical
                        when ReferenceEquals(logical.RightOperand, child):
                        yield return (logical.LeftOperand, logical.OperatorKind == BinaryOperatorKind.ConditionalAnd);
                        break;
                    case IWhileLoopOperation { ConditionIsTop: true, Condition: { } condition } loop when ReferenceEquals(loop.Body, child):
                        yield return (condition, !loop.ConditionIsUntil);
                        break;
                    case IBlockOperation block when child is not ILabeledOperation:
                        foreach (var passed in Before(block, child))
                        {
                            yield return passed;
                        }

                        break;
                }
            }
        }

        // The earlier statements of the block that leave it on one side: the code after them runs on the other. A label can be
        // jumped to from anywhere, so nothing before the last one is sure to have run.
        private static IEnumerable<(IOperation Condition, bool Truth)> Before(IBlockOperation block, IOperation child) =>
            Left(block, child).Concat(StoredThenThrown(block, child));

        /// <summary>
        /// For an if that only stores a reason: the reason and the later if of its block that leaves once there is one. Null where the
        /// if leaves itself, where a path through it stores nothing, or where the reason may be gone before it is asked for.
        /// </summary>
        public static (ILocalSymbol Reason, IConditionalOperation Stop)? LaterStop(IConditionalOperation test) =>
            test.Parent is IBlockOperation block ? Stop(block.Operations, block.Operations.IndexOf(test)) : null;

        // if (bad) reasons.Add(...); ... if (reasons.Count > 0) return ...; the code after both runs where bad was false.
        private static IEnumerable<(IOperation Condition, bool Truth)> StoredThenThrown(IBlockOperation block, IOperation child)
        {
            // The stop has to lie before the code that is asked about.
            var statements = block.Operations.TakeWhile(statement => !ReferenceEquals(statement, child)).ToImmutableArray();
            for (var index = 0; index < statements.Length; index++)
            {
                if (statements[index] is IConditionalOperation test && Stop(statements, index) is not null)
                {
                    yield return (test.Condition, false);
                }
            }
        }

        private static (ILocalSymbol Reason, IConditionalOperation Stop)? Stop(ImmutableArray<IOperation> statements, int index)
        {
            if (statements[index] is not IConditionalOperation { WhenFalse: null, WhenTrue: { } body } || Leaves(body, statements[index]) || Stored(body) is not { } reason)
            {
                return null;
            }

            foreach (var later in statements.Skip(index + 1))
            {
                if (later is IConditionalOperation stop && IsFilled(stop.Condition, reason) && Leaves(stop.WhenTrue, statements[index]))
                {
                    return (reason, stop);
                }

                if (Touches(later, reason))
                {
                    return null;
                }
            }

            return null;
        }

        // The local that every path through the body leaves a reason in: added to a collection, or given a text.
        private static ILocalSymbol? Stored(IOperation body)
        {
            switch (body)
            {
                case IBlockOperation block:
                    return StoredByAll(block);
                case IConditionalOperation { WhenFalse: { } other } both:
                    var first = Stored(both.WhenTrue);
                    return first is not null && SymbolEqualityComparer.Default.Equals(first, Stored(other)) ? first : null;
                case IExpressionStatementOperation statement:
                    return Stored(statement.Operation);
                case IInvocationOperation { Instance: ILocalReferenceOperation list, Arguments.Length: 1 } call when IsAdd(call.TargetMethod):
                    return list.Local;
                case ISimpleAssignmentOperation { Target: ILocalReferenceOperation target } assignment when IsText(assignment.Value):
                    return target.Local;
                default:
                    return null;
            }
        }

        private static ILocalSymbol? StoredByAll(IBlockOperation block)
        {
            ILocalSymbol? held = null;
            foreach (var statement in block.Operations)
            {
                if (held is null)
                {
                    held = Stored(statement);

                    // A break or a continue ahead of the store is a path without it.
                    if (held is null && Guards.SiteColumnRules.Nodes(statement).Any(static node => node is IBranchOperation))
                    {
                        return null;
                    }
                }
                else if (Touches(statement, held))
                {
                    return null;
                }
            }

            return held;
        }

        // A value that can't be null.
        private static bool IsText(IOperation value) =>
            value.ConstantValue is { HasValue: true, Value: not null }
            || value is IInterpolatedStringOperation or IBinaryOperation { OperatorKind: BinaryOperatorKind.Add, Type.SpecialType: SpecialType.System_String };

        // Anything that may empty the reason or replace it: an assignment, another call on it than Add, or handing it away.
        private static bool Touches(IOperation statement, ILocalSymbol reason) =>
            Guards.SiteColumnRules.Nodes(statement).Any(node => node switch
            {
                ISimpleAssignmentOperation assignment => Is(assignment.Target, reason) && !IsText(assignment.Value),
                IAssignmentOperation assignment => Is(assignment.Target, reason),
                IInvocationOperation call => Is(call.Instance, reason) && !IsAdd(call.TargetMethod),
                IArgumentOperation argument => Is(argument.Value, reason),
                _ => false,
            });

        private static bool Is(IOperation? operation, ILocalSymbol local) => SymbolEqualityComparer.Default.Equals(KindFacts.Subject(operation), local);

        // ICollection<T>.Add, or the method that implements it.
        private static bool IsAdd(IMethodSymbol method) =>
            method.ContainingType.AllInterfaces.Add(method.ContainingType)
                .Where(static type => type.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_ICollection_T)
                .SelectMany(static type => type.GetMembers().OfType<IMethodSymbol>().Where(static member => member.ReturnsVoid && member.Parameters.Length == 1))
                .Any(member => SymbolEqualityComparer.Default.Equals(method.ContainingType.FindImplementationForInterfaceMember(member) ?? member, method)
                    && SymbolEqualityComparer.Default.Equals(method.Parameters[0].Type, member.Parameters[0].Type));

        // reasons.Count > 0, reasons.Count != 0, reasons.Any(), reason != null or reason is not null.
        private static bool IsFilled(IOperation condition, ILocalSymbol reason) =>
            condition switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.GreaterThan or BinaryOperatorKind.NotEquals, LeftOperand: IPropertyReferenceOperation { Instance: ILocalReferenceOperation list } } compare =>
                    SymbolEqualityComparer.Default.Equals(list.Local, reason) && Analysis.ConstantReads.IsZero(compare.RightOperand),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.NotEquals, LeftOperand: var left, RightOperand.ConstantValue: { HasValue: true, Value: null } } =>
                    SymbolEqualityComparer.Default.Equals(KindFacts.Subject(left), reason),
                IIsPatternOperation { Pattern: INegatedPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } } } test =>
                    SymbolEqualityComparer.Default.Equals(KindFacts.Subject(test.Value), reason),
                IInvocationOperation { Arguments.Length: 1 } any when IsAny(any) =>
                    SymbolEqualityComparer.Default.Equals(KindFacts.Subject(any.Arguments.First().Value), reason),
                _ => false,
            };

        // Enumerable.Any.
        private static bool IsAny(IInvocationOperation call) =>
            call.SemanticModel?.Compilation.GetTypeByMetadataName("System.Linq.Enumerable") is { } enumerable
            && SymbolEqualityComparer.Default.Equals(call.TargetMethod.OriginalDefinition.ContainingType, enumerable)
            && string.Equals(call.TargetMethod.Name, nameof(Enumerable.Any), System.StringComparison.Ordinal);

        private static IEnumerable<(IOperation Condition, bool Truth)> Left(IBlockOperation block, IOperation child) =>
            block.Operations.TakeWhile(statement => !ReferenceEquals(statement, child))
                .Reverse()
                .TakeWhile(statement => statement is not ILabeledOperation)
                .OfType<IConditionalOperation>()
                .Select(statement => (statement.Condition, Then: Leaves(statement.WhenTrue, child), Else: Leaves(statement.WhenFalse, child)))
                .Where(statement => statement.Then != statement.Else)
                .Select(statement => (statement.Condition, statement.Else));

        // True where control that takes the branch can't get to the read. A yield return comes back to the next statement.
        private static bool Leaves(IOperation? branch, IOperation read) =>
            branch switch
            {
                IReturnOperation exit => exit.Kind != OperationKind.YieldReturn,
                IThrowOperation thrown => !IsSwallowed(thrown, Thrown(thrown), read),
                IBranchOperation { BranchKind: BranchKind.Break or BranchKind.Continue } jump => JumpsPast(jump, read),
                IExpressionStatementOperation { Operation: IThrowOperation thrown } => !IsSwallowed(thrown, Thrown(thrown), read),
                IExpressionStatementOperation { Operation: IInvocationOperation call } => GuardWalker.IsDoesNotReturn(call) && !IsSwallowed(call, null, read),
                IBlockOperation block => block.Operations.Any(statement => Leaves(statement, read)),
                _ => false,
            };

        // A break or a continue passes the read by where the loop or switch it leaves holds the read as well.
        private static bool JumpsPast(IBranchOperation jump, IOperation read)
        {
            for (var current = jump.Parent; current is not null; current = current.Parent)
            {
                if (current is ILoopOperation || (current is ISwitchOperation && jump.BranchKind == BranchKind.Break))
                {
                    return current.Syntax.Span.Contains(read.Syntax.Span);
                }
            }

            return true;
        }

        // The type of a newly created exception; null where the thrown object may be of a type the code doesn't name.
        private static ITypeSymbol? Thrown(IThrowOperation thrown)
        {
            var value = thrown.Exception;
            while (value is IConversionOperation conversion)
            {
                value = conversion.Operand;
            }

            return value is IObjectCreationOperation creation ? creation.Type : null;
        }

        // A try around the throw, not around the read, with a catch that may take it and from which control goes on to the read.
        private static bool IsSwallowed(IOperation exit, ITypeSymbol? thrown, IOperation read)
        {
            for (var current = exit; current.Parent is { } parent; current = parent)
            {
                if (parent is ITryOperation attempt && ReferenceEquals(attempt.Body, current) && !current.Syntax.Span.Contains(read.Syntax.Span)
                    && attempt.Catches.Any(clause => MayCatch(clause, thrown)
                        && (clause.Syntax.Span.Contains(read.Syntax.Span) || !Leaves(clause.Handler, read))))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool MayCatch(ICatchClauseOperation clause, ITypeSymbol? thrown)
        {
            if (thrown is null)
            {
                return true;
            }

            for (var type = thrown; type is not null; type = type.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(type, clause.ExceptionType))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// True when nothing between <paramref name="condition"/> and <paramref name="read"/> writes the variable, or what it hangs on,
        /// or moves it on: not in the text between them, and not later in a loop that runs the read again without the condition. A
        /// field that isn't read-only, a property with a setter and a variable that a local function or lambda writes can also be
        /// changed by any call made in between.
        /// </summary>
        public static bool StillHolds(IOperation condition, IOperation read, ISymbol subject, KindFacts kinds)
        {
            if (!IsOfSameObject(condition, read, subject))
            {
                return false;
            }

            var root = Root(read);
            var names = Names(read, subject);
            var mutable = names.Any(static name => name is IFieldSymbol { IsReadOnly: false } or IPropertySymbol { SetMethod.IsInitOnly: false })
                || IsWrittenByAFunction(root, read, names, kinds);

            // The test ends with the && or || it is an operand of, unless the read is in there too.
            var test = condition;
            while (test.Parent is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } or IParenthesizedOperation
                && !test.Parent.Syntax.Span.Contains(read.Syntax.Span))
            {
                test = test.Parent;
            }

            return !SiteColumnRules.Nodes(root).Any(node =>
            {
                var writes = names.Any(name => Changes(node, name, kinds));
                if (!writes && !(mutable && Runs(node)))
                {
                    return false;
                }

                // A write counts from where it starts; a call only once it has finished, so that one around the read doesn't.
                var between = node.Syntax.SpanStart >= test.Syntax.Span.End
                    && (writes ? node.Syntax.SpanStart < read.Syntax.SpanStart : node.Syntax.Span.End <= read.Syntax.SpanStart)
                    && !LeavesBefore(node, read);
                return between || (LoopsAround(read, node, condition) && !IsThrown(node));
            });
        }

        /// <summary>The whole body an operation is in.</summary>
        internal static IOperation Root(IOperation operation)
        {
            var root = operation;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            return root;
        }

        // The variable and, for a member, every variable and member its object is reached through.
        private static List<ISymbol> Names(IOperation read, ISymbol subject)
        {
            var names = new List<ISymbol> { subject };
            foreach (var reference in ReferencesTo(read, subject))
            {
                for (var owner = reference.Instance; Named(owner) is { } name; owner = Owner(owner))
                {
                    names.Add(name);
                }
            }

            return names;
        }

        private static IEnumerable<IFieldReferenceOperation> ReferencesTo(IOperation root, ISymbol subject) =>
            SiteColumnRules.Nodes(root).OfType<IFieldReferenceOperation>()
                .Where(reference => SymbolEqualityComparer.Default.Equals(reference.Field, subject));

        // A field of one object says nothing about the same field of another. A test kept in a local names what its value names.
        private static bool IsOfSameObject(IOperation condition, IOperation read, ISymbol subject)
        {
            var held = ReferencesTo(read, subject).ToList();
            var tested = SiteColumnRules.Nodes(condition).OfType<ILocalReferenceOperation>()
                .Select(static local => KindFacts.InitialValue(local))
                .OfType<IOperation>()
                .Append(condition)
                .SelectMany(part => ReferencesTo(part, subject))
                .Where(static reference => reference.Instance is not IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.PatternInput })
                .ToList();
            return held.Count == 0 || tested.Count == 0 || tested.Any(test => held.All(use => IsSameObject(test.Instance, use.Instance)));
        }

        private static bool IsSameObject(IOperation? first, IOperation? second) =>
            (Unwrapped(first), Unwrapped(second)) switch
            {
                (null, null) => true,
                (IInstanceReferenceOperation, IInstanceReferenceOperation) => true,
                _ => Named(first) is { } name && SymbolEqualityComparer.Default.Equals(name, Named(second)) && IsSameObject(Owner(first), Owner(second)),
            };

        private static IOperation? Unwrapped(IOperation? operation) =>
            operation switch
            {
                IParenthesizedOperation parenthesized => Unwrapped(parenthesized.Operand),
                IConversionOperation { IsImplicit: true } conversion => Unwrapped(conversion.Operand),
                _ => operation,
            };

        private static ISymbol? Named(IOperation? operation) =>
            Unwrapped(operation) is IPropertyReferenceOperation { Arguments.Length: 0 } property ? property.Property : KindFacts.Subject(operation);

        private static IOperation? Owner(IOperation? operation) =>
            Unwrapped(operation) switch
            {
                IFieldReferenceOperation field => field.Instance,
                IPropertyReferenceOperation property => property.Instance,
                _ => null,
            };

        private static bool IsWrittenByAFunction(IOperation root, IOperation read, List<ISymbol> names, KindFacts kinds) =>
            root.DescendantsAndSelf().Any(node => names.Any(name => Changes(node, name, kinds)) && IsInAnotherFunction(node, read));

        private static bool IsInAnotherFunction(IOperation node, IOperation read)
        {
            for (var current = node.Parent; current is not null; current = current.Parent)
            {
                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation && !current.Syntax.Span.Contains(read.Syntax.Span))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Runs(IOperation node) => node is IInvocationOperation or IObjectCreationOperation or IAwaitOperation;

        private static bool IsThrown(IOperation node)
        {
            for (var current = node; current is not null; current = current.Parent)
            {
                if (current is IThrowOperation)
                {
                    return true;
                }
            }

            return false;
        }

        // The change is on a branch that leaves before it could reach the read.
        private static bool LeavesBefore(IOperation node, IOperation read)
        {
            for (var current = node; current.Parent is { } parent; current = parent)
            {
                if (parent is IConditionalOperation conditional && !ReferenceEquals(conditional.Condition, current)
                    && Leaves(current, read) && !current.Syntax.Span.Contains(read.Syntax.Span))
                {
                    return true;
                }
            }

            return IsThrown(node);
        }

        private static bool LoopsAround(IOperation read, IOperation change, IOperation condition)
        {
            for (var current = read.Parent; current is not null; current = current.Parent)
            {
                if (current is ILoopOperation loop && loop.Syntax.Span.Contains(change.Syntax.Span) && !loop.Syntax.Span.Contains(condition.Syntax.Span))
                {
                    return true;
                }
            }

            return false;
        }

        // A wrapper only reads what it is handed, unless what it passes on advances it.
        private static bool IsOnlyReadBy(IArgumentOperation argument, KindFacts kinds) =>
            argument.Parent is IInvocationOperation call && kinds.PassedBy?.Invoke(call) is { Read.Member: var member }
            && !(member is IMethodSymbol method && kinds.Advances(method));

        // An assignment in any form, a ref or out argument, or a call that moves a reader on.
        private static bool Changes(IOperation node, ISymbol subject, KindFacts kinds)
        {
            if (node is IArgumentOperation { Parameter.RefKind: RefKind.Out or RefKind.Ref } argument && IsOnlyReadBy(argument, kinds))
            {
                return false;
            }

            var written = node is IInvocationOperation { Instance: { } reader } call && kinds.Advances(call.TargetMethod)
                ? new[] { reader }
                : WriteTargets.TargetsOf(node);
            return written.Any(target => SymbolEqualityComparer.Default.Equals(Named(target), subject));
        }
    }
}
