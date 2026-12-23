# Windows PowerShell is a stable entry point even when the installed pwsh path changes.
#requires -Version 5.1
param([ValidateSet('check','retry')][string]$Command = 'check')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$state = Join-Path $root 'state.json'
if (!(Test-Path -LiteralPath $state -PathType Leaf)) { throw 'Install the mobile build task first.' }

$lock = [IO.File]::Open((Join-Path $root 'worker.lock'), 'OpenOrCreate', 'ReadWrite', 'None')
try {
    $env:RUNNER_STORE_PASSWORD = $null
    $env:RUNNER_KEY_PASSWORD = $null
    $shell = Get-Command pwsh.exe -ErrorAction SilentlyContinue
    $node = Get-Command node.exe -ErrorAction SilentlyContinue
    if (!$shell -or !$node) {
        # This PC can also use the PowerShell and Node tools bundled with Codex.
        $runtime = Get-AppxPackage 'OpenAI.CodexPrimaryRuntime*' |
            Where-Object PublisherId -EQ '3k8sg7r9htsxt' | Sort-Object Version -Descending | Select-Object -First 1
        if (!$runtime) { throw 'Install PowerShell 7.4+ and Node.js 22 on PATH.' }
        $deps = Join-Path $runtime.InstallLocation 'dependencies'
        if (!$shell) { $env:Path = "$deps\native\powershell;$env:Path" }
        if (!$node) { $env:Path = "$deps\node\bin;$env:Path" }
    }
    foreach ($tool in 'pwsh.exe','node.exe','git.exe','dotnet.exe') { $null = Get-Command $tool }
    & node.exe "$PSScriptRoot\run.cjs" $Command $root 'D:\Unity\RunnerBuilds'
    if ($LASTEXITCODE) { throw 'Mobile build failed. Check status.json and the local logs.' }
}
finally { $lock.Dispose() }
