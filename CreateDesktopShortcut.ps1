$rootDir = $PSScriptRoot
$vbsPath = Join-Path $rootDir 'LaunchDesktopApp.vbs'
$desktopPath = [Environment]::GetFolderPath('Desktop')
$shortcutPath = Join-Path $desktopPath 'Quan Ly Nhan Vien.lnk'

$wshShell = New-Object -ComObject WScript.Shell
$shortcut = $wshShell.CreateShortcut($shortcutPath)
$shortcut.TargetPath = "$env:SystemRoot\System32\wscript.exe"
$shortcut.Arguments = "`"$vbsPath`""
$shortcut.WorkingDirectory = $rootDir
$shortcut.Description = 'Mo ung dung Quan Ly Nhan Vien o che do Desktop App'
$shortcut.IconLocation = "$env:SystemRoot\System32\imageres.dll,109"
$shortcut.Save()

Write-Output "Created shortcut at: $shortcutPath"
