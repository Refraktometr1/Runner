# Manual mobile builds

Run these commands from the repository root in PowerShell 7.4 or later.
Use Node.js 22 and Unity 6000.7.0f1 with Android SDK 36, NDK, OpenJDK and iOS Build Support.

Choose a fresh folder outside the checkout and an Android version code.
For Play, use a code higher than the highest one already uploaded.
Keep a record of the code with the files.

```powershell
$work = Read-Host 'New build folder (absolute path)'
$code = [int](Read-Host 'Android version code')
./tools/mobile/export.ps1 -Source $PWD.Path -Work $work -VersionCode $code
./tools/mobile/package.ps1 -Work $work -VersionCode $code
```

Export uses the current working tree, including local edits. Run packaging after export succeeds.
Check the Unity logs in your build folder if a step fails.

The `ready` subfolder contains the validated files.

- `Runner-dev.apk` is a debug-signed ARM64 test build.
- `Runner-unsigned.aab` is ready for manual signing. Run `./tools/build-play.ps1` with `-UnsignedBundle`, the same `-VersionCode`, your external `-Keystore` and `-KeyAlias`.
- `Runner-iOS.zip` contains the Xcode project to build and sign on a Mac.

Nothing is uploaded. Keep the files you need before cleaning up the build folder.
