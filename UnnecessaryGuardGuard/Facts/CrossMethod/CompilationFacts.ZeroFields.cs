using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        private readonly ConcurrentDictionary<IFieldSymbol, Tracked<ImmutableArray<IFieldSymbol>>> _zeroWhenZero = new(SymbolEqualityComparer.Default);

        /// <summary>What the field's declaration alone must show before anything else is read: an integer field of a readonly struct.</summary>
        internal static bool MayHaveZeroPartner(IFieldSymbol field) =>
            !field.IsStatic
            && field.IsReadOnly
            && IsInteger(field.Type)
            && field.ContainingType is { TypeKind: TypeKind.Struct, IsReadOnly: true }
            && !field.DeclaringSyntaxReferences.IsEmpty;

        /// <summary>
        /// The integer fields that are 0 whenever <paramref name="field"/> is 0, in every value of the readonly struct: each constructor only
        /// copies its parameters into fields, and every call of it passes a pair that keeps this. <c>default</c> holds 0 in both.
        /// </summary>
        public ImmutableArray<IFieldSymbol> ZeroWhenZero(IFieldSymbol field)
        {
            Tracked<ImmutableArray<IFieldSymbol>> tracked = _zeroWhenZero.GetOrAdd(field.OriginalDefinition, TrackZeroWhenZero);
            Footprint.Current?.Add(tracked.Reads);
            return tracked.Value;
        }

        private Tracked<ImmutableArray<IFieldSymbol>> TrackZeroWhenZero(IFieldSymbol field)
        {
            using Footprint.Recording recording = Footprint.Record(out Footprint reads);
            return new Tracked<ImmutableArray<IFieldSymbol>>(ComputeZeroWhenZero(field), reads);
        }

        private ImmutableArray<IFieldSymbol> ComputeZeroWhenZero(IFieldSymbol field) =>
            IsFilledOnlyByConstructors(field)
                ? field.ContainingType.GetMembers()
                    .OfType<IFieldSymbol>()
                    .Where(other => !SymbolEqualityComparer.Default.Equals(other, field)
                        && MayHaveZeroPartner(other)
                        && IsFilledOnlyByConstructors(other)
                        && field.ContainingType.InstanceConstructors
                            .Where(static constructor => !constructor.IsImplicitlyDeclared)
                            .All(constructor => KeepsZeroZero(constructor, field, other)))
                    .ToImmutableArray()
                : ImmutableArray<IFieldSymbol>.Empty;

        // No reflection, serialization, unsafe or interop route reaches the field, and nothing outside the compilation can fill the struct.
        private bool IsFilledOnlyByConstructors(IFieldSymbol field) =>
            !IsOpenToOutside(field)
            && !Routes.Uninvited.ContainsKey(field.ContainingType.OriginalDefinition)
            && Routes.EdgesOf(field).Count == 0
            && !HasUnresolvedRouteTo(field)
            && field.ContainingType.DeclaringSyntaxReferences.All(static reference => reference.GetSyntax() is StructDeclarationSyntax declaration
                && !declaration.Members
                    .OfType<FieldDeclarationSyntax>()
                    .Any(static member => member.Declaration.Variables.Any(static variable => variable.Initializer is not null)));

        private bool KeepsZeroZero(IMethodSymbol constructor, IFieldSymbol field, IFieldSymbol other) =>
            HasNoUnknownCallers(constructor)
            && ParameterCopiedInto(constructor, field) is { } first
            && ParameterCopiedInto(constructor, other) is { } second
            && Index.SitesOf(constructor).All(site =>
                site.FunctionRoot is { } root
                && FindParameterArgument(site, first) is { } one
                && FindParameterArgument(site, second) is { } two
                && ZeroImpliesZero(root, one.Value, two.Value));

        // The parameter the constructor copies into the field, in a body that does nothing but copy parameters into fields, each once.
        private IParameterSymbol? ParameterCopiedInto(IMethodSymbol constructor, IFieldSymbol field)
        {
            if (constructor.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is not ConstructorDeclarationSyntax { Initializer: null, Body: { } body } declaration)
            {
                return null;
            }

            SemanticModel model = _bodies.ModelOf(declaration.SyntaxTree);
            Footprint.Current?.Read(declaration.SyntaxTree, declaration.Span, removed: null);
            IParameterSymbol? copied = null;
            var written = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (StatementSyntax statement in body.Statements)
            {
                if (statement is not ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax assignment }
                    || model.GetOperation(assignment) is not ISimpleAssignmentOperation
                    {
                        Target: IFieldReferenceOperation { Instance: IInstanceReferenceOperation, Field: var target },
                        Value: IParameterReferenceOperation { Parameter: var parameter },
                    }
                    || !written.Add(target))
                {
                    return null;
                }

                if (SymbolEqualityComparer.Default.Equals(target, field))
                {
                    copied = parameter;
                }
            }

            return copied;
        }

        // `two` is 0 whenever `one` is: the second is the constant 0, the first a constant that isn't, or the first is a checked product of
        // a factor that is never 0 and the second.
        private bool ZeroImpliesZero(IOperation root, IOperation one, IOperation two)
        {
            if (two.ConstantValue is { HasValue: true, Value: var counted } && IsZeroNumber(counted))
            {
                return true;
            }

            if (one.ConstantValue is { HasValue: true, Value: var sized })
            {
                return !IsZeroNumber(sized);
            }

            if (ValueOf(root, one) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Multiply, IsChecked: true, OperatorMethod: null } product
                || HeldBy(root, two) is not { } count)
            {
                return false;
            }

            return (IsZeroOnlyWhen(root, product.RightOperand, count) && IsNeverZero(root, product.LeftOperand))
                || (IsZeroOnlyWhen(root, product.LeftOperand, count) && IsNeverZero(root, product.RightOperand));
        }

        private static bool IsZeroNumber(object? value) =>
            value is System.IConvertible number && number.ToDecimal(System.Globalization.CultureInfo.InvariantCulture) == decimal.Zero;

        // The local or parameter an expression reads, when nothing writes it after it got its value.
        private static ISymbol? HeldBy(IOperation root, IOperation value)
        {
            ISymbol? held = value switch
            {
                ILocalReferenceOperation { Local: { RefKind: RefKind.None } local } => local,
                IParameterReferenceOperation { Parameter: { RefKind: RefKind.None } parameter } => parameter,
                _ => null,
            };
            return held is not null
                && !root.Descendants().Any(use => SymbolEqualityComparer.Default.Equals(
                        use switch
                        {
                            ILocalReferenceOperation local => local.Local,
                            IParameterReferenceOperation parameter => parameter.Parameter,
                            _ => null,
                        },
                        held)
                    && IsWriteOrAlias(use.Syntax))
                ? held
                : null;
        }

        // The expression itself, or what a local never written again was declared with.
        private static IOperation ValueOf(IOperation root, IOperation value) =>
            HeldBy(root, value) is ILocalSymbol local
            && root.Descendants().OfType<IVariableDeclaratorOperation>().FirstOrDefault(d => SymbolEqualityComparer.Default.Equals(d.Symbol, local))
                is { Initializer.Value: { } initializer }
                ? initializer
                : value;

        // A factor that is 0 only when `count` is: `count` itself, or converted in a way that can't turn another number into 0.
        private static bool IsZeroOnlyWhen(IOperation root, IOperation factor, ISymbol count)
        {
            IOperation value = factor;
            while (value is IConversionOperation { OperatorMethod: null } conversion
                && (conversion.IsChecked || conversion.Conversion.IsImplicit || IsNotNarrowing(conversion.Operand.Type, conversion.Type)))
            {
                value = conversion.Operand;
            }

            return SymbolEqualityComparer.Default.Equals(HeldBy(root, value), count);
        }

        // From a type no wider than `int` to one no narrower: only 0 converts to 0.
        private static bool IsNotNarrowing(ITypeSymbol? from, ITypeSymbol? to) =>
            from?.SpecialType is SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16
                or SpecialType.System_UInt16 or SpecialType.System_Int32 or SpecialType.System_UInt32
            && to?.SpecialType is SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64
                or SpecialType.System_UInt64 or SpecialType.System_IntPtr or SpecialType.System_UIntPtr;

        private bool IsNeverZero(IOperation root, IOperation factor)
        {
            if (factor.ConstantValue is { HasValue: true, Value: var constant })
            {
                return !IsZeroNumber(constant);
            }

            return HeldBy(root, factor) is IParameterSymbol parameter
                && FactOf(parameter).Range.Meet(Interval.Range(0, 0)).IsEmpty;
        }
    }
}
