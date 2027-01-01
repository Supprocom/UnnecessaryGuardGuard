using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// A method without parameters that returns because its own collection is empty narrows nothing: what it passes over would only go
    /// through that collection, so no element is lost. Asked only of a skip: a void, Task or ValueTask method whose body holds the
    /// <c>if</c>, with nothing done before it, one emptiness test as its condition and, after it, work through that member and no other collection.
    /// </summary>
    internal static class EmptyOwnCollection
    {
        private static readonly string[] EmptinessAnswering =
        {
            "System.Collections.Concurrent.ConcurrentBag`1",
            "System.Collections.Concurrent.ConcurrentDictionary`2",
            "System.Collections.Concurrent.ConcurrentQueue`1",
            "System.Collections.Concurrent.ConcurrentStack`1",
        };

        internal static bool Is(Compilation compilation, ISymbol containing, IConditionalOperation guard, bool firesWhenConditionFalse)
        {
            if (firesWhenConditionFalse
                || containing is not IMethodSymbol { MethodKind: MethodKind.Ordinary, Parameters.IsEmpty: true } method
                || !AnswersNothing(method)
                || guard is not { Syntax: IfStatementSyntax, WhenFalse: null, Parent: IBlockOperation { Parent: null or IMethodBodyBaseOperation } body }
                || !IsBareReturn(guard.WhenTrue)
                || TestedForEmptiness(compilation, Stripped(guard.Condition)) is not { } tested
                || OwnCollection(method, tested) is not { } member)
            {
                return false;
            }

            return body.Operations.TakeWhile(statement => !ReferenceEquals(statement, guard)).All(OnlyPrepares)
                && WorksThroughOnly(method, body, guard, member);
        }

        // After the test the rest works through the tested member, and through no other collection that is held, by this object or by
        // one it holds: another one's elements would be passed over.
        private static bool WorksThroughOnly(IMethodSymbol method, IBlockOperation body, IOperation guard, ISymbol member)
        {
            var worked = body.Operations
                .SkipWhile(statement => !ReferenceEquals(statement, guard))
                .Where(statement => !ReferenceEquals(statement, guard))
                .SelectMany(statement => statement.DescendantsAndSelf())
                .Where(node => IsHeldCollection(node) && IsWorkedThrough(node))
                .Select(node => OwnCollection(method, node))
                .ToArray();
            return worked.Length > 0 && worked.All(other => SymbolEqualityComparer.Default.Equals(other, member));
        }

        // A collection that is there before the method runs. One reached through a local or a lambda's parameter comes out of the work.
        private static bool IsHeldCollection(IOperation read) =>
            read is IFieldReferenceOperation or IPropertyReferenceOperation { Property.IsIndexer: false } or IParameterReferenceOperation
            && read.Type is { } type
            && IsCollection(type)
            && IsHeld(read);

        private static bool IsHeld(IOperation? read) =>
            read switch
            {
                null => true,
                IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } => true,
                IParameterReferenceOperation captured => captured.Parameter.ContainingSymbol is IMethodSymbol { MethodKind: MethodKind.Constructor },
                IFieldReferenceOperation field => IsHeld(field.Instance),
                IPropertyReferenceOperation { Property.IsIndexer: false } property => IsHeld(property.Instance),
                _ => false,
            };

        private static bool AnswersNothing(IMethodSymbol method) =>
            method.ReturnsVoid
            || (method.IsAsync && WellKnown.IsLibraryType(method.ReturnType, "System.Threading.Tasks.Task", "System.Threading.Tasks.ValueTask"));

        private static bool IsBareReturn(IOperation branch) =>
            (BlockShapes.LoneStatementOf(branch) ?? branch) is IReturnOperation { Kind: OperationKind.Return, ReturnedValue: null };

        // The collection the condition finds empty: Count == 0, Length == 0, Count is 0, Count < 1, IsEmpty or !Any().
        private static IOperation? TestedForEmptiness(Compilation compilation, IOperation condition) =>
            condition switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } equal when ConstantReads.IsZero(equal.RightOperand) =>
                    Measured(compilation, equal.LeftOperand),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } equal when ConstantReads.IsZero(equal.LeftOperand) =>
                    Measured(compilation, equal.RightOperand),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan } less when ConstantReads.IntegerOf(less.RightOperand) is 1 =>
                    Measured(compilation, less.LeftOperand),
                IIsPatternOperation { Pattern: IConstantPatternOperation constant } pattern when ConstantReads.IsZero(Stripped(constant.Value)) =>
                    Measured(compilation, pattern.Value),
                IPropertyReferenceOperation { Instance: { } instance } property when IsEmptyAnswer(compilation, property.Property) => Stripped(instance),
                IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation => AskedForAny(Stripped(negation.Operand)),
                _ => null,
            };

        private static IOperation? Measured(Compilation compilation, IOperation measure) =>
            Stripped(measure) is IPropertyReferenceOperation { Instance: { } instance } property
            && WellKnown.IsMeasure(property.Property, instance.Type, compilation)
                ? Stripped(instance)
                : null;

        private static bool IsEmptyAnswer(Compilation compilation, IPropertySymbol property) =>
            WellKnown.IsEmptiness(property, compilation)
            || (string.Equals(property.Name, "IsEmpty", StringComparison.Ordinal) && WellKnown.IsLibraryType(property.ContainingType, EmptinessAnswering));

        private static IOperation? AskedForAny(IOperation asked) =>
            asked is IInvocationOperation { TargetMethod: { Name: nameof(Enumerable.Any) } any, Arguments: { Length: 1 } arguments }
            && WellKnown.IsLibraryType(any.ContainingType, "System.Linq.Enumerable")
                ? Stripped(arguments[0].Value)
                : null;

        // A field or property of this object (or a static one of this type) that holds an array or a collection.
        private static ISymbol? OwnCollection(IMethodSymbol method, IOperation read)
        {
            var (member, instance, type) = read switch
            {
                IFieldReferenceOperation field => ((ISymbol?)field.Field, field.Instance, field.Type),
                IPropertyReferenceOperation { Property.IsIndexer: false } property => (property.Property, property.Instance, property.Type),
                _ => default((ISymbol?, IOperation?, ITypeSymbol?)),
            };
            var own = instance is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance }
                || (member is { IsStatic: true } && SymbolEqualityComparer.Default.Equals(member.ContainingType, method.ContainingType));
            return own && type is not null && IsCollection(type) ? member?.OriginalDefinition : null;
        }

        private static bool IsCollection(ITypeSymbol type) =>
            type.SpecialType != SpecialType.System_String
            && (type is IArrayTypeSymbol
                || type.SpecialType == SpecialType.System_Collections_IEnumerable
                || type.AllInterfaces.Any(contract => contract.SpecialType == SpecialType.System_Collections_IEnumerable));

        // Before the test the method only takes a lock or declares locals from fields: nothing is written and nothing else is called.
        private static bool OnlyPrepares(IOperation statement) =>
            statement switch
            {
                IExpressionStatementOperation expression => TakesLock(expression.Operation),
                IUsingDeclarationOperation scoped => DeclaresOnly(scoped.DeclarationGroup),
                IVariableDeclarationGroupOperation declared => DeclaresOnly(declared),
                _ => false,
            };

        private static bool DeclaresOnly(IVariableDeclarationGroupOperation group) =>
            group.Declarations
                .SelectMany(declaration => declaration.Declarators)
                .All(declarator => declarator.Initializer is { } initializer
                    && (Stripped(initializer.Value) is IFieldReferenceOperation || TakesLock(Stripped(initializer.Value))));

        private static bool TakesLock(IOperation operation) =>
            operation is IInvocationOperation { TargetMethod: { Name: nameof(System.Threading.Monitor.Enter) or "EnterScope" } taken }
            && WellKnown.IsLibraryType(taken.ContainingType, "System.Threading.Monitor", "System.Threading.Lock");

        // Enumerated, indexed, handed to a call, or asked by a call that answers with something or goes through the elements.
        private static bool IsWorkedThrough(IOperation read)
        {
            var use = read;
            while (use.Parent is IConversionOperation or IParenthesizedOperation)
            {
                use = use.Parent;
            }

            return use.Parent switch
            {
                IArgumentOperation => true,
                IForEachLoopOperation loop => ReferenceEquals(loop.Collection, use),
                IArrayElementReferenceOperation element => ReferenceEquals(element.ArrayReference, use),
                IPropertyReferenceOperation { Property.IsIndexer: true } indexed => ReferenceEquals(indexed.Instance, use),
                IInvocationOperation call => ReferenceEquals(call.Instance, use) && GoesThrough(call.TargetMethod),
                _ => false,
            };
        }

        // A set's Add answers whether the element is new: that puts one in and goes through none.
        private static bool GoesThrough(IMethodSymbol called) =>
            (!called.ReturnsVoid
                && !(called.Name is nameof(System.Collections.Generic.ISet<object>.Add)
                    && WellKnown.IsLibraryType(called.ContainingType, "System.Collections.Generic.HashSet`1", "System.Collections.Generic.SortedSet`1", "System.Collections.Generic.ISet`1")))
            || (called.Name is nameof(System.Collections.Generic.List<object>.Sort) or nameof(System.Collections.Generic.List<object>.ForEach) or nameof(System.Collections.Generic.List<object>.CopyTo)
                && WellKnown.IsLibraryType(called.ContainingType, "System.Collections.Generic.List`1"));

        private static IOperation Stripped(IOperation value)
        {
            var current = ValidityTests.StripConversions(value) ?? value;
            while (current is IParenthesizedOperation parenthesized)
            {
                current = ValidityTests.StripConversions(parenthesized.Operand) ?? parenthesized.Operand;
            }

            return current;
        }
    }
}
