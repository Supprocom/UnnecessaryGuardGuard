using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch19Tests
    {
        private const string Source0840 =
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
            namespace CanonicalCase_0840
            {
                public unsafe partial class Name5 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value7) { }
                    private unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
                        private unsafe partial class Name1
                        {
            // BEGIN_CITED
                        internal static Name1 Name4(IEnumerable<Name1> value1)
                        {
                            Name1[] value2 = value1.ToArray();
                            Name1 value3 = new();
                            foreach (Name1 value4 in value2)
                            {
                                if (value4.Name2)
                                {
                                    value3.Name2 = true;
                                    continue;
                                }

                                if (value3.Name3 is null)
                                {
                                    value3.Name3 = value4.Name3;
                                }
                                else if (value4.Name3 is null || !string.Equals(value4.Name3, value3.Name3, StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                                {
                                    value3.Name2 = true;
                                }
                            }

                            if (value2.Any(static value5 => value5.Name3 is null)
                                && value2.Any(static value6 => value6.Name3 is not null))
                            {
                                value3.Name2 = true;
                            }

                            return value3;
                        }
            // END_CITED
                            internal string? Name3 { get; set; }
                            internal bool Name2 { get; set; }
                            public Name1() { }
                        }
                    }
                }
            }

            """";

        private const string Source0841 =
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
            namespace CanonicalCase_0841
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value5) { }
                    internal unsafe partial class Name1
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name7 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name8 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name4 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name5 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name9 { get; }
                        internal static bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value6, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value7) { return default!; }
                    }
                    private unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name10(IObjectCreationOperation value1)
                    {
                        if (Name1.Name2(value1.Type, Name3.Name4))
                        {
                            return true;
                        }

                        if (Name1.Name2(value1.Type, Name3.Name5))
                        {
                            return !value1.Arguments.Any(value2 => Name6(value2.Parameter?.Type));
                        }

                        if ((Name1.Name2(value1.Type, Name3.Name7)   // <- MUST-NOT-FIRE here
                                || Name1.Name2(value1.Type, Name3.Name8))
                            && value1.Constructor?.Parameters.Length == 2
                            && Name1.Name2(value1.Constructor.Parameters[0].Type, Name3.Name9))
                        {
                            return true;
                        }
                        return value1.Arguments.FirstOrDefault(static value3 =>
                            string.Equals(value3.Parameter?.Name, "…1", StringComparison.Ordinal)) switch
                        {
                            null => false,
                            { Value.ConstantValue: { HasValue: true, Value: var value4 } } => value4 is 1,
                            _ => true,
                        };
                    }
            // END_CITED
                        private readonly Name11.Name1 Name3 = default!;
                        private bool Name6(global::Microsoft.CodeAnalysis.ITypeSymbol? value8) { return default!; }
                    }
                }
            }

            """";

        private const string Source0842 =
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
            namespace CanonicalCase_0842
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value5) { }
                    internal unsafe partial class Name1
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name7 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name8 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name4 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name5 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name9 { get; }
                        internal static bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value6, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value7) { return default!; }
                    }
                    private unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name10(IObjectCreationOperation value1)
                    {
                        if (Name1.Name2(value1.Type, Name3.Name4))
                        {
                            return true;
                        }

                        if (Name1.Name2(value1.Type, Name3.Name5))
                        {
                            return !value1.Arguments.Any(value2 => Name6(value2.Parameter?.Type));
                        }

                        if ((Name1.Name2(value1.Type, Name3.Name7)
                                || Name1.Name2(value1.Type, Name3.Name8))
                            && value1.Constructor?.Parameters.Length == 2
                            && Name1.Name2(value1.Constructor.Parameters[0].Type, Name3.Name9))
                        {
                            return true;
                        }
                        return value1.Arguments.FirstOrDefault(static value3 =>
                            string.Equals(value3.Parameter?.Name, "…1", StringComparison.Ordinal)) switch
                        {
                            null => false,
                            { Value.ConstantValue: { HasValue: true, Value: var value4 } } => value4 is 1,
                            _ => true,   // <- MUST-FIRE here
                        };
                    }
            // END_CITED
                        private readonly Name11.Name1 Name3 = default!;
                        private bool Name6(global::Microsoft.CodeAnalysis.ITypeSymbol? value8) { return default!; }
                    }
                }
            }

            """";

        private const string Source0843 =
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
            namespace CanonicalCase_0843
            {
                public unsafe partial class Name2 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static bool Name1(IInvocationOperation value1) =>
                        value1.Parent switch
                        {
                            IInvocationOperation value2 => ReferenceEquals(value2.Instance, value1)
                                && value2.TargetMethod.Name is "…1" or "…2" or "…3" or "…4" or "…5" or "…6" or "…7",
                            IPropertyReferenceOperation value3 => ReferenceEquals(value3.Instance, value1)
                                && value3.Property.Name is "…8" or "…9",
                            _ => false   // <- MUST-NOT-FIRE here
                        };
            // END_CITED
                    }
                }
            }

            """";

        private const string Source0844 =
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
            namespace CanonicalCase_0844
            {
                public unsafe partial class Name4 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value5) { }
                    private unsafe partial class Name5 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static string Name3(IOperation value1)
                    {
                        IOperation value2 = Name1(value1);
                        return value2.Parent switch
                        {
                            IReturnOperation => "…1",
                            IArgumentOperation { Parent: IInvocationOperation value3 } => "…2" + value3.TargetMethod.Name + "…3",
                            ISimpleAssignmentOperation { Target: IDiscardOperation } => "…4",
                            IExpressionStatementOperation => "…5",
                            ISimpleAssignmentOperation value4 when value4.Value == value2
                                => "…6" + value4.Target.Syntax.ToString() + "…7",
                            _ => Name2(value1.Syntax)   // <- MUST-NOT-FIRE here
                        };
                    }
            // END_CITED
                        private static global::Microsoft.CodeAnalysis.IOperation Name1(global::Microsoft.CodeAnalysis.IOperation value6) { return default!; }
                        private static string Name2(global::Microsoft.CodeAnalysis.SyntaxNode value7) { return default!; }
                    }
                }
            }

            """";

        private const string Source0845 =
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
            namespace CanonicalCase_0845
            {
                public unsafe partial class Name5 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    private unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name4(SyntaxNode value1, ISymbol? value2)
                    {
                        if (value2 is not null && Name1.Contains(value2))   // <- MUST-NOT-FIRE here
                        {
                            return true;
                        }

                        UsingStatementSyntax? value4 = value1.AncestorsAndSelf()
                            .OfType<UsingStatementSyntax>()
                            .FirstOrDefault(value3 => Name2(value3, value1, value2));
                        if (value4 is not null)
                        {
                            return true;
                        }

                        return value1.AncestorsAndSelf()
                            .OfType<LocalDeclarationStatementSyntax>()
                            .Any(value5 => value5.UsingKeyword.IsKind(SyntaxKind.UsingKeyword)
                                && Name3(value5, value1, value2));
                    }
            // END_CITED
                        private readonly global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> Name1 = default!;
                        private static bool Name2(global::Microsoft.CodeAnalysis.CSharp.Syntax.UsingStatementSyntax value7, global::Microsoft.CodeAnalysis.SyntaxNode value8, global::Microsoft.CodeAnalysis.ISymbol? value9) { return default!; }
                        private static bool Name3(global::Microsoft.CodeAnalysis.CSharp.Syntax.LocalDeclarationStatementSyntax value10, global::Microsoft.CodeAnalysis.SyntaxNode value11, global::Microsoft.CodeAnalysis.ISymbol? value12) { return default!; }
                    }
                }
            }

            """";

        private const string Source0846 =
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
            namespace CanonicalCase_0846
            {
                internal unsafe partial class Name3
                {
            // BEGIN_CITED
                private static bool Name2(
                    ControlFlowGraph value1,
                    SyntaxNode value2,
                    out BasicBlock value3)
                {
                    foreach (BasicBlock value4 in value1.Blocks)
                    {
                        if (value4.Operations.Any(value5 => Name1(   // <- MUST-NOT-FIRE here
                                value5,
                                value2))
                            || value4.BranchValue is not null
                                && Name1(value4.BranchValue, value2))
                        {
                            value3 = value4;
                            return true;
                        }
                    }

                    value3 = null!;
                    return false;
                }
            // END_CITED
                    private static bool Name1(global::Microsoft.CodeAnalysis.IOperation value6, global::Microsoft.CodeAnalysis.SyntaxNode value7) { return default!; }
                }
            }

            """";

        private const string Source0847 =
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
            namespace CanonicalCase_0847
            {
                internal unsafe partial class Name4
                {
            // BEGIN_CITED
                private static bool Name3(
                    IOperation value1,
                    ISymbol value2)
                {
                    return value1 switch
                    {
                        ISimpleAssignmentOperation value3 =>
                            Name1(value3.Target, value2)
                            || value3.IsRef
                                && Name1(value3.Value, value2),
                        ICompoundAssignmentOperation value4 =>
                            Name1(value4.Target, value2),
                        IDeconstructionAssignmentOperation value5 =>
                            Name1(value5.Target, value2),
                        IArgumentOperation value6 =>
                            Name2(value6.Parameter)
                            && Name1(value6.Value, value2),
                        _ => false   // <- MUST-NOT-FIRE here
                    };
                }
            // END_CITED
                    private static bool Name2(global::Microsoft.CodeAnalysis.IParameterSymbol? value7) { return default!; }
                    private static bool Name1(global::Microsoft.CodeAnalysis.IOperation value8, global::Microsoft.CodeAnalysis.ISymbol value9) { return default!; }
                }
            }

            """";

        private const string Source0848 =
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
            namespace CanonicalCase_0848
            {
                internal unsafe partial class Name3
                {
            // BEGIN_CITED
                private static bool Name2(
                    IOperation value1,
                    ISymbol value2)
                {
                    IOperation? value3 = Name1(value1);
                    return value3 switch
                    {
                        ILocalReferenceOperation value4 =>
                            SymbolEqualityComparer.Default.Equals(
                                value4.Local,
                                value2),
                        IParameterReferenceOperation value5 =>
                            SymbolEqualityComparer.Default.Equals(
                                value5.Parameter,
                                value2),
                        _ => false   // <- MUST-NOT-FIRE here
                    };
                }
            // END_CITED
                    private static global::Microsoft.CodeAnalysis.IOperation? Name1(global::Microsoft.CodeAnalysis.IOperation? value6) { return default!; }
                }
            }

            """";

        private const string Source0849 =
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
            namespace CanonicalCase_0849
            {
                internal unsafe partial class Name2
                {
            // BEGIN_CITED
                private static IOperation? Name1(
                    SemanticModel value1,
                    SyntaxNode value2,
                    CancellationToken value3)
                {
                    IOperation? value4 = value1.GetOperation(
                        value2,
                        value3);
                    return value4 switch
                    {
                        IAnonymousFunctionOperation value5 => value5.Body,
                        ILocalFunctionOperation value6 => value6.Body,
                        IMethodBodyOperation value7 => value7,
                        _ => value2 switch   // <- MUST-NOT-FIRE here
                        {
                            BaseMethodDeclarationSyntax { Body: not null } value8 =>
                                value1.GetOperation(value8.Body, value3),
                            BaseMethodDeclarationSyntax { ExpressionBody: not null } value9 =>
                                value1.GetOperation(value9.ExpressionBody.Expression, value3),
                            LocalFunctionStatementSyntax { Body: not null } value10 =>
                                value1.GetOperation(value10.Body, value3),
                            LocalFunctionStatementSyntax { ExpressionBody: not null } value11 =>
                                value1.GetOperation(value11.ExpressionBody.Expression, value3),
                            AnonymousFunctionExpressionSyntax value12 =>
                                value1.GetOperation(value12, value3) is IAnonymousFunctionOperation value13
                                    ? value13.Body
                                    : null,
                            _ => null
                        }
                    };
                }
            // END_CITED
                }
            }

            """";

        private const string Source0850 =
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
            namespace CanonicalCase_0850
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
                        if (Name1(value4.Syntax, value3))
                        {
                            continue;
                        }

                        if (value4 is ILocalReferenceOperation value5)
                        {
                            SyntaxNode? value6 = value5.Local
                                .DeclaringSyntaxReferences
                                .FirstOrDefault()
                                ?.GetSyntax();
                            if (value6 is null   // <- MUST-NOT-FIRE here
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
                    private static bool Name1(global::Microsoft.CodeAnalysis.SyntaxNode value9, global::Microsoft.CodeAnalysis.SyntaxNode? value10) { return default!; }
                }
            }

            """";

        private const string Source0851 =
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
            namespace CanonicalCase_0851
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
                        if (Name1(value4.Syntax, value3))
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

                        if (value4 is IParameterReferenceOperation value7   // <- MUST-NOT-FIRE here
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
                    private static bool Name1(global::Microsoft.CodeAnalysis.SyntaxNode value9, global::Microsoft.CodeAnalysis.SyntaxNode? value10) { return default!; }
                }
            }

            """";

        private const string Source0852 =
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
            namespace CanonicalCase_0852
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
                        if (Name1(value4.Syntax, value3))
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

                        if (value4 is IInstanceReferenceOperation value8   // <- MUST-NOT-FIRE here
                            && value8.ReferenceKind
                                == InstanceReferenceKind.ContainingTypeInstance)
                        {
                            return true;
                        }
                    }

                    return false;
                }
            // END_CITED
                    private static bool Name1(global::Microsoft.CodeAnalysis.SyntaxNode value9, global::Microsoft.CodeAnalysis.SyntaxNode? value10) { return default!; }
                }
            }

            """";

        private const string Source0853 =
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
            namespace CanonicalCase_0853
            {
                internal unsafe partial class Name2
                {
            // BEGIN_CITED
                private static bool Name1(IOperation value1)
                {
                    for (IOperation? value2 = value1.Parent; value2 is not null; value2 = value2.Parent)
                    {
                        if (value2 is ICollectionExpressionOperation)   // <- MUST-NOT-FIRE here
                        {
                            return true;
                        }

                        if (!value2.IsImplicit)
                        {
                            return false;
                        }
                    }

                    return false;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0854 =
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
            namespace CanonicalCase_0854
            {
                internal unsafe partial class Name5
                {
            // BEGIN_CITED
                private bool Name4(
                    Name1 value1,
                    SyntaxNode value2,
                    CancellationToken value3)
                {
                    SemanticModel value4 = Name2.GetSemanticModel(value2.SyntaxTree);
                    foreach (BlockSyntax value6 in value2.AncestorsAndSelf().OfType<BlockSyntax>())
                    {
                        StatementSyntax? value7 = value2.AncestorsAndSelf()
                            .OfType<StatementSyntax>()
                            .FirstOrDefault(value5 => ReferenceEquals(value5.Parent, value6));
                        if (value7 is not null   // <- MUST-NOT-FIRE here
                            && Name3(
                                value6.Statements,
                                value7,
                                value1,
                                value4,
                                value3))
                        {
                            return true;
                        }
                    }

                    foreach (SwitchSectionSyntax value9 in value2.AncestorsAndSelf()
                        .OfType<SwitchSectionSyntax>())
                    {
                        StatementSyntax? value10 = value2.AncestorsAndSelf()
                            .OfType<StatementSyntax>()
                            .FirstOrDefault(value8 => ReferenceEquals(
                                value8.Parent,
                                value9));
                        if (value10 is not null
                            && Name3(
                                value9.Statements,
                                value10,
                                value1,
                                value4,
                                value3))
                        {
                            return true;
                        }
                    }

                    GlobalStatementSyntax? value11 = value2.AncestorsAndSelf()
                        .OfType<GlobalStatementSyntax>()
                        .FirstOrDefault();
                    if (value11?.Parent is CompilationUnitSyntax value12)
                    {
                        IEnumerable<StatementSyntax> value14 = value12.Members
                            .OfType<GlobalStatementSyntax>()
                            .Select(value13 => value13.Statement);
                        if (Name3(
                            value14,
                            value11.Statement,
                            value1,
                            value4,
                            value3))
                        {
                            return true;
                        }
                    }

                    return false;
                }
            // END_CITED
                    private readonly global::Microsoft.CodeAnalysis.Compilation Name2 = default!;
                    private bool Name3(global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.CSharp.Syntax.StatementSyntax> value15, global::Microsoft.CodeAnalysis.CSharp.Syntax.StatementSyntax value16, Name5.Name1 value17, global::Microsoft.CodeAnalysis.SemanticModel value18, global::System.Threading.CancellationToken value19) { return default!; }
                    private unsafe readonly partial struct Name1
                    {
                    }
                }
            }

            """";

        private const string Source0855 =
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
            namespace CanonicalCase_0855
            {
                internal unsafe partial class Name5
                {
            // BEGIN_CITED
                private bool Name4(
                    Name1 value1,
                    SyntaxNode value2,
                    CancellationToken value3)
                {
                    SemanticModel value4 = Name2.GetSemanticModel(value2.SyntaxTree);
                    foreach (BlockSyntax value6 in value2.AncestorsAndSelf().OfType<BlockSyntax>())
                    {
                        StatementSyntax? value7 = value2.AncestorsAndSelf()
                            .OfType<StatementSyntax>()
                            .FirstOrDefault(value5 => ReferenceEquals(value5.Parent, value6));
                        if (value7 is not null
                            && Name3(
                                value6.Statements,
                                value7,
                                value1,
                                value4,
                                value3))
                        {
                            return true;
                        }
                    }

                    foreach (SwitchSectionSyntax value9 in value2.AncestorsAndSelf()
                        .OfType<SwitchSectionSyntax>())
                    {
                        StatementSyntax? value10 = value2.AncestorsAndSelf()
                            .OfType<StatementSyntax>()
                            .FirstOrDefault(value8 => ReferenceEquals(
                                value8.Parent,
                                value9));
                        if (value10 is not null   // <- MUST-NOT-FIRE here
                            && Name3(
                                value9.Statements,
                                value10,
                                value1,
                                value4,
                                value3))
                        {
                            return true;
                        }
                    }

                    GlobalStatementSyntax? value11 = value2.AncestorsAndSelf()
                        .OfType<GlobalStatementSyntax>()
                        .FirstOrDefault();
                    if (value11?.Parent is CompilationUnitSyntax value12)
                    {
                        IEnumerable<StatementSyntax> value14 = value12.Members
                            .OfType<GlobalStatementSyntax>()
                            .Select(value13 => value13.Statement);
                        if (Name3(
                            value14,
                            value11.Statement,
                            value1,
                            value4,
                            value3))
                        {
                            return true;
                        }
                    }

                    return false;
                }
            // END_CITED
                    private readonly global::Microsoft.CodeAnalysis.Compilation Name2 = default!;
                    private bool Name3(global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.CSharp.Syntax.StatementSyntax> value15, global::Microsoft.CodeAnalysis.CSharp.Syntax.StatementSyntax value16, Name5.Name1 value17, global::Microsoft.CodeAnalysis.SemanticModel value18, global::System.Threading.CancellationToken value19) { return default!; }
                    private unsafe readonly partial struct Name1
                    {
                    }
                }
            }

            """";

        private const string Source0856 =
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
            namespace CanonicalCase_0856
            {
                internal unsafe partial class Name6
                {
            // BEGIN_CITED
                private bool Name5(
                    IEnumerable<StatementSyntax> value1,
                    StatementSyntax value2,
                    Name1 value3,
                    SemanticModel value4,
                    CancellationToken value5)
                {
                    foreach (ExpressionStatementSyntax value7 in value1
                        .OfType<ExpressionStatementSyntax>()
                        .Where(value6 => value6.SpanStart >= value3.Name2
                            && value6.SpanStart < value2.SpanStart))
                    {
                        if (value7.Expression is InvocationExpressionSyntax   // <- MUST-NOT-FIRE here
                            {
                                ArgumentList.Arguments.Count: 0,
                                Expression: MemberAccessExpressionSyntax
                                {
                                    Name.Identifier.ValueText: "…1"
                                }
                            }
                            && value4.GetOperation(
                                value7.Expression,
                                value5) is IInvocationOperation value8
                            && Name3(value8, value3.Name4))
                        {
                            return true;
                        }
                    }

                    return false;
                }
            // END_CITED
                    private bool Name3(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value9, global::Microsoft.CodeAnalysis.ISymbol value10) { return default!; }
                    private unsafe readonly partial struct Name1
                    {
                        internal global::Microsoft.CodeAnalysis.ILocalSymbol Name4 { get; }
                        internal int Name2 { get; }
                    }
                }
            }

            """";

        private const string Source0857 =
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
            namespace CanonicalCase_0857
            {
                internal unsafe partial class Name2
                {
            // BEGIN_CITED
                private static bool Name1(
                    SyntaxNode value1,
                    SyntaxNode? value2)
                {
                    foreach (SyntaxNode value3 in value1.Ancestors())
                    {
                        if (value2 is not null
                            && ReferenceEquals(
                                value3.SyntaxTree,
                                value2.SyntaxTree)
                            && value3.RawKind == value2.RawKind
                            && value3.Span.Equals(value2.Span))
                        {
                            return false;
                        }

                        if (value3 is AnonymousFunctionExpressionSyntax   // <- MUST-NOT-FIRE here
                            or LocalFunctionStatementSyntax)
                        {
                            return true;
                        }
                    }

                    return false;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0858 =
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
            namespace CanonicalCase_0858
            {
                public unsafe partial class Name2 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value5) { }
                    private unsafe partial class Name3
                    {
            // BEGIN_CITED
                    internal static bool Name1(IMethodSymbol value1)
                    {
                        IMethodSymbol value2 = value1.ReducedFrom ?? value1;
                        if (value2.ContainingType is not INamedTypeSymbol value3)
                        {
                            return false;
                        }

                        foreach (AttributeData value4 in value3.GetAttributes())
                        {
                            if (string.Equals(value4.AttributeClass?.ToDisplayString(), "…1", StringComparison.Ordinal)   // <- MUST-NOT-FIRE here
                                && value4.ConstructorArguments.Length >= 1
                                && string.Equals(value4.ConstructorArguments[0].Value as string, "…2", StringComparison.Ordinal))
                            {
                                return true;
                            }
                        }

                        return false;
                    }
            // END_CITED
                    }
                }
            }

            """";

        private const string Source0859 =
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
            namespace CanonicalCase_0859
            {
                public unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value5) { }
                    private unsafe partial class Name4
                    {
            // BEGIN_CITED
                    internal bool Name2(IInvocationOperation value1, out IOperation? value2, out IOperation? value3)
                    {
                        value2 = null;
                        value3 = null;
                        if (!Name1(value1.Type))
                        {
                            return false;
                        }

                        IMethodSymbol value4 = value1.TargetMethod;
                        if (value4.Name is not ("…1" or "…2" or "…3"))
                        {
                            return false;
                        }

                        if (value1.Instance is not null)
                        {
                            value2 = value1.Instance;
                            value3 = value1.Arguments.Length >= 1 ? value1.Arguments[0].Value : null;
                            return true;
                        }

                        if (value1.Arguments.Length >= 2)   // <- MUST-NOT-FIRE here
                        {
                            value2 = value1.Arguments[0].Value;
                            value3 = value1.Arguments[1].Value;
                            return true;
                        }

                        return false;
                    }
            // END_CITED
                        internal bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value6) { return default!; }
                    }
                }
            }

            """";

        private const string Source0860 =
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
            namespace CanonicalCase_0860
            {
                public unsafe partial class Name4 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value3) { }
                    private unsafe partial class Name5
                    {
            // BEGIN_CITED
                    internal bool Name3(IInvocationOperation value1, out IOperation? value2)
                    {
                        value2 = null;
                        if (value1.TargetMethod.RefKind == RefKind.None)
                        {
                            return false;
                        }

                        if (value1.Instance is not null && Name1(value1.TargetMethod.ContainingType))   // <- MUST-NOT-FIRE here
                        {
                            value2 = value1.Instance;
                            return true;
                        }

                        if (value1.Instance is null
                            && Name2(value1.TargetMethod.ContainingType)
                            && value1.Arguments.Length >= 1)
                        {
                            value2 = value1.Arguments[0].Value;
                            return true;
                        }

                        return false;
                    }
            // END_CITED
                        internal bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value4) { return default!; }
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value5) { return default!; }
                    }
                }
            }

            """";

        private const string Source0861 =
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
            namespace CanonicalCase_0861
            {
                public unsafe partial class Name4 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value3) { }
                    private unsafe partial class Name5
                    {
            // BEGIN_CITED
                    internal bool Name3(IInvocationOperation value1, out IOperation? value2)
                    {
                        value2 = null;
                        if (value1.TargetMethod.RefKind == RefKind.None)
                        {
                            return false;
                        }

                        if (value1.Instance is not null && Name1(value1.TargetMethod.ContainingType))
                        {
                            value2 = value1.Instance;
                            return true;
                        }

                        if (value1.Instance is null   // <- MUST-NOT-FIRE here
                            && Name2(value1.TargetMethod.ContainingType)
                            && value1.Arguments.Length >= 1)
                        {
                            value2 = value1.Arguments[0].Value;
                            return true;
                        }

                        return false;
                    }
            // END_CITED
                        internal bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value4) { return default!; }
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value5) { return default!; }
                    }
                }
            }

            """";

        private const string Source0862 =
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
            namespace CanonicalCase_0862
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
                            if (!value11 && (value31.Syntax.SpanStart >= value9 || Name6(value12)))   // <- MUST-NOT-FIRE here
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

        private const string Source0863 =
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
            namespace CanonicalCase_0863
            {
                public unsafe partial class Name4 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static bool Name3(IOperation value1)
                {
                    for (IOperation? value2 = value1.Parent; value2 is not null; value2 = value2.Parent)
                    {
                        if (value2 is IAnonymousFunctionOperation or ILocalFunctionOperation)
                        {
                            return false;
                        }

                        if (value2 is ILoopOperation value3 && Name1(value3).Any(Name2))   // <- MUST-NOT-FIRE here
                        {
                            return true;
                        }
                    }

                    return false;
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.IOperation> Name1(global::Microsoft.CodeAnalysis.IOperation value5) { return default!; }
                    private static bool Name2(global::Microsoft.CodeAnalysis.IOperation value6) { return default!; }
                }
            }

            """";

        private const string Source0864 =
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
            namespace CanonicalCase_0864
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
                            if (value5 is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax)
                            {
                                continue;
                            }

                            if (value5 is YieldStatementSyntax)   // <- MUST-NOT-FIRE here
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

        private const string Source0865 =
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
            namespace CanonicalCase_0865
            {
                public unsafe partial class Name2 : global::Microsoft.CodeAnalysis.IIncrementalGenerator
                {
            // BEGIN_CITED
                private static bool Name1(INamedTypeSymbol value1)
                {
                    foreach (IMethodSymbol value2 in value1.InstanceConstructors)
                    {
                        if (value2.Parameters.Length == 0   // <- MUST-NOT-FIRE here
                            && value2.DeclaredAccessibility is Accessibility.Public or Accessibility.Internal or Accessibility.ProtectedOrInternal)
                        {
                            return true;
                        }
                    }

                    return false;
                }
            // END_CITED
                    public void Initialize(global::Microsoft.CodeAnalysis.IncrementalGeneratorInitializationContext value3) { }
                }
            }

            """";

        private const string Source0866 =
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
            namespace CanonicalCase_0866
            {
                public unsafe partial class Name17 : global::Microsoft.CodeAnalysis.IIncrementalGenerator
                {
            // BEGIN_CITED
                private static bool Name15(
                    INamedTypeSymbol value1,
                    IFieldSymbol value2,
                    ImmutableArray<Diagnostic>.Builder value3,
                    out Name1 value4)
                {
                    value4 = default;
                    bool value6 = Name2(value2, out int value5);
                    if (value6)
                    {
                        if (value2.Type.SpecialType != SpecialType.System_String || value5 <= 0)
                        {
                            value3.Add(Diagnostic.Create(
                                Name3,
                                value2.Locations.FirstOrDefault(),
                                value2.Name,
                                value1.Name,
                                value2.Type.ToDisplayString()));
                            return false;
                        }

                        value4 = new Name1(
                            value2.Name,
                            Name4.Name5,
                            value1.Name + "…1" + value5.ToString(CultureInfo.InvariantCulture),
                            string.Empty,
                            value5,
                            value7: false,
                            value8: false);
                        return true;
                    }

                    if (value2.Type.SpecialType == SpecialType.System_String)
                    {
                        value4 = new Name1(
                            value2.Name,
                            Name4.Name6,
                            "…2",
                            string.Empty,
                            0,
                            value7: false,
                            value8: true);
                        return true;
                    }

                    if (!value2.IsFixedSizeBuffer && value2.Type.IsUnmanagedType)
                    {
                        string value9 = value2.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                        string value11 = value2.Type is INamedTypeSymbol value10
                            ? value10.OriginalDefinition.ToDisplayString()
                            : string.Empty;
                        bool value12 = string.Equals(value2.Type.ToDisplayString(), Name7, StringComparison.Ordinal);
                        bool value14 = string.Equals(value11, "…3", StringComparison.Ordinal)
                            || (value2.Type is INamedTypeSymbol value13
                                && string.Equals(value13.ContainingNamespace?.ToDisplayString(), "…4", StringComparison.Ordinal)
                                && string.Equals(value13.MetadataName, "…5", StringComparison.Ordinal));
                        bool value15 = value2.Type is IPointerTypeSymbol or IFunctionPointerTypeSymbol;
                        value4 = new Name1(
                            value2.Name,
                            value12 ? Name4.Name8 : value14 ? Name4.Name9 : Name4.Name10,
                            value9,
                            string.Empty,
                            0,
                            value7: value15,
                            value8: value12 || value14);
                        return true;
                    }

                    if (Name11(value2.Type))
                    {
                        string value16 = value2.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                        value4 = new Name1(
                            value2.Name,
                            Name4.Name12,
                            "…6" + value16 + "…7",
                            value16,
                            0,
                            value7: false,
                            value8: false);
                        return true;
                    }

                    if (value2.Type is INamedTypeSymbol { IsGenericType: true } value17
                        && string.Equals(value17.OriginalDefinition.ToDisplayString(), "…8", StringComparison.Ordinal))
                    {
                        ITypeSymbol value18 = value17.TypeArguments[0];
                        if (value18.IsUnmanagedType && value18 is not IPointerTypeSymbol and not IFunctionPointerTypeSymbol)   // <- MUST-NOT-FIRE here
                        {
                            string value19 = value18.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                            value4 = new Name1(
                                value2.Name,
                                Name4.Name13,
                                "…9" + value19 + "…10",
                                value19,
                                0,
                                value7: false,
                                value8: true);
                            return true;
                        }

                        if (Name11(value18))
                        {
                            string value20 = value18.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                            string value21 = "…11" + value20 + "…12";
                            value4 = new Name1(
                                value2.Name,
                                Name4.Name14,
                                "…13" + value21 + "…14",
                                value20,
                                0,
                                value7: false,
                                value8: true);
                            return true;
                        }
                    }

                    value3.Add(Diagnostic.Create(
                        Name3,
                        value2.Locations.FirstOrDefault(),
                        value2.Name,
                        value1.Name,
                        value2.Type.ToDisplayString()));
                    return false;
                }
            // END_CITED
                    private const string Name7 = "…";
                    private const string Name16 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name3 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name16,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true);
                    public void Initialize(global::Microsoft.CodeAnalysis.IncrementalGeneratorInitializationContext value22) { }
                    private static bool Name11(global::Microsoft.CodeAnalysis.ITypeSymbol value23) { return default!; }
                    private static bool Name2(global::Microsoft.CodeAnalysis.IFieldSymbol value24, scoped out int value25) { value25 = default!; return default!; }
                    private unsafe readonly partial struct Name1
                    {
                        private readonly bool value7;
                        private readonly bool value8;
                        public Name1(string value26, Name17.Name4 value27, string value28, string value29, int value30, bool value7, bool value8) { }
                    }
                    private enum Name4
                    {
                        Name10 = 0,
                        Name5 = 1,
                        Name6 = 2,
                        Name8 = 3,
                        Name12 = 4,
                        Name13 = 5,
                        Name14 = 6,
                        Name9 = 7,
                    }
                }
            }

            """";

        private const string Source0867 =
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
            namespace CanonicalCase_0867
            {
                internal static unsafe partial class Name2
                {
                    private unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                    {
            // BEGIN_CITED
                    private bool Name1(IOperation value1)
                    {
                        if (value1.Type is { } value2 && SymbolEqualityComparer.Default.Equals(value2.ContainingAssembly, value3)) return true;   // <- MUST-NOT-FIRE here
                        foreach (IOperation value4 in value1.ChildOperations)
                        {
                            if (Name1(value4)) return true;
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

        private const string Source0868 =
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
            namespace CanonicalCase_0868
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static double Name1(
                    int value1) =>
                    value1 switch
                    {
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
                        11 => 2.201,
                        12 => 2.179,
                        13 => 2.160,
                        14 => 2.145,
                        15 => 2.131,
                        16 => 2.120,
                        17 => 2.110,
                        18 => 2.101,
                        19 => 2.093,
                        20 => 2.086,
                        21 => 2.080,
                        22 => 2.074,
                        23 => 2.069,
                        24 => 2.064,
                        25 => 2.060,
                        26 => 2.056,
                        27 => 2.052,
                        28 => 2.048,
                        29 => 2.045,
                        _ => 1.96   // <- MUST-NOT-FIRE here
                    };
            // END_CITED
                private static double Name8(System.Collections.Generic.IReadOnlyCollection<double> value2)
                {
                    if (value2.Count < 2)
                    {
                        return double.NaN;
                    }

                    return value2.Average() - Name1(value2.Count - 1);
                }

                internal static (double Lower, double Upper) Name9(System.Collections.Generic.IReadOnlyCollection<double> value3)
                {
                    if (value3.Count < 2 || value3.Any(static value4 => value4 <= 0d || !double.IsFinite(value4)))
                    {
                        return (double.NaN, double.NaN);
                    }

                    double[] value5 = value3.Select(static value6 => Math.Log(value6)).ToArray();
                    double value7 = Name1(value5.Length - 1);
                    return (Math.Exp(value5.Average() - value7), Math.Exp(value5.Average() + value7));
                }
                }
            }

            """";

        private const string Source0869 =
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
            namespace CanonicalCase_0869
            {
                internal enum Name1
                {
                    Name3 = 0,
                    Name10 = 1,
                    Name8 = 2,
                    Name9 = 3,
                }
                internal static unsafe partial class Name12
                {
            // BEGIN_CITED
                internal static Name1 Name11(
                    bool value1,
                    Name2 value2,
                    Name2 value3)
                {
                    if (!value1)
                    {
                        return Name1.Name3;
                    }

                    double value4 = Math.Max(
                        1d,
                        value2.Name4);
                    double value5 = Math.Max(
                        1d,
                        value2.Name5);
                    if (value3.Name6 > value4   // <- MUST-NOT-FIRE here
                        && value3.Name7
                            > value5)
                    {
                        return Name1.Name8;
                    }

                    double value6 = Math.Min(
                        1d,
                        value2.Name6);
                    double value7 = Math.Min(
                        1d,
                        value2.Name7);
                    if (value3.Name4 < value6
                        && value3.Name5
                            < value7)
                    {
                        return Name1.Name9;
                    }

                    return Name1.Name10;
                }
            // END_CITED
                }
                internal unsafe readonly partial record struct Name2
                {
                    public double Name6 { get; init; }
                    public double Name4 { get; init; }
                    public double Name7 { get; init; }
                    public double Name5 { get; init; }
                }
            }

            """";

        private const string Source0870 =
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
            namespace CanonicalCase_0870
            {
                internal enum Name1
                {
                    Name3 = 0,
                    Name10 = 1,
                    Name8 = 2,
                    Name9 = 3,
                }
                internal static unsafe partial class Name12
                {
            // BEGIN_CITED
                internal static Name1 Name11(
                    bool value1,
                    Name2 value2,
                    Name2 value3)
                {
                    if (!value1)
                    {
                        return Name1.Name3;
                    }

                    double value4 = Math.Max(
                        1d,
                        value2.Name4);
                    double value5 = Math.Max(
                        1d,
                        value2.Name5);
                    if (value3.Name6 > value4
                        && value3.Name7
                            > value5)
                    {
                        return Name1.Name8;
                    }

                    double value6 = Math.Min(
                        1d,
                        value2.Name6);
                    double value7 = Math.Min(
                        1d,
                        value2.Name7);
                    if (value3.Name4 < value6   // <- MUST-NOT-FIRE here
                        && value3.Name5
                            < value7)
                    {
                        return Name1.Name9;
                    }

                    return Name1.Name10;
                }
            // END_CITED
                }
                internal unsafe readonly partial record struct Name2
                {
                    public double Name6 { get; init; }
                    public double Name4 { get; init; }
                    public double Name7 { get; init; }
                    public double Name5 { get; init; }
                }
            }

            """";

        private const string Source0871 =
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
            namespace CanonicalCase_0871
            {
                internal static unsafe partial class Name8
                {
            // BEGIN_CITED
                private static bool Name7(double[] value1, int value2, string value3)
                {
                    bool value4 = true;
                    ReadOnlySpan<(int Name1, int Name2)> value5 =
                    [
                        (0, 3),
                        (1, 3),
                        (2, 3),
                        (4, 5)
                    ];
                    foreach ((int value6, int value7) in value5)
                    {
                        double[] value8 = new double[value2];
                        double[] value9 = new double[value2];
                        double[] value10 = new double[value2];
                        double[] value11 = new double[value2];
                        for (int value12 = 0; value12 < value2; value12++)
                        {
                            value8[value12] = Name3(value1, value2, value6, value12);
                            value9[value12] = Name3(value1, value2, value7, value12);
                            value10[value12] = value9[value12] - value8[value12];
                            value11[value12] = value8[value12] / value9[value12];
                        }

                        double value13 = Name4(value8);
                        double value14 = Name4(value10);
                        double value15 = value8.Max() - value8.Min();
                        double value16 = Name5(value10);
                        double value17 = value10.Min();
                        double value18 = Name5(value11);
                        bool value19 = value17 > 0;
                        bool value20 = value16 > 2.0 * Math.Max(value13, value14);
                        bool value21 = value17 > 2.0 * value15;
                        if ((value6 == 0 || value6 == 1 || value6 == 2) && (!value19 || !value20))   // <- MUST-NOT-FIRE here
                        {
                            value4 = false;
                        }

                        Console.WriteLine(string.Create(
                            CultureInfo.InvariantCulture,
                            $"{value3}…1{Name6[value6],-18}…2{Name6[value7],-16}…3{Name5(value8):F3}…4{value8.Min():F3}…5"
                            + $"…6{Name5(value9):F3}…7{value18:F4}…8{value16:F3}…9{value17:F3}…10"
                            + $"…11{value13:F3}…12{value14:F3}…13{value15:F3}…14{value19}…15"
                            + $"…16{value20}…17{value21}"));
                    }

                    return value4;
                }
            // END_CITED
                    private static readonly string[] Name6 = default!;
                    private static double Name3(double[] value22, int value23, int value24, int value25) { return default!; }
                    private static double Name5(global::System.ReadOnlySpan<double> value26) { return default!; }
                    private static double Name4(global::System.ReadOnlySpan<double> value27) { return default!; }
                }
            }

            """";

        private const string Source0872 =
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
            namespace CanonicalCase_0872
            {
                internal static unsafe partial class Name12
                {
            // BEGIN_CITED
                private static (double Name1, double Name2, long Name3) Name11(int value1, int value2, int value3, Name4<int> value4)
                {
                    TimeSpan value5 = Environment.CpuUsage.TotalTime;
                    long value6 = GC.GetAllocatedBytesForCurrentThread();
                    long value7 = Stopwatch.GetTimestamp();

                    long value8 = value1 switch
                    {
                        0 => Name5(value2, value3),
                        1 => Name6(value2, value3),
                        2 => Name7(value2, value3, value4),
                        3 => Name8(value2, value3),
                        4 => Name9(value2, value3),
                        _ => Name10(value2, value3)   // <- MUST-NOT-FIRE here
                    };

                    double value9 = Stopwatch.GetElapsedTime(value7).TotalMilliseconds;
                    long value10 = GC.GetAllocatedBytesForCurrentThread() - value6;
                    double value11 = (Environment.CpuUsage.TotalTime - value5).TotalMilliseconds;
                    GC.KeepAlive(value8);
                    return (value9 * 1_000_000.0 / value3, value11 * 1_000_000.0 / value3, value10);
                }
            // END_CITED
                    private static long Name5(int value12, int value13) { return default!; }
                    private static long Name6(int value14, int value15) { return default!; }
                    private static long Name7(int value16, int value17, Name4<int> value18) { return default!; }
                    private static long Name8(int value19, int value20) { return default!; }
                    private static long Name9(int value21, int value22) { return default!; }
                    private static long Name10(int value23, int value24) { return default!; }
                }
                public unsafe partial class Name4<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0873 =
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
            namespace CanonicalCase_0873
            {
                internal static unsafe partial class Name11
                {
            // BEGIN_CITED
                private static long Name10(int value1, int value2) => value1 switch
                {
                    0 => Name1<Name2>(value2),
                    1 => Name1<Name3>(value2),
                    2 => Name1<Name4>(value2),
                    3 => Name1<Name5>(value2),
                    4 => Name1<Name6>(value2),
                    5 => Name1<Name7>(value2),
                    6 => Name1<Name8>(value2),
                    _ => Name1<Name9>(value2)   // <- MUST-NOT-FIRE here
                };
            // END_CITED
                    private static long Name1<TParam1>(int value3) where TParam1 : struct, Name11.Name12 { return default!; }
                    private unsafe partial interface Name12
                    {
                    }
                    private unsafe readonly partial struct Name2 : Name11.Name12
                    {
                    }
                    private unsafe readonly partial struct Name3 : Name11.Name12
                    {
                    }
                    private unsafe readonly partial struct Name4 : Name11.Name12
                    {
                    }
                    private unsafe readonly partial struct Name5 : Name11.Name12
                    {
                    }
                    private unsafe readonly partial struct Name6 : Name11.Name12
                    {
                    }
                    private unsafe readonly partial struct Name7 : Name11.Name12
                    {
                    }
                    private unsafe readonly partial struct Name8 : Name11.Name12
                    {
                    }
                    private unsafe readonly partial struct Name9 : Name11.Name12
                    {
                    }
                }
            }

            """";

        private const string Source0874 =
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
            namespace CanonicalCase_0874
            {
                public unsafe partial class Name1<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public void Dispose() { }
                }
                internal static unsafe partial class Name12
                {
            // BEGIN_CITED
                private static long Name11(int value1, int value2, Name1<int> value3) => value1 switch
                {
                    0 => Name2<Name3>(value2, value3),
                    1 => Name2<Name4>(value2, value3),
                    2 => Name2<Name5>(value2, value3),
                    3 => Name2<Name6>(value2, value3),
                    4 => Name2<Name7>(value2, value3),
                    5 => Name2<Name8>(value2, value3),
                    6 => Name2<Name9>(value2, value3),
                    _ => Name2<Name10>(value2, value3)   // <- MUST-NOT-FIRE here
                };
            // END_CITED
                    private static long Name2<TParam2>(int value4, Name1<int> value5) where TParam2 : struct, Name12.Name13 { return default!; }
                    private unsafe readonly partial struct Name10 : Name12.Name13
                    {
                    }
                    private unsafe partial interface Name13
                    {
                    }
                    private unsafe readonly partial struct Name3 : Name12.Name13
                    {
                    }
                    private unsafe readonly partial struct Name4 : Name12.Name13
                    {
                    }
                    private unsafe readonly partial struct Name5 : Name12.Name13
                    {
                    }
                    private unsafe readonly partial struct Name6 : Name12.Name13
                    {
                    }
                    private unsafe readonly partial struct Name7 : Name12.Name13
                    {
                    }
                    private unsafe readonly partial struct Name8 : Name12.Name13
                    {
                    }
                    private unsafe readonly partial struct Name9 : Name12.Name13
                    {
                    }
                }
            }

            """";

        private const string Source0875 =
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
            namespace CanonicalCase_0875
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static int Name1(int value1, bool value2) =>
                    !value2
                        ? (value1 <= 1024 ? 1_000_000 : 400_000)
                        : value1 switch
                        {
                            <= 64 => 400_000,
                            <= 1024 => 150_000,
                            _ => 32_000   // <- MUST-NOT-FIRE here
                        };
            // END_CITED
                }
            }

            """";

        private const string Source0876 =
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
            namespace CanonicalCase_0876
            {
                public unsafe partial class Name1<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public void Dispose() { }
                }
                internal static unsafe partial class Name12
                {
            // BEGIN_CITED
                private static long Name11(int value1, int value2, int value3, bool value4, int value5, Name1<int> value6) =>
                    value2 switch
                    {
                        0 => Name2<Name3>(value1, value3, value4, value5, value6),
                        1 => Name2<Name4>(value1, value3, value4, value5, value6),
                        2 => Name2<Name5>(value1, value3, value4, value5, value6),
                        3 => Name2<Name6>(value1, value3, value4, value5, value6),
                        4 => Name2<Name7>(value1, value3, value4, value5, value6),
                        5 => Name2<Name8>(value1, value3, value4, value5, value6),
                        6 => Name2<Name9>(value1, value3, value4, value5, value6),
                        _ => Name2<Name10>(value1, value3, value4, value5, value6),   // <- MUST-NOT-FIRE here
                    };
            // END_CITED
                    private static long Name2<TParam2>(int value7, int value8, bool value9, int value10, Name1<int> value11) where TParam2 : struct, Name12.Name13 { return default!; }
                    private unsafe readonly partial struct Name10 : Name12.Name13
                    {
                    }
                    private unsafe partial interface Name13
                    {
                    }
                    private unsafe readonly partial struct Name3 : Name12.Name13
                    {
                    }
                    private unsafe readonly partial struct Name4 : Name12.Name13
                    {
                    }
                    private unsafe readonly partial struct Name5 : Name12.Name13
                    {
                    }
                    private unsafe readonly partial struct Name6 : Name12.Name13
                    {
                    }
                    private unsafe readonly partial struct Name7 : Name12.Name13
                    {
                    }
                    private unsafe readonly partial struct Name8 : Name12.Name13
                    {
                    }
                    private unsafe readonly partial struct Name9 : Name12.Name13
                    {
                    }
                }
            }

            """";

        private const string Source0877 =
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
            namespace CanonicalCase_0877
            {
                internal unsafe partial class Name2
                {
                    private int Name8;
                    private bool Name7;
                    internal void Name6(string value29) { }
                            internal static int Name3(string value12, string value13, int value14, int value8, int value15, Func<Name2, int, long> value16, Action<Name2> value17)
                {
                    Name2 value18 = new();
                    long value19 = 0;
                    Thread[] value20 = new Thread[value14 + value8];
                    for (int value21 = 0; value21 < value20.Length; value21++)
                    {
                        int value22 = value21;
                        value20[value21] = new Thread(() =>
                        {
                            try
                            {
                                Interlocked.Add(ref value19, value16(value18, value22));
                            }
                            catch (Exception value23)
                            {
                                value18.Name6($"{value12}…1{value13}…2{value22}…3{value23}");
                            }
                        })
                        { IsBackground = true };
                        value20[value21].Start();
                    }

                    Stopwatch value24 = Stopwatch.StartNew();
                    Thread.Sleep(TimeSpan.FromSeconds(value15));
                    Volatile.Write(ref value18.Name7, true);
                    TimeSpan value25 = value24.Elapsed + TimeSpan.FromSeconds(30);
                    bool value26 = false;
                    foreach (Thread value27 in value20)
                    {
                        if (!value27.Join(TimeSpan.FromTicks(Math.Max(0, (value25 - value24.Elapsed).Ticks))))
                        {
                            value26 = true;
                            value18.Name6($"{value12}…4{value13}…5");
                        }
                    }

                    if (!value26)
                    {
                        try
                        {
                            value17(value18);
                        }
                        catch (Exception value28)
                        {
                            value18.Name6($"{value12}…6{value13}…7{value28}");
                        }
                    }

                    Console.WriteLine(FormattableString.Invariant($"{value12}…8{value13}…9{value14}…10{value15}…11{value19 / (double)value15:F0}…12{value18.Name8}"));
                    return value18.Name8 == 0 ? 0 : 1;
                }
                    public Name2() { }
                }
                internal static unsafe partial class Name9
                {
            // BEGIN_CITED
                internal static int Name1(int value1, int value2, string value3)
                {
                    if (value3 is "…1")
                    {
                        int value4 = 0;
                        foreach (string value5 in (string[])["…2", "…3", "…4"])
                        {
                            value4 |= Name1(value1, value2, value5);
                        }

                        return value4;
                    }

                    if (value3 is not ("…5" or "…6" or "…7"))
                    {
                        throw new ArgumentException("…8", nameof(value3));
                    }

                    ConcurrentDictionary<nint, byte> value6 = new();
                    bool value7 = value3 is "…9";
                    return Name2.Name3(
                        "…10",
                        value3,
                        value1,
                        value8: 0,
                        value2,
                        (value9, value10) => value3 switch
                        {
                            "…11" when value10 / 2 % 2 == 1 => value10 % 2 == 0 ? Name4<int>(value9, value10, value6) : Name4<byte>(value9, value10, value6),
                            _ => value10 % 2 == 0 ? Name5<int>(value9, value10, value6, long.MaxValue, value7) : Name5<byte>(value9, value10, value6, long.MaxValue, value7),   // <- MUST-NOT-FIRE here
                        },
                        static value11 => { });
                }
            // END_CITED
                    private static long Name5<TParam1>(Name2 value30, int value31, global::System.Collections.Concurrent.ConcurrentDictionary<nint, byte> value32, long value33, bool value34) where TParam1 : unmanaged, global::System.Numerics.INumber<TParam1> { return default!; }
                    private static long Name4<TParam2>(Name2 value35, int value36, global::System.Collections.Concurrent.ConcurrentDictionary<nint, byte> value37) where TParam2 : unmanaged, global::System.Numerics.INumber<TParam2> { return default!; }
                }
            }

            """";

        private const string Source0878 =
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
            namespace CanonicalCase_0878
            {
                internal static unsafe partial class Name8
                {
                    private unsafe partial record Name1
                    {
                        public int Name4 { get; init; }
                        public global::Microsoft.CodeAnalysis.CSharp.CSharpCompilation Name6 { get; init; }
                    }
                    private unsafe partial record Name2
                    {
                        public global::Microsoft.CodeAnalysis.CSharp.CSharpCompilation Name5 { get; init; }
                    }
                    private unsafe partial class Name9
                    {
            // BEGIN_CITED
                    internal bool Name7(Name1 value1, out Name2? value2)
                    {
                        if (Name3.TryGetValue(value1.Name4, out Name2? value3)   // <- MUST-NOT-FIRE here
                            && ReferenceEquals(value3.Name5, value1.Name6))
                        {
                            value2 = value3;
                            return true;
                        }

                        value2 = null;
                        return false;
                    }
            // END_CITED
                        private readonly global::System.Collections.Generic.Dictionary<int, Name8.Name2> Name3 = default!;
                    }
                }
            }

            """";

        private const string Source0879 =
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
            namespace CanonicalCase_0879
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static int Name1(int value1, bool value2)
                {
                    if (!value2)
                    {
                        return value1 <= 4096 ? 200_000 : 100_000;
                    }

                    return value1 switch
                    {
                        <= 64 => 500_000,
                        <= 4096 => 40_000,
                        <= 131072 => 4_000,
                        _ => 256,   // <- MUST-NOT-FIRE here
                    };
                }
            // END_CITED
                }
            }

            """";

        private const string Source0880 =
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
            namespace CanonicalCase_0880
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static int Name1(int value1, int value2) =>
                    Math.Min(
                        value2,
                        value1 switch
                        {
                            < 65536 => value2,
                            <= 131072 => 512,
                            _ => 64,   // <- MUST-NOT-FIRE here
                        });
            // END_CITED
                }
            }

            """";

        private const string Source0881 =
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
            namespace CanonicalCase_0881
            {
                internal static unsafe partial class Name16
                {
            // BEGIN_CITED
                private static long Name15(string value1, Name1 value2, int value3, int value4, bool value5, int value6, int value7)
                {
                    if (!string.Equals(value1, "…1", StringComparison.Ordinal))
                    {
                        throw new ArgumentException(value1, nameof(value1));
                    }

                    int value8 = value3 switch
                    {
                        0 => Name2.Name3(Name4),
                        1 => Name5.Name6(Name4),
                        2 => Name7.Name8(Name4),
                        _ => Name9.Name10(Name4),   // <- MUST-NOT-FIRE here
                    };
                    Interlocked.Add(ref Name11, value8);

                    if (value7 == 1)
                    {
                        Name12(value2, value3, value4, value5, value6);
                    }
                    else
                    {
                        Name13(value7).Name14(value2, value3, value4, value5, value6);
                    }

                    return (long)value6 * value7;
                }
            // END_CITED
                    private static long Name11;
                    private static int Name4;
                    private static void Name12(Name16.Name1 value9, int value10, int value11, bool value12, int value13) { }
                    private static Name16.Name17 Name13(int value14) { return default!; }
                    private enum Name1
                    {
                        Name18 = 0,
                        Name19 = 1,
                        Name20 = 2,
                    }
                    private unsafe partial class Name17 : global::System.IDisposable
                    {
                        public void Name14(Name16.Name1 value15, int value16, int value17, bool value18, int value19) { }
                        public void Dispose() { }
                    }
                    private unsafe readonly partial struct Name2
                    {
                        public static int Name3(int value20) { return default!; }
                    }
                    private unsafe readonly partial struct Name5
                    {
                        public static int Name6(int value21) { return default!; }
                    }
                    private unsafe readonly partial struct Name7
                    {
                        public static int Name8(int value22) { return default!; }
                    }
                    private unsafe readonly partial struct Name9
                    {
                        public static int Name10(int value23) { return default!; }
                    }
                }
            }

            """";

        private const string Source0882 =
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
            namespace CanonicalCase_0882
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
                        catch (Exception value41)   // <- MUST-FIRE here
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
                        if (value13 is not null || !value44)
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

        private const string Source0883 =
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
            namespace CanonicalCase_0883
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
                internal sealed unsafe partial class Name175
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
                                                Math.Max(   // <- MUST-FIRE here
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
                    private sealed unsafe partial class Name157
                    {
                        internal Name180<Name20> Name72 { get; private set; }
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
                        private Name33 _req;
                        private int _minimumCount;
                        private int _batchCap;
                        private long _startDemand;
                        internal int BatchCount { get; private set; }
                        internal long BatchDemand { get; private set; }
                        internal Name157()
                        {
                            Name72 = BuildSpan;
                        }
                        internal void Name66(Name33 value165, global::System.Action<Name34> value166, global::System.Collections.Generic.List<Name125>? value167, int value168, long value169, int value170, int value171, long value172)
                        {
                            _req = value165;
                            _startDemand = value169;
                            _minimumCount = value170;
                            _batchCap = value171;
                            BatchCount = 0;
                            BatchDemand = 0;
                        }
                        internal void Name169()
                        {
                            _req = default;
                            _startDemand = 0;
                            _minimumCount = 0;
                            _batchCap = 0;
                            BatchCount = 0;
                            BatchDemand = 0;
                        }
                        private void BuildSpan(scoped Name188<Name20> cells)
                        {
                            while (BatchCount < _batchCap && (_startDemand + BatchDemand < _req.Name128 || BatchCount < _minimumCount))
                            {
                                BatchDemand += 1;
                                BatchCount += 1;
                            }
                        }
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

        private const string Source0884 =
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
            namespace CanonicalCase_0884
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
                                    catch (OutOfMemoryException value41)   // <- MUST-NOT-FIRE here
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

        private const string Source0885 =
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
            namespace CanonicalCase_0885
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
                                    catch (Name116 value42)   // <- MUST-NOT-FIRE here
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

        private const string Source0886 =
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
            namespace CanonicalCase_0886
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
                                    catch (InvalidDataException value43)   // <- MUST-NOT-FIRE here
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

        private const string Source0887 =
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
            namespace CanonicalCase_0887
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
                                    catch (Exception value44)   // <- MUST-NOT-FIRE here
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

        private const string Source0888 =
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
            namespace CanonicalCase_0888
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
                                        Math.Max(   // <- MUST-FIRE here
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

        private const string Source0889 =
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
            namespace CanonicalCase_0889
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
                                        Math.Max(   // <- MUST-FIRE here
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

        [Fact(DisplayName = "CC-0840")]
        public Task CC0840Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0840",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0840,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0841")]
        public Task CC0841Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0841",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0841,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0842")]
        public Task CC0842Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0842",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0842,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0843")]
        public Task CC0843Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0843",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0843,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0844")]
        public Task CC0844Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0844",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0844,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0845")]
        public Task CC0845Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0845",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0845,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0846")]
        public Task CC0846Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0846",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0846,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0847")]
        public Task CC0847Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0847",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0847,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0848")]
        public Task CC0848Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0848",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0848,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0849")]
        public Task CC0849Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0849",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0849,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0850")]
        public Task CC0850Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0850",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0850,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0851")]
        public Task CC0851Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0851",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0851,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0852")]
        public Task CC0852Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0852",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0852,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0853")]
        public Task CC0853Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0853",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0853,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0854")]
        public Task CC0854Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0854",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0854,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0855")]
        public Task CC0855Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0855",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0855,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0856")]
        public Task CC0856Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0856",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0856,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0857")]
        public Task CC0857Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0857",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0857,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0858")]
        public Task CC0858Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0858",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0858,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0859")]
        public Task CC0859Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0859",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0859,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0860")]
        public Task CC0860Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0860",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0860,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0861")]
        public Task CC0861Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0861",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0861,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0862")]
        public Task CC0862Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0862",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0862,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0863")]
        public Task CC0863Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0863",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0863,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0864")]
        public Task CC0864Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0864",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0864,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0865")]
        public Task CC0865Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0865",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0865,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0866")]
        public Task CC0866Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0866",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0866,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0867")]
        public Task CC0867Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0867",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0867,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0868")]
        public Task CC0868Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0868",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0868);

        [Fact(DisplayName = "CC-0869")]
        public Task CC0869Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0869",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0869);

        [Fact(DisplayName = "CC-0870")]
        public Task CC0870Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0870",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0870);

        [Fact(DisplayName = "CC-0871")]
        public Task CC0871Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0871",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0871);

        [Fact(DisplayName = "CC-0872")]
        public Task CC0872Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0872",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0872);

        [Fact(DisplayName = "CC-0873")]
        public Task CC0873Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0873",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0873);

        [Fact(DisplayName = "CC-0874")]
        public Task CC0874Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0874",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0874);

        [Fact(DisplayName = "CC-0875")]
        public Task CC0875Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0875",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0875);

        [Fact(DisplayName = "CC-0876")]
        public Task CC0876Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0876",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0876);

        [Fact(DisplayName = "CC-0877")]
        public Task CC0877Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0877",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0877);

        [Fact(DisplayName = "CC-0878")]
        public Task CC0878Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0878",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0878,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0879")]
        public Task CC0879Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0879",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0879);

        [Fact(DisplayName = "CC-0880")]
        public Task CC0880Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0880",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0880);

        [Fact(DisplayName = "CC-0881")]
        public Task CC0881Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0881",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0881);

        [Fact(DisplayName = "CC-0882")]
        public Task CC0882Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0882",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSwallow,
                Source0882);

        [Fact(DisplayName = "CC-0883")]
        public Task CC0883Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0883",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0883);

        [Fact(DisplayName = "CC-0884")]
        public Task CC0884Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0884",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0884);

        [Fact(DisplayName = "CC-0885")]
        public Task CC0885Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0885",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0885);

        [Fact(DisplayName = "CC-0886")]
        public Task CC0886Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0886",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0886);

        [Fact(DisplayName = "CC-0887")]
        public Task CC0887Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0887",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0887);

        [Fact(DisplayName = "CC-0888")]
        public Task CC0888Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0888",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0888);

        [Fact(DisplayName = "CC-0889")]
        public Task CC0889Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0889",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0889);
    }
}
