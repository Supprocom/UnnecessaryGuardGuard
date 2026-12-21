using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch25Tests
    {
        private const string Source1140 =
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
            namespace CanonicalCase_1140
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value11) { }
                    private unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name10(Name1 value1, ITypeSymbol value2)
                    {
                        if (value1.Name2 is not ILocalSymbol value3)   // <- MUST-FIRE here
                        {
                            return;
                        }
                        Name3(value3, value1.Name4);
                        Name5 value9 = new(value4: null, value2, Name6(value2), value5: false,
                            value6: false, value7: false, value8: false, value1.Name4);
                        Name7[value3] = new Name8(value3, value9, 0, value10: false, value1.Name4)
                        {
                            Name9 = true
                        };
                    }
            // END_CITED
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name11.Name12.Name8> Name7 = default!;
                        private void Name3(global::Microsoft.CodeAnalysis.ISymbol value12, global::Microsoft.CodeAnalysis.SyntaxNode value13) { }
                        private bool Name6(global::Microsoft.CodeAnalysis.ITypeSymbol? value14) { return default!; }
                        private unsafe readonly partial struct Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name2 { get; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name4 { get; }
                        }
                        private unsafe partial class Name5
                        {
                            private readonly global::Microsoft.CodeAnalysis.ISymbol? value4;
                            private readonly bool value5;
                            private readonly bool value6;
                            private readonly bool value7;
                            private readonly bool value8;
                            internal Name5(global::Microsoft.CodeAnalysis.ISymbol? value4, global::Microsoft.CodeAnalysis.ITypeSymbol value15, bool value16, bool value5, bool value6, bool value7, bool value8, global::Microsoft.CodeAnalysis.SyntaxNode value17, global::Microsoft.CodeAnalysis.Text.TextSpan? value18 = default) { }
                        }
                        private unsafe partial class Name8
                        {
                            private readonly bool value10;
                            internal Name8(global::Microsoft.CodeAnalysis.ISymbol? value19, Name11.Name12.Name5 value20, int value21, bool value10, global::Microsoft.CodeAnalysis.SyntaxNode value22) { }
                            internal bool Name9 { get; set; }
                        }
                    }
                }
            }

            """";

        private const string Source1141 =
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
            namespace CanonicalCase_1141
            {
                public unsafe partial class Name32 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value23) { }
                    private unsafe partial class Name33 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name25(IInvocationOperation value1)
                    {
                        bool value2 = Name1(value1);
                        Name2? value4 = Name3(Name4(value2
                            ? value1.Arguments.First(value3 => value3.Parameter?.Ordinal == 1).Value : value1.Instance));
                        if (value4 is null || !Name5(value4, value1.Syntax, value1.TargetMethod.Name))   // <- MUST-FIRE here
                        {
                            return;
                        }
                        bool value5 = value2 || string.Equals(value1.TargetMethod.Name, "…1", StringComparison.Ordinal);
                        if (value5 && !value4.Name6)
                        {
                            Name7(Name8.Name9, value1.Syntax,
                                value1.TargetMethod.Name + "…2");
                        }
                        foreach (IArgumentOperation value6 in value1.Arguments)
                        {
                            if (value6.Parameter?.RefKind != RefKind.Out || !Name10(value6.Parameter.Type))
                            {
                                continue;
                            }
                            ISymbol? value7 = Name11(value6.Value);
                            if (value7 is not ILocalSymbol)
                            {
                                Name7(Name8.Name12, value1.Syntax,
                                    "…3", Name13(value7));
                                continue;
                            }
                            Name14(value7, value1.Syntax);
                            Name15[value7] = new Name16(value7, value4, value4.Name17,
                                value8: false, value1.Syntax)
                            {
                                Name18 = value4.Name19,
                                Name20 = true,
                                Name21 = value4.Name22,
                                Name23 = value5 && value4.Name6
                            };
                        }
                        if (value5 && value4.Name6)
                        {
                            
                            
                            value4.Name24 |= !value4.Name22;
                            value4.Name22 = true;
                        }
                    }
            // END_CITED
                        private readonly Name32.Name34 Name30 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name32.Name33.Name16> Name15 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name29 = default!;
                        private bool Name28;
                        private bool Name1(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value24) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name11(global::Microsoft.CodeAnalysis.IOperation value25) { return default!; }
                        private void Name14(global::Microsoft.CodeAnalysis.ISymbol value26, global::Microsoft.CodeAnalysis.SyntaxNode value27) { }
                        private bool Name5(Name32.Name33.Name2 value28, global::Microsoft.CodeAnalysis.SyntaxNode value29, string value30) { return default!; }
                        private static string Name13(global::Microsoft.CodeAnalysis.ISymbol? value31) { return default!; }
                        private Name32.Name33.Name2? Name3(global::Microsoft.CodeAnalysis.IOperation? value32) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name4(global::Microsoft.CodeAnalysis.IOperation? value33) { return default!; }
                        private bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value34) { return default!; }
                                private void Name7(DiagnosticDescriptor value9, SyntaxNode value10, params object[] value11) =>
                        Name26(value9, value10, value12: null, value11);
                                private void Name26(
                        DiagnosticDescriptor value13,
                        SyntaxNode value14,
                        string? value12,
                        params object[] value15)
                    {
                        if (Name28)
                        {
                            return;
                        }

                        string value16 = value13.Id + "…1" + value14.SpanStart + "…2" + string.Join("…3", value15);
                        if (!Name29.Add(value16))
                        {
                            return;
                        }

                        FileLinePositionSpan value17 = value14.GetLocation().GetLineSpan();
                        string value19 = value12
                            ?? string.Join("…4", value15.Select(value18 => value18?.ToString() ?? string.Empty));
                        string value21 = string.IsNullOrEmpty(value17.Path)
                            ? value14.SyntaxTree.FilePath is { Length: > 0 } value20 ? value20 : "…5"
                            : value17.Path;
                        ImmutableDictionary<string, string?> value22 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value13.Id)
                            .Add("…7", value19)
                            .Add("…8", value19)
                            .Add("…9", $"{value21}…10{value17.StartLinePosition.Line + 1}…11{value17.StartLinePosition.Character + 1}")
                            .Add("…12", value21)
                            .Add("…13", (value17.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value17.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value13.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value13.Id);
                        Name30.Name31(Diagnostic.Create(
                            value13,
                            value14.GetLocation(),
                            properties: value22,
                            messageArgs: value15));
                    }
                        private unsafe partial class Name16
                        {
                            private readonly bool value8;
                            internal Name16(global::Microsoft.CodeAnalysis.ISymbol? value35, Name32.Name33.Name2 value36, int value37, bool value8, global::Microsoft.CodeAnalysis.SyntaxNode value38) { }
                            internal bool Name23 { get; set; }
                            internal bool Name20 { get; set; }
                            internal bool Name21 { get; set; }
                            internal Name32.Name33.Name35 Name18 { get; set; }
                        }
                        private unsafe partial class Name2
                        {
                            internal bool Name6 { get; set; }
                            internal bool Name22 { get; set; }
                            internal bool Name24 { get; set; }
                            internal int Name17 { get; set; }
                            internal Name32.Name33.Name35 Name19 { get; set; }
                        }
                        private enum Name35
                        {
                            Name36 = 0,
                            Name37 = 1,
                            Name38 = 2,
                        }
                    }
                    private unsafe partial interface Name34
                    {
                        void Name31(global::Microsoft.CodeAnalysis.Diagnostic value39);
                    }
                }
                internal static unsafe partial class Name8
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name12 = Name27(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name9 = Name27(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name27(string value40, string value41, string value42, global::Microsoft.CodeAnalysis.DiagnosticSeverity value43 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value44 = default) { return default!; }
                }
            }

            """";

        private const string Source1142 =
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
            namespace CanonicalCase_1142
            {
                // A value from outside the analysed code (the approved opaque form, as in CC-1224 to CC-1226).
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                public unsafe partial class Name64 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value34) { }
                    internal unsafe partial class Name10
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name18 { get; } = OpaqueStub.Value<global::Microsoft.CodeAnalysis.INamedTypeSymbol?>();
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name13 { get; } = OpaqueStub.Value<global::Microsoft.CodeAnalysis.INamedTypeSymbol?>();
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name14 { get; } = OpaqueStub.Value<global::Microsoft.CodeAnalysis.INamedTypeSymbol?>();
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name15 { get; } = OpaqueStub.Value<global::Microsoft.CodeAnalysis.INamedTypeSymbol?>();
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name16 { get; } = OpaqueStub.Value<global::Microsoft.CodeAnalysis.INamedTypeSymbol?>();
                        // NativeSymbols.Is, NativeAllocationAnalyzer.cs:254-265 at NAM 9349e57.
                        internal static bool Name11(global::Microsoft.CodeAnalysis.ITypeSymbol? value35, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value36)
                        {
                            if (value35 is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } value66)
                            {
                                value35 = value66.TypeArguments[0];
                            }
                            return value35 is INamedTypeSymbol value67
                                && SymbolEqualityComparer.Default.Equals(
                                    value67.OriginalDefinition,
                                    value36);
                        }
                    }
                    private unsafe partial class Name65 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name56(Name1 value1, string value2, SyntaxNode value3)
                    {
                        if (string.Equals(value2, "…1", StringComparison.Ordinal)
                            && Name2(value1.Name3))
                        {
                            if (Name4(value1, value3, value2) && Name5.Contains(value1))
                            {
                                Name6(Name7.Name8, value3, value1.Name9, value2);
                            }
                            return;
                        }
                        if ((string.Equals(value2, "…2", StringComparison.Ordinal) && Name10.Name11(value1.Name3, Name12.Name13))
                            || (Name10.Name11(value1.Name3, Name12.Name14) && value2 is "…3" or "…4" or "…5" or "…6" or "…7")
                            || (Name10.Name11(value1.Name3, Name12.Name15)
                                && value2 is "…8" or "…9" or "…10" or "…11" or "…12" or "…13"
                                    or "…14" or "…15" or "…16" or "…17" or "…18")
                            || (Name10.Name11(value1.Name3, Name12.Name16)
                                && value2 is "…19" or "…20" or "…21" or "…22" or "…23" or "…24")
                            || Name17(value2) is "…25" or "…26" or "…27" or "…28" or "…29" or "…30" or "…31" or "…32"
                            || (string.Equals(value2, "…33", StringComparison.Ordinal) && Name10.Name11(value1.Name3, Name12.Name18)))
                        {
                            Name4(value1, value3, value2);
                            return;
                        }

                        if (string.Equals(value2, "…34", StringComparison.Ordinal))
                        {
                            if (!Name19(value1.Name3)   // <- MUST-FIRE here
                                || !Name4(value1, value3, value2))
                            {
                                return;
                            }

                            if (value1.Name20 is IFieldSymbol value4
                                && (!Name21(value4)
                                    || !Name22(
                                        value4,
                                        "…35")))
                            {
                                Name6(
                                    Name7.Name23,
                                    value3,
                                    value1.Name9);
                                return;
                            }

                            Name24[] value5 =
                                Name25(value1);
                            Name26(
                                value1,
                                value2,
                                value3,
                                value5);
                            if (value5.Length != 0)
                            {
                                return;
                            }

                            value1.Name27 = true;
                            value1.Name28 = false;
                            value1.Name29 = false;
                            return;
                        }

                        if (string.Equals(value2, "…36", StringComparison.Ordinal))
                        {
                            bool value7 =
                                value1.Name20 is IFieldSymbol value6
                                && Name21(value6)
                                && Name22(
                                    value6,
                                    "…37");
                            if (value1.Name29
                                || value1.Name30 ==
                                    Name31.Name32
                                || value1.Name33
                                || (!value1.Name27 && !value7))
                            {
                                Name6(
                                    Name7.Name8,
                                    value3,
                                    value1.Name9,
                                    value2);
                                return;
                            }

                            value1.Name27 = false;
                            value1.Name33 = true;
                            value1.Name28 = true;
                            value1.Name29 = false;
                            return;
                        }

                        if (string.Equals(value2, "…38", StringComparison.Ordinal))
                        {
                            if (!Name4(value1, value3, value2))
                            {
                                return;
                            }

                            Name24[] value8 = Name25(value1);
                            Name26(value1, value2, value3, value8);
                            if (value8.Any(value9 => value9.Name34 == Name35.Name36))
                            {
                                return;
                            }

                            value1.Name28 = false;
                            value1.Name29 = false;
                            value1.Name30 = value1.Name30 == Name31.Name32
                                ? Name31.Name37
                                : value1.Name30;
                            value1.Name38++;
                            value1.Name39 = false;
                            value1.Name40 = false;
                            value1.Name41 = false;
                            foreach (Name42 value10 in Name43.Values)
                            {
                                if (ReferenceEquals(value10.Name44, value1) && !value10.Name45)
                                {
                                    value10.Name45 = true;
                                    value10.Name46 = false;
                                    value10.Name47 = Name31.Name37;
                                }
                            }

                            return;
                        }

                        if (string.Equals(value2, "…39", StringComparison.Ordinal))
                        {
                            if (!Name4(value1, value3, value2))
                            {
                                return;
                            }

                            if (!value1.Name48)
                            {
                                Name49(
                                    Name7.Name50,
                                    value3,
                                    value1.Name9 + "…40",
                                    value1.Name9,
                                    value2,
                                    "…41",
                                    "…42");
                                return;
                            }

                            Name24[] value12 = Name25(value1, value3)
                                .Where(value11 => value11.Name51)
                                .ToArray();
                            if (value12.Length != 0)
                            {
                                Name26(value1, "…43", value3, value12);
                                return;
                            }

                            if (value1.Name40)
                            {
                                Name49(
                                    Name7.Name50,
                                    value3,
                                    value1.Name9 + "…44",
                                    value1.Name9,
                                    "…45",
                                    "…46",
                                    "…47");
                                return;
                            }

                            value1.Name39 = false;
                            value1.Name40 = false;
                            value1.Name41 = false;
                            foreach (Name42 value13 in Name43.Values)
                            {
                                if (ReferenceEquals(value13.Name44, value1)
                                    && value13.Name52
                                    && !value13.Name45)
                                {
                                    value13.Name45 = true;
                                    value13.Name46 = false;
                                    value13.Name47 = Name31.Name37;
                                }
                            }
                            return;
                        }

                        if (string.Equals(value2, "…48", StringComparison.Ordinal))
                        {
                            if (value1.Name53 && !value1.Name54)
                            {
                                Name6(Name7.Name55, value3, value1.Name9, value2);
                                return;
                            }

                            if (value1.Name29
                                || value1.Name30 ==
                                    Name31.Name32
                                || value1.Name33
                                || value1.Name27)
                            {
                                Name6(Name7.Name8, value3, value1.Name9, value2);
                                return;
                            }

                            value1.Name33 = true;
                            value1.Name29 = false;
                            value1.Name28 = true;
                            value1.Name39 = false;
                            value1.Name40 = false;
                            value1.Name41 = false;
                            foreach (Name42 value14 in Name43.Values)
                            {
                                if (ReferenceEquals(value14.Name44, value1))
                                {
                                    value14.Name45 = true;
                                }
                            }
                        }
                    }
            // END_CITED
                        private readonly Name64.Name66 Name62 = OpaqueStub.Value<Name64.Name66>();
                        private readonly Name64.Name10 Name12 = OpaqueStub.Value<Name64.Name10>();
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name64.Name65.Name42> Name43 = OpaqueStub.Value<global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name64.Name65.Name42>>();
                        private global::System.Collections.Generic.HashSet<Name64.Name65.Name1> Name5 = OpaqueStub.Value<global::System.Collections.Generic.HashSet<Name64.Name65.Name1>>();
                        private readonly global::System.Collections.Generic.HashSet<string> Name61 = OpaqueStub.Value<global::System.Collections.Generic.HashSet<string>>();
                        private bool Name60;
                        private Name64.Name65.Name24[] Name25(Name64.Name65.Name1 value37, global::Microsoft.CodeAnalysis.SyntaxNode? value38 = default) { return default!; }
                                private void Name26(
                        Name1 value19,
                        string value20,
                        SyntaxNode value21,
                        IEnumerable<Name24> value22)
                    {
                        foreach (Name24 value23 in value22)
                        {
                            Name49(
                                Name7.Name50,
                                value21,
                                value19.Name9 + "…1" + value23.Name58,
                                value19.Name9,
                                value20,
                                value23.Name58,
                                Name59(value23.Name34, value20));
                        }
                    }
                        private static string Name59(Name64.Name65.Name35 value39, string value40) { return default!; }
                        private bool Name4(Name64.Name65.Name1 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42, string value43) => OpaqueStub.Value<bool>();
                        private bool Name21(global::Microsoft.CodeAnalysis.IFieldSymbol value44) => OpaqueStub.Value<bool>();
                        private bool Name22(global::Microsoft.CodeAnalysis.IFieldSymbol value45, string value46) => OpaqueStub.Value<bool>();
                        private static string Name17(string value47) => OpaqueStub.Value<string>();
                        private bool Name19(global::Microsoft.CodeAnalysis.ITypeSymbol? value48) => OpaqueStub.Value<bool>();
                        private bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value49) => OpaqueStub.Value<bool>();
                                private void Name6(DiagnosticDescriptor value15, SyntaxNode value16, params object[] value17) =>
                        Name49(value15, value16, value18: null, value17);
                                private void Name49(
                        DiagnosticDescriptor value24,
                        SyntaxNode value25,
                        string? value18,
                        params object[] value26)
                    {
                        if (Name60)
                        {
                            return;
                        }

                        string value27 = value24.Id + "…1" + value25.SpanStart + "…2" + string.Join("…3", value26);
                        if (!Name61.Add(value27))
                        {
                            return;
                        }

                        FileLinePositionSpan value28 = value25.GetLocation().GetLineSpan();
                        string value30 = value18
                            ?? string.Join("…4", value26.Select(value29 => value29?.ToString() ?? string.Empty));
                        string value32 = string.IsNullOrEmpty(value28.Path)
                            ? value25.SyntaxTree.FilePath is { Length: > 0 } value31 ? value31 : "…5"
                            : value28.Path;
                        ImmutableDictionary<string, string?> value33 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value24.Id)
                            .Add("…7", value30)
                            .Add("…8", value30)
                            .Add("…9", $"{value32}…10{value28.StartLinePosition.Line + 1}…11{value28.StartLinePosition.Character + 1}")
                            .Add("…12", value32)
                            .Add("…13", (value28.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value28.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value24.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value24.Id);
                        Name62.Name63(Diagnostic.Create(
                            value24,
                            value25.GetLocation(),
                            properties: value33,
                            messageArgs: value26));
                    }
                        private unsafe partial class Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name20 { get; } = OpaqueStub.Value<global::Microsoft.CodeAnalysis.ISymbol?>();
                            internal global::Microsoft.CodeAnalysis.ITypeSymbol Name3 { get; } = OpaqueStub.Value<global::Microsoft.CodeAnalysis.ITypeSymbol>();
                            internal bool Name54 { get; } = OpaqueStub.Value<bool>();
                            internal bool Name53 { get; } = OpaqueStub.Value<bool>();
                            internal bool Name28 { get; set; }
                            internal bool Name33 { get; set; }
                            internal bool Name27 { get; set; }
                            internal bool Name48 { get; set; }
                            internal bool Name29 { get; set; }
                            internal bool Name39 { get; set; }
                            internal bool Name40 { get; set; }
                            internal bool Name41 { get; set; }
                            internal int Name38 { get; set; }
                            internal Name64.Name65.Name31 Name30 { get; set; }
                            internal string Name9 { get; } = OpaqueStub.Value<string>();
                        }
                        private unsafe readonly partial struct Name24
                        {
                            internal Name64.Name65.Name35 Name34 { get; }
                            internal string Name58 { get; }
                            internal bool Name51 { get; }
                            internal Name24(Name64.Name65.Name35 value70, string value71, bool value72) { Name34 = value70; Name58 = value71; Name51 = value72; }
                        }
                        private enum Name31
                        {
                            Name67 = 0,
                            Name37 = 1,
                            Name32 = 2,
                        }
                        private enum Name35
                        {
                            Name68 = 0,
                            Name36 = 1,
                            Name69 = 2,
                            Name70 = 3,
                        }
                        private unsafe partial class Name42
                        {
                            internal Name64.Name65.Name1 Name44 { get; set; }
                            internal bool Name52 { get; set; }
                            internal bool Name45 { get; set; }
                            internal bool Name46 { get; set; }
                            internal Name64.Name65.Name31 Name47 { get; set; }
                        }
                    }
                    private unsafe partial interface Name66
                    {
                        void Name63(global::Microsoft.CodeAnalysis.Diagnostic value50);
                    }
                }
                internal static unsafe partial class Name7
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name55 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name50 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name8 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name23 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name57(string value51, string value52, string value53, global::Microsoft.CodeAnalysis.DiagnosticSeverity value54 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value55 = default) { return default!; }
                }
            }

            """";

        private const string Source1143 =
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
            namespace CanonicalCase_1143
            {
                public unsafe partial class Name64 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value34) { }
                    internal unsafe partial class Name10
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name18 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name13 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name14 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name15 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name16 { get; }
                        internal static bool Name11(global::Microsoft.CodeAnalysis.ITypeSymbol? value35, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value36) { return default!; }
                    }
                    private unsafe partial class Name65 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name56(Name1 value1, string value2, SyntaxNode value3)
                    {
                        if (string.Equals(value2, "…1", StringComparison.Ordinal)
                            && Name2(value1.Name3))
                        {
                            if (Name4(value1, value3, value2) && Name5.Contains(value1))
                            {
                                Name6(Name7.Name8, value3, value1.Name9, value2);
                            }
                            return;
                        }
                        if ((string.Equals(value2, "…2", StringComparison.Ordinal) && Name10.Name11(value1.Name3, Name12.Name13))
                            || (Name10.Name11(value1.Name3, Name12.Name14) && value2 is "…3" or "…4" or "…5" or "…6" or "…7")
                            || (Name10.Name11(value1.Name3, Name12.Name15)
                                && value2 is "…8" or "…9" or "…10" or "…11" or "…12" or "…13"
                                    or "…14" or "…15" or "…16" or "…17" or "…18")
                            || (Name10.Name11(value1.Name3, Name12.Name16)
                                && value2 is "…19" or "…20" or "…21" or "…22" or "…23" or "…24")
                            || Name17(value2) is "…25" or "…26" or "…27" or "…28" or "…29" or "…30" or "…31" or "…32"
                            || (string.Equals(value2, "…33", StringComparison.Ordinal) && Name10.Name11(value1.Name3, Name12.Name18)))
                        {
                            Name4(value1, value3, value2);
                            return;
                        }

                        if (string.Equals(value2, "…34", StringComparison.Ordinal))
                        {
                            if (!Name19(value1.Name3)
                                || !Name4(value1, value3, value2))
                            {
                                return;
                            }

                            if (value1.Name20 is IFieldSymbol value4
                                && (!Name21(value4)
                                    || !Name22(
                                        value4,
                                        "…35")))
                            {
                                Name6(
                                    Name7.Name23,
                                    value3,
                                    value1.Name9);
                                return;
                            }

                            Name24[] value5 =
                                Name25(value1);
                            Name26(
                                value1,
                                value2,
                                value3,
                                value5);
                            if (value5.Length != 0)
                            {
                                return;
                            }

                            value1.Name27 = true;
                            value1.Name28 = false;
                            value1.Name29 = false;
                            return;
                        }

                        if (string.Equals(value2, "…36", StringComparison.Ordinal))
                        {
                            bool value7 =
                                value1.Name20 is IFieldSymbol value6
                                && Name21(value6)
                                && Name22(
                                    value6,
                                    "…37");
                            if (value1.Name29
                                || value1.Name30 ==
                                    Name31.Name32
                                || value1.Name33
                                || (!value1.Name27 && !value7))
                            {
                                Name6(
                                    Name7.Name8,
                                    value3,
                                    value1.Name9,
                                    value2);
                                return;
                            }

                            value1.Name27 = false;
                            value1.Name33 = true;
                            value1.Name28 = true;
                            value1.Name29 = false;
                            return;
                        }

                        if (string.Equals(value2, "…38", StringComparison.Ordinal))
                        {
                            if (!Name4(value1, value3, value2))   // <- MUST-NOT-FIRE here
                            {
                                return;
                            }

                            Name24[] value8 = Name25(value1);
                            Name26(value1, value2, value3, value8);
                            if (value8.Any(value9 => value9.Name34 == Name35.Name36))
                            {
                                return;
                            }

                            value1.Name28 = false;
                            value1.Name29 = false;
                            value1.Name30 = value1.Name30 == Name31.Name32
                                ? Name31.Name37
                                : value1.Name30;
                            value1.Name38++;
                            value1.Name39 = false;
                            value1.Name40 = false;
                            value1.Name41 = false;
                            foreach (Name42 value10 in Name43.Values)
                            {
                                if (ReferenceEquals(value10.Name44, value1) && !value10.Name45)
                                {
                                    value10.Name45 = true;
                                    value10.Name46 = false;
                                    value10.Name47 = Name31.Name37;
                                }
                            }

                            return;
                        }

                        if (string.Equals(value2, "…39", StringComparison.Ordinal))
                        {
                            if (!Name4(value1, value3, value2))
                            {
                                return;
                            }

                            if (!value1.Name48)
                            {
                                Name49(
                                    Name7.Name50,
                                    value3,
                                    value1.Name9 + "…40",
                                    value1.Name9,
                                    value2,
                                    "…41",
                                    "…42");
                                return;
                            }

                            Name24[] value12 = Name25(value1, value3)
                                .Where(value11 => value11.Name51)
                                .ToArray();
                            if (value12.Length != 0)
                            {
                                Name26(value1, "…43", value3, value12);
                                return;
                            }

                            if (value1.Name40)
                            {
                                Name49(
                                    Name7.Name50,
                                    value3,
                                    value1.Name9 + "…44",
                                    value1.Name9,
                                    "…45",
                                    "…46",
                                    "…47");
                                return;
                            }

                            value1.Name39 = false;
                            value1.Name40 = false;
                            value1.Name41 = false;
                            foreach (Name42 value13 in Name43.Values)
                            {
                                if (ReferenceEquals(value13.Name44, value1)
                                    && value13.Name52
                                    && !value13.Name45)
                                {
                                    value13.Name45 = true;
                                    value13.Name46 = false;
                                    value13.Name47 = Name31.Name37;
                                }
                            }
                            return;
                        }

                        if (string.Equals(value2, "…48", StringComparison.Ordinal))
                        {
                            if (value1.Name53 && !value1.Name54)
                            {
                                Name6(Name7.Name55, value3, value1.Name9, value2);
                                return;
                            }

                            if (value1.Name29
                                || value1.Name30 ==
                                    Name31.Name32
                                || value1.Name33
                                || value1.Name27)
                            {
                                Name6(Name7.Name8, value3, value1.Name9, value2);
                                return;
                            }

                            value1.Name33 = true;
                            value1.Name29 = false;
                            value1.Name28 = true;
                            value1.Name39 = false;
                            value1.Name40 = false;
                            value1.Name41 = false;
                            foreach (Name42 value14 in Name43.Values)
                            {
                                if (ReferenceEquals(value14.Name44, value1))
                                {
                                    value14.Name45 = true;
                                }
                            }
                        }
                    }
            // END_CITED
                        private readonly Name64.Name66 Name62 = default!;
                        private readonly Name64.Name10 Name12 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name64.Name65.Name42> Name43 = default!;
                        private global::System.Collections.Generic.HashSet<Name64.Name65.Name1> Name5 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name61 = default!;
                        private bool Name60;
                        private Name64.Name65.Name24[] Name25(Name64.Name65.Name1 value37, global::Microsoft.CodeAnalysis.SyntaxNode? value38 = default) { return default!; }
                                private void Name26(
                        Name1 value19,
                        string value20,
                        SyntaxNode value21,
                        IEnumerable<Name24> value22)
                    {
                        foreach (Name24 value23 in value22)
                        {
                            Name49(
                                Name7.Name50,
                                value21,
                                value19.Name9 + "…1" + value23.Name58,
                                value19.Name9,
                                value20,
                                value23.Name58,
                                Name59(value23.Name34, value20));
                        }
                    }
                        private static string Name59(Name64.Name65.Name35 value39, string value40) { return default!; }
                        private bool Name4(Name64.Name65.Name1 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42, string value43) { return default!; }
                        private bool Name21(global::Microsoft.CodeAnalysis.IFieldSymbol value44) { return default!; }
                        private bool Name22(global::Microsoft.CodeAnalysis.IFieldSymbol value45, string value46) { return default!; }
                        private static string Name17(string value47) { return default!; }
                        private bool Name19(global::Microsoft.CodeAnalysis.ITypeSymbol? value48) { return default!; }
                        private bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value49) { return default!; }
                                private void Name6(DiagnosticDescriptor value15, SyntaxNode value16, params object[] value17) =>
                        Name49(value15, value16, value18: null, value17);
                                private void Name49(
                        DiagnosticDescriptor value24,
                        SyntaxNode value25,
                        string? value18,
                        params object[] value26)
                    {
                        if (Name60)
                        {
                            return;
                        }

                        string value27 = value24.Id + "…1" + value25.SpanStart + "…2" + string.Join("…3", value26);
                        if (!Name61.Add(value27))
                        {
                            return;
                        }

                        FileLinePositionSpan value28 = value25.GetLocation().GetLineSpan();
                        string value30 = value18
                            ?? string.Join("…4", value26.Select(value29 => value29?.ToString() ?? string.Empty));
                        string value32 = string.IsNullOrEmpty(value28.Path)
                            ? value25.SyntaxTree.FilePath is { Length: > 0 } value31 ? value31 : "…5"
                            : value28.Path;
                        ImmutableDictionary<string, string?> value33 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value24.Id)
                            .Add("…7", value30)
                            .Add("…8", value30)
                            .Add("…9", $"{value32}…10{value28.StartLinePosition.Line + 1}…11{value28.StartLinePosition.Character + 1}")
                            .Add("…12", value32)
                            .Add("…13", (value28.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value28.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value24.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value24.Id);
                        Name62.Name63(Diagnostic.Create(
                            value24,
                            value25.GetLocation(),
                            properties: value33,
                            messageArgs: value26));
                    }
                        private unsafe partial class Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name20 { get; }
                            internal global::Microsoft.CodeAnalysis.ITypeSymbol Name3 { get; }
                            internal bool Name54 { get; }
                            internal bool Name53 { get; }
                            internal bool Name28 { get; set; }
                            internal bool Name33 { get; set; }
                            internal bool Name27 { get; set; }
                            internal bool Name48 { get; set; }
                            internal bool Name29 { get; set; }
                            internal bool Name39 { get; set; }
                            internal bool Name40 { get; set; }
                            internal bool Name41 { get; set; }
                            internal int Name38 { get; set; }
                            internal Name64.Name65.Name31 Name30 { get; set; }
                            internal string Name9 { get; }
                        }
                        private unsafe readonly partial struct Name24
                        {
                            internal Name64.Name65.Name35 Name34 { get; }
                            internal string Name58 { get; }
                            internal bool Name51 { get; }
                        }
                        private enum Name31
                        {
                            Name67 = 0,
                            Name37 = 1,
                            Name32 = 2,
                        }
                        private enum Name35
                        {
                            Name68 = 0,
                            Name36 = 1,
                            Name69 = 2,
                            Name70 = 3,
                        }
                        private unsafe partial class Name42
                        {
                            internal Name64.Name65.Name1 Name44 { get; set; }
                            internal bool Name52 { get; set; }
                            internal bool Name45 { get; set; }
                            internal bool Name46 { get; set; }
                            internal Name64.Name65.Name31 Name47 { get; set; }
                        }
                    }
                    private unsafe partial interface Name66
                    {
                        void Name63(global::Microsoft.CodeAnalysis.Diagnostic value50);
                    }
                }
                internal static unsafe partial class Name7
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name55 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name50 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name8 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name23 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name57(string value51, string value52, string value53, global::Microsoft.CodeAnalysis.DiagnosticSeverity value54 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value55 = default) { return default!; }
                }
            }

            """";

        private const string Source1144 =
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
            namespace CanonicalCase_1144
            {
                public unsafe partial class Name64 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value34) { }
                    internal unsafe partial class Name10
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name18 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name13 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name14 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name15 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name16 { get; }
                        internal static bool Name11(global::Microsoft.CodeAnalysis.ITypeSymbol? value35, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value36) { return default!; }
                    }
                    private unsafe partial class Name65 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name56(Name1 value1, string value2, SyntaxNode value3)
                    {
                        if (string.Equals(value2, "…1", StringComparison.Ordinal)
                            && Name2(value1.Name3))
                        {
                            if (Name4(value1, value3, value2) && Name5.Contains(value1))
                            {
                                Name6(Name7.Name8, value3, value1.Name9, value2);
                            }
                            return;
                        }
                        if ((string.Equals(value2, "…2", StringComparison.Ordinal) && Name10.Name11(value1.Name3, Name12.Name13))
                            || (Name10.Name11(value1.Name3, Name12.Name14) && value2 is "…3" or "…4" or "…5" or "…6" or "…7")
                            || (Name10.Name11(value1.Name3, Name12.Name15)
                                && value2 is "…8" or "…9" or "…10" or "…11" or "…12" or "…13"
                                    or "…14" or "…15" or "…16" or "…17" or "…18")
                            || (Name10.Name11(value1.Name3, Name12.Name16)
                                && value2 is "…19" or "…20" or "…21" or "…22" or "…23" or "…24")
                            || Name17(value2) is "…25" or "…26" or "…27" or "…28" or "…29" or "…30" or "…31" or "…32"
                            || (string.Equals(value2, "…33", StringComparison.Ordinal) && Name10.Name11(value1.Name3, Name12.Name18)))
                        {
                            Name4(value1, value3, value2);
                            return;
                        }

                        if (string.Equals(value2, "…34", StringComparison.Ordinal))
                        {
                            if (!Name19(value1.Name3)
                                || !Name4(value1, value3, value2))
                            {
                                return;
                            }

                            if (value1.Name20 is IFieldSymbol value4
                                && (!Name21(value4)
                                    || !Name22(
                                        value4,
                                        "…35")))
                            {
                                Name6(
                                    Name7.Name23,
                                    value3,
                                    value1.Name9);
                                return;
                            }

                            Name24[] value5 =
                                Name25(value1);
                            Name26(
                                value1,
                                value2,
                                value3,
                                value5);
                            if (value5.Length != 0)
                            {
                                return;
                            }

                            value1.Name27 = true;
                            value1.Name28 = false;
                            value1.Name29 = false;
                            return;
                        }

                        if (string.Equals(value2, "…36", StringComparison.Ordinal))
                        {
                            bool value7 =
                                value1.Name20 is IFieldSymbol value6
                                && Name21(value6)
                                && Name22(
                                    value6,
                                    "…37");
                            if (value1.Name29
                                || value1.Name30 ==
                                    Name31.Name32
                                || value1.Name33
                                || (!value1.Name27 && !value7))
                            {
                                Name6(
                                    Name7.Name8,
                                    value3,
                                    value1.Name9,
                                    value2);
                                return;
                            }

                            value1.Name27 = false;
                            value1.Name33 = true;
                            value1.Name28 = true;
                            value1.Name29 = false;
                            return;
                        }

                        if (string.Equals(value2, "…38", StringComparison.Ordinal))
                        {
                            if (!Name4(value1, value3, value2))
                            {
                                return;
                            }

                            Name24[] value8 = Name25(value1);
                            Name26(value1, value2, value3, value8);
                            if (value8.Any(value9 => value9.Name34 == Name35.Name36))   // <- MUST-NOT-FIRE here
                            {
                                return;
                            }

                            value1.Name28 = false;
                            value1.Name29 = false;
                            value1.Name30 = value1.Name30 == Name31.Name32
                                ? Name31.Name37
                                : value1.Name30;
                            value1.Name38++;
                            value1.Name39 = false;
                            value1.Name40 = false;
                            value1.Name41 = false;
                            foreach (Name42 value10 in Name43.Values)
                            {
                                if (ReferenceEquals(value10.Name44, value1) && !value10.Name45)
                                {
                                    value10.Name45 = true;
                                    value10.Name46 = false;
                                    value10.Name47 = Name31.Name37;
                                }
                            }

                            return;
                        }

                        if (string.Equals(value2, "…39", StringComparison.Ordinal))
                        {
                            if (!Name4(value1, value3, value2))
                            {
                                return;
                            }

                            if (!value1.Name48)
                            {
                                Name49(
                                    Name7.Name50,
                                    value3,
                                    value1.Name9 + "…40",
                                    value1.Name9,
                                    value2,
                                    "…41",
                                    "…42");
                                return;
                            }

                            Name24[] value12 = Name25(value1, value3)
                                .Where(value11 => value11.Name51)
                                .ToArray();
                            if (value12.Length != 0)
                            {
                                Name26(value1, "…43", value3, value12);
                                return;
                            }

                            if (value1.Name40)
                            {
                                Name49(
                                    Name7.Name50,
                                    value3,
                                    value1.Name9 + "…44",
                                    value1.Name9,
                                    "…45",
                                    "…46",
                                    "…47");
                                return;
                            }

                            value1.Name39 = false;
                            value1.Name40 = false;
                            value1.Name41 = false;
                            foreach (Name42 value13 in Name43.Values)
                            {
                                if (ReferenceEquals(value13.Name44, value1)
                                    && value13.Name52
                                    && !value13.Name45)
                                {
                                    value13.Name45 = true;
                                    value13.Name46 = false;
                                    value13.Name47 = Name31.Name37;
                                }
                            }
                            return;
                        }

                        if (string.Equals(value2, "…48", StringComparison.Ordinal))
                        {
                            if (value1.Name53 && !value1.Name54)
                            {
                                Name6(Name7.Name55, value3, value1.Name9, value2);
                                return;
                            }

                            if (value1.Name29
                                || value1.Name30 ==
                                    Name31.Name32
                                || value1.Name33
                                || value1.Name27)
                            {
                                Name6(Name7.Name8, value3, value1.Name9, value2);
                                return;
                            }

                            value1.Name33 = true;
                            value1.Name29 = false;
                            value1.Name28 = true;
                            value1.Name39 = false;
                            value1.Name40 = false;
                            value1.Name41 = false;
                            foreach (Name42 value14 in Name43.Values)
                            {
                                if (ReferenceEquals(value14.Name44, value1))
                                {
                                    value14.Name45 = true;
                                }
                            }
                        }
                    }
            // END_CITED
                        private readonly Name64.Name66 Name62 = default!;
                        private readonly Name64.Name10 Name12 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name64.Name65.Name42> Name43 = default!;
                        private global::System.Collections.Generic.HashSet<Name64.Name65.Name1> Name5 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name61 = default!;
                        private bool Name60;
                        private Name64.Name65.Name24[] Name25(Name64.Name65.Name1 value37, global::Microsoft.CodeAnalysis.SyntaxNode? value38 = default) { return default!; }
                                private void Name26(
                        Name1 value19,
                        string value20,
                        SyntaxNode value21,
                        IEnumerable<Name24> value22)
                    {
                        foreach (Name24 value23 in value22)
                        {
                            Name49(
                                Name7.Name50,
                                value21,
                                value19.Name9 + "…1" + value23.Name58,
                                value19.Name9,
                                value20,
                                value23.Name58,
                                Name59(value23.Name34, value20));
                        }
                    }
                        private static string Name59(Name64.Name65.Name35 value39, string value40) { return default!; }
                        private bool Name4(Name64.Name65.Name1 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42, string value43) { return default!; }
                        private bool Name21(global::Microsoft.CodeAnalysis.IFieldSymbol value44) { return default!; }
                        private bool Name22(global::Microsoft.CodeAnalysis.IFieldSymbol value45, string value46) { return default!; }
                        private static string Name17(string value47) { return default!; }
                        private bool Name19(global::Microsoft.CodeAnalysis.ITypeSymbol? value48) { return default!; }
                        private bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value49) { return default!; }
                                private void Name6(DiagnosticDescriptor value15, SyntaxNode value16, params object[] value17) =>
                        Name49(value15, value16, value18: null, value17);
                                private void Name49(
                        DiagnosticDescriptor value24,
                        SyntaxNode value25,
                        string? value18,
                        params object[] value26)
                    {
                        if (Name60)
                        {
                            return;
                        }

                        string value27 = value24.Id + "…1" + value25.SpanStart + "…2" + string.Join("…3", value26);
                        if (!Name61.Add(value27))
                        {
                            return;
                        }

                        FileLinePositionSpan value28 = value25.GetLocation().GetLineSpan();
                        string value30 = value18
                            ?? string.Join("…4", value26.Select(value29 => value29?.ToString() ?? string.Empty));
                        string value32 = string.IsNullOrEmpty(value28.Path)
                            ? value25.SyntaxTree.FilePath is { Length: > 0 } value31 ? value31 : "…5"
                            : value28.Path;
                        ImmutableDictionary<string, string?> value33 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value24.Id)
                            .Add("…7", value30)
                            .Add("…8", value30)
                            .Add("…9", $"{value32}…10{value28.StartLinePosition.Line + 1}…11{value28.StartLinePosition.Character + 1}")
                            .Add("…12", value32)
                            .Add("…13", (value28.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value28.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value24.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value24.Id);
                        Name62.Name63(Diagnostic.Create(
                            value24,
                            value25.GetLocation(),
                            properties: value33,
                            messageArgs: value26));
                    }
                        private unsafe partial class Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name20 { get; }
                            internal global::Microsoft.CodeAnalysis.ITypeSymbol Name3 { get; }
                            internal bool Name54 { get; }
                            internal bool Name53 { get; }
                            internal bool Name28 { get; set; }
                            internal bool Name33 { get; set; }
                            internal bool Name27 { get; set; }
                            internal bool Name48 { get; set; }
                            internal bool Name29 { get; set; }
                            internal bool Name39 { get; set; }
                            internal bool Name40 { get; set; }
                            internal bool Name41 { get; set; }
                            internal int Name38 { get; set; }
                            internal Name64.Name65.Name31 Name30 { get; set; }
                            internal string Name9 { get; }
                        }
                        private unsafe readonly partial struct Name24
                        {
                            internal Name64.Name65.Name35 Name34 { get; }
                            internal string Name58 { get; }
                            internal bool Name51 { get; }
                        }
                        private enum Name31
                        {
                            Name67 = 0,
                            Name37 = 1,
                            Name32 = 2,
                        }
                        private enum Name35
                        {
                            Name68 = 0,
                            Name36 = 1,
                            Name69 = 2,
                            Name70 = 3,
                        }
                        private unsafe partial class Name42
                        {
                            internal Name64.Name65.Name1 Name44 { get; set; }
                            internal bool Name52 { get; set; }
                            internal bool Name45 { get; set; }
                            internal bool Name46 { get; set; }
                            internal Name64.Name65.Name31 Name47 { get; set; }
                        }
                    }
                    private unsafe partial interface Name66
                    {
                        void Name63(global::Microsoft.CodeAnalysis.Diagnostic value50);
                    }
                }
                internal static unsafe partial class Name7
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name55 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name50 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name8 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name23 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name57(string value51, string value52, string value53, global::Microsoft.CodeAnalysis.DiagnosticSeverity value54 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value55 = default) { return default!; }
                }
            }

            """";

        private const string Source1145 =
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
            namespace CanonicalCase_1145
            {
                public unsafe partial class Name64 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value34) { }
                    internal unsafe partial class Name10
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name18 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name13 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name14 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name15 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name16 { get; }
                        internal static bool Name11(global::Microsoft.CodeAnalysis.ITypeSymbol? value35, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value36) { return default!; }
                    }
                    private unsafe partial class Name65 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name56(Name1 value1, string value2, SyntaxNode value3)
                    {
                        if (string.Equals(value2, "…1", StringComparison.Ordinal)
                            && Name2(value1.Name3))
                        {
                            if (Name4(value1, value3, value2) && Name5.Contains(value1))
                            {
                                Name6(Name7.Name8, value3, value1.Name9, value2);
                            }
                            return;
                        }
                        if ((string.Equals(value2, "…2", StringComparison.Ordinal) && Name10.Name11(value1.Name3, Name12.Name13))
                            || (Name10.Name11(value1.Name3, Name12.Name14) && value2 is "…3" or "…4" or "…5" or "…6" or "…7")
                            || (Name10.Name11(value1.Name3, Name12.Name15)
                                && value2 is "…8" or "…9" or "…10" or "…11" or "…12" or "…13"
                                    or "…14" or "…15" or "…16" or "…17" or "…18")
                            || (Name10.Name11(value1.Name3, Name12.Name16)
                                && value2 is "…19" or "…20" or "…21" or "…22" or "…23" or "…24")
                            || Name17(value2) is "…25" or "…26" or "…27" or "…28" or "…29" or "…30" or "…31" or "…32"
                            || (string.Equals(value2, "…33", StringComparison.Ordinal) && Name10.Name11(value1.Name3, Name12.Name18)))
                        {
                            Name4(value1, value3, value2);
                            return;
                        }

                        if (string.Equals(value2, "…34", StringComparison.Ordinal))
                        {
                            if (!Name19(value1.Name3)
                                || !Name4(value1, value3, value2))
                            {
                                return;
                            }

                            if (value1.Name20 is IFieldSymbol value4
                                && (!Name21(value4)
                                    || !Name22(
                                        value4,
                                        "…35")))
                            {
                                Name6(
                                    Name7.Name23,
                                    value3,
                                    value1.Name9);
                                return;
                            }

                            Name24[] value5 =
                                Name25(value1);
                            Name26(
                                value1,
                                value2,
                                value3,
                                value5);
                            if (value5.Length != 0)
                            {
                                return;
                            }

                            value1.Name27 = true;
                            value1.Name28 = false;
                            value1.Name29 = false;
                            return;
                        }

                        if (string.Equals(value2, "…36", StringComparison.Ordinal))
                        {
                            bool value7 =
                                value1.Name20 is IFieldSymbol value6
                                && Name21(value6)
                                && Name22(
                                    value6,
                                    "…37");
                            if (value1.Name29
                                || value1.Name30 ==
                                    Name31.Name32
                                || value1.Name33
                                || (!value1.Name27 && !value7))
                            {
                                Name6(
                                    Name7.Name8,
                                    value3,
                                    value1.Name9,
                                    value2);
                                return;
                            }

                            value1.Name27 = false;
                            value1.Name33 = true;
                            value1.Name28 = true;
                            value1.Name29 = false;
                            return;
                        }

                        if (string.Equals(value2, "…38", StringComparison.Ordinal))
                        {
                            if (!Name4(value1, value3, value2))
                            {
                                return;
                            }

                            Name24[] value8 = Name25(value1);
                            Name26(value1, value2, value3, value8);
                            if (value8.Any(value9 => value9.Name34 == Name35.Name36))
                            {
                                return;
                            }

                            value1.Name28 = false;
                            value1.Name29 = false;
                            value1.Name30 = value1.Name30 == Name31.Name32
                                ? Name31.Name37
                                : value1.Name30;
                            value1.Name38++;
                            value1.Name39 = false;
                            value1.Name40 = false;
                            value1.Name41 = false;
                            foreach (Name42 value10 in Name43.Values)
                            {
                                if (ReferenceEquals(value10.Name44, value1) && !value10.Name45)
                                {
                                    value10.Name45 = true;
                                    value10.Name46 = false;
                                    value10.Name47 = Name31.Name37;
                                }
                            }

                            return;
                        }

                        if (string.Equals(value2, "…39", StringComparison.Ordinal))
                        {
                            if (!Name4(value1, value3, value2))   // <- MUST-NOT-FIRE here
                            {
                                return;
                            }

                            if (!value1.Name48)
                            {
                                Name49(
                                    Name7.Name50,
                                    value3,
                                    value1.Name9 + "…40",
                                    value1.Name9,
                                    value2,
                                    "…41",
                                    "…42");
                                return;
                            }

                            Name24[] value12 = Name25(value1, value3)
                                .Where(value11 => value11.Name51)
                                .ToArray();
                            if (value12.Length != 0)
                            {
                                Name26(value1, "…43", value3, value12);
                                return;
                            }

                            if (value1.Name40)
                            {
                                Name49(
                                    Name7.Name50,
                                    value3,
                                    value1.Name9 + "…44",
                                    value1.Name9,
                                    "…45",
                                    "…46",
                                    "…47");
                                return;
                            }

                            value1.Name39 = false;
                            value1.Name40 = false;
                            value1.Name41 = false;
                            foreach (Name42 value13 in Name43.Values)
                            {
                                if (ReferenceEquals(value13.Name44, value1)
                                    && value13.Name52
                                    && !value13.Name45)
                                {
                                    value13.Name45 = true;
                                    value13.Name46 = false;
                                    value13.Name47 = Name31.Name37;
                                }
                            }
                            return;
                        }

                        if (string.Equals(value2, "…48", StringComparison.Ordinal))
                        {
                            if (value1.Name53 && !value1.Name54)
                            {
                                Name6(Name7.Name55, value3, value1.Name9, value2);
                                return;
                            }

                            if (value1.Name29
                                || value1.Name30 ==
                                    Name31.Name32
                                || value1.Name33
                                || value1.Name27)
                            {
                                Name6(Name7.Name8, value3, value1.Name9, value2);
                                return;
                            }

                            value1.Name33 = true;
                            value1.Name29 = false;
                            value1.Name28 = true;
                            value1.Name39 = false;
                            value1.Name40 = false;
                            value1.Name41 = false;
                            foreach (Name42 value14 in Name43.Values)
                            {
                                if (ReferenceEquals(value14.Name44, value1))
                                {
                                    value14.Name45 = true;
                                }
                            }
                        }
                    }
            // END_CITED
                        private readonly Name64.Name66 Name62 = default!;
                        private readonly Name64.Name10 Name12 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name64.Name65.Name42> Name43 = default!;
                        private global::System.Collections.Generic.HashSet<Name64.Name65.Name1> Name5 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name61 = default!;
                        private bool Name60;
                        private Name64.Name65.Name24[] Name25(Name64.Name65.Name1 value37, global::Microsoft.CodeAnalysis.SyntaxNode? value38 = default) { return default!; }
                                private void Name26(
                        Name1 value19,
                        string value20,
                        SyntaxNode value21,
                        IEnumerable<Name24> value22)
                    {
                        foreach (Name24 value23 in value22)
                        {
                            Name49(
                                Name7.Name50,
                                value21,
                                value19.Name9 + "…1" + value23.Name58,
                                value19.Name9,
                                value20,
                                value23.Name58,
                                Name59(value23.Name34, value20));
                        }
                    }
                        private static string Name59(Name64.Name65.Name35 value39, string value40) { return default!; }
                        private bool Name4(Name64.Name65.Name1 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42, string value43) { return default!; }
                        private bool Name21(global::Microsoft.CodeAnalysis.IFieldSymbol value44) { return default!; }
                        private bool Name22(global::Microsoft.CodeAnalysis.IFieldSymbol value45, string value46) { return default!; }
                        private static string Name17(string value47) { return default!; }
                        private bool Name19(global::Microsoft.CodeAnalysis.ITypeSymbol? value48) { return default!; }
                        private bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value49) { return default!; }
                                private void Name6(DiagnosticDescriptor value15, SyntaxNode value16, params object[] value17) =>
                        Name49(value15, value16, value18: null, value17);
                                private void Name49(
                        DiagnosticDescriptor value24,
                        SyntaxNode value25,
                        string? value18,
                        params object[] value26)
                    {
                        if (Name60)
                        {
                            return;
                        }

                        string value27 = value24.Id + "…1" + value25.SpanStart + "…2" + string.Join("…3", value26);
                        if (!Name61.Add(value27))
                        {
                            return;
                        }

                        FileLinePositionSpan value28 = value25.GetLocation().GetLineSpan();
                        string value30 = value18
                            ?? string.Join("…4", value26.Select(value29 => value29?.ToString() ?? string.Empty));
                        string value32 = string.IsNullOrEmpty(value28.Path)
                            ? value25.SyntaxTree.FilePath is { Length: > 0 } value31 ? value31 : "…5"
                            : value28.Path;
                        ImmutableDictionary<string, string?> value33 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value24.Id)
                            .Add("…7", value30)
                            .Add("…8", value30)
                            .Add("…9", $"{value32}…10{value28.StartLinePosition.Line + 1}…11{value28.StartLinePosition.Character + 1}")
                            .Add("…12", value32)
                            .Add("…13", (value28.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value28.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value24.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value24.Id);
                        Name62.Name63(Diagnostic.Create(
                            value24,
                            value25.GetLocation(),
                            properties: value33,
                            messageArgs: value26));
                    }
                        private unsafe partial class Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name20 { get; }
                            internal global::Microsoft.CodeAnalysis.ITypeSymbol Name3 { get; }
                            internal bool Name54 { get; }
                            internal bool Name53 { get; }
                            internal bool Name28 { get; set; }
                            internal bool Name33 { get; set; }
                            internal bool Name27 { get; set; }
                            internal bool Name48 { get; set; }
                            internal bool Name29 { get; set; }
                            internal bool Name39 { get; set; }
                            internal bool Name40 { get; set; }
                            internal bool Name41 { get; set; }
                            internal int Name38 { get; set; }
                            internal Name64.Name65.Name31 Name30 { get; set; }
                            internal string Name9 { get; }
                        }
                        private unsafe readonly partial struct Name24
                        {
                            internal Name64.Name65.Name35 Name34 { get; }
                            internal string Name58 { get; }
                            internal bool Name51 { get; }
                        }
                        private enum Name31
                        {
                            Name67 = 0,
                            Name37 = 1,
                            Name32 = 2,
                        }
                        private enum Name35
                        {
                            Name68 = 0,
                            Name36 = 1,
                            Name69 = 2,
                            Name70 = 3,
                        }
                        private unsafe partial class Name42
                        {
                            internal Name64.Name65.Name1 Name44 { get; set; }
                            internal bool Name52 { get; set; }
                            internal bool Name45 { get; set; }
                            internal bool Name46 { get; set; }
                            internal Name64.Name65.Name31 Name47 { get; set; }
                        }
                    }
                    private unsafe partial interface Name66
                    {
                        void Name63(global::Microsoft.CodeAnalysis.Diagnostic value50);
                    }
                }
                internal static unsafe partial class Name7
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name55 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name50 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name8 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name23 = Name57(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name57(string value51, string value52, string value53, global::Microsoft.CodeAnalysis.DiagnosticSeverity value54 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value55 = default) { return default!; }
                }
            }

            """";

        private const string Source1146 =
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
            namespace CanonicalCase_1146
            {
                public unsafe partial class Name26 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value28) { }
                    private unsafe partial class Name27 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name15(IInvocationOperation value1, Name1 value2)
                    {
                        SemanticModel value3 = Name2.Name3.GetSemanticModel(value1.Syntax.SyntaxTree);
                        foreach (IArgumentOperation value4 in value1.Arguments)
                        {
                            if (!value4.Value.Syntax.DescendantNodesAndSelf().OfType<AnonymousFunctionExpressionSyntax>().Any())
                            {
                                continue;
                            }

                            foreach (InvocationExpressionSyntax value5 in value4.Value.Syntax
                                .DescendantNodesAndSelf()
                                .OfType<InvocationExpressionSyntax>())
                            {
                                if (value5.Expression is not MemberAccessExpressionSyntax value6)   // <- MUST-NOT-FIRE here
                                {
                                    continue;
                                }

                                string value7 = value6.Name.Identifier.ValueText;
                                if (value7 is not ("…1"
                                    or "…2" or "…3" or "…4" or "…5"))
                                {
                                    continue;
                                }

                                ISymbol? value8 = value3.GetSymbolInfo(value6.Expression, Name2.Name4).Symbol;
                                if (!SymbolEqualityComparer.Default.Equals(value8, value2.Name5))
                                {
                                    continue;
                                }

                                if (string.Equals(value7, "…6", StringComparison.Ordinal))
                                {
                                    Name6(Name7.Name8, value5, value2.Name9, value7);
                                }
                                else if (value2.Name10 && !value2.Name11 && value7 is not ("…7" or "…8"))
                                {
                                    Name6(
                                        Name7.Name12,
                                        value5,
                                        value2.Name9,
                                        value7);
                                }
                                else
                                {
                                    Name13(
                                        value2,
                                        value7,
                                        value5,
                                        Name14(value2));
                                }
                            }
                        }
                    }
            // END_CITED
                        private readonly Name26.Name28 Name2 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name24 = default!;
                        private bool Name23;
                        private Name26.Name27.Name18[] Name14(Name26.Name27.Name1 value29, global::Microsoft.CodeAnalysis.SyntaxNode? value30 = default) { return default!; }
                                private void Name13(
                        Name1 value13,
                        string value14,
                        SyntaxNode value15,
                        IEnumerable<Name18> value16)
                    {
                        foreach (Name18 value17 in value16)
                        {
                            Name16(
                                Name7.Name19,
                                value15,
                                value13.Name9 + "…1" + value17.Name20,
                                value13.Name9,
                                value14,
                                value17.Name20,
                                Name21(value17.Name22, value14));
                        }
                    }
                        private static string Name21(Name26.Name27.Name29 value31, string value32) { return default!; }
                                private void Name6(DiagnosticDescriptor value9, SyntaxNode value10, params object[] value11) =>
                        Name16(value9, value10, value12: null, value11);
                                private void Name16(
                        DiagnosticDescriptor value18,
                        SyntaxNode value19,
                        string? value12,
                        params object[] value20)
                    {
                        if (Name23)
                        {
                            return;
                        }

                        string value21 = value18.Id + "…1" + value19.SpanStart + "…2" + string.Join("…3", value20);
                        if (!Name24.Add(value21))
                        {
                            return;
                        }

                        FileLinePositionSpan value22 = value19.GetLocation().GetLineSpan();
                        string value24 = value12
                            ?? string.Join("…4", value20.Select(value23 => value23?.ToString() ?? string.Empty));
                        string value26 = string.IsNullOrEmpty(value22.Path)
                            ? value19.SyntaxTree.FilePath is { Length: > 0 } value25 ? value25 : "…5"
                            : value22.Path;
                        ImmutableDictionary<string, string?> value27 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value18.Id)
                            .Add("…7", value24)
                            .Add("…8", value24)
                            .Add("…9", $"{value26}…10{value22.StartLinePosition.Line + 1}…11{value22.StartLinePosition.Character + 1}")
                            .Add("…12", value26)
                            .Add("…13", (value22.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value22.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value18.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value18.Id);
                        Name2.Name25(Diagnostic.Create(
                            value18,
                            value19.GetLocation(),
                            properties: value27,
                            messageArgs: value20));
                    }
                        private unsafe partial class Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; }
                            internal bool Name11 { get; }
                            internal bool Name10 { get; }
                            internal string Name9 { get; }
                        }
                        private unsafe readonly partial struct Name18
                        {
                            internal Name26.Name27.Name29 Name22 { get; }
                            internal string Name20 { get; }
                        }
                        private enum Name29
                        {
                            Name30 = 0,
                            Name31 = 1,
                            Name32 = 2,
                            Name33 = 3,
                        }
                    }
                    private unsafe partial interface Name28
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name3 { get; }
                        global::System.Threading.CancellationToken Name4 { get; }
                        void Name25(global::Microsoft.CodeAnalysis.Diagnostic value33);
                    }
                }
                internal static unsafe partial class Name7
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name12 = Name17(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name19 = Name17(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name8 = Name17(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name17(string value34, string value35, string value36, global::Microsoft.CodeAnalysis.DiagnosticSeverity value37 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value38 = default) { return default!; }
                }
            }

            """";

        private const string Source1147 =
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
            namespace CanonicalCase_1147
            {
                public unsafe partial class Name26 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value28) { }
                    private unsafe partial class Name27 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name15(IInvocationOperation value1, Name1 value2)
                    {
                        SemanticModel value3 = Name2.Name3.GetSemanticModel(value1.Syntax.SyntaxTree);
                        foreach (IArgumentOperation value4 in value1.Arguments)
                        {
                            if (!value4.Value.Syntax.DescendantNodesAndSelf().OfType<AnonymousFunctionExpressionSyntax>().Any())
                            {
                                continue;
                            }

                            foreach (InvocationExpressionSyntax value5 in value4.Value.Syntax
                                .DescendantNodesAndSelf()
                                .OfType<InvocationExpressionSyntax>())
                            {
                                if (value5.Expression is not MemberAccessExpressionSyntax value6)
                                {
                                    continue;
                                }

                                string value7 = value6.Name.Identifier.ValueText;
                                if (value7 is not ("…1"   // <- MUST-NOT-FIRE here
                                    or "…2" or "…3" or "…4" or "…5"))
                                {
                                    continue;
                                }

                                ISymbol? value8 = value3.GetSymbolInfo(value6.Expression, Name2.Name4).Symbol;
                                if (!SymbolEqualityComparer.Default.Equals(value8, value2.Name5))
                                {
                                    continue;
                                }

                                if (string.Equals(value7, "…6", StringComparison.Ordinal))
                                {
                                    Name6(Name7.Name8, value5, value2.Name9, value7);
                                }
                                else if (value2.Name10 && !value2.Name11 && value7 is not ("…7" or "…8"))
                                {
                                    Name6(
                                        Name7.Name12,
                                        value5,
                                        value2.Name9,
                                        value7);
                                }
                                else
                                {
                                    Name13(
                                        value2,
                                        value7,
                                        value5,
                                        Name14(value2));
                                }
                            }
                        }
                    }
            // END_CITED
                        private readonly Name26.Name28 Name2 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name24 = default!;
                        private bool Name23;
                        private Name26.Name27.Name18[] Name14(Name26.Name27.Name1 value29, global::Microsoft.CodeAnalysis.SyntaxNode? value30 = default) { return default!; }
                                private void Name13(
                        Name1 value13,
                        string value14,
                        SyntaxNode value15,
                        IEnumerable<Name18> value16)
                    {
                        foreach (Name18 value17 in value16)
                        {
                            Name16(
                                Name7.Name19,
                                value15,
                                value13.Name9 + "…1" + value17.Name20,
                                value13.Name9,
                                value14,
                                value17.Name20,
                                Name21(value17.Name22, value14));
                        }
                    }
                        private static string Name21(Name26.Name27.Name29 value31, string value32) { return default!; }
                                private void Name6(DiagnosticDescriptor value9, SyntaxNode value10, params object[] value11) =>
                        Name16(value9, value10, value12: null, value11);
                                private void Name16(
                        DiagnosticDescriptor value18,
                        SyntaxNode value19,
                        string? value12,
                        params object[] value20)
                    {
                        if (Name23)
                        {
                            return;
                        }

                        string value21 = value18.Id + "…1" + value19.SpanStart + "…2" + string.Join("…3", value20);
                        if (!Name24.Add(value21))
                        {
                            return;
                        }

                        FileLinePositionSpan value22 = value19.GetLocation().GetLineSpan();
                        string value24 = value12
                            ?? string.Join("…4", value20.Select(value23 => value23?.ToString() ?? string.Empty));
                        string value26 = string.IsNullOrEmpty(value22.Path)
                            ? value19.SyntaxTree.FilePath is { Length: > 0 } value25 ? value25 : "…5"
                            : value22.Path;
                        ImmutableDictionary<string, string?> value27 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value18.Id)
                            .Add("…7", value24)
                            .Add("…8", value24)
                            .Add("…9", $"{value26}…10{value22.StartLinePosition.Line + 1}…11{value22.StartLinePosition.Character + 1}")
                            .Add("…12", value26)
                            .Add("…13", (value22.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value22.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value18.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value18.Id);
                        Name2.Name25(Diagnostic.Create(
                            value18,
                            value19.GetLocation(),
                            properties: value27,
                            messageArgs: value20));
                    }
                        private unsafe partial class Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; }
                            internal bool Name11 { get; }
                            internal bool Name10 { get; }
                            internal string Name9 { get; }
                        }
                        private unsafe readonly partial struct Name18
                        {
                            internal Name26.Name27.Name29 Name22 { get; }
                            internal string Name20 { get; }
                        }
                        private enum Name29
                        {
                            Name30 = 0,
                            Name31 = 1,
                            Name32 = 2,
                            Name33 = 3,
                        }
                    }
                    private unsafe partial interface Name28
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name3 { get; }
                        global::System.Threading.CancellationToken Name4 { get; }
                        void Name25(global::Microsoft.CodeAnalysis.Diagnostic value33);
                    }
                }
                internal static unsafe partial class Name7
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name12 = Name17(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name19 = Name17(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name8 = Name17(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name17(string value34, string value35, string value36, global::Microsoft.CodeAnalysis.DiagnosticSeverity value37 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value38 = default) { return default!; }
                }
            }

            """";

        private const string Source1148 =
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
            namespace CanonicalCase_1148
            {
                public unsafe partial class Name26 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value28) { }
                    private unsafe partial class Name27 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name15(IInvocationOperation value1, Name1 value2)
                    {
                        SemanticModel value3 = Name2.Name3.GetSemanticModel(value1.Syntax.SyntaxTree);
                        foreach (IArgumentOperation value4 in value1.Arguments)
                        {
                            if (!value4.Value.Syntax.DescendantNodesAndSelf().OfType<AnonymousFunctionExpressionSyntax>().Any())
                            {
                                continue;
                            }

                            foreach (InvocationExpressionSyntax value5 in value4.Value.Syntax
                                .DescendantNodesAndSelf()
                                .OfType<InvocationExpressionSyntax>())
                            {
                                if (value5.Expression is not MemberAccessExpressionSyntax value6)
                                {
                                    continue;
                                }

                                string value7 = value6.Name.Identifier.ValueText;
                                if (value7 is not ("…1"
                                    or "…2" or "…3" or "…4" or "…5"))
                                {
                                    continue;
                                }

                                ISymbol? value8 = value3.GetSymbolInfo(value6.Expression, Name2.Name4).Symbol;
                                if (!SymbolEqualityComparer.Default.Equals(value8, value2.Name5))   // <- MUST-NOT-FIRE here
                                {
                                    continue;
                                }

                                if (string.Equals(value7, "…6", StringComparison.Ordinal))
                                {
                                    Name6(Name7.Name8, value5, value2.Name9, value7);
                                }
                                else if (value2.Name10 && !value2.Name11 && value7 is not ("…7" or "…8"))
                                {
                                    Name6(
                                        Name7.Name12,
                                        value5,
                                        value2.Name9,
                                        value7);
                                }
                                else
                                {
                                    Name13(
                                        value2,
                                        value7,
                                        value5,
                                        Name14(value2));
                                }
                            }
                        }
                    }
            // END_CITED
                        private readonly Name26.Name28 Name2 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name24 = default!;
                        private bool Name23;
                        private Name26.Name27.Name18[] Name14(Name26.Name27.Name1 value29, global::Microsoft.CodeAnalysis.SyntaxNode? value30 = default) { return default!; }
                                private void Name13(
                        Name1 value13,
                        string value14,
                        SyntaxNode value15,
                        IEnumerable<Name18> value16)
                    {
                        foreach (Name18 value17 in value16)
                        {
                            Name16(
                                Name7.Name19,
                                value15,
                                value13.Name9 + "…1" + value17.Name20,
                                value13.Name9,
                                value14,
                                value17.Name20,
                                Name21(value17.Name22, value14));
                        }
                    }
                        private static string Name21(Name26.Name27.Name29 value31, string value32) { return default!; }
                                private void Name6(DiagnosticDescriptor value9, SyntaxNode value10, params object[] value11) =>
                        Name16(value9, value10, value12: null, value11);
                                private void Name16(
                        DiagnosticDescriptor value18,
                        SyntaxNode value19,
                        string? value12,
                        params object[] value20)
                    {
                        if (Name23)
                        {
                            return;
                        }

                        string value21 = value18.Id + "…1" + value19.SpanStart + "…2" + string.Join("…3", value20);
                        if (!Name24.Add(value21))
                        {
                            return;
                        }

                        FileLinePositionSpan value22 = value19.GetLocation().GetLineSpan();
                        string value24 = value12
                            ?? string.Join("…4", value20.Select(value23 => value23?.ToString() ?? string.Empty));
                        string value26 = string.IsNullOrEmpty(value22.Path)
                            ? value19.SyntaxTree.FilePath is { Length: > 0 } value25 ? value25 : "…5"
                            : value22.Path;
                        ImmutableDictionary<string, string?> value27 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value18.Id)
                            .Add("…7", value24)
                            .Add("…8", value24)
                            .Add("…9", $"{value26}…10{value22.StartLinePosition.Line + 1}…11{value22.StartLinePosition.Character + 1}")
                            .Add("…12", value26)
                            .Add("…13", (value22.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value22.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value18.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value18.Id);
                        Name2.Name25(Diagnostic.Create(
                            value18,
                            value19.GetLocation(),
                            properties: value27,
                            messageArgs: value20));
                    }
                        private unsafe partial class Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; }
                            internal bool Name11 { get; }
                            internal bool Name10 { get; }
                            internal string Name9 { get; }
                        }
                        private unsafe readonly partial struct Name18
                        {
                            internal Name26.Name27.Name29 Name22 { get; }
                            internal string Name20 { get; }
                        }
                        private enum Name29
                        {
                            Name30 = 0,
                            Name31 = 1,
                            Name32 = 2,
                            Name33 = 3,
                        }
                    }
                    private unsafe partial interface Name28
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name3 { get; }
                        global::System.Threading.CancellationToken Name4 { get; }
                        void Name25(global::Microsoft.CodeAnalysis.Diagnostic value33);
                    }
                }
                internal static unsafe partial class Name7
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name12 = Name17(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name19 = Name17(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name8 = Name17(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name17(string value34, string value35, string value36, global::Microsoft.CodeAnalysis.DiagnosticSeverity value37 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value38 = default) { return default!; }
                }
            }

            """";

        private const string Source1149 =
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
            namespace CanonicalCase_1149
            {
                public unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name13 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static void Name11(
                        Name1 value1,
                        Name2 value2,
                        string value3)
                    {
                        if (value1.Name3.Name4 || value1.Name3.Name5 is null || value1.Name6)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        value1.Name3.Name7.Add(new Name8(
                            value1.Name9,
                            value1.Name10,
                            value2,
                            value3));
                    }
            // END_CITED
                        private unsafe partial class Name1
                        {
                            internal Name12.Name13.Name14 Name3 { get; set; }
                            internal int Name9 { get; set; }
                            internal bool Name6 { get; set; }
                            internal Name12.Name13.Name15 Name10 { get; set; }
                        }
                        private unsafe partial class Name14
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; } = OpaqueStub.Value<global::Microsoft.CodeAnalysis.ISymbol?>();
                            internal bool Name4 { get; } = OpaqueStub.Value<bool>();
                            internal global::System.Collections.Generic.List<Name12.Name13.Name8> Name7 { get; set; } = new();
                        }
                        private static class OpaqueStub { internal static extern T Value<T>(); }
                        private enum Name15
                        {
                            Name16 = 0,
                            Name17 = 1,
                            Name18 = 2,
                        }
                        private enum Name2
                        {
                            Name19 = 0,
                            Name20 = 1,
                            Name21 = 2,
                            Name22 = 3,
                        }
                        private unsafe partial class Name8
                        {
                            internal Name8(int value5, Name12.Name13.Name15 value6, Name12.Name13.Name2 value7, string value8) { }
                        }
                    }
                }
            }

            """";

        private const string Source1150 =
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
            namespace CanonicalCase_1150
            {
                public unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    private unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name6(IFieldSymbol value1)
                    {
                        foreach (SyntaxReference value2 in
                            value1.DeclaringSyntaxReferences)
                        {
                            if (value2.GetSyntax(Name1.Name2)   // <- MUST-NOT-FIRE here
                                    is not VariableDeclaratorSyntax
                                    {
                                        Initializer.Value: ExpressionSyntax value3
                                    })
                            {
                                continue;
                            }

                            SemanticModel value4 = Name1.Name3
                                .GetSemanticModel(value3.SyntaxTree);
                            if (Name4(value4.GetOperation(
                                    value3,
                                    Name1.Name2))
                                    is IObjectCreationOperation value5
                                && Name5(value5.Type))
                            {
                                return true;
                            }
                        }

                        return false;
                    }
            // END_CITED
                        private readonly Name7.Name9 Name1 = default!;
                        private static global::Microsoft.CodeAnalysis.IOperation? Name4(global::Microsoft.CodeAnalysis.IOperation? value7) { return default!; }
                        private bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value8) { return default!; }
                    }
                    private unsafe partial interface Name9
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name3 { get; }
                        global::System.Threading.CancellationToken Name2 { get; }
                    }
                }
            }

            """";

        private const string Source1151 =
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
            namespace CanonicalCase_1151
            {
                public unsafe partial class Name9 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value27) { }
                    private unsafe partial class Name10 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name8(
                        IMethodSymbol value1,
                        IFieldSymbol value2,
                        HashSet<ISymbol> value3,
                        bool? value4 = null)
                    {
                        if (!value3.Add(value1) || value1.DeclaringSyntaxReferences.Length == 0)
                        {
                            return false;
                        }

                        try
                        {
                            SyntaxNode value5 = value1.DeclaringSyntaxReferences[0].GetSyntax(Name1.Name2);
                            SemanticModel value6 = Name1.Name3.GetSemanticModel(value5.SyntaxTree);
                            if (value6.GetOperation(value5, Name1.Name2) is not IMethodBodyOperation value7)
                            {
                                return false;
                            }

                            ControlFlowGraph value8 = ControlFlowGraph.Create(value7, Name1.Name2);
                            BasicBlock value9 = value8.Blocks[0];
                            Dictionary<BasicBlock, bool> value10 = new();
                            Dictionary<BasicBlock, bool> value11 = new();
                            Queue<BasicBlock> value12 = new([value9]);

                            while (value12.Count != 0)
                            {
                                Name1.Name2.ThrowIfCancellationRequested();
                                BasicBlock value13 = value12.Dequeue();
                                bool value14;
                                if (value13 == value9)
                                {
                                    value14 = false;
                                }
                                else
                                {
                                    bool[] value17 = value13.Predecessors
                                        .Where(value15 => value15.Source is not null
                                            && value11.ContainsKey(value15.Source)
                                            && Name4(value8, value15.Source!, value1, value4).Contains(value13))
                                        .Select(value16 => Name5(
                                            value8,
                                            value16.Source!,
                                            value13,
                                            value11[value16.Source!]
                                                || Name6(
                                                    value16.Source!,
                                                    value13,
                                                    value2),
                                            value2,
                                            value3,
                                            value1,
                                            value4))
                                        .ToArray();
                                    if (value17.Length == 0)   // <- MUST-NOT-FIRE here
                                    {
                                        continue;
                                    }

                                    value14 = value17.All(value18 => value18);
                                }

                                if (value10.TryGetValue(value13, out bool value19) && value19 == value14)
                                {
                                    continue;
                                }

                                value10[value13] = value14;
                                bool value20 = value14 || Name7(value13, value2, value3);
                                bool value22 = !value11.TryGetValue(value13, out bool value21) || value21 != value20;
                                value11[value13] = value20;
                                if (value22)
                                {
                                    foreach (BasicBlock value23 in Name4(value8, value13, value1, value4))
                                    {
                                        value12.Enqueue(value23);
                                    }
                                }
                            }

                            return value8.Blocks
                                .Where(value24 => value24.Kind == BasicBlockKind.Exit && value11.ContainsKey(value24))
                                .Select(value25 => value11[value25])
                                .All(value26 => value26);
                        }
                        finally
                        {
                            value3.Remove(value1);
                        }
                    }
            // END_CITED
                        private readonly Name9.Name11 Name1 = default!;
                        private bool Name5(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value28, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value29, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value30, bool value31, global::Microsoft.CodeAnalysis.IFieldSymbol value32, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> value33, global::Microsoft.CodeAnalysis.IMethodSymbol value34, bool? value35) { return default!; }
                        private bool Name7(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value36, global::Microsoft.CodeAnalysis.IFieldSymbol value37, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> value38) { return default!; }
                        private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock> Name4(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value39, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value40, global::Microsoft.CodeAnalysis.IMethodSymbol value41, bool? value42) { return default!; }
                        private bool Name6(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value43, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value44, global::Microsoft.CodeAnalysis.IFieldSymbol value45) { return default!; }
                    }
                    private unsafe partial interface Name11
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name3 { get; }
                        global::System.Threading.CancellationToken Name2 { get; }
                    }
                }
            }

            """";

        private const string Source1152 =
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
            namespace CanonicalCase_1152
            {
                public unsafe partial class Name9 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value27) { }
                    private unsafe partial class Name10 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name8(
                        IMethodSymbol value1,
                        IFieldSymbol value2,
                        HashSet<ISymbol> value3,
                        bool? value4 = null)
                    {
                        if (!value3.Add(value1) || value1.DeclaringSyntaxReferences.Length == 0)
                        {
                            return false;
                        }

                        try
                        {
                            SyntaxNode value5 = value1.DeclaringSyntaxReferences[0].GetSyntax(Name1.Name2);
                            SemanticModel value6 = Name1.Name3.GetSemanticModel(value5.SyntaxTree);
                            if (value6.GetOperation(value5, Name1.Name2) is not IMethodBodyOperation value7)
                            {
                                return false;
                            }

                            ControlFlowGraph value8 = ControlFlowGraph.Create(value7, Name1.Name2);
                            BasicBlock value9 = value8.Blocks[0];
                            Dictionary<BasicBlock, bool> value10 = new();
                            Dictionary<BasicBlock, bool> value11 = new();
                            Queue<BasicBlock> value12 = new([value9]);

                            while (value12.Count != 0)
                            {
                                Name1.Name2.ThrowIfCancellationRequested();
                                BasicBlock value13 = value12.Dequeue();
                                bool value14;
                                if (value13 == value9)
                                {
                                    value14 = false;
                                }
                                else
                                {
                                    bool[] value17 = value13.Predecessors
                                        .Where(value15 => value15.Source is not null
                                            && value11.ContainsKey(value15.Source)
                                            && Name4(value8, value15.Source!, value1, value4).Contains(value13))
                                        .Select(value16 => Name5(
                                            value8,
                                            value16.Source!,
                                            value13,
                                            value11[value16.Source!]
                                                || Name6(
                                                    value16.Source!,
                                                    value13,
                                                    value2),
                                            value2,
                                            value3,
                                            value1,
                                            value4))
                                        .ToArray();
                                    if (value17.Length == 0)
                                    {
                                        continue;
                                    }

                                    value14 = value17.All(value18 => value18);
                                }

                                if (value10.TryGetValue(value13, out bool value19) && value19 == value14)   // <- MUST-NOT-FIRE here
                                {
                                    continue;
                                }

                                value10[value13] = value14;
                                bool value20 = value14 || Name7(value13, value2, value3);
                                bool value22 = !value11.TryGetValue(value13, out bool value21) || value21 != value20;
                                value11[value13] = value20;
                                if (value22)
                                {
                                    foreach (BasicBlock value23 in Name4(value8, value13, value1, value4))
                                    {
                                        value12.Enqueue(value23);
                                    }
                                }
                            }

                            return value8.Blocks
                                .Where(value24 => value24.Kind == BasicBlockKind.Exit && value11.ContainsKey(value24))
                                .Select(value25 => value11[value25])
                                .All(value26 => value26);
                        }
                        finally
                        {
                            value3.Remove(value1);
                        }
                    }
            // END_CITED
                        private readonly Name9.Name11 Name1 = default!;
                        private bool Name5(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value28, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value29, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value30, bool value31, global::Microsoft.CodeAnalysis.IFieldSymbol value32, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> value33, global::Microsoft.CodeAnalysis.IMethodSymbol value34, bool? value35) { return default!; }
                        private bool Name7(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value36, global::Microsoft.CodeAnalysis.IFieldSymbol value37, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> value38) { return default!; }
                        private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock> Name4(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value39, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value40, global::Microsoft.CodeAnalysis.IMethodSymbol value41, bool? value42) { return default!; }
                        private bool Name6(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value43, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value44, global::Microsoft.CodeAnalysis.IFieldSymbol value45) { return default!; }
                    }
                    private unsafe partial interface Name11
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name3 { get; }
                        global::System.Threading.CancellationToken Name2 { get; }
                    }
                }
            }

            """";

        private const string Source1153 =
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
            namespace CanonicalCase_1153
            {
                public unsafe partial class Name5 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value15) { }
                    private unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name4(
                        ControlFlowGraph value1,
                        BasicBlock value2,
                        BasicBlock value3,
                        bool value4,
                        IFieldSymbol value5,
                        HashSet<ISymbol> value6,
                        IMethodSymbol value7,
                        bool? value8)
                    {
                        foreach (ControlFlowRegion value10 in value1.Root.NestedRegions
                            .SelectMany(Name1)
                            .Where(value9 => value9.Kind == ControlFlowRegionKind.TryAndFinally))
                        {
                            ControlFlowRegion? value12 = value10.NestedRegions.FirstOrDefault(value11 => value11.Kind == ControlFlowRegionKind.Try);
                            ControlFlowRegion? value14 = value10.NestedRegions.FirstOrDefault(value13 => value13.Kind == ControlFlowRegionKind.Finally);
                            if (value12 is null || value14 is null   // <- MUST-NOT-FIRE here
                                || !Name2(value12, value2.Ordinal)
                                || Name2(value10, value3.Ordinal))
                            {
                                continue;
                            }

                            value4 |= Name3(value1, value14, value5, value6, value7, value8);
                        }

                        return value4;
                    }
            // END_CITED
                        private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion> Name1(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value16) { return default!; }
                        private static bool Name2(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value17, int value18) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value19, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value20, global::Microsoft.CodeAnalysis.IFieldSymbol value21, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> value22, global::Microsoft.CodeAnalysis.IMethodSymbol value23, bool? value24) { return default!; }
                    }
                }
            }

            """";

        private const string Source1154 =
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
            namespace CanonicalCase_1154
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name10(
                        IParameterReferenceOperation value1,
                        SyntaxNode value2)
                    {
                        for (IOperation? value3 = value1.Parent;
                            value3 is not null;
                            value3 = value3.Parent)
                        {
                            if (value3.Syntax == value2)   // <- MUST-NOT-FIRE here
                            {
                                break;
                            }

                            if (value3 is IAnonymousFunctionOperation
                                or ILocalFunctionOperation)
                            {
                                return false;
                            }
                        }

                        IOperation value4 = Name1(value1);

                        if (value4.Parent is IInvocationOperation value5
                            && ReferenceEquals(Name2(value5.Instance), value1))
                        {
                            return Name3(value5);
                        }

                        if (value4.Parent is not IArgumentOperation value6)
                        {
                            return false;
                        }

                        if (value6.Parent is IObjectCreationOperation value7
                            && Name4.Name5(value7.Type, Name6.Name7))
                        {
                            return true;
                        }

                        if (value6.Parent is not IInvocationOperation value8)
                        {
                            return false;
                        }

                        return Name8(value8, value6)
                            || Name9(
                                value8.TargetMethod,
                                value6.Parameter);
                    }
            // END_CITED
                        private readonly Name11.Name4 Name6 = default!;
                        private bool Name9(global::Microsoft.CodeAnalysis.IMethodSymbol value10, global::Microsoft.CodeAnalysis.IParameterSymbol? value11) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value12) { return default!; }
                        private static bool Name8(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value13, global::Microsoft.CodeAnalysis.Operations.IArgumentOperation value14) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation Name1(global::Microsoft.CodeAnalysis.IOperation value15) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name2(global::Microsoft.CodeAnalysis.IOperation? value16) { return default!; }
                    }
                    internal unsafe partial class Name4
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name7 { get; }
                        internal static bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value17, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value18) { return default!; }
                    }
                }
            }

            """";

        private const string Source1155 =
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
            namespace CanonicalCase_1155
            {
                public unsafe partial class Name19 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value35) { }
                    private unsafe partial class Name20 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private string? Name15(IMethodSymbol value1, IParameterSymbol value2)
                    {
                        if (value1.DeclaringSyntaxReferences.Length != 1)
                        {
                            return null;
                        }

                        SyntaxNode value3 = value1.DeclaringSyntaxReferences[0].GetSyntax(Name1.Name2);
                        if (value3.DescendantNodes().OfType<CatchClauseSyntax>().Any())
                        {
                            return null;
                        }

                        SemanticModel value4 = Name1.Name3.GetSemanticModel(value3.SyntaxTree);
                        if (value4.GetOperation(value3, Name1.Name2) is not IMethodBodyOperation value5)
                        {
                            return null;
                        }

                        ControlFlowGraph value6;
                        try
                        {
                            value6 = ControlFlowGraph.Create(value5, Name1.Name2);
                        }
                        catch (ArgumentException)
                        {
                            return null;
                        }

                        BasicBlock value7 = value6.Blocks[0];
                        Dictionary<BasicBlock, Name4> value8 = new();
                        Dictionary<BasicBlock, Name4> value9 = new();
                        Queue<BasicBlock> value10 = new([value7]);
                        while (value10.Count != 0)
                        {
                            Name1.Name2.ThrowIfCancellationRequested();
                            BasicBlock value11 = value10.Dequeue();
                            Name4 value12;
                            if (value11 == value7)
                            {
                                value12 = new();
                            }
                            else
                            {
                                Name4[] value15 = value11.Predecessors
                                    .Where(value13 => value13.Source is not null && value9.ContainsKey(value13.Source))
                                    .Select(value14 => value9[value14.Source!])
                                    .ToArray();
                                if (value15.Length == 0)   // <- MUST-NOT-FIRE here
                                {
                                    continue;
                                }

                                value12 = Name4.Name5(value15);
                            }

                            if (value8.TryGetValue(value11, out Name4? value16)
                                && value16.Name6(value12))
                            {
                                continue;
                            }

                            value8[value11] = value12.Name7();
                            Name4 value17 = value12.Name7();
                            Name8 value18 = new(value2, Name9);
                            foreach (IOperation value19 in value11.Operations)
                            {
                                value18.Visit(value19);
                            }

                            if (value11.BranchValue is not null)
                            {
                                value18.Visit(value11.BranchValue);
                            }

                            if (value18.Name10)
                            {
                                value17.Name11 = true;
                            }

                            foreach (string value20 in value18.Name12)
                            {
                                if (value17.Name11 || value17.Name13 is not null)
                                {
                                    value17.Name11 = true;
                                }
                                else
                                {
                                    value17.Name13 = value20;
                                }
                            }

                            bool value22 = !value9.TryGetValue(value11, out Name4? value21)
                                || !value21.Name6(value17);
                            value9[value11] = value17;
                            if (value22)
                            {
                                foreach (BasicBlock value23 in Name14(value6, value11))
                                {
                                    value10.Enqueue(value23);
                                }
                            }
                        }

                        Name4[] value26 = value6.Blocks
                            .Where(value24 => value24.Kind == BasicBlockKind.Exit && value9.ContainsKey(value24))
                            .Select(value25 => value9[value25])
                            .ToArray();
                        if (value26.Length == 0 || value26.Any(static value27 => value27.Name11 || value27.Name13 is null))
                        {
                            return null;
                        }

                        string? value28 = value26[0].Name13;
                        return value26.All(value29 => string.Equals(value29.Name13, value28, StringComparison.Ordinal))
                            ? value28
                            : null;
                    }
            // END_CITED
                        private readonly Name19.Name21 Name1 = default!;
                        private readonly Name19.Name22 Name16 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name18 = default!;
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock[] Name14(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value36, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value37) { return default!; }
                                private string? Name9(IMethodSymbol value30, IParameterSymbol? value31)
                    {
                        if (value31 is null || !value30.ReturnsVoid || value30.DeclaringSyntaxReferences.Length != 1)
                        {
                            return null;
                        }

                        string value32 = value30.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat) + "…1" + value31.Name;
                        if (Name16.Name17.TryGetValue(value32, out string? value33))
                        {
                            return value33;
                        }

                        if (!Name18.Add(value32))
                        {
                            return null;
                        }

                        try
                        {
                            string? value34 = Name15(value30, value31);
                            Name16.Name17[value32] = value34;
                            return value34;
                        }
                        finally
                        {
                            Name18.Remove(value32);
                        }
                    }
                        private unsafe partial class Name4
                        {
                            internal string? Name13 { get; set; }
                            internal bool Name11 { get; set; }
                            internal Name19.Name20.Name4 Name7() { return default!; }
                            internal bool Name6(Name19.Name20.Name4 value38) { return default!; }
                            internal static Name19.Name20.Name4 Name5(global::System.Collections.Generic.IEnumerable<Name19.Name20.Name4> value39) { return default!; }
                            public Name4() { }
                        }
                        private unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                        {
                            public Name8(global::Microsoft.CodeAnalysis.IParameterSymbol value40, global::System.Func<global::Microsoft.CodeAnalysis.IMethodSymbol, global::Microsoft.CodeAnalysis.IParameterSymbol?, string?> value41) { }
                            internal bool Name10 { get; set; }
                            internal global::System.Collections.Generic.List<string> Name12 { get; }
                        }
                    }
                    private unsafe partial interface Name21
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name3 { get; }
                        global::System.Threading.CancellationToken Name2 { get; }
                    }
                    internal unsafe partial class Name22
                    {
                        internal global::System.Collections.Concurrent.ConcurrentDictionary<string, string?> Name17 { get; }
                    }
                }
            }

            """";

        private const string Source1156 =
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
            namespace CanonicalCase_1156
            {
                public unsafe partial class Name19 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value35) { }
                    private unsafe partial class Name20 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private string? Name15(IMethodSymbol value1, IParameterSymbol value2)
                    {
                        if (value1.DeclaringSyntaxReferences.Length != 1)
                        {
                            return null;
                        }

                        SyntaxNode value3 = value1.DeclaringSyntaxReferences[0].GetSyntax(Name1.Name2);
                        if (value3.DescendantNodes().OfType<CatchClauseSyntax>().Any())
                        {
                            return null;
                        }

                        SemanticModel value4 = Name1.Name3.GetSemanticModel(value3.SyntaxTree);
                        if (value4.GetOperation(value3, Name1.Name2) is not IMethodBodyOperation value5)
                        {
                            return null;
                        }

                        ControlFlowGraph value6;
                        try
                        {
                            value6 = ControlFlowGraph.Create(value5, Name1.Name2);
                        }
                        catch (ArgumentException)
                        {
                            return null;
                        }

                        BasicBlock value7 = value6.Blocks[0];
                        Dictionary<BasicBlock, Name4> value8 = new();
                        Dictionary<BasicBlock, Name4> value9 = new();
                        Queue<BasicBlock> value10 = new([value7]);
                        while (value10.Count != 0)
                        {
                            Name1.Name2.ThrowIfCancellationRequested();
                            BasicBlock value11 = value10.Dequeue();
                            Name4 value12;
                            if (value11 == value7)
                            {
                                value12 = new();
                            }
                            else
                            {
                                Name4[] value15 = value11.Predecessors
                                    .Where(value13 => value13.Source is not null && value9.ContainsKey(value13.Source))
                                    .Select(value14 => value9[value14.Source!])
                                    .ToArray();
                                if (value15.Length == 0)
                                {
                                    continue;
                                }

                                value12 = Name4.Name5(value15);
                            }

                            if (value8.TryGetValue(value11, out Name4? value16)   // <- MUST-NOT-FIRE here
                                && value16.Name6(value12))
                            {
                                continue;
                            }

                            value8[value11] = value12.Name7();
                            Name4 value17 = value12.Name7();
                            Name8 value18 = new(value2, Name9);
                            foreach (IOperation value19 in value11.Operations)
                            {
                                value18.Visit(value19);
                            }

                            if (value11.BranchValue is not null)
                            {
                                value18.Visit(value11.BranchValue);
                            }

                            if (value18.Name10)
                            {
                                value17.Name11 = true;
                            }

                            foreach (string value20 in value18.Name12)
                            {
                                if (value17.Name11 || value17.Name13 is not null)
                                {
                                    value17.Name11 = true;
                                }
                                else
                                {
                                    value17.Name13 = value20;
                                }
                            }

                            bool value22 = !value9.TryGetValue(value11, out Name4? value21)
                                || !value21.Name6(value17);
                            value9[value11] = value17;
                            if (value22)
                            {
                                foreach (BasicBlock value23 in Name14(value6, value11))
                                {
                                    value10.Enqueue(value23);
                                }
                            }
                        }

                        Name4[] value26 = value6.Blocks
                            .Where(value24 => value24.Kind == BasicBlockKind.Exit && value9.ContainsKey(value24))
                            .Select(value25 => value9[value25])
                            .ToArray();
                        if (value26.Length == 0 || value26.Any(static value27 => value27.Name11 || value27.Name13 is null))
                        {
                            return null;
                        }

                        string? value28 = value26[0].Name13;
                        return value26.All(value29 => string.Equals(value29.Name13, value28, StringComparison.Ordinal))
                            ? value28
                            : null;
                    }
            // END_CITED
                        private readonly Name19.Name21 Name1 = default!;
                        private readonly Name19.Name22 Name16 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name18 = default!;
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock[] Name14(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value36, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value37) { return default!; }
                                private string? Name9(IMethodSymbol value30, IParameterSymbol? value31)
                    {
                        if (value31 is null || !value30.ReturnsVoid || value30.DeclaringSyntaxReferences.Length != 1)
                        {
                            return null;
                        }

                        string value32 = value30.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat) + "…1" + value31.Name;
                        if (Name16.Name17.TryGetValue(value32, out string? value33))
                        {
                            return value33;
                        }

                        if (!Name18.Add(value32))
                        {
                            return null;
                        }

                        try
                        {
                            string? value34 = Name15(value30, value31);
                            Name16.Name17[value32] = value34;
                            return value34;
                        }
                        finally
                        {
                            Name18.Remove(value32);
                        }
                    }
                        private unsafe partial class Name4
                        {
                            internal string? Name13 { get; set; }
                            internal bool Name11 { get; set; }
                            internal Name19.Name20.Name4 Name7() { return default!; }
                            internal bool Name6(Name19.Name20.Name4 value38) { return default!; }
                            internal static Name19.Name20.Name4 Name5(global::System.Collections.Generic.IEnumerable<Name19.Name20.Name4> value39) { return default!; }
                            public Name4() { }
                        }
                        private unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                        {
                            public Name8(global::Microsoft.CodeAnalysis.IParameterSymbol value40, global::System.Func<global::Microsoft.CodeAnalysis.IMethodSymbol, global::Microsoft.CodeAnalysis.IParameterSymbol?, string?> value41) { }
                            internal bool Name10 { get; set; }
                            internal global::System.Collections.Generic.List<string> Name12 { get; }
                        }
                    }
                    private unsafe partial interface Name21
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name3 { get; }
                        global::System.Threading.CancellationToken Name2 { get; }
                    }
                    internal unsafe partial class Name22
                    {
                        internal global::System.Collections.Concurrent.ConcurrentDictionary<string, string?> Name17 { get; }
                    }
                }
            }

            """";

        private const string Source1157 =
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
            namespace CanonicalCase_1157
            {
                public unsafe partial class Name4 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    private unsafe partial class Name5 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
                        private static bool Name1(global::Microsoft.CodeAnalysis.IOperation? value7, global::Microsoft.CodeAnalysis.IParameterSymbol value8) { return default!; }
                        private static bool Name2(global::Microsoft.CodeAnalysis.IOperation? value9, global::Microsoft.CodeAnalysis.IParameterSymbol value10) { return default!; }
                        private unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                        {
            // BEGIN_CITED
                        public override void VisitArgument(IArgumentOperation value1)
                        {
                            if (value1.Parent is IInvocationOperation value2   // <- MUST-NOT-FIRE here
                                && value2.TargetMethod.ReturnsVoid
                                && Name1(value1.Value, value3)
                                && value2.Arguments.Count(value4 => Name1(value4.Value, value3)) == 1
                                && value5(value2.TargetMethod, value1.Parameter) is not null)
                            {
                                base.VisitArgument(value1);
                                return;
                            }

                            if (Name2(value1.Value, value3))
                            {
                                Name3 = true;
                            }

                            base.VisitArgument(value1);
                        }
            // END_CITED
                            private readonly global::Microsoft.CodeAnalysis.IParameterSymbol value3;
                            private readonly global::System.Func<global::Microsoft.CodeAnalysis.IMethodSymbol, global::Microsoft.CodeAnalysis.IParameterSymbol?, string?> value5;
                            internal bool Name3 { get; set; }
                        }
                    }
                }
            }

            """";

        private const string Source1158 =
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
            namespace CanonicalCase_1158
            {
                public unsafe partial class Name15 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value17) { }
                    private unsafe partial class Name16 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name8(Name1 value1, SyntaxNode value2)
                    {
                        if (value1.Name2 is not null && !Name3.Add(value1.Name2))   // <- MUST-NOT-FIRE here
                        {
                            return;
                        }

                        Name4(
                            Name5.Name6,
                            value2,
                            value1.Name7);
                    }
            // END_CITED
                        private readonly Name15.Name17 Name13 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name12 = default!;
                        private readonly global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> Name3 = default!;
                        private bool Name11;
                                private void Name4(DiagnosticDescriptor value3, SyntaxNode value4, params object[] value5) =>
                        Name9(value3, value4, value6: null, value5);
                                private void Name9(
                        DiagnosticDescriptor value7,
                        SyntaxNode value8,
                        string? value6,
                        params object[] value9)
                    {
                        if (Name11)
                        {
                            return;
                        }

                        string value10 = value7.Id + "…1" + value8.SpanStart + "…2" + string.Join("…3", value9);
                        if (!Name12.Add(value10))
                        {
                            return;
                        }

                        FileLinePositionSpan value11 = value8.GetLocation().GetLineSpan();
                        string value13 = value6
                            ?? string.Join("…4", value9.Select(value12 => value12?.ToString() ?? string.Empty));
                        string value15 = string.IsNullOrEmpty(value11.Path)
                            ? value8.SyntaxTree.FilePath is { Length: > 0 } value14 ? value14 : "…5"
                            : value11.Path;
                        ImmutableDictionary<string, string?> value16 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value7.Id)
                            .Add("…7", value13)
                            .Add("…8", value13)
                            .Add("…9", $"{value15}…10{value11.StartLinePosition.Line + 1}…11{value11.StartLinePosition.Character + 1}")
                            .Add("…12", value15)
                            .Add("…13", (value11.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value11.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value7.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value7.Id);
                        Name13.Name14(Diagnostic.Create(
                            value7,
                            value8.GetLocation(),
                            properties: value16,
                            messageArgs: value9));
                    }
                        private unsafe partial class Name1
                        {
                            internal Name1(
                                global::Microsoft.CodeAnalysis.ISymbol? value23,
                                global::Microsoft.CodeAnalysis.ITypeSymbol value24,
                                bool value25,
                                bool value26,
                                bool value27,
                                bool value28,
                                bool value29,
                                global::Microsoft.CodeAnalysis.SyntaxNode value30,
                                global::Microsoft.CodeAnalysis.Text.TextSpan? value31 = null)
                            {
                                Name2 = value23;
                                Name18 = value24;
                                Name19 = value25;
                                Name20 = value26;
                                Name21 = value27;
                                Name22 = value28;
                                Name23 = value29;
                                Name24 = value30;
                                Name25 = value31;
                            }

                            internal global::Microsoft.CodeAnalysis.ISymbol? Name2 { get; }
                            internal global::Microsoft.CodeAnalysis.ITypeSymbol Name18 { get; }
                            internal bool Name19 { get; }
                            internal bool Name20 { get; }
                            internal bool Name21 { get; }
                            internal bool Name22 { get; }
                            internal bool Name23 { get; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name24 { get; }
                            internal global::Microsoft.CodeAnalysis.Text.TextSpan? Name25 { get; }
                            internal string Name7 => Name2?.Name ?? Name18.Name;
                        }
                    }
                    private unsafe partial interface Name17
                    {
                        void Name14(global::Microsoft.CodeAnalysis.Diagnostic value18);
                    }
                }
                internal static unsafe partial class Name5
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name6 = Name10(
                    "…1",
                    "…2",
                    "…3",
                    DiagnosticSeverity.Warning);
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name10(string value19, string value20, string value21, global::Microsoft.CodeAnalysis.DiagnosticSeverity value22 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value23 = default) { return default!; }
                }
            }

            """";

        private const string Source1159 =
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
            namespace CanonicalCase_1159
            {
                public unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value12) { }
                    private unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name5(
                        DiagnosticDescriptor value1,
                        SyntaxNode value2,
                        string? value3,
                        params object[] value4)
                    {
                        if (Name1)
                        {
                            return;
                        }

                        string value5 = value1.Id + "…1" + value2.SpanStart + "…2" + string.Join("…3", value4);
                        if (!Name2.Add(value5))   // <- MUST-NOT-FIRE here
                        {
                            return;
                        }

                        FileLinePositionSpan value6 = value2.GetLocation().GetLineSpan();
                        string value8 = value3
                            ?? string.Join("…4", value4.Select(value7 => value7?.ToString() ?? string.Empty));
                        string value10 = string.IsNullOrEmpty(value6.Path)
                            ? value2.SyntaxTree.FilePath is { Length: > 0 } value9 ? value9 : "…5"
                            : value6.Path;
                        ImmutableDictionary<string, string?> value11 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value1.Id)
                            .Add("…7", value8)
                            .Add("…8", value8)
                            .Add("…9", $"{value10}…10{value6.StartLinePosition.Line + 1}…11{value6.StartLinePosition.Character + 1}")
                            .Add("…12", value10)
                            .Add("…13", (value6.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value6.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value1.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value1.Id);
                        Name3.Name4(Diagnostic.Create(
                            value1,
                            value2.GetLocation(),
                            properties: value11,
                            messageArgs: value4));
                    }
            // END_CITED
                        private readonly Name6.Name8 Name3 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name2 = default!;
                        private bool Name1;
                    }
                    private unsafe partial interface Name8
                    {
                        void Name4(global::Microsoft.CodeAnalysis.Diagnostic value13);
                    }
                }
            }

            """";

        private const string Source1160 =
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
            namespace CanonicalCase_1160
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                    public override void Initialize(AnalysisContext value1)
                {
                    if (value1 is null)
                    {
                        throw new ArgumentNullException(nameof(value1));
                    }

                    value1.EnableConcurrentExecution();
                    value1.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
                    value1.RegisterCompilationStartAction(value2 =>
                    {
                        Name1 value3 = new(value2.Compilation);
                        if (!value3.Name2)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        value2.RegisterOperationAction(value4 => Name3(value4, value3), OperationKind.Conversion);
                        value2.RegisterOperationBlockAction(value5 => Name4(value5, value3));
                    });
                }
            // END_CITED
                    private const string Name7 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name6 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name7,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                        private static void Name3(OperationAnalysisContext value6, Name1 value7)
                {
                    IConversionOperation value8 = (IConversionOperation)value6.Operation;
                    if (value8.Type is not { IsReferenceType: true } value9)
                    {
                        return;
                    }

                    if (!value7.Name5(value8.Operand.Type))
                    {
                        return;
                    }

                    string value10 = value8.Operand.Syntax.ToString();
                    value6.ReportDiagnostic(Diagnostic.Create(
                        Name6,
                        value8.Syntax.GetLocation(),
                        value10,
                        value9.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)));
                }
                    private static void Name4(global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext value11, Name8.Name1 value12) { }
                    private unsafe partial class Name1
                    {
                        internal Name1(global::Microsoft.CodeAnalysis.Compilation value13) { }
                        internal bool Name2 { get; }
                        internal bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value14) { return default!; }
                    }
                }
            }

            """";

        private const string Source1161 =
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
            namespace CanonicalCase_1161
            {
                public unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name4(OperationAnalysisContext value1, Name1 value2)
                {
                    IConversionOperation value3 = (IConversionOperation)value1.Operation;
                    if (value3.Type is not { IsReferenceType: true } value4)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    if (!value2.Name2(value3.Operand.Type))
                    {
                        return;
                    }

                    string value5 = value3.Operand.Syntax.ToString();
                    value1.ReportDiagnostic(Diagnostic.Create(
                        Name3,
                        value3.Syntax.GetLocation(),
                        value5,
                        value4.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)));
                }
            // END_CITED
                    private const string Name5 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name3 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name5,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    private unsafe partial class Name1
                    {
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value7) { return default!; }
                    }
                }
            }

            """";

        private const string Source1162 =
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
            namespace CanonicalCase_1162
            {
                public unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name4(OperationAnalysisContext value1, Name1 value2)
                {
                    IConversionOperation value3 = (IConversionOperation)value1.Operation;
                    if (value3.Type is not { IsReferenceType: true } value4)
                    {
                        return;
                    }

                    if (!value2.Name2(value3.Operand.Type))   // <- MUST-FIRE here
                    {
                        return;
                    }

                    string value5 = value3.Operand.Syntax.ToString();
                    value1.ReportDiagnostic(Diagnostic.Create(
                        Name3,
                        value3.Syntax.GetLocation(),
                        value5,
                        value4.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)));
                }
            // END_CITED
                    private const string Name5 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name3 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name5,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    private unsafe partial class Name1
                    {
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value7) { return default!; }
                    }
                }
            }

            """";

        private const string Source1163 =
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
            namespace CanonicalCase_1163
            {
                public unsafe partial class Name17 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name3(
                    IOperation value1,
                    Name1 value2,
                    Dictionary<ILocalSymbol, ISymbol> value3,
                    OperationBlockAnalysisContext value4)
                {
                    switch (value1)   // <- MUST-NOT-FIRE here
                    {
                        case IVariableDeclaratorOperation value5 when value2.Name2(value5.Symbol.Type):
                            if (value5.Initializer?.Value is { } value6)
                            {
                                Name3(value6, value2, value3, value4);
                                Name4(value5.Symbol, value6, value2, value3);
                            }

                            return;

                        case ISimpleAssignmentOperation { Target: ILocalReferenceOperation value7 } value8
                            when value2.Name2(value7.Local.Type):
                            Name3(value8.Value, value2, value3, value4);
                            Name4(value7.Local, value8.Value, value2, value3);
                            return;

                        case IVariableDeclaratorOperation value9
                            when value2.Name5(value9.Symbol.Type)
                                && value9.Initializer?.Value is { } value10:
                            Name3(value10, value2, value3, value4);
                            Name6(value9.Symbol, value10, value2, value3);
                            return;

                        case ISimpleAssignmentOperation { Target: ILocalReferenceOperation value11 } value12
                            when value2.Name5(value11.Local.Type):
                            Name3(value12.Value, value2, value3, value4);
                            Name6(value11.Local, value12.Value, value2, value3);
                            return;

                        case IInvocationOperation value13:
                            Name7(value13, value2, value3, value4);
                            Name8(value13, value2, value3);
                            break;

                        case IPropertyReferenceOperation value14:
                            Name9(value14, value2, value3, value4);
                            break;
                    }

                    foreach (IOperation value15 in value1.ChildOperations)
                    {
                        Name3(value15, value2, value3, value4);
                    }
                }
            // END_CITED
                    private const string Name16 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name12 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name16,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value28) { }
                    private static void Name4(global::Microsoft.CodeAnalysis.ILocalSymbol value29, global::Microsoft.CodeAnalysis.IOperation value30, Name17.Name1 value31, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ILocalSymbol, global::Microsoft.CodeAnalysis.ISymbol> value32) { }
                    private static void Name6(global::Microsoft.CodeAnalysis.ILocalSymbol value33, global::Microsoft.CodeAnalysis.IOperation value34, Name17.Name1 value35, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ILocalSymbol, global::Microsoft.CodeAnalysis.ISymbol> value36) { }
                    private static void Name7(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value37, Name17.Name1 value38, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ILocalSymbol, global::Microsoft.CodeAnalysis.ISymbol> value39, global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext value40) { }
                    private static void Name8(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value41, Name17.Name1 value42, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ILocalSymbol, global::Microsoft.CodeAnalysis.ISymbol> value43) { }
                        private static void Name9(
                    IPropertyReferenceOperation value16,
                    Name1 value17,
                    Dictionary<ILocalSymbol, ISymbol> value18,
                    OperationBlockAnalysisContext value19)
                {
                    if (value16.Instance is not null
                        && value17.Name5(value16.Instance.Type)
                        && Name10(value16.Instance) is ILocalReferenceOperation value20
                        && value18.TryGetValue(value20.Local, out ISymbol? value21)
                        && value16.Arguments.Length >= 1
                        && value17.Name11(value16.Arguments[0].Parameter?.Type)
                        && Name10(value16.Arguments[0].Value) is ILocalReferenceOperation value22
                        && value18.TryGetValue(value22.Local, out ISymbol? value23)
                        && !SymbolEqualityComparer.Default.Equals(value23, value21))
                    {
                        value19.ReportDiagnostic(Diagnostic.Create(
                            Name12,
                            value16.Arguments[0].Value.Syntax.GetLocation(),
                            value22.Local.Name,
                            value23.Name,
                            value21.Name));
                        return;
                    }

                    if (value16.Instance is null
                        || !value17.Name13(value16.Instance.Type)
                        || value16.Arguments.Length < 1
                        || !value17.Name14(value16.Arguments[0].Parameter?.Type))
                    {
                        return;
                    }

                    IOperation value24 = value16.Arguments[0].Value;
                    if (Name10(value24) is ILocalReferenceOperation value25
                        && value18.TryGetValue(value25.Local, out ISymbol? value26)
                        && Name15(value16.Instance) is ISymbol value27
                        && !SymbolEqualityComparer.Default.Equals(value26, value27))
                    {
                        value19.ReportDiagnostic(Diagnostic.Create(
                            Name12,
                            value24.Syntax.GetLocation(),
                            value25.Local.Name,
                            value26.Name,
                            value27.Name));
                    }
                }
                    private static global::Microsoft.CodeAnalysis.IOperation Name10(global::Microsoft.CodeAnalysis.IOperation value44) { return default!; }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name15(global::Microsoft.CodeAnalysis.IOperation? value45) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name11(global::Microsoft.CodeAnalysis.ITypeSymbol? value46) { return default!; }
                        internal bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value47) { return default!; }
                        internal bool Name14(global::Microsoft.CodeAnalysis.ITypeSymbol? value48) { return default!; }
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value49) { return default!; }
                        internal bool Name13(global::Microsoft.CodeAnalysis.ITypeSymbol? value50) { return default!; }
                    }
                }
            }

            """";

        private const string Source1164 =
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
            namespace CanonicalCase_1164
            {
                public unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name5(
                    ILocalSymbol value1,
                    IOperation value2,
                    Name1 value3,
                    Dictionary<ILocalSymbol, ISymbol> value4)
                {
                    if (Name2(value2) is IObjectCreationOperation value5)
                    {
                        foreach (IArgumentOperation value6 in value5.Arguments)
                        {
                            if (value3.Name3(value6.Parameter?.Type) && Name4(value6.Value) is ISymbol value7)   // <- MUST-NOT-FIRE here
                            {
                                value4[value1] = value7;
                                return;
                            }
                        }
                    }

                    value4.Remove(value1);
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value8) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name2(global::Microsoft.CodeAnalysis.IOperation value9) { return default!; }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name4(global::Microsoft.CodeAnalysis.IOperation? value10) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value11) { return default!; }
                    }
                }
            }

            """";

        private const string Source1165 =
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
            namespace CanonicalCase_1165
            {
                public unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name10(
                    IInvocationOperation value1,
                    Name1 value2,
                    Dictionary<ILocalSymbol, ISymbol> value3,
                    OperationBlockAnalysisContext value4)
                {
                    
                    if (value1.Instance is not null
                        && value2.Name2(value1.TargetMethod.ContainingType)
                        && Name3(value1.Instance) is ILocalReferenceOperation value5
                        && value3.TryGetValue(value5.Local, out ISymbol? value6)
                        && value1.Arguments.Length >= 1
                        && value2.Name4(value1.Arguments[0].Parameter?.Type)
                        && Name5(value1.Arguments[0].Value) is ISymbol value7
                        && !SymbolEqualityComparer.Default.Equals(value6, value7))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name6,
                            value1.Syntax.GetLocation(),
                            value5.Local.Name,
                            value6.Name,
                            value7.Name));
                        return;
                    }

                    
                    if (value1.Instance is not null
                        && value2.Name7(value1.Instance.Type)
                        && Name3(value1.Instance) is ILocalReferenceOperation value8
                        && value3.TryGetValue(value8.Local, out ISymbol? value9)
                        && value1.Arguments.Length >= 1
                        && value2.Name8(value1.Arguments[0].Parameter?.Type)
                        && Name3(value1.Arguments[0].Value) is ILocalReferenceOperation value10
                        && value3.TryGetValue(value10.Local, out ISymbol? value11)
                        && !SymbolEqualityComparer.Default.Equals(value11, value9))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name6,
                            value1.Arguments[0].Value.Syntax.GetLocation(),
                            value10.Local.Name,
                            value11.Name,
                            value9.Name));
                        return;
                    }

                    
                    IMethodSymbol value12 = value1.TargetMethod;
                    if (value12.Name is not ("…1" or "…2" or "…3" or "…4" or "…5" or "…6" or "…7"))   // <- MUST-FIRE here
                    {
                        return;
                    }

                    IOperation? value13 = null;
                    IOperation? value14 = null;
                    if (value1.Instance is not null && value2.Name4(value1.Instance.Type))
                    {
                        value13 = value1.Instance;
                        if (value1.Arguments.Length >= 1 && value2.Name9(value1.Arguments[0].Parameter?.Type))
                        {
                            value14 = value1.Arguments[0].Value;
                        }
                    }
                    else if (value1.Instance is null
                        && value1.Arguments.Length >= 2
                        && value2.Name4(value1.Arguments[0].Parameter?.Type)
                        && value2.Name9(value1.Arguments[1].Parameter?.Type))
                    {
                        value13 = value1.Arguments[0].Value;
                        value14 = value1.Arguments[1].Value;
                    }

                    if (value13 is not null
                        && value14 is not null
                        && Name3(value14) is ILocalReferenceOperation value15
                        && value3.TryGetValue(value15.Local, out ISymbol? value16)
                        && Name5(value13) is ISymbol value17
                        && !SymbolEqualityComparer.Default.Equals(value16, value17))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name6,
                            value14.Syntax.GetLocation(),
                            value15.Local.Name,
                            value16.Name,
                            value17.Name));
                    }
                }
            // END_CITED
                    private const string Name11 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name6 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name11,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value18) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name3(global::Microsoft.CodeAnalysis.IOperation value19) { return default!; }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name5(global::Microsoft.CodeAnalysis.IOperation? value20) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value21) { return default!; }
                        internal bool Name7(global::Microsoft.CodeAnalysis.ITypeSymbol? value22) { return default!; }
                        internal bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value23) { return default!; }
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value24) { return default!; }
                        internal bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value25) { return default!; }
                    }
                }
            }

            """";

        private const string Source1166 =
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
            namespace CanonicalCase_1166
            {
                public unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name6(
                    IInvocationOperation value1,
                    Name1 value2,
                    Dictionary<ILocalSymbol, ISymbol> value3)
                {
                    if (!string.Equals(value1.TargetMethod.Name, "…1", StringComparison.Ordinal)   // <- MUST-FIRE here
                        || value1.Instance is null
                        || !value2.Name2(value1.Instance.Type)
                        || Name3(value1.Instance) is not ISymbol value4)
                    {
                        return;
                    }

                    foreach (IArgumentOperation value5 in value1.Arguments)
                    {
                        if (value5.Parameter?.RefKind == RefKind.Out)
                        {
                            IOperation value6 = Name4(value5.Value);
                            if (value6 is ILocalReferenceOperation value7 && value2.Name5(value7.Local.Type))
                            {
                                value3[value7.Local] = value4;
                            }
                            else if (value6 is IDeclarationExpressionOperation { Expression: ILocalReferenceOperation value8 }
                                && value2.Name5(value8.Local.Type))
                            {
                                value3[value8.Local] = value4;
                            }
                        }
                    }
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name4(global::Microsoft.CodeAnalysis.IOperation value10) { return default!; }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name3(global::Microsoft.CodeAnalysis.IOperation? value11) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value12) { return default!; }
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value13) { return default!; }
                    }
                }
            }

            """";

        private const string Source1167 =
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
            namespace CanonicalCase_1167
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name9(
                    IPropertyReferenceOperation value1,
                    Name1 value2,
                    Dictionary<ILocalSymbol, ISymbol> value3,
                    OperationBlockAnalysisContext value4)
                {
                    if (value1.Instance is not null
                        && value2.Name2(value1.Instance.Type)
                        && Name3(value1.Instance) is ILocalReferenceOperation value5
                        && value3.TryGetValue(value5.Local, out ISymbol? value6)
                        && value1.Arguments.Length >= 1
                        && value2.Name4(value1.Arguments[0].Parameter?.Type)
                        && Name3(value1.Arguments[0].Value) is ILocalReferenceOperation value7
                        && value3.TryGetValue(value7.Local, out ISymbol? value8)
                        && !SymbolEqualityComparer.Default.Equals(value8, value6))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name5,
                            value1.Arguments[0].Value.Syntax.GetLocation(),
                            value7.Local.Name,
                            value8.Name,
                            value6.Name));
                        return;
                    }

                    if (value1.Instance is null   // <- MUST-FIRE here
                        || !value2.Name6(value1.Instance.Type)
                        || value1.Arguments.Length < 1
                        || !value2.Name7(value1.Arguments[0].Parameter?.Type))
                    {
                        return;
                    }

                    IOperation value9 = value1.Arguments[0].Value;
                    if (Name3(value9) is ILocalReferenceOperation value10
                        && value3.TryGetValue(value10.Local, out ISymbol? value11)
                        && Name8(value1.Instance) is ISymbol value12
                        && !SymbolEqualityComparer.Default.Equals(value11, value12))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name5,
                            value9.Syntax.GetLocation(),
                            value10.Local.Name,
                            value11.Name,
                            value12.Name));
                    }
                }
            // END_CITED
                    private const string Name10 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name5 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name10,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value13) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name3(global::Microsoft.CodeAnalysis.IOperation value14) { return default!; }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name8(global::Microsoft.CodeAnalysis.IOperation? value15) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value16) { return default!; }
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value17) { return default!; }
                        internal bool Name7(global::Microsoft.CodeAnalysis.ITypeSymbol? value18) { return default!; }
                        internal bool Name6(global::Microsoft.CodeAnalysis.ITypeSymbol? value19) { return default!; }
                    }
                }
            }

            """";

        private const string Source1168 =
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
            namespace CanonicalCase_1168
            {
                public unsafe partial class Name1 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value5) { }
                    internal unsafe partial class Name2
                    {
                        internal static bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value6, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value7) => OpaqueStub.Value<bool>();
                    }
                }
                internal unsafe partial class Name6
                {
            // BEGIN_CITED
                private void Name5(
                    INamedTypeSymbol? value1,
                    INamedTypeSymbol? value2)
                {
                    if (value1 is null || value2 is null)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    foreach (IMethodSymbol value4 in value1.GetMembers()
                        .OfType<IMethodSymbol>()
                        .Where(value3 => Name1.Name2.Name3(
                            value3.ReturnType,
                            value2)))
                    {
                        Name4.Add(value4.OriginalDefinition);
                    }
                }
            // END_CITED
                    private readonly global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> Name4 = default!;
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source1169 =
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
            namespace CanonicalCase_1169
            {
                internal static unsafe partial class Name13
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name14 = Name16(
                    "…1",
                    "…2",
                    "…3",
                    DiagnosticSeverity.Warning);
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name16(string value19, string value20, string value21, global::Microsoft.CodeAnalysis.DiagnosticSeverity value22 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value23 = default) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.DiagnosticDescriptor>();
                }
                internal unsafe partial class Name17
                {
            // BEGIN_CITED
                private void Name10(OperationAnalysisContext value1)
                {
                    value1.CancellationToken.ThrowIfCancellationRequested();
                    IOperation value2 = value1.Operation;
                    if (!Name1(   // <- MUST-FIRE here
                            value2.Syntax,
                            value1.CancellationToken,
                            out Name2 value3)
                        || Name3(value2.Syntax, value4: null))
                    {
                        return;
                    }

                    if (value2 is IInvocationOperation value5)
                    {
                        Name4(value1, value5, value3);
                        return;
                    }

                    foreach (Name5 value6 in Name6(
                        value2,
                        value1.CancellationToken))
                    {
                        Name7(
                            value1,
                            value2.Syntax,
                            value6.Name8,
                            value3,
                            value6.Name9);
                    }
                }
            // END_CITED
                    private void Name4(global::Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext value24, global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value25, Name17.Name2 value26) { }
                    private global::System.Collections.Immutable.ImmutableArray<Name17.Name5> Name6(global::Microsoft.CodeAnalysis.IOperation value27, global::System.Threading.CancellationToken value28) => OpaqueStub.Value<global::System.Collections.Immutable.ImmutableArray<Name17.Name5>>();
                    private bool Name1(global::Microsoft.CodeAnalysis.SyntaxNode value29, global::System.Threading.CancellationToken value30, scoped out Name17.Name2 value31) { value31 = OpaqueStub.Value<Name17.Name2>(); return OpaqueStub.Value<bool>(); }
                    private static bool Name3(global::Microsoft.CodeAnalysis.SyntaxNode value32, global::Microsoft.CodeAnalysis.SyntaxNode? value4) => OpaqueStub.Value<bool>();
                    private static string Name12(global::Microsoft.CodeAnalysis.SyntaxNode value33, scoped out global::Microsoft.CodeAnalysis.Location value34, scoped out string value35, scoped out string value36, scoped out string value37) { value34 = default!; value35 = default!; value36 = default!; value37 = default!; return default!; }
                        private static void Name7(
                    OperationAnalysisContext value7,
                    SyntaxNode value8,
                    string value9,
                    Name2 value10,
                    SyntaxNode value11)
                {
                    if (Name11(value8)
                        || Name11(value11))
                    {
                        return;
                    }

                    string value16 = Name12(
                        value8,
                        out Location value12,
                        out string value13,
                        out string value14,
                        out string value15);
                    string value17 = Name12(
                        value11,
                        out _,
                        out _,
                        out _,
                        out _);
                    ImmutableDictionary<string, string?> value18 =
                        ImmutableDictionary<string, string?>.Empty
                            .Add("…1", Name13.Name14.Id)
                            .Add("…2", value9)
                            .Add("…3", value17)
                            .Add("…4", value16)
                            .Add("…5", value13)
                            .Add("…6", value14)
                            .Add("…7", value15)
                            .Add(
                                "…8",
                                Name13.Name14.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…9", Name13.Name14.Id)
                            .Add("…10", value17);
                    value7.ReportDiagnostic(Diagnostic.Create(
                        Name13.Name14,
                        value12,
                        value18,
                        value9,
                        value16,
                        value10.Name15.Name,
                        value17));
                }
                    private static bool Name11(global::Microsoft.CodeAnalysis.SyntaxNode value38) => OpaqueStub.Value<bool>();
                    private unsafe readonly partial struct Name2
                    {
                        internal global::Microsoft.CodeAnalysis.ILocalSymbol Name15 { get; }
                    }
                    private unsafe readonly partial struct Name5 : global::System.IEquatable<Name17.Name5>
                    {
                        internal string Name8 { get; }
                        internal global::Microsoft.CodeAnalysis.SyntaxNode Name9 { get; }
                        public bool Equals(Name17.Name5 value39) => OpaqueStub.Value<bool>();
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source1170 =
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
            namespace CanonicalCase_1170
            {
                internal static unsafe partial class Name15
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name16 = Name18(
                    "…1",
                    "…2",
                    "…3",
                    DiagnosticSeverity.Warning);
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name18(string value23, string value24, string value25, global::Microsoft.CodeAnalysis.DiagnosticSeverity value26 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value27 = default) { return default!; }
                }
                internal unsafe partial class Name19
                {
            // BEGIN_CITED
                private void Name12(
                    OperationAnalysisContext value1,
                    IInvocationOperation value2,
                    Name1 value3)
                {
                    Name2(
                        value1,
                        value2,
                        value3);
                    if (Name3(value2.TargetMethod))   // <- MUST-FIRE here
                    {
                        return;
                    }

                    ImmutableArray<IMethodSymbol> value4 = Name4(
                        value2,
                        value1.CancellationToken);
                    bool value5 = false;
                    bool value6 = false;
                    HashSet<Name5> value7 = [];
                    foreach (IMethodSymbol value8 in value4)
                    {
                        if (!Name6(value8))
                        {
                            continue;
                        }

                        if (value8.IsAsync && !value5)
                        {
                            value5 = true;
                            Name7(
                                value1,
                                value2.Syntax,
                                "…1",
                                value3,
                                value2.Syntax);
                        }

                        if (Name8(value8, value1.CancellationToken) && !value6)
                        {
                            value6 = true;
                            Name7(
                                value1,
                                value2.Syntax,
                                "…2",
                                value3,
                                value2.Syntax);
                        }

                        ImmutableArray<Name5> value9 = Name9(
                            value8,
                            value1.CancellationToken);
                        foreach (Name5 value10 in value9)
                        {
                            if (!value7.Add(value10))
                            {
                                continue;
                            }

                            Name7(
                                value1,
                                value2.Syntax,
                                value10.Name10 + "…3" + value8.Name + "…4",
                                value3,
                                value10.Name11);
                        }
                    }
                }
            // END_CITED
                    private void Name2(global::Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext value28, global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value29, Name19.Name1 value30) { }
                    private bool Name6(global::Microsoft.CodeAnalysis.IMethodSymbol value31) { return default!; }
                    private bool Name3(global::Microsoft.CodeAnalysis.IMethodSymbol value32) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name4(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value33, global::System.Threading.CancellationToken value34, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>? value35 = default) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<Name19.Name5> Name9(global::Microsoft.CodeAnalysis.IMethodSymbol value36, global::System.Threading.CancellationToken value37) { return default!; }
                    private static bool Name8(global::Microsoft.CodeAnalysis.IMethodSymbol value38, global::System.Threading.CancellationToken value39) { return default!; }
                    private static string Name14(global::Microsoft.CodeAnalysis.SyntaxNode value40, scoped out global::Microsoft.CodeAnalysis.Location value41, scoped out string value42, scoped out string value43, scoped out string value44) { value41 = default!; value42 = default!; value43 = default!; value44 = default!; return default!; }
                        private static void Name7(
                    OperationAnalysisContext value11,
                    SyntaxNode value12,
                    string value13,
                    Name1 value14,
                    SyntaxNode value15)
                {
                    if (Name13(value12)
                        || Name13(value15))
                    {
                        return;
                    }

                    string value20 = Name14(
                        value12,
                        out Location value16,
                        out string value17,
                        out string value18,
                        out string value19);
                    string value21 = Name14(
                        value15,
                        out _,
                        out _,
                        out _,
                        out _);
                    ImmutableDictionary<string, string?> value22 =
                        ImmutableDictionary<string, string?>.Empty
                            .Add("…1", Name15.Name16.Id)
                            .Add("…2", value13)
                            .Add("…3", value21)
                            .Add("…4", value20)
                            .Add("…5", value17)
                            .Add("…6", value18)
                            .Add("…7", value19)
                            .Add(
                                "…8",
                                Name15.Name16.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…9", Name15.Name16.Id)
                            .Add("…10", value21);
                    value11.ReportDiagnostic(Diagnostic.Create(
                        Name15.Name16,
                        value16,
                        value22,
                        value13,
                        value20,
                        value14.Name17.Name,
                        value21));
                }
                    private static bool Name13(global::Microsoft.CodeAnalysis.SyntaxNode value45) { return default!; }
                    private unsafe readonly partial struct Name1
                    {
                        internal global::Microsoft.CodeAnalysis.ILocalSymbol Name17 { get; }
                    }
                    private unsafe readonly partial struct Name5 : global::System.IEquatable<Name19.Name5>
                    {
                        internal string Name10 { get; }
                        internal global::Microsoft.CodeAnalysis.SyntaxNode Name11 { get; }
                        public bool Equals(Name19.Name5 value46) { return default!; }
                    }
                }
            }

            """";

        private const string Source1171 =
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
            namespace CanonicalCase_1171
            {
                internal static unsafe partial class Name14
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name15 = Name17(
                    "…1",
                    "…2",
                    "…3",
                    DiagnosticSeverity.Warning);
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name17(string value21, string value22, string value23, global::Microsoft.CodeAnalysis.DiagnosticSeverity value24 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value25 = default) { return default!; }
                }
                internal unsafe partial class Name18
                {
            // BEGIN_CITED
                private void Name11(
                    OperationAnalysisContext value1,
                    IInvocationOperation value2,
                    Name1 value3)
                {
                    if (!SymbolEqualityComparer.Default.Equals(   // <- MUST-FIRE here
                            value2.TargetMethod.ContainingAssembly,
                            Name2))
                    {
                        return;
                    }

                    foreach (IArgumentOperation value4 in value2.Arguments)
                    {
                        if (!Name3(value4.Parameter?.Type))
                        {
                            continue;
                        }

                        ImmutableArray<IMethodSymbol> value5 = Name4(
                            value4.Value,
                            value1.CancellationToken);
                        foreach (IMethodSymbol value6 in value5)
                        {
                            if (!Name5(value6))
                            {
                                continue;
                            }

                            ImmutableArray<Name6> value7 = Name7(
                                value6,
                                value1.CancellationToken);
                            foreach (Name6 value8 in value7)
                            {
                                Name8(
                                    value1,
                                    value8.Name9,
                                    value8.Name10 + "…1",
                                    value3,
                                    value8.Name9);
                            }
                        }
                    }
                }
            // END_CITED
                    private readonly global::Microsoft.CodeAnalysis.IAssemblySymbol? Name2 = default!;
                    private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value26) { return default!; }
                    private bool Name5(global::Microsoft.CodeAnalysis.IMethodSymbol value27) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name4(global::Microsoft.CodeAnalysis.IOperation? value28, global::System.Threading.CancellationToken value29, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>? value30 = default) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<Name18.Name6> Name7(global::Microsoft.CodeAnalysis.IMethodSymbol value31, global::System.Threading.CancellationToken value32) { return default!; }
                    private static string Name13(global::Microsoft.CodeAnalysis.SyntaxNode value33, scoped out global::Microsoft.CodeAnalysis.Location value34, scoped out string value35, scoped out string value36, scoped out string value37) { value34 = default!; value35 = default!; value36 = default!; value37 = default!; return default!; }
                        private static void Name8(
                    OperationAnalysisContext value9,
                    SyntaxNode value10,
                    string value11,
                    Name1 value12,
                    SyntaxNode value13)
                {
                    if (Name12(value10)
                        || Name12(value13))
                    {
                        return;
                    }

                    string value18 = Name13(
                        value10,
                        out Location value14,
                        out string value15,
                        out string value16,
                        out string value17);
                    string value19 = Name13(
                        value13,
                        out _,
                        out _,
                        out _,
                        out _);
                    ImmutableDictionary<string, string?> value20 =
                        ImmutableDictionary<string, string?>.Empty
                            .Add("…1", Name14.Name15.Id)
                            .Add("…2", value11)
                            .Add("…3", value19)
                            .Add("…4", value18)
                            .Add("…5", value15)
                            .Add("…6", value16)
                            .Add("…7", value17)
                            .Add(
                                "…8",
                                Name14.Name15.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…9", Name14.Name15.Id)
                            .Add("…10", value19);
                    value9.ReportDiagnostic(Diagnostic.Create(
                        Name14.Name15,
                        value14,
                        value20,
                        value11,
                        value18,
                        value12.Name16.Name,
                        value19));
                }
                    private static bool Name12(global::Microsoft.CodeAnalysis.SyntaxNode value38) { return default!; }
                    private unsafe readonly partial struct Name1
                    {
                        internal global::Microsoft.CodeAnalysis.ILocalSymbol Name16 { get; }
                    }
                    private unsafe readonly partial struct Name6 : global::System.IEquatable<Name18.Name6>
                    {
                        internal string Name10 { get; }
                        internal global::Microsoft.CodeAnalysis.SyntaxNode Name9 { get; }
                        public bool Equals(Name18.Name6 value39) { return default!; }
                    }
                }
            }

            """";

        private const string Source1172 =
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
            namespace CanonicalCase_1172
            {
                internal unsafe partial class Name2
                {
            // BEGIN_CITED
                private static ControlFlowGraph? Name1(
                    SemanticModel value1,
                    SyntaxNode value2,
                    CancellationToken value3)
                {
                    foreach (SyntaxNode value4 in value2.AncestorsAndSelf())
                    {
                        value3.ThrowIfCancellationRequested();
                        IOperation? value5 = value1.GetOperation(
                            value4,
                            value3);
                        if (value5 is not IMethodBodyOperation   // <- MUST-FIRE here
                            && value5 is not IConstructorBodyOperation
                            && value5 is not IBlockOperation { Parent: null })
                        {
                            continue;
                        }

                        try
                        {
                            return ControlFlowGraph.Create(
                                value4,
                                value1,
                                value3);
                        }
                        catch (ArgumentException)
                        {
                            return null;
                        }
                        catch (InvalidOperationException)
                        {
                            return null;
                        }
                    }

                    return null;
                }
            // END_CITED
                }
            }

            """";

        private const string Source1173 =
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
            namespace CanonicalCase_1173
            {
                internal unsafe partial class Name5
                {
            // BEGIN_CITED
                private static Name1? Name4(
                    BasicBlock value1,
                    Name1?[] value2)
                {
                    Name1? value3 = null;
                    foreach (ControlFlowBranch value4 in value1.Predecessors)
                    {
                        Name1? value5 = value2[value4.Source.Ordinal];
                        if (value5 is null)   // <- MUST-NOT-FIRE here
                        {
                            continue;
                        }

                        if (value3 is null)
                        {
                            value3 = value5.Name2();
                        }
                        else
                        {
                            value3.Name3(value5);
                        }
                    }

                    return value3;
                }
            // END_CITED
                    internal static void RunToFixpoint(ControlFlowGraph graph)
                    {
                        Name1?[] states = new Name1?[graph.Blocks.Length];
                        bool changed = true;
                        while (changed)
                        {
                            changed = false;
                            foreach (BasicBlock block in graph.Blocks)
                            {
                                if (Name4(block, states) is not null)
                                {
                                    changed = true;
                                }
                            }
                        }
                    }
                    private unsafe partial class Name1
                    {
                        internal Name5.Name1 Name2() { return default!; }
                        internal void Name3(Name5.Name1 value6) { }
                    }
                }
            }

            """";

        private const string Source1174 =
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
            namespace CanonicalCase_1174
            {
                internal unsafe partial class Name14
                {
            // BEGIN_CITED
                private void Name13(Name1 value1, IInvocationOperation value2, ILocalSymbol value3, HashSet<ISymbol> value4, CancellationToken value5)
                {
                    ImmutableArray<IMethodSymbol> value6 =
                        Name2(value2, value4, value5);
                    if (value6.IsDefaultOrEmpty)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    Name1 value7 = value1.Name3();
                    Name1? value8 = null;
                    foreach (IMethodSymbol value11 in value6)
                    {
                        Name1 value9 = value7.Name3();
                        List<Name4> value10 = [];
                        Name5(
                            value10,
                            Name6(
                                value11,
                                value3,
                                value5));
                        foreach (IArgumentOperation value12 in value2.Arguments)
                        {
                            if (value12.Parameter is not IParameterSymbol value13
                                || !Name7(value13)
                                || !Name8(value12.Value, value3)
                                || value13.Ordinal < 0
                                || value13.Ordinal >= value11.Parameters.Length)
                            {
                                continue;
                            }

                            Name5(
                                value10,
                                Name6(
                                    value11,
                                    value11.Parameters[value13.Ordinal],
                                    value5));
                        }

                        if (value10.Count > 1)
                        {
                            value9.Name9();
                        }
                        else if (value10.Count == 1)
                        {
                            value9.Name10(value10[0]);
                        }

                        if (value8 is null)
                        {
                            value8 = value9;
                        }
                        else
                        {
                            value8.Name11(value9);
                        }
                    }

                    if (value8 is not null)
                    {
                        value1.Name12(value8);
                    }
                }
            // END_CITED
                    private global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name2(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value14, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> value15, global::System.Threading.CancellationToken value16) { return default!; }
                    private static void Name5(global::System.Collections.Generic.ICollection<Name14.Name4> value17, Name14.Name4 value18) { }
                    private Name14.Name4 Name6(global::Microsoft.CodeAnalysis.IMethodSymbol value19, global::Microsoft.CodeAnalysis.ISymbol value20, global::System.Threading.CancellationToken value21) { return default!; }
                    private static bool Name7(global::Microsoft.CodeAnalysis.IParameterSymbol? value22) { return default!; }
                    private static bool Name8(global::Microsoft.CodeAnalysis.IOperation value23, global::Microsoft.CodeAnalysis.ISymbol value24) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal Name14.Name1 Name3() { return default!; }
                        internal void Name11(Name14.Name1 value25) { }
                        internal void Name9() { }
                        internal void Name10(Name14.Name4 value26) { }
                        internal void Name12(Name14.Name1 value27) { }
                    }
                    private unsafe readonly partial struct Name4
                    {
                    }
                }
            }

            """";

        private const string Source1175 =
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
            namespace CanonicalCase_1175
            {
                internal unsafe partial class Name14
                {
            // BEGIN_CITED
                private void Name13(Name1 value1, IInvocationOperation value2, ILocalSymbol value3, HashSet<ISymbol> value4, CancellationToken value5)
                {
                    ImmutableArray<IMethodSymbol> value6 =
                        Name2(value2, value4, value5);
                    if (value6.IsDefaultOrEmpty)
                    {
                        return;
                    }

                    Name1 value7 = value1.Name3();
                    Name1? value8 = null;
                    foreach (IMethodSymbol value11 in value6)
                    {
                        Name1 value9 = value7.Name3();
                        List<Name4> value10 = [];
                        Name5(
                            value10,
                            Name6(
                                value11,
                                value3,
                                value5));
                        foreach (IArgumentOperation value12 in value2.Arguments)
                        {
                            if (value12.Parameter is not IParameterSymbol value13   // <- MUST-FIRE here
                                || !Name7(value13)
                                || !Name8(value12.Value, value3)
                                || value13.Ordinal < 0
                                || value13.Ordinal >= value11.Parameters.Length)
                            {
                                continue;
                            }

                            Name5(
                                value10,
                                Name6(
                                    value11,
                                    value11.Parameters[value13.Ordinal],
                                    value5));
                        }

                        if (value10.Count > 1)
                        {
                            value9.Name9();
                        }
                        else if (value10.Count == 1)
                        {
                            value9.Name10(value10[0]);
                        }

                        if (value8 is null)
                        {
                            value8 = value9;
                        }
                        else
                        {
                            value8.Name11(value9);
                        }
                    }

                    if (value8 is not null)
                    {
                        value1.Name12(value8);
                    }
                }
            // END_CITED
                    private global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name2(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value14, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> value15, global::System.Threading.CancellationToken value16) => OpaqueStub.Value<global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol>>();
                    private static void Name5(global::System.Collections.Generic.ICollection<Name14.Name4> value17, Name14.Name4 value18) { }
                    private Name14.Name4 Name6(global::Microsoft.CodeAnalysis.IMethodSymbol value19, global::Microsoft.CodeAnalysis.ISymbol value20, global::System.Threading.CancellationToken value21) => OpaqueStub.Value<Name14.Name4>();
                    private static bool Name7(global::Microsoft.CodeAnalysis.IParameterSymbol? value22) => OpaqueStub.Value<bool>();
                    private static bool Name8(global::Microsoft.CodeAnalysis.IOperation value23, global::Microsoft.CodeAnalysis.ISymbol value24) => OpaqueStub.Value<bool>();
                    private unsafe partial class Name1
                    {
                        internal Name14.Name1 Name3() => OpaqueStub.Value<Name14.Name1>();
                        internal void Name11(Name14.Name1 value25) { }
                        internal void Name9() { }
                        internal void Name10(Name14.Name4 value26) { }
                        internal void Name12(Name14.Name1 value27) { }
                    }
                    private unsafe readonly partial struct Name4
                    {
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source1176 =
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
            namespace CanonicalCase_1176
            {
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                internal unsafe partial class Name9
                {
            // BEGIN_CITED
                private ImmutableArray<Name1> Name8(
                    IMethodSymbol value1,
                    CancellationToken value2) =>
                    Name2.GetOrAdd(
                        value1,
                        value3 =>
                        {
                            ImmutableArray<Name1>.Builder value4 =
                                ImmutableArray.CreateBuilder<Name1>();
                            foreach (SyntaxReference value5 in value3.DeclaringSyntaxReferences)
                            {
                                value2.ThrowIfCancellationRequested();
                                SyntaxNode value6 = value5.GetSyntax(value2);
                                SemanticModel value7 = Name3.GetSemanticModel(value6.SyntaxTree);
                                IOperation? value8 = Name4(
                                    value7,
                                    value6,
                                    value2);
                                if (value8 is null)   // <- MUST-FIRE here
                                {
                                    continue;
                                }

                                foreach (IOperation value9 in value8.DescendantsAndSelf())
                                {
                                    if (!Name5(value9)
                                        || Name6(value9.Syntax, value6))
                                    {
                                        continue;
                                    }

                                    value4.AddRange(Name7(
                                        value9,
                                        value2));
                                }
                            }

                            return value4.Distinct().ToImmutableArray();
                        });
            // END_CITED
                    private readonly global::Microsoft.CodeAnalysis.Compilation Name3 = OpaqueStub.Value<global::Microsoft.CodeAnalysis.Compilation>();
                    private readonly global::System.Collections.Concurrent.ConcurrentDictionary<global::Microsoft.CodeAnalysis.ISymbol, global::System.Collections.Immutable.ImmutableArray<Name9.Name1>> Name2 = OpaqueStub.Value<global::System.Collections.Concurrent.ConcurrentDictionary<global::Microsoft.CodeAnalysis.ISymbol, global::System.Collections.Immutable.ImmutableArray<Name9.Name1>>>();
                    private static global::Microsoft.CodeAnalysis.IOperation? Name4(global::Microsoft.CodeAnalysis.SemanticModel value10, global::Microsoft.CodeAnalysis.SyntaxNode value11, global::System.Threading.CancellationToken value12) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                    private static bool Name5(global::Microsoft.CodeAnalysis.IOperation value13) => OpaqueStub.Value<bool>();
                    private global::System.Collections.Immutable.ImmutableArray<Name9.Name1> Name7(global::Microsoft.CodeAnalysis.IOperation value14, global::System.Threading.CancellationToken value15) => OpaqueStub.Value<global::System.Collections.Immutable.ImmutableArray<Name9.Name1>>();
                    private static bool Name6(global::Microsoft.CodeAnalysis.SyntaxNode value16, global::Microsoft.CodeAnalysis.SyntaxNode? value17) => OpaqueStub.Value<bool>();
                    private unsafe readonly partial struct Name1 : global::System.IEquatable<Name9.Name1>
                    {
                        public bool Equals(Name9.Name1 value18) => OpaqueStub.Value<bool>();
                    }
                }
            }

            """";

        private const string Source1177 =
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
            namespace CanonicalCase_1177
            {
                internal unsafe partial class Name7
                {
            // BEGIN_CITED
                private ImmutableArray<Name1> Name6(
                    SyntaxTree value1,
                    CancellationToken value2) =>
                    Name2.GetOrAdd(
                        value1,
                        value3 =>
                        {
                            SyntaxNode value4 = value3.GetRoot(value2);
                            SemanticModel value5 = Name3.GetSemanticModel(value3);
                            ImmutableArray<Name1>.Builder value6 =
                                ImmutableArray.CreateBuilder<Name1>();
                            foreach (UsingStatementSyntax value7 in value4.DescendantNodes()
                                .OfType<UsingStatementSyntax>())
                            {
                                if (value7.Declaration is null)   // <- MUST-FIRE here
                                {
                                    continue;
                                }

                                Name4(
                                    value6,
                                    value5,
                                    value7.Declaration.Variables,
                                    value7.Statement.SpanStart,
                                    value7.Statement.Span.End,
                                    value2);
                            }

                            foreach (LocalDeclarationStatementSyntax value9 in value4.DescendantNodes()
                                .OfType<LocalDeclarationStatementSyntax>()
                                .Where(value8 => value8.UsingKeyword.IsKind(SyntaxKind.UsingKeyword)))
                            {
                                int value12 = value9.Parent switch
                                {
                                    GlobalStatementSyntax value10 => value10.Parent?.Span.End ?? value10.Span.End,
                                    SyntaxNode value11 => value11.Span.End,
                                    null => value9.SyntaxTree.GetRoot(value2).Span.End
                                };
                                Name4(
                                    value6,
                                    value5,
                                    value9.Declaration.Variables,
                                    value9.Span.End,
                                    value12,
                                    value2);
                            }

                            return value6
                                .OrderBy(value13 => value13.Name5)
                                .ToImmutableArray();
                        });
            // END_CITED
                    private readonly global::Microsoft.CodeAnalysis.Compilation Name3 = default!;
                    private readonly global::System.Collections.Concurrent.ConcurrentDictionary<global::Microsoft.CodeAnalysis.SyntaxTree, global::System.Collections.Immutable.ImmutableArray<Name7.Name1>> Name2 = default!;
                    private void Name4(global::System.Collections.Immutable.ImmutableArray<Name7.Name1>.Builder value14, global::Microsoft.CodeAnalysis.SemanticModel value15, global::Microsoft.CodeAnalysis.SeparatedSyntaxList<global::Microsoft.CodeAnalysis.CSharp.Syntax.VariableDeclaratorSyntax> value16, int value17, int value18, global::System.Threading.CancellationToken value19) { }
                    private unsafe readonly partial struct Name1
                    {
                        internal int Name5 { get; }
                    }
                }
            }

            """";

        private const string Source1178 =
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
            namespace CanonicalCase_1178
            {
                public unsafe partial class Name2 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    internal unsafe partial class Name3
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name6 { get; }
                        internal static bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value10, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value11) { return default!; }
                    }
                }
                internal unsafe partial class Name8
                {
            // BEGIN_CITED
                private void Name7(
                    ImmutableArray<Name1>.Builder value1,
                    SemanticModel value2,
                    SeparatedSyntaxList<VariableDeclaratorSyntax> value3,
                    int value4,
                    int value5,
                    CancellationToken value6)
                {
                    foreach (VariableDeclaratorSyntax value7 in value3)
                    {
                        if (value2.GetDeclaredSymbol(value7, value6)   // <- MUST-NOT-FIRE here
                            is not ILocalSymbol value8
                            || !Name2.Name3.Name4(
                                value8.Type,
                                Name5.Name6))
                        {
                            continue;
                        }

                        value1.Add(new Name1(value8, value4, value5));
                    }
                }
            // END_CITED
                    private readonly Name2.Name3 Name5 = default!;
                    private unsafe readonly partial struct Name1
                    {
                        public Name1(global::Microsoft.CodeAnalysis.ILocalSymbol value12, int value13, int value14) { }
                    }
                }
            }

            """";

        private const string Source1179 =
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
            namespace CanonicalCase_1179
            {
                internal unsafe partial class Name9
                {
                    private unsafe readonly partial struct Name1
                    {
                        internal bool Name2 { get; }
                        internal bool Name4 { get; }
                        internal global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name6 { get; }
                    }
                    private unsafe partial class Name10
                    {
            // BEGIN_CITED
                    internal void Name8(Name1 value1)
                    {
                        if (value1.Name2)   // <- MUST-NOT-FIRE here
                        {
                            Name3();
                            return;
                        }

                        if (!value1.Name4)
                        {
                            Name5(value1.Name6);
                            return;
                        }

                        Name7.UnionWith(value1.Name6);
                    }
            // END_CITED
                        private readonly global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.IMethodSymbol> Name7 = default!;
                        internal void Name5(global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.IMethodSymbol> value2) { }
                        internal void Name3() { }
                    }
                }
            }

            """";

        private const string Source1180 =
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
            namespace CanonicalCase_1180
            {
                public unsafe partial class Name4 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                    public override void Initialize(AnalysisContext value1)
                {
                    if (value1 is null)
                    {
                        throw new ArgumentNullException(nameof(value1));
                    }

                    value1.EnableConcurrentExecution();
                    value1.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
                    value1.RegisterCompilationStartAction(value2 =>
                    {
                        Name1 value3 = new(value2.Compilation);
                        if (!value3.Name2)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        value2.RegisterOperationBlockAction(value4 => Name3(value4, value3));
                    });
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    private static void Name3(global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext value5, Name4.Name1 value6) { }
                    private unsafe partial class Name1
                    {
                        internal Name1(global::Microsoft.CodeAnalysis.Compilation value7) { }
                        internal bool Name2 { get; }
                    }
                }
            }

            """";

        private const string Source1181 =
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
            namespace CanonicalCase_1181
            {
                internal static unsafe partial class Name13
                {
                    internal static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name14(string value32, string value33, string value34, global::Microsoft.CodeAnalysis.DiagnosticSeverity value35 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value36 = default) { return default!; }
                }
                public unsafe partial class Name15 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name12(
                    ControlFlowGraph value1,
                    Name1 value2,
                    OperationBlockAnalysisContext value3,
                    HashSet<Location> value4)
                {
                    Dictionary<ISymbol, (ISymbol? Name2, bool Name3)> value5 = Name4(value1, value2);
                    ImmutableArray<BasicBlock> value6 = value1.Blocks;
                    Name5?[] value7 = new Name5?[value6.Length];
                    value7[0] = new Name5();
                    Queue<int> value8 = new();
                    value8.Enqueue(0);
                    int value9 = value6.Length * 64;
                    while (value8.Count != 0 && value9-- > 0)
                    {
                        int value10 = value8.Dequeue();
                        Name5 value11 = value7[value10]!.Name6();
                        Name7 value12 = new(value2, value5, value11, null);
                        value12.Name8(value6[value10]);
                        foreach (ControlFlowBranch? value13 in new[] { value6[value10].FallThroughSuccessor, value6[value10].ConditionalSuccessor })
                        {
                            if (value13?.Destination is not BasicBlock value14)   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            
                            
                            Name5 value15 = value11;
                            if (!value13.FinallyRegions.IsEmpty)
                            {
                                value15 = value11.Name6();
                                Name7 value16 = new(value2, value5, value15, null);
                                foreach (ControlFlowRegion value17 in value13.FinallyRegions)
                                {
                                    foreach (BasicBlock value18 in value6
                                        .Skip(value17.FirstBlockOrdinal)
                                        .Take(value17.LastBlockOrdinal - value17.FirstBlockOrdinal + 1))
                                    {
                                        value16.Name8(value18);
                                    }
                                }
                            }

                            Name5? value19 = value7[value14.Ordinal];
                            Name5 value20 = value19 is null ? value15.Name6() : value19.Name9(value15);
                            if (value19 is null || !value20.Name10(value19))
                            {
                                value7[value14.Ordinal] = value20;
                                value8.Enqueue(value14.Ordinal);
                            }
                        }
                    }

                    foreach (BasicBlock value21 in value6)
                    {
                        if (value7[value21.Ordinal] is not Name5 value22)
                        {
                            continue;
                        }

                        Name7 value27 = new(value2, value5, value22.Name6(), (value23, value24, value25) =>
                        {
                            Location value26 = value23.GetLocation();
                            if (value4.Add(value26))
                            {
                                value3.ReportDiagnostic(Diagnostic.Create(Name11, value26, value24, value25));
                            }
                        });
                        value27.Name8(value21);
                    }

                    foreach (IMethodSymbol value28 in value1.LocalFunctions)
                    {
                        Name12(value1.GetLocalFunctionControlFlowGraph(value28), value2, value3, value4);
                    }

                    foreach (IFlowAnonymousFunctionOperation value31 in value6
                        .SelectMany(value29 => value29.Operations.Concat(value29.BranchValue is null ? [] : [value29.BranchValue]))
                        .SelectMany(value30 => value30.DescendantsAndSelf())
                        .OfType<IFlowAnonymousFunctionOperation>())
                    {
                        Name12(value1.GetAnonymousFunctionControlFlowGraph(value31), value2, value3, value4);
                    }
                }
            // END_CITED
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name11 = Name13.Name14(
                    "…1",
                    "…2",
                    "…3");
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value37) { }
                    private static global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, (global::Microsoft.CodeAnalysis.ISymbol? Name2, bool Name3)> Name4(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value38, Name15.Name1 value39) { return default!; }
                    private unsafe partial class Name1
                    {
                    }
                    private unsafe partial class Name5
                    {
                        internal Name5() { }
                        internal Name15.Name5 Name6() { return default!; }
                        internal Name15.Name5 Name9(Name15.Name5 value40) { return default!; }
                        internal bool Name10(Name15.Name5 value41) { return default!; }
                    }
                    private unsafe partial class Name7
                    {
                        public Name7(Name15.Name1 value42, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, (global::Microsoft.CodeAnalysis.ISymbol? Name2, bool Name3)> value43, Name15.Name5 value44, global::System.Action<global::Microsoft.CodeAnalysis.SyntaxNode, string, string>? value45) { }
                        internal void Name8(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value46) { }
                    }
                }
            }

            """";

        private const string Source1182 =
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
            namespace CanonicalCase_1182
            {
                internal static unsafe partial class Name13
                {
                    internal static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name14(string value32, string value33, string value34, global::Microsoft.CodeAnalysis.DiagnosticSeverity value35 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value36 = default) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.DiagnosticDescriptor>();
                }
                public unsafe partial class Name15 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name12(
                    ControlFlowGraph value1,
                    Name1 value2,
                    OperationBlockAnalysisContext value3,
                    HashSet<Location> value4)
                {
                    Dictionary<ISymbol, (ISymbol? Name2, bool Name3)> value5 = Name4(value1, value2);
                    ImmutableArray<BasicBlock> value6 = value1.Blocks;
                    Name5?[] value7 = new Name5?[value6.Length];
                    value7[0] = new Name5();
                    Queue<int> value8 = new();
                    value8.Enqueue(0);
                    int value9 = value6.Length * 64;
                    while (value8.Count != 0 && value9-- > 0)
                    {
                        int value10 = value8.Dequeue();
                        Name5 value11 = value7[value10]!.Name6();
                        Name7 value12 = new(value2, value5, value11, null);
                        value12.Name8(value6[value10]);
                        foreach (ControlFlowBranch? value13 in new[] { value6[value10].FallThroughSuccessor, value6[value10].ConditionalSuccessor })
                        {
                            if (value13?.Destination is not BasicBlock value14)
                            {
                                continue;
                            }

                            
                            
                            Name5 value15 = value11;
                            if (!value13.FinallyRegions.IsEmpty)
                            {
                                value15 = value11.Name6();
                                Name7 value16 = new(value2, value5, value15, null);
                                foreach (ControlFlowRegion value17 in value13.FinallyRegions)
                                {
                                    foreach (BasicBlock value18 in value6
                                        .Skip(value17.FirstBlockOrdinal)
                                        .Take(value17.LastBlockOrdinal - value17.FirstBlockOrdinal + 1))
                                    {
                                        value16.Name8(value18);
                                    }
                                }
                            }

                            Name5? value19 = value7[value14.Ordinal];
                            Name5 value20 = value19 is null ? value15.Name6() : value19.Name9(value15);
                            if (value19 is null || !value20.Name10(value19))
                            {
                                value7[value14.Ordinal] = value20;
                                value8.Enqueue(value14.Ordinal);
                            }
                        }
                    }

                    foreach (BasicBlock value21 in value6)
                    {
                        if (value7[value21.Ordinal] is not Name5 value22)   // <- MUST-FIRE here
                        {
                            continue;
                        }

                        Name7 value27 = new(value2, value5, value22.Name6(), (value23, value24, value25) =>
                        {
                            Location value26 = value23.GetLocation();
                            if (value4.Add(value26))
                            {
                                value3.ReportDiagnostic(Diagnostic.Create(Name11, value26, value24, value25));
                            }
                        });
                        value27.Name8(value21);
                    }

                    foreach (IMethodSymbol value28 in value1.LocalFunctions)
                    {
                        Name12(value1.GetLocalFunctionControlFlowGraph(value28), value2, value3, value4);
                    }

                    foreach (IFlowAnonymousFunctionOperation value31 in value6
                        .SelectMany(value29 => value29.Operations.Concat(value29.BranchValue is null ? [] : [value29.BranchValue]))
                        .SelectMany(value30 => value30.DescendantsAndSelf())
                        .OfType<IFlowAnonymousFunctionOperation>())
                    {
                        Name12(value1.GetAnonymousFunctionControlFlowGraph(value31), value2, value3, value4);
                    }
                }
            // END_CITED
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name11 = Name13.Name14(
                    "…1",
                    "…2",
                    "…3");
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value37) { }
                    private static global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, (global::Microsoft.CodeAnalysis.ISymbol? Name2, bool Name3)> Name4(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value38, Name15.Name1 value39) => OpaqueStub.Value<global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, (global::Microsoft.CodeAnalysis.ISymbol? Name2, bool Name3)>>();
                    private unsafe partial class Name1
                    {
                    }
                    private unsafe partial class Name5
                    {
                        internal Name5() { }
                        internal Name15.Name5 Name6() => OpaqueStub.Value<Name15.Name5>();
                        internal Name15.Name5 Name9(Name15.Name5 value40) => OpaqueStub.Value<Name15.Name5>();
                        internal bool Name10(Name15.Name5 value41) => OpaqueStub.Value<bool>();
                    }
                    private unsafe partial class Name7
                    {
                        public Name7(Name15.Name1 value42, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, (global::Microsoft.CodeAnalysis.ISymbol? Name2, bool Name3)> value43, Name15.Name5 value44, global::System.Action<global::Microsoft.CodeAnalysis.SyntaxNode, string, string>? value45) { }
                        internal void Name8(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value46) { }
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source1183 =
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
            namespace CanonicalCase_1183
            {
                public unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                
                private static Dictionary<ISymbol, (ISymbol? Name1, bool Name2)> Name11(ControlFlowGraph value1, Name3 value2)
                {
                    Dictionary<ISymbol, (ISymbol? Name1, bool Name2)> value3 = new(SymbolEqualityComparer.Default);
                    foreach (IOperation value6 in value1.Blocks
                        .SelectMany(value4 => value4.Operations)
                        .SelectMany(value5 => value5.DescendantsAndSelf()))
                    {
                        if (value6 is ISimpleAssignmentOperation { Target: ILocalReferenceOperation value7 } value8
                            && value2.Name4(value7.Local.Type)
                            && Name5(value8.Value) is IInvocationOperation value9
                            && value2.Name6(value9.TargetMethod))
                        {
                            value3[value7.Local] = (
                                value9.TargetMethod.IsStatic
                                    ? value9.TargetMethod.ContainingType.GetMembers("…1").OfType<IPropertySymbol>().FirstOrDefault()
                                    : Name7(value9.Instance),
                                Name8(value9.TargetMethod));
                        }
                        else if (value6 is IInvocationOperation value10
                            && value2.Name6(value10.TargetMethod))
                        {
                            foreach (IArgumentOperation value11 in value10.Arguments)
                            {
                                if (value11.Parameter?.RefKind == RefKind.Out
                                    && Name5(value11.Value) is ILocalReferenceOperation value12
                                    && value2.Name4(value12.Local.Type))
                                {
                                    value3[value12.Local] = (
                                        Name7(value10.Instance),
                                        Name8(value10.TargetMethod));
                                }
                            }
                        }
                        else if (value6 is ISimpleAssignmentOperation { Target: ILocalReferenceOperation value13 } value14
                            && value2.Name9(value13.Local.Type)
                            && Name5(value14.Value) is IObjectCreationOperation value15)
                        {
                            foreach (IArgumentOperation value16 in value15.Arguments)
                            {
                                if (value2.Name10(value16.Parameter?.Type) && Name7(value16.Value) is ISymbol value17)   // <- MUST-NOT-FIRE here
                                {
                                    value3[value13.Local] = (value17, false);
                                    break;
                                }
                            }
                        }
                    }

                    return value3;
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value18) { }
                    private static bool Name8(global::Microsoft.CodeAnalysis.IMethodSymbol value19) { return default!; }
                    private static global::Microsoft.CodeAnalysis.IOperation Name5(global::Microsoft.CodeAnalysis.IOperation value20) { return default!; }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name7(global::Microsoft.CodeAnalysis.IOperation? value21) { return default!; }
                    private unsafe partial class Name3
                    {
                        internal bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value22) { return default!; }
                        internal bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value23) { return default!; }
                        internal bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value24) { return default!; }
                        internal bool Name6(global::Microsoft.CodeAnalysis.IMethodSymbol value25) { return default!; }
                    }
                }
            }

            """";

        private const string Source1184 =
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
            namespace CanonicalCase_1184
            {
                public unsafe partial class Name18 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value33) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name6(global::Microsoft.CodeAnalysis.IOperation value34) { return default!; }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name8(global::Microsoft.CodeAnalysis.IOperation? value35) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value36) { return default!; }
                        internal bool Name7(global::Microsoft.CodeAnalysis.ITypeSymbol? value37) { return default!; }
                        internal bool Name16(global::Microsoft.CodeAnalysis.IOperation value38) { return default!; }
                        internal static bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value39) { return default!; }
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
                        switch (value1)   // <- MUST-NOT-FIRE here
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
                                    if (value26.Parameter?.RefKind == RefKind.Out && Name1.Name2(value26.Parameter.Type))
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
                        private static global::Microsoft.CodeAnalysis.ILocalSymbol? Name17(global::Microsoft.CodeAnalysis.IOperation value45) { return default!; }
                        private void Name9(global::System.Func<Name18.Name12, bool> value46, string value47) { }
                    }
                    private unsafe partial class Name20
                    {
                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ILocalSymbol, Name18.Name12> Name11 { get; }
                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name14 { get; }
                    }
                }
            }

            """";

        private const string Source1185 =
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
            namespace CanonicalCase_1185
            {
                public unsafe partial class Name18 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value25) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name11(global::Microsoft.CodeAnalysis.IOperation value26) { return default!; }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation? value27) { return default!; }
                    private unsafe partial class Name19
                    {
            // BEGIN_CITED
                    private void Name17(IInvocationOperation value1)
                    {
                        string value2 = value1.TargetMethod.Name;
                        ISymbol? value6 = value1.Instance is IFlowCaptureReferenceOperation value3
                            && value4.Name1.TryGetValue(value3.Id, out ISymbol? value5)
                                ? value5
                                : Name2(value1.Instance);
                        if (string.Equals(value2, "…1", StringComparison.Ordinal)   // <- MUST-NOT-FIRE here
                            && value1.Instance is null
                            && value7.Name3(value1.TargetMethod.ContainingType))
                        {
                            foreach (IArgumentOperation value8 in value1.Arguments)
                            {
                                if (value8.Parameter?.RefKind == RefKind.Ref && Name2(value8.Value) is ISymbol value9)
                                {
                                    Name4(value10 => SymbolEqualityComparer.Default.Equals(value10.Name5, value9), value9.Name + "…2");
                                }
                            }

                            return;
                        }

                        if (value2 is "…3" or "…4")
                        {
                            if (value1.Instance is null
                                && Name6.Name7(value1.TargetMethod)
                                && value1.Arguments.Length >= 2
                                && Name2(value1.Arguments[1].Value) is ISymbol value11)
                            {
                                Name4(value12 => SymbolEqualityComparer.Default.Equals(value12.Name5, value11), value11.Name + "…5");
                                return;
                            }

                            if (value1.Instance is not null)
                            {
                                if (value7.Name8(value1.TargetMethod.ContainingType)
                                    && value1.Arguments.Length >= 1
                                    && Name2(value1.Arguments[0].Value) is ISymbol value13)
                                {
                                    Name4(value14 => SymbolEqualityComparer.Default.Equals(value14.Name5, value13), value13.Name + "…6");
                                    return;
                                }

                                if (value7.Name9(value1.TargetMethod.ContainingType) && value6 is not null)
                                {
                                    Name4(value15 => SymbolEqualityComparer.Default.Equals(value15.Name5, value6), value6.Name + "…7");
                                    return;
                                }
                            }
                        }

                        if (value1.Instance is null
                            && value7.Name10(value1.TargetMethod.ContainingType)
                            && value2 is "…8" or "…9" or "…10" or "…11"
                            && value1.Arguments.Length >= 1
                            && Name2(value1.Arguments[0].Value) is ISymbol value16)
                        {
                            Name4(value17 => SymbolEqualityComparer.Default.Equals(value17.Name5, value16), value16.Name + "…12" + value2 + "…13");
                            return;
                        }

                        if (value6 is null)
                        {
                            return;
                        }

                        
                        bool value18 = value1.Instance is IFlowCaptureReferenceOperation;
                        ITypeSymbol? value19 = value1.Instance is null ? null : Name11(value1.Instance).Type;
                        if (string.Equals(value2, "…14", StringComparison.Ordinal)
                            && (value18
                                || value7.Name3(value1.TargetMethod.ContainingType)
                                || value7.Name8(value1.TargetMethod.ContainingType)
                                || value7.Name12(value1.TargetMethod.ContainingType)
                                || value7.Name13(value1.TargetMethod.ContainingType)
                                || value7.Name14(value1.TargetMethod.ContainingType)
                                || value7.Name3(value19)
                                || value7.Name8(value19)
                                || value7.Name12(value19)
                                || value7.Name13(value19)
                                || value7.Name14(value19)))
                        {
                            Name4(
                                value20 => SymbolEqualityComparer.Default.Equals(value20.Name5, value6)
                                    || SymbolEqualityComparer.Default.Equals(value20.Name15, value6),
                                value6.Name + "…15");
                        }
                        else if ((value7.Name14(value1.TargetMethod.ContainingType) || value7.Name14(value19))
                            && value2 is "…16" or "…17")
                        {
                            Name4(value21 => SymbolEqualityComparer.Default.Equals(value21.Name5, value6), value6.Name + "…18" + value2 + "…19");
                        }
                        else if ((value7.Name13(value1.TargetMethod.ContainingType) || value7.Name13(value19))
                            && value2 is "…20" or "…21" or "…22" or "…23" or "…24" or "…25")
                        {
                            Name4(value22 => SymbolEqualityComparer.Default.Equals(value22.Name5, value6), value6.Name + "…26" + value2 + "…27");
                        }
                        else if (value7.Name8(value1.TargetMethod.ContainingType)
                            && value2 is "…28" or "…29" or "…30")
                        {
                            
                        }
                        else if (value7.Name12(value1.TargetMethod.ContainingType))
                        {
                            if (value2 is "…31" or "…32")
                            {
                                Name4(value23 => SymbolEqualityComparer.Default.Equals(value23.Name15, value6), value6.Name + "…33" + value2 + "…34");
                            }
                            else if (string.Equals(value2, "…35", StringComparison.Ordinal))
                            {
                                Name4(value24 => value24.Name16 && SymbolEqualityComparer.Default.Equals(value24.Name15, value6), value6.Name + "…36");
                            }
                        }
                    }
            // END_CITED
                        private readonly Name18.Name20 value4;
                        private readonly Name18.Name6 value7;
                        private void Name4(global::System.Func<Name18.Name21, bool> value28, string value29) { }
                    }
                    private unsafe partial class Name20
                    {
                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name1 { get; }
                    }
                    private unsafe partial class Name21
                    {
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; }
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name15 { get; }
                        internal bool Name16 { get; }
                    }
                    private unsafe partial class Name6
                    {
                        internal bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value30) { return default!; }
                        internal bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value31) { return default!; }
                        internal static bool Name7(global::Microsoft.CodeAnalysis.IMethodSymbol value32) { return default!; }
                        internal bool Name13(global::Microsoft.CodeAnalysis.ITypeSymbol? value33) { return default!; }
                        internal bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value34) { return default!; }
                        internal bool Name14(global::Microsoft.CodeAnalysis.ITypeSymbol? value35) { return default!; }
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value36) { return default!; }
                        internal bool Name12(global::Microsoft.CodeAnalysis.ITypeSymbol? value37) { return default!; }
                    }
                }
            }

            """";

        private const string Source1186 =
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
            namespace CanonicalCase_1186
            {
                public unsafe partial class Name18 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value25) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name11(global::Microsoft.CodeAnalysis.IOperation value26)
                    {
                        while (value26 is global::Microsoft.CodeAnalysis.Operations.IConversionOperation value33)
                        {
                            value26 = value33.Operand;
                        }
    
                        return value26;
                    }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation? value27) => value27 is null ? null : Name11(value27) switch
                    {
                        global::Microsoft.CodeAnalysis.Operations.ILocalReferenceOperation value28 => value28.Local,
                        global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation { Property.Name: "…20", Instance: { } value29 }
                            when value29.Type?.OriginalDefinition.SpecialType == global::Microsoft.CodeAnalysis.SpecialType.System_Nullable_T => Name2(value29),
                        global::Microsoft.CodeAnalysis.Operations.IParameterReferenceOperation value30 => value30.Parameter,
                        global::Microsoft.CodeAnalysis.Operations.IFieldReferenceOperation value31 => value31.Field,
                        global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation value32 => value32.Property,
                        _ => null
                    };
                    private unsafe partial class Name19
                    {
            // BEGIN_CITED
                    private void Name17(IInvocationOperation value1)
                    {
                        string value2 = value1.TargetMethod.Name;
                        ISymbol? value6 = value1.Instance is IFlowCaptureReferenceOperation value3
                            && value4.Name1.TryGetValue(value3.Id, out ISymbol? value5)
                                ? value5
                                : Name2(value1.Instance);
                        if (string.Equals(value2, "…1", StringComparison.Ordinal)
                            && value1.Instance is null
                            && value7.Name3(value1.TargetMethod.ContainingType))
                        {
                            foreach (IArgumentOperation value8 in value1.Arguments)
                            {
                                if (value8.Parameter?.RefKind == RefKind.Ref && Name2(value8.Value) is ISymbol value9)
                                {
                                    Name4(value10 => SymbolEqualityComparer.Default.Equals(value10.Name5, value9), value9.Name + "…2");
                                }
                            }

                            return;
                        }

                        if (value2 is "…3" or "…4")
                        {
                            if (value1.Instance is null   // <- MUST-NOT-FIRE here
                                && Name6.Name7(value1.TargetMethod)
                                && value1.Arguments.Length >= 2
                                && Name2(value1.Arguments[1].Value) is ISymbol value11)
                            {
                                Name4(value12 => SymbolEqualityComparer.Default.Equals(value12.Name5, value11), value11.Name + "…5");
                                return;
                            }

                            if (value1.Instance is not null)
                            {
                                if (value7.Name8(value1.TargetMethod.ContainingType)
                                    && value1.Arguments.Length >= 1
                                    && Name2(value1.Arguments[0].Value) is ISymbol value13)
                                {
                                    Name4(value14 => SymbolEqualityComparer.Default.Equals(value14.Name5, value13), value13.Name + "…6");
                                    return;
                                }

                                if (value7.Name9(value1.TargetMethod.ContainingType) && value6 is not null)
                                {
                                    Name4(value15 => SymbolEqualityComparer.Default.Equals(value15.Name5, value6), value6.Name + "…7");
                                    return;
                                }
                            }
                        }

                        if (value1.Instance is null
                            && value7.Name10(value1.TargetMethod.ContainingType)
                            && value2 is "…8" or "…9" or "…10" or "…11"
                            && value1.Arguments.Length >= 1
                            && Name2(value1.Arguments[0].Value) is ISymbol value16)
                        {
                            Name4(value17 => SymbolEqualityComparer.Default.Equals(value17.Name5, value16), value16.Name + "…12" + value2 + "…13");
                            return;
                        }

                        if (value6 is null)
                        {
                            return;
                        }

                        
                        bool value18 = value1.Instance is IFlowCaptureReferenceOperation;
                        ITypeSymbol? value19 = value1.Instance is null ? null : Name11(value1.Instance).Type;
                        if (string.Equals(value2, "…14", StringComparison.Ordinal)
                            && (value18
                                || value7.Name3(value1.TargetMethod.ContainingType)
                                || value7.Name8(value1.TargetMethod.ContainingType)
                                || value7.Name12(value1.TargetMethod.ContainingType)
                                || value7.Name13(value1.TargetMethod.ContainingType)
                                || value7.Name14(value1.TargetMethod.ContainingType)
                                || value7.Name3(value19)
                                || value7.Name8(value19)
                                || value7.Name12(value19)
                                || value7.Name13(value19)
                                || value7.Name14(value19)))
                        {
                            Name4(
                                value20 => SymbolEqualityComparer.Default.Equals(value20.Name5, value6)
                                    || SymbolEqualityComparer.Default.Equals(value20.Name15, value6),
                                value6.Name + "…15");
                        }
                        else if ((value7.Name14(value1.TargetMethod.ContainingType) || value7.Name14(value19))
                            && value2 is "…16" or "…17")
                        {
                            Name4(value21 => SymbolEqualityComparer.Default.Equals(value21.Name5, value6), value6.Name + "…18" + value2 + "…19");
                        }
                        else if ((value7.Name13(value1.TargetMethod.ContainingType) || value7.Name13(value19))
                            && value2 is "…20" or "…21" or "…22" or "…23" or "…24" or "…25")
                        {
                            Name4(value22 => SymbolEqualityComparer.Default.Equals(value22.Name5, value6), value6.Name + "…26" + value2 + "…27");
                        }
                        else if (value7.Name8(value1.TargetMethod.ContainingType)
                            && value2 is "…28" or "…29" or "…30")
                        {
                            
                        }
                        else if (value7.Name12(value1.TargetMethod.ContainingType))
                        {
                            if (value2 is "…31" or "…32")
                            {
                                Name4(value23 => SymbolEqualityComparer.Default.Equals(value23.Name15, value6), value6.Name + "…33" + value2 + "…34");
                            }
                            else if (string.Equals(value2, "…35", StringComparison.Ordinal))
                            {
                                Name4(value24 => value24.Name16 && SymbolEqualityComparer.Default.Equals(value24.Name15, value6), value6.Name + "…36");
                            }
                        }
                    }
            // END_CITED
                        private readonly Name18.Name20 value4;
                        private readonly Name18.Name6 value7;
                        private void Name4(global::System.Func<Name18.Name21, bool> value28, string value29) { }
                    }
                    private unsafe partial class Name20
                    {
                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name1 { get; }
                    }
                    private unsafe partial class Name21
                    {
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; }
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name15 { get; }
                        internal bool Name16 { get; }
                    }
                    private unsafe partial class Name6
                    {
                        internal bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value30) { return default!; }
                        internal bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value31) { return default!; }
                        internal static bool Name7(global::Microsoft.CodeAnalysis.IMethodSymbol value32) { return default!; }
                        internal bool Name13(global::Microsoft.CodeAnalysis.ITypeSymbol? value33) { return default!; }
                        internal bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value34) { return default!; }
                        internal bool Name14(global::Microsoft.CodeAnalysis.ITypeSymbol? value35) { return default!; }
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value36) { return default!; }
                        internal bool Name12(global::Microsoft.CodeAnalysis.ITypeSymbol? value37) { return default!; }
                    }
                }
            }

            """";

        private const string Source1187 =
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
            namespace CanonicalCase_1187
            {
                public unsafe partial class Name18 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value25) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name11(global::Microsoft.CodeAnalysis.IOperation value26) { return default!; }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation? value27) { return default!; }
                    private unsafe partial class Name19
                    {
            // BEGIN_CITED
                    private void Name17(IInvocationOperation value1)
                    {
                        string value2 = value1.TargetMethod.Name;
                        ISymbol? value6 = value1.Instance is IFlowCaptureReferenceOperation value3
                            && value4.Name1.TryGetValue(value3.Id, out ISymbol? value5)
                                ? value5
                                : Name2(value1.Instance);
                        if (string.Equals(value2, "…1", StringComparison.Ordinal)
                            && value1.Instance is null
                            && value7.Name3(value1.TargetMethod.ContainingType))
                        {
                            foreach (IArgumentOperation value8 in value1.Arguments)
                            {
                                if (value8.Parameter?.RefKind == RefKind.Ref && Name2(value8.Value) is ISymbol value9)
                                {
                                    Name4(value10 => SymbolEqualityComparer.Default.Equals(value10.Name5, value9), value9.Name + "…2");
                                }
                            }

                            return;
                        }

                        if (value2 is "…3" or "…4")
                        {
                            if (value1.Instance is null
                                && Name6.Name7(value1.TargetMethod)
                                && value1.Arguments.Length >= 2
                                && Name2(value1.Arguments[1].Value) is ISymbol value11)
                            {
                                Name4(value12 => SymbolEqualityComparer.Default.Equals(value12.Name5, value11), value11.Name + "…5");
                                return;
                            }

                            if (value1.Instance is not null)
                            {
                                if (value7.Name8(value1.TargetMethod.ContainingType)   // <- MUST-NOT-FIRE here
                                    && value1.Arguments.Length >= 1
                                    && Name2(value1.Arguments[0].Value) is ISymbol value13)
                                {
                                    Name4(value14 => SymbolEqualityComparer.Default.Equals(value14.Name5, value13), value13.Name + "…6");
                                    return;
                                }

                                if (value7.Name9(value1.TargetMethod.ContainingType) && value6 is not null)
                                {
                                    Name4(value15 => SymbolEqualityComparer.Default.Equals(value15.Name5, value6), value6.Name + "…7");
                                    return;
                                }
                            }
                        }

                        if (value1.Instance is null
                            && value7.Name10(value1.TargetMethod.ContainingType)
                            && value2 is "…8" or "…9" or "…10" or "…11"
                            && value1.Arguments.Length >= 1
                            && Name2(value1.Arguments[0].Value) is ISymbol value16)
                        {
                            Name4(value17 => SymbolEqualityComparer.Default.Equals(value17.Name5, value16), value16.Name + "…12" + value2 + "…13");
                            return;
                        }

                        if (value6 is null)
                        {
                            return;
                        }

                        
                        bool value18 = value1.Instance is IFlowCaptureReferenceOperation;
                        ITypeSymbol? value19 = value1.Instance is null ? null : Name11(value1.Instance).Type;
                        if (string.Equals(value2, "…14", StringComparison.Ordinal)
                            && (value18
                                || value7.Name3(value1.TargetMethod.ContainingType)
                                || value7.Name8(value1.TargetMethod.ContainingType)
                                || value7.Name12(value1.TargetMethod.ContainingType)
                                || value7.Name13(value1.TargetMethod.ContainingType)
                                || value7.Name14(value1.TargetMethod.ContainingType)
                                || value7.Name3(value19)
                                || value7.Name8(value19)
                                || value7.Name12(value19)
                                || value7.Name13(value19)
                                || value7.Name14(value19)))
                        {
                            Name4(
                                value20 => SymbolEqualityComparer.Default.Equals(value20.Name5, value6)
                                    || SymbolEqualityComparer.Default.Equals(value20.Name15, value6),
                                value6.Name + "…15");
                        }
                        else if ((value7.Name14(value1.TargetMethod.ContainingType) || value7.Name14(value19))
                            && value2 is "…16" or "…17")
                        {
                            Name4(value21 => SymbolEqualityComparer.Default.Equals(value21.Name5, value6), value6.Name + "…18" + value2 + "…19");
                        }
                        else if ((value7.Name13(value1.TargetMethod.ContainingType) || value7.Name13(value19))
                            && value2 is "…20" or "…21" or "…22" or "…23" or "…24" or "…25")
                        {
                            Name4(value22 => SymbolEqualityComparer.Default.Equals(value22.Name5, value6), value6.Name + "…26" + value2 + "…27");
                        }
                        else if (value7.Name8(value1.TargetMethod.ContainingType)
                            && value2 is "…28" or "…29" or "…30")
                        {
                            
                        }
                        else if (value7.Name12(value1.TargetMethod.ContainingType))
                        {
                            if (value2 is "…31" or "…32")
                            {
                                Name4(value23 => SymbolEqualityComparer.Default.Equals(value23.Name15, value6), value6.Name + "…33" + value2 + "…34");
                            }
                            else if (string.Equals(value2, "…35", StringComparison.Ordinal))
                            {
                                Name4(value24 => value24.Name16 && SymbolEqualityComparer.Default.Equals(value24.Name15, value6), value6.Name + "…36");
                            }
                        }
                    }
            // END_CITED
                        private readonly Name18.Name20 value4;
                        private readonly Name18.Name6 value7;
                        private void Name4(global::System.Func<Name18.Name21, bool> value28, string value29) { }
                    }
                    private unsafe partial class Name20
                    {
                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name1 { get; }
                    }
                    private unsafe partial class Name21
                    {
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; }
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name15 { get; }
                        internal bool Name16 { get; }
                    }
                    private unsafe partial class Name6
                    {
                        internal bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value30) { return default!; }
                        internal bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value31) { return default!; }
                        internal static bool Name7(global::Microsoft.CodeAnalysis.IMethodSymbol value32) { return default!; }
                        internal bool Name13(global::Microsoft.CodeAnalysis.ITypeSymbol? value33) { return default!; }
                        internal bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value34) { return default!; }
                        internal bool Name14(global::Microsoft.CodeAnalysis.ITypeSymbol? value35) { return default!; }
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value36) { return default!; }
                        internal bool Name12(global::Microsoft.CodeAnalysis.ITypeSymbol? value37) { return default!; }
                    }
                }
            }

            """";

        private const string Source1188 =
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
            namespace CanonicalCase_1188
            {
                public unsafe partial class Name18 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value25) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name11(global::Microsoft.CodeAnalysis.IOperation value26) { return default!; }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation? value27) { return default!; }
                    private unsafe partial class Name19
                    {
            // BEGIN_CITED
                    private void Name17(IInvocationOperation value1)
                    {
                        string value2 = value1.TargetMethod.Name;
                        ISymbol? value6 = value1.Instance is IFlowCaptureReferenceOperation value3
                            && value4.Name1.TryGetValue(value3.Id, out ISymbol? value5)
                                ? value5
                                : Name2(value1.Instance);
                        if (string.Equals(value2, "…1", StringComparison.Ordinal)
                            && value1.Instance is null
                            && value7.Name3(value1.TargetMethod.ContainingType))
                        {
                            foreach (IArgumentOperation value8 in value1.Arguments)
                            {
                                if (value8.Parameter?.RefKind == RefKind.Ref && Name2(value8.Value) is ISymbol value9)
                                {
                                    Name4(value10 => SymbolEqualityComparer.Default.Equals(value10.Name5, value9), value9.Name + "…2");
                                }
                            }

                            return;
                        }

                        if (value2 is "…3" or "…4")
                        {
                            if (value1.Instance is null
                                && Name6.Name7(value1.TargetMethod)
                                && value1.Arguments.Length >= 2
                                && Name2(value1.Arguments[1].Value) is ISymbol value11)
                            {
                                Name4(value12 => SymbolEqualityComparer.Default.Equals(value12.Name5, value11), value11.Name + "…5");
                                return;
                            }

                            if (value1.Instance is not null)
                            {
                                if (value7.Name8(value1.TargetMethod.ContainingType)
                                    && value1.Arguments.Length >= 1
                                    && Name2(value1.Arguments[0].Value) is ISymbol value13)
                                {
                                    Name4(value14 => SymbolEqualityComparer.Default.Equals(value14.Name5, value13), value13.Name + "…6");
                                    return;
                                }

                                if (value7.Name9(value1.TargetMethod.ContainingType) && value6 is not null)   // <- MUST-NOT-FIRE here
                                {
                                    Name4(value15 => SymbolEqualityComparer.Default.Equals(value15.Name5, value6), value6.Name + "…7");
                                    return;
                                }
                            }
                        }

                        if (value1.Instance is null
                            && value7.Name10(value1.TargetMethod.ContainingType)
                            && value2 is "…8" or "…9" or "…10" or "…11"
                            && value1.Arguments.Length >= 1
                            && Name2(value1.Arguments[0].Value) is ISymbol value16)
                        {
                            Name4(value17 => SymbolEqualityComparer.Default.Equals(value17.Name5, value16), value16.Name + "…12" + value2 + "…13");
                            return;
                        }

                        if (value6 is null)
                        {
                            return;
                        }

                        
                        bool value18 = value1.Instance is IFlowCaptureReferenceOperation;
                        ITypeSymbol? value19 = value1.Instance is null ? null : Name11(value1.Instance).Type;
                        if (string.Equals(value2, "…14", StringComparison.Ordinal)
                            && (value18
                                || value7.Name3(value1.TargetMethod.ContainingType)
                                || value7.Name8(value1.TargetMethod.ContainingType)
                                || value7.Name12(value1.TargetMethod.ContainingType)
                                || value7.Name13(value1.TargetMethod.ContainingType)
                                || value7.Name14(value1.TargetMethod.ContainingType)
                                || value7.Name3(value19)
                                || value7.Name8(value19)
                                || value7.Name12(value19)
                                || value7.Name13(value19)
                                || value7.Name14(value19)))
                        {
                            Name4(
                                value20 => SymbolEqualityComparer.Default.Equals(value20.Name5, value6)
                                    || SymbolEqualityComparer.Default.Equals(value20.Name15, value6),
                                value6.Name + "…15");
                        }
                        else if ((value7.Name14(value1.TargetMethod.ContainingType) || value7.Name14(value19))
                            && value2 is "…16" or "…17")
                        {
                            Name4(value21 => SymbolEqualityComparer.Default.Equals(value21.Name5, value6), value6.Name + "…18" + value2 + "…19");
                        }
                        else if ((value7.Name13(value1.TargetMethod.ContainingType) || value7.Name13(value19))
                            && value2 is "…20" or "…21" or "…22" or "…23" or "…24" or "…25")
                        {
                            Name4(value22 => SymbolEqualityComparer.Default.Equals(value22.Name5, value6), value6.Name + "…26" + value2 + "…27");
                        }
                        else if (value7.Name8(value1.TargetMethod.ContainingType)
                            && value2 is "…28" or "…29" or "…30")
                        {
                            
                        }
                        else if (value7.Name12(value1.TargetMethod.ContainingType))
                        {
                            if (value2 is "…31" or "…32")
                            {
                                Name4(value23 => SymbolEqualityComparer.Default.Equals(value23.Name15, value6), value6.Name + "…33" + value2 + "…34");
                            }
                            else if (string.Equals(value2, "…35", StringComparison.Ordinal))
                            {
                                Name4(value24 => value24.Name16 && SymbolEqualityComparer.Default.Equals(value24.Name15, value6), value6.Name + "…36");
                            }
                        }
                    }
            // END_CITED
                        private readonly Name18.Name20 value4;
                        private readonly Name18.Name6 value7;
                        private void Name4(global::System.Func<Name18.Name21, bool> value28, string value29) { }
                    }
                    private unsafe partial class Name20
                    {
                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name1 { get; }
                    }
                    private unsafe partial class Name21
                    {
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; }
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name15 { get; }
                        internal bool Name16 { get; }
                    }
                    private unsafe partial class Name6
                    {
                        internal bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value30) { return default!; }
                        internal bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value31) { return default!; }
                        internal static bool Name7(global::Microsoft.CodeAnalysis.IMethodSymbol value32) { return default!; }
                        internal bool Name13(global::Microsoft.CodeAnalysis.ITypeSymbol? value33) { return default!; }
                        internal bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value34) { return default!; }
                        internal bool Name14(global::Microsoft.CodeAnalysis.ITypeSymbol? value35) { return default!; }
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value36) { return default!; }
                        internal bool Name12(global::Microsoft.CodeAnalysis.ITypeSymbol? value37) { return default!; }
                    }
                }
            }

            """";

        private const string Source1189 =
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
            namespace CanonicalCase_1189
            {
                public unsafe partial class Name18 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value25) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name11(global::Microsoft.CodeAnalysis.IOperation value26) { return default!; }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation? value27) { return default!; }
                    private unsafe partial class Name19
                    {
            // BEGIN_CITED
                    private void Name17(IInvocationOperation value1)
                    {
                        string value2 = value1.TargetMethod.Name;
                        ISymbol? value6 = value1.Instance is IFlowCaptureReferenceOperation value3
                            && value4.Name1.TryGetValue(value3.Id, out ISymbol? value5)
                                ? value5
                                : Name2(value1.Instance);
                        if (string.Equals(value2, "…1", StringComparison.Ordinal)
                            && value1.Instance is null
                            && value7.Name3(value1.TargetMethod.ContainingType))
                        {
                            foreach (IArgumentOperation value8 in value1.Arguments)
                            {
                                if (value8.Parameter?.RefKind == RefKind.Ref && Name2(value8.Value) is ISymbol value9)
                                {
                                    Name4(value10 => SymbolEqualityComparer.Default.Equals(value10.Name5, value9), value9.Name + "…2");
                                }
                            }

                            return;
                        }

                        if (value2 is "…3" or "…4")
                        {
                            if (value1.Instance is null
                                && Name6.Name7(value1.TargetMethod)
                                && value1.Arguments.Length >= 2
                                && Name2(value1.Arguments[1].Value) is ISymbol value11)
                            {
                                Name4(value12 => SymbolEqualityComparer.Default.Equals(value12.Name5, value11), value11.Name + "…5");
                                return;
                            }

                            if (value1.Instance is not null)
                            {
                                if (value7.Name8(value1.TargetMethod.ContainingType)
                                    && value1.Arguments.Length >= 1
                                    && Name2(value1.Arguments[0].Value) is ISymbol value13)
                                {
                                    Name4(value14 => SymbolEqualityComparer.Default.Equals(value14.Name5, value13), value13.Name + "…6");
                                    return;
                                }

                                if (value7.Name9(value1.TargetMethod.ContainingType) && value6 is not null)
                                {
                                    Name4(value15 => SymbolEqualityComparer.Default.Equals(value15.Name5, value6), value6.Name + "…7");
                                    return;
                                }
                            }
                        }

                        if (value1.Instance is null   // <- MUST-NOT-FIRE here
                            && value7.Name10(value1.TargetMethod.ContainingType)
                            && value2 is "…8" or "…9" or "…10" or "…11"
                            && value1.Arguments.Length >= 1
                            && Name2(value1.Arguments[0].Value) is ISymbol value16)
                        {
                            Name4(value17 => SymbolEqualityComparer.Default.Equals(value17.Name5, value16), value16.Name + "…12" + value2 + "…13");
                            return;
                        }

                        if (value6 is null)
                        {
                            return;
                        }

                        
                        bool value18 = value1.Instance is IFlowCaptureReferenceOperation;
                        ITypeSymbol? value19 = value1.Instance is null ? null : Name11(value1.Instance).Type;
                        if (string.Equals(value2, "…14", StringComparison.Ordinal)
                            && (value18
                                || value7.Name3(value1.TargetMethod.ContainingType)
                                || value7.Name8(value1.TargetMethod.ContainingType)
                                || value7.Name12(value1.TargetMethod.ContainingType)
                                || value7.Name13(value1.TargetMethod.ContainingType)
                                || value7.Name14(value1.TargetMethod.ContainingType)
                                || value7.Name3(value19)
                                || value7.Name8(value19)
                                || value7.Name12(value19)
                                || value7.Name13(value19)
                                || value7.Name14(value19)))
                        {
                            Name4(
                                value20 => SymbolEqualityComparer.Default.Equals(value20.Name5, value6)
                                    || SymbolEqualityComparer.Default.Equals(value20.Name15, value6),
                                value6.Name + "…15");
                        }
                        else if ((value7.Name14(value1.TargetMethod.ContainingType) || value7.Name14(value19))
                            && value2 is "…16" or "…17")
                        {
                            Name4(value21 => SymbolEqualityComparer.Default.Equals(value21.Name5, value6), value6.Name + "…18" + value2 + "…19");
                        }
                        else if ((value7.Name13(value1.TargetMethod.ContainingType) || value7.Name13(value19))
                            && value2 is "…20" or "…21" or "…22" or "…23" or "…24" or "…25")
                        {
                            Name4(value22 => SymbolEqualityComparer.Default.Equals(value22.Name5, value6), value6.Name + "…26" + value2 + "…27");
                        }
                        else if (value7.Name8(value1.TargetMethod.ContainingType)
                            && value2 is "…28" or "…29" or "…30")
                        {
                            
                        }
                        else if (value7.Name12(value1.TargetMethod.ContainingType))
                        {
                            if (value2 is "…31" or "…32")
                            {
                                Name4(value23 => SymbolEqualityComparer.Default.Equals(value23.Name15, value6), value6.Name + "…33" + value2 + "…34");
                            }
                            else if (string.Equals(value2, "…35", StringComparison.Ordinal))
                            {
                                Name4(value24 => value24.Name16 && SymbolEqualityComparer.Default.Equals(value24.Name15, value6), value6.Name + "…36");
                            }
                        }
                    }
            // END_CITED
                        private readonly Name18.Name20 value4;
                        private readonly Name18.Name6 value7;
                        private void Name4(global::System.Func<Name18.Name21, bool> value28, string value29) { }
                    }
                    private unsafe partial class Name20
                    {
                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name1 { get; }
                    }
                    private unsafe partial class Name21
                    {
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; }
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name15 { get; }
                        internal bool Name16 { get; }
                    }
                    private unsafe partial class Name6
                    {
                        internal bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value30) { return default!; }
                        internal bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value31) { return default!; }
                        internal static bool Name7(global::Microsoft.CodeAnalysis.IMethodSymbol value32) { return default!; }
                        internal bool Name13(global::Microsoft.CodeAnalysis.ITypeSymbol? value33) { return default!; }
                        internal bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value34) { return default!; }
                        internal bool Name14(global::Microsoft.CodeAnalysis.ITypeSymbol? value35) { return default!; }
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value36) { return default!; }
                        internal bool Name12(global::Microsoft.CodeAnalysis.ITypeSymbol? value37) { return default!; }
                    }
                }
            }

            """";

        [Fact(DisplayName = "CC-1140")]
        public Task CC1140Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1140",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1140,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1141")]
        public Task CC1141Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1141",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1141,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1142")]
        public Task CC1142Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1142",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1142,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1143")]
        public Task CC1143Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1143",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1143,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1144")]
        public Task CC1144Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1144",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1144,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1145")]
        public Task CC1145Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1145",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1145,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1146")]
        public Task CC1146Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1146",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1146,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1147")]
        public Task CC1147Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1147",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1147,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1148")]
        public Task CC1148Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1148",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1148,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1149")]
        public Task CC1149Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1149",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1149,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1150")]
        public Task CC1150Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1150",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1150,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1151")]
        public Task CC1151Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1151",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1151,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1152")]
        public Task CC1152Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1152",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1152,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1153")]
        public Task CC1153Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1153",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1153,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1154")]
        public Task CC1154Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1154",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1154,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1155")]
        public Task CC1155Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1155",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1155,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1156")]
        public Task CC1156Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1156",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1156,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1157")]
        public Task CC1157Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1157",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1157,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1158")]
        public Task CC1158Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1158",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1158,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1159")]
        public Task CC1159Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1159",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1159,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1160")]
        public Task CC1160Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1160",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1160,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1161")]
        public Task CC1161Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1161",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1161,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1162")]
        public Task CC1162Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1162",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1162,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1163")]
        public Task CC1163Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1163",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1163,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1164")]
        public Task CC1164Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1164",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1164,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1165")]
        public Task CC1165Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1165",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1165,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1166")]
        public Task CC1166Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1166",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1166,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1167")]
        public Task CC1167Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1167",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1167,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1168")]
        public Task CC1168Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1168",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1168,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1169")]
        public Task CC1169Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1169",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1169,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1170")]
        public Task CC1170Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1170",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1170,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1171")]
        public Task CC1171Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1171",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1171,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1172")]
        public Task CC1172Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1172",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1172,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1173")]
        public Task CC1173Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1173",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1173,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1174")]
        public Task CC1174Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1174",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source1174,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1175")]
        public Task CC1175Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1175",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1175,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1176")]
        public Task CC1176Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1176",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1176,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1177")]
        public Task CC1177Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1177",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1177,
                roslynReferences: true);

        // Corrected 2026-12-21 (Overwatch confirmation to 20261221T215645Z-0ca9a19e): bypassed body only adds a projection of the element to the output builder parameter (owner 20 Dec 18:59Z / Overwatch 19:40Z rule, 4e35f58).
        [Fact(DisplayName = "CC-1178")]
        public Task CC1178Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1178",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1178,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1179")]
        public Task CC1179Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1179",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1179,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1180")]
        public Task CC1180Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1180",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1180,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1181")]
        public Task CC1181Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1181",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1181,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1182")]
        public Task CC1182Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1182",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1182,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1183")]
        public Task CC1183Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1183",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1183,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1184")]
        public Task CC1184Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1184",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1184,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1185")]
        public Task CC1185Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1185",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1185,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1186")]
        public Task CC1186Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1186",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1186,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1187")]
        public Task CC1187Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1187",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1187,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1188")]
        public Task CC1188Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1188",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1188,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1189")]
        public Task CC1189Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1189",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1189,
                roslynReferences: true);
    }
}
