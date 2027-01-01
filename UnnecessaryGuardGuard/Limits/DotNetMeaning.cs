using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Recognizes literals whose meaning is defined by an external .NET (<c>System</c> / <c>System.*</c>) API rather than chosen by the
    /// analyzed code: return sentinels (such as <c>Stream.ReadByte() == -1</c> or <c>IndexOf == -1</c>), parameters of overrides of .NET
    /// members (such as <c>MemoryPool&lt;T&gt;.Rent(int minBufferSize = -1)</c>), and values flowing into .NET parameters or properties that
    /// define that value (such as <c>ParallelOptions.MaxDegreeOfParallelism = -1</c> or <c>SemaphoreSlim.Wait(-1)</c>).
    /// </summary>
    internal static class DotNetMeaning
    {
        // The value .NET gives to "no limit", "infinite" or "not found" (Timeout.Infinite, an unbounded capacity, IndexOf).
        private const long Minus1Sentinel = -1L;
        private const double InfiniteMilliseconds = -1;

        public sealed class ParameterValueComparer : IEqualityComparer<(IParameterSymbol Parameter, long Value)>
        {
            public static readonly ParameterValueComparer Instance = new();

            public bool Equals((IParameterSymbol Parameter, long Value) x, (IParameterSymbol Parameter, long Value) y) =>
                x.Value == y.Value && SymbolEqualityComparer.Default.Equals(x.Parameter, y.Parameter);

            public int GetHashCode((IParameterSymbol Parameter, long Value) obj) =>
                (SymbolEqualityComparer.Default.GetHashCode(obj.Parameter) * 397) ^ obj.Value.GetHashCode();
        }

        public static bool IsDefinedComparison(
            IOperation valueOperation,
            IOperation literalOrigin,
            ValueFlow flow,
            ImmutableArray<IOperation> memberBlocks,
            Compilation compilation,
            out IParameterSymbol? comparedParameter,
            out long? comparedLiteral)
        {
            comparedParameter = null;
            comparedLiteral = Literals.IntegerValue(literalOrigin);
            if (comparedLiteral is not { } literalValue)
            {
                return false;
            }

            var stripped = ValidityTests.StripConversions(valueOperation);
            if (stripped is IParameterReferenceOperation { Parameter: var parameter } && !flow.IsParameterWritten(parameter))
            {
                comparedParameter = parameter.OriginalDefinition;
                return DefinesParameterLiteral(parameter, literalValue, compilation)
                    || FlowsToDotNetSinkInBlocks(parameter, literalValue, memberBlocks, flow, compilation);
            }

            if (ComesFromDotNetReturn(stripped, literalValue, flow, compilation, seen: null))
            {
                return true;
            }

            return stripped is ILocalReferenceOperation { Local: var local }
                && FlowsToDotNetSinkInBlocks(local, literalValue, memberBlocks, flow, compilation);
        }

        public static bool IsDirectDotNetBound(IOperation candidateValue, IOperation literalOrigin, Compilation compilation)
        {
            var current = candidateValue;
            while (current.Parent is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            if (current.Parent is IArgumentOperation { Parameter: { } timeSpanParameter }
                && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(timeSpanParameter.Type, "System.TimeSpan"))
            {
                // A TimeSpan is matched by its value in milliseconds, computed from constants (FromSeconds(0) is 0, FromMilliseconds(-1) is -1); anything else is a limit.
                return Literals.TimeSpanMilliseconds(candidateValue) is { } milliseconds
                    && (milliseconds == 0 || milliseconds == InfiniteMilliseconds)
                    && DefinesParameterLiteral(timeSpanParameter, (long)milliseconds, compilation);
            }

            if (Literals.IntegerValue(literalOrigin) is not { } literalValue)
            {
                return false;
            }

            if (current.Parent is IArgumentOperation { Parameter: { } parameter })
            {
                return DefinesParameterLiteral(parameter, literalValue, compilation);
            }

            return current.Parent is ISimpleAssignmentOperation assignment
                && ReferenceEquals(assignment.Value, current)
                && ValidityTests.StripConversions(assignment.Target) is IPropertyReferenceOperation { Property: var property }
                && DefinesPropertyLiteral(property, literalValue, compilation);
        }

        public static void CollectMemberParameterFacts(
            ISymbol owner,
            ImmutableArray<IOperation> memberBlocks,
            ValueFlow flow,
            Compilation compilation,
            LimitsStore store)
        {
            if (owner is IMethodSymbol method)
            {
                foreach (var parameter in method.Parameters)
                {
                    if (!flow.IsParameterWritten(parameter)
                        && (DefinesParameterLiteral(parameter, -1L, compilation)
                            || FlowsToDotNetSinkInBlocks(parameter, -1L, memberBlocks, flow, compilation)))
                    {
                        store.DotNetDefinedParameters.Add((parameter.OriginalDefinition, -1L));
                    }
                }

                foreach (var block in memberBlocks)
                {
                    foreach (var argument in block.DescendantsAndSelf().OfType<IArgumentOperation>())
                    {
                        if (argument.Parameter is { } calleeParam
                            && SymbolEqualityComparer.Default.Equals(calleeParam.ContainingAssembly, compilation.Assembly)
                            && ValidityTests.StripConversions(argument.Value) is IParameterReferenceOperation { Parameter: var callerParam }
                            && !flow.IsParameterWritten(callerParam))
                        {
                            store.ParameterForwardings.Add((callerParam.OriginalDefinition, calleeParam.OriginalDefinition));
                        }
                    }
                }
            }
        }

        // Every parameter handed on to one of these is one of these too; a parameter is added once, so the walk ends.
        public static HashSet<(IParameterSymbol Parameter, long Value)> ResolveDotNetDefinedParameters(LimitsStore store)
        {
            var resolved = new HashSet<(IParameterSymbol Parameter, long Value)>(store.DotNetDefinedParameters, ParameterValueComparer.Instance);
            var callersOf = store.ParameterForwardings
                .ToLookup<
                    (IParameterSymbol From, IParameterSymbol To),
                    IParameterSymbol,
                    IParameterSymbol>(edge => edge.To, edge => edge.From, SymbolEqualityComparer.Default);
            var frontier = resolved.ToList();
            while (frontier.Count > 0)
            {
                var next = new List<(IParameterSymbol Parameter, long Value)>();
                foreach (var (callee, value) in frontier)
                {
                    foreach (var caller in callersOf[callee])
                    {
                        if (resolved.Add((caller, value)))
                        {
                            next.Add((caller, value));
                        }
                    }
                }

                frontier = next;
            }

            return resolved;
        }

        public static bool DefinesParameterLiteral(IParameterSymbol parameter, long literalValue, Compilation compilation) =>
            parameter.ContainingSymbol is IMethodSymbol method
            && EnumerateSelfAndBaseParameters(method, parameter.Ordinal, compilation)
                .Any(candidate => IsDotNetSymbol(candidate.ContainingSymbol, compilation) && IsDotNetParameterDefiningLiteral(candidate, literalValue));

        private static bool IsDotNetParameterDefiningLiteral(IParameterSymbol dotNetParameter, long literalValue) =>
            ConstantReads.IntegerOfDefault(dotNetParameter) == literalValue
            || DocumentedTimeouts.Defines(dotNetParameter, literalValue);

        private static bool DefinesPropertyLiteral(IPropertySymbol property, long literalValue, Compilation compilation) =>
            literalValue == Minus1Sentinel
            && property.Type.SpecialType is SpecialType.System_Int32 or SpecialType.System_Int64
            && EnumerateSelfAndBaseProperties(property)
                .Any(candidate => IsDotNetSymbol(candidate, compilation) && IsDocumentedUnlimitedProperty(candidate));

        // The properties whose -1 the documentation defines as "no limit" (Microsoft Learn, read 19 Dec 2026), found by the full name of the declaring type:
        //   ParallelOptions.MaxDegreeOfParallelism: "If it is -1, there is no limit on the number of concurrently running operations"
        //   DataflowBlockOptions.BoundedCapacity and MaxMessagesPerTask: "The default is -1, which indicates an unlimited number of messages."
        private static bool IsDocumentedUnlimitedProperty(IPropertySymbol property) =>
            property.ContainingType is { } owner
            && ((UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(owner, "System.Threading.Tasks.ParallelOptions")
                    && string.Equals(property.Name, "MaxDegreeOfParallelism", StringComparison.Ordinal))
                || (UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(owner, "System.Threading.Tasks.Dataflow.DataflowBlockOptions")
                    && property.Name is "BoundedCapacity" or "MaxMessagesPerTask"));

        private static bool DefinesReturnLiteral(IMethodSymbol method, long literalValue, Compilation compilation) =>
            literalValue == Minus1Sentinel
            && method.ReturnType.SpecialType == SpecialType.System_Int32
            && EnumerateSelfAndBaseMethods(method, compilation)
                .Any(candidate => IsDotNetSymbol(candidate, compilation) && IsMinusOneReturnMethod(candidate, compilation));

        // The -1 each of these methods returns, and the sentence of its documentation that defines it (Microsoft Learn, read 19 Dec 2026):
        //   Stream.ReadByte   https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.readbyte
        //                     "The unsigned byte cast to an Int32, or -1 if at the end of the stream."
        //   TextReader.Peek   https://learn.microsoft.com/en-us/dotnet/api/system.io.textreader.peek
        //                     "An integer representing the next character to be read, or -1 if no more characters are available or the reader does not support seeking."
        //   TextReader.Read() https://learn.microsoft.com/en-us/dotnet/api/system.io.textreader.read
        //                     "The next character from the text reader, or -1 if no more characters are available."
        //   Array.FindIndex   https://learn.microsoft.com/en-us/dotnet/api/system.array.findindex
        //   Array.FindLastIndex https://learn.microsoft.com/en-us/dotnet/api/system.array.findlastindex
        //                     "The zero-based index of the first (last) occurrence of an element that matches the conditions defined by match, if found; otherwise, -1."
        //   String.IndexOf / LastIndexOf  https://learn.microsoft.com/en-us/dotnet/api/system.string.indexof (and .lastindexof)
        //                     "The method returns -1 if the character or string is not found in this instance."
        //   String.IndexOfAny / LastIndexOfAny  https://learn.microsoft.com/en-us/dotnet/api/system.string.indexofany (and .lastindexofany)
        //                     "The zero-based index position of the first (last) occurrence in this instance where any character in anyOf was found; -1 if no character in anyOf was found."
        //   Array.IndexOf / LastIndexOf   https://learn.microsoft.com/en-us/dotnet/api/system.array.indexof (and .lastindexof)
        //                     "The zero-based index of the first (last) occurrence of value within the range of elements in array that extends from startIndex to the last element, if found; otherwise, -1."
        //   List<T>.IndexOf / LastIndexOf https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.indexof (and .lastindexof)
        //                     "The zero-based index of the first (last) occurrence of item within the entire List<T>, if found; otherwise, -1."
        //   List<T>.FindIndex / FindLastIndex  https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.findindex (and .findlastindex)
        //                     "The zero-based index of the first (last) occurrence of an element that matches the conditions defined by match, if found; otherwise, -1."
        //   IList<T>.IndexOf  https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ilist-1.indexof
        //                     "The index of item if found in the list; otherwise, -1."
        //   IList.IndexOf     https://learn.microsoft.com/en-us/dotnet/api/system.collections.ilist.indexof
        //                     "The index of value if found in the list; otherwise, -1."
        //   ArrayList.IndexOf / LastIndexOf  https://learn.microsoft.com/en-us/dotnet/api/system.collections.arraylist.indexof (and .lastindexof)
        //                     "The zero-based index of the first (last) occurrence of value within the entire ArrayList, if found; otherwise, -1."
        //   MemoryExtensions.IndexOf / LastIndexOf / IndexOfAny / LastIndexOfAny / IndexOfAnyExcept / LastIndexOfAnyExcept
        //                     https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.indexof (and .lastindexof, .indexofany, .lastindexofany, .indexofanyexcept, .lastindexofanyexcept)
        //                     "The index of the occurrence of the value in the span. If not found, returns -1."
        //   Task.WaitAny      https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitany
        //                     "The index of the completed task in the tasks array argument, or -1 if the timeout occurred."
        // The -1 of a timeout parameter (Task.Wait, WaitHandle.WaitOne, Task.WaitAny, SemaphoreSlim.Wait, ...) is matched by the exact entries of DocumentedTimeouts:
        //   Task.Wait         https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.wait
        //                     "The number of milliseconds to wait, or Infinite (-1) to wait indefinitely."
        //   WaitHandle.WaitOne https://learn.microsoft.com/en-us/dotnet/api/system.threading.waithandle.waitone
        //                     "The number of milliseconds to wait, or Infinite (-1) to wait indefinitely." and, for 0: "If millisecondsTimeout is zero, the method does not block. It tests the state of the wait handle and returns immediately."
        //   Timeout.Infinite  https://learn.microsoft.com/en-us/dotnet/api/system.threading.timeout.infinite
        //                     "A constant used to specify an infinite waiting period, for threading methods that accept an Int32 parameter." and "The value of this field is -1 (0xFFFFFFFF)."
        //   Task.Delay        https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.delay
        //                     "The number of milliseconds to wait before completing the returned task, or -1 to wait indefinitely."
        // Properties whose -1 is "no limit":
        //   ParallelOptions.MaxDegreeOfParallelism  https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.paralleloptions.maxdegreeofparallelism
        //                     "If it is -1, there is no limit on the number of concurrently running operations"
        //   DataflowBlockOptions.BoundedCapacity and MaxMessagesPerTask  https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.dataflow.dataflowblockoptions.boundedcapacity
        //                     "The default is -1, which indicates an unlimited number of messages."
        //   MemoryPool<T>.Rent(int minBufferSize = -1)  https://learn.microsoft.com/en-us/dotnet/api/system.buffers.memorypool-1.rent
        //                     "A value of -1 returns a memory pool set to the default size for the pool."
        // No entry, because the documentation has no sentence that gives the value a meaning: CancelAfter (its documentation says only that a delay below -1 throws), so
        // CancelAfter(-1) and CancelAfter(0) are findings.
        // Each one is a member of the exact type the documentation names, resolved from the compilation's references.
        private static bool IsMinusOneReturnMethod(IMethodSymbol method, Compilation compilation) =>
            (string.Equals(method.Name, "ReadByte", StringComparison.Ordinal) && IdentityUse.IsMetadataType(method.ContainingType, compilation, "System.IO.Stream"))
            || (method.Name is "Peek" && IdentityUse.IsMetadataType(method.ContainingType, compilation, "System.IO.TextReader"))
            || (string.Equals(method.Name, "Read", StringComparison.Ordinal) && method.Parameters.Length == 0
                && IdentityUse.IsMetadataType(method.ContainingType, compilation, "System.IO.TextReader"))
            || (method.Name is "FindIndex" or "FindLastIndex" or "IndexOf" or "LastIndexOf" && IdentityUse.IsMetadataType(method.ContainingType, compilation, "System.Array"))
            || (method.Name is "FindIndex" or "FindLastIndex" or "IndexOf" or "LastIndexOf" && IdentityUse.IsMetadataType(method.ContainingType, compilation, "System.Collections.Generic.List`1"))
            || (string.Equals(method.Name, "IndexOf", StringComparison.Ordinal) && IdentityUse.IsMetadataType(method.ContainingType, compilation, "System.Collections.Generic.IList`1"))
            || (string.Equals(method.Name, "IndexOf", StringComparison.Ordinal) && IdentityUse.IsMetadataType(method.ContainingType, compilation, "System.Collections.IList"))
            || (method.Name is "IndexOf" or "LastIndexOf" && IdentityUse.IsMetadataType(method.ContainingType, compilation, "System.Collections.ArrayList"))
            || (method.Name is "IndexOf" or "LastIndexOf" or "IndexOfAny" or "LastIndexOfAny" or "IndexOfAnyExcept" or "LastIndexOfAnyExcept" && IdentityUse.IsMetadataType(method.ContainingType, compilation, "System.MemoryExtensions"))
            || (method.Name is "IndexOf" or "LastIndexOf" or "IndexOfAny" or "LastIndexOfAny" && method.ContainingType.SpecialType == SpecialType.System_String)
            || (string.Equals(method.Name, "WaitAny", StringComparison.Ordinal)
                && IdentityUse.IsMetadataType(method.ContainingType, compilation, "System.Threading.Tasks.Task"));

        private static bool ComesFromDotNetReturn(
            IOperation? valueOperation,
            long literalValue,
            ValueFlow flow,
            Compilation compilation,
            HashSet<ILocalSymbol>? seen)
        {
            var stripped = ValidityTests.StripConversions(valueOperation);
            switch (stripped)
            {
                case ISimpleAssignmentOperation assignment:
                    return ComesFromDotNetReturn(assignment.Value, literalValue, flow, compilation, seen);
                case IInvocationOperation invocation:
                    return DefinesReturnLiteral(invocation.TargetMethod, literalValue, compilation);
                case ILocalReferenceOperation { Local: var local }:
                    seen ??= new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
                    if (!seen.Add(local))
                    {
                        return false;
                    }

                    var writes = flow.AssignmentsOf(local);
                    return writes.Count > 0 && writes.All(write => write is not null && ComesFromDotNetReturn(write, literalValue, flow, compilation, seen));
                default:
                    return false;
            }
        }

        private static bool FlowsToDotNetSinkInBlocks(
            ISymbol symbol,
            long literalValue,
            ImmutableArray<IOperation> memberBlocks,
            ValueFlow flow,
            Compilation compilation) =>
            memberBlocks.Any(block => block.DescendantsAndSelf().Any(operation => IsSinkForSymbol(operation, symbol, literalValue, flow, compilation)));

        private static bool IsSinkForSymbol(IOperation operation, ISymbol symbol, long literalValue, ValueFlow flow, Compilation compilation)
        {
            if (operation is ISimpleAssignmentOperation assignment
                && ValidityTests.StripConversions(assignment.Target) is IPropertyReferenceOperation { Property: var property }
                && DefinesPropertyLiteral(property, literalValue, compilation))
            {
                return ReadsSymbolDirectly(assignment.Value, symbol, flow, seen: null);
            }

            return operation is IArgumentOperation { Parameter: { } parameter } argument
                && DefinesParameterLiteral(parameter, literalValue, compilation)
                && ReadsSymbolDirectly(argument.Value, symbol, flow, seen: null);
        }

        private static bool ReadsSymbolDirectly(IOperation? value, ISymbol target, ValueFlow flow, HashSet<ILocalSymbol>? seen)
        {
            var stripped = ValidityTests.StripConversions(value);
            switch (stripped)
            {
                case IParameterReferenceOperation { Parameter: var parameter } when !flow.IsParameterWritten(parameter):
                    return SymbolEqualityComparer.Default.Equals(parameter.OriginalDefinition, target.OriginalDefinition);
                case ILocalReferenceOperation { Local: var local }:
                    if (SymbolEqualityComparer.Default.Equals(local, target))
                    {
                        return true;
                    }

                    seen ??= new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
                    if (!seen.Add(local))
                    {
                        return false;
                    }

                    var writes = flow.AssignmentsOf(local);
                    return writes is [{ } single] && ReadsSymbolDirectly(single, target, flow, seen);
                default:
                    return false;
            }
        }

        // A member of the .NET API: declared in an assembly that ships with the SDK, in a System namespace (inside such an assembly the namespace is
        // the framework's own, not a name any package can use), and not the analysed code.
        private static bool IsDotNetSymbol(ISymbol? symbol, Compilation compilation) =>
            symbol is not null
            && symbol is not IMethodSymbol { IsExtern: true }
            && symbol.ContainingAssembly is { } assembly
            && !SymbolEqualityComparer.Default.Equals(assembly, compilation.Assembly)
            && UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(compilation, assembly)
            && symbol.ContainingType is not null;

        private static IEnumerable<IMethodSymbol> EnumerateSelfAndBaseMethods(IMethodSymbol method, Compilation compilation)
        {
            foreach (var candidate in InterfaceImplementations.CalledThrough(compilation, method))
            {
                yield return candidate;
            }

            // InterfaceImplementations scans only this compilation's source types, so check metadata base slots directly.
            for (var current = method.OriginalDefinition; current is not null; current = current.OverriddenMethod?.OriginalDefinition)
            {
                if (SymbolEqualityComparer.Default.Equals(current.ContainingAssembly, compilation.Assembly) || current.ContainingType is not { } containingType)
                {
                    continue;
                }

                foreach (var iface in containingType.AllInterfaces)
                {
                    foreach (var ifaceMethod in iface.GetMembers(current.Name).OfType<IMethodSymbol>())
                    {
                        if (SymbolEqualityComparer.Default.Equals(containingType.FindImplementationForInterfaceMember(ifaceMethod), current))
                        {
                            yield return ifaceMethod.OriginalDefinition;
                        }
                    }
                }
            }
        }

        private static IEnumerable<IParameterSymbol> EnumerateSelfAndBaseParameters(IMethodSymbol method, int ordinal, Compilation compilation)
        {
            foreach (var candidate in EnumerateSelfAndBaseMethods(method, compilation))
            {
                if (ordinal >= 0 && ordinal < candidate.Parameters.Length)
                {
                    yield return candidate.Parameters[ordinal];
                }
            }
        }

        private static IEnumerable<IPropertySymbol> EnumerateSelfAndBaseProperties(IPropertySymbol property)
        {
            for (var current = property.OriginalDefinition; current is not null; current = current.OverriddenProperty?.OriginalDefinition)
            {
                yield return current;
            }

            if (property.ContainingType is { } containingType)
            {
                foreach (var iface in containingType.AllInterfaces)
                {
                    foreach (var ifaceProp in iface.GetMembers(property.Name).OfType<IPropertySymbol>())
                    {
                        if (SymbolEqualityComparer.Default.Equals(containingType.FindImplementationForInterfaceMember(ifaceProp), property.OriginalDefinition))
                        {
                            yield return ifaceProp.OriginalDefinition;
                        }
                    }
                }
            }
        }
    }
}
