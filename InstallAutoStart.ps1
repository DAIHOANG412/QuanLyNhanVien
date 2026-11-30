$startupPath = [Environment]::GetFolderPath('Startup')
$shortcutPath = Join-Path $startupPath 'QuanLyNhanVien-AutoStart.lnk'

$wshShell = New-Object -ComObject WScript.Shell
$shortcut = $wshShell.CreateShortcut($shortcutPath)
$shortcut.TargetPath = "$env:SystemRoot\System32\wscript.exe"
$shortcut.Arguments = '"d:\Ki1Nam4\KTPM\QuanLyNhanVien\StartWebBackground.vbs"'
$shortcut.WorkingDirectory = 'd:\Ki1Nam4\KTPM\QuanLyNhanVien'
$shortcut.Description = 'Tu dong chay web server Quan Ly Nhan Vien khi khoi dong Windows'
$shortcut.IconLocation = "$env:SystemRoot\System32\imageres.dll,109"
$shortcut.Save()

Write-Output "Startup shortcut created: $shortcutPath"
