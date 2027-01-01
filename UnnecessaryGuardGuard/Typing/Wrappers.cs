using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>
    /// The methods and properties of this compilation whose body is one read of their own parameter (or of <c>this</c>), returned as
    /// it is. A call of one is the read: it is judged at the call as if the read stood there.
    /// </summary>
    internal sealed class Wrappers
    {
        private readonly UggCompilationState _state;
        private readonly TypingSymbols _symbols;
        private readonly Carriers _carriers;
        private readonly KindFacts _kinds;
        private readonly ConcurrentDictionary<ISymbol, PassedRead?> _reads = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<ISymbol, bool> _seen = new(SymbolEqualityComparer.Default);

        public Wrappers(UggCompilationState state, TypingSymbols symbols, Carriers carriers, KindFacts kinds)
        {
            _state = state;
            _symbols = symbols;
            _carriers = carriers;
            _kinds = kinds;
        }

        /// <summary>
        /// True when every use of the member is a call this compilation shows. Code outside can call what it can reach, so the calls
        /// here are not all the calls of such a member.
        /// </summary>
        public bool IsCalledHere(ISymbol member) =>
            !FactContext.IsReachableFromOutside(member, _state.Facts.HasInternalsVisibleTo)
            && _seen.GetOrAdd(member.OriginalDefinition, IsSeen);

        /// <summary>What a call or a property read passes on and the value it passes it of; null when it isn't a wrapper.</summary>
        public (PassedRead Read, IOperation? Instance)? Passed(IOperation operation)
        {
            var (member, instance) = operation switch
            {
                IInvocationOperation call => ((ISymbol?)call.TargetMethod, call.Instance),
                IPropertyReferenceOperation property => (property.Property, property.Instance),
                _ => (null, null),
            };
            if (member is null || Of(member.OriginalDefinition, new HashSet<ISymbol>(SymbolEqualityComparer.Default)) is not { } read)
            {
                return null;
            }

            return (read, read.Parameter < 0 ? instance : Argument(operation, read.Parameter));
        }

        /// <summary>
        /// True inside a wrapper whose every use is a call this compilation shows: the finding belongs to the calls. A wrapper that no
        /// code here calls, or one used as a delegate, keeps it.
        /// </summary>
        public bool IsJudgedAtItsCalls(ISymbol containing)
        {
            var member = containing is IMethodSymbol { AssociatedSymbol: IPropertySymbol property } ? property : containing;
            return Of(member.OriginalDefinition, new HashSet<ISymbol>(SymbolEqualityComparer.Default)) is not null
                && IsCalledHere(member);
        }

        private static IOperation? Argument(IOperation call, int ordinal)
        {
            var arguments = call switch
            {
                IInvocationOperation invocation => invocation.Arguments,
                IPropertyReferenceOperation property => property.Arguments,
                _ => System.Collections.Immutable.ImmutableArray<IArgumentOperation>.Empty,
            };
            return arguments.FirstOrDefault(argument => argument.Parameter?.Ordinal == ordinal)?.Value;
        }

        // A recursive wrapper is met again on the way down, and is none.
        private PassedRead? Of(ISymbol member, HashSet<ISymbol> visiting)
        {
            if (_reads.TryGetValue(member, out var known))
            {
                return known;
            }

            if (!visiting.Add(member))
            {
                return null;
            }

            var read = Body(member) is { } body ? Resolve(body, visiting) : null;
            _ = _reads.TryAdd(member, read);
            return read;
        }

        // The one expression a method or a getter returns, where nothing else can stand in for it.
        private IOperation? Body(ISymbol member)
        {
            var method = member is IPropertySymbol property ? property.GetMethod : member as IMethodSymbol;
            // Only a member written in source can be one, and asking about the others costs.
            if (method is null
                || method.DeclarationsIn(_state.Compilation).IsEmpty
                || method.ReturnsVoid || method.IsVirtual || method.IsAbstract || method.IsOverride || method.IsAsync
                || method.ContainingType.TypeKind == TypeKind.Interface
                || method.MethodKind is not (MethodKind.Ordinary or MethodKind.PropertyGet)
                || method.Parameters.Any(static parameter => parameter.RefKind == RefKind.Out)
                || Boundaries.IsBoundary(method)
                || ImplementsAnInterface(member))
            {
                return null;
            }

            var declaration = method.DeclarationsIn(_state.Compilation).FirstOrDefault()?.GetSyntax();
            var expression = declaration switch
            {
                MethodDeclarationSyntax written => written.ExpressionBody?.Expression ?? Returned(written.Body),
                AccessorDeclarationSyntax accessor => accessor.ExpressionBody?.Expression ?? Returned(accessor.Body),
                ArrowExpressionClauseSyntax arrow => arrow.Expression,
                _ => null,
            };
            return expression is not null && _state.IsAnalyzed(expression.SyntaxTree)
                ? _state.GetSemanticModel(expression.SyntaxTree).GetOperation(expression)
                : null;
        }

        private static ExpressionSyntax? Returned(BlockSyntax? body) =>
            body?.Statements is [ReturnStatementSyntax single] ? single.Expression : null;

        internal static bool ImplementsAnInterface(ISymbol member) =>
            member.ContainingType.AllInterfaces.SelectMany(static type => type.GetMembers())
                .Any(wanted => SymbolEqualityComparer.Default.Equals(member.ContainingType.FindImplementationForInterfaceMember(wanted), member));

        private PassedRead? Resolve(IOperation expression, HashSet<ISymbol> visiting)
        {
            switch (Bare(expression))
            {
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } compare:
                    var kind = compare.RightOperand.ConstantValue.HasValue ? compare.LeftOperand : compare.RightOperand;
                    var constant = ReferenceEquals(kind, compare.LeftOperand) ? compare.RightOperand : compare.LeftOperand;
                    return constant.ConstantValue.HasValue && Resolve(kind, visiting) is { Comparison: null } tested && _kinds.IsKind(tested.Member)
                        ? new PassedRead(tested.Member, tested.Parameter, compare)
                        : null;
                case IInvocationOperation call:
                    return ResolveCall(call, visiting);
                case IPropertyReferenceOperation property:
                    if (Of(property.Property.OriginalDefinition, visiting) is { } inner)
                    {
                        return Through(inner, inner.Parameter < 0 ? property.Instance : Argument(property, inner.Parameter));
                    }

                    return IsCarrier(property.Instance) && property.Arguments.All(static argument => IsPlain(argument.Value))
                        && Source(property.Instance) is { } source
                            ? new PassedRead(property.Property, source, comparison: null)
                            : null;
                default:
                    return null;
            }
        }

        private PassedRead? ResolveCall(IInvocationOperation call, HashSet<ISymbol> visiting)
        {
            if (Of(call.TargetMethod.OriginalDefinition, visiting) is { } inner)
            {
                return Through(inner, inner.Parameter < 0 ? call.Instance : Argument(call, inner.Parameter));
            }

            var receiver = call.Instance ?? call.Arguments.FirstOrDefault()?.Value;
            return !call.TargetMethod.ReturnsVoid
                && (_symbols.IsByteRead(call.TargetMethod) || IsCarrier(call.Instance))
                && call.Arguments.All(static argument => IsPlain(argument.Value))
                && Source(receiver) is { } source
                    ? new PassedRead(call.TargetMethod, source, comparison: null)
                    : null;
        }

        // A wrapper of a wrapper: the same read, of what this one hands to it.
        private static PassedRead? Through(PassedRead inner, IOperation? handed) =>
            Source(handed) is { } source ? new PassedRead(inner.Member, source, inner.Comparison) : null;

        private bool IsCarrier(IOperation? instance) =>
            instance is not null && _carriers.Classify(Bare(instance).Type) == CarrierKind.Document;

        // An argument that reads nothing itself.
        private static bool IsPlain(IOperation value) => value.ConstantValue.HasValue || Source(value) is not null;

        /// <summary>The operation without parentheses and implicit conversions around it.</summary>
        internal static IOperation Bare(IOperation operation)
        {
            var current = operation;
            while (true)
            {
                switch (current)
                {
                    case IConversionOperation { IsImplicit: true } conversion:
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

        // The parameter a value is (-1 for this), with or without a test that throws on null.
        private static int? Source(IOperation? value)
        {
            if (value is null)
            {
                return null;
            }

            return Bare(value) switch
            {
                IParameterReferenceOperation parameter => parameter.Parameter.Ordinal,
                IInstanceReferenceOperation => -1,
                ICoalesceOperation coalesce when SiteColumnRules.Nodes(coalesce.WhenNull).Any(static node => node is IThrowOperation) => Source(coalesce.Value),
                _ => null,
            };
        }

        private bool IsSeen(ISymbol member)
        {
            var called = false;
            foreach (var name in SymbolReads.ReferencesTo(_state.Compilation, member))
            {
                if (!_state.IsAnalyzed(name.SyntaxTree) || IsInNameOf(name))
                {
                    continue;
                }

                SyntaxNode whole = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access
                    : name.Parent is MemberBindingExpressionSyntax binding ? binding
                    : name;
                if (member is IMethodSymbol && !(whole.Parent is InvocationExpressionSyntax invocation && invocation.Expression == whole))
                {
                    return false;
                }

                called = true;
            }

            return called;
        }

        private static bool IsInNameOf(SyntaxNode name) =>
            name.Ancestors().OfType<InvocationExpressionSyntax>().Any(static invocation =>
                invocation.Expression is IdentifierNameSyntax identifier && identifier.Identifier.IsKind(SyntaxKind.NameOfKeyword));
    }
}
