function Export-XcodeArchive([string]$Source, [string]$Archive, [string]$Extracted) {
    $ErrorActionPreference = 'Stop'
    $links = Get-ChildItem -LiteralPath $Source -Force -Recurse -Attributes ReparsePoint
    if ($links) { throw 'Xcode export contains links to the build machine.' }
    [IO.Compression.ZipFile]::CreateFromDirectory($Source, $Archive, 'Fastest', $false)
    if (Test-Path -LiteralPath $Extracted) { throw 'Expected a fresh archive check folder.' }
    [IO.Compression.ZipFile]::ExtractToDirectory($Archive, $Extracted)
    $project = Join-Path $Extracted 'Unity-iPhone.xcodeproj/project.pbxproj'
    if (!(Test-Path -LiteralPath $project -PathType Leaf) -or
        !(Select-String -LiteralPath $project -Pattern 'PBXNativeTarget' -Quiet)) {
        throw 'Missing Xcode project or targets.'
    }
    foreach ($name in 'Classes','Data','Libraries','Il2CppOutputProject') {
        $files = Get-ChildItem -LiteralPath (Join-Path $Extracted $name) -File -Recurse
        if (!($files | Where-Object Length -GT 0)) { throw "Incomplete Xcode export: $name" }
    }
}
