using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// Whether running a method can write a private field. Everything that runs counts: calls, constructors with their
    /// initializers, accessors and code that runs with no call written. What can't be followed counts as a write.
    /// </summary>
    internal sealed partial class CompilationFacts
    {
        private bool MethodNeverWritesPrivateField(IMethodSymbol method, IFieldSymbol field, HashSet<IMethodSymbol> visited)
        {
            method = method.OriginalDefinition;
            bool replaceable = IsReplaceable(method);
            if (replaceable)
            {
                return false;
            }

            if (IsGeneratedAccessor(method))
            {
                return true;
            }

            if (method.MethodKind == MethodKind.Constructor && !method.ContainingType.DeclaringSyntaxReferences.IsEmpty)
            {
                return !visited.Add(method) || ConstructionNeverWrites(method, field, visited);
            }

            if (_bodies.BodyOf(method)?.Root is not { } body)
            {
                return false;
            }

            return !visited.Add(method) || NeverWritten(body, field, visited);
        }

        // An override in a sealed class or in a struct is the last one.
        private static bool IsReplaceable(IMethodSymbol method) =>
            method.IsAbstract || method.IsVirtual
            || (method.IsOverride && !method.IsSealed && !method.ContainingType.IsSealed && !method.ContainingType.IsValueType);

        // A write through a generated setter is a write of its backing field, which the reference itself shows. A partial property's
        // accessor stands without a body where it is declared and may have one where it is implemented.
        private static bool IsGeneratedAccessor(IMethodSymbol method) =>
            method.MethodKind is MethodKind.PropertyGet or MethodKind.PropertySet
            && method.AssociatedSymbol is IPropertySymbol { PartialImplementationPart: null, PartialDefinitionPart: null }
            && method.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is AccessorDeclarationSyntax { Body: null, ExpressionBody: null } or ParameterSyntax;

        private bool ConstructionNeverWrites(IMethodSymbol constructor, IFieldSymbol field, HashSet<IMethodSymbol> visited)
        {
            INamedTypeSymbol type = constructor.ContainingType;

            // A referenced project's constructor and initializers can't be read here: they may write anything.
            if (type.DeclaringSyntaxReferences.Any(reference => !_compilation.ContainsSyntaxTree(reference.SyntaxTree)))
            {
                return false;
            }

            SyntaxNode? declaration = constructor.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax();
            ConstructorInitializerSyntax? chained = (declaration as ConstructorDeclarationSyntax)?.Initializer;
            if (declaration is ConstructorDeclarationSyntax
                && (_bodies.BodyOf(constructor)?.Root is not { } body || !NeverWritten(body, field, visited)))
            {
                return false;
            }

            // The arguments and the constructor of a primary constructor's written base are not followed.
            if (declaration is TypeDeclarationSyntax { BaseList: { } bases } && bases.Types.Any(static basis => basis is PrimaryConstructorBaseTypeSyntax))
            {
                return false;
            }

            // `this(...)` runs the initializers and the base constructor there.
            if (chained is not null && string.Equals(chained.ThisOrBaseKeyword.ValueText, "this", System.StringComparison.Ordinal))
            {
                return true;
            }

            foreach (ISymbol member in type.GetMembers().Where(static member => !member.IsStatic))
            {
                foreach (SyntaxReference reference in member.DeclaringSyntaxReferences)
                {
                    SyntaxNode declared = reference.GetSyntax();
                    EqualsValueClauseSyntax? initializer = (declared as VariableDeclaratorSyntax)?.Initializer ?? (declared as PropertyDeclarationSyntax)?.Initializer;
                    if (initializer is not null
                        && (_bodies.ModelOf(initializer.SyntaxTree).GetOperation(initializer.Value) is not { } value || !NeverWritten(value, field, visited)))
                    {
                        return false;
                    }
                }
            }

            // A written `base(...)` is in the body.
            if (chained is not null || type.BaseType is not { SpecialType: not (SpecialType.System_Object or SpecialType.System_ValueType) } based)
            {
                return true;
            }

            if (based.DeclaringSyntaxReferences.IsEmpty)
            {
                return DotNetAssemblies.ShipsWithSdk(_compilation, based);
            }

            return based.InstanceConstructors.FirstOrDefault(static candidate => candidate.Parameters.IsEmpty) is { } implied
                && MethodNeverWritesPrivateField(implied, field, visited);
        }

        private bool NeverWritten(IOperation root, IFieldSymbol field, HashSet<IMethodSymbol> visited)
        {
            foreach (IOperation node in root.DescendantsAndSelf())
            {
                bool safe = node switch
                {
                    IFieldReferenceOperation used when SymbolEqualityComparer.Default.Equals(used.Field.OriginalDefinition, field.OriginalDefinition)
                        && (WriteTargets.IsTarget(used) || IsWriteToField(used.Parent, field, out _)) => false,
                    IAwaitOperation or IEventReferenceOperation => false,
                    IInvocationOperation call => CallNeverWrites(call, field, visited),
                    IObjectCreationOperation creation => creation.Constructor is not { } constructor
                        || (constructor.ContainingType.DeclaringSyntaxReferences.IsEmpty
                            ? DotNetAssemblies.ShipsWithSdk(_compilation, constructor.ContainingType) && creation.Arguments.All(IsInertArgument)
                            : MethodNeverWritesPrivateField(constructor, field, visited))
                            && HiddenNeverWrites(creation, field, visited),
                    IPropertyReferenceOperation property => PropertyNeverWrites(property, field, visited),
                    IForEachLoopOperation loop => FactCalls.EnumeratesOnlySdk(FactContext.Unwrap(loop.Collection).Type, _compilation),
                    IUsingOperation used => used.Resources is IVariableDeclarationGroupOperation declared
                        ? DisposesOnlySdk(declared)
                        : FactCalls.DisposesOnlySdk(FactContext.Unwrap(used.Resources).Type, _compilation),
                    IUsingDeclarationOperation used => DisposesOnlySdk(used.DeclarationGroup),
                    _ => HiddenNeverWrites(node, field, visited),
                };
                if (!safe)
                {
                    return false;
                }
            }

            return true;
        }

        private bool DisposesOnlySdk(IVariableDeclarationGroupOperation resources) =>
            resources.Declarations
                .SelectMany(static declaration => declaration.Declarators)
                .All(resource => FactCalls.DisposesOnlySdk(resource.Symbol.Type, _compilation));

        private bool CallNeverWrites(IInvocationOperation call, IFieldSymbol field, HashSet<IMethodSymbol> visited)
        {
            IMethodSymbol target = call.TargetMethod.OriginalDefinition;
            bool safe = WellKnown.HasSourceLocation(target)
                ? MethodNeverWritesPrivateField(target, field, visited)
                : DotNetAssemblies.ShipsWithSdk(_compilation, target)
                    && (target.MethodKind == MethodKind.Constructor
                        // `base(...)`: the receiver is the object being made, the arguments are what the SDK's constructor can run.
                        ? call.Arguments.All(IsInertArgument)
                        : IsInertSdkCall(call));
            return safe && HiddenNeverWrites(call, field, visited);
        }

        // Each method that runs with no call written; a setter of the SDK is judged with its property.
        private bool HiddenNeverWrites(IOperation operation, IFieldSymbol field, HashSet<IMethodSymbol> visited) =>
            FactCalls.HiddenCalleesOf(operation, _compilation) is { } callees
            && callees.All(callee => (callee.MethodKind == MethodKind.PropertySet && callee.DeclaringSyntaxReferences.IsEmpty)
                || MethodNeverWritesPrivateField(callee, field, visited));

        private bool PropertyNeverWrites(IPropertyReferenceOperation reference, IFieldSymbol field, HashSet<IMethodSymbol> visited)
        {
            IPropertySymbol property = reference.Property.OriginalDefinition;
            bool written = WriteTargets.IsTarget(reference);
            bool read = !(reference.Parent is ISimpleAssignmentOperation assignment && ReferenceEquals(assignment.Target, reference));
            if (!HiddenNeverWrites(reference, field, visited))
            {
                return false;
            }

            if (property.DeclaringSyntaxReferences.IsEmpty)
            {
                // A setter of the SDK can reach ours through what it is set on and through the value it is given.
                return !written
                    || ((reference.Instance is null || IsInertSdkType(reference.Instance.Type))
                        && (property.SetMethod is null || IsInertSdkType(property.Type)));
            }

            if (written && SymbolEqualityComparer.Default.Equals(TrackedValue.WrittenFieldOf(property)?.OriginalDefinition, field.OriginalDefinition))
            {
                return false;
            }

            return (!written || property.SetMethod is not { } set || MethodNeverWritesPrivateField(set, field, visited))
                && (!read || property.GetMethod is not { } get || MethodNeverWritesPrivateField(get, field, visited));
        }
    }
}
