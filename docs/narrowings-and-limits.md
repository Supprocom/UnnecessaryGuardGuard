# Narrowings and limits

## Narrowings

A narrowing is a guard that changes, limits or drops a value when a check fails: it refuses it, reports a failure,
replaces it, clamps it, passes over it, or swallows an exception.

UnnecessaryGuardGuard asks one question about each narrowing: **after the failing branch has run, can anyone tell that
it did?**

- **Yes.** Nothing is reported. The branch does one of these:
  - throws;
  - returns the failure its return type declares (`false`, `null` from a nullable return, a result type's failure member);
  - returns a value that carries the reason (an error tuple, a result made with the reason, or a step recorded with
    it), when that reason is read somewhere;
  - counts or stores a reason that is read somewhere;
  - logs at Information level or above.

  `ugg prove` still checks that a test fails when the branch is removed. A branch no test needs is either untested or
  unnecessary.
- **No.** This is reported as a warning, because a problem that leaves no trace is the hardest kind to find. The branch
  does one of these, and nothing records it:
  - puts another value in place of the one it tested;
  - passes over an input;
  - ends a `catch` normally;
  - clamps a value that is not a configured limit.

The warning names the fixes, strongest first: throw or return the failure the return type declares; count it or store
the reason; log it. Any one of them clears it. Only if the branch really can't do any of these does an override comment
explain why (see Overrides): it is the last resort.

A narrowing that can never change a value (for example `Math.Min((long)i, int.MaxValue)` with an `int i`) is an
unnecessary guard, and is an error by default.

`??`, `?.`, `&&` and `||`, and LINQ `Where` are treated the same way wherever they silently narrow, for example
`count ?? 0` putting a constant in place of a missing value.

## Limits

**Limits are always configuration.** A literal limit is reported until it comes from configuration or is written as its source
(`items.Length`, `int.MaxValue`, `sizeof(T)`), even when the code throws, logs or records what happens when the limit
is reached. A literal 0 is not a limit, and neither is a check on a configuration value when it is loaded. That covers:
- a timeout;
- a retry count;
- a maximum count;
- a page size;
- a cut length.

The trace rule above is for narrowings only. Limit findings are errors by default.

A value comes from configuration when it is a property of a configuration type. A type is one when it is loaded through
any of these:
- `ConfigurationBinder` (`Get<T>`, `Bind`, `GetValue<T>`);
- the options pattern (`Configure<T>`, `Bind`, `BindConfiguration`);
- YamlDotNet;
- `System.Text.Json`;
- Newtonsoft.Json.

The same holds for the types it contains, and for a type marked `[UnnecessaryGuardGuard.Configuration]`.
