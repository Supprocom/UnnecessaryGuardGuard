using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Which of the analysed code's values reach a time limit. A TimeSpan is a chosen time limit only where it can reach something that waits:
    /// a parameter or property of .NET or a package that is not a time value, or a comparison with measured time. Each member adds its own
    /// copies of values while it is collected; the whole compilation is resolved once, at its end.
    /// </summary>
    internal static class TimeLimitFlow
    {
        // .NET's time values: their members compute with a TimeSpan (an offset, an amount) and never wait.
        private static readonly string[] TimeValueTypes =
        {
            "System.DateTime", "System.DateTimeOffset", "System.DateOnly", "System.TimeOnly", "System.TimeSpan",
            "System.TimeZoneInfo", "System.TimeZoneInfo+AdjustmentRule", "System.TimeZoneInfo+TransitionTime",
        };

        /// <summary>The parameter or property a value is handed to directly, or null.</summary>
        public static ISymbol? TargetOf(IOperation value)
        {
            var current = value;
            while (current.Parent is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            return current.Parent switch
            {
                IArgumentOperation argument => argument.Parameter,
                ISimpleAssignmentOperation assignment when ValidityTests.StripConversions(assignment.Target) is IPropertyReferenceOperation target => target.Property,
                _ => null,
            };
        }

        /// <summary>False where the declared type is not TimeSpan (a type parameter) or the member belongs to a .NET time value.</summary>
        public static bool CanBeTimeLimit(ISymbol target, Compilation compilation)
        {
            var type = target.OriginalDefinition switch
            {
                IParameterSymbol parameter => parameter.Type,
                IPropertySymbol property => property.Type,
                _ => null,
            };
            if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, TypeArguments: [var underlying] })
            {
                type = underlying;
            }

            return type is not null
                && WellKnown.IsLibraryType(type, "System.TimeSpan")
                && (IsOwn(target, compilation) || !WellKnown.IsLibraryType(target.ContainingType, TimeValueTypes));
        }

        public static bool IsOwn(ISymbol symbol, Compilation compilation) =>
            SymbolEqualityComparer.Default.Equals(symbol.ContainingAssembly, compilation.Assembly);

        /// <summary>A value handed to a time position of .NET or a package (or a native function): what it is read from is a time limit.</summary>
        public static void RecordLimit(IOperation value, Compilation compilation, LimitsStore store)
        {
            var target = TargetOf(value);
            if (target is IParameterSymbol parameter && DotNetMeaning.DefinesParameterLiteral(parameter, default(int), compilation))
            {
                return;
            }

            foreach (var source in SourcesOf(value, compilation))
            {
                store.TimeLimitSources.Add(source);
            }
        }

        /// <summary>The copies one operation makes into the analysed code's parameters, fields, properties, locals and results.</summary>
        public static void Record(IOperation operation, ISymbol owner, Compilation compilation, LimitsStore store)
        {
            switch (operation)
            {
                case IArgumentOperation { Parameter: { } parameter } argument when IsOwn(parameter, compilation):
                    Copy(argument.Value, parameter, compilation, store);
                    break;
                case ISimpleAssignmentOperation assignment:
                    Copy(assignment.Value, StorageOf(assignment.Target, compilation), compilation, store);
                    break;
                case ICoalesceAssignmentOperation assignment:
                    Copy(assignment.Value, StorageOf(assignment.Target, compilation), compilation, store);
                    break;
                case IVariableDeclaratorOperation { Initializer.Value: { } initial } declarator:
                    Copy(initial, declarator.Symbol, compilation, store);
                    break;
                case IIsPatternOperation isPattern:
                    foreach (var local in isPattern.Pattern.DescendantsAndSelf().Select(DeclaredBy).OfType<ILocalSymbol>())
                    {
                        Copy(isPattern.Value, local, compilation, store);
                    }

                    break;
                case IFieldInitializerOperation initializer:
                    foreach (var field in initializer.InitializedFields)
                    {
                        Copy(initializer.Value, field, compilation, store);
                    }

                    break;
                case IPropertyInitializerOperation initializer:
                    foreach (var property in initializer.InitializedProperties)
                    {
                        Copy(initializer.Value, property, compilation, store);
                    }

                    break;
                case IReturnOperation { ReturnedValue: { } returned }:
                    Copy(returned, ReturnTargetOf(operation, owner), compilation, store);
                    break;
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual } comparison:
                    var left = SourcesOf(comparison.LeftOperand, compilation).ToList();
                    var right = SourcesOf(comparison.RightOperand, compilation).ToList();
                    if (left.Count > 0 && right.Count > 0)
                    {
                        store.TimeComparisons.Add((left, right));
                    }

                    break;
                default:
                    break;
            }
        }

        private static ISymbol? DeclaredBy(IOperation pattern) =>
            pattern switch
            {
                IDeclarationPatternOperation declaration => declaration.DeclaredSymbol,
                IRecursivePatternOperation recursive => recursive.DeclaredSymbol,
                _ => null,
            };

        private static ISymbol? StorageOf(IOperation target, Compilation compilation)
        {
            ISymbol? symbol = ValidityTests.StripConversions(target) switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                IFieldReferenceOperation field => field.Field,
                IPropertyReferenceOperation { Property.IsIndexer: false } property => property.Property,
                _ => null,
            };
            return symbol is not null && IsOwn(symbol, compilation) ? symbol : null;
        }

        private static ISymbol? ReturnTargetOf(IOperation operation, ISymbol owner)
        {
            for (var current = operation.Parent; current is not null; current = current.Parent)
            {
                switch (current)
                {
                    case ILocalFunctionOperation local:
                        return local.Symbol;
                    case IAnonymousFunctionOperation:
                        return null;
                    default:
                        break;
                }
            }

            return owner is IMethodSymbol { AssociatedSymbol: IPropertySymbol property } ? property : owner;
        }

        private static void Copy(IOperation value, ISymbol? target, Compilation compilation, LimitsStore store)
        {
            if (target is null)
            {
                return;
            }

            foreach (var source in SourcesOf(value, compilation))
            {
                store.TimeCopies.Add((source, target.OriginalDefinition));
            }
        }

        // The measured time of this moment or since a start: one node of its own, so that what is compared with it is a limit.
        private static ISymbol Clock(Compilation compilation) => compilation.Assembly.GlobalNamespace;

        // What a value is read from: through conversions, either arm, arithmetic, and the .NET members that only change a time's unit or size.
        private static IEnumerable<ISymbol> SourcesOf(IOperation? value, Compilation compilation)
        {
            switch (ValidityTests.StripConversions(value))
            {
                case IParameterReferenceOperation parameter:
                    return new ISymbol[] { parameter.Parameter.OriginalDefinition };
                case ILocalReferenceOperation local:
                    return new ISymbol[] { local.Local };
                case IFieldReferenceOperation field when IsOwn(field.Field, compilation):
                    return new ISymbol[] { field.Field.OriginalDefinition };
                case IPropertyReferenceOperation { Property: var property } reference:
                    if (IsOwn(property, compilation))
                    {
                        return property.IsIndexer ? Enumerable.Empty<ISymbol>() : new ISymbol[] { property.OriginalDefinition };
                    }

                    if ((property.Name is "Now" or "UtcNow" && WellKnown.IsLibraryType(property.ContainingType, "System.DateTime", "System.DateTimeOffset"))
                        || (property.Name.StartsWith("Elapsed", StringComparison.Ordinal) && WellKnown.IsLibraryType(property.ContainingType, "System.Diagnostics.Stopwatch")))
                    {
                        return new[] { Clock(compilation) };
                    }

                    return IsTimeOrNullable(property.ContainingType) ? SourcesOf(reference.Instance, compilation) : Enumerable.Empty<ISymbol>();
                case IInvocationOperation invocation:
                    var method = invocation.TargetMethod;
                    if (IsOwn(method, compilation))
                    {
                        return new ISymbol[] { method.OriginalDefinition };
                    }

                    if (string.Equals(method.Name, "GetElapsedTime", StringComparison.Ordinal) && WellKnown.IsLibraryType(method.ContainingType, "System.Diagnostics.Stopwatch"))
                    {
                        return new[] { Clock(compilation) };
                    }

                    return IsTimeOrNullable(method.ContainingType) || WellKnown.IsLibraryType(method.ContainingType, "System.Math")
                        ? invocation.Arguments.Select(argument => argument.Value).Append(invocation.Instance).SelectMany(part => SourcesOf(part, compilation))
                        : Enumerable.Empty<ISymbol>();
                case IObjectCreationOperation creation when IsTimeOrNullable(creation.Type):
                    return creation.Arguments.SelectMany(argument => SourcesOf(argument.Value, compilation));
                case IBinaryOperation binary:
                    return SourcesOf(binary.LeftOperand, compilation).Concat(SourcesOf(binary.RightOperand, compilation));
                case IConditionalOperation conditional:
                    return SourcesOf(conditional.WhenTrue, compilation).Concat(SourcesOf(conditional.WhenFalse, compilation));
                case ICoalesceOperation coalesce:
                    return SourcesOf(coalesce.Value, compilation).Concat(SourcesOf(coalesce.WhenNull, compilation));
                case ISwitchExpressionOperation choice:
                    return choice.Arms.SelectMany(arm => SourcesOf(arm.Value, compilation));
                case IAwaitOperation awaited:
                    return SourcesOf(awaited.Operation, compilation);
                default:
                    return Enumerable.Empty<ISymbol>();
            }
        }

        private static bool IsTimeOrNullable(ITypeSymbol? type) =>
            type is { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T }
            || WellKnown.IsLibraryType(type, "System.TimeSpan", "System.DateTime", "System.DateTimeOffset");

        /// <summary>Every symbol of the compilation whose value reaches a time limit.</summary>
        public static HashSet<ISymbol> Resolve(LimitsStore store, Compilation compilation)
        {
            var copies = store.TimeCopies.ToList();
            var measured = Closure(new[] { Clock(compilation) }, copies.ToLookup(copy => copy.Source, copy => copy.Target, SymbolEqualityComparer.Default), _ => Enumerable.Empty<ISymbol>());
            var limits = store.TimeLimitSources.ToList();
            foreach (var (left, right) in store.TimeComparisons)
            {
                if (left.Any(measured.Contains))
                {
                    limits.AddRange(right);
                }

                if (right.Any(measured.Contains))
                {
                    limits.AddRange(left);
                }
            }

            return Closure(limits, copies.ToLookup(copy => copy.Target, copy => copy.Source, SymbolEqualityComparer.Default), AlsoHolding);
        }

        /// <summary>True when a value handed to <paramref name="target"/> can reach a time limit.</summary>
        public static bool Reaches(HashSet<ISymbol> limits, ISymbol target)
        {
            var definition = target.OriginalDefinition;
            return limits.Contains(definition)
                || (definition is IPropertySymbol property
                    && ((property.SetMethod is { Parameters: [.., var written] } && limits.Contains(written))
                        || BasesOf(property).Any(limits.Contains)));
        }

        private static HashSet<ISymbol> Closure(IEnumerable<ISymbol> start, ILookup<ISymbol, ISymbol> edges, Func<ISymbol, IEnumerable<ISymbol>> also)
        {
            var found = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            var pending = new Stack<ISymbol>(start);
            while (pending.Count > 0)
            {
                var symbol = pending.Pop();
                if (found.Add(symbol))
                {
                    foreach (var next in edges[symbol].Concat(also(symbol)))
                    {
                        pending.Push(next);
                    }
                }
            }

            return found;
        }

        // Members a value reaches this symbol through without a written copy: the base or interface member it overrides or implements, and
        // the record parameter that declares a property.
        private static IEnumerable<ISymbol> AlsoHolding(ISymbol symbol)
        {
            switch (symbol)
            {
                case IParameterSymbol { ContainingSymbol: IMethodSymbol method } parameter:
                    return BasesOf(method).OfType<IMethodSymbol>().Select(based => (ISymbol)based.Parameters[parameter.Ordinal].OriginalDefinition);
                case IPropertySymbol property:
                    var declaration = property.DeclaringSyntaxReferences.FirstOrDefault();
                    var declaring = property.ContainingType.InstanceConstructors
                        .SelectMany(constructor => constructor.Parameters)
                        .Where(candidate => candidate.DeclaringSyntaxReferences.Any(reference => reference.Span == declaration?.Span && reference.SyntaxTree == declaration.SyntaxTree));
                    return BasesOf(property).Concat(declaring);
                default:
                    return Enumerable.Empty<ISymbol>();
            }
        }

        private static IEnumerable<ISymbol> BasesOf(ISymbol member)
        {
            ISymbol? overridden = member switch
            {
                IMethodSymbol method => method.OverriddenMethod,
                IPropertySymbol property => property.OverriddenProperty,
                _ => null,
            };
            var implemented = member.ContainingType.AllInterfaces
                .SelectMany(contract => contract.GetMembers())
                .Where(candidate => candidate.Kind == member.Kind
                    && SymbolEqualityComparer.Default.Equals(member.ContainingType.FindImplementationForInterfaceMember(candidate), member));
            return (overridden is null ? implemented : implemented.Append(overridden)).Select(found => found.OriginalDefinition);
        }
    }
}
