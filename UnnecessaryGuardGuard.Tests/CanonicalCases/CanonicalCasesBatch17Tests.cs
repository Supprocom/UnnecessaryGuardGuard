using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch17Tests
    {
        private const string Source0740 =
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
            namespace CanonicalCase_0740
            {
                internal unsafe partial class Name3
                {
            // BEGIN_CITED
                private static bool Name2(
                    IOperation value1,
                    IMethodSymbol value2,
                    SyntaxNode value3)
                {
                    foreach (IOperation value4 in value1.DescendantsAndSelf())
                    {
                        if (Name1(value4.Syntax, value3))   // <- MUST-FIRE here
                        {
                            continue;
                        }

                        if (value4 is ILocalReferenceOperation value5)
                        {
                            SyntaxNode? value6 = value5.Local
                                .DeclaringSyntaxReferences
                                .FirstOrDefault()
                                ?.GetSyntax();
                            if (value6 is null
                                || !value3.Span.Contains(value6.Span))
                            {
                                return true;
                            }
                        }

                        if (value4 is IParameterReferenceOperation value7
                            && !SymbolEqualityComparer.Default.Equals(
                                value7.Parameter.ContainingSymbol,
                                value2))
                        {
                            return true;
                        }

                        if (value4 is IInstanceReferenceOperation value8
                            && value8.ReferenceKind
                                == InstanceReferenceKind.ContainingTypeInstance)
                        {
                            return true;
                        }
                    }

                    return false;
                }
            // END_CITED
                    private static bool Name1(global::Microsoft.CodeAnalysis.SyntaxNode value9, global::Microsoft.CodeAnalysis.SyntaxNode? value10) => OpaqueStub.Value<bool>();
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source0741 =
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
            namespace CanonicalCase_0741
            {
                internal unsafe partial class Name7
                {
            // BEGIN_CITED
                private bool Name6(
                    SyntaxNode value1,
                    CancellationToken value2,
                    out Name1 value3)
                {
                    ImmutableArray<Name1> value4 = Name2(
                        value1.SyntaxTree,
                        value2);
                    int value5 = value1.SpanStart;
                    foreach (Name1 value8 in value4
                        .Where(value6 => value6.Name3 <= value5 && value5 < value6.Name4)
                        .OrderByDescending(value7 => value7.Name3))
                    {
                        if (Name5(   // <- MUST-NOT-FIRE here
                            value8,
                            value1,
                            value2))
                        {
                            continue;
                        }

                        value3 = value8;
                        return true;
                    }

                    value3 = default;
                    return false;
                }
            // END_CITED
                    private global::System.Collections.Immutable.ImmutableArray<Name7.Name1> Name2(global::Microsoft.CodeAnalysis.SyntaxTree value9, global::System.Threading.CancellationToken value10) { return default!; }
                    private bool Name5(Name7.Name1 value11, global::Microsoft.CodeAnalysis.SyntaxNode value12, global::System.Threading.CancellationToken value13) { return default!; }
                    private unsafe readonly partial struct Name1
                    {
                        internal int Name3 { get; }
                        internal int Name4 { get; }
                    }
                }
            }

            """";

        private const string Source0742 =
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
            namespace CanonicalCase_0742
            {
                public unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name5(OperationBlockAnalysisContext value1, Name1 value2)
                {
                    foreach (IOperation value3 in value1.OperationBlocks)
                    {
                        if (!value3.DescendantsAndSelf().Any(value4 =>   // <- MUST-FIRE here
                            value2.Name2(value4)
                            || value2.Name3(value4)))
                        {
                            continue;
                        }

                        ControlFlowGraph value5 = value1.GetControlFlowGraph(value3);
                        HashSet<Location> value6 = [];
                        Name4(value5, value2, value1, value6);
                    }
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value7) { }
                    private static void Name4(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value8, Name6.Name1 value9, global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext value10, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.Location> value11) { }
                    private unsafe partial class Name1
                    {
                        internal bool Name3(global::Microsoft.CodeAnalysis.IOperation value12) { return default!; }
                        internal bool Name2(global::Microsoft.CodeAnalysis.IOperation value13) { return default!; }
                    }
                }
            }

            """";

        private const string Source0743 =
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
            namespace CanonicalCase_0743
            {
                public unsafe partial class Name18 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value33) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name6(global::Microsoft.CodeAnalysis.IOperation value34) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation>();
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name8(global::Microsoft.CodeAnalysis.IOperation? value35) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.ISymbol?>();
                    private unsafe partial class Name1
                    {
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value36) => OpaqueStub.Value<bool>();
                        internal bool Name7(global::Microsoft.CodeAnalysis.ITypeSymbol? value37) => OpaqueStub.Value<bool>();
                        internal bool Name16(global::Microsoft.CodeAnalysis.IOperation value38) => OpaqueStub.Value<bool>();
                        internal static bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value39) => OpaqueStub.Value<bool>();
                    }
                    private unsafe partial class Name12
                    {
                        private readonly bool value30;
                        private readonly string? value31;
                        public Name12(global::Microsoft.CodeAnalysis.ISymbol? value40, global::Microsoft.CodeAnalysis.ISymbol? value41, bool value30, string? value31) { }
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name10 { get; }
                        internal string? Name13 { get; }
                    }
                    private unsafe partial class Name19
                    {
            // BEGIN_CITED
                    private void Name4(IOperation value1)
                    {
                        switch (value1)
                        {
                            case ISimpleAssignmentOperation { Target: ILocalReferenceOperation value2 } value3
                                when Name1.Name2(value2.Local.Type)
                                    || value4.Name3(value2.Local.Type)
                                    || (value2.Local.IsRef && value3.IsRef):
                                Name4(value3.Value);
                                Name5(value2.Local, value3.Value);
                                return;
                            case IAssignmentOperation { Target: var value5 } value6
                                when Name6(value5) is IPropertyReferenceOperation { Instance: { } value7 } value8
                                    && value4.Name7(value7.Type):
                                Name4(value8.Instance);
                                foreach (IArgumentOperation value9 in value8.Arguments)
                                {
                                    Name4(value9);
                                }

                                Name4(value6.Value);
                                if (Name8(value7) is ISymbol value10)
                                {
                                    Name9(value11 => SymbolEqualityComparer.Default.Equals(value11.Name10, value10), value10.Name + "…1");
                                }

                                return;
                            case IIncrementOrDecrementOperation { Target: var value12 } value13
                                when Name6(value12) is IPropertyReferenceOperation { Instance: { } value14 }
                                    && value4.Name7(value14.Type):
                                foreach (IOperation value15 in value13.ChildOperations)
                                {
                                    Name4(value15);
                                }

                                if (Name8(value14) is ISymbol value16)
                                {
                                    Name9(value17 => SymbolEqualityComparer.Default.Equals(value17.Name10, value16), value16.Name + "…2");
                                }

                                return;
                            case ILocalReferenceOperation value18
                                when value19.Name11.TryGetValue(value18.Local, out Name12? value20) && value20.Name13 is not null:
                                value21?.Invoke(value18.Syntax, value18.Local.Name, value20.Name13);
                                return;
                            case IFlowCaptureOperation { Value: { } value22 } value23:
                                
                                if (Name6(value22) is ILocalReferenceOperation or IParameterReferenceOperation && Name8(value22) is ISymbol value24)
                                {
                                    value19.Name14[value23.Id] = value24;
                                }

                                break;
                            case IInvocationOperation value25:
                                if (value25.Instance is not null)
                                {
                                    Name4(value25.Instance);
                                }

                                foreach (IArgumentOperation value26 in value25.Arguments)
                                {
                                    if (value26.Parameter?.RefKind == RefKind.Out && Name1.Name2(value26.Parameter.Type))   // <- MUST-FIRE here
                                    {
                                        continue;
                                    }

                                    Name4(value26);
                                }

                                Name15(value25);
                                if (value4.Name16(value25)
                                    && value25.Instance is not null
                                    && Name8(value25.Instance) is ISymbol value27)
                                {
                                    foreach (IArgumentOperation value28 in value25.Arguments)
                                    {
                                        if (value28.Parameter?.RefKind == RefKind.Out
                                            && Name17(value28.Value) is ILocalSymbol value29
                                            && Name1.Name2(value29.Type))
                                        {
                                            value19.Name11[value29] = new Name12(value27, value27, value30: false, value31: null);
                                        }
                                    }
                                }

                                return;
                        }

                        foreach (IOperation value32 in value1.ChildOperations)
                        {
                            Name4(value32);
                        }
                    }
            // END_CITED
                        private readonly Name18.Name1 value4;
                        private readonly Name18.Name20 value19;
                        private readonly global::System.Action<global::Microsoft.CodeAnalysis.SyntaxNode, string, string>? value21;
                        private void Name5(global::Microsoft.CodeAnalysis.ILocalSymbol value42, global::Microsoft.CodeAnalysis.IOperation value43) { }
                        private void Name15(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value44) { }
                        private static global::Microsoft.CodeAnalysis.ILocalSymbol? Name17(global::Microsoft.CodeAnalysis.IOperation value45) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.ILocalSymbol?>();
                        private void Name9(global::System.Func<Name18.Name12, bool> value46, string value47) { }
                    }
                    private unsafe partial class Name20
                    {
                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ILocalSymbol, Name18.Name12> Name11 { get; }
                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name14 { get; }
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source0744 =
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
            namespace CanonicalCase_0744
            {
                public unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name4
                    {
            // BEGIN_CITED
                    internal bool Name2(ITypeSymbol? value1)
                    {
                        if (Name1 is null || value1 is not INamedTypeSymbol value2)
                        {
                            return false;
                        }

                        foreach (AttributeData value3 in value2.GetAttributes())
                        {
                            if (SymbolEqualityComparer.Default.Equals(value3.AttributeClass, Name1))   // <- MUST-NOT-FIRE here
                            {
                                return true;
                            }
                        }

                        return false;
                    }
            // END_CITED
                        private readonly global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name1 = default!;
                    }
                }
            }

            """";

        private const string Source0745 =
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
            namespace CanonicalCase_0745
            {
                public unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value3) { }
                    private unsafe partial class Name4
                    {
            // BEGIN_CITED
                    internal bool Name2(INamedTypeSymbol value1)
                    {
                        if (Name1 is null)
                        {
                            return false;
                        }

                        foreach (AttributeData value2 in value1.GetAttributes())
                        {
                            if (SymbolEqualityComparer.Default.Equals(value2.AttributeClass, Name1))   // <- MUST-NOT-FIRE here
                            {
                                return true;
                            }
                        }

                        return false;
                    }
            // END_CITED
                        private readonly global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name1 = default!;
                    }
                }
            }

            """";

        private const string Source0746 =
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
            namespace CanonicalCase_0746
            {
                public unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value10) { }
                    private static global::Microsoft.CodeAnalysis.ITypeSymbol Name1(global::Microsoft.CodeAnalysis.ITypeSymbol value11) { return default!; }
                    private unsafe partial class Name8
                    {
            // BEGIN_CITED
                    private bool Name6(ITypeSymbol? value1, ImmutableHashSet<ITypeSymbol>? value2)
                    {
                        if (value1 is null)
                        {
                            return false;
                        }

                        ITypeSymbol value3 = Name1(value1);
                        if (value3 is not INamedTypeSymbol value4 || value4.IsRefLikeType || Name2(value4) || Name3(value4.ContainingAssembly))
                        {
                            return false;
                        }

                        INamedTypeSymbol value5 = value4.OriginalDefinition;
                        if (Name4.TryGetValue(value5, out bool value6))
                        {
                            return value6;
                        }

                        ImmutableHashSet<ITypeSymbol> value7 = value2
                            ?? ImmutableHashSet<ITypeSymbol>.Empty.WithComparer(SymbolEqualityComparer.Default);
                        if (value7.Contains(value5))
                        {
                            return false;
                        }

                        value7 = value7.Add(value5);
                        bool value8 = Name5(value5);
                        if (!value8)
                        {
                            foreach (IFieldSymbol value9 in value5.GetMembers().OfType<IFieldSymbol>())
                            {
                                if (!value9.IsStatic && (Name2(value9.Type) || Name6(value9.Type, value7)))   // <- MUST-NOT-FIRE here
                                {
                                    value8 = true;
                                    break;
                                }
                            }
                        }

                        if (value2 is null)
                        {
                            Name4[value5] = value8;
                        }

                        return value8;
                    }
            // END_CITED
                        private readonly global::System.Collections.Concurrent.ConcurrentDictionary<global::Microsoft.CodeAnalysis.ITypeSymbol, bool> Name4 = default!;
                        internal bool Name3(global::Microsoft.CodeAnalysis.IAssemblySymbol? value12) { return default!; }
                        internal bool Name5(global::Microsoft.CodeAnalysis.INamedTypeSymbol value13) { return default!; }
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value14) { return default!; }
                    }
                }
            }

            """";

        private const string Source0747 =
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
            namespace CanonicalCase_0747
            {
                public unsafe readonly partial struct Name1
                {
                    public void Name11(Name12 value16, global::Microsoft.CodeAnalysis.Diagnostic value17) { }
                    public Name8 Name3 { get; }
                    public global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.Diagnostic> Name6 { get; }
                    public global::System.Threading.CancellationToken Name2 { get; }
                }
                public abstract unsafe partial class Name12
                {
                    public static Name12 Name13(string value18, global::System.Func<global::System.Threading.CancellationToken, global::System.Threading.Tasks.Task<Name8>> value19, string? value11) { return default!; }
                }
                public static unsafe partial class Name15
                {
                    public static global::Microsoft.CodeAnalysis.SyntaxAnnotation Name16 { get; }
                }
                public partial class Name18 : Name19
                {
            // BEGIN_CITED
                    public override async Task Name17(Name1 value1)
                {
                    CancellationToken value2 = value1.Name2;
                    SyntaxNode? value3 = await value1.Name3.Name4(value2).ConfigureAwait(false);
                    SemanticModel? value4 = await value1.Name3.Name5(value2).ConfigureAwait(false);
                    if (value3 is null || value4 is null) return;
                    foreach (Diagnostic value5 in value1.Name6)
                    {
                        value2.ThrowIfCancellationRequested();
                        SyntaxNode value6 = value3.FindNode(value5.Location.SourceSpan, getInnermostNodeForTie: true);
                        if (string.Equals(value5.Id, "…1", StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                        {
                            TypeDeclarationSyntax? value7 = value6.FirstAncestorOrSelf<TypeDeclarationSyntax>();
                            if (value7 is null || !Name7(value3, value7, value4, value2, out TypeDeclarationSyntax? value8)) continue;
                            Name8 value9 = value1.Name3.Name9(value3.ReplaceNode(value7, value8!));
                            if (!await Name10(value1.Name3, value9, value5.Id, value2).ConfigureAwait(false)) continue;
                            value1.Name11(Name12.Name13("…2", value10 => Task.FromResult(value9),
                                value11: "…3"), value5);
                            continue;
                        }

                        LocalDeclarationStatementSyntax? value12 = value6.FirstAncestorOrSelf<LocalDeclarationStatementSyntax>();
                        if (value12 is null || !Name14(value12, value4, value2)) continue;
                        LocalDeclarationStatementSyntax value13 = value12
                            .WithUsingKeyword(SyntaxFactory.Token(SyntaxKind.UsingKeyword).WithTrailingTrivia(SyntaxFactory.Space))
                            .WithAdditionalAnnotations(Name15.Name16);
                        Name8 value14 = value1.Name3.Name9(value3.ReplaceNode(value12, value13));
                        if (!await Name10(value1.Name3, value14, value5.Id, value2).ConfigureAwait(false)) continue;
                        value1.Name11(Name12.Name13("…4", value15 => Task.FromResult(value14),
                            value11: "…5"), value5);
                    }
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<string> Name21 { get; }
                    private static bool Name14(global::Microsoft.CodeAnalysis.CSharp.Syntax.LocalDeclarationStatementSyntax value20, global::Microsoft.CodeAnalysis.SemanticModel value21, global::System.Threading.CancellationToken value22) { return default!; }
                    private static global::System.Threading.Tasks.Task<bool> Name10(Name8 value23, Name8 value24, string value25, global::System.Threading.CancellationToken value26) { return default!; }
                    private static bool Name7(global::Microsoft.CodeAnalysis.SyntaxNode value27, global::Microsoft.CodeAnalysis.CSharp.Syntax.TypeDeclarationSyntax value28, global::Microsoft.CodeAnalysis.SemanticModel value29, global::System.Threading.CancellationToken value30, scoped out global::Microsoft.CodeAnalysis.CSharp.Syntax.TypeDeclarationSyntax? value31) { value31 = default!; return default!; }
                }
                public abstract unsafe partial class Name19
                {
                    public abstract global::System.Threading.Tasks.Task Name17(Name1 value32);
                    public abstract global::System.Collections.Immutable.ImmutableArray<string> Name21 { get; }
                }
                public unsafe partial class Name20
                {
                }
                public unsafe partial class Name8 : Name20
                {
                    public global::System.Threading.Tasks.Task<global::Microsoft.CodeAnalysis.SyntaxNode?> Name4(global::System.Threading.CancellationToken value33 = default) { return default!; }
                    public global::System.Threading.Tasks.Task<global::Microsoft.CodeAnalysis.SemanticModel?> Name5(global::System.Threading.CancellationToken value34 = default) { return default!; }
                    public Name8 Name9(global::Microsoft.CodeAnalysis.SyntaxNode value35) { return default!; }
                }
            }

            """";

        private const string Source0748 =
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
            namespace CanonicalCase_0748
            {
                public unsafe readonly partial struct Name1
                {
                    public void Name11(Name12 value16, global::Microsoft.CodeAnalysis.Diagnostic value17) { }
                    public Name8 Name3 { get; }
                    public global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.Diagnostic> Name6 { get; }
                    public global::System.Threading.CancellationToken Name2 { get; }
                }
                public abstract unsafe partial class Name12
                {
                    public static Name12 Name13(string value18, global::System.Func<global::System.Threading.CancellationToken, global::System.Threading.Tasks.Task<Name8>> value19, string? value11) { return default!; }
                }
                public static unsafe partial class Name15
                {
                    public static global::Microsoft.CodeAnalysis.SyntaxAnnotation Name16 { get; }
                }
                public partial class Name18 : Name19
                {
            // BEGIN_CITED
                    public override async Task Name17(Name1 value1)
                {
                    CancellationToken value2 = value1.Name2;
                    SyntaxNode? value3 = await value1.Name3.Name4(value2).ConfigureAwait(false);
                    SemanticModel? value4 = await value1.Name3.Name5(value2).ConfigureAwait(false);
                    if (value3 is null || value4 is null) return;
                    foreach (Diagnostic value5 in value1.Name6)
                    {
                        value2.ThrowIfCancellationRequested();
                        SyntaxNode value6 = value3.FindNode(value5.Location.SourceSpan, getInnermostNodeForTie: true);
                        if (string.Equals(value5.Id, "…1", StringComparison.Ordinal))
                        {
                            TypeDeclarationSyntax? value7 = value6.FirstAncestorOrSelf<TypeDeclarationSyntax>();
                            if (value7 is null || !Name7(value3, value7, value4, value2, out TypeDeclarationSyntax? value8)) continue;
                            Name8 value9 = value1.Name3.Name9(value3.ReplaceNode(value7, value8!));
                            if (!await Name10(value1.Name3, value9, value5.Id, value2).ConfigureAwait(false)) continue;   // <- MUST-NOT-FIRE here
                            value1.Name11(Name12.Name13("…2", value10 => Task.FromResult(value9),
                                value11: "…3"), value5);
                            continue;
                        }

                        LocalDeclarationStatementSyntax? value12 = value6.FirstAncestorOrSelf<LocalDeclarationStatementSyntax>();
                        if (value12 is null || !Name14(value12, value4, value2)) continue;
                        LocalDeclarationStatementSyntax value13 = value12
                            .WithUsingKeyword(SyntaxFactory.Token(SyntaxKind.UsingKeyword).WithTrailingTrivia(SyntaxFactory.Space))
                            .WithAdditionalAnnotations(Name15.Name16);
                        Name8 value14 = value1.Name3.Name9(value3.ReplaceNode(value12, value13));
                        if (!await Name10(value1.Name3, value14, value5.Id, value2).ConfigureAwait(false)) continue;
                        value1.Name11(Name12.Name13("…4", value15 => Task.FromResult(value14),
                            value11: "…5"), value5);
                    }
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<string> Name21 { get; }
                    private static bool Name14(global::Microsoft.CodeAnalysis.CSharp.Syntax.LocalDeclarationStatementSyntax value20, global::Microsoft.CodeAnalysis.SemanticModel value21, global::System.Threading.CancellationToken value22) { return default!; }
                    private static global::System.Threading.Tasks.Task<bool> Name10(Name8 value23, Name8 value24, string value25, global::System.Threading.CancellationToken value26) { return default!; }
                    private static bool Name7(global::Microsoft.CodeAnalysis.SyntaxNode value27, global::Microsoft.CodeAnalysis.CSharp.Syntax.TypeDeclarationSyntax value28, global::Microsoft.CodeAnalysis.SemanticModel value29, global::System.Threading.CancellationToken value30, scoped out global::Microsoft.CodeAnalysis.CSharp.Syntax.TypeDeclarationSyntax? value31) { value31 = default!; return default!; }
                }
                public abstract unsafe partial class Name19
                {
                    public abstract global::System.Threading.Tasks.Task Name17(Name1 value32);
                    public abstract global::System.Collections.Immutable.ImmutableArray<string> Name21 { get; }
                }
                public unsafe partial class Name20
                {
                }
                public unsafe partial class Name8 : Name20
                {
                    public global::System.Threading.Tasks.Task<global::Microsoft.CodeAnalysis.SyntaxNode?> Name4(global::System.Threading.CancellationToken value33 = default) { return default!; }
                    public global::System.Threading.Tasks.Task<global::Microsoft.CodeAnalysis.SemanticModel?> Name5(global::System.Threading.CancellationToken value34 = default) { return default!; }
                    public Name8 Name9(global::Microsoft.CodeAnalysis.SyntaxNode value35) { return default!; }
                }
            }

            """";

        private const string Source0749 =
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
            namespace CanonicalCase_0749
            {
                public unsafe readonly partial struct Name1
                {
                    public void Name11(Name12 value16, global::Microsoft.CodeAnalysis.Diagnostic value17) { }
                    public Name8 Name3 { get; }
                    public global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.Diagnostic> Name6 { get; }
                    public global::System.Threading.CancellationToken Name2 { get; }
                }
                public abstract unsafe partial class Name12
                {
                    public static Name12 Name13(string value18, global::System.Func<global::System.Threading.CancellationToken, global::System.Threading.Tasks.Task<Name8>> value19, string? value11) { return default!; }
                }
                public static unsafe partial class Name15
                {
                    public static global::Microsoft.CodeAnalysis.SyntaxAnnotation Name16 { get; }
                }
                public partial class Name18 : Name19
                {
            // BEGIN_CITED
                    public override async Task Name17(Name1 value1)
                {
                    CancellationToken value2 = value1.Name2;
                    SyntaxNode? value3 = await value1.Name3.Name4(value2).ConfigureAwait(false);
                    SemanticModel? value4 = await value1.Name3.Name5(value2).ConfigureAwait(false);
                    if (value3 is null || value4 is null) return;
                    foreach (Diagnostic value5 in value1.Name6)
                    {
                        value2.ThrowIfCancellationRequested();
                        SyntaxNode value6 = value3.FindNode(value5.Location.SourceSpan, getInnermostNodeForTie: true);
                        if (string.Equals(value5.Id, "…1", StringComparison.Ordinal))
                        {
                            TypeDeclarationSyntax? value7 = value6.FirstAncestorOrSelf<TypeDeclarationSyntax>();
                            if (value7 is null || !Name7(value3, value7, value4, value2, out TypeDeclarationSyntax? value8)) continue;
                            Name8 value9 = value1.Name3.Name9(value3.ReplaceNode(value7, value8!));
                            if (!await Name10(value1.Name3, value9, value5.Id, value2).ConfigureAwait(false)) continue;
                            value1.Name11(Name12.Name13("…2", value10 => Task.FromResult(value9),
                                value11: "…3"), value5);
                            continue;
                        }

                        LocalDeclarationStatementSyntax? value12 = value6.FirstAncestorOrSelf<LocalDeclarationStatementSyntax>();
                        if (value12 is null || !Name14(value12, value4, value2)) continue;
                        LocalDeclarationStatementSyntax value13 = value12
                            .WithUsingKeyword(SyntaxFactory.Token(SyntaxKind.UsingKeyword).WithTrailingTrivia(SyntaxFactory.Space))
                            .WithAdditionalAnnotations(Name15.Name16);
                        Name8 value14 = value1.Name3.Name9(value3.ReplaceNode(value12, value13));
                        if (!await Name10(value1.Name3, value14, value5.Id, value2).ConfigureAwait(false)) continue;   // <- MUST-NOT-FIRE here
                        value1.Name11(Name12.Name13("…4", value15 => Task.FromResult(value14),
                            value11: "…5"), value5);
                    }
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<string> Name21 { get; }
                    private static bool Name14(global::Microsoft.CodeAnalysis.CSharp.Syntax.LocalDeclarationStatementSyntax value20, global::Microsoft.CodeAnalysis.SemanticModel value21, global::System.Threading.CancellationToken value22) { return default!; }
                    private static global::System.Threading.Tasks.Task<bool> Name10(Name8 value23, Name8 value24, string value25, global::System.Threading.CancellationToken value26) { return default!; }
                    private static bool Name7(global::Microsoft.CodeAnalysis.SyntaxNode value27, global::Microsoft.CodeAnalysis.CSharp.Syntax.TypeDeclarationSyntax value28, global::Microsoft.CodeAnalysis.SemanticModel value29, global::System.Threading.CancellationToken value30, scoped out global::Microsoft.CodeAnalysis.CSharp.Syntax.TypeDeclarationSyntax? value31) { value31 = default!; return default!; }
                }
                public abstract unsafe partial class Name19
                {
                    public abstract global::System.Threading.Tasks.Task Name17(Name1 value32);
                    public abstract global::System.Collections.Immutable.ImmutableArray<string> Name21 { get; }
                }
                public unsafe partial class Name20
                {
                }
                public unsafe partial class Name8 : Name20
                {
                    public global::System.Threading.Tasks.Task<global::Microsoft.CodeAnalysis.SyntaxNode?> Name4(global::System.Threading.CancellationToken value33 = default) { return default!; }
                    public global::System.Threading.Tasks.Task<global::Microsoft.CodeAnalysis.SemanticModel?> Name5(global::System.Threading.CancellationToken value34 = default) { return default!; }
                    public Name8 Name9(global::Microsoft.CodeAnalysis.SyntaxNode value35) { return default!; }
                }
            }

            """";

        private const string Source0750 =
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
            namespace CanonicalCase_0750
            {
                public unsafe partial class Name3 : Name4
                {
            // BEGIN_CITED
                private static bool Name2(LocalDeclarationStatementSyntax value1, SemanticModel value2, CancellationToken value3)
                {
                    if (value1.Parent is not BlockSyntax value4 || value1.Declaration.Variables.Count != 1
                        || !value1.UsingKeyword.IsKind(SyntaxKind.None) || !value1.AwaitKeyword.IsKind(SyntaxKind.None)
                        || value1.Modifiers.Count != 0 || value1.Declaration.Variables[0].Initializer is null) return false;
                    VariableDeclaratorSyntax value5 = value1.Declaration.Variables[0];
                    if (value2.GetDeclaredSymbol(value5, value3) is not ILocalSymbol value6 || !Name1(value6.Type, value2.Compilation)) return false;
                    
                    if (value4.DescendantNodes().Any(static value7 => value7 is AwaitExpressionSyntax or YieldStatementSyntax or GotoStatementSyntax)) return false;
                    foreach (IdentifierNameSyntax value8 in value4.DescendantNodes().OfType<IdentifierNameSyntax>())
                    {
                        value3.ThrowIfCancellationRequested();
                        if (!SymbolEqualityComparer.Default.Equals(value2.GetSymbolInfo(value8, value3).Symbol, value6)) continue;   // <- MUST-NOT-FIRE here
                        if (value8.Ancestors().TakeWhile(value9 => value9 != value4)
                            .Any(static value10 => value10 is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax)) return false;
                        if (value8.Parent is ArgumentSyntax value11 && !value11.RefKindKeyword.IsKind(SyntaxKind.None)) return false;
                        if (value8.Parent is AssignmentExpressionSyntax value12 && value12.Left == value8) return false;
                        if (value8.Parent is PrefixUnaryExpressionSyntax or PostfixUnaryExpressionSyntax) return false;
                        if (value8.Parent is MemberAccessExpressionSyntax value13 && value13.Expression == value8
                            && value13.Parent is InvocationExpressionSyntax value14
                            && value2.GetSymbolInfo(value14, value3).Symbol is IMethodSymbol value15
                            && value15.Name is "…1" or "…2" or "…3") return false;
                    }
                    return true;
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<string> Name6 { get; }
                    public override global::System.Threading.Tasks.Task Name7(Name5 value16) { return default!; }
                    private static bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol value17, global::Microsoft.CodeAnalysis.Compilation value18) { return default!; }
                }
                public abstract unsafe partial class Name4
                {
                    public abstract global::System.Threading.Tasks.Task Name7(Name5 value19);
                    public abstract global::System.Collections.Immutable.ImmutableArray<string> Name6 { get; }
                }
                public unsafe readonly partial struct Name5
                {
                }
            }

            """";

        private const string Source0751 =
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
            namespace CanonicalCase_0751
            {
                public unsafe partial class Name3 : Name4
                {
            // BEGIN_CITED
                private static bool Name2(LocalDeclarationStatementSyntax value1, SemanticModel value2, CancellationToken value3)
                {
                    if (value1.Parent is not BlockSyntax value4 || value1.Declaration.Variables.Count != 1
                        || !value1.UsingKeyword.IsKind(SyntaxKind.None) || !value1.AwaitKeyword.IsKind(SyntaxKind.None)
                        || value1.Modifiers.Count != 0 || value1.Declaration.Variables[0].Initializer is null) return false;
                    VariableDeclaratorSyntax value5 = value1.Declaration.Variables[0];
                    if (value2.GetDeclaredSymbol(value5, value3) is not ILocalSymbol value6 || !Name1(value6.Type, value2.Compilation)) return false;
                    
                    if (value4.DescendantNodes().Any(static value7 => value7 is AwaitExpressionSyntax or YieldStatementSyntax or GotoStatementSyntax)) return false;
                    foreach (IdentifierNameSyntax value8 in value4.DescendantNodes().OfType<IdentifierNameSyntax>())
                    {
                        value3.ThrowIfCancellationRequested();
                        if (!SymbolEqualityComparer.Default.Equals(value2.GetSymbolInfo(value8, value3).Symbol, value6)) continue;
                        if (value8.Ancestors().TakeWhile(value9 => value9 != value4)   // <- MUST-NOT-FIRE here
                            .Any(static value10 => value10 is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax)) return false;
                        if (value8.Parent is ArgumentSyntax value11 && !value11.RefKindKeyword.IsKind(SyntaxKind.None)) return false;
                        if (value8.Parent is AssignmentExpressionSyntax value12 && value12.Left == value8) return false;
                        if (value8.Parent is PrefixUnaryExpressionSyntax or PostfixUnaryExpressionSyntax) return false;
                        if (value8.Parent is MemberAccessExpressionSyntax value13 && value13.Expression == value8
                            && value13.Parent is InvocationExpressionSyntax value14
                            && value2.GetSymbolInfo(value14, value3).Symbol is IMethodSymbol value15
                            && value15.Name is "…1" or "…2" or "…3") return false;
                    }
                    return true;
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<string> Name6 { get; }
                    public override global::System.Threading.Tasks.Task Name7(Name5 value16) { return default!; }
                    private static bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol value17, global::Microsoft.CodeAnalysis.Compilation value18) { return default!; }
                }
                public abstract unsafe partial class Name4
                {
                    public abstract global::System.Threading.Tasks.Task Name7(Name5 value19);
                    public abstract global::System.Collections.Immutable.ImmutableArray<string> Name6 { get; }
                }
                public unsafe readonly partial struct Name5
                {
                }
            }

            """";

        private const string Source0752 =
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
            namespace CanonicalCase_0752
            {
                public unsafe partial class Name13 : global::Microsoft.CodeAnalysis.IIncrementalGenerator
                {
            // BEGIN_CITED
                private static Name1 Name11(INamedTypeSymbol value1, ClassDeclarationSyntax value2)
                {
                    ImmutableArray<Diagnostic>.Builder value3 = ImmutableArray.CreateBuilder<Diagnostic>();
                    if (!Name2(value1, value2))
                    {
                        value3.Add(Diagnostic.Create(Name3, value2.Identifier.GetLocation(), value1.Name));
                        return new(null, string.Empty, value3.ToImmutable());
                    }

                    ImmutableArray<Name4>.Builder value4 = ImmutableArray.CreateBuilder<Name4>();
                    bool value5 = false;
                    bool value6 = false;

                    foreach (ISymbol value7 in value1.GetMembers())
                    {
                        if (value7.IsImplicitlyDeclared)   // <- MUST-FIRE here
                        {
                            continue;
                        }

                        if (value7 is IEventSymbol value8)
                        {
                            value3.Add(Diagnostic.Create(
                                Name5,
                                value8.Locations.FirstOrDefault() ?? value2.Identifier.GetLocation(),
                                value8.Name,
                                value1.Name,
                                value8.Type.ToDisplayString()));
                            continue;
                        }

                        if (value7 is not IFieldSymbol { IsStatic: false, IsConst: false } value9)
                        {
                            continue;
                        }

                        if (!Name6(value1, value9, value3, out Name4 value10))
                        {
                            continue;
                        }

                        if (value10.Name7)
                        {
                            value5 = true;
                        }

                        if (value10.Name8)
                        {
                            value6 = true;
                        }

                        value4.Add(value10);
                    }

                    if (value3.Count != 0)
                    {
                        return new(null, string.Empty, value3.ToImmutable());
                    }

                    bool value11 = Name9(value1);
                    string value12 = value1.ContainingNamespace.IsGlobalNamespace ? string.Empty : value1.ContainingNamespace.ToDisplayString();
                    string value13 = (value12.Length == 0 ? value1.Name : value12 + "…1" + value1.Name) + "…2";
                    string value14 = value1.DeclaredAccessibility == Accessibility.Public ? "…3" : "…4";
                    string value15 = value1.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                    return new(
                        Name10(value12, value1.Name, value15, value14, value4.ToImmutable(), value5, value6, value11),
                        value13,
                        value3.ToImmutable());
                }
            // END_CITED
                    private const string Name12 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name5 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name12,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true);
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name3 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name12,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true);
                    public void Initialize(global::Microsoft.CodeAnalysis.IncrementalGeneratorInitializationContext value16) { }
                    private static bool Name2(global::Microsoft.CodeAnalysis.INamedTypeSymbol value17, global::Microsoft.CodeAnalysis.CSharp.Syntax.ClassDeclarationSyntax value18) { return default!; }
                    private static bool Name9(global::Microsoft.CodeAnalysis.INamedTypeSymbol value19) { return default!; }
                    private static bool Name6(global::Microsoft.CodeAnalysis.INamedTypeSymbol value20, global::Microsoft.CodeAnalysis.IFieldSymbol value21, global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.Diagnostic>.Builder value22, scoped out Name13.Name4 value23) { value23 = default!; return default!; }
                    private static string Name10(string value24, string value25, string value26, string value27, global::System.Collections.Immutable.ImmutableArray<Name13.Name4> value28, bool value29, bool value30, bool value31) { return default!; }
                    private unsafe partial class Name1
                    {
                        public Name1(string? value32, string value33, global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.Diagnostic> value34) { }
                    }
                    private unsafe readonly partial struct Name4
                    {
                        internal bool Name7 { get; }
                        internal bool Name8 { get; }
                    }
                }
            }

            """";

        private const string Source0753 =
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
            namespace CanonicalCase_0753
            {
                public unsafe partial class Name3 : global::Microsoft.CodeAnalysis.IIncrementalGenerator
                {
            // BEGIN_CITED
                private static bool Name2(INamedTypeSymbol value1, ClassDeclarationSyntax value2)
                {
                    if (value1.IsGenericType
                        || value1.ContainingType is not null
                        || value1.IsAbstract
                        || value1.IsStatic
                        || !value2.Modifiers.Any(static value3 => value3.IsKind(SyntaxKind.PartialKeyword)))
                    {
                        return false;
                    }

                    if (value1.BaseType is { SpecialType: not SpecialType.System_Object })
                    {
                        return false;
                    }

                    foreach (INamedTypeSymbol value4 in value1.Interfaces)
                    {
                        if (!value4.ToDisplayString().StartsWith(Name1, StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                        {
                            return false;
                        }
                    }

                    foreach (ISymbol value5 in value1.GetMembers())
                    {
                        if (!value5.IsImplicitlyDeclared && (value5.IsVirtual || value5.IsAbstract || value5.IsOverride))
                        {
                            return false;
                        }
                    }

                    return true;
                }
            // END_CITED
                    private const string Name1 = "…";
                    public void Initialize(global::Microsoft.CodeAnalysis.IncrementalGeneratorInitializationContext value6) { }
                }
            }

            """";

        private const string Source0754 =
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
            namespace CanonicalCase_0754
            {
                public unsafe partial class Name3 : global::Microsoft.CodeAnalysis.IIncrementalGenerator
                {
            // BEGIN_CITED
                private static bool Name2(INamedTypeSymbol value1, ClassDeclarationSyntax value2)
                {
                    if (value1.IsGenericType
                        || value1.ContainingType is not null
                        || value1.IsAbstract
                        || value1.IsStatic
                        || !value2.Modifiers.Any(static value3 => value3.IsKind(SyntaxKind.PartialKeyword)))
                    {
                        return false;
                    }

                    if (value1.BaseType is { SpecialType: not SpecialType.System_Object })
                    {
                        return false;
                    }

                    foreach (INamedTypeSymbol value4 in value1.Interfaces)
                    {
                        if (!value4.ToDisplayString().StartsWith(Name1, StringComparison.Ordinal))
                        {
                            return false;
                        }
                    }

                    foreach (ISymbol value5 in value1.GetMembers())
                    {
                        if (!value5.IsImplicitlyDeclared && (value5.IsVirtual || value5.IsAbstract || value5.IsOverride))   // <- MUST-NOT-FIRE here
                        {
                            return false;
                        }
                    }

                    return true;
                }
            // END_CITED
                    private const string Name1 = "…";
                    public void Initialize(global::Microsoft.CodeAnalysis.IncrementalGeneratorInitializationContext value6) { }
                }
            }

            """";

        private const string Source0755 =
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
            namespace CanonicalCase_0755
            {
                public unsafe partial class Name3 : global::Microsoft.CodeAnalysis.IIncrementalGenerator
                {
            // BEGIN_CITED
                private static bool Name2(ITypeSymbol value1)
                {
                    if (value1 is not INamedTypeSymbol { TypeKind: TypeKind.Class } value2)
                    {
                        return false;
                    }

                    foreach (AttributeData value3 in value2.GetAttributes())
                    {
                        if (string.Equals(value3.AttributeClass?.ToDisplayString(), Name1, StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                        {
                            return true;
                        }
                    }

                    return false;
                }
            // END_CITED
                    private const string Name1 = "…";
                    public void Initialize(global::Microsoft.CodeAnalysis.IncrementalGeneratorInitializationContext value4) { }
                }
            }

            """";

        private const string Source0756 =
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
            namespace CanonicalCase_0756
            {
                public unsafe partial class Name3 : global::Microsoft.CodeAnalysis.IIncrementalGenerator
                {
            // BEGIN_CITED
                private static bool Name2(IFieldSymbol value1, out int value2)
                {
                    value2 = 0;
                    foreach (AttributeData value3 in value1.GetAttributes())
                    {
                        if (string.Equals(value3.AttributeClass?.ToDisplayString(), Name1, StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                        {
                            if (value3.ConstructorArguments.Length == 1 && value3.ConstructorArguments[0].Value is int value4)
                            {
                                value2 = value4;
                            }

                            return true;
                        }
                    }

                    return false;
                }
            // END_CITED
                    private const string Name1 = "…";
                    public void Initialize(global::Microsoft.CodeAnalysis.IncrementalGeneratorInitializationContext value5) { }
                }
            }

            """";

        private const string Source0757 =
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
            namespace CanonicalCase_0757
            {
                public unsafe partial class Name2 : global::Microsoft.CodeAnalysis.IIncrementalGenerator
                {
            // BEGIN_CITED
                private static string Name14(
                    string value1,
                    string value2,
                    string value3,
                    string value4,
                    ImmutableArray<Name1> value5,
                    bool value6,
                    bool value7,
                    bool value8)
                {
                    string value9 = "…1"
                        + typeof(Name2).Assembly.GetName().Version.ToString(3) + "…2";
                    string value10 = value6 ? "…3" : string.Empty;

                    StringBuilder value11 = new();
                    value11.Append("…4");
                    if (value1.Length != 0)
                    {
                        value11.Append("…5").Append(value1).Append("…6");
                    }

                    
                    value11.Append('\n').Append(value4).Append("…7").Append(value2)
                        .Append("…8").Append(value3).Append("…9")
                        .Append("…10").Append(value3)
                        .Append("…11").Append(value3)
                        .Append("…12")
                        .Append("…13")
                        .Append("…14").Append(value3).Append("…15").Append(value2).Append("…16")
                        .Append("…17").Append(value3)
                        .Append("…18").Append(value3)
                        .Append("…19")
                        .Append("…20").Append(value3).Append("…21").Append(value2).Append("…22");

                    
                    ImmutableArray<int> value15 = value5
                        .Where(static value12 => value12.Name3 == Name4.Name5)
                        .Select(static value13 => value13.Name6)
                        .Distinct()
                        .OrderBy(static value14 => value14)
                        .ToImmutableArray();
                    foreach (int value16 in value15)
                    {
                        string value17 = value16.ToString(CultureInfo.InvariantCulture);
                        string value18 = value16 <= byte.MaxValue ? "…23" : value16 <= ushort.MaxValue ? "…24" : "…25";
                        string value19 = value2 + "…26" + value17;
                        string value20 = value2 + "…27" + value17;
                        value11.Append('\n').Append(value9).Append('\n')
                            .Append("…28").Append(value17).Append("…29")
                            .Append(value4).Append("…30").Append(value19).Append("…31")
                            .Append("…32").Append(value17).Append("…33").Append(value2).Append("…34")
                            .Append(value9).Append('\n')
                            .Append(value4).Append("…35").Append(value20).Append("…36")
                            .Append("…37").Append(value18).Append("…38").Append(value19).Append("…39")
                            .Append("…40")
                            .Append("…41").Append(value17).Append("…42")
                            .Append("…43")
                            .Append("…44")
                            .Append("…45")
                            .Append("…46").Append(value19).Append("…47")
                            .Append("…48")
                            .Append("…49")
                            .Append("…50").Append(value17).Append("…51")
                            .Append("…52")
                            .Append("…53")
                            .Append("…54").Append(value18).Append("…55")
                            .Append("…56")
                            .Append("…57")
                            .Append("…58")
                            .Append("…59").Append(value18).Append("…60")
                            .Append("…61");
                    }

                    
                    value11.Append('\n').Append("…62").Append(value2).Append("…63")
                        .Append(value9).Append('\n')
                        .Append(value4).Append(' ').Append(value10).Append("…64").Append(value2).Append("…65");
                    foreach (Name1 value21 in value5)
                    {
                        value11.Append("…66").Append(value2).Append('.').Append(Name7(value21.Name8)).Append("…67")
                            .Append("…68").Append(value21.Name9).Append(' ').Append(Name7(value21.Name8)).Append("…69");
                    }

                    value11.Append("…70");

                    
                    value11.Append("…71").Append(value2).Append("…72")
                        .Append(value9).Append('\n')
                        .Append("…73").Append(value3).Append("…74")
                        .Append(value4).Append("…75").Append(value10).Append("…76").Append(value2).Append("…77")
                        .Append("…78")
                        .Append("…79").Append(value2).Append("…80")
                        .Append("…81")
                        .Append("…82")
                        .Append("…83")
                        .Append("…84").Append(value2).Append("…85").Append(value2).Append("…86")
                        .Append("…87")
                        .Append("…88")
                        .Append("…89").Append(value2).Append("…90")
                        .Append("…91")
                        .Append("…92")
                        .Append("…93")
                        .Append("…94")
                        .Append("…95")
                        .Append("…96")
                        .Append("…97")
                        .Append(value2).Append("…98")
                        .Append("…99");

                    foreach (Name1 value22 in value5)
                    {
                        string value23 = Name7(value22.Name8);
                        if (value22.Name3 == Name4.Name5)   // <- MUST-NOT-FIRE here
                        {
                            value11.Append("…100").Append(value2).Append('.').Append(value23).Append("…101")
                                .Append("…102").Append(value23).Append("…103")
                                .Append("…104")
                                .Append("…105").Append(value23).Append("…106")
                                .Append("…107")
                                .Append("…108").Append(value23).Append("…109")
                                .Append("…110").Append(value22.Name8).Append("…111").Append(value23).Append("…112")
                                .Append("…113").Append(value22.Name8).Append("…114").Append(value23).Append("…115");
                            continue;
                        }

                        value11.Append("…116").Append(value2).Append('.').Append(value23).Append("…117")
                            .Append("…118").Append(value22.Name9).Append(' ').Append(value23).Append("…119")
                            .Append("…120")
                            .Append("…121").Append(value23).Append("…122")
                            .Append("…123")
                            .Append("…124").Append(value23).Append("…125");

                        if (value22.Name3 == Name4.Name10)
                        {
                            Name11(value11, value22.Name8, value23);
                        }
                    }

                    if (value8)
                    {
                        Name12(value11, value2, value3, value5, value7);
                    }

                    value11.Append("…126");

                    
                    Name13(value11, value9, value4, value2, value3, value5, value7, value8);
                    return value11.ToString();
                }
            // END_CITED
                    public void Initialize(global::Microsoft.CodeAnalysis.IncrementalGeneratorInitializationContext value24) { }
                    private static void Name11(global::System.Text.StringBuilder value25, string value26, string value27) { }
                    private static void Name12(global::System.Text.StringBuilder value28, string value29, string value30, global::System.Collections.Immutable.ImmutableArray<Name2.Name1> value31, bool value32) { }
                    private static void Name13(global::System.Text.StringBuilder value33, string value34, string value35, string value36, string value37, global::System.Collections.Immutable.ImmutableArray<Name2.Name1> value38, bool value39, bool value40) { }
                    private static string Name7(string value41) { return default!; }
                    private unsafe readonly partial struct Name1
                    {
                        internal string Name8 { get; }
                        internal Name2.Name4 Name3 { get; }
                        internal string Name9 { get; }
                        internal int Name6 { get; }
                    }
                    private enum Name4
                    {
                        Name15 = 0,
                        Name5 = 1,
                        Name10 = 2,
                        Name16 = 3,
                        Name17 = 4,
                        Name18 = 5,
                        Name19 = 6,
                        Name20 = 7,
                    }
                }
            }

            """";

        private const string Source0758 =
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
            namespace CanonicalCase_0758
            {
                public unsafe partial class Name16 : global::Microsoft.CodeAnalysis.IIncrementalGenerator
                {
            // BEGIN_CITED
                private static void Name15(StringBuilder value1, ImmutableArray<Name1> value2, string? value3)
                {
                    foreach (Name1 value4 in value2)
                    {
                        string value5 = Name2(value4.Name3);
                        switch (value4.Name4)   // <- MUST-FIRE here
                        {
                            case Name5.Name6:
                            case Name5.Name7:
                            case Name5.Name8:
                                value1.Append("…1").Append(value5).Append("…2").Append(value5).Append("…3");
                                break;
                            case Name5.Name9:
                                value1.Append("…4").Append(value5).Append("…5").Append(value5).Append("…6");
                                break;
                            case Name5.Name10:
                                value1.Append("…7").Append(value5).Append("…8").Append(value5).Append("…9").Append(value3).Append("…10");
                                break;
                            case Name5.Name11:
                                value1.Append("…11").Append(value5).Append("…12")
                                    .Append("…13").Append(value5).Append("…14").Append(value3).Append("…15")
                                    .Append("…16").Append(value4.Name12).Append("…17")
                                    .Append("…18")
                                    .Append("…19").Append(value5).Append("…20")
                                    .Append("…21").Append(value5).Append("…22").Append(value4.Name12).Append("…23");
                                break;
                            case Name5.Name13:
                                value1.Append("…24").Append(value5).Append("…25");
                                break;
                            case Name5.Name14:
                                value1.Append("…26").Append(value5).Append("…27").Append(value4.Name12).Append("…28");
                                break;
                        }
                    }
                }
            // END_CITED
                    public void Initialize(global::Microsoft.CodeAnalysis.IncrementalGeneratorInitializationContext value6) { }
                    private static string Name2(string value7) { return default!; }
                    private unsafe readonly partial struct Name1
                    {
                        internal string Name3 { get; }
                        internal Name16.Name5 Name4 { get; }
                        internal string Name12 { get; }
                    }
                    private enum Name5
                    {
                        Name6 = 0,
                        Name9 = 1,
                        Name10 = 2,
                        Name7 = 3,
                        Name13 = 4,
                        Name11 = 5,
                        Name14 = 6,
                        Name8 = 7,
                    }
                }
            }

            """";

        private const string Source0759 =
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
            namespace CanonicalCase_0759
            {
                public unsafe partial class Name16 : global::Microsoft.CodeAnalysis.IIncrementalGenerator
                {
            // BEGIN_CITED
                private static void Name15(StringBuilder value1, ImmutableArray<Name1> value2, string? value3)
                {
                    foreach (Name1 value4 in value2)
                    {
                        string value5 = Name2(value4.Name3);
                        switch (value4.Name4)   // <- MUST-FIRE here
                        {
                            case Name5.Name6:
                            case Name5.Name7:
                            case Name5.Name8:
                                value1.Append("…1").Append(value5).Append("…2").Append(value5).Append("…3");
                                break;
                            case Name5.Name9:
                                value1.Append("…4").Append(value5).Append("…5").Append(value5).Append("…6").Append(value5).Append("…7");
                                break;
                            case Name5.Name10:
                                value1.Append("…8").Append(value5).Append("…9").Append(value5)
                                    .Append("…10").Append(value3).Append("…11").Append(value5).Append("…12");
                                break;
                            case Name5.Name11:
                                value1.Append("…13").Append(value5).Append("…14").Append(value4.Name3).Append("…15")
                                    .Append("…16").Append(value4.Name12).Append("…17").Append(value3).Append("…18").Append(value4.Name3).Append("…19")
                                    .Append("…20").Append(value4.Name3).Append("…21").Append(value3).Append("…22").Append(value4.Name3).Append("…23")
                                    .Append("…24").Append(value5).Append("…25");
                                break;
                            case Name5.Name13:
                            case Name5.Name14:
                                break;
                        }
                    }
                }
            // END_CITED
                    public void Initialize(global::Microsoft.CodeAnalysis.IncrementalGeneratorInitializationContext value6) { }
                    private static string Name2(string value7) { return default!; }
                    private unsafe readonly partial struct Name1
                    {
                        internal string Name3 { get; }
                        internal Name16.Name5 Name4 { get; }
                        internal string Name12 { get; }
                    }
                    private enum Name5
                    {
                        Name6 = 0,
                        Name9 = 1,
                        Name10 = 2,
                        Name7 = 3,
                        Name13 = 4,
                        Name11 = 5,
                        Name14 = 6,
                        Name8 = 7,
                    }
                }
            }

            """";

        private const string Source0760 =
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
            namespace CanonicalCase_0760
            {
                internal static unsafe partial class Name2
                {
                    private unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                    {
            // BEGIN_CITED
                    private bool Name1(IOperation value1)
                    {
                        if (value1.Type is { } value2 && SymbolEqualityComparer.Default.Equals(value2.ContainingAssembly, value3)) return true;
                        foreach (IOperation value4 in value1.ChildOperations)
                        {
                            if (Name1(value4)) return true;   // <- MUST-NOT-FIRE here
                        }
                        return false;
                    }
            // END_CITED
                        private readonly global::Microsoft.CodeAnalysis.IAssemblySymbol value3;
                        public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                        public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value5) { }
                    }
                }
            }

            """";

        private const string Source0761 =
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
            namespace CanonicalCase_0761
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static string? Name1(
                    string[] value1,
                    string value2)
                {
                    for (int value3 = 0; value3 < value1.Length - 1; value3++)
                    {
                        if (string.Equals(value1[value3], value2, StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                        {
                            return value1[value3 + 1];
                        }
                    }

                    return null;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0762 =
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
            namespace CanonicalCase_0762
            {
                internal static unsafe partial class Name35
                {
            // BEGIN_CITED
                private static bool Name21(string value1, int value2, int value3, bool value4, int value5)
                {
                    int value6 = Name1(value3, value4);
                    int value7 = Math.Max(64, value6 / 4);

                    double value8 = 0;
                    double value9 = 0;
                    for (int value10 = 0; value10 < 8; value10++)
                    {
                        int value11 = value10 & 3;
                        int value12 = value3 >= 65536 ? Math.Min(value7, 64) : value7;
                        _ = Name2(value1, Name3.Name4, value11, value3, value4, value12, value2);
                        if (value3 >= 65536)
                        {
                            Name5();
                        }

                        Name6 value13 = Name2(value1, Name3.Name7, value11, value3, value4, value7, value2);
                        _ = Name2(value1, Name3.Name8, value11, value3, value4, value7, value2);
                        value8 = value9;
                        value9 = value13.Name9;
                    }

                    Name5();

                    string value14 = Name10();
                    Name6[] value15 = new Name6[value5];
                    Name6[] value16 = new Name6[value5];
                    Name6[] value17 = new Name6[value5];

                    for (int value18 = 0; value18 < value5; value18++)
                    {
                        int value19 = value18 & 3;
                        Name3[] value20 = Name11[value18 % Name11.Length];
                        foreach (Name3 value21 in value20)
                        {
                            if (value3 >= 65536 && value21 != Name3.Name4)
                            {
                                _ = Name12(value1, value21, value19, value3, value4, Math.Min(value6, 8), value2);
                            }

                            int value22 = value21 == Name3.Name4 ? Name13(value3, value6) : value6;
                            Name6 value23 = Name2(value1, value21, value19, value3, value4, value22, value2);
                            switch (value21)   // <- MUST-FIRE here
                            {
                                case Name3.Name7: value15[value18] = value23; break;
                                case Name3.Name8: value16[value18] = value23; break;
                                case Name3.Name4: value17[value18] = value23; break;
                            }

                            if (value21 == Name3.Name4 && value3 >= 65536)
                            {
                                Name5();
                            }
                        }
                    }

                    string value24 = Name10();

                    double[] value26 = [.. value15.Select(static value25 => value25.Name9)];
                    double[] value28 = [.. value16.Select(static value27 => value27.Name9)];
                    double[] value30 = [.. value17.Select(static value29 => value29.Name9)];
                    double[] value32 = [.. value15.Select(static value31 => value31.Name14)];
                    double[] value34 = [.. value16.Select(static value33 => value33.Name14)];
                    double[] value36 = [.. value17.Select(static value35 => value35.Name14)];

                    bool value37 = Name15(value28) <= Name15(value30);
                    bool value38 = Name15(value34) <= Name15(value36);
                    string value39 = value37 ? "…1" : "…2";
                    string value40 = value38 ? "…3" : "…4";

                    double[] value41 = new double[value5];
                    double[] value42 = new double[value5];
                    for (int value43 = 0; value43 < value5; value43++)
                    {
                        double value44 = Math.Min(value16[value43].Name9, value17[value43].Name9);
                        double value45 = Math.Min(value16[value43].Name14, value17[value43].Name14);
                        value41[value43] = value15[value43].Name9 / Math.Max(1.0, value44);
                        value42[value43] = value15[value43].Name14 / Math.Max(1.0, value45);
                    }

                    double value46 = Name15(value41);
                    double value47 = Name15(value42);
                    bool value48 = value46 <= 1.000 && value47 <= 1.000;

                    double value49 = Name15(value26);
                    double value50 = value26.Min();
                    double value51 = Name16(value26);
                    double value52 = Name15(value28);
                    double value53 = Name15(value30);

                    double value54 = Name15(value32);
                    double value55 = value32.Min();
                    double value56 = Name16(value32);
                    double value57 = Name15(value34);
                    double value58 = Name15(value36);

                    double value60 = Name15([.. value15.Select(static value59 => value59.Name17)]);
                    double value62 = Name15([.. value15.Select(static value61 => value61.Name18)]);
                    long value63 = value15[^1].Name19;
                    long value65 = value15.Max(static value64 => value64.Name20);
                    
                    
                    long value66 = GC.GetTotalMemory(forceFullCollection: false);
                    Name5();
                    value66 = GC.GetTotalMemory(forceFullCollection: false);

                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                        $"…5{value1}…6{value2}…7{value3}…8{(value4 ? 1 : 0)}…9{value48}"
                        + $"…10{value46:F4}…11{value47:F4}"
                        + $"…12{value49:F1}…13{value50:F1}…14{value51:F1}…15{value52:F1}…16{value53:F1}…17{value39}…18"
                        + $"…19{value54:F1}…20{value55:F1}…21{value56:F1}…22{value57:F1}…23{value58:F1}…24{value40}…25"
                        + $"…26{value8:F1}…27{value9:F1}…28{value60:F2}…29{value62:F4}…30{value63}…31{value66}…32{value65}…33{value14}…34{value24}…35"));

                    return value48;
                }
            // END_CITED
                    private static long Name31;
                    private static int Name24;
                    private static void Name5() { }
                    private static readonly Name35.Name3[][] Name11 = default!;
                    private static int Name1(int value75, bool value76) { return default!; }
                    private static int Name13(int value77, int value78) { return default!; }
                    private static Name35.Name6 Name2(string value79, Name35.Name3 value80, int value81, int value82, bool value83, int value84, int value85) { return default!; }
                        private static long Name12(string value67, Name3 value68, int value69, int value70, bool value71, int value72, int value73)
                {
                    if (!string.Equals(value67, "…1", StringComparison.Ordinal))
                    {
                        throw new ArgumentException(value67, nameof(value67));
                    }

                    int value74 = value69 switch
                    {
                        0 => Name22.Name23(Name24),
                        1 => Name25.Name26(Name24),
                        2 => Name27.Name28(Name24),
                        _ => Name29.Name30(Name24),
                    };
                    Interlocked.Add(ref Name31, value74);

                    if (value73 == 1)
                    {
                        Name32(value68, value69, value70, value71, value72);
                    }
                    else
                    {
                        Name33(value73).Name34(value68, value69, value70, value71, value72);
                    }

                    return (long)value72 * value73;
                }
                    private static void Name32(Name35.Name3 value86, int value87, int value88, bool value89, int value90) { }
                    private static Name35.Name36 Name33(int value91) { return default!; }
                    private static double Name15(global::System.ReadOnlySpan<double> value92) { return default!; }
                    private static double Name16(global::System.ReadOnlySpan<double> value93) { return default!; }
                    private static string Name10() { return default!; }
                    private unsafe readonly partial struct Name22
                    {
                        public static int Name23(int value94) { return default!; }
                    }
                    private unsafe readonly partial struct Name25
                    {
                        public static int Name26(int value95) { return default!; }
                    }
                    private unsafe readonly partial struct Name27
                    {
                        public static int Name28(int value96) { return default!; }
                    }
                    private unsafe readonly partial struct Name29
                    {
                        public static int Name30(int value97) { return default!; }
                    }
                    private enum Name3
                    {
                        Name7 = 0,
                        Name8 = 1,
                        Name4 = 2,
                    }
                    private unsafe partial class Name36 : global::System.IDisposable
                    {
                        public void Name34(Name35.Name3 value98, int value99, int value100, bool value101, int value102) { }
                        public void Dispose() { }
                    }
                    private unsafe readonly partial record struct Name6
                    {
                        public double Name9 { get; init; }
                        public double Name14 { get; init; }
                        public double Name17 { get; init; }
                        public double Name18 { get; init; }
                        public long Name19 { get; init; }
                        public long Name20 { get; init; }
                    }
                }
            }

            """";

        private const string Source0763 =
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
            namespace CanonicalCase_0763
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static string? Name1(string[] value1, string value2)
                {
                    for (int value3 = 0; value3 < value1.Length - 1; value3++)
                    {
                        if (string.Equals(value1[value3], value2, StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                        {
                            return value1[value3 + 1];
                        }
                    }
                    return null;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0764 =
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
            namespace CanonicalCase_0764
            {
                public unsafe readonly partial record struct Name11
                {
                }
                public unsafe readonly partial record struct Name14
                {
                    public Name14(string value61, string value62, string value63, string value64, long value65, double value66, int value67, int value68, int value69, int value70, int value71, int value72, int value73, int value74, double value75, double value76, double value77) { }
                }
                public unsafe readonly partial record struct Name25
                {
                    public bool Name61 { get; init; }
                    public bool Name62 { get; init; }
                }
                public unsafe readonly partial record struct Name26
                {
                    public Name26(string value78, string value79, int value80, Name37 value81, Name29 value82, global::System.Collections.Generic.IReadOnlyList<Name44> value83, global::System.Collections.Generic.IReadOnlyList<Name44> value84, Name44 value85, global::System.Collections.Generic.IReadOnlyList<bool> value86, bool value87, Name25 value88) { }
                }
                public unsafe readonly partial record struct Name27
                {
                    public Name72? Name65 { get; init; }
                }
                internal unsafe partial class Name28 : global::System.IDisposable
                {
                    internal Name28() { }
                    internal global::System.Threading.Tasks.Task<Name29> Name32(global::System.Threading.CancellationToken value89 = default) { return default!; }
                    public void Dispose() { }
                }
                public unsafe readonly partial record struct Name29
                {
                }
                public static unsafe partial class Name30
                {
                    public const int Name31 = 3;
                    public static double Name33(global::System.Collections.Generic.IReadOnlyList<Name29> value90) { return default!; }
                }
                public unsafe readonly partial record struct Name37
                {
                    public bool Name39 { get; init; }
                    public string Name40 { get; init; }
                }
                public unsafe readonly partial record struct Name42
                {
                    public Name42(string value91, Name37 value92) { }
                }
                public unsafe readonly partial record struct Name44
                {
                    public string Name67 { get; init; }
                    public Name27? Name58 { get; init; }
                }
                public unsafe readonly partial record struct Name48
                {
                    private readonly Name50? value29;
                    public Name48(int value93, long value94, long value95, double value96, int value97, int value98, int value99, bool value100 = false, Name70 value101 = (Name70)1, Name71[]? value102 = default, long value103 = 0L, Name50? value29 = default) { }
                    public bool Name52 { get; init; }
                }
                public unsafe readonly partial record struct Name50
                {
                    private readonly bool value30;
                    public Name50(bool value30, int value104 = -1, int value105 = 0, long value106 = 0L) { }
                }
                public enum Name53
                {
                    Name73 = 0,
                    Name54 = 1,
                    Name56 = 2,
                    Name74 = 3,
                    Name75 = 4,
                    Name76 = 5,
                }
                internal static partial class Name68
                {
            // BEGIN_CITED
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…4", "…5", Justification = "…6")]
                internal static async Task<int> Name63(
                    string[] value1)
                {
                    Name1 value2 = Name1.Name2(value1);
                    if (value2.Name3.Count != 1
                        || value2.Name3[0] != Name4)
                    {
                        throw new ArgumentException(
                            "…7",
                            nameof(value1));
                    }

                    if (!string.Equals(
                            value2.Name5,
                            value2.Name6,
                            StringComparison.Ordinal))
                    {
                        throw new ArgumentException(
                            "…8",
                            nameof(value1));
                    }

                    DateTime value3 = DateTime.UtcNow;
                    string value4 = (await Name7(
                        "…9",
                        ["…10", value2.Name8, "…11", "…12"],
                        TimeSpan.FromSeconds(10)).ConfigureAwait(false)).Name9.Trim();
                    string value5 =
                        await Name10(
                            value2.Name8).ConfigureAwait(false);
                    List<Name11> value6 =
                        Name12(
                            value2.Name8,
                            value4);
                    string value7 = (await Name7(
                        "…13",
                        [
                            "…14",
                            "…15",
                            "…16",
                            "…17",
                            value2.Name13
                        ],
                        TimeSpan.FromSeconds(20)).ConfigureAwait(false)).Name9.Trim();
                    Name14 value8 =
                        new(
                            value2.Name8,
                            value2.Name13,
                            value2.Name15,
                            value2.Name6,
                            value2.Name16,
                            value2.Name17,
                            value2.Name18,
                            value2.Name19,
                            value2.Name20,
                            value2.Name21,
                            Name4,
                            Name22.Name23,
                            Name24,
                            120,
                            10,
                            1,
                            5);
                    List<string> value9 = [];
                    List<Name25> value10 = [];
                    List<Name26> value11 = [];
                    List<Name27> value12 = [];
                    string? value13 = null;
                    using Name28 value14 = new();
                    List<Name29> value15 = [];
                    for (int value16 = 0;
                        value16 < Name30
                            .Name31;
                        value16++)
                    {
                        value15.Add(
                            await value14.Name32().ConfigureAwait(false));
                    }

                    double value17 =
                        Name30
                            .Name33(
                                value15);
                    (string Name34, string Name35, int Name36)[] value18 =
                    [
                        ("…18", "…19", 12),
                        ("…20", "…21", 10),
                        ("…22", "…23", 8),
                        ("…24", "…25", 6)
                    ];
                    foreach ((string value19, string value20, int value21)
                        in value18)
                    {
                        Name37 value22 =
                            await Name38(
                                value14,
                                value17,
                                value8).ConfigureAwait(false);
                        if (!value22.Name39)
                        {
                            value13 =
                                $"…26{value19}…27"
                                + value22.Name40;
                            await Name41(
                                value2.Name15,
                                value4,
                                value5,
                                value7,
                                value6,
                                value8,
                                value9,
                                value17,
                                value15,
                                value11,
                                value10,
                                new Name42(
                                    value19,
                                    value22),
                                value13,
                                value3).ConfigureAwait(false);
                            return Name43;
                        }

                        List<Name44> value23 = [];
                        List<Name44> value24 = [];
                        Name44 value25 = default;
                        List<bool> value26 = [];
                        Name22? value27 = null;
                        Name25 value28 = default;
                        try
                        {
                            value27 = await Name22.Name45(
                                value2,
                                value20,
                                value2.Name6,
                                value7,
                                value9,
                                value10,
            string.Equals(value20, "…28", StringComparison.Ordinal) ? value21
                                    : null).ConfigureAwait(false);
                            if (value27.Name46.Name47 != 12)
                            {
                                throw new InvalidOperationException(
                                    "…29");
                            }

                            Name48 value31 = new(
                                Name4,
                                value2.Name16,
                                checked(
                                    value2.Name16
                                    * Name4
                                    / 100),
                                value2.Name17,
                                value2.Name19,
                                value2.Name18,
                                value2.Name49,
                                value29:
                                    new Name50(
                                        value30: true));
                            for (int value32 = 0;
                                value32 < Name22.Name23;
                                value32++)
                            {
                                Name44 value34 =
                                    await value27.Name51(
                                        value31 with
                                        {
                                            Name52 = true
                                        },
                                        value2,
                                        Name53.Name54,
                                        value33: false).ConfigureAwait(false);
                                Name55(
                                    value34,
                                    value21,
                                    value32 + 1);
                                value23.Add(value34);
                            }

                            for (int value35 = 0;
                                value35 < Name24;
                                value35++)
                            {
                                Name44 value36 =
                                    await value27.Name51(
                                        value31,
                                        value2,
                                        Name53.Name56,
                                        value33: false).ConfigureAwait(false);
                                Name55(
                                    value36,
                                    value21,
                                    Name22.Name23
                                        + value35
                                        + 1);
                                value24.Add(value36);
                            }

                            value25 = await value27.Name51(
                                value31,
                                value2,
                                Name53.Name56,
                                value33: true).ConfigureAwait(false);
                            Name55(
                                value25,
                                value21,
                                Name57);
                            Name44[] value37 =
                                value23
                                    .Concat(value24)
                                    .Append(value25)
                                    .ToArray();
                            if (string.Equals(value20, "…30", StringComparison.Ordinal))
                            {
                                value12.AddRange(
                                    value37.Select(
                                        static value38 =>
                                            value38.Name58!.Value));
                                value26.AddRange(
                                    Enumerable.Repeat(
                                        true,
                                        value37.Length));
                            }
                            else
                            {
                                if (value12.Count != value37.Length)
                                {
                                    throw new InvalidDataException(
                                        "…31");
                                }

                                for (int value39 = 0;
                                    value39 < value37.Length;
                                    value39++)
                                {
                                    bool value40 = Name59(
                                        value12[value39],
                                        value37[value39].Name58);
                                    value26.Add(value40);
                                    if (!value40)
                                    {
                                        throw new InvalidDataException(
                                            $"…32{value19}…33{value39 + 1}…34");
                                    }
                                }
                            }
                        }
                        catch (Exception value41)
                        {
                            value13 =
                                $"{value19}…35{value41.GetType().FullName}…36"
                                + value41.Message;
                        }
                        finally
                        {
                            if (value27 is not null)
                            {
                                await value27.DisposeAsync().ConfigureAwait(false);
                                value28 = value10[^1];
                            }
                        }

                        Name29 value42 =
                            await value14.Name32().ConfigureAwait(false);
                        bool value44 =
                            value13 is null
                            && value23.Count == Name22.Name23
                            && value24.Count
                                == Name24
                            && Name60(value25, value21)
                            && value26.Count
                                == Name22.Name23
                                    + Name24
                                    + 1
                            && value26.All(
                                static value43 => value43)
                            && value28.Name61
                            && value28.Name62;
                        value11.Add(new Name26(
                            value19,
                            value20,
                            value21,
                            value22,
                            value42,
                            value23,
                            value24,
                            value25,
                            value26,
                            value44,
                            value28));
                        await Name41(
                            value2.Name15,
                            value4,
                            value5,
                            value7,
                            value6,
                            value8,
                            value9,
                            value17,
                            value15,
                            value11,
                            value10,
                            null,
                            value13,
                            value3).ConfigureAwait(false);
                        if (value13 is not null || !value44)   // <- MUST-NOT-FIRE here
                        {
                            return Name43;
                        }
                    }

                    return 0;
                }
            // END_CITED
                    private const int Name4 = 1000;
                    private const int Name24 = 6;
                    private const int Name57 = 11;
                    private const int Name43 = 6;
                    private static global::System.Threading.Tasks.Task<Name37> Name38(Name28 value107, double value108, Name14 value109) { return default!; }
                        private static void Name55(
                    Name44 value58,
                    int value59,
                    long value60)
                {
                    if (!Name60(
                            value58,
                            value59)
                        || value58.Name58?.Name65
                                ?.Name66
                            != value60)
                    {
                        throw new InvalidDataException(
                            $"{value58.Name67}…1"
                            + $"{value60}…2");
                    }
                }
                    private static bool Name60(Name44 value110, int value111) { return default!; }
                    private static bool Name59(Name27 value112, Name27? value113) { return default!; }
                    private static global::System.Threading.Tasks.Task Name41(string value114, string value115, string value116, string value117, global::System.Collections.Generic.IReadOnlyList<Name11> value118, Name14 value119, global::System.Collections.Generic.IReadOnlyList<string> value120, double value121, global::System.Collections.Generic.IReadOnlyList<Name29> value122, global::System.Collections.Generic.List<Name26> value123, global::System.Collections.Generic.List<Name25> value124, Name42? value125, string? value126, global::System.DateTime value127) { return default!; }
                    private static global::System.Threading.Tasks.Task<string> Name10(string value128) { return default!; }
                    private static global::System.Collections.Generic.List<Name11> Name12(string value129, string value130) { return default!; }
                        private static async Task<Name64> Name7(
                    string value45,
                    IReadOnlyList<string> value46,
                    TimeSpan value47,
                    bool value48 = true)
                {
                    ProcessStartInfo value49 = new(value45)
                    {
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    };
                    foreach (string value50 in value46)
                    {
                        value49.ArgumentList.Add(value50);
                    }

                    using Process value51 = Process.Start(value49)
                        ?? throw new InvalidOperationException($"…1{value45}…2");
                    Task<string> value52 = value51.StandardOutput.ReadToEndAsync();
                    Task<string> value53 = value51.StandardError.ReadToEndAsync();
                    using CancellationTokenSource value54 = new(value47);
                    try
                    {
                        await value51.WaitForExitAsync(value54.Token).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException value55)
                    {
                        value51.Kill(entireProcessTree: true);
                        throw new TimeoutException(
                            $"{value45}…3{string.Join(' ', value46)}…4{value47}…5",
                            value55);
                    }

                    string value56 = await value52.ConfigureAwait(false);
                    string value57 = await value53.ConfigureAwait(false);
                    if (value48 && value51.ExitCode != 0)
                    {
                        throw new InvalidOperationException(
                            $"{value45}…6{value51.ExitCode}…7{value57}");
                    }

                    return new Name64(value51.ExitCode, value56, value57);
                }
                    private unsafe partial record Name1
                    {
                        public string Name8 { get; init; }
                        public string Name13 { get; init; }
                        public string Name15 { get; init; }
                        public string Name5 { get; init; }
                        public string Name6 { get; init; }
                        public long Name16 { get; init; }
                        public double Name17 { get; init; }
                        public int Name18 { get; init; }
                        public int Name49 { get; init; }
                        public int Name19 { get; init; }
                        public int Name20 { get; init; }
                        public int Name21 { get; init; }
                        public global::System.Collections.Generic.IReadOnlyList<int> Name3 { get; init; }
                        internal static Name68.Name1 Name2(string[] value131) { return default!; }
                    }
                    private unsafe partial class Name22 : global::System.IAsyncDisposable
                    {
                        internal const int Name23 = 4;
                        internal Name69 Name46 { get; set; }
                        internal static global::System.Threading.Tasks.Task<Name68.Name22> Name45(Name68.Name1 value132, string value133, string value134, string value135, global::System.Collections.Generic.List<string> value136, global::System.Collections.Generic.List<Name25> value137, int? value138 = default) { return default!; }
                        internal global::System.Threading.Tasks.Task<Name44> Name51(Name48 value139, Name68.Name1 value140, Name53 value141, bool value33) { return default!; }
                        public global::System.Threading.Tasks.ValueTask DisposeAsync() { return default!; }
                    }
                    private unsafe readonly partial record struct Name64
                    {
                        public Name64(int value142, string value143, string value144) { }
                        public string Name9 { get; init; }
                    }
                }
                public unsafe readonly partial record struct Name69
                {
                    public int Name47 { get; init; }
                }
                public enum Name70
                {
                    Name77 = 0,
                    Name78 = 1,
                }
                public unsafe readonly partial record struct Name71
                {
                }
                public unsafe readonly partial record struct Name72
                {
                    public long Name66 { get; init; }
                }
            }

            """";

        private const string Source0765 =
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
            namespace CanonicalCase_0765
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static double Name1(int value1) => value1 switch
                {
                    <= 0 => double.PositiveInfinity,
                    1 => 12.706,
                    2 => 4.303,
                    3 => 3.182,
                    4 => 2.776,
                    5 => 2.571,
                    6 => 2.447,
                    7 => 2.365,
                    8 => 2.306,
                    9 => 2.262,
                    10 => 2.228,
                    <= 12 => 2.201,
                    <= 15 => 2.131,
                    <= 20 => 2.086,
                    <= 30 => 2.042,
                    <= 60 => 2.000,
                    _ => 1.960   // <- MUST-NOT-FIRE here
                };
            // END_CITED
                }
            }

            """";

        private const string Source0766 =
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
            namespace CanonicalCase_0766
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
                        if (value35 > value1.Name26 && value4)   // <- MUST-FIRE here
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

        private const string Source0767 =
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
            namespace CanonicalCase_0767
            {
                internal unsafe partial class Name20
                {
                    public void Dispose() { }
                    private unsafe partial class Name21<TParam1> : global::System.Buffers.ArrayPool<TParam1>, Name20.Name9, global::System.IDisposable
                    {
            // BEGIN_CITED
                    public override TParam1[] Rent(int value1)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(
                            value1);
                        if (value1 == 0)   // <- MUST-FIRE here
                        {
                            return [];
                        }

                        if (Name1 is not null)
                        {
                            throw new InvalidOperationException(
                                "…1");
                        }

                        TParam1[]? value2 = Name2;
                        if (value2 is not null
                            && value2.Length >= value1
                            && Name3.Name4(
                                this,
                                checked(
                                    (long)value1
                                    * Unsafe.SizeOf<TParam1>())))
                        {
                            Name2 = null;
                            Name1 = value2;
                            Name5 = checked(
                                (long)value2.Length
                                * Unsafe.SizeOf<TParam1>());
                            return value2;
                        }

                        if (value2 is not null)
                        {
                            Name3.Name6(this);
                        }

                        long value3 = checked(
                            (long)value1
                            * Unsafe.SizeOf<TParam1>());
                        Name3.Name7(value3);
                        try
                        {
                            TParam1[] value4 =
                                GC.AllocateUninitializedArray<TParam1>(
                                    value1);
                            Name1 = value4;
                            Name5 = value3;
                            return value4;
                        }
                        catch
                        {
                            Name3.Name8(value3);
                            throw;
                        }
                    }
            // END_CITED
                        private readonly Name20.Name22 Name3 = default!;
                        private TParam1[]? Name1 = default!;
                        private TParam1[]? Name2 = default!;
                        private long Name5;
                        public override void Return(TParam1[] value13, bool value14 = false) { }
                        public global::System.Collections.Generic.LinkedListNode<Name20.Name9>? Name10 { get; set; }
                        public long Name11 { get; }
                        public void Name23() { }
                        public void Dispose() { }
                    }
                    private unsafe partial class Name22 : global::System.IDisposable
                    {
                        private readonly global::System.Collections.Generic.LinkedList<Name20.Name9> Name15 = default!;
                        private long Name13;
                        private long Name14;
                        private long Name16;
                        private long Name17;
                                internal void Name7(long value10)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value10);
                        Name18();
                        long value11 = Name12(value10);
                        Name19(value10);
                        if (value10 + value11
                            > Name13 - Name14)
                        {
                            throw new OutOfMemoryException(
                                "…1");
                        }

                        Name17 = value11;
                        Name14 = checked(Name14 + value10);
                    }
                                internal bool Name4(
                        Name9 value5,
                        long value6)
                    {
                        LinkedListNode<Name9> value7 =
                            value5.Name10
                            ?? throw new InvalidOperationException(
                                "…1");
                        long value8 = value5.Name11;
                        long value9 = Name12(
                            value6);
                        if (value8 + value9
                            > Name13 - Name14)
                        {
                            return false;
                        }

                        Name15.Remove(value7);
                        value5.Name10 = null;
                        Name16 = checked(
                            Name16 - value8);
                        Name14 = checked(
                            Name14 + value8);
                        Name17 = value9;
                        return true;
                    }
                        internal void Name8(long value15) { }
                        internal void Name6(Name20.Name9 value16) { }
                        private void Name19(long value17) { }
                                private void Name18()
                    {
                        if (Name13 < 0)
                        {
                            throw new InvalidOperationException(
                                "…1");
                        }
                    }
                                private long Name12(long value12)
                    {
                        if (value12 > Name17)
                        {
                            throw new InvalidOperationException(
                                "…1");
                        }

                        return Name17 - value12;
                    }
                        public void Dispose() { }
                    }
                    private unsafe partial interface Name9
                    {
                        global::System.Collections.Generic.LinkedListNode<Name20.Name9>? Name10 { get; set; }
                        long Name11 { get; }
                    }
                }
            }

            """";

        private const string Source0768 =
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
            namespace CanonicalCase_0768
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
                        if (value1.Length == 0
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
                        if (!Name3.Name6(this, value3))   // <- MUST-NOT-FIRE here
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

        private const string Source0769 =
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
            namespace CanonicalCase_0769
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
                            if (value4.Length == 0) value4 = "…2";   // <- MUST-NOT-FIRE here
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
                    private static bool Name1(string value21) { return default!; }
                    private static string? Name2(string value22) { return default!; }
                }
            }

            """";

        private const string Source0770 =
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
            namespace CanonicalCase_0770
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
                        if (value17.Length == 0) value17 = "…6";   // <- MUST-NOT-FIRE here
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
                    private static bool Name1(string value21) { return default!; }
                    private static string? Name2(string value22) { return default!; }
                }
            }

            """";

        private const string Source0771 =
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
            namespace CanonicalCase_0771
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
                        else if (value4.StartsWith(value17 + "…8", StringComparison.Ordinal)) value19 = value4[(value17.Length + 1)..];
                        else continue;
                        string value20 = value18.TrimEnd('/') + (value19.Length == 0 ? string.Empty : "…9" + value19);
                        if (value20.Length == 0) value20 = "…10";   // <- MUST-NOT-FIRE here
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

        private const string Source0772 =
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
            namespace CanonicalCase_0772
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
                        else if (value17.Length == value10 && !string.Equals(value9, value20, StringComparison.Ordinal)) value11 = true;   // <- MUST-NOT-FIRE here
                    }

                    return value11 ? null : value9;
                }
            // END_CITED
                    private static bool Name1(string value21) { return default!; }
                    private static string? Name2(string value22) { return default!; }
                }
            }

            """";

        private const string Source0773 =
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
            namespace CanonicalCase_0773
            {
                public static unsafe partial class Name5
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private static int Name4(int value1, int value2) =>
                    value1 switch
                    {
                        0 => Name1,
                        1 => 256,
                        2 => 257,
                        3 => (value2 & 31) == 0 ? 259 : 256,
                        4 => Name2[value2 % 11],
                        _ => Name3[value2 % 13]   // <- MUST-NOT-FIRE here
                    };
            // END_CITED
                    public const int Name1 = 0;
                    private static global::System.ReadOnlySpan<ushort> Name2 { get => default!; }
                    private static global::System.ReadOnlySpan<ushort> Name3 { get => default!; }
                }
            }

            """";

        private const string Source0774 =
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
            namespace CanonicalCase_0774
            {
                public unsafe partial struct Name1
                {
                    public ushort Name2;
                }
                public static unsafe partial class Name10
                {
            // BEGIN_CITED
                public static int Name7(int value1, ReadOnlySpan<Name1> value2)
                {
                    int value3 = value2[value1].Name2;
                    if (value3 == Name3)   // <- MUST-NOT-FIRE here
                    {
                        return 0;
                    }

                    bool value4 = Name4[value3];
                    int value5 = 0;
                    for (int value6 = 0; value6 < Name5; value6++)
                    {
                        int value7 = Name6(value1, value6);
                        int value8 = value7 < 0 ? Name3 : value2[value7].Name2;
                        bool value9 = value8 == Name3
                            || (value4
                                ? value8 != value3
                                : Name4[value8]);
                        if (value9)
                        {
                            value5 |= 1 << value6;
                        }
                    }

                    return value5;
                }
            // END_CITED
                    public const int Name8 = 32;
                    public const int Name5 = 6;
                    public const int Name3 = 0;
                    public static readonly bool[] Name4 = default!;
                    public static int Name9(int value18, int value19, int value20) { return default!; }
                        public static int Name6(int value10, int value11)
                {
                    int value12 = value10 % Name8;
                    int value13 = (value10 / Name8) % Name8;
                    int value14 = value10 / (Name8 * Name8);
                    int value15 = value12;
                    int value16 = value13;
                    int value17 = value14;
                    switch (value11)
                    {
                        case 0: value15--; break;
                        case 1: value15++; break;
                        case 2: value16--; break;
                        case 3: value16++; break;
                        case 4: value17--; break;
                        case 5: value17++; break;
                        default: throw new ArgumentOutOfRangeException(nameof(value11));
                    }

                    return (uint)value15 >= Name8 || (uint)value16 >= Name8 || (uint)value17 >= Name8
                        ? -1
                        : Name9(value15, value16, value17);
                }
                }
            }

            """";

        private const string Source0775 =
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
            namespace CanonicalCase_0775
            {
                public static unsafe partial class Name3
                {
            // BEGIN_CITED
                public static int Name2(int value1, int value2, int value3, int value4, int value5)
                {
                    int value6 = value1 % Name1;
                    int value7 = (value1 / Name1) % Name1;
                    int value8 = value1 / (Name1 * Name1);
                    int value9 = value3 & 3;
                    int value10 = value2 switch { 0 => 0, 1 => 1, _ => (value9 & 1) },   // <- MUST-NOT-FIRE here
                        value11 = value2 switch { 2 => 0, 3 => 1, _ => ((value9 >> 1) & 1) },
                        value12 = value2 switch { 4 => 0, 5 => 1, _ => (value9 ^ (value9 >> 1)) & 1 };
                    return value4 switch
                    {
                        0 => value6 + value10,
                        1 => value7 + value11,
                        2 => value8 + value12,
                        3 => value2,
                        4 => value9,
                        5 => value5,
                        _ => throw new ArgumentOutOfRangeException(nameof(value4))
                    };
                }
            // END_CITED
                    public const int Name1 = 32;
                }
            }

            """";

        private const string Source0776 =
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
            namespace CanonicalCase_0776
            {
                public static unsafe partial class Name3
                {
            // BEGIN_CITED
                public static int Name2(int value1, int value2, int value3, int value4, int value5)
                {
                    int value6 = value1 % Name1;
                    int value7 = (value1 / Name1) % Name1;
                    int value8 = value1 / (Name1 * Name1);
                    int value9 = value3 & 3;
                    int value10 = value2 switch { 0 => 0, 1 => 1, _ => (value9 & 1) },
                        value11 = value2 switch { 2 => 0, 3 => 1, _ => ((value9 >> 1) & 1) },   // <- MUST-NOT-FIRE here
                        value12 = value2 switch { 4 => 0, 5 => 1, _ => (value9 ^ (value9 >> 1)) & 1 };
                    return value4 switch
                    {
                        0 => value6 + value10,
                        1 => value7 + value11,
                        2 => value8 + value12,
                        3 => value2,
                        4 => value9,
                        5 => value5,
                        _ => throw new ArgumentOutOfRangeException(nameof(value4))
                    };
                }
            // END_CITED
                    public const int Name1 = 32;
                }
            }

            """";

        private const string Source0777 =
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
            namespace CanonicalCase_0777
            {
                public static unsafe partial class Name3
                {
            // BEGIN_CITED
                public static int Name2(int value1, int value2, int value3, int value4, int value5)
                {
                    int value6 = value1 % Name1;
                    int value7 = (value1 / Name1) % Name1;
                    int value8 = value1 / (Name1 * Name1);
                    int value9 = value3 & 3;
                    int value10 = value2 switch { 0 => 0, 1 => 1, _ => (value9 & 1) },
                        value11 = value2 switch { 2 => 0, 3 => 1, _ => ((value9 >> 1) & 1) },
                        value12 = value2 switch { 4 => 0, 5 => 1, _ => (value9 ^ (value9 >> 1)) & 1 };   // <- MUST-NOT-FIRE here
                    return value4 switch
                    {
                        0 => value6 + value10,
                        1 => value7 + value11,
                        2 => value8 + value12,
                        3 => value2,
                        4 => value9,
                        5 => value5,
                        _ => throw new ArgumentOutOfRangeException(nameof(value4))
                    };
                }
            // END_CITED
                    public const int Name1 = 32;
                }
            }

            """";

        private const string Source0778 =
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
            namespace CanonicalCase_0778
            {
                public static unsafe partial class Name3
                {
            // BEGIN_CITED
                public static int Name2(int value1, int value2) =>
                    value1 + ((value2 % Name1) switch
                    {
                        0 => 0,
                        1 => 1,
                        2 => 2,
                        3 => 2,
                        4 => 3,
                        _ => 0   // <- MUST-FIRE here
                    });
            // END_CITED
                    public const int Name1 = 6;
                }
            }

            """";

        private const string Source0779 =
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
            namespace CanonicalCase_0779
            {
                internal unsafe partial class Name11
                {
            // BEGIN_CITED
                private nuint Name10(
                    ref Name1 value1,
                    nuint value2)
                {
                    if (value2 == 0 || value1.Name2 == null)   // <- MUST-NOT-FIRE here
                    {
                        return 0;
                    }

                    Name3* value3 = value1.Name2->Name4;
                    if (value3 == null)
                    {
                        return 0;
                    }

                    value1.Name2->Name4 = null;
                    value1.Name5 = value1.Name2;
                    nuint value4 = 0;
                    Name3* value5 = null;
                    Name3* value6 = null;
                    while (value3 != null)
                    {
                        Name3* value7 = value3->Name4;
                        if (value4 < value2)
                        {
                            value4 = checked(value4 + value3->Name6);
                            Name7(value3, Name8.Name9);
                        }
                        else
                        {
                            value3->Name4 = null;
                            if (value5 == null)
                            {
                                value5 = value3;
                            }
                            else
                            {
                                value6->Name4 = value3;
                            }

                            value6 = value3;
                        }

                        value3 = value7;
                    }

                    value1.Name2->Name4 = value5;
                    if (value6 != null)
                    {
                        value1.Name5 = value6;
                    }

                    return value4;
                }
            // END_CITED
                    private void Name7(Name11.Name3* value8, Name8 value9 = (Name8)3) { }
                    private unsafe partial struct Name1
                    {
                        internal Name11.Name3* Name5;
                        internal Name11.Name3* Name2;
                    }
                    private unsafe partial struct Name3
                    {
                        internal Name11.Name3* Name4;
                        internal nuint Name6;
                    }
                }
                public enum Name8
                {
                    Name12 = 0,
                    Name13 = 1,
                    Name14 = 2,
                    Name15 = 3,
                    Name16 = 4,
                    Name17 = 5,
                    Name18 = 6,
                    Name19 = 7,
                    Name9 = 8,
                    Name20 = 9,
                    Name21 = 10,
                    Name22 = 11,
                    Name23 = 12,
                    Name24 = 13,
                    Name25 = 14,
                    Name26 = 15,
                    Name27 = 16,
                    Name28 = 17,
                    Name29 = 18,
                    Name30 = 19,
                    Name31 = 20,
                    Name32 = 21,
                    Name33 = 22,
                    Name34 = 23,
                    Name35 = 24,
                    Name36 = 25,
                    Name37 = 26,
                    Name38 = 27,
                    Name39 = 28,
                    Name40 = 29,
                    Name41 = 30,
                    Name42 = 31,
                    Name43 = 32,
                    Name44 = 33,
                    Name45 = 34,
                    Name46 = 35,
                    Name47 = 36,
                }
            }

            """";

        private const string Source0780 =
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
            namespace CanonicalCase_0780
            {
                internal unsafe partial class Name11
                {
            // BEGIN_CITED
                private nuint Name10(
                    ref Name1 value1,
                    nuint value2)
                {
                    if (value2 == 0 || value1.Name2 == null)
                    {
                        return 0;
                    }

                    Name3* value3 = value1.Name2->Name4;
                    if (value3 == null)   // <- MUST-FIRE here
                    {
                        return 0;
                    }

                    value1.Name2->Name4 = null;
                    value1.Name5 = value1.Name2;
                    nuint value4 = 0;
                    Name3* value5 = null;
                    Name3* value6 = null;
                    while (value3 != null)
                    {
                        Name3* value7 = value3->Name4;
                        if (value4 < value2)
                        {
                            value4 = checked(value4 + value3->Name6);
                            Name7(value3, Name8.Name9);
                        }
                        else
                        {
                            value3->Name4 = null;
                            if (value5 == null)
                            {
                                value5 = value3;
                            }
                            else
                            {
                                value6->Name4 = value3;
                            }

                            value6 = value3;
                        }

                        value3 = value7;
                    }

                    value1.Name2->Name4 = value5;
                    if (value6 != null)
                    {
                        value1.Name5 = value6;
                    }

                    return value4;
                }
            // END_CITED
                    private void Name7(Name11.Name3* value8, Name8 value9 = (Name8)3) { }
                    private unsafe partial struct Name1
                    {
                        internal Name11.Name3* Name5;
                        internal Name11.Name3* Name2;
                    }
                    private unsafe partial struct Name3
                    {
                        internal Name11.Name3* Name4;
                        internal nuint Name6;
                    }
                }
                public enum Name8
                {
                    Name12 = 0,
                    Name13 = 1,
                    Name14 = 2,
                    Name15 = 3,
                    Name16 = 4,
                    Name17 = 5,
                    Name18 = 6,
                    Name19 = 7,
                    Name9 = 8,
                    Name20 = 9,
                    Name21 = 10,
                    Name22 = 11,
                    Name23 = 12,
                    Name24 = 13,
                    Name25 = 14,
                    Name26 = 15,
                    Name27 = 16,
                    Name28 = 17,
                    Name29 = 18,
                    Name30 = 19,
                    Name31 = 20,
                    Name32 = 21,
                    Name33 = 22,
                    Name34 = 23,
                    Name35 = 24,
                    Name36 = 25,
                    Name37 = 26,
                    Name38 = 27,
                    Name39 = 28,
                    Name40 = 29,
                    Name41 = 30,
                    Name42 = 31,
                    Name43 = 32,
                    Name44 = 33,
                    Name45 = 34,
                    Name46 = 35,
                    Name47 = 36,
                }
            }

            """";

        private const string Source0781 =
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
            namespace CanonicalCase_0781
            {
                internal unsafe partial class Name8
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private uint Name7(Name1* value1)
                {
                    if (value1 == null)   // <- MUST-FIRE here
                    {
                        return 0;
                    }

                    if (value1 == Name2.Name3 && Name4 == 0)
                    {
                        return 0;
                    }

                    if (value1->Name5 != 0)
                    {
                        return value1->Name5 - 1;
                    }

                    return Name6(value1);
                }
            // END_CITED
                    private Name8.Name9 Name2;
                    private int Name4;
                    private uint Name6(Name8.Name1* value2) { return default!; }
                    private unsafe partial struct Name1
                    {
                        internal uint Name5;
                    }
                    private unsafe partial struct Name9
                    {
                        internal Name8.Name1* Name3;
                    }
                }
            }

            """";

        private const string Source0782 =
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
            namespace CanonicalCase_0782
            {
                internal unsafe partial class Name8
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private uint Name7(Name1* value1)
                {
                    if (value1 == null)
                    {
                        return 0;
                    }

                    if (value1 == Name2.Name3 && Name4 == 0)   // <- MUST-FIRE here
                    {
                        return 0;
                    }

                    if (value1->Name5 != 0)
                    {
                        return value1->Name5 - 1;
                    }

                    return Name6(value1);
                }
            // END_CITED
                    private Name8.Name9 Name2;
                    private int Name4;
                    private uint Name6(Name8.Name1* value2) { return default!; }
                    private unsafe partial struct Name1
                    {
                        internal uint Name5;
                    }
                    private unsafe partial struct Name9
                    {
                        internal Name8.Name1* Name3;
                    }
                }
            }

            """";

        private const string Source0783 =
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
            namespace CanonicalCase_0783
            {
                internal unsafe partial class Name9
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.NoInlining)]
                private uint Name8(Name1* value1)
                {
                    if (Name2 == 0 && Name3.Name4 != null && Name3.Name4 != value1)   // <- MUST-NOT-FIRE here
                    {
                        Name5(2);
                        Name6[0] = (nint)Name3.Name4;
                        Name3.Name4->Name7 = 1;
                        Name2 = 1;
                    }

                    int value2 = Name2;
                    Name5(value2 + 1);
                    Name6[value2] = (nint)value1;
                    value1->Name7 = (uint)(value2 + 1);
                    Name2 = value2 + 1;
                    return (uint)value2;
                }
            // END_CITED
                    private Name9.Name10 Name3;
                    private nint* Name6;
                    private int Name2;
                    private void Name5(int value3) { }
                    private unsafe partial struct Name1
                    {
                        internal uint Name7;
                    }
                    private unsafe partial struct Name10
                    {
                        internal Name9.Name1* Name4;
                    }
                }
            }

            """";

        private const string Source0784 =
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
            namespace CanonicalCase_0784
            {
                internal unsafe readonly partial struct Name1
                {
                    internal Name1(nint value13, uint value14, int value15) { }
                }
                internal unsafe partial class Name20
                {
            // BEGIN_CITED
                private Name1 Name19(int value1)
                {
                    if (value1 == 0)   // <- MUST-NOT-FIRE here
                    {
                        return default;
                    }

                    ArgumentOutOfRangeException.ThrowIfNegative(value1);

                    int value2 = Name2(value1);
                    ref nint value3 = ref Name3(value2);
                    nint value4 = value3;
                    if (value4 != 0)
                    {
                        value3 = *(nint*)value4;
                        Name4* value5 = (Name4*)(value4 - Name5);
                        uint value6 = value5->Name6 | 1u;
                        value5->Name6 = value6;
                        return new Name1(value4, value6, value1);
                    }

                    nuint value7 = (nuint)1 << value2;
                    nuint value8 = value7 + Name5;
                    void* value9 = NativeMemory.AlignedAlloc(value8, Name5);
                    if (value9 == null)
                    {
                        throw Name7();
                    }

                    long value11 = Name8.Name9(value8, value10: false);
                    Name4* value12 = (Name4*)value9;
                    value12->Name6 = Name10 | 1u;
                    value12->Name11 = value2;
                    value12->Name12 = 0;
                    value12->Name13 = Name14;
                    if (Name14 != 0)
                    {
                        ((Name4*)Name14)->Name12 = (nint)value12;
                    }

                    value12->Name15 = value11;
                    value12->Name16 = value8;
                    Name14 = (nint)value12;
                    Name17++;
                    Name18 += (long)value8;
                    return new Name1((nint)value9 + Name5, value12->Name6, value1);
                }
            // END_CITED
                    private const int Name5 = 64;
                    private nint Name14;
                    private int Name17;
                    private long Name18;
                    internal uint Name10;
                    internal static int Name2(int value16) { return default!; }
                    private ref nint Name3(int value17) { return ref global::System.Runtime.CompilerServices.Unsafe.NullRef<nint>(); }
                    private static Name21 Name7() { return default!; }
                }
                public unsafe partial class Name21 : Name22
                {
                    internal Name21(nuint value18, string value19, long value20, string value21, Name23 value22, global::System.Exception? value23 = default) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe partial class Name22 : global::System.InvalidOperationException
                {
                    internal Name22(string value24, string value25, long value26, long value27, string value28, int value29, long value30, Name23 value31, global::System.Exception? value32 = default, int value33 = 0, int value34 = 0) { }
                }
                public enum Name23
                {
                    Name24 = 0,
                    Name25 = 1,
                    Name26 = 2,
                    Name27 = 3,
                    Name28 = 4,
                    Name29 = 5,
                    Name30 = 6,
                }
                internal unsafe partial struct Name4
                {
                    internal uint Name6;
                    internal int Name11;
                    internal nint Name13;
                    internal nint Name12;
                    internal long Name15;
                    internal nuint Name16;
                }
                internal static unsafe partial class Name8
                {
                    internal static long Name9(nuint value35, bool value10) { return default!; }
                }
            }

            """";

        private const string Source0785 =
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
            namespace CanonicalCase_0785
            {
                internal unsafe partial class Name4
                {
                    internal readonly global::System.Threading.Thread Name5 = default!;
                    internal void Name6() { }
                }
                internal static unsafe partial class Name8
                {
            // BEGIN_CITED
                private static void Name7(int value1)
                {
                    bool value2 = false;
                    for (value1 = Math.Min(Name1, value1); value1 > 0; value1--)
                    {
                        if (Name2 >= Name1)   // <- MUST-NOT-FIRE here
                        {
                            Name2 = 0;
                        }

                        if (Name3[Name2].TryGetTarget(out Name4? value3))
                        {
                            if (value3.Name5.IsAlive)
                            {
                                Name2++;
                                continue;
                            }

                            
                            
                            if (!value2)
                            {
                                Interlocked.MemoryBarrier();
                                value2 = true;
                            }

                            value3.Name6();
                        }

                        
                        Name3[Name2] = Name3[--Name1];
                        Name3[Name1] = null!;
                    }
                }
            // END_CITED
                    private static global::System.WeakReference<Name4>[] Name3 = default!;
                    private static int Name1;
                    private static int Name2;
                }
            }

            """";

        private const string Source0786 =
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
            namespace CanonicalCase_0786
            {
                internal static unsafe partial class Name15
                {
            // BEGIN_CITED
                private static void* Name14(nuint value1, nuint value2, out nuint value3, out long value4)
                {
                    value3 = 0;
                    value4 = 0;
                    if (Volatile.Read(ref Name1) == 0   // <- MUST-NOT-FIRE here
                        || value1 < Name2
                        || Name3.Name4)
                    {
                        return null;
                    }

                    long value5 = Name5.Name6;
                    lock (Name7)
                    {
                        int value6 = -1;
                        for (int value7 = 0; value7 < Name1; value7++)
                        {
                            ref Name8 value8 = ref Name9[value7];
                            if (value8.Name10 >= value1
                                && value8.Name10 - value1 <= value2
                                && value8.Name11 == value5
                                && (value6 < 0 || value8.Name10 < Name9[value6].Name10))
                            {
                                value6 = value7;
                            }
                        }

                        if (value6 < 0)
                        {
                            return null;
                        }

                        Name8 value9 = Name9[value6];
                        Name12(value6);
                        value3 = value9.Name10;
                        value4 = value9.Name11;
                        return value9.Name13;
                    }
                }
            // END_CITED
                    internal const nuint Name2 = 262144U;
                    private static readonly global::System.Threading.Lock Name7 = default!;
                    private static readonly Name15.Name8[] Name9 = default!;
                    private static int Name1;
                    private static void Name12(int value10) { }
                    private unsafe readonly partial struct Name8
                    {
                        internal readonly void* Name13;
                        internal readonly nuint Name10;
                        internal readonly long Name11;
                    }
                }
                internal static unsafe partial class Name3
                {
                    internal static bool Name4 { get; }
                }
                internal static unsafe partial class Name5
                {
                    internal static long Name6 { get; }
                }
            }

            """";

        private const string Source0787 =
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
            namespace CanonicalCase_0787
            {
                internal static unsafe partial class Name15
                {
            // BEGIN_CITED
                private static void* Name14(nuint value1, nuint value2, out nuint value3, out long value4)
                {
                    value3 = 0;
                    value4 = 0;
                    if (Volatile.Read(ref Name1) == 0
                        || value1 < Name2
                        || Name3.Name4)
                    {
                        return null;
                    }

                    long value5 = Name5.Name6;
                    lock (Name7)
                    {
                        int value6 = -1;
                        for (int value7 = 0; value7 < Name1; value7++)
                        {
                            ref Name8 value8 = ref Name9[value7];
                            if (value8.Name10 >= value1
                                && value8.Name10 - value1 <= value2
                                && value8.Name11 == value5
                                && (value6 < 0 || value8.Name10 < Name9[value6].Name10))
                            {
                                value6 = value7;
                            }
                        }

                        if (value6 < 0)   // <- MUST-NOT-FIRE here
                        {
                            return null;
                        }

                        Name8 value9 = Name9[value6];
                        Name12(value6);
                        value3 = value9.Name10;
                        value4 = value9.Name11;
                        return value9.Name13;
                    }
                }
            // END_CITED
                    internal const nuint Name2 = 262144U;
                    private static readonly global::System.Threading.Lock Name7 = default!;
                    private static readonly Name15.Name8[] Name9 = default!;
                    private static int Name1;
                    private static void Name12(int value10) { }
                    private unsafe readonly partial struct Name8
                    {
                        internal readonly void* Name13;
                        internal readonly nuint Name10;
                        internal readonly long Name11;
                    }
                }
                internal static unsafe partial class Name3
                {
                    internal static bool Name4 { get; }
                }
                internal static unsafe partial class Name5
                {
                    internal static long Name6 { get; }
                }
            }

            """";

        private const string Source0788 =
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
            namespace CanonicalCase_0788
            {
                public unsafe partial class Name6<TParam1, TParam2> : global::System.IDisposable where TParam1 : unmanaged where TParam2 : unmanaged
                {
            // BEGIN_CITED
                internal bool Name5(int value1, out KeyValuePair<TParam1, TParam2> value2)
                {
                    if (Name1[value1].Name2 != 0)   // <- MUST-NOT-FIRE here
                    {
                        value2 = new KeyValuePair<TParam1, TParam2>(Name1[value1].Name3, Name1[value1].Name4);
                        return true;
                    }

                    value2 = default;
                    return false;
                }
            // END_CITED
                    private Name6<TParam1, TParam2>.Name7* Name1;
                    public void Dispose() { }
                    private unsafe partial struct Name7
                    {
                        internal TParam1 Name3;
                        internal TParam2 Name4;
                        internal uint Name2;
                    }
                }
            }

            """";

        private const string Source0789 =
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
            namespace CanonicalCase_0789
            {
                public unsafe partial class Name8<TParam1, TParam2> : global::System.IDisposable where TParam1 : unmanaged where TParam2 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private bool Name7(TParam1 value1, uint value2, out Name1* value3)
                {
                    int value4 = Name2;
                    if (value4 != 0)
                    {
                        uint value5 = (uint)value4 - 1;
                        uint value6 = value2 & value5;
                        Name1* value7 = Name3;
                        while (true)
                        {
                            Name1* value8 = value7 + value6;
                            uint value9 = value8->Name4;
                            if (value9 == 0)
                            {
                                break;
                            }

                            if (value9 == value2 && Name5(value8->Name6, value1))   // <- MUST-NOT-FIRE here
                            {
                                value3 = value8;
                                return true;
                            }

                            value6 = (value6 + 1) & value5;
                        }
                    }

                    value3 = null;
                    return false;
                }
            // END_CITED
                    private Name8<TParam1, TParam2>.Name1* Name3;
                    private int Name2;
                    public void Dispose() { }
                    private static bool Name5(TParam1 value10, TParam1 value11) { return default!; }
                    private unsafe partial struct Name1
                    {
                        internal TParam1 Name6;
                        internal uint Name4;
                    }
                }
            }

            """";

        [Fact(DisplayName = "CC-0740")]
        public Task CC0740Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0740",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightDropWarning,
                Source0740,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0741")]
        public Task CC0741Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0741",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0741,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0742")]
        public Task CC0742Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0742",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightDropWarning,
                Source0742,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0743")]
        public Task CC0743Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0743",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightDropWarning,
                Source0743,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0744")]
        public Task CC0744Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0744",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0744,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0745")]
        public Task CC0745Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0745",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0745,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0746")]
        public Task CC0746Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0746",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0746,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0747")]
        public Task CC0747Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0747",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0747,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0748")]
        public Task CC0748Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0748",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0748,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0749")]
        public Task CC0749Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0749",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0749,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0750")]
        public Task CC0750Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0750",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0750,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0751")]
        public Task CC0751Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0751",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0751,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0752")]
        public Task CC0752Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0752",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightDropWarning,
                Source0752,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0753")]
        public Task CC0753Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0753",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0753,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0754")]
        public Task CC0754Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0754",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0754,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0755")]
        public Task CC0755Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0755",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0755,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0756")]
        public Task CC0756Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0756",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0756,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0757")]
        public Task CC0757Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0757",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0757,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0758")]
        public Task CC0758Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0758",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightDropWarning,
                Source0758,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0759")]
        public Task CC0759Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0759",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightDropWarning,
                Source0759,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0760")]
        public Task CC0760Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0760",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0760,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0761")]
        public Task CC0761Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0761",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0761);

        [Fact(DisplayName = "CC-0762")]
        public Task CC0762Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0762",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightDropWarning,
                Source0762);

        [Fact(DisplayName = "CC-0763")]
        public Task CC0763Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0763",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0763);

        [Fact(DisplayName = "CC-0764")]
        public Task CC0764Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0764",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0764);

        [Fact(DisplayName = "CC-0765")]
        public Task CC0765Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0765",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0765);

        [Fact(DisplayName = "CC-0766")]
        public Task CC0766Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0766",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0766);

        [Fact(DisplayName = "CC-0767")]
        public Task CC0767Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0767",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0767);

        [Fact(DisplayName = "CC-0768")]
        public Task CC0768Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0768",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0768);

        [Fact(DisplayName = "CC-0769")]
        public Task CC0769Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0769",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0769);

        [Fact(DisplayName = "CC-0770")]
        public Task CC0770Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0770",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0770);

        [Fact(DisplayName = "CC-0771")]
        public Task CC0771Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0771",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0771);

        [Fact(DisplayName = "CC-0772")]
        public Task CC0772Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0772",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0772);

        [Fact(DisplayName = "CC-0773")]
        public Task CC0773Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0773",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0773);

        [Fact(DisplayName = "CC-0774")]
        public Task CC0774Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0774",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0774);

        [Fact(DisplayName = "CC-0775")]
        public Task CC0775Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0775",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0775);

        [Fact(DisplayName = "CC-0776")]
        public Task CC0776Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0776",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0776);

        [Fact(DisplayName = "CC-0777")]
        public Task CC0777Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0777",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0777);

        [Fact(DisplayName = "CC-0778")]
        public Task CC0778Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0778",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0778);

        [Fact(DisplayName = "CC-0779")]
        public Task CC0779Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0779",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0779);

        [Fact(DisplayName = "CC-0780")]
        public Task CC0780Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0780",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0780);

        [Fact(DisplayName = "CC-0781")]
        public Task CC0781Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0781",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0781);

        [Fact(DisplayName = "CC-0782")]
        public Task CC0782Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0782",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0782);

        [Fact(DisplayName = "CC-0783")]
        public Task CC0783Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0783",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0783);

        [Fact(DisplayName = "CC-0784")]
        public Task CC0784Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0784",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0784);

        [Fact(DisplayName = "CC-0785")]
        public Task CC0785Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0785",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0785);

        [Fact(DisplayName = "CC-0786")]
        public Task CC0786Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0786",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0786);

        [Fact(DisplayName = "CC-0787")]
        public Task CC0787Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0787",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0787);

        [Fact(DisplayName = "CC-0788")]
        public Task CC0788Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0788",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0788);

        [Fact(DisplayName = "CC-0789")]
        public Task CC0789Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0789",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0789);
    }
}
