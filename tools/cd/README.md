# Local mobile builds

The **Runner Mobile Builds** task checks GitHub at Windows sign-in and every five minutes while signed in.
It builds the newest merged `Refraktometr1/Runner` PR from `dev` to `main` after setup.
It finishes an active build before checking again. It waits for the mobile builders to reach `main`.
Review merged code carefully. Unity and project tools run as the signed-in user.

## Install or update

Use PowerShell 7.4+, Git, Node 22, the .NET 8 SDK and an activated Unity 6000.7.0f1
with Android SDK 36, NDK, OpenJDK and iOS Build Support. Run from the repository root.

```powershell
./tools/cd/install.ps1 -Preview
./tools/cd/install.ps1 -LastVersionCode 0
```

Use `0` only for a new app. Otherwise substitute the highest version code used in Google Play.
Reinstall to raise the counter or update the installed scripts. This preserves the original
merge baseline, existing builds and higher codes. Check the counter before merging.
Keep the upload key offline during builds.

For an existing installation, run `./tools/cd/install.ps1` to update the task.
It starts `RunnerMobile.exe` without a console so a check can run while another app has focus.
To verify, leave that app active through a scheduled check and confirm `status.json` updates.

## Find a build

Each `D:\Unity\RunnerBuilds\PR-<number>-<commit>` folder appears after all checks pass.

- `Runner-dev.apk` is a debug-signed ARM64 development build with a separate `.dev` package.
- `Runner-unsigned.aab` is for manual signing. Use `tools/build-play.ps1 -UnsignedBundle` with
  the matching `-VersionCode` from the build record, your external `-Keystore` and `-KeyAlias`.
- `Runner-iOS.zip` contains the Xcode project. Extract it on a Mac to build and sign it.

The worker never publishes or prunes files. Clean completed folders and old scratch copies in
`D:\Unity\RunnerCD\work` by hand when idle. Keep `state.json` and any work awaiting its final move.

## Check or recover

Under `D:\Unity\RunnerCD`, read `status.json` for the last check and `state.json` for the current job.
`logs\<code>.json` records the PR, commit, work path and version. See `logs\<code>.log` and the
Unity logs in that work path for failures. After a sign-out, the worker checks for newer merges
before restarting an interrupted build. For a failed build, fix the cause and retry with the same code.
A newer merge takes priority.

```powershell
& D:\Unity\RunnerCD\bin\invoke.ps1 retry
Disable-ScheduledTask -TaskName 'Runner Mobile Builds'
Enable-ScheduledTask -TaskName 'Runner Mobile Builds'
./tools/cd/install.ps1 -Remove
```

Use each command independently. Disabling or removing the task keeps local files.
To verify a deployment, check that `LastTaskResult` is zero in Task Scheduler and that the next
eligible PR produces one complete set. A later check must leave the same Android counter.
