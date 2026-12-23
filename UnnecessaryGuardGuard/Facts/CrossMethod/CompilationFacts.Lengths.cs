using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// Whether running a method of the program can change how many elements any collection holds. Everything in its body counts,
    /// with what it calls and the code that runs with no call written. What can't be followed counts as a change.
    /// </summary>
    internal sealed partial class CompilationFacts
    {
        private readonly ConcurrentDictionary<IMethodSymbol, bool> _neverChangesALength = new(SymbolEqualityComparer.Default);

        internal bool NeverChangesALength(IMethodSymbol method) =>
            _neverChangesALength.GetOrAdd(
                method.OriginalDefinition,
                target => NeverChangesALength(target, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)));

        private bool NeverChangesALength(IMethodSymbol method, HashSet<IMethodSymbol> visited)
        {
            method = method.OriginalDefinition;
            if (IsReplaceable(method))
            {
                return false;
            }

            if (IsGeneratedAccessor(method))
            {
                return true;
            }

            // A constructor also runs initializers and a base constructor, which its body does not hold.
            if (method.MethodKind == MethodKind.Constructor || _bodies.BodyOf(method)?.Root is not { } body)
            {
                return false;
            }

            return !visited.Add(method) || body.DescendantsAndSelf().All(node => KeepsLengths(node, visited));
        }

        private bool KeepsLengths(IOperation node, HashSet<IMethodSymbol> visited)
        {
            bool keeps = node switch
            {
                // While a method waits, or lets another thread's writes be seen, that thread can add. The calls that do either, those
                // of Monitor, Interlocked and Volatile among them, are not on the list of calls that only read.
                IAwaitOperation or ILockOperation or IEventReferenceOperation => false,
                IFieldReferenceOperation { Field.IsVolatile: true } => false,
                IInvocationOperation call => WellKnown.HasSourceLocation(call.TargetMethod.OriginalDefinition, _compilation)
                    ? NeverChangesALength(call.TargetMethod, visited)
                    : !FactCalls.IsKillingAsWritten(call, _compilation),
                IObjectCreationOperation creation => !FactCalls.IsKillingAsWritten(creation, _compilation),
                IPropertyReferenceOperation property => PropertyKeepsLengths(property, visited),
                _ => true,
            };
            return keeps
                && FactCalls.HiddenCalleesOf(node, _compilation) is { } hidden
                && hidden.All(callee => NeverChangesALength(callee, visited));
        }

        private bool PropertyKeepsLengths(IPropertyReferenceOperation reference, HashSet<IMethodSymbol> visited)
        {
            IPropertySymbol property = reference.Property.OriginalDefinition;
            bool written = WriteTargets.IsTarget(reference);
            if (property.DeclarationsIn(_compilation).IsEmpty)
            {
                // A write by position leaves the count as it was; another setter of the SDK may set it.
                return written
                    ? property.IsIndexer && !FactTransfer.MayAddAnEntry(property)
                    : !FactCalls.IsKillingAsWritten(reference, _compilation);
            }

            return (!written || property.SetMethod is not { } set || NeverChangesALength(set, visited))
                && (property.GetMethod is not { } get || NeverChangesALength(get, visited));
        }
    }
}
