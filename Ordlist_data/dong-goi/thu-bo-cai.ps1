<#
Cài thử bộ cài vừa dựng, mở app, cài đè, gỡ, rồi gỡ sạch cả SQL Server. CHỈ chạy trên máy thử: script cài và sửa cấu hình SQL Server thật.
GitHub Actions gọi file này sau dong-goi.ps1. Mọi nhật ký được gom vào thư mục nhat-ky.
#>
param([Parameter(Mandatory)][ValidateSet('Demo', 'NhaHang')][string]$Ban)

$ErrorActionPreference = 'Stop'
$NhatKy = Join-Path $PSScriptRoot 'nhat-ky'
$LaDemo = $Ban -eq 'Demo'
$App = "$env:SystemDrive\" + $(if ($LaDemo) { 'OrdlistDemo' } else { 'Ordlist' })
$MaApp = if ($LaDemo) { '{9C0D6E0B-6B0F-4E53-9D42-6B1E1B0C7A11}' } else { '{2F7B3C58-0D0E-4C0A-8C57-0E5D2C9B4F22}' }
$KhoaGo = "HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\${MaApp}_is1"
[void](New-Item $NhatKy -ItemType Directory -Force)
$Setup = Get-ChildItem "$PSScriptRoot\ket-qua\*.exe" | Where-Object Name -like $(if ($LaDemo) { 'Ordlist-Demo-*' } else { 'Ordlist-Setup-*' }) |
    Sort-Object LastWriteTime | Select-Object -Last 1

function Assert-Dung([string]$Ten, [scriptblock]$DieuKien) {
    if (-not (& $DieuKien)) { throw "KHÔNG ĐẠT: $Ten" }
    Write-Host "Đạt: $Ten"
}

function Invoke-Setup([string]$Ten, [string[]]$Them = @()) {
    $bam = [Diagnostics.Stopwatch]::StartNew()
    $p = Start-Process $Setup.FullName -ArgumentList (@('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', "/LOG=`"$NhatKy\$Ten.log`"") + $Them) -PassThru -Wait
    Copy-Item "$env:ProgramData\Ordlist\nhat-ky-cai-dat\*" $NhatKy -ErrorAction SilentlyContinue
    Assert-Dung "$Ten, mã $($p.ExitCode), $([int]$bam.Elapsed.TotalSeconds) giây" { $p.ExitCode -eq 0 }
}

function Read-Sql([string]$May, [string]$Csdl, [string]$Lenh) {
    $kn = New-Object System.Data.SqlClient.SqlConnection("Server=$May;Database=$Csdl;Integrated Security=True;Connect Timeout=30")
    try { $kn.Open(); $l = $kn.CreateCommand(); $l.CommandText = $Lenh; $l.ExecuteScalar() } finally { $kn.Dispose() }
}

$thamSo = @(if (-not $LaDemo) { '/VAITRO=maychu', '/CHOMAYKHAC=1' })
if ($LaDemo) {
    # Máy của GitHub có sẵn LocalDB. Gỡ đi để thử đúng trường hợp máy khách chưa có gì.
    Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\*' | Where-Object DisplayName -like '*LocalDB*' | ForEach-Object {
        Write-Host "Gỡ sẵn: $($_.DisplayName)"
        [void](Start-Process msiexec.exe -ArgumentList '/x', $_.PSChildName, '/qn', '/norestart' -PassThru -Wait)
    }
    $khoaLocalDb = 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions'
    Assert-Dung 'máy thử chưa có LocalDB' { -not (Get-ChildItem $khoaLocalDb -ErrorAction SilentlyContinue) }
}
Invoke-Setup 'cai-lan-dau' $thamSo
Assert-Dung 'có file chương trình' { Test-Path "$App\Ordlist.UI.exe" }
Assert-Dung 'có tên trong danh sách gỡ cài đặt' { Test-Path $KhoaGo }
Assert-Dung 'người dùng thường không sửa được thư mục cài' {
    -not ((Get-Acl $App).Access | Where-Object { $_.IdentityReference -match 'Users' -and $_.FileSystemRights -match 'Modify|Write|FullControl' })
}

if ($LaDemo) {
    $may = '(localdb)\MSSQLLocalDB'
    $csdl = 'ORDLIST_DEMO'
} else {
    $may = '.\SQLEXPRESS'
    $csdl = 'ORDLIST_NHAHANG'
    Assert-Dung 'dịch vụ SQL Server tự chạy cùng Windows' { $d = Get-Service 'MSSQL$SQLEXPRESS'; $d.Status -eq 'Running' -and $d.StartType -eq 'Automatic' }
    Assert-Dung 'SQL Server cho đăng nhập bằng mật khẩu' { (Read-Sql $may master "SELECT CONVERT(INT, SERVERPROPERTY('IsIntegratedSecurityOnly'))") -eq 0 }
    Assert-Dung 'cổng 1433 đang nghe' { (New-Object Net.Sockets.TcpClient('127.0.0.1', 1433)).Connected }
    Assert-Dung 'tường lửa mở cho mạng riêng' { "$((Get-NetFirewallRule -DisplayName 'Ordlist SQL Server 1433').Profile)" -eq 'Private' }
    # Giả lập lựa chọn "Máy này giữ dữ liệu" ở lần mở đầu.
    [IO.File]::WriteAllText("$env:ProgramData\Ordlist\ketnoi.json", '{"GiuDuLieu":true,"DiaChi":".\\SQLEXPRESS","MatKhauMaHoa":null}')
}

$tienTrinh = Start-Process "$App\Ordlist.UI.exe" -PassThru
try {
    # Bản demo ghi thêm vài dòng cho dữ liệu mẫu nên số đếm có thể lớn hơn số file.
    # App chạy lần lượt các file nâng cấp và ghi lại từng file, nên đủ số file là đã chuẩn bị xong.
    $soFile = @(Get-ChildItem "$PSScriptRoot\..\..\database\cap_nhat\*.sql").Count
    $daChay = 0
    for ($i = 0; $i -lt 60 -and $daChay -lt $soFile; $i++) {
        Start-Sleep 2
        if ($tienTrinh.HasExited) { throw "App tự tắt, mã $($tienTrinh.ExitCode)" }
        try { $daChay = Read-Sql $may $csdl 'SELECT COUNT(*) FROM dbo.PhienBanCsdl' } catch { }
    }
    Assert-Dung "app mở được và tạo cơ sở dữ liệu ($daChay/$soFile bản nâng cấp)" { $daChay -ge $soFile }
    $soBang = Read-Sql $may $csdl 'SELECT COUNT(*) FROM sys.tables'
    Start-Sleep 10
    $tienTrinh.Refresh()
    Write-Host "Cửa sổ đang mở: $($tienTrinh.MainWindowTitle)"
    Add-Type -AssemblyName System.Windows.Forms, System.Drawing
    $man = [Windows.Forms.Screen]::PrimaryScreen.Bounds
    $anh = New-Object Drawing.Bitmap $man.Width, $man.Height
    [Drawing.Graphics]::FromImage($anh).CopyFromScreen(0, 0, 0, 0, $anh.Size)
    $anh.Save("$NhatKy\app-dang-mo.png")

    # App đang mở thì bộ cài phải dừng, không được tự đóng app và làm mất đơn đang lập.
    $p = Start-Process $Setup.FullName -ArgumentList '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART' -PassThru -Wait
    Assert-Dung "không cài đè khi app đang mở (mã $($p.ExitCode))" { $p.ExitCode -ne 0 -and -not $tienTrinh.HasExited }
}
finally {
    if (-not $tienTrinh.HasExited) { Stop-Process $tienTrinh; $tienTrinh.WaitForExit() }
}

Invoke-Setup 'cai-de' $thamSo
Assert-Dung 'cài đè giữ nguyên dữ liệu' { (Read-Sql $may $csdl 'SELECT COUNT(*) FROM sys.tables') -eq $soBang }

$go = Start-Process "$App\unins000.exe" -ArgumentList '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART' -PassThru -Wait
Assert-Dung "gỡ được, mã $($go.ExitCode)" { $go.ExitCode -eq 0 -and -not (Test-Path "$App\Ordlist.UI.exe") -and -not (Test-Path $KhoaGo) }
Assert-Dung 'gỡ xong dữ liệu vẫn còn' { (Read-Sql $may $csdl 'SELECT COUNT(*) FROM sys.tables') -eq $soBang }

# Cài lại rồi gỡ sạch. Còn dữ liệu thì SQL Server phải ở lại, hết dữ liệu mới được gỡ.
function Test-ConSql {
    if ($LaDemo) { [bool](Get-ChildItem $khoaLocalDb -ErrorAction SilentlyContinue) } else { [bool](Get-Service 'MSSQL$SQLEXPRESS' -ErrorAction SilentlyContinue) }
}
function Invoke-GoSach {
    $p = Start-Process "$App\unins000.exe" -ArgumentList '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', '/GOSQL=1' -PassThru -Wait
    # unins000.exe chép mình ra thư mục tạm rồi thoát trước, nên phải đợi thêm bản chép đó.
    for ($i = 0; $i -lt 300 -and (Get-Process | Where-Object { $_.Name -match '^(_unins|_iu)' }); $i++) { Start-Sleep 1 }
    Start-Sleep 2
    Copy-Item "$env:TEMP\ordlist-go-cai-dat.log" $NhatKy -ErrorAction SilentlyContinue
    Assert-Dung "gỡ, mã $($p.ExitCode)" { $p.ExitCode -eq 0 }
}
if (-not $LaDemo) { [void](Read-Sql $may master 'CREATE DATABASE CUA_NGUOI_KHAC') }
Invoke-Setup 'cai-lai-1' $thamSo
Invoke-GoSach
Assert-Dung 'còn dữ liệu thì SQL Server không bị gỡ' { Test-ConSql }
Invoke-Setup 'cai-lai-2' $thamSo
[void](Read-Sql $may master "ALTER DATABASE $csdl SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE $csdl")
if (-not $LaDemo) { [void](Read-Sql $may master 'DROP DATABASE CUA_NGUOI_KHAC') }
Invoke-GoSach
Assert-Dung 'hết dữ liệu thì SQL Server được gỡ' { -not (Test-ConSql) }
$conLai = @($App, "$env:ProgramData\Ordlist", 'HKLM:\SOFTWARE\Ordlist') | Where-Object { Test-Path $_ }
Assert-Dung "không còn thư mục và dấu vết của Ordlist (còn: $conLai)" { -not $conLai }
Write-Host 'Gói SQL Server còn lại trên máy:'
Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\*' | Where-Object { $_.PSObject.Properties['DisplayName'] -and $_.DisplayName -match 'SQL Server|ODBC Driver|OLE DB' } |
    ForEach-Object { Write-Host "  $($_.DisplayName)" }

if (-not $LaDemo) {
    Assert-Dung 'gỡ xong tường lửa đã đóng' { -not (Get-NetFirewallRule -DisplayName 'Ordlist SQL Server 1433' -ErrorAction SilentlyContinue) }
}
