$desktopPath = [Environment]::GetFolderPath('Desktop')
$shortcutPath = Join-Path $desktopPath 'Quan Ly Nhan Vien.lnk'

$wshShell = New-Object -ComObject WScript.Shell
$shortcut = $wshShell.CreateShortcut($shortcutPath)
$shortcut.TargetPath = "$env:SystemRoot\System32\wscript.exe"
$shortcut.Arguments = '"d:\Ki1Nam4\KTPM\QuanLyNhanVien\LaunchDesktopApp.vbs"'
$shortcut.WorkingDirectory = 'd:\Ki1Nam4\KTPM\QuanLyNhanVien'
$shortcut.Description = 'Mo ung dung Quan Ly Nhan Vien o che do Desktop App'
$shortcut.IconLocation = "$env:SystemRoot\System32\imageres.dll,109"
$shortcut.Save()

Write-Output "Created shortcut at: $shortcutPath"
