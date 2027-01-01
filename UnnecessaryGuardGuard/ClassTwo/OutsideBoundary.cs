using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// UGG2003: a refuse, replace or clamp guard on an immutable member of a value whose type is only created inside
    /// boundaries, outside every boundary. The bound belongs in the boundary.
    /// </summary>
    internal static class OutsideBoundary
    {
        public static void Run(IReadOnlyList<GuardBlock> blocks, UggCompilationState state, Action<GuardSite, string, bool> report)
        {
            var boundaries = BoundaryTypes(state);
            if (boundaries.Count == 0)
            {
                return;
            }

            var boundaryBlocks = CollectBoundaryBlocks(blocks);
            var factsCache = new Dictionary<IMethodSymbol, MethodFacts?>(SymbolEqualityComparer.Default);
            var tests = new List<(GuardSite Guard, ISymbol Member, ITypeSymbol Type)>();
            foreach (var guard in blocks.SelectMany(block => block.Guards))
            {
                foreach (var (member, type) in ImmutableMembersRead(guard, state.Compilation))
                {
                    tests.Add((guard, member, type));
                }
            }

            var done = new HashSet<GuardSite>();
            foreach (var (guard, member, type) in tests)
            {
                if (guard.Kind is not (GuardKind.Refuse or GuardKind.Replace or GuardKind.Clamp)
                    || Boundaries.IsInsideBoundary(guard.ContainingSymbol)
                    || !boundaries.TryGetValue(type, out var entry)
                    || done.Contains(guard))
                {
                    continue;
                }

                if (!entry.IsOpenOutside && EveryBoundaryChecksGuard(type, member, guard, entry.Boundaries, boundaryBlocks, state, factsCache))
                {
                    continue;
                }

                _ = done.Add(guard);
                var others = tests
                    .Where(other => other.Guard != guard && SymbolEqualityComparer.Default.Equals(other.Member, member))
                    .Select(other => PlacementArea.Where(other.Guard.Location) + " (" + other.Guard.ConditionText + ")")
                    .Distinct(StringComparer.Ordinal)
                    .ToList();
                var otherText = others.Count == 0 ? "none" : string.Join("; ", others);
                var boundaryText = string.Join(", ", entry.Names);
                var found = string.Format(
                    CultureInfo.InvariantCulture,
                    entry.IsOpenOutside
                        ? "'{0}.{1}' is tested here, and every creation of {0} in this project is inside {2}, though {0} can also be constructed from outside; "
                        : "'{0}.{1}' is tested here, but values of {0} are only made inside {2}. ",
                    type.Name,
                    member.Name,
                    boundaryText);
                var remedy = entry.IsOpenOutside ? "consider moving the bound into " + boundaryText : "The bound belongs there";
                var message = found + NullableEnding.Moved(remedy, guard, state, argumentsChecked: false) + " Other tests of it: " + otherText + ".";
                report(guard, message, entry.IsOpenOutside);
            }
        }

        /// <summary>The types every creation of which is inside a boundary, with the names of those boundaries and whether outside construction is possible.</summary>
        private static Dictionary<ITypeSymbol, (List<string> Names, List<IMethodSymbol> Boundaries, bool IsOpenOutside)> BoundaryTypes(UggCompilationState state)
        {
            var inside = new Dictionary<ITypeSymbol, (SortedSet<string> Names, HashSet<IMethodSymbol> Methods)>(SymbolEqualityComparer.Default);
            var outside = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
            var anyOutside = false;
            foreach (var creation in state.Facts.GetCallIndex().Creations)
            {
                var boundary = BoundaryOf(creation);
                if (creation.Type is null)
                {
                    // A creation of a type nobody can name, outside a boundary, may make any type that can be built without arguments.
                    anyOutside |= boundary is null;
                    continue;
                }

                foreach (var type in MadeTypes(creation, state.Compilation))
                {
                    if (boundary is not null)
                    {
                        if (!inside.TryGetValue(type, out var entry))
                        {
                            entry = (new SortedSet<string>(StringComparer.Ordinal), new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default));
                            inside.Add(type, entry);
                        }

                        entry.Names.Add(boundary.ToDisplayString());
                        entry.Methods.Add(boundary.OriginalDefinition);
                    }
                    else
                    {
                        // A value of a derived type is also a value of its base types.
                        for (var current = type; current is not null; current = current.BaseType?.OriginalDefinition)
                        {
                            outside.Add(current);
                        }
                    }
                }
            }

            var only = new Dictionary<ITypeSymbol, (List<string> Names, List<IMethodSymbol> Boundaries, bool IsOpenOutside)>(SymbolEqualityComparer.Default);
            foreach (var pair in inside.Where(pair =>
                !outside.Contains(pair.Key)
                && !(anyOutside && CanBeBuiltWithoutArguments(pair.Key))))
            {
                var openOutside = IsConstructibleFromOutside(pair.Key, state.Facts.HasInternalsVisibleTo)
                    && (state.Build.IsPackable || state.Facts.HasInternalsVisibleTo);
                if (openOutside && state.Build.IsPackable && FactContext.IsExternallyVisible(pair.Key))
                {
                    continue;
                }

                only.Add(pair.Key, (pair.Value.Names.ToList(), pair.Value.Methods.ToList(), openOutside));
            }

            return only;
        }

        private static Dictionary<IMethodSymbol, IOperation> CollectBoundaryBlocks(IReadOnlyList<GuardBlock> blocks)
        {
            var map = new Dictionary<IMethodSymbol, IOperation>(SymbolEqualityComparer.Default);
            foreach (var block in blocks)
            {
                if (block.Owner is IMethodSymbol method
                    && Boundaries.IsBoundary(method)
                    && block.Guards.Any(static g => !GuardBlock.IsNested(g))
                    && !map.ContainsKey(method.OriginalDefinition))
                {
                    map.Add(method.OriginalDefinition, RootOf(block.Block));
                }
            }

            return map;
        }

        private static bool EveryBoundaryChecksGuard(
            ITypeSymbol type,
            ISymbol member,
            GuardSite guard,
            List<IMethodSymbol> boundaries,
            Dictionary<IMethodSymbol, IOperation> boundaryBlocks,
            UggCompilationState state,
            Dictionary<IMethodSymbol, MethodFacts?> factsCache)
        {
            if (TryExtractMemberTest(guard, type, member) is not { } test || boundaries.Count == 0)
            {
                return false;
            }

            foreach (var boundary in boundaries)
            {
                if (!boundaryBlocks.TryGetValue(boundary.OriginalDefinition, out var root))
                {
                    return false;
                }

                if (!factsCache.TryGetValue(boundary.OriginalDefinition, out var facts))
                {
                    facts = MethodFacts.Create(boundary, root, state.Build.IsPackable, state.Facts);
                    factsCache.Add(boundary.OriginalDefinition, facts);
                }

                if (facts is null || !facts.Converged)
                {
                    return false;
                }

                var sawCreation = false;
                if (!WalkCreations(root, initialNested: false, type, test, facts, state, ref sawCreation) || !sawCreation)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool WalkCreations(
            IOperation root,
            bool initialNested,
            ITypeSymbol type,
            MemberTest test,
            MethodFacts facts,
            UggCompilationState state,
            ref bool sawCreation)
        {
            var pending = new List<(IOperation Operation, bool Nested)> { (root, initialNested) };
            while (pending.Count > 0)
            {
                int last = pending.Count - 1;
                var (operation, nested) = pending[last];
                pending.RemoveAt(last);
                if (!CheckCreationNode(operation, ref nested, type, test, facts, state, ref sawCreation))
                {
                    return false;
                }

                PushChildrenReversed(pending, operation, nested);
            }

            return true;
        }

        private static bool CheckCreationNode(
            IOperation operation,
            ref bool nested,
            ITypeSymbol type,
            MemberTest test,
            MethodFacts facts,
            UggCompilationState state,
            ref bool sawCreation)
        {
            switch (operation)
            {
                case IAnonymousFunctionOperation or ILocalFunctionOperation:
                    nested = true;
                    break;
                case IObjectCreationOperation creation when SymbolEqualityComparer.Default.Equals(creation.Type?.OriginalDefinition, type.OriginalDefinition):
                    if (nested || !IsRefutedAtCreation(creation, test, facts, state))
                    {
                        return false;
                    }

                    sawCreation = true;
                    break;
                case IWithOperation withOp when SymbolEqualityComparer.Default.Equals(withOp.Type?.OriginalDefinition, type.OriginalDefinition):
                case ITypeParameterObjectCreationOperation when CanBeBuiltWithoutArguments(type):
                case IDefaultValueOperation { Type: { IsValueType: true } defaultType } when SymbolEqualityComparer.Default.Equals(defaultType.OriginalDefinition, type.OriginalDefinition):
                    return false;
                case IArrayCreationOperation { Type: IArrayTypeSymbol arrayType } when ElementMatches(arrayType, type):
                    return false;
                case IInvocationOperation invocation when InvocationMayCreate(invocation, type, state.Compilation):
                    return false;
                default:
                    break;
            }

            return true;
        }

        private static void PushChildrenReversed(List<(IOperation Operation, bool Nested)> pending, IOperation node, bool nested)
        {
            if (node.ChildOperations.Count == 0)
            {
                return;
            }

            int start = pending.Count;
            foreach (var child in node.ChildOperations)
            {
                pending.Add((child, nested));
            }

            for (int lo = start, hi = pending.Count - 1; lo < hi; lo++, hi--)
            {
                var temp = pending[lo];
                pending[lo] = pending[hi];
                pending[hi] = temp;
            }
        }

        private static bool ElementMatches(IArrayTypeSymbol arrayType, ITypeSymbol type)
        {
            ITypeSymbol element = arrayType.ElementType;
            while (element is IArrayTypeSymbol nested)
            {
                element = nested.ElementType;
            }

            return SymbolEqualityComparer.Default.Equals(element.OriginalDefinition, type.OriginalDefinition);
        }

        private static bool InvocationMayCreate(IInvocationOperation invocation, ITypeSymbol type, Compilation compilation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (method.MethodKind == MethodKind.Constructor
                && SymbolEqualityComparer.Default.Equals(method.ContainingType.OriginalDefinition, type.OriginalDefinition))
            {
                return true;
            }

            if (string.Equals(method.Name, "CreateInstance", StringComparison.Ordinal)
                && WellKnown.IsLibraryType(method.ContainingType, "System.Activator")
                && CanBeBuiltWithoutArguments(type))
            {
                return true;
            }

            if (UnnecessaryGuardGuard.Limits.ConfigurationTypes.LoadedType(invocation) is not { } loaded)
            {
                return false;
            }

            if (loaded is ITypeParameterSymbol)
            {
                return CanBeBuiltWithoutArguments(type);
            }

            var made = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
            Collect(loaded.OriginalDefinition, deep: true, made, compilation);
            return made.Contains(type.OriginalDefinition);
        }

        private static bool IsRefutedAtCreation(IObjectCreationOperation creation, MemberTest test, MethodFacts facts, UggCompilationState state)
        {
            if (FindAssignedValue(creation, test.Member, state) is not { } valueOp)
            {
                return false;
            }

            FactState? before = facts.FactsBefore(valueOp);
            if (before is null)
            {
                return false;
            }

            if (before.IsBottom)
            {
                return true;
            }

            return test.WantNull is { } wantNull
                ? facts.AssumeNull(before, valueOp, wantNull).IsBottom
                : facts.AssumeAgainst(before, valueOp, test.Operator, test.ConstantFact, truth: true).IsBottom;
        }

        private static IOperation? FindAssignedValue(IObjectCreationOperation creation, ISymbol member, UggCompilationState state)
        {
            if (creation.Initializer is { } initializer)
            {
                IOperation? matched = null;
                var count = 0;
                foreach (var entry in initializer.Initializers)
                {
                    if (entry is ISimpleAssignmentOperation assignment
                        && AssignedMember(assignment.Target, member) is not null)
                    {
                        matched = assignment.Value;
                        count++;
                    }
                }

                if (count > 1)
                {
                    return null;
                }

                if (count == 1)
                {
                    return matched;
                }
            }

            if (creation.Constructor is not { } constructor
                || ConstructorParameterForMember(constructor, member, state) is not { } parameter)
            {
                return null;
            }

            foreach (var argument in creation.Arguments)
            {
                if (argument.Parameter is { } argParam
                    && SymbolEqualityComparer.Default.Equals(argParam.OriginalDefinition, parameter.OriginalDefinition))
                {
                    return argument.ArgumentKind == ArgumentKind.DefaultValue ? null : argument.Value;
                }
            }

            return null;
        }

        private static IParameterSymbol? ConstructorParameterForMember(IMethodSymbol constructor, ISymbol member, UggCompilationState state)
        {
            if (constructor.ContainingType is { IsRecord: true } && RecordPrimaryParameter(constructor, member, state.Compilation) is { } recordParam)
            {
                return recordParam;
            }

            if (constructor.IsImplicitlyDeclared)
            {
                return null;
            }

            var ctorDecls = constructor.DeclarationsIn(state.Compilation);
            if (ctorDecls.Length != 1
                || ctorDecls[0].GetSyntax() is not ConstructorDeclarationSyntax syntax
                || state.GetSemanticModel(syntax.SyntaxTree).GetOperation(syntax) is not IConstructorBodyOperation { Initializer: null or { IsImplicit: true } } body
                || (body.BlockBody ?? body.ExpressionBody) is not { } block)
            {
                return null;
            }

            if (block.DescendantsAndSelf().Any(static node => node is IReturnOperation or ILabeledOperation))
            {
                return null;
            }

            ISimpleAssignmentOperation? assignment = null;
            foreach (var statement in block.Operations)
            {
                if (statement is IExpressionStatementOperation exprStmt
                    && exprStmt.Operation is ISimpleAssignmentOperation candidate
                    && candidate.Target is IMemberReferenceOperation memberRef
                    && memberRef is IFieldReferenceOperation or IPropertyReferenceOperation
                    && memberRef.Instance is IInstanceReferenceOperation inst
                    && inst.ReferenceKind == InstanceReferenceKind.ContainingTypeInstance
                    && AssignedMember(candidate.Target, member) is not null)
                {
                    assignment = candidate;
                }
            }

            if (assignment is null
                || ValidityTests.StripConversions(assignment.Value) is not IParameterReferenceOperation { Parameter: { RefKind: RefKind.None } parameter }
                || !SymbolEqualityComparer.Default.Equals(parameter.ContainingSymbol, constructor))
            {
                return null;
            }

            return CountWritesOrAliases(body, member, matchBackingField: true) == 1
                && CountWritesOrAliases(body, parameter, matchBackingField: false) == 0
                ? parameter
                : null;
        }

        private static IParameterSymbol? RecordPrimaryParameter(IMethodSymbol constructor, ISymbol member, Compilation compilation)
        {
            if (constructor.ContainingType is not { IsRecord: true } || member.DeclarationsIn(compilation) is not [var declared, ..])
            {
                return null;
            }

            SyntaxNode memberSyntax = declared.GetSyntax();
            if (memberSyntax is not ParameterSyntax)
            {
                return null;
            }

            foreach (var parameter in constructor.Parameters)
            {
                if (parameter.DeclarationsIn(compilation) is [var reference, ..])
                {
                    SyntaxNode paramSyntax = reference.GetSyntax();
                    if (ReferenceEquals(paramSyntax.SyntaxTree, memberSyntax.SyntaxTree) && paramSyntax.Span == memberSyntax.Span)
                    {
                        return parameter;
                    }
                }
            }

            return null;
        }

        private static ISymbol? AssignedMember(IOperation target, ISymbol member) =>
            target switch
            {
                IFieldReferenceOperation { Field: var field } when MatchesTargetMember(field, member) => field,
                IPropertyReferenceOperation { Property: var property } when MatchesTargetMember(property, member) => property,
                _ => null,
            };

        private static bool MatchesTargetMember(ISymbol candidate, ISymbol member) =>
            SymbolEqualityComparer.Default.Equals(candidate.OriginalDefinition, member)
            || (candidate is IFieldSymbol { AssociatedSymbol: { } property }
                && SymbolEqualityComparer.Default.Equals(property.OriginalDefinition, member));

        private static int CountWritesOrAliases(IOperation root, ISymbol target, bool matchBackingField)
        {
            var count = 0;
            foreach (var node in root.DescendantsAndSelf())
            {
                ISymbol? referenced = node switch
                {
                    IFieldReferenceOperation field => field.Field,
                    IPropertyReferenceOperation property => property.Property,
                    IParameterReferenceOperation parameter => parameter.Parameter,
                    _ => null,
                };
                if (referenced is null)
                {
                    continue;
                }

                bool matches = matchBackingField
                    ? MatchesTargetMember(referenced, target)
                    : SymbolEqualityComparer.Default.Equals(referenced.OriginalDefinition, target.OriginalDefinition);
                if (matches && IsWriteOrAlias(node))
                {
                    count++;
                }
            }

            return count;
        }

        private static bool IsWriteOrAlias(IOperation node) =>
            WriteTargets.IsTarget(node)
            || CompilationFacts.IsWriteOrAlias(node.Syntax)
            || (node.Parent is IAssignmentOperation assignment && ReferenceEquals(assignment.Target, node))
            || node.Parent is IIncrementOrDecrementOperation or IAddressOfOperation
            || node.Parent is IArgumentOperation { Parameter.RefKind: not RefKind.None };

        private static MemberTest? TryExtractMemberTest(GuardSite guard, ITypeSymbol type, ISymbol member)
        {
            if (guard.FiresWhenConditionFalse || guard.FireConditionParts.Length != 1 || TypeOfMember(member) is not { } memberType)
            {
                return null;
            }

            return ValidityTests.StripConversions(guard.FireConditionParts[0]) switch
            {
                IBinaryOperation binary => TryExtractBinaryTest(binary, type, member, memberType),
                IIsPatternOperation pattern => TryExtractPatternTest(pattern, type, member, memberType),
                _ => null,
            };
        }

        private static MemberTest? TryExtractBinaryTest(IBinaryOperation binary, ITypeSymbol type, ISymbol member, ITypeSymbol memberType)
        {
            if (binary.OperatorKind is not (BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual
                or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual
                or BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals))
            {
                return null;
            }

            BinaryOperatorKind op;
            IOperation constantOperand;
            if (MatchesMember(binary.LeftOperand, type, member)
                && SymbolEqualityComparer.Default.Equals(binary.LeftOperand.Type, memberType)
                && binary.RightOperand.ConstantValue.HasValue)
            {
                op = binary.OperatorKind;
                constantOperand = binary.RightOperand;
            }
            else if (MatchesMember(binary.RightOperand, type, member)
                && SymbolEqualityComparer.Default.Equals(binary.RightOperand.Type, memberType)
                && binary.LeftOperand.ConstantValue.HasValue)
            {
                op = FlipComparison(binary.OperatorKind);
                constantOperand = binary.LeftOperand;
            }
            else
            {
                return null;
            }

            return BuildMemberTest(member, memberType, op, constantOperand.ConstantValue.Value);
        }

        private static MemberTest? TryExtractPatternTest(IIsPatternOperation isPattern, ITypeSymbol type, ISymbol member, ITypeSymbol memberType)
        {
            if (!MatchesMember(isPattern.Value, type, member)
                || !SymbolEqualityComparer.Default.Equals(isPattern.Value.Type, memberType))
            {
                return null;
            }

            return isPattern.Pattern switch
            {
                IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } =>
                    new MemberTest(member, BinaryOperatorKind.None, ValueFact.Top, WantNull: true),
                INegatedPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } } =>
                    new MemberTest(member, BinaryOperatorKind.None, ValueFact.Top, WantNull: false),
                IRelationalPatternOperation { Value.ConstantValue: { HasValue: true, Value: { } relValue } } relational =>
                    BuildMemberTest(member, memberType, relational.OperatorKind, relValue),
                _ => null,
            };
        }

        private static MemberTest? BuildMemberTest(ISymbol member, ITypeSymbol memberType, BinaryOperatorKind op, object? constant)
        {
            if (constant is null)
            {
                return op is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals
                    ? new MemberTest(member, BinaryOperatorKind.None, ValueFact.Top, WantNull: op == BinaryOperatorKind.Equals)
                    : null;
            }

            if (FactTypes.FamilyOf(memberType) is not (FactFamily.Integer or FactFamily.Float))
            {
                return null;
            }

            ValueFact constantFact = FactEvaluator.FromConstant(memberType, constant);
            return constantFact.IsEmpty ? null : new MemberTest(member, op, constantFact, WantNull: null);
        }

        private static bool MatchesMember(IOperation operation, ITypeSymbol type, ISymbol member) =>
            ValidityTests.StripConversions(operation) switch
            {
                IFieldReferenceOperation { Field: var field, Instance: { Type: { } owner } } =>
                    SymbolEqualityComparer.Default.Equals(field.OriginalDefinition, member)
                    && SymbolEqualityComparer.Default.Equals(owner.OriginalDefinition, type.OriginalDefinition),
                IPropertyReferenceOperation { Property: var property, Instance: { Type: { } owner } } =>
                    SymbolEqualityComparer.Default.Equals(property.OriginalDefinition, member)
                    && SymbolEqualityComparer.Default.Equals(owner.OriginalDefinition, type.OriginalDefinition),
                _ => false,
            };

        private static BinaryOperatorKind FlipComparison(BinaryOperatorKind kind) =>
            kind switch
            {
                BinaryOperatorKind.LessThan => BinaryOperatorKind.GreaterThan,
                BinaryOperatorKind.LessThanOrEqual => BinaryOperatorKind.GreaterThanOrEqual,
                BinaryOperatorKind.GreaterThan => BinaryOperatorKind.LessThan,
                BinaryOperatorKind.GreaterThanOrEqual => BinaryOperatorKind.LessThanOrEqual,
                _ => kind,
            };

        private static ITypeSymbol? TypeOfMember(ISymbol member) =>
            member switch
            {
                IFieldSymbol field => field.Type,
                IPropertySymbol property => property.Type,
                _ => null,
            };

        private static IOperation RootOf(IOperation operation)
        {
            var current = operation;
            while (current.Parent is { } parent)
            {
                current = parent;
            }

            return current;
        }

        private static bool IsConstructibleFromOutside(ITypeSymbol type, bool hasInternalsVisibleTo)
        {
            if (type is not INamedTypeSymbol named
                || !FactContext.IsReachableFromOutside(named, hasInternalsVisibleTo)
                || Boundaries.IsInsideBoundary(named))
            {
                return false;
            }

            if (named.TypeKind == TypeKind.Struct)
            {
                return true;
            }

            return named.InstanceConstructors.Any(ctor =>
                !Boundaries.IsBoundary(ctor)
                && FactContext.IsReachableFromOutside(ctor, hasInternalsVisibleTo));
        }

        private readonly record struct MemberTest(ISymbol Member, BinaryOperatorKind Operator, ValueFact ConstantFact, bool? WantNull);

        private static IMethodSymbol? BoundaryOf(CreationSite creation)
        {
            var member = Boundaries.EnclosingMember(creation.Function);
            return member is not null && Boundaries.IsBoundary(member) ? member : null;
        }

        private static bool CanBeBuiltWithoutArguments(ITypeSymbol type) =>
            type is INamedTypeSymbol { TypeKind: TypeKind.Struct }
            || (type is INamedTypeSymbol named && named.InstanceConstructors.Any(c => c.Parameters.IsEmpty && c.DeclaredAccessibility != Accessibility.Private));

        // The types a creation makes: the type; for a loader also the types its properties and type arguments reach.
        private static HashSet<ITypeSymbol> MadeTypes(CreationSite creation, Compilation compilation)
        {
            var found = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
            if (creation.Type is { } type)
            {
                Collect(type.OriginalDefinition, creation.IsLoader, found, compilation);
            }

            return found;
        }

        private static void Collect(ITypeSymbol type, bool deep, HashSet<ITypeSymbol> found, Compilation compilation)
        {
            switch (type)
            {
                case IArrayTypeSymbol array when deep:
                    Collect(array.ElementType, deep, found, compilation);
                    break;
                case INamedTypeSymbol named:
                    if (!found.Add(named.OriginalDefinition) || !deep)
                    {
                        break;
                    }

                    foreach (var argument in named.TypeArguments)
                    {
                        Collect(argument.OriginalDefinition, deep, found, compilation);
                    }

                    for (var current = named; current is not null && !current.DeclarationsIn(compilation).IsEmpty; current = current.BaseType)
                    {
                        foreach (var property in current.GetMembers().OfType<IPropertySymbol>())
                        {
                            Collect(property.Type.OriginalDefinition, deep, found, compilation);
                        }
                    }

                    break;
                default:
                    break;
            }
        }

        // The readonly fields and get-only or init-only properties the guard's condition reads from a value, with its type.
        private static IEnumerable<(ISymbol Member, ITypeSymbol Type)> ImmutableMembersRead(GuardSite guard, Compilation compilation)
        {
            foreach (var part in guard.FireConditionParts)
            {
                foreach (var node in part.DescendantsAndSelf())
                {
                    switch (node)
                    {
                        case IFieldReferenceOperation { Field: { IsReadOnly: true, IsConst: false } field, Instance: { Type: { } owner } }:
                            yield return (field.OriginalDefinition, owner.OriginalDefinition);
                            break;
                        case IPropertyReferenceOperation { Property: { SetMethod: null or { IsInitOnly: true }, IsIndexer: false } property, Instance: { Type: { } owner } }
                            when IsImmutableProperty(property, compilation):
                            yield return (property.OriginalDefinition, owner.OriginalDefinition);
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        // A dll shows no private backing field, so a property declared elsewhere is not known to be one, whatever the reference.
        private static bool IsImmutableProperty(IPropertySymbol property, Compilation compilation) =>
            property.OriginalDefinition is { ContainingType: { } owner } definition
            && definition.IsDeclaredIn(compilation)
            && owner.GetMembers().OfType<IFieldSymbol>().Any(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, definition));
    }
}
