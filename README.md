# Runner

Open `Runner/` in Unity 6000.7.0f1. Use the Initial scene to start the game.

## Before committing

1. Install Node.js 22 and the .NET 8 SDK. Run `git config --local core.hooksPath .githooks` once per clone.
2. Stage one change with its Unity metadata. Run `node tools/check.cjs --staged` to preview the checks.
3. For gameplay changes, run the Play Mode suite in Unity with graphics enabled.

Git checks staged code and runs recovery tests. GitHub Actions checks pushes and pull requests into `dev` or `main`. Neither replaces a Unity build.

See [contribution rules](AGENTS.md). Local overnight logs and Telegram settings stay out of Git.
