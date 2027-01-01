using System.Linq;
using System.Globalization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Reads the SARIF 2.1 files the compiler writes for <c>-p:ErrorLog=...,version=2.1</c>. Pure functions on strings.</summary>
    internal static class SarifReader
    {
        /// <summary>The separator between the project name and the target framework in the report's file names.</summary>
        public const char FrameworkSeparator = '@';

        /// <summary>Every UGG or UGGO result in one SARIF document, with its rule ID, level, file, 1-based line and message. The SARIF file is the compiler's ErrorLog output of the report build, read from disk by ReportCommand.ReadSarifFindingsAsync; its JSON is untyped, and this is where it is read.</summary>
        [GuardBoundary]
        public static IReadOnlyList<ReportFinding> ReadFindings(string sarifJson, string project) =>
            ReadReport(sarifJson, project).Findings;

        /// <summary>Reads the unreported-guard counts carried on the <c>UGG0001</c> result's <c>properties</c> in one SARIF document, or null when absent or incomplete.</summary>
        [GuardBoundary]
        public static UnreportedGuards? ReadUnreportedGuards(string sarifJson) =>
            ReadReport(sarifJson, string.Empty).Unreported;

        /// <summary>Reads every UGG or UGGO result and any unreported-guard counts carried on <c>UGG0001</c>'s <c>properties</c> in a single JSON parse.</summary>
        [GuardBoundary]
        public static (IReadOnlyList<ReportFinding> Findings, UnreportedGuards? Unreported) ReadReport(string sarifJson, string project)
        {
            var findings = new List<ReportFinding>();
            UnreportedGuards? unreported = null;
            using var document = JsonDocument.Parse(sarifJson);
            if (!document.RootElement.TryGetProperty("runs", out var runs) || runs.ValueKind != JsonValueKind.Array)
            {
                return (findings, null);
            }

            foreach (var run in runs.EnumerateArray())
            {
                if (!run.TryGetProperty("results", out var results) || results.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                foreach (var result in results.EnumerateArray())
                {
                    if (ReadOne(result, project) is { } finding)
                    {
                        findings.Add(finding);
                    }

                    if (unreported is null && ReadUnreportedFromResult(result) is { } counted)
                    {
                        unreported = counted;
                    }
                }
            }

            return (findings, unreported);
        }

        /// <summary>How many results each UGG rule has in one SARIF document. Other rules are left out.</summary>
        public static IReadOnlyDictionary<string, int> CountUggFindings(string sarifJson)
        {
            var counts = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var finding in ReadFindings(sarifJson, string.Empty))
            {
                counts[finding.Id] = counts.TryGetValue(finding.Id, out var count) ? count + 1 : 1;
            }

            return counts;
        }

        /// <summary>The <c>dial hits: ...</c> part of the UGG0001 summary in one SARIF document, or null when no dial was hit.</summary>
        public static string? DialHits(string sarifJson)
        {
            foreach (var finding in ReadFindings(sarifJson, string.Empty))
            {
                if (DialHitsFromMessage(finding.Message) is { } hits)
                {
                    return hits;
                }
            }

            return null;
        }

        /// <summary>Extracts <c>dial hits: ...</c> from a UGG0001 summary message, or null when no dial was hit.</summary>
        public static string? DialHitsFromMessage(string message) =>
            message.IndexOf("dial hits: ", StringComparison.Ordinal) is var start and >= 0
                ? message.Substring(start, LimitsStart(message, start) - start).TrimEnd('.')
                : null;

        /// <summary>Extracts <c>limits: ...</c> (every resolved limit with its value and source) from a UGG0001 summary message, or null when it has none.</summary>
        public static string? LimitsFromMessage(string message) =>
            message.IndexOf("limits: ", StringComparison.Ordinal) is var start and >= 0
                ? message.Substring(start, UnfinishedStart(message, start) - start).TrimEnd('.')
                : null;

        private const string UnfinishedMarker = " UGG couldn't finish ";

        private static int UnfinishedStart(string message, int from) =>
            message.IndexOf(UnfinishedMarker, from, StringComparison.Ordinal) is var at and >= 0 ? at : message.Length;

        /// <summary>The number of methods a UGG0001 summary says UGG couldn't finish (a dial stopped them), or 0.</summary>
        public static int UnfinishedFromMessage(string message)
        {
            var at = message.IndexOf(UnfinishedMarker, StringComparison.Ordinal);
            if (at < 0)
            {
                return 0;
            }

            var digits = new string(message.Substring(at + UnfinishedMarker.Length).TakeWhile(char.IsDigit).ToArray());
            return int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var count) ? count : 0;
        }

        private static int LimitsStart(string message, int from) =>
            message.IndexOf("; limits: ", from, StringComparison.Ordinal) is var limits and >= 0 ? limits : message.Length;

        /// <summary>The project name of a report file: its name without the extension and without the <c>@framework</c> part.</summary>
        public static string ProjectOf(string sarifFileName)
        {
            var name = CompilationKeyOf(sarifFileName);
            var separator = name.LastIndexOf(FrameworkSeparator);
            return separator < 0 ? name : name.Substring(0, separator);
        }

        /// <summary>The <c>project@framework</c> key of a report file: its file name without the <c>.sarif</c> extension.</summary>
        public static string CompilationKeyOf(string sarifFileName)
        {
            var name = sarifFileName;
            var slash = Math.Max(name.LastIndexOf('/'), name.LastIndexOf('\\'));
            name = name.Substring(slash + 1);
            return name.EndsWith(".sarif", StringComparison.OrdinalIgnoreCase)
                ? name.Substring(0, name.Length - ".sarif".Length)
                : name;
        }

        // One result object of that SARIF file: its properties are read here from untyped JSON.
        [GuardBoundary]
        private static ReportFinding? ReadOne(JsonElement result, string project)
        {
            if (!result.TryGetProperty("ruleId", out var rule) || rule.GetString() is not { } id)
            {
                return null;
            }

            var isCrash = ReportFinding.IsAnalyzerCrashId(id);
            if (!id.StartsWith("UGG", StringComparison.Ordinal) && !isCrash)
            {
                return null;
            }

            var level = result.TryGetProperty("level", out var levelProp) && levelProp.GetString() is { } levelText
                ? levelText
                : "warning";
            var message = result.TryGetProperty("message", out var msgObj)
                && msgObj.TryGetProperty("text", out var textProp)
                && textProp.GetString() is { } msgText
                ? msgText
                : string.Empty;
            if (isCrash && !ReportFinding.IsFromUgg(message))
            {
                return null;
            }

            var (file, line) = ReadLocation(result);
            return new ReportFinding(project, id, level, file, line, message);
        }

        // Structured unreported-guard counts attached to UGG0001 by the analyzer.
        [GuardBoundary]
        private static UnreportedGuards? ReadUnreportedFromResult(JsonElement result)
        {
            if (!result.TryGetProperty("ruleId", out var rule)
                || !string.Equals(rule.GetString(), DiagnosticIds.Summary, StringComparison.Ordinal)
                || !result.TryGetProperty("properties", out var properties)
                || properties.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            // The compiler writes a diagnostic's own properties one level down, under customProperties.
            if (properties.TryGetProperty("customProperties", out var custom) && custom.ValueKind == JsonValueKind.Object)
            {
                properties = custom;
            }

            if (!TryReadCount(properties, DiagnosticProperties.UnreportedCoalesceDefaults, out var coalesce)
                || !TryReadCount(properties, DiagnosticProperties.UnreportedConditionalAccesses, out var access)
                || !TryReadCount(properties, DiagnosticProperties.UnreportedWhereCalls, out var where)
                || !TryReadCount(properties, DiagnosticProperties.UnreportedLazyInits, out var lazy))
            {
                return null;
            }

            return new UnreportedGuards(coalesce, access, where, lazy);
        }

        [GuardBoundary]
        private static bool TryReadCount(JsonElement properties, string key, out int value)
        {
            value = 0;
            return properties.TryGetProperty(key, out var element)
                && element.ValueKind == JsonValueKind.String
                && int.TryParse(element.GetString(), NumberStyles.None, CultureInfo.InvariantCulture, out value);
        }

        // The location of one result in that SARIF file: its properties are read here from untyped JSON.
        [GuardBoundary]
        private static (string File, int Line) ReadLocation(JsonElement result)
        {
            if (!result.TryGetProperty("locations", out var locations)
                || locations.ValueKind != JsonValueKind.Array
                || locations.GetArrayLength() == 0)
            {
                return (string.Empty, 0);
            }

            var first = locations[0];
            if (!first.TryGetProperty("physicalLocation", out var physical))
            {
                return (string.Empty, 0);
            }

            var file = physical.TryGetProperty("artifactLocation", out var artifact)
                && artifact.TryGetProperty("uri", out var uriProp)
                ? PathFromUri(uriProp.GetString())
                : string.Empty;
            var line = physical.TryGetProperty("region", out var region)
                && region.TryGetProperty("startLine", out var lineProp)
                && lineProp.TryGetInt32(out var startLine)
                ? startLine
                : 0;
            return (file, line);
        }

        private static string PathFromUri(string? uriText)
        {
            if (string.IsNullOrEmpty(uriText))
            {
                return string.Empty;
            }

            return Uri.TryCreate(uriText, UriKind.Absolute, out var uri) && uri.IsFile
                ? Path.GetFullPath(uri.LocalPath)
                : Path.GetFullPath(uriText);
        }
    }
}
