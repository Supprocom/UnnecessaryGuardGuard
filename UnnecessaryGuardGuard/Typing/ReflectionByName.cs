using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>
    /// Reflection by name inside a boundary (spec 6, 5.1): a lookup by name (<c>GetType(name)</c>, <c>GetMethod(name)</c> and the like),
    /// and the dispatch on what it found, is checked and input guarded at the source when every lookup of the method that can fail is
    /// refused with a throw. One lookup that is not refused (a <c>?.</c>, a <c>!</c>, a result used as is, a <c>GetMember</c>) keeps
    /// all of them findings.
    /// </summary>
    internal sealed class ReflectionByName
    {
        private readonly TypingSymbols _symbols;

        public ReflectionByName(TypingSymbols symbols) => _symbols = symbols;

        /// <summary>True when the call is a lookup by name, or a dispatch on one, of a method whose every lookup by name is refused with a throw.</summary>
        public bool IsRefused(IInvocationOperation call)
        {
            var isLookup = _symbols.IsLookupByName(call.TargetMethod);
            if (!isLookup && !_symbols.IsReflectionDispatch(call.TargetMethod))
            {
                return false;
            }

            var root = RootOf(call);
            var lookups = root.DescendantsAndSelf().OfType<IInvocationOperation>().Where(candidate => _symbols.IsLookupByName(candidate.TargetMethod)).ToList();
            if (!lookups.All(lookup => IsThrowOnFailure(lookup, root)))
            {
                return false;
            }

            return isLookup || StartsAtLookup(call.Instance ?? call.Arguments.FirstOrDefault()?.Value, root);
        }

        private static IOperation RootOf(IOperation operation)
        {
            var root = operation;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            return root;
        }

        // A dispatch is by name when what it runs on is, directly or through a local that is set once, a lookup by name.
        private bool StartsAtLookup(IOperation? source, IOperation root)
        {
            switch (Skip(source))
            {
                case IInvocationOperation invocation:
                    return _symbols.IsLookupByName(invocation.TargetMethod);
                case ICoalesceOperation coalesce:
                    return StartsAtLookup(coalesce.Value, root);
                case ILocalReferenceOperation local:
                    var assigned = root.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>().Any(assignment => Skip(assignment.Target) is ILocalReferenceOperation target && SymbolEqualityComparer.Default.Equals(target.Local, local.Local));
                    return !assigned && InitializerOf(local.Local, root) is { } initializer && StartsAtLookup(initializer, root);
                default:
                    return false;
            }
        }

        private static IOperation? InitializerOf(ILocalSymbol local, IOperation root) =>
            root.DescendantsAndSelf().OfType<IVariableDeclaratorOperation>().FirstOrDefault(declarator => SymbolEqualityComparer.Default.Equals(declarator.Symbol, local))?.Initializer?.Value;

        private static IOperation? Skip(IOperation? operation)
        {
            var current = operation;
            while (current is IConversionOperation { IsImplicit: true } or IParenthesizedOperation)
            {
                current = current is IConversionOperation conversion ? conversion.Operand : ((IParenthesizedOperation)current).Operand;
            }

            return current;
        }

        // The lookup throws when it fails: the framework's own throwOnError argument, a coalesce with a throw, or a null test of the
        // local it is stored in that is the first thing to use it and ends in a throw.
        private static bool IsThrowOnFailure(IInvocationOperation lookup, IOperation root)
        {
            if (lookup.Arguments.Any(argument => argument.Parameter is { Name: "throwOnError" } && argument.Value.ConstantValue is { HasValue: true, Value: true }))
            {
                return true;
            }

            var node = (IOperation)lookup;
            while (node.Parent is IConversionOperation { IsImplicit: true } or IParenthesizedOperation)
            {
                node = node.Parent;
            }

            switch (node.Parent)
            {
                case ICoalesceOperation coalesce when ReferenceEquals(coalesce.Value, node):
                    return Skip(coalesce.WhenNull) is IThrowOperation;
                case IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator }:
                    return IsRefusedAfterwards(declarator.Symbol, root);
                default:
                    return false;
            }
        }

        private static bool IsRefusedAfterwards(ILocalSymbol local, IOperation root)
        {
            var declaration = root.DescendantsAndSelf().OfType<IVariableDeclaratorOperation>().First(declarator => SymbolEqualityComparer.Default.Equals(declarator.Symbol, local));
            var statement = (IOperation)declaration;
            while (statement.Parent is { } parent && parent is not IBlockOperation)
            {
                statement = parent;
            }

            if (statement.Parent is not IBlockOperation block)
            {
                return false;
            }

            // UGG override: UGG7001
            // Why: the source of the 1 is position arithmetic: the statements after the one at IndexOf(statement) start at index + 1 in the block's operations.
            var next = block.Operations.Skip(block.Operations.IndexOf(statement) + 1).FirstOrDefault(operation => Reads(operation, local));
            return next switch
            {
                IConditionalOperation conditional => ValidityTests.FailingSide(conditional.Condition) == FailSide.WhenTrue && ThrowExits.EndsInThrow(conditional.WhenTrue) && Reads(conditional.Condition, local),
                IExpressionStatementOperation { Operation: IInvocationOperation helper } => GuardWalker.IsThrowHelper(helper) && helper.Arguments.Any(argument => Reads(argument.Value, local)),
                _ => false,
            };
        }

        private static bool Reads(IOperation operation, ILocalSymbol local) =>
            operation.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any(reference => SymbolEqualityComparer.Default.Equals(reference.Local, local));
    }
}
