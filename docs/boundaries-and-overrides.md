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

When the code has to stay as it is, an override is the only way past a UGG finding. It is also the only comment UGG
reads. It is a block of `//` lines directly above
the flagged statement. Its first line names the finding:

```
// UGG override: <ID>[, <ID>]
```

One search for `// UGG override:` finds every one.

| Overridden ID | Lines the block needs |
|---|---|
| UGG3103-UGG3106 | `Guard:`, `From:`, `Not fixed there:`, `Proof:`, `Trace:` |
| UGG3002 | `Drop:`, `Trace:` |
| any other overridable ID | `Why:` |

```csharp
// UGG override: UGG3002
// Drop: skips padding rows, which the layout adds after the last real row.
// Trace: none; padding is not data and the row count already leaves it out.
if (row.IsPadding) continue;
```

`Proof:` names the tests that fail without the guard; `ugg prove` checks them. An override that is no longer needed is an
error (UGG3004): a guard the code no longer has, or one that now leaves a trace, takes its override with it.

Each override comment raises a UGGO suggestion at its header (UGGO1001 and so on, in the categories
`UnnecessaryGuardGuard.Overrides.Class1` to `.Class7`), so overrides stay visible.

**Don't raise the UGGO diagnostics to errors**: by ID, by category, or with a bulk setting such as
`dotnet_analyzer_diagnostic.severity = error`. Every override would then fail the build. If you raise them to warnings to
review overrides in build output, exempt them from warnings-as-errors:

```xml
<PropertyGroup>
  <WarningsNotAsErrors>$(WarningsNotAsErrors);UGGO1001;UGGO1002</WarningsNotAsErrors>
</PropertyGroup>
```

## Severity: chosen, never hidden

You choose each finding's severity, by ID or by category: error, warning or suggestion. A setting that would hide a finding
gives a suggestion instead. Such settings include:
- severity `none` or `silent`;
- `NoWarn`;
- `#pragma warning disable`;
- `[SuppressMessage]`;
- a ruleset;
- a diagnostic suppressor.

Warnings-as-errors applies as usual. Three floors hold whatever you choose:
- unnecessary and misplaced guards (UGG1001-UGG2003) are always errors;
- an unneeded override (UGG3004) is always an error;
- limit findings (UGG7001-UGG7005) are at least warnings.
