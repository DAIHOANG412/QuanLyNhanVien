$publishExe = 'd:\Ki1Nam4\KTPM\QuanLyNhanVien\publish\QuanLyNhanVien.exe'
$procs = Get-Process -Name 'QuanLyNhanVien' -ErrorAction SilentlyContinue | Where-Object {
    $_.Path -ieq $publishExe
}
if ($procs) {
    $procs | Stop-Process -Force
    Write-Output "Da tat server chay ngam QuanLyNhanVien."
} else {
    Write-Output "Khong co server chay ngam nao dang chay."
}
