param([ValidateSet('Setup','Notify','Disable')][string]$Mode = 'Setup')
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$folder = Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'RunnerOvernight'
$file = Join-Path $folder 'telegram.xml'

function Invoke-RunnerBot([string]$Method, [hashtable]$Fields) {
    $credential = [System.Net.NetworkCredential]::new('', $token)
    $key = $credential.Password
    if ($key -notmatch '^\d+:[A-Za-z0-9_-]{20,}$') { throw 'Invalid bot token' }
    $reply = Invoke-RestMethod -Method Post -Uri "https://api.telegram.org/bot$key/$Method" -Body $Fields -TimeoutSec 10 -MaximumRedirection 0
    if ($reply.ok -ne $true) { throw 'Telegram API error' }
    return $reply.result
}

try {
    if ($Mode -eq 'Disable') {
        if (Test-Path -LiteralPath $file) { Remove-Item -LiteralPath $file }
        Write-Output 'Telegram alerts disabled.'
        exit 0
    }
    if ($Mode -eq 'Setup') {
        Write-Host 'Create a dedicated bot with /newbot in Telegram @BotFather.'
        $token = Read-Host 'Paste its token here (hidden)' -AsSecureString
        $bot = Invoke-RunnerBot 'getMe' @{}
        $code = [guid]::NewGuid().ToString('N').Substring(0, 16)
        Write-Host "Open https://t.me/$($bot.username) and send this private message"
        Write-Host "/start $code"
        [void](Read-Host 'Press Enter after sending it')
        $updates = Invoke-RunnerBot 'getUpdates' @{ timeout = 2 }
        $matchesFound = @($updates | Where-Object {
            $_.message.chat.type -eq 'private' -and $_.message.text -ceq "/start $code"
        })
        if ($matchesFound.Count -ne 1) { throw 'Pairing failed' }
        $chat = [string]$matchesFound[0].message.chat.id
        [void][System.IO.Directory]::CreateDirectory($folder)
        # Windows encrypts the SecureString for the current user on this machine.
        [pscredential]::new($chat, $token) | Export-Clixml -LiteralPath $file
        Write-Output 'Paired. Only unresolved errors will trigger an alert.'
        exit 0
    }
    if (!(Test-Path -LiteralPath $file)) { exit 2 }
    $config = Import-Clixml -LiteralPath $file
    $token = $config.Password
    # No diagnostic output, user input, code or logs leave the machine.
    $notice = 'Runner stopped. Codex could not resolve an error. Check CodexOvernight\Repairs.md on your PC.'
    [void](Invoke-RunnerBot 'sendMessage' @{ chat_id = $config.UserName; text = $notice })
} catch {
    # Raw web errors can contain the bot URL and token.
    Write-Output 'Telegram unavailable. Check the bot token, private pairing message and connection.'
    exit 1
}
