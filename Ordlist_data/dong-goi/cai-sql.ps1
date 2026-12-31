<#
Chạy trong lúc cài và gỡ, với quyền quản trị, do Ordlist.iss gọi. Không dùng để dựng Setup.exe.

Mã thoát dưới 100 là xong; cộng thêm:
  1  mạng đang để Public nên máy khác chưa nối vào được
  2  chưa cấp được quyền SQL Server cho người dùng Windows đang đăng nhập
  4  cần khởi động lại máy
Từ 100 là lỗi, ý nghĩa từng mã nằm ở hàm MoTaLoi trong Ordlist.iss.
#>
param(
    [Parameter(Mandatory)][ValidateSet('KiemTraDia', 'SuaDia', 'LocalDb', 'Express', 'XemGoLocalDb', 'XemGoExpress', 'GoLocalDb', 'GoExpress')][string]$Viec,
    [string]$BoCai,
    [string]$NhatKy,
    [switch]$ChoMayKhac
)

$ErrorActionPreference = 'Stop'
$ThucThe = 'SQLEXPRESS'
$MaySql = ".\$ThucThe"
$DichVu = "MSSQL`$$ThucThe"
$Cong = 1433
$TenLuat = 'Ordlist SQL Server 1433' # Ordlist.iss xóa luật này theo tên khi gỡ cài đặt.
$GocSql = 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server'
$DauCaiSql = 'HKLM:\SOFTWARE\Ordlist' # Các gói SQL Server do bộ cài này thêm vào máy; chỉ những gói đó mới được gỡ.
$KhoaDia = 'HKLM:\SYSTEM\CurrentControlSet\Services\stornvme\Parameters\Device'

# SQL Server chỉ chạy trên ổ có sector tối đa 4 KB. Nhiều ổ NVMe mới trên Windows 11 báo lớn hơn.
# https://learn.microsoft.com/troubleshoot/sql/database-engine/database-file-operations/troubleshoot-os-4kb-disk-sector-size
function Get-CoSector {
    $lon = 0
    foreach ($dong in (& "$env:SystemRoot\System32\fsutil.exe" fsinfo sectorinfo $env:SystemDrive)) {
        if ($dong -match 'PhysicalBytesPerSectorFor(Atomicity|Performance)\D*(\d+)') {
            $lon = [Math]::Max($lon, [int64]$Matches[2])
        }
    }
    $lon
}

function Get-MaThucThe {
    $khoa = Get-Item "$GocSql\Instance Names\SQL" -ErrorAction SilentlyContinue
    if ($khoa) { $khoa.GetValue($ThucThe) }
}

function Invoke-BoCai([string]$Tep, [string[]]$ThamSo) {
    Write-Host "Chay: $Tep $($ThamSo -join ' ')"
    $tienTrinh = Start-Process -FilePath $Tep -ArgumentList $ThamSo -PassThru -Wait -WindowStyle Hidden
    Write-Host "Ma thoat: $($tienTrinh.ExitCode)"
    $tienTrinh.ExitCode
}

function Invoke-Sql([string]$Lenh, [hashtable]$ThamSo = @{}) {
    $ketNoi = New-Object System.Data.SqlClient.SqlConnection(
        "Server=$MaySql;Database=master;Integrated Security=True;Connect Timeout=30")
    try {
        $ketNoi.Open()
        $sql = $ketNoi.CreateCommand()
        $sql.CommandText = $Lenh
        foreach ($ten in $ThamSo.Keys) { [void]$sql.Parameters.AddWithValue($ten, $ThamSo[$ten]) }
        $sql.ExecuteScalar()
    }
    finally { $ketNoi.Dispose() }
}

# Setup có thể chạy bằng tài khoản quản trị khác. Người sẽ mở Ordlist là người đang giữ màn hình Windows.
function Get-NguoiDangDung {
    $phien = (Get-Process -Id $PID).SessionId
    $vo = Get-CimInstance Win32_Process -Filter "Name='explorer.exe' AND SessionId=$phien" | Select-Object -First 1
    if ($vo) {
        $chu = Invoke-CimMethod -InputObject $vo -MethodName GetOwnerSid
        if ($chu.Sid) { return New-Object System.Security.Principal.SecurityIdentifier($chu.Sid) }
    }
    [System.Security.Principal.WindowsIdentity]::GetCurrent().User
}

function Get-GoiMsi {
    'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\*', 'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\*' |
        ForEach-Object { Get-ItemProperty $_ -ErrorAction SilentlyContinue } |
        Where-Object { $_.PSChildName -like '{*}' -and $_.PSObject.Properties['DisplayName'] -and
            $_.DisplayName -match 'SQL Server|ODBC Driver|OLE DB Driver' } |
        ForEach-Object PSChildName | Select-Object -Unique
}

function Save-GoiDaThem([string]$Loai, [string[]]$Truoc) {
    if (-not (Test-Path $DauCaiSql)) { [void](New-Item $DauCaiSql -Force) }
    $moi = @(Get-GoiMsi | Where-Object { $_ -notin $Truoc })
    Write-Host "Da them: $($moi -join ' ')"
    [void](New-ItemProperty $DauCaiSql -Name $Loai -PropertyType MultiString -Value $moi -Force)
}

# 0: gỡ được mà không mất dữ liệu của ai. 107: còn dữ liệu. 108: không phải do bộ cài này cài.
function Test-CoTheGo([string]$Loai) {
    if (-not (Get-ItemProperty $DauCaiSql -Name $Loai -ErrorAction SilentlyContinue)) { return 108 }
    if ($Loai -eq 'LocalDb') {
        # LocalDB có dữ liệu riêng cho từng người dùng Windows.
        $cuaToi = "$env:LOCALAPPDATA\Microsoft\Microsoft SQL Server Local DB\Instances"
        $khac = Get-ChildItem "$env:SystemDrive\Users\*\AppData\Local\Microsoft\Microsoft SQL Server Local DB\Instances\*" -Directory -ErrorAction SilentlyContinue |
            Where-Object FullName -ne "$cuaToi\MSSQLLocalDB"
        if ($khac) { return 107 }
        if (-not (Test-Path "$cuaToi\MSSQLLocalDB")) { return 0 }
        $script:MaySql = '(localdb)\MSSQLLocalDB'
    }
    $csdl = Invoke-Sql "SELECT STRING_AGG(CONVERT(NVARCHAR(MAX), name), N'|') FROM sys.databases WHERE database_id > 4"
    foreach ($ten in ("$csdl" -split '\|' | Where-Object { $_ })) {
        # Cơ sở dữ liệu nhà hàng chưa có tài khoản nào là mới cài, chưa ai dùng.
        if ($ten -ne 'ORDLIST_NHAHANG' -or (Invoke-Sql 'SELECT COUNT(*) FROM ORDLIST_NHAHANG.dbo.NguoiDung') -gt 0) {
            Write-Host "Con du lieu: $ten"
            return 107
        }
    }
    0
}

function Remove-GoiDaThem([string]$Loai) {
    $goi = @((Get-ItemProperty $DauCaiSql).$Loai)
    # Hai lượt vì có gói phải đợi gói khác gỡ trước.
    foreach ($lan in 1, 2) {
        foreach ($ma in ($goi | Where-Object { $_ -and $_ -in @(Get-GoiMsi) })) {
            [void](Invoke-BoCai "$env:SystemRoot\System32\msiexec.exe" @('/x', $ma, '/qn', '/norestart', 'MSIRESTARTMANAGERCONTROL=Disable'))
        }
    }
    Remove-ItemProperty $DauCaiSql -Name $Loai
}

function Uninstall-LocalDb {
    # Kiểm tra trong tiến trình riêng: kết nối LocalDB làm PowerShell giữ một DLL của nó,
    # và Windows Installer sẽ đóng tiến trình nào đang giữ file cần gỡ, tức là đóng chính script này.
    $ma = Invoke-BoCai "$PSHOME\powershell.exe" @('-NoProfile', '-NonInteractive', '-ExecutionPolicy', 'Bypass', '-File', "`"$PSCommandPath`"", '-Viec', 'XemGoLocalDb')
    if ($ma) { return $ma }
    $exe = Get-ChildItem "$env:ProgramFiles\Microsoft SQL Server\*\Tools\Binn\SqlLocalDB.exe" | Select-Object -Last 1
    $thuMuc = "$env:LOCALAPPDATA\Microsoft\Microsoft SQL Server Local DB\Instances\MSSQLLocalDB"
    if ($exe -and (Test-Path $thuMuc)) {
        [void](Invoke-BoCai $exe.FullName @('stop', 'MSSQLLocalDB', '-k'))
        [void](Invoke-BoCai $exe.FullName @('delete', 'MSSQLLocalDB'))
    }
    Remove-GoiDaThem 'LocalDb'
    if (Get-ChildItem 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions' -ErrorAction SilentlyContinue) { 109 } else { 0 }
}

function Uninstall-Express {
    $ma = Test-CoTheGo 'Express'
    if ($ma) { return $ma }
    $thuMuc = "$env:ProgramFiles\Microsoft SQL Server\$(Get-MaThucThe)"
    $boGo = Get-ChildItem "$env:ProgramFiles\Microsoft SQL Server\*\Setup Bootstrap\SQL*\setup.exe" | Select-Object -Last 1
    $ma = Invoke-BoCai $boGo.FullName @('/Q', '/ACTION=Uninstall', '/FEATURES=SQLEngine', "/INSTANCENAME=$ThucThe")
    if ($ma -notin 0, 3010 -or (Get-MaThucThe)) { return 109 }
    # Máy còn SQL Server khác thì giữ các gói dùng chung cho nó.
    $khac = Get-Item "$GocSql\Instance Names\SQL" -ErrorAction SilentlyContinue
    if (-not $khac -or $khac.ValueCount -eq 0) { Remove-GoiDaThem 'Express' } else { Remove-ItemProperty $DauCaiSql -Name Express }
    # Bản sao lưu của quán không bao giờ bị xóa theo.
    if (Get-ChildItem $thuMuc -Recurse -Filter *.bak -ErrorAction SilentlyContinue) { Write-Host "Giu ban sao luu trong $thuMuc" }
    else { Remove-Item $thuMuc -Recurse -Force -ErrorAction SilentlyContinue }
    if ($ma -eq 3010) { 4 } else { 0 }
}

function Install-LocalDb {
    $truoc = @(Get-GoiMsi)
    $ma = Invoke-BoCai "$env:SystemRoot\System32\msiexec.exe" @(
        '/i', "`"$BoCai`"", '/qn', '/norestart', 'IACCEPTSQLLOCALDBLICENSETERMS=YES', '/L*v', "`"$NhatKy.msi.log`"")
    if ($ma -eq 1618) { return 103 }
    if ($ma -notin 0, 1641, 3010) { return 101 }
    Save-GoiDaThem 'LocalDb' $truoc
    if ($ma -eq 0) { 0 } else { 4 }
}

function Install-Express {
    $ketQua = 0
    if (-not (Get-MaThucThe)) {
        $truoc = @(Get-GoiMsi)
        # Tên nhóm quản trị đổi theo ngôn ngữ của Windows nên phải lấy từ SID.
        $quanTri = (New-Object System.Security.Principal.SecurityIdentifier('S-1-5-32-544')).Translate(
            [System.Security.Principal.NTAccount]).Value
        $ma = Invoke-BoCai $BoCai @(
            '/Q', '/IACCEPTSQLSERVERLICENSETERMS', '/ACTION=Install', '/FEATURES=SQLEngine',
            "/INSTANCENAME=$ThucThe", "/SQLSYSADMINACCOUNTS=`"$quanTri`"", '/SQLSVCSTARTUPTYPE=Automatic',
            '/SQLCOLLATION=SQL_Latin1_General_CP1_CI_AS', '/UPDATEENABLED=False', '/SUPPRESSPRIVACYSTATEMENTNOTICE')
        if ($ma -eq 1618) { return 103 }
        if ($ma -notin 0, 3010) { return 102 }
        Save-GoiDaThem 'Express' $truoc
        if ($ma -eq 3010) { $ketQua = $ketQua -bor 4 }
    }

    $khoa = "$GocSql\$(Get-MaThucThe)\MSSQLServer"
    $phienBan = [version](Get-ItemProperty "$khoa\CurrentVersion").CurrentVersion
    if ($phienBan.Major -lt 13) { return 104 } # Script CSDL dùng CREATE OR ALTER, có từ SQL Server 2016.

    $dv = Get-Service $DichVu
    if ($dv.StartType -ne 'Automatic') { Set-Service $DichVu -StartupType Automatic }
    if ($dv.Status -ne 'Running') { Start-Service $DichVu }

    if (-not (Grant-Quyen)) { $ketQua = $ketQua -bor 2 }
    if ($ChoMayKhac) {
        $ma = Open-Mang $khoa
        if ($ma -ge 100) { return $ma }
        $ketQua = $ketQua -bor $ma
    }
    $ketQua
}

function Grant-Quyen {
    $nguoi = Get-NguoiDangDung
    try {
        if ((Invoke-Sql "SELECT IS_SRVROLEMEMBER('sysadmin')") -ne 1) {
            Write-Host 'Tai khoan dang cai khong quan ly duoc SQL Server co san.'
            return $false
        }
        # Cấp thẳng cho người dùng: quyền của nhóm quản trị chỉ có tác dụng khi mở app bằng Run as administrator.
        [void](Invoke-Sql @'
DECLARE @Ten SYSNAME = SUSER_SNAME(@Sid), @Lenh NVARCHAR(MAX);
IF @Ten IS NULL THROW 50001, N'Khong doi duoc SID ra ten tai khoan.', 1;
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE sid = @Sid)
BEGIN
    SET @Lenh = N'CREATE LOGIN ' + QUOTENAME(@Ten) + N' FROM WINDOWS';
    EXEC (@Lenh);
END;
SET @Lenh = N'ALTER SERVER ROLE sysadmin ADD MEMBER ' + QUOTENAME(@Ten);
EXEC (@Lenh);
'@ @{ '@Sid' = (Get-SidNhiPhan $nguoi) })
        $true
    }
    catch {
        Write-Host "Chua cap duoc quyen: $_"
        $false
    }
}

function Get-SidNhiPhan($Sid) {
    $byte = New-Object byte[] $Sid.BinaryLength
    $Sid.GetBinaryForm($byte, 0)
    , $byte
}

# Làm thay bốn bước trong màn hình "Cho máy khác kết nối". Mật khẩu kết nối vẫn do app tạo.
function Open-Mang([string]$Khoa) {
    $dvId = (Get-CimInstance Win32_Service -Filter "Name='$DichVu'").ProcessId
    $chiem = Get-NetTCPConnection -LocalPort $Cong -State Listen -ErrorAction SilentlyContinue |
        Where-Object OwningProcess -ne $dvId
    if ($chiem) {
        Write-Host "Cong $Cong dang do tien trinh $($chiem[0].OwningProcess) dung."
        return 105
    }

    $tcp = "$Khoa\SuperSocketNetLib\Tcp"
    $canDoi = (Get-ItemProperty $Khoa).LoginMode -ne 2 -or (Get-ItemProperty $tcp).Enabled -ne 1 -or
        (Get-ItemProperty "$tcp\IPAll").TcpPort -ne "$Cong"
    if ($canDoi) {
        Set-ItemProperty $Khoa LoginMode 2
        Set-ItemProperty $tcp Enabled 1
        Set-ItemProperty "$tcp\IPAll" TcpPort "$Cong"
        Set-ItemProperty "$tcp\IPAll" TcpDynamicPorts ''
        Restart-Service $DichVu -Force
    }

    if (-not (Get-NetFirewallRule -DisplayName $TenLuat -ErrorAction SilentlyContinue)) {
        [void](New-NetFirewallRule -DisplayName $TenLuat -Direction Inbound -Action Allow -Protocol TCP -LocalPort $Cong -Profile Private)
    }
    if (Get-NetConnectionProfile -ErrorAction SilentlyContinue | Where-Object NetworkCategory -eq 'Private') { 0 } else { 1 }
}

if ($NhatKy) { [void](Start-Transcript -Path $NhatKy -Append) }
$maThoat = 199
try {
    $maThoat = @(switch ($Viec) {
        'KiemTraDia' { if ((Get-CoSector) -gt 4096) { 106 } else { 0 } }
        'SuaDia' {
            if (-not (Test-Path $KhoaDia)) { [void](New-Item $KhoaDia -Force) }
            [void](New-ItemProperty $KhoaDia -Name ForcedPhysicalSectorSizeInBytes -PropertyType MultiString -Value '* 4095' -Force)
            4
        }
        'LocalDb' { Install-LocalDb }
        'Express' { Install-Express }
        'XemGoLocalDb' { Test-CoTheGo 'LocalDb' }
        'XemGoExpress' { Test-CoTheGo 'Express' }
        'GoLocalDb' { Uninstall-LocalDb }
        'GoExpress' { Uninstall-Express }
    })[-1] # Lấy giá trị cuối, phòng khi lệnh nào đó in thêm ra.
}
catch {
    Write-Host "LOI: $($_ | Out-String)"
}
Write-Host "Ket qua: $maThoat"
if ($NhatKy) { [void](Stop-Transcript) }
exit $maThoat
