# Runner

Open `Runner/` in Unity 6000.7.0f1. Use the Initial scene to start the game.

## Campaign

Drive follows your first unfinished stage. Levels lets you replay unlocked routes. Finish, collect at least 70% of the coins and avoid damage to earn three stars. Garage unlocks cars at 6, 14 and 24 stars.

Progress saves locally before each new story. Story replays unlocked scenes. Edit the placeholder captions in `Assets/Codebase/Data/TravelJournal.cs`.

## Android development build

1. Run `node tools/stage-android.cjs Runner/Builds/Android` from the repository root. Use a fresh destination each time. This excludes Zenject test and sample resources whose scripts are absent from player builds.
2. Open the copy in Unity with Android Build Support installed. Choose **Build > Android development APK**.
3. Find the ARM64 development APK in the copy's `Builds/Runner-dev.apk`. Test in landscape with airplane mode enabled.

## Before committing

1. Install Node.js 22 and the .NET 8 SDK. Run `git config --local core.hooksPath .githooks` once per clone.
2. Stage one change with its Unity metadata. Run `node tools/check.cjs --staged` to preview the checks.
3. For gameplay changes, run the Play Mode suite in Unity with graphics enabled.

Git checks staged code and runs recovery tests. GitHub Actions checks pushes and pull requests into `dev` or `main`. Neither replaces a Unity build.

See [contribution rules](AGENTS.md). Local overnight logs and Telegram settings stay out of Git.
