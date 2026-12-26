using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Owner rule (20 Dec, via Overwatch 18:59Z and the 21 Dec ruling on the report helper): inside an analyzer callback, its output is the
    /// diagnostics it reports through <c>ReportDiagnostic</c> on the context it is given. A skip whose bypassed code only reports (directly or
    /// through callees followed to their end) is the filter shape, not a narrowing: the element that is passed over reports nothing, and
    /// nothing else is lost. Only what the bypassed code WRITES matters: its writes go only to ReportDiagnostic on a context, to locals, or to
    /// private fields whose every reference, read and write, is inside the code that was followed, and which no reflection route in the
    /// analysed code can reach. Everything is identified by symbol, no name is compared.
    /// </summary>
    internal static class ReportOnlyBypass
    {
        private static readonly string[] ContextTypes =
        {
            "Microsoft.CodeAnalysis.Diagnostics.SymbolAnalysisContext",
            "Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext",
            "Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext",
            "Microsoft.CodeAnalysis.Diagnostics.CodeBlockAnalysisContext",
            "Microsoft.CodeAnalysis.Diagnostics.SyntaxNodeAnalysisContext",
            "Microsoft.CodeAnalysis.Diagnostics.SyntaxTreeAnalysisContext",
            "Microsoft.CodeAnalysis.Diagnostics.SemanticModelAnalysisContext",
            "Microsoft.CodeAnalysis.Diagnostics.CompilationAnalysisContext",
            "Microsoft.CodeAnalysis.Diagnostics.AdditionalFileAnalysisContext",
        };

        /// <summary>True when the code the guard bypasses only reports diagnostics built from the element the guard tests.</summary>
        internal static bool OnlyReports(IConditionalOperation guard, IReadOnlyList<IOperation> region) => Explain(guard, region).Reports;

        /// <summary>The answer of <see cref="OnlyReports"/> with the reason when it is no.</summary>
        internal static (bool Reports, string Why) Explain(IConditionalOperation guard, IReadOnlyList<IOperation> region)
        {
            if (region.Count == 0 || guard.SemanticModel?.Compilation is not { } compilation)
            {
                return (false, "no region or no semantic model");
            }

            if (ExitsRegisteredContextCallbackDirectly(compilation, guard))
            {
                return (false, "returns from a registered analyzer context callback");
            }

            var walk = new Walk(compilation);
            foreach (var root in region)
            {
                if (!walk.Visit(root))
                {
                    return (false, "other work: " + walk.Why);
                }
            }

            if (!walk.Reported)
            {
                return (false, "no ReportDiagnostic on a context reached");
            }

            if (!UsesElement(guard, region))
            {
                return (false, "the element is not used");
            }

            return walk.FieldsAreOnlyUsedInside() ? (true, string.Empty) : (false, "a written field is used elsewhere or reachable by reflection: " + walk.Why);
        }

        // The element the skip is about: what the guard's condition reads, and the variables of the loops it sits in.
        private static bool UsesElement(IConditionalOperation guard, IReadOnlyList<IOperation> region)
        {
            var element = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (var node in guard.Condition.DescendantsAndSelf())
            {
                if (SymbolOf(node) is { } symbol)
                {
                    element.Add(symbol);
                }
            }

            for (var current = guard.Parent; current is not null and not (IAnonymousFunctionOperation or ILocalFunctionOperation); current = current.Parent)
            {
                var locals = current switch
                {
                    IForEachLoopOperation forEach => forEach.Locals,
                    IForLoopOperation forLoop => forLoop.Locals,
                    _ => default,
                };
                foreach (var local in locals.IsDefault ? System.Linq.Enumerable.Empty<ILocalSymbol>() : locals)
                {
                    element.Add(local);
                }
            }

            return region.Any(root => root.DescendantsAndSelf().Any(node => SymbolOf(node) is { } symbol && element.Contains(symbol)));
        }

        private static ISymbol? SymbolOf(IOperation operation) => operation switch
        {
            ILocalReferenceOperation local => local.Local,
            IParameterReferenceOperation parameter => parameter.Parameter,
            IFieldReferenceOperation field => field.Field,
            IPropertyReferenceOperation property => property.Property,
            _ => null,
        };

        private static bool ExitsRegisteredContextCallbackDirectly(Compilation compilation, IConditionalOperation guard)
        {
            if (guard.SemanticModel?.GetEnclosingSymbol(guard.Syntax.SpanStart) is not IMethodSymbol method
                || !method.Parameters.Any(p => IsAnalysisContextType(compilation, p.Type)))
            {
                return false;
            }

            return BranchReturnsFromMethod(guard.WhenTrue) || (guard.WhenFalse is not null && BranchReturnsFromMethod(guard.WhenFalse));
        }

        private static bool BranchReturnsFromMethod(IOperation branch) =>
            branch switch
            {
                IReturnOperation { Kind: OperationKind.Return } => true,
                IBlockOperation { Operations: { Length: > 0 } ops } => ops[ops.Length - 1] is IReturnOperation { Kind: OperationKind.Return },
                _ => false,
            };

        private static bool IsAnalysisContextType(Compilation compilation, ITypeSymbol type)
        {
            foreach (var typeName in ContextTypes)
            {
                if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, typeName) is { } ctxType
                    && SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, ctxType))
                {
                    return true;
                }
            }

            return false;
        }

        private sealed class Walk
        {
            private readonly Compilation _compilation;
            private readonly HashSet<IMethodSymbol> _followed = new(SymbolEqualityComparer.Default);
            private readonly HashSet<IFieldSymbol> _written = new(SymbolEqualityComparer.Default);
            private readonly List<SyntaxNode> _followedSyntax = new();
            private bool _inCallee;

            public Walk(Compilation compilation) => _compilation = compilation;

            public bool Reported { get; private set; }

            public string Why { get; private set; } = string.Empty;

            public bool Visit(IOperation root)
            {
                var pending = new List<IOperation> { root };
                while (pending.Count > 0)
                {
                    int last = pending.Count - 1;
                    var node = pending[last];
                    pending.RemoveAt(last);
                    if (!NodeIsReportOnly(node))
                    {
                        return false;
                    }

                    if (node.ChildOperations.Count > 0)
                    {
                        PushNonFunctionChildrenReversed(pending, node);
                    }
                }

                return true;
            }

            private static void PushNonFunctionChildrenReversed(List<IOperation> pending, IOperation node)
            {
                int start = pending.Count;
                foreach (var child in node.ChildOperations)
                {
                    if (child is not (IAnonymousFunctionOperation or ILocalFunctionOperation))
                    {
                        pending.Add(child);
                    }
                }

                for (int lo = start, hi = pending.Count - 1; lo < hi; lo++, hi--)
                {
                    var temp = pending[lo];
                    pending[lo] = pending[hi];
                    pending[hi] = temp;
                }
            }

            // Every written field is private, is referenced only inside the code that was followed, and no reflection route reaches it.
            public bool FieldsAreOnlyUsedInside()
            {
                foreach (var field in _written)
                {
                    if (field.DeclaredAccessibility != Accessibility.Private || field.ContainingType is not { } owner || ReflectionReaches(owner))
                    {
                        Why = field.Name + ": not private or reflection reaches the type";
                        return false;
                    }

                    foreach (var tree in owner.DeclarationsIn(_compilation).Select(reference => reference.SyntaxTree).Distinct())
                    {
                        if (!_compilation.ContainsSyntaxTree(tree))
                        {
                            Why = field.Name + ": containing type syntax tree is outside compilation";
                            return false;
                        }

                        var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(_compilation, tree);
                        foreach (var reference in tree.GetRoot().DescendantNodes())
                        {
                            if (model.GetOperation(reference) is IFieldReferenceOperation use
                                && SymbolEqualityComparer.Default.Equals(use.Field, field)
                                && !_followedSyntax.Any(followed => followed.SyntaxTree == reference.SyntaxTree && followed.Span.Contains(reference.Span)))
                            {
                                Why = field.Name + " is referenced outside the followed code: " + reference.Parent?.ToString().Split('\n')[0];
                                return false;
                            }
                        }
                    }
                }

                return true;
            }

            private bool NodeIsReportOnly(IOperation node)
            {
                var ok = NodeIsReportOnlyCore(node);
                if (!ok && Why.Length == 0)
                {
                    Why = node.Kind + ": " + node.Syntax.ToString().Split('\n')[0].Trim();
                }

                return ok;
            }

            private bool NodeIsReportOnlyCore(IOperation node)
            {
                switch (node)
                {
                    case IInvocationOperation call:
                        return CallIsReportOnly(call);
                    case { Kind: OperationKind.Invocation }:
                        return DelegateCallIsReportOnly(node);
                    case IAssignmentOperation or IIncrementOrDecrementOperation:
                        return WriteTargets.AssignedBy(node).All(TargetIsWritable);
                    case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } byReference:
                        return TargetIsWritable(byReference.Value);
                    case IThrowOperation or IAwaitOperation:
                        return false;
                    default:
                        return true;
                }
            }

            private bool TargetIsWritable(IOperation target)
            {
                var stripped = target;
                while (stripped is IConversionOperation or IParenthesizedOperation or IArrayElementReferenceOperation)
                {
                    stripped = stripped switch
                    {
                        IConversionOperation conversion => conversion.Operand,
                        IParenthesizedOperation parenthesized => parenthesized.Operand,
                        _ => ((IArrayElementReferenceOperation)stripped).ArrayReference,
                    };
                }

                switch (stripped)
                {
                    case ILocalReferenceOperation or IDiscardOperation:
                        return true;
                    case IFieldReferenceOperation field when _inCallee:
                        _written.Add(field.Field);
                        return true;
                    default:
                        return false;
                }
            }

            private bool CallIsReportOnly(IInvocationOperation call)
            {
                var method = call.TargetMethod;
                if (IsContextReport(method) || IsContextReportDelegateCall(call))
                {
                    Reported = true;
                    return true;
                }

                var declared = method.OriginalDefinition;
                if (declared.DeclarationsIn(_compilation).IsEmpty)
                {
                    if (IsContextRegistration(method))
                    {
                        Why = "registers an analyzer action: " + method.Name;
                        return false;
                    }

                    // A method of a referenced assembly writes no field of the analysed code, except through a by-reference argument (checked on the argument)
                    // and except the field it is called on: a set's Add, a list's Add writes that field.
                    if (call.Instance is { } receiver && StripToField(receiver) is { } field && !field.DeclarationsIn(_compilation).IsEmpty && !method.IsReadOnly && method.ContainingType.IsReferenceType)
                    {
                        if (!_inCallee)
                        {
                            return false;
                        }

                        _written.Add(field);
                    }

                    return true;
                }

                // A call through an interface of this compilation runs one of its implementations: every one is followed. That holds only when no
                // implementation can live outside the compilation: an interface that code of another assembly can see declines.
                if (declared.ContainingType.TypeKind == TypeKind.Interface)
                {
                    if (!IsSealedOffInterface(declared.ContainingType))
                    {
                        Why = "the interface can be implemented outside this compilation: " + declared.ContainingType.Name;
                        return false;
                    }

                    var implementations = ImplementationsOf(declared);
                    return implementations.Count > 0 && implementations.All(Follow);
                }

                return Follow(declared);
            }

            private bool Follow(IMethodSymbol declared)
            {
                if (!_followed.Add(declared))
                {
                    return true;
                }

                foreach (var reference in declared.DeclarationsIn(_compilation))
                {
                    var syntax = reference.GetSyntax();
                    if (!_compilation.ContainsSyntaxTree(syntax.SyntaxTree))
                    {
                        Why = "unresolvable or empty method body: " + declared.Name;
                        return false;
                    }

                    var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(_compilation, syntax.SyntaxTree);
                    if (model.GetOperation(syntax) is not { } body || IsEmptyMethodBody(body))
                    {
                        Why = "unresolvable or empty method body: " + declared.Name;
                        return false;
                    }

                    _followedSyntax.Add(syntax);
                    var wasInCallee = _inCallee;
                    _inCallee = true;
                    var ok = DeepStack.HasSufficientExecutionStack()
                        ? Visit(body)
                        : DeepStack.RunOnSufficientStack(() => Visit(body));
                    if (!ok)
                    {
                        _inCallee = wasInCallee;
                        return false;
                    }

                    _inCallee = wasInCallee;
                }

                return true;
            }

            // The interface cannot be seen from another assembly: private (or private protected) at any level of its containing types, or
            // internal at the first level that is not public, and no other assembly is let in to the internals (InternalsVisibleTo).
            private bool IsSealedOffInterface(INamedTypeSymbol type)
            {
                var internalsShared = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_compilation, "System.Runtime.CompilerServices.InternalsVisibleToAttribute") is { } shared
                    && _compilation.Assembly.GetAttributes().Any(attribute => SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, shared));
                for (INamedTypeSymbol? current = type; current is not null; current = current.ContainingType)
                {
                    switch (current.DeclaredAccessibility)
                    {
                        case Accessibility.Private or Accessibility.ProtectedAndInternal:
                            return true;
                        case Accessibility.Internal:
                            return !internalsShared;
                        default:
                            break;
                    }
                }

                return false;
            }

            private List<IMethodSymbol> ImplementationsOf(IMethodSymbol interfaceMethod)
            {
                var found = new List<IMethodSymbol>();
                foreach (var type in Implementers.GetValue(_compilation, static key => new Lazy<ILookup<ISymbol, INamedTypeSymbol>>(() => ReadImplementers(key))).Value[interfaceMethod.ContainingType.OriginalDefinition])
                {
                    if (type.FindImplementationForInterfaceMember(interfaceMethod) is IMethodSymbol implementation
                        && !implementation.DeclarationsIn(_compilation).IsEmpty)
                    {
                        found.Add(implementation.OriginalDefinition);
                    }
                }

                return found;
            }

            private static readonly ConditionalWeakTable<Compilation, Lazy<ILookup<ISymbol, INamedTypeSymbol>>> Implementers = new();

            // The classes and structs of the analysed code by the interfaces they have, read once per compilation.
            private static ILookup<ISymbol, INamedTypeSymbol> ReadImplementers(Compilation compilation)
            {
                var types = new List<INamedTypeSymbol>();
                var pending = new Stack<INamespaceOrTypeSymbol>();
                pending.Push(compilation.Assembly.GlobalNamespace);
                while (pending.Count > 0)
                {
                    foreach (var member in pending.Pop().GetMembers().OfType<INamespaceOrTypeSymbol>())
                    {
                        pending.Push(member);
                        if (member is INamedTypeSymbol { TypeKind: TypeKind.Class or TypeKind.Struct } type)
                        {
                            types.Add(type);
                        }
                    }
                }

                return types
                    .SelectMany(type => type.AllInterfaces.Select(contract => contract.OriginalDefinition).Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default).Select(contract => (Contract: contract, Type: type)))
                    .ToLookup(pair => (ISymbol)pair.Contract, pair => pair.Type, SymbolEqualityComparer.Default);
            }

            private static IFieldSymbol? StripToField(IOperation operation)
            {
                var current = operation;
                while (current is IConversionOperation or IParenthesizedOperation)
                {
                    current = current is IConversionOperation conversion ? conversion.Operand : ((IParenthesizedOperation)current).Operand;
                }

                return current is IFieldReferenceOperation reference ? reference.Field : null;
            }

            private static bool IsEmptyMethodBody(IOperation body) =>
                body switch
                {
                    IMethodBodyOperation { BlockBody: { Operations.IsEmpty: true }, ExpressionBody: null } => true,
                    IBlockOperation { Operations.IsEmpty: true } => true,
                    _ => false,
                };

            private bool IsContextRegistration(IMethodSymbol method)
            {
                var owner = method.ContainingType?.OriginalDefinition;
                if (owner is null)
                {
                    return false;
                }

                string[] startContexts =
                {
                    "Microsoft.CodeAnalysis.Diagnostics.AnalysisContext",
                    "Microsoft.CodeAnalysis.Diagnostics.CompilationStartAnalysisContext",
                    "Microsoft.CodeAnalysis.Diagnostics.CodeBlockStartAnalysisContext`1",
                    "Microsoft.CodeAnalysis.Diagnostics.OperationBlockStartAnalysisContext",
                };
                foreach (var name in startContexts)
                {
                    if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_compilation, name) is { } ctxType
                        && SymbolEqualityComparer.Default.Equals(owner, ctxType))
                    {
                        return true;
                    }
                }

                return false;
            }

            private bool DelegateCallIsReportOnly(IOperation call)
            {
                IOperation? target = call.ChildOperations.FirstOrDefault();
                while (target is IConversionOperation conv)
                {
                    target = conv.Operand;
                }

                if (target is IParameterReferenceOperation { Parameter: var param }
                    && IsContextReportDelegateParameter(param, new HashSet<IParameterSymbol>(SymbolEqualityComparer.Default)))
                {
                    Reported = true;
                    return true;
                }

                return false;
            }

            private bool IsContextReportDelegateCall(IInvocationOperation call) =>
                call.TargetMethod.MethodKind == MethodKind.DelegateInvoke
                && call.Instance is IParameterReferenceOperation { Parameter: var param }
                && IsContextReportDelegateParameter(param, new HashSet<IParameterSymbol>(SymbolEqualityComparer.Default));

            private bool IsContextReportDelegateParameter(IParameterSymbol parameter, HashSet<IParameterSymbol> visited)
            {
                IParameterSymbol original = parameter.OriginalDefinition;
                if (!visited.Add(original)
                    || parameter.ContainingSymbol is not IMethodSymbol { DeclaredAccessibility: Accessibility.Private } ownerMethod
                    || ownerMethod.ContainingType is not { } ownerType)
                {
                    return false;
                }

                try
                {
                    bool sawCall = false;
                    foreach (SyntaxTree tree in ownerType.DeclarationsIn(_compilation).Select(static r => r.SyntaxTree).Distinct())
                    {
                        if (!_compilation.ContainsSyntaxTree(tree))
                        {
                            return false;
                        }

                        SemanticModel model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(_compilation, tree);
                        foreach (SyntaxNode node in tree.GetRoot().DescendantNodes())
                        {
                            if (model.GetOperation(node) is IInvocationOperation inv
                                && SymbolEqualityComparer.Default.Equals(inv.TargetMethod.OriginalDefinition, ownerMethod.OriginalDefinition))
                            {
                                sawCall = true;
                                IArgumentOperation? arg = inv.Arguments.FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.Parameter?.OriginalDefinition, original));
                                if (arg is null || !IsContextReportDelegateArgument(arg.Value, visited))
                                {
                                    return false;
                                }
                            }
                        }
                    }

                    return sawCall;
                }
                finally
                {
                    visited.Remove(original);
                }
            }

            private bool IsContextReportDelegateArgument(IOperation argValue, HashSet<IParameterSymbol> visited)
            {
                IOperation unwrapped = argValue;
                while (unwrapped is IConversionOperation conv)
                {
                    unwrapped = conv.Operand;
                }

                if (unwrapped is IDelegateCreationOperation del)
                {
                    unwrapped = del.Target;
                }

                return unwrapped switch
                {
                    IMethodReferenceOperation methodRef => IsContextReport(methodRef.Method),
                    IParameterReferenceOperation paramRef => IsContextReportDelegateParameter(paramRef.Parameter, visited),
                    _ => false,
                };
            }

            private bool IsContextReport(IMethodSymbol method)
            {
                var original = method.OriginalDefinition;
                foreach (var typeName in ContextTypes)
                {
                    if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_compilation, typeName) is { } type
                        && type.GetMembers(nameof(Microsoft.CodeAnalysis.Diagnostics.SymbolAnalysisContext.ReportDiagnostic)).OfType<IMethodSymbol>().Any(member => SymbolEqualityComparer.Default.Equals(member, original)))
                    {
                        return true;
                    }
                }

                return false;
            }

            // The type's code looks a field up by reflection: a call of a method of System.Type or of a type of System.Reflection.
            private bool ReflectionReaches(INamedTypeSymbol owner)
            {
                var reflection = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_compilation, "System.Reflection.FieldInfo")?.ContainingNamespace;
                var systemType = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_compilation, "System.Type");
                foreach (var tree in owner.DeclarationsIn(_compilation).Select(reference => reference.SyntaxTree).Distinct())
                {
                    if (!_compilation.ContainsSyntaxTree(tree))
                    {
                        return true;
                    }

                    var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(_compilation, tree);
                    foreach (var syntax in tree.GetRoot().DescendantNodes())
                    {
                        if (model.GetOperation(syntax) is IInvocationOperation call
                            && (SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType, systemType)
                                || (reflection is not null && SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType.ContainingNamespace, reflection))))
                        {
                            return true;
                        }
                    }
                }

                return false;
            }
        }
    }
}
