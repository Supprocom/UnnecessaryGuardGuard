using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// Reads whether a method's result never falls as one integer argument rises, from the bodies as they are written: the argument
    /// may only be added, multiplied by what is not negative, reduced by a constant that leaves it not negative, or passed on, and no
    /// test, index or divisor may read it. So the same code runs for every value of it, and a call that returned for the largest
    /// returns for the others. A recursive call is taken to rise when every return of the cycle does; the terms it adds are as many
    /// as its frames, which the stack ends long before their sum could leave the type.
    /// </summary>
    internal sealed class RisingCall
    {
        private readonly CompilationFacts _compilation;
        private readonly Dictionary<IMethodSymbol, HashSet<int>> _inProgress = new(SymbolEqualityComparer.Default);

        private RisingCall(CompilationFacts compilation) => _compilation = compilation;

        /// <summary>True when the method never returns less for a larger value of the parameter between the two bounds.</summary>
        public static bool Holds(CompilationFacts compilation, IMethodSymbol method, IParameterSymbol rising, long least, long most)
        {
            var arguments = method.OriginalDefinition.Parameters
                .Select(parameter => parameter.Ordinal == rising.Ordinal ? new Bounds(true, least, most) : Bounds.Unknown)
                .ToArray();
            return new RisingCall(compilation).Call(method.OriginalDefinition, arguments) is not null;
        }

        // What the method returns for these arguments, or null when it is not read or does not rise.
        private Bounds? Call(IMethodSymbol method, Bounds[] arguments)
        {
            if (!method.IsStatic || method.IsVirtual || method.IsAbstract
                || arguments.Length != method.Parameters.Length
                || method.Parameters.Any(static parameter => parameter.RefKind != RefKind.None)
                || _compilation.BodyRootOf(method) is not { } root
                || _compilation.RemovedConditionsIn(root) is not null
                || BlockOf(root) is not { } block)
            {
                return null;
            }

            var values = new Dictionary<ISymbol, Bounds>(SymbolEqualityComparer.Default);
            foreach (IParameterSymbol parameter in method.Parameters)
            {
                values[parameter] = arguments[parameter.Ordinal];
            }

            HashSet<int> rising = Rising(arguments);
            _inProgress[method] = rising;
            try
            {
                return Body(block, values) is { } result && (rising.Count == 0 || result.Least >= 0) ? result : null;
            }
            finally
            {
                _inProgress.Remove(method);
            }
        }

        // Declarations and then a return; a rising result must also be known not to be negative, as a recursive call was taken so.
        private Bounds? Body(IBlockOperation block, Dictionary<ISymbol, Bounds> values)
        {
            foreach (IOperation statement in block.Operations)
            {
                switch (statement)
                {
                    case IVariableDeclarationGroupOperation group:
                        foreach (IVariableDeclaratorOperation declarator in group.Declarations.SelectMany(static declaration => declaration.Declarators))
                        {
                            if (declarator.Symbol.RefKind != RefKind.None
                                || declarator.GetVariableInitializer()?.Value is not { } initial
                                || Value(initial, values) is not { } known)
                            {
                                return null;
                            }

                            values[declarator.Symbol] = known;
                        }

                        break;
                    case IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } returned }:
                        return Value(returned, values);
                    default:
                        return null;
                }
            }

            return null;
        }

        private static HashSet<int> Rising(Bounds[] arguments) =>
            new(Enumerable.Range(0, arguments.Length).Where(index => arguments[index].Rises));

        private Bounds? Value(IOperation operation, Dictionary<ISymbol, Bounds> values)
        {
            if (operation.ConstantValue is { HasValue: true, Value: var constant } && ConstantReads.IntegerOfConstant(constant) is { } number)
            {
                return new Bounds(false, number, number);
            }

            switch (operation)
            {
                case ILiteralOperation:
                    return Bounds.Unknown;
                case IParameterReferenceOperation parameter:
                    return values.TryGetValue(parameter.Parameter, out Bounds passed) ? passed : null;
                case ILocalReferenceOperation local:
                    return values.TryGetValue(local.Local, out Bounds stored) ? stored : null;
                case IFieldReferenceOperation { Field.IsStatic: true }:
                    return Bounds.Unknown;
                case IArrayElementReferenceOperation element:
                    return Fixed(element.Indices.Append(element.ArrayReference), values);
                case IIsPatternOperation pattern:
                    return Fixed(new[] { pattern.Value }, values);
                case IUnaryOperation { OperatorMethod: null } unary:
                    return Fixed(new[] { unary.Operand }, values);
                case IConversionOperation { OperatorMethod: null } conversion:
                    return Converted(conversion, values);
                case IBinaryOperation { OperatorMethod: null } binary:
                    return Combined(binary, values);
                case IConditionalOperation { WhenFalse: { } whenFalse } conditional:
                    return Fixed(new[] { conditional.Condition }, values) is not null
                        && Value(conditional.WhenTrue, values) is { } first && Value(whenFalse, values) is { } second
                        ? first.Join(second)
                        : null;
                case ISwitchExpressionOperation choice:
                    return Chosen(choice, values);
                case IInvocationOperation { Instance: null } call:
                    return Returned(call, values);
                default:
                    return null;
            }
        }

        // Unknown, when none of the operands rises: it is then the same for every value of the rising argument.
        private Bounds? Fixed(IEnumerable<IOperation> operands, Dictionary<ISymbol, Bounds> values) =>
            operands.All(operand => Value(operand, values) is { Rises: false }) ? Bounds.Unknown : null;

        private Bounds? Converted(IConversionOperation conversion, Dictionary<ISymbol, Bounds> values)
        {
            if (Value(conversion.Operand, values) is not { } operand)
            {
                return null;
            }

            if (operand.Fits(conversion.Type))
            {
                return operand;
            }

            return operand.Rises ? null : Bounds.Unknown;
        }

        private Bounds? Combined(IBinaryOperation binary, Dictionary<ISymbol, Bounds> values)
        {
            if (Value(binary.LeftOperand, values) is not { } left || Value(binary.RightOperand, values) is not { } right)
            {
                return null;
            }

            var rises = left.Rises || right.Rises;
            Bounds? result = binary.OperatorKind switch
            {
                BinaryOperatorKind.Add when left.Least >= 0 && right.Least >= 0 =>
                    new Bounds(rises, left.Least + right.Least, left.Most + right.Most),
                BinaryOperatorKind.Multiply when left.Least >= 0 && right.Least >= 0 =>
                    new Bounds(rises, left.Least * right.Least, Product(left.Most, right.Most)),
                BinaryOperatorKind.Subtract when !right.Rises && right.Least == right.Most && left.Least >= right.Most =>
                    new Bounds(rises, left.Least - right.Most, left.Most - right.Least),
                _ => null,
            };
            if (result is { } bounded && bounded.Fits(binary.Type))
            {
                return bounded;
            }

            return rises ? null : Bounds.Unknown;
        }

        // Null when the product is beyond what decimal holds; it is then beyond every integer type too.
        private static decimal? Product(decimal? left, decimal? right) =>
            left is { } a && right is { } b && (b == 0 || Math.Abs(a) <= decimal.MaxValue / Math.Abs(b)) ? a * b : null;

        private Bounds? Chosen(ISwitchExpressionOperation choice, Dictionary<ISymbol, Bounds> values)
        {
            if (Value(choice.Value, values) is not { Rises: false })
            {
                return null;
            }

            Bounds? joined = null;
            foreach (ISwitchExpressionArmOperation arm in choice.Arms)
            {
                if ((arm.Guard is { } guard && Value(guard, values) is not { Rises: false })
                    || Value(arm.Value, values) is not { } taken)
                {
                    return null;
                }

                joined = joined is { } sofar ? sofar.Join(taken) : taken;
            }

            return joined;
        }

        private Bounds? Returned(IInvocationOperation call, Dictionary<ISymbol, Bounds> values)
        {
            IMethodSymbol method = call.TargetMethod.OriginalDefinition;
            var arguments = new Bounds[method.Parameters.Length];
            var passedOn = true;
            foreach (IArgumentOperation argument in call.Arguments)
            {
                if (argument.Parameter is not { RefKind: RefKind.None } parameter || Value(argument.Value, values) is not { } value)
                {
                    return null;
                }

                arguments[parameter.Ordinal] = value;
                passedOn &= !value.Rises || FactContext.Unwrap(argument.Value) is IParameterReferenceOperation;
            }

            if (!_inProgress.TryGetValue(method, out HashSet<int>? entered))
            {
                return Call(method, arguments);
            }

            // Inside the cycle: the same arguments rise, unchanged.
            if (!passedOn || !entered.SetEquals(Rising(arguments)))
            {
                return null;
            }

            return entered.Count == 0 ? Bounds.Unknown : new Bounds(true, 0, 0);
        }

        private static IBlockOperation? BlockOf(IOperation root) =>
            root switch
            {
                IMethodBodyOperation method => method.BlockBody ?? method.ExpressionBody,
                IBlockOperation block => block,
                _ => null,
            };

        // The least and the most an integer can be, where known, and whether it grows with the rising argument.
        private readonly record struct Bounds(bool Rises, decimal? Least, decimal? Most)
        {
            public static Bounds Unknown => new(false, null, null);

            public Bounds Join(Bounds other) =>
                new(
                    Rises || other.Rises,
                    Least is { } a && other.Least is { } b ? Math.Min(a, b) : null,
                    Most is { } c && other.Most is { } d ? Math.Max(c, d) : null);

            public bool Fits(ITypeSymbol? type) =>
                FactTypes.TryGetRange(type, out Interval range)
                && Least is { } least && Most is { } most
                && range.Lo is { } low && range.Hi is { } high
                && least >= low && most <= high;
        }
    }
}
