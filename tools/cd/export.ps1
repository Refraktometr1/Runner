#requires -Version 7.4
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Source,
    [Parameter(Mandatory)][string]$Work,
    [Parameter(Mandatory)][ValidateRange(1,2100000000)][int]$VersionCode,
    [string]$Unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe',
    [string]$ApplicationId = 'com.refraktometrstudios.miloandpip'
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$Source = (Resolve-Path -LiteralPath $Source).Path
$Work = (New-Item -ItemType Directory -Path $Work).FullName
$Unity = (Resolve-Path -LiteralPath $Unity).Path
$engines = Join-Path (Split-Path $Unity) 'Data/PlaybackEngines'
$sdk = Join-Path $engines 'AndroidPlayer'
foreach ($part in 'SDK/platforms/android-36/android.jar','NDK/source.properties','OpenJDK/bin/java.exe') {
    if (!(Test-Path -LiteralPath (Join-Path $sdk $part))) { throw "Missing Android tool: $part" }
}
if (!(Test-Path -LiteralPath "$engines/iOSSupport/iOSPlayerBuildProgram.exe")) {
    throw 'Install iOS Build Support for Unity.'
}
$version = Get-Content -LiteralPath "$Source/Runner/ProjectSettings/ProjectVersion.txt" -First 1
if ($version -ne 'm_EditorVersion: 6000.7.0f1') { throw "Review the Unity version: $version" }

function Invoke-UnityExport([string]$Target, [string]$Builder, [string]$Project) {
    $settings = @{
        RUNNER_APPLICATION_ID = $ApplicationId
        RUNNER_VERSION_CODE = "$VersionCode"
        RUNNER_BUILD_DIR = $Work
        RUNNER_STORE_PASSWORD = $null
        RUNNER_KEY_PASSWORD = $null
    }
    $arguments = @('-batchmode -quit -job-worker-count 4 -force-d3d11', "-buildTarget $Target",
        "-projectPath `"$Project`"", "-executeMethod Runner.Editor.$Builder.Build",
        "-logFile `"$Work/$Builder.log`"")
    Write-Host "Running $Builder"
    $editor = Start-Process -FilePath $Unity -ArgumentList $arguments -WindowStyle Hidden -Environment $settings -PassThru
    $editor.WaitForExit()
    if ($editor.ExitCode) { throw "$Builder failed ($($editor.ExitCode)). See $Work/$Builder.log" }
}

& node "$Source/tools/stage-android.cjs" "$Work/Android"
Invoke-UnityExport Android AndroidDevelopment "$Work/Android"
Invoke-UnityExport Android AndroidRelease "$Work/Android"
& node "$Source/tools/stage-android.cjs" "$Work/iOS"
Invoke-UnityExport iOS IosExport "$Work/iOS"
