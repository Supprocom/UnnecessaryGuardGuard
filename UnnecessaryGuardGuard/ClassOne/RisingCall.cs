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
    /// returns for the others. A recursive call is taken to rise when every return of the cycle does. Its result may only be passed
    /// on or added to, and the most a cycle returns, over as many frames as a stack can hold, must stay within the narrowest type it
    /// goes through: a wrapped result would fall.
    /// </summary>
    internal sealed class RisingCall
    {
        // A thread's stack size is an int (the maxStackSize of System.Threading.Thread), and a frame holds at least its return
        // address, four bytes where addresses are shortest. A call whose result is added to is no tail call, so it keeps its frame.
        // UGG override: UGG7001
        // Why: the source of the 4 is the size in bytes of the shortest return address, on 32-bit targets; it is a fact of the machine, not a setting, and no .NET symbol names it.
        private const int MostFrames = int.MaxValue / 4;

        private readonly CompilationFacts _compilation;
        private decimal _narrowest = decimal.MaxValue;
        private readonly Dictionary<IMethodSymbol, HashSet<int>> _inProgress = new(SymbolEqualityComparer.Default);

        private RisingCall(CompilationFacts compilation) => _compilation = compilation;

        /// <summary>True when the method never returns less for a larger value of the parameter between the two bounds.</summary>
        public static bool Holds(CompilationFacts compilation, IMethodSymbol method, IParameterSymbol rising, long least, long most)
        {
            var arguments = method.OriginalDefinition.Parameters
                .Select(parameter => parameter.Ordinal == rising.Ordinal ? new Bounds(true, least, most) : Bounds.Unknown)
                .ToArray();
            var reading = new RisingCall(compilation);
            return reading.Call(method.OriginalDefinition, arguments) is { } result && reading.StaysWithinItsTypes(result);
        }

        // True when no frame count a stack allows takes a recursive result out of a type it goes through.
        private bool StaysWithinItsTypes(Bounds result) =>
            result.Added is not { } added
            || (result.Most is { } most && added <= (_narrowest - most) / MostFrames);

        // Notes a type a recursive result goes through; false for one whose largest value is not known.
        private bool GoesThrough(ITypeSymbol? type)
        {
            if (!FactTypes.TryGetRange(type, out Interval range) || range.Hi is not { } largest)
            {
                return false;
            }

            _narrowest = Math.Min(_narrowest, largest);
            return true;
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
                return Body(block, values) is { } result && (rising.Count == 0 || result.Least >= 0)
                    && (result.Added is null || GoesThrough(method.ReturnType))
                    ? result
                    : null;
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

        // Apart from Value, so the closure is only allocated when the stack is low.
        private Bounds? ValueOnFreshStack(IOperation operation, Dictionary<ISymbol, Bounds> values) =>
            DeepStack.RunOnSufficientStack(() => Value(operation, values));

        private Bounds? Value(IOperation operation, Dictionary<ISymbol, Bounds> values)
        {
            if (!DeepStack.HasSufficientExecutionStack())
            {
                return ValueOnFreshStack(operation, values);
            }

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

            // A recursive result is only ever widened.
            if (operand.Added is not null)
            {
                return FactTypes.TryGetRange(conversion.Type, out Interval into) && FactTypes.TryGetRange(conversion.Operand.Type, out Interval from)
                    && into.Lo <= from.Lo && into.Hi >= from.Hi
                    ? operand
                    : null;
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
            if (left.Added is not null || right.Added is not null)
            {
                return AddedTo(binary, left, right);
            }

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

        // One recursive result and a term that is not negative and has a largest value; nothing else is done with a recursive result.
        private Bounds? AddedTo(IBinaryOperation binary, Bounds left, Bounds right)
        {
            (Bounds recursive, Bounds term) = left.Added is not null ? (left, right) : (right, left);
            if (binary.OperatorKind != BinaryOperatorKind.Add || term.Added is not null || term.Least is not >= 0 || term.Most is not { } most
                || !GoesThrough(binary.Type))
            {
                return null;
            }

            var sum = new Bounds(left.Rises || right.Rises, recursive.Least + term.Least, recursive.Most + most, recursive.Added + most);
            return sum.Fits(binary.Type) ? sum : null;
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
                if (argument.Parameter is not { RefKind: RefKind.None } parameter || Value(argument.Value, values) is not { Added: null } value)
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

            return entered.Count == 0 ? Bounds.Unknown : new Bounds(true, 0, 0, 0);
        }

        private static IBlockOperation? BlockOf(IOperation root) =>
            root switch
            {
                IMethodBodyOperation method => method.BlockBody ?? method.ExpressionBody,
                IBlockOperation block => block,
                _ => null,
            };

        // The least and the most an integer can be, where known, and whether it grows with the rising argument. Added is null for
        // a value with no recursive result in it; else the most one trip round the cycle adds to that result.
        private readonly record struct Bounds(bool Rises, decimal? Least, decimal? Most, decimal? Added = null)
        {
            public static Bounds Unknown => new(false, null, null);

            public Bounds Join(Bounds other) =>
                new(
                    Rises || other.Rises,
                    Least is { } a && other.Least is { } b ? Math.Min(a, b) : null,
                    Most is { } c && other.Most is { } d ? Math.Max(c, d) : null,
                    Added is { } e && other.Added is { } f ? Math.Max(e, f) : Added ?? other.Added);

            public bool Fits(ITypeSymbol? type) =>
                FactTypes.TryGetRange(type, out Interval range)
                && Least is { } least && Most is { } most
                && range.Lo is { } low && range.Hi is { } high
                && least >= low && most <= high;
        }
    }
}
