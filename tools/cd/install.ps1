#requires -Version 7.4
[CmdletBinding()]
param(
    [ValidateRange(0,2099999999)][int]$LastVersionCode = 0,
    [switch]$Remove,
    [switch]$Preview
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$name = 'Runner Mobile Builds'
$root = 'D:\Unity\RunnerCD'
$destination = 'D:\Unity\RunnerBuilds'
$bin = Join-Path $root 'bin'
$user = [Security.Principal.WindowsIdentity]::GetCurrent().Name
$description = 'Local mobile exports for Refraktometr1/Runner on dev to main merges.'
$scheduler = New-Object -ComObject Schedule.Service
$scheduler.Connect()
$folder = $scheduler.GetFolder('\')
$old = $folder.GetTasks(1) | Where-Object Name -EQ $name
if ($old -and ($old.Definition.RegistrationInfo.Description -ne $description -or
    $old.Definition.RegistrationInfo.Author -ne $user)) {
    throw 'A different task already uses this name.'
}
if ($Remove -and $Preview) { throw 'Choose either -Remove or -Preview.' }
if ($Remove) {
    if ($old) { $folder.DeleteTask($name, 0) }
    return
}

function New-RunnerTask {
    $task = $scheduler.NewTask(0)
    $task.RegistrationInfo.Description = $description
    $task.RegistrationInfo.Author = $user
    $task.Principal.UserId = $user
    $task.Principal.LogonType = 3 # Interactive token only
    $task.Principal.RunLevel = 0
    $task.Settings.MultipleInstances = 2 # Ignore overlapping triggers
    $task.Settings.DisallowStartIfOnBatteries = $false
    $task.Settings.StopIfGoingOnBatteries = $false
    $task.Settings.StartWhenAvailable = $true
    $task.Settings.ExecutionTimeLimit = 'PT0S'
    $login = $task.Triggers.Create(9)
    $login.UserId = $user
    $timer = $task.Triggers.Create(1)
    $timer.StartBoundary = (Get-Date).AddMinutes(5).ToString('s')
    $timer.Repetition.Interval = 'PT5M'
    $action = $task.Actions.Create(0)
    $action.Path = Join-Path $bin 'RunnerMobile.exe'
    $action.WorkingDirectory = $bin
    return $task
}

foreach ($tool in 'node.exe','git.exe','dotnet.exe') { $null = Get-Command $tool }
if ([int](& node.exe -p 'process.versions.node.split(".")[0]') -lt 22) { throw 'Install Node.js 22 or higher.' }
if ($Preview) { return (New-RunnerTask).XmlText }
if (!(Test-Path "$root\state.json") -and !$PSBoundParameters.ContainsKey('LastVersionCode')) {
    throw 'Pass -LastVersionCode with the highest Play version code, or 0 for a new app.'
}
foreach ($dir in $root,$bin,$destination) {
    $item = [IO.Directory]::CreateDirectory($dir)
    if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Unexpected link at $dir" }
}
$lock = [IO.File]::Open("$root\worker.lock", 'OpenOrCreate', 'ReadWrite', 'None')
try {
    $task = New-RunnerTask
    $project = Join-Path $PSScriptRoot 'Launcher\RunnerMobile.csproj'
    & dotnet.exe publish $project -c Release --artifacts-path "$root\compiler" -o $bin --nologo
    $scripts = 'builds.cjs','merges.cjs','run.cjs','bundle.ps1','xcode.ps1','export.ps1','package.ps1','invoke.ps1'
    foreach ($script in $scripts) {
        Copy-Item -LiteralPath "$PSScriptRoot\$script" -Destination $bin
    }
    & node.exe "$bin\run.cjs" setup $root $destination $LastVersionCode
    $registered = $folder.RegisterTaskDefinition($name, $task, 6, $user, $null, 3)
    Write-Host "Installed $($registered.Path) for $user"
}
finally { $lock.Dispose() }
