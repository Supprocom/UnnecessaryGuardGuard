using System;
using Microsoft.CodeAnalysis.CSharp;

namespace UnnecessaryGuardGuard.Tests.SuppressionRoutes
{
    /// <summary>One way of trying to switch the probe's diagnostic off.</summary>
    /// <param name="Source">The C# source (one file, /src/File0.cs).</param>
    /// <param name="Options">Changes to the compilation options (SpecificDiagnosticOptions, GeneralDiagnosticOption).</param>
    /// <param name="EditorConfig">Text of a /.editorconfig file, if any.</param>
    /// <param name="GlobalConfig">Text of a /.globalconfig file, if any.</param>
    /// <param name="WithSuppressor">Whether the test DiagnosticSuppressor runs beside the probe.</param>
    internal sealed record RouteSetup(
        string Source,
        Func<CSharpCompilationOptions, CSharpCompilationOptions>? Options = null,
        string? EditorConfig = null,
        string? GlobalConfig = null,
        bool WithSuppressor = false);
}
