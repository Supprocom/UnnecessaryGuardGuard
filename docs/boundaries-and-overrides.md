# Boundaries, overrides and severity

## Boundaries

A boundary is the method that turns untyped input into typed values, for example a parser or a message handler. Mark it
with an attribute named `UnnecessaryGuardGuard.GuardBoundaryAttribute`. UGG matches it by full name, so declare it in your
project:

```csharp
namespace UnnecessaryGuardGuard
{
    [System.AttributeUsage(System.AttributeTargets.Method | System.AttributeTargets.Constructor)]
    internal sealed class GuardBoundaryAttribute : System.Attribute { }
}
```

Inside a boundary, untyped reads are allowed. Outside one, a value is read with a type check (a pattern or a `Try*`
method) whose failure is traced, or it is reported. The contract attributes `Finite`, `InRange`, `NotEmpty` and
`PropagatesNonFinite` are matched the same way, in the `UnnecessaryGuardGuard` namespace.

## Overrides

When the code has to stay as it is, an override comment explains why, and the finding goes away. It is the only
comment UGG reads. It is a block of `//` lines directly above
the flagged statement. Its first line names the finding:

```
// UGG override: <ID>[, <ID>]
```

One search for `// UGG override:` finds every one.

An override needs only a `Why:` line.

```csharp
// UGG override: UGG3002
// Why: skips padding rows, which the layout adds after the last real row; padding is not data.
if (row.IsPadding) continue;
```

An override that is no longer needed is reported (UGG3004): a guard the code no longer has, or one that now leaves a trace, takes its override with it.

Each override comment raises a UGGO suggestion at its header (UGGO1001 and so on, in the categories
`UnnecessaryGuardGuard.Overrides.Class1` to `.Class8`), so overrides stay visible.

**Don't raise the UGGO diagnostics to errors**: by ID, by category, or with a bulk setting such as
`dotnet_analyzer_diagnostic.severity = error`. Every override would then fail the build. If you raise them to warnings to
review overrides in build output, exempt them from warnings-as-errors:

```xml
<PropertyGroup>
  <WarningsNotAsErrors>$(WarningsNotAsErrors);UGGO1001;UGGO1002</WarningsNotAsErrors>
</PropertyGroup>
```

## Severity

Every severity UGG gives is a default. You can raise or lower any finding, by ID or by category, or switch it off, with
the usual .NET settings: an `.editorconfig` or global config, a ruleset, `NoWarn`, `#pragma warning disable`,
`[SuppressMessage]` or a diagnostic suppressor. Warnings-as-errors applies as usual.

By default:
- unnecessary and misplaced guards (UGG1001-UGG2003, except UGG1004) are warnings;
- an override that is no longer needed (UGG3004) is a warning;
- limit findings (UGG7001-UGG7004) are warnings;
- a limit missing configuration or a trace (UGG7006) is Information.

## Your own logger

A call to `ILogger`, the console or `Trace` counts as a trace of a skipped or replaced value. So does one to `Debug`, in builds that define `DEBUG`. For another logging library, name its methods in `.editorconfig` or a global config, by documentation ID, separated by `|`:

```
ugg_logger_methods = M:Serilog.Log.Warning(System.String)|M:Serilog.Log.Error(System.String)
```

Each overload is its own entry. UGG9007 reports an entry that is not a method's documentation ID, or names a method that its type does not have. An entry for a type the project doesn't reference is ignored, so a misspelt type shows only as calls that don't count as a trace.
