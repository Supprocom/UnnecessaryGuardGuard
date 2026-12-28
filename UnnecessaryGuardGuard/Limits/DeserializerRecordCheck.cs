using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Distinguishes deserialized configuration from a stored record: a type that only a deserializer loads is a stored
    /// record when every deserializer family that reads it also writes it out in the analysed compilation.
    /// </summary>
    internal static class DeserializerRecordCheck
    {
        private static readonly ConditionalWeakTable<Compilation, Lazy<ScanResult>> OfCompilation = new();

        private static readonly HashSet<string> SerializerMethodNames = new(StringComparer.Ordinal)
        {
            "Deserialize",
            "DeserializeObject",
            "Serialize",
            "SerializeAsync",
            "SerializeToUtf8Bytes",
            "SerializeObject",
        };

        /// <summary>
        /// True when <paramref name="member"/> only belongs to unproven deserialized configuration types and every such
        /// type is also serialized out by every serializer family that deserializes it.
        /// </summary>
        public static bool IsStoredRecord(
            Compilation compilation,
            ISymbol member,
            ImmutableHashSet<INamedTypeSymbol> configurationTypes,
            ImmutableHashSet<INamedTypeSymbol> provenTypes)
        {
            if (!ConfigurationTypes.IsUnprovenMember(member, configurationTypes, provenTypes)
                || member.ContainingType?.OriginalDefinition is not { } declaring)
            {
                return false;
            }

            ScanResult scan = Scan(compilation);
            var matched = false;
            foreach (INamedTypeSymbol candidate in configurationTypes)
            {
                if (!DerivesFromSymbol(candidate, declaring))
                {
                    continue;
                }

                if (provenTypes.Contains(candidate) || !scan.IsReadAndWrittenBySameSerializer(candidate))
                {
                    return false;
                }

                matched = true;
            }

            return matched;
        }

        /// <summary>
        /// True when <paramref name="type"/> is deserialized by at least one supported serializer family and every family
        /// that deserializes it also serializes it out in <paramref name="compilation"/>.
        /// </summary>
        public static bool IsStoredRecordType(Compilation compilation, INamedTypeSymbol type) =>
            Scan(compilation).IsReadAndWrittenBySameSerializer(type.OriginalDefinition);

        private static ScanResult Scan(Compilation compilation) =>
            OfCompilation.GetValue(compilation, static key => new Lazy<ScanResult>(() => ScanCompilation(key))).Value;

        private static ScanResult ScanCompilation(Compilation compilation)
        {
            var perTree = ProgramIndex.InParallel(ProgramIndex.Of(compilation).Trees, nodes => ScanTree(compilation, nodes));
            var reads = new List<TypedCall>();
            var writes = new List<TypedCall>();
            var genericCalls = new List<GenericCall>();
            foreach (TreeScan found in perTree)
            {
                reads.AddRange(found.Reads);
                writes.AddRange(found.Writes);
                genericCalls.AddRange(found.GenericCalls);
            }

            var readTarget = SeedMasks(reads);
            var writeTarget = SeedMasks(writes);
            if (readTarget.TypeParameters.Count > 0 || writeTarget.TypeParameters.Count > 0)
            {
                PropagateAcrossCompilation(compilation, genericCalls, readTarget, writeTarget);
            }

            return new ScanResult(readTarget.Result, writeTarget.Result);
        }

        private static TreeScan ScanTree(Compilation compilation, ProgramIndex.TreeNodes nodes)
        {
            var reads = new List<TypedCall>();
            var writes = new List<TypedCall>();
            var genericCalls = new List<GenericCall>();
            SemanticModel? model = null;
            foreach (var syntax in nodes.Invocations)
            {
                string? name = InvokedMethodName(syntax);
                if (name is not null && !SerializerMethodNames.Contains(name))
                {
                    continue;
                }

                model ??= CompilationModels.Of(compilation, nodes.Tree);
                if (model.GetOperation(syntax) is not IInvocationOperation invocation)
                {
                    continue;
                }

                if (ReadCall(invocation, compilation) is { } read)
                {
                    reads.Add(read);
                }

                if (WriteCall(invocation, compilation) is { } write)
                {
                    writes.Add(write);
                }

                if (invocation.TargetMethod.IsGenericMethod)
                {
                    genericCalls.Add(new GenericCall(invocation.TargetMethod.OriginalDefinition, invocation.TargetMethod.TypeArguments));
                }
            }

            return new TreeScan(reads, writes, genericCalls);
        }

        private static string? InvokedMethodName(InvocationExpressionSyntax syntax)
        {
            ExpressionSyntax expression = syntax.Expression;
            while (expression is ParenthesizedExpressionSyntax parenthesized)
            {
                expression = parenthesized.Expression;
            }

            return expression switch
            {
                MemberAccessExpressionSyntax access => access.Name.Identifier.ValueText,
                MemberBindingExpressionSyntax binding => binding.Name.Identifier.ValueText,
                SimpleNameSyntax simple => simple.Identifier.ValueText,
                _ => null,
            };
        }

        private static TypedCall? ReadCall(IInvocationOperation invocation, Compilation compilation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            INamedTypeSymbol? owner = method.ContainingType;
            string name = method.Name;
            SerializerMask family = SerializerMask.None;
            if (WellKnown.IsType(owner, compilation, "YamlDotNet.Serialization.IDeserializer", "YamlDotNet.Serialization.Deserializer")
                && string.Equals(name, "Deserialize", StringComparison.Ordinal))
            {
                family = SerializerMask.YamlDotNet;
            }
            else if (WellKnown.IsType(owner, compilation, "System.Text.Json.JsonSerializer")
                && string.Equals(name, "Deserialize", StringComparison.Ordinal))
            {
                family = SerializerMask.SystemTextJson;
            }
            else if (WellKnown.IsType(owner, compilation, "Newtonsoft.Json.JsonConvert")
                && string.Equals(name, "DeserializeObject", StringComparison.Ordinal))
            {
                family = SerializerMask.NewtonsoftJson;
            }

            if (family == SerializerMask.None)
            {
                return null;
            }

            ITypeSymbol? target = GenericArgument(method) ?? TypeOfArgument(invocation);
            return target is null ? null : CreateTypedCall(family, target);
        }

        private static TypedCall? WriteCall(IInvocationOperation invocation, Compilation compilation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            INamedTypeSymbol? owner = method.ContainingType;
            string name = method.Name;
            SerializerMask family = SerializerMask.None;
            string valueParameter = "value";
            if (WellKnown.IsType(owner, compilation, "YamlDotNet.Serialization.ISerializer", "YamlDotNet.Serialization.Serializer")
                && string.Equals(name, "Serialize", StringComparison.Ordinal))
            {
                family = SerializerMask.YamlDotNet;
                valueParameter = "graph";
            }
            else if (WellKnown.IsType(owner, compilation, "System.Text.Json.JsonSerializer")
                && name is "Serialize" or "SerializeAsync" or "SerializeToUtf8Bytes")
            {
                family = SerializerMask.SystemTextJson;
            }
            else if (WellKnown.IsType(owner, compilation, "Newtonsoft.Json.JsonConvert")
                && string.Equals(name, "SerializeObject", StringComparison.Ordinal))
            {
                family = SerializerMask.NewtonsoftJson;
            }

            if (family == SerializerMask.None)
            {
                return null;
            }

            ITypeSymbol? target = NonObjectGenericArgument(method) ?? TypeOfArgument(invocation) ?? ValueArgumentType(invocation, valueParameter);
            return target is null ? null : CreateTypedCall(family, target);
        }

        private static TypedCall CreateTypedCall(SerializerMask family, ITypeSymbol target) =>
            target is ITypeParameterSymbol { ContainingSymbol: IMethodSymbol } parameter
                ? new TypedCall(family, null, parameter)
                : new TypedCall(family, target, null);

        private static MaskTarget SeedMasks(List<TypedCall> calls)
        {
            var result = new Dictionary<INamedTypeSymbol, SerializerMask>(SymbolEqualityComparer.Default);
            var typeParameters = new HashSet<(SerializerMask Family, IMethodSymbol Method, int Index)>(MethodParameterComparer.Instance);
            foreach (TypedCall call in calls)
            {
                if (call.TypeParameter is { ContainingSymbol: IMethodSymbol method } parameter)
                {
                    _ = typeParameters.Add((call.Family, method.OriginalDefinition, parameter.Ordinal));
                }
                else if (call.Type is not null)
                {
                    Visit(call.Type, call.Family, result);
                }
            }

            return new MaskTarget(typeParameters, result);
        }

        private static void PropagateAcrossCompilation(
            Compilation compilation,
            List<GenericCall> initialGenericCalls,
            MaskTarget readTarget,
            MaskTarget writeTarget)
        {
            Dictionary<IMethodSymbol, List<GenericCall>> callsByDefinition = IndexGenericCalls(initialGenericCalls);
            var scannedNames = new HashSet<string>(SerializerMethodNames, StringComparer.Ordinal);
            var pending = new Queue<PendingParameter>();
            EnqueueInitial(readTarget, pending);
            EnqueueInitial(writeTarget, pending);

            while (pending.Count > 0)
            {
                HashSet<string> newNames = CollectUnscannedNames(pending, scannedNames);
                if (newNames.Count > 0)
                {
                    var perTree = ProgramIndex.InParallel(ProgramIndex.Of(compilation).Trees, nodes => ScanGenericCallsInTree(compilation, nodes, newNames));
                    foreach (List<GenericCall> found in perTree)
                    {
                        AddGenericCalls(found, callsByDefinition);
                    }
                }

                int roundCount = pending.Count;
                for (int i = 0; i < roundCount; i++)
                {
                    PropagateOne(pending.Dequeue(), callsByDefinition, pending);
                }
            }
        }

        private static void EnqueueInitial(MaskTarget target, Queue<PendingParameter> pending)
        {
            foreach (var entry in target.TypeParameters)
            {
                pending.Enqueue(new PendingParameter(target, entry.Family, entry.Method, entry.Index));
            }
        }

        private static HashSet<string> CollectUnscannedNames(Queue<PendingParameter> pending, HashSet<string> scannedNames)
        {
            var newNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (PendingParameter entry in pending)
            {
                if (scannedNames.Add(entry.Method.Name))
                {
                    _ = newNames.Add(entry.Method.Name);
                }
            }

            return newNames;
        }

        private static List<GenericCall> ScanGenericCallsInTree(
            Compilation compilation,
            ProgramIndex.TreeNodes nodes,
            HashSet<string> methodNames)
        {
            var genericCalls = new List<GenericCall>();
            SemanticModel? model = null;
            foreach (var syntax in nodes.Invocations)
            {
                string? name = InvokedMethodName(syntax);
                if (name is null || !methodNames.Contains(name))
                {
                    continue;
                }

                model ??= CompilationModels.Of(compilation, nodes.Tree);
                if (model.GetOperation(syntax) is IInvocationOperation invocation
                    && invocation.TargetMethod.IsGenericMethod)
                {
                    genericCalls.Add(new GenericCall(invocation.TargetMethod.OriginalDefinition, invocation.TargetMethod.TypeArguments));
                }
            }

            return genericCalls;
        }

        private static void PropagateOne(
            PendingParameter item,
            Dictionary<IMethodSymbol, List<GenericCall>> callsByDefinition,
            Queue<PendingParameter> pending)
        {
            if (!callsByDefinition.TryGetValue(item.Method, out List<GenericCall>? calls))
            {
                return;
            }

            for (int i = 0; i < calls.Count; i++)
            {
                GenericCall call = calls[i];
                if (item.Index >= call.TypeArguments.Length)
                {
                    continue;
                }

                ITypeSymbol argument = call.TypeArguments[item.Index];
                if (argument is ITypeParameterSymbol { ContainingSymbol: IMethodSymbol outer } passed)
                {
                    IMethodSymbol outerDefinition = outer.OriginalDefinition;
                    (SerializerMask Family, IMethodSymbol Method, int Index) next = (item.Family, outerDefinition, passed.Ordinal);
                    if (item.Target.TypeParameters.Add(next))
                    {
                        pending.Enqueue(new PendingParameter(item.Target, item.Family, outerDefinition, passed.Ordinal));
                    }
                }
                else
                {
                    Visit(argument, item.Family, item.Target.Result);
                }
            }
        }

        private static Dictionary<IMethodSymbol, List<GenericCall>> IndexGenericCalls(List<GenericCall> genericCalls)
        {
            var callsByDefinition = new Dictionary<IMethodSymbol, List<GenericCall>>(SymbolEqualityComparer.Default);
            AddGenericCalls(genericCalls, callsByDefinition);
            return callsByDefinition;
        }

        private static void AddGenericCalls(List<GenericCall> genericCalls, Dictionary<IMethodSymbol, List<GenericCall>> callsByDefinition)
        {
            for (int i = 0; i < genericCalls.Count; i++)
            {
                GenericCall call = genericCalls[i];
                if (!callsByDefinition.TryGetValue(call.Definition, out List<GenericCall>? list))
                {
                    list = new List<GenericCall>();
                    callsByDefinition[call.Definition] = list;
                }

                list.Add(call);
            }
        }

        private static void Visit(ITypeSymbol type, SerializerMask family, Dictionary<INamedTypeSymbol, SerializerMask> result)
        {
            switch (type)
            {
                case IArrayTypeSymbol array:
                    Visit(array.ElementType, family, result);
                    break;
                case INamedTypeSymbol named when IsDeclaredHere(named) && named.TypeKind is TypeKind.Class or TypeKind.Struct:
                    INamedTypeSymbol definition = named.OriginalDefinition;
                    if (!result.TryGetValue(definition, out SerializerMask existing))
                    {
                        result[definition] = family;
                        VisitProperties(named, family, result);
                    }
                    else if ((existing & family) == SerializerMask.None)
                    {
                        result[definition] = existing | family;
                        VisitProperties(named, family, result);
                    }

                    break;
                case INamedTypeSymbol named:
                    foreach (ITypeSymbol argument in named.TypeArguments)
                    {
                        Visit(argument, family, result);
                    }

                    break;
                default:
                    break;
            }
        }

        private static void VisitProperties(INamedTypeSymbol type, SerializerMask family, Dictionary<INamedTypeSymbol, SerializerMask> result)
        {
            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                foreach (IPropertySymbol property in current.GetMembers().OfType<IPropertySymbol>())
                {
                    Visit(property.Type, family, result);
                }
            }
        }

        private static bool IsDeclaredHere(INamedTypeSymbol type) => type.Locations.Any(static location => location.IsInSource);

        private static bool DerivesFromSymbol(INamedTypeSymbol type, INamedTypeSymbol declaring)
        {
            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, declaring))
                {
                    return true;
                }
            }

            return false;
        }

        private static ITypeSymbol? GenericArgument(IMethodSymbol method) =>
            method.IsGenericMethod && method.TypeArguments.Length > 0 ? method.TypeArguments[0] : null;

        private static ITypeSymbol? NonObjectGenericArgument(IMethodSymbol method) =>
            GenericArgument(method) is { SpecialType: not SpecialType.System_Object } argument ? argument : null;

        private static ITypeSymbol? TypeOfArgument(IInvocationOperation invocation)
        {
            foreach (IArgumentOperation argument in invocation.Arguments)
            {
                if (ValidityTests.StripConversions(argument.Value) is ITypeOfOperation typeOf)
                {
                    return typeOf.TypeOperand;
                }
            }

            return null;
        }

        private static ITypeSymbol? ValueArgumentType(IInvocationOperation invocation, string parameterName)
        {
            foreach (IArgumentOperation argument in invocation.Arguments)
            {
                if (string.Equals(argument.Parameter?.Name, parameterName, StringComparison.Ordinal))
                {
                    return ValidityTests.StripConversions(argument.Value)?.Type;
                }
            }

            return null;
        }

        [Flags]
        private enum SerializerMask
        {
            None = 0,
            SystemTextJson = 1,
            NewtonsoftJson = 2,
            YamlDotNet = 4,
        }

        private readonly record struct TypedCall(SerializerMask Family, ITypeSymbol? Type, ITypeParameterSymbol? TypeParameter);

        private readonly record struct TreeScan(List<TypedCall> Reads, List<TypedCall> Writes, List<GenericCall> GenericCalls);

        private readonly record struct MaskTarget(
            HashSet<(SerializerMask Family, IMethodSymbol Method, int Index)> TypeParameters,
            Dictionary<INamedTypeSymbol, SerializerMask> Result);

        private readonly record struct PendingParameter(
            MaskTarget Target,
            SerializerMask Family,
            IMethodSymbol Method,
            int Index);

        private sealed class ScanResult
        {
            private readonly Dictionary<INamedTypeSymbol, SerializerMask> _reads;
            private readonly Dictionary<INamedTypeSymbol, SerializerMask> _writes;

            public ScanResult(Dictionary<INamedTypeSymbol, SerializerMask> reads, Dictionary<INamedTypeSymbol, SerializerMask> writes)
            {
                _reads = reads;
                _writes = writes;
            }

            public bool IsReadAndWrittenBySameSerializer(INamedTypeSymbol type) =>
                _reads.TryGetValue(type.OriginalDefinition, out SerializerMask readMask)
                && readMask != SerializerMask.None
                && _writes.TryGetValue(type.OriginalDefinition, out SerializerMask writeMask)
                && (readMask & ~writeMask) == SerializerMask.None;
        }

        private sealed class MethodParameterComparer : IEqualityComparer<(SerializerMask Family, IMethodSymbol Method, int Index)>
        {
            public static MethodParameterComparer Instance { get; } = new();

            public bool Equals((SerializerMask Family, IMethodSymbol Method, int Index) x, (SerializerMask Family, IMethodSymbol Method, int Index) y) =>
                x.Family == y.Family && x.Index == y.Index && SymbolEqualityComparer.Default.Equals(x.Method, y.Method);

            public int GetHashCode((SerializerMask Family, IMethodSymbol Method, int Index) obj) =>
                unchecked((((int)obj.Family * 31) + SymbolEqualityComparer.Default.GetHashCode(obj.Method)) * 31 + obj.Index);
        }
    }
}
