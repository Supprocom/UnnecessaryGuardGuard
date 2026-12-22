using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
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

        public static bool IsConsoleWrite(Compilation compilation, IInvocationOperation call) =>
            IsTextWriterWrite(compilation, call.TargetMethod)
            && Receiver(call) is { } writer
            && new Search(compilation).Always(writer);

        private static bool IsTextWriterWrite(Compilation compilation, IMethodSymbol method)
        {
            var slot = method;
            while (slot.OverriddenMethod is { } overridden)
            {
                slot = overridden;
            }

            return slot.Name is "Write" or "WriteLine" or "WriteAsync" or "WriteLineAsync"
                && WellKnown.IsType(slot.ContainingType, compilation, "System.IO.TextWriter");
        }

        // The object the call is made on; in `writer?.WriteLine()` it is what stands before the `?.`.
        private static IOperation? Receiver(IInvocationOperation call)
        {
            if (call.Instance is not IConditionalAccessInstanceOperation)
            {
                return call.Instance;
            }

            for (IOperation? current = call.Parent; current is not null; current = current.Parent)
            {
                if (current is IConditionalAccessOperation access)
                {
                    return access.Operation;
                }
            }

            return null;
        }

        private sealed class Search
        {
            private readonly Compilation _compilation;
            private readonly HashSet<ISymbol> _visited = new(SymbolEqualityComparer.Default);
            private bool _console;

            public Search(Compilation compilation) => _compilation = compilation;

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

            private static bool IsAutoProperty(IPropertySymbol property) =>
                !property.IsAbstract && !property.IsVirtual && !property.IsOverride
                && property.ContainingType.GetMembers().OfType<IFieldSymbol>().Any(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property));

            private bool Parameter(IParameterSymbol parameter)
            {
                if (!_visited.Add(parameter))
                {
                    return true;
                }

                if (parameter.ContainingSymbol is not IMethodSymbol method
                    || !Callers.TryGetValue(_compilation, out var facts)
                    || facts.AnalyzedCallersOf(method) is not { Count: > 0 } sites
                    || !Writes(parameter))
                {
                    return false;
                }

                return sites.All(site => site.Arguments.FirstOrDefault(argument => argument.Parameter?.Ordinal == parameter.Ordinal) is { } argument && Value(argument.Value));
            }

            // A field or property that code outside the compilation can reach may be given anything there.
            private bool Member(ISymbol member)
            {
                var definition = member.OriginalDefinition;
                if (!_visited.Add(definition))
                {
                    return true;
                }

                return Callers.TryGetValue(_compilation, out var facts) && !facts.IsOpenToOutside(definition) && Variable(definition);
            }

            // The initializer of the declaration and every write.
            private bool Variable(ISymbol symbol)
            {
                if (symbol is ILocalSymbol && !_visited.Add(symbol))
                {
                    return true;
                }

                foreach (var reference in symbol.DeclaringSyntaxReferences)
                {
                    var declaration = reference.GetSyntax();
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

                    if (initializer is not null && !Expression(initializer.Value))
                    {
                        return false;
                    }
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
                    if (written.Parent is AssignmentExpressionSyntax assignment && assignment.Left == written)
                    {
                        if (!Expression(assignment.Right))
                        {
                            return false;
                        }
                    }
                    else if (written.Parent is ArgumentSyntax argument
                        && (argument.RefKindKeyword.RawKind != 0 || argument.Parent is TupleExpressionSyntax { Parent: AssignmentExpressionSyntax })
                        || written.Parent is RefExpressionSyntax)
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
