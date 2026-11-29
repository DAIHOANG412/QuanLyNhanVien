$ErrorActionPreference = 'Stop'

$projectPath = 'd:\Ki1Nam4\KTPM\QuanLyNhanVien\QuanLyNhanVien\QuanLyNhanVien.csproj'
$appUrl = 'http://localhost:5146'
$appPort = 5146
$profileDir = Join-Path $env:LOCALAPPDATA 'QuanLyNhanVienDesktopProfile'

function Test-PortOpen {
    param([int]$Port)
    try {
        $client = New-Object System.Net.Sockets.TcpClient
        $async = $client.BeginConnect('127.0.0.1', $Port, $null, $null)
        $connected = $async.AsyncWaitHandle.WaitOne(300, $false)
        if ($connected) {
            $client.EndConnect($async)
            $client.Close()
            return $true
        }
        $client.Close()
        return $false
    } catch {
        return $false
    }
}

$serverProcess = $null
$startedByUs = $false

if (-not (Test-PortOpen -Port $appPort)) {
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $serverProcess = Start-Process -FilePath 'dotnet' `
        -ArgumentList "run --project `"$projectPath`" --no-launch-profile --urls $appUrl" `
        -WorkingDirectory (Split-Path $projectPath -Parent) `
        -WindowStyle Hidden `
        -PassThru

    $startedByUs = $true
}

# Wait until server responds (up to 30s)
if ($startedByUs) {
    $maxWaitSeconds = 30
    $elapsed = 0
    while (-not (Test-PortOpen -Port $appPort) -and $elapsed -lt $maxWaitSeconds) {
        Start-Sleep -Milliseconds 500
        $elapsed += 0.5
        if ($serverProcess.HasExited) {
            break
        }
    }
}

# Locate Microsoft Edge or Google Chrome for Desktop App Mode
$browserCandidates = @(
    "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe",
    "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe",
    "$env:ProgramFiles\Google\Chrome\Application\chrome.exe",
    "${env:ProgramFiles(x86)}\Google\Chrome\Application\chrome.exe",
    "$env:LOCALAPPDATA\Google\Chrome\Application\chrome.exe"
)

$browserPath = $browserCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1

if ($browserPath) {
    if (-not (Test-Path $profileDir)) {
        New-Item -ItemType Directory -Path $profileDir -Force | Out-Null
    }

    $args = "--app=$appUrl --user-data-dir=`"$profileDir`" --window-size=1280,820 --no-first-run --no-default-browser-check"
    $browserProc = Start-Process -FilePath $browserPath -ArgumentList $args -PassThru
    $browserProc.WaitForExit()
} else {
    Start-Process $appUrl
}

# Clean up server process if this launcher started it
if ($startedByUs) {
    if ($serverProcess -and -not $serverProcess.HasExited) {
        Stop-Process -Id $serverProcess.Id -Force -ErrorAction SilentlyContinue
    }
    Get-Process -Name 'QuanLyNhanVien' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
}
