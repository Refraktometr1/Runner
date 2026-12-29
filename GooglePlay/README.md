# Milo & Pip • One More Verse

## Build for internal testing

Use PowerShell 7.4+, Node 22 and Unity 6000.7.0f1 with Android Build Support, SDK 36, NDK and OpenJDK. Run from the repository root.

1. The [permanent package name](https://support.google.com/googleplay/android-developer/answer/9859152?hl=en) is `com.refraktometrstudios.miloandpip`. For updates, reuse the registered ID and upload key. Increase the version code for every upload.
2. For a first release, [create an upload keystore](https://developer.android.com/studio/publish/app-signing) outside the repository and back it up securely. Keep the password separate.
3. Run the following command with your values. The script prompts for the keystore password. If the private key password differs, add `-KeyPassword (Read-Host -AsSecureString 'Key password')`.

```powershell
./tools/build-play.ps1 -VersionCode 1 -Keystore (Read-Host 'Upload keystore path') -KeyAlias (Read-Host 'Alias')
```

The script builds an ARM64 release in `Runner/Builds/Play-*`, checks the manifest, signs with the JDK and verifies the signature and bundle. Upload only the signed `.aab` printed after success. To repeat signing, pass the same arguments and `-UnsignedBundle` with the path to the unsigned file.

4. Install from Play internal testing. Check steering, pause, Back, sound, offline play and **Settings → Privacy policy** on phones and a tablet. Install an update and verify saves. Check [16 KB support](https://developer.android.com/guide/practices/page-sizes) on the delivered build.

## Google Play listing

| Folder | Contents |
| --- | --- |
| Artwork | 512 × 512 RGBA Play icon and 1024 × 500 RGB feature graphic |
| Phone | Eight landscape JPEGs at 1920 × 1080 |
| Tablet | Eight landscape JPEGs at 2560 × 1440 |
| Sources | Illustration masters and generation prompts for future edits |

Use the numbered order within each screenshot set. The first four images show driving in all four chapters. Images were captured at their listed resolutions in Unity Play Mode with a test save, without marketing overlays. Physical device verification is pending.

Review the [Google Play asset requirements](https://support.google.com/googleplay/android-developer/answer/9866151?hl=en) before submitting. Keep the source illustrations out of the listing. The Android launcher uses separate layers in `Runner/Assets/Branding`.

## Before wider testing

- Review [English copy](Listing.md), enter `refraktometrstudios@gmail.com` for app support and publish [the privacy policy](privacy.html) at a [public URL](https://support.google.com/googleplay/android-developer/answer/10144311?hl=en). Keep the text aligned with `Assets/Resources/Hud/Privacy.txt`.
- Verify the developer account, asset licenses and audience. Complete the content rating, app access, ads and [Data safety](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en) forms against the final build. The game runs offline with local saves and no ads, purchases or login.
- [New personal accounts](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en) opened after 13 November 2023 need at least 12 testers continuously opted in to a closed test for 14 days before applying for production access.
