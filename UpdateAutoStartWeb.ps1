$ErrorActionPreference = 'Stop'

Write-Output "1. Tam dung server chay ngam..."
& 'd:\Ki1Nam4\KTPM\QuanLyNhanVien\StopWebBackground.ps1'
Start-Sleep -Seconds 1

Write-Output "2. Publish ban moi nhat..."
dotnet publish 'd:\Ki1Nam4\KTPM\QuanLyNhanVien\QuanLyNhanVien\QuanLyNhanVien.csproj' -c Release -o 'd:\Ki1Nam4\KTPM\QuanLyNhanVien\publish'

Write-Output "3. Khoi dong lai server chay ngam..."
Start-Process -FilePath 'wscript.exe' -ArgumentList '"d:\Ki1Nam4\KTPM\QuanLyNhanVien\StartWebBackground.vbs"'
Start-Sleep -Seconds 2
Write-Output "Hoan tat cap nhat server tu chay!"
