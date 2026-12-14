# Supprocom.UnnecessaryGuardGuard

Code is increasingly written by people or agents other than the person who designed the architecture and wrote the spec.
That distance between designer and implementer means code can do something other than what was intended without being a
compile-time error, or even a run-time error. One of the most common ways this happens is an implementer, often an AI
agent, adding a limit or a check nobody asked for:
- a cap on how many rows are read;
- a default that quietly replaces a bad value;
- an exception that is caught and dropped.

The program keeps running, and nothing shows that anything happened.

There is no one-size-fits-all solution to this. Sometimes these lines are necessary and correct, and a rule-based analyzer
that rejected all of them would reject many good ones too. UnnecessaryGuardGuard (UGG) may instead force that undetectable,
unintended behaviour to become detectable behaviour.

UGG is a Roslyn analyzer for C#. At compile time it reports:

- checks that can never change anything, or that a later check already covers;
- checks in the wrong place, such as inside a loop they don't depend on;
- checks that replace, clamp, skip or swallow a value without leaving any trace;
- limits written as literals instead of being read from configuration;
- untyped values read outside the code that receives them, and breaks in null safety.

Some of these do no harm today, but they don't stay harmless:
- a check that can never fire stays in the code while the code grows around it. Once new code starts sending it the values
  it was written to stop, it changes what the program does, and nobody chose that change;
- a limit that is needed today becomes a bug once the program outgrows it, because it is a literal hidden in the code
  instead of a setting anyone can see and change.

A finding goes away in one of two ways:
- the code is fixed;
- an override comment directly above it explains why the code has to stay.

No setting hides a finding.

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

```csharp
static decimal TakerFee(string venue) => venue switch
{
    "binance" => 0.0010m,
    "kraken"  => 0.0026m,
    _         => 0m,
};
```

An unknown venue trades with no fee, and nothing records it. UGG reports:

```
warning UGG3103: [silent narrowing] Every value this switch doesn't list gets the constant 0 and nothing records it. ...
```

The fix makes the case visible:

```csharp
    _ => throw new ArgumentOutOfRangeException(nameof(venue), venue, "No taker fee is known for this venue."),
```

The branch now throws, so UGG reports nothing. `ugg prove` later checks that at least one test fails when that branch is
removed.

A limit:

```csharp
foreach (var order in openOrders.Take(50))
    await CancelAsync(order);
```

```
error UGG7001: This bound is a literal. Take it from configuration. ...
```

The 51st open order is never cancelled, and the code doesn't say why it stops at 50. The fix reads the number from
configuration:

```csharp
foreach (var order in openOrders.Take(_options.MaxCancelsPerRun))
    await CancelAsync(order);
```

A check that can't fire:

```csharp
private static void Submit(Order order)
{
    ArgumentNullException.ThrowIfNull(order);
    ...
}
```

```
error UGG1001: A part of this guard never fires. ...
```

`order` is declared non-null, and UGG's null-safety findings already stop every caller in the project from passing null. The
check can't fire, so delete it.

## What UGG reports

| Findings | What they report | Severity |
|---|---|---|
| UGG1001-UGG1003 | A guard, or a part of one, that never fires, or that a later check covers always or in some cases | Always an error |
| UGG2001-UGG2003 | A guard in the wrong place: inside a loop it doesn't depend on, repeated on every path from one point, or outside the boundary that creates the value | Always an error |
| UGG3103-UGG3106, UGG3002 | A replace, clamp, skip, swallow or drop that leaves no trace (see [Narrowings and limits](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/narrowings-and-limits.md)) | Warning |
| UGG3003, UGG3004 | An override missing a line its ID requires; an override that is no longer needed | Error; UGG3004 always |
| UGG4001-UGG4003 | Dynamic dispatch; an untyped value read outside a boundary; type checking switched off (`#nullable disable`, `!`) | Error |
| UGG5001-UGG5003 | A value that may be null is dereferenced, or written into a non-null declaration; a non-null member is unset when a constructor exits | Error |
| UGG6001-UGG6003 | A value not proven to meet a `[Finite]`, `[InRange]`, `[NotEmpty]` or `[PropagatesNonFinite]` contract | Error |
| UGG7001-UGG7005 | A limit written as a literal instead of read from configuration (see [Narrowings and limits](https://github.com/Supprocom/UnnecessaryGuardGuard/blob/main/docs/narrowings-and-limits.md)) | Error; never below a warning |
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
