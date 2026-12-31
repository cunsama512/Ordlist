<#
Dựng bộ cài Ordlist trên Windows. Cách dùng thường ngày: bấm đúp "Dong goi.cmd".
    .\dong-goi.ps1                 dựng cả hai bản
    .\dong-goi.ps1 -Ban NhaHang    chỉ dựng bản nhà hàng
Chỉ cần .NET 10 SDK. Inno Setup và bộ cài SQL Server được tải một lần rồi giữ trong thư mục tai-ve.
#>
param([ValidateSet('TatCa', 'Demo', 'NhaHang')][string]$Ban = 'TatCa')

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue' # Thanh tiến độ của PowerShell 5.1 làm tải chậm đi nhiều lần.
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$Goc = Split-Path $PSScriptRoot -Parent
$TaiVe = Join-Path $PSScriptRoot 'tai-ve'
$Ra = Join-Path $PSScriptRoot 'ket-qua'
$PhienBan = ([xml](Get-Content "$Goc\Directory.Build.props" -Encoding UTF8)).Project.PropertyGroup.Version

# Đổi phiên bản Inno Setup thì phải sửa cả mã băm: (Get-FileHash <tệp>).Hash
$InnoPhienBan = '6.7.3'
$InnoMaBam = 'F780898E402FF80612CC8D9FCB8C6E02932BD1CB4C900FFDAA31F9341CFB49F4'
$NguonSql = 'https://download.microsoft.com/download/3/8/d/38de7036-2433-4207-8eae-06e247e17b25'

$CacBan = @{
    Demo    = @{ HoSo = 'win-x64'; Sql = 'SqlLocalDB.msi' }
    NhaHang = @{ HoSo = 'win-x64-nhahang'; Sql = 'SQLEXPR_x64_ENU.exe' }
}

function Get-Tep([string]$DiaChi, [string]$Dich, [scriptblock]$KiemTra) {
    if (-not (Test-Path $Dich)) {
        Write-Host "Tải $DiaChi"
        # Tải ra tên tạm: mất mạng giữa chừng thì lần sau không dùng nhầm tệp dở.
        Invoke-WebRequest $DiaChi -OutFile "$Dich.dang-tai" -UseBasicParsing
        Move-Item "$Dich.dang-tai" $Dich
    }
    if (-not (& $KiemTra $Dich)) {
        Remove-Item $Dich
        throw "Tệp tải từ $DiaChi không đúng bản gốc nên đã bị xóa. Hãy chạy lại."
    }
}

function Get-Inno {
    $goi = "$TaiVe\innosetup-$InnoPhienBan.zip"
    Get-Tep "https://api.nuget.org/v3-flatcontainer/tools.innosetup/$InnoPhienBan/tools.innosetup.$InnoPhienBan.nupkg" $goi {
        (Get-FileHash $args[0] -Algorithm SHA256).Hash -eq $InnoMaBam
    }
    $thuMuc = "$TaiVe\innosetup-$InnoPhienBan"
    if (-not (Test-Path "$thuMuc\tools\ISCC.exe")) { Expand-Archive $goi $thuMuc -Force }
    "$thuMuc\tools\ISCC.exe"
}

function Test-ChuKyMicrosoft([string]$Tep) {
    $chuKy = Get-AuthenticodeSignature $Tep
    $chuKy.Status -eq 'Valid' -and $chuKy.SignerCertificate.Subject -match 'O=Microsoft Corporation'
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'Máy chưa có .NET 10 SDK. Tải ở https://dotnet.microsoft.com/download/dotnet/10.0 rồi chạy lại.'
}
[void](New-Item $TaiVe, $Ra -ItemType Directory -Force)
$iscc = Get-Inno

foreach ($ten in $(if ($Ban -eq 'TatCa') { 'Demo', 'NhaHang' } else { $Ban })) {
    $b = $CacBan[$ten]
    Write-Host "`n=== Bản $ten $PhienBan ==="
    Get-Tep "$NguonSql/$($b.Sql)" "$TaiVe\$($b.Sql)" { Test-ChuKyMicrosoft $args[0] }

    # Dựng vào thư mục trống, để tệp đã bỏ khỏi mã nguồn không lọt vào bộ cài.
    $app = "$PSScriptRoot\tam\$ten"
    if (Test-Path $app) { Remove-Item $app -Recurse }
    # Không nén trong file .exe: Inno Setup nén tốt hơn và app mở nhanh hơn.
    dotnet publish "$Goc\src\Ordlist.UI" "-p:PublishProfile=$($b.HoSo)" -p:EnableCompressionInSingleFile=false -o $app
    if ($LASTEXITCODE) { throw "Không dựng được app bản $ten." }

    & $iscc /Q "/DBan=$ten" "/DPhienBan=$PhienBan" "/DThuMucApp=$app" "/DThuMucTaiVe=$TaiVe" "/DThuMucRa=$Ra" "$PSScriptRoot\Ordlist.iss"
    if ($LASTEXITCODE) { throw "Không dựng được Setup.exe bản $ten." }
}

Write-Host "`nXong. Bộ cài nằm ở ${Ra}:"
Get-ChildItem $Ra -Filter "*-$PhienBan.exe" | ForEach-Object { Write-Host ('  {0}  {1:N0} MB' -f $_.Name, ($_.Length / 1MB)) }
