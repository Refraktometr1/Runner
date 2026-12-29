# Milo & Pip – One More Verse

Open `Runner/` in Unity 6000.7.0f1. Use the Initial scene to start the game.

## Campaign

Drive follows your first unfinished stage. Levels lets you replay unlocked routes. Finish, collect at least 70% of the coins and avoid damage to earn three stars. Garage unlocks cars at 6, 14 and 24 stars.

Progress saves locally before each new story. Story replays unlocked scenes.

Milo, a corgi who jokes his way around goodbyes, is driving his best friend Pip to her new home in the city. The detours through their old neighborhood turn into a hunt for a new ending to their morning song. At the last highway exit, Milo admits why he keeps circling back. By sunset the two friends have a plan for tomorrow's duet.

The 32 illustrated panels follow the dialogue in `Assets/Codebase/Data/TravelJournal.cs`. Check the opening and ending from Story, then finish level 16 to see the credits.

## Android development build

1. Run `node tools/stage-android.cjs Runner/Builds/Android` from the repository root. Use a fresh destination each time. This excludes Zenject test and sample resources whose scripts are absent from player builds.
2. Open the copy in Unity with Android Build Support installed. Choose **Build > Android development APK**.
3. Find the ARM64 development APK in the copy's `Builds/Runner-dev.apk`. The `.dev` package keeps test saves separate from the Play release. Test in landscape with airplane mode enabled.

## Google Play release

See [Google Play](GooglePlay/README.md) for the signed Android App Bundle, store listing and test checklist. The release build runs on a separate project copy and keeps the upload key outside Unity.

## Before committing

1. Install Node.js 22 and the .NET 8 SDK. Run `git config --local core.hooksPath .githooks` once per clone.
2. Stage one change with its Unity metadata. Run `node tools/check.cjs --staged` to preview the checks.
3. For gameplay changes, run the Play Mode suite in Unity with graphics enabled.

Git checks staged code and runs recovery tests. GitHub Actions checks pushes and pull requests into `dev` or `main`. Neither replaces a Unity build.

See [contribution rules](AGENTS.md). Local overnight logs and Telegram settings stay out of Git.
