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
            Footprint.Current?.Add(tracked.Reads);
            return tracked.Value;
        }

        private static readonly ConditionalWeakTable<IParameterSymbol, StrongBox<bool>> Askable = new();

        /// <summary>
        /// What the method alone must show before anything outside it is read: a private ordinary method, the pointer or reference
        /// passed by value and never written, and an integer passed by value beside it.
        /// </summary>
        internal static bool MayHaveZeroPartner(IParameterSymbol pointer, IOperation body) =>
            pointer.RefKind == RefKind.None
            && (pointer.Type.TypeKind == TypeKind.Pointer || pointer.Type.IsReferenceType)
            && pointer.ContainingSymbol is IMethodSymbol { MethodKind: MethodKind.Ordinary, DeclaredAccessibility: Accessibility.Private } method
            && method.Parameters.Any(static count => count.RefKind == RefKind.None && IsInteger(count.Type))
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
                if (ClassOne.CounterPartition.Trace is { } trace && pointer.ContainingSymbol is IMethodSymbol refused)
                {
                    trace($"pair: search for {refused.Name}({pointer.Name}) refuses: noUnknownCallers={HasNoUnknownCallers(refused)} body={_bodies.BodyOf(refused)?.Root?.Kind}");
                    trace($"pair:   kind={refused.MethodKind} override={refused.IsOverride} extern={refused.IsExtern} openToOutside={IsOpenToOutside(refused)} entry={IsEntryPoint(refused)} implicitCalls={HasImplicitCalls(refused)} implements={IsInterfaceImplementation(refused)} escaped={Index.IsEscaped(refused)}");
                }

                return null;
            }

            var sites = Index.SitesOf(method);
            ClassOne.CounterPartition.Trace?.Invoke($"pair: search for {method.Name}({pointer.Name}) sites={sites.Count} parameters={string.Join(",", method.Parameters.Select(static each => $"{each.Name}:{each.Type.SpecialType}"))}");
            return method.Parameters.FirstOrDefault(count =>
                count.RefKind == RefKind.None
                && IsInteger(count.Type)
                && sites.Count != 0
                && !IsWrittenIn(body, count)
                && sites.All(site => PassesNullZeroPair(site, pointer, count, method.ContainingType)));
        }

        // Probe only, to be taken out again: the refusal, written where the trace is on.
        private static bool Refused(string why)
        {
            ClassOne.CounterPartition.Trace?.Invoke($"pair:   refuses: {why}");
            return false;
        }

        private static bool IsInteger(ITypeSymbol type) =>
            type.SpecialType is >= SpecialType.System_SByte and <= SpecialType.System_UInt64;

        private static bool IsWrittenIn(IOperation body, IParameterSymbol parameter) =>
            body.Descendants()
                .OfType<IParameterReferenceOperation>()
                .Any(use => SymbolEqualityComparer.Default.Equals(use.Parameter, parameter) && IsWriteOrAlias(use.Syntax));

        private static bool IsWriteOrAlias(SyntaxNode use)
        {
            SyntaxNode node = use;
            while (node.Parent is ParenthesizedExpressionSyntax or TupleExpressionSyntax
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
                RefExpressionSyntax => true,
                _ => false,
            };
        }

        private bool PassesNullZeroPair(CallSite site, IParameterSymbol pointer, IParameterSymbol count, INamedTypeSymbol owner)
        {
            if (ClassOne.CounterPartition.Trace is { } trace)
            {
                IOperation? caller = site.FunctionRoot;
                var one = FindParameterArgument(site, pointer);
                var two = FindParameterArgument(site, count);
                trace($"pair:  caller root={caller?.Kind} count={count.Name} pointerArgument={one?.Value.Syntax} countArgument={two?.Value.Syntax}");
                if (caller is not null && one is not null && two is not null)
                {
                    var probedPointer = SourceField(caller, one.Value);
                    var probedCount = SourceField(caller, two.Value);
                    trace($"pair:   pointerField={probedPointer.Field?.ToDisplayString()} read={probedPointer.Read} countField={probedCount.Field?.ToDisplayString()} read={probedCount.Read} owner={owner.ToDisplayString()}");
                }
            }

            if (site.FunctionRoot is not { } root
                || FindParameterArgument(site, pointer) is not { } first
                || FindParameterArgument(site, count) is not { } second
                || SourceField(root, first.Value) is not ({ } pointerField, var pointerRead)
                || SourceField(root, second.Value) is not ({ } countField, var countRead)
                || !SymbolEqualityComparer.Default.Equals(pointerField.ContainingType, owner)
                || !SymbolEqualityComparer.Default.Equals(countField.ContainingType, owner))
            {
                return Refused("the arguments are not two private fields of the owner");
            }

            // Both are read with nothing between: two copies declared one after the other, or two fields among arguments that run nothing.
            bool together = pointerRead is null
                ? countRead is null && site.Arguments.All(argument => FactContext.Unwrap(argument.Value) is IFieldReferenceOperation or ILocalReferenceOperation or IParameterReferenceOperation or ILiteralOperation)
                : countRead is not null && AreNeighbours(pointerRead, countRead);
            return (together || Refused("the two are not read together")) && (KeepsNullZero(pointerField, countField) || Refused("a write does not keep the pair"));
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
            var writes = new Dictionary<StatementSyntax, (IFieldSymbol Field, ISymbol? Receiver, ExpressionSyntax Value)>();
            foreach (SyntaxReference reference in pointer.ContainingType.DeclaringSyntaxReferences)
            {
                SyntaxNode type = reference.GetSyntax();
                SemanticModel model = _bodies.ModelOf(type.SyntaxTree);
                Footprint.Current?.Read(type.SyntaxTree, type.Span, removed: null);
                if (type.DescendantNodes().OfType<VariableDeclaratorSyntax>().Any(declarator => declarator.Initializer is not null
                    && model.GetDeclaredSymbol(declarator) is IFieldSymbol initialized
                    && (SymbolEqualityComparer.Default.Equals(initialized, pointer) || SymbolEqualityComparer.Default.Equals(initialized, count))))
                {
                    return Refused($"a field initializer in {type.SyntaxTree.FilePath} at {type.Span}");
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
                        return Refused($"a write that is no plain statement with a followed receiver: {target.Parent}");
                    }

                    writes[statement] = (field.OriginalDefinition, receiver, assignment.Right);
                }
            }

            return writes.Keys.GroupBy(statement => (BlockSyntax)statement.Parent!).All(block => ArePairs(block.Key, writes, pointer));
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
                    return Refused($"a write without its neighbour: {statements[i - 1]}");
                }

                (ExpressionSyntax written, ExpressionSyntax counted) = SymbolEqualityComparer.Default.Equals(first.Field, pointer)
                    ? (first.Value, second.Value)
                    : (second.Value, first.Value);
                if (model.GetConstantValue(counted) is not { HasValue: true, Value: 0 } && !IsNeverNull(model, written))
                {
                    return Refused($"the pair may be (null, not 0): {written} / {counted}");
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
