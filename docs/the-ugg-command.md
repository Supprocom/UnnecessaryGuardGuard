# The `ugg` command

- `ugg report <solution>`:
  - builds the solution with the analyzer and prints how many findings there are, by ID and by project, with UGG's share
    of compile time;
  - doesn't fail on findings;
  - names each project it did not check, and why;
  - `--inject` also checks projects that don't use the package, except test projects. It doesn't change your project files, and no setting hides a finding;
  - `--sites` lists every narrowing site with its trace, the traced ones included.
