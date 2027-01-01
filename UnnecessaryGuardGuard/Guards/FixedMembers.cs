using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Typing;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// A static readonly field or static get-only auto-property whose value cannot change after its initialiser ran, so a read of it
    /// is a constant: its only write is the initialiser, no reflection route in the analysed code can reach it, and its value is an
    /// immutable one (a primitive, a string, an enum) or a collection the analysed code never writes to.
    /// </summary>
    internal static class FixedMembers
    {
        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<ISymbol, bool>> Memo = new();
        private static readonly ConditionalWeakTable<Compilation, Lazy<bool>> ReflectionFree = new();

        /// <summary>True when <paramref name="member"/> (a field or a property) is fixed after its initialiser.</summary>
        public static bool IsFixed(Compilation compilation, ISymbol member)
        {
            var memo = Memo.GetValue(compilation, _ => new ConcurrentDictionary<ISymbol, bool>(SymbolEqualityComparer.Default));
            return memo.GetOrAdd(member.OriginalDefinition, key => Decide(compilation, key));
        }

        private static bool Decide(Compilation compilation, ISymbol member)
        {
            var type = member switch
            {
                IFieldSymbol { IsStatic: true, IsReadOnly: true, IsConst: false } field when HasInitializerInSource(compilation, field) => field.Type,
                IPropertySymbol { IsStatic: true, IsReadOnly: true, IsIndexer: false } property when IsAutoPropertyWithInitializer(compilation, property) => property.Type,
                _ => null,
            };
            if (type is null || !ReflectionFree.GetValue(compilation, key => new Lazy<bool>(() => HasNoReflectionRoute(key))).Value)
            {
                return false;
            }

            var references = SymbolReads.ReferencesTo(compilation, member);
            if (references.Any(name => IsWritten(compilation, name)))
            {
                return false;
            }

            // An array has an element to write, a collection interface has members that write; both are fixed only while no use writes.
            return IsImmutableValueType(type) || ((type is IArrayTypeSymbol || !IsMutableApi(compilation, type)) && references.All(name => IsOnlyRead(compilation, name)));
        }

        private static bool HasInitializerInSource(Compilation compilation, IFieldSymbol field) =>
            field.DeclarationsIn(compilation).Any(reference => compilation.ContainsSyntaxTree(reference.SyntaxTree)
                && reference.GetSyntax() is VariableDeclaratorSyntax { Initializer: not null });

        private static bool IsAutoPropertyWithInitializer(Compilation compilation, IPropertySymbol property) =>
            property.SetMethod is null
            && property.DeclarationsIn(compilation).Any(reference => compilation.ContainsSyntaxTree(reference.SyntaxTree)
                && reference.GetSyntax() is PropertyDeclarationSyntax { Initializer: not null, AccessorList: { } accessors }
                && accessors.Accessors.All(accessor => accessor.Body is null && accessor.ExpressionBody is null));

        private static bool IsImmutableValueType(ITypeSymbol type) =>
            type.TypeKind == TypeKind.Enum
            || ValidityTests.IsNumeric(type)
            || type.SpecialType is SpecialType.System_Boolean or SpecialType.System_Char or SpecialType.System_String;

        // An array, or a type with a collection interface: it has a member that writes to it.
        private static bool IsMutableApi(Compilation compilation, ITypeSymbol type)
        {
            if (type is IArrayTypeSymbol)
            {
                return true;
            }

            var writing = new[]
            {
                compilation.GetSpecialType(SpecialType.System_Collections_Generic_ICollection_T),
                UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.Collections.ICollection"),
                UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.Collections.IList"),
            };
            return writing.Any(candidate => candidate is not null && (SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, candidate) || type.AllInterfaces.Any(i => SymbolEqualityComparer.Default.Equals(i.OriginalDefinition, candidate))));
        }

        private static IOperation? OperationOf(Compilation compilation, SimpleNameSyntax name)
        {
            SyntaxNode node = name.Parent is MemberAccessExpressionSyntax access && ReferenceEquals(access.Name, name) ? access : name;
            return UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, name.SyntaxTree).GetOperation(node);
        }

        // The reference is the target of an assignment, an increment, a ref or out argument, a deconstruction, or has its address taken.
        internal static bool IsWritten(Compilation compilation, SimpleNameSyntax name)
        {
            return IsWriteTarget(OperationOf(compilation, name));
        }

        private static bool IsWriteTarget(IOperation? operation)
        {
            return operation?.Parent switch
            {
                IAssignmentOperation assignment => ReferenceEquals(assignment.Target, operation),
                IIncrementOrDecrementOperation => true,
                IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } => true,
                IAddressOfOperation => true,
                ITupleOperation => WriteTargets.IsTarget(operation),
                _ => false,
            };
        }

        // A collection that has no member to write to is only changed after a cast, or by a callee that takes it as a type that has one.
        private static bool IsOnlyRead(Compilation compilation, SimpleNameSyntax name)
        {
            var operation = OperationOf(compilation, name);
            if (operation?.Parent is IArrayElementReferenceOperation element && IsWriteTarget(element))
            {
                return false;
            }

            for (var current = operation?.Parent; current is not null; current = current.Parent)
            {
                if (current is IConversionOperation conversion && conversion.Type is { } target && IsMutableApi(compilation, target))
                {
                    return false;
                }

                if (current is IArgumentOperation { Parameter: { } parameter } && IsMutableApi(compilation, parameter.Type))
                {
                    return false;
                }

                if (current is not (IConversionOperation or IParenthesizedOperation or ICoalesceOperation or IConditionalOperation))
                {
                    break;
                }
            }

            return true;
        }

        // Reflection can reach any member; a call that picks a member or code by name at run time makes every member reachable (an unresolved route reaches everything).
        private static bool HasNoReflectionRoute(Compilation compilation)
        {
            var symbols = new TypingSymbols(compilation);
            return !ProgramIndex.InParallel(
                ProgramIndex.Of(compilation).Trees,
                nodes =>
                {
                    var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, nodes.Tree);
                    return nodes.Invocations.Any(call => symbols.MayBeReflection(call)
                        && model.GetSymbolInfo(call).Symbol is IMethodSymbol method && (symbols.IsReflectionDispatch(method) || symbols.IsLookupByName(method)));
                }).Any(found => found);
        }
    }
}
