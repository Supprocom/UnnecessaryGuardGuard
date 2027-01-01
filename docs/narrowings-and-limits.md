# Narrowings and limits

## Narrowings

A narrowing is a guard that changes, limits or drops a value when a check fails: it refuses it, reports a failure,
replaces it, clamps it, passes over it, or swallows an exception.

UnnecessaryGuardGuard asks one question about each narrowing: **after the failing branch has run, can anyone tell that
it did?**

- **Yes.** Nothing is reported. The branch does one of these:
  - throws;
  - logs at any level but None, or writes to the console; a switch that configuration can turn on counts, a switch fixed in code does not, and neither does a [Conditional] call that the build leaves out;
  - counts what it dropped, or stores the reason, and the code then throws on that count or reason, logs it or prints it.
- **No.** This is reported as a warning, because a problem that leaves no trace is the hardest kind to find. The branch
  does one of these, and nothing records it:
  - puts another value in place of the one it tested;
  - passes over an input;
  - ends a `catch` normally;
  - clamps a value that is not a configured limit.

  Returning `false`, `null` or a result type's failure is not a trace on its own: nothing is thrown, logged or printed,
  and the caller can ignore it. The same holds for a count or a stored reason that nothing prints, logs or throws on.

  Picking elements can be all a method is for. Say that in a `<summary>` in its XML documentation: without one, each
  element it leaves out silently is reported (UGG3105).

The warning names the fixes, strongest first: throw; log it; count it or store the reason, and log, print or throw on
that. Any one of them clears it. Only if the branch really can't do any of these does an override comment
explain why (see Overrides): it is the last resort.

A narrowing that can never change a value (for example `Math.Min((long)i, int.MaxValue)` with an `int i`) is an
unnecessary guard, and is a warning by default.

`??`, `?.`, `&&` and `||`, and LINQ `Where` are treated the same way wherever they silently narrow, for example
`count ?? 0` putting a constant in place of a missing value.

## Limits

A literal limit is reported until it comes from configuration, is written as its source (`items.Length`,
`int.MaxValue`, `sizeof(T)`), or the code throws, logs or prints when the limit is reached. A limit is a number that bounds or decides something: a comparison, a loop bound, a clamp, a cap, a size, a
step or a default. A number that only takes part in a calculation, such as a unit conversion or a hash constant, is not
a limit. A literal 0 at the start of a range (`i > 0`, `count > 0`) is not a limit either; a 0 that picks something,
such as a device number, is. UGG7001 names a value that .NET gives a meaning, such as `int.MaxValue`, `Timeout.Infinite`
or a 0 where indexes start, as Information, so that you can check whether that meaning is the one you intend. A check on a configuration value when it is loaded stays, and a literal bound in it is
treated like any other. That covers:
- a timeout;
- a retry count;
- a maximum count;
- a page size;
- a cut length.

Limit findings are warnings by default.

UGG7006 is Information by default: it reports a limit that comes from configuration with nothing logging or throwing when it's reached, or a limit that logs or throws with its number written in the code. Raise it with `dotnet_diagnostic.UGG7006.severity = warning` (or `error`) in `.editorconfig`.

A value comes from configuration when it is a property of a configuration type. A type is one when it is loaded through
any of these:
- `ConfigurationBinder` (`Get<T>`, `Bind`, `GetValue<T>`);
- the options pattern (`Configure<T>`, `Bind`, `BindConfiguration`);
- YamlDotNet;
- `System.Text.Json`;
- Newtonsoft.Json.

The same holds for the types it contains, and for a type marked `[UnnecessaryGuardGuard.Configuration]`.
UGG matches that attribute by full name, so declare it in your project:

```csharp
namespace UnnecessaryGuardGuard
{
    [System.AttributeUsage(System.AttributeTargets.Class | System.AttributeTargets.Struct)]
    internal sealed class ConfigurationAttribute : System.Attribute { }
}
```

## Test projects

In a test project (`IsTestProject` is true and `IsPackable` is false), UnnecessaryGuardGuard checks only for code that lets a test pass without testing:
- an early `return` or `continue` that leaves out the rest without a trace (UGG3105);
- a `catch` that ends normally (UGG3106).

Any call in that branch clears it, such as an assertion or your test framework's skip. If the test is right as it is, explain it with an override.
