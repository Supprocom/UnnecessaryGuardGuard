using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Limits
{
    // The numbers that code keeps, returns or hands on, and then bounds with.
    internal sealed partial class LimitsReport
    {
        private void ReportKeptNumbers()
        {
            // A number handed on to a constructor is kept where that constructor, or one it hands the parameter on to, keeps it.
            var keptIn = _store.CtorMemberAssignments.Concat(_store.ParametersKeptIn)
                .ToLookup<(ISymbol Member, IParameterSymbol Parameter), ISymbol, ISymbol>(pair => pair.Parameter, pair => pair.Member, SymbolEqualityComparer.Default);
            var handedOn = _store.ForwardedParameters
                .ToLookup<(IParameterSymbol From, IParameterSymbol To), ISymbol, IParameterSymbol>(pair => pair.From, pair => pair.To, SymbolEqualityComparer.Default);
            var laterWrites = _store.LaterWrites.ToLookup(write => write.Member, write => write.Value, SymbolEqualityComparer.Default);
            foreach (var (kept, at, text, origin) in _store.KeptNumbers.OrderBy(entry => Order(entry.At)))
            {
                var read = HoldersOf(kept, keptIn, handedOn)
                    .OrderBy(member => member.ToDisplayString(), StringComparer.Ordinal)
                    .Select(member => BoundAs(member, origin, laterWrites))
                    .FirstOrDefault(member => member is not null);
                if (read is null || HasOtherLimitFinding(at) || IsReportedAtDeclaration(origin))
                {
                    continue;
                }

                if (kept is IParameterSymbol parameter
                    && Literals.IntegerValue(origin) is { } passed
                    && IsDotNetDefinedForParameters(ImmutableArray.Create(parameter), passed))
                {
                    NoteDotNetValue(origin);
                    continue;
                }

                var reach = _traced.OfHeld(read);
                if (reach == LimitReach.Traced)
                {
                    _tracedLiteralLocations.Add(at);
                    continue;
                }

                var phrase = Literals.NounPhrase(origin, text, _store.LiteralFields);
                Emit(UggDescriptors.LiteralBound, at, BoundMessage(reach, _keptUse.PositionOf(read), phrase), origin: origin);
            }
        }

        // The members a kept number is in: the one it was written into, or those that take the parameter it was handed to.
        private IEnumerable<ISymbol> HoldersOf(ISymbol kept, ILookup<ISymbol, ISymbol> keptIn, ILookup<ISymbol, IParameterSymbol> handedOn)
        {
            if (kept is not IParameterSymbol first)
            {
                yield return kept;
                yield break;
            }

            var visited = new HashSet<ISymbol>(SymbolEqualityComparer.Default) { first };
            var pending = new Stack<IParameterSymbol>();
            pending.Push(first);
            while (pending.Count > 0)
            {
                var parameter = pending.Pop();
                foreach (var member in keptIn[parameter])
                {
                    yield return member;
                }

                // A primary constructor's parameter is also read by the type itself.
                if (parameter.ContainingSymbol.DeclarationsIn(_state.Compilation).Any(reference => reference.GetSyntax() is TypeDeclarationSyntax))
                {
                    yield return parameter;
                }

                foreach (var next in handedOn[parameter])
                {
                    if (visited.Add(next))
                    {
                        pending.Push(next);
                    }
                }
            }
        }

        // Code outside may set a mutable field or a settable property, so a number there is a default, as a settable property's
        // initializer is. A member that is written again after its object was made holds where the code has got to (a count, the last
        // place, a state), and the number is where it starts. A size is one in every place, unless the next size is computed from it.
        // The answer is the member whose uses bound: this one, or one it overrides, through which it is read.
        private ISymbol? BoundAs(ISymbol holder, IOperation origin, ILookup<ISymbol, bool?> laterWrites) =>
            !ConfigurationTypes.IsMemberOf(holder, _state.ConfigurationTypes)
            && !(holder is IPropertySymbol property && _limitProperties.Contains(property))
            && (SizeofBound.FixedSizes(origin).Any() || (!BoundUse.CanOtherCodeSetLater(holder) && !laterWrites.Contains(holder)))
            && !_keptUse.IsChangedFromItself(holder)
                ? ReadThrough(holder).FirstOrDefault(member => _keptUse.Of(member) == BoundKind.Bound)
                : null;

        private static IEnumerable<ISymbol> ReadThrough(ISymbol member)
        {
            for (ISymbol? current = member; current is not null;)
            {
                yield return current;
                current = current switch
                {
                    IPropertySymbol property => property.OverriddenProperty?.OriginalDefinition,
                    IMethodSymbol method => method.OverriddenMethod?.OriginalDefinition,
                    _ => null,
                };
            }
        }
    }
}
