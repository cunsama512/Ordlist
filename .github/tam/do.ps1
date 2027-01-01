. $PSScriptRoot\chung.ps1
CaiDat thungan $false
$p0=Mo 'C:\moi\Ordlist.UI.exe' thungan 'Thu ng'; $p0.Kill(); Start-Sleep 2   # tạo sẵn CSDL
[void](Sql "INSERT INTO dbo.CaLam(MaThuNgan,TienDauCa) SELECT MaNguoiDung,0 FROM dbo.NguoiDung n WHERE TenDangNhap='thungan' AND NOT EXISTS(SELECT 1 FROM dbo.CaLam WHERE MaThuNgan=n.MaNguoiDung AND DongLuc IS NULL)")
function Lay($p){ $p.Refresh(); $n=Sql "SELECT CONCAT(ISNULL(SUM(CAST(c.num_reads AS BIGINT)),0),' ',ISNULL(SUM(CAST(c.num_writes AS BIGINT)*c.net_packet_size),0)) FROM sys.dm_exec_connections c JOIN sys.dm_exec_sessions s ON s.session_id=c.session_id WHERE s.host_process_id=$($p.Id)"; $a="$n".Split(' '); [pscustomobject]@{Cpu=$p.TotalProcessorTime.TotalMilliseconds;Hoi=[long]$a[0];Byte=[long]$a[1]} }
# Chạy xen kẽ từng bản để không giành CPU của nhau, mỗi bản hai lượt
foreach($luot in 1,2){ foreach($ban in 'cu','moi'){
 $p=Mo "C:\$ban\Ordlist.UI.exe" thungan 'Thu ng'; Truoc $p; Start-Sleep 15
 $a=Lay $p; Start-Sleep 60; $b=Lay $p
 "KETQUA luot $luot ban $ban : CPU $([math]::Round($b.Cpu-$a.Cpu)) ms/60s, goi hoi $($b.Hoi-$a.Hoi), goi tra toi da $([math]::Round(($b.Byte-$a.Byte)/1KB)) KB, RAM $([math]::Round($p.WorkingSet64/1MB)) MB"
 Chup "do-$ban-$luot" $p
 $p.Kill(); Start-Sleep 2 } }
# Riêng câu hỏi định kỳ: thời gian và số byte thật
Add-Type -AssemblyName System.Data
