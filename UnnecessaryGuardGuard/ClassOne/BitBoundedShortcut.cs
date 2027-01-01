using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// A shortcut for small doubles, taken on the high word of the magnitude: <c>if (high &lt;= k) return c;</c>. The test bounds the
    /// magnitude of the double, and when the code below, run over every double within that bound, can only give <c>c</c>, the
    /// shortcut changes nothing. The code is run on ranges rounded to nearest, as the machine rounds: rounding to nearest never
    /// reverses an order, so the ends of the operands give the ends of the result.
    /// </summary>
    internal static class BitBoundedShortcut
    {
        private const int WordBits = sizeof(int) * Limits.LimitsCollector.BitsPerByte;

        /// <summary>True when the statements below the guard give the constant the guard returns, for every double its test lets in.</summary>
        public static bool Holds(MethodFacts facts, GuardScope scope, IConditionalOperation guard)
        {
            if (scope.Site.FiresWhenConditionFalse
                || scope.List is not { } list
                || facts.Context.CompilationFacts is not { } compilation
                || FactContext.Unwrap(guard.Condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.LessThan, OperatorMethod: null } test
                || Integer(test.RightOperand) is not { } limit
                || limit < 0 || limit > int.MaxValue
                || ReturnedDouble(guard.WhenTrue) is not { } shortcut || double.IsNaN(shortcut))
            {
                return false;
            }

            // The largest magnitude with a high word the test lets in: every low bit set. The high word of an infinity or a NaN
            // gives no finite bound. For "<" the limit itself is one word too many, which only widens the range.
            double bound = BitConverter.Int64BitsToDouble((limit << WordBits) | uint.MaxValue);
            if (double.IsNaN(bound) || double.IsInfinity(bound)
                || BoundedDouble(test.LeftOperand, compilation) is not { } bounded)
            {
                return false;
            }

            var values = new Dictionary<ISymbol, Ends>(SymbolEqualityComparer.Default) { [bounded] = new Ends(-bound, bound) };
            IOperation[] below = list.Operations.SkipWhile(operation => operation != scope.Statement).Where(operation => operation != scope.Statement).ToArray();

            // Both ends are the returned value bit for bit; a zero is never taken, as ranges do not keep its sign.
            return shortcut != 0
                && Run(compilation, below, values, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)) is { } result
                && BitConverter.DoubleToInt64Bits(result.Least) == BitConverter.DoubleToInt64Bits(shortcut)
                && BitConverter.DoubleToInt64Bits(result.Most) == BitConverter.DoubleToInt64Bits(shortcut);
        }

        // The double, never written, whose magnitude's high word the value is: "High(x) & int.MaxValue", through locals that are
        // never written again and methods that only return.
        private static ISymbol? BoundedDouble(IOperation value, CompilationFacts compilation) =>
            Definition(value) is IBinaryOperation { OperatorKind: BinaryOperatorKind.And, OperatorMethod: null } masked
            && Integer(masked.RightOperand) == int.MaxValue
            && HighWordOf(Definition(masked.LeftOperand), compilation, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)) is { } source
            && !IsWritten(source)
                ? VariableOf(source)
                : null;

        // The operand x of "(int)(BitConverter.DoubleToInt64Bits(x) >> width of int)", as the reference in the caller.
        private static IOperation? HighWordOf(IOperation read, CompilationFacts compilation, HashSet<IMethodSymbol> inProgress)
        {
            if (read is IInvocationOperation { Instance: null } call && BodyOf(compilation, call.TargetMethod.OriginalDefinition) is { } body)
            {
                return Forwarded(body, compilation, call.TargetMethod.OriginalDefinition, inProgress) is { } parameter
                    ? call.Arguments.Where(argument => argument.Parameter?.Ordinal == parameter.Ordinal)
                        .Select(argument => FactContext.Unwrap(argument.Value))
                        .FirstOrDefault()
                    : null;
            }

            // UGG override: UGG7001
            // Why: the 1 is the .NET signature: BitConverter.DoubleToInt64Bits takes one double.
            return read is IConversionOperation { OperatorMethod: null, IsChecked: false, Type.SpecialType: SpecialType.System_Int32 } narrowed
                && FactContext.Unwrap(narrowed.Operand) is IBinaryOperation { OperatorKind: BinaryOperatorKind.RightShift } shifted
                && Integer(shifted.RightOperand) == WordBits
                && FactContext.Unwrap(shifted.LeftOperand) is IInvocationOperation { Arguments: [var bits], TargetMethod: { Name: nameof(BitConverter.DoubleToInt64Bits) } method }
                && WellKnown.IsLibraryType(method.ContainingType, "System.BitConverter")
                    ? FactContext.Unwrap(bits.Value)
                    : null;
        }

        // The parameter, never written, whose high word every return of the method hands back; null when there is none, or more
        // than one. What else the method does before it returns does not change the value.
        private static IParameterSymbol? Forwarded(IBlockOperation body, CompilationFacts compilation, IMethodSymbol method, HashSet<IMethodSymbol> inProgress)
        {
            if (!inProgress.Add(method))
            {
                return null;
            }

            var sources = new List<IOperation?>();
            foreach (IReturnOperation found in body.Descendants().OfType<IReturnOperation>())
            {
                if (found.ReturnedValue is { } returned && !InNestedFunction(found))
                {
                    sources.Add(HighWordOf(FactContext.Unwrap(returned), compilation, inProgress));
                }
            }
            inProgress.Remove(method);
            var parameters = sources
                .Select(static source => source is IParameterReferenceOperation reference && !IsWritten(reference) ? reference.Parameter : null)
                .Distinct<IParameterSymbol?>(SymbolEqualityComparer.Default)
                .ToList();
            return parameters.Count > 0 && parameters.All(parameter => SymbolEqualityComparer.Default.Equals(parameter, parameters.First()))
                ? parameters.First()
                : null;
        }

        private static bool InNestedFunction(IOperation operation)
        {
            for (IOperation? current = operation.Parent; current is not null; current = current.Parent)
            {
                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return true;
                }
            }

            return false;
        }

        // What a local that is only given its initial value holds; the value itself otherwise.
        private static IOperation Definition(IOperation value)
        {
            IOperation current = FactContext.Unwrap(value);
            if (current is ILocalReferenceOperation { Local.RefKind: RefKind.None } local
                && !IsWritten(local)
                && TopOf(local).DescendantsAndSelf().OfType<IVariableDeclaratorOperation>()
                    .FirstOrDefault(declarator => SymbolEqualityComparer.Default.Equals(declarator.Symbol, local.Local))
                    ?.GetVariableInitializer()?.Value is { } initial)
            {
                return FactContext.Unwrap(initial);
            }

            return current;
        }

        private static IOperation TopOf(IOperation operation)
        {
            IOperation top = operation;
            while (top.Parent is { } parent)
            {
                top = parent;
            }

            return top;
        }

        // True when the member assigns the variable, steps it, or hands out a reference to it; and for what is not a variable.
        private static bool IsWritten(IOperation reference) =>
            VariableOf(reference) is not { } variable
            || TopOf(reference).DescendantsAndSelf().Any(node => SymbolEqualityComparer.Default.Equals(VariableOf(node), variable) && IsWriteOrAlias(node));

        private static bool IsWriteOrAlias(IOperation node) =>
            node.Parent switch
            {
                IAssignmentOperation assignment => assignment.Target == node,
                IIncrementOrDecrementOperation => true,
                IArgumentOperation argument => argument.Parameter is not { RefKind: RefKind.None },
                _ => node.Syntax.Parent is RefExpressionSyntax
                    || node.Syntax.Parent is PrefixUnaryExpressionSyntax prefix && prefix.IsKind(SyntaxKind.AddressOfExpression)
                    || node.Parent is ITupleOperation && WriteTargets.IsTarget(node),
            };

        private static ISymbol? VariableOf(IOperation operation) =>
            operation switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                _ => null,
            };

        // Declarations and then a return, over ranges; null for anything else, and for an end that is not a finite number.
        private static Ends? Run(CompilationFacts compilation, IEnumerable<IOperation> statements, Dictionary<ISymbol, Ends> values, HashSet<IMethodSymbol> inProgress)
        {
            foreach (IOperation statement in statements)
            {
                switch (statement)
                {
                    case IVariableDeclarationGroupOperation group:
                        foreach (IVariableDeclaratorOperation declarator in group.Declarations.SelectMany(static declaration => declaration.Declarators))
                        {
                            if (declarator.Symbol.RefKind != RefKind.None
                                || declarator.GetVariableInitializer()?.Value is not { } initial
                                || Value(compilation, initial, values, inProgress) is not { } known)
                            {
                                return null;
                            }

                            values[declarator.Symbol] = known;
                        }

                        break;
                    case IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } returned }:
                        return Value(compilation, returned, values, inProgress);
                    default:
                        return null;
                }
            }

            return null;
        }

        // Apart from Value, so the closure is only allocated when the stack is low.
        private static Ends? ValueOnFreshStack(CompilationFacts compilation, IOperation operation, Dictionary<ISymbol, Ends> values, HashSet<IMethodSymbol> inProgress) =>
            DeepStack.RunOnSufficientStack(() => Value(compilation, operation, values, inProgress));

        private static Ends? Value(CompilationFacts compilation, IOperation operation, Dictionary<ISymbol, Ends> values, HashSet<IMethodSymbol> inProgress)
        {
            if (!DeepStack.HasSufficientExecutionStack())
            {
                return ValueOnFreshStack(compilation, operation, values, inProgress);
            }

            if (operation.Type?.SpecialType != SpecialType.System_Double)
            {
                return null;
            }

            if (operation.ConstantValue is { HasValue: true, Value: double number })
            {
                return Ends.Of(number, number);
            }

            switch (operation)
            {
                case ILocalReferenceOperation or IParameterReferenceOperation:
                    return VariableOf(operation) is { } variable && values.TryGetValue(variable, out Ends stored) ? stored : null;
                case IBinaryOperation { OperatorMethod: null } binary:
                    return Value(compilation, binary.LeftOperand, values, inProgress) is { } left
                        && Value(compilation, binary.RightOperand, values, inProgress) is { } right
                        ? Combined(binary.OperatorKind, left, right)
                        : null;
                case IInvocationOperation { Instance: null } call:
                    return Returned(compilation, call, values, inProgress);
                default:
                    return null;
            }
        }

        private static Ends? Combined(BinaryOperatorKind kind, Ends a, Ends b) =>
            kind switch
            {
                BinaryOperatorKind.Add => Ends.Of(a.Least + b.Least, a.Most + b.Most),
                BinaryOperatorKind.Subtract => Ends.Of(a.Least - b.Most, a.Most - b.Least),
                BinaryOperatorKind.Multiply => Ends.Over(a.Least * b.Least, a.Least * b.Most, a.Most * b.Least, a.Most * b.Most),
                BinaryOperatorKind.Divide when b.Least > 0 || b.Most < 0 =>
                    Ends.Over(a.Least / b.Least, a.Least / b.Most, a.Most / b.Least, a.Most / b.Most),
                _ => null,
            };

        private static Ends? Returned(CompilationFacts compilation, IInvocationOperation call, Dictionary<ISymbol, Ends> values, HashSet<IMethodSymbol> inProgress)
        {
            IMethodSymbol method = call.TargetMethod.OriginalDefinition;
            if (BodyOf(compilation, method) is not { } block || !inProgress.Add(method))
            {
                return null;
            }

            try
            {
                var passed = new Dictionary<ISymbol, Ends>(SymbolEqualityComparer.Default);
                foreach (IArgumentOperation argument in call.Arguments)
                {
                    if (argument.Parameter is not { RefKind: RefKind.None } parameter
                        || Value(compilation, argument.Value, values, inProgress) is not { } value)
                    {
                        return null;
                    }

                    passed[method.Parameters[parameter.Ordinal]] = value;
                }

                return Run(compilation, block.Operations, passed, inProgress);
            }
            finally
            {
                inProgress.Remove(method);
            }
        }

        private static IBlockOperation? BodyOf(CompilationFacts compilation, IMethodSymbol method)
        {
            if (!method.IsStatic || method.IsVirtual || method.IsAbstract
                || compilation.BodyRootOf(method) is not { } root
                || compilation.RemovedConditionsIn(root) is not null)
            {
                return null;
            }

            return root switch
            {
                IMethodBodyOperation body => body.BlockBody ?? body.ExpressionBody,
                IBlockOperation block => block,
                _ => null,
            };
        }

        private static long? Integer(IOperation operation) =>
            operation.ConstantValue is { HasValue: true, Value: var value } ? ConstantReads.IntegerOfConstant(value) : null;

        private static double? ReturnedDouble(IOperation arm)
        {
            // UGG override: UGG7001
            // Why: the 1 is the shape asked for: an arm that is nothing but its return, bare or braced; with a second statement it is no longer just a constant.
            IOperation? only = arm is IBlockOperation block ? block.Operations is [var single] ? single : null : arm;
            return only is IReturnOperation { Kind: OperationKind.Return, ReturnedValue.ConstantValue: { HasValue: true, Value: double value } } ? value : null;
        }

        // The least and the most a double can be: finite, never NaN.
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Auto)]
        private readonly record struct Ends(double Least, double Most)
        {
            public static Ends? Of(double least, double most) =>
                double.IsNaN(least) || double.IsNaN(most) || double.IsInfinity(least) || double.IsInfinity(most)
                    ? null
                    : new Ends(least, most);

            public static Ends? Over(double first, double second, double third, double fourth) =>
                Of(Math.Min(Math.Min(first, second), Math.Min(third, fourth)), Math.Max(Math.Max(first, second), Math.Max(third, fourth)));
        }
    }
}
