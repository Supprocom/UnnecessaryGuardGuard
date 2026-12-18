# The `ugg` command

- `ugg report <solution>`:
  - builds the solution with the analyzer and prints every finding, counted by ID and by project, with UGG's share of
    compile time;
  - doesn't fail on findings;
  - `--sites` lists every narrowing site with its trace, the traced ones included.
- `ugg prove <solution>`:
  - switches each traced branch off in a copy of the solution, runs the test projects that reference it, and reports any
    branch no test needs;
  - for every override with a `Proof:` line, checks that the named tests pass with the guard and fail without it;
  - keeps results in `obj/UnnecessaryGuardGuard/proofs.txt`, so only changed branches run again;
  - `--delete <project glob>` deletes each guard instead, for code that can't carry a run-time switch;
  - works with xUnit, NUnit and MSTest, on VSTest or Microsoft.Testing.Platform.
  - `ugg prove` runs each test project with `dotnet test` from that project's own folder and needs a test result file from it: a Microsoft.Testing.Platform project needs `"test": { "runner": "Microsoft.Testing.Platform" }` in the first `global.json` at or above the solution folder (the `xunit.v3` package is one, unless the project uses `xunit.v3.mtp-off`), and an MSTest project on it needs the `Microsoft.Testing.Extensions.TrxReport` package; a branch whose project writes no result is reported "not run", never "defended".
