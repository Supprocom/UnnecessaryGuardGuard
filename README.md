# Supprocom.UnnecessaryGuardGuard

Code is increasingly written by people or agents other than the ones who designed it, and they add limits and checks
nobody asked for: a cap on rows read, a default that replaces a bad value, an exception caught and dropped. The program
keeps running, and nothing shows it.

Some of these lines are needed, so no rule can reject them all. UnnecessaryGuardGuard (UGG), a Roslyn analyzer for C#,
makes that unintended behaviour detectable instead. It reports checks that never fire or sit in the wrong place,
narrowings that leave no trace, literal limits that should be configuration, and gaps in type and null safety. Even the
harmless ones don't stay harmless: a check that can't fire today starts changing results once new code reaches it, and a
hidden limit becomes a bug once the program outgrows it.

A finding goes away when the code is fixed, or when an override comment explains why it stays.

## Install

Add the analyzer to each project:

```bash
dotnet add package Supprocom.UnnecessaryGuardGuard
```

Install the `ugg` command, used for reports:

```bash
dotnet tool install --global Supprocom.UnnecessaryGuardGuard.Tool
```

`ugg report My.slnx --inject` also checks projects that don't use the package, except test projects. It doesn't change your project files, and no setting hides a finding.

Requirements:
- the .NET 10 SDK or later;
- nullable reference types switched on (`<Nullable>enable</Nullable>`); a project without it gets UGG4003.

## A first example

A check that can't fire:

```csharp
public static void Run() => Submit(new Order());

private static void Submit(Order order)
{
    ArgumentNullException.ThrowIfNull(order);
    // ...
}
```

```
UGG1001 Warning line 14: 'order is null' is never true here: order is not null (from the caller at A.cs:10). Delete this check.
```

The only caller passes a new order, so `order` is never null here and the check can't fire. Run your tests before you delete it.

A limit:

```csharp
foreach (var order in openOrders.Take(50))
    await CancelAsync(order);
```

```
UGG7001 Warning line 22: This Take bound is the literal 50, and nothing records when it's reached. Take it from configuration, write it as its source, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.
```

The 51st open order is never cancelled, and the code doesn't say why it stops at 50. The fix reads the number from
configuration:

```csharp
using System.Text.Json;

public sealed record CancelOptions { public required int MaxCancelsPerRun { get; init; } }

var options = JsonSerializer.Deserialize<CancelOptions>(File.ReadAllText("cancel.json"))
    ?? throw new InvalidOperationException("cancel.json is empty.");

foreach (var order in openOrders.Take(options.MaxCancelsPerRun))
    await CancelAsync(order);
```

A silent narrowing:

```csharp
public static decimal Fee(decimal? rate) => TakerFee(rate);

private static decimal TakerFee(decimal? rate) => rate ?? 0m;
```

A missing rate becomes no fee, and nothing records it. UGG reports:

```
UGG3103 Warning line 10: [silent narrowing] When this check fails, the constant 0m takes the tested value's place and nothing records it. Make the failure visible: throw; or log it; or count it or store the reason, and print, log or throw on that. Only if this branch really can't do any of these, explain it with '// UGG override: UGG3103' and Why:.
```

UGG also reports the `0m` itself (UGG7001), because the value is written into the code and nothing says when it's used. The
fix below removes both findings.

The fix makes the case visible:

```csharp
private static decimal TakerFee(decimal? rate) =>
    rate ?? throw new ArgumentNullException(nameof(rate), "No taker fee rate is known.");
```

The missing rate now throws, so UGG reports no finding.

## It must never cost you a guard you need

UnnecessaryGuardGuard must never tell you to delete a guard that your code needs, or might need. It calls a guard
unnecessary only when it has proven that it is. Where a doubt remains, it says nothing, or gives a suggestion that names
what might still need the guard.

Take the null check in the first example. Make `Submit` a public method of a public class in a library, and there's no
finding: any caller can now pass null, so the check counts as needed.

We test this thoroughly. Dozens of test cases contain a guard that is needed or might be needed, and UnnecessaryGuardGuard must not fire on any of them. You can read them all in the
[repository](https://github.com/Supprocom/UnnecessaryGuardGuard/tree/main/UnnecessaryGuardGuard.Tests/CanonicalCases).
Whenever we discover a case where it advises removing a guard that might be needed, we immediately turn it into a new
test case that must not fire, and fix it in a patch.

**If you find such a case, please [open an issue](https://github.com/Supprocom/UnnecessaryGuardGuard/issues) on GitHub, even
if you aren't sure.**

## What UGG reports

| Findings | What they report | Default severity |
|---|---|---|
| UGG1001-UGG1003 | A guard, or a part of one, that never fires, or that a later check covers always or in some cases | Warning |
| UGG1004 | A guard that looks unnecessary, but UGG can't rule out a route that would need it; the message names the route | Information |
| UGG1005 | A part of a guard that is always true when it's reached | Warning |
| UGG2001-UGG2003 | A guard in the wrong place: inside a loop it doesn't depend on, repeated on every path from one point, or outside the boundary that creates the value | Warning |
| UGG3102 | A reject that leaves no trace: a guard or `switch` arm that returns `false`, or a guard, arm or `catch` that returns `null` where the result may be null (see [Narrowings and limits](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/narrowings-and-limits.md)) | Information |
| UGG3103-UGG3106, UGG3002 | A replace, clamp, skip, swallow or drop that leaves no trace (see [Narrowings and limits](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/narrowings-and-limits.md)) | Warning |
| UGG3003, UGG3004 | An override missing a line its ID requires; an override that is no longer needed | Warning |
| UGG4001-UGG4003 | Dynamic dispatch; an untyped value read outside a boundary; type checking switched off (`#nullable disable`, `!`) | Warning |
| UGG5001-UGG5003 | A value that may be null is dereferenced, or written into a non-null declaration; a non-null member is unset when a constructor exits | Warning |
| UGG6001-UGG6003 | A value not proven to meet a `[Finite]`, `[InRange]`, `[NotEmpty]` or `[PropagatesNonFinite]` contract | Warning |
| UGG7001-UGG7004 | A limit written as a literal, with nothing recorded when it's reached (see [Narrowings and limits](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/narrowings-and-limits.md)) | Warning |
| UGG7006 | A limit that comes from configuration with nothing logging or throwing when it's reached, or that logs or throws with its number written in the code | Information |
| UGG8001 | A method that throws away all its work as soon as the elements of its input differ, without a trace | Warning |
| UGG9002, UGG9004, UGG9005 | Analyzers switched off or UGG's build inputs missing; a test project referenced by production code, or a test project that is packable | Warning |
| UGG9007 | A `ugg_limit_*` setting that isn't a whole number of 0 or more, or that is below UGG's own default where a lower value would hide findings; a `ugg_logger_methods` entry that can't name a method | Warning |
| UGG0001 | One summary line per project | Information |

## Checking AI-generated code?

AI coding assistants often add arbitrary limits and defaults. Make UnnecessaryGuardGuard's
warnings fail the build, in one of two ways:

- treat warnings as errors in the projects that hold AI-generated code:

  ```xml
  <PropertyGroup>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
  ```

- or raise only UnnecessaryGuardGuard's narrowing warnings to errors:

  ```ini
  [*.cs]
  dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Narrowing.Silent.severity = error
  ```

You can raise UnnecessaryGuardGuard's information-level suggestions too. UGG gives one where it can't prove a guard
unnecessary because the code around it can be reached in ways UGG can't follow, such as reflection, deserializers,
threads, or the public members of a project with `<IsPackable>false</IsPackable>`. Each suggestion names that reason.
In a packable project, code outside can call the public members, so a null check on their parameters counts as needed
and gets no suggestion. To make them warnings or errors:

```ini
[*.cs]
dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Uncertainty.severity = warning
```

Raising them in a codebase that relies on these patterns can produce a very large number of findings, and a coding agent
will start on them as soon as the build fails. Work through them carefully: removing an uncertainty can remove a feature
you depend on, such as a public method that callers outside your solution use, or the reflection that loads your plugins.

Don't raise the UGGO diagnostics, which mark each override, to errors: every override would then fail the build. See
[Boundaries, overrides and severity](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/boundaries-and-overrides.md).

## Documentation

- [Narrowings and limits](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/narrowings-and-limits.md): which narrowings and limits are reported, and why.
- [Boundaries, overrides and severity](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/boundaries-and-overrides.md): where untyped input is read, how to explain a finding, and how severity is chosen.
- [The ugg command](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/the-ugg-command.md): `ugg report`.

## Building from source

Build with the .NET 10 SDK. `global.json` pins 10.0.100 with roll-forward to the latest feature band.

## License

GNU Affero General Public License, version 3 only. See [LICENSE](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/LICENSE) for the complete terms and
[NOTICE](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/NOTICE) for the project notice and source offer. A commercial license is also available as an
alternative to the AGPL-3.0; see the [COMMERCIAL-LICENSE](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/COMMERCIAL-LICENSE) file.
