using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// Which code can read a readonly field or get-only or init-only auto-property before it is written: code a base constructor's
    /// virtual call reaches, code called in the constructor or an initializer ahead of the write, anything once `this` is handed
    /// out there, the static twins, and a finalizer, which also runs when the constructor threw.
    /// </summary>
    internal sealed partial class CompilationFacts
    {
        private readonly ConcurrentDictionary<ISymbol, EarlyReaders> _earlyReaders = new(SymbolEqualityComparer.Default);

        /// <summary>The fact as <paramref name="reader"/> may find it: joined with the default where it can run before the write.</summary>
        internal ValueFact AsReadBy(IMethodSymbol reader, ISymbol member, ValueFact fact)
        {
            if (!MayReadBeforeSet(reader, member.OriginalDefinition))
            {
                return fact;
            }

            ITypeSymbol type = member is IFieldSymbol field ? field.Type : ((IPropertySymbol)member).Type;
            SolveReceipt.NoteUncacheable();
            return fact.Join(DefaultValue(type, FactTypes.TopOfExpression(type)));
        }

        private bool MayReadBeforeSet(IMethodSymbol reader, ISymbol member)
        {
            bool writtenOnce = member switch
            {
                IFieldSymbol field => field.IsReadOnly && !field.IsConst,
                IPropertySymbol property => TrackedValue.BackingFieldOf(property) is not null,
                _ => false,
            };
            INamedTypeSymbol owner = member.ContainingType;

            // A contract's fact holds only where StartsWithin found no early reader. A constructor of the type is solved in order.
            if (!writtenOnce
                || owner.TypeKind != TypeKind.Class
                || member.DeclaringSyntaxReferences.IsEmpty
                || !ContractFactOf(member).SameAs(ValueFact.Top)
                || (reader.MethodKind is MethodKind.Constructor or MethodKind.StaticConstructor && IsOrDerivesFrom(reader.ContainingType, owner)))
            {
                return false;
            }

            // A referenced project's constructors can't be read here: the member may be read before it is set.
            if (member.DeclaringSyntaxReferences.Any(reference => !_compilation.ContainsSyntaxTree(reference.SyntaxTree)))
            {
                return true;
            }

            EarlyReaders early = _earlyReaders.GetOrAdd(member, FindEarlyReaders);
            foreach ((SyntaxTree tree, Microsoft.CodeAnalysis.Text.TextSpan span) in early.Walked)
            {
                Footprint.Current?.Read(tree, span, removed: null);
            }

            if (early.Everything)
            {
                return true;
            }

            for (ISymbol? current = reader; current is IMethodSymbol method; current = method.ContainingSymbol)
            {
                if (early.Methods.Contains(method.OriginalDefinition))
                {
                    return true;
                }
            }

            // A lambda or local function written where the member is not yet set.
            return reader.DeclaringSyntaxReferences.Any(reference =>
                early.Regions.Any(region => region.Tree == reference.SyntaxTree && region.Span.Contains(reference.Span)));
        }

        private EarlyReaders FindEarlyReaders(ISymbol member)
        {
            var found = new EarlyReaders();
            INamedTypeSymbol owner = member.ContainingType;
            SyntaxNode? declaration = member.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax();
            bool initialized = declaration is VariableDeclaratorSyntax { Initializer: not null } or PropertyDeclarationSyntax { Initializer: not null };
            var writes = new List<(SyntaxNode Constructor, int End)>();
            foreach (IMethodSymbol constructor in member.IsStatic ? owner.StaticConstructors : owner.InstanceConstructors)
            {
                if (constructor.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is ConstructorDeclarationSyntax body
                    && LastWrite(body, member) is { } end)
                {
                    writes.Add((body, end));
                }
            }

            if (!initialized && writes.Count == 0)
            {
                return found;
            }

            if (member.IsStatic)
            {
                FindStaticEarlyReaders(found, member, declaration ?? throw new System.Diagnostics.UnreachableException("A member without source returns above."), initialized, writes);
                return found;
            }

            // A finalizer runs on an object whose constructor or initializer threw.
            foreach (IMethodSymbol finalizer in FinalizersRunOn(owner))
            {
                Run(found, finalizer, isStatic: false);
            }

            Drain(found, owner);

            // Initializers run ahead of every constructor, the base ones included: only the finalizer can find the member unset.
            if (writes.Count == 0)
            {
                return found;
            }

            foreach ((SyntaxNode constructor, int end) in writes)
            {
                WalkEarly(found, owner, constructor, end, isStatic: false);
            }

            WalkBaseConstructors(found, owner);

            return found;
        }

        // The base constructors run ahead of the body that writes the member.
        private void WalkBaseConstructors(EarlyReaders found, INamedTypeSymbol owner)
        {
            for (INamedTypeSymbol? type = owner.BaseType; type is not null && type.SpecialType is not (SpecialType.System_Object or SpecialType.System_ValueType); type = type.BaseType)
            {
                if (type.DeclaringSyntaxReferences.IsEmpty
                    || type.DeclaringSyntaxReferences.Any(reference => !_compilation.ContainsSyntaxTree(reference.SyntaxTree)))
                {
                    RunOverridesOfLibraries(found, owner);
                    Drain(found, owner);
                    continue;
                }

                foreach (SyntaxReference reference in type.InstanceConstructors.SelectMany(static constructor => constructor.DeclaringSyntaxReferences))
                {
                    if (reference.GetSyntax() is ConstructorDeclarationSyntax body)
                    {
                        WalkEarly(found, owner, body, int.MaxValue, isStatic: false);
                    }
                }
            }
        }

        // The static initializers that run ahead of the write, and the static constructor up to it.
        private void FindStaticEarlyReaders(EarlyReaders found, ISymbol member, SyntaxNode own, bool initialized, List<(SyntaxNode Constructor, int End)> writes)
        {
            INamedTypeSymbol owner = member.ContainingType;
            foreach (SyntaxReference reference in owner.DeclaringSyntaxReferences)
            {
                if (reference.GetSyntax() is not TypeDeclarationSyntax declaration)
                {
                    continue;
                }

                foreach (MemberDeclarationSyntax held in declaration.Members.Where(static held => held.Modifiers.Any(SyntaxKind.StaticKeyword)))
                {
                    IEnumerable<EqualsValueClauseSyntax?> initializers = held switch
                    {
                        FieldDeclarationSyntax field => field.Declaration.Variables.Select(static variable => variable.Initializer),
                        PropertyDeclarationSyntax property => new[] { property.Initializer },
                        _ => Enumerable.Empty<EqualsValueClauseSyntax?>(),
                    };
                    foreach (EqualsValueClauseSyntax initializer in initializers.OfType<EqualsValueClauseSyntax>())
                    {
                        // After the write: an initializer later in the same file, where no static constructor writes. Every other one, in any file, counts.
                        bool later = writes.Count == 0 && initialized && own.SyntaxTree == initializer.SyntaxTree && initializer.SpanStart >= own.SpanStart;
                        if (!later)
                        {
                            WalkEarly(found, owner, initializer, int.MaxValue, isStatic: true);
                        }
                    }
                }
            }

            foreach ((SyntaxNode constructor, int end) in writes)
            {
                WalkEarly(found, owner, constructor, end, isStatic: true);
            }
        }

        // Where the constructor's last assignment of the member ends; null when it has none.
        private int? LastWrite(ConstructorDeclarationSyntax constructor, ISymbol member)
        {
            SemanticModel model = CompilationModels.Of(_compilation, constructor.SyntaxTree);
            return constructor.DescendantNodes()
                .OfType<IdentifierNameSyntax>()
                .Where(name => IsWriteOrAlias(name) && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol?.OriginalDefinition, member))
                .Select(static name => (int?)(name.FirstAncestorOrSelf<ExpressionStatementSyntax>()?.Span.End ?? name.Span.End))
                .Max();
        }

        // What the code of a region that starts ahead of `end` runs, and whether it lets `this` out.
        private void WalkEarly(EarlyReaders found, INamedTypeSymbol owner, SyntaxNode region, int end, bool isStatic)
        {
            ReadRegion(found, owner, region, end, isStatic);
            Drain(found, owner);
        }

        // Reads what has been run, and what that runs in turn, from a stack of its own: a long chain of calls takes no thread stack.
        private void Drain(EarlyReaders found, INamedTypeSymbol owner)
        {
            while (found.Pending.Count > 0)
            {
                (ISymbol called, bool calledStatically) = found.Pending.Pop();
                Enter(found, owner, called, calledStatically);
            }
        }

        private void ReadRegion(EarlyReaders found, INamedTypeSymbol owner, SyntaxNode region, int end, bool isStatic)
        {
            SemanticModel model = CompilationModels.Of(_compilation, region.SyntaxTree);
            var span = Microsoft.CodeAnalysis.Text.TextSpan.FromBounds(region.SpanStart, System.Math.Min(end, region.Span.End));
            found.Walked.Add((region.SyntaxTree, region.Span));
            found.Regions.Add((region.SyntaxTree, span));
            foreach (SyntaxNode node in region.DescendantNodesAndSelf().Where(node => node.SpanStart < end))
            {
                if (!isStatic && node is ThisExpressionSyntax self && self.Parent is not MemberAccessExpressionSyntax)
                {
                    found.Everything = true;
                }

                if (isStatic && node is BaseObjectCreationExpressionSyntax && model.GetSymbolInfo(node).Symbol is IMethodSymbol made)
                {
                    Run(found, made, isStatic);
                }

                if (node is SimpleNameSyntax name && model.GetSymbolInfo(name).Symbol is { } named)
                {
                    RunNamed(found, owner, model, name, named, isStatic);
                }
            }
        }

        private void RunNamed(EarlyReaders found, INamedTypeSymbol owner, SemanticModel model, SimpleNameSyntax name, ISymbol named, bool isStatic)
        {
            if (named is IMethodSymbol { MethodKind: MethodKind.LocalFunction })
            {
                Run(found, named, isStatic);
                return;
            }

            if (isStatic)
            {
                if (named is IPropertySymbol or IMethodSymbol { MethodKind: MethodKind.Ordinary or MethodKind.ReducedExtension })
                {
                    Run(found, named, isStatic);
                }

                return;
            }

            // An extension method called on `this` is handed the object.
            if (named is IMethodSymbol { MethodKind: MethodKind.ReducedExtension }
                && name.Parent is MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax })
            {
                found.Everything = true;
            }

            if (CalledOnTheObject(model, name) is not { } called)
            {
                return;
            }

            // A library's own method on the object can call back only what overrides something of a library.
            if (called.DeclaringSyntaxReferences.IsEmpty && !called.IsVirtual && !called.IsAbstract)
            {
                if (called.ContainingType.SpecialType != SpecialType.System_Object && !called.IsImplicitlyDeclared)
                {
                    RunOverridesOfLibraries(found, owner);
                }

                return;
            }

            Run(found, called, isStatic);
        }

        private void RunOverridesOfLibraries(EarlyReaders found, INamedTypeSymbol owner)
        {
            foreach (ISymbol member in SourceNamedTypes().Where(type => IsOrDerivesFrom(type, owner)).SelectMany(static type => type.GetMembers()))
            {
                ISymbol? slot = member;
                while (Overridden(slot) is { } overridden)
                {
                    slot = overridden;
                }

                if (!ReferenceEquals(slot, member)
                    && slot is { ContainingType.SpecialType: not (SpecialType.System_Object or SpecialType.System_ValueType) }
                    && (slot.DeclaringSyntaxReferences.IsEmpty
                        || slot.DeclaringSyntaxReferences.Any(reference => !_compilation.ContainsSyntaxTree(reference.SyntaxTree))))
                {
                    Run(found, member, isStatic: false);
                }
            }
        }

        private static ISymbol? Overridden(ISymbol? member) =>
            member switch
            {
                IMethodSymbol method => method.OverriddenMethod,
                IPropertySymbol property => property.OverriddenProperty,
                _ => null,
            };

        // Marks the member's bodies as early and walks them, its overrides too.
        private static void Run(EarlyReaders found, ISymbol called, bool isStatic)
        {
            if (found.Followed.Add(called.OriginalDefinition))
            {
                found.Pending.Push((called, isStatic));
            }
        }

        private void Enter(EarlyReaders found, INamedTypeSymbol owner, ISymbol called, bool isStatic)
        {
            if (called is IPropertySymbol property)
            {
                foreach (IMethodSymbol accessor in new[] { property.GetMethod, property.SetMethod }.OfType<IMethodSymbol>())
                {
                    _ = found.Methods.Add(accessor.OriginalDefinition);
                }
            }
            else if (called is IMethodSymbol method)
            {
                _ = found.Methods.Add(method.OriginalDefinition);
            }

            foreach (SyntaxReference reference in called.OriginalDefinition.DeclaringSyntaxReferences)
            {
                // A referenced project's body can't be read here: like a library's, it can call back what overrides it.
                if (!_compilation.ContainsSyntaxTree(reference.SyntaxTree))
                {
                    RunOverridesOfLibraries(found, owner);
                    continue;
                }

                ReadRegion(found, owner, reference.GetSyntax(), int.MaxValue, isStatic);
            }

            if (called.IsVirtual || called.IsAbstract || called.IsOverride)
            {
                foreach (ISymbol other in SourceNamedTypes()
                    .Where(type => IsOrDerivesFrom(type, called.ContainingType))
                    .SelectMany(type => type.GetMembers(called.Name))
                    .Where(static other => other.IsOverride))
                {
                    Run(found, other, isStatic);
                }
            }
        }

        private sealed class EarlyReaders
        {
            public bool Everything { get; set; }

            public HashSet<ISymbol> Methods { get; } = new(SymbolEqualityComparer.Default);

            public HashSet<ISymbol> Followed { get; } = new(SymbolEqualityComparer.Default);

            // Followed and not yet read.
            public Stack<(ISymbol Called, bool IsStatic)> Pending { get; } = new();

            public List<(SyntaxTree Tree, Microsoft.CodeAnalysis.Text.TextSpan Span)> Regions { get; } = new();

            public List<(SyntaxTree Tree, Microsoft.CodeAnalysis.Text.TextSpan Span)> Walked { get; } = new();
        }
    }
}
