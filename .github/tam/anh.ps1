. $PSScriptRoot\chung.ps1
"do phan giai: $([W]::Res(1600,900))"; [Windows.Forms.Screen]::PrimaryScreen.Bounds
$x='C:\moi\Ordlist.UI.exe'
foreach($v in 'phucvu','thungan','admin'){ CaiDat $v $false }
try {
 $tn=Mo $x thungan 'Thu ng'
 $mon=Sql "SELECT TOP 2 TenMonAn FROM dbo.MonAn WHERE ConHang=1 AND TrangThai=1 ORDER BY MaMonAn"
 $ky=@(Sql "SELECT TOP 1 KyHieu FROM dbo.MonAn WHERE ConHang=1")
 [void](Sql "UPDATE dbo.DonHang SET NgayDat=DATEADD(DAY,-1,NgayDat), SoDon=CONVERT(CHAR(8),DATEADD(DAY,-1,GETDATE()),112)+'-999' WHERE BanHoacDiaChi=N'Bàn 3' AND TrangThai=1")
 $pv=Mo $x phucvu 'Ph'
 function ThemMon($p,$go){ $s=(O $p | Where-Object {$_.Current.BoundingRectangle.Width -gt 250} | Select-Object -First 1); Dat $s $go; [Windows.Forms.SendKeys]::SendWait('{ENTER}'); Start-Sleep -Milliseconds 700 }
 function GhiBan($p,$ban){ $w=$A::FromHandle($p.MainWindowHandle).Current.BoundingRectangle; $l=@(O $p | Where-Object {$_.Current.BoundingRectangle.X -gt $w.X+$w.Width*0.55}); $e=$l | Where-Object {($_.Current.Name+$_.Current.HelpText) -like '*bàn*'} | Select-Object -First 1; if(!$e){$e=$l[2]}; Dat $e $ban }
 Truoc $pv; Ke $pv; ThemMon $pv 'pho'; ThemMon $pv 'tra'; GhiBan $pv 'ban 05'; Chup '00-phuc-vu-len-don' $pv
 Bam $pv 'Gửi bếp'; Start-Sleep 2
 Truoc $tn
 Bam $tn 'Thu ngân'; Start-Sleep 2; ThemMon $tn 'pho'; GhiBan $tn '5'; Chup '01-thu-ngan-khong-con-gui-bep' $tn
 Bam $tn 'Thanh toán'; Start-Sleep 2; Chup '02-canh-bao-trung-ban' $tn
 [Windows.Forms.SendKeys]::SendWait('{ENTER}'); Start-Sleep 2; Chup '03-da-mo-don-cu' $tn
 [Windows.Forms.SendKeys]::SendWait('{ENTER}'); Start-Sleep 1
 Bam $tn 'Đơn hàng'; Start-Sleep 3; Chup '04-mau-don' $tn
 # Phục vụ lập dở một đơn, rồi Chủ quán thêm mã và khóa tài khoản
 Truoc $pv; ThemMon $pv 'pho'; GhiBan $pv '9'
 $ad=Mo $x admin 'Ch'; Truoc $ad
 Bam $ad 'Khuyến mãi và phụ phí'; Start-Sleep 2; Bam $ad 'Thêm mã'; Start-Sleep 1
 [Windows.Forms.SendKeys]::SendWait('TET10{TAB}Giam gia Tet{TAB}{TAB}{TAB}10'); Start-Sleep 1; Chup '05a-them-ma' $ad
 Bam $ad 'Lưu'; for($i=0;$i -lt 30;$i++){ if(Tim $ad 'Đã gửi tới các máy đang mở. Mã giảm giá mới: TET10, Giam gia Tet' 1){break} }; Chup '05-popup-chu-quan' $ad
 Truoc $pv; Chup '06a-popup-phuc-vu' $pv
 Truoc $ad; Bam $ad 'Sửa'; Start-Sleep 1; [Windows.Forms.SendKeys]::SendWait('{ESC}')
 # Còn/hết từ thu ngân để máy khác hiện popup
 Truoc $tn; Bam $tn 'Thực đơn'; Start-Sleep 2; Bam $tn 'Đổi sang Hết'; Truoc $pv; Start-Sleep 4; Chup '06-popup-phuc-vu-mon-het' $pv
 Truoc $ad; Bam $ad 'Nhân viên'; Start-Sleep 2
 $ten=Sql "SELECT HoTen FROM dbo.NguoiDung WHERE TenDangNhap='phucvu'"; Bam $ad $ten; Bam $ad 'Khóa' -thap; Start-Sleep 1
 $pvDon=Sql "SELECT MAX(MaDonHang) FROM dbo.DonHang"
 if(Tim $ad 'phucvu' 1){}; Chup '07a-hoi-khoa' $ad
 [Windows.Forms.SendKeys]::SendWait('{LEFT}{ENTER}'); Start-Sleep 2; Chup '07-chu-quan-da-khoa' $ad
 Start-Sleep 7; $pv.Refresh(); "cua so phuc vu: $($pv.MainWindowTitle)"; Truoc $pv 0 0 1000 640; Chup '08-phuc-vu-bi-dua-ra' $pv
 "don nhap tu luu: $(Sql "SELECT SoDon+' '+ISNULL(BanHoacDiaChi,'') FROM dbo.DonHang WHERE MaDonHang>$pvDon")"
 $tn.Kill(); CaiDat thungan $true; $tn=Mo $x thungan 'Thu ng'; Truoc $tn; Bam $tn 'Đơn hàng'; Start-Sleep 3; Chup '09-mau-don-nen-toi' $tn
} catch { $_ | Out-String | Write-Host; $_.ScriptStackTrace; Chup 'loi' $null; foreach($p in $pv,$tn,$ad){ if($p -and !$p.HasExited){ "== $($p.MainWindowTitle)"; Ke $p } }; $hong=1 }
GuiAnh; exit [int]$hong
