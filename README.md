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

```xml
<ItemGroup>
  <PackageReference Include="Supprocom.UnnecessaryGuardGuard" Version="0.1.0" PrivateAssets="all" />
</ItemGroup>
```

Install the `ugg` command, used for reports and proofs:

```bash
dotnet tool install --global Supprocom.UnnecessaryGuardGuard.Tool --version 0.1.0
```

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
UGG1001 Error line 14: 'order is null' is never true here: order is not null. Delete this check.
```

The only caller passes a new order, so `order` is never null here and the check can't fire. Delete it.

A limit:

```csharp
foreach (var order in openOrders.Take(50))
    await CancelAsync(order);
```

```
UGG7001 Warning line 22: This Take bound is the literal 50. Take it from configuration, or write it as its source. Only if it really can't be either, explain it with '// UGG override: UGG7001' and Why:.
```

The 51st open order is never cancelled, and the code doesn't say why it stops at 50. The fix reads the number from
configuration:

```csharp
[UnnecessaryGuardGuard.Configuration]
public sealed class CancelOptions
{
    public required int MaxCancelsPerRun { get; init; }
}

foreach (var order in openOrders.Take(_options.MaxCancelsPerRun))
    await CancelAsync(order);
```

A silent narrowing:

```csharp
public static decimal Fee(decimal? rate) => TakerFee(rate);

private static decimal TakerFee(decimal? rate) => rate ?? 0m;
```

A missing rate becomes no fee, and nothing records it. UGG reports:

```
UGG3103 Warning line 10: [silent narrowing] When this check fails, the constant 0m takes the tested value's place and nothing records it. Make the failure visible: throw; or log it; or count it or store the reason, and print, log or throw on that. Only if this branch really can't do any of these, explain it with '// UGG override: UGG3103' and Guard:, From:, Not fixed there:, Proof: and Trace:.
```

The fix makes the case visible:

```csharp
private static decimal TakerFee(decimal? rate) =>
    rate ?? throw new ArgumentNullException(nameof(rate), "No taker fee rate is known.");
```

The missing rate now throws, so UGG reports no finding. `ugg prove` later checks that at least one test fails when that branch is
removed.

## What UGG reports

| Findings | What they report | Default severity |
|---|---|---|
| UGG1001-UGG1003 | A guard, or a part of one, that never fires, or that a later check covers always or in some cases | Error |
| UGG2001-UGG2003 | A guard in the wrong place: inside a loop it doesn't depend on, repeated on every path from one point, or outside the boundary that creates the value | Error |
| UGG3103-UGG3106, UGG3002 | A replace, clamp, skip, swallow or drop that leaves no trace (see [Narrowings and limits](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/narrowings-and-limits.md)) | Warning |
| UGG3003, UGG3004 | An override missing a line its ID requires; an override that is no longer needed | Error |
| UGG4001-UGG4003 | Dynamic dispatch; an untyped value read outside a boundary; type checking switched off (`#nullable disable`, `!`) | Error |
| UGG5001-UGG5003 | A value that may be null is dereferenced, or written into a non-null declaration; a non-null member is unset when a constructor exits | Error |
| UGG6001-UGG6003 | A value not proven to meet a `[Finite]`, `[InRange]`, `[NotEmpty]` or `[PropagatesNonFinite]` contract | Error |
| UGG7001-UGG7005 | A limit written as a literal instead of read from configuration (see [Narrowings and limits](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/narrowings-and-limits.md)) | Warning |
| UGG9002, UGG9004, UGG9005 | Analyzers switched off or UGG's build inputs missing; a test project referenced by production code, or a test project that is packable | Error |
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
threads, or public members of a library. Each suggestion names that reason. To make them warnings or errors:

```ini
[*.cs]
dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Uncertainty.severity = warning
```

Be careful with this, as with raising warnings to errors. If your codebase relies on such loose practices, this will
likely produce a very large number of findings and lead to massive refactors, and a coding agent will start on them as
soon as the build fails. Only do it if you know what you are doing and you are aware of the costs that are
about to be incurred. We personally believe your codebase is better off without these uncertainties, but even reducing
them may introduce new bugs or functionality narrowings, for example an agent that removes an uncertainty by removing a
feature you depend on: it makes a public method private and breaks callers outside your solution, or drops the reflection
that loads your plugins. So it has to be done very carefully.

Don't raise the UGGO diagnostics, which mark each override, to errors: every override would then fail the build. See
[Boundaries, overrides and severity](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/boundaries-and-overrides.md).

## Documentation

- [Narrowings and limits](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/narrowings-and-limits.md): which narrowings are reported and why, and why every limit is configuration.
- [Boundaries, overrides and severity](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/boundaries-and-overrides.md): where untyped input is read, how to explain a finding, and how severity is chosen.
- [The ugg command](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/the-ugg-command.md): `ugg report` and `ugg prove`.

## Using it with the .NET analyzers

**CA1062.** With `AnalysisMode` set to `All` (or `latest-all`), the .NET analyzer CA1062 asks for a null check on every
public method's arguments. UnnecessaryGuardGuard reports those checks as unnecessary when the nullable annotations already
rule out null. Switch CA1062 off in projects that use UnnecessaryGuardGuard:

```ini
[*.cs]
dotnet_diagnostic.CA1062.severity = none
```

## Building from source

Build with the .NET 10 SDK. `global.json` pins 10.0.100 with roll-forward to the latest feature band.

## License

GNU Affero General Public License, version 3 only. See [LICENSE](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/LICENSE) for the complete terms and
[NOTICE](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/NOTICE) for the project notice and source offer. A commercial license is also available as an
alternative to the AGPL-3.0; see the [COMMERCIAL-LICENSE](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/COMMERCIAL-LICENSE) file.
