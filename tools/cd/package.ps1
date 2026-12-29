#requires -Version 7.4
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Work,
    [Parameter(Mandatory)][ValidateRange(1,2100000000)][int]$VersionCode,
    [string]$Unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe',
    [string]$ApplicationId = 'com.refraktometrstudios.miloandpip'
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/../mobile/bundle.ps1"
. "$PSScriptRoot/../mobile/xcode.ps1"
$Work = (Resolve-Path -LiteralPath $Work).Path
$android = Join-Path (Split-Path $Unity) 'Data/PlaybackEngines/AndroidPlayer'
$tools = Join-Path $android 'SDK/build-tools/36.0.0'
$apk = Join-Path $Work 'Runner-dev.apk'
$bundle = Join-Path $Work "$ApplicationId-$VersionCode-unsigned.aab"

function Test-DevelopmentApk {
    $cert = & "$android/OpenJDK/bin/java.exe" -jar "$tools/lib/apksigner.jar" verify --print-certs $apk
    if (!($cert -match 'certificate DN: .*CN=Android Debug\b')) { throw 'Expected Android debug signature.' }
    $details = & "$tools/aapt2.exe" dump badging $apk
    $id = [regex]::Escape("$ApplicationId.dev")
    if (!($details -cmatch "^package: name='$id' versionCode='$VersionCode' ") -or
        !($details -match '^application-debuggable') -or !($details -match "^native-code: .*'arm64-v8a'")) {
        throw 'Unexpected APK package, version, architecture or development flag.'
    }
}

Write-Host 'Checking APK'
Test-DevelopmentApk
Write-Host 'Checking unsigned Android bundle'
Test-PlayBundle $bundle $android $ApplicationId $VersionCode
Write-Host 'Packaging Xcode export'
$ready = (New-Item -ItemType Directory -Path "$Work/ready").FullName
Export-XcodeArchive "$Work/Xcode" "$ready/Runner-iOS.zip" "$Work/extracted"
Copy-Item -LiteralPath $apk -Destination "$ready/Runner-dev.apk"
Copy-Item -LiteralPath $bundle -Destination "$ready/Runner-unsigned.aab"
