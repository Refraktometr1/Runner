function Test-PlayBundle([string]$Bundle, [string]$Android, [string]$ApplicationId, [int]$VersionCode) {
    $ErrorActionPreference = 'Stop'
    $PSNativeCommandUseErrorActionPreference = $true
    $jdk = Join-Path $Android 'OpenJDK/bin'
    $tool = Get-ChildItem "$Android/Tools/bundletool-all-*.jar" | Select-Object -First 1
    if (!$tool) { throw 'Install Android Build Support with Unity Hub.' }
    $zip = [IO.Compression.ZipFile]::OpenRead($Bundle)
    try {
        if ($zip.Entries.FullName -match '^META-INF/[^/]+\.(SF|RSA|DSA|EC)$') { throw 'Expected an unsigned bundle.' }
        if (!$zip.GetEntry('base/lib/arm64-v8a/libil2cpp.so')) { throw 'Missing ARM64 IL2CPP player.' }
    }
    finally { $zip.Dispose() }
    & "$jdk/java.exe" -jar $tool.FullName validate "--bundle=$Bundle" | Out-Null
    [xml]$doc = (& "$jdk/java.exe" -jar $tool.FullName dump manifest "--bundle=$Bundle") -join "`n"
    $manifest = $doc.manifest
    if ($manifest.package -cne $ApplicationId -or $manifest.versionCode -ne "$VersionCode" -or
        [int]$manifest.'uses-sdk'.targetSdkVersion -lt 36 -or $manifest.application.debuggable -eq 'true') {
        throw 'Unexpected application ID, version, target API or debug flag.'
    }
    foreach ($permission in $manifest.SelectNodes('*[starts-with(name(),"uses-permission")]')) {
        if ($permission.name -cne "$ApplicationId.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION") {
            throw "Review unexpected permission $($permission.name) before uploading."
        }
    }
}
