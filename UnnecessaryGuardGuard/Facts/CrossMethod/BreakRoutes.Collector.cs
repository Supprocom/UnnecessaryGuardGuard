using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class BreakRoutes
    {
        /// <summary>The namespaces whose attributes mark a type as deserializable by other code, and whose methods deserialize.</summary>
        private static readonly string[] DeserializerNamespaces =
        {
            "System.Text.Json",
            "System.Net.Http.Json",
            "System.Runtime.Serialization",
            "System.Xml.Serialization",
        };

        /// <summary>The namespaces of the starts: a call into them with a delegate argument starts that delegate.</summary>
        private static readonly string[] StartNamespaces =
        {
            "System.Threading",
            "System.Timers",
        };

        private static string NamespaceOf(ISymbol? symbol) =>
            symbol?.ContainingNamespace is { IsGlobalNamespace: false } ns ? ns.ToDisplayString() : string.Empty;

        private static bool Under(string ns, string root) =>
            string.Equals(ns, root, StringComparison.Ordinal) || ns.StartsWith(root + ".", StringComparison.Ordinal);

        private static bool UnderAny(string ns, string[] roots) => roots.Any(root => Under(ns, root));

        private static string FullName(INamedTypeSymbol type)
        {
            string ns = NamespaceOf(type);
            string outer = type.ContainingType is { } owner ? FullName(owner) : ns;
            return outer.Length == 0 ? type.Name : outer + "." + type.Name;
        }


        // What ConfigureAwait returns: the configured awaitable of a task, a value task, an async enumerable or an async disposable.
        private static bool IsConfiguredAwaitable(ITypeSymbol returnType, Compilation? compilation) =>
            Engine.WellKnown.IsType(
                returnType,
                compilation,
                "System.Runtime.CompilerServices.ConfiguredTaskAwaitable",
                "System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1",
                "System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable",
                "System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1",
                "System.Runtime.CompilerServices.ConfiguredCancelableAsyncEnumerable`1",
                "System.Runtime.CompilerServices.ConfiguredAsyncDisposable");

        private static IOperation Strip(IOperation operation)
        {
            IOperation current = operation;
            while (true)
            {
                switch (current)
                {
                    case IConversionOperation conversion:
                        current = conversion.Operand;
                        break;
                    case IParenthesizedOperation parenthesized:
                        current = parenthesized.Operand;
                        break;
                    default:
                        return current;
                }
            }
        }

        private static IOperation StripDelegate(IOperation operation)
        {
            IOperation current = Strip(operation);
            while (current is IDelegateCreationOperation creation)
            {
                current = Strip(creation.Target);
            }

            return current;
        }

        /// <summary>Gathers the routes while <see cref="CallIndex"/> walks every body once.</summary>
        internal sealed partial class Collector
        {
            private readonly Compilation _compilation;
            private readonly bool _isPackable;
            private readonly BreakRoutes _routes = new();
            private readonly Dictionary<IMethodSymbol, HashSet<IMethodSymbol>> _calls = new(SymbolEqualityComparer.Default);
            private readonly Dictionary<IMethodSymbol, HashSet<IMethodSymbol>> _nested = new(SymbolEqualityComparer.Default);
            private readonly Dictionary<IMethodSymbol, HashSet<IFieldSymbol>> _accessed = new(SymbolEqualityComparer.Default);
            private readonly HashSet<IFieldSymbol> _writtenAnywhere = new(SymbolEqualityComparer.Default);
            private readonly List<(RouteSite Site, List<IMethodSymbol> Functions)> _starts = new();
            private readonly List<(RouteSite Site, List<IMethodSymbol> Functions)> _callbacks = new();
            private readonly Dictionary<IMethodSymbol, List<IFieldSymbol>> _addresses = new(SymbolEqualityComparer.Default);
            private readonly List<PointerWrite> _pointerWrites = new();
            private readonly List<(RouteSite Site, INamedTypeSymbol Type)> _writtenByType = new();
            private readonly List<(RouteSite Site, IMethodSymbol? Function)> _pendingPointerCalls = new();

            public Collector(Compilation compilation, bool isPackable)
            {
                _compilation = compilation;
                _isPackable = isPackable;
            }

            /// <summary>Notes what one operation of a body contributes: a route, a call, a field access.</summary>
            public void Visit(IOperation operation, IMethodSymbol? function, IOperation? root)
            {
                switch (operation)
                {
                    case IInvocationOperation invocation:
                        VisitCall(invocation, invocation.TargetMethod, invocation.Arguments, invocation.Instance, function, root);
                        break;
                    case IObjectCreationOperation { Constructor: { } constructor } creation:
                        VisitCall(creation, constructor, creation.Arguments, null, function, root);
                        break;
                    case IDynamicInvocationOperation or IDynamicMemberReferenceOperation or IDynamicObjectCreationOperation or IDynamicIndexerAccessOperation:
                        _routes.AddUnresolved(SiteOf(RouteKind.Reflection, operation), null, ReachMask.Parameters | ReachMask.Members);
                        break;
                    case IFieldReferenceOperation field:
                        VisitField(field, function);
                        break;
                    case IAnonymousFunctionOperation lambda:
                        AddNested(lambda.Symbol);
                        break;
                    case ILocalFunctionOperation local:
                        AddNested(local.Symbol);
                        break;
                    case IEventAssignmentOperation { Adds: true } subscription:
                        VisitSubscription(subscription);
                        break;
                    case IAddressOfOperation address:
                        VisitAddressOf(address, function);
                        break;
                    case IAssignmentOperation assignment:
                        foreach (IOperation target in WriteTargets.AssignedBy(assignment))
                        {
                            VisitAssignment(assignment, target, assignment as ISimpleAssignmentOperation, function, root);
                        }

                        break;
                    case IIncrementOrDecrementOperation increment:
                        VisitAssignment(increment, increment.Target, null, function, root);
                        break;
                    case IPropertyReferenceOperation property when function is not null:
                        VisitPropertyReference(property, function);
                        break;
                    default:
                        break;
                }
            }

            private static RouteSite SiteOf(RouteKind kind, IOperation operation) => new(kind, operation.Syntax.GetLocation());

            private void AddNested(IMethodSymbol function)
            {
                if (function.ContainingSymbol is IMethodSymbol parent)
                {
                    GetSet(_nested, parent.OriginalDefinition).Add(function);
                }
            }

            private static HashSet<T> GetSet<T>(Dictionary<IMethodSymbol, HashSet<T>> map, IMethodSymbol key)
                where T : class, ISymbol
            {
                if (!map.TryGetValue(key, out HashSet<T>? set))
                {
                    set = new HashSet<T>(SymbolEqualityComparer.Default);
                    map.Add(key, set);
                }

                return set;
            }

            private void VisitField(IFieldReferenceOperation reference, IMethodSymbol? function)
            {
                IFieldSymbol field = reference.Field.OriginalDefinition;
                if (field.IsConst)
                {
                    return;
                }

                if (function is not null)
                {
                    GetSet(_accessed, function).Add(field);
                }

                if (!IsWritten(reference))
                {
                    return;
                }

                _writtenAnywhere.Add(field);
                bool inOwnConstructor = function is null
                    || (function.MethodKind is MethodKind.Constructor or MethodKind.StaticConstructor
                        && SymbolEqualityComparer.Default.Equals(function.ContainingType, field.ContainingType)
                        && field.IsStatic == function.IsStatic);
                if (!inOwnConstructor)
                {
                    _routes._writtenOutsideConstructors.Add(field);
                }
            }

            private static bool IsWritten(IFieldReferenceOperation reference)
            {
                IOperation child = reference;
                IOperation? parent = reference.Parent;
                while (parent is ITupleOperation or IParenthesizedOperation)
                {
                    child = parent;
                    parent = parent.Parent;
                }

                return parent switch
                {
                    IAssignmentOperation assignment => ReferenceEquals(assignment.Target, child),
                    IIncrementOrDecrementOperation => true,
                    IArgumentOperation argument => argument.Parameter?.RefKind is RefKind.Ref or RefKind.Out,
                    IAddressOfOperation => true,
                    _ => false,
                };
            }

            private void VisitCall(IOperation call, IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments, IOperation? instance, IMethodSymbol? function, IOperation? root)
            {
                if (function is not null)
                {
                    GetSet(_calls, function).Add(target.OriginalDefinition);
                }

                INamedTypeSymbol? owner = target.ContainingType;
                string ns = NamespaceOf(owner);
                if (owner is not null)
                {
                    VisitReflection(call, target, arguments, instance, owner, ns, function, root);
                    VisitDeserialization(call, target, arguments, instance, owner, ns);
                    VisitUnknownLibrary(call, target, arguments, ns);
                    VisitStart(call, target, arguments, owner, ns);
                    VisitInterop(call, target, arguments, ns, function);
                    VisitUnsafeClass(call, target, arguments, owner, function);
                    VisitExpression(call, target, arguments, owner, function, root);
                }

                VisitCallbacks(call, target, arguments, owner, ns);
            }

            private void VisitSubscription(IEventAssignmentOperation subscription)
            {
                if (subscription.EventReference is IEventReferenceOperation { Event: { } eventSymbol } && IsOutside(eventSymbol))
                {
                    List<IMethodSymbol>? functions = FunctionsOf(subscription.HandlerValue);
                    if (functions is not null)
                    {
                        _callbacks.Add((SiteOf(RouteKind.Entry, subscription), functions));
                    }
                }
            }

            private bool IsOutside(ISymbol symbol) =>
                !SymbolEqualityComparer.Default.Equals(symbol.ContainingAssembly, _compilation.Assembly);

            /// <summary>The methods a delegate value stands for; null when it is not a lambda, anonymous method or method group.</summary>
            private static List<IMethodSymbol>? FunctionsOf(IOperation value)
            {
                switch (StripDelegate(value))
                {
                    case IAnonymousFunctionOperation lambda:
                        return new List<IMethodSymbol> { lambda.Symbol };
                    case IMethodReferenceOperation reference:
                        return new List<IMethodSymbol> { reference.Method.OriginalDefinition };
                    default:
                        return null;
                }
            }

            private static bool TakesDelegate(IArgumentOperation argument) =>
                argument.Parameter?.Type is { TypeKind: TypeKind.Delegate or TypeKind.FunctionPointer };

            // The type is the named type of an assembly that ships with the SDK (a lookalike of the same full name in the analysed code or a package is not it).
            private bool IsNamed(INamedTypeSymbol? type, string fullName) =>
                type is not null && ShipsWithSdk(type) && Engine.WellKnown.IsLibraryType(type, fullName);

            // The symbol is declared in an assembly that ships with the SDK, in a namespace at or under one of the roots.
            // An exact member of .NET: the ID names the overload, and only an assembly that ships with the SDK is .NET's.
            private static bool IsListed(ImmutableHashSet<string> members, IMethodSymbol target) =>
                target.OriginalDefinition.GetDocumentationCommentId() is { } id && members.Contains(id);

            private bool UnderSdk(ISymbol? symbol, params string[] roots) =>
                symbol is not null && ShipsWithSdk(symbol) && UnderAny(NamespaceOf(symbol), roots);

            // A delegate handed to code outside the compilation runs on that code's thread. LINQ and the collection types run it during the call.
            private void VisitCallbacks(IOperation call, IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments, INamedTypeSymbol? owner, string ns)
            {
                if (!IsOutside(target) || owner is null || UnderSdk(owner, "System.Collections") || IsNamed(owner, "System.Linq.Enumerable") || IsNamed(owner, "System.Linq.Queryable"))
                {
                    return;
                }

                foreach (IArgumentOperation argument in arguments.Where(TakesDelegate))
                {
                    if (FunctionsOf(argument.Value) is { } functions)
                    {
                        _callbacks.Add((SiteOf(RouteKind.Entry, call), functions));
                    }
                }
            }

            // Starts (R4, amendment a): a call into System.Threading, System.Timers or System.Linq.ParallelEnumerable with a delegate
            // argument starts the delegate; a task-returning call that is not awaited on the spot starts its callee; so does an async void call.
            private void VisitStart(IOperation call, IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments, INamedTypeSymbol owner, string ns)
            {
                if ((UnderSdk(owner, StartNamespaces) && !IsListed(MembersThatAreNoRoute.RunsOnTheCaller, target)) || IsNamed(owner, "System.Linq.ParallelEnumerable"))
                {
                    foreach (IArgumentOperation argument in arguments.Where(TakesDelegate))
                    {
                        RouteSite site = SiteOf(RouteKind.Start, call);
                        if (FunctionsOf(argument.Value) is { } functions)
                        {
                            _starts.Add((site, functions));
                        }
                        else
                        {
                            _routes._sharesAll.Add(site);
                        }
                    }
                }

                if (call is IInvocationOperation invocation
                    && (IsAwaitable(target.ReturnType) && !IsAwaitedOrReturned(invocation) || (target.IsAsync && target.ReturnsVoid)))
                {
                    _starts.Add((SiteOf(RouteKind.Start, call), new List<IMethodSymbol> { target.OriginalDefinition }));
                }
            }

            private static bool IsAwaitable(ITypeSymbol type) =>
                type is INamedTypeSymbol named
                && Engine.WellKnown.IsLibraryType(named, "System.Threading.Tasks.Task", "System.Threading.Tasks.Task`1", "System.Threading.Tasks.ValueTask", "System.Threading.Tasks.ValueTask`1");

            // The result is the operand of an await on the spot (through ConfigureAwait), or handed to the caller by a return.
            private static bool IsAwaitedOrReturned(IInvocationOperation invocation)
            {
                IOperation current = invocation;
                while (true)
                {
                    IOperation? parent = current.Parent;
                    while (parent is IParenthesizedOperation or IConversionOperation)
                    {
                        current = parent;
                        parent = parent.Parent;
                    }

                    if (parent is IInvocationOperation { TargetMethod: { Name: "ConfigureAwait" } configureMethod } configure
                        && IsConfiguredAwaitable(configureMethod.ReturnType, configure.SemanticModel?.Compilation)
                        && ReferenceEquals(Strip(configure.Instance ?? configure), Strip(current)))
                    {
                        current = configure;
                        continue;
                    }

                    return parent is IAwaitOperation or IReturnOperation;
                }
            }
        }
    }
}
