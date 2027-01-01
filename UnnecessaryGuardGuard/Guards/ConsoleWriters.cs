using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// A write through a <see cref="System.IO.TextWriter"/> that is always the console is a print: every value the writer is ever
    /// given is Console.Out or Console.Error. A parameter needs every caller known; a field, property or local needs every write.
    /// </summary>
    internal static class ConsoleWriters
    {
        private static readonly ConditionalWeakTable<Compilation, CompilationFacts> Callers = new();

        /// <summary>Gives this class the answer on which methods have no unknown callers.</summary>
        public static void Register(Compilation compilation, CompilationFacts facts) => Callers.GetValue(compilation, _ => facts);

        public static bool IsConsoleWrite(Compilation compilation, IInvocationOperation call)
        {
            if (!IsTextWriterWrite(compilation, call.TargetMethod) || call.Instance is null)
            {
                return false;
            }

            var accesses = Accesses(call);
            if (accesses.Count == 0)
            {
                return new Search(compilation, neverNull: false).Always(call.Instance);
            }

            // Behind `?.` a null receiver prints nothing: only `writer?.WriteLine()` on a writer that can't be null is followed.
            return accesses.Count == 1
                && call.Instance is IConditionalAccessInstanceOperation
                && new Search(compilation, neverNull: true).Always(accesses[0].Operation);
        }

        internal static bool IsTextWriterWrite(Compilation compilation, IMethodSymbol method)
        {
            var slot = method;
            while (slot.OverriddenMethod is { } overridden)
            {
                slot = overridden;
            }

            return slot.Name is "Write" or "WriteLine" or "WriteAsync" or "WriteLineAsync"
                && WellKnown.IsType(slot.ContainingType, compilation, "System.IO.TextWriter");
        }

        // The `?.` accesses that decide whether the call is made at all.
        private static List<IConditionalAccessOperation> Accesses(IInvocationOperation call)
        {
            var found = new List<IConditionalAccessOperation>();
            for (IOperation current = call; current.Parent is { } parent; current = parent)
            {
                if (parent is IConditionalAccessOperation access && access.WhenNotNull == current)
                {
                    found.Add(access);
                }
            }

            return found;
        }

        private sealed class Search
        {
            private readonly Compilation _compilation;
            private readonly bool _neverNull;
            private readonly HashSet<ISymbol> _visited = new(SymbolEqualityComparer.Default);
            private bool _console;

            public Search(Compilation compilation, bool neverNull)
            {
                _compilation = compilation;
                _neverNull = neverNull;
            }

            /// <summary>True when every value that reaches <paramref name="writer"/> is the console, and at least one does.</summary>
            public bool Always(IOperation writer) => Value(writer) && _console;

            private bool Value(IOperation value)
            {
                switch (ValidityTests.StripConversions(value))
                {
                    case IPropertyReferenceOperation property when IsConsoleStream(property.Property):
                        _console = true;
                        return true;
                    case IParenthesizedOperation parenthesized:
                        return Value(parenthesized.Operand);
                    case IConditionalOperation { WhenFalse: { } otherwise } conditional:
                        return Value(conditional.WhenTrue) && Value(otherwise);
                    case ICoalesceOperation coalesce:
                        return Value(coalesce.Value) && Value(coalesce.WhenNull);
                    case IParameterReferenceOperation { Parameter.RefKind: RefKind.None } parameter:
                        return Parameter(parameter.Parameter);
                    case ILocalReferenceOperation local:
                        return Variable(local.Local);
                    case IFieldReferenceOperation field:
                        return Member(field.Field);
                    case IPropertyReferenceOperation property:
                        return IsAutoProperty(property.Property) && Member(property.Property);
                    default:
                        return false;
                }
            }

            private bool IsConsoleStream(IPropertySymbol property) =>
                property.Name is "Out" or "Error" && WellKnown.IsType(property.ContainingType, _compilation, "System.Console");

            // Every accessor is the compiler's: one with a body (the `field` keyword gives it a backing field too) may store or return
            // another writer. A setter that is some interface's also takes writes that don't name this property.
            private bool IsAutoProperty(IPropertySymbol property) =>
                !property.IsAbstract && !property.IsVirtual && !property.IsOverride
                && property.DeclarationsIn(_compilation).All(reference => !HasWrittenAccessor(reference.GetSyntax()))
                && (property.SetMethod is not { } setter || !InterfaceImplementations.Includes(_compilation, setter))
                && property.ContainingType.GetMembers().OfType<IFieldSymbol>().Any(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property));

            private static bool HasWrittenAccessor(SyntaxNode declaration) =>
                declaration is PropertyDeclarationSyntax property
                && (property.ExpressionBody is not null
                    || property.Modifiers.Any(SyntaxKind.PartialKeyword)
                    || property.AccessorList?.Accessors.Any(accessor => accessor.Body is not null || accessor.ExpressionBody is not null) == true);

            private bool Parameter(IParameterSymbol parameter)
            {
                if (!_visited.Add(parameter))
                {
                    return true;
                }

                if (parameter.ContainingSymbol is not IMethodSymbol method
                    || !Callers.TryGetValue(_compilation, out var facts)
                    || facts.AnalyzedCallersOf(method) is not { Count: > 0 } sites
                    || IsPartialPrimaryConstructor(method)
                    || !Writes(parameter))
                {
                    return false;
                }

                return sites.All(site => site.Arguments.FirstOrDefault(argument => argument.Parameter?.Ordinal == parameter.Ordinal) is { } argument && Value(argument.Value));
            }

            // The writes of a primary constructor's parameter are looked for in the part that declares it; another part may write it too.
            private bool IsPartialPrimaryConstructor(IMethodSymbol method) =>
                method.ContainingType.DeclarationsIn(_compilation).Length > 1
                && method.DeclarationsIn(_compilation).Any(reference => reference.GetSyntax() is TypeDeclarationSyntax);

            // A field or property that code outside the compilation can reach may be given anything there, and one declared in a
            // referenced assembly is written where this compilation can't look.
            private bool Member(ISymbol member)
            {
                var definition = member.OriginalDefinition;
                if (!_visited.Add(definition))
                {
                    return true;
                }

                return definition.IsDeclaredIn(_compilation)
                    && Callers.TryGetValue(_compilation, out var facts)
                    && !facts.IsOpenToOutside(definition)
                    && Variable(definition);
            }

            // The initializer of the declaration and every write.
            private bool Variable(ISymbol symbol)
            {
                if (symbol is ILocalSymbol && !_visited.Add(symbol))
                {
                    return true;
                }

                var initialized = symbol is ILocalSymbol;
                foreach (var reference in symbol.DeclarationsIn(_compilation))
                {
                    var declaration = reference.GetSyntax();

                    // A record's positional property takes what its constructor is given.
                    if (symbol is IPropertySymbol && declaration is ParameterSyntax positional)
                    {
                        if (CompilationModels.Of(_compilation, positional.SyntaxTree).GetDeclaredSymbol(positional) is not { } parameter || !Parameter(parameter))
                        {
                            return false;
                        }

                        initialized = true;
                        continue;
                    }

                    var initializer = declaration switch
                    {
                        VariableDeclaratorSyntax variable => variable.Initializer,
                        PropertyDeclarationSyntax property => property.Initializer,
                        _ => null,
                    };

                    // A local with no declarator (foreach, pattern, out var) gets a value that is not followed.
                    if (symbol is ILocalSymbol && declaration is not VariableDeclaratorSyntax)
                    {
                        return false;
                    }

                    if (initializer is not null)
                    {
                        if (!Expression(initializer.Value))
                        {
                            return false;
                        }

                        initialized = true;
                    }
                }

                // Where null would print nothing, a field or property must hold its writer from the start; a struct's default skips that.
                if (_neverNull && (!initialized || symbol is not ILocalSymbol && !symbol.IsStatic && symbol.ContainingType.IsValueType))
                {
                    return false;
                }

                return Writes(symbol);
            }

            private bool Writes(ISymbol symbol)
            {
                foreach (var name in SymbolReads.ReferencesTo(_compilation, symbol))
                {
                    ExpressionSyntax written = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access
                        : name.Parent is MemberBindingExpressionSyntax binding && binding.Name == name ? binding
                        : name;

                    // A reference taken is no write, but the writes through it are not followed.
                    if (written.Parent is RefExpressionSyntax)
                    {
                        return false;
                    }

                    if (CompilationModels.Of(_compilation, written.SyntaxTree).GetOperation(written) is not { } operation || !WriteTargets.IsTarget(operation))
                    {
                        continue;
                    }

                    var value = operation.Parent switch
                    {
                        ISimpleAssignmentOperation simple when simple.Target == operation => simple.Value,
                        ICoalesceAssignmentOperation coalesce when coalesce.Target == operation => coalesce.Value,
                        _ => null,
                    };

                    // A deconstruction, a ref or out argument and the like give a value that is not followed.
                    if (value is null || !Value(value))
                    {
                        return false;
                    }
                }

                return true;
            }

            private bool Expression(ExpressionSyntax expression) =>
                CompilationModels.Of(_compilation, expression.SyntaxTree).GetOperation(expression) is { } operation && Value(operation);
        }
    }
}
