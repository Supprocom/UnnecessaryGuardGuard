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

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        private readonly ConcurrentDictionary<IParameterSymbol, Tracked<IParameterSymbol?>> _zeroWhenNull = new(SymbolEqualityComparer.Default);

        /// <summary>
        /// The integer parameter that is 0 whenever <paramref name="pointer"/> is null: every call of the private method passes a pair of
        /// private fields, read together, that every write of the type keeps as (null, 0) or (not null, any). Null when there is none.
        /// </summary>
        public IParameterSymbol? ZeroWhenNull(IParameterSymbol pointer)
        {
            Tracked<IParameterSymbol?> tracked = _zeroWhenNull.GetOrAdd(pointer.OriginalDefinition, TrackZeroWhenNull);
            Footprint.Use(tracked.Reads);
            return tracked.Value;
        }

        private static readonly ConditionalWeakTable<IParameterSymbol, StrongBox<bool>> Askable = new();

        /// <summary>The part of <see cref="MayHaveZeroPartner(IParameterSymbol, IOperation)"/> the signature alone answers, without binding the body.</summary>
        internal static bool MayHaveZeroPartnerBySignature(IParameterSymbol pointer) =>
            pointer.RefKind == RefKind.None
            && (pointer.Type.TypeKind == TypeKind.Pointer || pointer.Type.IsReferenceType)
            && pointer.ContainingSymbol is IMethodSymbol { MethodKind: MethodKind.Ordinary, DeclaredAccessibility: Accessibility.Private } method
            && method.Parameters.Any(static count => count.RefKind == RefKind.None && IsInteger(count.Type));

        /// <summary>
        /// What the method alone must show before anything outside it is read: a private ordinary method, the pointer or reference
        /// passed by value and never written, and an integer passed by value beside it.
        /// </summary>
        internal static bool MayHaveZeroPartner(IParameterSymbol pointer, IOperation body) =>
            MayHaveZeroPartnerBySignature(pointer)
            && Askable.GetValue(pointer, key => new StrongBox<bool>(!IsWrittenIn(body, key))).Value;

        private Tracked<IParameterSymbol?> TrackZeroWhenNull(IParameterSymbol pointer)
        {
            using Footprint.Recording recording = Footprint.Record(out Footprint reads);
            return new Tracked<IParameterSymbol?>(ComputeZeroWhenNull(pointer), reads);
        }

        private IParameterSymbol? ComputeZeroWhenNull(IParameterSymbol pointer)
        {
            if (pointer.ContainingSymbol is not IMethodSymbol method
                || !HasNoUnknownCallers(method)
                || _bodies.BodyOf(method)?.Root is not { } body
                || !MayHaveZeroPartner(pointer, body))
            {
                return null;
            }

            var sites = Index.SitesOf(method);
            return method.Parameters.FirstOrDefault(count =>
                count.RefKind == RefKind.None
                && IsInteger(count.Type)
                && sites.Count != 0
                && !IsWrittenIn(body, count)
                && sites.All(site => PassesNullZeroPair(site, pointer, count, method.ContainingType)));
        }

        private static bool IsInteger(ITypeSymbol type) =>
            type.SpecialType is SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16
                or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64;

        private static bool IsWrittenIn(IOperation body, IParameterSymbol parameter) =>
            body.Descendants()
                .OfType<IParameterReferenceOperation>()
                .Any(use => SymbolEqualityComparer.Default.Equals(use.Parameter, parameter) && IsWriteOrAlias(use.Syntax));

        internal static bool IsWriteOrAlias(SyntaxNode use)
        {
            SyntaxNode node = use;
            while (node.Parent is ParenthesizedExpressionSyntax or TupleExpressionSyntax
                || (node.Parent is PostfixUnaryExpressionSyntax suppressed && suppressed.IsKind(SyntaxKind.SuppressNullableWarningExpression))
                || (node.Parent is ArgumentSyntax && node.Parent.Parent is TupleExpressionSyntax)
                || (node.Parent is MemberAccessExpressionSyntax access && access.Name == node)
                || (node.Parent is MemberBindingExpressionSyntax binding && binding.Name == node))
            {
                node = node.Parent;
            }

            return node.Parent switch
            {
                AssignmentExpressionSyntax assignment => assignment.Left == node,
                PrefixUnaryExpressionSyntax prefix => prefix.IsKind(SyntaxKind.PreIncrementExpression)
                    || prefix.IsKind(SyntaxKind.PreDecrementExpression)
                    || prefix.IsKind(SyntaxKind.AddressOfExpression),
                PostfixUnaryExpressionSyntax postfix => !postfix.IsKind(SyntaxKind.SuppressNullableWarningExpression),
                ArgumentSyntax argument => argument.RefKindKeyword.IsKind(SyntaxKind.RefKeyword) || argument.RefKindKeyword.IsKind(SyntaxKind.OutKeyword),
                RefExpressionSyntax or MakeRefExpressionSyntax => true,
                _ => false,
            };
        }

        private bool PassesNullZeroPair(CallSite site, IParameterSymbol pointer, IParameterSymbol count, INamedTypeSymbol owner)
        {
            if (site.FunctionRoot is not { } root
                || FindParameterArgument(site, pointer) is not { } first
                || FindParameterArgument(site, count) is not { } second
                || SourceField(root, first.Value) is not ({ } pointerField, var pointerRead)
                || SourceField(root, second.Value) is not ({ } countField, var countRead)
                || !SymbolEqualityComparer.Default.Equals(pointerField.ContainingType, owner)
                || !SymbolEqualityComparer.Default.Equals(countField.ContainingType, owner))
            {
                return false;
            }

            // Both are read with nothing between: two copies declared one after the other, or two fields among arguments that run nothing.
            bool together = pointerRead is null
                ? countRead is null && site.Arguments.All(argument => FactContext.Unwrap(argument.Value) is IFieldReferenceOperation or ILocalReferenceOperation or IParameterReferenceOperation or ILiteralOperation)
                : countRead is not null && AreNeighbours(pointerRead, countRead);
            return together && KeepsNullZero(pointerField, countField);
        }

        // The private instance field of `this` an argument holds: read in place, or a local declared from it and never written again.
        private static (IFieldSymbol? Field, StatementSyntax? Read) SourceField(IOperation root, IOperation argument)
        {
            IOperation value = FactContext.Unwrap(argument);
            if (value is not ILocalReferenceOperation { Local: var local })
            {
                return (ThisField(value), null);
            }

            bool reassigned = root.Descendants()
                .OfType<ILocalReferenceOperation>()
                .Any(use => SymbolEqualityComparer.Default.Equals(use.Local, local) && IsWriteOrAlias(use.Syntax));
            if (reassigned
                || local.RefKind != RefKind.None
                || root.Descendants().OfType<IVariableDeclaratorOperation>().FirstOrDefault(d => SymbolEqualityComparer.Default.Equals(d.Symbol, local))
                    is not { Initializer.Value: { } initializer } declarator
                || declarator.Syntax.FirstAncestorOrSelf<LocalDeclarationStatementSyntax>() is not { } statement)
            {
                return (null, null);
            }

            return (ThisField(FactContext.Unwrap(initializer)), statement);
        }

        private static IFieldSymbol? ThisField(IOperation value) =>
            value is IFieldReferenceOperation { Field: { IsStatic: false, DeclaredAccessibility: Accessibility.Private } field, Instance: IInstanceReferenceOperation }
                ? field.OriginalDefinition
                : null;

        private static bool AreNeighbours(StatementSyntax one, StatementSyntax other) =>
            one.Parent is BlockSyntax block
            && other.Parent == block
            && (one.GetLastToken().GetNextToken() == other.GetFirstToken() || other.GetLastToken().GetNextToken() == one.GetFirstToken());

        // Every write of either field is one of two neighbouring statements that write both, and leaves the count 0 or the pointer not null.
        private bool KeepsNullZero(IFieldSymbol pointer, IFieldSymbol count)
        {
            // Reflection, a deserializer or unsafe code writes one of them with no statement to read.
            if (IsFilledUnseen(pointer) || IsFilledUnseen(count))
            {
                return false;
            }

            var writes = new Dictionary<StatementSyntax, (IFieldSymbol Field, ISymbol? Receiver, ExpressionSyntax Value)>();
            foreach (SyntaxReference reference in pointer.ContainingType.DeclaringSyntaxReferences)
            {
                SyntaxNode type = reference.GetSyntax();

                // A referenced project's writes can't be read here: nothing shows the pair is kept.
                if (!_compilation.ContainsSyntaxTree(type.SyntaxTree))
                {
                    return false;
                }

                SemanticModel model = _bodies.ModelOf(type.SyntaxTree);
                Footprint.Current?.Read(type.SyntaxTree, type.Span, removed: null);
                if (type.DescendantNodes().OfType<VariableDeclaratorSyntax>().Any(declarator => declarator.Initializer is not null
                    && model.GetDeclaredSymbol(declarator) is IFieldSymbol initialized
                    && (SymbolEqualityComparer.Default.Equals(initialized, pointer) || SymbolEqualityComparer.Default.Equals(initialized, count))))
                {
                    return false;
                }

                foreach (IdentifierNameSyntax name in type.DescendantNodes().OfType<IdentifierNameSyntax>())
                {
                    string text = name.Identifier.ValueText;
                    if ((!string.Equals(text, pointer.Name, StringComparison.Ordinal) && !string.Equals(text, count.Name, StringComparison.Ordinal))
                        || model.GetSymbolInfo(name).Symbol is not IFieldSymbol field
                        || !(SymbolEqualityComparer.Default.Equals(field.OriginalDefinition, pointer) || SymbolEqualityComparer.Default.Equals(field.OriginalDefinition, count))
                        || !IsWriteOrAlias(name))
                    {
                        continue;
                    }

                    ExpressionSyntax target = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
                    if (target.Parent is not AssignmentExpressionSyntax { RawKind: (int)SyntaxKind.SimpleAssignmentExpression, Parent: ExpressionStatementSyntax { Parent: BlockSyntax } statement } assignment
                        || assignment.Left != target
                        || !TryReceiver(model, type, target, out ISymbol? receiver))
                    {
                        return false;
                    }

                    writes[statement] = (field.OriginalDefinition, receiver, assignment.Right);
                }
            }

            return writes.Keys.GroupBy(statement => (BlockSyntax)(statement.Parent ?? throw new System.Diagnostics.UnreachableException("A statement kept here stands in a block."))).All(block => ArePairs(block.Key, writes, pointer));
        }

        private bool IsFilledUnseen(IFieldSymbol field)
        {
            if (Routes.Uninvited.ContainsKey(field.ContainingType.OriginalDefinition))
            {
                return true;
            }

            IEnumerable<RouteSite> sites = Routes.EdgesOf(field).Select(static edge => edge.Site);
            if (HasUnresolvedRouteTo(field))
            {
                sites = sites.Concat(Routes.UnresolvedSitesOf(field));
            }

            // A write through a pointer, or by native code, gets to the field only where its address or its object's can. Handing
            // such a call the field's value is not handing it the field.
            RouteSite[] found = sites.ToArray();
            return found.Length != 0
                && (found.Any(static site => site.Kind is not (RouteKind.UnsafeWrite or RouteKind.Interop))
                    || CanBeAddressed(field));
        }

        // A struct's field lies in memory that a pointer to the struct covers, and a field that isn't private is named where this
        // does not look.
        private bool CanBeAddressed(IFieldSymbol field) =>
            field.DeclaredAccessibility != Accessibility.Private
            || !field.ContainingType.IsReferenceType
            || Routes.MayBeHandedToMemoryCode(field.ContainingType)
            || Guards.SymbolReads.ReferencesTo(_compilation, field).Any(HandsOutItsAddress);

        // `&f`, `ref f`, `__makeref(f)`, and an argument taken by reference, `in` and a `ref this` receiver included.
        private bool HandsOutItsAddress(SimpleNameSyntax name)
        {
            ExpressionSyntax used = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access
                : name.Parent is MemberBindingExpressionSyntax binding && binding.Name == name ? binding
                : name;
            while (used.Parent is ParenthesizedExpressionSyntax || used.Parent.IsKind(SyntaxKind.SuppressNullableWarningExpression))
            {
                used = (ExpressionSyntax)(used.Parent ?? throw new System.Diagnostics.UnreachableException("The loop condition has just read the parent."));
            }

            return used.Parent is RefExpressionSyntax or MakeRefExpressionSyntax
                || used.Parent.IsKind(SyntaxKind.AddressOfExpression)
                || _bodies.ModelOf(used.SyntaxTree).GetOperation(used)?.Parent is IArgumentOperation { Parameter.RefKind: not RefKind.None };
        }

        // Whose fields a write changes: null for `this`, or a local or parameter nothing writes again. Any other receiver can't be followed.
        private static bool TryReceiver(SemanticModel model, SyntaxNode type, ExpressionSyntax target, out ISymbol? receiver)
        {
            receiver = null;
            if (target is not MemberAccessExpressionSyntax { Expression: { } owner } || owner is ThisExpressionSyntax)
            {
                return true;
            }

            receiver = model.GetSymbolInfo(owner).Symbol;
            if (owner is not IdentifierNameSyntax identifier || receiver is not (ILocalSymbol { RefKind: RefKind.None } or IParameterSymbol { RefKind: RefKind.None }))
            {
                return false;
            }

            ISymbol held = receiver;
            return !type.DescendantNodes().OfType<IdentifierNameSyntax>().Any(use =>
                string.Equals(use.Identifier.ValueText, identifier.Identifier.ValueText, StringComparison.Ordinal)
                && IsWriteOrAlias(use)
                && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(use).Symbol, held));
        }

        private bool ArePairs(BlockSyntax block, Dictionary<StatementSyntax, (IFieldSymbol Field, ISymbol? Receiver, ExpressionSyntax Value)> writes, IFieldSymbol pointer)
        {
            SemanticModel model = _bodies.ModelOf(block.SyntaxTree);
            SyntaxList<StatementSyntax> statements = block.Statements;
            for (int i = 0; i < statements.Count; i++)
            {
                if (!writes.TryGetValue(statements[i], out (IFieldSymbol Field, ISymbol? Receiver, ExpressionSyntax Value) first))
                {
                    continue;
                }

                if (++i == statements.Count
                    || !writes.TryGetValue(statements[i], out (IFieldSymbol Field, ISymbol? Receiver, ExpressionSyntax Value) second)
                    || SymbolEqualityComparer.Default.Equals(first.Field, second.Field)
                    || !SymbolEqualityComparer.Default.Equals(first.Receiver, second.Receiver)
                    // The second value can't throw, so the pair is never left half written.
                    || !(model.GetConstantValue(second.Value).HasValue || model.GetSymbolInfo(second.Value).Symbol is ILocalSymbol or IParameterSymbol))
                {
                    return false;
                }

                (ExpressionSyntax written, ExpressionSyntax counted) = SymbolEqualityComparer.Default.Equals(first.Field, pointer)
                    ? (first.Value, second.Value)
                    : (second.Value, first.Value);
                if (model.GetConstantValue(counted) is not { HasValue: true, Value: 0 } && !IsNeverNull(model, written))
                {
                    return false;
                }
            }

            return true;
        }

        // A new object, or memory from NativeMemory's allocators, which throw and never return null; also through a local declared from one.
        private static bool IsNeverNull(SemanticModel model, ExpressionSyntax value)
        {
            while (value is ParenthesizedExpressionSyntax or CastExpressionSyntax)
            {
                value = value is CastExpressionSyntax cast ? cast.Expression : ((ParenthesizedExpressionSyntax)value).Expression;
            }

            if (value is BaseObjectCreationExpressionSyntax or ArrayCreationExpressionSyntax)
            {
                return model.GetTypeInfo(value).Type is { IsReferenceType: true };
            }

            if (model.GetSymbolInfo(value).Symbol is IMethodSymbol allocator)
            {
                return value is InvocationExpressionSyntax
                    && WellKnown.IsLibraryType(allocator.ContainingType, "System.Runtime.InteropServices.NativeMemory")
                    && allocator.Name is "Alloc" or "AllocZeroed" or "AlignedAlloc";
            }

            return model.GetSymbolInfo(value).Symbol is ILocalSymbol { RefKind: RefKind.None } local
                && local.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is VariableDeclaratorSyntax { Initializer.Value: { } initial } declarator
                && declarator.FirstAncestorOrSelf<BlockSyntax>() is { } scope
                && !scope.DescendantNodes().OfType<IdentifierNameSyntax>().Any(use =>
                    string.Equals(use.Identifier.ValueText, local.Name, StringComparison.Ordinal) && IsWriteOrAlias(use))
                && IsNeverNull(model, initial);
        }
    }
}
