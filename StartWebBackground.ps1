$ErrorActionPreference = 'SilentlyContinue'

$publishDir = 'd:\Ki1Nam4\KTPM\QuanLyNhanVien\publish'
$exePath = Join-Path $publishDir 'QuanLyNhanVien.exe'
$port = 5146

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

if (-not (Test-Path $exePath)) {
    exit 1
}

if (-not (Test-PortOpen -Port $port)) {
    $env:ASPNETCORE_ENVIRONMENT = 'Production'
    Start-Process -FilePath $exePath `
        -ArgumentList '--urls "http://localhost:5146"' `
        -WorkingDirectory $publishDir `
        -WindowStyle Hidden
}
