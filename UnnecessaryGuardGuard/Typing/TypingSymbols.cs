using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using System.Linq;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>The framework symbols Class 4 compares against, resolved once per compilation.</summary>
    internal sealed class TypingSymbols
    {
        private readonly HashSet<ISymbol> _reflectionDispatch = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _lookupsByName = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<ITypeSymbol, bool> _dynamicProviders = new(SymbolEqualityComparer.Default);
        private readonly INamedTypeSymbol? _dynamicMetaObjectProvider;
        private readonly INamedTypeSymbol? _memoryMarshal;
        private readonly INamedTypeSymbol? _unsafe;
        private readonly INamedTypeSymbol? _bitConverter;
        private readonly INamedTypeSymbol? _binaryPrimitives;
        private readonly INamedTypeSymbol? _binaryReader;
        private readonly INamedTypeSymbol? _marshal;
        private readonly INamedTypeSymbol? _span;
        private readonly INamedTypeSymbol? _readOnlySpan;
        private readonly INamedTypeSymbol? _half;

        public TypingSymbols(Compilation compilation)
        {
            _dynamicMetaObjectProvider = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.Dynamic.IDynamicMetaObjectProvider");
            _memoryMarshal = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.Runtime.InteropServices.MemoryMarshal");
            _unsafe = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.Runtime.CompilerServices.Unsafe");
            _bitConverter = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.BitConverter");
            // The overloads of System.BitConverter.GetBytes, identified as symbols.
            foreach (var member in _bitConverter?.GetMembers("GetBytes") ?? System.Collections.Immutable.ImmutableArray<ISymbol>.Empty)
            {
                _getBytes.Add(member);
            }

            foreach (var wide in new[] { "System.Int128", "System.UInt128" })
            {
                if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, wide) is { } integer)
                {
                    _wideIntegers.Add(integer);
                }
            }

            var native = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.Runtime.InteropServices.NativeMemory");
            var interop = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.Runtime.InteropServices.Marshal");
            foreach (var allocation in new[] { (native, "Alloc"), (native, "AllocZeroed"), (native, "AlignedAlloc"), (interop, "AllocHGlobal"), (interop, "AllocCoTaskMem") })
            {
                foreach (var method in allocation.Item1?.GetMembers(allocation.Item2) ?? System.Collections.Immutable.ImmutableArray<ISymbol>.Empty)
                {
                    _allocations.Add(method);
                }
            }

            _binaryPrimitives = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.Buffers.Binary.BinaryPrimitives");
            _binaryReader = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.IO.BinaryReader");
            _marshal = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.Runtime.InteropServices.Marshal");
            _span = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.Span`1");
            _readOnlySpan = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.ReadOnlySpan`1");
            _half = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.Half");

            AddReflection(compilation, "System.Reflection.MethodBase", "Invoke", null);
            AddReflection(compilation, "System.Reflection.ConstructorInfo", "Invoke", null);
            AddReflection(compilation, "System.Type", "InvokeMember", null);
            AddReflection(compilation, "System.Delegate", "DynamicInvoke", null);
            AddReflection(compilation, "System.Reflection.PropertyInfo", "GetValue", null);
            AddReflection(compilation, "System.Reflection.PropertyInfo", "SetValue", null);
            AddReflection(compilation, "System.Reflection.FieldInfo", "GetValue", null);
            AddReflection(compilation, "System.Reflection.FieldInfo", "SetValue", null);
            AddReflection(compilation, "System.Activator", "CreateInstance", NotGeneric);
            AddReflection(compilation, "System.Type", "GetType", FirstParameterIsString, byName: true);
            AddReflection(compilation, "System.Reflection.Assembly", "GetType", FirstParameterIsString, byName: true);
            foreach (var name in new[] { "GetMethod", "GetProperty", "GetField", "GetMember", "GetEvent" })
            {
                AddReflection(compilation, "System.Type", name, FirstParameterIsString, byName: true);
            }
        }

        /// <summary>
        /// False when <paramref name="call"/> cannot be a call of one of the reflection members: it names what it calls, and none of
        /// them is called that, so it needs no binding. The names are those of the very symbols that are looked for, and the answer
        /// stays with the symbol the binding gives; a call written any other way has to be bound.
        /// </summary>
        public bool MayBeReflection(InvocationExpressionSyntax call)
        {
            var written = call.Expression switch
            {
                MemberAccessExpressionSyntax access => access.Name.Identifier.ValueText,
                MemberBindingExpressionSyntax binding => binding.Name.Identifier.ValueText,
                SimpleNameSyntax simple => simple.Identifier.ValueText,
                _ => null,
            };
            return written is null
                || _reflectionDispatch.Any(member => string.Equals(member.Name, written, StringComparison.Ordinal))
                || _lookupsByName.Any(member => string.Equals(member.Name, written, StringComparison.Ordinal));
        }

        /// <summary>True for a call of one of the reflection members of spec 6 that picks code or a member at run time.</summary>
        public bool IsReflectionDispatch(IMethodSymbol method)
        {
            for (var current = method.OriginalDefinition; current is not null; current = current.OverriddenMethod?.OriginalDefinition)
            {
                if (_reflectionDispatch.Contains(current))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>True for a call that looks a type or a member up by its name (<c>Type.GetType(name)</c>, <c>type.GetMethod(name)</c> and the like).</summary>
        public bool IsLookupByName(IMethodSymbol method)
        {
            for (var current = method.OriginalDefinition; current is not null; current = current.OverriddenMethod?.OriginalDefinition)
            {
                if (_lookupsByName.Contains(current))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>True when the type is, or implements, IDynamicMetaObjectProvider (ExpandoObject, DynamicObject and so on).</summary>
        public bool IsDynamicMetaObject(ITypeSymbol type)
        {
            if (_dynamicMetaObjectProvider is null)
            {
                return false;
            }

            return _dynamicProviders.GetOrAdd(type, candidate =>
            {
                return SymbolEqualityComparer.Default.Equals(candidate, _dynamicMetaObjectProvider)
                    || candidate.AllInterfaces.Any(implemented => SymbolEqualityComparer.Default.Equals(implemented, _dynamicMetaObjectProvider));
            });
        }

        /// <summary>True for a call that reads bytes as structured values (spec 6).</summary>
        public bool IsByteRead(IMethodSymbol method)
        {
            var owner = method.ContainingType?.OriginalDefinition;
            if (owner is null)
            {
                return false;
            }

            var name = method.Name;
            if (Same(owner, _memoryMarshal))
            {
                return IsMemoryMarshalRead(method, name);
            }

            if (Same(owner, _unsafe))
            {
                return IsUnsafeRead(method, name);
            }

            if (Same(owner, _bitConverter))
            {
                // The members of BitConverter that turn bytes into a number, a character or a boolean. ToString renders them as text and is not one.
                return BitConverterReads.Contains(name);
            }

            if (Same(owner, _binaryPrimitives))
            {
                // The members that read a value out of a ReadOnlySpan<byte> given first: Read*, TryRead*. The Write members take a Span<byte> and ReverseEndianness a value.
                return method.Parameters is [{ Type: INamedTypeSymbol { TypeArguments: [{ SpecialType: SpecialType.System_Byte }] } source }, ..]
                    && Same(source.OriginalDefinition, _readOnlySpan);
            }

            if (Same(owner, _binaryReader))
            {
                return IsBinaryReaderRead(method, name);
            }

            return Same(owner, _marshal) && IsMarshalRead(name);
        }

        /// <summary>
        /// True for a <c>BitConverter.To*</c> read whose bytes are made on the spot from a typed value of the same width by <c>BitConverter.GetBytes</c>,
        /// read from the start: <c>BitConverter.ToInt32(BitConverter.GetBytes(aFloat), 0)</c>. The bytes are no outside input (UGG4002 flags a read
        /// of bytes that came from outside), and every bit pattern of that width is a value of the type read, so there is nothing to check.
        /// </summary>
        public bool IsRereadOfOwnBytes(IInvocationOperation read)
        {
            var bytes = read.Arguments.FirstOrDefault();
            if (read.TargetMethod.ContainingType is not { } reader
                || !Same(reader.OriginalDefinition, _bitConverter)
                || Guards.ValidityTests.StripConversions(bytes?.Value) is not IInvocationOperation source
                || !_getBytes.Contains(source.TargetMethod.OriginalDefinition)
                || !read.Arguments.Where(argument => !ReferenceEquals(argument, bytes)).All(argument => ConstantReads.IsZero(argument.Value))
                || source.Arguments is not [{ Parameter: { } written }])
            {
                return false;
            }

            var width = WidthOf(written.Type);
            return width is not null && width == WidthOf(read.TargetMethod.ReturnType);
        }

        private enum Width
        {
            Byte,
            Short,
            Int,
            Long,
        }

        // The size classes of the types BitConverter.GetBytes takes and the To* methods return; any other type has none.
        private static Width? WidthOf(ITypeSymbol? type) =>
            type?.SpecialType switch
            {
                SpecialType.System_Boolean => Width.Byte,
                SpecialType.System_Char or SpecialType.System_Int16 or SpecialType.System_UInt16 => Width.Short,
                SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Single => Width.Int,
                SpecialType.System_Int64 or SpecialType.System_UInt64 or SpecialType.System_Double => Width.Long,
                _ => null,
            };

        /// <summary>
        /// True for a read of a number from bytes that .NET itself refuses, by throwing, when the bytes are not all there. Every
        /// pattern of that many bytes is a value of the number's type, NaN and the infinities of a float, a double or a Half included,
        /// so the read hides nothing. Whether a value is usable is a question about the value, not about the read.
        /// </summary>
        public bool ThrowsWhenBytesAreMissing(IMethodSymbol method)
        {
            var owner = method.ContainingType?.OriginalDefinition;
            if (owner is null || (method.ReturnType.SpecialType == SpecialType.System_Boolean && method.Parameters.Any(parameter => parameter.RefKind == RefKind.Out)))
            {
                return false;
            }

            var value = method.ReturnType;
            if (Same(owner, _memoryMarshal))
            {
                return (IsWholeNumber(value) || IsFloatingPoint(value)) && string.Equals(method.Name, "Read", StringComparison.Ordinal);
            }

            if (Same(owner, _binaryPrimitives))
            {
                return IsWholeNumber(value) || IsFloatingPoint(value);
            }

            // BitConverter's floating-point reads count on a span only.
            return Same(owner, _bitConverter)
                && (IsWholeNumber(value)
                    || (IsFloatingPoint(value) && method.Parameters.FirstOrDefault()?.Type is INamedTypeSymbol source && Same(source.OriginalDefinition, _readOnlySpan)));
        }

        /// <summary>
        /// The least and the most bytes one value of a plain number type takes (they differ for nint and nuint only, by platform);
        /// null for any other type. Every bit pattern of that many bytes is a value of the type.
        /// </summary>
        public (int Least, int Most)? SizeOfNumber(ITypeSymbol type) =>
            type.SpecialType switch
            {
                SpecialType.System_SByte or SpecialType.System_Byte => (sizeof(byte), sizeof(byte)),
                SpecialType.System_Int16 or SpecialType.System_UInt16 => (sizeof(short), sizeof(short)),
                SpecialType.System_Int32 or SpecialType.System_UInt32 => (sizeof(int), sizeof(int)),
                SpecialType.System_Int64 or SpecialType.System_UInt64 => (sizeof(long), sizeof(long)),
                SpecialType.System_IntPtr or SpecialType.System_UIntPtr => (sizeof(int), sizeof(long)),
                SpecialType.System_Single => (sizeof(float), sizeof(float)),
                SpecialType.System_Double => (sizeof(double), sizeof(double)),
                // A Half is held in the bits of a ushort; Int128 and UInt128 in those of two longs.
                _ when SymbolEqualityComparer.Default.Equals(type, _half) => (sizeof(ushort), sizeof(ushort)),
                _ when _wideIntegers.Contains(type) => (sizeof(long) + sizeof(long), sizeof(long) + sizeof(long)),
                _ => null,
            };

        // The whole-number types; a floating-point number is none, where the question is a size or an index.
        private bool IsWholeNumber(ITypeSymbol type) =>
            type.SpecialType is SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16
                or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64
                or SpecialType.System_IntPtr or SpecialType.System_UIntPtr
            || _wideIntegers.Contains(type);

        private bool IsFloatingPoint(ITypeSymbol type) =>
            type.SpecialType is SpecialType.System_Single or SpecialType.System_Double
            || SymbolEqualityComparer.Default.Equals(type, _half);

        /// <summary>True for a .NET method that allocates memory and hands back where it is.</summary>
        public bool IsAllocation(IMethodSymbol method) => _allocations.Contains(method.OriginalDefinition);

        /// <summary>True for <c>MemoryMarshal.Cast</c>, which drops the bytes that don't fill a last element.</summary>
        public bool IsSpanCast(IMethodSymbol method) =>
            method.ContainingType is { } owner && Same(owner.OriginalDefinition, _memoryMarshal) && string.Equals(method.Name, "Cast", StringComparison.Ordinal);

        /// <summary>True for <c>object.MemberwiseClone</c>, whose result has the type of the object it copies.</summary>
        public static bool IsMemberwiseClone(IMethodSymbol method) =>
            method.ContainingType?.SpecialType == SpecialType.System_Object && string.Equals(method.Name, "MemberwiseClone", StringComparison.Ordinal);

        // PtrToStructure, and the words Marshal reads at an address held as a number: the same words *(int*)address reads.
        private static bool IsMarshalRead(string name) => MarshalReads.Contains(name);

        /// <summary>True for a Span or ReadOnlySpan constructor that takes a pointer (<c>new Span&lt;T&gt;(void*, n)</c>).</summary>
        public bool IsSpanFromPointer(IMethodSymbol? constructor)
        {
            if (constructor is null || constructor.Parameters.Length == 0 || constructor.Parameters[0].Type is not IPointerTypeSymbol)
            {
                return false;
            }

            var owner = constructor.ContainingType?.OriginalDefinition;
            if (owner is null || !(Same(owner, _span) || Same(owner, _readOnlySpan)))
            {
                return false;
            }

            // A span of bytes keeps the memory as bytes.
            return constructor.ContainingType is { TypeArguments: [{ SpecialType: not SpecialType.System_Byte }] };
        }

        private static bool IsMemoryMarshalRead(IMethodSymbol method, string name)
        {
            if (string.Equals(name, "Read", StringComparison.Ordinal)
                || string.Equals(name, "TryRead", StringComparison.Ordinal)
                || string.Equals(name, "AsRef", StringComparison.Ordinal))
            {
                return true;
            }

            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET signature of `MemoryMarshal.Cast<TFrom, TTo>(...)`, which takes two type arguments (`TFrom` and `TTo`).
            // Cast between different types. A cast whose target is byte writes typed data out as bytes: not a read.
            return string.Equals(name, "Cast", StringComparison.Ordinal)
                && method.TypeArguments is [var fromType, var toType]
                && !SymbolEqualityComparer.Default.Equals(fromType, toType)
                && toType.SpecialType != SpecialType.System_Byte;
        }

        private static bool IsUnsafeRead(IMethodSymbol method, string name)
        {
            if (string.Equals(name, "Read", StringComparison.Ordinal) || string.Equals(name, "ReadUnaligned", StringComparison.Ordinal))
            {
                return true;
            }

            if (string.Equals(name, "As", StringComparison.Ordinal))
            {
                // As<T>(object) reads an object as T; As<TFrom, TTo> between different types.

                // UGG override: UGG7001
                // Why: the source of the 1 is the .NET signatures: Unsafe.As<T>(object) has one type argument and Unsafe.As<TFrom, TTo>(ref TFrom) has two, the arities that tell the overloads apart.
                return method.TypeArguments.Length == 1
                    || (method.TypeArguments is [var fromType, var toType] && !SymbolEqualityComparer.Default.Equals(fromType, toType));
            }

            return string.Equals(name, "AsRef", StringComparison.Ordinal)
                && method.Parameters is [{ Type: IPointerTypeSymbol }];
        }

        private static bool IsBinaryReaderRead(IMethodSymbol method, string name)
        {
            // The members of BinaryReader that read a structured value; ReadByte and ReadBytes read raw bytes, and the rest read no value.
            if (!BinaryReaderReads.Contains(name))
            {
                return false;
            }

            if (!string.Equals(name, "Read", StringComparison.Ordinal))
            {
                return true;
            }

            // Read(byte[], int, int) and Read(Span<byte>) read bytes; Read() reads a character.
            return !method.Parameters.Any(parameter => IsByteSequence(parameter.Type));
        }

        private static readonly HashSet<string> BitConverterReads = new(StringComparer.Ordinal)
        {
            "ToBoolean", "ToChar", "ToDouble", "ToHalf", "ToInt16", "ToInt32", "ToInt64", "ToInt128", "ToSingle", "ToUInt16", "ToUInt32", "ToUInt64", "ToUInt128",
        };

        private readonly HashSet<ISymbol> _getBytes = new(SymbolEqualityComparer.Default);

        private readonly HashSet<ISymbol> _wideIntegers = new(SymbolEqualityComparer.Default);

        private readonly HashSet<ISymbol> _allocations = new(SymbolEqualityComparer.Default);

        private static readonly HashSet<string> MarshalReads = new(StringComparer.Ordinal)
        {
            "PtrToStructure", "ReadInt16", "ReadInt32", "ReadInt64", "ReadIntPtr",
        };

        private static readonly HashSet<string> BinaryReaderReads = new(StringComparer.Ordinal)
        {
            "Read", "Read7BitEncodedInt", "Read7BitEncodedInt64", "ReadBoolean", "ReadChar", "ReadChars", "ReadDecimal", "ReadDouble", "ReadHalf", "ReadInt16",
            "ReadInt32", "ReadInt64", "ReadSByte", "ReadSingle", "ReadString", "ReadUInt16", "ReadUInt32", "ReadUInt64",
        };

        // UGG override: UGG7001
        // Why: the source of the 1 is the arity of a single-element sequence/span type (`Span<byte>`, `ReadOnlySpan<byte>`, `Memory<byte>`, `IEnumerable<byte>`), which carries one element type argument.
        private static bool IsByteSequence(ITypeSymbol type) =>
            type switch
            {
                IArrayTypeSymbol array => array.ElementType.SpecialType == SpecialType.System_Byte,
                INamedTypeSymbol { TypeArguments: [var elementType] } => elementType.SpecialType == SpecialType.System_Byte,
                _ => false,
            };

        private static bool Same(INamedTypeSymbol owner, INamedTypeSymbol? expected) =>
            expected is not null && SymbolEqualityComparer.Default.Equals(owner, expected);

        private static bool NotGeneric(IMethodSymbol method) => !method.IsGenericMethod;

        private static bool FirstParameterIsString(IMethodSymbol method) =>
            method.Parameters.Length > 0 && method.Parameters[0].Type.SpecialType == SpecialType.System_String;

        private void AddReflection(Compilation compilation, string typeName, string methodName, Func<IMethodSymbol, bool>? filter, bool byName = false)
        {
            var type = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, typeName);
            if (type is null)
            {
                return;
            }

            foreach (var member in type.GetMembers(methodName))
            {
                if (member is IMethodSymbol method && (filter is null || filter(method)))
                {
                    _reflectionDispatch.Add(method.OriginalDefinition);
                    if (byName)
                    {
                        _lookupsByName.Add(method.OriginalDefinition);
                    }
                }
            }
        }
    }
}
