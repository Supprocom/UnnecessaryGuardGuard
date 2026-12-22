using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch24Tests
    {
        private const string Source1090 =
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
            namespace CanonicalCase_1090
            {
                public unsafe partial class Name28 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value58) { }
                    private unsafe partial class Name29 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private Name1 Name26(
                        ControlFlowGraph value1,
                        ControlFlowRegion value2,
                        Name1 value3,
                        bool value4)
                    {
                        if (value2.Kind == ControlFlowRegionKind.TryAndFinally)
                        {
                            value2 = value2.NestedRegions
                                .FirstOrDefault(value5 => value5.Kind == ControlFlowRegionKind.Finally)
                                ?? value2;
                        }

                        if (Name2.TryGetValue(
                            value2,
                            out List<Name3>? value6))
                        {
                            Name3? value8 = value6.FirstOrDefault(
                                value7 => Name4(value7.Name5, value3));
                            if (value8 is not null
                                && (!value4 || value8.Name6))
                            {
                                return Name7(value8.Name8);
                            }
                        }
                        else
                        {
                            value6 = [];
                            Name2.Add(value2, value6);
                        }

                        BasicBlock[] value10 = value1.Blocks
                            .Where(value9 => Name9(value2, value9.Ordinal))
                            .ToArray();
                        if (value10.Length == 0)
                        {
                            return value3;
                        }

                        HashSet<int> value12 = [.. value10.Select(value11 => value11.Ordinal)];
                        (ControlFlowBranch[] Name10, ControlFlowBranch[] Name11) Name13(BasicBlock value13)
                        {
                            ControlFlowBranch[] value14 = Name12(value1, value13);
                            return (
                                value14.Where(value15 => value15.Destination is not null && value12.Contains(value15.Destination.Ordinal)).ToArray(),
                                value14.Where(value16 => value16.Destination is null || !value12.Contains(value16.Destination.Ordinal)).ToArray());
                        }

                        BasicBlock[] value20 = value10
                            .Where(value17 => Name14(value1, value17, value18: true).Any(value19 =>
                                value19.Source is null || !value12.Contains(value19.Source.Ordinal)))
                            .ToArray();
                        if (value20.Length == 0)
                        {
                            value20 = [value10[0]];
                        }

                        Dictionary<BasicBlock, Name1> value21 = new();
                        Dictionary<BasicBlock, Name1> value22 = new();
                        Queue<BasicBlock> value23 = new();
                        foreach (BasicBlock value24 in value20)
                        {
                            value21[value24] = Name7(value3);
                            value23.Enqueue(value24);
                        }

                        bool value25 = Name15;
                        try
                        {
                            Name15 = true;
                            while (value23.Count != 0)
                            {
                                Name16.Name17.ThrowIfCancellationRequested();
                                BasicBlock value26 = value23.Dequeue();
                                if (!value21.TryGetValue(value26, out Name1? value27))
                                {
                                    continue;
                                }

                                Name1 value28;
                                if (Name18.Contains(value26.Ordinal))
                                {
                                    Name19(value27);
                                    Name20(value26);
                                    value28 = Name21();
                                }
                                else
                                {
                                    value28 = value27;
                                }
                                bool value30 = !value22.TryGetValue(value26, out Name1? value29)
                                    || !Name4(value29, value28);
                                value22[value26] = value28;
                                if (!value30)
                                {
                                    continue;
                                }

                                foreach (ControlFlowBranch value31 in Name13(value26).Name10)
                                {
                                    BasicBlock value32 = value31.Destination!;
                                    Name1 value34 = Name22(
                                        value1,
                                        value31,
                                        value28,
                                        value33: false);
                                    if (value21.TryGetValue(value32, out Name1? value35))
                                    {
                                        value34 = Name23(value35, value34);
                                    }

                                    if (!value21.TryGetValue(value32, out value35)
                                        || !Name4(value35, value34))
                                    {
                                        value21[value32] = Name7(value34);
                                        value23.Enqueue(value32);
                                    }
                                }
                            }
                        }
                        finally
                        {
                            Name15 = value25;
                        }

                        if (value4)
                        {
                            bool value36 = Name15;
                            try
                            {
                                Name15 = false;
                                foreach (BasicBlock value37 in value10)
                                {
                                    if (!value21.TryGetValue(value37, out Name1? value38))
                                    {
                                        continue;
                                    }

                                    Name19(value38);
                                    Name20(value37);
                                    Name19(value38);
                                    if (!value22.TryGetValue(value37, out Name1? value39))
                                    {
                                        continue;
                                    }

                                    foreach (ControlFlowBranch value40 in Name13(value37).Name11)
                                    {
                                        _ = Name24(value1, value40, value39, value41: true, out _);
                                    }
                                }
                            }
                            finally
                            {
                                Name15 = value36;
                            }
                        }

                        List<Name1> value42 = [];
                        foreach (BasicBlock value43 in value10)
                        {
                            if (!value22.TryGetValue(value43, out Name1? value44))   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            (ControlFlowBranch[] value45, ControlFlowBranch[] value46) = Name13(value43);
                            foreach (ControlFlowBranch value47 in value46)
                            {
                                value42.Add(Name24(value1, value47, value44, value41: false, out _));
                            }

                            if (value46.Length == 0 && value45.Length == 0)
                            {
                                value42.Add(value44);
                            }
                        }

                        Name1 value48 = value42.Count == 0
                            ? value3
                            : Name25(value42);
                        Name3? value50 = value6.FirstOrDefault(
                            value49 => Name4(value49.Name5, value3));
                        if (value50 is null)
                        {
                            value6.Add(new Name3(
                                Name7(value3),
                                Name7(value48),
                                value4));
                        }
                        else
                        {
                            value50.Name8 = Name7(value48);
                            value50.Name6 |= value4;
                        }

                        return value48;
                    }
            // END_CITED
                        private readonly Name28.Name30 Name16 = default!;
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion, global::System.Collections.Generic.List<Name28.Name29.Name3>> Name2 = default!;
                        private readonly global::System.Collections.Generic.HashSet<int> Name18 = default!;
                        private bool Name15;
                        private void Name20(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value59) { }
                        private Name28.Name29.Name1 Name22(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value60, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value61, Name28.Name29.Name1 value62, bool value33) { return default!; }
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion[] Name27(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value63, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value64) { return default!; }
                                private Name1 Name24(
                        ControlFlowGraph value51,
                        ControlFlowBranch value52,
                        Name1 value53,
                        bool value41,
                        out bool value54)
                    {
                        ControlFlowRegion[] value55 = Name27(value51, value52);
                        value54 = value55.Length != 0;
                        Name1 value56 = value53;
                        foreach (ControlFlowRegion value57 in value55)
                        {
                            value56 = Name26(value51, value57, value56, value41);
                        }

                        return value56;
                    }
                        private static bool Name9(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value65, int value66) { return default!; }
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch[] Name12(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value67, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value68) { return default!; }
                        private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch> Name14(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value69, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value70, bool value18 = false) { return default!; }
                        private Name28.Name29.Name1 Name21() { return default!; }
                        private void Name19(Name28.Name29.Name1 value71) { }
                        private static Name28.Name29.Name1 Name23(Name28.Name29.Name1 value72, Name28.Name29.Name1 value73) { return default!; }
                        private static Name28.Name29.Name1 Name25(global::System.Collections.Generic.IReadOnlyList<Name28.Name29.Name1> value74) { return default!; }
                        private static Name28.Name29.Name1 Name7(Name28.Name29.Name1 value75) { return default!; }
                        private static bool Name4(Name28.Name29.Name1 value76, Name28.Name29.Name1 value77) { return default!; }
                        private unsafe partial class Name1
                        {
                        }
                        private unsafe partial class Name3
                        {
                            public Name3(Name28.Name29.Name1 value78, Name28.Name29.Name1 value79, bool value80) { }
                            internal Name28.Name29.Name1 Name5 { get; }
                            internal Name28.Name29.Name1 Name8 { get; set; }
                            internal bool Name6 { get; set; }
                        }
                    }
                    private unsafe partial interface Name30
                    {
                        global::System.Threading.CancellationToken Name17 { get; }
                    }
                }
            }

            """";

        private const string Source1091 =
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
            namespace CanonicalCase_1091
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value24) { }
                    private unsafe partial class Name9 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
                        private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion> Name5(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value25) { return default!; }
                        private unsafe partial class Name7
                        {
            // BEGIN_CITED
                        private Name7(ControlFlowGraph value1)
                        {
                            Dictionary<int, HashSet<ControlFlowBranch>> value2 = [];
                            Dictionary<int, HashSet<ControlFlowBranch>> value3 = [];
                            Dictionary<int, BasicBlock> value5 = value1.Blocks.ToDictionary(
                                static value4 => value4.Ordinal);
                            foreach (BasicBlock value6 in value1.Blocks)
                            {
                                Name1(value6.ConditionalSuccessor);
                                Name1(value6.FallThroughSuccessor);
                                foreach (ControlFlowBranch value7 in value6.Predecessors)
                                {
                                    Name1(value7);
                                }
                            }

                            Name2 = value2.ToDictionary(
                                static value8 => value8.Key,
                                static value9 => value9.Value.ToArray());
                            Name3 = value3.ToDictionary(
                                static value10 => value10.Key,
                                static value11 => value11.Value.ToArray());
                            Name4 = [];
                            foreach (ControlFlowRegion value13 in Name5(value1.Root)
                                .Where(static value12 => value12.Kind == ControlFlowRegionKind.Finally))
                            {
                                for (int value14 = value13.FirstBlockOrdinal;
                                    value14 <= value13.LastBlockOrdinal;
                                    value14++)
                                {
                                    Name4.Add(value14);
                                }
                            }

                            Name6 = [];
                            foreach (KeyValuePair<int, ControlFlowBranch[]> value15 in Name2)
                            {
                                Name6[value15.Key] = value15.Value
                                    .Where(static value16 => value16.Destination is not null)
                                    .Select(static value17 => value17.Destination!)
                                    .Where(value18 => !Name4.Contains(value18.Ordinal))
                                    .Distinct()
                                    .ToArray();
                            }

                            void Name1(ControlFlowBranch? value19)
                            {
                                if (value19 is null)   // <- MUST-NOT-FIRE here (corrected 2026-12-21, Claude.Overwatch 9cf43836e: null successor is no edge and loses nothing)
                                {
                                    return;
                                }

                                if (value19.Source is BasicBlock value20)
                                {
                                    if (!value2.TryGetValue(
                                        value20.Ordinal,
                                        out HashSet<ControlFlowBranch>? value21))
                                    {
                                        value21 = [];
                                        value2.Add(value20.Ordinal, value21);
                                    }

                                    value21.Add(value19);
                                }

                                if (value19.Destination is BasicBlock value22
                                    && value5.ContainsKey(value22.Ordinal))
                                {
                                    if (!value3.TryGetValue(
                                        value22.Ordinal,
                                        out HashSet<ControlFlowBranch>? value23))
                                    {
                                        value23 = [];
                                        value3.Add(
                                            value22.Ordinal,
                                            value23);
                                    }

                                    value23.Add(value19);
                                }
                            }
                        }
            // END_CITED
                            private readonly global::System.Collections.Generic.Dictionary<int, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch[]> Name2 = default!;
                            private readonly global::System.Collections.Generic.Dictionary<int, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch[]> Name3 = default!;
                            private readonly global::System.Collections.Generic.Dictionary<int, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock[]> Name6 = default!;
                            private readonly global::System.Collections.Generic.HashSet<int> Name4 = default!;
                        }
                    }
                }
            }

            """";

        private const string Source1092 =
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
            namespace CanonicalCase_1092
            {
                public unsafe partial class Name60 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value57) { }
                    private unsafe partial class Name61 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static Name1 Name59(IReadOnlyList<Name1> value1)
                    {
                        HashSet<ISymbol> Name2<TParam1>(Func<Name1, Dictionary<ISymbol, TParam1>> value2)
                        {
                            HashSet<ISymbol> value3 = new(SymbolEqualityComparer.Default);
                            foreach (Name1 value4 in value1)
                            {
                                value3.UnionWith(value2(value4).Keys);
                            }

                            return value3;
                        }

                        Dictionary<ISymbol, Name3> value5 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value8 in Name2(static value6 => value6.Name4))
                        {
                            Name3[] value10 = value1
                                .Select(value7 => value7.Name4.TryGetValue(value8, out Name3? value9) ? value9 : null)
                                .OfType<Name3>()
                                .ToArray();
                            if (value10.Length == 0)   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            Name3 value11 = value10[0];
                            Name3 value12 = value11.Name5();
                            bool value13 = value10.Length == value1.Count;
                            foreach (Name3 value14 in value10)
                            {
                                value12.Name6 &= value14.Name6;
                                value12.Name7 &= value14.Name7;
                                value12.Name8 &= value14.Name8;
                                value12.Name9 &= value14.Name9;
                                value12.Name10 |= value14.Name10;
                                value12.Name11 |= value14.Name11;
                                value12.Name12 &= value14.Name12;
                                value12.Name13 |= value14.Name13;
                                foreach (Name14 value16 in value14.Name15)
                                {
                                    if (!value12.Name15.Any(value15 => value15.Name16(value16)))
                                    {
                                        value12.Name15.Add(value16);
                                    }
                                }
                            }

                            bool value17 = value12.Name17 && value10.All(Name18);
                            if (!value13 && !value17)
                            {
                                value12.Name10 = true;
                                value12.Name9 = false;
                            }

                            if (value10.Any(value18 => value18.Name6 != value12.Name6
                                || value18.Name7 != value12.Name7
                                || value18.Name8 != value12.Name8))
                            {
                                value12.Name10 = true;
                            }

                            if (value10.Any(value19 => value19.Name11 != value12.Name11) && !value12.Name12)
                            {
                                value12.Name13 = true;
                            }

                            value12.Name19 = !value13 && value17
                                ? Name20.Name21
                                : Name22(value10, value1.Count, value11);
                            if (value12.Name19 == Name20.Name23)
                            {
                                value12.Name24 = value10.Max(static value20 => value20.Name24);
                            }

                            value5.Add(value8, value12);
                        }

                        Dictionary<ISymbol, Name25> value21 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value24 in Name2(static value22 => value22.Name26))
                        {
                            Name25[] value26 = value1
                                .Select(value23 => value23.Name26.TryGetValue(value24, out Name25? value25) ? value25 : null)
                                .OfType<Name25>()
                                .ToArray();
                            if (value26.Length == 0)
                            {
                                continue;
                            }

                            Name25 value27 = value26[0];
                            Name3 value29 = value27.Name27.Name28 is not null
                                && value5.TryGetValue(value27.Name27.Name28, out Name3? value28)
                                ? value28
                                : value27.Name27.Name5();
                            Name25 value30 = value27.Name29(value29);
                            bool value31 = value26.Length == value1.Count;
                            foreach (Name25 value32 in value26)
                            {
                                value30.Name30 &= value32.Name30;
                                value30.Name31 |= value32.Name31;
                                value30.Name32 |= value32.Name32;
                                value30.Name33 |= value32.Name33;
                            }

                            if (!value31)
                            {
                                if (value26.All(Name34))
                                {
                                    value30.Name30 = true;
                                    value30.Name31 = false;
                                    value30.Name35 = Name20.Name36;
                                }
                                else
                                {
                                    value30.Name31 = true;
                                }
                            }

                            if (value26.Any(value33 => value33.Name30 != value30.Name30))
                            {
                                value30.Name31 = true;
                            }

                            value30.Name35 = Name37(value26, value1.Count, value27, value30);
                            if (!value31 && !value30.Name31 && value30.Name30)
                            {
                                value30.Name35 = Name20.Name36;
                            }

                            if (value30.Name35 == Name20.Name23)
                            {
                                value30.Name38 = value26.Max(static value34 => value34.Name38);
                            }

                            value21.Add(value24, value30);
                        }

                        Dictionary<ISymbol, Name39> value35 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value38 in Name2(static value36 => value36.Name40))
                        {
                            Name39[] value40 = value1
                                .Select(value37 => value37.Name40.TryGetValue(value38, out Name39? value39) ? value39 : null)
                                .OfType<Name39>()
                                .ToArray();
                            if (value40.Length == 0)
                            {
                                continue;
                            }

                            Name39 value41 = value40[0];
                            Name39 value42 = value41.Name41();
                            if (value40.Length != value1.Count
                                || value40.Any(value43 => value43.Name42 != value41.Name42
                                    || value43.Name43 != value41.Name43
                                    || !string.Equals(value43.Name44, value41.Name44, StringComparison.Ordinal)))
                            {
                                value42.Name43 = Name45.Name46;
                            }

                            value42.Name47 = value40.Any(static value44 => value44.Name47);
                            value42.Name48 = value40.Any(static value45 => value45.Name48);
                            value42.Name49 = value40.Any(static value46 => value46.Name49);
                            value42.Name50 = value40.Length == value1.Count && value40.All(static value47 => value47.Name50);
                            if (value40.Length == value1.Count && value40.All(static value48 => value48.Name43 is Name45.Name51 or Name45.Name52 or Name45.Name53))
                            {
                                value42.Name43 = Name45.Name51;
                                value42.Name47 = false;
                            }

                            value35.Add(value38, value42);
                        }

                        List<Name54> value49 = [];
                        foreach (Name1 value50 in value1)
                        {
                            foreach (Name54 value52 in value50.Name55)
                            {
                                if (!value49.Any(value51 => string.Equals(value51.Name56, value52.Name56, StringComparison.Ordinal) && value51.Name57 == value52.Name57))
                                {
                                    value49.Add(value52);
                                }
                            }
                        }

                        HashSet<Name3> value53 = [];
                        foreach (Name1 value54 in value1)
                        {
                            foreach (Name3 value55 in value54.Name58)
                            {
                                if (value55.Name28 is not null && value5.TryGetValue(value55.Name28, out Name3? value56))
                                {
                                    value53.Add(value56);
                                }
                            }
                        }

                        return new Name1(value5, value21, value35, value49, value53);
                    }
            // END_CITED
                        private static bool Name34(Name60.Name61.Name25 value58) { return default!; }
                        private static bool Name18(Name60.Name61.Name3 value59) { return default!; }
                        private static Name60.Name61.Name20 Name22(Name60.Name61.Name3[] value60, int value61, Name60.Name61.Name3 value62) { return default!; }
                        private static Name60.Name61.Name20 Name37(Name60.Name61.Name25[] value63, int value64, Name60.Name61.Name25 value65, Name60.Name61.Name25 value66) { return default!; }
                        private unsafe partial class Name1
                        {
                            internal Name1(global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name3> value67, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name25> value68, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name39> value69, global::System.Collections.Generic.List<Name60.Name61.Name54> value70, global::System.Collections.Generic.HashSet<Name60.Name61.Name3> value71) { }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name3> Name4 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name25> Name26 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name39> Name40 { get; }
                            internal global::System.Collections.Generic.List<Name60.Name61.Name54> Name55 { get; }
                            internal global::System.Collections.Generic.HashSet<Name60.Name61.Name3> Name58 { get; }
                        }
                        private unsafe partial class Name14
                        {
                            internal bool Name16(Name60.Name61.Name14 value72) { return default!; }
                        }
                        private enum Name20
                        {
                            Name21 = 0,
                            Name36 = 1,
                            Name23 = 2,
                        }
                        private unsafe partial class Name25
                        {
                            internal Name60.Name61.Name3 Name27 { get; set; }
                            internal int Name38 { get; set; }
                            internal bool Name30 { get; set; }
                            internal bool Name31 { get; set; }
                            internal bool Name32 { get; set; }
                            internal bool Name33 { get; set; }
                            internal Name60.Name61.Name20 Name35 { get; set; }
                            internal Name60.Name61.Name25 Name29(Name60.Name61.Name3 value73) { return default!; }
                        }
                        private unsafe partial class Name3
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name28 { get; }
                            internal bool Name6 { get; set; }
                            internal bool Name7 { get; set; }
                            internal bool Name8 { get; set; }
                            internal bool Name9 { get; set; }
                            internal bool Name17 { get; set; }
                            internal bool Name10 { get; set; }
                            internal bool Name11 { get; set; }
                            internal bool Name13 { get; set; }
                            internal bool Name12 { get; set; }
                            internal int Name24 { get; set; }
                            internal Name60.Name61.Name20 Name19 { get; set; }
                            internal global::System.Collections.Generic.List<Name60.Name61.Name14> Name15 { get; set; }
                            internal Name60.Name61.Name3 Name5() { return default!; }
                        }
                        private unsafe partial class Name39
                        {
                            internal string Name44 { get; }
                            internal Name60.Name61.Name62 Name42 { get; }
                            internal Name60.Name61.Name45 Name43 { get; set; }
                            internal bool Name48 { get; set; }
                            internal bool Name49 { get; set; }
                            internal bool Name50 { get; set; }
                            internal bool Name47 { get; set; }
                            internal Name60.Name61.Name39 Name41() { return default!; }
                        }
                        private enum Name45
                        {
                            Name51 = 0,
                            Name63 = 1,
                            Name53 = 2,
                            Name52 = 3,
                            Name46 = 4,
                        }
                        private unsafe readonly partial struct Name54
                        {
                            internal string Name56 { get; }
                            internal int Name57 { get; }
                        }
                        private enum Name62
                        {
                            Name64 = 0,
                            Name65 = 1,
                            Name66 = 2,
                        }
                    }
                }
            }

            """";

        private const string Source1093 =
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
            namespace CanonicalCase_1093
            {
                public unsafe partial class Name60 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value57) { }
                    private unsafe partial class Name61 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static Name1 Name59(IReadOnlyList<Name1> value1)
                    {
                        HashSet<ISymbol> Name2<TParam1>(Func<Name1, Dictionary<ISymbol, TParam1>> value2)
                        {
                            HashSet<ISymbol> value3 = new(SymbolEqualityComparer.Default);
                            foreach (Name1 value4 in value1)
                            {
                                value3.UnionWith(value2(value4).Keys);
                            }

                            return value3;
                        }

                        Dictionary<ISymbol, Name3> value5 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value8 in Name2(static value6 => value6.Name4))
                        {
                            Name3[] value10 = value1
                                .Select(value7 => value7.Name4.TryGetValue(value8, out Name3? value9) ? value9 : null)
                                .OfType<Name3>()
                                .ToArray();
                            if (value10.Length == 0)
                            {
                                continue;
                            }

                            Name3 value11 = value10[0];
                            Name3 value12 = value11.Name5();
                            bool value13 = value10.Length == value1.Count;
                            foreach (Name3 value14 in value10)
                            {
                                value12.Name6 &= value14.Name6;
                                value12.Name7 &= value14.Name7;
                                value12.Name8 &= value14.Name8;
                                value12.Name9 &= value14.Name9;
                                value12.Name10 |= value14.Name10;
                                value12.Name11 |= value14.Name11;
                                value12.Name12 &= value14.Name12;
                                value12.Name13 |= value14.Name13;
                                foreach (Name14 value16 in value14.Name15)
                                {
                                    if (!value12.Name15.Any(value15 => value15.Name16(value16)))
                                    {
                                        value12.Name15.Add(value16);
                                    }
                                }
                            }

                            bool value17 = value12.Name17 && value10.All(Name18);
                            if (!value13 && !value17)
                            {
                                value12.Name10 = true;
                                value12.Name9 = false;
                            }

                            if (value10.Any(value18 => value18.Name6 != value12.Name6
                                || value18.Name7 != value12.Name7
                                || value18.Name8 != value12.Name8))
                            {
                                value12.Name10 = true;
                            }

                            if (value10.Any(value19 => value19.Name11 != value12.Name11) && !value12.Name12)
                            {
                                value12.Name13 = true;
                            }

                            value12.Name19 = !value13 && value17
                                ? Name20.Name21
                                : Name22(value10, value1.Count, value11);
                            if (value12.Name19 == Name20.Name23)
                            {
                                value12.Name24 = value10.Max(static value20 => value20.Name24);
                            }

                            value5.Add(value8, value12);
                        }

                        Dictionary<ISymbol, Name25> value21 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value24 in Name2(static value22 => value22.Name26))
                        {
                            Name25[] value26 = value1
                                .Select(value23 => value23.Name26.TryGetValue(value24, out Name25? value25) ? value25 : null)
                                .OfType<Name25>()
                                .ToArray();
                            if (value26.Length == 0)   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            Name25 value27 = value26[0];
                            Name3 value29 = value27.Name27.Name28 is not null
                                && value5.TryGetValue(value27.Name27.Name28, out Name3? value28)
                                ? value28
                                : value27.Name27.Name5();
                            Name25 value30 = value27.Name29(value29);
                            bool value31 = value26.Length == value1.Count;
                            foreach (Name25 value32 in value26)
                            {
                                value30.Name30 &= value32.Name30;
                                value30.Name31 |= value32.Name31;
                                value30.Name32 |= value32.Name32;
                                value30.Name33 |= value32.Name33;
                            }

                            if (!value31)
                            {
                                if (value26.All(Name34))
                                {
                                    value30.Name30 = true;
                                    value30.Name31 = false;
                                    value30.Name35 = Name20.Name36;
                                }
                                else
                                {
                                    value30.Name31 = true;
                                }
                            }

                            if (value26.Any(value33 => value33.Name30 != value30.Name30))
                            {
                                value30.Name31 = true;
                            }

                            value30.Name35 = Name37(value26, value1.Count, value27, value30);
                            if (!value31 && !value30.Name31 && value30.Name30)
                            {
                                value30.Name35 = Name20.Name36;
                            }

                            if (value30.Name35 == Name20.Name23)
                            {
                                value30.Name38 = value26.Max(static value34 => value34.Name38);
                            }

                            value21.Add(value24, value30);
                        }

                        Dictionary<ISymbol, Name39> value35 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value38 in Name2(static value36 => value36.Name40))
                        {
                            Name39[] value40 = value1
                                .Select(value37 => value37.Name40.TryGetValue(value38, out Name39? value39) ? value39 : null)
                                .OfType<Name39>()
                                .ToArray();
                            if (value40.Length == 0)
                            {
                                continue;
                            }

                            Name39 value41 = value40[0];
                            Name39 value42 = value41.Name41();
                            if (value40.Length != value1.Count
                                || value40.Any(value43 => value43.Name42 != value41.Name42
                                    || value43.Name43 != value41.Name43
                                    || !string.Equals(value43.Name44, value41.Name44, StringComparison.Ordinal)))
                            {
                                value42.Name43 = Name45.Name46;
                            }

                            value42.Name47 = value40.Any(static value44 => value44.Name47);
                            value42.Name48 = value40.Any(static value45 => value45.Name48);
                            value42.Name49 = value40.Any(static value46 => value46.Name49);
                            value42.Name50 = value40.Length == value1.Count && value40.All(static value47 => value47.Name50);
                            if (value40.Length == value1.Count && value40.All(static value48 => value48.Name43 is Name45.Name51 or Name45.Name52 or Name45.Name53))
                            {
                                value42.Name43 = Name45.Name51;
                                value42.Name47 = false;
                            }

                            value35.Add(value38, value42);
                        }

                        List<Name54> value49 = [];
                        foreach (Name1 value50 in value1)
                        {
                            foreach (Name54 value52 in value50.Name55)
                            {
                                if (!value49.Any(value51 => string.Equals(value51.Name56, value52.Name56, StringComparison.Ordinal) && value51.Name57 == value52.Name57))
                                {
                                    value49.Add(value52);
                                }
                            }
                        }

                        HashSet<Name3> value53 = [];
                        foreach (Name1 value54 in value1)
                        {
                            foreach (Name3 value55 in value54.Name58)
                            {
                                if (value55.Name28 is not null && value5.TryGetValue(value55.Name28, out Name3? value56))
                                {
                                    value53.Add(value56);
                                }
                            }
                        }

                        return new Name1(value5, value21, value35, value49, value53);
                    }
            // END_CITED
                        private static bool Name34(Name60.Name61.Name25 value58) { return default!; }
                        private static bool Name18(Name60.Name61.Name3 value59) { return default!; }
                        private static Name60.Name61.Name20 Name22(Name60.Name61.Name3[] value60, int value61, Name60.Name61.Name3 value62) { return default!; }
                        private static Name60.Name61.Name20 Name37(Name60.Name61.Name25[] value63, int value64, Name60.Name61.Name25 value65, Name60.Name61.Name25 value66) { return default!; }
                        private unsafe partial class Name1
                        {
                            internal Name1(global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name3> value67, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name25> value68, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name39> value69, global::System.Collections.Generic.List<Name60.Name61.Name54> value70, global::System.Collections.Generic.HashSet<Name60.Name61.Name3> value71) { }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name3> Name4 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name25> Name26 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name39> Name40 { get; }
                            internal global::System.Collections.Generic.List<Name60.Name61.Name54> Name55 { get; }
                            internal global::System.Collections.Generic.HashSet<Name60.Name61.Name3> Name58 { get; }
                        }
                        private unsafe partial class Name14
                        {
                            internal bool Name16(Name60.Name61.Name14 value72) { return default!; }
                        }
                        private enum Name20
                        {
                            Name21 = 0,
                            Name36 = 1,
                            Name23 = 2,
                        }
                        private unsafe partial class Name25
                        {
                            internal Name60.Name61.Name3 Name27 { get; set; }
                            internal int Name38 { get; set; }
                            internal bool Name30 { get; set; }
                            internal bool Name31 { get; set; }
                            internal bool Name32 { get; set; }
                            internal bool Name33 { get; set; }
                            internal Name60.Name61.Name20 Name35 { get; set; }
                            internal Name60.Name61.Name25 Name29(Name60.Name61.Name3 value73) { return default!; }
                        }
                        private unsafe partial class Name3
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name28 { get; }
                            internal bool Name6 { get; set; }
                            internal bool Name7 { get; set; }
                            internal bool Name8 { get; set; }
                            internal bool Name9 { get; set; }
                            internal bool Name17 { get; set; }
                            internal bool Name10 { get; set; }
                            internal bool Name11 { get; set; }
                            internal bool Name13 { get; set; }
                            internal bool Name12 { get; set; }
                            internal int Name24 { get; set; }
                            internal Name60.Name61.Name20 Name19 { get; set; }
                            internal global::System.Collections.Generic.List<Name60.Name61.Name14> Name15 { get; set; }
                            internal Name60.Name61.Name3 Name5() { return default!; }
                        }
                        private unsafe partial class Name39
                        {
                            internal string Name44 { get; }
                            internal Name60.Name61.Name62 Name42 { get; }
                            internal Name60.Name61.Name45 Name43 { get; set; }
                            internal bool Name48 { get; set; }
                            internal bool Name49 { get; set; }
                            internal bool Name50 { get; set; }
                            internal bool Name47 { get; set; }
                            internal Name60.Name61.Name39 Name41() { return default!; }
                        }
                        private enum Name45
                        {
                            Name51 = 0,
                            Name63 = 1,
                            Name53 = 2,
                            Name52 = 3,
                            Name46 = 4,
                        }
                        private unsafe readonly partial struct Name54
                        {
                            internal string Name56 { get; }
                            internal int Name57 { get; }
                        }
                        private enum Name62
                        {
                            Name64 = 0,
                            Name65 = 1,
                            Name66 = 2,
                        }
                    }
                }
            }

            """";

        private const string Source1094 =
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
            namespace CanonicalCase_1094
            {
                public unsafe partial class Name60 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value57) { }
                    private unsafe partial class Name61 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static Name1 Name59(IReadOnlyList<Name1> value1)
                    {
                        HashSet<ISymbol> Name2<TParam1>(Func<Name1, Dictionary<ISymbol, TParam1>> value2)
                        {
                            HashSet<ISymbol> value3 = new(SymbolEqualityComparer.Default);
                            foreach (Name1 value4 in value1)
                            {
                                value3.UnionWith(value2(value4).Keys);
                            }

                            return value3;
                        }

                        Dictionary<ISymbol, Name3> value5 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value8 in Name2(static value6 => value6.Name4))
                        {
                            Name3[] value10 = value1
                                .Select(value7 => value7.Name4.TryGetValue(value8, out Name3? value9) ? value9 : null)
                                .OfType<Name3>()
                                .ToArray();
                            if (value10.Length == 0)
                            {
                                continue;
                            }

                            Name3 value11 = value10[0];
                            Name3 value12 = value11.Name5();
                            bool value13 = value10.Length == value1.Count;
                            foreach (Name3 value14 in value10)
                            {
                                value12.Name6 &= value14.Name6;
                                value12.Name7 &= value14.Name7;
                                value12.Name8 &= value14.Name8;
                                value12.Name9 &= value14.Name9;
                                value12.Name10 |= value14.Name10;
                                value12.Name11 |= value14.Name11;
                                value12.Name12 &= value14.Name12;
                                value12.Name13 |= value14.Name13;
                                foreach (Name14 value16 in value14.Name15)
                                {
                                    if (!value12.Name15.Any(value15 => value15.Name16(value16)))
                                    {
                                        value12.Name15.Add(value16);
                                    }
                                }
                            }

                            bool value17 = value12.Name17 && value10.All(Name18);
                            if (!value13 && !value17)
                            {
                                value12.Name10 = true;
                                value12.Name9 = false;
                            }

                            if (value10.Any(value18 => value18.Name6 != value12.Name6
                                || value18.Name7 != value12.Name7
                                || value18.Name8 != value12.Name8))
                            {
                                value12.Name10 = true;
                            }

                            if (value10.Any(value19 => value19.Name11 != value12.Name11) && !value12.Name12)
                            {
                                value12.Name13 = true;
                            }

                            value12.Name19 = !value13 && value17
                                ? Name20.Name21
                                : Name22(value10, value1.Count, value11);
                            if (value12.Name19 == Name20.Name23)
                            {
                                value12.Name24 = value10.Max(static value20 => value20.Name24);
                            }

                            value5.Add(value8, value12);
                        }

                        Dictionary<ISymbol, Name25> value21 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value24 in Name2(static value22 => value22.Name26))
                        {
                            Name25[] value26 = value1
                                .Select(value23 => value23.Name26.TryGetValue(value24, out Name25? value25) ? value25 : null)
                                .OfType<Name25>()
                                .ToArray();
                            if (value26.Length == 0)
                            {
                                continue;
                            }

                            Name25 value27 = value26[0];
                            Name3 value29 = value27.Name27.Name28 is not null
                                && value5.TryGetValue(value27.Name27.Name28, out Name3? value28)
                                ? value28
                                : value27.Name27.Name5();
                            Name25 value30 = value27.Name29(value29);
                            bool value31 = value26.Length == value1.Count;
                            foreach (Name25 value32 in value26)
                            {
                                value30.Name30 &= value32.Name30;
                                value30.Name31 |= value32.Name31;
                                value30.Name32 |= value32.Name32;
                                value30.Name33 |= value32.Name33;
                            }

                            if (!value31)
                            {
                                if (value26.All(Name34))
                                {
                                    value30.Name30 = true;
                                    value30.Name31 = false;
                                    value30.Name35 = Name20.Name36;
                                }
                                else
                                {
                                    value30.Name31 = true;
                                }
                            }

                            if (value26.Any(value33 => value33.Name30 != value30.Name30))
                            {
                                value30.Name31 = true;
                            }

                            value30.Name35 = Name37(value26, value1.Count, value27, value30);
                            if (!value31 && !value30.Name31 && value30.Name30)
                            {
                                value30.Name35 = Name20.Name36;
                            }

                            if (value30.Name35 == Name20.Name23)
                            {
                                value30.Name38 = value26.Max(static value34 => value34.Name38);
                            }

                            value21.Add(value24, value30);
                        }

                        Dictionary<ISymbol, Name39> value35 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value38 in Name2(static value36 => value36.Name40))
                        {
                            Name39[] value40 = value1
                                .Select(value37 => value37.Name40.TryGetValue(value38, out Name39? value39) ? value39 : null)
                                .OfType<Name39>()
                                .ToArray();
                            if (value40.Length == 0)   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            Name39 value41 = value40[0];
                            Name39 value42 = value41.Name41();
                            if (value40.Length != value1.Count
                                || value40.Any(value43 => value43.Name42 != value41.Name42
                                    || value43.Name43 != value41.Name43
                                    || !string.Equals(value43.Name44, value41.Name44, StringComparison.Ordinal)))
                            {
                                value42.Name43 = Name45.Name46;
                            }

                            value42.Name47 = value40.Any(static value44 => value44.Name47);
                            value42.Name48 = value40.Any(static value45 => value45.Name48);
                            value42.Name49 = value40.Any(static value46 => value46.Name49);
                            value42.Name50 = value40.Length == value1.Count && value40.All(static value47 => value47.Name50);
                            if (value40.Length == value1.Count && value40.All(static value48 => value48.Name43 is Name45.Name51 or Name45.Name52 or Name45.Name53))
                            {
                                value42.Name43 = Name45.Name51;
                                value42.Name47 = false;
                            }

                            value35.Add(value38, value42);
                        }

                        List<Name54> value49 = [];
                        foreach (Name1 value50 in value1)
                        {
                            foreach (Name54 value52 in value50.Name55)
                            {
                                if (!value49.Any(value51 => string.Equals(value51.Name56, value52.Name56, StringComparison.Ordinal) && value51.Name57 == value52.Name57))
                                {
                                    value49.Add(value52);
                                }
                            }
                        }

                        HashSet<Name3> value53 = [];
                        foreach (Name1 value54 in value1)
                        {
                            foreach (Name3 value55 in value54.Name58)
                            {
                                if (value55.Name28 is not null && value5.TryGetValue(value55.Name28, out Name3? value56))
                                {
                                    value53.Add(value56);
                                }
                            }
                        }

                        return new Name1(value5, value21, value35, value49, value53);
                    }
            // END_CITED
                        private static bool Name34(Name60.Name61.Name25 value58) { return default!; }
                        private static bool Name18(Name60.Name61.Name3 value59) { return default!; }
                        private static Name60.Name61.Name20 Name22(Name60.Name61.Name3[] value60, int value61, Name60.Name61.Name3 value62) { return default!; }
                        private static Name60.Name61.Name20 Name37(Name60.Name61.Name25[] value63, int value64, Name60.Name61.Name25 value65, Name60.Name61.Name25 value66) { return default!; }
                        private unsafe partial class Name1
                        {
                            internal Name1(global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name3> value67, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name25> value68, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name39> value69, global::System.Collections.Generic.List<Name60.Name61.Name54> value70, global::System.Collections.Generic.HashSet<Name60.Name61.Name3> value71) { }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name3> Name4 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name25> Name26 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name39> Name40 { get; }
                            internal global::System.Collections.Generic.List<Name60.Name61.Name54> Name55 { get; }
                            internal global::System.Collections.Generic.HashSet<Name60.Name61.Name3> Name58 { get; }
                        }
                        private unsafe partial class Name14
                        {
                            internal bool Name16(Name60.Name61.Name14 value72) { return default!; }
                        }
                        private enum Name20
                        {
                            Name21 = 0,
                            Name36 = 1,
                            Name23 = 2,
                        }
                        private unsafe partial class Name25
                        {
                            internal Name60.Name61.Name3 Name27 { get; set; }
                            internal int Name38 { get; set; }
                            internal bool Name30 { get; set; }
                            internal bool Name31 { get; set; }
                            internal bool Name32 { get; set; }
                            internal bool Name33 { get; set; }
                            internal Name60.Name61.Name20 Name35 { get; set; }
                            internal Name60.Name61.Name25 Name29(Name60.Name61.Name3 value73) { return default!; }
                        }
                        private unsafe partial class Name3
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name28 { get; }
                            internal bool Name6 { get; set; }
                            internal bool Name7 { get; set; }
                            internal bool Name8 { get; set; }
                            internal bool Name9 { get; set; }
                            internal bool Name17 { get; set; }
                            internal bool Name10 { get; set; }
                            internal bool Name11 { get; set; }
                            internal bool Name13 { get; set; }
                            internal bool Name12 { get; set; }
                            internal int Name24 { get; set; }
                            internal Name60.Name61.Name20 Name19 { get; set; }
                            internal global::System.Collections.Generic.List<Name60.Name61.Name14> Name15 { get; set; }
                            internal Name60.Name61.Name3 Name5() { return default!; }
                        }
                        private unsafe partial class Name39
                        {
                            internal string Name44 { get; }
                            internal Name60.Name61.Name62 Name42 { get; }
                            internal Name60.Name61.Name45 Name43 { get; set; }
                            internal bool Name48 { get; set; }
                            internal bool Name49 { get; set; }
                            internal bool Name50 { get; set; }
                            internal bool Name47 { get; set; }
                            internal Name60.Name61.Name39 Name41() { return default!; }
                        }
                        private enum Name45
                        {
                            Name51 = 0,
                            Name63 = 1,
                            Name53 = 2,
                            Name52 = 3,
                            Name46 = 4,
                        }
                        private unsafe readonly partial struct Name54
                        {
                            internal string Name56 { get; }
                            internal int Name57 { get; }
                        }
                        private enum Name62
                        {
                            Name64 = 0,
                            Name65 = 1,
                            Name66 = 2,
                        }
                    }
                }
            }

            """";

        private const string Source1095 =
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
            namespace CanonicalCase_1095
            {
                // A value from outside the analysed code (the approved opaque form, as in CC-1224 to CC-1226).
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                internal static unsafe partial class Name18
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name34 = Name37(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name19 = Name37(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name24 = Name37(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name37(string value33, string value34, string value35, global::Microsoft.CodeAnalysis.DiagnosticSeverity value36 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value37 = default) { return default!; }
                }
                public unsafe partial class Name41 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value38) { }
                    private unsafe partial class Name42 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    
                    
                    private void Name35(IPatternOperation value1, ISymbol? value2)
                    {
                        if (value2 is not ILocalSymbol value3)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        bool value4 = Name1(value3.Type);
                        bool value5 = !value4 && Name2(value3.Type);
                        bool value6 = !value4 && !value5 && Name3(value3.Type);
                        bool value7 = !value4 && !value5 && !value6 && Name4(value3.Type);
                        if (!value4 && !value5 && !value6 && !value7)
                        {
                            return;
                        }

                        if (!Name5)
                        {
                            Name6.Add(value3);
                        }

                        IOperation? value8 = Name7(value1);
                        Name8 value9 = new(value3, value1.Syntax);

                        if (value4)
                        {
                            
                            
                            if (value8 is not null && Name9(value8) is Name10 value10)
                            {
                                Name11(value10, value9);
                                Name12[value3] = new Name10(value3, value10.Name13, value10.Name14, value11: false, value1.Syntax)
                                {
                                    Name15 = value10.Name15,
                                    Name16 = true,
                                };
                                return;
                            }

                            Name17(Name18.Name19, value1.Syntax, Name20(value1, value3), value3.Name);
                            Name21 value17 = new(value12: null, value3.Type, Name22(value3.Type), value13: false, value14: false, value15: false, value16: false, value1.Syntax);
                            Name12[value3] = new Name10(value3, value17, 0, value11: false, value1.Syntax) { Name16 = true };
                            return;
                        }

                        if (value5)
                        {
                            if (value8 is not null)
                            {
                                Name23(value9, value8);
                                return;
                            }

                            Name17(Name18.Name24, value1.Syntax, Name20(value1, value3), value3.Name);
                            Name25[value3] = Name26.Name27(value3, value1.Syntax);
                            return;
                        }

                        if (value6)
                        {
                            if (value8 is not null)
                            {
                                Name28(value9, value8);
                                return;
                            }

                            Name29(value1.Syntax, value3.Name);
                            return;
                        }

                        if (value8 is not null && Name30(value9, value8))
                        {
                            return;
                        }

                        if (value8 is not null && Name31(value8) is Name21 value18)
                        {
                            if (!SymbolEqualityComparer.Default.Equals(value18.Name32, value3))
                            {
                                Name33(value18, value9);
                            }

                            return;
                        }

                        Name17(Name18.Name34, value1.Syntax, Name20(value1, value3), value3.Name);
                    }
            // END_CITED
                        private readonly Name41.Name43 Name39 = OpaqueStub.Value<Name41.Name43>();
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name41.Name42.Name10> Name12 = OpaqueStub.Value<global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name41.Name42.Name10>>();
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name41.Name42.Name26> Name25 = OpaqueStub.Value<global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name41.Name42.Name26>>();
                        private readonly global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> Name6 = OpaqueStub.Value<global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>>();
                        private readonly global::System.Collections.Generic.HashSet<string> Name38 = OpaqueStub.Value<global::System.Collections.Generic.HashSet<string>>();
                        private bool Name5;
                        private global::Microsoft.CodeAnalysis.IOperation? Name7(global::Microsoft.CodeAnalysis.Operations.IPatternOperation value39) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private static string Name20(global::Microsoft.CodeAnalysis.Operations.IPatternOperation value40, global::Microsoft.CodeAnalysis.ILocalSymbol value41) { return default!; }
                        private void Name28(Name41.Name42.Name8 value42, global::Microsoft.CodeAnalysis.IOperation? value43) { }
                        private void Name23(Name41.Name42.Name8 value44, global::Microsoft.CodeAnalysis.IOperation? value45) { }
                        private void Name29(global::Microsoft.CodeAnalysis.SyntaxNode value46, string value47) { }
                        private void Name11(Name41.Name42.Name10 value48, Name41.Name42.Name8 value49) { }
                        private void Name33(Name41.Name42.Name21 value50, Name41.Name42.Name8 value51) { }
                        private Name41.Name42.Name21? Name31(global::Microsoft.CodeAnalysis.IOperation? value52) => OpaqueStub.Value<Name41.Name42.Name21?>();
                        private bool Name30(Name41.Name42.Name8 value53, global::Microsoft.CodeAnalysis.IOperation value54) => OpaqueStub.Value<bool>();
                        private Name41.Name42.Name10? Name9(global::Microsoft.CodeAnalysis.IOperation? value55) => OpaqueStub.Value<Name41.Name42.Name10?>();
                        private bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value56) { return default!; }
                        private bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value57) { return default!; }
                        private bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value58) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value59) { return default!; }
                        private bool Name22(global::Microsoft.CodeAnalysis.ITypeSymbol? value60) { return default!; }
                                private void Name17(DiagnosticDescriptor value19, SyntaxNode value20, params object[] value21) =>
                        Name36(value19, value20, value22: null, value21);
                                private void Name36(
                        DiagnosticDescriptor value23,
                        SyntaxNode value24,
                        string? value22,
                        params object[] value25)
                    {
                        if (Name5)
                        {
                            return;
                        }

                        string value26 = value23.Id + "…1" + value24.SpanStart + "…2" + string.Join("…3", value25);
                        if (!Name38.Add(value26))
                        {
                            return;
                        }

                        FileLinePositionSpan value27 = value24.GetLocation().GetLineSpan();
                        string value29 = value22
                            ?? string.Join("…4", value25.Select(value28 => value28?.ToString() ?? string.Empty));
                        string value31 = string.IsNullOrEmpty(value27.Path)
                            ? value24.SyntaxTree.FilePath is { Length: > 0 } value30 ? value30 : "…5"
                            : value27.Path;
                        ImmutableDictionary<string, string?> value32 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value23.Id)
                            .Add("…7", value29)
                            .Add("…8", value29)
                            .Add("…9", $"{value31}…10{value27.StartLinePosition.Line + 1}…11{value27.StartLinePosition.Character + 1}")
                            .Add("…12", value31)
                            .Add("…13", (value27.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value27.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value23.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value23.Id);
                        Name39.Name40(Diagnostic.Create(
                            value23,
                            value24.GetLocation(),
                            properties: value32,
                            messageArgs: value25));
                    }
                        private unsafe partial class Name10
                        {
                            private readonly bool value11;
                            internal Name10(global::Microsoft.CodeAnalysis.ISymbol? value61, Name41.Name42.Name21 value62, int value63, bool value11, global::Microsoft.CodeAnalysis.SyntaxNode value64) { }
                            internal Name41.Name42.Name21 Name13 { get; set; }
                            internal int Name14 { get; set; }
                            internal bool Name16 { get; set; }
                            internal Name41.Name42.Name44 Name15 { get; set; }
                        }
                        private unsafe partial class Name21
                        {
                            private readonly global::Microsoft.CodeAnalysis.ISymbol? value12;
                            private readonly bool value13;
                            private readonly bool value14;
                            private readonly bool value15;
                            private readonly bool value16;
                            internal Name21(global::Microsoft.CodeAnalysis.ISymbol? value12, global::Microsoft.CodeAnalysis.ITypeSymbol value65, bool value66, bool value13, bool value14, bool value15, bool value16, global::Microsoft.CodeAnalysis.SyntaxNode value67, global::Microsoft.CodeAnalysis.Text.TextSpan? value68 = default) { }
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name32 { get; }
                        }
                        private unsafe partial class Name26
                        {
                            internal static Name41.Name42.Name26 Name27(global::Microsoft.CodeAnalysis.ISymbol value69, global::Microsoft.CodeAnalysis.SyntaxNode value70, Name41.Name42.Name45 value71 = (Name41.Name42.Name45)0, bool value72 = false) { return default!; }
                        }
                        private enum Name44
                        {
                            Name46 = 0,
                            Name47 = 1,
                            Name48 = 2,
                        }
                        private enum Name45
                        {
                            Name49 = 0,
                            Name50 = 1,
                            Name51 = 2,
                        }
                        private unsafe readonly partial struct Name8
                        {
                            internal Name8(global::Microsoft.CodeAnalysis.ISymbol? value73, global::Microsoft.CodeAnalysis.SyntaxNode value74) { }
                        }
                    }
                    private unsafe partial interface Name43
                    {
                        void Name40(global::Microsoft.CodeAnalysis.Diagnostic value75);
                    }
                }
            }

            """";

        private const string Source1096 =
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
            namespace CanonicalCase_1096
            {
                // A value from outside the analysed code (the approved opaque form, as in CC-1224 to CC-1226).
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                internal static unsafe partial class Name18
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name34 = Name37(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name19 = Name37(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name24 = Name37(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name37(string value33, string value34, string value35, global::Microsoft.CodeAnalysis.DiagnosticSeverity value36 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value37 = default) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.DiagnosticDescriptor>();
                }
                public unsafe partial class Name41 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value38) { }
                    private unsafe partial class Name42 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    
                    
                    private void Name35(IPatternOperation value1, ISymbol? value2)
                    {
                        if (value2 is not ILocalSymbol value3)
                        {
                            return;
                        }

                        bool value4 = Name1(value3.Type);
                        bool value5 = !value4 && Name2(value3.Type);
                        bool value6 = !value4 && !value5 && Name3(value3.Type);
                        bool value7 = !value4 && !value5 && !value6 && Name4(value3.Type);
                        if (!value4 && !value5 && !value6 && !value7)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        if (!Name5)
                        {
                            Name6.Add(value3);
                        }

                        IOperation? value8 = Name7(value1);
                        Name8 value9 = new(value3, value1.Syntax);

                        if (value4)
                        {
                            
                            
                            if (value8 is not null && Name9(value8) is Name10 value10)
                            {
                                Name11(value10, value9);
                                Name12[value3] = new Name10(value3, value10.Name13, value10.Name14, value11: false, value1.Syntax)
                                {
                                    Name15 = value10.Name15,
                                    Name16 = true,
                                };
                                return;
                            }

                            Name17(Name18.Name19, value1.Syntax, Name20(value1, value3), value3.Name);
                            Name21 value17 = new(value12: null, value3.Type, Name22(value3.Type), value13: false, value14: false, value15: false, value16: false, value1.Syntax);
                            Name12[value3] = new Name10(value3, value17, 0, value11: false, value1.Syntax) { Name16 = true };
                            return;
                        }

                        if (value5)
                        {
                            if (value8 is not null)
                            {
                                Name23(value9, value8);
                                return;
                            }

                            Name17(Name18.Name24, value1.Syntax, Name20(value1, value3), value3.Name);
                            Name25[value3] = Name26.Name27(value3, value1.Syntax);
                            return;
                        }

                        if (value6)
                        {
                            if (value8 is not null)
                            {
                                Name28(value9, value8);
                                return;
                            }

                            Name29(value1.Syntax, value3.Name);
                            return;
                        }

                        if (value8 is not null && Name30(value9, value8))
                        {
                            return;
                        }

                        if (value8 is not null && Name31(value8) is Name21 value18)
                        {
                            if (!SymbolEqualityComparer.Default.Equals(value18.Name32, value3))
                            {
                                Name33(value18, value9);
                            }

                            return;
                        }

                        Name17(Name18.Name34, value1.Syntax, Name20(value1, value3), value3.Name);
                    }
            // END_CITED
                        private readonly Name41.Name43 Name39 = OpaqueStub.Value<Name41.Name43>();
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name41.Name42.Name10> Name12 = OpaqueStub.Value<global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name41.Name42.Name10>>();
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name41.Name42.Name26> Name25 = OpaqueStub.Value<global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name41.Name42.Name26>>();
                        private readonly global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> Name6 = OpaqueStub.Value<global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>>();
                        private readonly global::System.Collections.Generic.HashSet<string> Name38 = OpaqueStub.Value<global::System.Collections.Generic.HashSet<string>>();
                        private bool Name5;
                        private global::Microsoft.CodeAnalysis.IOperation? Name7(global::Microsoft.CodeAnalysis.Operations.IPatternOperation value39) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private static string Name20(global::Microsoft.CodeAnalysis.Operations.IPatternOperation value40, global::Microsoft.CodeAnalysis.ILocalSymbol value41) => OpaqueStub.Value<string>();
                        private void Name28(Name41.Name42.Name8 value42, global::Microsoft.CodeAnalysis.IOperation? value43) { }
                        private void Name23(Name41.Name42.Name8 value44, global::Microsoft.CodeAnalysis.IOperation? value45) { }
                        private void Name29(global::Microsoft.CodeAnalysis.SyntaxNode value46, string value47) { }
                        private void Name11(Name41.Name42.Name10 value48, Name41.Name42.Name8 value49) { }
                        private void Name33(Name41.Name42.Name21 value50, Name41.Name42.Name8 value51) { }
                        private Name41.Name42.Name21? Name31(global::Microsoft.CodeAnalysis.IOperation? value52) => OpaqueStub.Value<Name41.Name42.Name21?>();
                        private bool Name30(Name41.Name42.Name8 value53, global::Microsoft.CodeAnalysis.IOperation value54) => OpaqueStub.Value<bool>();
                        private Name41.Name42.Name10? Name9(global::Microsoft.CodeAnalysis.IOperation? value55) => OpaqueStub.Value<Name41.Name42.Name10?>();
                        private bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value56) => OpaqueStub.Value<bool>();
                        private bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value57) => OpaqueStub.Value<bool>();
                        private bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value58) => OpaqueStub.Value<bool>();
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value59) => OpaqueStub.Value<bool>();
                        private bool Name22(global::Microsoft.CodeAnalysis.ITypeSymbol? value60) => OpaqueStub.Value<bool>();
                                private void Name17(DiagnosticDescriptor value19, SyntaxNode value20, params object[] value21) =>
                        Name36(value19, value20, value22: null, value21);
                                private void Name36(
                        DiagnosticDescriptor value23,
                        SyntaxNode value24,
                        string? value22,
                        params object[] value25)
                    {
                        if (Name5)
                        {
                            return;
                        }

                        string value26 = value23.Id + "…1" + value24.SpanStart + "…2" + string.Join("…3", value25);
                        if (!Name38.Add(value26))
                        {
                            return;
                        }

                        FileLinePositionSpan value27 = value24.GetLocation().GetLineSpan();
                        string value29 = value22
                            ?? string.Join("…4", value25.Select(value28 => value28?.ToString() ?? string.Empty));
                        string value31 = string.IsNullOrEmpty(value27.Path)
                            ? value24.SyntaxTree.FilePath is { Length: > 0 } value30 ? value30 : "…5"
                            : value27.Path;
                        ImmutableDictionary<string, string?> value32 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value23.Id)
                            .Add("…7", value29)
                            .Add("…8", value29)
                            .Add("…9", $"{value31}…10{value27.StartLinePosition.Line + 1}…11{value27.StartLinePosition.Character + 1}")
                            .Add("…12", value31)
                            .Add("…13", (value27.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value27.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value23.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value23.Id);
                        Name39.Name40(Diagnostic.Create(
                            value23,
                            value24.GetLocation(),
                            properties: value32,
                            messageArgs: value25));
                    }
                        private unsafe partial class Name10
                        {
                            private readonly bool value11;
                            internal Name10(global::Microsoft.CodeAnalysis.ISymbol? value61, Name41.Name42.Name21 value62, int value63, bool value11, global::Microsoft.CodeAnalysis.SyntaxNode value64) { }
                            internal Name41.Name42.Name21 Name13 { get; set; }
                            internal int Name14 { get; set; }
                            internal bool Name16 { get; set; }
                            internal Name41.Name42.Name44 Name15 { get; set; }
                        }
                        private unsafe partial class Name21
                        {
                            private readonly global::Microsoft.CodeAnalysis.ISymbol? value12;
                            private readonly bool value13;
                            private readonly bool value14;
                            private readonly bool value15;
                            private readonly bool value16;
                            internal Name21(global::Microsoft.CodeAnalysis.ISymbol? value12, global::Microsoft.CodeAnalysis.ITypeSymbol value65, bool value66, bool value13, bool value14, bool value15, bool value16, global::Microsoft.CodeAnalysis.SyntaxNode value67, global::Microsoft.CodeAnalysis.Text.TextSpan? value68 = default) { }
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name32 { get; }
                        }
                        private unsafe partial class Name26
                        {
                            internal static Name41.Name42.Name26 Name27(global::Microsoft.CodeAnalysis.ISymbol value69, global::Microsoft.CodeAnalysis.SyntaxNode value70, Name41.Name42.Name45 value71 = (Name41.Name42.Name45)0, bool value72 = false) => OpaqueStub.Value<Name41.Name42.Name26>();
                        }
                        private enum Name44
                        {
                            Name46 = 0,
                            Name47 = 1,
                            Name48 = 2,
                        }
                        private enum Name45
                        {
                            Name49 = 0,
                            Name50 = 1,
                            Name51 = 2,
                        }
                        private unsafe readonly partial struct Name8
                        {
                            internal Name8(global::Microsoft.CodeAnalysis.ISymbol? value73, global::Microsoft.CodeAnalysis.SyntaxNode value74) { }
                        }
                    }
                    private unsafe partial interface Name43
                    {
                        void Name40(global::Microsoft.CodeAnalysis.Diagnostic value75);
                    }
                }
            }

            """";

        private const string Source1097 =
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
            namespace CanonicalCase_1097
            {
                internal static unsafe partial class Name10
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name17 = Name21(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name11 = Name21(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name13 = Name21(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name15 = Name21(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name21(string value22, string value23, string value24, global::Microsoft.CodeAnalysis.DiagnosticSeverity value25 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value26 = default) { return default!; }
                }
                public unsafe partial class Name26 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value27) { }
                    private unsafe partial class Name27 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name20(SyntaxNode value1)
                    {
                        IEnumerable<SingleVariableDesignationSyntax> value3 = value1
                            .DescendantNodes(descendIntoChildren: static value2 =>
                                value2 is not AnonymousFunctionExpressionSyntax and not LocalFunctionStatementSyntax)
                            .OfType<SingleVariableDesignationSyntax>()
                            .Where(Name1);

                        SemanticModel? value4 = null;
                        foreach (SingleVariableDesignationSyntax value5 in value3)
                        {
                            value4 ??= Name2.Name3.GetSemanticModel(value1.SyntaxTree);
                            if (value4.GetDeclaredSymbol(value5, Name2.Name4) is not ILocalSymbol value6   // <- MUST-FIRE here
                                || Name5.Contains(value6)
                                || Name6.ContainsKey(value6)
                                || Name7.ContainsKey(value6)
                                || Name8.ContainsKey(value6))
                            {
                                continue;
                            }

                            DiagnosticDescriptor? value7 = Name9(value6.Type)
                                ? Name10.Name11
                                : Name12(value6.Type)
                                    ? Name10.Name13
                                    : Name14(value6.Type)
                                        ? Name10.Name15
                                        : Name16(value6.Type)
                                            ? Name10.Name17
                                            : null;
                            if (value7 is null)
                            {
                                continue;
                            }

                            Name5.Add(value6);
                            Name18(
                                value7,
                                value5,
                                Name19(value5, value6.Type),
                                value5.Identifier.ValueText);
                        }
                    }
            // END_CITED
                        private readonly Name26.Name28 Name2 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name26.Name27.Name29> Name8 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name26.Name27.Name30> Name6 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name26.Name27.Name31> Name7 = default!;
                        private readonly global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> Name5 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name24 = default!;
                        private bool Name23;
                        private static bool Name1(global::Microsoft.CodeAnalysis.CSharp.Syntax.SingleVariableDesignationSyntax value28) { return default!; }
                        private static string Name19(global::Microsoft.CodeAnalysis.SyntaxNode value29, global::Microsoft.CodeAnalysis.ITypeSymbol value30) { return default!; }
                        private bool Name16(global::Microsoft.CodeAnalysis.ITypeSymbol? value31) { return default!; }
                        private bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value32) { return default!; }
                        private bool Name12(global::Microsoft.CodeAnalysis.ITypeSymbol? value33) { return default!; }
                        private bool Name14(global::Microsoft.CodeAnalysis.ITypeSymbol? value34) { return default!; }
                                private void Name18(DiagnosticDescriptor value8, SyntaxNode value9, params object[] value10) =>
                        Name22(value8, value9, value11: null, value10);
                                private void Name22(
                        DiagnosticDescriptor value12,
                        SyntaxNode value13,
                        string? value11,
                        params object[] value14)
                    {
                        if (Name23)
                        {
                            return;
                        }

                        string value15 = value12.Id + "…1" + value13.SpanStart + "…2" + string.Join("…3", value14);
                        if (!Name24.Add(value15))
                        {
                            return;
                        }

                        FileLinePositionSpan value16 = value13.GetLocation().GetLineSpan();
                        string value18 = value11
                            ?? string.Join("…4", value14.Select(value17 => value17?.ToString() ?? string.Empty));
                        string value20 = string.IsNullOrEmpty(value16.Path)
                            ? value13.SyntaxTree.FilePath is { Length: > 0 } value19 ? value19 : "…5"
                            : value16.Path;
                        ImmutableDictionary<string, string?> value21 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value12.Id)
                            .Add("…7", value18)
                            .Add("…8", value18)
                            .Add("…9", $"{value20}…10{value16.StartLinePosition.Line + 1}…11{value16.StartLinePosition.Character + 1}")
                            .Add("…12", value20)
                            .Add("…13", (value16.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value16.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value12.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value12.Id);
                        Name2.Name25(Diagnostic.Create(
                            value12,
                            value13.GetLocation(),
                            properties: value21,
                            messageArgs: value14));
                    }
                        private unsafe partial class Name29
                        {
                        }
                        private unsafe partial class Name30
                        {
                        }
                        private unsafe partial class Name31
                        {
                        }
                    }
                    private unsafe partial interface Name28
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name3 { get; }
                        global::System.Threading.CancellationToken Name4 { get; }
                        void Name25(global::Microsoft.CodeAnalysis.Diagnostic value35);
                    }
                }
            }

            """";

        private const string Source1098 =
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
            namespace CanonicalCase_1098
            {
                internal static unsafe partial class Name10
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name17 = Name21(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name11 = Name21(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name13 = Name21(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name15 = Name21(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name21(string value22, string value23, string value24, global::Microsoft.CodeAnalysis.DiagnosticSeverity value25 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value26 = default) { return default!; }
                }
                public unsafe partial class Name26 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value27) { }
                    private unsafe partial class Name27 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name20(SyntaxNode value1)
                    {
                        IEnumerable<SingleVariableDesignationSyntax> value3 = value1
                            .DescendantNodes(descendIntoChildren: static value2 =>
                                value2 is not AnonymousFunctionExpressionSyntax and not LocalFunctionStatementSyntax)
                            .OfType<SingleVariableDesignationSyntax>()
                            .Where(Name1);

                        SemanticModel? value4 = null;
                        foreach (SingleVariableDesignationSyntax value5 in value3)
                        {
                            value4 ??= Name2.Name3.GetSemanticModel(value1.SyntaxTree);
                            if (value4.GetDeclaredSymbol(value5, Name2.Name4) is not ILocalSymbol value6
                                || Name5.Contains(value6)
                                || Name6.ContainsKey(value6)
                                || Name7.ContainsKey(value6)
                                || Name8.ContainsKey(value6))
                            {
                                continue;
                            }

                            DiagnosticDescriptor? value7 = Name9(value6.Type)
                                ? Name10.Name11
                                : Name12(value6.Type)
                                    ? Name10.Name13
                                    : Name14(value6.Type)
                                        ? Name10.Name15
                                        : Name16(value6.Type)
                                            ? Name10.Name17
                                            : null;
                            if (value7 is null)   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            Name5.Add(value6);
                            Name18(
                                value7,
                                value5,
                                Name19(value5, value6.Type),
                                value5.Identifier.ValueText);
                        }
                    }
            // END_CITED
                        private readonly Name26.Name28 Name2 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name26.Name27.Name29> Name8 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name26.Name27.Name30> Name6 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name26.Name27.Name31> Name7 = default!;
                        private readonly global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> Name5 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name24 = default!;
                        private bool Name23;
                        private static bool Name1(global::Microsoft.CodeAnalysis.CSharp.Syntax.SingleVariableDesignationSyntax value28) { return default!; }
                        private static string Name19(global::Microsoft.CodeAnalysis.SyntaxNode value29, global::Microsoft.CodeAnalysis.ITypeSymbol value30) { return default!; }
                        private bool Name16(global::Microsoft.CodeAnalysis.ITypeSymbol? value31) { return default!; }
                        private bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value32) { return default!; }
                        private bool Name12(global::Microsoft.CodeAnalysis.ITypeSymbol? value33) { return default!; }
                        private bool Name14(global::Microsoft.CodeAnalysis.ITypeSymbol? value34) { return default!; }
                                private void Name18(DiagnosticDescriptor value8, SyntaxNode value9, params object[] value10) =>
                        Name22(value8, value9, value11: null, value10);
                                private void Name22(
                        DiagnosticDescriptor value12,
                        SyntaxNode value13,
                        string? value11,
                        params object[] value14)
                    {
                        if (Name23)
                        {
                            return;
                        }

                        string value15 = value12.Id + "…1" + value13.SpanStart + "…2" + string.Join("…3", value14);
                        if (!Name24.Add(value15))
                        {
                            return;
                        }

                        FileLinePositionSpan value16 = value13.GetLocation().GetLineSpan();
                        string value18 = value11
                            ?? string.Join("…4", value14.Select(value17 => value17?.ToString() ?? string.Empty));
                        string value20 = string.IsNullOrEmpty(value16.Path)
                            ? value13.SyntaxTree.FilePath is { Length: > 0 } value19 ? value19 : "…5"
                            : value16.Path;
                        ImmutableDictionary<string, string?> value21 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value12.Id)
                            .Add("…7", value18)
                            .Add("…8", value18)
                            .Add("…9", $"{value20}…10{value16.StartLinePosition.Line + 1}…11{value16.StartLinePosition.Character + 1}")
                            .Add("…12", value20)
                            .Add("…13", (value16.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value16.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value12.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value12.Id);
                        Name2.Name25(Diagnostic.Create(
                            value12,
                            value13.GetLocation(),
                            properties: value21,
                            messageArgs: value14));
                    }
                        private unsafe partial class Name29
                        {
                        }
                        private unsafe partial class Name30
                        {
                        }
                        private unsafe partial class Name31
                        {
                        }
                    }
                    private unsafe partial interface Name28
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name3 { get; }
                        global::System.Threading.CancellationToken Name4 { get; }
                        void Name25(global::Microsoft.CodeAnalysis.Diagnostic value35);
                    }
                }
            }

            """";

        private const string Source1099 =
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
            namespace CanonicalCase_1099
            {
                public unsafe partial class Name47 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value19) { }
                    internal unsafe partial class Name1
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name4 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name5 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name14 { get; }
                        internal static bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value20, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value21) { return default!; }
                    }
                    private unsafe partial class Name48 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    public override void VisitInvocation(IInvocationOperation value1)
                    {
                        if (value1.TargetMethod.IsStatic
                            && ((value1.TargetMethod.Name is "…1" or "…2"
                                    && Name1.Name2(value1.TargetMethod.ContainingType, Name3.Name4))
                                || (value1.TargetMethod.Name is "…3" or "…4"
                                    && Name1.Name2(value1.TargetMethod.ContainingType, Name3.Name5))))
                        {
                            
                            Name6(value1);
                            base.VisitInvocation(value1);
                            return;
                        }

                        if (value1.IsImplicit && Name7(value1) && Name8(value1.Type))
                        {
                            base.VisitInvocation(value1);
                            return;
                        }
                        bool value2 = Name9.Remove(value1);
                        if (Name10(value1))
                        {
                            Name11(value1);
                        }
                        else if (!value2 && Name12(value1))
                        {
                            Name13(value1);
                            if (string.Equals(value1.TargetMethod.Name, "…5", StringComparison.Ordinal) && Name1.Name2(value1.TargetMethod.ContainingType, Name3.Name14))
                                Name15(value1);
                        }
                        else if (!value2
                            && Name8(value1.TargetMethod.ContainingType))
                        {
                            Name16(value1);
                        }

                        if (Name17(
                            value1.TargetMethod.ContainingType))
                        {
                            Name18(value1);
                        }

                        if (value1.IsImplicit)
                        {
                            
                            if (Name19(value1.Instance) is IFlowCaptureReferenceOperation { } value3
                                && Name20.ContainsKey(value3.Id)
                                && Name21(value3) is Name22 value4)
                            {
                                value4.Name23 = true;
                            }

                            base.VisitInvocation(value1);
                            return;
                        }

                        IOperation? value5 = Name19(value1.Instance);
                        Name22? value6 = Name21(value5);
                        Name24? value7 = Name25(value5);
                        Name24? value8 = null;

                        if (value6 is not null)
                        {
                            if (!Name26(value6, value1.Syntax, value1.TargetMethod.Name))
                            {
                                base.VisitInvocation(value1);
                                return;
                            }

                            if (string.Equals(value1.TargetMethod.Name, "…6", StringComparison.Ordinal))
                            {
                                value6.Name23 = true;
                            }

                            if (value1.TargetMethod.Name is "…7" or "…8" or "…9")
                            {
                                value8 = value6.Name27;
                            }
                        }

                        if (value7 is not null)
                        {
                            Name28(value7, value1.TargetMethod.Name, value1.Syntax);
                            if (Name29(value1))
                            {
                                value8 = value7;
                            }
                        }

                        foreach (IArgumentOperation value9 in value1.Arguments)
                        {
                            IOperation? value10 = Name19(value9.Value);
                            if (value10 is null   // <- MUST-NOT-FIRE here
                                || !Name30(value10.Type)
                                || Name25(value10) is not Name24 value11)
                            {
                                continue;
                            }

                            if (Name31(value1.TargetMethod, value9.Parameter) is string value12)
                            {
                                Name28(value11, value12, value1.Syntax);
                            }
                        }

                        if (Name32(value1))
                        {
                            Name33(value1);
                        }
                        else if (Name34(value1))
                        {
                            Name35(value1);
                        }
                        else if (Name36(value1))
                        {
                            Name37(value1);
                        }
                        else if (Name38(value1))
                        {
                            Name39(value1);
                        }

                        bool value13 = false;
                        if (value8 is not null)
                        {
                            value13 = Name40.Add(value8);
                            Name41.Add((value8.Name42, value6?.Name43 ?? value8.Name44));
                            Name45(value1, value8);
                        }

                        int value14 = Name41.Count;
                        HashSet<Name24>? value15 = null;
                        if (Name46(value1))
                        {
                            value15 = [];
                            foreach (IArgumentOperation value16 in value1.Arguments)
                            {
                                if (value16.Parameter?.RefKind == RefKind.Out)
                                {
                                    continue;
                                }
                                Name22? value17 = Name21(Name19(value16.Value));
                                if (value17 is not null)
                                {
                                    Name26(value17, value16.Syntax, value1.TargetMethod.Name);
                                    Name41.Add((value17.Name27.Name42, value17.Name43));
                                    if (Name40.Add(value17.Name27))
                                    {
                                        value15.Add(value17.Name27);
                                    }
                                    Name45(value1, value17.Name27);
                                }
                            }
                        }

                        try
                        {
                            base.VisitInvocation(value1);
                        }
                        finally
                        {
                            if (value15 is not null)
                            {
                                Name41.RemoveRange(value14, Name41.Count - value14);
                                foreach (Name24 value18 in value15)
                                {
                                    Name40.Remove(value18);
                                }
                            }
                            if (value8 is not null)
                            {
                                Name41.RemoveAt(Name41.Count - 1);
                                if (value13)
                                {
                                    Name40.Remove(value8);
                                }
                            }
                        }
                    }
            // END_CITED
                        private readonly Name47.Name1 Name3 = default!;
                        private global::System.Collections.Generic.HashSet<Name47.Name48.Name24> Name40 = default!;
                        private readonly global::System.Collections.Generic.List<(global::Microsoft.CodeAnalysis.ISymbol? Name49, string Name50)> Name41 = default!;
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name20 = default!;
                        private readonly global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.Operations.IInvocationOperation> Name9 = default!;
                        private void Name16(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value22) { }
                        private void Name11(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value23) { }
                        private void Name18(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value24) { }
                        private void Name13(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value25) { }
                        private bool Name12(global::Microsoft.CodeAnalysis.IOperation value26) { return default!; }
                        private bool Name10(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value27) { return default!; }
                        private void Name15(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value28) { }
                        private void Name6(global::Microsoft.CodeAnalysis.IOperation value29) { }
                        private bool Name32(global::Microsoft.CodeAnalysis.IOperation value30) { return default!; }
                        private void Name33(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value31) { }
                        private void Name35(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value32) { }
                        private void Name37(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value33) { }
                        private bool Name38(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value34) { return default!; }
                        private void Name39(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value35) { }
                        private void Name28(Name47.Name48.Name24 value36, string value37, global::Microsoft.CodeAnalysis.SyntaxNode value38) { }
                        private void Name45(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value39, Name47.Name48.Name24 value40) { }
                        private bool Name26(Name47.Name48.Name22 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42, string value43) { return default!; }
                        private Name47.Name48.Name24? Name25(global::Microsoft.CodeAnalysis.IOperation? value44) { return default!; }
                        private Name47.Name48.Name22? Name21(global::Microsoft.CodeAnalysis.IOperation? value45) { return default!; }
                        private string? Name31(global::Microsoft.CodeAnalysis.IMethodSymbol value46, global::Microsoft.CodeAnalysis.IParameterSymbol? value47) { return default!; }
                        private bool Name29(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value48) { return default!; }
                        private bool Name34(global::Microsoft.CodeAnalysis.IOperation value49) { return default!; }
                        private bool Name46(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value50) { return default!; }
                        private bool Name36(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value51) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name19(global::Microsoft.CodeAnalysis.IOperation? value52) { return default!; }
                        private static bool Name7(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value53) { return default!; }
                        private bool Name30(global::Microsoft.CodeAnalysis.ITypeSymbol? value54) { return default!; }
                        private bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value55) { return default!; }
                        private bool Name17(global::Microsoft.CodeAnalysis.ITypeSymbol? value56) { return default!; }
                        private unsafe partial class Name22
                        {
                            internal Name47.Name48.Name24 Name27 { get; set; }
                            internal bool Name23 { get; set; }
                            internal string Name43 { get; }
                        }
                        private unsafe partial class Name24
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name42 { get; }
                            internal string Name44 { get; }
                        }
                    }
                }
            }

            """";

        private const string Source1100 =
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
            namespace CanonicalCase_1100
            {
                public unsafe partial class Name14 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name15 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name13(
                        IConditionalOperation value1)
                    {
                        if (value1.Syntax is not IfStatementSyntax value2   // <- MUST-NOT-FIRE here
                            || value2.Else is not null)
                        {
                            return;
                        }

                        ExpressionStatementSyntax? value5 = value2.Statement switch
                        {
                            ExpressionStatementSyntax value3 => value3,
                            BlockSyntax
                            {
                                Statements.Count: 1
                            } value4 => value4.Statements[0] as ExpressionStatementSyntax,
                            _ => null
                        };
                        if (value5 is null)
                        {
                            return;
                        }

                        SemanticModel value6 = Name1.Name2.GetSemanticModel(
                            value5.SyntaxTree);
                        if (value6.GetOperation(
                                value5.Expression,
                                Name1.Name3)
                            is not IInvocationOperation
                            {
                                TargetMethod.Name: "…1"
                            } value7)
                        {
                            return;
                        }

                        Name4? value8 = Name5(
                            Name6(value7));
                        if (value8 is null
                            || !Name7(
                                value2.Condition,
                                value8.Name8))
                        {
                            return;
                        }

                        Name9(
                            value8.Name10,
                            Name11.Name12);
                    }
            // END_CITED
                        public override void VisitConditional(IConditionalOperation value20)
                        {
                            Visit(value20.Condition);
                            Visit(value20.WhenTrue);
                            Visit(value20.WhenFalse);
                            Name13(value20);
                        }
                        private readonly Name14.Name16 Name1 = default!;
                        private global::Microsoft.CodeAnalysis.IOperation? Name6(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value10) { return default!; }
                        private bool Name7(global::Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax value11, global::Microsoft.CodeAnalysis.ISymbol? value12) { return default!; }
                        private Name14.Name15.Name4? Name5(global::Microsoft.CodeAnalysis.IOperation? value13) { return default!; }
                        private void Name9(string value14, Name14.Name15.Name11 value15) { }
                        private enum Name11
                        {
                            Name17 = 0,
                            Name18 = 1,
                            Name19 = 2,
                            Name12 = 3,
                            Name20 = 4,
                        }
                        private unsafe partial class Name4
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name8 { get; set; }
                            internal string Name10 { get; }
                        }
                    }
                    private unsafe partial interface Name16
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name2 { get; }
                        global::System.Threading.CancellationToken Name3 { get; }
                    }
                }
            }

            """";

        private const string Source1101 =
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
            namespace CanonicalCase_1101
            {
                public unsafe partial class Name14 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name15 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name13(
                        IConditionalOperation value1)
                    {
                        if (value1.Syntax is not IfStatementSyntax value2
                            || value2.Else is not null)
                        {
                            return;
                        }

                        ExpressionStatementSyntax? value5 = value2.Statement switch
                        {
                            ExpressionStatementSyntax value3 => value3,
                            BlockSyntax
                            {
                                Statements.Count: 1
                            } value4 => value4.Statements[0] as ExpressionStatementSyntax,
                            _ => null
                        };
                        if (value5 is null)   // <- MUST-NOT-FIRE here
                        {
                            return;
                        }

                        SemanticModel value6 = Name1.Name2.GetSemanticModel(
                            value5.SyntaxTree);
                        if (value6.GetOperation(
                                value5.Expression,
                                Name1.Name3)
                            is not IInvocationOperation
                            {
                                TargetMethod.Name: "…1"
                            } value7)
                        {
                            return;
                        }

                        Name4? value8 = Name5(
                            Name6(value7));
                        if (value8 is null
                            || !Name7(
                                value2.Condition,
                                value8.Name8))
                        {
                            return;
                        }

                        Name9(
                            value8.Name10,
                            Name11.Name12);
                    }
            // END_CITED
                        public override void VisitConditional(IConditionalOperation value20)
                        {
                            Visit(value20.Condition);
                            Visit(value20.WhenTrue);
                            Visit(value20.WhenFalse);
                            Name13(value20);
                        }
                        private readonly Name14.Name16 Name1 = default!;
                        private global::Microsoft.CodeAnalysis.IOperation? Name6(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value10) { return default!; }
                        private bool Name7(global::Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax value11, global::Microsoft.CodeAnalysis.ISymbol? value12) { return default!; }
                        private Name14.Name15.Name4? Name5(global::Microsoft.CodeAnalysis.IOperation? value13) { return default!; }
                        private void Name9(string value14, Name14.Name15.Name11 value15) { }
                        private enum Name11
                        {
                            Name17 = 0,
                            Name18 = 1,
                            Name19 = 2,
                            Name12 = 3,
                            Name20 = 4,
                        }
                        private unsafe partial class Name4
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name8 { get; set; }
                            internal string Name10 { get; }
                        }
                    }
                    private unsafe partial interface Name16
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name2 { get; }
                        global::System.Threading.CancellationToken Name3 { get; }
                    }
                }
            }

            """";

        private const string Source1102 =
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
            namespace CanonicalCase_1102
            {
                public unsafe partial class Name14 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name15 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name13(
                        IConditionalOperation value1)
                    {
                        if (value1.Syntax is not IfStatementSyntax value2
                            || value2.Else is not null)
                        {
                            return;
                        }

                        ExpressionStatementSyntax? value5 = value2.Statement switch
                        {
                            ExpressionStatementSyntax value3 => value3,
                            BlockSyntax
                            {
                                Statements.Count: 1
                            } value4 => value4.Statements[0] as ExpressionStatementSyntax,
                            _ => null
                        };
                        if (value5 is null)
                        {
                            return;
                        }

                        SemanticModel value6 = Name1.Name2.GetSemanticModel(
                            value5.SyntaxTree);
                        if (value6.GetOperation(   // <- MUST-NOT-FIRE here
                                value5.Expression,
                                Name1.Name3)
                            is not IInvocationOperation
                            {
                                TargetMethod.Name: "…1"
                            } value7)
                        {
                            return;
                        }

                        Name4? value8 = Name5(
                            Name6(value7));
                        if (value8 is null
                            || !Name7(
                                value2.Condition,
                                value8.Name8))
                        {
                            return;
                        }

                        Name9(
                            value8.Name10,
                            Name11.Name12);
                    }
            // END_CITED
                        public override void VisitConditional(IConditionalOperation value20)
                        {
                            Visit(value20.Condition);
                            Visit(value20.WhenTrue);
                            Visit(value20.WhenFalse);
                            Name13(value20);
                        }
                        private readonly Name14.Name16 Name1 = default!;
                        private global::Microsoft.CodeAnalysis.IOperation? Name6(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value10) { return default!; }
                        private bool Name7(global::Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax value11, global::Microsoft.CodeAnalysis.ISymbol? value12) { return default!; }
                        private Name14.Name15.Name4? Name5(global::Microsoft.CodeAnalysis.IOperation? value13) { return default!; }
                        private void Name9(string value14, Name14.Name15.Name11 value15) { }
                        private enum Name11
                        {
                            Name17 = 0,
                            Name18 = 1,
                            Name19 = 2,
                            Name12 = 3,
                            Name20 = 4,
                        }
                        private unsafe partial class Name4
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name8 { get; set; }
                            internal string Name10 { get; }
                        }
                    }
                    private unsafe partial interface Name16
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name2 { get; }
                        global::System.Threading.CancellationToken Name3 { get; }
                    }
                }
            }

            """";

        private const string Source1103 =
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
            namespace CanonicalCase_1103
            {
                public unsafe partial class Name14 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name15 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name13(
                        IConditionalOperation value1)
                    {
                        if (value1.Syntax is not IfStatementSyntax value2
                            || value2.Else is not null)
                        {
                            return;
                        }

                        ExpressionStatementSyntax? value5 = value2.Statement switch
                        {
                            ExpressionStatementSyntax value3 => value3,
                            BlockSyntax
                            {
                                Statements.Count: 1
                            } value4 => value4.Statements[0] as ExpressionStatementSyntax,
                            _ => null
                        };
                        if (value5 is null)
                        {
                            return;
                        }

                        SemanticModel value6 = Name1.Name2.GetSemanticModel(
                            value5.SyntaxTree);
                        if (value6.GetOperation(
                                value5.Expression,
                                Name1.Name3)
                            is not IInvocationOperation
                            {
                                TargetMethod.Name: "…1"
                            } value7)
                        {
                            return;
                        }

                        Name4? value8 = Name5(
                            Name6(value7));
                        if (value8 is null   // <- MUST-NOT-FIRE here
                            || !Name7(
                                value2.Condition,
                                value8.Name8))
                        {
                            return;
                        }

                        Name9(
                            value8.Name10,
                            Name11.Name12);
                    }
            // END_CITED
                        public override void VisitConditional(IConditionalOperation value20)
                        {
                            Visit(value20.Condition);
                            Visit(value20.WhenTrue);
                            Visit(value20.WhenFalse);
                            Name13(value20);
                        }
                        private readonly Name14.Name16 Name1 = default!;
                        private global::Microsoft.CodeAnalysis.IOperation? Name6(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value10) { return default!; }
                        private bool Name7(global::Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax value11, global::Microsoft.CodeAnalysis.ISymbol? value12) { return default!; }
                        private Name14.Name15.Name4? Name5(global::Microsoft.CodeAnalysis.IOperation? value13) { return default!; }
                        private void Name9(string value14, Name14.Name15.Name11 value15) { }
                        private enum Name11
                        {
                            Name17 = 0,
                            Name18 = 1,
                            Name19 = 2,
                            Name12 = 3,
                            Name20 = 4,
                        }
                        private unsafe partial class Name4
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name8 { get; set; }
                            internal string Name10 { get; }
                        }
                    }
                    private unsafe partial interface Name16
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name2 { get; }
                        global::System.Threading.CancellationToken Name3 { get; }
                    }
                }
            }

            """";

        private const string Source1104 =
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
            namespace CanonicalCase_1104
            {
                internal static unsafe partial class Name29
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name46 = Name49(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name30 = Name49(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name31 = Name49(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name49(string value29, string value30, string value31, global::Microsoft.CodeAnalysis.DiagnosticSeverity value32 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value33 = default) { return default!; }
                }
                public unsafe partial class Name53 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value34) { }
                    internal unsafe partial class Name35
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name38 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name45 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name42 { get; }
                        internal static bool Name36(global::Microsoft.CodeAnalysis.ITypeSymbol? value35, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value36) { return default!; }
                    }
                    private unsafe partial class Name54 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    public override void VisitArgument(IArgumentOperation value1)
                    {
                        if (value1.Parameter?.RefKind == RefKind.Out   // <- MUST-NOT-FIRE here
                            && value1.Parent is IInvocationOperation value2 && Name1(value2))
                        {
                            base.VisitArgument(value1);
                            return;
                        }
                        IOperation? value3 = Name2(value1.Value);
                        if (value3 is not null && Name3(value3.Type))
                        {
                            if ((value1.Parent is not IInvocationOperation value4
                                    || !Name4(value4)
                                    || value1.Parameter?.RefKind != RefKind.Ref)
                                && !Name4(value3)
                                && Name5(value3) is Name6 value5)
                            {
                                Name7(
                                    value5,
                                    value1.Syntax,
                                    Name8(value1, Name9));
                            }
                        }

                        if (value3 is not null
                            && Name10(value3.Type)
                            && !Name11(value3)
                            && !Name12(value1))
                        {
                            string value6 = Name8(value1, Name9);
                            if (Name13(value3) is Name6 value7)
                            {
                                Name7(value7, value1.Syntax, value6);
                            }
                            else
                            {
                                Name14(value1.Syntax, value6);
                            }
                        }

                        if (value3 is not null && value3 is not IObjectCreationOperation && !Name15(value3))
                        {
                            if (value1.Parent is IInvocationOperation value8
                                && (Name16(value8)
                                    || Name17(value8) && value1.Parameter?.RefKind == RefKind.Ref
                                    || Name18(value8) && value1.Parameter?.Ordinal == 2))
                            {
                                base.VisitArgument(value1);
                                return;
                            }

                            if (Name19(value3.Type) && Name20(value3) is Name21 value9)
                            {
                                string value11 = value1.Parent is IInvocationOperation value10
                                    ? value10.TargetMethod.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)
                                    : "…1";
                                Name22(
                                    value9,
                                    Name23.Name24,
                                    value9.Name25 + "…2" + value11);
                                Name26(
                                    value9.Name27.Name28
                                        ? Name29.Name30
                                        : Name29.Name31,
                                    value1.Syntax,
                                    value9.Name25,
                                    value11);
                            }
                            else if (Name32(value3.Type) && Name33(value3) is Name34 value12)
                            {
                                if (value1.Parent is IObjectCreationOperation value13
                                    && Name35.Name36(value13.Type, Name37.Name38))
                                {
                                    Name39(value12, value1.Syntax, "…3");
                                    base.VisitArgument(value1);
                                    return;
                                }

                                if (value1.Parent is IInvocationOperation value14
                                    && (Name40(value14)
                                        || value1.Parameter?.Ordinal == 0 && Name41(value14.TargetMethod, Name37.Name42)
                                        || Name43(value14.TargetMethod, value1.Parameter) is not null
                                        || Name44(
                                            value14.TargetMethod,
                                            value1.Parameter)))
                                {
                                    if (Name35.Name36(value14.TargetMethod.ContainingType, Name37.Name45)
                                        && value1.Parameter?.Ordinal == 0)
                                    {
                                        Name39(value12, value1.Syntax, value14.TargetMethod.Name);
                                    }

                                    base.VisitArgument(value1);
                                    return;
                                }

                                Name26(
                                    Name29.Name46,
                                    value1.Syntax,
                                    value12.Name47,
                                    "…4");
                            }
                        }

                        base.VisitArgument(value1);
                    }
            // END_CITED
                        private readonly Name53.Name55 Name51 = default!;
                        private readonly Name53.Name35 Name37 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name50 = default!;
                        private bool Name9;
                        private static string Name8(global::Microsoft.CodeAnalysis.Operations.IArgumentOperation value37, bool value38) { return default!; }
                        private Name53.Name54.Name6? Name5(global::Microsoft.CodeAnalysis.IOperation? value39) { return default!; }
                        private Name53.Name54.Name6? Name13(global::Microsoft.CodeAnalysis.IOperation? value40) { return default!; }
                        private void Name7(Name53.Name54.Name6 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42, string value43) { }
                        private void Name14(global::Microsoft.CodeAnalysis.SyntaxNode value44, string value45) { }
                        private bool Name4(global::Microsoft.CodeAnalysis.IOperation value46) { return default!; }
                        private bool Name1(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value47) { return default!; }
                        private static bool Name41(global::Microsoft.CodeAnalysis.IMethodSymbol value48, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value49) { return default!; }
                        private bool Name11(global::Microsoft.CodeAnalysis.IOperation? value50) { return default!; }
                        private bool Name12(global::Microsoft.CodeAnalysis.Operations.IArgumentOperation value51) { return default!; }
                        private bool Name17(global::Microsoft.CodeAnalysis.IOperation value52) => OpaqueStub.Value<bool>();
                        private bool Name18(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value53) => OpaqueStub.Value<bool>();
                        private bool Name39(Name53.Name54.Name34 value54, global::Microsoft.CodeAnalysis.SyntaxNode value55, string value56) => OpaqueStub.Value<bool>();
                        private static void Name22(Name53.Name54.Name21 value57, Name53.Name54.Name23 value58, string value59) { }
                        private Name53.Name54.Name34? Name33(global::Microsoft.CodeAnalysis.IOperation? value60) => OpaqueStub.Value<Name53.Name54.Name34?>();
                        private Name53.Name54.Name21? Name20(global::Microsoft.CodeAnalysis.IOperation? value61) => OpaqueStub.Value<Name53.Name54.Name21?>();
                        private string? Name43(global::Microsoft.CodeAnalysis.IMethodSymbol value62, global::Microsoft.CodeAnalysis.IParameterSymbol? value63) => OpaqueStub.Value<string?>();
                        private bool Name44(global::Microsoft.CodeAnalysis.IMethodSymbol value64, global::Microsoft.CodeAnalysis.IParameterSymbol? value65) => OpaqueStub.Value<bool>();
                        private static bool Name40(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value66) => OpaqueStub.Value<bool>();
                        private bool Name15(global::Microsoft.CodeAnalysis.IOperation value67) => OpaqueStub.Value<bool>();
                        private bool Name16(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value68) => OpaqueStub.Value<bool>();
                        private static global::Microsoft.CodeAnalysis.IOperation? Name2(global::Microsoft.CodeAnalysis.IOperation? value69) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private bool Name32(global::Microsoft.CodeAnalysis.ITypeSymbol? value70) => OpaqueStub.Value<bool>();
                        private bool Name19(global::Microsoft.CodeAnalysis.ITypeSymbol? value71) => OpaqueStub.Value<bool>();
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value72) => OpaqueStub.Value<bool>();
                        private bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value73) => OpaqueStub.Value<bool>();
                        private static class OpaqueStub { internal static extern T Value<T>(); }
                                private void Name26(DiagnosticDescriptor value15, SyntaxNode value16, params object[] value17) =>
                        Name48(value15, value16, value18: null, value17);
                                private void Name48(
                        DiagnosticDescriptor value19,
                        SyntaxNode value20,
                        string? value18,
                        params object[] value21)
                    {
                        if (Name9)
                        {
                            return;
                        }

                        string value22 = value19.Id + "…1" + value20.SpanStart + "…2" + string.Join("…3", value21);
                        if (!Name50.Add(value22))
                        {
                            return;
                        }

                        FileLinePositionSpan value23 = value20.GetLocation().GetLineSpan();
                        string value25 = value18
                            ?? string.Join("…4", value21.Select(value24 => value24?.ToString() ?? string.Empty));
                        string value27 = string.IsNullOrEmpty(value23.Path)
                            ? value20.SyntaxTree.FilePath is { Length: > 0 } value26 ? value26 : "…5"
                            : value23.Path;
                        ImmutableDictionary<string, string?> value28 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value19.Id)
                            .Add("…7", value25)
                            .Add("…8", value25)
                            .Add("…9", $"{value27}…10{value23.StartLinePosition.Line + 1}…11{value23.StartLinePosition.Character + 1}")
                            .Add("…12", value27)
                            .Add("…13", (value23.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value23.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value19.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value19.Id);
                        Name51.Name52(Diagnostic.Create(
                            value19,
                            value20.GetLocation(),
                            properties: value28,
                            messageArgs: value21));
                    }
                        private unsafe partial class Name21
                        {
                            internal Name53.Name54.Name34 Name27 { get; set; }
                            internal string Name25 { get; }
                        }
                        private enum Name23
                        {
                            Name56 = 0,
                            Name57 = 1,
                            Name58 = 2,
                            Name24 = 3,
                        }
                        private unsafe partial class Name34
                        {
                            internal bool Name28 { get; }
                            internal string Name47 { get; }
                        }
                        private unsafe partial class Name6
                        {
                        }
                    }
                    private unsafe partial interface Name55
                    {
                        void Name52(global::Microsoft.CodeAnalysis.Diagnostic value74);
                    }
                }
            }

            """";

        private const string Source1105 =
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
            namespace CanonicalCase_1105
            {
                internal static unsafe partial class Name29
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name46 = Name49(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name30 = Name49(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name31 = Name49(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name49(string value29, string value30, string value31, global::Microsoft.CodeAnalysis.DiagnosticSeverity value32 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value33 = default) { return default!; }
                }
                public unsafe partial class Name53 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value34) { }
                    internal unsafe partial class Name35
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name38 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name45 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name42 { get; }
                        internal static bool Name36(global::Microsoft.CodeAnalysis.ITypeSymbol? value35, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value36) { return default!; }
                    }
                    private unsafe partial class Name54 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    public override void VisitArgument(IArgumentOperation value1)
                    {
                        if (value1.Parameter?.RefKind == RefKind.Out
                            && value1.Parent is IInvocationOperation value2 && Name1(value2))
                        {
                            base.VisitArgument(value1);
                            return;
                        }
                        IOperation? value3 = Name2(value1.Value);
                        if (value3 is not null && Name3(value3.Type))
                        {
                            if ((value1.Parent is not IInvocationOperation value4
                                    || !Name4(value4)
                                    || value1.Parameter?.RefKind != RefKind.Ref)
                                && !Name4(value3)
                                && Name5(value3) is Name6 value5)
                            {
                                Name7(
                                    value5,
                                    value1.Syntax,
                                    Name8(value1, Name9));
                            }
                        }

                        if (value3 is not null
                            && Name10(value3.Type)
                            && !Name11(value3)
                            && !Name12(value1))
                        {
                            string value6 = Name8(value1, Name9);
                            if (Name13(value3) is Name6 value7)
                            {
                                Name7(value7, value1.Syntax, value6);
                            }
                            else
                            {
                                Name14(value1.Syntax, value6);
                            }
                        }

                        if (value3 is not null && value3 is not IObjectCreationOperation && !Name15(value3))
                        {
                            if (value1.Parent is IInvocationOperation value8   // <- MUST-FIRE here
                                && (Name16(value8)
                                    || Name17(value8) && value1.Parameter?.RefKind == RefKind.Ref
                                    || Name18(value8) && value1.Parameter?.Ordinal == 2))
                            {
                                base.VisitArgument(value1);
                                return;
                            }

                            if (Name19(value3.Type) && Name20(value3) is Name21 value9)
                            {
                                string value11 = value1.Parent is IInvocationOperation value10
                                    ? value10.TargetMethod.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)
                                    : "…1";
                                Name22(
                                    value9,
                                    Name23.Name24,
                                    value9.Name25 + "…2" + value11);
                                Name26(
                                    value9.Name27.Name28
                                        ? Name29.Name30
                                        : Name29.Name31,
                                    value1.Syntax,
                                    value9.Name25,
                                    value11);
                            }
                            else if (Name32(value3.Type) && Name33(value3) is Name34 value12)
                            {
                                if (value1.Parent is IObjectCreationOperation value13
                                    && Name35.Name36(value13.Type, Name37.Name38))
                                {
                                    Name39(value12, value1.Syntax, "…3");
                                    base.VisitArgument(value1);
                                    return;
                                }

                                if (value1.Parent is IInvocationOperation value14
                                    && (Name40(value14)
                                        || value1.Parameter?.Ordinal == 0 && Name41(value14.TargetMethod, Name37.Name42)
                                        || Name43(value14.TargetMethod, value1.Parameter) is not null
                                        || Name44(
                                            value14.TargetMethod,
                                            value1.Parameter)))
                                {
                                    if (Name35.Name36(value14.TargetMethod.ContainingType, Name37.Name45)
                                        && value1.Parameter?.Ordinal == 0)
                                    {
                                        Name39(value12, value1.Syntax, value14.TargetMethod.Name);
                                    }

                                    base.VisitArgument(value1);
                                    return;
                                }

                                Name26(
                                    Name29.Name46,
                                    value1.Syntax,
                                    value12.Name47,
                                    "…4");
                            }
                        }

                        base.VisitArgument(value1);
                    }
            // END_CITED
                        private readonly Name53.Name55 Name51 = default!;
                        private readonly Name53.Name35 Name37 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name50 = default!;
                        private bool Name9;
                        private static string Name8(global::Microsoft.CodeAnalysis.Operations.IArgumentOperation value37, bool value38) { return default!; }
                        private Name53.Name54.Name6? Name5(global::Microsoft.CodeAnalysis.IOperation? value39) { return default!; }
                        private Name53.Name54.Name6? Name13(global::Microsoft.CodeAnalysis.IOperation? value40) { return default!; }
                        private void Name7(Name53.Name54.Name6 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42, string value43) { }
                        private void Name14(global::Microsoft.CodeAnalysis.SyntaxNode value44, string value45) { }
                        private bool Name4(global::Microsoft.CodeAnalysis.IOperation value46) { return default!; }
                        private bool Name1(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value47) { return default!; }
                        private static bool Name41(global::Microsoft.CodeAnalysis.IMethodSymbol value48, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value49) { return default!; }
                        private bool Name11(global::Microsoft.CodeAnalysis.IOperation? value50) { return default!; }
                        private bool Name12(global::Microsoft.CodeAnalysis.Operations.IArgumentOperation value51) { return default!; }
                        private bool Name17(global::Microsoft.CodeAnalysis.IOperation value52) => OpaqueStub.Value<bool>();
                        private bool Name18(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value53) => OpaqueStub.Value<bool>();
                        private bool Name39(Name53.Name54.Name34 value54, global::Microsoft.CodeAnalysis.SyntaxNode value55, string value56) => OpaqueStub.Value<bool>();
                        private static void Name22(Name53.Name54.Name21 value57, Name53.Name54.Name23 value58, string value59) { }
                        private Name53.Name54.Name34? Name33(global::Microsoft.CodeAnalysis.IOperation? value60) => OpaqueStub.Value<Name53.Name54.Name34?>();
                        private Name53.Name54.Name21? Name20(global::Microsoft.CodeAnalysis.IOperation? value61) => OpaqueStub.Value<Name53.Name54.Name21?>();
                        private string? Name43(global::Microsoft.CodeAnalysis.IMethodSymbol value62, global::Microsoft.CodeAnalysis.IParameterSymbol? value63) => OpaqueStub.Value<string?>();
                        private bool Name44(global::Microsoft.CodeAnalysis.IMethodSymbol value64, global::Microsoft.CodeAnalysis.IParameterSymbol? value65) => OpaqueStub.Value<bool>();
                        private static bool Name40(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value66) => OpaqueStub.Value<bool>();
                        private bool Name15(global::Microsoft.CodeAnalysis.IOperation value67) => OpaqueStub.Value<bool>();
                        private bool Name16(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value68) => OpaqueStub.Value<bool>();
                        private static global::Microsoft.CodeAnalysis.IOperation? Name2(global::Microsoft.CodeAnalysis.IOperation? value69) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private bool Name32(global::Microsoft.CodeAnalysis.ITypeSymbol? value70) => OpaqueStub.Value<bool>();
                        private bool Name19(global::Microsoft.CodeAnalysis.ITypeSymbol? value71) => OpaqueStub.Value<bool>();
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value72) => OpaqueStub.Value<bool>();
                        private bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value73) => OpaqueStub.Value<bool>();
                        private static class OpaqueStub { internal static extern T Value<T>(); }
                                private void Name26(DiagnosticDescriptor value15, SyntaxNode value16, params object[] value17) =>
                        Name48(value15, value16, value18: null, value17);
                                private void Name48(
                        DiagnosticDescriptor value19,
                        SyntaxNode value20,
                        string? value18,
                        params object[] value21)
                    {
                        if (Name9)
                        {
                            return;
                        }

                        string value22 = value19.Id + "…1" + value20.SpanStart + "…2" + string.Join("…3", value21);
                        if (!Name50.Add(value22))
                        {
                            return;
                        }

                        FileLinePositionSpan value23 = value20.GetLocation().GetLineSpan();
                        string value25 = value18
                            ?? string.Join("…4", value21.Select(value24 => value24?.ToString() ?? string.Empty));
                        string value27 = string.IsNullOrEmpty(value23.Path)
                            ? value20.SyntaxTree.FilePath is { Length: > 0 } value26 ? value26 : "…5"
                            : value23.Path;
                        ImmutableDictionary<string, string?> value28 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value19.Id)
                            .Add("…7", value25)
                            .Add("…8", value25)
                            .Add("…9", $"{value27}…10{value23.StartLinePosition.Line + 1}…11{value23.StartLinePosition.Character + 1}")
                            .Add("…12", value27)
                            .Add("…13", (value23.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value23.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value19.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value19.Id);
                        Name51.Name52(Diagnostic.Create(
                            value19,
                            value20.GetLocation(),
                            properties: value28,
                            messageArgs: value21));
                    }
                        private unsafe partial class Name21
                        {
                            internal Name53.Name54.Name34 Name27 { get; set; }
                            internal string Name25 { get; }
                        }
                        private enum Name23
                        {
                            Name56 = 0,
                            Name57 = 1,
                            Name58 = 2,
                            Name24 = 3,
                        }
                        private unsafe partial class Name34
                        {
                            internal bool Name28 { get; }
                            internal string Name47 { get; }
                        }
                        private unsafe partial class Name6
                        {
                        }
                    }
                    private unsafe partial interface Name55
                    {
                        void Name52(global::Microsoft.CodeAnalysis.Diagnostic value74);
                    }
                }
            }

            """";

        private const string Source1106 =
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
            namespace CanonicalCase_1106
            {
                internal static unsafe partial class Name29
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name46 = Name49(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name30 = Name49(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name31 = Name49(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name49(string value29, string value30, string value31, global::Microsoft.CodeAnalysis.DiagnosticSeverity value32 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value33 = default) { return default!; }
                }
                public unsafe partial class Name53 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value34) { }
                    internal unsafe partial class Name35
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name38 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name45 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name42 { get; }
                        internal static bool Name36(global::Microsoft.CodeAnalysis.ITypeSymbol? value35, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value36) { return default!; }
                    }
                    private unsafe partial class Name54 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    public override void VisitArgument(IArgumentOperation value1)
                    {
                        if (value1.Parameter?.RefKind == RefKind.Out
                            && value1.Parent is IInvocationOperation value2 && Name1(value2))
                        {
                            base.VisitArgument(value1);
                            return;
                        }
                        IOperation? value3 = Name2(value1.Value);
                        if (value3 is not null && Name3(value3.Type))
                        {
                            if ((value1.Parent is not IInvocationOperation value4
                                    || !Name4(value4)
                                    || value1.Parameter?.RefKind != RefKind.Ref)
                                && !Name4(value3)
                                && Name5(value3) is Name6 value5)
                            {
                                Name7(
                                    value5,
                                    value1.Syntax,
                                    Name8(value1, Name9));
                            }
                        }

                        if (value3 is not null
                            && Name10(value3.Type)
                            && !Name11(value3)
                            && !Name12(value1))
                        {
                            string value6 = Name8(value1, Name9);
                            if (Name13(value3) is Name6 value7)
                            {
                                Name7(value7, value1.Syntax, value6);
                            }
                            else
                            {
                                Name14(value1.Syntax, value6);
                            }
                        }

                        if (value3 is not null && value3 is not IObjectCreationOperation && !Name15(value3))
                        {
                            if (value1.Parent is IInvocationOperation value8
                                && (Name16(value8)
                                    || Name17(value8) && value1.Parameter?.RefKind == RefKind.Ref
                                    || Name18(value8) && value1.Parameter?.Ordinal == 2))
                            {
                                base.VisitArgument(value1);
                                return;
                            }

                            if (Name19(value3.Type) && Name20(value3) is Name21 value9)
                            {
                                string value11 = value1.Parent is IInvocationOperation value10
                                    ? value10.TargetMethod.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)
                                    : "…1";
                                Name22(
                                    value9,
                                    Name23.Name24,
                                    value9.Name25 + "…2" + value11);
                                Name26(
                                    value9.Name27.Name28
                                        ? Name29.Name30
                                        : Name29.Name31,
                                    value1.Syntax,
                                    value9.Name25,
                                    value11);
                            }
                            else if (Name32(value3.Type) && Name33(value3) is Name34 value12)
                            {
                                if (value1.Parent is IObjectCreationOperation value13   // <- MUST-NOT-FIRE here
                                    && Name35.Name36(value13.Type, Name37.Name38))
                                {
                                    Name39(value12, value1.Syntax, "…3");
                                    base.VisitArgument(value1);
                                    return;
                                }

                                if (value1.Parent is IInvocationOperation value14
                                    && (Name40(value14)
                                        || value1.Parameter?.Ordinal == 0 && Name41(value14.TargetMethod, Name37.Name42)
                                        || Name43(value14.TargetMethod, value1.Parameter) is not null
                                        || Name44(
                                            value14.TargetMethod,
                                            value1.Parameter)))
                                {
                                    if (Name35.Name36(value14.TargetMethod.ContainingType, Name37.Name45)
                                        && value1.Parameter?.Ordinal == 0)
                                    {
                                        Name39(value12, value1.Syntax, value14.TargetMethod.Name);
                                    }

                                    base.VisitArgument(value1);
                                    return;
                                }

                                Name26(
                                    Name29.Name46,
                                    value1.Syntax,
                                    value12.Name47,
                                    "…4");
                            }
                        }

                        base.VisitArgument(value1);
                    }
            // END_CITED
                        private readonly Name53.Name55 Name51 = default!;
                        private readonly Name53.Name35 Name37 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name50 = default!;
                        private bool Name9;
                        private static string Name8(global::Microsoft.CodeAnalysis.Operations.IArgumentOperation value37, bool value38) { return default!; }
                        private Name53.Name54.Name6? Name5(global::Microsoft.CodeAnalysis.IOperation? value39) { return default!; }
                        private Name53.Name54.Name6? Name13(global::Microsoft.CodeAnalysis.IOperation? value40) { return default!; }
                        private void Name7(Name53.Name54.Name6 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42, string value43) { }
                        private void Name14(global::Microsoft.CodeAnalysis.SyntaxNode value44, string value45) { }
                        private bool Name4(global::Microsoft.CodeAnalysis.IOperation value46) { return default!; }
                        private bool Name1(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value47) { return default!; }
                        private static bool Name41(global::Microsoft.CodeAnalysis.IMethodSymbol value48, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value49) { return default!; }
                        private bool Name11(global::Microsoft.CodeAnalysis.IOperation? value50) { return default!; }
                        private bool Name12(global::Microsoft.CodeAnalysis.Operations.IArgumentOperation value51) { return default!; }
                        private bool Name17(global::Microsoft.CodeAnalysis.IOperation value52) => OpaqueStub.Value<bool>();
                        private bool Name18(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value53) => OpaqueStub.Value<bool>();
                        private bool Name39(Name53.Name54.Name34 value54, global::Microsoft.CodeAnalysis.SyntaxNode value55, string value56) => OpaqueStub.Value<bool>();
                        private static void Name22(Name53.Name54.Name21 value57, Name53.Name54.Name23 value58, string value59) { }
                        private Name53.Name54.Name34? Name33(global::Microsoft.CodeAnalysis.IOperation? value60) => OpaqueStub.Value<Name53.Name54.Name34?>();
                        private Name53.Name54.Name21? Name20(global::Microsoft.CodeAnalysis.IOperation? value61) => OpaqueStub.Value<Name53.Name54.Name21?>();
                        private string? Name43(global::Microsoft.CodeAnalysis.IMethodSymbol value62, global::Microsoft.CodeAnalysis.IParameterSymbol? value63) => OpaqueStub.Value<string?>();
                        private bool Name44(global::Microsoft.CodeAnalysis.IMethodSymbol value64, global::Microsoft.CodeAnalysis.IParameterSymbol? value65) => OpaqueStub.Value<bool>();
                        private static bool Name40(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value66) => OpaqueStub.Value<bool>();
                        private bool Name15(global::Microsoft.CodeAnalysis.IOperation value67) => OpaqueStub.Value<bool>();
                        private bool Name16(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value68) => OpaqueStub.Value<bool>();
                        private static global::Microsoft.CodeAnalysis.IOperation? Name2(global::Microsoft.CodeAnalysis.IOperation? value69) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private bool Name32(global::Microsoft.CodeAnalysis.ITypeSymbol? value70) => OpaqueStub.Value<bool>();
                        private bool Name19(global::Microsoft.CodeAnalysis.ITypeSymbol? value71) => OpaqueStub.Value<bool>();
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value72) => OpaqueStub.Value<bool>();
                        private bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value73) => OpaqueStub.Value<bool>();
                        private static class OpaqueStub { internal static extern T Value<T>(); }
                                private void Name26(DiagnosticDescriptor value15, SyntaxNode value16, params object[] value17) =>
                        Name48(value15, value16, value18: null, value17);
                                private void Name48(
                        DiagnosticDescriptor value19,
                        SyntaxNode value20,
                        string? value18,
                        params object[] value21)
                    {
                        if (Name9)
                        {
                            return;
                        }

                        string value22 = value19.Id + "…1" + value20.SpanStart + "…2" + string.Join("…3", value21);
                        if (!Name50.Add(value22))
                        {
                            return;
                        }

                        FileLinePositionSpan value23 = value20.GetLocation().GetLineSpan();
                        string value25 = value18
                            ?? string.Join("…4", value21.Select(value24 => value24?.ToString() ?? string.Empty));
                        string value27 = string.IsNullOrEmpty(value23.Path)
                            ? value20.SyntaxTree.FilePath is { Length: > 0 } value26 ? value26 : "…5"
                            : value23.Path;
                        ImmutableDictionary<string, string?> value28 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value19.Id)
                            .Add("…7", value25)
                            .Add("…8", value25)
                            .Add("…9", $"{value27}…10{value23.StartLinePosition.Line + 1}…11{value23.StartLinePosition.Character + 1}")
                            .Add("…12", value27)
                            .Add("…13", (value23.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value23.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value19.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value19.Id);
                        Name51.Name52(Diagnostic.Create(
                            value19,
                            value20.GetLocation(),
                            properties: value28,
                            messageArgs: value21));
                    }
                        private unsafe partial class Name21
                        {
                            internal Name53.Name54.Name34 Name27 { get; set; }
                            internal string Name25 { get; }
                        }
                        private enum Name23
                        {
                            Name56 = 0,
                            Name57 = 1,
                            Name58 = 2,
                            Name24 = 3,
                        }
                        private unsafe partial class Name34
                        {
                            internal bool Name28 { get; }
                            internal string Name47 { get; }
                        }
                        private unsafe partial class Name6
                        {
                        }
                    }
                    private unsafe partial interface Name55
                    {
                        void Name52(global::Microsoft.CodeAnalysis.Diagnostic value74);
                    }
                }
            }

            """";

        private const string Source1107 =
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
            namespace CanonicalCase_1107
            {
                internal static unsafe partial class Name29
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name46 = Name49(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name30 = Name49(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name31 = Name49(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name49(string value29, string value30, string value31, global::Microsoft.CodeAnalysis.DiagnosticSeverity value32 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value33 = default) { return default!; }
                }
                public unsafe partial class Name53 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value34) { }
                    internal unsafe partial class Name35
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name38 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name45 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name42 { get; }
                        internal static bool Name36(global::Microsoft.CodeAnalysis.ITypeSymbol? value35, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value36) { return default!; }
                    }
                    private unsafe partial class Name54 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    public override void VisitArgument(IArgumentOperation value1)
                    {
                        if (value1.Parameter?.RefKind == RefKind.Out
                            && value1.Parent is IInvocationOperation value2 && Name1(value2))
                        {
                            base.VisitArgument(value1);
                            return;
                        }
                        IOperation? value3 = Name2(value1.Value);
                        if (value3 is not null && Name3(value3.Type))
                        {
                            if ((value1.Parent is not IInvocationOperation value4
                                    || !Name4(value4)
                                    || value1.Parameter?.RefKind != RefKind.Ref)
                                && !Name4(value3)
                                && Name5(value3) is Name6 value5)
                            {
                                Name7(
                                    value5,
                                    value1.Syntax,
                                    Name8(value1, Name9));
                            }
                        }

                        if (value3 is not null
                            && Name10(value3.Type)
                            && !Name11(value3)
                            && !Name12(value1))
                        {
                            string value6 = Name8(value1, Name9);
                            if (Name13(value3) is Name6 value7)
                            {
                                Name7(value7, value1.Syntax, value6);
                            }
                            else
                            {
                                Name14(value1.Syntax, value6);
                            }
                        }

                        if (value3 is not null && value3 is not IObjectCreationOperation && !Name15(value3))
                        {
                            if (value1.Parent is IInvocationOperation value8
                                && (Name16(value8)
                                    || Name17(value8) && value1.Parameter?.RefKind == RefKind.Ref
                                    || Name18(value8) && value1.Parameter?.Ordinal == 2))
                            {
                                base.VisitArgument(value1);
                                return;
                            }

                            if (Name19(value3.Type) && Name20(value3) is Name21 value9)
                            {
                                string value11 = value1.Parent is IInvocationOperation value10
                                    ? value10.TargetMethod.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)
                                    : "…1";
                                Name22(
                                    value9,
                                    Name23.Name24,
                                    value9.Name25 + "…2" + value11);
                                Name26(
                                    value9.Name27.Name28
                                        ? Name29.Name30
                                        : Name29.Name31,
                                    value1.Syntax,
                                    value9.Name25,
                                    value11);
                            }
                            else if (Name32(value3.Type) && Name33(value3) is Name34 value12)
                            {
                                if (value1.Parent is IObjectCreationOperation value13
                                    && Name35.Name36(value13.Type, Name37.Name38))
                                {
                                    Name39(value12, value1.Syntax, "…3");
                                    base.VisitArgument(value1);
                                    return;
                                }

                                if (value1.Parent is IInvocationOperation value14   // <- MUST-FIRE here
                                    && (Name40(value14)
                                        || value1.Parameter?.Ordinal == 0 && Name41(value14.TargetMethod, Name37.Name42)
                                        || Name43(value14.TargetMethod, value1.Parameter) is not null
                                        || Name44(
                                            value14.TargetMethod,
                                            value1.Parameter)))
                                {
                                    if (Name35.Name36(value14.TargetMethod.ContainingType, Name37.Name45)
                                        && value1.Parameter?.Ordinal == 0)
                                    {
                                        Name39(value12, value1.Syntax, value14.TargetMethod.Name);
                                    }

                                    base.VisitArgument(value1);
                                    return;
                                }

                                Name26(
                                    Name29.Name46,
                                    value1.Syntax,
                                    value12.Name47,
                                    "…4");
                            }
                        }

                        base.VisitArgument(value1);
                    }
            // END_CITED
                        private readonly Name53.Name55 Name51 = default!;
                        private readonly Name53.Name35 Name37 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name50 = default!;
                        private bool Name9;
                        private static string Name8(global::Microsoft.CodeAnalysis.Operations.IArgumentOperation value37, bool value38) { return default!; }
                        private Name53.Name54.Name6? Name5(global::Microsoft.CodeAnalysis.IOperation? value39) { return default!; }
                        private Name53.Name54.Name6? Name13(global::Microsoft.CodeAnalysis.IOperation? value40) { return default!; }
                        private void Name7(Name53.Name54.Name6 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42, string value43) { }
                        private void Name14(global::Microsoft.CodeAnalysis.SyntaxNode value44, string value45) { }
                        private bool Name4(global::Microsoft.CodeAnalysis.IOperation value46) { return default!; }
                        private bool Name1(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value47) { return default!; }
                        private static bool Name41(global::Microsoft.CodeAnalysis.IMethodSymbol value48, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value49) { return default!; }
                        private bool Name11(global::Microsoft.CodeAnalysis.IOperation? value50) { return default!; }
                        private bool Name12(global::Microsoft.CodeAnalysis.Operations.IArgumentOperation value51) { return default!; }
                        private bool Name17(global::Microsoft.CodeAnalysis.IOperation value52) => OpaqueStub.Value<bool>();
                        private bool Name18(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value53) => OpaqueStub.Value<bool>();
                        private bool Name39(Name53.Name54.Name34 value54, global::Microsoft.CodeAnalysis.SyntaxNode value55, string value56) => OpaqueStub.Value<bool>();
                        private static void Name22(Name53.Name54.Name21 value57, Name53.Name54.Name23 value58, string value59) { }
                        private Name53.Name54.Name34? Name33(global::Microsoft.CodeAnalysis.IOperation? value60) => OpaqueStub.Value<Name53.Name54.Name34?>();
                        private Name53.Name54.Name21? Name20(global::Microsoft.CodeAnalysis.IOperation? value61) => OpaqueStub.Value<Name53.Name54.Name21?>();
                        private string? Name43(global::Microsoft.CodeAnalysis.IMethodSymbol value62, global::Microsoft.CodeAnalysis.IParameterSymbol? value63) => OpaqueStub.Value<string?>();
                        private bool Name44(global::Microsoft.CodeAnalysis.IMethodSymbol value64, global::Microsoft.CodeAnalysis.IParameterSymbol? value65) => OpaqueStub.Value<bool>();
                        private static bool Name40(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value66) => OpaqueStub.Value<bool>();
                        private bool Name15(global::Microsoft.CodeAnalysis.IOperation value67) => OpaqueStub.Value<bool>();
                        private bool Name16(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value68) => OpaqueStub.Value<bool>();
                        private static global::Microsoft.CodeAnalysis.IOperation? Name2(global::Microsoft.CodeAnalysis.IOperation? value69) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private bool Name32(global::Microsoft.CodeAnalysis.ITypeSymbol? value70) => OpaqueStub.Value<bool>();
                        private bool Name19(global::Microsoft.CodeAnalysis.ITypeSymbol? value71) => OpaqueStub.Value<bool>();
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value72) => OpaqueStub.Value<bool>();
                        private bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value73) => OpaqueStub.Value<bool>();
                        private static class OpaqueStub { internal static extern T Value<T>(); }
                                private void Name26(DiagnosticDescriptor value15, SyntaxNode value16, params object[] value17) =>
                        Name48(value15, value16, value18: null, value17);
                                private void Name48(
                        DiagnosticDescriptor value19,
                        SyntaxNode value20,
                        string? value18,
                        params object[] value21)
                    {
                        if (Name9)
                        {
                            return;
                        }

                        string value22 = value19.Id + "…1" + value20.SpanStart + "…2" + string.Join("…3", value21);
                        if (!Name50.Add(value22))
                        {
                            return;
                        }

                        FileLinePositionSpan value23 = value20.GetLocation().GetLineSpan();
                        string value25 = value18
                            ?? string.Join("…4", value21.Select(value24 => value24?.ToString() ?? string.Empty));
                        string value27 = string.IsNullOrEmpty(value23.Path)
                            ? value20.SyntaxTree.FilePath is { Length: > 0 } value26 ? value26 : "…5"
                            : value23.Path;
                        ImmutableDictionary<string, string?> value28 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value19.Id)
                            .Add("…7", value25)
                            .Add("…8", value25)
                            .Add("…9", $"{value27}…10{value23.StartLinePosition.Line + 1}…11{value23.StartLinePosition.Character + 1}")
                            .Add("…12", value27)
                            .Add("…13", (value23.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value23.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value19.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value19.Id);
                        Name51.Name52(Diagnostic.Create(
                            value19,
                            value20.GetLocation(),
                            properties: value28,
                            messageArgs: value21));
                    }
                        private unsafe partial class Name21
                        {
                            internal Name53.Name54.Name34 Name27 { get; set; }
                            internal string Name25 { get; }
                        }
                        private enum Name23
                        {
                            Name56 = 0,
                            Name57 = 1,
                            Name58 = 2,
                            Name24 = 3,
                        }
                        private unsafe partial class Name34
                        {
                            internal bool Name28 { get; }
                            internal string Name47 { get; }
                        }
                        private unsafe partial class Name6
                        {
                        }
                    }
                    private unsafe partial interface Name55
                    {
                        void Name52(global::Microsoft.CodeAnalysis.Diagnostic value74);
                    }
                }
            }

            """";

        private const string Source1108 =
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
            namespace CanonicalCase_1108
            {
                internal static unsafe partial class Name25
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name26 = Name33(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name27 = Name33(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name33(string value21, string value22, string value23, global::Microsoft.CodeAnalysis.DiagnosticSeverity value24 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value25 = default) { return default!; }
                }
                public unsafe partial class Name38 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value26) { }
                    internal unsafe partial class Name11
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name14 { get; }
                        internal static bool Name12(global::Microsoft.CodeAnalysis.ITypeSymbol? value27, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value28) { return value27?.IsValueType == true; }
                    }
                    private unsafe partial class Name39 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    public override void VisitConversion(IConversionOperation value1)
                    {
                        IOperation? value2 = Name1(value1.Operand);
                        if (value2 is not null
                            && (Name2(value2.Type)
                                || Name3(value2.Type))
                            && !Name2(value1.Type)
                            && !Name3(value1.Type)
                            && !Name4(value1)
                            && !(Name3(value2.Type)
                                && value1.IsImplicit
                                && Name5(
                                    value1.Syntax))
                            )
                        {
                            string value3 = value1.Type?.ToDisplayString(
                                SymbolDisplayFormat.MinimallyQualifiedFormat)
                                ?? "…1";
                            if (Name6(value2) is Name7 value4)
                            {
                                Name8(
                                    value4,
                                    value1.Syntax,
                                    value3);
                            }
                            else if (Name3(value2.Type))
                            {
                                Name9(value1.Syntax, value3);
                            }
                        }

                        if (value2 is not null   // <- MUST-FIRE here
                            && (Name10(value2.Type) || Name11.Name12(value2.Type, Name13.Name14))
                            && value1.IsImplicit
                            && Name5(value1.Syntax))
                        {
                            base.VisitConversion(value1);
                            return;
                        }

                        if (value2 is not null && Name15(value2.Type) && !Name15(value1.Type))
                        {
                            if (Name16(value2) is Name17 value5)
                            {
                                Name18(
                                    value5,
                                    Name19.Name20,
                                    value5.Name21 + "…2" + (value1.Type?.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat) ?? "…3"));
                                Name22(
                                    value5.Name23.Name24
                                        ? Name25.Name26
                                        : Name25.Name27,
                                    value1.Syntax,
                                    value5.Name21,
                                    value1.Type?.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat) ?? "…4");
                            }
                        }
                        else if (value2 is not null && Name10(value2.Type) && !Name10(value1.Type))
                        {
                            if (Name28(value2) is Name29 value6)
                            {
                                Name30(value6, new Name31(null, value1.Syntax));
                            }
                        }

                        base.VisitConversion(value1);
                    }
            // END_CITED
                        private readonly Name38.Name40 Name36 = default!;
                        private readonly Name38.Name11 Name13 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name35 = default!;
                        private bool Name34;
                        private static bool Name4(global::Microsoft.CodeAnalysis.Operations.IConversionOperation value29) { return value29.IsImplicit; }
                        private static bool Name5(global::Microsoft.CodeAnalysis.SyntaxNode value30) { return value30.RawKind > 0; }
                        private Name38.Name39.Name7? Name6(global::Microsoft.CodeAnalysis.IOperation? value31) { return value31 is null ? null : new Name38.Name39.Name7(); }
                        private void Name8(Name38.Name39.Name7 value32, global::Microsoft.CodeAnalysis.SyntaxNode value33, string value34) { }
                        private void Name9(global::Microsoft.CodeAnalysis.SyntaxNode value35, string value36) { }
                        private static void Name18(Name38.Name39.Name17 value37, Name38.Name39.Name19 value38, string value39) { }
                        private void Name30(Name38.Name39.Name29 value40, Name38.Name39.Name31 value41) { }
                        private Name38.Name39.Name29? Name28(global::Microsoft.CodeAnalysis.IOperation? value42) { return value42 is null ? null : new Name38.Name39.Name29(); }
                        private Name38.Name39.Name17? Name16(global::Microsoft.CodeAnalysis.IOperation? value43) { return value43 is null ? null : new Name38.Name39.Name17(); }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name1(global::Microsoft.CodeAnalysis.IOperation? value44) { return value44; }
                        private bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value45) { return value45?.IsReferenceType == true; }
                        private bool Name15(global::Microsoft.CodeAnalysis.ITypeSymbol? value46) { return value46?.IsReferenceType == true; }
                        private bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value47) { return value47?.IsReferenceType == true; }
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value48) { return value48?.IsReferenceType == true; }
                                private void Name22(DiagnosticDescriptor value7, SyntaxNode value8, params object[] value9) =>
                        Name32(value7, value8, value10: null, value9);
                                private void Name32(
                        DiagnosticDescriptor value11,
                        SyntaxNode value12,
                        string? value10,
                        params object[] value13)
                    {
                        if (Name34)
                        {
                            return;
                        }

                        string value14 = value11.Id + "…1" + value12.SpanStart + "…2" + string.Join("…3", value13);
                        if (!Name35.Add(value14))
                        {
                            return;
                        }

                        FileLinePositionSpan value15 = value12.GetLocation().GetLineSpan();
                        string value17 = value10
                            ?? string.Join("…4", value13.Select(value16 => value16?.ToString() ?? string.Empty));
                        string value19 = string.IsNullOrEmpty(value15.Path)
                            ? value12.SyntaxTree.FilePath is { Length: > 0 } value18 ? value18 : "…5"
                            : value15.Path;
                        ImmutableDictionary<string, string?> value20 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value11.Id)
                            .Add("…7", value17)
                            .Add("…8", value17)
                            .Add("…9", $"{value19}…10{value15.StartLinePosition.Line + 1}…11{value15.StartLinePosition.Character + 1}")
                            .Add("…12", value19)
                            .Add("…13", (value15.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value15.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value11.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value11.Id);
                        Name36.Name37(Diagnostic.Create(
                            value11,
                            value12.GetLocation(),
                            properties: value20,
                            messageArgs: value13));
                    }
                        private unsafe partial class Name17
                        {
                            internal Name38.Name39.Name29 Name23 { get; set; }
                            internal string Name21 { get; }
                        }
                        private enum Name19
                        {
                            Name41 = 0,
                            Name42 = 1,
                            Name20 = 2,
                            Name43 = 3,
                        }
                        private unsafe partial class Name29
                        {
                            internal bool Name24 { get; }
                        }
                        private unsafe readonly partial struct Name31
                        {
                            internal Name31(global::Microsoft.CodeAnalysis.ISymbol? value49, global::Microsoft.CodeAnalysis.SyntaxNode value50) { }
                        }
                        private unsafe partial class Name7
                        {
                        }
                    }
                    private unsafe partial interface Name40
                    {
                        void Name37(global::Microsoft.CodeAnalysis.Diagnostic value51);
                    }
                }
            }

            """";

        private const string Source1109 =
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
            namespace CanonicalCase_1109
            {
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                public unsafe partial class Name27 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name28 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name26(
                        IInvocationOperation value1)
                    {
                        IOperation? value2 = Name1(value1);
                        Name2? value3 = Name3(value2);
                        if (value3 is null)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        if ((Name4.Name5(value1.TargetMethod.ContainingType, Name6.Name7)
                                || Name4.Name5(value1.TargetMethod.ContainingType, Name6.Name8)
                                || Name4.Name5(value1.TargetMethod.ContainingType, Name6.Name9))
                            && value1.TargetMethod.Name is "…1" or "…2")
                        {
                            if (value3.Name10 || !value3.Name11)
                                Name12(value3, value1.Syntax, value1.TargetMethod.Name);
                            return;
                        }

                        if (string.Equals(value1.TargetMethod.Name, "…3", StringComparison.Ordinal) && Name13(value1, value3))
                        {
                            if (Name14)
                            {
                                if (value3.Name15 == Name16.Name17)
                                    Name18(value3.Name19, Name16.Name20);
                                else if (value3.Name15 == Name16.Name21 || value3.Name22)
                                    Name12(value3, value1.Syntax, value1.TargetMethod.Name);
                                return;
                            }

                            if (value3.Name15 == Name16.Name20)
                            {
                                Name12(
                                    value3,
                                    value1.Syntax,
                                    value1.TargetMethod.Name);
                                return;
                            }

                            Name18(
                                value3.Name19,
                                Name16.Name20);
                            return;
                        }

                        if (!Name12(
                                value3,
                                value1.Syntax,
                                value1.TargetMethod.Name))
                        {
                            return;
                        }

                        if (value1.TargetMethod.Name is "…4" or "…5")
                        {
                            Name23(value1);
                            return;
                        }

                        if (Name24(value1))
                        {
                            Name25(value1);
                        }

                        if (string.Equals(value1.TargetMethod.Name, "…6", StringComparison.Ordinal))
                        {
                            Name18(
                                value3.Name19,
                                Name16.Name20);
                        }
                    }
            // END_CITED
                        private readonly Name27.Name4 Name6 = default!;
                        private bool Name14;
                        private void Name25(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value5) { }
                        private global::Microsoft.CodeAnalysis.IOperation? Name1(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value6) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private bool Name13(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value7, Name27.Name28.Name2 value8) => OpaqueStub.Value<bool>();
                        private Name27.Name28.Name2? Name3(global::Microsoft.CodeAnalysis.IOperation? value9) => OpaqueStub.Value<Name27.Name28.Name2?>();
                        private OperationAnalysisContext _reportCtx;
                        private static readonly DiagnosticDescriptor _reportRule = new("X1", "t", "m", "c", DiagnosticSeverity.Warning, true);
                        private bool Name12(Name27.Name28.Name2 value10, global::Microsoft.CodeAnalysis.SyntaxNode value11, string value12) { if (value10.Name10) { _reportCtx.ReportDiagnostic(Diagnostic.Create(_reportRule, value11.GetLocation(), value12)); return false; } return true; }
                        private void Name18(string value13, Name27.Name28.Name16 value14) { }
                        private bool Name24(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value15) { return default!; }
                        private void Name23(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value16) { }
                        private enum Name16
                        {
                            Name29 = 0,
                            Name17 = 1,
                            Name30 = 2,
                            Name20 = 3,
                            Name21 = 4,
                        }
                        private unsafe partial class Name2
                        {
                            internal string Name19 { get; }
                            internal Name27.Name28.Name16 Name15 { get; set; }
                            internal bool Name10 { get; set; }
                            internal bool Name22 { get; set; }
                            internal bool Name11 { get; set; }
                        }
                    }
                    internal unsafe partial class Name4
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name7 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name8 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name9 { get; }
                        internal static bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value17, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value18) { return default!; }
                    }
                }
            }

            """";

        private const string Source1110 =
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
            namespace CanonicalCase_1110
            {
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                public unsafe partial class Name27 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name28 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name26(
                        IInvocationOperation value1)
                    {
                        IOperation? value2 = Name1(value1);
                        Name2? value3 = Name3(value2);
                        if (value3 is null)
                        {
                            return;
                        }

                        if ((Name4.Name5(value1.TargetMethod.ContainingType, Name6.Name7)
                                || Name4.Name5(value1.TargetMethod.ContainingType, Name6.Name8)
                                || Name4.Name5(value1.TargetMethod.ContainingType, Name6.Name9))
                            && value1.TargetMethod.Name is "…1" or "…2")
                        {
                            if (value3.Name10 || !value3.Name11)
                                Name12(value3, value1.Syntax, value1.TargetMethod.Name);
                            return;
                        }

                        if (string.Equals(value1.TargetMethod.Name, "…3", StringComparison.Ordinal) && Name13(value1, value3))
                        {
                            if (Name14)
                            {
                                if (value3.Name15 == Name16.Name17)
                                    Name18(value3.Name19, Name16.Name20);
                                else if (value3.Name15 == Name16.Name21 || value3.Name22)
                                    Name12(value3, value1.Syntax, value1.TargetMethod.Name);
                                return;
                            }

                            if (value3.Name15 == Name16.Name20)
                            {
                                Name12(
                                    value3,
                                    value1.Syntax,
                                    value1.TargetMethod.Name);
                                return;
                            }

                            Name18(
                                value3.Name19,
                                Name16.Name20);
                            return;
                        }

                        if (!Name12(   // <- MUST-NOT-FIRE here
                                value3,
                                value1.Syntax,
                                value1.TargetMethod.Name))
                        {
                            return;
                        }

                        if (value1.TargetMethod.Name is "…4" or "…5")
                        {
                            Name23(value1);
                            return;
                        }

                        if (Name24(value1))
                        {
                            Name25(value1);
                        }

                        if (string.Equals(value1.TargetMethod.Name, "…6", StringComparison.Ordinal))
                        {
                            Name18(
                                value3.Name19,
                                Name16.Name20);
                        }
                    }
            // END_CITED
                        private readonly Name27.Name4 Name6 = default!;
                        private bool Name14;
                        private void Name25(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value5) { }
                        private global::Microsoft.CodeAnalysis.IOperation? Name1(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value6) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private bool Name13(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value7, Name27.Name28.Name2 value8) => OpaqueStub.Value<bool>();
                        private Name27.Name28.Name2? Name3(global::Microsoft.CodeAnalysis.IOperation? value9) => OpaqueStub.Value<Name27.Name28.Name2?>();
                        private OperationAnalysisContext _reportCtx;
                        private static readonly DiagnosticDescriptor _reportRule = new("X1", "t", "m", "c", DiagnosticSeverity.Warning, true);
                        private bool Name12(Name27.Name28.Name2 value10, global::Microsoft.CodeAnalysis.SyntaxNode value11, string value12) { if (value10.Name10) { _reportCtx.ReportDiagnostic(Diagnostic.Create(_reportRule, value11.GetLocation(), value12)); return false; } return true; }
                        private void Name18(string value13, Name27.Name28.Name16 value14) { }
                        private bool Name24(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value15) { return default!; }
                        private void Name23(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value16) { }
                        private enum Name16
                        {
                            Name29 = 0,
                            Name17 = 1,
                            Name30 = 2,
                            Name20 = 3,
                            Name21 = 4,
                        }
                        private unsafe partial class Name2
                        {
                            internal string Name19 { get; }
                            internal Name27.Name28.Name16 Name15 { get; set; }
                            internal bool Name10 { get; set; }
                            internal bool Name22 { get; set; }
                            internal bool Name11 { get; set; }
                        }
                    }
                    internal unsafe partial class Name4
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name7 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name8 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name9 { get; }
                        internal static bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value17, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value18) { return default!; }
                    }
                }
            }

            """";

        private const string Source1111 =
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
            namespace CanonicalCase_1111
            {
                public unsafe partial class Name18 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value21) { }
                    private unsafe partial class Name19 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name11(IInvocationOperation value1)
                    {
                        foreach (IArgumentOperation value2 in value1.Arguments)
                        {
                            if (value2.Parameter?.RefKind != RefKind.Out || !Name1(value2.Parameter.Type)) continue;
                            ISymbol? value3 = Name2(value2.Value);
                            if (Name3(value1) && value3 is not ILocalSymbol)
                            {
                                Name4(Name5.Name6,
                                    value2.Syntax, value1.TargetMethod.Name);
                                continue;
                            }
                            if (value3 is null) continue;   // <- MUST-FIRE here
                            Name7 value4 = new(value3, value2.Syntax);
                            Name8(value4, value1.Syntax, value5: value3 is ILocalSymbol, value6: false);
                            Name9[value3].Name10 = true;
                        }
                    }
            // END_CITED
                        private readonly Name18.Name20 Name16 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name18.Name19.Name21> Name9 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name15 = default!;
                        private bool Name14;
                        private void Name8(Name18.Name19.Name7 value22, global::Microsoft.CodeAnalysis.SyntaxNode value23, bool value5, bool value6) { }
                        private bool Name3(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value24) => OpaqueStub.Value<bool>();
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation value25) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.ISymbol?>();
                        private bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value26) => OpaqueStub.Value<bool>();
                        private static class OpaqueStub { internal static extern T Value<T>(); }
                                private void Name4(DiagnosticDescriptor value7, SyntaxNode value8, params object[] value9) =>
                        Name12(value7, value8, value10: null, value9);
                                private void Name12(
                        DiagnosticDescriptor value11,
                        SyntaxNode value12,
                        string? value10,
                        params object[] value13)
                    {
                        if (Name14)
                        {
                            return;
                        }

                        string value14 = value11.Id + "…1" + value12.SpanStart + "…2" + string.Join("…3", value13);
                        if (!Name15.Add(value14))
                        {
                            return;
                        }

                        FileLinePositionSpan value15 = value12.GetLocation().GetLineSpan();
                        string value17 = value10
                            ?? string.Join("…4", value13.Select(value16 => value16?.ToString() ?? string.Empty));
                        string value19 = string.IsNullOrEmpty(value15.Path)
                            ? value12.SyntaxTree.FilePath is { Length: > 0 } value18 ? value18 : "…5"
                            : value15.Path;
                        ImmutableDictionary<string, string?> value20 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value11.Id)
                            .Add("…7", value17)
                            .Add("…8", value17)
                            .Add("…9", $"{value19}…10{value15.StartLinePosition.Line + 1}…11{value15.StartLinePosition.Character + 1}")
                            .Add("…12", value19)
                            .Add("…13", (value15.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value15.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value11.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value11.Id);
                        Name16.Name17(Diagnostic.Create(
                            value11,
                            value12.GetLocation(),
                            properties: value20,
                            messageArgs: value13));
                    }
                        private unsafe partial class Name21
                        {
                            internal bool Name10 { get; set; }
                        }
                        private unsafe readonly partial struct Name7
                        {
                            internal Name7(global::Microsoft.CodeAnalysis.ISymbol? value27, global::Microsoft.CodeAnalysis.SyntaxNode value28) { }
                        }
                    }
                    private unsafe partial interface Name20
                    {
                        void Name17(global::Microsoft.CodeAnalysis.Diagnostic value29);
                    }
                }
                internal static unsafe partial class Name5
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name6 = Name13(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name13(string value30, string value31, string value32, global::Microsoft.CodeAnalysis.DiagnosticSeverity value33 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value34 = default) { return default!; }
                }
            }

            """";

        private const string Source1112 =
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
            namespace CanonicalCase_1112
            {
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                public unsafe partial class Name14 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name15 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name13(
                        IInvocationOperation value1)
                    {
                        IOperation? value2 = Name1(value1.Instance);
                        Name2? value3 = Name3(value2);
                        if (value3 is null)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        if (value1.TargetMethod.Name is "…1" or "…2"
                            && value3.Name4 && !value3.Name5
                            && value3.Name6 != Name7.Name8)
                        {
                            return;
                        }

                        if (value1.IsImplicit
                            && string.Equals(value1.TargetMethod.Name, "…3", StringComparison.Ordinal) && value3.Name6 == Name7.Name9)
                        {
                            return;
                        }

                        if (!Name10(
                                value3,
                                value1.Syntax,
                                value1.TargetMethod.Name))
                        {
                            return;
                        }

                        if (string.Equals(value1.TargetMethod.Name, "…4", StringComparison.Ordinal))
                        {
                            Name11(
                                value3.Name12,
                                Name7.Name9);
                        }
                    }
            // END_CITED
                        private Name14.Name15.Name2? Name3(global::Microsoft.CodeAnalysis.IOperation? value5) => OpaqueStub.Value<Name14.Name15.Name2?>();
                        private OperationAnalysisContext _wsCtx;
                        private static readonly DiagnosticDescriptor _wsRule = new("X1", "t", "m", "c", DiagnosticSeverity.Warning, true);
                        private bool Name10(Name14.Name15.Name2 value6, global::Microsoft.CodeAnalysis.SyntaxNode value7, string value8) { if (value6.Name4) { _wsCtx.ReportDiagnostic(Diagnostic.Create(_wsRule, value7.GetLocation(), value8)); return false; } return true; }
                        private void Name11(string value9, Name14.Name15.Name7 value10) { }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name1(global::Microsoft.CodeAnalysis.IOperation? value11) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private unsafe partial class Name2
                        {
                            internal string Name12 { get; }
                            internal Name14.Name15.Name7 Name6 { get; set; }
                            internal bool Name5 { get; set; }
                            internal bool Name4 { get; set; }
                        }
                        private enum Name7
                        {
                            Name16 = 0,
                            Name17 = 1,
                            Name18 = 2,
                            Name9 = 3,
                            Name8 = 4,
                        }
                    }
                }
            }

            """";

        private const string Source1113 =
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
            namespace CanonicalCase_1113
            {
                public unsafe partial class Name14 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name15 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name13(
                        IInvocationOperation value1)
                    {
                        IOperation? value2 = Name1(value1.Instance);
                        Name2? value3 = Name3(value2);
                        if (value3 is null)
                        {
                            return;
                        }

                        if (value1.TargetMethod.Name is "…1" or "…2"   // <- MUST-FIRE here
                            && value3.Name4 && !value3.Name5
                            && value3.Name6 != Name7.Name8)
                        {
                            return;
                        }

                        if (value1.IsImplicit
                            && string.Equals(value1.TargetMethod.Name, "…3", StringComparison.Ordinal) && value3.Name6 == Name7.Name9)
                        {
                            return;
                        }

                        if (!Name10(
                                value3,
                                value1.Syntax,
                                value1.TargetMethod.Name))
                        {
                            return;
                        }

                        if (string.Equals(value1.TargetMethod.Name, "…4", StringComparison.Ordinal))
                        {
                            Name11(
                                value3.Name12,
                                Name7.Name9);
                        }
                    }
            // END_CITED
                        private Name14.Name15.Name2? Name3(global::Microsoft.CodeAnalysis.IOperation? value5) => OpaqueStub.Value<Name14.Name15.Name2?>();
                        private OperationAnalysisContext _wsCtx;
                        private static readonly DiagnosticDescriptor _wsRule = new("X1", "t", "m", "c", DiagnosticSeverity.Warning, true);
                        private bool Name10(Name14.Name15.Name2 value6, global::Microsoft.CodeAnalysis.SyntaxNode value7, string value8) { if (value6.Name4) { _wsCtx.ReportDiagnostic(Diagnostic.Create(_wsRule, value7.GetLocation(), value8)); return false; } return true; }
                        private void Name11(string value9, Name14.Name15.Name7 value10) { }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name1(global::Microsoft.CodeAnalysis.IOperation? value11) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private unsafe partial class Name2
                        {
                            internal string Name12 { get; }
                            internal Name14.Name15.Name7 Name6 { get; set; }
                            internal bool Name5 { get; set; }
                            internal bool Name4 { get; set; }
                        }
                        private enum Name7
                        {
                            Name16 = 0,
                            Name17 = 1,
                            Name18 = 2,
                            Name9 = 3,
                            Name8 = 4,
                        }
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source1114 =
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
            namespace CanonicalCase_1114
            {
                public unsafe partial class Name14 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name15 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name13(
                        IInvocationOperation value1)
                    {
                        IOperation? value2 = Name1(value1.Instance);
                        Name2? value3 = Name3(value2);
                        if (value3 is null)
                        {
                            return;
                        }

                        if (value1.TargetMethod.Name is "…1" or "…2"
                            && value3.Name4 && !value3.Name5
                            && value3.Name6 != Name7.Name8)
                        {
                            return;
                        }

                        if (value1.IsImplicit   // <- MUST-FIRE here
                            && string.Equals(value1.TargetMethod.Name, "…3", StringComparison.Ordinal) && value3.Name6 == Name7.Name9)
                        {
                            return;
                        }

                        if (!Name10(
                                value3,
                                value1.Syntax,
                                value1.TargetMethod.Name))
                        {
                            return;
                        }

                        if (string.Equals(value1.TargetMethod.Name, "…4", StringComparison.Ordinal))
                        {
                            Name11(
                                value3.Name12,
                                Name7.Name9);
                        }
                    }
            // END_CITED
                        private Name14.Name15.Name2? Name3(global::Microsoft.CodeAnalysis.IOperation? value5) => OpaqueStub.Value<Name14.Name15.Name2?>();
                        private OperationAnalysisContext _wsCtx;
                        private static readonly DiagnosticDescriptor _wsRule = new("X1", "t", "m", "c", DiagnosticSeverity.Warning, true);
                        private bool Name10(Name14.Name15.Name2 value6, global::Microsoft.CodeAnalysis.SyntaxNode value7, string value8) { if (value6.Name4) { _wsCtx.ReportDiagnostic(Diagnostic.Create(_wsRule, value7.GetLocation(), value8)); return false; } return true; }
                        private void Name11(string value9, Name14.Name15.Name7 value10) { }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name1(global::Microsoft.CodeAnalysis.IOperation? value11) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private unsafe partial class Name2
                        {
                            internal string Name12 { get; }
                            internal Name14.Name15.Name7 Name6 { get; set; }
                            internal bool Name5 { get; set; }
                            internal bool Name4 { get; set; }
                        }
                        private enum Name7
                        {
                            Name16 = 0,
                            Name17 = 1,
                            Name18 = 2,
                            Name9 = 3,
                            Name8 = 4,
                        }
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source1115 =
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
            namespace CanonicalCase_1115
            {
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                public unsafe partial class Name14 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name15 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name13(
                        IInvocationOperation value1)
                    {
                        IOperation? value2 = Name1(value1.Instance);
                        Name2? value3 = Name3(value2);
                        if (value3 is null)
                        {
                            return;
                        }

                        if (value1.TargetMethod.Name is "…1" or "…2"
                            && value3.Name4 && !value3.Name5
                            && value3.Name6 != Name7.Name8)
                        {
                            return;
                        }

                        if (value1.IsImplicit
                            && string.Equals(value1.TargetMethod.Name, "…3", StringComparison.Ordinal) && value3.Name6 == Name7.Name9)
                        {
                            return;
                        }

                        if (!Name10(   // <- MUST-NOT-FIRE here
                                value3,
                                value1.Syntax,
                                value1.TargetMethod.Name))
                        {
                            return;
                        }

                        if (string.Equals(value1.TargetMethod.Name, "…4", StringComparison.Ordinal))
                        {
                            Name11(
                                value3.Name12,
                                Name7.Name9);
                        }
                    }
            // END_CITED
                        private Name14.Name15.Name2? Name3(global::Microsoft.CodeAnalysis.IOperation? value5) => OpaqueStub.Value<Name14.Name15.Name2?>();
                        private OperationAnalysisContext _wsCtx;
                        private static readonly DiagnosticDescriptor _wsRule = new("X1", "t", "m", "c", DiagnosticSeverity.Warning, true);
                        private bool Name10(Name14.Name15.Name2 value6, global::Microsoft.CodeAnalysis.SyntaxNode value7, string value8) { if (value6.Name4) { _wsCtx.ReportDiagnostic(Diagnostic.Create(_wsRule, value7.GetLocation(), value8)); return false; } return true; }
                        private void Name11(string value9, Name14.Name15.Name7 value10) { }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name1(global::Microsoft.CodeAnalysis.IOperation? value11) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private unsafe partial class Name2
                        {
                            internal string Name12 { get; }
                            internal Name14.Name15.Name7 Name6 { get; set; }
                            internal bool Name5 { get; set; }
                            internal bool Name4 { get; set; }
                        }
                        private enum Name7
                        {
                            Name16 = 0,
                            Name17 = 1,
                            Name18 = 2,
                            Name9 = 3,
                            Name8 = 4,
                        }
                    }
                }
            }

            """";

        private const string Source1116 =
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
            namespace CanonicalCase_1116
            {
                internal static unsafe partial class Name15
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name16 = Name21(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name21(string value21, string value22, string value23, global::Microsoft.CodeAnalysis.DiagnosticSeverity value24 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value25 = default) { return default!; }
                }
                public unsafe partial class Name26 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value26) { }
                    private unsafe partial class Name27 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name19(
                        IOperation value1,
                        string value2)
                    {
                        Name1 value3 = Name2(value1);
                        if (value3.Name3 is IFieldSymbol value4   // <- MUST-FIRE here
                            && Name4(value4))
                        {
                            Name5[value3.Name3] = Name6.Name7(
                                value3.Name3,
                                value1.Syntax,
                                Name8.Name9,
                                value5: false,
                                value6: false,
                                Name10.Name11);
                            return;
                        }

                        if (value3.Name3 is not ILocalSymbol
                            || !Name12(Name13(value3.Name3)))
                        {
                            Name14(
                                Name15.Name16,
                                value1.Syntax,
                                value2);
                            return;
                        }

                        Name17(value3);
                        Name5[value3.Name3] = Name6.Name7(
                            value3.Name3,
                            value1.Syntax,
                            Name8.Name9,
                            value5: true,
                            value6: Name18(
                                value1.Syntax,
                                value3.Name3),
                            Name10.Name11);
                    }
            // END_CITED
                        private readonly Name26.Name28 Name24 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name26.Name27.Name6> Name5 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name23 = default!;
                        private bool Name22;
                        private void Name17(Name26.Name27.Name1 value27) { }
                        private bool Name4(global::Microsoft.CodeAnalysis.IFieldSymbol value28) { return default!; }
                        private static Name26.Name27.Name1 Name2(global::Microsoft.CodeAnalysis.IOperation value29) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ITypeSymbol? Name13(global::Microsoft.CodeAnalysis.ISymbol value30) { return default!; }
                        private bool Name12(global::Microsoft.CodeAnalysis.ITypeSymbol? value31) { return default!; }
                        private bool Name18(global::Microsoft.CodeAnalysis.SyntaxNode value32, global::Microsoft.CodeAnalysis.ISymbol? value33) { return default!; }
                                private void Name14(DiagnosticDescriptor value7, SyntaxNode value8, params object[] value9) =>
                        Name20(value7, value8, value10: null, value9);
                                private void Name20(
                        DiagnosticDescriptor value11,
                        SyntaxNode value12,
                        string? value10,
                        params object[] value13)
                    {
                        if (Name22)
                        {
                            return;
                        }

                        string value14 = value11.Id + "…1" + value12.SpanStart + "…2" + string.Join("…3", value13);
                        if (!Name23.Add(value14))
                        {
                            return;
                        }

                        FileLinePositionSpan value15 = value12.GetLocation().GetLineSpan();
                        string value17 = value10
                            ?? string.Join("…4", value13.Select(value16 => value16?.ToString() ?? string.Empty));
                        string value19 = string.IsNullOrEmpty(value15.Path)
                            ? value12.SyntaxTree.FilePath is { Length: > 0 } value18 ? value18 : "…5"
                            : value15.Path;
                        ImmutableDictionary<string, string?> value20 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value11.Id)
                            .Add("…7", value17)
                            .Add("…8", value17)
                            .Add("…9", $"{value19}…10{value15.StartLinePosition.Line + 1}…11{value15.StartLinePosition.Character + 1}")
                            .Add("…12", value19)
                            .Add("…13", (value15.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value15.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value11.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value11.Id);
                        Name24.Name25(Diagnostic.Create(
                            value11,
                            value12.GetLocation(),
                            properties: value20,
                            messageArgs: value13));
                    }
                        private unsafe readonly partial struct Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name3 { get; }
                        }
                        private enum Name10
                        {
                            Name29 = 0,
                            Name11 = 1,
                            Name30 = 2,
                        }
                        private unsafe partial class Name6
                        {
                            internal static Name26.Name27.Name6 Name7(global::Microsoft.CodeAnalysis.ISymbol value34, global::Microsoft.CodeAnalysis.SyntaxNode value35, Name26.Name27.Name8 value36, bool value5, bool value6, Name26.Name27.Name10 value37 = (Name26.Name27.Name10)0) { return default!; }
                        }
                        private enum Name8
                        {
                            Name31 = 0,
                            Name9 = 1,
                            Name32 = 2,
                            Name33 = 3,
                            Name34 = 4,
                        }
                    }
                    private unsafe partial interface Name28
                    {
                        void Name25(global::Microsoft.CodeAnalysis.Diagnostic value38);
                    }
                }
            }

            """";

        private const string Source1117 =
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
            namespace CanonicalCase_1117
            {
                public unsafe partial class Name23 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name24 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name22(
                        Name1 value1,
                        IOperation? value2)
                    {
                        if (value1.Name2 is null)   // <- MUST-NOT-FIRE here
                        {
                            if (value2 is not null && Name3(value2.Type) && !Name4(value2))
                            {
                                if (Name5(value2) is Name6 value3)
                                {
                                    Name7(value3, value1.Name8, "…1");
                                }
                                else
                                {
                                    Name9(value1.Name8, "…2");
                                }
                            }

                            return;
                        }

                        if (value2 is null || Name10(value2))
                        {
                            Name11(value1);
                            Name12[value1.Name2] = Name6.Name13(
                                value1.Name2,
                                value1.Name8,
                                Name14.Name15,
                                value4: false,
                                value5: false,
                                Name16.Name17);
                            return;
                        }

                        if (Name4(value2) || !Name3(value2.Type))
                        {
                            return;
                        }

                        Name6? value6 = Name5(value2);
                        if (value6 is null)
                        {
                            Name11(value1);
                            Name9(value1.Name8, value1.Name2.Name);
                            Name12[value1.Name2] = Name6.Name13(
                                value1.Name2,
                                value1.Name8,
                                Name14.Name18,
                                value4: value1.Name2 is ILocalSymbol,
                                value5: Name19(value1.Name8, value1.Name2),
                                Name16.Name17);
                            return;
                        }

                        if (SymbolEqualityComparer.Default.Equals(value6.Name20, value1.Name2))
                        {
                            return;
                        }

                        Name11(value1);
                        Name7(value6, value1.Name8, value1.Name2.Name);
                        Name12[value1.Name2] = value6.Name21(
                            value1.Name2,
                            value7: value1.Name2 is ILocalSymbol,
                            value8: Name19(value1.Name8, value1.Name2),
                            value1.Name8);
                    }
            // END_CITED
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name23.Name24.Name6> Name12 = default!;
                        private void Name11(Name23.Name24.Name1 value10) { }
                        private Name23.Name24.Name6? Name5(global::Microsoft.CodeAnalysis.IOperation? value11) { return default!; }
                        private void Name7(Name23.Name24.Name6 value12, global::Microsoft.CodeAnalysis.SyntaxNode value13, string value14) { }
                        private void Name9(global::Microsoft.CodeAnalysis.SyntaxNode value15, string value16) { }
                        private static bool Name10(global::Microsoft.CodeAnalysis.IOperation value17) { return default!; }
                        private bool Name4(global::Microsoft.CodeAnalysis.IOperation? value18) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value19) { return default!; }
                        private bool Name19(global::Microsoft.CodeAnalysis.SyntaxNode value20, global::Microsoft.CodeAnalysis.ISymbol? value21) { return default!; }
                        private unsafe readonly partial struct Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name2 { get; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name8 { get; }
                        }
                        private enum Name14
                        {
                            Name15 = 0,
                            Name25 = 1,
                            Name26 = 2,
                            Name27 = 3,
                            Name18 = 4,
                        }
                        private enum Name16
                        {
                            Name28 = 0,
                            Name17 = 1,
                            Name29 = 2,
                        }
                        private unsafe partial class Name6
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name20 { get; set; }
                            internal static Name23.Name24.Name6 Name13(global::Microsoft.CodeAnalysis.ISymbol value22, global::Microsoft.CodeAnalysis.SyntaxNode value23, Name23.Name24.Name14 value24, bool value4, bool value5, Name23.Name24.Name16 value25 = (Name23.Name24.Name16)0) { return default!; }
                            internal Name23.Name24.Name6 Name21(global::Microsoft.CodeAnalysis.ISymbol value26, bool value7, bool value8, global::Microsoft.CodeAnalysis.SyntaxNode value27) { return default!; }
                        }
                    }
                }
            }

            """";

        private const string Source1118 =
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
            namespace CanonicalCase_1118
            {
                public unsafe partial class Name23 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name24 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name22(
                        Name1 value1,
                        IOperation? value2)
                    {
                        if (value1.Name2 is null)
                        {
                            if (value2 is not null && Name3(value2.Type) && !Name4(value2))
                            {
                                if (Name5(value2) is Name6 value3)
                                {
                                    Name7(value3, value1.Name8, "…1");
                                }
                                else
                                {
                                    Name9(value1.Name8, "…2");
                                }
                            }

                            return;
                        }

                        if (value2 is null || Name10(value2))   // <- MUST-NOT-FIRE here
                        {
                            Name11(value1);
                            Name12[value1.Name2] = Name6.Name13(
                                value1.Name2,
                                value1.Name8,
                                Name14.Name15,
                                value4: false,
                                value5: false,
                                Name16.Name17);
                            return;
                        }

                        if (Name4(value2) || !Name3(value2.Type))
                        {
                            return;
                        }

                        Name6? value6 = Name5(value2);
                        if (value6 is null)
                        {
                            Name11(value1);
                            Name9(value1.Name8, value1.Name2.Name);
                            Name12[value1.Name2] = Name6.Name13(
                                value1.Name2,
                                value1.Name8,
                                Name14.Name18,
                                value4: value1.Name2 is ILocalSymbol,
                                value5: Name19(value1.Name8, value1.Name2),
                                Name16.Name17);
                            return;
                        }

                        if (SymbolEqualityComparer.Default.Equals(value6.Name20, value1.Name2))
                        {
                            return;
                        }

                        Name11(value1);
                        Name7(value6, value1.Name8, value1.Name2.Name);
                        Name12[value1.Name2] = value6.Name21(
                            value1.Name2,
                            value7: value1.Name2 is ILocalSymbol,
                            value8: Name19(value1.Name8, value1.Name2),
                            value1.Name8);
                    }
            // END_CITED
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name23.Name24.Name6> Name12 = default!;
                        private void Name11(Name23.Name24.Name1 value10) { }
                        private Name23.Name24.Name6? Name5(global::Microsoft.CodeAnalysis.IOperation? value11) { return default!; }
                        private void Name7(Name23.Name24.Name6 value12, global::Microsoft.CodeAnalysis.SyntaxNode value13, string value14) { }
                        private void Name9(global::Microsoft.CodeAnalysis.SyntaxNode value15, string value16) { }
                        private static bool Name10(global::Microsoft.CodeAnalysis.IOperation value17) { return default!; }
                        private bool Name4(global::Microsoft.CodeAnalysis.IOperation? value18) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value19) { return default!; }
                        private bool Name19(global::Microsoft.CodeAnalysis.SyntaxNode value20, global::Microsoft.CodeAnalysis.ISymbol? value21) { return default!; }
                        private unsafe readonly partial struct Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name2 { get; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name8 { get; }
                        }
                        private enum Name14
                        {
                            Name15 = 0,
                            Name25 = 1,
                            Name26 = 2,
                            Name27 = 3,
                            Name18 = 4,
                        }
                        private enum Name16
                        {
                            Name28 = 0,
                            Name17 = 1,
                            Name29 = 2,
                        }
                        private unsafe partial class Name6
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name20 { get; set; }
                            internal static Name23.Name24.Name6 Name13(global::Microsoft.CodeAnalysis.ISymbol value22, global::Microsoft.CodeAnalysis.SyntaxNode value23, Name23.Name24.Name14 value24, bool value4, bool value5, Name23.Name24.Name16 value25 = (Name23.Name24.Name16)0) { return default!; }
                            internal Name23.Name24.Name6 Name21(global::Microsoft.CodeAnalysis.ISymbol value26, bool value7, bool value8, global::Microsoft.CodeAnalysis.SyntaxNode value27) { return default!; }
                        }
                    }
                }
            }

            """";

        private const string Source1119 =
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
            namespace CanonicalCase_1119
            {
                // A value from outside the analysed code (the approved opaque form, as in CC-1224 to CC-1226).
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                public unsafe partial class Name23 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name24 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name22(
                        Name1 value1,
                        IOperation? value2)
                    {
                        if (value1.Name2 is null)
                        {
                            if (value2 is not null && Name3(value2.Type) && !Name4(value2))
                            {
                                if (Name5(value2) is Name6 value3)
                                {
                                    Name7(value3, value1.Name8, "…1");
                                }
                                else
                                {
                                    Name9(value1.Name8, "…2");
                                }
                            }

                            return;
                        }

                        if (value2 is null || Name10(value2))
                        {
                            Name11(value1);
                            Name12[value1.Name2] = Name6.Name13(
                                value1.Name2,
                                value1.Name8,
                                Name14.Name15,
                                value4: false,
                                value5: false,
                                Name16.Name17);
                            return;
                        }

                        if (Name4(value2) || !Name3(value2.Type))   // <- MUST-FIRE here
                        {
                            return;
                        }

                        Name6? value6 = Name5(value2);
                        if (value6 is null)
                        {
                            Name11(value1);
                            Name9(value1.Name8, value1.Name2.Name);
                            Name12[value1.Name2] = Name6.Name13(
                                value1.Name2,
                                value1.Name8,
                                Name14.Name18,
                                value4: value1.Name2 is ILocalSymbol,
                                value5: Name19(value1.Name8, value1.Name2),
                                Name16.Name17);
                            return;
                        }

                        if (SymbolEqualityComparer.Default.Equals(value6.Name20, value1.Name2))
                        {
                            return;
                        }

                        Name11(value1);
                        Name7(value6, value1.Name8, value1.Name2.Name);
                        Name12[value1.Name2] = value6.Name21(
                            value1.Name2,
                            value7: value1.Name2 is ILocalSymbol,
                            value8: Name19(value1.Name8, value1.Name2),
                            value1.Name8);
                    }
            // END_CITED
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name23.Name24.Name6> Name12 = OpaqueStub.Value<global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name23.Name24.Name6>>();
                        private void Name11(Name23.Name24.Name1 value10) { }
                        private Name23.Name24.Name6? Name5(global::Microsoft.CodeAnalysis.IOperation? value11) => OpaqueStub.Value<Name23.Name24.Name6?>();
                        private void Name7(Name23.Name24.Name6 value12, global::Microsoft.CodeAnalysis.SyntaxNode value13, string value14) { }
                        private void Name9(global::Microsoft.CodeAnalysis.SyntaxNode value15, string value16) { }
                        private static bool Name10(global::Microsoft.CodeAnalysis.IOperation value17) => OpaqueStub.Value<bool>();
                        private bool Name4(global::Microsoft.CodeAnalysis.IOperation? value18) => OpaqueStub.Value<bool>();
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value19) => OpaqueStub.Value<bool>();
                        private bool Name19(global::Microsoft.CodeAnalysis.SyntaxNode value20, global::Microsoft.CodeAnalysis.ISymbol? value21) => OpaqueStub.Value<bool>();
                        private unsafe readonly partial struct Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name2 { get; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name8 { get; }
                        }
                        private enum Name14
                        {
                            Name15 = 0,
                            Name25 = 1,
                            Name26 = 2,
                            Name27 = 3,
                            Name18 = 4,
                        }
                        private enum Name16
                        {
                            Name28 = 0,
                            Name17 = 1,
                            Name29 = 2,
                        }
                        private unsafe partial class Name6
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name20 { get; set; }
                            internal static Name23.Name24.Name6 Name13(global::Microsoft.CodeAnalysis.ISymbol value22, global::Microsoft.CodeAnalysis.SyntaxNode value23, Name23.Name24.Name14 value24, bool value4, bool value5, Name23.Name24.Name16 value25 = (Name23.Name24.Name16)0) => OpaqueStub.Value<Name23.Name24.Name6>();
                            internal Name23.Name24.Name6 Name21(global::Microsoft.CodeAnalysis.ISymbol value26, bool value7, bool value8, global::Microsoft.CodeAnalysis.SyntaxNode value27) => OpaqueStub.Value<Name23.Name24.Name6>();
                        }
                    }
                }
            }

            """";

        private const string Source1120 =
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
            namespace CanonicalCase_1120
            {
                public unsafe partial class Name23 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name24 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name22(
                        Name1 value1,
                        IOperation? value2)
                    {
                        if (value1.Name2 is null)
                        {
                            if (value2 is not null && Name3(value2.Type) && !Name4(value2))
                            {
                                if (Name5(value2) is Name6 value3)
                                {
                                    Name7(value3, value1.Name8, "…1");
                                }
                                else
                                {
                                    Name9(value1.Name8, "…2");
                                }
                            }

                            return;
                        }

                        if (value2 is null || Name10(value2))
                        {
                            Name11(value1);
                            Name12[value1.Name2] = Name6.Name13(
                                value1.Name2,
                                value1.Name8,
                                Name14.Name15,
                                value4: false,
                                value5: false,
                                Name16.Name17);
                            return;
                        }

                        if (Name4(value2) || !Name3(value2.Type))
                        {
                            return;
                        }

                        Name6? value6 = Name5(value2);
                        if (value6 is null)   // <- MUST-NOT-FIRE here
                        {
                            Name11(value1);
                            Name9(value1.Name8, value1.Name2.Name);
                            Name12[value1.Name2] = Name6.Name13(
                                value1.Name2,
                                value1.Name8,
                                Name14.Name18,
                                value4: value1.Name2 is ILocalSymbol,
                                value5: Name19(value1.Name8, value1.Name2),
                                Name16.Name17);
                            return;
                        }

                        if (SymbolEqualityComparer.Default.Equals(value6.Name20, value1.Name2))
                        {
                            return;
                        }

                        Name11(value1);
                        Name7(value6, value1.Name8, value1.Name2.Name);
                        Name12[value1.Name2] = value6.Name21(
                            value1.Name2,
                            value7: value1.Name2 is ILocalSymbol,
                            value8: Name19(value1.Name8, value1.Name2),
                            value1.Name8);
                    }
            // END_CITED
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name23.Name24.Name6> Name12 = default!;
                        private void Name11(Name23.Name24.Name1 value10) { }
                        private Name23.Name24.Name6? Name5(global::Microsoft.CodeAnalysis.IOperation? value11) { return default!; }
                        private void Name7(Name23.Name24.Name6 value12, global::Microsoft.CodeAnalysis.SyntaxNode value13, string value14) { }
                        private void Name9(global::Microsoft.CodeAnalysis.SyntaxNode value15, string value16) { }
                        private static bool Name10(global::Microsoft.CodeAnalysis.IOperation value17) { return default!; }
                        private bool Name4(global::Microsoft.CodeAnalysis.IOperation? value18) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value19) { return default!; }
                        private bool Name19(global::Microsoft.CodeAnalysis.SyntaxNode value20, global::Microsoft.CodeAnalysis.ISymbol? value21) { return default!; }
                        private unsafe readonly partial struct Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name2 { get; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name8 { get; }
                        }
                        private enum Name14
                        {
                            Name15 = 0,
                            Name25 = 1,
                            Name26 = 2,
                            Name27 = 3,
                            Name18 = 4,
                        }
                        private enum Name16
                        {
                            Name28 = 0,
                            Name17 = 1,
                            Name29 = 2,
                        }
                        private unsafe partial class Name6
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name20 { get; set; }
                            internal static Name23.Name24.Name6 Name13(global::Microsoft.CodeAnalysis.ISymbol value22, global::Microsoft.CodeAnalysis.SyntaxNode value23, Name23.Name24.Name14 value24, bool value4, bool value5, Name23.Name24.Name16 value25 = (Name23.Name24.Name16)0) { return default!; }
                            internal Name23.Name24.Name6 Name21(global::Microsoft.CodeAnalysis.ISymbol value26, bool value7, bool value8, global::Microsoft.CodeAnalysis.SyntaxNode value27) { return default!; }
                        }
                    }
                }
            }

            """";

        private const string Source1121 =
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
            namespace CanonicalCase_1121
            {
                // A value from outside the analysed code (the approved opaque form, as in CC-1224 to CC-1226).
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                public unsafe partial class Name23 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name24 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name22(
                        Name1 value1,
                        IOperation? value2)
                    {
                        if (value1.Name2 is null)
                        {
                            if (value2 is not null && Name3(value2.Type) && !Name4(value2))
                            {
                                if (Name5(value2) is Name6 value3)
                                {
                                    Name7(value3, value1.Name8, "…1");
                                }
                                else
                                {
                                    Name9(value1.Name8, "…2");
                                }
                            }

                            return;
                        }

                        if (value2 is null || Name10(value2))
                        {
                            Name11(value1);
                            Name12[value1.Name2] = Name6.Name13(
                                value1.Name2,
                                value1.Name8,
                                Name14.Name15,
                                value4: false,
                                value5: false,
                                Name16.Name17);
                            return;
                        }

                        if (Name4(value2) || !Name3(value2.Type))
                        {
                            return;
                        }

                        Name6? value6 = Name5(value2);
                        if (value6 is null)
                        {
                            Name11(value1);
                            Name9(value1.Name8, value1.Name2.Name);
                            Name12[value1.Name2] = Name6.Name13(
                                value1.Name2,
                                value1.Name8,
                                Name14.Name18,
                                value4: value1.Name2 is ILocalSymbol,
                                value5: Name19(value1.Name8, value1.Name2),
                                Name16.Name17);
                            return;
                        }

                        if (SymbolEqualityComparer.Default.Equals(value6.Name20, value1.Name2))   // <- MUST-FIRE here
                        {
                            return;
                        }

                        Name11(value1);
                        Name7(value6, value1.Name8, value1.Name2.Name);
                        Name12[value1.Name2] = value6.Name21(
                            value1.Name2,
                            value7: value1.Name2 is ILocalSymbol,
                            value8: Name19(value1.Name8, value1.Name2),
                            value1.Name8);
                    }
            // END_CITED
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name23.Name24.Name6> Name12 = OpaqueStub.Value<global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name23.Name24.Name6>>();
                        private void Name11(Name23.Name24.Name1 value10) { }
                        private Name23.Name24.Name6? Name5(global::Microsoft.CodeAnalysis.IOperation? value11) => OpaqueStub.Value<Name23.Name24.Name6?>();
                        private void Name7(Name23.Name24.Name6 value12, global::Microsoft.CodeAnalysis.SyntaxNode value13, string value14) { }
                        private void Name9(global::Microsoft.CodeAnalysis.SyntaxNode value15, string value16) { }
                        private static bool Name10(global::Microsoft.CodeAnalysis.IOperation value17) => OpaqueStub.Value<bool>();
                        private bool Name4(global::Microsoft.CodeAnalysis.IOperation? value18) => OpaqueStub.Value<bool>();
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value19) => OpaqueStub.Value<bool>();
                        private bool Name19(global::Microsoft.CodeAnalysis.SyntaxNode value20, global::Microsoft.CodeAnalysis.ISymbol? value21) => OpaqueStub.Value<bool>();
                        private unsafe readonly partial struct Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name2 { get; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name8 { get; }
                        }
                        private enum Name14
                        {
                            Name15 = 0,
                            Name25 = 1,
                            Name26 = 2,
                            Name27 = 3,
                            Name18 = 4,
                        }
                        private enum Name16
                        {
                            Name28 = 0,
                            Name17 = 1,
                            Name29 = 2,
                        }
                        private unsafe partial class Name6
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name20 { get; set; }
                            internal static Name23.Name24.Name6 Name13(global::Microsoft.CodeAnalysis.ISymbol value22, global::Microsoft.CodeAnalysis.SyntaxNode value23, Name23.Name24.Name14 value24, bool value4, bool value5, Name23.Name24.Name16 value25 = (Name23.Name24.Name16)0) => OpaqueStub.Value<Name23.Name24.Name6>();
                            internal Name23.Name24.Name6 Name21(global::Microsoft.CodeAnalysis.ISymbol value26, bool value7, bool value8, global::Microsoft.CodeAnalysis.SyntaxNode value27) => OpaqueStub.Value<Name23.Name24.Name6>();
                        }
                    }
                }
            }

            """";

        private const string Source1122 =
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
            namespace CanonicalCase_1122
            {
                internal static unsafe partial class Name19
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name20 = Name28(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name28(string value27, string value28, string value29, global::Microsoft.CodeAnalysis.DiagnosticSeverity value30 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value31 = default) { return default!; }
                }
                public unsafe partial class Name33 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value32) { }
                    private unsafe partial class Name34 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name26(
                        Name1 value1,
                        IOperation? value2)
                    {
                        if (value1.Name2 is null)   // <- MUST-NOT-FIRE here
                        {
                            if (value2 is not null
                                && Name3(value2.Type)
                                && !Name4(value2)
                                && Name5(value2) is Name6 value3)
                            {
                                Name7(
                                    value3,
                                    value1.Name8,
                                    "…1");
                            }

                            return;
                        }

                        if (value2 is null || Name9(value2)
                            || value2 is IDefaultValueOperation && Name3(value2.Type)
                            || value2 is IObjectCreationOperation value4 && Name3(value4.Type) && value4.Arguments.Length == 0)
                        {
                            Name10(value1);
                            Name6 value7 = Name6.Name11(
                                value1.Name2,
                                value1.Name8,
                                Name12.Name13,
                                value5: false,
                                value6: false);
                            value7.Name14 = value2 is not null && !Name9(value2)
                                && value2.Type is not INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T };
                            Name15[value1.Name2] = value7;
                            return;
                        }

                        if (Name4(value2))
                        {
                            return;
                        }

                        if (Name3(value2.Type)
                            && Name5(value2) is Name6 value8)
                        {
                            if (SymbolEqualityComparer.Default.Equals(
                                value8.Name16,
                                value1.Name2))
                            {
                                return;
                            }

                            Name10(value1);
                            if (Name17(
                                value8,
                                value1.Name8,
                                "…2"))
                            {
                                Name18(
                                    Name19.Name20,
                                    value1.Name8,
                                    value8.Name21,
                                    value1.Name2.Name);
                            }

                            Name15[value1.Name2] = value8.Name22(
                                value1.Name2,
                                value9: value1.Name2 is ILocalSymbol,
                                value10: Name23(value1.Name8, value1.Name2),
                                value1.Name8);
                            return;
                        }

                        if (Name3(Name24(value1.Name2)))
                        {
                            Name25(
                                value1,
                                value2.Syntax,
                                value11: value1.Name2 is ILocalSymbol,
                                value12: Name23(value2.Syntax, value1.Name2));
                        }
                    }
            // END_CITED
                        private readonly Name33.Name35 Name31 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name33.Name34.Name6> Name15 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name30 = default!;
                        private bool Name29;
                        private void Name25(Name33.Name34.Name1 value33, global::Microsoft.CodeAnalysis.SyntaxNode value34, bool value11, bool value12) { }
                        private void Name10(Name33.Name34.Name1 value35) { }
                        private Name33.Name34.Name6? Name5(global::Microsoft.CodeAnalysis.IOperation? value36) { return default!; }
                        private bool Name17(Name33.Name34.Name6 value37, global::Microsoft.CodeAnalysis.SyntaxNode value38, string value39) { return default!; }
                        private void Name7(Name33.Name34.Name6 value40, global::Microsoft.CodeAnalysis.SyntaxNode value41, string value42) { }
                        private static bool Name9(global::Microsoft.CodeAnalysis.IOperation value43) { return default!; }
                        private bool Name4(global::Microsoft.CodeAnalysis.IOperation value44) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ITypeSymbol? Name24(global::Microsoft.CodeAnalysis.ISymbol value45) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value46) { return default!; }
                        private bool Name23(global::Microsoft.CodeAnalysis.SyntaxNode value47, global::Microsoft.CodeAnalysis.ISymbol? value48) { return default!; }
                                private void Name18(DiagnosticDescriptor value13, SyntaxNode value14, params object[] value15) =>
                        Name27(value13, value14, value16: null, value15);
                                private void Name27(
                        DiagnosticDescriptor value17,
                        SyntaxNode value18,
                        string? value16,
                        params object[] value19)
                    {
                        if (Name29)
                        {
                            return;
                        }

                        string value20 = value17.Id + "…1" + value18.SpanStart + "…2" + string.Join("…3", value19);
                        if (!Name30.Add(value20))
                        {
                            return;
                        }

                        FileLinePositionSpan value21 = value18.GetLocation().GetLineSpan();
                        string value23 = value16
                            ?? string.Join("…4", value19.Select(value22 => value22?.ToString() ?? string.Empty));
                        string value25 = string.IsNullOrEmpty(value21.Path)
                            ? value18.SyntaxTree.FilePath is { Length: > 0 } value24 ? value24 : "…5"
                            : value21.Path;
                        ImmutableDictionary<string, string?> value26 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value17.Id)
                            .Add("…7", value23)
                            .Add("…8", value23)
                            .Add("…9", $"{value25}…10{value21.StartLinePosition.Line + 1}…11{value21.StartLinePosition.Character + 1}")
                            .Add("…12", value25)
                            .Add("…13", (value21.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value21.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value17.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value17.Id);
                        Name31.Name32(Diagnostic.Create(
                            value17,
                            value18.GetLocation(),
                            properties: value26,
                            messageArgs: value19));
                    }
                        private unsafe readonly partial struct Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name2 { get; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name8 { get; }
                        }
                        private enum Name12
                        {
                            Name13 = 0,
                            Name37 = 1,
                            Name38 = 2,
                            Name39 = 3,
                            Name40 = 4,
                        }
                        private enum Name36
                        {
                            Name41 = 0,
                            Name42 = 1,
                            Name43 = 2,
                        }
                        private unsafe partial class Name6
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name16 { get; set; }
                            internal bool Name14 { get; set; }
                            internal string Name21 { get; }
                            internal static Name33.Name34.Name6 Name11(global::Microsoft.CodeAnalysis.ISymbol value49, global::Microsoft.CodeAnalysis.SyntaxNode value50, Name33.Name34.Name12 value51, bool value5, bool value6, Name33.Name34.Name36 value52 = (Name33.Name34.Name36)0) { return default!; }
                            internal Name33.Name34.Name6 Name22(global::Microsoft.CodeAnalysis.ISymbol value53, bool value9, bool value10, global::Microsoft.CodeAnalysis.SyntaxNode value54) { return default!; }
                        }
                    }
                    private unsafe partial interface Name35
                    {
                        void Name32(global::Microsoft.CodeAnalysis.Diagnostic value55);
                    }
                }
            }

            """";

        private const string Source1123 =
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
            namespace CanonicalCase_1123
            {
                internal static unsafe partial class Name19
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name20 = Name28(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name28(string value27, string value28, string value29, global::Microsoft.CodeAnalysis.DiagnosticSeverity value30 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value31 = default) { return default!; }
                }
                public unsafe partial class Name33 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value32) { }
                    private unsafe partial class Name34 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name26(
                        Name1 value1,
                        IOperation? value2)
                    {
                        if (value1.Name2 is null)
                        {
                            if (value2 is not null
                                && Name3(value2.Type)
                                && !Name4(value2)
                                && Name5(value2) is Name6 value3)
                            {
                                Name7(
                                    value3,
                                    value1.Name8,
                                    "…1");
                            }

                            return;
                        }

                        if (value2 is null || Name9(value2)   // <- MUST-NOT-FIRE here
                            || value2 is IDefaultValueOperation && Name3(value2.Type)
                            || value2 is IObjectCreationOperation value4 && Name3(value4.Type) && value4.Arguments.Length == 0)
                        {
                            Name10(value1);
                            Name6 value7 = Name6.Name11(
                                value1.Name2,
                                value1.Name8,
                                Name12.Name13,
                                value5: false,
                                value6: false);
                            value7.Name14 = value2 is not null && !Name9(value2)
                                && value2.Type is not INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T };
                            Name15[value1.Name2] = value7;
                            return;
                        }

                        if (Name4(value2))
                        {
                            return;
                        }

                        if (Name3(value2.Type)
                            && Name5(value2) is Name6 value8)
                        {
                            if (SymbolEqualityComparer.Default.Equals(
                                value8.Name16,
                                value1.Name2))
                            {
                                return;
                            }

                            Name10(value1);
                            if (Name17(
                                value8,
                                value1.Name8,
                                "…2"))
                            {
                                Name18(
                                    Name19.Name20,
                                    value1.Name8,
                                    value8.Name21,
                                    value1.Name2.Name);
                            }

                            Name15[value1.Name2] = value8.Name22(
                                value1.Name2,
                                value9: value1.Name2 is ILocalSymbol,
                                value10: Name23(value1.Name8, value1.Name2),
                                value1.Name8);
                            return;
                        }

                        if (Name3(Name24(value1.Name2)))
                        {
                            Name25(
                                value1,
                                value2.Syntax,
                                value11: value1.Name2 is ILocalSymbol,
                                value12: Name23(value2.Syntax, value1.Name2));
                        }
                    }
            // END_CITED
                        private readonly Name33.Name35 Name31 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name33.Name34.Name6> Name15 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name30 = default!;
                        private bool Name29;
                        private void Name25(Name33.Name34.Name1 value33, global::Microsoft.CodeAnalysis.SyntaxNode value34, bool value11, bool value12) { }
                        private void Name10(Name33.Name34.Name1 value35) { }
                        private Name33.Name34.Name6? Name5(global::Microsoft.CodeAnalysis.IOperation? value36) { return default!; }
                        private bool Name17(Name33.Name34.Name6 value37, global::Microsoft.CodeAnalysis.SyntaxNode value38, string value39) { return default!; }
                        private void Name7(Name33.Name34.Name6 value40, global::Microsoft.CodeAnalysis.SyntaxNode value41, string value42) { }
                        private static bool Name9(global::Microsoft.CodeAnalysis.IOperation value43) { return default!; }
                        private bool Name4(global::Microsoft.CodeAnalysis.IOperation value44) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ITypeSymbol? Name24(global::Microsoft.CodeAnalysis.ISymbol value45) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value46) { return default!; }
                        private bool Name23(global::Microsoft.CodeAnalysis.SyntaxNode value47, global::Microsoft.CodeAnalysis.ISymbol? value48) { return default!; }
                                private void Name18(DiagnosticDescriptor value13, SyntaxNode value14, params object[] value15) =>
                        Name27(value13, value14, value16: null, value15);
                                private void Name27(
                        DiagnosticDescriptor value17,
                        SyntaxNode value18,
                        string? value16,
                        params object[] value19)
                    {
                        if (Name29)
                        {
                            return;
                        }

                        string value20 = value17.Id + "…1" + value18.SpanStart + "…2" + string.Join("…3", value19);
                        if (!Name30.Add(value20))
                        {
                            return;
                        }

                        FileLinePositionSpan value21 = value18.GetLocation().GetLineSpan();
                        string value23 = value16
                            ?? string.Join("…4", value19.Select(value22 => value22?.ToString() ?? string.Empty));
                        string value25 = string.IsNullOrEmpty(value21.Path)
                            ? value18.SyntaxTree.FilePath is { Length: > 0 } value24 ? value24 : "…5"
                            : value21.Path;
                        ImmutableDictionary<string, string?> value26 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value17.Id)
                            .Add("…7", value23)
                            .Add("…8", value23)
                            .Add("…9", $"{value25}…10{value21.StartLinePosition.Line + 1}…11{value21.StartLinePosition.Character + 1}")
                            .Add("…12", value25)
                            .Add("…13", (value21.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value21.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value17.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value17.Id);
                        Name31.Name32(Diagnostic.Create(
                            value17,
                            value18.GetLocation(),
                            properties: value26,
                            messageArgs: value19));
                    }
                        private unsafe readonly partial struct Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name2 { get; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name8 { get; }
                        }
                        private enum Name12
                        {
                            Name13 = 0,
                            Name37 = 1,
                            Name38 = 2,
                            Name39 = 3,
                            Name40 = 4,
                        }
                        private enum Name36
                        {
                            Name41 = 0,
                            Name42 = 1,
                            Name43 = 2,
                        }
                        private unsafe partial class Name6
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name16 { get; set; }
                            internal bool Name14 { get; set; }
                            internal string Name21 { get; }
                            internal static Name33.Name34.Name6 Name11(global::Microsoft.CodeAnalysis.ISymbol value49, global::Microsoft.CodeAnalysis.SyntaxNode value50, Name33.Name34.Name12 value51, bool value5, bool value6, Name33.Name34.Name36 value52 = (Name33.Name34.Name36)0) { return default!; }
                            internal Name33.Name34.Name6 Name22(global::Microsoft.CodeAnalysis.ISymbol value53, bool value9, bool value10, global::Microsoft.CodeAnalysis.SyntaxNode value54) { return default!; }
                        }
                    }
                    private unsafe partial interface Name35
                    {
                        void Name32(global::Microsoft.CodeAnalysis.Diagnostic value55);
                    }
                }
            }

            """";

        private const string Source1124 =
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
            namespace CanonicalCase_1124
            {
                internal static unsafe partial class Name19
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name20 = Name28(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name28(string value27, string value28, string value29, global::Microsoft.CodeAnalysis.DiagnosticSeverity value30 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value31 = default) { return new global::Microsoft.CodeAnalysis.DiagnosticDescriptor(value27, value28, value29, "…", value30, true); }
                }
                public unsafe partial class Name33 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value32) { }
                    private unsafe partial class Name34 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name26(
                        Name1 value1,
                        IOperation? value2)
                    {
                        if (value1.Name2 is null)
                        {
                            if (value2 is not null
                                && Name3(value2.Type)
                                && !Name4(value2)
                                && Name5(value2) is Name6 value3)
                            {
                                Name7(
                                    value3,
                                    value1.Name8,
                                    "…1");
                            }

                            return;
                        }

                        if (value2 is null || Name9(value2)
                            || value2 is IDefaultValueOperation && Name3(value2.Type)
                            || value2 is IObjectCreationOperation value4 && Name3(value4.Type) && value4.Arguments.Length == 0)
                        {
                            Name10(value1);
                            Name6 value7 = Name6.Name11(
                                value1.Name2,
                                value1.Name8,
                                Name12.Name13,
                                value5: false,
                                value6: false);
                            value7.Name14 = value2 is not null && !Name9(value2)
                                && value2.Type is not INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T };
                            Name15[value1.Name2] = value7;
                            return;
                        }

                        if (Name4(value2))   // <- MUST-NOT-FIRE here
                        {
                            return;
                        }

                        if (Name3(value2.Type)
                            && Name5(value2) is Name6 value8)
                        {
                            if (SymbolEqualityComparer.Default.Equals(
                                value8.Name16,
                                value1.Name2))
                            {
                                return;
                            }

                            Name10(value1);
                            if (Name17(
                                value8,
                                value1.Name8,
                                "…2"))
                            {
                                Name18(
                                    Name19.Name20,
                                    value1.Name8,
                                    value8.Name21,
                                    value1.Name2.Name);
                            }

                            Name15[value1.Name2] = value8.Name22(
                                value1.Name2,
                                value9: value1.Name2 is ILocalSymbol,
                                value10: Name23(value1.Name8, value1.Name2),
                                value1.Name8);
                            return;
                        }

                        if (Name3(Name24(value1.Name2)))
                        {
                            Name25(
                                value1,
                                value2.Syntax,
                                value11: value1.Name2 is ILocalSymbol,
                                value12: Name23(value2.Syntax, value1.Name2));
                        }
                    }
            // END_CITED
                        private readonly Name33.Name35 Name31 = new Name64();
                        private sealed class Name64 : Name33.Name35
                        {
                            internal readonly global::System.Collections.Generic.List<global::Microsoft.CodeAnalysis.Diagnostic> Name65 = new();
                            public void Name32(global::Microsoft.CodeAnalysis.Diagnostic value64) => Name65.Add(value64);
                        }
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name33.Name34.Name6> Name15 = new();
                        private readonly global::System.Collections.Generic.HashSet<string> Name30 = new();
                        private bool Name29;
                        private void Name25(Name33.Name34.Name1 value33, global::Microsoft.CodeAnalysis.SyntaxNode value34, bool value11, bool value12)
                        {
                            Name10(value33);
                            if (value33.Name2 is not null)
                            {
                                Name15[value33.Name2] = Name6.Name11(value33.Name2, value34, Name12.Name13, value11, value12);
                            }
                        }
                        private void Name10(Name33.Name34.Name1 value35)
                        {
                            if (value35.Name2 is null
                                || !Name15.TryGetValue(value35.Name2, out Name33.Name34.Name6? value66)
                                || !value66.Name67)
                            {
                                return;
                            }

                            Name18(Name19.Name20, value35.Name8, value66.Name21);
                        }
                        private Name33.Name34.Name6? Name5(global::Microsoft.CodeAnalysis.IOperation? value36)
                        {
                            if (value36 is null || !Name3(value36.Type))
                            {
                                return null;
                            }

                            global::Microsoft.CodeAnalysis.ISymbol? value68 = value36 switch
                            {
                                ILocalReferenceOperation value69 => value69.Local,
                                IParameterReferenceOperation value70 => value70.Parameter,
                                IFieldReferenceOperation value71 => value71.Field,
                                _ => null
                            };
                            if (value68 is null)
                            {
                                return null;
                            }

                            if (Name15.TryGetValue(value68, out Name33.Name34.Name6? value72))
                            {
                                return value72;
                            }

                            Name33.Name34.Name6 value73 = Name33.Name34.Name6.Name11(value68, value36.Syntax, Name12.Name13, value5: false, value6: false);
                            Name15.Add(value68, value73);
                            return value73;
                        }
                        private bool Name17(Name33.Name34.Name6 value37, global::Microsoft.CodeAnalysis.SyntaxNode value38, string value39)
                        {
                            if (value37.Name67)
                            {
                                return true;
                            }

                            Name18(Name19.Name20, value38, value37.Name21, value39);
                            return false;
                        }
                        private void Name7(Name33.Name34.Name6 value40, global::Microsoft.CodeAnalysis.SyntaxNode value41, string value42) =>
                            Name18(Name19.Name20, value41, value40.Name21, value42);
                        private static bool Name9(global::Microsoft.CodeAnalysis.IOperation value43) => value43.ConstantValue.HasValue && value43.ConstantValue.Value is null;
                        private bool Name4(global::Microsoft.CodeAnalysis.IOperation value44) =>
                            value44 is IInvocationOperation value56
                            && value56.Arguments.Any(value62 => value62.Parameter?.RefKind == RefKind.Ref
                                && SymbolEqualityComparer.Default.Equals(value62.Parameter.Type, value56.Type));
                        private readonly global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.SyntaxNode> Name60 = new();
                        public override void VisitInvocation(IInvocationOperation value57)
                        {
                            if (Name4(value57))
                            {
                                Name61(value57);
                                return;
                            }

                            base.VisitInvocation(value57);
                        }

                        private void Name61(IInvocationOperation value58)
                        {
                            IArgumentOperation? value59 = value58.Arguments.FirstOrDefault(value63 => value63.Parameter?.RefKind == RefKind.Ref);
                            if (value59 is null || !Name60.Add(value59.Value.Syntax))
                            {
                                Name18(Name19.Name20, value58.Syntax, value58.Syntax.ToString());
                            }
                        }
                        private static global::Microsoft.CodeAnalysis.ITypeSymbol? Name24(global::Microsoft.CodeAnalysis.ISymbol value45) =>
                            value45 switch
                            {
                                ILocalSymbol value74 => value74.Type,
                                IFieldSymbol value75 => value75.Type,
                                IParameterSymbol value76 => value76.Type,
                                IPropertySymbol value77 => value77.Type,
                                _ => null
                            };
                        private readonly global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ITypeSymbol> Name66 = new(global::Microsoft.CodeAnalysis.SymbolEqualityComparer.Default);
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value46) => value46 is not null && Name66.Contains(value46);
                        private bool Name23(global::Microsoft.CodeAnalysis.SyntaxNode value47, global::Microsoft.CodeAnalysis.ISymbol? value48) => value47.AncestorsAndSelf().OfType<UsingStatementSyntax>().Any();
                                private void Name18(DiagnosticDescriptor value13, SyntaxNode value14, params object[] value15) =>
                        Name27(value13, value14, value16: null, value15);
                                private void Name27(
                        DiagnosticDescriptor value17,
                        SyntaxNode value18,
                        string? value16,
                        params object[] value19)
                    {
                        if (Name29)
                        {
                            return;
                        }

                        string value20 = value17.Id + "…1" + value18.SpanStart + "…2" + string.Join("…3", value19);
                        if (!Name30.Add(value20))
                        {
                            return;
                        }

                        FileLinePositionSpan value21 = value18.GetLocation().GetLineSpan();
                        string value23 = value16
                            ?? string.Join("…4", value19.Select(value22 => value22?.ToString() ?? string.Empty));
                        string value25 = string.IsNullOrEmpty(value21.Path)
                            ? value18.SyntaxTree.FilePath is { Length: > 0 } value24 ? value24 : "…5"
                            : value21.Path;
                        ImmutableDictionary<string, string?> value26 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value17.Id)
                            .Add("…7", value23)
                            .Add("…8", value23)
                            .Add("…9", $"{value25}…10{value21.StartLinePosition.Line + 1}…11{value21.StartLinePosition.Character + 1}")
                            .Add("…12", value25)
                            .Add("…13", (value21.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value21.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value17.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value17.Id);
                        Name31.Name32(Diagnostic.Create(
                            value17,
                            value18.GetLocation(),
                            properties: value26,
                            messageArgs: value19));
                    }
                        private unsafe readonly partial struct Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name2 { get; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name8 { get; }
                        }
                        private enum Name12
                        {
                            Name13 = 0,
                            Name37 = 1,
                            Name38 = 2,
                            Name39 = 3,
                            Name40 = 4,
                        }
                        private enum Name36
                        {
                            Name41 = 0,
                            Name42 = 1,
                            Name43 = 2,
                        }
                        private unsafe partial class Name6
                        {
                            internal Name6(global::Microsoft.CodeAnalysis.ISymbol value55, global::Microsoft.CodeAnalysis.SyntaxNode value56, Name33.Name34.Name12 value57)
                            {
                                Name16 = value55;
                                Name21 = value55.ToDisplayString();
                            }

                            internal global::Microsoft.CodeAnalysis.ISymbol Name16 { get; set; }
                            internal bool Name14 { get; set; }
                            internal bool Name67 { get; set; } = true;
                            internal string Name21 { get; }
                            internal static Name33.Name34.Name6 Name11(global::Microsoft.CodeAnalysis.ISymbol value49, global::Microsoft.CodeAnalysis.SyntaxNode value50, Name33.Name34.Name12 value51, bool value5, bool value6, Name33.Name34.Name36 value52 = (Name33.Name34.Name36)0) => new Name33.Name34.Name6(value49, value50, value51);
                            internal Name33.Name34.Name6 Name22(global::Microsoft.CodeAnalysis.ISymbol value53, bool value9, bool value10, global::Microsoft.CodeAnalysis.SyntaxNode value54) => new Name33.Name34.Name6(value53, value54, Name33.Name34.Name12.Name13) { Name14 = Name14 };
                        }
                    }
                    private unsafe partial interface Name35
                    {
                        void Name32(global::Microsoft.CodeAnalysis.Diagnostic value55);
                    }
                }
            }

            """";

        private const string Source1125 =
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
            namespace CanonicalCase_1125
            {
                // A value from outside the analysed code (the approved opaque form, as in CC-1224 to CC-1226).
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                internal static unsafe partial class Name19
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name20 = Name28(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name28(string value27, string value28, string value29, global::Microsoft.CodeAnalysis.DiagnosticSeverity value30 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value31 = default) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.DiagnosticDescriptor>();
                }
                public unsafe partial class Name33 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value32) { }
                    private unsafe partial class Name34 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name26(
                        Name1 value1,
                        IOperation? value2)
                    {
                        if (value1.Name2 is null)
                        {
                            if (value2 is not null
                                && Name3(value2.Type)
                                && !Name4(value2)
                                && Name5(value2) is Name6 value3)
                            {
                                Name7(
                                    value3,
                                    value1.Name8,
                                    "…1");
                            }

                            return;
                        }

                        if (value2 is null || Name9(value2)
                            || value2 is IDefaultValueOperation && Name3(value2.Type)
                            || value2 is IObjectCreationOperation value4 && Name3(value4.Type) && value4.Arguments.Length == 0)
                        {
                            Name10(value1);
                            Name6 value7 = Name6.Name11(
                                value1.Name2,
                                value1.Name8,
                                Name12.Name13,
                                value5: false,
                                value6: false);
                            value7.Name14 = value2 is not null && !Name9(value2)
                                && value2.Type is not INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T };
                            Name15[value1.Name2] = value7;
                            return;
                        }

                        if (Name4(value2))
                        {
                            return;
                        }

                        if (Name3(value2.Type)
                            && Name5(value2) is Name6 value8)
                        {
                            if (SymbolEqualityComparer.Default.Equals(   // <- MUST-FIRE here
                                value8.Name16,
                                value1.Name2))
                            {
                                return;
                            }

                            Name10(value1);
                            if (Name17(
                                value8,
                                value1.Name8,
                                "…2"))
                            {
                                Name18(
                                    Name19.Name20,
                                    value1.Name8,
                                    value8.Name21,
                                    value1.Name2.Name);
                            }

                            Name15[value1.Name2] = value8.Name22(
                                value1.Name2,
                                value9: value1.Name2 is ILocalSymbol,
                                value10: Name23(value1.Name8, value1.Name2),
                                value1.Name8);
                            return;
                        }

                        if (Name3(Name24(value1.Name2)))
                        {
                            Name25(
                                value1,
                                value2.Syntax,
                                value11: value1.Name2 is ILocalSymbol,
                                value12: Name23(value2.Syntax, value1.Name2));
                        }
                    }
            // END_CITED
                        private readonly Name33.Name35 Name31 = OpaqueStub.Value<Name33.Name35>();
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name33.Name34.Name6> Name15 = OpaqueStub.Value<global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name33.Name34.Name6>>();
                        private readonly global::System.Collections.Generic.HashSet<string> Name30 = OpaqueStub.Value<global::System.Collections.Generic.HashSet<string>>();
                        private bool Name29;
                        private void Name25(Name33.Name34.Name1 value33, global::Microsoft.CodeAnalysis.SyntaxNode value34, bool value11, bool value12) { }
                        private void Name10(Name33.Name34.Name1 value35) { }
                        private Name33.Name34.Name6? Name5(global::Microsoft.CodeAnalysis.IOperation? value36) => OpaqueStub.Value<Name33.Name34.Name6?>();
                        private bool Name17(Name33.Name34.Name6 value37, global::Microsoft.CodeAnalysis.SyntaxNode value38, string value39) => OpaqueStub.Value<bool>();
                        private void Name7(Name33.Name34.Name6 value40, global::Microsoft.CodeAnalysis.SyntaxNode value41, string value42) { }
                        private static bool Name9(global::Microsoft.CodeAnalysis.IOperation value43) => OpaqueStub.Value<bool>();
                        private bool Name4(global::Microsoft.CodeAnalysis.IOperation value44) => OpaqueStub.Value<bool>();
                        private static global::Microsoft.CodeAnalysis.ITypeSymbol? Name24(global::Microsoft.CodeAnalysis.ISymbol value45) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.ITypeSymbol?>();
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value46) => OpaqueStub.Value<bool>();
                        private bool Name23(global::Microsoft.CodeAnalysis.SyntaxNode value47, global::Microsoft.CodeAnalysis.ISymbol? value48) => OpaqueStub.Value<bool>();
                                private void Name18(DiagnosticDescriptor value13, SyntaxNode value14, params object[] value15) =>
                        Name27(value13, value14, value16: null, value15);
                                private void Name27(
                        DiagnosticDescriptor value17,
                        SyntaxNode value18,
                        string? value16,
                        params object[] value19)
                    {
                        if (Name29)
                        {
                            return;
                        }

                        string value20 = value17.Id + "…1" + value18.SpanStart + "…2" + string.Join("…3", value19);
                        if (!Name30.Add(value20))
                        {
                            return;
                        }

                        FileLinePositionSpan value21 = value18.GetLocation().GetLineSpan();
                        string value23 = value16
                            ?? string.Join("…4", value19.Select(value22 => value22?.ToString() ?? string.Empty));
                        string value25 = string.IsNullOrEmpty(value21.Path)
                            ? value18.SyntaxTree.FilePath is { Length: > 0 } value24 ? value24 : "…5"
                            : value21.Path;
                        ImmutableDictionary<string, string?> value26 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value17.Id)
                            .Add("…7", value23)
                            .Add("…8", value23)
                            .Add("…9", $"{value25}…10{value21.StartLinePosition.Line + 1}…11{value21.StartLinePosition.Character + 1}")
                            .Add("…12", value25)
                            .Add("…13", (value21.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value21.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value17.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value17.Id);
                        Name31.Name32(Diagnostic.Create(
                            value17,
                            value18.GetLocation(),
                            properties: value26,
                            messageArgs: value19));
                    }
                        private unsafe readonly partial struct Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name2 { get; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name8 { get; }
                        }
                        private enum Name12
                        {
                            Name13 = 0,
                            Name37 = 1,
                            Name38 = 2,
                            Name39 = 3,
                            Name40 = 4,
                        }
                        private enum Name36
                        {
                            Name41 = 0,
                            Name42 = 1,
                            Name43 = 2,
                        }
                        private unsafe partial class Name6
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name16 { get; set; }
                            internal bool Name14 { get; set; }
                            internal string Name21 { get; }
                            internal static Name33.Name34.Name6 Name11(global::Microsoft.CodeAnalysis.ISymbol value49, global::Microsoft.CodeAnalysis.SyntaxNode value50, Name33.Name34.Name12 value51, bool value5, bool value6, Name33.Name34.Name36 value52 = (Name33.Name34.Name36)0) => OpaqueStub.Value<Name33.Name34.Name6>();
                            internal Name33.Name34.Name6 Name22(global::Microsoft.CodeAnalysis.ISymbol value53, bool value9, bool value10, global::Microsoft.CodeAnalysis.SyntaxNode value54) => OpaqueStub.Value<Name33.Name34.Name6>();
                        }
                    }
                    private unsafe partial interface Name35
                    {
                        void Name32(global::Microsoft.CodeAnalysis.Diagnostic value55);
                    }
                }
            }

            """";

        private const string Source1126 =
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
            namespace CanonicalCase_1126
            {
                public unsafe partial class Name10 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value5) { }
                    private unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name9(
                        Name1 value1,
                        SyntaxNode value2,
                        bool value3,
                        bool value4)
                    {
                        if (value1.Name2 is null)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        Name3(value1);
                        Name4[value1.Name2] = Name5.Name6(
                            value1.Name2,
                            value2,
                            Name7.Name8,
                            value3,
                            value4);
                    }
            // END_CITED
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name10.Name11.Name5> Name4 = new(global::Microsoft.CodeAnalysis.SymbolEqualityComparer.Default);
                        private void Name3(Name10.Name11.Name1 value6) { }
                        private void Name20(Name10.Name11.Name1 value13, global::Microsoft.CodeAnalysis.SyntaxNode value14)
                        {
                            if (value13.Name2 is not null)
                            {
                                Name9(value13, value14, true, false);
                            }
                        }
                        private void Name21(Name10.Name11.Name1 value15, global::Microsoft.CodeAnalysis.SyntaxNode value16)
                        {
                            if (value15.Name2 is null)
                            {
                                return;
                            }

                            Name9(value15, value16, false, false);
                        }
                        private void Name22(Name10.Name11.Name1 value17, global::Microsoft.CodeAnalysis.SyntaxNode value18, bool value19)
                        {
                            if (value17.Name2 is null)
                            {
                                return;
                            }

                            if (value19)
                            {
                                Name9(value17, value18, true, true);
                            }
                        }
                        private unsafe readonly partial struct Name1
                        {
                            internal Name1(global::Microsoft.CodeAnalysis.ISymbol? value20) { Name2 = value20; }
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name2 { get; }
                        }
                        private enum Name12
                        {
                            Name13 = 0,
                            Name14 = 1,
                            Name15 = 2,
                        }
                        private unsafe partial class Name5
                        {
                            internal static Name10.Name11.Name5 Name6(global::Microsoft.CodeAnalysis.ISymbol value7, global::Microsoft.CodeAnalysis.SyntaxNode value8, Name10.Name11.Name7 value9, bool value10, bool value11, Name10.Name11.Name12 value12 = (Name10.Name11.Name12)0) { return default!; }
                        }
                        private enum Name7
                        {
                            Name16 = 0,
                            Name8 = 1,
                            Name17 = 2,
                            Name18 = 3,
                            Name19 = 4,
                        }
                    }
                }
            }

            """";

        private const string Source1127 =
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
            namespace CanonicalCase_1127
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value3) { }
                    private sealed unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name10(Name1 value1)
                    {
                        if (value1.Name2 is null   // <- MUST-FIRE here
                            || !Name3.TryGetValue(
                                value1.Name2,
                                out Name4? value2)
                            || value2.Name5 != Name6.Name7)
                        {
                            return;
                        }

                        Name8(
                            value2,
                            value1.Name9);
                    }
            // END_CITED
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name11.Name12.Name4> Name3 = new(SymbolEqualityComparer.Default);
                        private readonly global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext Name22;
                        private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name23 = new("…1", "…2", "…3", "…4", DiagnosticSeverity.Error, isEnabledByDefault: true);
                        private void Name8(Name11.Name12.Name4 value4, global::Microsoft.CodeAnalysis.SyntaxNode value5) =>
                            Name22.ReportDiagnostic(Diagnostic.Create(Name23, value5.GetLocation(), value4.Symbol?.Name));
                        private void Name20(Name1 value20, IOperation value21)
                        {
                            if (value20.Name2 is null)
                            {
                                return;
                            }

                            if (Name3.TryGetValue(value20.Name2, out Name4? source))
                            {
                                if (SymbolEqualityComparer.Default.Equals(source.Symbol, value20.Name2))
                                {
                                    return;
                                }

                                Name10(value20);
                                Name3[value20.Name2] = new Name4 { Symbol = value20.Name2, Name5 = Name6.Name7 };
                                return;
                            }

                            Name21(value20, value21.Syntax);
                        }
                        private void Name21(Name1 value20, SyntaxNode value21)
                        {
                            if (value20.Name2 is null)
                            {
                                return;
                            }

                            Name10(value20);
                            Name3[value20.Name2] = new Name4 { Symbol = value20.Name2, Name5 = Name6.Name7 };
                        }
                        private unsafe readonly partial struct Name1
                        {
                            internal Name1(global::Microsoft.CodeAnalysis.ISymbol? symbol, global::Microsoft.CodeAnalysis.SyntaxNode syntax)
                            {
                                Name2 = symbol;
                                Name9 = syntax;
                            }
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name2 { get; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name9 { get; }
                        }
                        private unsafe partial class Name4
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Symbol { get; set; }
                            internal Name11.Name12.Name6 Name5 { get; set; }
                        }
                        private enum Name6
                        {
                            Name13 = 0,
                            Name7 = 1,
                            Name14 = 2,
                            Name15 = 3,
                            Name16 = 4,
                        }
                    }
                }
            }

            """";

        private const string Source1128 =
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
            namespace CanonicalCase_1128
            {
                public unsafe partial class Name5 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    private unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name4(
                        IOperation value1,
                        ISymbol value2,
                        Name1 value3)
                    {
                        if (value2 is not IFieldSymbol value4   // <- MUST-NOT-FIRE here
                            || !Name2(value4)
                            || !value1.Syntax.Ancestors().Any(value5 =>
                                value5 is AnonymousFunctionExpressionSyntax
                                    or LocalFunctionStatementSyntax))
                        {
                            return;
                        }

                        Name3(
                            value3,
                            value1.Syntax,
                            "…1");
                    }
            // END_CITED
                        private bool Name2(global::Microsoft.CodeAnalysis.IFieldSymbol value7) { return default!; }
                        private void Name3(Name5.Name6.Name1 value8, global::Microsoft.CodeAnalysis.SyntaxNode value9, string value10)
                        {
                            if (!Name40(value8, value9))
                            {
                                return;
                            }

                            Name41(Name42.Name43, value9, value10);
                        }
                        private bool Name40(Name5.Name6.Name1 value11, global::Microsoft.CodeAnalysis.SyntaxNode value12)
                        {
                            if (!value11.Name44)
                            {
                                Name41(Name42.Name43, value12, "…2");
                                return false;
                            }

                            return true;
                        }
                        private readonly global::System.Collections.Generic.HashSet<string> Name47 = new(global::System.StringComparer.Ordinal);
                        private bool Name46;
                        private readonly Name50 Name48 = default!;
                        private void Name41(global::Microsoft.CodeAnalysis.DiagnosticDescriptor value13, global::Microsoft.CodeAnalysis.SyntaxNode value14, params object[] value15) =>
                            Name45(value13, value14, value15);
                        private void Name45(global::Microsoft.CodeAnalysis.DiagnosticDescriptor value16, global::Microsoft.CodeAnalysis.SyntaxNode value17, params object[] value18)
                        {
                            if (Name46)
                            {
                                return;
                            }

                            string value19 = value16.Id + "…3" + value17.SpanStart + "…4" + string.Join("…5", value18);
                            if (!Name47.Add(value19))
                            {
                                return;
                            }

                            Name48.Name49(global::Microsoft.CodeAnalysis.Diagnostic.Create(value16, value17.GetLocation(), messageArgs: value18));
                        }
                        private unsafe partial interface Name50
                        {
                            void Name49(global::Microsoft.CodeAnalysis.Diagnostic value20);
                        }
                        private sealed class Name51 : Name50
                        {
                            private readonly OperationAnalysisContext Name52;
                            internal Name51(OperationAnalysisContext value21)
                            {
                                Name52 = value21;
                            }
                            public void Name49(global::Microsoft.CodeAnalysis.Diagnostic value22) => Name52.ReportDiagnostic(value22);
                        }
                        private unsafe partial class Name1
                        {
                            internal bool Name44;
                        }
                    }
                }
                internal static class Name42
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name43 = new("…1", "…2", "…3", "…4", global::Microsoft.CodeAnalysis.DiagnosticSeverity.Warning, true);
                }
            }

            """";

        private const string Source1129 =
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
            namespace CanonicalCase_1129
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name9 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name7(
                        IInvocationOperation value1)
                    {
                        IOperation value2 = value1;
                        while (true)
                        {
                            if (value2.Parent is IConversionOperation value3   // <- MUST-NOT-FIRE here
                                && value3.Operand == value2
                                && Name1(value3.Type))
                            {
                                value2 = value3;
                                continue;
                            }

                            if (value2.Parent is IParenthesizedOperation value4
                                && value4.Operand == value2
                                && Name1(value4.Type))
                            {
                                value2 = value4;
                                continue;
                            }

                            break;
                        }

                        IArgumentOperation? value5 =
                            Name2(value1, value2);
                        bool value7 = value5 is
                        {
                            Parameter: { RefKind: RefKind.None } value6
                        }
                            && (Name3(value6)
                                || Name4(value5));
                        if (!value7
                            && value2.Parent is IReturnOperation
                            {
                                ReturnedValue: { } value8
                            }
                            && value8 == value2)
                        {
                            value7 = Name1(
                                Name5(value1.Syntax));
                        }

                        return value7 || Name6(value1);
                    }
            // END_CITED
                        private global::Microsoft.CodeAnalysis.Operations.IArgumentOperation? Name2(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value10, global::Microsoft.CodeAnalysis.IOperation value11) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.IParameterSymbol value12) { return default!; }
                        private bool Name4(global::Microsoft.CodeAnalysis.Operations.IArgumentOperation value13) { return default!; }
                        private bool Name6(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value14) { return default!; }
                        private global::Microsoft.CodeAnalysis.ITypeSymbol? Name5(global::Microsoft.CodeAnalysis.SyntaxNode value15) { return default!; }
                        private bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value16) { return default!; }
                    }
                }
            }

            """";

        private const string Source1130 =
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
            namespace CanonicalCase_1130
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name9 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name7(
                        IInvocationOperation value1)
                    {
                        IOperation value2 = value1;
                        while (true)
                        {
                            if (value2.Parent is IConversionOperation value3
                                && value3.Operand == value2
                                && Name1(value3.Type))
                            {
                                value2 = value3;
                                continue;
                            }

                            if (value2.Parent is IParenthesizedOperation value4   // <- MUST-NOT-FIRE here
                                && value4.Operand == value2
                                && Name1(value4.Type))
                            {
                                value2 = value4;
                                continue;
                            }

                            break;
                        }

                        IArgumentOperation? value5 =
                            Name2(value1, value2);
                        bool value7 = value5 is
                        {
                            Parameter: { RefKind: RefKind.None } value6
                        }
                            && (Name3(value6)
                                || Name4(value5));
                        if (!value7
                            && value2.Parent is IReturnOperation
                            {
                                ReturnedValue: { } value8
                            }
                            && value8 == value2)
                        {
                            value7 = Name1(
                                Name5(value1.Syntax));
                        }

                        return value7 || Name6(value1);
                    }
            // END_CITED
                        private global::Microsoft.CodeAnalysis.Operations.IArgumentOperation? Name2(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value10, global::Microsoft.CodeAnalysis.IOperation value11) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.IParameterSymbol value12) { return default!; }
                        private bool Name4(global::Microsoft.CodeAnalysis.Operations.IArgumentOperation value13) { return default!; }
                        private bool Name6(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value14) { return default!; }
                        private global::Microsoft.CodeAnalysis.ITypeSymbol? Name5(global::Microsoft.CodeAnalysis.SyntaxNode value15) { return default!; }
                        private bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value16) { return default!; }
                    }
                }
            }

            """";

        private const string Source1131 =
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
            namespace CanonicalCase_1131
            {
                public unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    private unsafe partial class Name4 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private IInvocationOperation? Name2(
                        IOperation value1)
                    {
                        IOperation value2 = value1;
                        while (true)
                        {
                            if (value2 is IConversionOperation value3   // <- MUST-NOT-FIRE here
                                && Name1(value3.Type))
                            {
                                value2 = value3.Operand;
                                continue;
                            }

                            if (value2 is IParenthesizedOperation value4
                                && Name1(value4.Type))
                            {
                                value2 = value4.Operand;
                                continue;
                            }

                            break;
                        }

                        return value2 is IInvocationOperation value5
                            && Name1(value5.Type)
                                ? value5
                                : null;
                    }
            // END_CITED
                        private bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value7) { return default!; }
                    }
                }
            }

            """";

        private const string Source1132 =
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
            namespace CanonicalCase_1132
            {
                public unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    private unsafe partial class Name4 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private IInvocationOperation? Name2(
                        IOperation value1)
                    {
                        IOperation value2 = value1;
                        while (true)
                        {
                            if (value2 is IConversionOperation value3
                                && Name1(value3.Type))
                            {
                                value2 = value3.Operand;
                                continue;
                            }

                            if (value2 is IParenthesizedOperation value4   // <- MUST-NOT-FIRE here
                                && Name1(value4.Type))
                            {
                                value2 = value4.Operand;
                                continue;
                            }

                            break;
                        }

                        return value2 is IInvocationOperation value5
                            && Name1(value5.Type)
                                ? value5
                                : null;
                    }
            // END_CITED
                        private bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value7) { return default!; }
                    }
                }
            }

            """";

        private const string Source1133 =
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
            namespace CanonicalCase_1133
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value10) { }
                    private unsafe partial interface Name10
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name2 { get; }
                        global::System.Threading.CancellationToken Name4 { get; }
                    }
                    private unsafe partial class Name9 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name7(
                        IInvocationOperation value1)
                    {
                        SemanticModel value2 = Name1.Name2.GetSemanticModel(
                            value1.Syntax.SyntaxTree);
                        foreach (IArgumentOperation value3 in value1.Arguments)
                        {
                            AnonymousFunctionExpressionSyntax[] value4 = value3.Value.Syntax
                                .DescendantNodesAndSelf()
                                .OfType<AnonymousFunctionExpressionSyntax>()
                                .ToArray();
                            if (value4.Length != 0)
                            {
                                Name3(value4[0]);
                            }

                            foreach (AnonymousFunctionExpressionSyntax value5 in value4)
                            {
                                if (value2.GetOperation(   // <- MUST-FIRE here
                                    value5,
                                    Name1.Name4) is not IAnonymousFunctionOperation value6)
                                {
                                    continue;
                                }

                                IParameterSymbol[] value8 = value6.Symbol.Parameters
                                    .Where(value7 => Name5(value7.Type))
                                    .ToArray();
                                if (value8.Length == 0)
                                {
                                    continue;
                                }

                                Name6 value9 = new(
                                    this,
                                    value8);
                                value9.Visit(value6.Body);
                            }
                        }
                    }
            // END_CITED
                        private readonly Name8.Name10 Name1 = default!;
                        private void Name3(global::Microsoft.CodeAnalysis.CSharp.Syntax.AnonymousFunctionExpressionSyntax value11) { }
                        private bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value12) => OpaqueStub.Value<bool>();
                        private unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                        {
                            internal Name6(Name8.Name9 value13, global::Microsoft.CodeAnalysis.IParameterSymbol[] value14) { }
                        }
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source1134 =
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
            namespace CanonicalCase_1134
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value10) { }
                    private unsafe partial interface Name10
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name2 { get; }
                        global::System.Threading.CancellationToken Name4 { get; }
                    }
                    private sealed unsafe partial class Name9 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name7(
                        IInvocationOperation value1)
                    {
                        SemanticModel value2 = Name1.Name2.GetSemanticModel(
                            value1.Syntax.SyntaxTree);
                        foreach (IArgumentOperation value3 in value1.Arguments)
                        {
                            AnonymousFunctionExpressionSyntax[] value4 = value3.Value.Syntax
                                .DescendantNodesAndSelf()
                                .OfType<AnonymousFunctionExpressionSyntax>()
                                .ToArray();
                            if (value4.Length != 0)
                            {
                                Name3(value4[0]);
                            }

                            foreach (AnonymousFunctionExpressionSyntax value5 in value4)
                            {
                                if (value2.GetOperation(
                                    value5,
                                    Name1.Name4) is not IAnonymousFunctionOperation value6)
                                {
                                    continue;
                                }

                                IParameterSymbol[] value8 = value6.Symbol.Parameters
                                    .Where(value7 => Name5(value7.Type))
                                    .ToArray();
                                if (value8.Length == 0)   // <- MUST-FIRE here
                                {
                                    continue;
                                }

                                Name6 value9 = new(
                                    this,
                                    value8);
                                value9.Visit(value6.Body);
                            }
                        }
                    }
            // END_CITED
                        private readonly Name8.Name10 Name1 = default!;
                        private readonly INamedTypeSymbol? Name20 = default!;
                        private void Name3(global::Microsoft.CodeAnalysis.CSharp.Syntax.AnonymousFunctionExpressionSyntax value11) { }
                        private void Name21(SyntaxNode value20, string value21) { }
                        private bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value12) =>
                            value12 is not null && Name20 is not null && SymbolEqualityComparer.Default.Equals(value12.OriginalDefinition, Name20);
                        private static IParameterReferenceOperation? Name22(IOperation? value20, IReadOnlyCollection<IParameterSymbol> value21) =>
                            value20?.DescendantsAndSelf().OfType<IParameterReferenceOperation>()
                                .FirstOrDefault(r => value21.Any(p => SymbolEqualityComparer.Default.Equals(p, r.Parameter)));
                        private bool Name23(IOperation? value20, IReadOnlyCollection<IParameterSymbol> value21) =>
                            value20 is not null && Name24(value20.Type) && Name22(value20, value21) is not null;
                        private bool Name24(ITypeSymbol? value20)
                        {
                            if (Name5(value20))
                                return true;
                            if (value20 is not INamedTypeSymbol value21)
                                return value20?.TypeKind == TypeKind.Pointer;
                            string value22 = value21.OriginalDefinition.ToDisplayString();
                            return value22 is "System.Span<T>" or "System.ReadOnlySpan<T>";
                        }
                        private sealed unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                        {
                            private readonly Name8.Name9 Name25;
                            private readonly global::Microsoft.CodeAnalysis.IParameterSymbol[] Name26;
                            internal Name6(Name8.Name9 value13, global::Microsoft.CodeAnalysis.IParameterSymbol[] value14)
                            {
                                Name25 = value13;
                                Name26 = value14;
                            }
                            public override void VisitReturn(IReturnOperation operation)
                            {
                                if (Name25.Name23(operation.ReturnedValue, Name26))
                                    Name25.Name21(operation.Syntax, Name27(operation.ReturnedValue));
                                base.VisitReturn(operation);
                            }
                            public override void VisitSimpleAssignment(ISimpleAssignmentOperation operation)
                            {
                                if (Name25.Name23(operation.Value, Name26)
                                    && operation.Target is IFieldReferenceOperation or IPropertyReferenceOperation or IArrayElementReferenceOperation)
                                    Name25.Name21(operation.Syntax, Name27(operation.Value));
                                base.VisitSimpleAssignment(operation);
                            }
                            public override void VisitArgument(IArgumentOperation operation)
                            {
                                if (Name25.Name23(operation.Value, Name26) && operation.Parameter?.ScopedKind == ScopedKind.None)
                                    Name25.Name21(operation.Syntax, Name27(operation.Value));
                                base.VisitArgument(operation);
                            }
                            public override void VisitAnonymousFunction(IAnonymousFunctionOperation operation)
                            {
                                IParameterReferenceOperation? value20 = Name22(operation.Body, Name26);
                                if (value20 is not null)
                                {
                                    Name25.Name21(operation.Syntax, value20.Parameter.Name);
                                    return;
                                }
                                base.VisitAnonymousFunction(operation);
                            }
                            private string Name27(IOperation? value20) => Name22(value20, Name26)?.Parameter.Name ?? "…";
                        }
                    }
                }
            }

            """";

        private const string Source1135 =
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
            namespace CanonicalCase_1135
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value25) { }
                    private unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name4(
                        AnonymousFunctionExpressionSyntax value1)
                    {
                        string[] value7 = value1 switch
                        {
                            SimpleLambdaExpressionSyntax value2 =>
                                [value2.Parameter.Identifier.ValueText],
                            ParenthesizedLambdaExpressionSyntax value3 =>
                                value3.ParameterList.Parameters
                                    .Select(value4 => value4.Identifier.ValueText)
                                    .ToArray(),
                            AnonymousMethodExpressionSyntax value5 =>
                                value5.ParameterList?.Parameters
                                    .Select(value6 => value6.Identifier.ValueText)
                                    .ToArray()
                                ?? [],
                            _ => []
                        };
                        if (value7.Length == 0)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        foreach (AnonymousFunctionExpressionSyntax value8 in value1
                            .DescendantNodes()
                            .OfType<AnonymousFunctionExpressionSyntax>())
                        {
                            IdentifierNameSyntax? value10 = value8
                                .DescendantNodes()
                                .OfType<IdentifierNameSyntax>()
                                .FirstOrDefault(value9 => value7.Contains(
                                    value9.Identifier.ValueText,
                                    StringComparer.Ordinal));
                            if (value10 is null)
                            {
                                continue;
                            }

                            Name1(
                                Name2.Name3,
                                value8,
                                value10.Identifier.ValueText,
                                "…1");
                        }
                    }
            // END_CITED

                    private void Name14(IInvocationOperation value17)
                    {
                        foreach (IArgumentOperation value18 in value17.Arguments)
                        {
                            AnonymousFunctionExpressionSyntax[] value19 = value18.Value.Syntax
                                .DescendantNodesAndSelf()
                                .OfType<AnonymousFunctionExpressionSyntax>()
                                .ToArray();
                            if (value19.Length != 0)
                            {
                                Name4(value19[0]);
                            }
                        }
                    }
                        private readonly Name11.Name13 Name9 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name8 = default!;
                        private bool Name7;
                                private void Name1(DiagnosticDescriptor value11, SyntaxNode value12, params object[] value13) =>
                        Name5(value11, value12, value14: null, value13);
                                private void Name5(
                        DiagnosticDescriptor value15,
                        SyntaxNode value16,
                        string? value14,
                        params object[] value17)
                    {
                        if (Name7)
                        {
                            return;
                        }

                        string value18 = value15.Id + "…1" + value16.SpanStart + "…2" + string.Join("…3", value17);
                        if (!Name8.Add(value18))
                        {
                            return;
                        }

                        FileLinePositionSpan value19 = value16.GetLocation().GetLineSpan();
                        string value21 = value14
                            ?? string.Join("…4", value17.Select(value20 => value20?.ToString() ?? string.Empty));
                        string value23 = string.IsNullOrEmpty(value19.Path)
                            ? value16.SyntaxTree.FilePath is { Length: > 0 } value22 ? value22 : "…5"
                            : value19.Path;
                        ImmutableDictionary<string, string?> value24 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value15.Id)
                            .Add("…7", value21)
                            .Add("…8", value21)
                            .Add("…9", $"{value23}…10{value19.StartLinePosition.Line + 1}…11{value19.StartLinePosition.Character + 1}")
                            .Add("…12", value23)
                            .Add("…13", (value19.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value19.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value15.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value15.Id);
                        Name9.Name10(Diagnostic.Create(
                            value15,
                            value16.GetLocation(),
                            properties: value24,
                            messageArgs: value17));
                    }
                    }
                    private unsafe partial interface Name13
                    {
                        void Name10(global::Microsoft.CodeAnalysis.Diagnostic value26);
                    }
                }
                internal static unsafe partial class Name2
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name3 = Name6(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name6(string value27, string value28, string value29, global::Microsoft.CodeAnalysis.DiagnosticSeverity value30 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value31 = default) { return default!; }
                }
            }

            """";

        private const string Source1136 =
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
            namespace CanonicalCase_1136
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value25) { }
                    private unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name4(
                        AnonymousFunctionExpressionSyntax value1)
                    {
                        string[] value7 = value1 switch
                        {
                            SimpleLambdaExpressionSyntax value2 =>
                                [value2.Parameter.Identifier.ValueText],
                            ParenthesizedLambdaExpressionSyntax value3 =>
                                value3.ParameterList.Parameters
                                    .Select(value4 => value4.Identifier.ValueText)
                                    .ToArray(),
                            AnonymousMethodExpressionSyntax value5 =>
                                value5.ParameterList?.Parameters
                                    .Select(value6 => value6.Identifier.ValueText)
                                    .ToArray()
                                ?? [],
                            _ => []
                        };
                        if (value7.Length == 0)
                        {
                            return;
                        }

                        foreach (AnonymousFunctionExpressionSyntax value8 in value1
                            .DescendantNodes()
                            .OfType<AnonymousFunctionExpressionSyntax>())
                        {
                            IdentifierNameSyntax? value10 = value8
                                .DescendantNodes()
                                .OfType<IdentifierNameSyntax>()
                                .FirstOrDefault(value9 => value7.Contains(
                                    value9.Identifier.ValueText,
                                    StringComparer.Ordinal));
                            if (value10 is null)   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            Name1(
                                Name2.Name3,
                                value8,
                                value10.Identifier.ValueText,
                                "…1");
                        }
                    }
            // END_CITED
                        private readonly Name11.Name13 Name9 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name8 = default!;
                        private bool Name7;
                                private void Name1(DiagnosticDescriptor value11, SyntaxNode value12, params object[] value13) =>
                        Name5(value11, value12, value14: null, value13);
                                private void Name5(
                        DiagnosticDescriptor value15,
                        SyntaxNode value16,
                        string? value14,
                        params object[] value17)
                    {
                        if (Name7)
                        {
                            return;
                        }

                        string value18 = value15.Id + "…1" + value16.SpanStart + "…2" + string.Join("…3", value17);
                        if (!Name8.Add(value18))
                        {
                            return;
                        }

                        FileLinePositionSpan value19 = value16.GetLocation().GetLineSpan();
                        string value21 = value14
                            ?? string.Join("…4", value17.Select(value20 => value20?.ToString() ?? string.Empty));
                        string value23 = string.IsNullOrEmpty(value19.Path)
                            ? value16.SyntaxTree.FilePath is { Length: > 0 } value22 ? value22 : "…5"
                            : value19.Path;
                        ImmutableDictionary<string, string?> value24 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value15.Id)
                            .Add("…7", value21)
                            .Add("…8", value21)
                            .Add("…9", $"{value23}…10{value19.StartLinePosition.Line + 1}…11{value19.StartLinePosition.Character + 1}")
                            .Add("…12", value23)
                            .Add("…13", (value19.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value19.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value15.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value15.Id);
                        Name9.Name10(Diagnostic.Create(
                            value15,
                            value16.GetLocation(),
                            properties: value24,
                            messageArgs: value17));
                    }
                    }
                    private unsafe partial interface Name13
                    {
                        void Name10(global::Microsoft.CodeAnalysis.Diagnostic value26);
                    }
                    private sealed class Name14 : Name13
                    {
                        private readonly OperationBlockAnalysisContext Name15;
                        internal Name14(OperationBlockAnalysisContext value32)
                        {
                            Name15 = value32;
                        }
                        public void Name10(global::Microsoft.CodeAnalysis.Diagnostic value33) => Name15.ReportDiagnostic(value33);
                    }
                }
                internal static unsafe partial class Name2
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name3 = Name6(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name6(string value27, string value28, string value29, global::Microsoft.CodeAnalysis.DiagnosticSeverity value30 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value31 = default) { return default!; }
                }
            }

            """";

        private const string Source1137 =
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
            namespace CanonicalCase_1137
            {
                // A value from outside the analysed code (the approved opaque form, as in CC-1224 to CC-1226).
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                internal static unsafe partial class Name16
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name18 = Name39(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name19 = Name39(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name17 = Name39(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name35 = Name39(
                    "…1",
                    "…2",
                    "…3",
                    DiagnosticSeverity.Warning);
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name39(string value22, string value23, string value24, global::Microsoft.CodeAnalysis.DiagnosticSeverity value25 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value26 = default) { return default!; }
                }
                public unsafe partial class Name44 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value27) { }
                    private unsafe partial class Name45 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name37(IInvocationOperation value1)
                    {
                        IOperation? value2 = Name1(value1.Instance);
                        Name2? value3 = value2 is null && value1.TargetMethod.IsStatic && Name3(value1.TargetMethod.ContainingType)
                            ? Name4(value1.TargetMethod.ContainingType, value1.Syntax)
                            : Name5(value2);
                        if (value3 is null || !Name6(value3, value1.Syntax, value1.TargetMethod.Name))   // <- MUST-FIRE here
                        {
                            return;
                        }

                        Name7 value4 = Name8(value1);
                        bool value5 = Name9(value1.TargetMethod) is "…1" or "…2";
                        if (value4.Name10 is null
                            && !value5
                            && (((value3.Name11 || value3.Name12) && Name13(value1))
                                || (value3.Name12 && Name14(value1))))
                        {
                            
                            return;
                        }

                        if (value4.Name10 is not ILocalSymbol)
                        {
                            Name15(
                                value5
                                    ? Name16.Name17
                                    : value3.Name12
                                        ? Name16.Name18
                                        : Name16.Name19,
                                value1.Syntax,
                                value5 ? value1.TargetMethod.Name : Name20(value1),
                                value5 ? "…3" : value4.Name10?.Name ?? Name21(value1));
                            return;
                        }

                        if (value3.Name12 && value3.Name22 is TextSpan value6 && !value6.Contains(value4.Name23.Span.Start))
                        {
                            Name15(
                                Name16.Name18,
                                value4.Name23,
                                Name20(value1),
                                value4.Name10.Name);
                            return;
                        }

                        Name24(value4.Name10, value1.Syntax);
                        Name25 value7 = new(
                            value4.Name10,
                            value3,
                            value3.Name26,
                            Name27(value1.Syntax, value4.Name10),
                            value1.Syntax);
                        value7.Name28 = value3.Name29;
                        if (value5)
                        {
                            if (!value3.Name30
                                || !Name31(value1.Syntax, value4.Name10))
                            {
                                Name15(
                                    Name16.Name17,
                                    value1.Syntax,
                                    value3.Name30
                                        ? value1.TargetMethod.Name
                                        : value1.TargetMethod.Name + "…4");
                            }
                            else
                            {
                                value7.Name32 = true;
                                value3.Name33 = false;
                                value3.Name34 = true;
                            }
                        }
                        else if (value3.Name30
                            && Name31(value1.Syntax, value4.Name10)
                            && Name9(value1.TargetMethod) is "…5" or "…6" or "…7")
                        {
                            Name15(
                                Name16.Name35,
                                value1.Syntax,
                                value1.TargetMethod.Name);
                        }
                        Name36[value4.Name10] = value7;
                    }
            // END_CITED
                        private readonly Name44.Name46 Name42 = OpaqueStub.Value<Name44.Name46>();
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name44.Name45.Name25> Name36 = OpaqueStub.Value<global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name44.Name45.Name25>>();
                        private readonly global::System.Collections.Generic.HashSet<string> Name41 = OpaqueStub.Value<global::System.Collections.Generic.HashSet<string>>();
                        private bool Name40;
                        private void Name24(global::Microsoft.CodeAnalysis.ISymbol value28, global::Microsoft.CodeAnalysis.SyntaxNode value29) { }
                        private bool Name6(Name44.Name45.Name2 value30, global::Microsoft.CodeAnalysis.SyntaxNode value31, string value32) => OpaqueStub.Value<bool>();
                        private Name44.Name45.Name2? Name5(global::Microsoft.CodeAnalysis.IOperation? value33) => OpaqueStub.Value<Name44.Name45.Name2?>();
                        private Name44.Name45.Name2 Name4(global::Microsoft.CodeAnalysis.INamedTypeSymbol value34, global::Microsoft.CodeAnalysis.SyntaxNode value35) => OpaqueStub.Value<Name44.Name45.Name2>();
                        private static bool Name13(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value36) { return default!; }
                        private string Name9(global::Microsoft.CodeAnalysis.IMethodSymbol value37) => OpaqueStub.Value<string>();
                        private static bool Name14(global::Microsoft.CodeAnalysis.IOperation value38) { return default!; }
                        private static string Name20(global::Microsoft.CodeAnalysis.IOperation value39) { return default!; }
                        private static string Name21(global::Microsoft.CodeAnalysis.IOperation value40) { return default!; }
                        private static Name44.Name45.Name7 Name8(global::Microsoft.CodeAnalysis.IOperation value41) => OpaqueStub.Value<Name44.Name45.Name7>();
                        private static global::Microsoft.CodeAnalysis.IOperation? Name1(global::Microsoft.CodeAnalysis.IOperation? value42) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value43) => OpaqueStub.Value<bool>();
                        private bool Name27(global::Microsoft.CodeAnalysis.SyntaxNode value44, global::Microsoft.CodeAnalysis.ISymbol? value45) { return default!; }
                        private static bool Name31(global::Microsoft.CodeAnalysis.SyntaxNode value46, global::Microsoft.CodeAnalysis.ISymbol? value47) { return default!; }
                                private void Name15(DiagnosticDescriptor value8, SyntaxNode value9, params object[] value10) =>
                        Name38(value8, value9, value11: null, value10);
                                private void Name38(
                        DiagnosticDescriptor value12,
                        SyntaxNode value13,
                        string? value11,
                        params object[] value14)
                    {
                        if (Name40)
                        {
                            return;
                        }

                        string value15 = value12.Id + "…1" + value13.SpanStart + "…2" + string.Join("…3", value14);
                        if (!Name41.Add(value15))
                        {
                            return;
                        }

                        FileLinePositionSpan value16 = value13.GetLocation().GetLineSpan();
                        string value18 = value11
                            ?? string.Join("…4", value14.Select(value17 => value17?.ToString() ?? string.Empty));
                        string value20 = string.IsNullOrEmpty(value16.Path)
                            ? value13.SyntaxTree.FilePath is { Length: > 0 } value19 ? value19 : "…5"
                            : value16.Path;
                        ImmutableDictionary<string, string?> value21 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value12.Id)
                            .Add("…7", value18)
                            .Add("…8", value18)
                            .Add("…9", $"{value20}…10{value16.StartLinePosition.Line + 1}…11{value16.StartLinePosition.Character + 1}")
                            .Add("…12", value20)
                            .Add("…13", (value16.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value16.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value12.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value12.Id);
                        Name42.Name43(Diagnostic.Create(
                            value12,
                            value13.GetLocation(),
                            properties: value21,
                            messageArgs: value14));
                    }
                        private unsafe partial class Name2
                        {
                            internal bool Name12 { get; }
                            internal bool Name11 { get; }
                            internal bool Name30 { get; set; }
                            internal bool Name34 { get; set; }
                            internal bool Name33 { get; set; }
                            internal int Name26 { get; set; }
                            internal Name44.Name45.Name47 Name29 { get; set; }
                            internal global::Microsoft.CodeAnalysis.Text.TextSpan? Name22 { get; }
                        }
                        private unsafe partial class Name25
                        {
                            internal Name25(global::Microsoft.CodeAnalysis.ISymbol? value48, Name44.Name45.Name2 value49, int value50, bool value51, global::Microsoft.CodeAnalysis.SyntaxNode value52) { }
                            internal bool Name32 { get; set; }
                            internal Name44.Name45.Name47 Name28 { get; set; }
                        }
                        private enum Name47
                        {
                            Name48 = 0,
                            Name49 = 1,
                            Name50 = 2,
                        }
                        private unsafe readonly partial struct Name7
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name10 => OpaqueStub.Value<global::Microsoft.CodeAnalysis.ISymbol?>();
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name23 => OpaqueStub.Value<global::Microsoft.CodeAnalysis.SyntaxNode>();
                        }
                    }
                    private unsafe partial interface Name46
                    {
                        void Name43(global::Microsoft.CodeAnalysis.Diagnostic value53);
                    }
                }
            }

            """";

        private const string Source1138 =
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
            namespace CanonicalCase_1138
            {
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                internal static unsafe partial class Name16
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name18 = Name39(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name19 = Name39(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name17 = Name39(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name35 = Name39(
                    "…1",
                    "…2",
                    "…3",
                    DiagnosticSeverity.Warning);
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name39(string value22, string value23, string value24, global::Microsoft.CodeAnalysis.DiagnosticSeverity value25 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value26 = default) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.DiagnosticDescriptor>();
                }
                public unsafe partial class Name44 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value27) { }
                    private unsafe partial class Name45 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name37(IInvocationOperation value1)
                    {
                        IOperation? value2 = Name1(value1.Instance);
                        Name2? value3 = value2 is null && value1.TargetMethod.IsStatic && Name3(value1.TargetMethod.ContainingType)
                            ? Name4(value1.TargetMethod.ContainingType, value1.Syntax)
                            : Name5(value2);
                        if (value3 is null || !Name6(value3, value1.Syntax, value1.TargetMethod.Name))
                        {
                            return;
                        }

                        Name7 value4 = Name8(value1);
                        bool value5 = Name9(value1.TargetMethod) is "…1" or "…2";
                        if (value4.Name10 is null   // <- MUST-FIRE here
                            && !value5
                            && (((value3.Name11 || value3.Name12) && Name13(value1))
                                || (value3.Name12 && Name14(value1))))
                        {
                            
                            return;
                        }

                        if (value4.Name10 is not ILocalSymbol)
                        {
                            Name15(
                                value5
                                    ? Name16.Name17
                                    : value3.Name12
                                        ? Name16.Name18
                                        : Name16.Name19,
                                value1.Syntax,
                                value5 ? value1.TargetMethod.Name : Name20(value1),
                                value5 ? "…3" : value4.Name10?.Name ?? Name21(value1));
                            return;
                        }

                        if (value3.Name12 && value3.Name22 is TextSpan value6 && !value6.Contains(value4.Name23.Span.Start))
                        {
                            Name15(
                                Name16.Name18,
                                value4.Name23,
                                Name20(value1),
                                value4.Name10.Name);
                            return;
                        }

                        Name24(value4.Name10, value1.Syntax);
                        Name25 value7 = new(
                            value4.Name10,
                            value3,
                            value3.Name26,
                            Name27(value1.Syntax, value4.Name10),
                            value1.Syntax);
                        value7.Name28 = value3.Name29;
                        if (value5)
                        {
                            if (!value3.Name30
                                || !Name31(value1.Syntax, value4.Name10))
                            {
                                Name15(
                                    Name16.Name17,
                                    value1.Syntax,
                                    value3.Name30
                                        ? value1.TargetMethod.Name
                                        : value1.TargetMethod.Name + "…4");
                            }
                            else
                            {
                                value7.Name32 = true;
                                value3.Name33 = false;
                                value3.Name34 = true;
                            }
                        }
                        else if (value3.Name30
                            && Name31(value1.Syntax, value4.Name10)
                            && Name9(value1.TargetMethod) is "…5" or "…6" or "…7")
                        {
                            Name15(
                                Name16.Name35,
                                value1.Syntax,
                                value1.TargetMethod.Name);
                        }
                        Name36[value4.Name10] = value7;
                    }
            // END_CITED
                        private readonly Name44.Name46 Name42 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name44.Name45.Name25> Name36 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name41 = default!;
                        private bool Name40;
                        private void Name24(global::Microsoft.CodeAnalysis.ISymbol value28, global::Microsoft.CodeAnalysis.SyntaxNode value29) { }
                        private bool Name6(Name44.Name45.Name2 value30, global::Microsoft.CodeAnalysis.SyntaxNode value31, string value32) => OpaqueStub.Value<bool>();
                        private Name44.Name45.Name2? Name5(global::Microsoft.CodeAnalysis.IOperation? value33) => OpaqueStub.Value<Name44.Name45.Name2?>();
                        private Name44.Name45.Name2 Name4(global::Microsoft.CodeAnalysis.INamedTypeSymbol value34, global::Microsoft.CodeAnalysis.SyntaxNode value35) => OpaqueStub.Value<Name44.Name45.Name2>();
                        private static bool Name13(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value36) => OpaqueStub.Value<bool>();
                        private string Name9(global::Microsoft.CodeAnalysis.IMethodSymbol value37) => OpaqueStub.Value<string>();
                        private static bool Name14(global::Microsoft.CodeAnalysis.IOperation value38) => OpaqueStub.Value<bool>();
                        private static string Name20(global::Microsoft.CodeAnalysis.IOperation value39) => OpaqueStub.Value<string>();
                        private static string Name21(global::Microsoft.CodeAnalysis.IOperation value40) => OpaqueStub.Value<string>();
                        private static Name44.Name45.Name7 Name8(global::Microsoft.CodeAnalysis.IOperation value41) => OpaqueStub.Value<Name44.Name45.Name7>();
                        private static global::Microsoft.CodeAnalysis.IOperation? Name1(global::Microsoft.CodeAnalysis.IOperation? value42) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value43) => OpaqueStub.Value<bool>();
                        private bool Name27(global::Microsoft.CodeAnalysis.SyntaxNode value44, global::Microsoft.CodeAnalysis.ISymbol? value45) => OpaqueStub.Value<bool>();
                        private static bool Name31(global::Microsoft.CodeAnalysis.SyntaxNode value46, global::Microsoft.CodeAnalysis.ISymbol? value47) => OpaqueStub.Value<bool>();
                        private static class OpaqueStub { internal static extern T Value<T>(); }
                                private void Name15(DiagnosticDescriptor value8, SyntaxNode value9, params object[] value10) =>
                        Name38(value8, value9, value11: null, value10);
                                private void Name38(
                        DiagnosticDescriptor value12,
                        SyntaxNode value13,
                        string? value11,
                        params object[] value14)
                    {
                        if (Name40)
                        {
                            return;
                        }

                        string value15 = value12.Id + "…1" + value13.SpanStart + "…2" + string.Join("…3", value14);
                        if (!Name41.Add(value15))
                        {
                            return;
                        }

                        FileLinePositionSpan value16 = value13.GetLocation().GetLineSpan();
                        string value18 = value11
                            ?? string.Join("…4", value14.Select(value17 => value17?.ToString() ?? string.Empty));
                        string value20 = string.IsNullOrEmpty(value16.Path)
                            ? value13.SyntaxTree.FilePath is { Length: > 0 } value19 ? value19 : "…5"
                            : value16.Path;
                        ImmutableDictionary<string, string?> value21 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value12.Id)
                            .Add("…7", value18)
                            .Add("…8", value18)
                            .Add("…9", $"{value20}…10{value16.StartLinePosition.Line + 1}…11{value16.StartLinePosition.Character + 1}")
                            .Add("…12", value20)
                            .Add("…13", (value16.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value16.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value12.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value12.Id);
                        Name42.Name43(Diagnostic.Create(
                            value12,
                            value13.GetLocation(),
                            properties: value21,
                            messageArgs: value14));
                    }
                        private unsafe partial class Name2
                        {
                            internal bool Name12 { get; }
                            internal bool Name11 { get; }
                            internal bool Name30 { get; set; }
                            internal bool Name34 { get; set; }
                            internal bool Name33 { get; set; }
                            internal int Name26 { get; set; }
                            internal Name44.Name45.Name47 Name29 { get; set; }
                            internal global::Microsoft.CodeAnalysis.Text.TextSpan? Name22 { get; }
                        }
                        private unsafe partial class Name25
                        {
                            internal Name25(global::Microsoft.CodeAnalysis.ISymbol? value48, Name44.Name45.Name2 value49, int value50, bool value51, global::Microsoft.CodeAnalysis.SyntaxNode value52) { }
                            internal bool Name32 { get; set; }
                            internal Name44.Name45.Name47 Name28 { get; set; }
                        }
                        private enum Name47
                        {
                            Name48 = 0,
                            Name49 = 1,
                            Name50 = 2,
                        }
                        private unsafe readonly partial struct Name7
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name10 => OpaqueStub.Value<global::Microsoft.CodeAnalysis.ISymbol?>();
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name23 => OpaqueStub.Value<global::Microsoft.CodeAnalysis.SyntaxNode>();
                        }
                    }
                    private unsafe partial interface Name46
                    {
                        void Name43(global::Microsoft.CodeAnalysis.Diagnostic value53);
                    }
                }
            }

            """";

        private const string Source1139 =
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
            namespace CanonicalCase_1139
            {
                internal static unsafe partial class Name11
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name12 = Name22(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name22(string value27, string value28, string value29, global::Microsoft.CodeAnalysis.DiagnosticSeverity value30 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value31 = default) { return default!; }
                }
                public unsafe partial class Name27 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value32) { }
                    private unsafe partial class Name28 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name20(
                        IInvocationOperation value1)
                    {
                        IArgumentOperation? value3 = value1.Arguments
                            .FirstOrDefault(value2 => string.Equals(value2.Parameter?.Name, "…1", StringComparison.Ordinal));
                        Name1? value4 = Name2(
                            Name3(value3?.Value));
                        if (value4 is null   // <- MUST-FIRE here
                            || !Name4(
                                value4,
                                value1.Syntax,
                                value1.TargetMethod.Name))
                        {
                            return;
                        }

                        IArgumentOperation? value6 = value1.Arguments
                            .FirstOrDefault(value5 => string.Equals(value5.Parameter?.Name, "…2", StringComparison.Ordinal));
                        Name5? value7 = Name6(
                            Name3(value6?.Value));
                        if (value7 is not null)
                        {
                            Name7(
                                value7,
                                value6!.Syntax,
                                value1.TargetMethod.Name);
                        }

                        foreach (IArgumentOperation value8 in value1.Arguments)
                        {
                            if (value8.Parameter?.RefKind != RefKind.Out
                                || !Name8(value8.Value.Type))
                            {
                                continue;
                            }

                            IOperation? value9 = Name3(value8.Value);
                            ISymbol? value10 = value9 is null
                                ? null
                                : Name9(value9);
                            if (value10 is not ILocalSymbol)
                            {
                                Name10(
                                    Name11
                                        .Name12,
                                    value8.Syntax,
                                    value1.TargetMethod.Name);
                                continue;
                            }

                            Name5 value12 = new(
                                value10,
                                value4,
                                value4.Name13,
                                value11: false,
                                value8.Syntax)
                            {
                                Name14 =
                                    value4.Name15,
                                Name16 = true
                            };
                            Name17[value10] = value12;
                            value4.Name18 = false;
                            value4.Name19 = true;
                        }
                    }
            // END_CITED
                        private readonly Name27.Name29 Name25 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name27.Name28.Name5> Name17 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name24 = default!;
                        private bool Name23;
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name9(global::Microsoft.CodeAnalysis.IOperation value33) { return default!; }
                        private bool Name4(Name27.Name28.Name1 value34, global::Microsoft.CodeAnalysis.SyntaxNode value35, string value36) { return default!; }
                        private bool Name7(Name27.Name28.Name5 value37, global::Microsoft.CodeAnalysis.SyntaxNode value38, string value39) { return default!; }
                        private Name27.Name28.Name1? Name2(global::Microsoft.CodeAnalysis.IOperation? value40) { return default!; }
                        private Name27.Name28.Name5? Name6(global::Microsoft.CodeAnalysis.IOperation? value41) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name3(global::Microsoft.CodeAnalysis.IOperation? value42) { return default!; }
                        private bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value43) { return default!; }
                                private void Name10(DiagnosticDescriptor value13, SyntaxNode value14, params object[] value15) =>
                        Name21(value13, value14, value16: null, value15);
                                private void Name21(
                        DiagnosticDescriptor value17,
                        SyntaxNode value18,
                        string? value16,
                        params object[] value19)
                    {
                        if (Name23)
                        {
                            return;
                        }

                        string value20 = value17.Id + "…1" + value18.SpanStart + "…2" + string.Join("…3", value19);
                        if (!Name24.Add(value20))
                        {
                            return;
                        }

                        FileLinePositionSpan value21 = value18.GetLocation().GetLineSpan();
                        string value23 = value16
                            ?? string.Join("…4", value19.Select(value22 => value22?.ToString() ?? string.Empty));
                        string value25 = string.IsNullOrEmpty(value21.Path)
                            ? value18.SyntaxTree.FilePath is { Length: > 0 } value24 ? value24 : "…5"
                            : value21.Path;
                        ImmutableDictionary<string, string?> value26 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value17.Id)
                            .Add("…7", value23)
                            .Add("…8", value23)
                            .Add("…9", $"{value25}…10{value21.StartLinePosition.Line + 1}…11{value21.StartLinePosition.Character + 1}")
                            .Add("…12", value25)
                            .Add("…13", (value21.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value21.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value17.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value17.Id);
                        Name25.Name26(Diagnostic.Create(
                            value17,
                            value18.GetLocation(),
                            properties: value26,
                            messageArgs: value19));
                    }
                        private unsafe partial class Name1
                        {
                            internal bool Name19 { get; set; }
                            internal bool Name18 { get; set; }
                            internal int Name13 { get; set; }
                            internal Name27.Name28.Name30 Name15 { get; set; }
                        }
                        private enum Name30
                        {
                            Name31 = 0,
                            Name32 = 1,
                            Name33 = 2,
                        }
                        private unsafe partial class Name5
                        {
                            private readonly bool value11;
                            internal Name5(global::Microsoft.CodeAnalysis.ISymbol? value44, Name27.Name28.Name1 value45, int value46, bool value11, global::Microsoft.CodeAnalysis.SyntaxNode value47) { }
                            internal bool Name16 { get; set; }
                            internal Name27.Name28.Name30 Name14 { get; set; }
                        }
                    }
                    private unsafe partial interface Name29
                    {
                        void Name26(global::Microsoft.CodeAnalysis.Diagnostic value48);
                    }
                }
            }

            """";

        [Fact(DisplayName = "CC-1090")]
        public Task CC1090Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1090",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source1090,
                roslynReferences: true);

        // Corrected 2026-12-21 per Claude.Overwatch 9cf43836e: MUST-NOT-FIRE for Class 3, since a null successor is no edge and loses nothing.
        [Fact(DisplayName = "CC-1091")]
        public Task CC1091Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1091",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1091,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1092")]
        public Task CC1092Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1092",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1092,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1093")]
        public Task CC1093Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1093",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1093,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1094")]
        public Task CC1094Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1094",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1094,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1095")]
        public Task CC1095Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1095",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1095,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1096")]
        public Task CC1096Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1096",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1096,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1097")]
        public Task CC1097Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1097",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1097,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1098")]
        public Task CC1098Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1098",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1098,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1099")]
        public Task CC1099Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1099",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1099,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1100")]
        public Task CC1100Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1100",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1100,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1101")]
        public Task CC1101Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1101",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1101,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1102")]
        public Task CC1102Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1102",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1102,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1103")]
        public Task CC1103Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1103",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1103,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1104")]
        public Task CC1104Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1104",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1104,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1105")]
        public Task CC1105Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1105",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1105,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1106")]
        public Task CC1106Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1106",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1106,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1107")]
        public Task CC1107Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1107",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1107,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1108")]
        public Task CC1108Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1108",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1108,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1109")]
        public Task CC1109Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1109",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1109,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1110")]
        public Task CC1110Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1110",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1110,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1111")]
        public Task CC1111Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1111",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1111,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1112")]
        public Task CC1112Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1112",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1112,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1113")]
        public Task CC1113Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1113",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1113,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1114")]
        public Task CC1114Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1114",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1114,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1115")]
        public Task CC1115Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1115",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1115,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1116")]
        public Task CC1116Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1116",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1116,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1117")]
        public Task CC1117Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1117",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1117,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1118")]
        public Task CC1118Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1118",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1118,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1119")]
        public Task CC1119Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1119",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1119,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1120")]
        public Task CC1120Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1120",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1120,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1121")]
        public Task CC1121Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1121",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1121,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1122")]
        public Task CC1122Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1122",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1122,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1123")]
        public Task CC1123Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1123",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1123,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1124")]
        public Task CC1124Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1124",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1124,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1125")]
        public Task CC1125Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1125",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1125,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1126")]
        public Task CC1126Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1126",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1126,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1127")]
        public Task CC1127Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1127",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1127,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1128")]
        public Task CC1128Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1128",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1128,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1129")]
        public Task CC1129Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1129",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1129,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1130")]
        public Task CC1130Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1130",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1130,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1131")]
        public Task CC1131Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1131",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1131,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1132")]
        public Task CC1132Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1132",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1132,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1133")]
        public Task CC1133Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1133",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1133,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1134")]
        public Task CC1134Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1134",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1134,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1135")]
        public Task CC1135Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1135",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1135,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1136")]
        public Task CC1136Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1136",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1136,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1137")]
        public Task CC1137Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1137",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1137,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1138")]
        public Task CC1138Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1138",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1138,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1139")]
        public Task CC1139Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1139",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1139,
                roslynReferences: true);
    }
}
