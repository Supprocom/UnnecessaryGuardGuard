using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch21Tests
    {
        private const string Source0940 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0940
            {
                internal unsafe partial record Name1
                {
                    public Name1(string value13, int value14, int value15, string value16, bool value17, bool value18, double value19, string[] value20, string value21) { }
                }
                public unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value22) { }
                    public Name3() { }
                }
                internal static partial class Name8
                {
            // BEGIN_CITED
                internal static async Task<Name1> Name7(CSharpCompilation value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    IAssemblySymbol value2 = value1.GetTypeByMetadataName("…1")?.ContainingAssembly
                        ?? throw new InvalidDataException("…2");
                    using CancellationTokenSource value3 = new();
                    Name2 value4 = new(value2, value3);
                    ImmutableArray<DiagnosticAnalyzer> value5 =
                        [new Name3(), value4];
                    CompilationWithAnalyzers value6 = value1.WithAnalyzers(value5);
                    Task<ImmutableArray<Diagnostic>> value7 = value6.GetAnalyzerDiagnosticsAsync(value3.Token);
                    try { _ = await Task.WhenAny(value7, value4.Name4).WaitAsync(TimeSpan.FromSeconds(30)).ConfigureAwait(false); }
                    catch (TimeoutException)
                    {
                        await value3.CancelAsync().ConfigureAwait(false);
                        try { _ = await value7.ConfigureAwait(false); }
                        catch (OperationCanceledException) { }   // <- MUST-FIRE here
                        throw;
                    }
                    if (!value4.Name4.IsCompletedSuccessfully)
                    {
                        _ = await value7.ConfigureAwait(false);
                        throw new InvalidOperationException("…3");
                    }
                    string value8 = await value4.Name4.ConfigureAwait(false);
                    bool value9 = false;
                    try { _ = await value7.ConfigureAwait(false); }
                    catch (OperationCanceledException) { value9 = true; }
                    double value10 = Stopwatch.GetElapsedTime(value4.Name5).TotalMilliseconds;

                    
                    
                    ImmutableArray<Diagnostic> value11 = await value1.WithAnalyzers(
                        ImmutableArray.Create<DiagnosticAnalyzer>(new Name3()))
                        .GetAnalyzerDiagnosticsAsync(CancellationToken.None).ConfigureAwait(false);
                    return new(typeof(CSharpCompilation).Assembly.GetName().Version!.ToString(),
                        value1.SyntaxTrees.Length, value4.Name6,
                        value8, true, value9, value10,
                        value11.Select(static value12 => value12.Id).Order(StringComparer.Ordinal).ToArray(),
                        "…4");
                }
            // END_CITED
                    private unsafe partial class Name2 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                    {
                        public Name2(global::Microsoft.CodeAnalysis.IAssemblySymbol value23, global::System.Threading.CancellationTokenSource value24) { }
                        internal global::System.Threading.Tasks.Task<string> Name4 { get; }
                        internal int Name6 { get; }
                        internal long Name5 { get; }
                        public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                        public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value25) { }
                    }
                }
            }

            """";

        private const string Source0941 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0941
            {
                internal unsafe partial record Name1
                {
                    public Name1(string value13, int value14, int value15, string value16, bool value17, bool value18, double value19, string[] value20, string value21) { }
                }
                public unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value22) { }
                    public Name3() { }
                }
                internal static partial class Name8
                {
            // BEGIN_CITED
                internal static async Task<Name1> Name7(CSharpCompilation value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    IAssemblySymbol value2 = value1.GetTypeByMetadataName("…1")?.ContainingAssembly
                        ?? throw new InvalidDataException("…2");
                    using CancellationTokenSource value3 = new();
                    Name2 value4 = new(value2, value3);
                    ImmutableArray<DiagnosticAnalyzer> value5 =
                        [new Name3(), value4];
                    CompilationWithAnalyzers value6 = value1.WithAnalyzers(value5);
                    Task<ImmutableArray<Diagnostic>> value7 = value6.GetAnalyzerDiagnosticsAsync(value3.Token);
                    try { _ = await Task.WhenAny(value7, value4.Name4).WaitAsync(TimeSpan.FromSeconds(30)).ConfigureAwait(false); }
                    catch (TimeoutException)
                    {
                        await value3.CancelAsync().ConfigureAwait(false);
                        try { _ = await value7.ConfigureAwait(false); }
                        catch (OperationCanceledException) { }
                        throw;
                    }
                    if (!value4.Name4.IsCompletedSuccessfully)
                    {
                        _ = await value7.ConfigureAwait(false);
                        throw new InvalidOperationException("…3");
                    }
                    string value8 = await value4.Name4.ConfigureAwait(false);
                    bool value9 = false;
                    try { _ = await value7.ConfigureAwait(false); }
                    catch (OperationCanceledException) { value9 = true; }   // <- MUST-NOT-FIRE here
                    double value10 = Stopwatch.GetElapsedTime(value4.Name5).TotalMilliseconds;

                    
                    
                    ImmutableArray<Diagnostic> value11 = await value1.WithAnalyzers(
                        ImmutableArray.Create<DiagnosticAnalyzer>(new Name3()))
                        .GetAnalyzerDiagnosticsAsync(CancellationToken.None).ConfigureAwait(false);
                    return new(typeof(CSharpCompilation).Assembly.GetName().Version!.ToString(),
                        value1.SyntaxTrees.Length, value4.Name6,
                        value8, true, value9, value10,
                        value11.Select(static value12 => value12.Id).Order(StringComparer.Ordinal).ToArray(),
                        "…4");
                }
            // END_CITED
                    private unsafe partial class Name2 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                    {
                        public Name2(global::Microsoft.CodeAnalysis.IAssemblySymbol value23, global::System.Threading.CancellationTokenSource value24) { }
                        internal global::System.Threading.Tasks.Task<string> Name4 { get; }
                        internal int Name6 { get; }
                        internal long Name5 { get; }
                        public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                        public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value25) { }
                    }
                }
            }

            """";

        private const string Source0942 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0942
            {
                internal static unsafe partial class Name12
                {
            // BEGIN_CITED
                private static Name1 Name11(string value1, string value2, int value3, int value4)
                {
                    long* value5 = (long*)NativeMemory.Alloc((nuint)value3 * sizeof(long));
                    long* value6 = (long*)NativeMemory.Alloc((nuint)value3 * sizeof(long));
                    try
                    {
                        for (int value7 = 0; value7 < value3; value7++)
                        {
                            value5[value7] = Name2(value7);
                        }

                        
                        for (int value8 = 0; value8 < value3; value8++)
                        {
                            int value9 = (int)(((long)value8 * 7919L + 104729L) % value3);
                            value6[value8] = value5[value9];
                        }

                        using Process value10 = Process.GetCurrentProcess();
                        string value11 = Name3();
                        long value12 = Name4.Name5().Name6;
                        int value13 = GC.CollectionCount(0);
                        int value14 = GC.CollectionCount(1);
                        int value15 = GC.CollectionCount(2);
                        TimeSpan value16 = GC.GetTotalPauseDuration();

                        double value17 = 0;
                        double value18 = 0;
                        double value19 = 0;
                        double value20 = 0;
                        double value21 = 0;
                        double value22 = 0;
                        long value23 = 0;
                        long value24 = 0;
                        long value25 = 0;
                        long value26 = 0;

                        if (string.Equals(value2, "…1", StringComparison.Ordinal))
                        {
                            for (int value27 = 0; value27 < value4; value27++)
                            {
                                using Name7<long, long> value29 = new(value28: value3);

                                TimeSpan value30 = value10.TotalProcessorTime;
                                long value31 = Stopwatch.GetTimestamp();
                                for (int value32 = 0; value32 < value3; value32++)
                                {
                                    value29[value5[value32]] = (value32 * 3L) + 1L;
                                }

                                value17 += Stopwatch.GetElapsedTime(value31).TotalMilliseconds;
                                value18 += (value10.TotalProcessorTime - value30).TotalMilliseconds;

                                if (value27 == value4 - 1)
                                {
                                    value25 = GC.GetTotalMemory(forceFullCollection: false);
                                    value26 = Math.Max(0, Name4.Name5().Name6 - value12);   // <- MUST-FIRE here
                                }

                                TimeSpan value33 = value10.TotalProcessorTime;
                                long value34 = Stopwatch.GetTimestamp();
                                long value35 = 0;
                                for (int value36 = 0; value36 < value3; value36++)
                                {
                                    if (value29.Name8(value6[value36], out long value37))
                                    {
                                        value35 += value37;
                                    }
                                }

                                value19 += Stopwatch.GetElapsedTime(value34).TotalMilliseconds;
                                value20 += (value10.TotalProcessorTime - value33).TotalMilliseconds;
                                value23 = value35;

                                TimeSpan value38 = value10.TotalProcessorTime;
                                long value39 = Stopwatch.GetTimestamp();
                                long value40 = 0;
                                for (int value41 = 0; value41 < value3; value41 += 2)
                                {
                                    if (value29.Name9(value5[value41], out long value42))
                                    {
                                        value40 += value42;
                                    }
                                }

                                for (int value43 = 1; value43 < value3; value43 += 2)
                                {
                                    if (value29.Name8(value5[value43], out long value44))
                                    {
                                        value40 ^= value44;
                                    }
                                }

                                value21 += Stopwatch.GetElapsedTime(value39).TotalMilliseconds;
                                value22 += (value10.TotalProcessorTime - value38).TotalMilliseconds;
                                value24 = value40 + value29.Name10;
                            }
                        }
                        else if (string.Equals(value2, "…2", StringComparison.Ordinal))
                        {
                            for (int value45 = 0; value45 < value4; value45++)
                            {
                                Dictionary<long, long> value46 = new(capacity: value3);

                                TimeSpan value47 = value10.TotalProcessorTime;
                                long value48 = Stopwatch.GetTimestamp();
                                for (int value49 = 0; value49 < value3; value49++)
                                {
                                    value46[value5[value49]] = (value49 * 3L) + 1L;
                                }

                                value17 += Stopwatch.GetElapsedTime(value48).TotalMilliseconds;
                                value18 += (value10.TotalProcessorTime - value47).TotalMilliseconds;

                                if (value45 == value4 - 1)
                                {
                                    value25 = GC.GetTotalMemory(forceFullCollection: false);
                                }

                                TimeSpan value50 = value10.TotalProcessorTime;
                                long value51 = Stopwatch.GetTimestamp();
                                long value52 = 0;
                                for (int value53 = 0; value53 < value3; value53++)
                                {
                                    if (value46.TryGetValue(value6[value53], out long value54))
                                    {
                                        value52 += value54;
                                    }
                                }

                                value19 += Stopwatch.GetElapsedTime(value51).TotalMilliseconds;
                                value20 += (value10.TotalProcessorTime - value50).TotalMilliseconds;
                                value23 = value52;

                                TimeSpan value55 = value10.TotalProcessorTime;
                                long value56 = Stopwatch.GetTimestamp();
                                long value57 = 0;
                                for (int value58 = 0; value58 < value3; value58 += 2)
                                {
                                    if (value46.Remove(value5[value58], out long value59))
                                    {
                                        value57 += value59;
                                    }
                                }

                                for (int value60 = 1; value60 < value3; value60 += 2)
                                {
                                    if (value46.TryGetValue(value5[value60], out long value61))
                                    {
                                        value57 ^= value61;
                                    }
                                }

                                value21 += Stopwatch.GetElapsedTime(value56).TotalMilliseconds;
                                value22 += (value10.TotalProcessorTime - value55).TotalMilliseconds;
                                value24 = value57 + value46.Count;
                            }
                        }
                        else if (string.Equals(value2, "…3", StringComparison.Ordinal))
                        {
                            
                            TimeSpan value62 = value10.TotalProcessorTime;
                            long value63 = Stopwatch.GetTimestamp();
                            Dictionary<long, long> value64 = new(capacity: value3);
                            for (int value65 = 0; value65 < value3; value65++)
                            {
                                value64[value5[value65]] = (value65 * 3L) + 1L;
                            }

                            FrozenDictionary<long, long> value66 = value64.ToFrozenDictionary();
                            value64 = null!;
                            value17 = Stopwatch.GetElapsedTime(value63).TotalMilliseconds;
                            value18 = (value10.TotalProcessorTime - value62).TotalMilliseconds;
                            value25 = GC.GetTotalMemory(forceFullCollection: false);

                            TimeSpan value67 = value10.TotalProcessorTime;
                            long value68 = Stopwatch.GetTimestamp();
                            long value69 = 0;
                            for (int value70 = 0; value70 < value4; value70++)
                            {
                                value69 = 0;
                                for (int value71 = 0; value71 < value3; value71++)
                                {
                                    if (value66.TryGetValue(value6[value71], out long value72))
                                    {
                                        value69 += value72;
                                    }
                                }
                            }

                            value19 = Stopwatch.GetElapsedTime(value68).TotalMilliseconds;
                            value20 = (value10.TotalProcessorTime - value67).TotalMilliseconds;
                            value23 = value69;
                            value24 = value66.Count;
                        }
                        else
                        {
                            throw new ArgumentOutOfRangeException(nameof(value2), value2, "…4");
                        }

                        TimeSpan value73 = GC.GetTotalPauseDuration() - value16;
                        value10.Refresh();
                        return new Name1(
                            value74: value1,
                            value75: value2,
                            value76: GCSettings.IsServerGC,
                            value77: value3,
                            value78: value4,
                            value79: value17,
                            value80: value18,
                            value81: value19,
                            value82: value20,
                            value83: 0,
                            value84: value21,
                            value85: value22,
                            value86: value18 + value20 + value22,
                            value87: value23,
                            value88: value24,
                            value89: value25,
                            value90: value26,
                            value91: value10.WorkingSet64,
                            value92: GC.CollectionCount(0) - value13,
                            value93: GC.CollectionCount(1) - value14,
                            value94: GC.CollectionCount(2) - value15,
                            value95: value73.TotalMilliseconds,
                            value96: value11,
                            value97: Name3());
                    }
                    finally
                    {
                        NativeMemory.Free(value6);
                        NativeMemory.Free(value5);
                    }
                }
            // END_CITED
                    private static long Name2(int value98) { return default!; }
                    private static string Name3() { return default!; }
                    internal unsafe partial record Name1
                    {
                        private readonly string value74;
                        private readonly string value75;
                        private readonly bool value76;
                        private readonly int value77;
                        private readonly int value78;
                        private readonly double value79;
                        private readonly double value80;
                        private readonly double value81;
                        private readonly double value82;
                        private readonly double value83;
                        private readonly double value84;
                        private readonly double value85;
                        private readonly double value86;
                        private readonly long value87;
                        private readonly long value88;
                        private readonly long value89;
                        private readonly long value90;
                        private readonly long value91;
                        private readonly int value92;
                        private readonly int value93;
                        private readonly int value94;
                        private readonly double value95;
                        private readonly string value96;
                        private readonly string value97;
                        public Name1(string value74, string value75, bool value76, int value77, int value78, double value79, double value80, double value81, double value82, double value83, double value84, double value85, double value86, long value87, long value88, long value89, long value90, long value91, int value92, int value93, int value94, double value95, string value96, string value97) { }
                    }
                }
                public unsafe readonly partial record struct Name13
                {
                    public long Name6 { get; init; }
                }
                public static unsafe partial class Name4
                {
                    public static Name13 Name5() { return default!; }
                }
                public unsafe partial class Name7<TParam1, TParam2> : global::System.IDisposable where TParam1 : unmanaged where TParam2 : unmanaged
                {
                    private readonly int value28;
                    public Name7(int value28) { }
                    public int Name10 { get; }
                    public TParam2 this[TParam1 value99] { get => default!; set { } }
                    public bool Name8(TParam1 value100, scoped out TParam2 value101) { value101 = default!; return default!; }
                    public bool Name9(TParam1 value102, scoped out TParam2 value103) { value103 = default!; return default!; }
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0943 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0943
            {
                public unsafe partial class Name10<TParam1, TParam2> : global::System.IDisposable where TParam1 : unmanaged where TParam2 : unmanaged
                {
                    private readonly int value31;
                    public Name10(Name9 value127, int value31) { }
                    public int Name15 { get; }
                    public TParam2 this[TParam1 value128] { get => default!; set { } }
                    public bool Name13(TParam1 value129, scoped out TParam2 value130) { value130 = default!; return default!; }
                    public void Dispose() { }
                }
                internal static unsafe partial class Name17
                {
            // BEGIN_CITED
                private static Name1 Name16(string value1, string value2, int value3, int value4)
                {
                    byte* value5 = (byte*)NativeMemory.Alloc((nuint)((long)value3 * Name2));
                    int* value6 = (int*)NativeMemory.Alloc((nuint)value3 * sizeof(int));
                    try
                    {
                        for (int value7 = 0; value7 < value3; value7++)
                        {
                            Name3(value5 + ((long)value7 * Name2), value7);
                        }

                        for (int value8 = 0; value8 < value3; value8++)
                        {
                            value6[value8] = (int)(((long)value8 * 7919L + 104729L) % value3);
                        }

                        using Process value9 = Process.GetCurrentProcess();
                        string value10 = Name4();
                        long value11 = Name5.Name6().Name7;
                        int value12 = GC.CollectionCount(0);
                        int value13 = GC.CollectionCount(1);
                        int value14 = GC.CollectionCount(2);
                        TimeSpan value15 = GC.GetTotalPauseDuration();

                        double value16 = 0;
                        double value17 = 0;
                        double value18 = 0;
                        double value19 = 0;
                        double value20 = 0;
                        double value21 = 0;
                        double value22 = 0;
                        long value23 = 0;
                        long value24 = 0;
                        long value25 = 0;
                        long value26 = 0;

                        if (string.Equals(value2, "…1", StringComparison.Ordinal))
                        {
                            Name8* value27 = (Name8*)NativeMemory.Alloc((nuint)value3 * (nuint)sizeof(Name8));
                            try
                            {
                                for (int value28 = 0; value28 < value4; value28++)
                                {
                                    using Name9 value30 = new(value29: value3);
                                    using Name10<Name8, int> value32 = new(value30, value31: value3);

                                    TimeSpan value33 = value9.TotalProcessorTime;
                                    long value34 = Stopwatch.GetTimestamp();
                                    for (int value35 = 0; value35 < value3; value35++)
                                    {
                                        ReadOnlySpan<byte> value36 = new(value5 + ((long)value35 * Name2), Name2);
                                        Name8 value37 = value30.Name11(value36);
                                        value27[value35] = value37;
                                        value32[value37] = (value35 * 3) + 1;
                                    }

                                    value16 += Stopwatch.GetElapsedTime(value34).TotalMilliseconds;
                                    value17 += (value9.TotalProcessorTime - value33).TotalMilliseconds;

                                    if (value28 == value4 - 1)
                                    {
                                        value25 = GC.GetTotalMemory(forceFullCollection: false);
                                        value26 = Math.Max(0, Name5.Name6().Name7 - value11);   // <- MUST-FIRE here
                                    }

                                    
                                    TimeSpan value38 = value9.TotalProcessorTime;
                                    long value39 = Stopwatch.GetTimestamp();
                                    long value40 = 0;
                                    for (int value41 = 0; value41 < value3; value41++)
                                    {
                                        int value42 = value6[value41];
                                        ReadOnlySpan<byte> value43 = new(value5 + ((long)value42 * Name2), Name2);
                                        if (value32.Name12(value43, out int value44))
                                        {
                                            value40 += value44;
                                        }
                                    }

                                    value18 += Stopwatch.GetElapsedTime(value39).TotalMilliseconds;
                                    value19 += (value9.TotalProcessorTime - value38).TotalMilliseconds;
                                    value23 = value40;

                                    
                                    TimeSpan value45 = value9.TotalProcessorTime;
                                    long value46 = 0;
                                    for (int value47 = 0; value47 < value3; value47++)
                                    {
                                        int value48 = value6[value47];
                                        if (value32.Name13(value27[value48], out int value49))
                                        {
                                            value46 += value49;
                                        }
                                    }

                                    value20 += (value9.TotalProcessorTime - value45).TotalMilliseconds;
                                    if (value46 != value40)
                                    {
                                        throw new InvalidOperationException("…2");
                                    }

                                    
                                    TimeSpan value50 = value9.TotalProcessorTime;
                                    long value51 = Stopwatch.GetTimestamp();
                                    long value52 = 0;
                                    for (int value53 = 0; value53 < value3; value53 += 2)
                                    {
                                        ReadOnlySpan<byte> value54 = new(value5 + ((long)value53 * Name2), Name2);
                                        if (value32.Name14(value54))
                                        {
                                            value52 += (value53 * 3) + 1;
                                        }
                                    }

                                    for (int value55 = 1; value55 < value3; value55 += 2)
                                    {
                                        ReadOnlySpan<byte> value56 = new(value5 + ((long)value55 * Name2), Name2);
                                        if (value32.Name12(value56, out int value57))
                                        {
                                            value52 ^= value57;
                                        }
                                    }

                                    value21 += Stopwatch.GetElapsedTime(value51).TotalMilliseconds;
                                    value22 += (value9.TotalProcessorTime - value50).TotalMilliseconds;
                                    value24 = value52 + value32.Name15;
                                }
                            }
                            finally
                            {
                                NativeMemory.Free(value27);
                            }
                        }
                        else if (string.Equals(value2, "…3", StringComparison.Ordinal))
                        {
                            Span<char> value58 = stackalloc char[Name2];
                            for (int value59 = 0; value59 < value4; value59++)
                            {
                                Dictionary<string, int> value60 = new(capacity: value3, StringComparer.Ordinal);
                                Dictionary<string, int>.AlternateLookup<ReadOnlySpan<char>> value61 = value60.GetAlternateLookup<ReadOnlySpan<char>>();

                                TimeSpan value62 = value9.TotalProcessorTime;
                                long value63 = Stopwatch.GetTimestamp();
                                for (int value64 = 0; value64 < value3; value64++)
                                {
                                    ReadOnlySpan<byte> value65 = new(value5 + ((long)value64 * Name2), Name2);
                                    int value66 = Encoding.UTF8.GetChars(value65, value58);
                                    value61[value58.Slice(0, value66)] = (value64 * 3) + 1;
                                }

                                value16 += Stopwatch.GetElapsedTime(value63).TotalMilliseconds;
                                value17 += (value9.TotalProcessorTime - value62).TotalMilliseconds;

                                if (value59 == value4 - 1)
                                {
                                    value25 = GC.GetTotalMemory(forceFullCollection: false);
                                }

                                TimeSpan value67 = value9.TotalProcessorTime;
                                long value68 = Stopwatch.GetTimestamp();
                                long value69 = 0;
                                for (int value70 = 0; value70 < value3; value70++)
                                {
                                    int value71 = value6[value70];
                                    ReadOnlySpan<byte> value72 = new(value5 + ((long)value71 * Name2), Name2);
                                    int value73 = Encoding.UTF8.GetChars(value72, value58);
                                    if (value61.TryGetValue(value58.Slice(0, value73), out int value74))
                                    {
                                        value69 += value74;
                                    }
                                }

                                value18 += Stopwatch.GetElapsedTime(value68).TotalMilliseconds;
                                value19 += (value9.TotalProcessorTime - value67).TotalMilliseconds;
                                value23 = value69;

                                TimeSpan value75 = value9.TotalProcessorTime;
                                long value76 = Stopwatch.GetTimestamp();
                                long value77 = 0;
                                for (int value78 = 0; value78 < value3; value78 += 2)
                                {
                                    ReadOnlySpan<byte> value79 = new(value5 + ((long)value78 * Name2), Name2);
                                    int value80 = Encoding.UTF8.GetChars(value79, value58);
                                    if (value61.Remove(value58.Slice(0, value80)))
                                    {
                                        value77 += (value78 * 3) + 1;
                                    }
                                }

                                for (int value81 = 1; value81 < value3; value81 += 2)
                                {
                                    ReadOnlySpan<byte> value82 = new(value5 + ((long)value81 * Name2), Name2);
                                    int value83 = Encoding.UTF8.GetChars(value82, value58);
                                    if (value61.TryGetValue(value58.Slice(0, value83), out int value84))
                                    {
                                        value77 ^= value84;
                                    }
                                }

                                value21 += Stopwatch.GetElapsedTime(value76).TotalMilliseconds;
                                value22 += (value9.TotalProcessorTime - value75).TotalMilliseconds;
                                value24 = value77 + value60.Count;
                            }
                        }
                        else if (string.Equals(value2, "…4", StringComparison.Ordinal))
                        {
                            Span<char> value85 = stackalloc char[Name2];
                            TimeSpan value86 = value9.TotalProcessorTime;
                            long value87 = Stopwatch.GetTimestamp();
                            Dictionary<string, int> value88 = new(capacity: value3, StringComparer.Ordinal);
                            for (int value89 = 0; value89 < value3; value89++)
                            {
                                ReadOnlySpan<byte> value90 = new(value5 + ((long)value89 * Name2), Name2);
                                value88[Encoding.UTF8.GetString(value90)] = (value89 * 3) + 1;
                            }

                            FrozenDictionary<string, int> value91 = value88.ToFrozenDictionary(StringComparer.Ordinal);
                            value88 = null!;
                            value16 = Stopwatch.GetElapsedTime(value87).TotalMilliseconds;
                            value17 = (value9.TotalProcessorTime - value86).TotalMilliseconds;
                            value25 = GC.GetTotalMemory(forceFullCollection: false);

                            FrozenDictionary<string, int>.AlternateLookup<ReadOnlySpan<char>> value92 = value91.GetAlternateLookup<ReadOnlySpan<char>>();
                            TimeSpan value93 = value9.TotalProcessorTime;
                            long value94 = Stopwatch.GetTimestamp();
                            long value95 = 0;
                            for (int value96 = 0; value96 < value4; value96++)
                            {
                                value95 = 0;
                                for (int value97 = 0; value97 < value3; value97++)
                                {
                                    int value98 = value6[value97];
                                    ReadOnlySpan<byte> value99 = new(value5 + ((long)value98 * Name2), Name2);
                                    int value100 = Encoding.UTF8.GetChars(value99, value85);
                                    if (value92.TryGetValue(value85.Slice(0, value100), out int value101))
                                    {
                                        value95 += value101;
                                    }
                                }
                            }

                            value18 = Stopwatch.GetElapsedTime(value94).TotalMilliseconds;
                            value19 = (value9.TotalProcessorTime - value93).TotalMilliseconds;
                            value23 = value95;
                            value24 = value91.Count;
                        }
                        else
                        {
                            throw new ArgumentOutOfRangeException(nameof(value2), value2, "…5");
                        }

                        TimeSpan value102 = GC.GetTotalPauseDuration() - value15;
                        value9.Refresh();
                        return new Name1(
                            value103: value1,
                            value104: value2,
                            value105: GCSettings.IsServerGC,
                            value106: value3,
                            value107: value4,
                            value108: value16,
                            value109: value17,
                            value110: value18,
                            value111: value19,
                            value112: value20,
                            value113: value21,
                            value114: value22,
                            value115: value17 + value19 + value22,
                            value116: value23,
                            value117: value24,
                            value118: value25,
                            value119: value26,
                            value120: value9.WorkingSet64,
                            value121: GC.CollectionCount(0) - value12,
                            value122: GC.CollectionCount(1) - value13,
                            value123: GC.CollectionCount(2) - value14,
                            value124: value102.TotalMilliseconds,
                            value125: value10,
                            value126: Name4());
                    }
                    finally
                    {
                        NativeMemory.Free(value6);
                        NativeMemory.Free(value5);
                    }
                }
            // END_CITED
                    private const int Name2 = 16;
                    private static void Name3(byte* value131, int value132) { }
                    private static string Name4() { return default!; }
                    internal unsafe partial record Name1
                    {
                        private readonly string value103;
                        private readonly string value104;
                        private readonly bool value105;
                        private readonly int value106;
                        private readonly int value107;
                        private readonly double value108;
                        private readonly double value109;
                        private readonly double value110;
                        private readonly double value111;
                        private readonly double value112;
                        private readonly double value113;
                        private readonly double value114;
                        private readonly double value115;
                        private readonly long value116;
                        private readonly long value117;
                        private readonly long value118;
                        private readonly long value119;
                        private readonly long value120;
                        private readonly int value121;
                        private readonly int value122;
                        private readonly int value123;
                        private readonly double value124;
                        private readonly string value125;
                        private readonly string value126;
                        public Name1(string value103, string value104, bool value105, int value106, int value107, double value108, double value109, double value110, double value111, double value112, double value113, double value114, double value115, long value116, long value117, long value118, long value119, long value120, int value121, int value122, int value123, double value124, string value125, string value126) { }
                    }
                }
                public unsafe readonly partial record struct Name18
                {
                    public long Name7 { get; init; }
                }
                public static unsafe partial class Name19
                {
                    public static bool Name12<TParam3>(this Name10<Name8, TParam3> value133, scoped global::System.ReadOnlySpan<byte> value134, scoped out TParam3 value135) where TParam3 : unmanaged { value135 = default!; return default!; }
                    public static bool Name14<TParam4>(this Name10<Name8, TParam4> value136, scoped global::System.ReadOnlySpan<byte> value137) where TParam4 : unmanaged { return default!; }
                }
                public static unsafe partial class Name5
                {
                    public static Name18 Name6() { return default!; }
                }
                public unsafe readonly partial struct Name8 : global::System.IEquatable<Name8>
                {
                    public bool Equals(Name8 value138) { return default!; }
                }
                public unsafe partial class Name9 : global::System.IDisposable
                {
                    private readonly int value29;
                    public Name9(int value29) { }
                    public Name8 Name11(scoped global::System.ReadOnlySpan<byte> value139) { return default!; }
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0944 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0944
            {
                internal static unsafe partial class Name14
                {
            // BEGIN_CITED
                private static Name1 Name13(string value1, string value2, int value3, int value4)
                {
                    using Process value5 = Process.GetCurrentProcess();
                    string value6 = Name2();
                    long value7 = Name3.Name4().Name5;
                    int value8 = GC.CollectionCount(0);
                    int value9 = GC.CollectionCount(1);
                    int value10 = GC.CollectionCount(2);
                    TimeSpan value11 = GC.GetTotalPauseDuration();

                    TimeSpan value12 = value5.TotalProcessorTime;
                    long value13 = Stopwatch.GetTimestamp();
                    long value14 = 0;
                    long value15 = 0;

                    if (string.Equals(value2, "…1", StringComparison.Ordinal))
                    {
                        using Name6 value17 = new(value16: 256 * 1024);
                        for (int value18 = 0; value18 < value3; value18++)
                        {
                            using (Name7<long, long> value20 = new(value17, value19: value4))
                            {
                                long value21 = (long)value18 * 131_071L;
                                for (int value22 = 0; value22 < value4; value22++)
                                {
                                    long value23 = Name8(value22) ^ value21;
                                    ref long value24 = ref value20.Name9(value23, out _);
                                    value24 += value22 + 1;
                                }

                                for (int value25 = 0; value25 < value4; value25++)
                                {
                                    long value26 = Name8((value25 * 7) & (value4 - 1)) ^ value21;
                                    if (value20.Name10(value26, out long value27))
                                    {
                                        value14 += value27;
                                    }
                                }

                                if (value18 == 0)
                                {
                                    value15 = Math.Max(0, Name3.Name4().Name5 - value7);   // <- MUST-FIRE here
                                }
                            }

                            value17.Name11();
                        }
                    }
                    else if (string.Equals(value2, "…2", StringComparison.Ordinal))
                    {
                        using Name7<long, long> value29 = new(value28: value4);
                        for (int value30 = 0; value30 < value3; value30++)
                        {
                            long value31 = (long)value30 * 131_071L;
                            for (int value32 = 0; value32 < value4; value32++)
                            {
                                long value33 = Name8(value32) ^ value31;
                                ref long value34 = ref value29.Name9(value33, out _);
                                value34 += value32 + 1;
                            }

                            for (int value35 = 0; value35 < value4; value35++)
                            {
                                long value36 = Name8((value35 * 7) & (value4 - 1)) ^ value31;
                                if (value29.Name10(value36, out long value37))
                                {
                                    value14 += value37;
                                }
                            }

                            if (value30 == 0)
                            {
                                value15 = Math.Max(0, Name3.Name4().Name5 - value7);
                            }

                            value29.Name12();
                        }
                    }
                    else if (string.Equals(value2, "…3", StringComparison.Ordinal))
                    {
                        Dictionary<long, long> value38 = new(capacity: value4);
                        for (int value39 = 0; value39 < value3; value39++)
                        {
                            long value40 = (long)value39 * 131_071L;
                            for (int value41 = 0; value41 < value4; value41++)
                            {
                                long value42 = Name8(value41) ^ value40;
                                ref long value43 = ref CollectionsMarshal.GetValueRefOrAddDefault(value38, value42, out _);
                                value43 += value41 + 1;
                            }

                            for (int value44 = 0; value44 < value4; value44++)
                            {
                                long value45 = Name8((value44 * 7) & (value4 - 1)) ^ value40;
                                if (value38.TryGetValue(value45, out long value46))
                                {
                                    value14 += value46;
                                }
                            }

                            value38.Clear();
                        }
                    }
                    else if (string.Equals(value2, "…4", StringComparison.Ordinal))
                    {
                        for (int value47 = 0; value47 < value3; value47++)
                        {
                            Dictionary<long, long> value48 = new(capacity: value4);
                            long value49 = (long)value47 * 131_071L;
                            for (int value50 = 0; value50 < value4; value50++)
                            {
                                long value51 = Name8(value50) ^ value49;
                                ref long value52 = ref CollectionsMarshal.GetValueRefOrAddDefault(value48, value51, out _);
                                value52 += value50 + 1;
                            }

                            for (int value53 = 0; value53 < value4; value53++)
                            {
                                long value54 = Name8((value53 * 7) & (value4 - 1)) ^ value49;
                                if (value48.TryGetValue(value54, out long value55))
                                {
                                    value14 += value55;
                                }
                            }
                        }
                    }
                    else
                    {
                        throw new ArgumentOutOfRangeException(nameof(value2), value2, "…5");
                    }

                    double value56 = Stopwatch.GetElapsedTime(value13).TotalMilliseconds;
                    double value57 = (value5.TotalProcessorTime - value12).TotalMilliseconds;
                    long value58 = GC.GetTotalMemory(forceFullCollection: false);
                    TimeSpan value59 = GC.GetTotalPauseDuration() - value11;
                    value5.Refresh();

                    return new Name1(
                        value60: value1,
                        value61: value2,
                        value62: GCSettings.IsServerGC,
                        value63: value4,
                        value64: value3,
                        value65: value56,
                        value66: value57,
                        value67: 0,
                        value68: 0,
                        value69: 0,
                        value70: 0,
                        value71: 0,
                        value72: value57,
                        value73: value14,
                        value74: value14,
                        value75: value58,
                        value76: value15,
                        value77: value5.WorkingSet64,
                        value78: GC.CollectionCount(0) - value8,
                        value79: GC.CollectionCount(1) - value9,
                        value80: GC.CollectionCount(2) - value10,
                        value81: value59.TotalMilliseconds,
                        value82: value6,
                        value83: Name2());
                }
            // END_CITED
                    private static long Name8(int value84) { return default!; }
                    private static string Name2() { return default!; }
                    internal unsafe partial record Name1
                    {
                        private readonly string value60;
                        private readonly string value61;
                        private readonly bool value62;
                        private readonly int value63;
                        private readonly int value64;
                        private readonly double value65;
                        private readonly double value66;
                        private readonly double value67;
                        private readonly double value68;
                        private readonly double value69;
                        private readonly double value70;
                        private readonly double value71;
                        private readonly double value72;
                        private readonly long value73;
                        private readonly long value74;
                        private readonly long value75;
                        private readonly long value76;
                        private readonly long value77;
                        private readonly int value78;
                        private readonly int value79;
                        private readonly int value80;
                        private readonly double value81;
                        private readonly string value82;
                        private readonly string value83;
                        public Name1(string value60, string value61, bool value62, int value63, int value64, double value65, double value66, double value67, double value68, double value69, double value70, double value71, double value72, long value73, long value74, long value75, long value76, long value77, int value78, int value79, int value80, double value81, string value82, string value83) { }
                    }
                }
                public unsafe readonly partial record struct Name15
                {
                    public long Name5 { get; init; }
                }
                public enum Name16
                {
                    Name17 = 0,
                    Name18 = 1,
                    Name19 = 0,
                    Name20 = 1,
                }
                public static unsafe partial class Name3
                {
                    public static Name15 Name4() { return default!; }
                }
                public unsafe partial class Name6 : global::System.IDisposable
                {
                    private readonly nuint value16;
                    public Name6(nuint value16 = 0U, Name16 value85 = (Name16)0) { }
                    public void Name11() { }
                    public void Dispose() { }
                }
                public unsafe partial class Name7<TParam1, TParam2> : global::System.IDisposable where TParam1 : unmanaged where TParam2 : unmanaged
                {
                    private readonly int value19;
                    private readonly int value28;
                    public Name7(int value28) { }
                    public Name7(Name6 value86, int value19) { }
                    public bool Name10(TParam1 value87, scoped out TParam2 value88) { value88 = default!; return default!; }
                    public ref TParam2 Name9(TParam1 value89, scoped out bool value90) { value90 = default!; return ref global::System.Runtime.CompilerServices.Unsafe.NullRef<TParam2>(); }
                    public void Name12() { }
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0945 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0945
            {
                internal static unsafe partial class Name14
                {
            // BEGIN_CITED
                private static Name1 Name13(string value1, string value2, int value3, int value4)
                {
                    using Process value5 = Process.GetCurrentProcess();
                    string value6 = Name2();
                    long value7 = Name3.Name4().Name5;
                    int value8 = GC.CollectionCount(0);
                    int value9 = GC.CollectionCount(1);
                    int value10 = GC.CollectionCount(2);
                    TimeSpan value11 = GC.GetTotalPauseDuration();

                    TimeSpan value12 = value5.TotalProcessorTime;
                    long value13 = Stopwatch.GetTimestamp();
                    long value14 = 0;
                    long value15 = 0;

                    if (string.Equals(value2, "…1", StringComparison.Ordinal))
                    {
                        using Name6 value17 = new(value16: 256 * 1024);
                        for (int value18 = 0; value18 < value3; value18++)
                        {
                            using (Name7<long, long> value20 = new(value17, value19: value4))
                            {
                                long value21 = (long)value18 * 131_071L;
                                for (int value22 = 0; value22 < value4; value22++)
                                {
                                    long value23 = Name8(value22) ^ value21;
                                    ref long value24 = ref value20.Name9(value23, out _);
                                    value24 += value22 + 1;
                                }

                                for (int value25 = 0; value25 < value4; value25++)
                                {
                                    long value26 = Name8((value25 * 7) & (value4 - 1)) ^ value21;
                                    if (value20.Name10(value26, out long value27))
                                    {
                                        value14 += value27;
                                    }
                                }

                                if (value18 == 0)
                                {
                                    value15 = Math.Max(0, Name3.Name4().Name5 - value7);
                                }
                            }

                            value17.Name11();
                        }
                    }
                    else if (string.Equals(value2, "…2", StringComparison.Ordinal))
                    {
                        using Name7<long, long> value29 = new(value28: value4);
                        for (int value30 = 0; value30 < value3; value30++)
                        {
                            long value31 = (long)value30 * 131_071L;
                            for (int value32 = 0; value32 < value4; value32++)
                            {
                                long value33 = Name8(value32) ^ value31;
                                ref long value34 = ref value29.Name9(value33, out _);
                                value34 += value32 + 1;
                            }

                            for (int value35 = 0; value35 < value4; value35++)
                            {
                                long value36 = Name8((value35 * 7) & (value4 - 1)) ^ value31;
                                if (value29.Name10(value36, out long value37))
                                {
                                    value14 += value37;
                                }
                            }

                            if (value30 == 0)
                            {
                                value15 = Math.Max(0, Name3.Name4().Name5 - value7);   // <- MUST-FIRE here
                            }

                            value29.Name12();
                        }
                    }
                    else if (string.Equals(value2, "…3", StringComparison.Ordinal))
                    {
                        Dictionary<long, long> value38 = new(capacity: value4);
                        for (int value39 = 0; value39 < value3; value39++)
                        {
                            long value40 = (long)value39 * 131_071L;
                            for (int value41 = 0; value41 < value4; value41++)
                            {
                                long value42 = Name8(value41) ^ value40;
                                ref long value43 = ref CollectionsMarshal.GetValueRefOrAddDefault(value38, value42, out _);
                                value43 += value41 + 1;
                            }

                            for (int value44 = 0; value44 < value4; value44++)
                            {
                                long value45 = Name8((value44 * 7) & (value4 - 1)) ^ value40;
                                if (value38.TryGetValue(value45, out long value46))
                                {
                                    value14 += value46;
                                }
                            }

                            value38.Clear();
                        }
                    }
                    else if (string.Equals(value2, "…4", StringComparison.Ordinal))
                    {
                        for (int value47 = 0; value47 < value3; value47++)
                        {
                            Dictionary<long, long> value48 = new(capacity: value4);
                            long value49 = (long)value47 * 131_071L;
                            for (int value50 = 0; value50 < value4; value50++)
                            {
                                long value51 = Name8(value50) ^ value49;
                                ref long value52 = ref CollectionsMarshal.GetValueRefOrAddDefault(value48, value51, out _);
                                value52 += value50 + 1;
                            }

                            for (int value53 = 0; value53 < value4; value53++)
                            {
                                long value54 = Name8((value53 * 7) & (value4 - 1)) ^ value49;
                                if (value48.TryGetValue(value54, out long value55))
                                {
                                    value14 += value55;
                                }
                            }
                        }
                    }
                    else
                    {
                        throw new ArgumentOutOfRangeException(nameof(value2), value2, "…5");
                    }

                    double value56 = Stopwatch.GetElapsedTime(value13).TotalMilliseconds;
                    double value57 = (value5.TotalProcessorTime - value12).TotalMilliseconds;
                    long value58 = GC.GetTotalMemory(forceFullCollection: false);
                    TimeSpan value59 = GC.GetTotalPauseDuration() - value11;
                    value5.Refresh();

                    return new Name1(
                        value60: value1,
                        value61: value2,
                        value62: GCSettings.IsServerGC,
                        value63: value4,
                        value64: value3,
                        value65: value56,
                        value66: value57,
                        value67: 0,
                        value68: 0,
                        value69: 0,
                        value70: 0,
                        value71: 0,
                        value72: value57,
                        value73: value14,
                        value74: value14,
                        value75: value58,
                        value76: value15,
                        value77: value5.WorkingSet64,
                        value78: GC.CollectionCount(0) - value8,
                        value79: GC.CollectionCount(1) - value9,
                        value80: GC.CollectionCount(2) - value10,
                        value81: value59.TotalMilliseconds,
                        value82: value6,
                        value83: Name2());
                }
            // END_CITED
                    private static long Name8(int value84) { return default!; }
                    private static string Name2() { return default!; }
                    internal unsafe partial record Name1
                    {
                        private readonly string value60;
                        private readonly string value61;
                        private readonly bool value62;
                        private readonly int value63;
                        private readonly int value64;
                        private readonly double value65;
                        private readonly double value66;
                        private readonly double value67;
                        private readonly double value68;
                        private readonly double value69;
                        private readonly double value70;
                        private readonly double value71;
                        private readonly double value72;
                        private readonly long value73;
                        private readonly long value74;
                        private readonly long value75;
                        private readonly long value76;
                        private readonly long value77;
                        private readonly int value78;
                        private readonly int value79;
                        private readonly int value80;
                        private readonly double value81;
                        private readonly string value82;
                        private readonly string value83;
                        public Name1(string value60, string value61, bool value62, int value63, int value64, double value65, double value66, double value67, double value68, double value69, double value70, double value71, double value72, long value73, long value74, long value75, long value76, long value77, int value78, int value79, int value80, double value81, string value82, string value83) { }
                    }
                }
                public unsafe readonly partial record struct Name15
                {
                    public long Name5 { get; init; }
                }
                public enum Name16
                {
                    Name17 = 0,
                    Name18 = 1,
                    Name19 = 0,
                    Name20 = 1,
                }
                public static unsafe partial class Name3
                {
                    public static Name15 Name4() { return default!; }
                }
                public unsafe partial class Name6 : global::System.IDisposable
                {
                    private readonly nuint value16;
                    public Name6(nuint value16 = 0U, Name16 value85 = (Name16)0) { }
                    public void Name11() { }
                    public void Dispose() { }
                }
                public unsafe partial class Name7<TParam1, TParam2> : global::System.IDisposable where TParam1 : unmanaged where TParam2 : unmanaged
                {
                    private readonly int value19;
                    private readonly int value28;
                    public Name7(int value28) { }
                    public Name7(Name6 value86, int value19) { }
                    public bool Name10(TParam1 value87, scoped out TParam2 value88) { value88 = default!; return default!; }
                    public ref TParam2 Name9(TParam1 value89, scoped out bool value90) { value90 = default!; return ref global::System.Runtime.CompilerServices.Unsafe.NullRef<TParam2>(); }
                    public void Name12() { }
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0946 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0946
            {
                public unsafe partial class Name1<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public TParam2 Name2<TParam3, TParam2>(int value9, scoped in TParam3 value10, Name5<TParam1, TParam3, TParam2> value11, global::System.Threading.CancellationToken value12 = default) { return default!; }
                    public void Dispose() { }
                }
                internal static unsafe partial class Name4
                {
                    private unsafe partial class Name6 : global::System.IDisposable
                    {
            // BEGIN_CITED
                    private static bool Name3(
                        scoped in Name1<float> value1)
                    {
                        using CancellationTokenSource value2 = new();
                        bool value3 = false;
                        try
                        {
                            value1.Name2(
                                1,
                                value2,
                                static (value4, value5) =>
                                {
                                    value4[0] = 17f;
                                    value5.Cancel();
                                    return value4[0];
                                },
                                value2.Token);
                        }
                        catch (OperationCanceledException)   // <- MUST-NOT-FIRE here
                        {
                            value3 = true;
                        }

                        float value8 = value1.Name2(
                            1,
                            19f,
                            static (value6, value7) =>
                            {
                                value6[0] = value7;
                                return value6[0];
                            });
                        return value3 && value8 == 19f;
                    }
            // END_CITED
                        public void Dispose() { }
                    }
                }
                public unsafe delegate TParam6 Name5<TParam4, TParam5, TParam6>(scoped global::System.Span<TParam4> value13, TParam5 value14);
            }

            """";

        private const string Source0947 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0947
            {
                internal unsafe partial class Name16 : global::System.IDisposable
                {
            // BEGIN_CITED
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                private void Name15(int value1)
                {
                    try
                    {
                        try { Name1?.Invoke(value1); }
                        catch (Exception value2) { Name2[value1] = ExceptionDispatchInfo.Capture(value2); }   // <- MUST-NOT-FIRE here
                        Name3.Signal();
                        while (true)
                        {
                            Name4[value1].Wait();
                            if (Volatile.Read(ref Name5) != 0) return;

                            try
                            {
                                Action<int, int> value3 = Volatile.Read(ref Name6)
                                    ?? throw new InvalidOperationException("…4");
                                for (int value4 = value1; value4 < Name7; value4 += Name8)
                                    value3(value1, value4);
                            }
                            catch (Exception value5)
                            {
                                Name2[value1] = ExceptionDispatchInfo.Capture(value5);
                            }
                            finally
                            {
                                if (Interlocked.Decrement(ref Name9) == 0) Name10.Set();
                            }
                        }
                    }
                    finally
                    {
                        try { Name11?.Invoke(value1); }
                        catch (Exception value6)
                        {
                            Exception? value7 = Name2[value1]?.SourceException;
                            Name2[value1] = ExceptionDispatchInfo.Capture(value7 is null ? value6 :
                                new AggregateException("…5", value7, value6));
                            Interlocked.Increment(ref Name12);
                        }
                        Interlocked.Decrement(ref Name13);
                        Name14();
                    }
                }
            // END_CITED
                    private readonly int Name7;
                    private readonly int Name8;
                    private readonly global::System.Runtime.ExceptionServices.ExceptionDispatchInfo?[] Name2 = default!;
                    private readonly global::System.Threading.SemaphoreSlim[] Name4 = default!;
                    private readonly global::System.Threading.ManualResetEventSlim Name10 = default!;
                    private readonly global::System.Threading.CountdownEvent Name3 = default!;
                    private readonly global::System.Action<int>? Name11 = default!;
                    private readonly global::System.Action<int>? Name1 = default!;
                    private global::System.Action<int, int>? Name6 = default!;
                    private int Name9;
                    private int Name5;
                    private int Name13;
                    private int Name12;
                    public void Dispose() { }
                    private void Name14() { }
                }
            }

            """";

        private const string Source0948 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0948
            {
                internal unsafe partial class Name16 : global::System.IDisposable
                {
            // BEGIN_CITED
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                private void Name15(int value1)
                {
                    try
                    {
                        try { Name1?.Invoke(value1); }
                        catch (Exception value2) { Name2[value1] = ExceptionDispatchInfo.Capture(value2); }
                        Name3.Signal();
                        while (true)
                        {
                            Name4[value1].Wait();
                            if (Volatile.Read(ref Name5) != 0) return;

                            try
                            {
                                Action<int, int> value3 = Volatile.Read(ref Name6)
                                    ?? throw new InvalidOperationException("…4");
                                for (int value4 = value1; value4 < Name7; value4 += Name8)
                                    value3(value1, value4);
                            }
                            catch (Exception value5)   // <- MUST-NOT-FIRE here
                            {
                                Name2[value1] = ExceptionDispatchInfo.Capture(value5);
                            }
                            finally
                            {
                                if (Interlocked.Decrement(ref Name9) == 0) Name10.Set();
                            }
                        }
                    }
                    finally
                    {
                        try { Name11?.Invoke(value1); }
                        catch (Exception value6)
                        {
                            Exception? value7 = Name2[value1]?.SourceException;
                            Name2[value1] = ExceptionDispatchInfo.Capture(value7 is null ? value6 :
                                new AggregateException("…5", value7, value6));
                            Interlocked.Increment(ref Name12);
                        }
                        Interlocked.Decrement(ref Name13);
                        Name14();
                    }
                }
            // END_CITED
                    private readonly int Name7;
                    private readonly int Name8;
                    private readonly global::System.Runtime.ExceptionServices.ExceptionDispatchInfo?[] Name2 = default!;
                    private readonly global::System.Threading.SemaphoreSlim[] Name4 = default!;
                    private readonly global::System.Threading.ManualResetEventSlim Name10 = default!;
                    private readonly global::System.Threading.CountdownEvent Name3 = default!;
                    private readonly global::System.Action<int>? Name11 = default!;
                    private readonly global::System.Action<int>? Name1 = default!;
                    private global::System.Action<int, int>? Name6 = default!;
                    private int Name9;
                    private int Name5;
                    private int Name13;
                    private int Name12;
                    public void Dispose() { }
                    private void Name14() { }
                }
            }

            """";

        private const string Source0949 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0949
            {
                internal static unsafe partial class Name12
                {
            // BEGIN_CITED
                private static (bool Name1, bool Name2) Name11(
                    int value1,
                    bool value2,
                    int value3,
                    int value4,
                    Name3<int> value5,
                    Name4? value6)
                {
                    int value7 = Math.Max(2_000, Name5(value1, value2) / Name6);
                    int value8 = Math.Max(512, value7 / 4);

                    
                    double value9 = 0;
                    double value10 = 0;
                    int value11 = Math.Max(8, (350_000 / Math.Max(1, value8 * Name6)) + 4);
                    for (int value12 = 0; value12 < value11; value12++)
                    {
                        double value13 = 0;
                        for (int value14 = 0; value14 < Name6; value14++)
                        {
                            for (int value15 = 0; value15 < Name7.Length; value15++)
                            {
                                (double value16, _, _) = Name8(value15, value14, value1, value2, value8, value3, value5, value6);
                                if (value15 == 0)
                                {
                                    value13 += value16;
                                }
                            }
                        }

                        value9 = value10;
                        value10 = value13 / Name6;
                    }

                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();

                    string value17 = Name9();
                    double[] value18 = new double[Name7.Length * value4];
                    double[] value19 = new double[Name7.Length * value4];
                    long value20 = 0;

                    for (int value21 = 0; value21 < value4; value21++)
                    {
                        double[] value22 = new double[Name7.Length];
                        double[] value23 = new double[Name7.Length];
                        for (int value24 = 0; value24 < Name6; value24++)
                        {
                            int value25 = (value21 + value24) % Name7.Length;
                            for (int value26 = 0; value26 < Name7.Length; value26++)
                            {
                                int value27 = (value25 + value26) % Name7.Length;
                                (double value28, double value29, long value30) = Name8(value27, value24, value1, value2, value7, value3, value5, value6);
                                value22[value27] += value28;
                                value23[value27] += value29;
                                if (value27 != 3)
                                {
                                    value20 += Math.Max(0, value30);   // <- MUST-FIRE here
                                }
                            }
                        }

                        for (int value31 = 0; value31 < Name7.Length; value31++)
                        {
                            value18[(value31 * value4) + value21] = value22[value31] / Name6;
                            value19[(value31 * value4) + value21] = value23[value31] / Name6;
                        }
                    }

                    string value32 = Name9();
                    string value33 = value2 ? "…1" : "…2";

                    bool value34 = Name10(value33, value3, value1, "…3", 0, value18, value19, value4, value9, value10, value20, value17, value32);
                    bool value35 = Name10(value33, value3, value1, "…4", 1, value18, value19, value4, value9, value10, value20, value17, value32);
                    bool value36 = Name10(value33, value3, value1, "…5", 2, value18, value19, value4, value9, value10, value20, value17, value32);
                    return (value34 && value35, value36);
                }
            // END_CITED
                    private const int Name6 = 8;
                    private static string Name9() { return default!; }
                    private static readonly string[] Name7 = default!;
                    private static int Name5(int value37, bool value38) { return default!; }
                    private static bool Name10(string value39, int value40, int value41, string value42, int value43, double[] value44, double[] value45, int value46, double value47, double value48, long value49, string value50, string value51) { return default!; }
                    private static (double Name13, double Name14, long Name15) Name8(int value52, int value53, int value54, bool value55, int value56, int value57, Name3<int> value58, Name12.Name4? value59) { return default!; }
                    private unsafe partial class Name4 : global::System.IDisposable
                    {
                        public void Dispose() { }
                    }
                }
                public unsafe partial class Name3<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0950 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0950
            {
                internal static partial class Name20
                {
            // BEGIN_CITED
                private static async Task<Name1> Name19()
                {
                    Name2 value1 = Name3();

                    GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
                    long value2 = GC.GetTotalAllocatedBytes(precise: true);
                    Stopwatch value3 = Stopwatch.StartNew();
                    Name4[] value5 = await Task.WhenAll(
                        value1.Name5.Select(value4 => Name6(value4, CancellationToken.None))).ConfigureAwait(false);
                    value3.Stop();
                    long value6 = GC.GetTotalAllocatedBytes(precise: true) - value2;
                    int value8 = value5.Sum(value7 => value7.Name7);

                    int value9 = Name8 / 2;
                    Name9 value10 = value1.Name5[value9];
                    Name2 value11 = Name10(value1, value9);
                    Name11 value12 = new(value5);
                    GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
                    long value13 = GC.GetTotalAllocatedBytes(precise: true);
                    Stopwatch value14 = Stopwatch.StartNew();
                    List<Name4> value15 = [];
                    List<int> value16 = [];
                    List<int> value17 = [];
                    foreach (Name9 value18 in value11.Name5)
                    {
                        if (value12.Name12(value18, out Name4? value19) && value19 is not null)
                        {
                            value15.Add(value19);
                            value16.Add(value18.Name13);
                            continue;
                        }

                        Name4 value20 = await Name6(value18, CancellationToken.None).ConfigureAwait(false);
                        value12.Name14(value20);
                        value15.Add(value20);
                        value17.Add(value18.Name13);
                    }

                    int value22 = value15.Sum(value21 => value21.Name15.Length);
                    int value24 = value15.Sum(value23 => value23.Name7);
                    value14.Stop();
                    long value25 = GC.GetTotalAllocatedBytes(precise: true) - value13;

                    int value27 = value11.Name5.Count(value26 =>
                        ReferenceEquals(value26.Name16, value1.Name5[value26.Name13].Name16));
                    int value28 = value11.Name5.Count - value27;
                    if (value16.Count != value27
                        || value17.Count != value28
                        || value24 != value8
                        || !value16.SequenceEqual(value11.Name5
                            .Where(value29 => ReferenceEquals(value29.Name16, value1.Name5[value29.Name13].Name16))
                            .Select(value30 => value30.Name13))
                        || !value17.SequenceEqual(value11.Name5
                            .Where(value31 => !ReferenceEquals(value31.Name16, value1.Name5[value31.Name13].Name16))
                            .Select(value32 => value32.Name13)))
                    {
                        throw new InvalidOperationException("…1");
                    }

                    using CancellationTokenSource value33 = new();
                    await value33.CancelAsync().ConfigureAwait(false);
                    Stopwatch value34 = Stopwatch.StartNew();
                    bool value35;
                    try
                    {
                        _ = await Name17(value10.Name16, value33.Token).ConfigureAwait(false);
                        value35 = false;
                    }
                    catch (OperationCanceledException)   // <- MUST-NOT-FIRE here
                    {
                        value35 = true;
                    }

                    value34.Stop();
                    return new Name1(
                        value3.Elapsed.TotalMilliseconds,
                        value6,
                        value5.Sum(value36 => value36.Name15.Length),
                        value14.Elapsed.TotalMilliseconds,
                        value25,
                        value22,
                        value34.Elapsed.TotalMilliseconds,
                        value35,
                        value1.Name5.Count,
                        value9,
                        value8,
                        value5.Sum(value37 => value37.Name7),
                        value17.Sum(value38 => value15.First(value39 => value39.Name18 == value38).Name7),
                        value16.Count,
                        value17.Count,
                        string.Join("…2", value16),
                        string.Join("…3", value17),
                        value24);
                }
            // END_CITED
                    private const int Name8 = 8;
                    private static global::System.Threading.Tasks.Task<Name20.Name4> Name6(Name20.Name9 value40, global::System.Threading.CancellationToken value41) { return default!; }
                    private static global::System.Threading.Tasks.Task<global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.Diagnostic>> Name17(global::Microsoft.CodeAnalysis.CSharp.CSharpCompilation value42, global::System.Threading.CancellationToken value43, params global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer[] value44) { return default!; }
                    private static Name20.Name2 Name3() { return default!; }
                    private static Name20.Name2 Name10(Name20.Name2 value45, int value46) { return default!; }
                    private unsafe partial record Name1
                    {
                        public Name1(double value47, long value48, int value49, double value50, long value51, int value52, double value53, bool value54, int value55, int value56, int value57, int value58, int value59, int value60, int value61, string value62, string value63, int value64) { }
                    }
                    private unsafe partial class Name11
                    {
                        internal Name11(global::System.Collections.Generic.IEnumerable<Name20.Name4> value65) { }
                        internal void Name14(Name20.Name4 value66) { }
                        internal bool Name12(Name20.Name9 value67, scoped out Name20.Name4? value68) { value68 = default!; return default!; }
                    }
                    private unsafe partial class Name2
                    {
                        internal global::System.Collections.Generic.IReadOnlyList<Name20.Name9> Name5 { get; }
                    }
                    private unsafe partial record Name4
                    {
                        public int Name18 { get; init; }
                        public global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.Diagnostic> Name15 { get; init; }
                        public int Name7 { get; init; }
                    }
                    private unsafe partial record Name9
                    {
                        public int Name13 { get; init; }
                        public global::Microsoft.CodeAnalysis.CSharp.CSharpCompilation Name16 { get; init; }
                    }
                }
            }

            """";

        private const string Source0951 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0951
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static double Name1(ReadOnlySpan<double> value1, double value2)
                {
                    int value3 = Math.Clamp((int)Math.Ceiling(value2 * value1.Length) - 1, 0, value1.Length - 1);   // <- MUST-NOT-FIRE here
                    return value1[value3];
                }
            // END_CITED
                }
            }

            """";

        private const string Source0952 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0952
            {
                internal unsafe partial class Name1
                {
            // BEGIN_CITED
                    internal static int Name5(string value1, string value2, int value3, int value4, int value5, Func<Name1, int, long> value6, Action<Name1> value7)
                {
                    Name1 value8 = new();
                    long value9 = 0;
                    Thread[] value10 = new Thread[value3 + value4];
                    for (int value11 = 0; value11 < value10.Length; value11++)
                    {
                        int value12 = value11;
                        value10[value11] = new Thread(() =>
                        {
                            try
                            {
                                Interlocked.Add(ref value9, value6(value8, value12));
                            }
                            catch (Exception value13)   // <- MUST-NOT-FIRE here
                            {
                                value8.Name2($"{value1}…1{value2}…2{value12}…3{value13}");
                            }
                        })
                        { IsBackground = true };
                        value10[value11].Start();
                    }

                    Stopwatch value14 = Stopwatch.StartNew();
                    Thread.Sleep(TimeSpan.FromSeconds(value5));
                    Volatile.Write(ref value8.Name3, true);
                    TimeSpan value15 = value14.Elapsed + TimeSpan.FromSeconds(30);
                    bool value16 = false;
                    foreach (Thread value17 in value10)
                    {
                        if (!value17.Join(TimeSpan.FromTicks(Math.Max(0, (value15 - value14.Elapsed).Ticks))))
                        {
                            value16 = true;
                            value8.Name2($"{value1}…4{value2}…5");
                        }
                    }

                    if (!value16)
                    {
                        try
                        {
                            value7(value8);
                        }
                        catch (Exception value18)
                        {
                            value8.Name2($"{value1}…6{value2}…7{value18}");
                        }
                    }

                    Console.WriteLine(FormattableString.Invariant($"{value1}…8{value2}…9{value3}…10{value5}…11{value9 / (double)value5:F0}…12{value8.Name4}"));
                    return value8.Name4 == 0 ? 0 : 1;
                }
            // END_CITED
                    private int Name4;
                    private bool Name3;
                    internal void Name2(string value19) { }
                    public Name1() { }
                }
            }

            """";

        private const string Source0953 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0953
            {
                internal unsafe partial class Name1
                {
            // BEGIN_CITED
                    internal static int Name5(string value1, string value2, int value3, int value4, int value5, Func<Name1, int, long> value6, Action<Name1> value7)
                {
                    Name1 value8 = new();
                    long value9 = 0;
                    Thread[] value10 = new Thread[value3 + value4];
                    for (int value11 = 0; value11 < value10.Length; value11++)
                    {
                        int value12 = value11;
                        value10[value11] = new Thread(() =>
                        {
                            try
                            {
                                Interlocked.Add(ref value9, value6(value8, value12));
                            }
                            catch (Exception value13)
                            {
                                value8.Name2($"{value1}…1{value2}…2{value12}…3{value13}");
                            }
                        })
                        { IsBackground = true };
                        value10[value11].Start();
                    }

                    Stopwatch value14 = Stopwatch.StartNew();
                    Thread.Sleep(TimeSpan.FromSeconds(value5));
                    Volatile.Write(ref value8.Name3, true);
                    TimeSpan value15 = value14.Elapsed + TimeSpan.FromSeconds(30);
                    bool value16 = false;
                    foreach (Thread value17 in value10)
                    {
                        if (!value17.Join(TimeSpan.FromTicks(Math.Max(0, (value15 - value14.Elapsed).Ticks))))   // <- MUST-FIRE here
                        {
                            value16 = true;
                            value8.Name2($"{value1}…4{value2}…5");
                        }
                    }

                    if (!value16)
                    {
                        try
                        {
                            value7(value8);
                        }
                        catch (Exception value18)
                        {
                            value8.Name2($"{value1}…6{value2}…7{value18}");
                        }
                    }

                    Console.WriteLine(FormattableString.Invariant($"{value1}…8{value2}…9{value3}…10{value5}…11{value9 / (double)value5:F0}…12{value8.Name4}"));
                    return value8.Name4 == 0 ? 0 : 1;
                }
            // END_CITED
                    private int Name4;
                    private bool Name3;
                    internal void Name2(string value19) { }
                    public Name1() { }
                }
            }

            """";

        private const string Source0954 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0954
            {
                internal unsafe partial class Name1
                {
            // BEGIN_CITED
                    internal static int Name5(string value1, string value2, int value3, int value4, int value5, Func<Name1, int, long> value6, Action<Name1> value7)
                {
                    Name1 value8 = new();
                    long value9 = 0;
                    Thread[] value10 = new Thread[value3 + value4];
                    for (int value11 = 0; value11 < value10.Length; value11++)
                    {
                        int value12 = value11;
                        value10[value11] = new Thread(() =>
                        {
                            try
                            {
                                Interlocked.Add(ref value9, value6(value8, value12));
                            }
                            catch (Exception value13)
                            {
                                value8.Name2($"{value1}…1{value2}…2{value12}…3{value13}");
                            }
                        })
                        { IsBackground = true };
                        value10[value11].Start();
                    }

                    Stopwatch value14 = Stopwatch.StartNew();
                    Thread.Sleep(TimeSpan.FromSeconds(value5));
                    Volatile.Write(ref value8.Name3, true);
                    TimeSpan value15 = value14.Elapsed + TimeSpan.FromSeconds(30);
                    bool value16 = false;
                    foreach (Thread value17 in value10)
                    {
                        if (!value17.Join(TimeSpan.FromTicks(Math.Max(0, (value15 - value14.Elapsed).Ticks))))
                        {
                            value16 = true;
                            value8.Name2($"{value1}…4{value2}…5");
                        }
                    }

                    if (!value16)
                    {
                        try
                        {
                            value7(value8);
                        }
                        catch (Exception value18)   // <- MUST-NOT-FIRE here
                        {
                            value8.Name2($"{value1}…6{value2}…7{value18}");
                        }
                    }

                    Console.WriteLine(FormattableString.Invariant($"{value1}…8{value2}…9{value3}…10{value5}…11{value9 / (double)value5:F0}…12{value8.Name4}"));
                    return value8.Name4 == 0 ? 0 : 1;
                }
            // END_CITED
                    private int Name4;
                    private bool Name3;
                    internal void Name2(string value19) { }
                    public Name1() { }
                }
            }

            """";

        private const string Source0955 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0955
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(string value58, int value59, Name23 value60, Name55 value61, long value62, long value63, long value64, double value65, double? value66, double value67, double value68, double value69, int value70, long value71, Name65 value72, int value73, bool value74, int? value75, string? value76, string? value77, Name19? value78, long? value79, int? value80, double? value81, global::System.Collections.Generic.IReadOnlyList<Name78> value82, global::System.Collections.Generic.IReadOnlyList<Name25> value83, Name14 value84, Name14 value85, bool value86, long? value87, double? value88, double? value89, Name97 value90, double? value91 = default, long? value92 = default, long? value93 = default, Name16 value94 = default, Name16 value95 = default, int value96 = 0, bool value97 = false) { }
                }
                public unsafe readonly partial record struct Name10
                {
                    private readonly long value9;
                    public Name10(string value98, Name4 value99, Name2? value100 = default, long value9 = 0L) { }
                }
                public static unsafe partial class Name12
                {
                    public static readonly global::System.Text.Json.JsonSerializerOptions Name13 = default!;
                }
                public unsafe readonly partial record struct Name14
                {
                    public long? Name31 { get; init; }
                }
                public unsafe readonly partial record struct Name16
                {
                }
                public unsafe readonly partial record struct Name19
                {
                    public Name23 Name45 { get; init; }
                    public long Name81 { get; init; }
                    public int Name61 { get; init; }
                    public long Name63 { get; init; }
                    public Name65 Name66 { get; init; }
                    public int Name69 { get; init; }
                    public bool Name82 { get; init; }
                    public Name96 Name75 { get; init; }
                    public string? Name46 { get; init; }
                    public string? Name47 { get; init; }
                }
                public unsafe readonly partial record struct Name2
                {
                    public int Name9 { get; init; }
                    public long Name79 { get; init; }
                    public long Name80 { get; init; }
                    public double Name26 { get; init; }
                    public long Name7 { get; init; }
                    public Name95? Name5 { get; init; }
                }
                public unsafe readonly partial record struct Name20
                {
                    public Name40 Name39 { get; init; }
                    public int Name62 { get; init; }
                    public long Name64 { get; init; }
                    public Name65 Name67 { get; init; }
                    public int Name70 { get; init; }
                }
                public enum Name23
                {
                    Name56 = 0,
                    Name27 = 1,
                    Name32 = 2,
                    Name98 = 3,
                    Name33 = 4,
                    Name24 = 5,
                }
                public unsafe readonly partial record struct Name25
                {
                }
                public unsafe readonly partial record struct Name29
                {
                    public string Name34 { get; init; }
                    public Name36 Name35 { get; init; }
                    public Name20? Name38 { get; init; }
                    public Name19? Name44 { get; init; }
                    public string? Name49 { get; init; }
                    public string? Name50 { get; init; }
                }
                public enum Name36
                {
                    Name99 = 0,
                    Name37 = 1,
                    Name43 = 2,
                    Name48 = 3,
                    Name100 = 4,
                }
                public enum Name4
                {
                    Name101 = 0,
                    Name102 = 1,
                    Name103 = 2,
                    Name104 = 3,
                    Name11 = 4,
                    Name105 = 5,
                }
                public enum Name40
                {
                    Name41 = 0,
                    Name106 = 1,
                    Name42 = 2,
                }
                public unsafe readonly partial record struct Name53
                {
                    public long? Name83 { get; init; }
                    public double? Name84 { get; init; }
                    public double? Name85 { get; init; }
                    public int Name90 { get; init; }
                    public bool Name91 { get; init; }
                    public double? Name87 { get; init; }
                    public long? Name88 { get; init; }
                    public long? Name89 { get; init; }
                    public static Name53 Name54(Name14 value101, Name14 value102, global::System.Collections.Generic.IReadOnlyList<Name25> value103, double? value104) { return default!; }
                }
                public enum Name55
                {
                    Name57 = 0,
                    Name60 = 1,
                    Name59 = 2,
                    Name107 = 3,
                    Name58 = 4,
                }
                public enum Name65
                {
                    Name68 = 0,
                    Name108 = 1,
                    Name109 = 2,
                    Name110 = 3,
                    Name111 = 4,
                    Name112 = 5,
                    Name113 = 6,
                }
                public static unsafe partial class Name71
                {
                    public static long? Name72(long? value105, long? value106) { return default!; }
                }
                public unsafe readonly partial record struct Name78
                {
                    public Name78(Name20 value107, double value108) { }
                }
                internal static partial class Name94
                {
                    private const int Name28 = 60;
                    private partial class Name114 : global::System.IAsyncDisposable
                    {
            // BEGIN_CITED
                    private async Task<Name1> Name92(
                        Name2 value1,
                        Name3 value2,
                        Name4 value3,
                        bool value4,
                        bool value5)
                    {
                        value5 =
                            value5
                            || value1.Name5 is not null;
                        long value6 = checked(++Name6);
                        value1 = value1 with
                        {
                            Name7 = value6
                        };
                        string value7 =
                            $"{Name8}…1{value1.Name9}…2{value6}…3{Guid.NewGuid():N}";
                        Name10 value8 = new(
                            value7,
                            value3,
                            value1,
                            value6);
                        string value10 = JsonSerializer.Serialize(
                            new Name10(
                                value7,
                                Name4.Name11,
                                value9: value6),
                            Name12.Name13);
                        Name14 value11 = value5
                            ? await Name15().ConfigureAwait(false)
                            : default;
                        Name16 value12 =
                            value1.Name5 is not null
                                ? await Name17(
                                    value11).ConfigureAwait(false)
                                : default;
                        long value13 = Stopwatch.GetTimestamp();
                        await Name18!.StandardInput.WriteLineAsync(
                            JsonSerializer.Serialize(value8, Name12.Name13)).ConfigureAwait(false);
                        await Name18.StandardInput.FlushAsync().ConfigureAwait(false);

                        long? value14 = null;
                        long? value15 = null;
                        long value16 = 0;
                        Name19? value17 = null;
                        Name20? value18 = null;
                        List<(Name20 Name21, long Name22)> value19 = [];
                        Name23 value20 = Name23.Name24;
                        string? value21 = null;
                        string? value22 = null;
                        Name14? value23 = null;
                        IReadOnlyList<Name25>? value24 = null;
                        long? value25 = null;
                        while (true)
                        {
                            TimeSpan value26;
                            if (value15.HasValue)
                            {
                                value26 = TimeSpan.FromSeconds(5);
                            }
                            else if (value14.HasValue && value4)
                            {
                                TimeSpan value27 = Stopwatch.GetElapsedTime(value14.Value);
                                value26 = TimeSpan.FromMilliseconds(value1.Name26) - value27;
                                if (value26 <= TimeSpan.Zero)
                                {
                                    value20 = Name23.Name27;
                                    value21 = typeof(TimeoutException).FullName;
                                    value22 = "…4";
                                    break;
                                }
                            }
                            else
                            {
                                value26 = TimeSpan.FromSeconds(
                                    Name28);
                            }

                            Name29 value28;
                            try
                            {
                                value28 = await Name30(value26).ConfigureAwait(false);
                            }
                            catch (TimeoutException)   // <- MUST-FIRE here
                            {
                                value20 = value15.HasValue
                                    ? Name23.Name24
                                    : value14.HasValue && value4
                                        ? Name23.Name27
                                        : Name23.Name24;
                                value21 = typeof(TimeoutException).FullName;
                                value22 = value15.HasValue
                                    ? "…5"
                                    : value14.HasValue && value4
                                        ? "…6"
                                        : value14.HasValue
                                            ? "…7"
                                        : "…8";
                                break;
                            }
                            catch (EndOfStreamException value29)
                            {
                                Name14 value30 = await Name15().ConfigureAwait(false);
                                value23 = value30;
                                value20 = value30.Name31 > 0
                                    ? Name23.Name32
                                    : Name23.Name33;
                                value21 = value29.GetType().FullName;
                                value22 = value29.Message;
                                break;
                            }

                            if (!string.Equals(value28.Name34, value7, StringComparison.Ordinal))
                            {
                                continue;
                            }

                            if (value28.Name35 == Name36.Name37
                                && value28.Name38 is { } value31)
                            {
                                long value32 = Stopwatch.GetTimestamp();
                                value18 = value31;
                                if (value31.Name39 == Name40.Name41)
                                {
                                    value14 = value32;
                                    await Name18!.StandardInput.WriteLineAsync(
                                        value10).ConfigureAwait(false);
                                    await Name18.StandardInput.FlushAsync().ConfigureAwait(false);
                                }
                                else if (value14.HasValue)
                                {
                                    value19.Add((value31, value32));
                                    if (value31.Name39 == Name40.Name42)
                                    {
                                        value15 = value32;
                                    }
                                }

                                continue;
                            }

                            if (value28.Name35 == Name36.Name43
                                && value28.Name44 is { } value33)
                            {
                                value16 = Stopwatch.GetTimestamp();
                                value17 = value33;
                                value20 = value33.Name45;
                                value21 = value33.Name46;
                                value22 = value33.Name47;
                                break;
                            }

                            if (value28.Name35 == Name36.Name48)
                            {
                                value16 = Stopwatch.GetTimestamp();
                                value20 = Name23.Name24;
                                value21 = value28.Name49;
                                value22 = value28.Name50;
                                break;
                            }
                        }

                        if (value20 == Name23.Name27)
                        {
                            value15 = null;
                            value25 = Stopwatch.GetTimestamp();
                            if (value5)
                            {
                                value23 ??= await Name15().ConfigureAwait(false);
                                value24 = Name51(
                                    value14 ?? value13,
                                    value25.Value);
                            }
                            await Name52().ConfigureAwait(false);
                        }
                        else if (value20 == Name23.Name24
                            && value15.HasValue
                            && value17 is null)
                        {
                            value25 = value15.Value;
                            if (value5)
                            {
                                value23 ??= await Name15().ConfigureAwait(false);
                                value24 = Name51(
                                    value14 ?? value13,
                                    value25.Value);
                            }
                            await Name52().ConfigureAwait(false);
                        }

                        long value34 = value15
                            ?? value25
                            ?? Stopwatch.GetTimestamp();
                        double? value35 = value14.HasValue && value15.HasValue
                            ? Stopwatch.GetElapsedTime(value14.Value, value15.Value).TotalMilliseconds
                            : null;
                        if (value35 > value1.Name26 && value4)
                        {
                            value20 = Name23.Name27;
                            value21 = typeof(TimeoutException).FullName;
                            value22 = "…9";
                        }

                        Name14 value36 = value5
                            ? value23 ?? await Name15().ConfigureAwait(false)
                            : default;
                        Name16 value37 =
                            value1.Name5 is not null
                                ? await Name17(
                                    value36).ConfigureAwait(false)
                                : default;
                        IReadOnlyList<Name25> value38 = value5
                            ? value24
                                ?? Name51(
                                    value14 ?? value13,
                                    value34)
                            : [];
                        Name53 value39 = Name53.Name54(
                            value11, value36, value38, value35);
                        Name55 value40 = value20 == Name23.Name56
                            ? Name55.Name57
                            : value20 == Name23.Name24
                                ? Name55.Name58
                                : string.Equals(Name8, "…10", StringComparison.Ordinal) ? Name55.Name59
                                    : Name55.Name60;
                        int value41 = value17?.Name61
                            ?? value18?.Name62
                            ?? 0;
                        long value42 = value17?.Name63
                            ?? value18?.Name64
                            ?? 0;
                        Name65 value43 = value17?.Name66
                            ?? value18?.Name67
                            ?? Name65.Name68;
                        int value44 = value17?.Name69
                            ?? value18?.Name70
                            ?? -1;
                        long? value46 = value17 is { } value45
                            ? Name71.Name72(Name73.Name74, value45.Name75.Name74) : null;
                        int? value48 = value17 is { } value47
                            ? (int?)Name71.Name72(Name73.Name76, value47.Name75.Name76) : null;
                        double? value50 = value17 is { } value49
                            && value49.Name75.Name77 >= Name73.Name77
                            ? value49.Name75.Name77 - Name73.Name77 : null;
                        IReadOnlyList<Name78> value52 = value14.HasValue
                            ? value19.Select(value51 => new Name78(
                                value51.Name21,
                                Stopwatch.GetElapsedTime(value14.Value, value51.Name22).TotalMilliseconds))
                                .ToArray()
                            : [];
                        return new Name1(
                            Name8,
                            value1.Name9,
                            value20,
                            value40,
                            value1.Name79,
                            value1.Name80,
                            value17?.Name81 ?? value42,
                            value1.Name26,
                            value35,
                            value14.HasValue
                                ? Stopwatch.GetElapsedTime(value14.Value, value34).TotalMilliseconds
                                : Stopwatch.GetElapsedTime(value13, value34).TotalMilliseconds,
                            value14.HasValue
                                ? Stopwatch.GetElapsedTime(value13, value14.Value).TotalMilliseconds
                                : Stopwatch.GetElapsedTime(value13, value34).TotalMilliseconds,
                            value15.HasValue && value16 != 0
                                ? Stopwatch.GetElapsedTime(value15.Value, value16).TotalMilliseconds
                                : 0,
                            value41,
                            value42,
                            value43,
                            value44,
                            value17?.Name82 == true
                                && value20 == Name23.Name56,
                            Name18 is { HasExited: true } ? Name18.ExitCode : null,
                            value21,
                            value22,
                            value17,
                            value46,
                            value48,
                            value50,
                            value52,
                            value38,
                            value11,
                            value36,
                            false,
                            value39.Name83,
                            value39.Name84,
                            value39.Name85,
                            Name86,
                            value39.Name87,
                            value39.Name88,
                            value39.Name89,
                            value12,
                            value37,
                            value39.Name90,
                            value39.Name91);
                    }
            // END_CITED
                        private readonly string Name8 = default!;
                        private global::System.Diagnostics.Process? Name18 = default!;
                        private global::System.Threading.Tasks.Task<string>? Name93 = default!;
                        private long Name6;
                        internal Name96 Name73 { get; set; }
                        internal Name97 Name86 { get; set; }
                                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                    private async Task<Name29> Name30(TimeSpan value53)
                    {
                        using CancellationTokenSource value54 = new(value53);
                        string? value55;
                        try
                        {
                            value55 = await Name18!.StandardOutput.ReadLineAsync(value54.Token).ConfigureAwait(false);
                        }
                        catch (OperationCanceledException value56)
                        {
                            throw new TimeoutException(
                                $"{Name8}…4{value53}…5",
                                value56);
                        }

                        if (value55 is null)
                        {
                            string value57 = Name93 is null ? string.Empty : await Name93.ConfigureAwait(false);
                            throw new EndOfStreamException(
                                $"{Name8}…6{value57}");
                        }

                        return JsonSerializer.Deserialize<Name29>(value55, Name12.Name13);
                    }
                        private Name25[] Name51(long value109, long value110) { return default!; }
                        private global::System.Threading.Tasks.Task<Name14> Name15() { return default!; }
                        private global::System.Threading.Tasks.Task<Name16> Name17(Name14 value111) { return default!; }
                        private global::System.Threading.Tasks.Task Name52() { return default!; }
                        public global::System.Threading.Tasks.ValueTask DisposeAsync() { return default!; }
                    }
                    private unsafe partial record Name3
                    {
                    }
                }
                public unsafe readonly partial record struct Name95
                {
                }
                public unsafe readonly partial record struct Name96
                {
                    public long Name74 { get; init; }
                    public int Name76 { get; init; }
                    public double Name77 { get; init; }
                }
                public unsafe readonly partial record struct Name97
                {
                }
            }

            """";

        private const string Source0956 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0956
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(string value58, int value59, Name23 value60, Name55 value61, long value62, long value63, long value64, double value65, double? value66, double value67, double value68, double value69, int value70, long value71, Name65 value72, int value73, bool value74, int? value75, string? value76, string? value77, Name19? value78, long? value79, int? value80, double? value81, global::System.Collections.Generic.IReadOnlyList<Name78> value82, global::System.Collections.Generic.IReadOnlyList<Name25> value83, Name14 value84, Name14 value85, bool value86, long? value87, double? value88, double? value89, Name97 value90, double? value91 = default, long? value92 = default, long? value93 = default, Name16 value94 = default, Name16 value95 = default, int value96 = 0, bool value97 = false) { }
                }
                public unsafe readonly partial record struct Name10
                {
                    private readonly long value9;
                    public Name10(string value98, Name4 value99, Name2? value100 = default, long value9 = 0L) { }
                }
                public static unsafe partial class Name12
                {
                    public static readonly global::System.Text.Json.JsonSerializerOptions Name13 = default!;
                }
                public unsafe readonly partial record struct Name14
                {
                    public long? Name31 { get; init; }
                }
                public unsafe readonly partial record struct Name16
                {
                }
                public unsafe readonly partial record struct Name19
                {
                    public Name23 Name45 { get; init; }
                    public long Name81 { get; init; }
                    public int Name61 { get; init; }
                    public long Name63 { get; init; }
                    public Name65 Name66 { get; init; }
                    public int Name69 { get; init; }
                    public bool Name82 { get; init; }
                    public Name96 Name75 { get; init; }
                    public string? Name46 { get; init; }
                    public string? Name47 { get; init; }
                }
                public unsafe readonly partial record struct Name2
                {
                    public int Name9 { get; init; }
                    public long Name79 { get; init; }
                    public long Name80 { get; init; }
                    public double Name26 { get; init; }
                    public long Name7 { get; init; }
                    public Name95? Name5 { get; init; }
                }
                public unsafe readonly partial record struct Name20
                {
                    public Name40 Name39 { get; init; }
                    public int Name62 { get; init; }
                    public long Name64 { get; init; }
                    public Name65 Name67 { get; init; }
                    public int Name70 { get; init; }
                }
                public enum Name23
                {
                    Name56 = 0,
                    Name27 = 1,
                    Name32 = 2,
                    Name98 = 3,
                    Name33 = 4,
                    Name24 = 5,
                }
                public unsafe readonly partial record struct Name25
                {
                }
                public unsafe readonly partial record struct Name29
                {
                    public string Name34 { get; init; }
                    public Name36 Name35 { get; init; }
                    public Name20? Name38 { get; init; }
                    public Name19? Name44 { get; init; }
                    public string? Name49 { get; init; }
                    public string? Name50 { get; init; }
                }
                public enum Name36
                {
                    Name99 = 0,
                    Name37 = 1,
                    Name43 = 2,
                    Name48 = 3,
                    Name100 = 4,
                }
                public enum Name4
                {
                    Name101 = 0,
                    Name102 = 1,
                    Name103 = 2,
                    Name104 = 3,
                    Name11 = 4,
                    Name105 = 5,
                }
                public enum Name40
                {
                    Name41 = 0,
                    Name106 = 1,
                    Name42 = 2,
                }
                public unsafe readonly partial record struct Name53
                {
                    public long? Name83 { get; init; }
                    public double? Name84 { get; init; }
                    public double? Name85 { get; init; }
                    public int Name90 { get; init; }
                    public bool Name91 { get; init; }
                    public double? Name87 { get; init; }
                    public long? Name88 { get; init; }
                    public long? Name89 { get; init; }
                    public static Name53 Name54(Name14 value101, Name14 value102, global::System.Collections.Generic.IReadOnlyList<Name25> value103, double? value104) { return default!; }
                }
                public enum Name55
                {
                    Name57 = 0,
                    Name60 = 1,
                    Name59 = 2,
                    Name107 = 3,
                    Name58 = 4,
                }
                public enum Name65
                {
                    Name68 = 0,
                    Name108 = 1,
                    Name109 = 2,
                    Name110 = 3,
                    Name111 = 4,
                    Name112 = 5,
                    Name113 = 6,
                }
                public static unsafe partial class Name71
                {
                    public static long? Name72(long? value105, long? value106) { return default!; }
                }
                public unsafe readonly partial record struct Name78
                {
                    public Name78(Name20 value107, double value108) { }
                }
                internal static partial class Name94
                {
                    private const int Name28 = 60;
                    private partial class Name114 : global::System.IAsyncDisposable
                    {
            // BEGIN_CITED
                    private async Task<Name1> Name92(
                        Name2 value1,
                        Name3 value2,
                        Name4 value3,
                        bool value4,
                        bool value5)
                    {
                        value5 =
                            value5
                            || value1.Name5 is not null;
                        long value6 = checked(++Name6);
                        value1 = value1 with
                        {
                            Name7 = value6
                        };
                        string value7 =
                            $"{Name8}…1{value1.Name9}…2{value6}…3{Guid.NewGuid():N}";
                        Name10 value8 = new(
                            value7,
                            value3,
                            value1,
                            value6);
                        string value10 = JsonSerializer.Serialize(
                            new Name10(
                                value7,
                                Name4.Name11,
                                value9: value6),
                            Name12.Name13);
                        Name14 value11 = value5
                            ? await Name15().ConfigureAwait(false)
                            : default;
                        Name16 value12 =
                            value1.Name5 is not null
                                ? await Name17(
                                    value11).ConfigureAwait(false)
                                : default;
                        long value13 = Stopwatch.GetTimestamp();
                        await Name18!.StandardInput.WriteLineAsync(
                            JsonSerializer.Serialize(value8, Name12.Name13)).ConfigureAwait(false);
                        await Name18.StandardInput.FlushAsync().ConfigureAwait(false);

                        long? value14 = null;
                        long? value15 = null;
                        long value16 = 0;
                        Name19? value17 = null;
                        Name20? value18 = null;
                        List<(Name20 Name21, long Name22)> value19 = [];
                        Name23 value20 = Name23.Name24;
                        string? value21 = null;
                        string? value22 = null;
                        Name14? value23 = null;
                        IReadOnlyList<Name25>? value24 = null;
                        long? value25 = null;
                        while (true)
                        {
                            TimeSpan value26;
                            if (value15.HasValue)
                            {
                                value26 = TimeSpan.FromSeconds(5);
                            }
                            else if (value14.HasValue && value4)
                            {
                                TimeSpan value27 = Stopwatch.GetElapsedTime(value14.Value);
                                value26 = TimeSpan.FromMilliseconds(value1.Name26) - value27;
                                if (value26 <= TimeSpan.Zero)
                                {
                                    value20 = Name23.Name27;
                                    value21 = typeof(TimeoutException).FullName;
                                    value22 = "…4";
                                    break;
                                }
                            }
                            else
                            {
                                value26 = TimeSpan.FromSeconds(
                                    Name28);
                            }

                            Name29 value28;
                            try
                            {
                                value28 = await Name30(value26).ConfigureAwait(false);
                            }
                            catch (TimeoutException)
                            {
                                value20 = value15.HasValue
                                    ? Name23.Name24
                                    : value14.HasValue && value4
                                        ? Name23.Name27
                                        : Name23.Name24;
                                value21 = typeof(TimeoutException).FullName;
                                value22 = value15.HasValue
                                    ? "…5"
                                    : value14.HasValue && value4
                                        ? "…6"
                                        : value14.HasValue
                                            ? "…7"
                                        : "…8";
                                break;
                            }
                            catch (EndOfStreamException value29)   // <- MUST-FIRE here
                            {
                                Name14 value30 = await Name15().ConfigureAwait(false);
                                value23 = value30;
                                value20 = value30.Name31 > 0
                                    ? Name23.Name32
                                    : Name23.Name33;
                                value21 = value29.GetType().FullName;
                                value22 = value29.Message;
                                break;
                            }

                            if (!string.Equals(value28.Name34, value7, StringComparison.Ordinal))
                            {
                                continue;
                            }

                            if (value28.Name35 == Name36.Name37
                                && value28.Name38 is { } value31)
                            {
                                long value32 = Stopwatch.GetTimestamp();
                                value18 = value31;
                                if (value31.Name39 == Name40.Name41)
                                {
                                    value14 = value32;
                                    await Name18!.StandardInput.WriteLineAsync(
                                        value10).ConfigureAwait(false);
                                    await Name18.StandardInput.FlushAsync().ConfigureAwait(false);
                                }
                                else if (value14.HasValue)
                                {
                                    value19.Add((value31, value32));
                                    if (value31.Name39 == Name40.Name42)
                                    {
                                        value15 = value32;
                                    }
                                }

                                continue;
                            }

                            if (value28.Name35 == Name36.Name43
                                && value28.Name44 is { } value33)
                            {
                                value16 = Stopwatch.GetTimestamp();
                                value17 = value33;
                                value20 = value33.Name45;
                                value21 = value33.Name46;
                                value22 = value33.Name47;
                                break;
                            }

                            if (value28.Name35 == Name36.Name48)
                            {
                                value16 = Stopwatch.GetTimestamp();
                                value20 = Name23.Name24;
                                value21 = value28.Name49;
                                value22 = value28.Name50;
                                break;
                            }
                        }

                        if (value20 == Name23.Name27)
                        {
                            value15 = null;
                            value25 = Stopwatch.GetTimestamp();
                            if (value5)
                            {
                                value23 ??= await Name15().ConfigureAwait(false);
                                value24 = Name51(
                                    value14 ?? value13,
                                    value25.Value);
                            }
                            await Name52().ConfigureAwait(false);
                        }
                        else if (value20 == Name23.Name24
                            && value15.HasValue
                            && value17 is null)
                        {
                            value25 = value15.Value;
                            if (value5)
                            {
                                value23 ??= await Name15().ConfigureAwait(false);
                                value24 = Name51(
                                    value14 ?? value13,
                                    value25.Value);
                            }
                            await Name52().ConfigureAwait(false);
                        }

                        long value34 = value15
                            ?? value25
                            ?? Stopwatch.GetTimestamp();
                        double? value35 = value14.HasValue && value15.HasValue
                            ? Stopwatch.GetElapsedTime(value14.Value, value15.Value).TotalMilliseconds
                            : null;
                        if (value35 > value1.Name26 && value4)
                        {
                            value20 = Name23.Name27;
                            value21 = typeof(TimeoutException).FullName;
                            value22 = "…9";
                        }

                        Name14 value36 = value5
                            ? value23 ?? await Name15().ConfigureAwait(false)
                            : default;
                        Name16 value37 =
                            value1.Name5 is not null
                                ? await Name17(
                                    value36).ConfigureAwait(false)
                                : default;
                        IReadOnlyList<Name25> value38 = value5
                            ? value24
                                ?? Name51(
                                    value14 ?? value13,
                                    value34)
                            : [];
                        Name53 value39 = Name53.Name54(
                            value11, value36, value38, value35);
                        Name55 value40 = value20 == Name23.Name56
                            ? Name55.Name57
                            : value20 == Name23.Name24
                                ? Name55.Name58
                                : string.Equals(Name8, "…10", StringComparison.Ordinal) ? Name55.Name59
                                    : Name55.Name60;
                        int value41 = value17?.Name61
                            ?? value18?.Name62
                            ?? 0;
                        long value42 = value17?.Name63
                            ?? value18?.Name64
                            ?? 0;
                        Name65 value43 = value17?.Name66
                            ?? value18?.Name67
                            ?? Name65.Name68;
                        int value44 = value17?.Name69
                            ?? value18?.Name70
                            ?? -1;
                        long? value46 = value17 is { } value45
                            ? Name71.Name72(Name73.Name74, value45.Name75.Name74) : null;
                        int? value48 = value17 is { } value47
                            ? (int?)Name71.Name72(Name73.Name76, value47.Name75.Name76) : null;
                        double? value50 = value17 is { } value49
                            && value49.Name75.Name77 >= Name73.Name77
                            ? value49.Name75.Name77 - Name73.Name77 : null;
                        IReadOnlyList<Name78> value52 = value14.HasValue
                            ? value19.Select(value51 => new Name78(
                                value51.Name21,
                                Stopwatch.GetElapsedTime(value14.Value, value51.Name22).TotalMilliseconds))
                                .ToArray()
                            : [];
                        return new Name1(
                            Name8,
                            value1.Name9,
                            value20,
                            value40,
                            value1.Name79,
                            value1.Name80,
                            value17?.Name81 ?? value42,
                            value1.Name26,
                            value35,
                            value14.HasValue
                                ? Stopwatch.GetElapsedTime(value14.Value, value34).TotalMilliseconds
                                : Stopwatch.GetElapsedTime(value13, value34).TotalMilliseconds,
                            value14.HasValue
                                ? Stopwatch.GetElapsedTime(value13, value14.Value).TotalMilliseconds
                                : Stopwatch.GetElapsedTime(value13, value34).TotalMilliseconds,
                            value15.HasValue && value16 != 0
                                ? Stopwatch.GetElapsedTime(value15.Value, value16).TotalMilliseconds
                                : 0,
                            value41,
                            value42,
                            value43,
                            value44,
                            value17?.Name82 == true
                                && value20 == Name23.Name56,
                            Name18 is { HasExited: true } ? Name18.ExitCode : null,
                            value21,
                            value22,
                            value17,
                            value46,
                            value48,
                            value50,
                            value52,
                            value38,
                            value11,
                            value36,
                            false,
                            value39.Name83,
                            value39.Name84,
                            value39.Name85,
                            Name86,
                            value39.Name87,
                            value39.Name88,
                            value39.Name89,
                            value12,
                            value37,
                            value39.Name90,
                            value39.Name91);
                    }
            // END_CITED
                        private readonly string Name8 = default!;
                        private global::System.Diagnostics.Process? Name18 = default!;
                        private global::System.Threading.Tasks.Task<string>? Name93 = default!;
                        private long Name6;
                        internal Name96 Name73 { get; set; }
                        internal Name97 Name86 { get; set; }
                                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                    private async Task<Name29> Name30(TimeSpan value53)
                    {
                        using CancellationTokenSource value54 = new(value53);
                        string? value55;
                        try
                        {
                            value55 = await Name18!.StandardOutput.ReadLineAsync(value54.Token).ConfigureAwait(false);
                        }
                        catch (OperationCanceledException value56)
                        {
                            throw new TimeoutException(
                                $"{Name8}…4{value53}…5",
                                value56);
                        }

                        if (value55 is null)
                        {
                            string value57 = Name93 is null ? string.Empty : await Name93.ConfigureAwait(false);
                            throw new EndOfStreamException(
                                $"{Name8}…6{value57}");
                        }

                        return JsonSerializer.Deserialize<Name29>(value55, Name12.Name13);
                    }
                        private Name25[] Name51(long value109, long value110) { return default!; }
                        private global::System.Threading.Tasks.Task<Name14> Name15() { return default!; }
                        private global::System.Threading.Tasks.Task<Name16> Name17(Name14 value111) { return default!; }
                        private global::System.Threading.Tasks.Task Name52() { return default!; }
                        public global::System.Threading.Tasks.ValueTask DisposeAsync() { return default!; }
                    }
                    private unsafe partial record Name3
                    {
                    }
                }
                public unsafe readonly partial record struct Name95
                {
                }
                public unsafe readonly partial record struct Name96
                {
                    public long Name74 { get; init; }
                    public int Name76 { get; init; }
                    public double Name77 { get; init; }
                }
                public unsafe readonly partial record struct Name97
                {
                }
            }

            """";

        private const string Source0957 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0957
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(string value58, int value59, Name23 value60, Name55 value61, long value62, long value63, long value64, double value65, double? value66, double value67, double value68, double value69, int value70, long value71, Name65 value72, int value73, bool value74, int? value75, string? value76, string? value77, Name19? value78, long? value79, int? value80, double? value81, global::System.Collections.Generic.IReadOnlyList<Name78> value82, global::System.Collections.Generic.IReadOnlyList<Name25> value83, Name14 value84, Name14 value85, bool value86, long? value87, double? value88, double? value89, Name97 value90, double? value91 = default, long? value92 = default, long? value93 = default, Name16 value94 = default, Name16 value95 = default, int value96 = 0, bool value97 = false) { }
                }
                public unsafe readonly partial record struct Name10
                {
                    private readonly long value9;
                    public Name10(string value98, Name4 value99, Name2? value100 = default, long value9 = 0L) { }
                }
                public static unsafe partial class Name12
                {
                    public static readonly global::System.Text.Json.JsonSerializerOptions Name13 = default!;
                }
                public unsafe readonly partial record struct Name14
                {
                    public long? Name31 { get; init; }
                }
                public unsafe readonly partial record struct Name16
                {
                }
                public unsafe readonly partial record struct Name19
                {
                    public Name23 Name45 { get; init; }
                    public long Name81 { get; init; }
                    public int Name61 { get; init; }
                    public long Name63 { get; init; }
                    public Name65 Name66 { get; init; }
                    public int Name69 { get; init; }
                    public bool Name82 { get; init; }
                    public Name96 Name75 { get; init; }
                    public string? Name46 { get; init; }
                    public string? Name47 { get; init; }
                }
                public unsafe readonly partial record struct Name2
                {
                    public int Name9 { get; init; }
                    public long Name79 { get; init; }
                    public long Name80 { get; init; }
                    public double Name26 { get; init; }
                    public long Name7 { get; init; }
                    public Name95? Name5 { get; init; }
                }
                public unsafe readonly partial record struct Name20
                {
                    public Name40 Name39 { get; init; }
                    public int Name62 { get; init; }
                    public long Name64 { get; init; }
                    public Name65 Name67 { get; init; }
                    public int Name70 { get; init; }
                }
                public enum Name23
                {
                    Name56 = 0,
                    Name27 = 1,
                    Name32 = 2,
                    Name98 = 3,
                    Name33 = 4,
                    Name24 = 5,
                }
                public unsafe readonly partial record struct Name25
                {
                }
                public unsafe readonly partial record struct Name29
                {
                    public string Name34 { get; init; }
                    public Name36 Name35 { get; init; }
                    public Name20? Name38 { get; init; }
                    public Name19? Name44 { get; init; }
                    public string? Name49 { get; init; }
                    public string? Name50 { get; init; }
                }
                public enum Name36
                {
                    Name99 = 0,
                    Name37 = 1,
                    Name43 = 2,
                    Name48 = 3,
                    Name100 = 4,
                }
                public enum Name4
                {
                    Name101 = 0,
                    Name102 = 1,
                    Name103 = 2,
                    Name104 = 3,
                    Name11 = 4,
                    Name105 = 5,
                }
                public enum Name40
                {
                    Name41 = 0,
                    Name106 = 1,
                    Name42 = 2,
                }
                public unsafe readonly partial record struct Name53
                {
                    public long? Name83 { get; init; }
                    public double? Name84 { get; init; }
                    public double? Name85 { get; init; }
                    public int Name90 { get; init; }
                    public bool Name91 { get; init; }
                    public double? Name87 { get; init; }
                    public long? Name88 { get; init; }
                    public long? Name89 { get; init; }
                    public static Name53 Name54(Name14 value101, Name14 value102, global::System.Collections.Generic.IReadOnlyList<Name25> value103, double? value104) { return default!; }
                }
                public enum Name55
                {
                    Name57 = 0,
                    Name60 = 1,
                    Name59 = 2,
                    Name107 = 3,
                    Name58 = 4,
                }
                public enum Name65
                {
                    Name68 = 0,
                    Name108 = 1,
                    Name109 = 2,
                    Name110 = 3,
                    Name111 = 4,
                    Name112 = 5,
                    Name113 = 6,
                }
                public static unsafe partial class Name71
                {
                    public static long? Name72(long? value105, long? value106) { return default!; }
                }
                public unsafe readonly partial record struct Name78
                {
                    public Name78(Name20 value107, double value108) { }
                }
                internal static partial class Name94
                {
                    private const int Name28 = 60;
                    private partial class Name114 : global::System.IAsyncDisposable
                    {
            // BEGIN_CITED
                    private async Task<Name1> Name92(
                        Name2 value1,
                        Name3 value2,
                        Name4 value3,
                        bool value4,
                        bool value5)
                    {
                        value5 =
                            value5
                            || value1.Name5 is not null;
                        long value6 = checked(++Name6);
                        value1 = value1 with
                        {
                            Name7 = value6
                        };
                        string value7 =
                            $"{Name8}…1{value1.Name9}…2{value6}…3{Guid.NewGuid():N}";
                        Name10 value8 = new(
                            value7,
                            value3,
                            value1,
                            value6);
                        string value10 = JsonSerializer.Serialize(
                            new Name10(
                                value7,
                                Name4.Name11,
                                value9: value6),
                            Name12.Name13);
                        Name14 value11 = value5
                            ? await Name15().ConfigureAwait(false)
                            : default;
                        Name16 value12 =
                            value1.Name5 is not null
                                ? await Name17(
                                    value11).ConfigureAwait(false)
                                : default;
                        long value13 = Stopwatch.GetTimestamp();
                        await Name18!.StandardInput.WriteLineAsync(
                            JsonSerializer.Serialize(value8, Name12.Name13)).ConfigureAwait(false);
                        await Name18.StandardInput.FlushAsync().ConfigureAwait(false);

                        long? value14 = null;
                        long? value15 = null;
                        long value16 = 0;
                        Name19? value17 = null;
                        Name20? value18 = null;
                        List<(Name20 Name21, long Name22)> value19 = [];
                        Name23 value20 = Name23.Name24;
                        string? value21 = null;
                        string? value22 = null;
                        Name14? value23 = null;
                        IReadOnlyList<Name25>? value24 = null;
                        long? value25 = null;
                        while (true)
                        {
                            TimeSpan value26;
                            if (value15.HasValue)
                            {
                                value26 = TimeSpan.FromSeconds(5);
                            }
                            else if (value14.HasValue && value4)
                            {
                                TimeSpan value27 = Stopwatch.GetElapsedTime(value14.Value);
                                value26 = TimeSpan.FromMilliseconds(value1.Name26) - value27;
                                if (value26 <= TimeSpan.Zero)
                                {
                                    value20 = Name23.Name27;
                                    value21 = typeof(TimeoutException).FullName;
                                    value22 = "…4";
                                    break;
                                }
                            }
                            else
                            {
                                value26 = TimeSpan.FromSeconds(
                                    Name28);
                            }

                            Name29 value28;
                            try
                            {
                                value28 = await Name30(value26).ConfigureAwait(false);
                            }
                            catch (TimeoutException)
                            {
                                value20 = value15.HasValue
                                    ? Name23.Name24
                                    : value14.HasValue && value4
                                        ? Name23.Name27
                                        : Name23.Name24;
                                value21 = typeof(TimeoutException).FullName;
                                value22 = value15.HasValue
                                    ? "…5"
                                    : value14.HasValue && value4
                                        ? "…6"
                                        : value14.HasValue
                                            ? "…7"
                                        : "…8";
                                break;
                            }
                            catch (EndOfStreamException value29)
                            {
                                Name14 value30 = await Name15().ConfigureAwait(false);
                                value23 = value30;
                                value20 = value30.Name31 > 0
                                    ? Name23.Name32
                                    : Name23.Name33;
                                value21 = value29.GetType().FullName;
                                value22 = value29.Message;
                                break;
                            }

                            if (!string.Equals(value28.Name34, value7, StringComparison.Ordinal))
                            {
                                continue;
                            }

                            if (value28.Name35 == Name36.Name37
                                && value28.Name38 is { } value31)
                            {
                                long value32 = Stopwatch.GetTimestamp();
                                value18 = value31;
                                if (value31.Name39 == Name40.Name41)
                                {
                                    value14 = value32;
                                    await Name18!.StandardInput.WriteLineAsync(
                                        value10).ConfigureAwait(false);
                                    await Name18.StandardInput.FlushAsync().ConfigureAwait(false);
                                }
                                else if (value14.HasValue)
                                {
                                    value19.Add((value31, value32));
                                    if (value31.Name39 == Name40.Name42)
                                    {
                                        value15 = value32;
                                    }
                                }

                                continue;
                            }

                            if (value28.Name35 == Name36.Name43   // <- MUST-NOT-FIRE here
                                && value28.Name44 is { } value33)
                            {
                                value16 = Stopwatch.GetTimestamp();
                                value17 = value33;
                                value20 = value33.Name45;
                                value21 = value33.Name46;
                                value22 = value33.Name47;
                                break;
                            }

                            if (value28.Name35 == Name36.Name48)
                            {
                                value16 = Stopwatch.GetTimestamp();
                                value20 = Name23.Name24;
                                value21 = value28.Name49;
                                value22 = value28.Name50;
                                break;
                            }
                        }

                        if (value20 == Name23.Name27)
                        {
                            value15 = null;
                            value25 = Stopwatch.GetTimestamp();
                            if (value5)
                            {
                                value23 ??= await Name15().ConfigureAwait(false);
                                value24 = Name51(
                                    value14 ?? value13,
                                    value25.Value);
                            }
                            await Name52().ConfigureAwait(false);
                        }
                        else if (value20 == Name23.Name24
                            && value15.HasValue
                            && value17 is null)
                        {
                            value25 = value15.Value;
                            if (value5)
                            {
                                value23 ??= await Name15().ConfigureAwait(false);
                                value24 = Name51(
                                    value14 ?? value13,
                                    value25.Value);
                            }
                            await Name52().ConfigureAwait(false);
                        }

                        long value34 = value15
                            ?? value25
                            ?? Stopwatch.GetTimestamp();
                        double? value35 = value14.HasValue && value15.HasValue
                            ? Stopwatch.GetElapsedTime(value14.Value, value15.Value).TotalMilliseconds
                            : null;
                        if (value35 > value1.Name26 && value4)
                        {
                            value20 = Name23.Name27;
                            value21 = typeof(TimeoutException).FullName;
                            value22 = "…9";
                        }

                        Name14 value36 = value5
                            ? value23 ?? await Name15().ConfigureAwait(false)
                            : default;
                        Name16 value37 =
                            value1.Name5 is not null
                                ? await Name17(
                                    value36).ConfigureAwait(false)
                                : default;
                        IReadOnlyList<Name25> value38 = value5
                            ? value24
                                ?? Name51(
                                    value14 ?? value13,
                                    value34)
                            : [];
                        Name53 value39 = Name53.Name54(
                            value11, value36, value38, value35);
                        Name55 value40 = value20 == Name23.Name56
                            ? Name55.Name57
                            : value20 == Name23.Name24
                                ? Name55.Name58
                                : string.Equals(Name8, "…10", StringComparison.Ordinal) ? Name55.Name59
                                    : Name55.Name60;
                        int value41 = value17?.Name61
                            ?? value18?.Name62
                            ?? 0;
                        long value42 = value17?.Name63
                            ?? value18?.Name64
                            ?? 0;
                        Name65 value43 = value17?.Name66
                            ?? value18?.Name67
                            ?? Name65.Name68;
                        int value44 = value17?.Name69
                            ?? value18?.Name70
                            ?? -1;
                        long? value46 = value17 is { } value45
                            ? Name71.Name72(Name73.Name74, value45.Name75.Name74) : null;
                        int? value48 = value17 is { } value47
                            ? (int?)Name71.Name72(Name73.Name76, value47.Name75.Name76) : null;
                        double? value50 = value17 is { } value49
                            && value49.Name75.Name77 >= Name73.Name77
                            ? value49.Name75.Name77 - Name73.Name77 : null;
                        IReadOnlyList<Name78> value52 = value14.HasValue
                            ? value19.Select(value51 => new Name78(
                                value51.Name21,
                                Stopwatch.GetElapsedTime(value14.Value, value51.Name22).TotalMilliseconds))
                                .ToArray()
                            : [];
                        return new Name1(
                            Name8,
                            value1.Name9,
                            value20,
                            value40,
                            value1.Name79,
                            value1.Name80,
                            value17?.Name81 ?? value42,
                            value1.Name26,
                            value35,
                            value14.HasValue
                                ? Stopwatch.GetElapsedTime(value14.Value, value34).TotalMilliseconds
                                : Stopwatch.GetElapsedTime(value13, value34).TotalMilliseconds,
                            value14.HasValue
                                ? Stopwatch.GetElapsedTime(value13, value14.Value).TotalMilliseconds
                                : Stopwatch.GetElapsedTime(value13, value34).TotalMilliseconds,
                            value15.HasValue && value16 != 0
                                ? Stopwatch.GetElapsedTime(value15.Value, value16).TotalMilliseconds
                                : 0,
                            value41,
                            value42,
                            value43,
                            value44,
                            value17?.Name82 == true
                                && value20 == Name23.Name56,
                            Name18 is { HasExited: true } ? Name18.ExitCode : null,
                            value21,
                            value22,
                            value17,
                            value46,
                            value48,
                            value50,
                            value52,
                            value38,
                            value11,
                            value36,
                            false,
                            value39.Name83,
                            value39.Name84,
                            value39.Name85,
                            Name86,
                            value39.Name87,
                            value39.Name88,
                            value39.Name89,
                            value12,
                            value37,
                            value39.Name90,
                            value39.Name91);
                    }
            // END_CITED
                        private readonly string Name8 = default!;
                        private global::System.Diagnostics.Process? Name18 = default!;
                        private global::System.Threading.Tasks.Task<string>? Name93 = default!;
                        private long Name6;
                        internal Name96 Name73 { get; set; }
                        internal Name97 Name86 { get; set; }
                                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                    private async Task<Name29> Name30(TimeSpan value53)
                    {
                        using CancellationTokenSource value54 = new(value53);
                        string? value55;
                        try
                        {
                            value55 = await Name18!.StandardOutput.ReadLineAsync(value54.Token).ConfigureAwait(false);
                        }
                        catch (OperationCanceledException value56)
                        {
                            throw new TimeoutException(
                                $"{Name8}…4{value53}…5",
                                value56);
                        }

                        if (value55 is null)
                        {
                            string value57 = Name93 is null ? string.Empty : await Name93.ConfigureAwait(false);
                            throw new EndOfStreamException(
                                $"{Name8}…6{value57}");
                        }

                        return JsonSerializer.Deserialize<Name29>(value55, Name12.Name13);
                    }
                        private Name25[] Name51(long value109, long value110) { return default!; }
                        private global::System.Threading.Tasks.Task<Name14> Name15() { return default!; }
                        private global::System.Threading.Tasks.Task<Name16> Name17(Name14 value111) { return default!; }
                        private global::System.Threading.Tasks.Task Name52() { return default!; }
                        public global::System.Threading.Tasks.ValueTask DisposeAsync() { return default!; }
                    }
                    private unsafe partial record Name3
                    {
                    }
                }
                public unsafe readonly partial record struct Name95
                {
                }
                public unsafe readonly partial record struct Name96
                {
                    public long Name74 { get; init; }
                    public int Name76 { get; init; }
                    public double Name77 { get; init; }
                }
                public unsafe readonly partial record struct Name97
                {
                }
            }

            """";

        private const string Source0958 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0958
            {
                internal static unsafe partial class Name11
                {
                    private static readonly int[] Name12 = default!;
                    private unsafe partial record Name1
                    {
            // BEGIN_CITED
                    internal static Name1 Name13(string[] value1)
                    {
                        Dictionary<string, string> value2 = new(StringComparer.Ordinal);
                        bool value3 = false;
                        for (int value4 = 0; value4 < value1.Length; value4++)
                        {
                            string value5 = value1[value4];
                            if (value5 is   // <- MUST-NOT-FIRE here
                                "…1"
                                or "…2")
                            {
                                continue;
                            }

                            if (string.Equals(value5, "…3", StringComparison.Ordinal))
                            {
                                value3 = true;
                                continue;
                            }

                            if (!value5.StartsWith("…4", StringComparison.Ordinal)
                                || value4 + 1 >= value1.Length)
                            {
                                throw new ArgumentException($"…5{value5}…6", nameof(value1));
                            }

                            value2[value5] = value1[++value4];
                        }

                        string value6 = Name2(value2, "…7");
                        string value7 = Name2(value2, "…8");
                        string value8 = Name2(value2, "…9");
                        string value9 = value2.GetValueOrDefault(
                            "…10",
                            value8 + "…11");
                        return new Name1(
                            Path.GetFullPath(value6),
                            value7,
                            Path.GetFullPath(value8),
                            Path.GetFullPath(value9),
                            value2.GetValueOrDefault("…12", "…13"),
                            value2.GetValueOrDefault("…14", "…15"),
                            Name3(value2.GetValueOrDefault("…16", "…17")),
                            Name4(value2.GetValueOrDefault("…18", "…19")),
                            Name5(value2.GetValueOrDefault(
                                "…20",
                                Name6.Name7.ToString(
                                    CultureInfo.InvariantCulture))),
                            Name5(value2.GetValueOrDefault(
                                "…21",
                                Name6.Name8.ToString(
                                    CultureInfo.InvariantCulture))),
                            Name5(value2.GetValueOrDefault("…22", "…23")),
                            Name5(value2.GetValueOrDefault("…24", "…25")),
                            Name5(value2.GetValueOrDefault("…26", "…27")),
                            Name9(
                                value2.GetValueOrDefault(
                                    "…28",
                                    "…29"),
                                "…30"),
                            Name10(value2.GetValueOrDefault(
                                "…31",
                                string.Join(',', Name11.Name12))),
                            Name5(value2.GetValueOrDefault(
                                "…32",
                                "…33")),
                            Name3(value2.GetValueOrDefault(
                                "…34",
                                "…35")),
                            value3);
                    }
            // END_CITED
                        public Name1(string value21, string value22, string value23, string value24, string value25, string value26, long value27, double value28, int value29, int value30, int value31, int value32, int value33, int value34, global::System.Collections.Generic.IReadOnlyList<int> value35, int value36, long value37, bool value38) { }
                                private static string Name2(
                        Dictionary<string, string> value10,
                        string value11) =>
                        value10.TryGetValue(value11, out string? value12)
                            ? value12
                            : throw new ArgumentException($"…1{value11}…2", nameof(value10));
                                private static int Name5(string value15) =>
                        int.Parse(value15, NumberStyles.Integer, CultureInfo.InvariantCulture);
                                private static int Name9(
                        string value16,
                        string value17)
                    {
                        int value18 = Name5(value16);
                        if (value18 <= 0 || (value18 & 1) != 0)
                        {
                            throw new ArgumentOutOfRangeException(
                                value17,
                                "…1");
                        }

                        return value18;
                    }
                                private static long Name3(string value13) =>
                        long.Parse(value13, NumberStyles.Integer, CultureInfo.InvariantCulture);
                                private static double Name4(string value14) =>
                        double.Parse(value14, NumberStyles.Float, CultureInfo.InvariantCulture);
                                private static int[] Name10(string value19)
                    {
                        int[] value20 = value19.Split(
                                ',',
                                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .Select(Name5)
                            .ToArray();
                        if (!Name14.Name15(
                                value20,
                                Name11.Name12))
                        {
                            throw new ArgumentException(
                                "…1",
                                nameof(value19));
                        }

                        return value20;
                    }
                    }
                }
                public static unsafe partial class Name14
                {
                    public static bool Name15(global::System.Collections.Generic.IReadOnlyList<int> value39, global::System.Collections.Generic.IReadOnlyList<int> value40) { return default!; }
                }
                public static unsafe partial class Name6
                {
                    public const int Name7 = 20;
                    public const int Name8 = 4;
                }
            }

            """";

        private const string Source0959 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0959
            {
                internal static unsafe partial class Name11
                {
                    private static readonly int[] Name12 = default!;
                    private unsafe partial record Name1
                    {
            // BEGIN_CITED
                    internal static Name1 Name13(string[] value1)
                    {
                        Dictionary<string, string> value2 = new(StringComparer.Ordinal);
                        bool value3 = false;
                        for (int value4 = 0; value4 < value1.Length; value4++)
                        {
                            string value5 = value1[value4];
                            if (value5 is
                                "…1"
                                or "…2")
                            {
                                continue;
                            }

                            if (string.Equals(value5, "…3", StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                            {
                                value3 = true;
                                continue;
                            }

                            if (!value5.StartsWith("…4", StringComparison.Ordinal)
                                || value4 + 1 >= value1.Length)
                            {
                                throw new ArgumentException($"…5{value5}…6", nameof(value1));
                            }

                            value2[value5] = value1[++value4];
                        }

                        string value6 = Name2(value2, "…7");
                        string value7 = Name2(value2, "…8");
                        string value8 = Name2(value2, "…9");
                        string value9 = value2.GetValueOrDefault(
                            "…10",
                            value8 + "…11");
                        return new Name1(
                            Path.GetFullPath(value6),
                            value7,
                            Path.GetFullPath(value8),
                            Path.GetFullPath(value9),
                            value2.GetValueOrDefault("…12", "…13"),
                            value2.GetValueOrDefault("…14", "…15"),
                            Name3(value2.GetValueOrDefault("…16", "…17")),
                            Name4(value2.GetValueOrDefault("…18", "…19")),
                            Name5(value2.GetValueOrDefault(
                                "…20",
                                Name6.Name7.ToString(
                                    CultureInfo.InvariantCulture))),
                            Name5(value2.GetValueOrDefault(
                                "…21",
                                Name6.Name8.ToString(
                                    CultureInfo.InvariantCulture))),
                            Name5(value2.GetValueOrDefault("…22", "…23")),
                            Name5(value2.GetValueOrDefault("…24", "…25")),
                            Name5(value2.GetValueOrDefault("…26", "…27")),
                            Name9(
                                value2.GetValueOrDefault(
                                    "…28",
                                    "…29"),
                                "…30"),
                            Name10(value2.GetValueOrDefault(
                                "…31",
                                string.Join(',', Name11.Name12))),
                            Name5(value2.GetValueOrDefault(
                                "…32",
                                "…33")),
                            Name3(value2.GetValueOrDefault(
                                "…34",
                                "…35")),
                            value3);
                    }
            // END_CITED
                        public Name1(string value21, string value22, string value23, string value24, string value25, string value26, long value27, double value28, int value29, int value30, int value31, int value32, int value33, int value34, global::System.Collections.Generic.IReadOnlyList<int> value35, int value36, long value37, bool value38) { }
                                private static string Name2(
                        Dictionary<string, string> value10,
                        string value11) =>
                        value10.TryGetValue(value11, out string? value12)
                            ? value12
                            : throw new ArgumentException($"…1{value11}…2", nameof(value10));
                                private static int Name5(string value15) =>
                        int.Parse(value15, NumberStyles.Integer, CultureInfo.InvariantCulture);
                                private static int Name9(
                        string value16,
                        string value17)
                    {
                        int value18 = Name5(value16);
                        if (value18 <= 0 || (value18 & 1) != 0)
                        {
                            throw new ArgumentOutOfRangeException(
                                value17,
                                "…1");
                        }

                        return value18;
                    }
                                private static long Name3(string value13) =>
                        long.Parse(value13, NumberStyles.Integer, CultureInfo.InvariantCulture);
                                private static double Name4(string value14) =>
                        double.Parse(value14, NumberStyles.Float, CultureInfo.InvariantCulture);
                                private static int[] Name10(string value19)
                    {
                        int[] value20 = value19.Split(
                                ',',
                                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .Select(Name5)
                            .ToArray();
                        if (!Name14.Name15(
                                value20,
                                Name11.Name12))
                        {
                            throw new ArgumentException(
                                "…1",
                                nameof(value19));
                        }

                        return value20;
                    }
                    }
                }
                public static unsafe partial class Name14
                {
                    public static bool Name15(global::System.Collections.Generic.IReadOnlyList<int> value39, global::System.Collections.Generic.IReadOnlyList<int> value40) { return default!; }
                }
                public static unsafe partial class Name6
                {
                    public const int Name7 = 20;
                    public const int Name8 = 4;
                }
            }

            """";

        private const string Source0960 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0960
            {
                public unsafe partial class Name10 : global::System.Runtime.InteropServices.SafeBuffer
                {
                    public Name10(nuint value81) : base(default!) { }
                    protected override bool ReleaseHandle() { return default!; }
                }
                public unsafe readonly partial record struct Name100
                {
                }
                public unsafe partial class Name116 : Name189
                {
                    internal Name116(nuint value82, string value83, long value84, string value85, Name190 value86, global::System.Exception? value87 = default) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe readonly partial record struct Name122
                {
                    public long Name130 { get; init; }
                }
                public unsafe readonly partial record struct Name125
                {
                    public bool Name127 { get; init; }
                }
                public unsafe partial class Name13
                {
                    public Name13(long value88) { }
                }
                public unsafe readonly partial record struct Name131
                {
                    public Name131(string value89, long value90, long value91, int value92, int value93, int value94, int value95, long value96, long value97, long value98, long value99, long value100, long value101, long value102, long value103, int value104, Name43 value105) { }
                }
                public unsafe readonly partial record struct Name134
                {
                }
                public unsafe readonly partial record struct Name137
                {
                    private readonly Name131? value63;
                    private readonly Name134? value64;
                    public Name137(string value106, Name51 value107, int value108, Name185 value109, long value110, long value111, long value112, long value113, double value114, int value115, long value116, long value117, long value118, double value119, int value120, int value121, long value122, int value123, Name57 value124, int value125, bool value126, string value127, global::System.Collections.Generic.IReadOnlyList<Name125> value128, Name43 value129, Name43 value130, long value131, int value132, int value133, int value134, double value135, long value136, long value137, long value138, long value139, long value140, long value141, global::System.Collections.Generic.IReadOnlyList<Name122>? value142, string? value143 = default, string? value144 = default, int value145 = 1, global::System.Collections.Generic.IReadOnlyList<long>? value146 = default, global::System.Collections.Generic.IReadOnlyList<Name186>? value147 = default, Name131? value63 = default, Name134? value64 = default) { }
                }
                public unsafe partial class Name15 : global::System.IDisposable
                {
                    private readonly nuint value9;
                    public Name15(global::System.Runtime.InteropServices.SafeBuffer value148, nuint value9, Name16 value149, Name13 value150) { }
                    public Name179 Name42() { return default!; }
                    public Name19<TParam1> Name21<TParam1>(int value151, Name176<TParam1> value152) where TParam1 : unmanaged { return default!; }
                    public void Name97() { }
                    public Name48 Name49() { return default!; }
                    public void Dispose() { }
                }
                public unsafe readonly partial record struct Name16
                {
                    public Name16(nuint value153, nuint value154) { }
                }
                internal unsafe partial class Name175
                {
            // BEGIN_CITED
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                private void Name154()
                {
                    try
                    {
                        {
                            Name1.Set();
                            using IEnumerator<Name2> value1 =
                                Name3.GetConsumingEnumerable().GetEnumerator();
                            if (!value1.MoveNext())   // <- MUST-NOT-FIRE here
                            {
                                return;
                            }

                            Name2 value2 = value1.Current;
                            if (!value2.Name4.Name5)
                            {
                                InvalidOperationException value3 = new(
                                    "…4");
                                value2.Name6 = value3;
                                value2.Name7();
                                throw value3;
                            }

                            Name8 value5 =
                                Name9(
                                    value2.Name4,
                                    out int value4);
                            using Name10 value6 =
                                new(value5.Name11);
                            long value7 =
                                value5.Name12;
                            Name13 value8 = new(Name14);
                            using Name15 value10 = new(value6, value9: 0,
                                new Name16(value5.Name17,
                                    value5.Name18), value8);

                            Name19<Name20> value12 =
                                value10.Name21<Name20>(
                                    value5.Name22,
                                    static value11 => value11.Name23(default!));
                            Name19<Name24> value14 =
                                value10.Name21<Name24>(
                                    value5.Name25,
                                    static value13 => value13.Name23(default!));
                            Name19<byte> value16 =
                                value10.Name21<byte>(
                                    Name26.Name27,
                                    static value15 => value15.Name28(
                                        Name26.Name29));
                            long value17 = checked(
                                (long)value5.Name22
                                    * Name30.Name31
                                + (long)value5.Name25
                                    * Name30.Name32
                                + Name26.Name27);
                            while (true)
                            {
                                try
                                {
                                    Name33 value18 = value2.Name4;
                                    Action<Name34> value19 = value2.Name35;
                                    if (value18.Name36 > Name26.Name37)
                                    {
                                        throw new InvalidOperationException(
                                            $"…5"
                                            + $"{Name26.Name37}…6");
                                    }

                                    Name38? value20 =
                                        value18.Name39 is null
                                            ? null
                                            : new Name38();
                                    Name40
                                        value21 =
                                            value18.Name39 is null
                                                ? default
                                                : Name41(
                                                    value10.Name42());
                                    Name43 value22 = Name43.Name44();
                                    Name45 value23 = Name46.Name47();
                                    Name48[] value24 =
                                    [
                                        value10.Name49()
                                    ];
                                    Name50 value25 = new(value18);
                                    Exception? value26 = null;
                                    Name51 value27 = Name51.Name52;

                                    value19(new Name34(
                                        Name53,
                                        value18.Name54,
                                        Name55.Name56,
                                        0,
                                        0,
                                        Name57.Name58,
                                        -1));
                                    try
                                    {
                                        if (!value5.Name59
                                            || value5.Name60 != value18.Name61
                                            || value5.Name62
                                                != value4)
                                        {
                                            throw new InvalidOperationException(
                                                "…7");
                                        }

                                        while (value25.Name63(value18))
                                        {
                                            long value28 =
                                                value20?.Name64() ?? 0;
                                            Name65.Name66(
                                                value18,
                                                value19,
                                                value25.Name67,
                                                value25.Name68,
                                                value25.Name69,
                                                Math.Max(
                                                    0,
                                                    value25.Name70
                                                        - value25.Name68),
                                                value4,
                                                value7);
                                            value12.Name71(
                                                Name65.Name72);
                                            value25.Name73(value18, Name65);
                                            value5.Name74(Name65);
                                            value20?.Name75(
                                                Name76.Name77,
                                                value28);
                                            try
                                            {
                                                value28 =
                                                    value20?.Name64() ?? 0;
                                                scoped Name19<
                                                    Name78>
                                                    value29;
                                                scoped Name19<ushort>
                                                    value30;
                                                scoped Name19<uint>
                                                    value31;
                                                scoped Name19<ulong>
                                                    value32;
                                                scoped Name19<ulong>
                                                    value33;
                                                scoped Name19<byte>
                                                    value34;
                                                scoped Name19<byte>
                                                    value35;
                                                scoped Name19<byte>
                                                    value36;
                                                Name79
                                                    .Name80(
                                                        value12,
                                                        value10,
                                                        Name65
                                                            .Name81,
                                                        Name65.Name82,
                                                        Name65.Name83,
                                                        Name65
                                                            .Name84,
                                                        Name65.Name85,
                                                        0,
                                                        0,
                                                        0,
                                                        Name65
                                                            .Name86,
                                                        out value29,
                                                        out value30,
                                                        out value31,
                                                        out value32,
                                                        out value33,
                                                        out value34,
                                                        out value35,
                                                        out value36);
                                                if (Name65.Name87)
                                                {
                                                    Name79.Name88(
                                                        value12,
                                                        value29,
                                                        value30,
                                                        value31,
                                                        value32,
                                                            Name65
                                                            .Name89);
                                                }

                                                value20?.Name75(
                                                    Name76
                                                        .Name90,
                                                    value28);
                                                value28 =
                                                    value20?.Name64() ?? 0;
                                                Name79.Name91(
                                                    value12,
                                                    value14,
                                                    value29,
                                                    Name65.Name92);
                                                value25.Name93(Name65);
                                                if (Name65.Name87)
                                                {
                                                    Name79.Name88(
                                                        value12,
                                                        value29,
                                                        value30,
                                                        value31,
                                                        value32,
                                                        Name65
                                                            .Name94);
                                                    value33.Name71(
                                                        Name65.Name95);
                                                }

                                                value20?.Name75(
                                                    Name76
                                                        .Name96,
                                                    value28);
                                            }
                                            finally
                                            {
                                                value28 =
                                                    value20?.Name64() ?? 0;
                                                value10.Name97();
                                                value20?.Name75(
                                                    Name76
                                                        .Name98,
                                                    value28);
                                            }

                                            try
                                            {
                                                value28 =
                                                    value20?.Name64() ?? 0;
                                                scoped Name19<Name99>
                                                    value37;
                                                scoped Name19<int>
                                                    value38;
                                                scoped Name19<Name100>
                                                    value39;
                                                scoped Name19<byte>
                                                    value40;
                                                Name79.Name101(
                                                    value14,
                                                    value10,
                                                    Name65.Name102,
                                                    Name65.Name103,
                                                    Name65.Name104,
                                                    0,
                                                    Name65.Name105,
                                                    out value37,
                                                    out value38,
                                                    out value39,
                                                    out value40);
                                                value20?.Name75(
                                                    Name76.Name106,
                                                    value28);
                                                value28 =
                                                    value20?.Name64() ?? 0;
                                                if (Name65.Name87)
                                                {
                                                    Name79.Name88(
                                                        value14,
                                                        value16,
                                                        value37,
                                                        value38,
                                                        value39,
                                                        Name65.Name107);
                                                }
                                                else
                                                {
                                                    Name65.Name108();
                                                }
                                                Name109(value25);
                                                value25.Name110(Name65);
                                                value20?.Name75(
                                                    Name76
                                                        .Name111,
                                                    value28);
                                            }
                                            finally
                                            {
                                                value28 =
                                                    value20?.Name64() ?? 0;
                                                value10.Name97();
                                                value20?.Name75(
                                                    Name76
                                                        .Name112,
                                                    value28);
                                            }

                                            value25.Name113 =
                                                Name57.Name114;
                                        }
                                    }
                                    catch (OutOfMemoryException value41)
                                    {
                                        value27 = Name51.Name115;
                                        value26 = value41;
                                    }
                                    catch (Name116 value42)
                                    {
                                        value27 = Name51.Name115;
                                        value26 = value42;
                                    }
                                    catch (InvalidDataException value43)
                                    {
                                        value27 = Name51.Name117;
                                        value26 = value43;
                                    }
                                    catch (Exception value44)
                                    {
                                        value27 = Name51.Name118;
                                        value26 = value44;
                                    }

                                    Name40
                                        value45 =
                                            value18.Name39 is null
                                                ? default
                                                : Name41(
                                                    value10.Name42());
                                    value19(new Name34(
                                        Name53,
                                        value18.Name54,
                                        Name55.Name119,
                                        value25.Name68,
                                        Name65.Name120,
                                        value25.Name113,
                                        value25.Name121));
                                    Name43 value46 = Name43.Name44();
                                    Name45 value47 = Name46.Name47();
                                    Name48[] value48 =
                                    [
                                        value10.Name49()
                                    ];
                                    List<Name122> value49 = Name123(
                                        value24,
                                        value48,
                                        [
                                            value25.Name124
                                        ]);
                                    Name125[] value50 =
                                        value25.Name67 is null
                                            ? []
                                            : value25.Name67.ToArray();
                                    string value51 = value25.Name67 is null
                                        ? string.Empty
                                        : Name26.Name126(
                                            value50);
                                    bool value53 = value27 == Name51.Name52
                                        && value25.Name68 != 0
                                        && (value25.Name67 is null
                                            || value25.Name67.Count == value25.Name68
                                            && value25.Name67.All(
                                                static value52 =>
                                                    value52.Name127))
                                        && value25.Name69
                                            >= value18.Name128;
                                    long value55 = value48.Sum(
                                        static value54 => value54.Name129);
                                    long value57 = value49.Sum(
                                        static value56 => value56.Name130);
                                    long value58 =
                                        Name65.Name120;
                                    long value59 =
                                        value20?.Name64() ?? 0;
                                    value10.Name97();
                                    Name131 value60 =
                                        Name132(
                                            value18,
                                            value25,
                                            value10,
                                            value5,
                                            value17);
                                    value20?.Name75(
                                        Name76.Name133,
                                        value59);
                                    Name40
                                        value61 =
                                            value18.Name39 is null
                                                ? default
                                                : Name41(
                                                    value10.Name42());
                                    Name134? value62 =
                                        Name135(
                                            value18,
                                            value20,
                                            value21,
                                            value45,
                                            value61);
                                    value2.Name136 = new Name137(
                                        Name53,
                                        value27,
                                        value18.Name54,
                                        value18.Name138,
                                        value18.Name139,
                                        value18.Name128,
                                        value25.Name69,
                                        Math.Max(
                                            0,
                                            value25.Name69
                                                - value18.Name128),
                                        value18.Name140,
                                        value25.Name68,
                                        value58,
                                        value25.Name141,
                                        value25.Name142,
                                        value25.Name142 == 0
                                            ? 0
                                            : value25.Name69
                                                / (double)value25.Name142,
                                        value18.Name36,
                                        value25.Name143,
                                        value25.Name124,
                                        value25.Name144,
                                        value25.Name113,
                                        value25.Name121,
                                        value53,
                                        value51,
                                        value50,
                                        value22,
                                        value46,
                                        Math.Max(
                                            0,
                                            value46.Name145 - value22.Name145),
                                        Math.Max(
                                            0,
                                            value46.Name146 - value22.Name146),
                                        Math.Max(
                                            0,
                                            value46.Name147 - value22.Name147),
                                        Math.Max(
                                            0,
                                            value46.Name148 - value22.Name148),
                                        Math.Max(
                                            0,
                                            value46.Name149
                                                - value22.Name149),
                                        value57,
                                        value55,
                                        0,
                                        Math.Max(
                                            0,
                                            value47.Name150
                                                - value23.Name150),
                                        Math.Max(
                                            0,
                                            value47.Name151
                                                - value23.Name151),
                                        Math.Max(
                                            0,
                                            value47.Name152
                                                - value23.Name152),
                                        value49,
                                        value26?.GetType().FullName,
                                        value26?.Message,
                                        value63: value60,
                                        value64: value62);
                                }
                                catch (Exception value65)
                                {
                                    value2.Name6 = value65;
                                }
                                finally
                                {
                                    value2.Name7();
                                }

                                if (!value1.MoveNext())
                                {
                                    break;
                                }

                                value2 = value1.Current;
                            }
                        }
                    }
                    catch (Exception value66)
                    {
                        Name153 = value66;
                        Name1.Set();
                        while (Name3.TryTake(out Name2? value67))
                        {
                            value67.Name6 = value66;
                            value67.Name7();
                        }
                    }
                }
            // END_CITED
                    private const long Name14 = 128L;
                    private readonly Name187[] Name168 = default!;
                    private readonly Name175.Name191[] Name167 = default!;
                    private readonly Name175.Name157 Name65 = default!;
                    private readonly global::System.Collections.Concurrent.BlockingCollection<Name175.Name2> Name3 = default!;
                    private readonly global::System.Threading.ManualResetEventSlim Name1 = default!;
                    private global::System.Exception? Name153 = default!;
                    private long Name171;
                    public string Name53 { get; }
                    private void Name109(Name175.Name50 value155) { }
                    private static Name134? Name135(Name33 value156, Name38? value157, Name40 value158, Name40 value159, Name40 value160) { return default!; }
                    internal static Name40 Name41(Name179 value161) { return default!; }
                        private Name131 Name132(
                    Name33 value74,
                    Name50 value75,
                    Name15 value76,
                    Name8 value77,
                    long value78)
                {
                    value75.Name67?.Clear();
                    Name167.AsSpan().Clear();
                    Name168.AsSpan().Clear();
                    Name65.Name169();
                    Name48 value79 = value76.Name49();
                    long value80 = Math.Max(
                        0,
                        value79.Name170 - value78);
                    if (value80 != 0)
                    {
                        throw new InvalidOperationException(
                            "…1");
                    }

                    Name171++;
                    return new Name131(
                        Name53,
                        value74.Name172,
                        Name171,
                        0,
                        0,
                        0,
                        0,
                        0,
                        0,
                        0,
                        value80,
                        value79.Name129,
                        value78,
                        value77.Name173,
                        value79.Name174,
                        Name3.Count,
                        Name43.Name44());
                }
                        [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                private static Name8 Name9(
                    Name33 value68,
                    out int value69)
                {
                    long value70 = Math.Max(
                        1,
                        value68.Name139);
                    for (int value71 = value68.Name36;
                        value71 >= 1;
                        value71--)
                    {
                        Name8 value72 =
                            Name8.Name155(
                                value68,
                                value71);
                        if (value72.Name156 <= value70)
                        {
                            value69 = value71;
                            return value72;
                        }
                    }

                    throw new OutOfMemoryException(
                        "…4");
                }
                    private static global::System.Collections.Generic.List<Name122> Name123(Name48[] value162, Name48[] value163, global::System.Collections.Generic.IReadOnlyList<long> value164) { return default!; }
                    public void Dispose() { }
                    private unsafe partial class Name157
                    {
                        internal Name180<Name20> Name72 { get; }
                        internal Name181<Name20, Name78, ushort, uint, ulong, ulong, byte, byte, byte> Name86 { get; }
                        internal Name182<Name20, Name78, ushort, uint, ulong> Name89 { get; }
                        internal Name182<Name20, Name78, ushort, uint, ulong> Name94 { get; }
                        internal Name180<ulong> Name95 { get; }
                        internal Name183<Name20, Name24, Name78> Name92 { get; }
                        internal Name184<Name24, Name99, int, Name100, byte> Name105 { get; }
                        internal Name182<Name24, byte, Name99, int, Name100> Name107 { get; }
                        internal int Name158 { get; set; }
                        internal int Name85 { get; set; }
                        internal int Name104 { get; set; }
                        internal int Name81 { get; set; }
                        internal int Name82 { get; set; }
                        internal int Name83 { get; set; }
                        internal int Name84 { get; set; }
                        internal int Name102 { get; set; }
                        internal int Name103 { get; set; }
                        internal long Name120 { get; set; }
                        internal bool Name87 { get; }
                        internal void Name66(Name33 value165, global::System.Action<Name34> value166, global::System.Collections.Generic.List<Name125>? value167, int value168, long value169, int value170, int value171, long value172) { }
                        internal void Name169() { }
                        internal void Name108() { }
                    }
                    private unsafe readonly partial record struct Name191
                    {
                    }
                    private unsafe partial class Name2
                    {
                        internal Name33 Name4 { get; }
                        internal global::System.Action<Name34> Name35 { get; }
                        internal Name137 Name136 { get; set; }
                        internal global::System.Exception? Name6 { get; set; }
                        internal void Name7() { }
                    }
                    private unsafe partial class Name50
                    {
                        internal Name50(Name33 value173) { }
                        internal global::System.Collections.Generic.List<Name125>? Name67 { get; }
                        internal int Name70 { get; }
                        internal long Name69 { get; set; }
                        internal long Name141 { get; set; }
                        internal long Name142 { get; set; }
                        internal int Name143 { get; set; }
                        internal int Name121 { get; set; }
                        internal Name57 Name113 { get; set; }
                        internal int Name68 { get; set; }
                        internal long Name124 { get; set; }
                        internal int Name144 { get; set; }
                        internal bool Name63(Name33 value174) { return default!; }
                        internal void Name73(Name33 value175, Name175.Name157 value176) { }
                        internal void Name93(Name175.Name157 value177) { }
                        internal void Name110(Name175.Name157 value178) { }
                    }
                    private unsafe partial class Name8
                    {
                        internal int Name22 { get; set; }
                        internal int Name25 { get; set; }
                        internal int Name159 { get; set; }
                        internal int Name160 { get; set; }
                        internal int Name161 { get; set; }
                        internal int Name162 { get; set; }
                        internal int Name163 { get; set; }
                        internal long Name12 { get; set; }
                        internal int Name164 { get; set; }
                        internal int Name165 { get; set; }
                        internal int Name166 { get; set; }
                        internal bool Name59 { get; set; }
                        internal int Name60 { get; set; }
                        internal int Name62 { get; set; }
                        internal long Name173 { get; }
                        internal nuint Name17 { get; }
                        internal nuint Name18 { get; }
                        internal nuint Name11 { get; }
                        internal long Name156 { get; }
                        internal static Name175.Name8 Name155(Name33 value179, int value180) { return default!; }
                                internal void Name74(Name157 value73)
                    {
                        if (value73.Name158 > Name25
                            || value73.Name85 > Name159
                            || value73.Name81
                                > Name160
                            || value73.Name82
                                > Name161
                            || value73.Name83
                                > Name162
                            || value73.Name84
                                > Name163
                            || value73.Name102 > Name164
                            || value73.Name103 > Name165
                            || value73.Name104 > Name166)
                        {
                            throw new InvalidOperationException(
                                $"…1"
                                + $"{value73.Name158}…2{Name25}…3"
                                + $"{value73.Name85}…4{Name159}…5"
                                + $"{value73.Name81}…6"
                                + $"{Name160}…7"
                                + $"{value73.Name82}…8"
                                + $"{Name161}…9"
                                + $"{value73.Name83}…10"
                                + $"{Name162}…11"
                                + $"{value73.Name84}…12"
                                + $"{Name163}…13"
                                + $"{value73.Name102}…14"
                                + $"{Name164}…15"
                                + $"{value73.Name103}…16"
                                + $"{Name165}…17"
                                + $"{value73.Name104}…18"
                                + $"{Name166}…19");
                        }
                    }
                    }
                }
                public unsafe delegate void Name176<TParam2>(scoped Name177<TParam2> value181);
                public unsafe readonly ref partial struct Name177<TParam3>
                {
                    public void Name28(scoped global::System.ReadOnlySpan<TParam3> value182) { }
                    public void Name23(TParam3 value183) { }
                }
                public unsafe readonly partial record struct Name178
                {
                }
                public unsafe readonly partial record struct Name179
                {
                }
                public unsafe delegate void Name180<TParam4>(scoped Name188<TParam4> value184);
                public unsafe delegate void Name181<TParam5, TParam6, TParam7, TParam8, TParam9, TParam10, TParam11, TParam12, TParam13>(scoped Name188<TParam5> value185, scoped global::System.Span<TParam6> value186, scoped global::System.Span<TParam7> value187, scoped global::System.Span<TParam8> value188, scoped global::System.Span<TParam9> value189, scoped global::System.Span<TParam10> value190, scoped global::System.Span<TParam11> value191, scoped global::System.Span<TParam12> value192, scoped global::System.Span<TParam13> value193) where TParam6 : unmanaged where TParam7 : unmanaged where TParam8 : unmanaged where TParam9 : unmanaged where TParam10 : unmanaged where TParam11 : unmanaged where TParam12 : unmanaged where TParam13 : unmanaged;
                public unsafe delegate void Name182<TParam14, TParam15, TParam16, TParam17, TParam18>(scoped Name188<TParam14> value194, scoped Name188<TParam15> value195, scoped Name188<TParam16> value196, scoped Name188<TParam17> value197, scoped Name188<TParam18> value198);
                public unsafe delegate void Name183<TParam19, TParam20, TParam21>(scoped Name188<TParam19> value199, scoped Name188<TParam20> value200, scoped Name188<TParam21> value201);
                public unsafe delegate void Name184<TParam22, TParam23, TParam24, TParam25, TParam26>(scoped Name188<TParam22> value202, scoped global::System.Span<TParam23> value203, scoped global::System.Span<TParam24> value204, scoped global::System.Span<TParam25> value205, scoped global::System.Span<TParam26> value206) where TParam23 : unmanaged where TParam24 : unmanaged where TParam25 : unmanaged where TParam26 : unmanaged;
                public enum Name185
                {
                    Name192 = 0,
                    Name193 = 1,
                }
                public unsafe readonly partial record struct Name186
                {
                }
                public unsafe readonly partial record struct Name187
                {
                }
                public unsafe readonly ref partial struct Name188<TParam27>
                {
                }
                public unsafe partial class Name189 : global::System.InvalidOperationException
                {
                    internal Name189(string value207, string value208, long value209, long value210, string value211, int value212, long value213, Name190 value214, global::System.Exception? value215 = default, int value216 = 0, int value217 = 0) { }
                }
                public unsafe readonly ref partial struct Name19<TParam28> where TParam28 : unmanaged
                {
                    public void Name71(Name180<TParam28> value218) { }
                }
                public enum Name190
                {
                    Name194 = 0,
                    Name195 = 1,
                    Name196 = 2,
                    Name197 = 3,
                    Name198 = 4,
                    Name199 = 5,
                    Name200 = 6,
                }
                public unsafe partial struct Name20
                {
                }
                public unsafe readonly partial record struct Name24
                {
                }
                public static unsafe partial class Name26
                {
                    public const int Name37 = 20;
                    public static int Name27 { get; }
                    public static global::System.ReadOnlySpan<byte> Name29 { get => default!; }
                    public static string Name126(global::System.Collections.Generic.IReadOnlyList<Name125> value219) { return default!; }
                }
                public static unsafe partial class Name30
                {
                    public static readonly int Name31;
                    public static readonly int Name32;
                }
                public unsafe readonly partial record struct Name33
                {
                    public int Name54 { get; init; }
                    public long Name139 { get; init; }
                    public long Name128 { get; init; }
                    public double Name140 { get; init; }
                    public int Name61 { get; init; }
                    public int Name36 { get; init; }
                    public bool Name5 { get; init; }
                    public Name185 Name138 { get; init; }
                    public long Name172 { get; init; }
                    public Name178? Name39 { get; init; }
                }
                public unsafe readonly partial record struct Name34
                {
                    public Name34(string value220, int value221, Name55 value222, int value223, long value224, Name57 value225, int value226) { }
                }
                public unsafe partial class Name38
                {
                    public long Name64() { return default!; }
                    public void Name75(Name76 value227, long value228) { }
                    public Name38() { }
                }
                public unsafe readonly partial record struct Name40
                {
                }
                public unsafe readonly partial record struct Name43
                {
                    public long Name145 { get; init; }
                    public int Name146 { get; init; }
                    public int Name147 { get; init; }
                    public int Name148 { get; init; }
                    public double Name149 { get; init; }
                    public static Name43 Name44() { return default!; }
                }
                public unsafe readonly partial record struct Name45
                {
                    public long Name150 { get; init; }
                    public long Name151 { get; init; }
                    public long Name152 { get; init; }
                }
                public static unsafe partial class Name46
                {
                    public static Name45 Name47() { return default!; }
                }
                public unsafe readonly partial record struct Name48
                {
                    public long Name174 { get; init; }
                    public long Name170 { get; init; }
                    public long Name129 { get; init; }
                }
                public enum Name51
                {
                    Name52 = 0,
                    Name201 = 1,
                    Name115 = 2,
                    Name117 = 3,
                    Name118 = 4,
                    Name202 = 5,
                }
                public enum Name55
                {
                    Name56 = 0,
                    Name203 = 1,
                    Name119 = 2,
                }
                public enum Name57
                {
                    Name58 = 0,
                    Name204 = 1,
                    Name205 = 2,
                    Name206 = 3,
                    Name207 = 4,
                    Name208 = 5,
                    Name114 = 6,
                }
                public enum Name76
                {
                    Name77 = 0,
                    Name90 = 1,
                    Name96 = 2,
                    Name98 = 3,
                    Name106 = 4,
                    Name111 = 5,
                    Name112 = 6,
                    Name133 = 7,
                }
                public unsafe readonly partial record struct Name78
                {
                }
                public static unsafe partial class Name79
                {
                    public static void Name91<TParam29, TParam30, TParam31>(scoped Name19<TParam29> value229, scoped Name19<TParam30> value230, scoped Name19<TParam31> value231, Name183<TParam29, TParam30, TParam31> value232) where TParam29 : unmanaged where TParam30 : unmanaged where TParam31 : unmanaged { }
                    public static void Name88<TParam32, TParam33, TParam34, TParam35, TParam36>(scoped Name19<TParam32> value233, scoped Name19<TParam33> value234, scoped Name19<TParam34> value235, scoped Name19<TParam35> value236, scoped Name19<TParam36> value237, Name182<TParam32, TParam33, TParam34, TParam35, TParam36> value238) where TParam32 : unmanaged where TParam33 : unmanaged where TParam34 : unmanaged where TParam35 : unmanaged where TParam36 : unmanaged { }
                    public static void Name101<TParam37, TParam38, TParam39, TParam40, TParam41>(scoped Name19<TParam37> value239, Name15 value240, int value241, int value242, int value243, int value244, Name184<TParam37, TParam38, TParam39, TParam40, TParam41> value245, scoped out Name19<TParam38> value246, scoped out Name19<TParam39> value247, scoped out Name19<TParam40> value248, scoped out Name19<TParam41> value249) where TParam37 : unmanaged where TParam38 : unmanaged where TParam39 : unmanaged where TParam40 : unmanaged where TParam41 : unmanaged { value246 = default!; value247 = default!; value248 = default!; value249 = default!; }
                    public static void Name80<TParam42, TParam43, TParam44, TParam45, TParam46, TParam47, TParam48, TParam49, TParam50>(scoped Name19<TParam42> value250, Name15 value251, int value252, int value253, int value254, int value255, int value256, int value257, int value258, int value259, Name181<TParam42, TParam43, TParam44, TParam45, TParam46, TParam47, TParam48, TParam49, TParam50> value260, scoped out Name19<TParam43> value261, scoped out Name19<TParam44> value262, scoped out Name19<TParam45> value263, scoped out Name19<TParam46> value264, scoped out Name19<TParam47> value265, scoped out Name19<TParam48> value266, scoped out Name19<TParam49> value267, scoped out Name19<TParam50> value268) where TParam42 : unmanaged where TParam43 : unmanaged where TParam44 : unmanaged where TParam45 : unmanaged where TParam46 : unmanaged where TParam47 : unmanaged where TParam48 : unmanaged where TParam49 : unmanaged where TParam50 : unmanaged { value261 = default!; value262 = default!; value263 = default!; value264 = default!; value265 = default!; value266 = default!; value267 = default!; value268 = default!; }
                }
                public unsafe readonly partial record struct Name99
                {
                }
            }

            """";

        private const string Source0961 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0961
            {
                public unsafe partial class Name10 : global::System.Runtime.InteropServices.SafeBuffer
                {
                    public Name10(nuint value81) : base(default!) { }
                    protected override bool ReleaseHandle() { return default!; }
                }
                public unsafe readonly partial record struct Name100
                {
                }
                public unsafe partial class Name116 : Name189
                {
                    internal Name116(nuint value82, string value83, long value84, string value85, Name190 value86, global::System.Exception? value87 = default) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe readonly partial record struct Name122
                {
                    public long Name130 { get; init; }
                }
                public unsafe readonly partial record struct Name125
                {
                    public bool Name127 { get; init; }
                }
                public unsafe partial class Name13
                {
                    public Name13(long value88) { }
                }
                public unsafe readonly partial record struct Name131
                {
                    public Name131(string value89, long value90, long value91, int value92, int value93, int value94, int value95, long value96, long value97, long value98, long value99, long value100, long value101, long value102, long value103, int value104, Name43 value105) { }
                }
                public unsafe readonly partial record struct Name134
                {
                }
                public unsafe readonly partial record struct Name137
                {
                    private readonly Name131? value63;
                    private readonly Name134? value64;
                    public Name137(string value106, Name51 value107, int value108, Name185 value109, long value110, long value111, long value112, long value113, double value114, int value115, long value116, long value117, long value118, double value119, int value120, int value121, long value122, int value123, Name57 value124, int value125, bool value126, string value127, global::System.Collections.Generic.IReadOnlyList<Name125> value128, Name43 value129, Name43 value130, long value131, int value132, int value133, int value134, double value135, long value136, long value137, long value138, long value139, long value140, long value141, global::System.Collections.Generic.IReadOnlyList<Name122>? value142, string? value143 = default, string? value144 = default, int value145 = 1, global::System.Collections.Generic.IReadOnlyList<long>? value146 = default, global::System.Collections.Generic.IReadOnlyList<Name186>? value147 = default, Name131? value63 = default, Name134? value64 = default) { }
                }
                public unsafe partial class Name15 : global::System.IDisposable
                {
                    private readonly nuint value9;
                    public Name15(global::System.Runtime.InteropServices.SafeBuffer value148, nuint value9, Name16 value149, Name13 value150) { }
                    public Name179 Name42() { return default!; }
                    public Name19<TParam1> Name21<TParam1>(int value151, Name176<TParam1> value152) where TParam1 : unmanaged { return default!; }
                    public void Name97() { }
                    public Name48 Name49() { return default!; }
                    public void Dispose() { }
                }
                public unsafe readonly partial record struct Name16
                {
                    public Name16(nuint value153, nuint value154) { }
                }
                internal unsafe partial class Name175
                {
            // BEGIN_CITED
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                private void Name154()
                {
                    try
                    {
                        {
                            Name1.Set();
                            using IEnumerator<Name2> value1 =
                                Name3.GetConsumingEnumerable().GetEnumerator();
                            if (!value1.MoveNext())
                            {
                                return;
                            }

                            Name2 value2 = value1.Current;
                            if (!value2.Name4.Name5)
                            {
                                InvalidOperationException value3 = new(
                                    "…4");
                                value2.Name6 = value3;
                                value2.Name7();
                                throw value3;
                            }

                            Name8 value5 =
                                Name9(
                                    value2.Name4,
                                    out int value4);
                            using Name10 value6 =
                                new(value5.Name11);
                            long value7 =
                                value5.Name12;
                            Name13 value8 = new(Name14);
                            using Name15 value10 = new(value6, value9: 0,
                                new Name16(value5.Name17,
                                    value5.Name18), value8);

                            Name19<Name20> value12 =
                                value10.Name21<Name20>(
                                    value5.Name22,
                                    static value11 => value11.Name23(default!));
                            Name19<Name24> value14 =
                                value10.Name21<Name24>(
                                    value5.Name25,
                                    static value13 => value13.Name23(default!));
                            Name19<byte> value16 =
                                value10.Name21<byte>(
                                    Name26.Name27,
                                    static value15 => value15.Name28(
                                        Name26.Name29));
                            long value17 = checked(
                                (long)value5.Name22
                                    * Name30.Name31
                                + (long)value5.Name25
                                    * Name30.Name32
                                + Name26.Name27);
                            while (true)
                            {
                                try
                                {
                                    Name33 value18 = value2.Name4;
                                    Action<Name34> value19 = value2.Name35;
                                    if (value18.Name36 > Name26.Name37)
                                    {
                                        throw new InvalidOperationException(
                                            $"…5"
                                            + $"{Name26.Name37}…6");
                                    }

                                    Name38? value20 =
                                        value18.Name39 is null
                                            ? null
                                            : new Name38();
                                    Name40
                                        value21 =
                                            value18.Name39 is null
                                                ? default
                                                : Name41(
                                                    value10.Name42());
                                    Name43 value22 = Name43.Name44();
                                    Name45 value23 = Name46.Name47();
                                    Name48[] value24 =
                                    [
                                        value10.Name49()
                                    ];
                                    Name50 value25 = new(value18);
                                    Exception? value26 = null;
                                    Name51 value27 = Name51.Name52;

                                    value19(new Name34(
                                        Name53,
                                        value18.Name54,
                                        Name55.Name56,
                                        0,
                                        0,
                                        Name57.Name58,
                                        -1));
                                    try
                                    {
                                        if (!value5.Name59
                                            || value5.Name60 != value18.Name61
                                            || value5.Name62
                                                != value4)
                                        {
                                            throw new InvalidOperationException(
                                                "…7");
                                        }

                                        while (value25.Name63(value18))
                                        {
                                            long value28 =
                                                value20?.Name64() ?? 0;
                                            Name65.Name66(
                                                value18,
                                                value19,
                                                value25.Name67,
                                                value25.Name68,
                                                value25.Name69,
                                                Math.Max(
                                                    0,
                                                    value25.Name70
                                                        - value25.Name68),
                                                value4,
                                                value7);
                                            value12.Name71(
                                                Name65.Name72);
                                            value25.Name73(value18, Name65);
                                            value5.Name74(Name65);
                                            value20?.Name75(
                                                Name76.Name77,
                                                value28);
                                            try
                                            {
                                                value28 =
                                                    value20?.Name64() ?? 0;
                                                scoped Name19<
                                                    Name78>
                                                    value29;
                                                scoped Name19<ushort>
                                                    value30;
                                                scoped Name19<uint>
                                                    value31;
                                                scoped Name19<ulong>
                                                    value32;
                                                scoped Name19<ulong>
                                                    value33;
                                                scoped Name19<byte>
                                                    value34;
                                                scoped Name19<byte>
                                                    value35;
                                                scoped Name19<byte>
                                                    value36;
                                                Name79
                                                    .Name80(
                                                        value12,
                                                        value10,
                                                        Name65
                                                            .Name81,
                                                        Name65.Name82,
                                                        Name65.Name83,
                                                        Name65
                                                            .Name84,
                                                        Name65.Name85,
                                                        0,
                                                        0,
                                                        0,
                                                        Name65
                                                            .Name86,
                                                        out value29,
                                                        out value30,
                                                        out value31,
                                                        out value32,
                                                        out value33,
                                                        out value34,
                                                        out value35,
                                                        out value36);
                                                if (Name65.Name87)
                                                {
                                                    Name79.Name88(
                                                        value12,
                                                        value29,
                                                        value30,
                                                        value31,
                                                        value32,
                                                            Name65
                                                            .Name89);
                                                }

                                                value20?.Name75(
                                                    Name76
                                                        .Name90,
                                                    value28);
                                                value28 =
                                                    value20?.Name64() ?? 0;
                                                Name79.Name91(
                                                    value12,
                                                    value14,
                                                    value29,
                                                    Name65.Name92);
                                                value25.Name93(Name65);
                                                if (Name65.Name87)
                                                {
                                                    Name79.Name88(
                                                        value12,
                                                        value29,
                                                        value30,
                                                        value31,
                                                        value32,
                                                        Name65
                                                            .Name94);
                                                    value33.Name71(
                                                        Name65.Name95);
                                                }

                                                value20?.Name75(
                                                    Name76
                                                        .Name96,
                                                    value28);
                                            }
                                            finally
                                            {
                                                value28 =
                                                    value20?.Name64() ?? 0;
                                                value10.Name97();
                                                value20?.Name75(
                                                    Name76
                                                        .Name98,
                                                    value28);
                                            }

                                            try
                                            {
                                                value28 =
                                                    value20?.Name64() ?? 0;
                                                scoped Name19<Name99>
                                                    value37;
                                                scoped Name19<int>
                                                    value38;
                                                scoped Name19<Name100>
                                                    value39;
                                                scoped Name19<byte>
                                                    value40;
                                                Name79.Name101(
                                                    value14,
                                                    value10,
                                                    Name65.Name102,
                                                    Name65.Name103,
                                                    Name65.Name104,
                                                    0,
                                                    Name65.Name105,
                                                    out value37,
                                                    out value38,
                                                    out value39,
                                                    out value40);
                                                value20?.Name75(
                                                    Name76.Name106,
                                                    value28);
                                                value28 =
                                                    value20?.Name64() ?? 0;
                                                if (Name65.Name87)
                                                {
                                                    Name79.Name88(
                                                        value14,
                                                        value16,
                                                        value37,
                                                        value38,
                                                        value39,
                                                        Name65.Name107);
                                                }
                                                else
                                                {
                                                    Name65.Name108();
                                                }
                                                Name109(value25);
                                                value25.Name110(Name65);
                                                value20?.Name75(
                                                    Name76
                                                        .Name111,
                                                    value28);
                                            }
                                            finally
                                            {
                                                value28 =
                                                    value20?.Name64() ?? 0;
                                                value10.Name97();
                                                value20?.Name75(
                                                    Name76
                                                        .Name112,
                                                    value28);
                                            }

                                            value25.Name113 =
                                                Name57.Name114;
                                        }
                                    }
                                    catch (OutOfMemoryException value41)
                                    {
                                        value27 = Name51.Name115;
                                        value26 = value41;
                                    }
                                    catch (Name116 value42)
                                    {
                                        value27 = Name51.Name115;
                                        value26 = value42;
                                    }
                                    catch (InvalidDataException value43)
                                    {
                                        value27 = Name51.Name117;
                                        value26 = value43;
                                    }
                                    catch (Exception value44)
                                    {
                                        value27 = Name51.Name118;
                                        value26 = value44;
                                    }

                                    Name40
                                        value45 =
                                            value18.Name39 is null
                                                ? default
                                                : Name41(
                                                    value10.Name42());
                                    value19(new Name34(
                                        Name53,
                                        value18.Name54,
                                        Name55.Name119,
                                        value25.Name68,
                                        Name65.Name120,
                                        value25.Name113,
                                        value25.Name121));
                                    Name43 value46 = Name43.Name44();
                                    Name45 value47 = Name46.Name47();
                                    Name48[] value48 =
                                    [
                                        value10.Name49()
                                    ];
                                    List<Name122> value49 = Name123(
                                        value24,
                                        value48,
                                        [
                                            value25.Name124
                                        ]);
                                    Name125[] value50 =
                                        value25.Name67 is null
                                            ? []
                                            : value25.Name67.ToArray();
                                    string value51 = value25.Name67 is null
                                        ? string.Empty
                                        : Name26.Name126(
                                            value50);
                                    bool value53 = value27 == Name51.Name52
                                        && value25.Name68 != 0
                                        && (value25.Name67 is null
                                            || value25.Name67.Count == value25.Name68
                                            && value25.Name67.All(
                                                static value52 =>
                                                    value52.Name127))
                                        && value25.Name69
                                            >= value18.Name128;
                                    long value55 = value48.Sum(
                                        static value54 => value54.Name129);
                                    long value57 = value49.Sum(
                                        static value56 => value56.Name130);
                                    long value58 =
                                        Name65.Name120;
                                    long value59 =
                                        value20?.Name64() ?? 0;
                                    value10.Name97();
                                    Name131 value60 =
                                        Name132(
                                            value18,
                                            value25,
                                            value10,
                                            value5,
                                            value17);
                                    value20?.Name75(
                                        Name76.Name133,
                                        value59);
                                    Name40
                                        value61 =
                                            value18.Name39 is null
                                                ? default
                                                : Name41(
                                                    value10.Name42());
                                    Name134? value62 =
                                        Name135(
                                            value18,
                                            value20,
                                            value21,
                                            value45,
                                            value61);
                                    value2.Name136 = new Name137(
                                        Name53,
                                        value27,
                                        value18.Name54,
                                        value18.Name138,
                                        value18.Name139,
                                        value18.Name128,
                                        value25.Name69,
                                        Math.Max(
                                            0,
                                            value25.Name69
                                                - value18.Name128),
                                        value18.Name140,
                                        value25.Name68,
                                        value58,
                                        value25.Name141,
                                        value25.Name142,
                                        value25.Name142 == 0
                                            ? 0
                                            : value25.Name69
                                                / (double)value25.Name142,
                                        value18.Name36,
                                        value25.Name143,
                                        value25.Name124,
                                        value25.Name144,
                                        value25.Name113,
                                        value25.Name121,
                                        value53,
                                        value51,
                                        value50,
                                        value22,
                                        value46,
                                        Math.Max(
                                            0,
                                            value46.Name145 - value22.Name145),
                                        Math.Max(
                                            0,
                                            value46.Name146 - value22.Name146),
                                        Math.Max(
                                            0,
                                            value46.Name147 - value22.Name147),
                                        Math.Max(
                                            0,
                                            value46.Name148 - value22.Name148),
                                        Math.Max(
                                            0,
                                            value46.Name149
                                                - value22.Name149),
                                        value57,
                                        value55,
                                        0,
                                        Math.Max(
                                            0,
                                            value47.Name150
                                                - value23.Name150),
                                        Math.Max(
                                            0,
                                            value47.Name151
                                                - value23.Name151),
                                        Math.Max(
                                            0,
                                            value47.Name152
                                                - value23.Name152),
                                        value49,
                                        value26?.GetType().FullName,
                                        value26?.Message,
                                        value63: value60,
                                        value64: value62);
                                }
                                catch (Exception value65)
                                {
                                    value2.Name6 = value65;
                                }
                                finally
                                {
                                    value2.Name7();
                                }

                                if (!value1.MoveNext())   // <- MUST-NOT-FIRE here
                                {
                                    break;
                                }

                                value2 = value1.Current;
                            }
                        }
                    }
                    catch (Exception value66)
                    {
                        Name153 = value66;
                        Name1.Set();
                        while (Name3.TryTake(out Name2? value67))
                        {
                            value67.Name6 = value66;
                            value67.Name7();
                        }
                    }
                }
            // END_CITED
                    private const long Name14 = 128L;
                    private readonly Name187[] Name168 = default!;
                    private readonly Name175.Name191[] Name167 = default!;
                    private readonly Name175.Name157 Name65 = default!;
                    private readonly global::System.Collections.Concurrent.BlockingCollection<Name175.Name2> Name3 = default!;
                    private readonly global::System.Threading.ManualResetEventSlim Name1 = default!;
                    private global::System.Exception? Name153 = default!;
                    private long Name171;
                    public string Name53 { get; }
                    private void Name109(Name175.Name50 value155) { }
                    private static Name134? Name135(Name33 value156, Name38? value157, Name40 value158, Name40 value159, Name40 value160) { return default!; }
                    internal static Name40 Name41(Name179 value161) { return default!; }
                        private Name131 Name132(
                    Name33 value74,
                    Name50 value75,
                    Name15 value76,
                    Name8 value77,
                    long value78)
                {
                    value75.Name67?.Clear();
                    Name167.AsSpan().Clear();
                    Name168.AsSpan().Clear();
                    Name65.Name169();
                    Name48 value79 = value76.Name49();
                    long value80 = Math.Max(
                        0,
                        value79.Name170 - value78);
                    if (value80 != 0)
                    {
                        throw new InvalidOperationException(
                            "…1");
                    }

                    Name171++;
                    return new Name131(
                        Name53,
                        value74.Name172,
                        Name171,
                        0,
                        0,
                        0,
                        0,
                        0,
                        0,
                        0,
                        value80,
                        value79.Name129,
                        value78,
                        value77.Name173,
                        value79.Name174,
                        Name3.Count,
                        Name43.Name44());
                }
                        [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                private static Name8 Name9(
                    Name33 value68,
                    out int value69)
                {
                    long value70 = Math.Max(
                        1,
                        value68.Name139);
                    for (int value71 = value68.Name36;
                        value71 >= 1;
                        value71--)
                    {
                        Name8 value72 =
                            Name8.Name155(
                                value68,
                                value71);
                        if (value72.Name156 <= value70)
                        {
                            value69 = value71;
                            return value72;
                        }
                    }

                    throw new OutOfMemoryException(
                        "…4");
                }
                    private static global::System.Collections.Generic.List<Name122> Name123(Name48[] value162, Name48[] value163, global::System.Collections.Generic.IReadOnlyList<long> value164) { return default!; }
                    public void Dispose() { }
                    private unsafe partial class Name157
                    {
                        internal Name180<Name20> Name72 { get; }
                        internal Name181<Name20, Name78, ushort, uint, ulong, ulong, byte, byte, byte> Name86 { get; }
                        internal Name182<Name20, Name78, ushort, uint, ulong> Name89 { get; }
                        internal Name182<Name20, Name78, ushort, uint, ulong> Name94 { get; }
                        internal Name180<ulong> Name95 { get; }
                        internal Name183<Name20, Name24, Name78> Name92 { get; }
                        internal Name184<Name24, Name99, int, Name100, byte> Name105 { get; }
                        internal Name182<Name24, byte, Name99, int, Name100> Name107 { get; }
                        internal int Name158 { get; set; }
                        internal int Name85 { get; set; }
                        internal int Name104 { get; set; }
                        internal int Name81 { get; set; }
                        internal int Name82 { get; set; }
                        internal int Name83 { get; set; }
                        internal int Name84 { get; set; }
                        internal int Name102 { get; set; }
                        internal int Name103 { get; set; }
                        internal long Name120 { get; set; }
                        internal bool Name87 { get; }
                        internal void Name66(Name33 value165, global::System.Action<Name34> value166, global::System.Collections.Generic.List<Name125>? value167, int value168, long value169, int value170, int value171, long value172) { }
                        internal void Name169() { }
                        internal void Name108() { }
                    }
                    private unsafe readonly partial record struct Name191
                    {
                    }
                    private unsafe partial class Name2
                    {
                        internal Name33 Name4 { get; }
                        internal global::System.Action<Name34> Name35 { get; }
                        internal Name137 Name136 { get; set; }
                        internal global::System.Exception? Name6 { get; set; }
                        internal void Name7() { }
                    }
                    private unsafe partial class Name50
                    {
                        internal Name50(Name33 value173) { }
                        internal global::System.Collections.Generic.List<Name125>? Name67 { get; }
                        internal int Name70 { get; }
                        internal long Name69 { get; set; }
                        internal long Name141 { get; set; }
                        internal long Name142 { get; set; }
                        internal int Name143 { get; set; }
                        internal int Name121 { get; set; }
                        internal Name57 Name113 { get; set; }
                        internal int Name68 { get; set; }
                        internal long Name124 { get; set; }
                        internal int Name144 { get; set; }
                        internal bool Name63(Name33 value174) { return default!; }
                        internal void Name73(Name33 value175, Name175.Name157 value176) { }
                        internal void Name93(Name175.Name157 value177) { }
                        internal void Name110(Name175.Name157 value178) { }
                    }
                    private unsafe partial class Name8
                    {
                        internal int Name22 { get; set; }
                        internal int Name25 { get; set; }
                        internal int Name159 { get; set; }
                        internal int Name160 { get; set; }
                        internal int Name161 { get; set; }
                        internal int Name162 { get; set; }
                        internal int Name163 { get; set; }
                        internal long Name12 { get; set; }
                        internal int Name164 { get; set; }
                        internal int Name165 { get; set; }
                        internal int Name166 { get; set; }
                        internal bool Name59 { get; set; }
                        internal int Name60 { get; set; }
                        internal int Name62 { get; set; }
                        internal long Name173 { get; }
                        internal nuint Name17 { get; }
                        internal nuint Name18 { get; }
                        internal nuint Name11 { get; }
                        internal long Name156 { get; }
                        internal static Name175.Name8 Name155(Name33 value179, int value180) { return default!; }
                                internal void Name74(Name157 value73)
                    {
                        if (value73.Name158 > Name25
                            || value73.Name85 > Name159
                            || value73.Name81
                                > Name160
                            || value73.Name82
                                > Name161
                            || value73.Name83
                                > Name162
                            || value73.Name84
                                > Name163
                            || value73.Name102 > Name164
                            || value73.Name103 > Name165
                            || value73.Name104 > Name166)
                        {
                            throw new InvalidOperationException(
                                $"…1"
                                + $"{value73.Name158}…2{Name25}…3"
                                + $"{value73.Name85}…4{Name159}…5"
                                + $"{value73.Name81}…6"
                                + $"{Name160}…7"
                                + $"{value73.Name82}…8"
                                + $"{Name161}…9"
                                + $"{value73.Name83}…10"
                                + $"{Name162}…11"
                                + $"{value73.Name84}…12"
                                + $"{Name163}…13"
                                + $"{value73.Name102}…14"
                                + $"{Name164}…15"
                                + $"{value73.Name103}…16"
                                + $"{Name165}…17"
                                + $"{value73.Name104}…18"
                                + $"{Name166}…19");
                        }
                    }
                    }
                }
                public unsafe delegate void Name176<TParam2>(scoped Name177<TParam2> value181);
                public unsafe readonly ref partial struct Name177<TParam3>
                {
                    public void Name28(scoped global::System.ReadOnlySpan<TParam3> value182) { }
                    public void Name23(TParam3 value183) { }
                }
                public unsafe readonly partial record struct Name178
                {
                }
                public unsafe readonly partial record struct Name179
                {
                }
                public unsafe delegate void Name180<TParam4>(scoped Name188<TParam4> value184);
                public unsafe delegate void Name181<TParam5, TParam6, TParam7, TParam8, TParam9, TParam10, TParam11, TParam12, TParam13>(scoped Name188<TParam5> value185, scoped global::System.Span<TParam6> value186, scoped global::System.Span<TParam7> value187, scoped global::System.Span<TParam8> value188, scoped global::System.Span<TParam9> value189, scoped global::System.Span<TParam10> value190, scoped global::System.Span<TParam11> value191, scoped global::System.Span<TParam12> value192, scoped global::System.Span<TParam13> value193) where TParam6 : unmanaged where TParam7 : unmanaged where TParam8 : unmanaged where TParam9 : unmanaged where TParam10 : unmanaged where TParam11 : unmanaged where TParam12 : unmanaged where TParam13 : unmanaged;
                public unsafe delegate void Name182<TParam14, TParam15, TParam16, TParam17, TParam18>(scoped Name188<TParam14> value194, scoped Name188<TParam15> value195, scoped Name188<TParam16> value196, scoped Name188<TParam17> value197, scoped Name188<TParam18> value198);
                public unsafe delegate void Name183<TParam19, TParam20, TParam21>(scoped Name188<TParam19> value199, scoped Name188<TParam20> value200, scoped Name188<TParam21> value201);
                public unsafe delegate void Name184<TParam22, TParam23, TParam24, TParam25, TParam26>(scoped Name188<TParam22> value202, scoped global::System.Span<TParam23> value203, scoped global::System.Span<TParam24> value204, scoped global::System.Span<TParam25> value205, scoped global::System.Span<TParam26> value206) where TParam23 : unmanaged where TParam24 : unmanaged where TParam25 : unmanaged where TParam26 : unmanaged;
                public enum Name185
                {
                    Name192 = 0,
                    Name193 = 1,
                }
                public unsafe readonly partial record struct Name186
                {
                }
                public unsafe readonly partial record struct Name187
                {
                }
                public unsafe readonly ref partial struct Name188<TParam27>
                {
                }
                public unsafe partial class Name189 : global::System.InvalidOperationException
                {
                    internal Name189(string value207, string value208, long value209, long value210, string value211, int value212, long value213, Name190 value214, global::System.Exception? value215 = default, int value216 = 0, int value217 = 0) { }
                }
                public unsafe readonly ref partial struct Name19<TParam28> where TParam28 : unmanaged
                {
                    public void Name71(Name180<TParam28> value218) { }
                }
                public enum Name190
                {
                    Name194 = 0,
                    Name195 = 1,
                    Name196 = 2,
                    Name197 = 3,
                    Name198 = 4,
                    Name199 = 5,
                    Name200 = 6,
                }
                public unsafe partial struct Name20
                {
                }
                public unsafe readonly partial record struct Name24
                {
                }
                public static unsafe partial class Name26
                {
                    public const int Name37 = 20;
                    public static int Name27 { get; }
                    public static global::System.ReadOnlySpan<byte> Name29 { get => default!; }
                    public static string Name126(global::System.Collections.Generic.IReadOnlyList<Name125> value219) { return default!; }
                }
                public static unsafe partial class Name30
                {
                    public static readonly int Name31;
                    public static readonly int Name32;
                }
                public unsafe readonly partial record struct Name33
                {
                    public int Name54 { get; init; }
                    public long Name139 { get; init; }
                    public long Name128 { get; init; }
                    public double Name140 { get; init; }
                    public int Name61 { get; init; }
                    public int Name36 { get; init; }
                    public bool Name5 { get; init; }
                    public Name185 Name138 { get; init; }
                    public long Name172 { get; init; }
                    public Name178? Name39 { get; init; }
                }
                public unsafe readonly partial record struct Name34
                {
                    public Name34(string value220, int value221, Name55 value222, int value223, long value224, Name57 value225, int value226) { }
                }
                public unsafe partial class Name38
                {
                    public long Name64() { return default!; }
                    public void Name75(Name76 value227, long value228) { }
                    public Name38() { }
                }
                public unsafe readonly partial record struct Name40
                {
                }
                public unsafe readonly partial record struct Name43
                {
                    public long Name145 { get; init; }
                    public int Name146 { get; init; }
                    public int Name147 { get; init; }
                    public int Name148 { get; init; }
                    public double Name149 { get; init; }
                    public static Name43 Name44() { return default!; }
                }
                public unsafe readonly partial record struct Name45
                {
                    public long Name150 { get; init; }
                    public long Name151 { get; init; }
                    public long Name152 { get; init; }
                }
                public static unsafe partial class Name46
                {
                    public static Name45 Name47() { return default!; }
                }
                public unsafe readonly partial record struct Name48
                {
                    public long Name174 { get; init; }
                    public long Name170 { get; init; }
                    public long Name129 { get; init; }
                }
                public enum Name51
                {
                    Name52 = 0,
                    Name201 = 1,
                    Name115 = 2,
                    Name117 = 3,
                    Name118 = 4,
                    Name202 = 5,
                }
                public enum Name55
                {
                    Name56 = 0,
                    Name203 = 1,
                    Name119 = 2,
                }
                public enum Name57
                {
                    Name58 = 0,
                    Name204 = 1,
                    Name205 = 2,
                    Name206 = 3,
                    Name207 = 4,
                    Name208 = 5,
                    Name114 = 6,
                }
                public enum Name76
                {
                    Name77 = 0,
                    Name90 = 1,
                    Name96 = 2,
                    Name98 = 3,
                    Name106 = 4,
                    Name111 = 5,
                    Name112 = 6,
                    Name133 = 7,
                }
                public unsafe readonly partial record struct Name78
                {
                }
                public static unsafe partial class Name79
                {
                    public static void Name91<TParam29, TParam30, TParam31>(scoped Name19<TParam29> value229, scoped Name19<TParam30> value230, scoped Name19<TParam31> value231, Name183<TParam29, TParam30, TParam31> value232) where TParam29 : unmanaged where TParam30 : unmanaged where TParam31 : unmanaged { }
                    public static void Name88<TParam32, TParam33, TParam34, TParam35, TParam36>(scoped Name19<TParam32> value233, scoped Name19<TParam33> value234, scoped Name19<TParam34> value235, scoped Name19<TParam35> value236, scoped Name19<TParam36> value237, Name182<TParam32, TParam33, TParam34, TParam35, TParam36> value238) where TParam32 : unmanaged where TParam33 : unmanaged where TParam34 : unmanaged where TParam35 : unmanaged where TParam36 : unmanaged { }
                    public static void Name101<TParam37, TParam38, TParam39, TParam40, TParam41>(scoped Name19<TParam37> value239, Name15 value240, int value241, int value242, int value243, int value244, Name184<TParam37, TParam38, TParam39, TParam40, TParam41> value245, scoped out Name19<TParam38> value246, scoped out Name19<TParam39> value247, scoped out Name19<TParam40> value248, scoped out Name19<TParam41> value249) where TParam37 : unmanaged where TParam38 : unmanaged where TParam39 : unmanaged where TParam40 : unmanaged where TParam41 : unmanaged { value246 = default!; value247 = default!; value248 = default!; value249 = default!; }
                    public static void Name80<TParam42, TParam43, TParam44, TParam45, TParam46, TParam47, TParam48, TParam49, TParam50>(scoped Name19<TParam42> value250, Name15 value251, int value252, int value253, int value254, int value255, int value256, int value257, int value258, int value259, Name181<TParam42, TParam43, TParam44, TParam45, TParam46, TParam47, TParam48, TParam49, TParam50> value260, scoped out Name19<TParam43> value261, scoped out Name19<TParam44> value262, scoped out Name19<TParam45> value263, scoped out Name19<TParam46> value264, scoped out Name19<TParam47> value265, scoped out Name19<TParam48> value266, scoped out Name19<TParam49> value267, scoped out Name19<TParam50> value268) where TParam42 : unmanaged where TParam43 : unmanaged where TParam44 : unmanaged where TParam45 : unmanaged where TParam46 : unmanaged where TParam47 : unmanaged where TParam48 : unmanaged where TParam49 : unmanaged where TParam50 : unmanaged { value261 = default!; value262 = default!; value263 = default!; value264 = default!; value265 = default!; value266 = default!; value267 = default!; value268 = default!; }
                }
                public unsafe readonly partial record struct Name99
                {
                }
            }

            """";

        private const string Source0962 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0962
            {
                public unsafe readonly ref partial struct Name1<TParam1>
                {
                    public global::System.Span<TParam1> Name3() { return default!; }
                }
                public static unsafe partial class Name13
                {
                    public const int Name17 = 8;
                    public const int Name14 = 32768;
                }
                public unsafe readonly partial record struct Name15
                {
                }
                public unsafe readonly partial record struct Name18
                {
                    public int Name26 { get; init; }
                    public int Name32 { get; init; }
                    public int Name34 { get; init; }
                    public int Name36 { get; init; }
                    public int Name38 { get; init; }
                    public int Name24 { get; }
                    public int Name28 { get; }
                    public int Name40 { get; }
                    public int Name42 { get; }
                    public int Name30 { get; }
                }
                public static unsafe partial class Name19
                {
                    public static long Name22(Name18 value19) { return default!; }
                    public static Name18 Name20(int value20, int value21, global::System.Span<Name2> value22, global::System.Span<Name15> value23) { return default!; }
                }
                public unsafe partial struct Name2
                {
                }
                internal unsafe partial class Name49
                {
                    public void Dispose() { }
                    private unsafe readonly partial record struct Name47
                    {
                        public Name47(int value24, Name18 value25, long value26, int value27, int value28, int value29, int value30, int value31, int value32, int value33, int value34, int value35, long value36, string value37 = "…", string value38 = "…", Name51 value39 = default, Name52 value40 = default) { }
                    }
                    private unsafe partial class Name53
                    {
            // BEGIN_CITED
                    private void Name48(scoped Name1<Name2> value1)
                    {
                        Span<Name2> value2 = value1.Name3();
                        while (Name4 < Name5
                            && (Name6 + Name7
                                    < Name8.Name9
                                || Name4 < Name10))
                        {
                            int value3 = Name8.Name11(
                                checked(Name12 + Name4));
                            Span<Name2> value4 = value2.Slice(
                                checked(Name4 * Name13.Name14),
                                Name13.Name14);
                            Span<Name15> value5 = Name16.AsSpan(
                                checked(Name4 * Name13.Name17),
                                Name13.Name17);
                            Name18 value6 = Name19.Name20(
                                Name8.Name21,
                                value3,
                                value4,
                                value5);
                            long value7 =
                                Name19.Name22(value6);
                            int value8 = checked(
                                Name23 + Math.Max(1, value6.Name24));
                            int value9 = checked(
                                Name25
                                + value6.Name26);
                            int value10 = checked(
                                Name27 + Math.Max(1, value6.Name28));
                            int value11 = checked(
                                Name29 + Math.Max(1, value6.Name30));
                            int value12 = checked(
                                Name31
                                + value6.Name32);
                            int value13 = checked(
                                Name33 + value6.Name34);
                            int value14 = checked(
                                Name35 + value6.Name36);
                            int value15 = checked(
                                Name37
                                + value6.Name38);
                            int value16 = checked(
                                Name39 + value6.Name40);
                            int value17 = checked(
                                Name41 + value6.Name42);
                            long value18 = checked(
                                Name43
                                + Name44(
                                    value12,
                                    value13,
                                    value14,
                                    value15,
                                    value9));
                            if (Name4 != 0   // <- MUST-NOT-FIRE here
                                && Name45 != 0
                                && value18 > Name45)
                            {
                                break;
                            }

                            Name46[Name4] = new Name47(
                                value3,
                                value6,
                                value7,
                                Name23,
                                Name25,
                                Name27,
                                Name39,
                                Name41,
                                Name31,
                                Name33,
                                Name35,
                                Name37,
                                checked(Name6 + Name7 + value7));
                            Name23 = value8;
                            Name25 = value9;
                            Name27 = value10;
                            Name29 = value11;
                            Name31 = value12;
                            Name33 = value13;
                            Name35 = value14;
                            Name37 = value15;
                            Name39 = value16;
                            Name41 = value17;
                            Name7 = checked(Name7 + value7);
                            Name4++;
                        }
                    }
            // END_CITED
                        internal const long Name43 = 4096L;
                        private readonly Name15[] Name16 = default!;
                        private readonly Name49.Name47[] Name46 = default!;
                        private Name50 Name8;
                        private int Name12;
                        private long Name6;
                        private int Name10;
                        private int Name5;
                        private long Name45;
                        internal int Name4 { get; set; }
                        internal long Name7 { get; set; }
                        internal int Name23 { get; set; }
                        internal int Name25 { get; set; }
                        internal int Name27 { get; set; }
                        internal int Name29 { get; set; }
                        internal int Name31 { get; set; }
                        internal int Name33 { get; set; }
                        internal int Name35 { get; set; }
                        internal int Name37 { get; set; }
                        internal int Name39 { get; set; }
                        internal int Name41 { get; set; }
                        private static long Name44(int value41, int value42, int value43, int value44, int value45) { return default!; }
                    }
                }
                public unsafe readonly partial record struct Name50
                {
                    public long Name9 { get; init; }
                    public int Name21 { get; init; }
                    public int Name11(int value46) { return default!; }
                }
                public unsafe readonly partial record struct Name51
                {
                }
                public unsafe readonly partial record struct Name52
                {
                }
            }

            """";

        private const string Source0963 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0963
            {
                public unsafe readonly partial record struct Name1
                {
                    private readonly Name163? value124;
                    private readonly Name166? value125;
                    public Name1(string value145, Name19 value146, int value147, Name203 value148, long value149, long value150, long value151, long value152, double value153, int value154, long value155, long value156, long value157, double value158, int value159, int value160, long value161, int value162, Name17 value163, int value164, bool value165, string value166, global::System.Collections.Generic.IReadOnlyList<Name15> value167, Name10 value168, Name10 value169, long value170, int value171, int value172, int value173, double value174, long value175, long value176, long value177, long value178, long value179, long value180, global::System.Collections.Generic.IReadOnlyList<Name204>? value181, string? value182 = default, string? value183 = default, int value184 = 1, global::System.Collections.Generic.IReadOnlyList<long>? value185 = default, global::System.Collections.Generic.IReadOnlyList<Name205>? value186 = default, Name163? value124 = default, Name166? value125 = default) { }
                }
                public unsafe readonly partial record struct Name10
                {
                    public long Name171 { get; init; }
                    public int Name172 { get; init; }
                    public int Name173 { get; init; }
                    public int Name174 { get; init; }
                    public double Name175 { get; init; }
                    public static Name10 Name11() { return default!; }
                }
                public unsafe ref partial struct Name121
                {
                    public Name121(global::System.Span<Name39> value187, global::System.Span<Name40> value188, global::System.Span<Name41> value189, global::System.Span<Name42> value190, global::System.Span<Name43> value191) { }
                    public global::System.Span<Name39> Name183 { get => default!; }
                    public global::System.Span<Name40> Name184 { get => default!; }
                    public global::System.Span<Name41> Name185 { get => default!; }
                    public global::System.Span<Name42> Name186 { get => default!; }
                    public global::System.Span<Name43> Name187 { get => default!; }
                    public long Name188 { get; }
                    public Name121 Name124(Name202 value192, int value193, int value194, int value195, int value196, int value197, bool value96) { return default!; }
                }
                public unsafe readonly partial record struct Name138
                {
                }
                public unsafe readonly partial record struct Name15
                {
                    public bool Name161 { get; init; }
                }
                public unsafe readonly partial record struct Name163
                {
                    public Name163(string value198, long value199, long value200, int value201, int value202, int value203, int value204, long value205, long value206, long value207, long value208, long value209, long value210, long value211, long value212, int value213, Name10 value214) { }
                }
                public unsafe readonly partial record struct Name166
                {
                }
                public enum Name17
                {
                    Name18 = 0,
                    Name44 = 1,
                    Name112 = 2,
                    Name146 = 3,
                    Name150 = 4,
                    Name206 = 5,
                    Name155 = 6,
                }
                public enum Name19
                {
                    Name20 = 0,
                    Name207 = 1,
                    Name156 = 2,
                    Name157 = 3,
                    Name158 = 4,
                    Name208 = 5,
                }
                public unsafe readonly partial record struct Name2
                {
                    public int Name24 { get; init; }
                    public long Name169 { get; init; }
                    public long Name162 { get; init; }
                    public double Name170 { get; init; }
                    public int Name51 { get; init; }
                    public int Name7 { get; init; }
                    public bool Name21 { get; init; }
                    public Name203 Name168 { get; init; }
                    public long Name195 { get; init; }
                    public Name201? Name6 { get; init; }
                    public bool Name22 { get; }
                    public int Name16 { get; }
                    public bool Name4 { get; }
                    public bool Name27(int value215, long value216, int value217) { return default!; }
                    public int Name45(int value218) { return default!; }
                }
                internal unsafe partial class Name200
                {
            // BEGIN_CITED
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                public Name1 Name176(
                    Name2 value1,
                    Action<Name3> value2)
                {
                    bool value3 =
                        value1.Name4;
                    Name5? value4 =
                        value1.Name6 is null
                            ? null
                            : new Name5();
                    if (value1.Name7 > Name8.Name9)
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(value1),
                            $"…4"
                            + $"{Name8.Name9}…5");
                    }

                    Name10 value5 = Name10.Name11();
                    Name12 value6 = Name13(
                        value1,
                        value5);
                    UnmanagedMemoryStream value7 =
                        Name14
                        ?? throw new InvalidOperationException(
                            "…6");
                    List<Name15>? value8 = value3
                        ? new List<Name15>(
                            value1.Name16)
                        : null;
                    long value9 = 0;
                    long value10 = 0;
                    long value11 = 0;
                    long value12 = 0;
                    int value13 = 0;
                    int value14 = -1;
                    Name17 value15 = Name17.Name18;
                    Exception? value16 = null;
                    Name19 value17 = Name19.Name20;
                    int value18 =
                        value1.Name21
                            && !value1.Name22
                        ? value1.Name7
                        : 0;
                    int value19 = 0;
                    int value20 = 0;

                    value2(new Name3(
                        Name23,
                        value1.Name24,
                        Name25.Name26,
                        0,
                        0,
                        Name17.Name18,
                        -1));
                    try
                    {
                        while (value1.Name27(
                            value19,
                            value9,
                            value18))
                        {
                            long value21 =
                                value4?.Name28() ?? 0;
                            Name29[] value22 = Name30.Name31(
                                checked(
                                    value6.Name32
                                    * Name33.Name34));
                            Name35[]? value23 = null;
                            ulong[]? value24 = null;
                            Name36[]? value25 = null;
                            ushort[]? value26 = null;
                            uint[]? value27 = null;
                            ulong[]? value28 = null;
                            Name37[]? value29 = null;
                            int[]? value30 = null;
                            Name38[]? value31 = null;
                            Name39[]? value32 = null;
                            Name40[]? value33 = null;
                            Name41[]? value34 = null;
                            Name42[]? value35 = null;
                            Name43[]? value36 = null;
                            try
                            {
                                int value37 = 0;
                                int value38 = 0;
                                int value39 = 0;
                                int value40 = 0;
                                int value41 = 0;
                                int value42 = 0;
                                int value43 = 0;
                                int value44 = 0;
                                int value45 = 0;
                                int value46 = 0;
                                int value47 = 0;
                                int value48 = 0;
                                int value49 = 0;
                                int value50 = 0;
                                int value51 = 0;
                                int value52 = 0;
                                long value53 = 0;
                                long value54 = 0;
                                value15 = Name17.Name44;
                                while (value37 < value6.Name32
                                    && value1.Name27(
                                        value19,
                                        value9,
                                        value18))
                                {
                                    int value55 =
                                        value1.Name45(value19);
                                    Span<Name29> value56 = value22.AsSpan(
                                        checked(value37 * Name33.Name34),
                                        Name33.Name34);
                                    Span<Name46> value57 = Name47.AsSpan(
                                        checked(value37 * Name33.Name48),
                                        Name33.Name48);
                                    Name49 value58 = Name8.Name50(
                                        value1.Name51,
                                        value55,
                                        value56,
                                        value57);
                                    long value59 =
                                        Name8.Name52(value58);
                                    int value60 = checked(
                                        value38 + Math.Max(1, value58.Name53));
                                    int value61 = checked(
                                        value39
                                        + Math.Max(1, value58.Name54));
                                    int value62 = checked(
                                        value40 + Math.Max(1, value58.Name55));
                                    int value63 = checked(
                                        value41
                                        + Math.Max(1, value58.Name56));
                                    int value64 = checked(
                                        value42
                                        + value58.Name57);
                                    int value65 = checked(
                                        value43 + value58.Name58);
                                    int value66 = checked(
                                        value44 + value58.Name59);
                                    int value67 = checked(
                                        value45
                                        + value58.Name60);
                                    int value68 = checked(
                                        value46 + value58.Name61);
                                    int value69 = checked(
                                        value47 + value58.Name62);
                                    int value70 = checked(
                                        value48
                                        + value58.Name63.Name64);
                                    int value71 = checked(
                                        value49
                                        + value58.Name63.Name65);
                                    int value72 = checked(
                                        value50
                                        + value58.Name63.Name66);
                                    int value73 = checked(
                                        value51
                                        + value58.Name63.Name67);
                                    int value74 = checked(
                                        value52
                                        + value58.Name63.Name68);
                                    long value75 =
                                        Name69(
                                            value65,
                                            value66,
                                            value67);
                                    long value76 =
                                        Name70(
                                            value68,
                                            value69,
                                            value62,
                                            value70,
                                            value71,
                                            value72,
                                            value73,
                                            value74);
                                    if (value37 != 0   // <- MUST-NOT-FIRE here
                                        && !Name71(
                                            value6.Name72,
                                            value75,
                                            value76))
                                    {
                                        break;
                                    }

                                    Name73[value37] = new Name74(
                                        value55,
                                        value58,
                                        value59,
                                        value38,
                                        value39,
                                        value40,
                                        value46,
                                        value47,
                                        value48,
                                        value49,
                                        value50,
                                        value51,
                                        value52,
                                        value42,
                                        value43,
                                        value44,
                                        value45,
                                        checked(value9 + value59));
                                    value38 = value60;
                                    value39 = value61;
                                    value40 = value62;
                                    value41 = value63;
                                    value42 =
                                        value64;
                                    value43 = value65;
                                    value44 = value66;
                                    value45 =
                                        value67;
                                    value46 = value68;
                                    value47 = value69;
                                    value48 = value70;
                                    value49 = value71;
                                    value50 = value72;
                                    value51 = value73;
                                    value52 = value74;
                                    value53 =
                                        value75;
                                    value54 =
                                        value76;
                                    value9 = checked(value9 + value59);
                                    value11 = checked(
                                        value11 + Name8.Name75);
                                    value19++;
                                    value37++;
                                    value14 = value55;
                                }

                                value4?.Name76(
                                    Name77.Name78,
                                    value21);
                                value21 =
                                    value4?.Name28() ?? 0;
                                value13 = Math.Max(value13, value37);
                                value25 = Name79.Name31(
                                    value42);
                                Name80.Name81(
                                    value53);
                                value26 = Name82(
                                    Name83,
                                    value43);
                                value27 = Name82(
                                    Name84,
                                    value44);
                                value28 = Name82(
                                    Name85,
                                    value45);
                                value24 = Name86.Name31(Math.Max(1, value39));
                                Name80.Name87();
                                for (int value77 = 0;
                                    value77 < value37;
                                    value77++)
                                {
                                    Name74 value78 = Name73[value77];
                                    ReadOnlySpan<Name29> value79 = value22.AsSpan(
                                        checked(
                                            value77
                                            * Name33.Name34),
                                        Name33.Name34);
                                    ReadOnlySpan<Name46> value80 =
                                        Name47.AsSpan(
                                            checked(
                                                value77
                                                * Name33.Name48),
                                            Name33.Name48);
                                    Span<Name36> value81 =
                                        value25.AsSpan(
                                            value78.Name88,
                                            value78.Name89.Name57);
                                    Name8.Name90(
                                        value79,
                                        value80,
                                        value81,
                                        Name91(
                                            value26,
                                            value78.Name92,
                                            value78.Name89.Name58),
                                        Name91(
                                            value27,
                                            value78.Name93,
                                            value78.Name89.Name59),
                                        Name91(
                                            value28,
                                            value78.Name94,
                                            value78.Name89.Name60),
                                        value24.AsSpan(
                                            value78.Name95,
                                            value78.Name89.Name54));
                                }

                                value4?.Name76(
                                    Name77.Name96,
                                    value21);
                                value21 =
                                    value4?.Name28() ?? 0;
                                value23 = Name97.Name31(Math.Max(1, value38));
                                for (int value82 = 0; value82 < value37; value82++)
                                {
                                    Name74 value83 = Name73[value82];
                                    Span<Name29> value84 = value22.AsSpan(
                                        checked(value82 * Name33.Name34),
                                        Name33.Name34);
                                    Name8.Name98(
                                        value84,
                                        value25.AsSpan(
                                            value83.Name88,
                                            value83.Name89.Name57),
                                        value83.Name89,
                                        value23.AsSpan(
                                            value83.Name99,
                                            Math.Max(1, value83.Name89.Name53)));
                                }

                                value12 = Math.Max(
                                    value12,
                                    checked(
                                        (long)value37
                                            * Name33.Name34
                                            * Name33.Name100
                                        + (long)value38 * Name33.Name101
                                        + (long)value39 * sizeof(ulong)
                                        + (long)value42
                                            * Name33.Name102
                                        + (long)value43 * sizeof(ushort)
                                        + (long)value44 * sizeof(uint)
                                        + (long)value45 * sizeof(ulong)));
                                if (value3)
                                {
                                    for (int value85 = 0;
                                        value85 < value37;
                                        value85++)
                                    {
                                        Name74 value86 = Name73[value85];
                                        string value87 =
                                            Name103(
                                                value86,
                                                value85,
                                                value22,
                                                value25,
                                                value26,
                                                value27,
                                                value28);
                                        Name73[value85] = value86 with
                                        {
                                            Name104 =
                                                value87,
                                            Name105 =
                                                Name8
                                                    .Name106(
                                                        value86.Name107,
                                                        value24.AsSpan(
                                                            value86.Name95,
                                                            value86.Name89
                                                                .Name54))
                                        };
                                    }
                                }

                                value4?.Name76(
                                    Name77.Name108,
                                    value21);
                                value21 =
                                    value4?.Name28() ?? 0;
                                Name109(Name83, value26);
                                value26 = null;
                                Name109(Name84, value27);
                                value27 = null;
                                Name109(Name85, value28);
                                value28 = null;
                                Name86.Name110(value24, value88: false);
                                value24 = null;
                                Name79.Name110(
                                    value25,
                                    value88: false);
                                value25 = null;

                                value4?.Name76(
                                    Name77.Name111,
                                    value21);
                                value21 =
                                    value4?.Name28() ?? 0;
                                value15 = Name17.Name112;
                                Name80.Name81(
                                    value54);
                                value29 = Name82(
                                    Name113,
                                    value46);
                                value30 = Name82(
                                    Name114,
                                    value47);
                                value31 = Name82(
                                    Name115,
                                    value40);
                                value32 = Name82(
                                    Name116,
                                    value48);
                                value33 = Name82(
                                    Name117,
                                    value49);
                                value34 = Name82(
                                    Name118,
                                    value50);
                                value35 = Name82(
                                    Name119,
                                    value51);
                                value36 = Name82(
                                    Name120,
                                    value52);
                                Name80.Name87();
                                Name121 value89 = new(
                                    Name91(value32, 0, value48),
                                    Name91(value33, 0, value49),
                                    Name91(value34, 0, value50),
                                    Name91(value35, 0, value51),
                                    Name91(value36, 0, value52));
                                for (int value90 = 0;
                                    value90 < value37;
                                    value90++)
                                {
                                    Name74 value91 = Name73[value90];
                                    Name49 value92 = value91.Name89;
                                    Span<Name35> value93 = value23.AsSpan(
                                        value91.Name99,
                                        Math.Max(1, value92.Name53));
                                    Span<Name37> value94 = Name91(
                                        value29,
                                        value91.Name122,
                                        value92.Name61);
                                    Span<int> value95 = Name91(
                                        value30,
                                        value91.Name123,
                                        value92.Name62);
                                    Name121 value97 = value89.Name124(
                                        value92.Name63,
                                        value91.Name125,
                                        value91.Name126,
                                        value91.Name127,
                                        value91.Name128,
                                        value91.Name129,
                                        value96: true);
                                    Name121 value98 = value89.Name124(
                                        value92.Name63,
                                        value91.Name125,
                                        value91.Name126,
                                        value91.Name127,
                                        value91.Name128,
                                        value91.Name129,
                                        value96: false);
                                    int value99 = checked(
                                        value92.Name130
                                        * Name33.Name131);
                                    int value100 = checked(
                                        value92.Name130
                                        * Name33.Name132);
                                    _ = Name8.Name133(
                                        value1.Name51,
                                        value93.Slice(
                                            0,
                                            value92.Name134),
                                        value94.Slice(
                                            0,
                                            value99),
                                        value95.Slice(
                                            0,
                                            value100),
                                        Name91(
                                            value31,
                                            value91.Name135,
                                            value92.Name130),
                                        value97);
                                    _ = Name8.Name133(
                                        value1.Name51,
                                        value93.Slice(
                                            value92.Name134,
                                            value92.Name136),
                                        value94.Slice(
                                            value99,
                                            value92.Name61
                                            - value99),
                                        value95.Slice(
                                            value100,
                                            value92.Name62
                                            - value100),
                                        Name91(
                                            value31,
                                            checked(
                                                value91.Name135
                                                + value92.Name130),
                                            value92.Name137),
                                        value98);
                                    if (value3)
                                    {
                                        Name138 value101 =
                                            Name8.Name139(value92);
                                        Name73[value90] = value91 with
                                        {
                                            Name140 = value101,
                                            Name141 = Name142(
                                                value91,
                                                value101)
                                        };
                                    }
                                    value12 = Math.Max(
                                        value12,
                                        checked(
                                            (long)value37
                                                * Name33.Name34
                                                * Name33.Name100
                                            + (long)value38
                                                * Name33.Name101
                                            + (long)value46
                                                * Name33.Name143
                                            + (long)value47
                                                * Name33.Name144
                                            + (long)value40
                                                * Name33.Name145
                                            + value41));
                                    value15 = Name17.Name146;
                                }

                                value4?.Name76(
                                    Name77.Name147,
                                    value21);
                                value21 =
                                    value4?.Name28() ?? 0;
                                Name148(
                                    value7,
                                    value89);
                                if (value3)
                                {
                                    Name149(
                                        value7,
                                        value89);
                                }

                                value15 = Name17.Name150;
                                for (int value102 = 0; value102 < value37; value102++)
                                {
                                    Name74 value103 = Name73[value102];
                                    if (value3)
                                    {
                                        Name49 value104 = value103.Name89;
                                        Span<Name35> value105 = Name91(
                                            value23,
                                            value103.Name99,
                                            Math.Max(1, value104.Name53));
                                        int value106 = checked(
                                            value104.Name130
                                            * Name33.Name131);
                                        int value107 = checked(
                                            value104.Name130
                                            * Name33.Name132);
                                        Span<Name37> value108 = Name91(
                                            value29,
                                            value103.Name122,
                                            value104.Name61);
                                        Span<int> value109 = Name91(
                                            value30,
                                            value103.Name123,
                                            value104.Name62);
                                        Name121 value110 = value89.Name124(
                                            value104.Name63,
                                            value103.Name125,
                                            value103.Name126,
                                            value103.Name127,
                                            value103.Name128,
                                            value103.Name129,
                                            value96: true);
                                        Name121 value111 =
                                            value89.Name124(
                                                value104.Name63,
                                                value103.Name125,
                                                value103.Name126,
                                                value103.Name127,
                                                value103.Name128,
                                                value103.Name129,
                                                value96: false);
                                        Name138 value112 =
                                            Name8.Name151(
                                                value103.Name140,
                                                value1.Name51,
                                                value105.Slice(
                                                    0,
                                                    value104.Name134),
                                                value108.Slice(
                                                    0,
                                                    value106),
                                                value109.Slice(
                                                    0,
                                                    value107),
                                                Name91(
                                                    value31,
                                                    value103.Name135,
                                                    value104.Name130),
                                                value105.Slice(
                                                    value104.Name134,
                                                    value104.Name136),
                                                value108.Slice(
                                                    value106,
                                                    value104.Name61
                                                    - value106),
                                                value109.Slice(
                                                    value107,
                                                    value104.Name62
                                                    - value107),
                                                Name91(
                                                    value31,
                                                    checked(
                                                        value103.Name135
                                                        + value104.Name130),
                                                    value104.Name137),
                                                value110,
                                                value111);
                                        Name73[value102] = value103 with
                                        {
                                            Name140 = value112,
                                            Name141 = Name142(value103, value112)
                                        };
                                        value103 = Name73[value102];
                                    }

                                    if (value3)
                                    {
                                        value8!.Add(value103.Name141);
                                    }

                                    value10 = checked(
                                        value10 + value103.Name152);
                                    Name73[value102] = default;
                                }

                                value4?.Name76(
                                    Name77.Name153,
                                    value21);
                                value21 =
                                    value4?.Name28() ?? 0;
                                Name109(Name113, value29);
                                value29 = null;
                                Name109(Name114, value30);
                                value30 = null;
                                Name109(Name115, value31);
                                value31 = null;
                                Name109(Name116, value32);
                                value32 = null;
                                Name109(Name117, value33);
                                value33 = null;
                                Name109(Name118, value34);
                                value34 = null;
                                Name109(Name119, value35);
                                value35 = null;
                                Name109(Name120, value36);
                                value36 = null;
                                Name97.Name110(value23, value88: false);
                                value23 = null;
                                Name30.Name110(value22, value88: false);
                                value22 = [];
                                value4?.Name76(
                                    Name77.Name154,
                                    value21);
                                value15 = Name17.Name155;
                                if (value37 < value1.Name7
                                    && value1.Name27(
                                        value19,
                                        value9,
                                        value18))
                                {
                                    value20++;
                                }
                            }
                            finally
                            {
                                if (value22.Length != 0)
                                {
                                    Name30.Name110(value22, value88: false);
                                }

                                if (value23 is not null)
                                {
                                    Name97.Name110(value23, value88: false);
                                }

                                if (value24 is not null)
                                {
                                    Name86.Name110(value24, value88: false);
                                }

                                if (value25 is not null)
                                {
                                    Name79.Name110(
                                        value25,
                                        value88: false);
                                }

                                Name109(Name83, value26);
                                Name109(Name84, value27);
                                Name109(Name85, value28);
                                Name109(Name113, value29);
                                Name109(Name114, value30);
                                Name109(Name115, value31);
                                Name109(Name116, value32);
                                Name109(Name117, value33);
                                Name109(Name118, value34);
                                Name109(Name119, value35);
                                Name109(Name120, value36);
                            }
                        }
                    }
                    catch (OutOfMemoryException value113)
                    {
                        value17 = Name19.Name156;
                        value16 = value113;
                    }
                    catch (InvalidDataException value114)
                    {
                        value17 = Name19.Name157;
                        value16 = value114;
                    }
                    catch (Exception value115)
                    {
                        value17 = Name19.Name158;
                        value16 = value115;
                    }

                    value2(new Name3(
                        Name23,
                        value1.Name24,
                        Name25.Name159,
                        value19,
                        value10,
                        value15,
                        value14));
                    Name10 value116 = Name10.Name11();
                    Name15[] value117 = value8 is null
                        ? []
                        : value8.ToArray();
                    string value118 = value8 is null
                        ? string.Empty
                        : Name8.Name160(
                            value117);
                    bool value120 = value17 == Name19.Name20
                        && value19 != 0
                        && (value8 is null
                            || value8.Count == value19
                            && value8.All(
                                static value119 => value119.Name161))
                        && value9 >= value1.Name162;
                    long value121 =
                        value4?.Name28() ?? 0;
                    Name163 value122 = Name164(
                        value1,
                        value8);
                    value4?.Name76(
                        Name77.Name165,
                        value121);
                    Name166? value123 =
                        Name167(
                            value1,
                            value4);
                    return new Name1(
                        Name23,
                        value17,
                        value1.Name24,
                        value1.Name168,
                        value1.Name169,
                        value1.Name162,
                        value9,
                        Math.Max(0, value9 - value1.Name162),
                        value1.Name170,
                        value19,
                        value10,
                        value11,
                        value12,
                        value12 == 0 ? 0 : value9 / (double)value12,
                        value1.Name7,
                        value13,
                        value6.Name72,
                        value20,
                        value15,
                        value14,
                        value120,
                        value118,
                        value117,
                        value5,
                        value116,
                        Math.Max(0, value116.Name171 - value5.Name171),
                        Math.Max(0, value116.Name172 - value5.Name172),
                        Math.Max(0, value116.Name173 - value5.Name173),
                        Math.Max(0, value116.Name174 - value5.Name174),
                        Math.Max(0, value116.Name175 - value5.Name175),
                        0,
                        0,
                        0,
                        0,
                        0,
                        0,
                        null,
                        value16?.GetType().FullName,
                        value16?.Message,
                        value124: value122,
                        value125: value123);
                }
            // END_CITED
                    private readonly Name200.Name209<Name29> Name30 = default!;
                    private readonly Name200.Name209<Name35> Name97 = default!;
                    private readonly Name200.Name209<ulong> Name86 = default!;
                    private readonly Name200.Name210 Name80 = default!;
                    private readonly Name200.Name211<Name37> Name113 = default!;
                    private readonly Name200.Name211<int> Name114 = default!;
                    private readonly Name200.Name209<Name36> Name79 = default!;
                    private readonly Name200.Name211<ushort> Name83 = default!;
                    private readonly Name200.Name211<uint> Name84 = default!;
                    private readonly Name200.Name211<ulong> Name85 = default!;
                    private readonly Name200.Name211<Name38> Name115 = default!;
                    private readonly Name200.Name211<Name39> Name116 = default!;
                    private readonly Name200.Name211<Name40> Name117 = default!;
                    private readonly Name200.Name211<Name41> Name118 = default!;
                    private readonly Name200.Name211<Name42> Name119 = default!;
                    private readonly Name200.Name211<Name43> Name120 = default!;
                    private readonly Name46[] Name47 = default!;
                    private readonly Name200.Name74[] Name73 = default!;
                    private Name200.Name192? Name193 = default!;
                    private global::System.IO.UnmanagedMemoryStream? Name14 = default!;
                    private long Name197;
                    private long Name194;
                    public string Name23 { get; }
                    private static Name166? Name167(Name2 value219, Name5? value220) { return default!; }
                        private Name163 Name164(
                    Name2 value135,
                    List<Name15>? value136)
                {
                    value136?.Clear();
                    Name73.AsSpan().Clear();
                    Name47.AsSpan().Clear();
                    UnmanagedMemoryStream value137 =
                        Name14
                        ?? throw new InvalidOperationException(
                            "…1");
                    value137.Position = 0;
                    Name80.Name190();
                    if (Name30.Name191
                        || Name97.Name191
                        || Name86.Name191
                        || Name79.Name191)
                    {
                        throw new InvalidOperationException(
                            "…2");
                    }

                    Name192 value138 = Name193
                        ?? throw new InvalidOperationException(
                            "…3");
                    Name194++;
                    return new Name163(
                        Name23,
                        value135.Name195,
                        Name194,
                        0,
                        0,
                        0,
                        0,
                        0,
                        0,
                        value137.Position,
                        Name80.Name196,
                        checked(
                            Name197
                            + Name80.Name198),
                        Name197,
                        value138.Name199,
                        0,
                        0,
                        Name10.Name11());
                }
                    private Name200.Name12 Name13(Name2 value221, Name10 value222) { return default!; }
                    private bool Name71(long value223, long value224, long value225) { return default!; }
                        private static void Name148(
                    UnmanagedMemoryStream value130,
                    scoped Name121 value131)
                {
                    value130.Position = 0;
                    value130.Write(
                        MemoryMarshal.AsBytes(value131.Name183));
                    value130.Write(
                        MemoryMarshal.AsBytes(value131.Name184));
                    value130.Write(
                        MemoryMarshal.AsBytes(value131.Name185));
                    value130.Write(
                        MemoryMarshal.AsBytes(value131.Name186));
                    value130.Write(
                        MemoryMarshal.AsBytes(value131.Name187));
                    if (value130.Position != value131.Name188)
                    {
                        throw new InvalidDataException(
                            "…1");
                    }
                }
                        private static void Name149(
                    UnmanagedMemoryStream value132,
                    scoped Name121 value133)
                {
                    value132.Position = 0;
                    byte[] value134 = new byte[64 * 1024];
                    Name189(
                        value132,
                        MemoryMarshal.AsBytes(value133.Name183),
                        value134);
                    Name189(
                        value132,
                        MemoryMarshal.AsBytes(value133.Name184),
                        value134);
                    Name189(
                        value132,
                        MemoryMarshal.AsBytes(value133.Name185),
                        value134);
                    Name189(
                        value132,
                        MemoryMarshal.AsBytes(value133.Name186),
                        value134);
                    Name189(
                        value132,
                        MemoryMarshal.AsBytes(value133.Name187),
                        value134);
                    if (value132.Position != value133.Name188)
                    {
                        throw new InvalidDataException(
                            "…1");
                    }
                }
                        private static void Name189(
                    UnmanagedMemoryStream value139,
                    ReadOnlySpan<byte> value140,
                    byte[] value141)
                {
                    int value142 = 0;
                    while (value142 < value140.Length)
                    {
                        int value143 = Math.Min(
                            value141.Length,
                            value140.Length - value142);
                        Span<byte> value144 = value141.AsSpan(0, value143);
                        value139.ReadExactly(value144);
                        if (!value144.SequenceEqual(
                            value140.Slice(value142, value143)))
                        {
                            throw new InvalidDataException(
                                "…1");
                        }

                        value142 += value143;
                    }
                }
                    private static long Name69(int value226, int value227, int value228) { return default!; }
                    private static long Name70(int value229, int value230, int value231, int value232, int value233, int value234, int value235, int value236) { return default!; }
                    private static TParam2[]? Name82<TParam2>(global::System.Buffers.ArrayPool<TParam2> value237, int value238) { return default!; }
                    private static global::System.Span<TParam3> Name91<TParam3>(TParam3[]? value239, int value240, int value241) { return default!; }
                    private string Name103(Name200.Name74 value242, int value243, Name29[] value244, Name36[] value245, ushort[]? value246, uint[]? value247, ulong[]? value248) { return default!; }
                    private static void Name109<TParam4>(global::System.Buffers.ArrayPool<TParam4> value249, TParam4[]? value250) { }
                    private static Name15 Name142(Name200.Name74 value251, Name138 value252) { return default!; }
                    public void Dispose() { }
                    private unsafe readonly partial record struct Name12
                    {
                        public int Name32 { get; init; }
                        public long Name72 { get; init; }
                    }
                    private unsafe partial class Name192
                    {
                        internal long Name199 { get; }
                    }
                    private unsafe partial class Name209<TParam1> : global::System.IDisposable
                    {
                        private TParam1[]? Name177 = default!;
                        private bool Name178;
                        internal bool Name191 { get; }
                                internal TParam1[] Name31(int value126)
                    {
                        TParam1[] value127 = Name177
                            ?? throw new InvalidOperationException(
                                "…1");
                        if (Name178)
                        {
                            throw new InvalidOperationException(
                                "…2");
                        }

                        if (value126 > value127.Length)
                        {
                            throw new InvalidOperationException(
                                "…3");
                        }

                        Name178 = true;
                        return value127;
                    }
                                internal void Name110(TParam1[] value129, bool value88)
                    {
                        ArgumentNullException.ThrowIfNull(value129);
                        if (!ReferenceEquals(value129, Name177)
                            || !Name178)
                        {
                            throw new InvalidOperationException(
                                "…1");
                        }

                        if (value88)
                        {
                            value129.AsSpan().Clear();
                        }

                        Name178 = false;
                    }
                        public void Dispose() { }
                    }
                    private unsafe partial class Name210 : global::System.IDisposable
                    {
                        private long Name182;
                        private long Name180;
                        private long Name181;
                                internal void Name81(long value128)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(
                            value128);
                        Name179();
                        if (Name180 != 0
                            || Name181 != 0)
                        {
                            throw new InvalidOperationException(
                                "…1");
                        }

                        if (value128 > Name182)
                        {
                            throw new OutOfMemoryException(
                                "…2");
                        }

                        Name181 = value128;
                    }
                                internal void Name87()
                    {
                        if (Name181 != 0)
                        {
                            throw new InvalidOperationException(
                                "…1");
                        }
                    }
                        internal long Name196 { get; }
                        internal long Name198 { get; }
                                internal void Name190()
                    {
                        if (Name180 != 0)
                        {
                            throw new InvalidOperationException(
                                "…1");
                        }

                        Name181 = 0;
                    }
                                private void Name179()
                    {
                        if (Name182 < 0)
                        {
                            throw new InvalidOperationException(
                                "…1");
                        }
                    }
                        public void Dispose() { }
                    }
                    private unsafe partial class Name211<TParam5> : global::System.Buffers.ArrayPool<TParam5>, global::System.IDisposable
                    {
                        public override TParam5[] Rent(int value253) { return default!; }
                        public override void Return(TParam5[] value254, bool value255 = false) { }
                        public void Dispose() { }
                    }
                    private unsafe readonly partial record struct Name74
                    {
                        public Name74(int value256, Name49 value257, long value258, int value259, int value260, int value261, int value262, int value263, int value264, int value265, int value266, int value267, int value268, int value269, int value270, int value271, int value272, long value273, string value274 = "…", string value275 = "…", Name138 value276 = default, Name15 value277 = default) { }
                        public int Name107 { get; init; }
                        public Name49 Name89 { get; init; }
                        public long Name152 { get; init; }
                        public int Name99 { get; init; }
                        public int Name95 { get; init; }
                        public int Name135 { get; init; }
                        public int Name122 { get; init; }
                        public int Name123 { get; init; }
                        public int Name125 { get; init; }
                        public int Name126 { get; init; }
                        public int Name127 { get; init; }
                        public int Name128 { get; init; }
                        public int Name129 { get; init; }
                        public int Name88 { get; init; }
                        public int Name92 { get; init; }
                        public int Name93 { get; init; }
                        public int Name94 { get; init; }
                        public string Name104 { get; init; }
                        public string Name105 { get; init; }
                        public Name138 Name140 { get; init; }
                        public Name15 Name141 { get; init; }
                    }
                }
                public unsafe readonly partial record struct Name201
                {
                }
                public unsafe readonly partial record struct Name202
                {
                    public int Name64 { get; init; }
                    public int Name65 { get; init; }
                    public int Name66 { get; init; }
                    public int Name67 { get; init; }
                    public int Name68 { get; init; }
                }
                public enum Name203
                {
                    Name212 = 0,
                    Name213 = 1,
                }
                public unsafe readonly partial record struct Name204
                {
                }
                public unsafe readonly partial record struct Name205
                {
                }
                public enum Name25
                {
                    Name26 = 0,
                    Name214 = 1,
                    Name159 = 2,
                }
                public unsafe partial struct Name29
                {
                }
                public unsafe readonly partial record struct Name3
                {
                    public Name3(string value278, int value279, Name25 value280, int value281, long value282, Name17 value283, int value284) { }
                }
                public static unsafe partial class Name33
                {
                    public const int Name48 = 8;
                    public const int Name34 = 32768;
                    public const int Name131 = 4;
                    public const int Name132 = 6;
                    public static readonly int Name100;
                    public static readonly int Name101;
                    public static readonly int Name143;
                    public static readonly int Name144;
                    public static readonly int Name145;
                    public static readonly int Name102;
                }
                public unsafe readonly partial record struct Name35
                {
                }
                public unsafe readonly partial record struct Name36
                {
                }
                public unsafe readonly partial record struct Name37
                {
                }
                public unsafe readonly partial record struct Name38
                {
                }
                [global::System.Runtime.CompilerServices.InlineArray(160)]
                public unsafe partial struct Name39
                {
                    private byte Name215;
                }
                [global::System.Runtime.CompilerServices.InlineArray(168)]
                public unsafe partial struct Name40
                {
                    private byte Name216;
                }
                [global::System.Runtime.CompilerServices.InlineArray(176)]
                public unsafe partial struct Name41
                {
                    private byte Name217;
                }
                [global::System.Runtime.CompilerServices.InlineArray(192)]
                public unsafe partial struct Name42
                {
                    private byte Name218;
                }
                [global::System.Runtime.CompilerServices.InlineArray(224)]
                public unsafe partial struct Name43
                {
                    private byte Name219;
                }
                public unsafe readonly partial record struct Name46
                {
                }
                public unsafe readonly partial record struct Name49
                {
                    public int Name134 { get; init; }
                    public int Name136 { get; init; }
                    public int Name130 { get; init; }
                    public int Name137 { get; init; }
                    public Name202 Name63 { get; init; }
                    public int Name54 { get; init; }
                    public int Name57 { get; init; }
                    public int Name58 { get; init; }
                    public int Name59 { get; init; }
                    public int Name60 { get; init; }
                    public int Name53 { get; }
                    public int Name55 { get; }
                    public int Name61 { get; }
                    public int Name62 { get; }
                    public int Name56 { get; }
                }
                public unsafe partial class Name5
                {
                    public long Name28() { return default!; }
                    public void Name76(Name77 value285, long value286) { }
                    public Name5() { }
                }
                public enum Name77
                {
                    Name78 = 0,
                    Name96 = 1,
                    Name108 = 2,
                    Name111 = 3,
                    Name147 = 4,
                    Name153 = 5,
                    Name154 = 6,
                    Name165 = 7,
                }
                public static unsafe partial class Name8
                {
                    public const int Name9 = 20;
                    public static long Name75 { get; }
                    public static long Name52(Name49 value287) { return default!; }
                    public static Name49 Name50(int value288, int value289, global::System.Span<Name29> value290, global::System.Span<Name46> value291) { return default!; }
                    public static void Name90(global::System.ReadOnlySpan<Name29> value292, global::System.ReadOnlySpan<Name46> value293, global::System.Span<Name36> value294, global::System.Span<ushort> value295, global::System.Span<uint> value296, global::System.Span<ulong> value297, global::System.Span<ulong> value298) { }
                    public static string Name106(int value299, global::System.ReadOnlySpan<ulong> value300) { return default!; }
                    public static void Name98(global::System.ReadOnlySpan<Name29> value301, global::System.ReadOnlySpan<Name36> value302, Name49 value303, global::System.Span<Name35> value304) { }
                    public static int Name133(int value305, global::System.ReadOnlySpan<Name35> value306, global::System.Span<Name37> value307, global::System.Span<int> value308, global::System.Span<Name38> value309, Name121 value310) { return default!; }
                    public static Name138 Name139(Name49 value311) { return default!; }
                    public static Name138 Name151(Name138 value312, int value313, global::System.ReadOnlySpan<Name35> value314, global::System.ReadOnlySpan<Name37> value315, global::System.ReadOnlySpan<int> value316, global::System.ReadOnlySpan<Name38> value317, global::System.ReadOnlySpan<Name35> value318, global::System.ReadOnlySpan<Name37> value319, global::System.ReadOnlySpan<int> value320, global::System.ReadOnlySpan<Name38> value321, Name121 value322, Name121 value323) { return default!; }
                    public static string Name160(global::System.Collections.Generic.IReadOnlyList<Name15> value324) { return default!; }
                }
            }

            """";

        private const string Source0964 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0964
            {
                internal unsafe partial class Name6
                {
                    public void Dispose() { }
                    private unsafe partial class Name7<TParam1> : global::System.Buffers.ArrayPool<TParam1>, Name6.Name9, global::System.IDisposable
                    {
            // BEGIN_CITED
                    internal void Name5(int value1)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(
                            value1);
                        if (value1 == 0)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        if (Name1 is not null
                            || Name2 is not null)
                        {
                            throw new InvalidOperationException(
                                "…1");
                        }

                        TParam1[] value2 =
                            GC.AllocateUninitializedArray<TParam1>(
                                value1);
                        long value3 = checked(
                            (long)value2.Length * Unsafe.SizeOf<TParam1>());
                        Name2 = value2;
                        if (!Name3.Name4(this, value3))
                        {
                            Name2 = null;
                            throw new OutOfMemoryException(
                                "…2");
                        }
                    }
            // END_CITED
                        private readonly Name6.Name8 Name3 = default!;
                        private TParam1[]? Name1 = default!;
                        private TParam1[]? Name2 = default!;
                        public override TParam1[] Rent(int value4) { return default!; }
                        public override void Return(TParam1[] value5, bool value6 = false) { }
                        public global::System.Collections.Generic.LinkedListNode<Name6.Name9>? Name10 { get; set; }
                        public long Name11 { get; }
                        public void Name12() { }
                        public void Dispose() { }
                    }
                    private unsafe partial class Name8 : global::System.IDisposable
                    {
                        internal bool Name4(Name6.Name9 value7, long value8) { return default!; }
                        public void Dispose() { }
                    }
                    private unsafe partial interface Name9
                    {
                    }
                }
            }

            """";

        private const string Source0965 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0965
            {
                internal unsafe partial class Name7
                {
                    public void Dispose() { }
                    private unsafe partial interface Name10
                    {
                    }
                    private unsafe partial class Name8<TParam1> : global::System.Buffers.ArrayPool<TParam1>, Name7.Name10, global::System.IDisposable
                    {
            // BEGIN_CITED
                    public override void Return(
                        TParam1[] value1,
                        bool value2 = false)
                    {
                        ArgumentNullException.ThrowIfNull(value1);
                        if (value1.Length == 0   // <- MUST-NOT-FIRE here
                            && Name1 is null)
                        {
                            return;
                        }

                        if (!ReferenceEquals(value1, Name1))
                        {
                            throw new InvalidOperationException(
                                "…1");
                        }

                        if (value2)
                        {
                            value1.AsSpan().Clear();
                        }

                        long value3 = Name2;
                        Name1 = null;
                        Name2 = 0;
                        Name3.Name4(value3);
                        Name5 = value1;
                        if (!Name3.Name6(this, value3))
                        {
                            Name5 = null;
                        }
                    }
            // END_CITED
                        private readonly Name7.Name9 Name3 = default!;
                        private TParam1[]? Name1 = default!;
                        private TParam1[]? Name5 = default!;
                        private long Name2;
                        public override TParam1[] Rent(int value4) { return default!; }
                        public global::System.Collections.Generic.LinkedListNode<Name7.Name10>? Name11 { get; set; }
                        public long Name12 { get; }
                        public void Name13() { }
                        public void Dispose() { }
                    }
                    private unsafe partial class Name9 : global::System.IDisposable
                    {
                        internal void Name4(long value5) { }
                        internal bool Name6(Name7.Name10 value6, long value7) { return default!; }
                        public void Dispose() { }
                    }
                }
            }

            """";

        private const string Source0966 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0966
            {
                // A value from outside the analysed code (the approved opaque form, as in CC-1224 to CC-1226).
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                public static unsafe partial class Name4
                {
            // BEGIN_CITED
                    public static string? Name3(string? value1, string? value2, string? value3)
                {
                    if (value1 is null || value2 is null) return null;
                    string? value4 = null;
                    using (StringReader value5 = new(value1))
                    {
                        while (value5.ReadLine() is { } value6)
                        {
                            string[] value7 = value6.Split(':', 3);
                            if (value7.Length != 3 || (value3 is null
                                ? !string.Equals(value7[0], "…1", StringComparison.Ordinal) || value7[1].Length != 0
                                : !int.TryParse(value7[0], NumberStyles.None, CultureInfo.InvariantCulture, out int value8)
                                    || value8 <= 0 || !value7[1].Split(',').Contains(value3, StringComparer.Ordinal))) continue;
                            if (value4 is not null || !Name1(value7[2])) return null;
                            value4 = value7[2].TrimEnd('/');
                            if (value4.Length == 0) value4 = "…2";
                        }
                    }

                    if (value4 is null) return null;
                    string? value9 = null;
                    int value10 = -1;
                    bool value11 = false;
                    using StringReader value12 = new(value2);
                    while (value12.ReadLine() is { } value13)
                    {
                        string[] value14 = value13.Split("…3", 2, StringSplitOptions.None);
                        if (value14.Length != 2) continue;
                        string[] value15 = value14[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string[] value16 = value14[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        if (value15.Length < 6 || value16.Length != 3 || (value3 is null   // <- MUST-FIRE here
                            ? !string.Equals(value16[0], "…4", StringComparison.Ordinal)
                            : !string.Equals(value16[0], "…5", StringComparison.Ordinal) || !value16[2].Split(',').Contains(value3, StringComparer.Ordinal))) continue;
                        string? value17 = Name2(value15[3]);
                        string? value18 = Name2(value15[4]);
                        if (value17 is null || value18 is null || !Name1(value17) || !Name1(value18)) continue;
                        value17 = value17.TrimEnd('/');
                        if (value17.Length == 0) value17 = "…6";
                        string value19;
                        if (string.Equals(value17, "…7", StringComparison.Ordinal)) value19 = value4[1..];
                        else if (string.Equals(value4, value17, StringComparison.Ordinal)) value19 = string.Empty;
                        else if (value4.StartsWith(value17 + "…8", StringComparison.Ordinal)) value19 = value4[(value17.Length + 1)..];
                        else continue;
                        string value20 = value18.TrimEnd('/') + (value19.Length == 0 ? string.Empty : "…9" + value19);
                        if (value20.Length == 0) value20 = "…10";
                        if (value17.Length > value10)
                        {
                            value9 = value20;
                            value10 = value17.Length;
                            value11 = false;
                        }
                        else if (value17.Length == value10 && !string.Equals(value9, value20, StringComparison.Ordinal)) value11 = true;
                    }

                    return value11 ? null : value9;
                }
            // END_CITED
                    private static bool Name1(string value21) => OpaqueStub.Value<bool>();
                    private static string? Name2(string value22) => OpaqueStub.Value<string?>();
                }
            }

            """";

        private const string Source0967 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0967
            {
                public static unsafe partial class Name4
                {
            // BEGIN_CITED
                    public static string? Name3(string? value1, string? value2, string? value3)
                {
                    if (value1 is null || value2 is null) return null;
                    string? value4 = null;
                    using (StringReader value5 = new(value1))
                    {
                        while (value5.ReadLine() is { } value6)
                        {
                            string[] value7 = value6.Split(':', 3);
                            if (value7.Length != 3 || (value3 is null
                                ? !string.Equals(value7[0], "…1", StringComparison.Ordinal) || value7[1].Length != 0
                                : !int.TryParse(value7[0], NumberStyles.None, CultureInfo.InvariantCulture, out int value8)
                                    || value8 <= 0 || !value7[1].Split(',').Contains(value3, StringComparer.Ordinal))) continue;
                            if (value4 is not null || !Name1(value7[2])) return null;
                            value4 = value7[2].TrimEnd('/');
                            if (value4.Length == 0) value4 = "…2";
                        }
                    }

                    if (value4 is null) return null;
                    string? value9 = null;
                    int value10 = -1;
                    bool value11 = false;
                    using StringReader value12 = new(value2);
                    while (value12.ReadLine() is { } value13)
                    {
                        string[] value14 = value13.Split("…3", 2, StringSplitOptions.None);
                        if (value14.Length != 2) continue;
                        string[] value15 = value14[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string[] value16 = value14[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        if (value15.Length < 6 || value16.Length != 3 || (value3 is null
                            ? !string.Equals(value16[0], "…4", StringComparison.Ordinal)
                            : !string.Equals(value16[0], "…5", StringComparison.Ordinal) || !value16[2].Split(',').Contains(value3, StringComparer.Ordinal))) continue;
                        string? value17 = Name2(value15[3]);
                        string? value18 = Name2(value15[4]);
                        if (value17 is null || value18 is null || !Name1(value17) || !Name1(value18)) continue;
                        value17 = value17.TrimEnd('/');
                        if (value17.Length == 0) value17 = "…6";
                        string value19;
                        if (string.Equals(value17, "…7", StringComparison.Ordinal)) value19 = value4[1..];
                        else if (string.Equals(value4, value17, StringComparison.Ordinal)) value19 = string.Empty;
                        else if (value4.StartsWith(value17 + "…8", StringComparison.Ordinal)) value19 = value4[(value17.Length + 1)..];   // <- MUST-FIRE here
                        else continue;
                        string value20 = value18.TrimEnd('/') + (value19.Length == 0 ? string.Empty : "…9" + value19);
                        if (value20.Length == 0) value20 = "…10";
                        if (value17.Length > value10)
                        {
                            value9 = value20;
                            value10 = value17.Length;
                            value11 = false;
                        }
                        else if (value17.Length == value10 && !string.Equals(value9, value20, StringComparison.Ordinal)) value11 = true;
                    }

                    return value11 ? null : value9;
                }
            // END_CITED
                    private static bool Name1(string value21) { return default!; }
                    private static string? Name2(string value22) { return default!; }
                }
            }

            """";

        private const string Source0968 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0968
            {
                public unsafe partial interface Name1 : global::System.IDisposable
                {
                    string Name6 { get; }
                    Name24 Name25(Name20 value20, global::System.Action<Name48> value21);
                }
                public static unsafe partial class Name10
                {
                    public static readonly global::System.Text.Json.JsonSerializerOptions Name11 = default!;
                }
                public enum Name14
                {
                    Name15 = 0,
                    Name17 = 1,
                    Name18 = 2,
                    Name19 = 3,
                    Name36 = 4,
                    Name34 = 5,
                }
                public unsafe readonly partial record struct Name20
                {
                    public int Name38 { get; init; }
                    public long Name39 { get; init; }
                    public long Name40 { get; init; }
                    public double Name41 { get; init; }
                    public int Name42 { get; init; }
                    public int Name43 { get; init; }
                    public bool Name26 { get; init; }
                    public Name28 Name27 { get; init; }
                    public Name54[]? Name44 { get; init; }
                    public long Name31 { get; init; }
                        public void Name23()
                {
                    if (Name38 <= 0
                        || Name39 <= 0
                        || Name40 <= 0
                        || Name41 <= 0
                        || Name42 <= 0
                        || Name43 <= 0
                        || Name31 < 0)
                    {
                        
                        throw new ArgumentOutOfRangeException(
                            nameof(Name20),
                            "…1");
                    }

                    if (Name44 is null)
                    {
                        return;
                    }

                    if (Name44.Length == 0
                        || Name44.Any(
                            static value12 =>
                                value12.Name45 < 0
                                || value12.Name46 <= 0
                                || value12.Name47 <= 0))
                    {
                        
                        throw new ArgumentOutOfRangeException(
                            nameof(Name44),
                            "…2");
                    }
                }
                }
                public unsafe readonly partial record struct Name24
                {
                }
                public enum Name28
                {
                    Name30 = 0,
                    Name29 = 1,
                }
                public unsafe readonly partial record struct Name3
                {
                    private readonly Name7? value2;
                    private readonly Name24? value9;
                    private readonly Name48? value17;
                    public Name3(string value22, Name4 value23, string value24, Name48? value17 = default, Name24? value9 = default, Name7? value2 = default, string? value25 = default, string? value26 = default) { }
                }
                public enum Name4
                {
                    Name5 = 0,
                    Name49 = 1,
                    Name33 = 2,
                    Name55 = 3,
                    Name35 = 4,
                }
                public unsafe readonly partial record struct Name48
                {
                    public Name51 Name50 { get; init; }
                }
                public enum Name51
                {
                    Name52 = 0,
                    Name56 = 1,
                    Name57 = 2,
                }
                public static unsafe partial class Name53
                {
            // BEGIN_CITED
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                public static int Name37(Name1 value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    try
                    {
                        Name2(new Name3(
                            "…4",
                            Name4.Name5,
                            value1.Name6,
                            value2: Name7.Name8()));
                        string? value3;
                        while ((value3 = Console.ReadLine()) is not null)
                        {
                            Name9 value4;
                            try
                            {
                                value4 = JsonSerializer.Deserialize<Name9>(
                                    value3.TrimStart('\uFEFF'),
                                    Name10.Name11);
                            }
                            catch (Exception value5)   // <- MUST-NOT-FIRE here
                            {
                                Name12("…5", value1.Name6, value5);
                                continue;
                            }

                            try
                            {
                                switch (value4.Name13)
                                {
                                    case Name14.Name15:
                                        Name2(new Name3(
                                            value4.Name16,
                                            Name4.Name5,
                                            value1.Name6,
                                            value2: Name7.Name8()));
                                        break;
                                    case Name14.Name17:
                                    case Name14.Name18:
                                    case Name14.Name19:
                                        Name20 value6 = value4.Name21
                                            ?? throw new InvalidDataException("…6");
                                        if (value4.Name22 <= 0)
                                        {
                                            throw new InvalidDataException(
                                                "…7");
                                        }

                                        value6.Name23();
                                        Name24 value8 = value1.Name25(
                                            value6 with
                                            {
                                                Name26 = value4.Name13
                                                    == Name14.Name17,
                                                Name27 = value4.Name13
                                                    == Name14.Name19
                                                    ? Name28.Name29
                                                    : Name28.Name30,
                                                Name31 = value4.Name22
                                            },
                                            value7 => Name32(
                                                value4.Name16,
                                                value4.Name22,
                                                value1.Name6,
                                                value7));
                                        Name2(new Name3(
                                            value4.Name16,
                                            Name4.Name33,
                                            value1.Name6,
                                            value9: value8));
                                        break;
                                    case Name14.Name34:
                                        Name2(new Name3(
                                            value4.Name16,
                                            Name4.Name35,
                                            value1.Name6));
                                        return 0;
                                    case Name14.Name36:
                                        throw new InvalidDataException(
                                            "…8");
                                    default:
                                        throw new InvalidDataException($"…9{value4.Name13}…10");
                                }
                            }
                            catch (Exception value10)
                            {
                                Name12(value4.Name16, value1.Name6, value10);
                            }
                        }

                        return 0;
                    }
                    finally
                    {
                        value1.Dispose();
                    }
                }
            // END_CITED
                    private static void Name12(string value27, string value28, global::System.Exception value29) { }
                        private static void Name32(
                    string value13,
                    long value14,
                    string value15,
                    Name48 value16)
                {
                    Name2(new Name3(
                        value13,
                        Name4.Name49,
                        value15,
                        value17: value16));
                    if (value16.Name50 != Name51.Name52)
                    {
                        return;
                    }

                    string value18 = Console.ReadLine()
                        ?? throw new EndOfStreamException(
                            "…1");
                    Name9 value19 = JsonSerializer.Deserialize<Name9>(
                        value18.TrimStart('\uFEFF'),
                        Name10.Name11);
                    if (!string.Equals(
                            value19.Name16,
                            value13,
                            StringComparison.Ordinal))
                    {
                        throw new InvalidDataException(
                            "…2");
                    }

                    if (value19.Name13 != Name14.Name36
                        || value19.Name21 is not null
                        || value19.Name22 != value14)
                    {
                        throw new InvalidDataException(
                            "…3");
                    }
                }
                        private static void Name2(Name3 value11)
                {
                    Console.WriteLine(JsonSerializer.Serialize(value11, Name10.Name11));
                    Console.Out.Flush();
                }
                }
                public unsafe readonly partial record struct Name54
                {
                    public int Name45 { get; init; }
                    public long Name46 { get; init; }
                    public long Name47 { get; init; }
                }
                public unsafe readonly partial record struct Name7
                {
                    public static Name7 Name8() { return default!; }
                }
                public unsafe readonly partial record struct Name9
                {
                    public string Name16 { get; init; }
                    public Name14 Name13 { get; init; }
                    public Name20? Name21 { get; init; }
                    public long Name22 { get; init; }
                }
            }

            """";

        private const string Source0969 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0969
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name7 Name6 { get; init; }
                }
                public static unsafe partial class Name10
                {
                    public static readonly global::System.Text.Json.JsonSerializerOptions Name11 = default!;
                }
                public enum Name14
                {
                    Name23 = 0,
                    Name24 = 1,
                    Name25 = 2,
                    Name26 = 3,
                    Name15 = 4,
                    Name27 = 5,
                }
                public static unsafe partial class Name19
                {
            // BEGIN_CITED
                private static void Name18(
                    string value1,
                    long value2,
                    string value3,
                    Name1 value4)
                {
                    Name2(new Name3(
                        value1,
                        Name4.Name5,
                        value3,
                        value5: value4));
                    if (value4.Name6 != Name7.Name8)   // <- MUST-NOT-FIRE here
                    {
                        return;
                    }

                    string value6 = Console.ReadLine()
                        ?? throw new EndOfStreamException(
                            "…1");
                    Name9 value7 = JsonSerializer.Deserialize<Name9>(
                        value6.TrimStart('\uFEFF'),
                        Name10.Name11);
                    if (!string.Equals(
                            value7.Name12,
                            value1,
                            StringComparison.Ordinal))
                    {
                        throw new InvalidDataException(
                            "…2");
                    }

                    if (value7.Name13 != Name14.Name15
                        || value7.Name16 is not null
                        || value7.Name17 != value2)
                    {
                        throw new InvalidDataException(
                            "…3");
                    }
                }
            // END_CITED
                        private static void Name2(Name3 value8)
                {
                    Console.WriteLine(JsonSerializer.Serialize(value8, Name10.Name11));
                    Console.Out.Flush();
                }
                }
                public unsafe readonly partial record struct Name20
                {
                }
                public unsafe readonly partial record struct Name21
                {
                }
                public unsafe readonly partial record struct Name22
                {
                }
                public unsafe readonly partial record struct Name3
                {
                    private readonly Name1? value5;
                    public Name3(string value9, Name4 value10, string value11, Name1? value5 = default, Name20? value12 = default, Name21? value13 = default, string? value14 = default, string? value15 = default) { }
                }
                public enum Name4
                {
                    Name28 = 0,
                    Name5 = 1,
                    Name29 = 2,
                    Name30 = 3,
                    Name31 = 4,
                }
                public enum Name7
                {
                    Name8 = 0,
                    Name32 = 1,
                    Name33 = 2,
                }
                public unsafe readonly partial record struct Name9
                {
                    public string Name12 { get; init; }
                    public Name14 Name13 { get; init; }
                    public Name22? Name16 { get; init; }
                    public long Name17 { get; init; }
                }
            }

            """";

        private const string Source0970 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0970
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(int value77, int value78, int value79, int value80, Name27 value81, int value82, int value83, int value84, int value85, int value86, int value87, int value88, int value89, int value90, int value91, int value92, int value93, int value94) { }
                    public int Name58 { get; init; }
                    public int Name62 { get; init; }
                    public int Name64 { get; init; }
                    public int Name66 { get; init; }
                    public int Name68 { get; init; }
                    public int Name54 { get; }
                    public int Name56 { get; }
                    public int Name60 { get; }
                }
                public static unsafe partial class Name10
                {
                    public const int Name15 = 32;
                    public const int Name17 = 16;
                    public const int Name18 = 2;
                    public const int Name14 = 8;
                    public const int Name31 = 4096;
                    public const int Name48 = 64;
                    public const int Name23 = 0;
                    public static readonly Name9[] Name11 = default!;
                    private static readonly ushort[] Name51 = default!;
                    public static readonly byte[] Name13 = default!;
                    public static readonly bool[] Name26 = default!;
                        public static Name9 Name52(int value75)
                {
                    if ((uint)value75 > ushort.MaxValue)
                    {
                        throw new ArgumentOutOfRangeException(nameof(value75));
                    }

                    ushort value76 = Name51[value75];
                    if (value76 >= Name11.Length || Name11[value76].Name22 != value75)
                    {
                        throw new ArgumentOutOfRangeException(nameof(value75), value75, "…1");
                    }

                    return Name11[value76];
                }
                        
                internal static ref readonly Name9 Name24(int value71)
                {
                    if ((uint)value71 <= ushort.MaxValue)
                    {
                        ref readonly Name9 value72 =
                            ref Name11[Name51[value71]];
                        if (value72.Name22 == value71)
                        {
                            return ref value72;
                        }
                    }

                    _ = Name52(value71);
                    throw new UnreachableException();
                }
                    internal static Name3 Name32(global::System.ReadOnlySpan<int> value95, global::System.ReadOnlySpan<int> value96, int value97) { return default!; }
                }
                public unsafe partial struct Name2
                {
                    public ushort Name34;
                }
                public unsafe readonly partial record struct Name27
                {
                    public Name27 Name28(int value98, int value99, int value100, bool value54) { return default!; }
                }
                public unsafe readonly partial record struct Name3
                {
                    public Name36 Name35 { get; init; }
                    public int Name42 { get; init; }
                    public bool Name43 { get; init; }
                    public bool Name44 { get; init; }
                }
                public enum Name36
                {
                    Name37 = 0,
                    Name38 = 1,
                    Name39 = 3,
                    Name40 = 4,
                    Name41 = 5,
                }
                public static unsafe partial class Name71
                {
            // BEGIN_CITED
                
                
                private static Name1 Name50<TParam1>(
                    Span<Name2> value1,
                    Span<Name3> value2,
                    Name4 value3,
                    ref TParam1 value4)
                    where TParam1 : Name5, allows ref struct
                {
                    Span<ushort> value5 = value3.Name6;
                    Span<ushort> value6 = value3.Name7;
                    value4.Name8(0);
                    ReadOnlySpan<Name9> value7 = Name10.Name11;
                    ReadOnlySpan<bool> value8 = Name12;
                    ReadOnlySpan<byte> value9 = Name10.Name13;
                    Span<int> value10 = stackalloc int[value7.Length];
                    Span<int> value11 = stackalloc int[value7.Length];

                    
                    
                    int value12 = value7.Length;
                    Span<int> value13 =
                        stackalloc int[Name10.Name14 * value12];
                    Span<int> value14 =
                        stackalloc int[Name10.Name14 * value12];
                    Span<int> value15 = stackalloc int[Name10.Name14];
                    Span<ushort> value16 = stackalloc ushort[Name10.Name15];
                    int value17 = 0;
                    for (int value18 = 0; value18 < Name10.Name15; value18++)
                    {
                        if (value18 + 1 < Name10.Name15)
                        {
                            value4.Name8(value18 + 1);
                        }

                        for (int value19 = 0; value19 < Name10.Name15; value19++)
                        {
                            int value20 = Name4.Name16(value19, value18);

                            int value21 =
                                ((value18 / Name10.Name17) * Name10.Name18
                                    + value19 / Name10.Name17)
                                * Name10.Name18;

                            
                            
                            
                            
                            const int value22 = 8;
                            for (int value23 = 0; value23 < Name10.Name15; value23 += 2 * value22)
                            {
                                int value24 = value20 + value23;
                                Vector128<ushort> value25 = Vector128.Create<ushort>(value5.Slice(value24));
                                Vector128<ushort> value26 = Vector128.Create<ushort>(value5.Slice(value24 + value22));
                                Vector128<ushort> value27 = Name19(value5, value6, value24, value25);
                                Vector128<ushort> value28 = Name19(value5, value6, value24 + value22, value26);
                                value27.CopyTo(value16.Slice(value23));
                                value28.CopyTo(value16.Slice(value23 + value22));

                                
                                
                                int value29 = value21 + value23 / Name10.Name17;
                                uint value30 = ~Name20(
                                    Vector128.Equals(value27, Vector128<ushort>.Zero),
                                    Vector128.Equals(value28, Vector128<ushort>.Zero)) & 0xFFFF;
                                Vector128<ushort> value31 = Name21(value27);
                                Vector128<ushort> value32 = Name21(value28);
                                uint value33 = Name20(
                                    Vector128.Equals(value25, Vector128<ushort>.Zero),
                                    Vector128.Equals(value26, Vector128<ushort>.Zero));
                                value15[value29] += 2 * value22 - BitOperations.PopCount(value33);

                                
                                
                                ushort value34 = value5[value24];
                                Vector128<ushort> value35 = Vector128.Create(value34);
                                int value36 = value9[value34];
                                if (value36 != 0
                                    && value7[value36].Name22 == value34
                                    && Vector128.EqualsAll(value25, value35)
                                    && Vector128.EqualsAll(value26, value35))
                                {
                                    value13[value29 * value12 + value36] += 2 * value22;
                                    value14[value29 * value12 + value36] +=
                                        value8[value36] ? 2 * value22 : 0;
                                    value10[value36] += BitOperations.PopCount(value30);
                                    value11[value36] += Vector128.Sum(value31 + value32);
                                    continue;
                                }

                                if (value34 == Name10.Name23   // <- MUST-NOT-FIRE here
                                    && Vector128.EqualsAll(value25, value35)
                                    && Vector128.EqualsAll(value26, value35))
                                {
                                    continue;
                                }

                                for (int value37 = 1; value37 < value12; value37++)
                                {
                                    Vector128<ushort> value38 = Vector128.Create((ushort)value7[value37].Name22);
                                    Vector128<ushort> value39 = Vector128.Equals(value25, value38);
                                    Vector128<ushort> value40 = Vector128.Equals(value26, value38);
                                    uint value41 = Name20(value39, value40);
                                    if (value41 == 0)
                                    {
                                        continue;
                                    }

                                    value33 |= value41;
                                    int value42 = BitOperations.PopCount(value41);
                                    value13[value29 * value12 + value37] += value42;
                                    value14[value29 * value12 + value37] +=
                                        value8[value37] ? value42 : 0;
                                    value10[value37] +=
                                        BitOperations.PopCount(value41 & value30);
                                    value11[value37] += Vector128.Sum(
                                        (value31 & value39) + (value32 & value40));
                                }

                                
                                
                                uint value43 = ~value33 & 0xFFFF;
                                if (value43 != 0)
                                {
                                    value13[value29 * value12] +=
                                        BitOperations.PopCount(value43);
                                    if ((value43 & value30) != 0)
                                    {
                                        _ = Name10.Name24(value5[
                                            value24 + BitOperations.TrailingZeroCount(
                                                value43 & value30)]);
                                    }
                                }
                            }

                            value4.Name25(
                                value1.Slice(value17, Name10.Name15),
                                value19,
                                value18,
                                value16);
                            value17 += Name10.Name15;
                        }
                    }

                    
                    ReadOnlySpan<bool> value44 = Name10.Name26;
                    int value45 = 0;
                    int value46 = 0;
                    int value47 = 0;
                    int value48 = 0;
                    Name27 value49 = default;
                    for (int value50 = 0; value50 < value7.Length; value50++)
                    {
                        int value51 = value11[value50];
                        if (value51 == 0)
                        {
                            continue;
                        }

                        ref readonly Name9 value52 = ref value7[value50];
                        bool value53 = value44[value52.Name22];
                        if (value53)
                        {
                            value46 += value10[value50];
                            value48 += value51;
                        }
                        else
                        {
                            value45 += value10[value50];
                            value47 += value51;
                        }

                        value49 = value49.Name28(
                            Name29(value52),
                            value51,
                            value52.Name30,
                            value54: !value53);
                    }

                    int value55 = 0;
                    int value56 = 0;
                    int value57 = 0;
                    int value58 = 0;
                    int value59 = 0;
                    int value60 = 0;
                    int value61 = 0;
                    int value62 = 0;
                    int value63 = 0;
                    int value64 = 0;
                    int value65 = 0;
                    for (int value66 = 0; value66 < value2.Length; value66++)
                    {
                        Span<int> value67 = value13.Slice(value66 * value12, value12);
                        value67[0] += Name10.Name31 - value15[value66];
                        Name3 value68 = Name10.Name32(
                            value67,
                            value14.Slice(value66 * value12, value12),
                            value1[Name33(value66)].Name34);
                        value2[value66] = value68;
                        switch (value68.Name35)
                        {
                            case Name36.Name37: value55++; break;
                            case Name36.Name38: value56++; break;
                            case Name36.Name39: value57++; break;
                            case Name36.Name40: value58++; break;
                            case Name36.Name41: value59++; break;
                        }

                        value60 += value68.Name42;
                        if (value68.Name43)
                        {
                            value61++;
                        }

                        if (value68.Name44)
                        {
                            value62++;
                        }

                        value63 = checked(
                            value63 + Name45(value68));
                        value64 = checked(
                            value64 + Name46(value68));
                        value65 = checked(
                            value65 + Name47(value68));
                    }

                    int value69 = checked(value60 * Name10.Name48);
                    Name1 value70 = new(
                        value45,
                        value46,
                        value47,
                        value48,
                        value49,
                        value60,
                        value69,
                        value55,
                        value56,
                        value57,
                        value58,
                        value59,
                        value61,
                        value62,
                        Name10.Name14,
                        value63,
                        value64,
                        value65);
                    Name49(value70);
                    return value70;
                }
            // END_CITED
                    public const int Name55 = 22173;
                    public const int Name57 = 35086;
                    public const int Name59 = 1536;
                    public const int Name61 = 6468880;
                    public const int Name63 = 8;
                    public const int Name65 = 32768;
                    public const int Name67 = 3360;
                    public const int Name69 = 1920;
                    public const int Name70 = 7329016;
                    public static long Name53(Name1 value101) { return default!; }
                        public static void Name49(Name1 value73)
                {
                    long value74 = Name53(value73);
                    if (value73.Name54 > Name55
                        || value73.Name56 > Name57
                        || value73.Name58 > Name59
                        || value73.Name60 > Name61
                        || value73.Name62 > Name63
                        || value73.Name64 > Name65
                        || value73.Name66 > Name67
                        || value73.Name68 > Name69
                        || value74 > Name70)
                    {
                        throw new InvalidDataException(
                            $"…1"
                            + $"{value73.Name54}…2{value73.Name56}…3"
                            + $"{value73.Name58}…4"
                            + $"{value73.Name62}…5"
                            + $"{value73.Name64}…6"
                            + $"{value73.Name66}…7"
                            + $"{value73.Name68}…8"
                            + $"{value73.Name60}…9"
                            + $"{value74}…10"
                            + $"{Name55}…11"
                            + $"{Name57}…12"
                            + $"{Name59}…13"
                            + $"{Name63}…14"
                            + $"{Name65}…15"
                            + $"{Name67}…16"
                            + $"{Name69}…17"
                            + $"{Name61}…18"
                            + $"{Name70}…19");
                    }
                }
                    private static readonly bool[] Name12 = default!;
                    private static global::System.Runtime.Intrinsics.Vector128<ushort> Name19(global::System.ReadOnlySpan<ushort> value102, global::System.ReadOnlySpan<ushort> value103, int value104, global::System.Runtime.Intrinsics.Vector128<ushort> value105) { return default!; }
                    private static uint Name20(global::System.Runtime.Intrinsics.Vector128<ushort> value106, global::System.Runtime.Intrinsics.Vector128<ushort> value107) { return default!; }
                    private static global::System.Runtime.Intrinsics.Vector128<ushort> Name21(global::System.Runtime.Intrinsics.Vector128<ushort> value108) { return default!; }
                    private static int Name45(Name3 value109) { return default!; }
                    private static int Name46(Name3 value110) { return default!; }
                    private static int Name47(Name3 value111) { return default!; }
                    private static int Name33(int value112) { return default!; }
                    private static int Name29(Name9 value113) { return default!; }
                    private unsafe partial class Name4
                    {
                        internal readonly ushort[] Name6 = default!;
                        internal readonly ushort[] Name7 = default!;
                        internal static int Name16(int value114, int value115) { return default!; }
                    }
                    private unsafe partial interface Name5
                    {
                        void Name8(int value116);
                        void Name25(global::System.Span<Name2> value117, int value118, int value119, scoped global::System.ReadOnlySpan<ushort> value120);
                    }
                }
                public unsafe readonly partial record struct Name9
                {
                    public int Name22 { get; init; }
                    public int Name30 { get; init; }
                }
            }

            """";

        private const string Source0971 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0971
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(int value77, int value78, int value79, int value80, Name27 value81, int value82, int value83, int value84, int value85, int value86, int value87, int value88, int value89, int value90, int value91, int value92, int value93, int value94) { }
                    public int Name58 { get; init; }
                    public int Name62 { get; init; }
                    public int Name64 { get; init; }
                    public int Name66 { get; init; }
                    public int Name68 { get; init; }
                    public int Name54 { get; }
                    public int Name56 { get; }
                    public int Name60 { get; }
                }
                public static unsafe partial class Name10
                {
                    public const int Name15 = 32;
                    public const int Name17 = 16;
                    public const int Name18 = 2;
                    public const int Name14 = 8;
                    public const int Name31 = 4096;
                    public const int Name48 = 64;
                    public const int Name23 = 0;
                    public static readonly Name9[] Name11 = [new Name9 { Name22 = 0 }, new Name9 { Name22 = 256 }, new Name9 { Name22 = 257 }, new Name9 { Name22 = 258 }, new Name9 { Name22 = 259 }, new Name9 { Name22 = 260 }, new Name9 { Name22 = 261 }];
                    private static readonly ushort[] Name51 = default!;
                    public static readonly byte[] Name13 = default!;
                    public static readonly bool[] Name26 = default!;
                        public static Name9 Name52(int value75)
                {
                    if ((uint)value75 > ushort.MaxValue)
                    {
                        throw new ArgumentOutOfRangeException(nameof(value75));
                    }

                    ushort value76 = Name51[value75];
                    if (value76 >= Name11.Length || Name11[value76].Name22 != value75)
                    {
                        throw new ArgumentOutOfRangeException(nameof(value75), value75, "…1");
                    }

                    return Name11[value76];
                }
                        
                internal static ref readonly Name9 Name24(int value71)
                {
                    if ((uint)value71 <= ushort.MaxValue)
                    {
                        ref readonly Name9 value72 =
                            ref Name11[Name51[value71]];
                        if (value72.Name22 == value71)
                        {
                            return ref value72;
                        }
                    }

                    _ = Name52(value71);
                    throw new UnreachableException();
                }
                    internal static Name3 Name32(global::System.ReadOnlySpan<int> value95, global::System.ReadOnlySpan<int> value96, int value97) { return default!; }
                }
                public unsafe partial struct Name2
                {
                    public ushort Name34;
                }
                public unsafe readonly partial record struct Name27
                {
                    public Name27 Name28(int value98, int value99, int value100, bool value54) { return default!; }
                }
                public unsafe readonly partial record struct Name3
                {
                    public Name36 Name35 { get; init; }
                    public int Name42 { get; init; }
                    public bool Name43 { get; init; }
                    public bool Name44 { get; init; }
                }
                public enum Name36
                {
                    Name37 = 0,
                    Name38 = 1,
                    Name39 = 3,
                    Name40 = 4,
                    Name41 = 5,
                }
                public static unsafe partial class Name71
                {
            // BEGIN_CITED
                
                
                private static Name1 Name50<TParam1>(
                    Span<Name2> value1,
                    Span<Name3> value2,
                    Name4 value3,
                    ref TParam1 value4)
                    where TParam1 : Name5, allows ref struct
                {
                    Span<ushort> value5 = value3.Name6;
                    Span<ushort> value6 = value3.Name7;
                    value4.Name8(0);
                    ReadOnlySpan<Name9> value7 = Name10.Name11;
                    ReadOnlySpan<bool> value8 = Name12;
                    ReadOnlySpan<byte> value9 = Name10.Name13;
                    Span<int> value10 = stackalloc int[value7.Length];
                    Span<int> value11 = stackalloc int[value7.Length];

                    
                    
                    int value12 = value7.Length;
                    Span<int> value13 =
                        stackalloc int[Name10.Name14 * value12];
                    Span<int> value14 =
                        stackalloc int[Name10.Name14 * value12];
                    Span<int> value15 = stackalloc int[Name10.Name14];
                    Span<ushort> value16 = stackalloc ushort[Name10.Name15];
                    int value17 = 0;
                    for (int value18 = 0; value18 < Name10.Name15; value18++)
                    {
                        if (value18 + 1 < Name10.Name15)
                        {
                            value4.Name8(value18 + 1);
                        }

                        for (int value19 = 0; value19 < Name10.Name15; value19++)
                        {
                            int value20 = Name4.Name16(value19, value18);

                            int value21 =
                                ((value18 / Name10.Name17) * Name10.Name18
                                    + value19 / Name10.Name17)
                                * Name10.Name18;

                            
                            
                            
                            
                            const int value22 = 8;
                            for (int value23 = 0; value23 < Name10.Name15; value23 += 2 * value22)
                            {
                                int value24 = value20 + value23;
                                Vector128<ushort> value25 = Vector128.Create<ushort>(value5.Slice(value24));
                                Vector128<ushort> value26 = Vector128.Create<ushort>(value5.Slice(value24 + value22));
                                Vector128<ushort> value27 = Name19(value5, value6, value24, value25);
                                Vector128<ushort> value28 = Name19(value5, value6, value24 + value22, value26);
                                value27.CopyTo(value16.Slice(value23));
                                value28.CopyTo(value16.Slice(value23 + value22));

                                
                                
                                int value29 = value21 + value23 / Name10.Name17;
                                uint value30 = ~Name20(
                                    Vector128.Equals(value27, Vector128<ushort>.Zero),
                                    Vector128.Equals(value28, Vector128<ushort>.Zero)) & 0xFFFF;
                                Vector128<ushort> value31 = Name21(value27);
                                Vector128<ushort> value32 = Name21(value28);
                                uint value33 = Name20(
                                    Vector128.Equals(value25, Vector128<ushort>.Zero),
                                    Vector128.Equals(value26, Vector128<ushort>.Zero));
                                value15[value29] += 2 * value22 - BitOperations.PopCount(value33);

                                
                                
                                ushort value34 = value5[value24];
                                Vector128<ushort> value35 = Vector128.Create(value34);
                                int value36 = value9[value34];
                                if (value36 != 0
                                    && value7[value36].Name22 == value34
                                    && Vector128.EqualsAll(value25, value35)
                                    && Vector128.EqualsAll(value26, value35))
                                {
                                    value13[value29 * value12 + value36] += 2 * value22;
                                    value14[value29 * value12 + value36] +=
                                        value8[value36] ? 2 * value22 : 0;
                                    value10[value36] += BitOperations.PopCount(value30);
                                    value11[value36] += Vector128.Sum(value31 + value32);
                                    continue;
                                }

                                if (value34 == Name10.Name23
                                    && Vector128.EqualsAll(value25, value35)
                                    && Vector128.EqualsAll(value26, value35))
                                {
                                    continue;
                                }

                                for (int value37 = 1; value37 < value12; value37++)
                                {
                                    Vector128<ushort> value38 = Vector128.Create((ushort)value7[value37].Name22);
                                    Vector128<ushort> value39 = Vector128.Equals(value25, value38);
                                    Vector128<ushort> value40 = Vector128.Equals(value26, value38);
                                    uint value41 = Name20(value39, value40);
                                    if (value41 == 0)   // <- MUST-FIRE here
                                    {
                                        continue;
                                    }

                                    value33 |= value41;
                                    int value42 = BitOperations.PopCount(value41);
                                    value13[value29 * value12 + value37] += value42;
                                    value14[value29 * value12 + value37] +=
                                        value8[value37] ? value42 : 0;
                                    value10[value37] +=
                                        BitOperations.PopCount(value41 & value30);
                                    value11[value37] += Vector128.Sum(
                                        (value31 & value39) + (value32 & value40));
                                }

                                
                                
                                uint value43 = ~value33 & 0xFFFF;
                                if (value43 != 0)
                                {
                                    value13[value29 * value12] +=
                                        BitOperations.PopCount(value43);
                                    if ((value43 & value30) != 0)
                                    {
                                        _ = Name10.Name24(value5[
                                            value24 + BitOperations.TrailingZeroCount(
                                                value43 & value30)]);
                                    }
                                }
                            }

                            value4.Name25(
                                value1.Slice(value17, Name10.Name15),
                                value19,
                                value18,
                                value16);
                            value17 += Name10.Name15;
                        }
                    }

                    
                    ReadOnlySpan<bool> value44 = Name10.Name26;
                    int value45 = 0;
                    int value46 = 0;
                    int value47 = 0;
                    int value48 = 0;
                    Name27 value49 = default;
                    for (int value50 = 0; value50 < value7.Length; value50++)
                    {
                        int value51 = value11[value50];
                        if (value51 == 0)
                        {
                            continue;
                        }

                        ref readonly Name9 value52 = ref value7[value50];
                        bool value53 = value44[value52.Name22];
                        if (value53)
                        {
                            value46 += value10[value50];
                            value48 += value51;
                        }
                        else
                        {
                            value45 += value10[value50];
                            value47 += value51;
                        }

                        value49 = value49.Name28(
                            Name29(value52),
                            value51,
                            value52.Name30,
                            value54: !value53);
                    }

                    int value55 = 0;
                    int value56 = 0;
                    int value57 = 0;
                    int value58 = 0;
                    int value59 = 0;
                    int value60 = 0;
                    int value61 = 0;
                    int value62 = 0;
                    int value63 = 0;
                    int value64 = 0;
                    int value65 = 0;
                    for (int value66 = 0; value66 < value2.Length; value66++)
                    {
                        Span<int> value67 = value13.Slice(value66 * value12, value12);
                        value67[0] += Name10.Name31 - value15[value66];
                        Name3 value68 = Name10.Name32(
                            value67,
                            value14.Slice(value66 * value12, value12),
                            value1[Name33(value66)].Name34);
                        value2[value66] = value68;
                        switch (value68.Name35)
                        {
                            case Name36.Name37: value55++; break;
                            case Name36.Name38: value56++; break;
                            case Name36.Name39: value57++; break;
                            case Name36.Name40: value58++; break;
                            case Name36.Name41: value59++; break;
                        }

                        value60 += value68.Name42;
                        if (value68.Name43)
                        {
                            value61++;
                        }

                        if (value68.Name44)
                        {
                            value62++;
                        }

                        value63 = checked(
                            value63 + Name45(value68));
                        value64 = checked(
                            value64 + Name46(value68));
                        value65 = checked(
                            value65 + Name47(value68));
                    }

                    int value69 = checked(value60 * Name10.Name48);
                    Name1 value70 = new(
                        value45,
                        value46,
                        value47,
                        value48,
                        value49,
                        value60,
                        value69,
                        value55,
                        value56,
                        value57,
                        value58,
                        value59,
                        value61,
                        value62,
                        Name10.Name14,
                        value63,
                        value64,
                        value65);
                    Name49(value70);
                    return value70;
                }
            // END_CITED
                    public const int Name55 = 22173;
                    public const int Name57 = 35086;
                    public const int Name59 = 1536;
                    public const int Name61 = 6468880;
                    public const int Name63 = 8;
                    public const int Name65 = 32768;
                    public const int Name67 = 3360;
                    public const int Name69 = 1920;
                    public const int Name70 = 7329016;
                    public static long Name53(Name1 value101) { return default!; }
                        public static void Name49(Name1 value73)
                {
                    long value74 = Name53(value73);
                    if (value73.Name54 > Name55
                        || value73.Name56 > Name57
                        || value73.Name58 > Name59
                        || value73.Name60 > Name61
                        || value73.Name62 > Name63
                        || value73.Name64 > Name65
                        || value73.Name66 > Name67
                        || value73.Name68 > Name69
                        || value74 > Name70)
                    {
                        throw new InvalidDataException(
                            $"…1"
                            + $"{value73.Name54}…2{value73.Name56}…3"
                            + $"{value73.Name58}…4"
                            + $"{value73.Name62}…5"
                            + $"{value73.Name64}…6"
                            + $"{value73.Name66}…7"
                            + $"{value73.Name68}…8"
                            + $"{value73.Name60}…9"
                            + $"{value74}…10"
                            + $"{Name55}…11"
                            + $"{Name57}…12"
                            + $"{Name59}…13"
                            + $"{Name63}…14"
                            + $"{Name65}…15"
                            + $"{Name67}…16"
                            + $"{Name69}…17"
                            + $"{Name61}…18"
                            + $"{Name70}…19");
                    }
                }
                    private static readonly bool[] Name12 = [false, false, true, true, false, true, false];
                    private static global::System.Runtime.Intrinsics.Vector128<ushort> Name19(global::System.ReadOnlySpan<ushort> value102, global::System.ReadOnlySpan<ushort> value103, int value104, global::System.Runtime.Intrinsics.Vector128<ushort> value105) { return default!; }
                    private static uint Name20(global::System.Runtime.Intrinsics.Vector128<ushort> value106, global::System.Runtime.Intrinsics.Vector128<ushort> value107) =>
                            global::System.Runtime.Intrinsics.Vector128.ExtractMostSignificantBits(value106)
                            | (global::System.Runtime.Intrinsics.Vector128.ExtractMostSignificantBits(value107) << global::System.Runtime.Intrinsics.Vector128<ushort>.Count);
                    private static global::System.Runtime.Intrinsics.Vector128<ushort> Name21(global::System.Runtime.Intrinsics.Vector128<ushort> value108) { return default!; }
                    private static int Name45(Name3 value109) { return default!; }
                    private static int Name46(Name3 value110) { return default!; }
                    private static int Name47(Name3 value111) { return default!; }
                    private static int Name33(int value112) { return default!; }
                    private static int Name29(Name9 value113) { return default!; }
                    private unsafe partial class Name4
                    {
                        internal readonly ushort[] Name6 = default!;
                        internal readonly ushort[] Name7 = default!;
                        internal static int Name16(int value114, int value115) { return default!; }
                    }
                    private unsafe partial interface Name5
                    {
                        void Name8(int value116);
                        void Name25(global::System.Span<Name2> value117, int value118, int value119, scoped global::System.ReadOnlySpan<ushort> value120);
                    }
                }
                public unsafe readonly partial record struct Name9
                {
                    public int Name22 { get; init; }
                    public int Name30 { get; init; }
                }
            }

            """";

        private const string Source0972 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0972
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(int value77, int value78, int value79, int value80, Name27 value81, int value82, int value83, int value84, int value85, int value86, int value87, int value88, int value89, int value90, int value91, int value92, int value93, int value94) { }
                    public int Name58 { get; init; }
                    public int Name62 { get; init; }
                    public int Name64 { get; init; }
                    public int Name66 { get; init; }
                    public int Name68 { get; init; }
                    public int Name54 { get; }
                    public int Name56 { get; }
                    public int Name60 { get; }
                }
                public static unsafe partial class Name10
                {
                    public const int Name15 = 32;
                    public const int Name17 = 16;
                    public const int Name18 = 2;
                    public const int Name14 = 8;
                    public const int Name31 = 4096;
                    public const int Name48 = 64;
                    public const int Name23 = 0;
                    public static readonly Name9[] Name11 = default!;
                    private static readonly ushort[] Name51 = default!;
                    public static readonly byte[] Name13 = default!;
                    public static readonly bool[] Name26 = default!;
                        public static Name9 Name52(int value75)
                {
                    if ((uint)value75 > ushort.MaxValue)
                    {
                        throw new ArgumentOutOfRangeException(nameof(value75));
                    }

                    ushort value76 = Name51[value75];
                    if (value76 >= Name11.Length || Name11[value76].Name22 != value75)
                    {
                        throw new ArgumentOutOfRangeException(nameof(value75), value75, "…1");
                    }

                    return Name11[value76];
                }
                        
                internal static ref readonly Name9 Name24(int value71)
                {
                    if ((uint)value71 <= ushort.MaxValue)
                    {
                        ref readonly Name9 value72 =
                            ref Name11[Name51[value71]];
                        if (value72.Name22 == value71)
                        {
                            return ref value72;
                        }
                    }

                    _ = Name52(value71);
                    throw new UnreachableException();
                }
                    internal static Name3 Name32(global::System.ReadOnlySpan<int> value95, global::System.ReadOnlySpan<int> value96, int value97) { return default!; }
                }
                public unsafe partial struct Name2
                {
                    public ushort Name34;
                }
                public unsafe readonly partial record struct Name27
                {
                    public Name27 Name28(int value98, int value99, int value100, bool value54) { return default!; }
                }
                public unsafe readonly partial record struct Name3
                {
                    public Name36 Name35 { get; init; }
                    public int Name42 { get; init; }
                    public bool Name43 { get; init; }
                    public bool Name44 { get; init; }
                }
                public enum Name36
                {
                    Name37 = 0,
                    Name38 = 1,
                    Name39 = 3,
                    Name40 = 4,
                    Name41 = 5,
                }
                public static unsafe partial class Name71
                {
            // BEGIN_CITED
                
                
                private static Name1 Name50<TParam1>(
                    Span<Name2> value1,
                    Span<Name3> value2,
                    Name4 value3,
                    ref TParam1 value4)
                    where TParam1 : Name5, allows ref struct
                {
                    Span<ushort> value5 = value3.Name6;
                    Span<ushort> value6 = value3.Name7;
                    value4.Name8(0);
                    ReadOnlySpan<Name9> value7 = Name10.Name11;
                    ReadOnlySpan<bool> value8 = Name12;
                    ReadOnlySpan<byte> value9 = Name10.Name13;
                    Span<int> value10 = stackalloc int[value7.Length];
                    Span<int> value11 = stackalloc int[value7.Length];

                    
                    
                    int value12 = value7.Length;
                    Span<int> value13 =
                        stackalloc int[Name10.Name14 * value12];
                    Span<int> value14 =
                        stackalloc int[Name10.Name14 * value12];
                    Span<int> value15 = stackalloc int[Name10.Name14];
                    Span<ushort> value16 = stackalloc ushort[Name10.Name15];
                    int value17 = 0;
                    for (int value18 = 0; value18 < Name10.Name15; value18++)
                    {
                        if (value18 + 1 < Name10.Name15)
                        {
                            value4.Name8(value18 + 1);
                        }

                        for (int value19 = 0; value19 < Name10.Name15; value19++)
                        {
                            int value20 = Name4.Name16(value19, value18);

                            int value21 =
                                ((value18 / Name10.Name17) * Name10.Name18
                                    + value19 / Name10.Name17)
                                * Name10.Name18;

                            
                            
                            
                            
                            const int value22 = 8;
                            for (int value23 = 0; value23 < Name10.Name15; value23 += 2 * value22)
                            {
                                int value24 = value20 + value23;
                                Vector128<ushort> value25 = Vector128.Create<ushort>(value5.Slice(value24));
                                Vector128<ushort> value26 = Vector128.Create<ushort>(value5.Slice(value24 + value22));
                                Vector128<ushort> value27 = Name19(value5, value6, value24, value25);
                                Vector128<ushort> value28 = Name19(value5, value6, value24 + value22, value26);
                                value27.CopyTo(value16.Slice(value23));
                                value28.CopyTo(value16.Slice(value23 + value22));

                                
                                
                                int value29 = value21 + value23 / Name10.Name17;
                                uint value30 = ~Name20(
                                    Vector128.Equals(value27, Vector128<ushort>.Zero),
                                    Vector128.Equals(value28, Vector128<ushort>.Zero)) & 0xFFFF;
                                Vector128<ushort> value31 = Name21(value27);
                                Vector128<ushort> value32 = Name21(value28);
                                uint value33 = Name20(
                                    Vector128.Equals(value25, Vector128<ushort>.Zero),
                                    Vector128.Equals(value26, Vector128<ushort>.Zero));
                                value15[value29] += 2 * value22 - BitOperations.PopCount(value33);

                                
                                
                                ushort value34 = value5[value24];
                                Vector128<ushort> value35 = Vector128.Create(value34);
                                int value36 = value9[value34];
                                if (value36 != 0
                                    && value7[value36].Name22 == value34
                                    && Vector128.EqualsAll(value25, value35)
                                    && Vector128.EqualsAll(value26, value35))
                                {
                                    value13[value29 * value12 + value36] += 2 * value22;
                                    value14[value29 * value12 + value36] +=
                                        value8[value36] ? 2 * value22 : 0;
                                    value10[value36] += BitOperations.PopCount(value30);
                                    value11[value36] += Vector128.Sum(value31 + value32);
                                    continue;
                                }

                                if (value34 == Name10.Name23
                                    && Vector128.EqualsAll(value25, value35)
                                    && Vector128.EqualsAll(value26, value35))
                                {
                                    continue;
                                }

                                for (int value37 = 1; value37 < value12; value37++)
                                {
                                    Vector128<ushort> value38 = Vector128.Create((ushort)value7[value37].Name22);
                                    Vector128<ushort> value39 = Vector128.Equals(value25, value38);
                                    Vector128<ushort> value40 = Vector128.Equals(value26, value38);
                                    uint value41 = Name20(value39, value40);
                                    if (value41 == 0)
                                    {
                                        continue;
                                    }

                                    value33 |= value41;
                                    int value42 = BitOperations.PopCount(value41);
                                    value13[value29 * value12 + value37] += value42;
                                    value14[value29 * value12 + value37] +=
                                        value8[value37] ? value42 : 0;
                                    value10[value37] +=
                                        BitOperations.PopCount(value41 & value30);
                                    value11[value37] += Vector128.Sum(
                                        (value31 & value39) + (value32 & value40));
                                }

                                
                                
                                uint value43 = ~value33 & 0xFFFF;
                                if (value43 != 0)
                                {
                                    value13[value29 * value12] +=
                                        BitOperations.PopCount(value43);
                                    if ((value43 & value30) != 0)
                                    {
                                        _ = Name10.Name24(value5[
                                            value24 + BitOperations.TrailingZeroCount(
                                                value43 & value30)]);
                                    }
                                }
                            }

                            value4.Name25(
                                value1.Slice(value17, Name10.Name15),
                                value19,
                                value18,
                                value16);
                            value17 += Name10.Name15;
                        }
                    }

                    
                    ReadOnlySpan<bool> value44 = Name10.Name26;
                    int value45 = 0;
                    int value46 = 0;
                    int value47 = 0;
                    int value48 = 0;
                    Name27 value49 = default;
                    for (int value50 = 0; value50 < value7.Length; value50++)
                    {
                        int value51 = value11[value50];
                        if (value51 == 0)   // <- MUST-FIRE here
                        {
                            continue;
                        }

                        ref readonly Name9 value52 = ref value7[value50];
                        bool value53 = value44[value52.Name22];
                        if (value53)
                        {
                            value46 += value10[value50];
                            value48 += value51;
                        }
                        else
                        {
                            value45 += value10[value50];
                            value47 += value51;
                        }

                        value49 = value49.Name28(
                            Name29(value52),
                            value51,
                            value52.Name30,
                            value54: !value53);
                    }

                    int value55 = 0;
                    int value56 = 0;
                    int value57 = 0;
                    int value58 = 0;
                    int value59 = 0;
                    int value60 = 0;
                    int value61 = 0;
                    int value62 = 0;
                    int value63 = 0;
                    int value64 = 0;
                    int value65 = 0;
                    for (int value66 = 0; value66 < value2.Length; value66++)
                    {
                        Span<int> value67 = value13.Slice(value66 * value12, value12);
                        value67[0] += Name10.Name31 - value15[value66];
                        Name3 value68 = Name10.Name32(
                            value67,
                            value14.Slice(value66 * value12, value12),
                            value1[Name33(value66)].Name34);
                        value2[value66] = value68;
                        switch (value68.Name35)
                        {
                            case Name36.Name37: value55++; break;
                            case Name36.Name38: value56++; break;
                            case Name36.Name39: value57++; break;
                            case Name36.Name40: value58++; break;
                            case Name36.Name41: value59++; break;
                        }

                        value60 += value68.Name42;
                        if (value68.Name43)
                        {
                            value61++;
                        }

                        if (value68.Name44)
                        {
                            value62++;
                        }

                        value63 = checked(
                            value63 + Name45(value68));
                        value64 = checked(
                            value64 + Name46(value68));
                        value65 = checked(
                            value65 + Name47(value68));
                    }

                    int value69 = checked(value60 * Name10.Name48);
                    Name1 value70 = new(
                        value45,
                        value46,
                        value47,
                        value48,
                        value49,
                        value60,
                        value69,
                        value55,
                        value56,
                        value57,
                        value58,
                        value59,
                        value61,
                        value62,
                        Name10.Name14,
                        value63,
                        value64,
                        value65);
                    Name49(value70);
                    return value70;
                }
            // END_CITED
                    public const int Name55 = 22173;
                    public const int Name57 = 35086;
                    public const int Name59 = 1536;
                    public const int Name61 = 6468880;
                    public const int Name63 = 8;
                    public const int Name65 = 32768;
                    public const int Name67 = 3360;
                    public const int Name69 = 1920;
                    public const int Name70 = 7329016;
                    public static long Name53(Name1 value101) { return default!; }
                        public static void Name49(Name1 value73)
                {
                    long value74 = Name53(value73);
                    if (value73.Name54 > Name55
                        || value73.Name56 > Name57
                        || value73.Name58 > Name59
                        || value73.Name60 > Name61
                        || value73.Name62 > Name63
                        || value73.Name64 > Name65
                        || value73.Name66 > Name67
                        || value73.Name68 > Name69
                        || value74 > Name70)
                    {
                        throw new InvalidDataException(
                            $"…1"
                            + $"{value73.Name54}…2{value73.Name56}…3"
                            + $"{value73.Name58}…4"
                            + $"{value73.Name62}…5"
                            + $"{value73.Name64}…6"
                            + $"{value73.Name66}…7"
                            + $"{value73.Name68}…8"
                            + $"{value73.Name60}…9"
                            + $"{value74}…10"
                            + $"{Name55}…11"
                            + $"{Name57}…12"
                            + $"{Name59}…13"
                            + $"{Name63}…14"
                            + $"{Name65}…15"
                            + $"{Name67}…16"
                            + $"{Name69}…17"
                            + $"{Name61}…18"
                            + $"{Name70}…19");
                    }
                }
                    private static readonly bool[] Name12 = default!;
                    private static global::System.Runtime.Intrinsics.Vector128<ushort> Name19(global::System.ReadOnlySpan<ushort> value102, global::System.ReadOnlySpan<ushort> value103, int value104, global::System.Runtime.Intrinsics.Vector128<ushort> value105) { return default!; }
                    private static uint Name20(global::System.Runtime.Intrinsics.Vector128<ushort> value106, global::System.Runtime.Intrinsics.Vector128<ushort> value107) { return default!; }
                    private static global::System.Runtime.Intrinsics.Vector128<ushort> Name21(global::System.Runtime.Intrinsics.Vector128<ushort> value108) { return default!; }
                    private static int Name45(Name3 value109) { return default!; }
                    private static int Name46(Name3 value110) { return default!; }
                    private static int Name47(Name3 value111) { return default!; }
                    private static int Name33(int value112) { return default!; }
                    private static int Name29(Name9 value113) { return default!; }
                    private unsafe partial class Name4
                    {
                        internal readonly ushort[] Name6 = default!;
                        internal readonly ushort[] Name7 = default!;
                        internal static int Name16(int value114, int value115) { return default!; }
                    }
                    private unsafe partial interface Name5
                    {
                        void Name8(int value116);
                        void Name25(global::System.Span<Name2> value117, int value118, int value119, scoped global::System.ReadOnlySpan<ushort> value120);
                    }
                }
                public unsafe readonly partial record struct Name9
                {
                    public int Name22 { get; init; }
                    public int Name30 { get; init; }
                }
            }

            """";

        private const string Source0973 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0973
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(int value77, int value78, int value79, int value80, Name27 value81, int value82, int value83, int value84, int value85, int value86, int value87, int value88, int value89, int value90, int value91, int value92, int value93, int value94) { }
                    public int Name58 { get; init; }
                    public int Name62 { get; init; }
                    public int Name64 { get; init; }
                    public int Name66 { get; init; }
                    public int Name68 { get; init; }
                    public int Name54 { get; }
                    public int Name56 { get; }
                    public int Name60 { get; }
                }
                public static unsafe partial class Name10
                {
                    public const int Name15 = 32;
                    public const int Name17 = 16;
                    public const int Name18 = 2;
                    public const int Name14 = 8;
                    public const int Name31 = 4096;
                    public const int Name48 = 64;
                    public const int Name23 = 0;
                    public static readonly Name9[] Name11 = default!;
                    private static readonly ushort[] Name51 = default!;
                    public static readonly byte[] Name13 = default!;
                    public static readonly bool[] Name26 = default!;
                        public static Name9 Name52(int value75)
                {
                    if ((uint)value75 > ushort.MaxValue)
                    {
                        throw new ArgumentOutOfRangeException(nameof(value75));
                    }

                    ushort value76 = Name51[value75];
                    if (value76 >= Name11.Length || Name11[value76].Name22 != value75)
                    {
                        throw new ArgumentOutOfRangeException(nameof(value75), value75, "…1");
                    }

                    return Name11[value76];
                }
                        
                internal static ref readonly Name9 Name24(int value71)
                {
                    if ((uint)value71 <= ushort.MaxValue)
                    {
                        ref readonly Name9 value72 =
                            ref Name11[Name51[value71]];
                        if (value72.Name22 == value71)
                        {
                            return ref value72;
                        }
                    }

                    _ = Name52(value71);
                    throw new UnreachableException();
                }
                    internal static Name3 Name32(global::System.ReadOnlySpan<int> value95, global::System.ReadOnlySpan<int> value96, int value97) { return default!; }
                }
                public unsafe partial struct Name2
                {
                    public ushort Name34;
                }
                public unsafe readonly partial record struct Name27
                {
                    public Name27 Name28(int value98, int value99, int value100, bool value54) { return default!; }
                }
                public unsafe readonly partial record struct Name3
                {
                    public Name36 Name35 { get; init; }
                    public int Name42 { get; init; }
                    public bool Name43 { get; init; }
                    public bool Name44 { get; init; }
                }
                public enum Name36
                {
                    Name37 = 0,
                    Name38 = 1,
                    Name39 = 3,
                    Name40 = 4,
                    Name41 = 5,
                }
                public static unsafe partial class Name71
                {
            // BEGIN_CITED
                
                
                private static Name1 Name50<TParam1>(
                    Span<Name2> value1,
                    Span<Name3> value2,
                    Name4 value3,
                    ref TParam1 value4)
                    where TParam1 : Name5, allows ref struct
                {
                    Span<ushort> value5 = value3.Name6;
                    Span<ushort> value6 = value3.Name7;
                    value4.Name8(0);
                    ReadOnlySpan<Name9> value7 = Name10.Name11;
                    ReadOnlySpan<bool> value8 = Name12;
                    ReadOnlySpan<byte> value9 = Name10.Name13;
                    Span<int> value10 = stackalloc int[value7.Length];
                    Span<int> value11 = stackalloc int[value7.Length];

                    
                    
                    int value12 = value7.Length;
                    Span<int> value13 =
                        stackalloc int[Name10.Name14 * value12];
                    Span<int> value14 =
                        stackalloc int[Name10.Name14 * value12];
                    Span<int> value15 = stackalloc int[Name10.Name14];
                    Span<ushort> value16 = stackalloc ushort[Name10.Name15];
                    int value17 = 0;
                    for (int value18 = 0; value18 < Name10.Name15; value18++)
                    {
                        if (value18 + 1 < Name10.Name15)
                        {
                            value4.Name8(value18 + 1);
                        }

                        for (int value19 = 0; value19 < Name10.Name15; value19++)
                        {
                            int value20 = Name4.Name16(value19, value18);

                            int value21 =
                                ((value18 / Name10.Name17) * Name10.Name18
                                    + value19 / Name10.Name17)
                                * Name10.Name18;

                            
                            
                            
                            
                            const int value22 = 8;
                            for (int value23 = 0; value23 < Name10.Name15; value23 += 2 * value22)
                            {
                                int value24 = value20 + value23;
                                Vector128<ushort> value25 = Vector128.Create<ushort>(value5.Slice(value24));
                                Vector128<ushort> value26 = Vector128.Create<ushort>(value5.Slice(value24 + value22));
                                Vector128<ushort> value27 = Name19(value5, value6, value24, value25);
                                Vector128<ushort> value28 = Name19(value5, value6, value24 + value22, value26);
                                value27.CopyTo(value16.Slice(value23));
                                value28.CopyTo(value16.Slice(value23 + value22));

                                
                                
                                int value29 = value21 + value23 / Name10.Name17;
                                uint value30 = ~Name20(
                                    Vector128.Equals(value27, Vector128<ushort>.Zero),
                                    Vector128.Equals(value28, Vector128<ushort>.Zero)) & 0xFFFF;
                                Vector128<ushort> value31 = Name21(value27);
                                Vector128<ushort> value32 = Name21(value28);
                                uint value33 = Name20(
                                    Vector128.Equals(value25, Vector128<ushort>.Zero),
                                    Vector128.Equals(value26, Vector128<ushort>.Zero));
                                value15[value29] += 2 * value22 - BitOperations.PopCount(value33);

                                
                                
                                ushort value34 = value5[value24];
                                Vector128<ushort> value35 = Vector128.Create(value34);
                                int value36 = value9[value34];
                                if (value36 != 0
                                    && value7[value36].Name22 == value34
                                    && Vector128.EqualsAll(value25, value35)
                                    && Vector128.EqualsAll(value26, value35))
                                {
                                    value13[value29 * value12 + value36] += 2 * value22;
                                    value14[value29 * value12 + value36] +=
                                        value8[value36] ? 2 * value22 : 0;
                                    value10[value36] += BitOperations.PopCount(value30);
                                    value11[value36] += Vector128.Sum(value31 + value32);
                                    continue;
                                }

                                if (value34 == Name10.Name23
                                    && Vector128.EqualsAll(value25, value35)
                                    && Vector128.EqualsAll(value26, value35))
                                {
                                    continue;
                                }

                                for (int value37 = 1; value37 < value12; value37++)
                                {
                                    Vector128<ushort> value38 = Vector128.Create((ushort)value7[value37].Name22);
                                    Vector128<ushort> value39 = Vector128.Equals(value25, value38);
                                    Vector128<ushort> value40 = Vector128.Equals(value26, value38);
                                    uint value41 = Name20(value39, value40);
                                    if (value41 == 0)
                                    {
                                        continue;
                                    }

                                    value33 |= value41;
                                    int value42 = BitOperations.PopCount(value41);
                                    value13[value29 * value12 + value37] += value42;
                                    value14[value29 * value12 + value37] +=
                                        value8[value37] ? value42 : 0;
                                    value10[value37] +=
                                        BitOperations.PopCount(value41 & value30);
                                    value11[value37] += Vector128.Sum(
                                        (value31 & value39) + (value32 & value40));
                                }

                                
                                
                                uint value43 = ~value33 & 0xFFFF;
                                if (value43 != 0)
                                {
                                    value13[value29 * value12] +=
                                        BitOperations.PopCount(value43);
                                    if ((value43 & value30) != 0)
                                    {
                                        _ = Name10.Name24(value5[
                                            value24 + BitOperations.TrailingZeroCount(
                                                value43 & value30)]);
                                    }
                                }
                            }

                            value4.Name25(
                                value1.Slice(value17, Name10.Name15),
                                value19,
                                value18,
                                value16);
                            value17 += Name10.Name15;
                        }
                    }

                    
                    ReadOnlySpan<bool> value44 = Name10.Name26;
                    int value45 = 0;
                    int value46 = 0;
                    int value47 = 0;
                    int value48 = 0;
                    Name27 value49 = default;
                    for (int value50 = 0; value50 < value7.Length; value50++)
                    {
                        int value51 = value11[value50];
                        if (value51 == 0)
                        {
                            continue;
                        }

                        ref readonly Name9 value52 = ref value7[value50];
                        bool value53 = value44[value52.Name22];
                        if (value53)
                        {
                            value46 += value10[value50];
                            value48 += value51;
                        }
                        else
                        {
                            value45 += value10[value50];
                            value47 += value51;
                        }

                        value49 = value49.Name28(
                            Name29(value52),
                            value51,
                            value52.Name30,
                            value54: !value53);
                    }

                    int value55 = 0;
                    int value56 = 0;
                    int value57 = 0;
                    int value58 = 0;
                    int value59 = 0;
                    int value60 = 0;
                    int value61 = 0;
                    int value62 = 0;
                    int value63 = 0;
                    int value64 = 0;
                    int value65 = 0;
                    for (int value66 = 0; value66 < value2.Length; value66++)
                    {
                        Span<int> value67 = value13.Slice(value66 * value12, value12);
                        value67[0] += Name10.Name31 - value15[value66];
                        Name3 value68 = Name10.Name32(
                            value67,
                            value14.Slice(value66 * value12, value12),
                            value1[Name33(value66)].Name34);
                        value2[value66] = value68;
                        switch (value68.Name35)   // <- MUST-FIRE here
                        {
                            case Name36.Name37: value55++; break;
                            case Name36.Name38: value56++; break;
                            case Name36.Name39: value57++; break;
                            case Name36.Name40: value58++; break;
                            case Name36.Name41: value59++; break;
                        }

                        value60 += value68.Name42;
                        if (value68.Name43)
                        {
                            value61++;
                        }

                        if (value68.Name44)
                        {
                            value62++;
                        }

                        value63 = checked(
                            value63 + Name45(value68));
                        value64 = checked(
                            value64 + Name46(value68));
                        value65 = checked(
                            value65 + Name47(value68));
                    }

                    int value69 = checked(value60 * Name10.Name48);
                    Name1 value70 = new(
                        value45,
                        value46,
                        value47,
                        value48,
                        value49,
                        value60,
                        value69,
                        value55,
                        value56,
                        value57,
                        value58,
                        value59,
                        value61,
                        value62,
                        Name10.Name14,
                        value63,
                        value64,
                        value65);
                    Name49(value70);
                    return value70;
                }
            // END_CITED
                    public const int Name55 = 22173;
                    public const int Name57 = 35086;
                    public const int Name59 = 1536;
                    public const int Name61 = 6468880;
                    public const int Name63 = 8;
                    public const int Name65 = 32768;
                    public const int Name67 = 3360;
                    public const int Name69 = 1920;
                    public const int Name70 = 7329016;
                    public static long Name53(Name1 value101) { return default!; }
                        public static void Name49(Name1 value73)
                {
                    long value74 = Name53(value73);
                    if (value73.Name54 > Name55
                        || value73.Name56 > Name57
                        || value73.Name58 > Name59
                        || value73.Name60 > Name61
                        || value73.Name62 > Name63
                        || value73.Name64 > Name65
                        || value73.Name66 > Name67
                        || value73.Name68 > Name69
                        || value74 > Name70)
                    {
                        throw new InvalidDataException(
                            $"…1"
                            + $"{value73.Name54}…2{value73.Name56}…3"
                            + $"{value73.Name58}…4"
                            + $"{value73.Name62}…5"
                            + $"{value73.Name64}…6"
                            + $"{value73.Name66}…7"
                            + $"{value73.Name68}…8"
                            + $"{value73.Name60}…9"
                            + $"{value74}…10"
                            + $"{Name55}…11"
                            + $"{Name57}…12"
                            + $"{Name59}…13"
                            + $"{Name63}…14"
                            + $"{Name65}…15"
                            + $"{Name67}…16"
                            + $"{Name69}…17"
                            + $"{Name61}…18"
                            + $"{Name70}…19");
                    }
                }
                    private static readonly bool[] Name12 = default!;
                    private static global::System.Runtime.Intrinsics.Vector128<ushort> Name19(global::System.ReadOnlySpan<ushort> value102, global::System.ReadOnlySpan<ushort> value103, int value104, global::System.Runtime.Intrinsics.Vector128<ushort> value105) { return default!; }
                    private static uint Name20(global::System.Runtime.Intrinsics.Vector128<ushort> value106, global::System.Runtime.Intrinsics.Vector128<ushort> value107) { return default!; }
                    private static global::System.Runtime.Intrinsics.Vector128<ushort> Name21(global::System.Runtime.Intrinsics.Vector128<ushort> value108) { return default!; }
                    private static int Name45(Name3 value109) { return default!; }
                    private static int Name46(Name3 value110) { return default!; }
                    private static int Name47(Name3 value111) { return default!; }
                    private static int Name33(int value112) { return default!; }
                    private static int Name29(Name9 value113) { return default!; }
                    private unsafe partial class Name4
                    {
                        internal readonly ushort[] Name6 = default!;
                        internal readonly ushort[] Name7 = default!;
                        internal static int Name16(int value114, int value115) { return default!; }
                    }
                    private unsafe partial interface Name5
                    {
                        void Name8(int value116);
                        void Name25(global::System.Span<Name2> value117, int value118, int value119, scoped global::System.ReadOnlySpan<ushort> value120);
                    }
                }
                public unsafe readonly partial record struct Name9
                {
                    public int Name22 { get; init; }
                    public int Name30 { get; init; }
                }
            }

            """";

        private const string Source0974 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0974
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name5 Name4 { get; init; }
                }
                public static unsafe partial class Name14
                {
                    public static readonly Name30[] Name15 = default!;
                    public static readonly byte[] Name25 = default!;
                    public static readonly bool[] Name21 = default!;
                }
                public unsafe readonly partial record struct Name2
                {
                    public int Name27 { get; init; }
                    public int Name17 { get; init; }
                    public int Name18 { get; init; }
                    public int Name28 { get; init; }
                    public int Name23 { get; init; }
                }
                public static unsafe partial class Name29
                {
            // BEGIN_CITED
                private static void Name24<
                    TParam1,
                    TParam2>(
                    ReadOnlySpan<ushort> value1,
                    Name1 value2,
                    Name2 value3,
                    ref TParam1 value4,
                    ref TParam2 value5)
                    where TParam1 : Name3<ushort>, allows ref struct
                    where TParam2 : Name3<uint>, allows ref struct
                {
                    if (value2.Name4 is not (   // <- MUST-NOT-FIRE here
                        Name5.Name6
                        or Name5.Name7
                        or Name5.Name8))
                    {
                        return;
                    }

                    
                    
                    Span<ushort> value6 = (Name9 ??= new Name10()).Name11;
                    Name12(value1, value6);
                    if (value2.Name4 == Name5.Name6)
                    {
                        foreach (ref ushort value7 in value6)
                        {
                            value4.Name13(value7);
                        }

                        return;
                    }

                    Span<int> value8 = stackalloc int[Name14.Name15.Length];
                    Name16(
                        value1,
                        ref value4,
                        value3.Name17,
                        value3.Name18,
                        value8);
                    Name19(
                        value6,
                        value3,
                        value8,
                        ref value5);

                    int value9 = 0;
                    for (int value10 = 0;
                        value10 < value3.Name18;
                        value10++)
                    {
                        ushort value11 = value4.Name20(
                            value3.Name17 + value10);
                        if (!Name14.Name21[value11])
                        {
                            continue;
                        }

                        for (int value12 = 0; value12 < Name22; value12++)
                        {
                            value5.Name13(
                                checked(
                                    (uint)(value11 * Name22 + value12)));
                            value9++;
                        }
                    }

                    if (value9 != value3.Name23)
                    {
                        throw new InvalidDataException(
                            "…1");
                    }
                }
            // END_CITED
                    public const int Name22 = 6;
                    private static Name29.Name10? Name9 = default!;
                        private static void Name19<TParam4>(
                    scoped ReadOnlySpan<ushort> value23,
                    Name2 value24,
                    scoped Span<int> value25,
                    ref TParam4 value26)
                    where TParam4 : Name3<uint>, allows ref struct
                {
                    ulong value27 = 0;
                    int value28 = 0;
                    int value29 = 0;
                    foreach (ref readonly ushort value30 in value23)
                    {
                        int value31 = value25[Name14.Name25[value30]];
                        value27 |= unchecked((ulong)(uint)value31) << value28;
                        value28 += value24.Name27;
                        if (value28 < 32)
                        {
                            continue;
                        }

                        value26.Name13(unchecked((uint)value27));
                        value29++;
                        value27 >>= 32;
                        value28 -= 32;
                    }

                    if (value28 > 0)
                    {
                        value26.Name13(unchecked((uint)value27));
                        value29++;
                    }

                    if (value29 != value24.Name28)
                    {
                        throw new InvalidDataException(
                            "…1");
                    }
                }
                        private static void Name16<TParam3>(
                    ReadOnlySpan<ushort> value13,
                    ref TParam3 value14,
                    int value15,
                    int value16,
                    scoped Span<int> value17)
                    where TParam3 : Name3<ushort>, allows ref struct
                {
                    Span<byte> value18 = stackalloc byte[Name14.Name15.Length];
                    value17.Fill(-1);

                    
                    ReadOnlySpan<byte> value19 = Name14.Name25;
                    foreach (ref readonly ushort value20 in value13)
                    {
                        value18[value19[value20]] = 1;
                    }

                    int value21 = 0;
                    for (int value22 = 0;
                        value22 < Name14.Name15.Length;
                        value22++)
                    {
                        if (value18[value22] == 0)
                        {
                            continue;
                        }

                        if ((uint)value21 >= (uint)value16)
                        {
                            throw new InvalidDataException(
                                "…1");
                        }

                        value17[value22] = value21;
                        value14.Name13(
                            checked(
                                (ushort)Name14.Name15[value22].Name26));
                        value21++;
                    }

                    if (value21 != value16)
                    {
                        throw new InvalidDataException(
                            "…2");
                    }
                }
                    private static void Name12(global::System.ReadOnlySpan<ushort> value32, global::System.Span<ushort> value33) { }
                    private static Name2 Name33(global::System.ReadOnlySpan<ushort> value40, Name1 value41) => OpaqueStub.Value<Name2>();
                    internal static Name2 Name34<TParam1, TParam2>(
                        global::System.ReadOnlySpan<ushort> value36,
                        Name1 value37,
                        ref TParam1 value38,
                        ref TParam2 value39)
                        where TParam1 : Name3<ushort>, allows ref struct
                        where TParam2 : Name3<uint>, allows ref struct
                    {
                        Name2 value42 = Name33(value36, value37);
                        Name24(value36, value37, value42, ref value38, ref value39);
                        return value42;
                    }
                    private unsafe partial class Name10
                    {
                        internal readonly ushort[] Name11 = default!;
                        public Name10() { }
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                public unsafe partial interface Name3<TParam5> where TParam5 : unmanaged
                {
                    void Name13(TParam5 value34);
                    TParam5 Name20(int value35);
                }
                public unsafe readonly partial record struct Name30
                {
                    public int Name26 { get; init; }
                }
                public enum Name5
                {
                    Name31 = 0,
                    Name32 = 1,
                    Name6 = 3,
                    Name7 = 4,
                    Name8 = 5,
                }
            }

            """";

        private const string Source0975 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0975
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name5 Name4 { get; init; }
                }
                public static unsafe partial class Name14
                {
                    public static readonly Name30[] Name15 = default!;
                    public static readonly byte[] Name25 = default!;
                    public static readonly bool[] Name21 = default!;
                }
                public unsafe readonly partial record struct Name2
                {
                    public int Name27 { get; init; }
                    public int Name17 { get; init; }
                    public int Name18 { get; init; }
                    public int Name28 { get; init; }
                    public int Name23 { get; init; }
                }
                public static unsafe partial class Name29
                {
            // BEGIN_CITED
                private static void Name24<
                    TParam1,
                    TParam2>(
                    ReadOnlySpan<ushort> value1,
                    Name1 value2,
                    Name2 value3,
                    ref TParam1 value4,
                    ref TParam2 value5)
                    where TParam1 : Name3<ushort>, allows ref struct
                    where TParam2 : Name3<uint>, allows ref struct
                {
                    if (value2.Name4 is not (
                        Name5.Name6
                        or Name5.Name7
                        or Name5.Name8))
                    {
                        return;
                    }

                    
                    
                    Span<ushort> value6 = (Name9 ??= new Name10()).Name11;
                    Name12(value1, value6);
                    if (value2.Name4 == Name5.Name6)
                    {
                        foreach (ref ushort value7 in value6)
                        {
                            value4.Name13(value7);
                        }

                        return;
                    }

                    Span<int> value8 = stackalloc int[Name14.Name15.Length];
                    Name16(
                        value1,
                        ref value4,
                        value3.Name17,
                        value3.Name18,
                        value8);
                    Name19(
                        value6,
                        value3,
                        value8,
                        ref value5);

                    int value9 = 0;
                    for (int value10 = 0;
                        value10 < value3.Name18;
                        value10++)
                    {
                        ushort value11 = value4.Name20(
                            value3.Name17 + value10);
                        if (!Name14.Name21[value11])   // <- MUST-NOT-FIRE here
                        {
                            continue;
                        }

                        for (int value12 = 0; value12 < Name22; value12++)
                        {
                            value5.Name13(
                                checked(
                                    (uint)(value11 * Name22 + value12)));
                            value9++;
                        }
                    }

                    if (value9 != value3.Name23)
                    {
                        throw new InvalidDataException(
                            "…1");
                    }
                }
            // END_CITED
                    public const int Name22 = 6;
                    private static Name29.Name10? Name9 = default!;
                        private static void Name19<TParam4>(
                    scoped ReadOnlySpan<ushort> value23,
                    Name2 value24,
                    scoped Span<int> value25,
                    ref TParam4 value26)
                    where TParam4 : Name3<uint>, allows ref struct
                {
                    ulong value27 = 0;
                    int value28 = 0;
                    int value29 = 0;
                    foreach (ref readonly ushort value30 in value23)
                    {
                        int value31 = value25[Name14.Name25[value30]];
                        value27 |= unchecked((ulong)(uint)value31) << value28;
                        value28 += value24.Name27;
                        if (value28 < 32)
                        {
                            continue;
                        }

                        value26.Name13(unchecked((uint)value27));
                        value29++;
                        value27 >>= 32;
                        value28 -= 32;
                    }

                    if (value28 > 0)
                    {
                        value26.Name13(unchecked((uint)value27));
                        value29++;
                    }

                    if (value29 != value24.Name28)
                    {
                        throw new InvalidDataException(
                            "…1");
                    }
                }
                        private static void Name16<TParam3>(
                    ReadOnlySpan<ushort> value13,
                    ref TParam3 value14,
                    int value15,
                    int value16,
                    scoped Span<int> value17)
                    where TParam3 : Name3<ushort>, allows ref struct
                {
                    Span<byte> value18 = stackalloc byte[Name14.Name15.Length];
                    value17.Fill(-1);

                    
                    ReadOnlySpan<byte> value19 = Name14.Name25;
                    foreach (ref readonly ushort value20 in value13)
                    {
                        value18[value19[value20]] = 1;
                    }

                    int value21 = 0;
                    for (int value22 = 0;
                        value22 < Name14.Name15.Length;
                        value22++)
                    {
                        if (value18[value22] == 0)
                        {
                            continue;
                        }

                        if ((uint)value21 >= (uint)value16)
                        {
                            throw new InvalidDataException(
                                "…1");
                        }

                        value17[value22] = value21;
                        value14.Name13(
                            checked(
                                (ushort)Name14.Name15[value22].Name26));
                        value21++;
                    }

                    if (value21 != value16)
                    {
                        throw new InvalidDataException(
                            "…2");
                    }
                }
                    private static void Name12(global::System.ReadOnlySpan<ushort> value32, global::System.Span<ushort> value33) { }
                    private static Name2 Name33(global::System.ReadOnlySpan<ushort> value40, Name1 value41) => OpaqueStub.Value<Name2>();
                    internal static Name2 Name34<TParam1, TParam2>(
                        global::System.ReadOnlySpan<ushort> value36,
                        Name1 value37,
                        ref TParam1 value38,
                        ref TParam2 value39)
                        where TParam1 : Name3<ushort>, allows ref struct
                        where TParam2 : Name3<uint>, allows ref struct
                    {
                        Name2 value42 = Name33(value36, value37);
                        Name24(value36, value37, value42, ref value38, ref value39);
                        return value42;
                    }
                    private unsafe partial class Name10
                    {
                        internal readonly ushort[] Name11 = default!;
                        public Name10() { }
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                public unsafe partial interface Name3<TParam5> where TParam5 : unmanaged
                {
                    void Name13(TParam5 value34);
                    TParam5 Name20(int value35);
                }
                public unsafe readonly partial record struct Name30
                {
                    public int Name26 { get; init; }
                }
                public enum Name5
                {
                    Name31 = 0,
                    Name32 = 1,
                    Name6 = 3,
                    Name7 = 4,
                    Name8 = 5,
                }
            }

            """";

        private const string Source0976 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0976
            {
                public unsafe readonly partial record struct Name1
                {
                    public int Name5 { get; init; }
                    public int Name7 { get; init; }
                }
                public unsafe partial interface Name2<TParam2> where TParam2 : unmanaged
                {
                    void Name6(TParam2 value10);
                }
                public static unsafe partial class Name3
                {
                    public static readonly byte[] Name4 = default!;
                }
                public static unsafe partial class Name9
                {
            // BEGIN_CITED
                private static void Name8<TParam1>(
                    scoped ReadOnlySpan<ushort> value1,
                    Name1 value2,
                    scoped Span<int> value3,
                    ref TParam1 value4)
                    where TParam1 : Name2<uint>, allows ref struct
                {
                    ulong value5 = 0;
                    int value6 = 0;
                    int value7 = 0;
                    foreach (ref readonly ushort value8 in value1)
                    {
                        int value9 = value3[Name3.Name4[value8]];
                        value5 |= unchecked((ulong)(uint)value9) << value6;
                        value6 += value2.Name5;
                        if (value6 < 32)   // <- MUST-NOT-FIRE here
                        {
                            continue;
                        }

                        value4.Name6(unchecked((uint)value5));
                        value7++;
                        value5 >>= 32;
                        value6 -= 32;
                    }

                    if (value6 > 0)
                    {
                        value4.Name6(unchecked((uint)value5));
                        value7++;
                    }

                    if (value7 != value2.Name7)
                    {
                        throw new InvalidDataException(
                            "…1");
                    }
                }
            // END_CITED
                }
            }

            """";

        private const string Source0977 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0977
            {
                public unsafe readonly partial record struct Name1
                {
                    public int Name9 { get; init; }
                    public int Name8 { get; init; }
                    public int Name7 { get; init; }
                    public int Name11 { get; init; }
                    public int Name10 { get; init; }
                }
                public static unsafe partial class Name2
                {
                    public const int Name3 = 16;
                    public const int Name18 = 64;
                    public const int Name13 = 0;
                    public static readonly Name4[] Name5 = [new Name4 { Name14 = 0 }, new Name4 { Name14 = 1 }, new Name4 { Name14 = 2 }];
                }
                public static unsafe partial class Name20
                {
            // BEGIN_CITED
                
                
                
                
                private static void Name19(
                    ReadOnlySpan<ushort> value1,
                    Name1 value2,
                    int value3,
                    Span<ulong> value4,
                    Span<ulong> value5,
                    ReadOnlySpan<int> value6)
                {
                    const int value7 =
                        Name2.Name3 * Name2.Name3 / 64;
                    const int value8 = 0;
                    const int value9 = 1;
                    const int value10 = 2;
                    ReadOnlySpan<Name4> value11 = Name2.Name5;
                    ReadOnlySpan<bool> value12 = Name6;
                    bool value13 = !value6.IsEmpty;
                    Span<ulong> value14 = stackalloc ulong[3 * value7];
                    Span<ulong> value15 = stackalloc ulong[value11.Length * value7];
                    Span<int> value16 =
                    [
                        value2.Name7 - value3,
                        value2.Name8 - value3,
                        value2.Name9 - value3
                    ];
                    int value17 = value2.Name10 - value3;
                    int value18 = value2.Name11 - value3;
                    for (int value19 = 0; value19 < Name2.Name3; value19++)
                    {
                        value14.Clear();
                        ulong value20 = 0;
                        for (int value21 = 0; value21 < Name2.Name3; value21++)
                        {
                            ReadOnlySpan<ushort> value22 = value1.Slice(
                                (value19 * Name2.Name3 + value21) * Name2.Name3,
                                Name2.Name3);
                            Vector128<ushort> value23 = Vector128.Create<ushort>(value22);
                            Vector128<ushort> value24 = Vector128.Create<ushort>(value22[Vector128<ushort>.Count..]);
                            uint value25 = Name12(value23, value24, Name2.Name13);
                            uint value26 = 0;
                            for (int value27 = 1; value27 < value11.Length; value27++)
                            {
                                if (!value12[value27])
                                {
                                    continue;
                                }

                                uint value28 = Name12(value23, value24, value11[value27].Name14);
                                if (value28 == 0)   // <- MUST-NOT-FIRE here
                                {
                                    continue;
                                }

                                value26 |= value28;
                                if (value13)
                                {
                                    ulong value29 = 1UL << value27;
                                    if ((value20 & value29) == 0)
                                    {
                                        value20 |= value29;
                                        value15.Slice(value27 * value7, value7).Clear();
                                    }

                                    Name15(
                                        value15.Slice(value27 * value7, value7),
                                        value28,
                                        value21);
                                }
                            }

                            uint value30 = ~(value25 | value26) & 0xFFFF;
                            Name16(value16[value8], value25, value31: true);
                            Name16(value16[value9], value26, value31: true);
                            Name16(value16[value10], value30, value31: true);
                            Name15(value14.Slice(value8 * value7, value7), value25, value21);
                            Name15(value14.Slice(value9 * value7, value7), value26, value21);
                            Name15(value14.Slice(value10 * value7, value7), value30, value21);
                            Name16(value17, value26, value31: false);
                            Name16(value18, value30, value31: false);
                            Name17(value4, value17, value26, value21, value19);
                            Name17(value4, value18, value30, value21, value19);
                        }

                        int value32 = value19 * value7;
                        for (int value33 = 0; value33 < value16.Length; value33++)
                        {
                            ReadOnlySpan<ulong> value34 = value14.Slice(value33 * value7, value7);
                            if ((value34[0] | value34[1] | value34[2] | value34[3]) == 0)
                            {
                                continue;
                            }

                            Span<ulong> value35 = value4.Slice(value16[value33] + value32, value7);
                            for (int value36 = 0; value36 < value7; value36++)
                            {
                                value35[value36] |= value34[value36];
                            }
                        }

                        while (value20 != 0)
                        {
                            int value37 = BitOperations.TrailingZeroCount(value20);
                            value20 &= value20 - 1;
                            int value38 =
                                value6[value37] * Name2.Name18
                                + value32;
                            for (int value39 = 0; value39 < value7; value39++)
                            {
                                value5[value38 + value39] |=
                                    value15[value37 * value7 + value39];
                            }
                        }
                    }
                }
            // END_CITED
                    private static readonly bool[] Name6 = [false, true, true];
                    private static uint Name12(global::System.Runtime.Intrinsics.Vector128<ushort> value42, global::System.Runtime.Intrinsics.Vector128<ushort> value43, int value44)
                    {
                        global::System.Runtime.Intrinsics.Vector128<ushort> id = global::System.Runtime.Intrinsics.Vector128.Create((ushort)value44);
                        return global::System.Runtime.Intrinsics.Vector128.ExtractMostSignificantBits(global::System.Runtime.Intrinsics.Vector128.Equals(value42, id))
                            | (global::System.Runtime.Intrinsics.Vector128.ExtractMostSignificantBits(global::System.Runtime.Intrinsics.Vector128.Equals(value43, id))
                                << global::System.Runtime.Intrinsics.Vector128<ushort>.Count);
                    }
                        
                
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private static void Name16(int value40, uint value41, bool value31)
                {
                    if (value41 != 0 && value40 < 0)
                    {
                        throw new InvalidDataException(
                            value31
                                ? "…1"
                                : "…2");
                    }
                }
                    private static void Name17(global::System.Span<ulong> value45, int value46, uint value47, int value48, int value49) { }
                    public static void Name60(
                        ReadOnlySpan<ushort> value61,
                        ulong value62,
                        Name1 value63,
                        int value64,
                        Span<ulong> value65,
                        Span<ulong> value66)
                    {
                        Span<int> value67 = stackalloc int[Name2.Name5.Length];
                        value67.Fill(-1);
                        int value68 = 0;
                        for (int value69 = 0; value69 < Name2.Name5.Length; value69++)
                        {
                            if ((value62 & (1UL << value69)) != 0)
                            {
                                value67[value69] = value68++;
                            }
                        }

                        Name19(value61, value63, value64, value65, value66, value67);
                    }
                    private static ReadOnlySpan<ulong> Name61 =>
                    [
                        0x0000_0000_0000_0000, 0x0000_0000_0000_0001, 0x0000_0000_0001_0000, 0x0000_0000_0001_0001,
                        0x0000_0001_0000_0000, 0x0000_0001_0000_0001, 0x0000_0001_0001_0000, 0x0000_0001_0001_0001,
                        0x0001_0000_0000_0000, 0x0001_0000_0000_0001, 0x0001_0000_0001_0000, 0x0001_0000_0001_0001,
                        0x0001_0001_0000_0000, 0x0001_0001_0000_0001, 0x0001_0001_0001_0000, 0x0001_0001_0001_0001
                    ];
                    private static void Name15(global::System.Span<ulong> value50, uint value51, int value52)
                    {
                        ReadOnlySpan<ulong> value53 = Name61;
                        value50[0] |= value53[(int)(value51 & 0xF)] << value52;
                        value50[1] |= value53[(int)((value51 >> 4) & 0xF)] << value52;
                        value50[2] |= value53[(int)((value51 >> 8) & 0xF)] << value52;
                        value50[3] |= value53[(int)((value51 >> 12) & 0xF)] << value52;
                    }
                }
                public unsafe readonly partial record struct Name4
                {
                    public int Name14 { get; init; }
                }
            }

            """";

        private const string Source0978 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0978
            {
                public unsafe readonly partial record struct Name1
                {
                    public int Name9 { get; init; }
                    public int Name8 { get; init; }
                    public int Name7 { get; init; }
                    public int Name11 { get; init; }
                    public int Name10 { get; init; }
                }
                public static unsafe partial class Name2
                {
                    public const int Name3 = 16;
                    public const int Name18 = 64;
                    public const int Name13 = 0;
                    public static readonly Name4[] Name5 = default!;
                }
                public static unsafe partial class Name20
                {
            // BEGIN_CITED
                
                
                
                
                private static void Name19(
                    ReadOnlySpan<ushort> value1,
                    Name1 value2,
                    int value3,
                    Span<ulong> value4,
                    Span<ulong> value5,
                    ReadOnlySpan<int> value6)
                {
                    const int value7 =
                        Name2.Name3 * Name2.Name3 / 64;
                    const int value8 = 0;
                    const int value9 = 1;
                    const int value10 = 2;
                    ReadOnlySpan<Name4> value11 = Name2.Name5;
                    ReadOnlySpan<bool> value12 = Name6;
                    bool value13 = !value6.IsEmpty;
                    Span<ulong> value14 = stackalloc ulong[3 * value7];
                    Span<ulong> value15 = stackalloc ulong[value11.Length * value7];
                    Span<int> value16 =
                    [
                        value2.Name7 - value3,
                        value2.Name8 - value3,
                        value2.Name9 - value3
                    ];
                    int value17 = value2.Name10 - value3;
                    int value18 = value2.Name11 - value3;
                    for (int value19 = 0; value19 < Name2.Name3; value19++)
                    {
                        value14.Clear();
                        ulong value20 = 0;
                        for (int value21 = 0; value21 < Name2.Name3; value21++)
                        {
                            ReadOnlySpan<ushort> value22 = value1.Slice(
                                (value19 * Name2.Name3 + value21) * Name2.Name3,
                                Name2.Name3);
                            Vector128<ushort> value23 = Vector128.Create<ushort>(value22);
                            Vector128<ushort> value24 = Vector128.Create<ushort>(value22[Vector128<ushort>.Count..]);
                            uint value25 = Name12(value23, value24, Name2.Name13);
                            uint value26 = 0;
                            for (int value27 = 1; value27 < value11.Length; value27++)
                            {
                                if (!value12[value27])
                                {
                                    continue;
                                }

                                uint value28 = Name12(value23, value24, value11[value27].Name14);
                                if (value28 == 0)
                                {
                                    continue;
                                }

                                value26 |= value28;
                                if (value13)
                                {
                                    ulong value29 = 1UL << value27;
                                    if ((value20 & value29) == 0)
                                    {
                                        value20 |= value29;
                                        value15.Slice(value27 * value7, value7).Clear();
                                    }

                                    Name15(
                                        value15.Slice(value27 * value7, value7),
                                        value28,
                                        value21);
                                }
                            }

                            uint value30 = ~(value25 | value26) & 0xFFFF;
                            Name16(value16[value8], value25, value31: true);
                            Name16(value16[value9], value26, value31: true);
                            Name16(value16[value10], value30, value31: true);
                            Name15(value14.Slice(value8 * value7, value7), value25, value21);
                            Name15(value14.Slice(value9 * value7, value7), value26, value21);
                            Name15(value14.Slice(value10 * value7, value7), value30, value21);
                            Name16(value17, value26, value31: false);
                            Name16(value18, value30, value31: false);
                            Name17(value4, value17, value26, value21, value19);
                            Name17(value4, value18, value30, value21, value19);
                        }

                        int value32 = value19 * value7;
                        for (int value33 = 0; value33 < value16.Length; value33++)
                        {
                            ReadOnlySpan<ulong> value34 = value14.Slice(value33 * value7, value7);
                            if ((value34[0] | value34[1] | value34[2] | value34[3]) == 0)   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            Span<ulong> value35 = value4.Slice(value16[value33] + value32, value7);
                            for (int value36 = 0; value36 < value7; value36++)
                            {
                                value35[value36] |= value34[value36];
                            }
                        }

                        while (value20 != 0)
                        {
                            int value37 = BitOperations.TrailingZeroCount(value20);
                            value20 &= value20 - 1;
                            int value38 =
                                value6[value37] * Name2.Name18
                                + value32;
                            for (int value39 = 0; value39 < value7; value39++)
                            {
                                value5[value38 + value39] |=
                                    value15[value37 * value7 + value39];
                            }
                        }
                    }
                }
            // END_CITED
                    private static readonly bool[] Name6 = default!;
                    private static uint Name12(global::System.Runtime.Intrinsics.Vector128<ushort> value42, global::System.Runtime.Intrinsics.Vector128<ushort> value43, int value44) { return default!; }
                        
                
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private static void Name16(int value40, uint value41, bool value31)
                {
                    if (value41 != 0 && value40 < 0)
                    {
                        throw new InvalidDataException(
                            value31
                                ? "…1"
                                : "…2");
                    }
                }
                    private static void Name17(global::System.Span<ulong> value45, int value46, uint value47, int value48, int value49) { }
                    private static void Name15(global::System.Span<ulong> value50, uint value51, int value52) { }
                }
                public unsafe readonly partial record struct Name4
                {
                    public int Name14 { get; init; }
                }
            }

            """";

        private const string Source0979 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0979
            {
                public unsafe partial struct Name1
                {
                }
                public unsafe readonly partial record struct Name2
                {
                    public Name5 Name4 { get; init; }
                }
                public static unsafe partial class Name26
                {
            // BEGIN_CITED
                private static void Name25(
                    ReadOnlySpan<Name1> value1,
                    int value2,
                    Name2 value3,
                    Name3 value4,
                    ReadOnlySpan<ushort> value5,
                    ReadOnlySpan<uint> value6)
                {
                    if (value3.Name4 == Name5.Name6)
                    {
                        ReadOnlySpan<ushort> value7 = value5.Slice(
                            value4.Name7,
                            value4.Name8);
                        for (int value8 = 0;
                            value8 < Name9.Name10;
                            value8++)
                        {
                            if (value7[value8] != Name11(
                                value1,
                                value2,
                                value8))
                            {
                                throw new InvalidDataException(
                                    $"…1{value2}…2{value8}…3");
                            }
                        }

                        return;
                    }

                    if (value3.Name4 is not (   // <- MUST-NOT-FIRE here
                        Name5.Name12
                        or Name5.Name13))
                    {
                        return;
                    }

                    Span<ushort> value9 =
                        stackalloc ushort[Name9.Name14.Length];
                    Span<int> value10 = stackalloc int[Name9.Name14.Length];
                    value9 = value9.Slice(0, value4.Name8);
                    Name15(
                        value1,
                        value2,
                        value9,
                        value10);
                    ReadOnlySpan<ushort> value11 = value5.Slice(
                        value4.Name7,
                        value4.Name8);
                    if (!value11.SequenceEqual(value9))
                    {
                        throw new InvalidDataException(
                            $"…4{value2}…5");
                    }

                    Span<uint> value12 = stackalloc uint[384];
                    value12 = value12.Slice(
                        0,
                        value4.Name16);
                    value12.Clear();
                    for (int value13 = 0;
                        value13 < Name9.Name10;
                        value13++)
                    {
                        ushort value14 = Name11(
                            value1,
                            value2,
                            value13);
                        Name17(
                            value12,
                            value13,
                            value4.Name18,
                            value10[Name9.Name19[value14]]);
                    }

                    if (!value6.Slice(
                            value4.Name20,
                            value4.Name16)
                        .SequenceEqual(value12))
                    {
                        throw new InvalidDataException(
                            $"…6{value2}…7");
                    }

                    ReadOnlySpan<uint> value15 =
                        value4.Name21 == 0
                            ? []
                            : value6.Slice(
                                value4.Name22,
                                value4.Name21);
                    int value16 = 0;
                    foreach (ref readonly var value17 in value9)
                    {
                        ushort value18 = value17;
                        if (!Name9.Name23[value18])
                        {
                            continue;
                        }

                        for (int value19 = 0; value19 < Name24; value19++)
                        {
                            uint value20 = checked(
                                (uint)(value18 * Name24 + value19));
                            if (value15[value16++] != value20)
                            {
                                throw new InvalidDataException(
                                    $"…8{value2}…9");
                            }
                        }
                    }

                    if (value16 != value15.Length)
                    {
                        throw new InvalidDataException(
                            $"…10{value2}…11");
                    }
                }
            // END_CITED
                    public const int Name24 = 6;
                    private static void Name15(global::System.ReadOnlySpan<Name1> value21, int value22, global::System.Span<ushort> value23, global::System.Span<int> value24) { }
                    private static void Name17(global::System.Span<uint> value25, int value26, int value27, int value28) { }
                    private static ushort Name11(global::System.ReadOnlySpan<Name1> value29, int value30, int value31) { return default!; }
                }
                public unsafe readonly partial record struct Name27
                {
                }
                public unsafe readonly partial record struct Name3
                {
                    public int Name18 { get; init; }
                    public int Name7 { get; init; }
                    public int Name8 { get; init; }
                    public int Name20 { get; init; }
                    public int Name16 { get; init; }
                    public int Name22 { get; init; }
                    public int Name21 { get; init; }
                }
                public enum Name5
                {
                    Name28 = 0,
                    Name29 = 1,
                    Name6 = 3,
                    Name12 = 4,
                    Name13 = 5,
                }
                public static unsafe partial class Name9
                {
                    public const int Name10 = 4096;
                    public static readonly Name27[] Name14 = default!;
                    public static readonly byte[] Name19 = default!;
                    public static readonly bool[] Name23 = default!;
                }
            }

            """";

        private const string Source0980 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0980
            {
                public unsafe partial struct Name1
                {
                }
                public unsafe readonly partial record struct Name2
                {
                    public Name5 Name4 { get; init; }
                }
                public static unsafe partial class Name26
                {
            // BEGIN_CITED
                private static void Name25(
                    ReadOnlySpan<Name1> value1,
                    int value2,
                    Name2 value3,
                    Name3 value4,
                    ReadOnlySpan<ushort> value5,
                    ReadOnlySpan<uint> value6)
                {
                    if (value3.Name4 == Name5.Name6)
                    {
                        ReadOnlySpan<ushort> value7 = value5.Slice(
                            value4.Name7,
                            value4.Name8);
                        for (int value8 = 0;
                            value8 < Name9.Name10;
                            value8++)
                        {
                            if (value7[value8] != Name11(
                                value1,
                                value2,
                                value8))
                            {
                                throw new InvalidDataException(
                                    $"…1{value2}…2{value8}…3");
                            }
                        }

                        return;
                    }

                    if (value3.Name4 is not (
                        Name5.Name12
                        or Name5.Name13))
                    {
                        return;
                    }

                    Span<ushort> value9 =
                        stackalloc ushort[Name9.Name14.Length];
                    Span<int> value10 = stackalloc int[Name9.Name14.Length];
                    value9 = value9.Slice(0, value4.Name8);
                    Name15(
                        value1,
                        value2,
                        value9,
                        value10);
                    ReadOnlySpan<ushort> value11 = value5.Slice(
                        value4.Name7,
                        value4.Name8);
                    if (!value11.SequenceEqual(value9))
                    {
                        throw new InvalidDataException(
                            $"…4{value2}…5");
                    }

                    Span<uint> value12 = stackalloc uint[384];
                    value12 = value12.Slice(
                        0,
                        value4.Name16);
                    value12.Clear();
                    for (int value13 = 0;
                        value13 < Name9.Name10;
                        value13++)
                    {
                        ushort value14 = Name11(
                            value1,
                            value2,
                            value13);
                        Name17(
                            value12,
                            value13,
                            value4.Name18,
                            value10[Name9.Name19[value14]]);
                    }

                    if (!value6.Slice(
                            value4.Name20,
                            value4.Name16)
                        .SequenceEqual(value12))
                    {
                        throw new InvalidDataException(
                            $"…6{value2}…7");
                    }

                    ReadOnlySpan<uint> value15 =
                        value4.Name21 == 0
                            ? []
                            : value6.Slice(
                                value4.Name22,
                                value4.Name21);
                    int value16 = 0;
                    foreach (ref readonly var value17 in value9)
                    {
                        ushort value18 = value17;
                        if (!Name9.Name23[value18])   // <- MUST-NOT-FIRE here
                        {
                            continue;
                        }

                        for (int value19 = 0; value19 < Name24; value19++)
                        {
                            uint value20 = checked(
                                (uint)(value18 * Name24 + value19));
                            if (value15[value16++] != value20)
                            {
                                throw new InvalidDataException(
                                    $"…8{value2}…9");
                            }
                        }
                    }

                    if (value16 != value15.Length)
                    {
                        throw new InvalidDataException(
                            $"…10{value2}…11");
                    }
                }
            // END_CITED
                    public const int Name24 = 6;
                    private static void Name15(global::System.ReadOnlySpan<Name1> value21, int value22, global::System.Span<ushort> value23, global::System.Span<int> value24) { }
                    private static void Name17(global::System.Span<uint> value25, int value26, int value27, int value28) { }
                    private static ushort Name11(global::System.ReadOnlySpan<Name1> value29, int value30, int value31) { return default!; }
                }
                public unsafe readonly partial record struct Name27
                {
                }
                public unsafe readonly partial record struct Name3
                {
                    public int Name18 { get; init; }
                    public int Name7 { get; init; }
                    public int Name8 { get; init; }
                    public int Name20 { get; init; }
                    public int Name16 { get; init; }
                    public int Name22 { get; init; }
                    public int Name21 { get; init; }
                }
                public enum Name5
                {
                    Name28 = 0,
                    Name29 = 1,
                    Name6 = 3,
                    Name12 = 4,
                    Name13 = 5,
                }
                public static unsafe partial class Name9
                {
                    public const int Name10 = 4096;
                    public static readonly Name27[] Name14 = default!;
                    public static readonly byte[] Name19 = default!;
                    public static readonly bool[] Name23 = default!;
                }
            }

            """";

        private const string Source0981 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0981
            {
                public static unsafe partial class Name1
                {
                    public const int Name2 = 16;
                }
                public static unsafe partial class Name7
                {
            // BEGIN_CITED
                
                private static void Name6(
                    Span<ulong> value1,
                    int value2,
                    uint value3,
                    int value4,
                    int value5)
                {
                    if (value3 == 0)   // <- MUST-NOT-FIRE here
                    {
                        return;
                    }

                    const int value6 = Name1.Name2 - 1;
                    if ((value3 & 1) != 0)
                    {
                        Name3(value1, value2, 0, value5 * 16 + value4);
                    }

                    if ((value3 & (1u << value6)) != 0)
                    {
                        Name3(value1, value2, 1, value5 * 16 + value4);
                    }

                    if (value4 == 0)
                    {
                        Name4(value1.Slice(value2 + 2 * Name5, Name5), value3, value5);
                    }

                    if (value4 == value6)
                    {
                        Name4(value1.Slice(value2 + 3 * Name5, Name5), value3, value5);
                    }

                    if (value5 == 0)
                    {
                        Name4(value1.Slice(value2 + 4 * Name5, Name5), value3, value4);
                    }

                    if (value5 == value6)
                    {
                        Name4(value1.Slice(value2 + 5 * Name5, Name5), value3, value4);
                    }
                }
            // END_CITED
                    public const int Name5 = 4;
                    private static void Name4(global::System.Span<ulong> value7, uint value8, int value9) { }
                    private static void Name3(global::System.Span<ulong> value10, int value11, int value12, int value13) { }
                }
            }

            """";

        private const string Source0982 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0982
            {
                public unsafe partial interface Name1<TParam2> where TParam2 : unmanaged
                {
                    void Name5(TParam2 value11);
                }
                public static unsafe partial class Name2
                {
                    public static readonly Name9[] Name3 = default!;
                    public static readonly byte[] Name4 = default!;
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                private static void Name7<TParam1>(
                    ReadOnlySpan<ushort> value1,
                    ref TParam1 value2,
                    int value3,
                    int value4,
                    scoped Span<int> value5)
                    where TParam1 : Name1<ushort>, allows ref struct
                {
                    Span<byte> value6 = stackalloc byte[Name2.Name3.Length];
                    value5.Fill(-1);

                    
                    ReadOnlySpan<byte> value7 = Name2.Name4;
                    foreach (ref readonly ushort value8 in value1)
                    {
                        value6[value7[value8]] = 1;
                    }

                    int value9 = 0;
                    for (int value10 = 0;
                        value10 < Name2.Name3.Length;
                        value10++)
                    {
                        if (value6[value10] == 0)   // <- MUST-NOT-FIRE here
                        {
                            continue;
                        }

                        if ((uint)value9 >= (uint)value4)
                        {
                            throw new InvalidDataException(
                                "…1");
                        }

                        value5[value10] = value9;
                        value2.Name5(
                            checked(
                                (ushort)Name2.Name3[value10].Name6));
                        value9++;
                    }

                    if (value9 != value4)
                    {
                        throw new InvalidDataException(
                            "…2");
                    }
                }
            // END_CITED
                }
                public unsafe readonly partial record struct Name9
                {
                    public int Name6 { get; init; }
                }
            }

            """";

        private const string Source0983 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0983
            {
                public static unsafe partial class Name1
                {
                    public const int Name2 = 16;
                    public const int Name4 = 0;
                }
                public static unsafe partial class Name6
                {
            // BEGIN_CITED
                private static void Name5(
                    ReadOnlySpan<ushort> value1,
                    out bool value2,
                    out byte value3,
                    out byte value4,
                    out byte value5,
                    out byte value6,
                    out byte value7,
                    out byte value8)
                {
                    value2 = false;
                    value3 = value4 = value5 = byte.MaxValue;
                    value6 = value7 = value8 = 0;

                    
                    
                    const int value9 = Name1.Name2;
                    for (int value10 = 0; value10 < value9; value10++)
                    {
                        for (int value11 = 0; value11 < value9; value11++)
                        {
                            ReadOnlySpan<ushort> value12 = value1.Slice((value10 * value9 + value11) * value9, value9);
                            uint value13 = ~Name3(
                                Vector128.Create<ushort>(value12),
                                Vector128.Create<ushort>(value12[Vector128<ushort>.Count..]),
                                Name1.Name4) & 0xFFFF;
                            if (value13 == 0)   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            value2 = true;
                            value3 = Math.Min(value3, (byte)BitOperations.TrailingZeroCount(value13));
                            value4 = Math.Min(value4, (byte)value11);
                            value5 = Math.Min(value5, (byte)value10);
                            value6 = Math.Max(value6, (byte)(31 - BitOperations.LeadingZeroCount(value13)));
                            value7 = Math.Max(value7, (byte)value11);
                            value8 = Math.Max(value8, (byte)value10);
                        }
                    }

                    if (!value2)
                    {
                        value3 = value4 = value5 = 0;
                    }
                }
            // END_CITED
                    private static uint Name3(global::System.Runtime.Intrinsics.Vector128<ushort> value14, global::System.Runtime.Intrinsics.Vector128<ushort> value15, int value16) { return default!; }
                }
            }

            """";

        private const string Source0984 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0984
            {
                public unsafe readonly partial record struct Name1
                {
                    public int Name8 { get; init; }
                    public int Name9 { get; init; }
                    public int Name5 { get; init; }
                }
                public static unsafe partial class Name14
                {
            // BEGIN_CITED
                private static void Name12(
                    ReadOnlySpan<Name1> value1,
                    ReadOnlySpan<Name2> value2,
                    ReadOnlySpan<int> value3)
                {
                    int value4 = 0;
                    int value5 = 0;
                    foreach (ref readonly var value6 in value1)
                    {
                        ref readonly Name1 value7 = ref value6;
                        for (int value8 = 0; value8 < Name3.Name4; value8++)
                        {
                            if ((value7.Name5 & (1 << value8)) == 0)   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            int value9 = value4;
                            for (int value10 = 0; value10 < Name3.Name6; value10++)
                            {
                                Name2 value11 = new(
                                    Name3.Name7(value7.Name8, value8, value10, 0, value7.Name9),
                                    Name3.Name7(value7.Name8, value8, value10, 1, value7.Name9),
                                    Name3.Name7(value7.Name8, value8, value10, 2, value7.Name9),
                                    value8,
                                    value10,
                                    value7.Name9);
                                if ((uint)value4 >= (uint)value2.Length || value2[value4++] != value11)
                                {
                                    throw new InvalidDataException($"…1{value4 - 1}…2");
                                }
                            }

                            for (int value12 = 0; value12 < Name3.Name10; value12++)
                            {
                                int value13 = Name3.Name11(value9, value12);
                                if ((uint)value5 >= (uint)value3.Length || value3[value5++] != value13)
                                {
                                    throw new InvalidDataException($"…3{value5 - 1}…4");
                                }
                            }
                        }
                    }

                    if (value4 != value2.Length || value5 != value3.Length)
                    {
                        throw new InvalidDataException(
                            "…5");
                    }
                }
            // END_CITED
                }
                public unsafe readonly partial record struct Name2
                {
                    public Name2(int value26, int value27, int value28, int value29, int value30, int value31) { }
                }
                public static unsafe partial class Name3
                {
                    public const int Name13 = 32;
                    public const int Name4 = 6;
                    public const int Name6 = 4;
                    public const int Name10 = 6;
                        public static int Name7(int value14, int value15, int value16, int value17, int value18)
                {
                    int value19 = value14 % Name13;
                    int value20 = (value14 / Name13) % Name13;
                    int value21 = value14 / (Name13 * Name13);
                    int value22 = value16 & 3;
                    int value23 = value15 switch { 0 => 0, 1 => 1, _ => (value22 & 1) },
                        value24 = value15 switch { 2 => 0, 3 => 1, _ => ((value22 >> 1) & 1) },
                        value25 = value15 switch { 4 => 0, 5 => 1, _ => (value22 ^ (value22 >> 1)) & 1 };
                    return value17 switch
                    {
                        0 => value19 + value23,
                        1 => value20 + value24,
                        2 => value21 + value25,
                        3 => value15,
                        4 => value22,
                        5 => value18,
                        _ => throw new ArgumentOutOfRangeException(nameof(value17))
                    };
                }
                    public static int Name11(int value32, int value33) { return default!; }
                }
            }

            """";

        private const string Source0985 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0985
            {
                public unsafe readonly partial record struct Name1
                {
                    public int Name12 { get; init; }
                    public int Name11 { get; init; }
                    public int Name6 { get; init; }
                    public int Name14 { get; init; }
                    public int Name9 { get; init; }
                    public int Name10 { get; init; }
                    public int Name8 { get; init; }
                }
                public unsafe readonly partial record struct Name16
                {
                    public Name16(int value49, int value50, int value51, int value52, int value53, int value54) { }
                    public int Name32 { get; init; }
                    public int Name33 { get; init; }
                    public int Name34 { get; init; }
                    public int Name35 { get; init; }
                    public int Name36 { get; init; }
                    public int Name37 { get; init; }
                }
                public unsafe readonly partial record struct Name2
                {
                    public Name2(int value55, int value56, int value57, int value58, int value59, int value60) { }
                }
                public unsafe ref partial struct Name3
                {
                    public global::System.Span<Name39> Name26 { get => default!; }
                    public global::System.Span<Name40> Name27 { get => default!; }
                    public global::System.Span<Name41> Name28 { get => default!; }
                    public global::System.Span<Name42> Name29 { get => default!; }
                    public global::System.Span<Name43> Name30 { get => default!; }
                        public Span<byte> Name13(int value25, int value26)
                {
                    ArgumentOutOfRangeException.ThrowIfNegative(value26);
                    return value25 switch
                    {
                        160 => Name25(Name26, value26, 160),
                        168 => Name25(Name27, value26, 168),
                        176 => Name25(Name28, value26, 176),
                        192 => Name25(Name29, value26, 192),
                        224 => Name25(Name30, value26, 224),
                        _ => throw new ArgumentOutOfRangeException(
                            nameof(value25),
                            value25,
                            "…1")
                    };
                }
                        public Span<byte> Name23(int value44) =>
                    value44 switch
                    {
                        160 => MemoryMarshal.AsBytes(Name26),
                        168 => MemoryMarshal.AsBytes(Name27),
                        176 => MemoryMarshal.AsBytes(Name28),
                        192 => MemoryMarshal.AsBytes(Name29),
                        224 => MemoryMarshal.AsBytes(Name30),
                        _ => throw new ArgumentOutOfRangeException(
                            nameof(value44),
                            value44,
                            "…1")
                    };
                        private static Span<byte> Name25<TParam1>(
                    Span<TParam1> value45,
                    int value46,
                    int value47)
                    where TParam1 : unmanaged
                {
                    if (value46 % value47 != 0)
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(value46),
                            "…1");
                    }

                    int value48 = value46 / value47;
                    if ((uint)value48 >= (uint)value45.Length)
                    {
                        throw new ArgumentOutOfRangeException(nameof(value46));
                    }

                    return MemoryMarshal.AsBytes(value45.Slice(value48, 1));
                }
                }
                public static unsafe partial class Name38
                {
            // BEGIN_CITED
                private static void Name24(
                    int value1,
                    ReadOnlySpan<Name1> value2,
                    ReadOnlySpan<Name2> value3,
                    Name3 value4)
                {
                    int value5 = 0;
                    int value6 = 0;
                    Span<int> value7 = stackalloc int[5];
                    foreach (ref readonly var value8 in value2)
                    {
                        ref readonly Name1 value9 = ref value8;
                        for (int value10 = 0; value10 < Name4.Name5; value10++)
                        {
                            if ((value9.Name6 & (1 << value10)) == 0)   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            int value11 = Name7(value9.Name8);
                            int value12 = value7[value11];
                            Name2 value13 = new(
                                value12,
                                value9.Name8,
                                value9.Name9,
                                value9.Name10,
                                value9.Name11,
                                value9.Name12);
                            if ((uint)value6 >= (uint)value3.Length
                                || value3[value6] != value13)
                            {
                                throw new InvalidDataException(
                                    $"…1{value6}…2");
                            }

                            Span<byte> value14 = value4.Name13(
                                value9.Name8,
                                value12);
                            int value15 = 0;
                            int value16 = unchecked(
                                value1
                                + value9.Name12 * 11
                                + value9.Name11 * 37
                                + value9.Name10 * 13);
                            for (int value17 = 0; value17 < value9.Name14; value17++)
                            {
                                byte value18 = (value9.Name10 & (1 << (value17 % 4))) != 0
                                    ? (byte)(unchecked(value16 + value17 * 17) & 0xFF)
                                    : (byte)0;
                                if (value14[value15++] != value18)
                                {
                                    throw new InvalidDataException(
                                        $"…3{value15 - 1}…4");
                                }
                            }

                            int value19 = value5;
                            for (int value20 = 0; value20 < Name4.Name15; value20++)
                            {
                                Name16 value21 = new(
                                    Name4.Name17(
                                        value9.Name12,
                                        value10,
                                        value20,
                                        0,
                                        value9.Name11),
                                    Name4.Name17(
                                        value9.Name12,
                                        value10,
                                        value20,
                                        1,
                                        value9.Name11),
                                    Name4.Name17(
                                        value9.Name12,
                                        value10,
                                        value20,
                                        2,
                                        value9.Name11),
                                    value10,
                                    value20,
                                    value9.Name11);
                                Name18(value14, ref value15, value21);
                                value5++;
                            }

                            for (int value22 = 0; value22 < Name4.Name19; value22++)
                            {
                                int value23 = Name4.Name20(value19, value22);
                                if (Name21(value14, ref value15) != value23)
                                {
                                    throw new InvalidDataException(
                                        $"…5{value6}…6");
                                }
                            }

                            Name22(
                                value14[value15..],
                                "…7");
                            value7[value11] = checked(
                                value12 + value9.Name8);
                            value6++;
                        }
                    }

                    if (value6 != value3.Length
                        || value7[0] != value4.Name23(160).Length
                        || value7[1] != value4.Name23(168).Length
                        || value7[2] != value4.Name23(176).Length
                        || value7[3] != value4.Name23(192).Length
                        || value7[4] != value4.Name23(224).Length)
                    {
                        throw new InvalidDataException(
                            "…8");
                    }
                }
            // END_CITED
                        private static int Name7(int value24) =>
                    value24 switch
                    {
                        160 => 0,
                        168 => 1,
                        176 => 2,
                        192 => 3,
                        224 => 4,
                        _ => throw new ArgumentOutOfRangeException(
                            nameof(value24),
                            value24,
                            "…1")
                    };
                        private static void Name18(
                    ReadOnlySpan<byte> value39,
                    ref int value40,
                    Name16 value41)
                {
                    if (Name21(value39, ref value40) != value41.Name32
                        || Name21(value39, ref value40) != value41.Name33
                        || Name21(value39, ref value40) != value41.Name34
                        || Name21(value39, ref value40) != value41.Name35
                        || Name21(value39, ref value40) != value41.Name36
                        || Name21(value39, ref value40) != value41.Name37)
                    {
                        throw new InvalidDataException("…1");
                    }
                }
                    private static int Name21(global::System.ReadOnlySpan<byte> value61, ref int value62) { return default!; }
                        private static void Name22(ReadOnlySpan<byte> value42, string value43)
                {
                    if (value42.IndexOfAnyExcept((byte)0) >= 0)
                    {
                        throw new InvalidDataException($"…1{value43}…2");
                    }
                }
                }
                [global::System.Runtime.CompilerServices.InlineArray(160)]
                public unsafe partial struct Name39
                {
                    private byte Name44;
                }
                public static unsafe partial class Name4
                {
                    public const int Name31 = 32;
                    public const int Name5 = 6;
                    public const int Name15 = 4;
                    public const int Name19 = 6;
                        public static int Name17(int value27, int value28, int value29, int value30, int value31)
                {
                    int value32 = value27 % Name31;
                    int value33 = (value27 / Name31) % Name31;
                    int value34 = value27 / (Name31 * Name31);
                    int value35 = value29 & 3;
                    int value36 = value28 switch { 0 => 0, 1 => 1, _ => (value35 & 1) },
                        value37 = value28 switch { 2 => 0, 3 => 1, _ => ((value35 >> 1) & 1) },
                        value38 = value28 switch { 4 => 0, 5 => 1, _ => (value35 ^ (value35 >> 1)) & 1 };
                    return value30 switch
                    {
                        0 => value32 + value36,
                        1 => value33 + value37,
                        2 => value34 + value38,
                        3 => value28,
                        4 => value35,
                        5 => value31,
                        _ => throw new ArgumentOutOfRangeException(nameof(value30))
                    };
                }
                    public static int Name20(int value63, int value64) { return default!; }
                }
                [global::System.Runtime.CompilerServices.InlineArray(168)]
                public unsafe partial struct Name40
                {
                    private byte Name45;
                }
                [global::System.Runtime.CompilerServices.InlineArray(176)]
                public unsafe partial struct Name41
                {
                    private byte Name46;
                }
                [global::System.Runtime.CompilerServices.InlineArray(192)]
                public unsafe partial struct Name42
                {
                    private byte Name47;
                }
                [global::System.Runtime.CompilerServices.InlineArray(224)]
                public unsafe partial struct Name43
                {
                    private byte Name48;
                }
            }

            """";

        private const string Source0986 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0986
            {
                public unsafe readonly partial struct Name1 : global::System.IEquatable<Name1>
                {
                    private readonly bool value15;
                    public Name1(Name2 value16, Name24[] value17, long value18, long value19, long value20, long value21, Name7[]? value22 = default, string value23 = "…", bool value15 = false) { }
                    public bool Equals(Name1 value24) { return default!; }
                }
                public unsafe readonly partial record struct Name2
                {
                }
                public static unsafe partial class Name23
                {
            // BEGIN_CITED
                    public static Name1 Name20(
                    Name2 value1,
                    IReadOnlyList<Name3> value2)
                {
                    Name3[] value4 = value2
                        .OrderBy(static value3 => value3.Name4)
                        .ToArray();
                    using Name5 value5 = new();
                    Name6(value5, value1);
                    long value6 = 0;
                    bool value7 = value4.Length != 0;
                    List<Name7>? value8 = [];
                    long value9 = 17;
                    long value10 = 17;
                    long value11 = 17;
                    foreach (Name3 value12 in value4)
                    {
                        value5.Name8(value12.Name4);
                        value5.Name9(value12.Name10);
                        value5.Name11(value12.Name12);
                        value6 = checked(value6 + value12.Name10);
                        Name7[]? value13 = value12.Name13;
                        if (value13 is null)   // <- MUST-NOT-FIRE here
                        {
                            value7 = false;
                            continue;
                        }

                        foreach (Name7 value14 in value13)
                        {
                            value8!.Add(value14);
                            value9 = Name14(value9, value14);
                            value10 = Name15(value10, value14.Name16);
                            value10 = Name15(value10, value14.Name17);
                            value11 = Name14(value11, value14);
                        }
                    }

                    return new(
                        value1,
                        Name18.ToArray(),
                        value6,
                        value7 ? value9 : 0,
                        value11,
                        value10,
                        value7 ? value8!.ToArray() : null,
                        value5.Name19(),
                        value15: true);
                }
            // END_CITED
                    public static readonly Name24[] Name18 = default!;
                    public static long Name15(long value25, int value26) { return default!; }
                    public static long Name14(long value27, Name7 value28) { return default!; }
                    private static void Name6(Name5 value29, Name2 value30) { }
                }
                public unsafe readonly partial record struct Name24
                {
                }
                public unsafe readonly partial record struct Name3
                {
                    public int Name4 { get; init; }
                    public string Name12 { get; init; }
                    public long Name10 { get; init; }
                    public Name7[]? Name13 { get; init; }
                }
                public unsafe partial class Name5 : global::System.IDisposable
                {
                    private readonly global::System.Security.Cryptography.IncrementalHash Name22 = default!;
                    private bool Name21;
                    public void Name8(int value31) { }
                    public void Name9(long value32) { }
                    public void Name11(string value33) { }
                        public string Name19()
                {
                    if (Name21)
                    {
                        throw new InvalidOperationException("…1");
                    }

                    Name21 = true;
                    return Convert.ToHexString(Name22.GetHashAndReset());
                }
                    public void Dispose() { }
                    public Name5() { }
                }
                public unsafe readonly partial record struct Name7
                {
                    public int Name16 { get; init; }
                    public int Name17 { get; init; }
                }
            }

            """";

        private const string Source0987 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0987
            {
                public unsafe readonly partial record struct Name10
                {
                }
                public static unsafe partial class Name9
                {
            // BEGIN_CITED
                public static int Name8(
                    ReadOnlySpan<ushort> value1,
                    ReadOnlySpan<short> value2,
                    int value3,
                    Span<ulong> value4)
                {
                    _ = value2;
                    Span<int> value5 = stackalloc int[Name1.Length];
                    value5.Fill(-1);
                    int value6 = 0;
                    int value7 = (value3 % Name2) * Name3;
                    int value8 = ((value3 / Name2) % Name2) * Name3;
                    int value9 = (value3 / (Name2 * Name2)) * Name3;
                    for (int value10 = value9; value10 < value9 + Name3; value10++)
                    {
                        for (int value11 = value8; value11 < value8 + Name3; value11++)
                        {
                            int value12 = (value10 * Name4 + value11) * Name4;
                            for (int value13 = value7; value13 < value7 + Name3; value13++)
                            {
                                int value14 = value12 + value13;
                                int value15 = value1[value14];
                                if (!Name5[value15])   // <- MUST-NOT-FIRE here
                                {
                                    continue;
                                }

                                int value16 = Name6[value15];
                                int value17 = value5[value16];
                                if (value17 < 0)
                                {
                                    value17 = value5[value16] = value6++;
                                }

                                int value18 = ((value10 - value9) * Name3
                                        + value13 - value7)
                                    * Name3
                                    + value11 - value8;
                                value4[value17 * Name7 + (value18 >> 6)] |= 1UL << (value18 & 63);
                            }
                        }
                    }

                    return value6;
                }
            // END_CITED
                    public const int Name4 = 32;
                    public const int Name3 = 16;
                    public const int Name2 = 2;
                    public const int Name7 = 64;
                    public static readonly Name10[] Name1 = default!;
                    public static readonly byte[] Name6 = default!;
                    public static readonly bool[] Name5 = default!;
                }
            }

            """";

        private const string Source0988 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0988
            {
                public unsafe partial struct Name1
                {
                    public ushort Name6;
                }
                public static unsafe partial class Name11
                {
            // BEGIN_CITED
                public static int Name10(ReadOnlySpan<Name1> value1, int value2, Span<ulong> value3)
                {
                    Span<int> value4 = stackalloc int[Name2.Length];
                    value4.Fill(-1);
                    int value5 = 0;
                    int value6 = (value2 % Name3) * Name4;
                    int value7 = ((value2 / Name3) % Name3) * Name4;
                    int value8 = (value2 / (Name3 * Name3)) * Name4;
                    for (int value9 = value8; value9 < value8 + Name4; value9++)
                    {
                        for (int value10 = value7; value10 < value7 + Name4; value10++)
                        {
                            int value11 = (value9 * Name5 + value10) * Name5;
                            for (int value12 = value6; value12 < value6 + Name4; value12++)
                            {
                                int value13 = value11 + value12;
                                int value14 = value1[value13].Name6;
                                if (!Name7[value14])   // <- MUST-NOT-FIRE here
                                {
                                    continue;
                                }

                                int value15 = Name8[value14];
                                int value16 = value4[value15];
                                if (value16 < 0)
                                {
                                    value16 = value4[value15] = value5++;
                                }

                                int value17 = ((value9 - value8) * Name4
                                        + value12 - value6)
                                    * Name4
                                    + value10 - value7;
                                value3[value16 * Name9 + (value17 >> 6)] |= 1UL << (value17 & 63);
                            }
                        }
                    }

                    return value5;
                }
            // END_CITED
                    public const int Name5 = 32;
                    public const int Name4 = 16;
                    public const int Name3 = 2;
                    public const int Name9 = 64;
                    public static readonly Name12[] Name2 = default!;
                    public static readonly byte[] Name8 = default!;
                    public static readonly bool[] Name7 = default!;
                }
                public unsafe readonly partial record struct Name12
                {
                }
            }

            """";

        private const string Source0989 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0989
            {
                public unsafe partial struct Name1
                {
                    public ushort Name7;
                }
                public static unsafe partial class Name11
                {
            // BEGIN_CITED
                public static int Name10(
                    ReadOnlySpan<Name1> value1,
                    int value2,
                    ulong value3,
                    Span<ulong> value4)
                {
                    int value5 =
                        BitOperations.PopCount(value3);
                    if (value4.Length
                        != value5 * Name2)
                    {
                        throw new ArgumentException(
                            "…1",
                            nameof(value4));
                    }

                    Span<int> value6 = stackalloc int[Name3.Length];
                    value6.Fill(-1);
                    int value7 = 0;
                    for (int value8 = 0;
                        value8 < Name3.Length;
                        value8++)
                    {
                        if ((value3 & (1UL << value8)) != 0)
                        {
                            value6[value8] = value7++;
                        }
                    }

                    int value9 =
                        (value2 % Name4) * Name5;
                    int value10 =
                        ((value2 / Name4) % Name4)
                            * Name5;
                    int value11 =
                        (value2 / (Name4 * Name4))
                            * Name5;
                    for (int value12 = value11; value12 < value11 + Name5; value12++)
                    {
                        for (int value13 = value10; value13 < value10 + Name5; value13++)
                        {
                            int value14 =
                                (value12 * Name6 + value13) * Name6;
                            for (int value15 = value9;
                                value15 < value9 + Name5;
                                value15++)
                            {
                                int value16 = value14 + value15;
                                int value17 = value1[value16].Name7;
                                if (!Name8[value17])   // <- MUST-NOT-FIRE here
                                {
                                    continue;
                                }

                                int value18 = Name9[value17];
                                int value19 = value6[value18];
                                int value20 =
                                    ((value12 - value11) * Name5
                                        + value15 - value9)
                                    * Name5
                                    + value13 - value10;
                                value4[
                                    value19 * Name2
                                    + (value20 >> 6)] |=
                                    1UL << (value20 & 63);
                            }
                        }
                    }

                    return value5;
                }
            // END_CITED
                    public const int Name6 = 32;
                    public const int Name5 = 16;
                    public const int Name4 = 2;
                    public const int Name2 = 64;
                    public static readonly Name12[] Name3 = default!;
                    public static readonly byte[] Name9 = default!;
                    public static readonly bool[] Name8 = default!;
                }
                public unsafe readonly partial record struct Name12
                {
                }
            }

            """";

        [Fact(DisplayName = "CC-0940")]
        public Task CC0940Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0940",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSwallow,
                Source0940,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0941")]
        public Task CC0941Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0941",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0941,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0942")]
        public Task CC0942Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0942",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0942);

        [Fact(DisplayName = "CC-0943")]
        public Task CC0943Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0943",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0943);

        [Fact(DisplayName = "CC-0944")]
        public Task CC0944Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0944",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0944);

        [Fact(DisplayName = "CC-0945")]
        public Task CC0945Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0945",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0945);

        [Fact(DisplayName = "CC-0946")]
        public Task CC0946Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0946",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0946);

        [Fact(DisplayName = "CC-0947")]
        public Task CC0947Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0947",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0947);

        [Fact(DisplayName = "CC-0948")]
        public Task CC0948Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0948",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0948);

        [Fact(DisplayName = "CC-0949")]
        public Task CC0949Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0949",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0949);

        [Fact(DisplayName = "CC-0950")]
        public Task CC0950Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0950",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0950,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0951")]
        public Task CC0951Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 20 Dec 2026 correction (Overwatch ruling, b8): the claim "the clamp never acts" is false. In the real code n = int.Parse(args[4])
                // (SharedRingBenchmark.cs:92 at 9349e57) can be 0, and then Ceiling(p * 0) - 1 = -1 < 0. The case is a MUST-NOT-FIRE for Class 1/2.
                "CC-0951",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0951);

        [Fact(DisplayName = "CC-0952")]
        public Task CC0952Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0952",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0952);

        [Fact(DisplayName = "CC-0953")]
        public Task CC0953Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0953",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0953);

        [Fact(DisplayName = "CC-0954")]
        public Task CC0954Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0954",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0954);

        [Fact(DisplayName = "CC-0955")]
        public Task CC0955Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0955",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSwallow,
                Source0955);

        [Fact(DisplayName = "CC-0956")]
        public Task CC0956Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0956",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSwallow,
                Source0956);

        [Fact(DisplayName = "CC-0957")]
        public Task CC0957Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0957",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0957);

        [Fact(DisplayName = "CC-0958")]
        public Task CC0958Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0958",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0958);

        [Fact(DisplayName = "CC-0959")]
        public Task CC0959Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0959",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0959);

        [Fact(DisplayName = "CC-0960")]
        public Task CC0960Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0960",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0960);

        [Fact(DisplayName = "CC-0961")]
        public Task CC0961Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0961",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0961);

        [Fact(DisplayName = "CC-0962")]
        public Task CC0962Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0962",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0962);

        [Fact(DisplayName = "CC-0963")]
        public Task CC0963Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0963",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0963);

        [Fact(DisplayName = "CC-0964")]
        public Task CC0964Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0964",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0964);

        [Fact(DisplayName = "CC-0965")]
        public Task CC0965Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0965",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0965);

        [Fact(DisplayName = "CC-0966")]
        public Task CC0966Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0966",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0966);

        [Fact(DisplayName = "CC-0967")]
        public Task CC0967Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0967",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0967);

        [Fact(DisplayName = "CC-0968")]
        public Task CC0968Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0968",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0968);

        [Fact(DisplayName = "CC-0969")]
        public Task CC0969Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0969",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0969);

        [Fact(DisplayName = "CC-0970")]
        public Task CC0970Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0970",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0970);

        [Fact(DisplayName = "CC-0971")]
        public Task CC0971Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0971",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0971);

        [Fact(DisplayName = "CC-0972")]
        public Task CC0972Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0972",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0972);

        [Fact(DisplayName = "CC-0973")]
        public Task CC0973Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0973",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0973);

        [Fact(DisplayName = "CC-0974")]
        public Task CC0974Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0974",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0974);

        [Fact(DisplayName = "CC-0975")]
        public Task CC0975Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0975",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0975);

        [Fact(DisplayName = "CC-0976")]
        public Task CC0976Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0976",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0976);

        [Fact(DisplayName = "CC-0977")]
        public Task CC0977Async() =>
            // 22 Dec 2026 (Overwatch ruling): absent transparent type has slot -1 from Fill(-1); runtime execution on a section with type 1 present and type 2 absent succeeds with guard (masks[0]=0x0000000000000001) and throws System.IndexOutOfRangeException ("Index was outside the bounds of the array.") at index -64 + planeWord without guard. Flipped to MustNotFire / NoClass3.
            CanonicalCaseHarness.VerifyAsync(
                "CC-0977",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0977);

        [Fact(DisplayName = "CC-0978")]
        public Task CC0978Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0978",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0978);

        [Fact(DisplayName = "CC-0979")]
        public Task CC0979Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0979",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0979);

        [Fact(DisplayName = "CC-0980")]
        public Task CC0980Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0980",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0980);

        [Fact(DisplayName = "CC-0981")]
        public Task CC0981Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0981",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0981);

        [Fact(DisplayName = "CC-0982")]
        public Task CC0982Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0982",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0982);

        [Fact(DisplayName = "CC-0983")]
        public Task CC0983Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0983",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0983);

        [Fact(DisplayName = "CC-0984")]
        public Task CC0984Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0984",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0984);

        [Fact(DisplayName = "CC-0985")]
        public Task CC0985Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0985",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0985);

        [Fact(DisplayName = "CC-0986")]
        public Task CC0986Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0986",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0986);

        [Fact(DisplayName = "CC-0987")]
        public Task CC0987Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0987",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0987);

        [Fact(DisplayName = "CC-0988")]
        public Task CC0988Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0988",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0988);

        [Fact(DisplayName = "CC-0989")]
        public Task CC0989Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0989",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0989);
    }
}
