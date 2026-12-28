using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch26Tests
    {
        private const string Source1190 =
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
            namespace CanonicalCase_1190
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

                        if (value1.Instance is null
                            && value7.Name10(value1.TargetMethod.ContainingType)
                            && value2 is "…8" or "…9" or "…10" or "…11"
                            && value1.Arguments.Length >= 1
                            && Name2(value1.Arguments[0].Value) is ISymbol value16)
                        {
                            Name4(value17 => SymbolEqualityComparer.Default.Equals(value17.Name5, value16), value16.Name + "…12" + value2 + "…13");
                            return;
                        }

                        if (value6 is null)   // <- MUST-FIRE here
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

        private const string Source1191 =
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
            namespace CanonicalCase_1191
            {
                public unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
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
                    value1.RegisterCompilationStartAction(static value2 =>
                    {
                        Name1 value3 = new(value2.Compilation);
                        if (!value3.Name2)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        value2.RegisterSymbolAction(value4 => Name3(value4, value3), SymbolKind.NamedType);
                        value2.RegisterSymbolAction(value5 => Name4(value5, value3), SymbolKind.Method);
                        value2.RegisterOperationBlockAction(value6 => Name5(value6, value3));
                    });
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    private static void Name3(global::Microsoft.CodeAnalysis.Diagnostics.SymbolAnalysisContext value7, Name6.Name1 value8) { }
                    private static void Name4(global::Microsoft.CodeAnalysis.Diagnostics.SymbolAnalysisContext value9, Name6.Name1 value10) { }
                    private static void Name5(global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext value11, Name6.Name1 value12) { }
                    private unsafe partial class Name1
                    {
                        internal Name1(global::Microsoft.CodeAnalysis.Compilation value13) { }
                        internal bool Name2 { get; }
                    }
                }
            }

            """";

        private const string Source1192 =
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
            namespace CanonicalCase_1192
            {
                public unsafe partial class Name13 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name11(SymbolAnalysisContext value1, Name1 value2)
                {
                    INamedTypeSymbol value3 = (INamedTypeSymbol)value1.Symbol;
                    if (value2.Name2(value3.ContainingAssembly))   // <- MUST-FIRE here
                    {
                        return;
                    }

                    bool value4 = value2.Name3(value3);
                    if (value4 && !value3.IsValueType && !value3.IsSealed)
                    {
                        Location value5 = value3.Locations.FirstOrDefault() ?? Location.None;
                        value1.ReportDiagnostic(Diagnostic.Create(Name4, value5, value3.Name, value3.Name));
                    }

                    bool value6 = false;
                    IFieldSymbol? value7 = null;
                    foreach (IFieldSymbol value8 in value3.GetMembers().OfType<IFieldSymbol>())
                    {
                        if (value8.IsStatic)
                        {
                            if (value2.Name5(value8.Type))
                            {
                                ISymbol value9 = (ISymbol?)value8.AssociatedSymbol ?? value8;
                                Location value10 = value9.Locations.FirstOrDefault() ?? value8.Locations.FirstOrDefault() ?? Location.None;
                                value1.ReportDiagnostic(Diagnostic.Create(Name6, value10, Name7(value8.Type).Name, value9.Name));
                            }

                            Name8(value1.ReportDiagnostic, value8.Type, ((ISymbol?)value8.AssociatedSymbol ?? value8).Locations.FirstOrDefault(), value2);
                            continue;
                        }

                        Name8(value1.ReportDiagnostic, value8.Type, ((ISymbol?)value8.AssociatedSymbol ?? value8).Locations.FirstOrDefault(), value2);

                        if (value2.Name5(value8.Type))
                        {
                            value6 = true;
                            value7 ??= value8;
                            if (!value3.IsRefLikeType && (!value8.IsReadOnly || Name9(value8)))
                            {
                                ISymbol value11 = (ISymbol?)value8.AssociatedSymbol ?? value8;
                                Location value12 = value11.Locations.FirstOrDefault() ?? value3.Locations.FirstOrDefault() ?? Location.None;
                                string value13 = Name10(value11.Name);
                                value1.ReportDiagnostic(Diagnostic.Create(Name4, value12, value3.Name, value13));
                            }
                        }
                    }

                    if (value6 && !value3.IsRefLikeType)
                    {
                        bool value14 = value3.IsValueType || value3.IsSealed;
                        if (!value14 || !value4)
                        {
                            Location value15 = value3.Locations.FirstOrDefault() ?? Location.None;
                            ISymbol value16 = (ISymbol?)value7!.AssociatedSymbol ?? value7;
                            value1.ReportDiagnostic(Diagnostic.Create(Name4, value15, value3.Name, Name10(value16.Name)));
                        }
                    }
                }
            // END_CITED
                    private const string Name12 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name4 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name12,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name6 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name12,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value17) { }
                    private static void Name8(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value18, global::Microsoft.CodeAnalysis.ITypeSymbol? value19, global::Microsoft.CodeAnalysis.Location? value20, Name13.Name1 value21) { }
                    private static bool Name9(global::Microsoft.CodeAnalysis.IFieldSymbol value22) { return default!; }
                    private static string Name10(string value23) { return default!; }
                    private static global::Microsoft.CodeAnalysis.ITypeSymbol Name7(global::Microsoft.CodeAnalysis.ITypeSymbol value24) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name2(global::Microsoft.CodeAnalysis.IAssemblySymbol? value25) { return default!; }
                        internal bool Name3(global::Microsoft.CodeAnalysis.INamedTypeSymbol value26) { return default!; }
                        internal bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value27) { return default!; }
                    }
                }
            }

            """";

        private const string Source1193 =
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
            namespace CanonicalCase_1193
            {
                public unsafe partial class Name13 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name11(SymbolAnalysisContext value1, Name1 value2)
                {
                    IMethodSymbol value3 = (IMethodSymbol)value1.Symbol;
                    if (value2.Name2(value3.ContainingAssembly))   // <- MUST-FIRE here
                    {
                        return;
                    }

                    if (value3.MethodKind == MethodKind.Destructor && value2.Name3(value3.ContainingType))
                    {
                        Location value4 = value3.Locations.FirstOrDefault() ?? value3.ContainingType.Locations.FirstOrDefault() ?? Location.None;
                        value1.ReportDiagnostic(Diagnostic.Create(Name4, value4, value3.ContainingType.Name, "…1" + value3.ContainingType.Name));
                        return;
                    }

                    if (value3.IsImplicitlyDeclared)
                    {
                        return;
                    }

                    Location value5 = value3.Locations.FirstOrDefault() ?? Location.None;
                    if (!value3.ReturnsVoid)
                    {
                        if (value2.Name3(value3.ReturnType))
                        {
                            value1.ReportDiagnostic(Diagnostic.Create(Name5, value5, Name6(value3.ReturnType).Name));
                        }
                        else
                        {
                            Name7(value1.ReportDiagnostic, value3.ReturnType, value5, value2);
                        }
                    }

                    bool value6 = Name8(value3, value1.CancellationToken);
                    bool value7 = value3.IsAsync || value6;

                    if (value7 && !value3.IsStatic && value2.Name3(value3.ContainingType))
                    {
                        value1.ReportDiagnostic(Diagnostic.Create(Name9, value5, "…2"));
                    }

                    foreach (IParameterSymbol value8 in value3.Parameters)
                    {
                        Location value9 = value8.Locations.FirstOrDefault() ?? value5;
                        if (value2.Name10(value8.Type))
                        {
                            ITypeSymbol value10 = Name6(value8.Type);
                            if (!value10.IsRefLikeType && value8.RefKind is RefKind.Ref or RefKind.Out)
                            {
                                value1.ReportDiagnostic(Diagnostic.Create(Name5, value9, value8.Name));
                            }

                            if (value7)
                            {
                                value1.ReportDiagnostic(Diagnostic.Create(Name9, value9, value8.Name));
                            }
                        }
                        else
                        {
                            Name7(value1.ReportDiagnostic, value8.Type, value9, value2);
                        }
                    }
                }
            // END_CITED
                    private const string Name12 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name9 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name12,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name5 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name12,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name4 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name12,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value11) { }
                    private static bool Name8(global::Microsoft.CodeAnalysis.IMethodSymbol value12, global::System.Threading.CancellationToken value13) { return default!; }
                    private static void Name7(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value14, global::Microsoft.CodeAnalysis.ITypeSymbol? value15, global::Microsoft.CodeAnalysis.Location? value16, Name13.Name1 value17) { }
                    private static global::Microsoft.CodeAnalysis.ITypeSymbol Name6(global::Microsoft.CodeAnalysis.ITypeSymbol value18) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name2(global::Microsoft.CodeAnalysis.IAssemblySymbol? value19) { return default!; }
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value20) { return default!; }
                        internal bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value21) { return default!; }
                    }
                }
            }

            """";

        private const string Source1194 =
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
            namespace CanonicalCase_1194
            {
                public unsafe partial class Name13 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name11(SymbolAnalysisContext value1, Name1 value2)
                {
                    IMethodSymbol value3 = (IMethodSymbol)value1.Symbol;
                    if (value2.Name2(value3.ContainingAssembly))
                    {
                        return;
                    }

                    if (value3.MethodKind == MethodKind.Destructor && value2.Name3(value3.ContainingType))
                    {
                        Location value4 = value3.Locations.FirstOrDefault() ?? value3.ContainingType.Locations.FirstOrDefault() ?? Location.None;
                        value1.ReportDiagnostic(Diagnostic.Create(Name4, value4, value3.ContainingType.Name, "…1" + value3.ContainingType.Name));
                        return;
                    }

                    if (value3.IsImplicitlyDeclared)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    Location value5 = value3.Locations.FirstOrDefault() ?? Location.None;
                    if (!value3.ReturnsVoid)
                    {
                        if (value2.Name3(value3.ReturnType))
                        {
                            value1.ReportDiagnostic(Diagnostic.Create(Name5, value5, Name6(value3.ReturnType).Name));
                        }
                        else
                        {
                            Name7(value1.ReportDiagnostic, value3.ReturnType, value5, value2);
                        }
                    }

                    bool value6 = Name8(value3, value1.CancellationToken);
                    bool value7 = value3.IsAsync || value6;

                    if (value7 && !value3.IsStatic && value2.Name3(value3.ContainingType))
                    {
                        value1.ReportDiagnostic(Diagnostic.Create(Name9, value5, "…2"));
                    }

                    foreach (IParameterSymbol value8 in value3.Parameters)
                    {
                        Location value9 = value8.Locations.FirstOrDefault() ?? value5;
                        if (value2.Name10(value8.Type))
                        {
                            ITypeSymbol value10 = Name6(value8.Type);
                            if (!value10.IsRefLikeType && value8.RefKind is RefKind.Ref or RefKind.Out)
                            {
                                value1.ReportDiagnostic(Diagnostic.Create(Name5, value9, value8.Name));
                            }

                            if (value7)
                            {
                                value1.ReportDiagnostic(Diagnostic.Create(Name9, value9, value8.Name));
                            }
                        }
                        else
                        {
                            Name7(value1.ReportDiagnostic, value8.Type, value9, value2);
                        }
                    }
                }
            // END_CITED
                    private const string Name12 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name9 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name12,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name5 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name12,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name4 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name12,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value11) { }
                    private static bool Name8(global::Microsoft.CodeAnalysis.IMethodSymbol value12, global::System.Threading.CancellationToken value13) { return default!; }
                    private static void Name7(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value14, global::Microsoft.CodeAnalysis.ITypeSymbol? value15, global::Microsoft.CodeAnalysis.Location? value16, Name13.Name1 value17) { }
                    private static global::Microsoft.CodeAnalysis.ITypeSymbol Name6(global::Microsoft.CodeAnalysis.ITypeSymbol value18) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name2(global::Microsoft.CodeAnalysis.IAssemblySymbol? value19) { return default!; }
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value20) { return default!; }
                        internal bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value21) { return default!; }
                    }
                }
            }

            """";

        private const string Source1195 =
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
            namespace CanonicalCase_1195
            {
                public unsafe partial class Name21 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name19(OperationBlockAnalysisContext value1, Name1 value2)
                {
                    if (value2.Name2(value1.OwningSymbol.ContainingAssembly))   // <- MUST-FIRE here
                    {
                        return;
                    }

                    IMethodSymbol? value3 = value1.OwningSymbol as IMethodSymbol;
                    bool value4 = value3?.MethodKind == MethodKind.Destructor;
                    bool value5 = !value1.OwningSymbol.IsStatic && value2.Name3(value1.OwningSymbol.ContainingType);
                    HashSet<IMethodSymbol> value6 = new(SymbolEqualityComparer.Default);

                    foreach (IOperation value7 in value1.OperationBlocks)
                    {
                        foreach (IMethodReferenceOperation value8 in value7.DescendantsAndSelf().OfType<IMethodReferenceOperation>())
                        {
                            if (value8.Method.MethodKind == MethodKind.LocalFunction)
                            {
                                value6.Add(value8.Method.OriginalDefinition);
                            }
                        }
                    }

                    foreach (IOperation value9 in value1.OperationBlocks)
                    {
                        Name4(value1.ReportDiagnostic, value9, value3, value5, value2);

                        foreach (IOperation value10 in value9.DescendantsAndSelf())
                        {
                            if (value4)
                            {
                                if (value10 is IInstanceReferenceOperation && value5)
                                {
                                    continue;
                                }

                                if (value10.Type is not null && value2.Name5(value10.Type))
                                {
                                    value1.ReportDiagnostic(Diagnostic.Create(
                                        Name6,
                                        value10.Syntax.GetLocation(),
                                        Name7(value10.Type).Name,
                                        "…1" + value1.OwningSymbol.ContainingType.Name));
                                    continue;
                                }
                            }

                            if (value10 is IVariableDeclaratorOperation value11)
                            {
                                Name8(value1.ReportDiagnostic, value11.Symbol.Type, value11.Syntax.GetLocation(), value2);
                                if (value11.Initializer?.Value is IOperation value12 && Name9(value12, value2))
                                {
                                    value1.ReportDiagnostic(Diagnostic.Create(Name10, value12.Syntax.GetLocation(), value12.Syntax.ToString()));
                                }
                            }

                            if (value10 is ISimpleAssignmentOperation value13 && Name9(value13.Value, value2))
                            {
                                bool value15 = value3?.MethodKind == MethodKind.Constructor
                                    && value5
                                    && value13.Target is IFieldReferenceOperation value14
                                    && SymbolEqualityComparer.Default.Equals(value14.Field.ContainingType, value3.ContainingType)
                                    && Name11(value13.Value) is IObjectCreationOperation;
                                if (!value15 && value2.Name3(value13.Target.Type))
                                {
                                    value1.ReportDiagnostic(Diagnostic.Create(Name10, value13.Value.Syntax.GetLocation(), value13.Value.Syntax.ToString()));
                                }
                            }

                            if (value10 is IArrayCreationOperation value16 && value16.Type is IArrayTypeSymbol value17 && value2.Name5(value17.ElementType))
                            {
                                value1.ReportDiagnostic(Diagnostic.Create(Name10, value10.Syntax.GetLocation(), Name7(value17.ElementType).Name));
                            }

                            if (value10 is ITupleOperation value18)
                            {
                                foreach (IOperation value19 in value18.Elements)
                                {
                                    if (value19.Type is not null && value2.Name5(value19.Type))
                                    {
                                        value1.ReportDiagnostic(Diagnostic.Create(Name10, value19.Syntax.GetLocation(), value19.Syntax.ToString()));
                                    }
                                }
                            }

                            if (value10 is IObjectCreationOperation value20 && value20.Type is INamedTypeSymbol value21)
                            {
                                Name12(value1.ReportDiagnostic, value21, value10.Syntax.GetLocation(), value2);
                            }

                            if (value10 is IConversionOperation value22 && value22.Operand.Type is not null && value22.Type is not null)
                            {
                                if (value22.Conversion.Exists
                                    && value22.Type.TypeKind != TypeKind.Error
                                    && value22.Operand.Type.TypeKind != TypeKind.Error
                                    && value2.Name5(value22.Operand.Type)
                                    && !SymbolEqualityComparer.Default.Equals(Name7(value22.Operand.Type), Name7(value22.Type))
                                    && !Name13(value22))
                                {
                                    value1.ReportDiagnostic(Diagnostic.Create(Name10, value22.Syntax.GetLocation(), Name7(value22.Operand.Type).Name));
                                }
                            }

                            if (value10 is IReturnOperation value23 && value23.ReturnedValue is { Type: not null } value24
                                && value23.Kind == OperationKind.Return
                                && value2.Name3(value24.Type))
                            {
                                value1.ReportDiagnostic(Diagnostic.Create(Name10, value24.Syntax.GetLocation(), value24.Syntax.ToString()));
                            }

                            if (value10 is IMethodReferenceOperation value25)
                            {
                                if (value25.Instance is { Type: not null } value26 && value2.Name5(value26.Type))
                                {
                                    string value27 = value26 is IInstanceReferenceOperation ? "…2" : value26.Syntax.ToString();
                                    value1.ReportDiagnostic(Diagnostic.Create(Name14, value25.Syntax.GetLocation(), value27));
                                }

                                Name15(value1.ReportDiagnostic, value25.Method, value25.Syntax.GetLocation(), value2);
                            }

                            if (value10 is IAnonymousFunctionOperation value28)
                            {
                                Name16(value1.ReportDiagnostic, value28, value28.Symbol, value5, value2);
                            }
                            else if (value10 is ILocalFunctionOperation value29)
                            {
                                bool value30 = value29.Symbol.IsAsync || Name17(value29);
                                if (value30 || value6.Contains(value29.Symbol.OriginalDefinition))
                                {
                                    Name16(value1.ReportDiagnostic, value29, value29.Symbol, value5, value2);
                                }
                            }

                            if (value10 is IInvocationOperation value31)
                            {
                                Name15(value1.ReportDiagnostic, value31.TargetMethod, value31.Syntax.GetLocation(), value2);
                                if (value31.TargetMethod.ContainingType is INamedTypeSymbol value32)
                                {
                                    Name12(value1.ReportDiagnostic, value32, value31.Syntax.GetLocation(), value2);
                                }

                                foreach (IArgumentOperation value33 in value31.Arguments)
                                {
                                    ITypeSymbol? value34 = value33.Value.Type;
                                    if (value34 is null || !value2.Name5(value34))
                                    {
                                        continue;
                                    }

                                    ITypeSymbol value35 = Name7(value34);
                                    RefKind value36 = value33.Parameter?.RefKind ?? RefKind.None;
                                    if (!value35.IsRefLikeType && value36 is RefKind.Ref or RefKind.Out)
                                    {
                                        value1.ReportDiagnostic(Diagnostic.Create(Name10, value33.Syntax.GetLocation(), value33.Value.Syntax.ToString()));
                                        continue;
                                    }

                                    if (value2.Name3(value35))
                                    {
                                        bool value37 = SymbolEqualityComparer.Default.Equals(value31.TargetMethod.ContainingAssembly, value2.Name18)
                                            && !value31.TargetMethod.IsVirtual
                                            && !value31.TargetMethod.IsAbstract
                                            && value31.TargetMethod.MethodKind != MethodKind.DelegateInvoke;
                                        if (!value37 || (value35.IsValueType && value36 != RefKind.In))
                                        {
                                            value1.ReportDiagnostic(Diagnostic.Create(Name10, value33.Syntax.GetLocation(), value33.Value.Syntax.ToString()));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            // END_CITED
                    private const string Name20 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name14 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name20,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name10 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name20,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name6 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name20,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value38) { }
                    private static void Name16(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value39, global::Microsoft.CodeAnalysis.IOperation value40, global::Microsoft.CodeAnalysis.IMethodSymbol value41, bool value42, Name21.Name1 value43) { }
                    private static void Name4(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value44, global::Microsoft.CodeAnalysis.IOperation value45, global::Microsoft.CodeAnalysis.IMethodSymbol? value46, bool value47, Name21.Name1 value48) { }
                    private static bool Name17(global::Microsoft.CodeAnalysis.IOperation value49) { return default!; }
                    private static bool Name13(global::Microsoft.CodeAnalysis.Operations.IConversionOperation value50) { return default!; }
                    private static bool Name9(global::Microsoft.CodeAnalysis.IOperation value51, Name21.Name1 value52) { return default!; }
                    private static global::Microsoft.CodeAnalysis.IOperation Name11(global::Microsoft.CodeAnalysis.IOperation value53) { return default!; }
                    private static void Name8(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value54, global::Microsoft.CodeAnalysis.ITypeSymbol? value55, global::Microsoft.CodeAnalysis.Location? value56, Name21.Name1 value57) { }
                    private static void Name12(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value58, global::Microsoft.CodeAnalysis.INamedTypeSymbol value59, global::Microsoft.CodeAnalysis.Location? value60, Name21.Name1 value61) { }
                    private static void Name15(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value62, global::Microsoft.CodeAnalysis.IMethodSymbol value63, global::Microsoft.CodeAnalysis.Location? value64, Name21.Name1 value65) { }
                    private static global::Microsoft.CodeAnalysis.ITypeSymbol Name7(global::Microsoft.CodeAnalysis.ITypeSymbol value66) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal global::Microsoft.CodeAnalysis.IAssemblySymbol Name18 { get; }
                        internal bool Name2(global::Microsoft.CodeAnalysis.IAssemblySymbol? value67) { return default!; }
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value68) { return default!; }
                        internal bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value69) { return default!; }
                    }
                }
            }

            """";

        private const string Source1196 =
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
            namespace CanonicalCase_1196
            {
                public unsafe partial class Name21 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name19(OperationBlockAnalysisContext value1, Name1 value2)
                {
                    if (value2.Name2(value1.OwningSymbol.ContainingAssembly))
                    {
                        return;
                    }

                    IMethodSymbol? value3 = value1.OwningSymbol as IMethodSymbol;
                    bool value4 = value3?.MethodKind == MethodKind.Destructor;
                    bool value5 = !value1.OwningSymbol.IsStatic && value2.Name3(value1.OwningSymbol.ContainingType);
                    HashSet<IMethodSymbol> value6 = new(SymbolEqualityComparer.Default);

                    foreach (IOperation value7 in value1.OperationBlocks)
                    {
                        foreach (IMethodReferenceOperation value8 in value7.DescendantsAndSelf().OfType<IMethodReferenceOperation>())
                        {
                            if (value8.Method.MethodKind == MethodKind.LocalFunction)
                            {
                                value6.Add(value8.Method.OriginalDefinition);
                            }
                        }
                    }

                    foreach (IOperation value9 in value1.OperationBlocks)
                    {
                        Name4(value1.ReportDiagnostic, value9, value3, value5, value2);

                        foreach (IOperation value10 in value9.DescendantsAndSelf())
                        {
                            if (value4)
                            {
                                if (value10 is IInstanceReferenceOperation && value5)   // <- MUST-FIRE here
                                {
                                    continue;
                                }

                                if (value10.Type is not null && value2.Name5(value10.Type))
                                {
                                    value1.ReportDiagnostic(Diagnostic.Create(
                                        Name6,
                                        value10.Syntax.GetLocation(),
                                        Name7(value10.Type).Name,
                                        "…1" + value1.OwningSymbol.ContainingType.Name));
                                    continue;
                                }
                            }

                            if (value10 is IVariableDeclaratorOperation value11)
                            {
                                Name8(value1.ReportDiagnostic, value11.Symbol.Type, value11.Syntax.GetLocation(), value2);
                                if (value11.Initializer?.Value is IOperation value12 && Name9(value12, value2))
                                {
                                    value1.ReportDiagnostic(Diagnostic.Create(Name10, value12.Syntax.GetLocation(), value12.Syntax.ToString()));
                                }
                            }

                            if (value10 is ISimpleAssignmentOperation value13 && Name9(value13.Value, value2))
                            {
                                bool value15 = value3?.MethodKind == MethodKind.Constructor
                                    && value5
                                    && value13.Target is IFieldReferenceOperation value14
                                    && SymbolEqualityComparer.Default.Equals(value14.Field.ContainingType, value3.ContainingType)
                                    && Name11(value13.Value) is IObjectCreationOperation;
                                if (!value15 && value2.Name3(value13.Target.Type))
                                {
                                    value1.ReportDiagnostic(Diagnostic.Create(Name10, value13.Value.Syntax.GetLocation(), value13.Value.Syntax.ToString()));
                                }
                            }

                            if (value10 is IArrayCreationOperation value16 && value16.Type is IArrayTypeSymbol value17 && value2.Name5(value17.ElementType))
                            {
                                value1.ReportDiagnostic(Diagnostic.Create(Name10, value10.Syntax.GetLocation(), Name7(value17.ElementType).Name));
                            }

                            if (value10 is ITupleOperation value18)
                            {
                                foreach (IOperation value19 in value18.Elements)
                                {
                                    if (value19.Type is not null && value2.Name5(value19.Type))
                                    {
                                        value1.ReportDiagnostic(Diagnostic.Create(Name10, value19.Syntax.GetLocation(), value19.Syntax.ToString()));
                                    }
                                }
                            }

                            if (value10 is IObjectCreationOperation value20 && value20.Type is INamedTypeSymbol value21)
                            {
                                Name12(value1.ReportDiagnostic, value21, value10.Syntax.GetLocation(), value2);
                            }

                            if (value10 is IConversionOperation value22 && value22.Operand.Type is not null && value22.Type is not null)
                            {
                                if (value22.Conversion.Exists
                                    && value22.Type.TypeKind != TypeKind.Error
                                    && value22.Operand.Type.TypeKind != TypeKind.Error
                                    && value2.Name5(value22.Operand.Type)
                                    && !SymbolEqualityComparer.Default.Equals(Name7(value22.Operand.Type), Name7(value22.Type))
                                    && !Name13(value22))
                                {
                                    value1.ReportDiagnostic(Diagnostic.Create(Name10, value22.Syntax.GetLocation(), Name7(value22.Operand.Type).Name));
                                }
                            }

                            if (value10 is IReturnOperation value23 && value23.ReturnedValue is { Type: not null } value24
                                && value23.Kind == OperationKind.Return
                                && value2.Name3(value24.Type))
                            {
                                value1.ReportDiagnostic(Diagnostic.Create(Name10, value24.Syntax.GetLocation(), value24.Syntax.ToString()));
                            }

                            if (value10 is IMethodReferenceOperation value25)
                            {
                                if (value25.Instance is { Type: not null } value26 && value2.Name5(value26.Type))
                                {
                                    string value27 = value26 is IInstanceReferenceOperation ? "…2" : value26.Syntax.ToString();
                                    value1.ReportDiagnostic(Diagnostic.Create(Name14, value25.Syntax.GetLocation(), value27));
                                }

                                Name15(value1.ReportDiagnostic, value25.Method, value25.Syntax.GetLocation(), value2);
                            }

                            if (value10 is IAnonymousFunctionOperation value28)
                            {
                                Name16(value1.ReportDiagnostic, value28, value28.Symbol, value5, value2);
                            }
                            else if (value10 is ILocalFunctionOperation value29)
                            {
                                bool value30 = value29.Symbol.IsAsync || Name17(value29);
                                if (value30 || value6.Contains(value29.Symbol.OriginalDefinition))
                                {
                                    Name16(value1.ReportDiagnostic, value29, value29.Symbol, value5, value2);
                                }
                            }

                            if (value10 is IInvocationOperation value31)
                            {
                                Name15(value1.ReportDiagnostic, value31.TargetMethod, value31.Syntax.GetLocation(), value2);
                                if (value31.TargetMethod.ContainingType is INamedTypeSymbol value32)
                                {
                                    Name12(value1.ReportDiagnostic, value32, value31.Syntax.GetLocation(), value2);
                                }

                                foreach (IArgumentOperation value33 in value31.Arguments)
                                {
                                    ITypeSymbol? value34 = value33.Value.Type;
                                    if (value34 is null || !value2.Name5(value34))
                                    {
                                        continue;
                                    }

                                    ITypeSymbol value35 = Name7(value34);
                                    RefKind value36 = value33.Parameter?.RefKind ?? RefKind.None;
                                    if (!value35.IsRefLikeType && value36 is RefKind.Ref or RefKind.Out)
                                    {
                                        value1.ReportDiagnostic(Diagnostic.Create(Name10, value33.Syntax.GetLocation(), value33.Value.Syntax.ToString()));
                                        continue;
                                    }

                                    if (value2.Name3(value35))
                                    {
                                        bool value37 = SymbolEqualityComparer.Default.Equals(value31.TargetMethod.ContainingAssembly, value2.Name18)
                                            && !value31.TargetMethod.IsVirtual
                                            && !value31.TargetMethod.IsAbstract
                                            && value31.TargetMethod.MethodKind != MethodKind.DelegateInvoke;
                                        if (!value37 || (value35.IsValueType && value36 != RefKind.In))
                                        {
                                            value1.ReportDiagnostic(Diagnostic.Create(Name10, value33.Syntax.GetLocation(), value33.Value.Syntax.ToString()));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            // END_CITED
                    private const string Name20 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name14 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name20,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name10 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name20,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name6 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name20,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value38) { }
                    private static void Name16(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value39, global::Microsoft.CodeAnalysis.IOperation value40, global::Microsoft.CodeAnalysis.IMethodSymbol value41, bool value42, Name21.Name1 value43) { }
                    private static void Name4(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value44, global::Microsoft.CodeAnalysis.IOperation value45, global::Microsoft.CodeAnalysis.IMethodSymbol? value46, bool value47, Name21.Name1 value48) { }
                    private static bool Name17(global::Microsoft.CodeAnalysis.IOperation value49) => OpaqueStub.Value<bool>();
                    private static bool Name13(global::Microsoft.CodeAnalysis.Operations.IConversionOperation value50) => OpaqueStub.Value<bool>();
                    private static bool Name9(global::Microsoft.CodeAnalysis.IOperation value51, Name21.Name1 value52) => OpaqueStub.Value<bool>();
                    private static global::Microsoft.CodeAnalysis.IOperation Name11(global::Microsoft.CodeAnalysis.IOperation value53) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation>();
                    private static void Name8(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value54, global::Microsoft.CodeAnalysis.ITypeSymbol? value55, global::Microsoft.CodeAnalysis.Location? value56, Name21.Name1 value57) { }
                    private static void Name12(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value58, global::Microsoft.CodeAnalysis.INamedTypeSymbol value59, global::Microsoft.CodeAnalysis.Location? value60, Name21.Name1 value61) { }
                    private static void Name15(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value62, global::Microsoft.CodeAnalysis.IMethodSymbol value63, global::Microsoft.CodeAnalysis.Location? value64, Name21.Name1 value65) { }
                    private static global::Microsoft.CodeAnalysis.ITypeSymbol Name7(global::Microsoft.CodeAnalysis.ITypeSymbol value66) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.ITypeSymbol>();
                    private unsafe partial class Name1
                    {
                        internal global::Microsoft.CodeAnalysis.IAssemblySymbol Name18 { get; }
                        internal bool Name2(global::Microsoft.CodeAnalysis.IAssemblySymbol? value67) => OpaqueStub.Value<bool>();
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value68) => OpaqueStub.Value<bool>();
                        internal bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value69) => OpaqueStub.Value<bool>();
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source1197 =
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
            namespace CanonicalCase_1197
            {
                public unsafe partial class Name21 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name19(OperationBlockAnalysisContext value1, Name1 value2)
                {
                    if (value2.Name2(value1.OwningSymbol.ContainingAssembly))
                    {
                        return;
                    }

                    IMethodSymbol? value3 = value1.OwningSymbol as IMethodSymbol;
                    bool value4 = value3?.MethodKind == MethodKind.Destructor;
                    bool value5 = !value1.OwningSymbol.IsStatic && value2.Name3(value1.OwningSymbol.ContainingType);
                    HashSet<IMethodSymbol> value6 = new(SymbolEqualityComparer.Default);

                    foreach (IOperation value7 in value1.OperationBlocks)
                    {
                        foreach (IMethodReferenceOperation value8 in value7.DescendantsAndSelf().OfType<IMethodReferenceOperation>())
                        {
                            if (value8.Method.MethodKind == MethodKind.LocalFunction)
                            {
                                value6.Add(value8.Method.OriginalDefinition);
                            }
                        }
                    }

                    foreach (IOperation value9 in value1.OperationBlocks)
                    {
                        Name4(value1.ReportDiagnostic, value9, value3, value5, value2);

                        foreach (IOperation value10 in value9.DescendantsAndSelf())
                        {
                            if (value4)
                            {
                                if (value10 is IInstanceReferenceOperation && value5)
                                {
                                    continue;
                                }

                                if (value10.Type is not null && value2.Name5(value10.Type))
                                {
                                    value1.ReportDiagnostic(Diagnostic.Create(
                                        Name6,
                                        value10.Syntax.GetLocation(),
                                        Name7(value10.Type).Name,
                                        "…1" + value1.OwningSymbol.ContainingType.Name));
                                    continue;
                                }
                            }

                            if (value10 is IVariableDeclaratorOperation value11)
                            {
                                Name8(value1.ReportDiagnostic, value11.Symbol.Type, value11.Syntax.GetLocation(), value2);
                                if (value11.Initializer?.Value is IOperation value12 && Name9(value12, value2))
                                {
                                    value1.ReportDiagnostic(Diagnostic.Create(Name10, value12.Syntax.GetLocation(), value12.Syntax.ToString()));
                                }
                            }

                            if (value10 is ISimpleAssignmentOperation value13 && Name9(value13.Value, value2))
                            {
                                bool value15 = value3?.MethodKind == MethodKind.Constructor
                                    && value5
                                    && value13.Target is IFieldReferenceOperation value14
                                    && SymbolEqualityComparer.Default.Equals(value14.Field.ContainingType, value3.ContainingType)
                                    && Name11(value13.Value) is IObjectCreationOperation;
                                if (!value15 && value2.Name3(value13.Target.Type))
                                {
                                    value1.ReportDiagnostic(Diagnostic.Create(Name10, value13.Value.Syntax.GetLocation(), value13.Value.Syntax.ToString()));
                                }
                            }

                            if (value10 is IArrayCreationOperation value16 && value16.Type is IArrayTypeSymbol value17 && value2.Name5(value17.ElementType))
                            {
                                value1.ReportDiagnostic(Diagnostic.Create(Name10, value10.Syntax.GetLocation(), Name7(value17.ElementType).Name));
                            }

                            if (value10 is ITupleOperation value18)
                            {
                                foreach (IOperation value19 in value18.Elements)
                                {
                                    if (value19.Type is not null && value2.Name5(value19.Type))
                                    {
                                        value1.ReportDiagnostic(Diagnostic.Create(Name10, value19.Syntax.GetLocation(), value19.Syntax.ToString()));
                                    }
                                }
                            }

                            if (value10 is IObjectCreationOperation value20 && value20.Type is INamedTypeSymbol value21)
                            {
                                Name12(value1.ReportDiagnostic, value21, value10.Syntax.GetLocation(), value2);
                            }

                            if (value10 is IConversionOperation value22 && value22.Operand.Type is not null && value22.Type is not null)
                            {
                                if (value22.Conversion.Exists
                                    && value22.Type.TypeKind != TypeKind.Error
                                    && value22.Operand.Type.TypeKind != TypeKind.Error
                                    && value2.Name5(value22.Operand.Type)
                                    && !SymbolEqualityComparer.Default.Equals(Name7(value22.Operand.Type), Name7(value22.Type))
                                    && !Name13(value22))
                                {
                                    value1.ReportDiagnostic(Diagnostic.Create(Name10, value22.Syntax.GetLocation(), Name7(value22.Operand.Type).Name));
                                }
                            }

                            if (value10 is IReturnOperation value23 && value23.ReturnedValue is { Type: not null } value24
                                && value23.Kind == OperationKind.Return
                                && value2.Name3(value24.Type))
                            {
                                value1.ReportDiagnostic(Diagnostic.Create(Name10, value24.Syntax.GetLocation(), value24.Syntax.ToString()));
                            }

                            if (value10 is IMethodReferenceOperation value25)
                            {
                                if (value25.Instance is { Type: not null } value26 && value2.Name5(value26.Type))
                                {
                                    string value27 = value26 is IInstanceReferenceOperation ? "…2" : value26.Syntax.ToString();
                                    value1.ReportDiagnostic(Diagnostic.Create(Name14, value25.Syntax.GetLocation(), value27));
                                }

                                Name15(value1.ReportDiagnostic, value25.Method, value25.Syntax.GetLocation(), value2);
                            }

                            if (value10 is IAnonymousFunctionOperation value28)
                            {
                                Name16(value1.ReportDiagnostic, value28, value28.Symbol, value5, value2);
                            }
                            else if (value10 is ILocalFunctionOperation value29)
                            {
                                bool value30 = value29.Symbol.IsAsync || Name17(value29);
                                if (value30 || value6.Contains(value29.Symbol.OriginalDefinition))
                                {
                                    Name16(value1.ReportDiagnostic, value29, value29.Symbol, value5, value2);
                                }
                            }

                            if (value10 is IInvocationOperation value31)
                            {
                                Name15(value1.ReportDiagnostic, value31.TargetMethod, value31.Syntax.GetLocation(), value2);
                                if (value31.TargetMethod.ContainingType is INamedTypeSymbol value32)
                                {
                                    Name12(value1.ReportDiagnostic, value32, value31.Syntax.GetLocation(), value2);
                                }

                                foreach (IArgumentOperation value33 in value31.Arguments)
                                {
                                    ITypeSymbol? value34 = value33.Value.Type;
                                    if (value34 is null || !value2.Name5(value34))   // <- MUST-FIRE here
                                    {
                                        continue;
                                    }

                                    ITypeSymbol value35 = Name7(value34);
                                    RefKind value36 = value33.Parameter?.RefKind ?? RefKind.None;
                                    if (!value35.IsRefLikeType && value36 is RefKind.Ref or RefKind.Out)
                                    {
                                        value1.ReportDiagnostic(Diagnostic.Create(Name10, value33.Syntax.GetLocation(), value33.Value.Syntax.ToString()));
                                        continue;
                                    }

                                    if (value2.Name3(value35))
                                    {
                                        bool value37 = SymbolEqualityComparer.Default.Equals(value31.TargetMethod.ContainingAssembly, value2.Name18)
                                            && !value31.TargetMethod.IsVirtual
                                            && !value31.TargetMethod.IsAbstract
                                            && value31.TargetMethod.MethodKind != MethodKind.DelegateInvoke;
                                        if (!value37 || (value35.IsValueType && value36 != RefKind.In))
                                        {
                                            value1.ReportDiagnostic(Diagnostic.Create(Name10, value33.Syntax.GetLocation(), value33.Value.Syntax.ToString()));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            // END_CITED
                    private const string Name20 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name14 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name20,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name10 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name20,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name6 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name20,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value38) { }
                    private static void Name16(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value39, global::Microsoft.CodeAnalysis.IOperation value40, global::Microsoft.CodeAnalysis.IMethodSymbol value41, bool value42, Name21.Name1 value43) { }
                    private static void Name4(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value44, global::Microsoft.CodeAnalysis.IOperation value45, global::Microsoft.CodeAnalysis.IMethodSymbol? value46, bool value47, Name21.Name1 value48) { }
                    private static bool Name17(global::Microsoft.CodeAnalysis.IOperation value49) => OpaqueStub.Value<bool>();
                    private static bool Name13(global::Microsoft.CodeAnalysis.Operations.IConversionOperation value50) => OpaqueStub.Value<bool>();
                    private static bool Name9(global::Microsoft.CodeAnalysis.IOperation value51, Name21.Name1 value52) => OpaqueStub.Value<bool>();
                    private static global::Microsoft.CodeAnalysis.IOperation Name11(global::Microsoft.CodeAnalysis.IOperation value53) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation>();
                    private static void Name8(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value54, global::Microsoft.CodeAnalysis.ITypeSymbol? value55, global::Microsoft.CodeAnalysis.Location? value56, Name21.Name1 value57) { }
                    private static void Name12(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value58, global::Microsoft.CodeAnalysis.INamedTypeSymbol value59, global::Microsoft.CodeAnalysis.Location? value60, Name21.Name1 value61) { }
                    private static void Name15(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value62, global::Microsoft.CodeAnalysis.IMethodSymbol value63, global::Microsoft.CodeAnalysis.Location? value64, Name21.Name1 value65) { }
                    private static global::Microsoft.CodeAnalysis.ITypeSymbol Name7(global::Microsoft.CodeAnalysis.ITypeSymbol value66) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.ITypeSymbol>();
                    private unsafe partial class Name1
                    {
                        internal global::Microsoft.CodeAnalysis.IAssemblySymbol Name18 { get; }
                        internal bool Name2(global::Microsoft.CodeAnalysis.IAssemblySymbol? value67) => OpaqueStub.Value<bool>();
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value68) => OpaqueStub.Value<bool>();
                        internal bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value69) => OpaqueStub.Value<bool>();
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source1198 =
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
            namespace CanonicalCase_1198
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name6(
                    Action<Diagnostic> value1,
                    IOperation value2,
                    IMethodSymbol value3,
                    bool value4,
                    Name1 value5)
                {
                    bool value6 = false;
                    HashSet<ISymbol> value7 = new(SymbolEqualityComparer.Default);
                    foreach (IOperation value8 in value2.Descendants())
                    {
                        if (value8 is IInstanceReferenceOperation value9 && value4 && value5.Name2(value9.Type))   // <- MUST-NOT-FIRE here
                        {
                            if (!value6)
                            {
                                value6 = true;
                                value1(Diagnostic.Create(Name3, value8.Syntax.GetLocation(), "…1"));
                            }

                            continue;
                        }

                        if (value8 is ILocalReferenceOperation value10
                            && value5.Name4(value10.Local.Type)
                            && !Name5(value10.Local.ContainingSymbol, value3)
                            && value7.Add(value10.Local))
                        {
                            value1(Diagnostic.Create(Name3, value8.Syntax.GetLocation(), value10.Local.Name));
                        }
                        else if (value8 is IParameterReferenceOperation value11
                            && value5.Name4(value11.Parameter.Type)
                            && !Name5(value11.Parameter.ContainingSymbol, value3)
                            && value7.Add(value11.Parameter))
                        {
                            value1(Diagnostic.Create(Name3, value8.Syntax.GetLocation(), value11.Parameter.Name));
                        }
                    }
                }
            // END_CITED
                    private const string Name7 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name3 = new(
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
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value12) { }
                    private static bool Name5(global::Microsoft.CodeAnalysis.ISymbol? value13, global::Microsoft.CodeAnalysis.IMethodSymbol value14) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value15) { return default!; }
                        internal bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value16) { return default!; }
                    }
                }
            }

            """";

        private const string Source1199 =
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
            namespace CanonicalCase_1199
            {
                public sealed unsafe partial class Name10 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name8(
                    Action<Diagnostic> value1,
                    IOperation? value2,
                    bool value3,
                    bool value4,
                    Name1 value5)
                {
                    if (value2 is null || !value3)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    List<IOperation> value6 = [];
                    foreach (IOperation value7 in Name2(value2))
                    {
                        if (Name3(value7))
                        {
                            value6.Add(value7);
                        }
                    }

                    if (value6.Count == 0)
                    {
                        return;
                    }

                    int value9 = value6.Min(static value8 => value8.Syntax.Span.End);
                    HashSet<ISymbol> value10 = new(SymbolEqualityComparer.Default);
                    bool value11 = false;

                    foreach (IOperation value12 in Name2(value2))
                    {
                        if (value12 is IUsingDeclarationOperation value13)
                        {
                            IOperation? value14 = value12.Parent;
                            int value15 = value14?.Syntax.Span.End ?? value2.Syntax.Span.End;
                            foreach (IVariableDeclaratorOperation value17 in value13.DeclarationGroup.Declarations.SelectMany(static value16 => value16.Declarators))
                            {
                                if (value5.Name4(value17.Symbol.Type)
                                    && value6.Any(value18 => value18.Syntax.Span.End > value17.Syntax.SpanStart && value18.Syntax.SpanStart <= value15)
                                    && value10.Add(value17.Symbol))
                                {
                                    value1(Diagnostic.Create(Name5, value17.Syntax.GetLocation(), value17.Symbol.Name));
                                }
                            }
                        }
                        else if (value12 is IUsingOperation value19)
                        {
                            bool value20 = Name2(value19.Body).Any(Name3);
                            if (value20)
                            {
                                if (value19.Resources is IVariableDeclarationGroupOperation value21)
                                {
                                    foreach (IVariableDeclaratorOperation value23 in value21.Declarations.SelectMany(static value22 => value22.Declarators))
                                    {
                                        if (value5.Name4(value23.Symbol.Type) && value10.Add(value23.Symbol))
                                        {
                                            value1(Diagnostic.Create(Name5, value23.Syntax.GetLocation(), value23.Symbol.Name));
                                        }
                                    }
                                }
                                else if (value19.Resources.Type is not null && value5.Name4(value19.Resources.Type))
                                {
                                    value1(Diagnostic.Create(Name5, value19.Resources.Syntax.GetLocation(), value19.Resources.Syntax.ToString()));
                                }
                            }
                        }
                        else if (value12 is ILocalReferenceOperation value24 && value5.Name4(value24.Local.Type))
                        {
                            SyntaxReference? value25 = value24.Local.DeclaringSyntaxReferences.FirstOrDefault();
                            int value26 = value25?.Span.Start ?? 0;
                            bool value27 = Name6(value12);
                            bool value29 = value6.Any(value28 => value26 < value28.Syntax.Span.End && value24.Syntax.SpanStart >= value28.Syntax.Span.End)
                                || value27;
                            if (value29 && value10.Add(value24.Local))
                            {
                                value1(Diagnostic.Create(Name5, value24.Syntax.GetLocation(), value24.Local.Name));
                            }
                        }
                        else if (value12 is IParameterReferenceOperation value30 && value5.Name4(value30.Parameter.Type))
                        {
                            if ((value30.Syntax.SpanStart >= value9 || Name6(value12)) && value10.Add(value30.Parameter))
                            {
                                value1(Diagnostic.Create(Name5, value30.Syntax.GetLocation(), value30.Parameter.Name));
                            }
                        }
                        else if (value12 is IInstanceReferenceOperation value31 && value4 && value5.Name7(value31.Type))
                        {
                            if (!value11 && (value31.Syntax.SpanStart >= value9 || Name6(value12)))
                            {
                                value11 = true;
                                value1(Diagnostic.Create(Name5, value31.Syntax.GetLocation(), "…1"));
                            }
                        }
                    }
                }
            // END_CITED
                    private const string Name9 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name5 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name9,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value32) { }
                    private static void Name22(OperationBlockAnalysisContext value49, Name1 value51)
                    {
                        foreach (IOperation value50 in value49.OperationBlocks)
                        {
                            _ = value50.Syntax;
                            Name20(value49.ReportDiagnostic, value50, value49.OwningSymbol as IMethodSymbol, false, value51);
                        }
                    }
                    private static void Name20(
                        Action<Diagnostic> value40,
                        IOperation value41,
                        IMethodSymbol? value42,
                        bool value43,
                        Name1 value44)
                    {
                        Name8(value40, value41, value42 is { IsAsync: true } || Name21(value41), value43, value44);
                        foreach (IOperation value45 in value41.Descendants())
                        {
                            if (value45 is IAnonymousFunctionOperation value46)
                            {
                                Name8(value40, value46.Body, value46.Symbol.IsAsync || Name21(value46.Body), false, value44);
                            }
                            else if (value45 is ILocalFunctionOperation value47 && value47.Body is not null)
                            {
                                Name8(value40, value47.Body, value47.Symbol.IsAsync || Name21(value47.Body), false, value44);
                            }
                        }
                    }
                    private static bool Name21(IOperation value48) =>
                        Name2(value48).Any(static op => op is IReturnOperation { Kind: OperationKind.YieldReturn or OperationKind.YieldBreak });
                    private static bool Name6(global::Microsoft.CodeAnalysis.IOperation value33) => value33.Parent is ILoopOperation;
                    private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.IOperation> Name2(global::Microsoft.CodeAnalysis.IOperation value34) =>
                        value34.DescendantsAndSelf().Where(op => ReferenceEquals(op, value34) || op is not (IAnonymousFunctionOperation or ILocalFunctionOperation));
                    private static bool Name3(global::Microsoft.CodeAnalysis.IOperation value35) =>
                        value35 is IAwaitOperation or IReturnOperation { Kind: OperationKind.YieldReturn or OperationKind.YieldBreak };
                    private unsafe partial class Name1
                    {
                        internal bool Name7(global::Microsoft.CodeAnalysis.ITypeSymbol? value36) { return default!; }
                        internal bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value37) { return default!; }
                    }
                }
            }

            """";

        private const string Source1200 =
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
            namespace CanonicalCase_1200
            {
                public unsafe partial class Name10 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name8(
                    Action<Diagnostic> value1,
                    IOperation? value2,
                    bool value3,
                    bool value4,
                    Name1 value5)
                {
                    if (value2 is null || !value3)
                    {
                        return;
                    }

                    List<IOperation> value6 = [];
                    foreach (IOperation value7 in Name2(value2))
                    {
                        if (Name3(value7))
                        {
                            value6.Add(value7);
                        }
                    }

                    if (value6.Count == 0)   // <- MUST-NOT-FIRE here
                    {
                        return;
                    }

                    int value9 = value6.Min(static value8 => value8.Syntax.Span.End);
                    HashSet<ISymbol> value10 = new(SymbolEqualityComparer.Default);
                    bool value11 = false;

                    foreach (IOperation value12 in Name2(value2))
                    {
                        if (value12 is IUsingDeclarationOperation value13)
                        {
                            IOperation? value14 = value12.Parent;
                            int value15 = value14?.Syntax.Span.End ?? value2.Syntax.Span.End;
                            foreach (IVariableDeclaratorOperation value17 in value13.DeclarationGroup.Declarations.SelectMany(static value16 => value16.Declarators))
                            {
                                if (value5.Name4(value17.Symbol.Type)
                                    && value6.Any(value18 => value18.Syntax.Span.End > value17.Syntax.SpanStart && value18.Syntax.SpanStart <= value15)
                                    && value10.Add(value17.Symbol))
                                {
                                    value1(Diagnostic.Create(Name5, value17.Syntax.GetLocation(), value17.Symbol.Name));
                                }
                            }
                        }
                        else if (value12 is IUsingOperation value19)
                        {
                            bool value20 = Name2(value19.Body).Any(Name3);
                            if (value20)
                            {
                                if (value19.Resources is IVariableDeclarationGroupOperation value21)
                                {
                                    foreach (IVariableDeclaratorOperation value23 in value21.Declarations.SelectMany(static value22 => value22.Declarators))
                                    {
                                        if (value5.Name4(value23.Symbol.Type) && value10.Add(value23.Symbol))
                                        {
                                            value1(Diagnostic.Create(Name5, value23.Syntax.GetLocation(), value23.Symbol.Name));
                                        }
                                    }
                                }
                                else if (value19.Resources.Type is not null && value5.Name4(value19.Resources.Type))
                                {
                                    value1(Diagnostic.Create(Name5, value19.Resources.Syntax.GetLocation(), value19.Resources.Syntax.ToString()));
                                }
                            }
                        }
                        else if (value12 is ILocalReferenceOperation value24 && value5.Name4(value24.Local.Type))
                        {
                            SyntaxReference? value25 = value24.Local.DeclaringSyntaxReferences.FirstOrDefault();
                            int value26 = value25?.Span.Start ?? 0;
                            bool value27 = Name6(value12);
                            bool value29 = value6.Any(value28 => value26 < value28.Syntax.Span.End && value24.Syntax.SpanStart >= value28.Syntax.Span.End)
                                || value27;
                            if (value29 && value10.Add(value24.Local))
                            {
                                value1(Diagnostic.Create(Name5, value24.Syntax.GetLocation(), value24.Local.Name));
                            }
                        }
                        else if (value12 is IParameterReferenceOperation value30 && value5.Name4(value30.Parameter.Type))
                        {
                            if ((value30.Syntax.SpanStart >= value9 || Name6(value12)) && value10.Add(value30.Parameter))
                            {
                                value1(Diagnostic.Create(Name5, value30.Syntax.GetLocation(), value30.Parameter.Name));
                            }
                        }
                        else if (value12 is IInstanceReferenceOperation value31 && value4 && value5.Name7(value31.Type))
                        {
                            if (!value11 && (value31.Syntax.SpanStart >= value9 || Name6(value12)))
                            {
                                value11 = true;
                                value1(Diagnostic.Create(Name5, value31.Syntax.GetLocation(), "…1"));
                            }
                        }
                    }
                }
            // END_CITED
                    private const string Name9 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name5 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name9,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value32) { }
                    private static bool Name6(global::Microsoft.CodeAnalysis.IOperation value33) { return default!; }
                    private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.IOperation> Name2(global::Microsoft.CodeAnalysis.IOperation value34) { return default!; }
                    private static bool Name3(global::Microsoft.CodeAnalysis.IOperation value35) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name7(global::Microsoft.CodeAnalysis.ITypeSymbol? value36) { return default!; }
                        internal bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value37) { return default!; }
                    }
                }
            }

            """";

        private const string Source1201 =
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
            namespace CanonicalCase_1201
            {
                public unsafe partial class Name2 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static IEnumerable<IOperation> Name1(IOperation value1)
                {
                    Stack<IOperation> value2 = new();
                    value2.Push(value1);
                    while (value2.Count > 0)
                    {
                        IOperation value3 = value2.Pop();
                        yield return value3;
                        foreach (IOperation value4 in value3.ChildOperations)
                        {
                            if (value4 is IAnonymousFunctionOperation or ILocalFunctionOperation)   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            value2.Push(value4);
                        }
                    }
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value5) { }
                }
            }

            """";

        private const string Source1202 =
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
            namespace CanonicalCase_1202
            {
                public unsafe partial class Name2 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static bool Name1(IMethodSymbol value1, CancellationToken value2)
                {
                    foreach (SyntaxReference value3 in value1.DeclaringSyntaxReferences)
                    {
                        SyntaxNode value4 = value3.GetSyntax(value2);
                        foreach (SyntaxNode value5 in value4.DescendantNodes())
                        {
                            if (value5 is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax)   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            if (value5 is YieldStatementSyntax)
                            {
                                return true;
                            }
                        }
                    }

                    return false;
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                }
            }

            """";

        private const string Source1203 =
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
            namespace CanonicalCase_1203
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name5(Action<Diagnostic> value1, ITypeSymbol? value2, Location? value3, Name1 value4)
                {
                    if (value2 is null)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    if (value2 is IArrayTypeSymbol value5)
                    {
                        if (value4.Name2(value5.ElementType))
                        {
                            value1(Diagnostic.Create(Name3, value3 ?? Location.None, Name4(value5.ElementType).Name));
                            return;
                        }

                        Name5(value1, value5.ElementType, value3, value4);
                        return;
                    }

                    if (value2 is INamedTypeSymbol value6)
                    {
                        Name6(value1, value6, value3, value4);
                    }
                }
            // END_CITED
                    private const string Name7 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name3 = new(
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
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value12) { }
                        private static void Name6(Action<Diagnostic> value7, INamedTypeSymbol value8, Location? value9, Name1 value10)
                {
                    if (!value8.IsGenericType)
                    {
                        return;
                    }

                    foreach (ITypeSymbol value11 in value8.TypeArguments)
                    {
                        if (value10.Name2(value11))
                        {
                            value7(Diagnostic.Create(Name3, value9 ?? Location.None, Name4(value11).Name));
                        }
                        else
                        {
                            Name5(value7, value11, value9, value10);
                        }
                    }
                }
                    private static global::Microsoft.CodeAnalysis.ITypeSymbol Name4(global::Microsoft.CodeAnalysis.ITypeSymbol value13) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value14) { return default!; }
                    }
                }
            }

            """";

        private const string Source1204 =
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
            namespace CanonicalCase_1204
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name6(Action<Diagnostic> value1, INamedTypeSymbol value2, Location? value3, Name1 value4)
                {
                    if (!value2.IsGenericType)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    foreach (ITypeSymbol value5 in value2.TypeArguments)
                    {
                        if (value4.Name2(value5))
                        {
                            value1(Diagnostic.Create(Name3, value3 ?? Location.None, Name4(value5).Name));
                        }
                        else
                        {
                            Name5(value1, value5, value3, value4);
                        }
                    }
                }
            // END_CITED
                    private const string Name7 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name3 = new(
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
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value12) { }
                        private static void Name5(Action<Diagnostic> value6, ITypeSymbol? value7, Location? value8, Name1 value9)
                {
                    if (value7 is null)
                    {
                        return;
                    }

                    if (value7 is IArrayTypeSymbol value10)
                    {
                        if (value9.Name2(value10.ElementType))
                        {
                            value6(Diagnostic.Create(Name3, value8 ?? Location.None, Name4(value10.ElementType).Name));
                            return;
                        }

                        Name5(value6, value10.ElementType, value8, value9);
                        return;
                    }

                    if (value7 is INamedTypeSymbol value11)
                    {
                        Name6(value6, value11, value8, value9);
                    }
                }
                    private static global::Microsoft.CodeAnalysis.ITypeSymbol Name4(global::Microsoft.CodeAnalysis.ITypeSymbol value13) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value14) { return default!; }
                    }
                }
            }

            """";

        private const string Source1205 =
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
            namespace CanonicalCase_1205
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name6(Action<Diagnostic> value1, IMethodSymbol value2, Location? value3, Name1 value4)
                {
                    if (!value2.IsGenericMethod)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    foreach (ITypeSymbol value5 in value2.TypeArguments)
                    {
                        if (value4.Name2(value5))
                        {
                            value1(Diagnostic.Create(Name3, value3 ?? Location.None, Name4(value5).Name));
                        }
                        else
                        {
                            Name5(value1, value5, value3, value4);
                        }
                    }
                }
            // END_CITED
                    private const string Name7 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name3 = new(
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
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    private static void Name5(global::System.Action<global::Microsoft.CodeAnalysis.Diagnostic> value7, global::Microsoft.CodeAnalysis.ITypeSymbol? value8, global::Microsoft.CodeAnalysis.Location? value9, Name8.Name1 value10) { }
                    private static global::Microsoft.CodeAnalysis.ITypeSymbol Name4(global::Microsoft.CodeAnalysis.ITypeSymbol value11) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value12) { return default!; }
                    }
                }
            }

            """";

        private const string Source1206 =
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
            namespace CanonicalCase_1206
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value3) { }
                    private unsafe partial class Name7
                    {
            // BEGIN_CITED
                    internal Name7(Compilation value1)
                    {
                        Name1 = value1.Assembly;
                        Name2 = value1.GetTypeByMetadataName(Name3 + "…1");
                        Name4 = Name2?.ContainingAssembly;
                        if (Name4 is null || SymbolEqualityComparer.Default.Equals(Name4, value1.Assembly))   // <- MUST-FIRE here
                        {
                            Name4 = null;
                            Name5 = ImmutableHashSet<INamedTypeSymbol>.Empty;
                            return;
                        }

                        ImmutableHashSet<INamedTypeSymbol>.Builder value2 =
                            ImmutableHashSet.CreateBuilder<INamedTypeSymbol>(SymbolEqualityComparer.Default);
                        Name6(value2, "…2");
                        Name6(value2, "…3");
                        Name6(value2, "…4");
                        Name6(value2, "…5");
                        Name6(value2, "…6");
                        Name6(value2, "…7");
                        Name6(value2, "…8");
                        Name6(value2, "…9");
                        Name6(value2, "…10");
                        Name6(value2, "…11");
                        Name5 = value2.ToImmutable();
                    }
            // END_CITED
                        private const string Name3 = "…";
                        private readonly global::Microsoft.CodeAnalysis.IAssemblySymbol? Name4 = default!;
                        private readonly global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name2 = default!;
                        private readonly global::System.Collections.Immutable.ImmutableHashSet<global::Microsoft.CodeAnalysis.INamedTypeSymbol> Name5 = default!;
                        internal global::Microsoft.CodeAnalysis.IAssemblySymbol Name1 { get; }
                        private void Name6(global::System.Collections.Immutable.ImmutableHashSet<global::Microsoft.CodeAnalysis.INamedTypeSymbol>.Builder value4, string value5) { }
                    }
                }
            }

            """";

        private const string Source1207 =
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
            namespace CanonicalCase_1207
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
                        if (value7.IsImplicitlyDeclared)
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

                        if (value7 is not IFieldSymbol { IsStatic: false, IsConst: false } value9)   // <- MUST-FIRE here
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
                    private static bool Name2(global::Microsoft.CodeAnalysis.INamedTypeSymbol value17, global::Microsoft.CodeAnalysis.CSharp.Syntax.ClassDeclarationSyntax value18) => OpaqueStub.Value<bool>();
                    private static bool Name9(global::Microsoft.CodeAnalysis.INamedTypeSymbol value19) => OpaqueStub.Value<bool>();
                    private static bool Name6(global::Microsoft.CodeAnalysis.INamedTypeSymbol value20, global::Microsoft.CodeAnalysis.IFieldSymbol value21, global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.Diagnostic>.Builder value22, scoped out Name13.Name4 value23) { value23 = OpaqueStub.Value<Name13.Name4>(); return OpaqueStub.Value<bool>(); }
                    private static string Name10(string value24, string value25, string value26, string value27, global::System.Collections.Immutable.ImmutableArray<Name13.Name4> value28, bool value29, bool value30, bool value31) => OpaqueStub.Value<string>();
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
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source1208 =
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
            namespace CanonicalCase_1208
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
                        if (value7.IsImplicitlyDeclared)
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

                        if (!Name6(value1, value9, value3, out Name4 value10))   // <- MUST-NOT-FIRE here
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

        private const string Source1209 =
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
            namespace CanonicalCase_1209
            {
                internal static unsafe partial class Name7
                {
                    internal const int Name2 = 65536;
                    private unsafe partial class Name6 : global::System.IDisposable
                    {
            // BEGIN_CITED
                    internal Name6(bool value1)
                    {
                        if (!value1) return;   // <- MUST-NOT-FIRE here
                        Name1 = GC.AllocateUninitializedArray<byte>(Name2);
                        Name3 = Name4 = Name2;
                        Name5 = 1;
                    }
            // END_CITED
                        private byte[]? Name1 = default!;
                        private long Name3;
                        private long Name4;
                        private long Name5;
                        public void Dispose() { }
                    }
                }
            }

            """";

        private const string Source1210 =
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
            namespace CanonicalCase_1210
            {
                internal static unsafe partial class Name6
                {
                    private unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                    {
            // BEGIN_CITED
                    public override void Initialize(AnalysisContext value1)
                    {
                        value1.EnableConcurrentExecution();
                        value1.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
                        value1.RegisterOperationBlockStartAction(value2 =>
                        {
                            if (!value2.OperationBlocks.Any(Name1)) return;   // <- MUST-FIRE here
                            Interlocked.Increment(ref Name2);
                            if (Interlocked.CompareExchange(ref Name3, 1, 0) != 0) return;
                            string value3 = value2.OwningSymbol.ToDisplayString();
                            Volatile.Write(ref Name4, Stopwatch.GetTimestamp());
                            
                            
                            
                            
                            
                            
                            Name5.TrySetResult(value3);
                            value4.Cancel();
                        });
                    }
            // END_CITED
                        private readonly global::System.Threading.CancellationTokenSource value4;
                        private readonly global::System.Threading.Tasks.TaskCompletionSource<string> Name5 = default!;
                        private int Name2;
                        private int Name3;
                        private long Name4;
                        public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                        private bool Name1(global::Microsoft.CodeAnalysis.IOperation value5) { return default!; }
                    }
                }
            }

            """";

        private const string Source1211 =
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
            namespace CanonicalCase_1211
            {
                internal static unsafe partial class Name6
                {
                    private unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                    {
            // BEGIN_CITED
                    public override void Initialize(AnalysisContext value1)
                    {
                        value1.EnableConcurrentExecution();
                        value1.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
                        value1.RegisterOperationBlockStartAction(value2 =>
                        {
                            if (!value2.OperationBlocks.Any(Name1)) return;
                            Interlocked.Increment(ref Name2);
                            if (Interlocked.CompareExchange(ref Name3, 1, 0) != 0) return;   // <- MUST-NOT-FIRE here
                            string value3 = value2.OwningSymbol.ToDisplayString();
                            Volatile.Write(ref Name4, Stopwatch.GetTimestamp());
                            
                            
                            
                            
                            
                            
                            Name5.TrySetResult(value3);
                            value4.Cancel();
                        });
                    }
            // END_CITED
                        private readonly global::System.Threading.CancellationTokenSource value4;
                        private readonly global::System.Threading.Tasks.TaskCompletionSource<string> Name5 = default!;
                        private int Name2;
                        private int Name3;
                        private long Name4;
                        public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                        private bool Name1(global::Microsoft.CodeAnalysis.IOperation value5) { return default!; }
                    }
                }
            }

            """";

        private const string Source1212 =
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
            namespace CanonicalCase_1212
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
                            if (Volatile.Read(ref Name5) != 0) return;   // <- MUST-NOT-FIRE here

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

        private const string Source1213 =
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
            namespace CanonicalCase_1213
            {
                public enum Name10
                {
                    Name11 = 0,
                    Name12 = 1,
                    Name13 = 0,
                    Name14 = 1,
                }
                public unsafe partial class Name3<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public Name3(int value21 = 0, Name10 value22 = (Name10)0) { }
                    public void Dispose() { }
                }
                internal static unsafe partial class Name9
                {
            // BEGIN_CITED
                private static int Name8(int value1, int? value2, int? value3, string? value4)
                {
                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…1{DateTimeOffset.UtcNow:O}…2{value1}…3{Name1}…4{Environment.ProcessorCount}…5{Name2()}…6"));

                    int[] value5 = [16, 64, 1024, 16384];
                    int[] value6 = [1, 2, 4];
                    bool[] value7 = [false, true];

                    using Name3<int> value8 = new();

                    
                    Name4(value8, value9: 128, value10: 1);
                    Thread.Sleep(150);
                    Name4(value8, value9: 128, value10: 14);
                    Thread.Sleep(250);
                    Name4(value8, value9: 256, value10: 1);
                    Thread.Sleep(150);
                    Name4(value8, value9: 512, value10: 16);
                    Thread.Sleep(350);
                    Name4(value8, value9: 4_000, value10: 1);

                    int value11 = 0;
                    int value12 = 0;
                    int value13 = 0;

                    foreach (bool value14 in value7)
                    {
                        string value15 = value14 ? "…7" : "…8";
                        if (value4 is not null && !string.Equals(value4, value15, StringComparison.OrdinalIgnoreCase))   // <- MUST-FIRE here
                        {
                            continue;
                        }

                        foreach (int value16 in value6)
                        {
                            if (value2 is not null && value2.Value != value16)
                            {
                                continue;
                            }

                            using Name5? value17 = value16 > 1 ? new Name5(value16) : null;
                            foreach (int value18 in value5)
                            {
                                if (value3 is not null && value3.Value != value18)
                                {
                                    continue;
                                }

                                value11++;
                                (bool value19, bool value20) = Name6(value18, value14, value16, value1, value8, value17);
                                if (value19)
                                {
                                    value12++;
                                }

                                if (value20)
                                {
                                    value13++;
                                }
                            }
                        }
                    }

                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…9{value12}…10{value11}…11{value13}…12{value11}…13{Name2()}…14{Name7}"));
                    return value12 == value11 && value13 == value11 ? 0 : 2;
                }
            // END_CITED
                    private const int Name1 = 8;
                    private static string Name2() { return default!; }
                    private static long Name7;
                    private static void Name4(Name3<int> value23, int value9, int value10) { }
                    private static (bool Name15, bool Name16) Name6(int value24, bool value25, int value26, int value27, Name3<int> value28, Name9.Name5? value29) { return default!; }
                    private unsafe partial class Name5 : global::System.IDisposable
                    {
                        internal Name5(int value30) { }
                        public void Dispose() { }
                    }
                }
            }

            """";

        private const string Source1214 =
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
            namespace CanonicalCase_1214
            {
                public enum Name10
                {
                    Name11 = 0,
                    Name12 = 1,
                    Name13 = 0,
                    Name14 = 1,
                }
                public unsafe partial class Name3<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public Name3(int value21 = 0, Name10 value22 = (Name10)0) { }
                    public void Dispose() { }
                }
                internal static unsafe partial class Name9
                {
            // BEGIN_CITED
                private static int Name8(int value1, int? value2, int? value3, string? value4)
                {
                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…1{DateTimeOffset.UtcNow:O}…2{value1}…3{Name1}…4{Environment.ProcessorCount}…5{Name2()}…6"));

                    int[] value5 = [16, 64, 1024, 16384];
                    int[] value6 = [1, 2, 4];
                    bool[] value7 = [false, true];

                    using Name3<int> value8 = new();

                    
                    Name4(value8, value9: 128, value10: 1);
                    Thread.Sleep(150);
                    Name4(value8, value9: 128, value10: 14);
                    Thread.Sleep(250);
                    Name4(value8, value9: 256, value10: 1);
                    Thread.Sleep(150);
                    Name4(value8, value9: 512, value10: 16);
                    Thread.Sleep(350);
                    Name4(value8, value9: 4_000, value10: 1);

                    int value11 = 0;
                    int value12 = 0;
                    int value13 = 0;

                    foreach (bool value14 in value7)
                    {
                        string value15 = value14 ? "…7" : "…8";
                        if (value4 is not null && !string.Equals(value4, value15, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        foreach (int value16 in value6)
                        {
                            if (value2 is not null && value2.Value != value16)   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            using Name5? value17 = value16 > 1 ? new Name5(value16) : null;
                            foreach (int value18 in value5)
                            {
                                if (value3 is not null && value3.Value != value18)
                                {
                                    continue;
                                }

                                value11++;
                                (bool value19, bool value20) = Name6(value18, value14, value16, value1, value8, value17);
                                if (value19)
                                {
                                    value12++;
                                }

                                if (value20)
                                {
                                    value13++;
                                }
                            }
                        }
                    }

                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…9{value12}…10{value11}…11{value13}…12{value11}…13{Name2()}…14{Name7}"));
                    return value12 == value11 && value13 == value11 ? 0 : 2;
                }
            // END_CITED
                    private const int Name1 = 8;
                    private static string Name2() { return default!; }
                    private static long Name7;
                    private static void Name4(Name3<int> value23, int value9, int value10) { }
                    private static (bool Name15, bool Name16) Name6(int value24, bool value25, int value26, int value27, Name3<int> value28, Name9.Name5? value29) { return default!; }
                    private unsafe partial class Name5 : global::System.IDisposable
                    {
                        internal Name5(int value30) { }
                        public void Dispose() { }
                    }
                }
            }

            """";

        private const string Source1215 =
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
            namespace CanonicalCase_1215
            {
                public enum Name10
                {
                    Name11 = 0,
                    Name12 = 1,
                    Name13 = 0,
                    Name14 = 1,
                }
                public unsafe partial class Name3<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public Name3(int value21 = 0, Name10 value22 = (Name10)0) { }
                    public void Dispose() { }
                }
                internal static unsafe partial class Name9
                {
            // BEGIN_CITED
                private static int Name8(int value1, int? value2, int? value3, string? value4)
                {
                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…1{DateTimeOffset.UtcNow:O}…2{value1}…3{Name1}…4{Environment.ProcessorCount}…5{Name2()}…6"));

                    int[] value5 = [16, 64, 1024, 16384];
                    int[] value6 = [1, 2, 4];
                    bool[] value7 = [false, true];

                    using Name3<int> value8 = new();

                    
                    Name4(value8, value9: 128, value10: 1);
                    Thread.Sleep(150);
                    Name4(value8, value9: 128, value10: 14);
                    Thread.Sleep(250);
                    Name4(value8, value9: 256, value10: 1);
                    Thread.Sleep(150);
                    Name4(value8, value9: 512, value10: 16);
                    Thread.Sleep(350);
                    Name4(value8, value9: 4_000, value10: 1);

                    int value11 = 0;
                    int value12 = 0;
                    int value13 = 0;

                    foreach (bool value14 in value7)
                    {
                        string value15 = value14 ? "…7" : "…8";
                        if (value4 is not null && !string.Equals(value4, value15, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        foreach (int value16 in value6)
                        {
                            if (value2 is not null && value2.Value != value16)
                            {
                                continue;
                            }

                            using Name5? value17 = value16 > 1 ? new Name5(value16) : null;
                            foreach (int value18 in value5)
                            {
                                if (value3 is not null && value3.Value != value18)   // <- MUST-FIRE here
                                {
                                    continue;
                                }

                                value11++;
                                (bool value19, bool value20) = Name6(value18, value14, value16, value1, value8, value17);
                                if (value19)
                                {
                                    value12++;
                                }

                                if (value20)
                                {
                                    value13++;
                                }
                            }
                        }
                    }

                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…9{value12}…10{value11}…11{value13}…12{value11}…13{Name2()}…14{Name7}"));
                    return value12 == value11 && value13 == value11 ? 0 : 2;
                }
            // END_CITED
                    private const int Name1 = 8;
                    private static string Name2() { return default!; }
                    private static long Name7;
                    private static void Name4(Name3<int> value23, int value9, int value10) { }
                    private static (bool Name15, bool Name16) Name6(int value24, bool value25, int value26, int value27, Name3<int> value28, Name9.Name5? value29) { return default!; }
                    private unsafe partial class Name5 : global::System.IDisposable
                    {
                        internal Name5(int value30) { }
                        public void Dispose() { }
                    }
                }
            }

            """";

        private const string Source1216 =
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
            namespace CanonicalCase_1216
            {
                internal static unsafe partial class Name12
                {
                    private unsafe partial class Name14 : global::System.IDisposable
                    {
            // BEGIN_CITED
                    internal void Name11(
                        bool value1)
                    {
                        if (Name1 is null
                            || Name2 is null)
                        {
                            return;
                        }

                        Name3 value2 =
                            Name1.Name4();
                        Name3 value3 =
                            Name2.Name4();
                        long value4 = checked(
                            value2.Name5
                            + value3.Name5);
                        long value5 = checked(
                            value2.Name6
                            + value3.Name6);
                        if (value1)   // <- MUST-NOT-FIRE here
                        {
                            Name7 = value4;
                            Name8 = value5;
                            return;
                        }

                        Name9 = value4;
                        Name10 = value5;
                    }
            // END_CITED
                        private Name13<ulong>? Name1 = default!;
                        private Name13<ushort>? Name2 = default!;
                        private long Name9;
                        private long Name10;
                        private long Name7;
                        private long Name8;
                        public void Dispose() { }
                    }
                }
                public unsafe partial class Name13<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public Name3 Name4() { return default!; }
                    public void Dispose() { }
                }
                public unsafe readonly partial record struct Name3
                {
                    public long Name6 { get; init; }
                    public long Name5 { get; init; }
                }
            }

            """";

        private const string Source1217 =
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
            namespace CanonicalCase_1217
            {
                public unsafe partial class Name1<TParam2> : global::System.IDisposable where TParam2 : unmanaged
                {
                    public Name12<TParam2> Name13(int value14, Name19<TParam2> value15) { return default!; }
                    public void Dispose() { }
                }
                public unsafe readonly ref partial struct Name12<TParam3> where TParam3 : unmanaged
                {
                    public TParam4 Name15<TParam4>(Name20<TParam3, TParam4> value16) { return default!; }
                    public void Dispose() { }
                }
                internal static unsafe partial class Name18
                {
                    private static void Name8<TParam5>(TParam5[] value17, global::System.Span<TParam5> value18, int value19) { }
                        private static void Name9<TParam1>(
                    ReadOnlySpan<TParam1> value10,
                    TParam1[] value11,
                    int value12)
                    where TParam1 : IEquatable<TParam1>
                {
                    if (value10.Length != checked(value11.Length * value12))
                    {
                        throw new InvalidDataException(
                            "…1");
                    }

                    for (int value13 = 0; value13 < value12; value13++)
                    {
                        if (!value10.Slice(value13 * value11.Length, value11.Length)
                            .SequenceEqual(value11))
                        {
                            throw new InvalidDataException(
                                "…2");
                        }
                    }
                }
                    private static void Name4(global::System.Security.Cryptography.IncrementalHash value20, int value21) { }
                    private unsafe partial class Name23 : global::System.IDisposable
                    {
            // BEGIN_CITED
                    private void Name17(
                        IncrementalHash value1,
                        int value2,
                        Name1<ulong>? value3)
                    {
                        int value4 = checked(
                            value2 * Name2.Name3.Length);
                        Name4(value1, value4);
                        if (value4 == 0)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        if (Name5
                            == Name6.Name7)
                        {
                            ulong[] value5 = ArrayPool<ulong>.Shared.Rent(
                                value4);
                            try
                            {
                                Span<ulong> value6 = value5.AsSpan(0, value4);
                                Name8(
                                    Name2.Name3,
                                    value6,
                                    value2);
                                Name9(
                                    value6,
                                    Name2.Name3,
                                    value2);
                                value1.AppendData(MemoryMarshal.AsBytes(value6));
                            }
                            finally
                            {
                                ArrayPool<ulong>.Shared.Return(
                                    value5,
                                    clearArray: false);
                            }

                            return;
                        }

                        Name10.Name11 = value2;
                        Name12<ulong> value7 = value3!.Name13(
                            value4,
                            Name10.Name14);
                        try
                        {
                            value7.Name15(value8 =>
                            {
                                ReadOnlySpan<ulong> value9 = value8.Name16();
                                Name9(
                                    value9,
                                    Name2.Name3,
                                    value2);
                                value1.AppendData(MemoryMarshal.AsBytes(value9));
                                return 0;
                            });
                        }
                        finally
                        {
                            value7.Dispose();
                        }
                    }
            // END_CITED
                        private readonly Name6 Name5;

                        private readonly Name18.Name24 Name2;
                        private readonly Name18.Name25 Name10;
                        public Name23(Name6 value30, Name18.Name24 value31, Name18.Name25 value32) { Name5 = value30; Name2 = value31; Name10 = value32; }
                        public void Dispose() { }
                    }
                    private unsafe partial class Name24
                    {
                        internal Name24(ulong[] value33) { Name3 = value33; }
                        internal ulong[] Name3 { get; }
                    }
                    private unsafe partial class Name25
                    {
                        internal int Name11 { get; set; }
                        internal Name19<ulong> Name14 { get; }
                    }
                }
                public unsafe delegate void Name19<TParam6>(scoped Name22<TParam6> value22);
                public unsafe delegate TParam8 Name20<TParam7, TParam8>(scoped Name21<TParam7> value23);
                public unsafe readonly ref partial struct Name21<TParam9>
                {
                    public global::System.Span<TParam9> Name16() { return default!; }
                }
                public unsafe readonly ref partial struct Name22<TParam10>
                {
                }
                internal enum Name6
                {
                    Name7 = 0,
                    Name26 = 1,
                }
            }

            """";

        private const string Source1218 =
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
            namespace CanonicalCase_1218
            {
                public unsafe partial class Name1<TParam2> : global::System.IDisposable where TParam2 : unmanaged
                {
                    public Name12<TParam2> Name13(int value14, Name19<TParam2> value15) { return default!; }
                    public void Dispose() { }
                }
                public unsafe readonly ref partial struct Name12<TParam3> where TParam3 : unmanaged
                {
                    public TParam4 Name15<TParam4>(Name20<TParam3, TParam4> value16) { return default!; }
                    public void Dispose() { }
                }
                internal static unsafe partial class Name18
                {
                    private static void Name8<TParam5>(TParam5[] value17, global::System.Span<TParam5> value18, int value19) { }
                        private static void Name9<TParam1>(
                    ReadOnlySpan<TParam1> value10,
                    TParam1[] value11,
                    int value12)
                    where TParam1 : IEquatable<TParam1>
                {
                    if (value10.Length != checked(value11.Length * value12))
                    {
                        throw new InvalidDataException(
                            "…1");
                    }

                    for (int value13 = 0; value13 < value12; value13++)
                    {
                        if (!value10.Slice(value13 * value11.Length, value11.Length)
                            .SequenceEqual(value11))
                        {
                            throw new InvalidDataException(
                                "…2");
                        }
                    }
                }
                    private static void Name4(global::System.Security.Cryptography.IncrementalHash value20, int value21) { }
                    private unsafe partial class Name23 : global::System.IDisposable
                    {
            // BEGIN_CITED
                    private void Name17(
                        IncrementalHash value1,
                        int value2,
                        Name1<ushort>? value3)
                    {
                        int value4 = checked(
                            value2
                            * Name2.Name3.Length);
                        Name4(value1, value4);
                        if (value4 == 0)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        if (Name5
                            == Name6.Name7)
                        {
                            ushort[] value5 = ArrayPool<ushort>.Shared.Rent(
                                value4);
                            try
                            {
                                Span<ushort> value6 = value5.AsSpan(0, value4);
                                Name8(
                                    Name2.Name3,
                                    value6,
                                    value2);
                                Name9(
                                    value6,
                                    Name2.Name3,
                                    value2);
                                value1.AppendData(MemoryMarshal.AsBytes(value6));
                            }
                            finally
                            {
                                ArrayPool<ushort>.Shared.Return(
                                    value5,
                                    clearArray: false);
                            }

                            return;
                        }

                        Name10.Name11 = value2;
                        Name12<ushort> value7 = value3!.Name13(
                            value4,
                            Name10.Name14);
                        try
                        {
                            value7.Name15(value8 =>
                            {
                                ReadOnlySpan<ushort> value9 = value8.Name16();
                                Name9(
                                    value9,
                                    Name2.Name3,
                                    value2);
                                value1.AppendData(MemoryMarshal.AsBytes(value9));
                                return 0;
                            });
                        }
                        finally
                        {
                            value7.Dispose();
                        }
                    }
            // END_CITED
                        private readonly Name6 Name5;

                        private readonly Name18.Name24 Name2;
                        private readonly Name18.Name25 Name10;
                        public Name23(Name6 value30, Name18.Name24 value31, Name18.Name25 value32) { Name5 = value30; Name2 = value31; Name10 = value32; }
                        public void Dispose() { }
                    }
                    private unsafe partial class Name24
                    {
                        internal Name24(ushort[] value33) { Name3 = value33; }
                        internal ushort[] Name3 { get; }
                    }
                    private unsafe partial class Name25
                    {
                        internal int Name11 { get; set; }
                        internal Name19<ushort> Name14 { get; }
                    }
                }
                public unsafe delegate void Name19<TParam6>(scoped Name22<TParam6> value22);
                public unsafe delegate TParam8 Name20<TParam7, TParam8>(scoped Name21<TParam7> value23);
                public unsafe readonly ref partial struct Name21<TParam9>
                {
                    public global::System.Span<TParam9> Name16() { return default!; }
                }
                public unsafe readonly ref partial struct Name22<TParam10>
                {
                }
                internal enum Name6
                {
                    Name7 = 0,
                    Name26 = 1,
                }
            }

            """";

        private const string Source1219 =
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
            namespace CanonicalCase_1219
            {
                internal unsafe readonly partial record struct Name1
                {
                    public int Name2 { get; init; }
                    public int Name3 { get; init; }
                }
                internal static unsafe partial class Name5
                {
                    private unsafe partial class Name6
                    {
            // BEGIN_CITED
                    private static void Name4(
                        Name1[] value1,
                        int value2,
                        int value3,
                        int value4,
                        int value5,
                        bool value6)
                    {
                        if (value4 == 0)   // <- MUST-NOT-FIRE here
                        {
                            return;
                        }

                        if (value3 == 0)
                        {
                            throw new ArgumentException(
                                "…1",
                                nameof(value3));
                        }

                        if (value4 > checked(value3 * value5))
                        {
                            throw new ArgumentException(
                                "…2", nameof(value4));
                        }

                        int value7 = value4 / value5;
                        int value8 = value4 % value5;
                        for (int value9 = 0; value9 < value7; value9++)
                        {
                            int value10 = value2 + checked(
                                (int)((long)value9 * value3 / value7));
                            value1[value10] = value6
                                ? value1[value10] with
                                {
                                    Name2 = value5
                                }
                                : value1[value10] with
                                {
                                    Name3 = value5
                                };
                        }

                        if (value8 == 0)
                        {
                            return;
                        }

                        for (int value11 = value3 - 1;
                            value11 >= 0;
                            value11--)
                        {
                            int value12 = value2 + value11;
                            int value13 = value6
                                ? value1[value12].Name2
                                : value1[value12].Name3;
                            if (value13 != 0)
                            {
                                continue;
                            }

                            value1[value12] = value6
                                ? value1[value12] with
                                {
                                    Name2 = value8
                                }
                                : value1[value12] with
                                {
                                    Name3 = value8
                                };
                            return;
                        }

                        throw new InvalidOperationException(
                            "…3");
                    }
            // END_CITED
                    }
                }
            }

            """";

        private const string Source1220 =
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
            namespace CanonicalCase_1220
            {
                internal unsafe readonly partial record struct Name1
                {
                    public int Name2 { get; init; }
                    public int Name3 { get; init; }
                }
                internal static unsafe partial class Name5
                {
                    private unsafe partial class Name6
                    {
            // BEGIN_CITED
                    private static void Name4(
                        Name1[] value1,
                        int value2,
                        int value3,
                        int value4,
                        int value5,
                        bool value6)
                    {
                        if (value4 == 0)
                        {
                            return;
                        }

                        if (value3 == 0)
                        {
                            throw new ArgumentException(
                                "…1",
                                nameof(value3));
                        }

                        if (value4 > checked(value3 * value5))
                        {
                            throw new ArgumentException(
                                "…2", nameof(value4));
                        }

                        int value7 = value4 / value5;
                        int value8 = value4 % value5;
                        for (int value9 = 0; value9 < value7; value9++)
                        {
                            int value10 = value2 + checked(
                                (int)((long)value9 * value3 / value7));
                            value1[value10] = value6
                                ? value1[value10] with
                                {
                                    Name2 = value5
                                }
                                : value1[value10] with
                                {
                                    Name3 = value5
                                };
                        }

                        if (value8 == 0)   // <- MUST-NOT-FIRE here
                        {
                            return;
                        }

                        for (int value11 = value3 - 1;
                            value11 >= 0;
                            value11--)
                        {
                            int value12 = value2 + value11;
                            int value13 = value6
                                ? value1[value12].Name2
                                : value1[value12].Name3;
                            if (value13 != 0)
                            {
                                continue;
                            }

                            value1[value12] = value6
                                ? value1[value12] with
                                {
                                    Name2 = value8
                                }
                                : value1[value12] with
                                {
                                    Name3 = value8
                                };
                            return;
                        }

                        throw new InvalidOperationException(
                            "…3");
                    }
            // END_CITED
                    }
                }
            }

            """";

        private const string Source1221 =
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
            namespace CanonicalCase_1221
            {
                internal unsafe readonly partial record struct Name1
                {
                    public int Name2 { get; init; }
                    public int Name3 { get; init; }
                }
                internal static unsafe partial class Name5
                {
                    private unsafe partial class Name6
                    {
            // BEGIN_CITED
                    private static void Name4(
                        Name1[] value1,
                        int value2,
                        int value3,
                        int value4,
                        int value5,
                        bool value6)
                    {
                        if (value4 == 0)
                        {
                            return;
                        }

                        if (value3 == 0)
                        {
                            throw new ArgumentException(
                                "…1",
                                nameof(value3));
                        }

                        if (value4 > checked(value3 * value5))
                        {
                            throw new ArgumentException(
                                "…2", nameof(value4));
                        }

                        int value7 = value4 / value5;
                        int value8 = value4 % value5;
                        for (int value9 = 0; value9 < value7; value9++)
                        {
                            int value10 = value2 + checked(
                                (int)((long)value9 * value3 / value7));
                            value1[value10] = value6
                                ? value1[value10] with
                                {
                                    Name2 = value5
                                }
                                : value1[value10] with
                                {
                                    Name3 = value5
                                };
                        }

                        if (value8 == 0)
                        {
                            return;
                        }

                        for (int value11 = value3 - 1;
                            value11 >= 0;
                            value11--)
                        {
                            int value12 = value2 + value11;
                            int value13 = value6
                                ? value1[value12].Name2
                                : value1[value12].Name3;
                            if (value13 != 0)   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            value1[value12] = value6
                                ? value1[value12] with
                                {
                                    Name2 = value8
                                }
                                : value1[value12] with
                                {
                                    Name3 = value8
                                };
                            return;
                        }

                        throw new InvalidOperationException(
                            "…3");
                    }
            // END_CITED
                    }
                }
            }

            """";

        private const string Source1222 =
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
            namespace CanonicalCase_1222
            {
                public unsafe partial class Name4<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public void Dispose() { }
                }
                internal static unsafe partial class Name9
                {
            // BEGIN_CITED
                private static Name1 Name8(
                    Name1 value1,
                    int value2)
                {
                    List<Name2> value3 = [];
                    MetadataReference[] value4 =
                    [
                        .. Name3(),
                        MetadataReference.CreateFromFile(typeof(Name4<int>).Assembly.Location)
                    ];

                    for (int value5 = 0; value5 < value1.Name5.Count; value5++)
                    {
                        if (value5 < value2)   // <- MUST-NOT-FIRE here
                        {
                            value3.Add(value1.Name5[value5]);
                            continue;
                        }

                        SyntaxTree value7 = CSharpSyntaxTree.ParseText(
                            Name6(value5, value6: value5 == value2),
                            new CSharpParseOptions(LanguageVersion.CSharp13),
                            $"…1{value5}…2");
                        List<MetadataReference> value8 = [.. value4];
                        if (value3.Count > 0)
                        {
                            value8.Add(value3[^1].Name7.ToMetadataReference());
                        }

                        CSharpCompilation value9 = CSharpCompilation.Create(
                            $"…3{value5}…4",
                            [value7],
                            value8,
                            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));
                        value3.Add(new Name2(value5, value9, value7));
                    }

                    return new Name1(value3);
                }
            // END_CITED
                    private static string Name6(int value12, bool value6 = false) { return default!; }
                        private static IEnumerable<MetadataReference> Name3()
                {
                    string value10 = AppContext.GetData("…1") as string
                        ?? throw new InvalidOperationException("…2");
                    return value10.Split(Path.PathSeparator).Select(value11 => MetadataReference.CreateFromFile(value11));
                }
                    private unsafe partial class Name1
                    {
                        internal Name1(global::System.Collections.Generic.IReadOnlyList<Name9.Name2> value13) { }
                        internal global::System.Collections.Generic.IReadOnlyList<Name9.Name2> Name5 { get; }
                    }
                    private unsafe partial record Name2
                    {
                        public Name2(int value14, global::Microsoft.CodeAnalysis.CSharp.CSharpCompilation value15, global::Microsoft.CodeAnalysis.SyntaxTree value16) { }
                        public global::Microsoft.CodeAnalysis.CSharp.CSharpCompilation Name7 { get; init; }
                    }
                }
            }

            """";

        private const string Source1223 =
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
            namespace CanonicalCase_1223
            {
                internal unsafe partial class Name5
                {
                    internal static nint Name6<TParam2>(global::System.Span<TParam2> value7) { return default!; }
                }
                internal unsafe readonly partial struct Name8<TParam1> where TParam1 : global::System.Numerics.INumber<TParam1>
                {
            // BEGIN_CITED
                
                
                private static void Name7(scoped Span<TParam1> value1, scoped in (long Name1, long Name2, global::System.Collections.Concurrent.ConcurrentDictionary<nint, byte>? Name3, bool Name4) value2)
                {
                    StringBuilder value3 = new();
                    value3.Append(CultureInfo.InvariantCulture, $"…1{typeof(TParam1).Name}…2{Name5.Name6(value1)}…3{value1.Length}…4{value2.Name1}…5{value2.Name2}…6");
                    int value4 = 0;
                    int value5 = 0;
                    while (value4 < value1.Length && value5 < 16)
                    {
                        if (value1[value4] == TParam1.CreateTruncating(value2.Name1 + (value2.Name2 * value4)))   // <- MUST-NOT-FIRE here
                        {
                            value4++;
                            continue;
                        }

                        int value6 = value4;
                        while (value6 + 1 < value1.Length && value1[value6 + 1] != TParam1.CreateTruncating(value2.Name1 + (value2.Name2 * (value6 + 1))))
                        {
                            value6++;
                        }

                        value3.Append(CultureInfo.InvariantCulture, $"…7{value4}…8{value6}…9{TParam1.CreateTruncating(value2.Name1 + (value2.Name2 * value4))}…10{TParam1.CreateTruncating(value2.Name1 + (value2.Name2 * value6))}…11{value1[value4]}…12{value1[value6]}");
                        value4 = value6 + 1;
                        value5++;
                    }

                    Console.Error.WriteLine(value3.ToString());
                }
            // END_CITED
                }
            }

            """";

        private const string Source1224 =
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
            namespace CanonicalCase_1224
            {
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                internal static unsafe partial class Name21
                {
            // BEGIN_CITED
                internal static Task<int> Name8(string[] value1)
                {
                    value1 = value1[1..];
                    if (value1.Length > 0 && value1[0] is "…1")
                    {
                        string value2 = value1[1];
                        Name1 value3 = Enum.Parse<Name1>(value1[2], ignoreCase: true);
                        int value4 = int.Parse(value1[3], CultureInfo.InvariantCulture);
                        bool value5 = value1[4] is "…2";
                        int value6 = int.Parse(value1[5], CultureInfo.InvariantCulture);
                        int value7 = value1.Length > 6 ? int.Parse(value1[6], CultureInfo.InvariantCulture) : 2;
                        for (int value8 = 0; value8 < 36; value8++)
                        {
                            _ = Name2(value2, value3, 0, value4, value5, 16, value7);
                        }
                        _ = Name2(value2, value3, 0, value4, value5, Math.Max(64, value6 / 8), value7);
                        _ = Name2(value2, value3, 0, value4, value5, value6, value7);
                        return Task.FromResult(Name3 == long.MinValue ? 1 : 0);
                    }

                    string? value9 = Name4(value1, "…3");
                    int? value11 = Name4(value1, "…4") is string value10 ? int.Parse(value10, CultureInfo.InvariantCulture) : null;
                    int? value13 = Name4(value1, "…5") is string value12 ? int.Parse(value12, CultureInfo.InvariantCulture) : null;
                    int? value15 = Name4(value1, "…6") is string value14 ? int.Parse(value14, CultureInfo.InvariantCulture) : null;
                    int value17 = Name4(value1, "…7") is string value16 ? int.Parse(value16, CultureInfo.InvariantCulture) : 12;

                    Name5(value9);

                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                        $"…8{DateTimeOffset.UtcNow:O}…9{value17}…10{Environment.ProcessorCount}…11{Name6()}…12"));

                    int[] value18 = [64, 4096, 65536, 131072, 1048576, 2097152];
                    int value19 = 0;
                    int value20 = 0;

                    if (value9 is null || string.Equals(value9, "…13", StringComparison.OrdinalIgnoreCase))
                    {
                        foreach (int value21 in new[] { 1, 2, 4 })
                        {
                            if (value11 is not null && value11.Value != value21)   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            foreach (bool value22 in new[] { false, true })
                            {
                                if (value15 is not null && (value15.Value != 0) != value22)
                                {
                                    continue;
                                }

                                foreach (int value23 in value18)
                                {
                                    if (value13 is not null && value13.Value != value23)
                                    {
                                        continue;
                                    }

                                    value19++;
                                    if (Name7("…14", value21, value23, value22, value17))
                                    {
                                        value20++;
                                    }
                                }
                            }
                        }
                    }

                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                        $"…15{value20}…16{value19}…17{Name6()}…18{Name3}"));
                    return Task.FromResult(value20 == value19 ? 0 : 2);
                }
            // END_CITED
                    private static long Name3;
                    private static int Name11;
                    private static void Name5(string? value32) { }
                    private static bool Name7(string value33, int value34, int value35, bool value36, int value37) { return default!; }
                        private static long Name2(string value24, Name1 value25, int value26, int value27, bool value28, int value29, int value30)
                {
                    if (!string.Equals(value24, "…1", StringComparison.Ordinal))
                    {
                        throw new ArgumentException(value24, nameof(value24));
                    }

                    int value31 = value26 switch
                    {
                        0 => Name9.Name10(Name11),
                        1 => Name12.Name13(Name11),
                        2 => Name14.Name15(Name11),
                        _ => Name16.Name17(Name11),
                    };
                    Interlocked.Add(ref Name3, value31);

                    if (value30 == 1)
                    {
                        Name18(value25, value26, value27, value28, value29);
                    }
                    else
                    {
                        Name19(value30).Name20(value25, value26, value27, value28, value29);
                    }

                    return (long)value29 * value30;
                }
                    private static void Name18(Name21.Name1 value38, int value39, int value40, bool value41, int value42) { }
                    private static Name21.Name22 Name19(int value43) { return default!; }
                    private static string? Name4(string[] value44, string value45) => OpaqueStub.Value<string?>();
                    private static string Name6() { return default!; }
                    private enum Name1
                    {
                        Name23 = 0,
                        Name24 = 1,
                        Name25 = 2,
                    }
                    private unsafe readonly partial struct Name12
                    {
                        public static int Name13(int value46) { return default!; }
                    }
                    private unsafe readonly partial struct Name14
                    {
                        public static int Name15(int value47) { return default!; }
                    }
                    private unsafe readonly partial struct Name16
                    {
                        public static int Name17(int value48) { return default!; }
                    }
                    private unsafe partial class Name22 : global::System.IDisposable
                    {
                        public void Name20(Name21.Name1 value49, int value50, int value51, bool value52, int value53) { }
                        public void Dispose() { }
                    }
                    private unsafe readonly partial struct Name9
                    {
                        public static int Name10(int value54) { return default!; }
                    }
                }
            }

            """";

        private const string Source1225 =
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
            namespace CanonicalCase_1225
            {
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                internal static unsafe partial class Name21
                {
            // BEGIN_CITED
                internal static Task<int> Name8(string[] value1)
                {
                    value1 = value1[1..];
                    if (value1.Length > 0 && value1[0] is "…1")
                    {
                        string value2 = value1[1];
                        Name1 value3 = Enum.Parse<Name1>(value1[2], ignoreCase: true);
                        int value4 = int.Parse(value1[3], CultureInfo.InvariantCulture);
                        bool value5 = value1[4] is "…2";
                        int value6 = int.Parse(value1[5], CultureInfo.InvariantCulture);
                        int value7 = value1.Length > 6 ? int.Parse(value1[6], CultureInfo.InvariantCulture) : 2;
                        for (int value8 = 0; value8 < 36; value8++)
                        {
                            _ = Name2(value2, value3, 0, value4, value5, 16, value7);
                        }
                        _ = Name2(value2, value3, 0, value4, value5, Math.Max(64, value6 / 8), value7);
                        _ = Name2(value2, value3, 0, value4, value5, value6, value7);
                        return Task.FromResult(Name3 == long.MinValue ? 1 : 0);
                    }

                    string? value9 = Name4(value1, "…3");
                    int? value11 = Name4(value1, "…4") is string value10 ? int.Parse(value10, CultureInfo.InvariantCulture) : null;
                    int? value13 = Name4(value1, "…5") is string value12 ? int.Parse(value12, CultureInfo.InvariantCulture) : null;
                    int? value15 = Name4(value1, "…6") is string value14 ? int.Parse(value14, CultureInfo.InvariantCulture) : null;
                    int value17 = Name4(value1, "…7") is string value16 ? int.Parse(value16, CultureInfo.InvariantCulture) : 12;

                    Name5(value9);

                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                        $"…8{DateTimeOffset.UtcNow:O}…9{value17}…10{Environment.ProcessorCount}…11{Name6()}…12"));

                    int[] value18 = [64, 4096, 65536, 131072, 1048576, 2097152];
                    int value19 = 0;
                    int value20 = 0;

                    if (value9 is null || string.Equals(value9, "…13", StringComparison.OrdinalIgnoreCase))
                    {
                        foreach (int value21 in new[] { 1, 2, 4 })
                        {
                            if (value11 is not null && value11.Value != value21)
                            {
                                continue;
                            }

                            foreach (bool value22 in new[] { false, true })
                            {
                                if (value15 is not null && (value15.Value != 0) != value22)   // <- MUST-FIRE here
                                {
                                    continue;
                                }

                                foreach (int value23 in value18)
                                {
                                    if (value13 is not null && value13.Value != value23)
                                    {
                                        continue;
                                    }

                                    value19++;
                                    if (Name7("…14", value21, value23, value22, value17))
                                    {
                                        value20++;
                                    }
                                }
                            }
                        }
                    }

                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                        $"…15{value20}…16{value19}…17{Name6()}…18{Name3}"));
                    return Task.FromResult(value20 == value19 ? 0 : 2);
                }
            // END_CITED
                    private static long Name3;
                    private static int Name11;
                    private static void Name5(string? value32) { }
                    private static bool Name7(string value33, int value34, int value35, bool value36, int value37) { return default!; }
                        private static long Name2(string value24, Name1 value25, int value26, int value27, bool value28, int value29, int value30)
                {
                    if (!string.Equals(value24, "…1", StringComparison.Ordinal))
                    {
                        throw new ArgumentException(value24, nameof(value24));
                    }

                    int value31 = value26 switch
                    {
                        0 => Name9.Name10(Name11),
                        1 => Name12.Name13(Name11),
                        2 => Name14.Name15(Name11),
                        _ => Name16.Name17(Name11),
                    };
                    Interlocked.Add(ref Name3, value31);

                    if (value30 == 1)
                    {
                        Name18(value25, value26, value27, value28, value29);
                    }
                    else
                    {
                        Name19(value30).Name20(value25, value26, value27, value28, value29);
                    }

                    return (long)value29 * value30;
                }
                    private static void Name18(Name21.Name1 value38, int value39, int value40, bool value41, int value42) { }
                    private static Name21.Name22 Name19(int value43) { return default!; }
                    private static string? Name4(string[] value44, string value45) => OpaqueStub.Value<string?>();
                    private static string Name6() { return default!; }
                    private enum Name1
                    {
                        Name23 = 0,
                        Name24 = 1,
                        Name25 = 2,
                    }
                    private unsafe readonly partial struct Name12
                    {
                        public static int Name13(int value46) { return default!; }
                    }
                    private unsafe readonly partial struct Name14
                    {
                        public static int Name15(int value47) { return default!; }
                    }
                    private unsafe readonly partial struct Name16
                    {
                        public static int Name17(int value48) { return default!; }
                    }
                    private unsafe partial class Name22 : global::System.IDisposable
                    {
                        public void Name20(Name21.Name1 value49, int value50, int value51, bool value52, int value53) { }
                        public void Dispose() { }
                    }
                    private unsafe readonly partial struct Name9
                    {
                        public static int Name10(int value54) { return default!; }
                    }
                }
            }

            """";

        private const string Source1226 =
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
            namespace CanonicalCase_1226
            {
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                internal static unsafe partial class Name21
                {
            // BEGIN_CITED
                internal static Task<int> Name8(string[] value1)
                {
                    value1 = value1[1..];
                    if (value1.Length > 0 && value1[0] is "…1")
                    {
                        string value2 = value1[1];
                        Name1 value3 = Enum.Parse<Name1>(value1[2], ignoreCase: true);
                        int value4 = int.Parse(value1[3], CultureInfo.InvariantCulture);
                        bool value5 = value1[4] is "…2";
                        int value6 = int.Parse(value1[5], CultureInfo.InvariantCulture);
                        int value7 = value1.Length > 6 ? int.Parse(value1[6], CultureInfo.InvariantCulture) : 2;
                        for (int value8 = 0; value8 < 36; value8++)
                        {
                            _ = Name2(value2, value3, 0, value4, value5, 16, value7);
                        }
                        _ = Name2(value2, value3, 0, value4, value5, Math.Max(64, value6 / 8), value7);
                        _ = Name2(value2, value3, 0, value4, value5, value6, value7);
                        return Task.FromResult(Name3 == long.MinValue ? 1 : 0);
                    }

                    string? value9 = Name4(value1, "…3");
                    int? value11 = Name4(value1, "…4") is string value10 ? int.Parse(value10, CultureInfo.InvariantCulture) : null;
                    int? value13 = Name4(value1, "…5") is string value12 ? int.Parse(value12, CultureInfo.InvariantCulture) : null;
                    int? value15 = Name4(value1, "…6") is string value14 ? int.Parse(value14, CultureInfo.InvariantCulture) : null;
                    int value17 = Name4(value1, "…7") is string value16 ? int.Parse(value16, CultureInfo.InvariantCulture) : 12;

                    Name5(value9);

                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                        $"…8{DateTimeOffset.UtcNow:O}…9{value17}…10{Environment.ProcessorCount}…11{Name6()}…12"));

                    int[] value18 = [64, 4096, 65536, 131072, 1048576, 2097152];
                    int value19 = 0;
                    int value20 = 0;

                    if (value9 is null || string.Equals(value9, "…13", StringComparison.OrdinalIgnoreCase))
                    {
                        foreach (int value21 in new[] { 1, 2, 4 })
                        {
                            if (value11 is not null && value11.Value != value21)
                            {
                                continue;
                            }

                            foreach (bool value22 in new[] { false, true })
                            {
                                if (value15 is not null && (value15.Value != 0) != value22)
                                {
                                    continue;
                                }

                                foreach (int value23 in value18)
                                {
                                    if (value13 is not null && value13.Value != value23)   // <- MUST-FIRE here
                                    {
                                        continue;
                                    }

                                    value19++;
                                    if (Name7("…14", value21, value23, value22, value17))
                                    {
                                        value20++;
                                    }
                                }
                            }
                        }
                    }

                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                        $"…15{value20}…16{value19}…17{Name6()}…18{Name3}"));
                    return Task.FromResult(value20 == value19 ? 0 : 2);
                }
            // END_CITED
                    private static long Name3;
                    private static int Name11;
                    private static void Name5(string? value32) { }
                    private static bool Name7(string value33, int value34, int value35, bool value36, int value37) { return default!; }
                        private static long Name2(string value24, Name1 value25, int value26, int value27, bool value28, int value29, int value30)
                {
                    if (!string.Equals(value24, "…1", StringComparison.Ordinal))
                    {
                        throw new ArgumentException(value24, nameof(value24));
                    }

                    int value31 = value26 switch
                    {
                        0 => Name9.Name10(Name11),
                        1 => Name12.Name13(Name11),
                        2 => Name14.Name15(Name11),
                        _ => Name16.Name17(Name11),
                    };
                    Interlocked.Add(ref Name3, value31);

                    if (value30 == 1)
                    {
                        Name18(value25, value26, value27, value28, value29);
                    }
                    else
                    {
                        Name19(value30).Name20(value25, value26, value27, value28, value29);
                    }

                    return (long)value29 * value30;
                }
                    private static void Name18(Name21.Name1 value38, int value39, int value40, bool value41, int value42) { }
                    private static Name21.Name22 Name19(int value43) { return default!; }
                    private static string? Name4(string[] value44, string value45) => OpaqueStub.Value<string?>();
                    private static string Name6() { return default!; }
                    private enum Name1
                    {
                        Name23 = 0,
                        Name24 = 1,
                        Name25 = 2,
                    }
                    private unsafe readonly partial struct Name12
                    {
                        public static int Name13(int value46) { return default!; }
                    }
                    private unsafe readonly partial struct Name14
                    {
                        public static int Name15(int value47) { return default!; }
                    }
                    private unsafe readonly partial struct Name16
                    {
                        public static int Name17(int value48) { return default!; }
                    }
                    private unsafe partial class Name22 : global::System.IDisposable
                    {
                        public void Name20(Name21.Name1 value49, int value50, int value51, bool value52, int value53) { }
                        public void Dispose() { }
                    }
                    private unsafe readonly partial struct Name9
                    {
                        public static int Name10(int value54) { return default!; }
                    }
                }
            }

            """";

        private const string Source1227 =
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
            namespace CanonicalCase_1227
            {
                internal static unsafe partial class Name21
                {
            // BEGIN_CITED
                private static void Name7(string? value1)
                {
                    if (value1 is not null && !string.Equals(value1, "…1", StringComparison.OrdinalIgnoreCase))   // <- MUST-FIRE here
                    {
                        return;
                    }

                    for (int value2 = 0; value2 < 2; value2++)
                    {
                        for (int value3 = 0; value3 < 4; value3++)
                        {
                            for (int value4 = 0; value4 < 64; value4++)
                            {
                                bool value5 = (value4 & 1) != 0;
                                _ = Name1("…2", Name2.Name3, value3, 64, value5, 256, 1);
                                _ = Name1("…3", Name2.Name4, value3, 64, value5, 256, 1);
                                _ = Name1("…4", Name2.Name5, value3, 64, value5, 256, 1);
                                _ = Name1("…5", Name2.Name3, value3, 65536, value5, 16, 1);
                                _ = Name1("…6", Name2.Name4, value3, 65536, value5, 16, 1);
                                _ = Name1("…7", Name2.Name3, value3, 64, value5, 256, 2);
                                _ = Name1("…8", Name2.Name4, value3, 64, value5, 256, 2);
                                _ = Name1("…9", Name2.Name5, value3, 64, value5, 256, 2);
                            }
                        }

                        Thread.Sleep(50);
                    }

                    Name6();
                }
            // END_CITED
                    private static long Name17;
                    private static int Name10;
                    private static void Name6() { }
                        private static long Name1(string value6, Name2 value7, int value8, int value9, bool value10, int value11, int value12)
                {
                    if (!string.Equals(value6, "…1", StringComparison.Ordinal))
                    {
                        throw new ArgumentException(value6, nameof(value6));
                    }

                    int value13 = value8 switch
                    {
                        0 => Name8.Name9(Name10),
                        1 => Name11.Name12(Name10),
                        2 => Name13.Name14(Name10),
                        _ => Name15.Name16(Name10),
                    };
                    Interlocked.Add(ref Name17, value13);

                    if (value12 == 1)
                    {
                        Name18(value7, value8, value9, value10, value11);
                    }
                    else
                    {
                        Name19(value12).Name20(value7, value8, value9, value10, value11);
                    }

                    return (long)value11 * value12;
                }
                    private static void Name18(Name21.Name2 value14, int value15, int value16, bool value17, int value18) { }
                    private static Name21.Name22 Name19(int value19) { return default!; }
                    private unsafe readonly partial struct Name11
                    {
                        public static int Name12(int value20) { return default!; }
                    }
                    private unsafe readonly partial struct Name13
                    {
                        public static int Name14(int value21) { return default!; }
                    }
                    private unsafe readonly partial struct Name15
                    {
                        public static int Name16(int value22) { return default!; }
                    }
                    private enum Name2
                    {
                        Name3 = 0,
                        Name4 = 1,
                        Name5 = 2,
                    }
                    private unsafe partial class Name22 : global::System.IDisposable
                    {
                        public void Name20(Name21.Name2 value23, int value24, int value25, bool value26, int value27) { }
                        public void Dispose() { }
                    }
                    private unsafe readonly partial struct Name8
                    {
                        public static int Name9(int value28) { return default!; }
                    }
                }
            }

            """";

        private const string Source1228 =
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
            namespace CanonicalCase_1228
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
                        if (value6 < 32)   // <- MUST-FIRE here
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

        private const string Source1229 =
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
            namespace CanonicalCase_1229
            {
                internal static unsafe partial class Name2
                {
                    internal const ulong Name4 = 4611686018427387904UL;
                    internal static uint Name6(long value21) { return default!; }
                    internal static ulong Name3(ulong value22) { return default!; }
                    internal static uint Name5(ulong value23) { return default!; }
                    internal static void Name9(ulong value24, ulong value25, scoped out uint value26, scoped out uint value27, scoped out nuint value28) { value26 = default!; value27 = default!; value28 = default!; }
                }
                public unsafe partial class Name21 : Name34
                {
                    private readonly int value14;
                    private readonly long value15;
                    internal Name21(string value29, string value30, long value31, long value32, string value33, int value14, long value15, Name31 value34) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe partial class Name27 : Name34
                {
                    private readonly long value18;
                    internal Name27(string value35, string value36, long value37, long value38, string value39, int value40, long value18, Name31 value41) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe partial class Name30 : Name34
                {
                    private readonly long value20;
                    internal Name30(string value42, string value43, long value44, long value45, string value46, int value47, long value20, Name31 value48) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public enum Name31
                {
                    Name35 = 0,
                    Name36 = 1,
                    Name37 = 2,
                    Name38 = 3,
                    Name32 = 4,
                    Name39 = 5,
                    Name40 = 6,
                }
                internal unsafe partial class Name33
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal byte* Name20(ulong value1, ulong value2, nuint value3, string value4)
                {
                    Name1(value4);
                    if (Name2.Name3(value1) != Name2.Name4   // <- MUST-NOT-FIRE here
                        || Name2.Name5(value1) != Name2.Name6(Name7))
                    {
                        Name8(value4);
                    }

                    Name2.Name9(value1, value2, out uint value5, out uint value6, out nuint value7);
                    uint value8 = (uint)(Name10 - Name11);
                    if (value5 != value8)
                    {
                        Name12(
                            Name11 + value5,
                            value9: 0,
                            value10: false,
                            value4);
                    }

                    Name13* value11 = Name14(value6);
                    if (value11 == null)
                    {
                        Name12(Name11 + value5, value9: 0, value10: false, value4);
                    }

                    nuint value12 = value11 == Name15.Name16
                        ? (nuint)(Name15.Name17 - value11->Name18)
                        : value11->Name19;
                    if (value7 > value12 || value3 > value12 - value7)
                    {
                        Name12(Name11 + value5, value9: 0, value10: false, value4);
                    }

                    return value11->Name18 + value7;
                }
            // END_CITED
                    internal ulong Name42(ulong value62) => Name2.Name4 | ((ulong)Name2.Name6(Name7) << 32) | (uint)value62;
                    private const string Name22 = "…";
                    private Name33.Name41 Name15;
                    private Name31 Name25;
                    private ulong Name10;
                    private int Name24;
                    private ulong Name11;
                    private ulong Name28;
                    internal long Name7 { get; set; }
                    private long Name23 { get; }
                    private long Name29 { get; }
                    private void Name1(string value49) { }
                        
                [DoesNotReturn]
                private void Name12(
                    ulong value16,
                    ulong value9,
                    bool value10,
                    string value17)
                {
                    if (value16 <= Name11)
                    {
                        Name26(value17);
                    }

                    throw new Name27(
                        value10
                            ? "…1"
                            : "…2",
                        Name22,
                        unchecked((long)(value10 ? value9 - Name28 : value16 - Name11)),
                        value10 ? Name29 : Name23,
                        value17,
                        Name24,
                        value18: 0,
                        Name25);
                }
                        
                [DoesNotReturn]
                internal static void Name26(string value19) =>
                    throw new Name30(
                        "…1",
                        Name22,
                        0,
                        0,
                        value19,
                        0,
                        value20: 0,
                        Name31.Name32);
                    private Name33.Name13* Name14(uint value50) { return default!; }
                        [DoesNotReturn]
                private void Name8(string value13) =>
                    throw new Name21(
                        $"…1{value13}…2",
                        Name22,
                        Name23,
                        Name23,
                        value13,
                        value14: Name24,
                        value15: 0,
                        Name25);
                    private unsafe partial struct Name13
                    {
                        internal nuint Name19;
                        internal byte* Name18;
                    }
                    private unsafe partial struct Name41
                    {
                        internal Name33.Name13* Name16;
                        internal byte* Name17;
                    }
                }
                public unsafe partial class Name34 : global::System.InvalidOperationException
                {
                    internal Name34(string value51, string value52, long value53, long value54, string value55, int value56, long value57, Name31 value58, global::System.Exception? value59 = default, int value60 = 0, int value61 = 0) { }
                }
            }

            """";

        private const string Source1230 =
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
            namespace CanonicalCase_1230
            {
                internal unsafe partial class Name1
                {
            // BEGIN_CITED
                internal static Name1 Name3(
                    SafeBuffer value1,
                    nuint value2,
                    nuint value3,
                    long value4 = 0)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    ArgumentOutOfRangeException.ThrowIfZero(value3);

                    bool value5 = false;
                    try
                    {
                        value1.DangerousAddRef(ref value5);
                        ulong value6 = value1.ByteLength;
                        ulong value7 = checked((ulong)value2);
                        ulong value8 = checked((ulong)value3);
                        if (value7 > value6
                            || value8 > value6 - value7)
                        {
                            throw new ArgumentOutOfRangeException(
                                nameof(value3),
                                "…1");
                        }

                        nint value9 = value1.DangerousGetHandle();
                        if (value9 == 0 || value9 == -1)   // <- MUST-NOT-FIRE here
                        {
                            throw new ArgumentException(
                                "…2",
                                nameof(value1));
                        }

                        nint value10 = checked(
                            value9 + checked((nint)value2));
                        
                        _ = checked(unchecked((nuint)value10) + value3 - 1);
                        if (unchecked((nuint)value10) % Name2 != 0)
                        {
                            throw new ArgumentException(
                                $"…3{Name2}…4",
                                nameof(value2));
                        }

                        return new Name1(
                            value10,
                            value3,
                            value11: 0,
                            value12: false,
                            value13: value1,
                            value14: value4);
                    }
                    catch
                    {
                        if (value5)
                        {
                            value1.DangerousRelease();
                        }

                        throw;
                    }
                }
            // END_CITED
                    private readonly long value11;
                    private readonly bool value12;
                    private readonly global::System.Runtime.InteropServices.SafeBuffer? value13;
                    private readonly long value14;
                    internal const nuint Name2 = 64U;
                    private Name1(nint value15, nuint value16, long value11, bool value12, global::System.Runtime.InteropServices.SafeBuffer? value13 = default, Name4? value17 = default, long value14 = 0L, Name5? value18 = default) { }
                }
                public unsafe partial class Name4
                {
                }
                internal unsafe partial class Name5
                {
                }
            }

            """";

        private const string Source1231 =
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
            namespace CanonicalCase_1231
            {
                internal static unsafe partial class Name12
                {
                    internal static void Name13(ref int value5) { }
                }
                internal unsafe partial class Name16<TParam1> where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…4", "…5", Justification = "…6")]
                internal void Name5(long value1)
                {
                    int value2 = Interlocked.CompareExchange(ref Name1, Name2, Name3);
                    if (value2 != Name3) Name4(nameof(Name5), value2);   // <- MUST-NOT-FIRE here
                    if (Volatile.Read(ref Name6) != value1)
                    {
                        Volatile.Write(ref Name1, Name3);
                        Name4(nameof(Name5), Name7);
                    }

                    if (Name8())
                    {
                        Volatile.Write(ref Name1, Name3);
                        throw new InvalidOperationException("…7");
                    }

                    try
                    {
                        Name9("…8");
                        Volatile.Write(ref Name1, Name10);
                        GC.SuppressFinalize(this);
                    }
                    catch
                    {
                        if (Volatile.Read(ref Name11) != 0)
                        {
                            Volatile.Write(ref Name1, Name10);
                            GC.SuppressFinalize(this);
                        }
                        else
                        {
                            Name12.Name13(ref Name14);
                            Volatile.Write(ref Name1, Name3);
                        }
                        throw;
                    }
                }
            // END_CITED
                    private protected const int Name3 = 1;
                    private const int Name7 = 3;
                    private protected const int Name2 = 4;
                    private protected const int Name10 = 5;
                    private int Name1;
                    private int Name14;
                    private long Name6;
                    private int Name11;
                    private bool Name8() { return default!; }
                        [System.Diagnostics.CodeAnalysis.DoesNotReturn]
                private static void Name4(string value3, int value4) =>
                    throw Name15(value3, value4);
                    private static global::System.Exception Name15(string value6, int value7) { return default!; }
                    private void Name9(string value8) { }
                }
            }

            """";

        private const string Source1232 =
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
            namespace CanonicalCase_1232
            {
                public unsafe partial class Name1
                {
                }
                internal static unsafe partial class Name11
                {
                    internal static int Name12(ref int value7) { return default!; }
                    internal static void Name23(ref int value8) { }
                }
                internal static unsafe partial class Name16
                {
                    internal static void Name17(string value9) { }
                }
                public enum Name20
                {
                    Name30 = 0,
                    Name31 = 1,
                    Name32 = 2,
                    Name33 = 3,
                    Name34 = 4,
                    Name35 = 5,
                    Name36 = 6,
                    Name37 = 7,
                    Name38 = 8,
                    Name39 = 9,
                    Name40 = 10,
                    Name41 = 11,
                    Name42 = 12,
                    Name43 = 13,
                    Name44 = 14,
                    Name45 = 15,
                    Name46 = 16,
                    Name24 = 17,
                    Name21 = 18,
                    Name47 = 19,
                    Name48 = 20,
                    Name49 = 21,
                    Name50 = 22,
                    Name51 = 23,
                    Name52 = 24,
                    Name53 = 25,
                    Name54 = 26,
                    Name55 = 27,
                    Name56 = 28,
                    Name57 = 29,
                    Name58 = 30,
                    Name59 = 31,
                    Name60 = 32,
                    Name61 = 33,
                    Name62 = 34,
                    Name63 = 35,
                    Name64 = 36,
                }
                internal unsafe partial class Name28<TParam1> where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                internal long Name8(long value1)
                {
                    Name1? value2 = Name2.Name3;
                    int value3 = Interlocked.CompareExchange(ref Name4, Name5, Name6);
                    if (value3 != Name6) Name7(nameof(Name8), value3);   // <- MUST-NOT-FIRE here
                    if (Volatile.Read(ref Name9) != value1)
                    {
                        Volatile.Write(ref Name4, Name6);
                        Name7(nameof(Name8), Name10);
                    }

                    if (Name11.Name12(ref Name13) + Volatile.Read(ref Name14) != 0
                        && Name15())
                    {
                        try
                        {
                            Name16.Name17("…4");
                        }
                        finally
                        {
                            Interlocked.Exchange(ref Name4, Name18);
                            Name19(value2, Name20.Name21);
                            Name22();
                        }
                        throw new InvalidOperationException(
                            "…5");
                    }

                    try
                    {
                        long value4 = checked(value1 + 1);
                        Volatile.Write(ref Name9, value4);
                        Name11.Name23(ref Name13);
                        Name19(value2, Name20.Name24);
                        Volatile.Write(ref Name4, Name6);
                        return value4;
                    }
                    catch
                    {
                        if (Name25())
                        {
                            Volatile.Write(ref Name4, Name26);
                            GC.SuppressFinalize(this);
                        }
                        else Volatile.Write(ref Name4, Name18);
                        throw;
                    }
                }
            // END_CITED
                    private protected const int Name6 = 1;
                    private protected const int Name5 = 2;
                    private const int Name10 = 3;
                    private protected const int Name26 = 5;
                    private protected const int Name18 = 6;
                    private Name29 Name2;
                    private int Name4;
                    private int Name13;
                    private int Name14;
                    private long Name9;
                    private bool Name15() { return default!; }
                    private void Name22() { }
                        [System.Diagnostics.CodeAnalysis.DoesNotReturn]
                private static void Name7(string value5, int value6) =>
                    throw Name27(value5, value6);
                    private static global::System.Exception Name27(string value10, int value11) { return default!; }
                    private void Name19(Name1? value12, Name20 value13, long? value14 = default) { }
                    private bool Name25() { return default!; }
                }
                internal unsafe partial struct Name29
                {
                    internal Name1? Name3 { get; }
                }
            }

            """";

        private const string Source1233 =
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
            namespace CanonicalCase_1233
            {
                internal unsafe partial class Name9<TParam1> where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private protected bool Name8(long value1, string value2)
                {
                    Name1(value1, value2);
                    if (Interlocked.CompareExchange(ref Name2, 1, 0) == 0)
                    {
                        if (Volatile.Read(ref Name3) == Name4 && Volatile.Read(ref Name5) == value1)   // <- MUST-NOT-FIRE here
                            return true;
                        Name6(value2);
                    }

                    Name7(value1, value2);
                    return false;
                }
            // END_CITED
                    private protected const int Name4 = 1;
                    private int Name3;
                    private int Name2;
                    private long Name5;
                    private void Name6(string value3) { }
                    private void Name7(long value4, string value5) { }
                    private void Name1(long value6, string value7) { }
                }
            }

            """";

        private const string Source1234 =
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
            namespace CanonicalCase_1234
            {
                internal unsafe partial class Name13<TParam1> where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.NoInlining)]
                private void Name9(long value1, string value2)
                {
                    int value3 = Interlocked.Increment(ref Name1);
                    if (value3 <= 0) Name2(value3, value2);

                    int value4 = Volatile.Read(ref Name3);
                    if (value4 == Name4 && Volatile.Read(ref Name5) == value1) return;   // <- MUST-NOT-FIRE here

                    Name6();
                    Name7(value2, value4 == Name4 ? Name8 : value4);
                }
            // END_CITED
                    private protected const int Name4 = 1;
                    private const int Name8 = 3;
                    private protected const int Name10 = 6;
                    private int Name3;
                    private int Name1;
                    private long Name5;
                        [MethodImpl(MethodImplOptions.NoInlining)]
                private void Name2(int value5, string value6)
                {
                    Interlocked.Decrement(ref Name1);
                    if (value5 == int.MinValue)
                        throw new InvalidOperationException("…1");

                    int value7 = Volatile.Read(ref Name3);
                    if (value7 == Name10) Name11();
                    Name7(value6, value7);
                }
                    private void Name6() { }
                    private void Name11() { }
                        [System.Diagnostics.CodeAnalysis.DoesNotReturn]
                private static void Name7(string value8, int value9) =>
                    throw Name12(value8, value9);
                    private static global::System.Exception Name12(string value10, int value11) { return default!; }
                }
            }

            """";

        private const string Source1235 =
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
            namespace CanonicalCase_1235
            {
                internal unsafe partial class Name8<TParam1> where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private void Name6(long value1, string value2)
                {
                    int value3 = Volatile.Read(ref Name1);
                    if (value3 != Name2) Name3(value2, value3);   // <- MUST-NOT-FIRE here
                    if (Volatile.Read(ref Name4) != value1) Name3(value2, Name5);
                }
            // END_CITED
                    private protected const int Name2 = 1;
                    private const int Name5 = 3;
                    private int Name1;
                    private long Name4;
                        [System.Diagnostics.CodeAnalysis.DoesNotReturn]
                private static void Name3(string value4, int value5) =>
                    throw Name7(value4, value5);
                    private static global::System.Exception Name7(string value6, int value7) { return default!; }
                }
            }

            """";

        private const string Source1236 =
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
            namespace CanonicalCase_1236
            {
                public unsafe partial class Name12 : Name23
                {
                    internal Name12(string value11, string value12) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public enum Name18
                {
                    Name19 = 0,
                    Name24 = 1,
                    Name25 = 2,
                    Name26 = 3,
                    Name27 = 4,
                    Name28 = 5,
                    Name29 = 6,
                }
                public static unsafe partial class Name20
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.NoInlining)]
                private static void Name11<TParam1>(object? value1, ref TParam1 value2, ulong value3, byte value4)
                    where TParam1 : unmanaged
                {
                    if (value1 is null || value4 == 0)   // <- MUST-NOT-FIRE here
                    {
                        Name1("…1");
                    }

                    if (value4 == Name2)
                    {
                        Unsafe.As<Name3<TParam1>>(value1).Name4((nint)Unsafe.AsPointer(ref value2), (uint)value3, "…2");
                    }
                    else if (value4 == Name5)
                    {
                        Unsafe.As<Name6>(value1).Name7(value3 & Name8, value5: 0, value6: false, "…3");
                    }
                    else
                    {
                        Unsafe.As<Name9>(value1).Name10("…4", (int)(uint)value3);
                    }
                }
            // END_CITED
                    private const ulong Name8 = 4611686018427387903UL;
                    internal const byte Name5 = 1;
                    internal const byte Name2 = 2;
                        [DoesNotReturn]
                private static void Name1(string value7) =>
                    throw new Name12("…1", value7);
                }
                public unsafe partial class Name21 : Name23
                {
                    internal Name21(string value13, string value14, long value15, long value16, string value17, int value18, long value19, Name18 value20) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                internal unsafe partial struct Name22
                {
                    internal Name18 Name17;
                }
                public unsafe partial class Name23 : global::System.InvalidOperationException
                {
                    internal Name23(string value21, string value22, long value23, long value24, string value25, int value26, long value27, Name18 value28, global::System.Exception? value29 = default, int value30 = 0, int value31 = 0) { }
                }
                public unsafe partial class Name3<TParam2> : global::System.IDisposable where TParam2 : unmanaged
                {
                    internal void Name4(nint value32, uint value33, string value34) { }
                    public void Dispose() { }
                }
                internal unsafe partial class Name6
                {
                    internal void Name7(ulong value35, ulong value5, bool value6, string value36) { }
                }
                internal unsafe partial class Name9
                {
                    private Name22 Name16;
                    private int Name13;
                        
                
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private void Name15(string value10)
                {
                    if (Name16.Name17 != Name18.Name19)
                    {
                        throw Name14(value10);
                    }
                }
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal void Name10(string value8, int value9)
                {
                    if (value9 != Name13)
                    {
                        throw Name14(value8);
                    }

                    Name15(value8);
                }
                    private Name21 Name14(string value37) { return default!; }
                }
            }

            """";

        private const string Source1237 =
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
            namespace CanonicalCase_1237
            {
                public unsafe delegate void Name1<TParam3, TParam4>(scoped ref TParam3 value17, scoped TParam4 value18) where TParam3 : unmanaged where TParam4 : allows ref struct;
                internal unsafe partial class Name13
                {
                    private Name27 Name20;
                    private int Name17;
                        
                
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private void Name19(string value16)
                {
                    if (Name20.Name22 != Name23.Name24)
                    {
                        throw Name18(value16);
                    }
                }
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal void Name14(string value14, int value15)
                {
                    if (value15 != Name17)
                    {
                        throw Name18(value14);
                    }

                    Name19(value14);
                    Name20.Name21++;
                }
                    internal void Name15() { }
                    private Name26 Name18(string value19) { return default!; }
                }
                public unsafe partial class Name16 : Name28
                {
                    internal Name16(string value20, string value21) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public enum Name23
                {
                    Name24 = 0,
                    Name29 = 1,
                    Name30 = 2,
                    Name31 = 3,
                    Name32 = 4,
                    Name33 = 5,
                    Name34 = 6,
                }
                public static unsafe partial class Name25
                {
            // BEGIN_CITED
                    [EditorBrowsable(EditorBrowsableState.Never)]
                public static void Name3<TParam1, TParam2>(object? value1, ref TParam1 value2, ulong value3, byte value4, TParam2 value5, Name1<TParam1, TParam2> value6)
                    where TParam1 : unmanaged
                    where TParam2 : allows ref struct
                {
                    ArgumentNullException.ThrowIfNull(value6);
                    if (value1 is null || value4 == 0)   // <- MUST-NOT-FIRE here
                    {
                        Name2(nameof(Name3));
                    }

                    nint value7 = (nint)Unsafe.AsPointer(ref value2);
                    if (value4 == Name4)
                    {
                        Name5<TParam1> value8 = Unsafe.As<Name5<TParam1>>(value1);
                        uint value9 = (uint)value3;
                        nint value10 = value8.Name6(value7, value9, nameof(Name3));
                        try
                        {
                            value6(ref Unsafe.AsRef<TParam1>((void*)value10), value5);
                        }
                        finally
                        {
                            value8.Name7(value7, value9);
                        }

                        return;
                    }

                    if (value4 == Name8)
                    {
                        Name9 value11 = Unsafe.As<Name9>(value1);
                        value11.Name10(value3 & Name11, nameof(Name3));
                        try
                        {
                            value6(ref Unsafe.AsRef<TParam1>((void*)value7), value5);
                        }
                        finally
                        {
                            value11.Name12();
                        }

                        return;
                    }

                    Name13 value12 = Unsafe.As<Name13>(value1);
                    value12.Name14(nameof(Name3), (int)(uint)value3);
                    try
                    {
                        value6(ref Unsafe.AsRef<TParam1>((void*)value7), value5);
                    }
                    finally
                    {
                        value12.Name15();
                    }
                }
            // END_CITED
                    private const ulong Name11 = 4611686018427387903UL;
                    internal const byte Name8 = 1;
                    internal const byte Name4 = 2;
                        [DoesNotReturn]
                private static void Name2(string value13) =>
                    throw new Name16("…1", value13);
                }
                public unsafe partial class Name26 : Name28
                {
                    internal Name26(string value22, string value23, long value24, long value25, string value26, int value27, long value28, Name23 value29) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                internal unsafe partial struct Name27
                {
                    internal Name23 Name22;
                    internal int Name21;
                }
                public unsafe partial class Name28 : global::System.InvalidOperationException
                {
                    internal Name28(string value30, string value31, long value32, long value33, string value34, int value35, long value36, Name23 value37, global::System.Exception? value38 = default, int value39 = 0, int value40 = 0) { }
                }
                public unsafe partial class Name5<TParam5> : global::System.IDisposable where TParam5 : unmanaged
                {
                    internal nint Name6(nint value41, uint value42, string value43) { return default!; }
                    internal void Name7(nint value44, uint value45) { }
                    public void Dispose() { }
                }
                internal unsafe partial class Name9
                {
                    internal void Name12() { }
                    internal void Name10(ulong value46, string value47) { }
                }
            }

            """";

        private const string Source1238 =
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
            namespace CanonicalCase_1238
            {
                public unsafe partial class Name12<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                    public void Name11()
                {
                    int value1 = Interlocked.CompareExchange(ref Name1, 2, 1);
                    if (value1 != 1)   // <- MUST-NOT-FIRE here
                    {
                        Name2(value1);
                    }

                    Name3 = Name4.Name5;
                    Name6 |= Name7;
                    Name8 = 0;
                    Name9();
                    Name10();
                }
            // END_CITED
                    private const int Name7 = 1;
                    private Name4 Name3;
                    private int Name6;
                    private nint Name8;
                    private int Name1;
                    public void Dispose() { }
                    private void Name9() { }
                        [DoesNotReturn]
                private static void Name2(int value2) =>
                    throw new InvalidOperationException(
                        value2 == 0
                            ? "…1"
                            : "…2");
                    private void Name10() { }
                }
                public enum Name4
                {
                    Name13 = 0,
                    Name14 = 1,
                    Name15 = 2,
                    Name16 = 3,
                    Name5 = 4,
                    Name17 = 5,
                    Name18 = 6,
                }
            }

            """";

        private const string Source1239 =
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
            namespace CanonicalCase_1239
            {
                internal static unsafe partial class Name1
                {
                    internal const int Name6 = -3;
                    internal unsafe partial struct Name2
                    {
                        internal long Name7;
                        internal int Name5;
                        internal int Name9;
                    }
                }
                public unsafe partial class Name11 : Name16
                {
                    private readonly long value7;
                    private readonly long value8;
                    private readonly int value9;
                    private readonly long value10;
                    internal Name11(string value16, string value17, long value7, long value8, string value18, int value9, long value10, Name15 value19) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe partial class Name13<TParam1> : Name14, global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private ref Name1.Name2 Name10(
                    int value1,
                    long value2,
                    string value3)
                {
                    if ((uint)value1 >= (uint)Name3.Length)
                    {
                        Name4(value1, value3);
                    }

                    ref Name1.Name2 value4 = ref Name3[value1];
                    if (value4.Name5 != Name1.Name6   // <- MUST-NOT-FIRE here
                        || value4.Name7 != value2)
                    {
                        Name8(
                            value1,
                            value2,
                            value4.Name7,
                            value4.Name9,
                            value3);
                    }

                    return ref value4;
                }
            // END_CITED
                    public Name13(Name17 value20, Name18? value21) : base(default!, default!, default!) { }
                    public void Dispose() { }
                        [DoesNotReturn]
                private void Name4(int value5, string value6) =>
                    throw new Name11(
                        "…1",
                        "…2",
                        value7: 0,
                        value8: 0,
                        value6,
                        value9: 0,
                        value10: value5,
                        Name12);
                        [DoesNotReturn]
                private void Name8(
                    int value11,
                    long value12,
                    long value13,
                    int value14,
                    string value15) =>
                    throw new Name11(
                        "…1",
                        "…2",
                        value7: value12,
                        value8: value13,
                        value15,
                        value14,
                        value11,
                        Name12);
                }
                public abstract unsafe partial class Name14
                {
                    private protected readonly Name1.Name2[] Name3 = default!;
                    private protected Name15 Name12;
                    private protected Name14(Name17 value22, Name18? value23, int value24) { }
                }
                public enum Name15
                {
                    Name19 = 0,
                    Name20 = 1,
                    Name21 = 2,
                    Name22 = 3,
                    Name23 = 4,
                    Name24 = 5,
                    Name25 = 6,
                }
                public unsafe partial class Name16 : global::System.InvalidOperationException
                {
                    internal Name16(string value25, string value26, long value27, long value28, string value29, int value30, long value31, Name15 value32, global::System.Exception? value33 = default, int value34 = 0, int value35 = 0) { }
                }
                public unsafe readonly partial record struct Name17
                {
                }
                public unsafe partial class Name18
                {
                }
            }

            """";

        [Fact(DisplayName = "CC-1190")]
        public Task CC1190Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1190",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1190,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1191")]
        public Task CC1191Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1191",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1191,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1192")]
        public Task CC1192Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1192",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1192,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1193")]
        public Task CC1193Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1193",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1193,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1194")]
        public Task CC1194Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1194",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1194,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1195")]
        public Task CC1195Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1195",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1195,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1196")]
        public Task CC1196Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1196",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1196,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1197")]
        public Task CC1197Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1197",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1197,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1198")]
        public Task CC1198Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1198",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1198,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1199")]
        public Task CC1199Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1199",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1199,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1200")]
        public Task CC1200Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1200",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1200,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1201")]
        public Task CC1201Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1201",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1201,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1202")]
        public Task CC1202Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1202",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1202,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1203")]
        public Task CC1203Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1203",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1203,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1204")]
        public Task CC1204Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1204",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source1204,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1205")]
        public Task CC1205Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1205",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source1205,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1206")]
        public Task CC1206Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1206",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1206,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1207")]
        public Task CC1207Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1207",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1207,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1208")]
        public Task CC1208Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1208",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1208,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1209")]
        public Task CC1209Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1209",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1209);

        [Fact(DisplayName = "CC-1210")]
        public Task CC1210Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1210",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1210,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1211")]
        public Task CC1211Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1211",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1211,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1212")]
        public Task CC1212Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1212",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1212);

        [Fact(DisplayName = "CC-1213")]
        public Task CC1213Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1213",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1213);

        [Fact(DisplayName = "CC-1214")]
        public Task CC1214Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1214",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1214);

        [Fact(DisplayName = "CC-1215")]
        public Task CC1215Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1215",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1215);

        [Fact(DisplayName = "CC-1216")]
        public Task CC1216Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1216",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1216);

        [Fact(DisplayName = "CC-1217")]
        public Task CC1217Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1217",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source1217);

        [Fact(DisplayName = "CC-1218")]
        public Task CC1218Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1218",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source1218);

        [Fact(DisplayName = "CC-1219")]
        public Task CC1219Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1219",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1219);

        [Fact(DisplayName = "CC-1220")]
        public Task CC1220Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1220",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1220);

        [Fact(DisplayName = "CC-1221")]
        public Task CC1221Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1221",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1221);

        [Fact(DisplayName = "CC-1222")]
        public Task CC1222Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1222",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1222,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1223")]
        public Task CC1223Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1223",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1223);

        [Fact(DisplayName = "CC-1224")]
        public Task CC1224Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1224",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1224);

        [Fact(DisplayName = "CC-1225")]
        public Task CC1225Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1225",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1225);

        [Fact(DisplayName = "CC-1226")]
        public Task CC1226Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1226",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1226);

        [Fact(DisplayName = "CC-1227")]
        public Task CC1227Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1227",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1227);

        [Fact(DisplayName = "CC-1228")]
        public Task CC1228Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1228",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1228);

        [Fact(DisplayName = "CC-1229")]
        public Task CC1229Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1229",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source1229);

        [Fact(DisplayName = "CC-1230")]
        public Task CC1230Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1230",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source1230);

        [Fact(DisplayName = "CC-1231")]
        public Task CC1231Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1231",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1231);

        [Fact(DisplayName = "CC-1232")]
        public Task CC1232Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1232",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1232);

        [Fact(DisplayName = "CC-1233")]
        public Task CC1233Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1233",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1233);

        [Fact(DisplayName = "CC-1234")]
        public Task CC1234Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1234",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1234);

        [Fact(DisplayName = "CC-1235")]
        public Task CC1235Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1235",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1235);

        [Fact(DisplayName = "CC-1236")]
        public Task CC1236Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1236",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass4,
                Source1236);

        [Fact(DisplayName = "CC-1237")]
        public Task CC1237Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1237",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass4,
                Source1237);

        [Fact(DisplayName = "CC-1238")]
        public Task CC1238Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1238",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source1238);

        [Fact(DisplayName = "CC-1239")]
        public Task CC1239Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1239",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1239);
    }
}
