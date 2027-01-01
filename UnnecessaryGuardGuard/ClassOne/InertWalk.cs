using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// A walker that only acts on what it finds in a set does nothing when the set is empty, so the shortcut
    /// <c>if (set.Length == 0) continue;</c> ahead of such a walk changes nothing. Each override the walker declares is run with the
    /// set it was built with known to be empty: what it reaches may only read, and go on walking with the base method.
    /// </summary>
    internal sealed class InertWalk
    {
        private const string Walker = "Microsoft.CodeAnalysis.Operations.OperationWalker";

        // Where the walker's Visit and the Visit methods of its operations are declared.
        private const string Visitor = "Microsoft.CodeAnalysis.Operations.OperationVisitor";

        private readonly CompilationFacts _compilation;
        private readonly HashSet<IMethodSymbol> _inProgress = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<ISymbol, Known> _fields = new(SymbolEqualityComparer.Default);

        private InertWalk(CompilationFacts compilation) => _compilation = compilation;

        // What is known of a value. False and Empty are values that are there, as NotNull is.
        private enum Known
        {
            Unknown,
            NotNull,
            Null,
            False,
            Empty,
        }

        /// <summary>True when the statements below the guard only build a walker on the empty array and walk something with it.</summary>
        public static bool Holds(MethodFacts facts, GuardScope scope, IOperation test)
        {
            if (scope.Site.FiresWhenConditionFalse
                || scope.List is not { } list
                || facts.Context.CompilationFacts is not { } compilation
                || EmptyArray(test) is not { } empty)
            {
                return false;
            }

            IOperation[] below = list.Operations.SkipWhile(operation => operation != scope.Statement).Where(operation => operation != scope.Statement).ToArray();
            // UGG override: UGG7001
            // Why: both 1s are the shape that is recognised: a declaration with one declarator for the walker, then OperationWalker.Visit, whose .NET signature takes one operation.
            if (below is not [IVariableDeclarationGroupOperation { Declarations: [{ Declarators: [var declarator] }] }, IExpressionStatementOperation { Operation: IInvocationOperation walk } statement]
                || declarator.GetVariableInitializer()?.Value is not { } initial
                || Made(initial) is not IObjectCreationOperation { Initializer: null, Constructor: { } constructor, Type: INamedTypeSymbol type } creation
                || walk.Instance is not { } walker
                || FactContext.Unwrap(walker) is not ILocalReferenceOperation receiver
                || !SymbolEqualityComparer.Default.Equals(receiver.Local, declarator.Symbol)
                || !string.Equals(walk.TargetMethod.Name, nameof(OperationWalker.Visit), StringComparison.Ordinal)
                || !WellKnown.IsLibraryType(walk.TargetMethod.ContainingType, Walker, Visitor)
                || walk.Arguments is not [var walked]
                || !IsPlainWalker(type, facts.Context.Compilation))
            {
                return false;
            }

            return IsSafeRead(walked.Value, facts, statement)
                && new InertWalk(compilation).Walks(type, constructor, creation, empty);
        }

        // A target-typed `new` stands in a conversion to its own type, which is neither an identity nor a reference conversion.
        private static IOperation Made(IOperation initial) =>
            initial is IConversionOperation { OperatorMethod: null, Operand: IObjectCreationOperation made } conversion
                && SymbolEqualityComparer.Default.Equals(made.Type, conversion.Type)
                ? made
                : FactContext.Unwrap(initial);

        // The array local or parameter that "x.Length == 0" tests.
        private static ISymbol? EmptyArray(IOperation test) =>
            FactContext.Unwrap(test) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals, OperatorMethod: null } equals
            && equals.RightOperand.ConstantValue is { HasValue: true, Value: 0 }
            && equals.LeftOperand is IPropertyReferenceOperation { Instance: { Type: IArrayTypeSymbol } array } length
            && string.Equals(length.Property.Name, nameof(Array.Length), StringComparison.Ordinal)
                ? VariableOf(array)
                : null;

        // A local, or a library property of a local that is there: reading it where the guard skipped it throws nothing.
        private static bool IsSafeRead(IOperation walked, MethodFacts facts, IOperation statement)
        {
            IOperation read = FactContext.Unwrap(walked);
            if (read is IPropertyReferenceOperation { Instance: ILocalReferenceOperation receiver } property && IsObjectModelProperty(property.Property, facts))
            {
                return facts.FactsBefore(statement) is { } state && facts.Evaluate(state, receiver).Nullness == NullState.NotNull;
            }

            return VariableOf(read) is not null;
        }

        // A sealed class of this code directly on the library walker, whose making runs its constructor and nothing else.
        private static bool IsPlainWalker(INamedTypeSymbol type, Compilation compilation) =>
            type.IsSealed
            && WellKnown.IsLibraryType(type.BaseType, Walker)
            && type.StaticConstructors.IsEmpty
            && type.GetMembers().All(member => member switch
            {
                IFieldSymbol field => !field.IsStatic && field.IsReadOnly && field.DeclarationsIn(compilation)
                    .All(static reference => reference.GetSyntax() is VariableDeclaratorSyntax { Initializer: null }),
                IMethodSymbol or INamedTypeSymbol => true,
                _ => false,
            });

        private bool Walks(INamedTypeSymbol type, IMethodSymbol constructor, IObjectCreationOperation creation, ISymbol empty)
        {
            var passed = new Dictionary<ISymbol, Known>(SymbolEqualityComparer.Default);
            foreach (IArgumentOperation argument in creation.Arguments)
            {
                IOperation value = FactContext.Unwrap(argument.Value);
                if (argument.Parameter is not { RefKind: RefKind.None } parameter)
                {
                    return false;
                }

                if (SymbolEqualityComparer.Default.Equals(VariableOf(value), empty))
                {
                    passed[parameter] = Known.Empty;
                }
                else if (value is IInstanceReferenceOperation)
                {
                    passed[parameter] = Known.NotNull;
                }
                else if (VariableOf(value) is not null)
                {
                    passed[parameter] = Known.Unknown;
                }
                else
                {
                    return false;
                }
            }

            return Constructs(constructor, passed)
                && type.GetMembers().OfType<IMethodSymbol>().Where(static method => method.IsOverride).All(IsInertOverride);
        }

        // Each statement of the constructor stores a parameter in a field. An initializer the compiler wrote calls the walker's own
        // constructor, which takes nothing.
        private bool Constructs(IMethodSymbol constructor, Dictionary<ISymbol, Known> passed)
        {
            if (RootOf(constructor) is not IConstructorBodyOperation { Initializer: null or { IsImplicit: true } } body
                || (body.BlockBody ?? body.ExpressionBody) is not { } block)
            {
                return false;
            }

            foreach (IOperation statement in block.Operations)
            {
                if (statement is not IExpressionStatementOperation
                    {
                        Operation: ISimpleAssignmentOperation
                        {
                            Target: IFieldReferenceOperation { Instance: IInstanceReferenceOperation } target,
                            Value: var value,
                        },
                    }
                    || FactContext.Unwrap(value) is not IParameterReferenceOperation parameter
                    || !passed.TryGetValue(parameter.Parameter, out Known known))
                {
                    return false;
                }

                _fields[target.Field] = known;
            }

            return true;
        }

        private bool IsInertOverride(IMethodSymbol method)
        {
            var values = new Dictionary<ISymbol, Known>(SymbolEqualityComparer.Default);
            foreach (IParameterSymbol parameter in method.Parameters)
            {
                values[parameter] = Known.NotNull;
            }

            return BlockOf(RootOf(method)) is { } block && Run(block, values);
        }

        private IOperation? RootOf(IMethodSymbol method) =>
            _compilation.BodyRootOf(method) is { } root && _compilation.RemovedConditionsIn(root) is null ? root : null;

        internal static IBlockOperation? BlockOf(IOperation? root) =>
            root switch
            {
                IMethodBodyOperation method => method.BlockBody ?? method.ExpressionBody,
                IBlockOperation block => block,
                _ => null,
            };

        private static ISymbol? VariableOf(IOperation operation) =>
            operation switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                _ => null,
            };

        // True when the statement does nothing but read; a branch the condition can never take is not looked at.
        private bool Run(IOperation statement, Dictionary<ISymbol, Known> values)
        {
            switch (statement)
            {
                case IBlockOperation block:
                    return block.Operations.All(each => Run(each, values));
                case IConditionalOperation branch:
                    if (Value(branch.Condition, values) is not { } condition)
                    {
                        return false;
                    }

                    // What the condition shows holds where it is true, and nowhere else.
                    var whenTrue = new Dictionary<ISymbol, Known>(values, SymbolEqualityComparer.Default);
                    Refine(branch.Condition, whenTrue);
                    return (condition == Known.False || Run(branch.WhenTrue, whenTrue))
                        && (branch.WhenFalse is null || Run(branch.WhenFalse, values));
                case IVariableDeclarationGroupOperation group:
                    foreach (IVariableDeclaratorOperation declarator in group.Declarations.SelectMany(static declaration => declaration.Declarators))
                    {
                        if (declarator.Symbol.RefKind != RefKind.None
                            || declarator.GetVariableInitializer()?.Value is not { } initial
                            || Value(initial, values) is not { } known)
                        {
                            return false;
                        }

                        values[declarator.Symbol] = known;
                    }

                    return true;
                case IReturnOperation { Kind: OperationKind.Return, ReturnedValue: var returned }:
                    return returned is null || Value(returned, values) is not null;
                case IExpressionStatementOperation expression:
                    return Value(expression.Operation, values) is not null;
                default:
                    return false;
            }
        }

        // Apart from Value, so the closure is only allocated when the stack is low.
        private Known? ValueOnFreshStack(IOperation operation, Dictionary<ISymbol, Known> values) =>
            DeepStack.RunOnSufficientStack(() => Value(operation, values));

        // What is known of the value, or null when evaluating it may do more than read.
        private Known? Value(IOperation operation, Dictionary<ISymbol, Known> values)
        {
            if (!DeepStack.HasSufficientExecutionStack())
            {
                return ValueOnFreshStack(operation, values);
            }

            if (operation.ConstantValue.HasValue)
            {
                return ConstantReads.IsNull(operation) ? Known.Null : ConstantReads.IsFalse(operation) ? Known.False : Known.NotNull;
            }

            switch (operation)
            {
                case ILocalReferenceOperation or IParameterReferenceOperation:
                    return values.TryGetValue(VariableOf(operation) ?? throw new System.Diagnostics.UnreachableException("A local or parameter reference names its variable."), out Known stored) ? stored : Known.Unknown;
                case IInstanceReferenceOperation:
                    return Known.NotNull;
                case IFieldReferenceOperation { Instance: IInstanceReferenceOperation } own:
                    return _fields.TryGetValue(own.Field, out Known kept) ? kept : Known.Unknown;
                case IFieldReferenceOperation { Instance: null, Field: var shared }:
                    return !WellKnown.HasSourceLocation(shared, _compilation.Compilation) && shared.Type.IsReferenceType && shared.NullableAnnotation == NullableAnnotation.NotAnnotated
                        ? Known.NotNull
                        : Known.Unknown;
                case IFieldReferenceOperation other:
                    return IsThere(Value(other.Instance ?? throw new System.Diagnostics.UnreachableException("A field reference without an instance is matched above."), values)) ? Known.Unknown : null;
                case IPropertyReferenceOperation property:
                    return Property(property, values);
                case IConversionOperation { OperatorMethod: null } conversion:
                    return Converted(conversion, values);
                case IDelegateCreationOperation { Target: IAnonymousFunctionOperation }:
                    return Known.NotNull;
                case IUnaryOperation { OperatorMethod: null, IsChecked: false } unary:
                    return Value(unary.Operand, values) is null ? null : Known.Unknown;
                case IBinaryOperation { OperatorMethod: null, IsChecked: false } binary:
                    return Binary(binary, values);
                case IIsPatternOperation test:
                    return Pattern(test, values);
                case IConditionalAccessOperation access:
                    return Access(access, values);
                case IConditionalAccessInstanceOperation:
                    return Known.NotNull;
                case IInvocationOperation call:
                    return Invocation(call, values);
                default:
                    return null;
            }
        }

        private static bool IsThere(Known? known) => known is Known.NotNull or Known.Empty or Known.False;

        // A property of a symbol or an operation of the walker's library reads an object that does not change.
        private static bool IsObjectModelProperty(IPropertySymbol property, MethodFacts facts) =>
            FactCalls.IsLibraryProperty(property, facts.Context.Compilation) || IsObjectModel(property);

        private static bool IsObjectModel(IPropertySymbol property) =>
            property.SetMethod is null
            && property.ContainingType is { TypeKind: TypeKind.Interface } owner
            && owner.AllInterfaces.Append(owner).Any(static each =>
                WellKnown.IsLibraryType(each, "Microsoft.CodeAnalysis.IOperation", "Microsoft.CodeAnalysis.ISymbol"));

        private Known? Property(IPropertyReferenceOperation reference, Dictionary<ISymbol, Known> values)
        {
            IPropertySymbol property = reference.Property;
            if (!reference.Arguments.IsEmpty
                || WellKnown.HasSourceLocation(property, _compilation.Compilation)
                || !IsObjectModel(property)
                || (reference.Instance is { } instance && !IsThere(Value(instance, values))))
            {
                return null;
            }

            return property.Type.IsReferenceType && property.NullableAnnotation == NullableAnnotation.NotAnnotated ? Known.NotNull : Known.Unknown;
        }

        // Only a conversion that cannot throw: "as", or an implicit one.
        private Known? Converted(IConversionOperation conversion, Dictionary<ISymbol, Known> values)
        {
            if (Value(conversion.Operand, values) is not { } operand)
            {
                return null;
            }

            if (conversion.IsTryCast)
            {
                return operand == Known.Null ? Known.Null : Known.Unknown;
            }

            return conversion.Conversion.IsImplicit && conversion.Operand.Type is not ({ IsTupleType: true } or { TypeKind: TypeKind.Dynamic })
                ? operand
                : null;
        }

        private Known? Binary(IBinaryOperation binary, Dictionary<ISymbol, Known> values)
        {
            // Joining a string with an object runs its ToString, and decimal arithmetic can overflow.
            if (binary.OperatorKind is BinaryOperatorKind.Divide or BinaryOperatorKind.Remainder
                || binary.Type?.SpecialType == SpecialType.System_Decimal
                || (binary.Type?.SpecialType == SpecialType.System_String
                    && (binary.LeftOperand.Type?.SpecialType != SpecialType.System_String
                        || binary.RightOperand.Type?.SpecialType != SpecialType.System_String))
                || Value(binary.LeftOperand, values) is not { } left)
            {
                return null;
            }

            // The right side of "&&" is not reached past a false left side.
            if (binary.OperatorKind == BinaryOperatorKind.ConditionalAnd && left == Known.False)
            {
                return Known.False;
            }

            // What the left side shows holds on the right side of "&&" only.
            var within = new Dictionary<ISymbol, Known>(values, SymbolEqualityComparer.Default);
            if (binary.OperatorKind == BinaryOperatorKind.ConditionalAnd)
            {
                Refine(binary.LeftOperand, within);
            }

            if (Value(binary.RightOperand, within) is not { } right)
            {
                return null;
            }

            return binary.OperatorKind switch
            {
                BinaryOperatorKind.ConditionalAnd when right == Known.False => Known.False,
                BinaryOperatorKind.ConditionalOr when left == Known.False && right == Known.False => Known.False,
                _ => Known.Unknown,
            };
        }

        private static void RefineOnFreshStack(IOperation condition, Dictionary<ISymbol, Known> values) =>
            DeepStack.RunOnSufficientStack(() => Refine(condition, values));

        // Past "x is not null &&" and the like, x is there.
        private static void Refine(IOperation condition, Dictionary<ISymbol, Known> values)
        {
            if (!DeepStack.HasSufficientExecutionStack())
            {
                RefineOnFreshStack(condition, values);
                return;
            }

            if (condition is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } both)
            {
                Refine(both.LeftOperand, values);
                Refine(both.RightOperand, values);
            }
            else if (condition is IIsPatternOperation { Pattern: INegatedPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } } } test
                && VariableOf(test.Value) is { } variable
                && values.TryGetValue(variable, out Known known)
                && known == Known.Unknown)
            {
                values[variable] = Known.NotNull;
            }
        }

        private Known? Pattern(IIsPatternOperation test, Dictionary<ISymbol, Known> values)
        {
            if (Value(test.Value, values) is not { } value || !IsPlainPattern(test.Pattern, values))
            {
                return null;
            }

            return test.Pattern switch
            {
                INegatedPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } }
                    when value == Known.Null => Known.False,
                IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } when IsThere(value) => Known.False,
                _ => Known.Unknown,
            };
        }

        // Constants, types and their combinations; what a type pattern declares is there wherever it can be read.
        private static bool IsPlainPattern(IPatternOperation pattern, Dictionary<ISymbol, Known> values)
        {
            switch (pattern)
            {
                case IConstantPatternOperation or ITypePatternOperation or IDiscardPatternOperation:
                    return true;
                case IDeclarationPatternOperation declaration:
                    if (declaration.DeclaredSymbol is { } declared)
                    {
                        // "var x" takes a null too.
                        values[declared] = declaration.MatchesNull ? Known.Unknown : Known.NotNull;
                    }

                    return true;
                case INegatedPatternOperation negated:
                    return IsPlainPattern(negated.Pattern, values);
                case IBinaryPatternOperation either:
                    return IsPlainPattern(either.LeftPattern, values) && IsPlainPattern(either.RightPattern, values);
                default:
                    return false;
            }
        }

        private Known? Access(IConditionalAccessOperation access, Dictionary<ISymbol, Known> values)
        {
            if (Value(access.Operation, values) is not { } receiver)
            {
                return null;
            }

            if (receiver == Known.Null)
            {
                return Known.Null;
            }

            if (Value(access.WhenNotNull, values) is not { } result)
            {
                return null;
            }

            // Null either way: a null receiver gives null, and so does the rest.
            return result == Known.Null ? Known.Null : Known.Unknown;
        }

        private Known? Invocation(IInvocationOperation call, Dictionary<ISymbol, Known> values)
        {
            IMethodSymbol method = call.TargetMethod;
            if (call.Instance is { } instance && !IsThere(Value(instance, values)))
            {
                return null;
            }

            // The base method walks the children, which comes back to the overrides run here.
            if (WellKnown.IsLibraryType(method.ContainingType, Walker, Visitor))
            {
                return call.Instance is IInstanceReferenceOperation
                    && call.Arguments.All(argument => Value(argument.Value, values) is not null)
                    ? Known.Unknown
                    : null;
            }

            return WellKnown.HasSourceLocation(method, _compilation.Compilation) ? Own(call, values) : Library(call, values);
        }

        private Known? Own(IInvocationOperation call, Dictionary<ISymbol, Known> values)
        {
            IMethodSymbol method = call.TargetMethod.OriginalDefinition;
            var passed = new Dictionary<ISymbol, Known>(SymbolEqualityComparer.Default);
            foreach (IArgumentOperation argument in call.Arguments)
            {
                if (argument.Parameter is not { RefKind: RefKind.None } parameter || Value(argument.Value, values) is not { } value)
                {
                    return null;
                }

                passed[method.Parameters[parameter.Ordinal]] = value;
            }

            if (method.IsVirtual || method.IsAbstract || method.IsOverride
                || BlockOf(RootOf(method)) is not { } block
                || !_inProgress.Add(method))
            {
                return null;
            }

            try
            {
                if (block.Operations is [IReturnOperation { ReturnedValue: { } only }])
                {
                    return Value(only, passed);
                }

                return Run(block, passed) ? Known.Unknown : null;
            }
            finally
            {
                _inProgress.Remove(method);
            }
        }

        // The reads of the object model and of a sequence that the walk is judged by, each known by its symbol.
        private Known? Library(IInvocationOperation call, Dictionary<ISymbol, Known> values)
        {
            IMethodSymbol method = call.TargetMethod;
            var arguments = call.Arguments.OrderBy(static argument => argument.Parameter?.Ordinal).Select(static argument => argument.Value).ToArray();
            if (WellKnown.IsLibraryType(method.ContainingType, "System.Linq.Enumerable"))
            {
                return Sequence(method.Name, arguments, values);
            }

            var reads = WellKnown.IsLibraryType(method.ContainingType, "Microsoft.CodeAnalysis.Operations.OperationExtensions")
                    && method.Name is "DescendantsAndSelf" or "Descendants"
                || WellKnown.IsLibraryType(method.ContainingType, "Microsoft.CodeAnalysis.SymbolEqualityComparer")
                    && string.Equals(method.Name, nameof(Equals), StringComparison.Ordinal)
                || WellKnown.IsLibraryType(method.ContainingType, "Microsoft.CodeAnalysis.ISymbol")
                    && string.Equals(method.Name, nameof(ISymbol.ToDisplayString), StringComparison.Ordinal);
            return reads && arguments.All(argument => Value(argument, values) is not null) ? Known.NotNull : null;
        }

        private Known? Sequence(string name, IOperation[] arguments, Dictionary<ISymbol, Known> values)
        {
            if (arguments is not [var source, ..] || Value(source, values) is not { } from || !IsThere(from))
            {
                return null;
            }

            // UGG override: UGG7001
            // Why: the 1 is the .NET signature: Enumerable.OfType takes only its source.
            if (arguments is [_] && string.Equals(name, nameof(Enumerable.OfType), StringComparison.Ordinal))
            {
                return Known.NotNull;
            }

            // UGG override: UGG7001
            // Why: the 2 is the .NET signature of the overloads evaluated here: Enumerable.Any and Enumerable.FirstOrDefault of a source and a predicate.
            if (arguments is not [_, var test] || Lambda(test) is not { } lambda)
            {
                return null;
            }

            var any = string.Equals(name, nameof(Enumerable.Any), StringComparison.Ordinal);
            if (any && from == Known.Empty)
            {
                // Nothing to test: the predicate does not run.
                return Known.False;
            }

            if (!any && !string.Equals(name, nameof(Enumerable.FirstOrDefault), StringComparison.Ordinal))
            {
                return null;
            }

            var inner = new Dictionary<ISymbol, Known>(values, SymbolEqualityComparer.Default);
            foreach (IParameterSymbol parameter in lambda.Symbol.Parameters)
            {
                inner[parameter] = Known.NotNull;
            }

            if (lambda.Body.Operations is not [IReturnOperation { ReturnedValue: { } returned }, ..] || Value(returned, inner) is not { } taken)
            {
                return null;
            }

            if (taken != Known.False)
            {
                return Known.Unknown;
            }

            if (any)
            {
                return Known.False;
            }

            // No element passes, so the first that does is the default of the element type.
            return HasNullDefault(lambda) ? Known.Null : Known.Unknown;
        }

        private static bool HasNullDefault(IAnonymousFunctionOperation lambda) =>
            lambda.Symbol.Parameters is [{ Type.IsReferenceType: true }];

        private static IAnonymousFunctionOperation? Lambda(IOperation value) =>
            FactContext.Unwrap(value) switch
            {
                IDelegateCreationOperation { Target: IAnonymousFunctionOperation target } => target,
                IAnonymousFunctionOperation lambda => lambda,
                _ => null,
            };
    }
}
