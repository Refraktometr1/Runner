#requires -Version 7.4
[CmdletBinding()]
param(
    [string]$ApplicationId = 'com.refraktometrstudios.miloandpip',
    [Parameter(Mandatory)][ValidateRange(1,2100000000)][int]$VersionCode,
    [Parameter(Mandatory)][string]$Keystore,
    [Parameter(Mandatory)][string]$KeyAlias,
    [securestring]$StorePassword,
    [securestring]$KeyPassword,
    [string]$UnsignedBundle,
    [string]$Unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe'
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$android = Join-Path (Split-Path (Resolve-Path -LiteralPath $Unity).Path) 'Data/PlaybackEngines/AndroidPlayer'
$jdk = Join-Path $android 'OpenJDK/bin'
$tool = Get-ChildItem "$android/Tools/bundletool-all-*.jar" | Select-Object -First 1
if (!$tool) { throw 'Install Android Build Support with Unity Hub.' }
$store = (Resolve-Path -LiteralPath $Keystore).Path
if ($store.StartsWith("$root\", [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Keep your upload key outside this repository.'
}
if ((Split-Path -Leaf $store) -eq 'debug.keystore' -or $KeyAlias -eq 'androiddebugkey') {
    throw 'Choose an upload key instead of the Android debug key.'
}
if ($ApplicationId -notmatch '\A[a-z][a-z0-9_]*(\.[a-z][a-z0-9_]*)+\z' -or
    $ApplicationId -like 'com.defaultcompany.*') { throw 'Choose a valid, non-default Android application ID.' }

function New-UnsignedBundle {
    $project = Join-Path $out 'Project'
    & node "$PSScriptRoot/stage-android.cjs" $project | Out-Host
    $settings = @{
        RUNNER_APPLICATION_ID = $ApplicationId
        RUNNER_VERSION_CODE = "$VersionCode"
        RUNNER_BUILD_DIR = $out
    }
    $argsUnity = @('-batchmode -quit -force-d3d11 -buildTarget Android -job-worker-count 4', "-projectPath `"$project`"",
        '-executeMethod Runner.Editor.AndroidRelease.Build', "-logFile `"$out/Unity.log`"")
    $build = Start-Process $Unity -ArgumentList $argsUnity -Environment $settings -WindowStyle Hidden -PassThru
    $build.WaitForExit()
    if ($build.ExitCode) { throw "Unity failed. See $out/Unity.log." }
    return Join-Path $out "$ApplicationId-$VersionCode-unsigned.aab"
}

$out = Join-Path $root "Runner/Builds/Play-$VersionCode-$([guid]::NewGuid().ToString('N').Substring(0,8))"
New-Item -ItemType Directory -Path $out | Out-Null
if (!$UnsignedBundle) { $UnsignedBundle = New-UnsignedBundle }
$unsigned = (Resolve-Path -LiteralPath $UnsignedBundle).Path
. "$PSScriptRoot/mobile/bundle.ps1"
Test-PlayBundle $unsigned $android $ApplicationId $VersionCode
$bundle = Join-Path $out "$ApplicationId-$VersionCode.aab"
if (!$StorePassword) { $StorePassword = Read-Host 'Keystore password' -AsSecureString }
if (!$KeyPassword) { $KeyPassword = $StorePassword }
$signing = @{
    RUNNER_STORE_PASSWORD = [Net.NetworkCredential]::new('', $StorePassword).Password
    RUNNER_KEY_PASSWORD = [Net.NetworkCredential]::new('', $KeyPassword).Password
}
try {
    $common = @("-keystore `"$store`"", '-storepass:env RUNNER_STORE_PASSWORD')
    $sign = $common + @('-keypass:env RUNNER_KEY_PASSWORD', "-signedjar `"$bundle`"", "`"$unsigned`"", "`"$KeyAlias`"")
    $verify = $common + @('-verify -strict', "`"$bundle`"", "`"$KeyAlias`"")
    foreach ($step in @('Sign','Verify')) {
        $arguments = if ($step -eq 'Sign') { $sign } else { $verify }
        $process = Start-Process "$jdk/jarsigner.exe" -ArgumentList $arguments -Environment $signing `
            -WindowStyle Hidden -Wait -PassThru -RedirectStandardOutput "$out/$step.txt"
        if ($process.ExitCode) { throw "Upload signature check failed. See $out/$step.txt." }
    }
}
finally {
    $signing.Clear()
}
& "$jdk/java.exe" -jar $tool.FullName validate "--bundle=$bundle" | Out-Null
Get-FileHash -LiteralPath $bundle -Algorithm SHA256 | Format-List
