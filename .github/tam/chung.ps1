$ErrorActionPreference='Stop'
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes,System.Windows.Forms,System.Drawing,System.Data
Add-Type @'
using System; using System.Runtime.InteropServices;
public static class W {
 [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Ansi)] public struct DM { [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string n; public short a,b,size,extra; public int fields; public int x,y,o,f; public short c,d,yr,t,co; [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string fn; public short lp; public int bpp,w,h,fl,fr,p1,p2,p3,p4,p5,p6,p7,p8; }
 [DllImport("user32.dll")] public static extern int ChangeDisplaySettings(ref DM d,int f);
 [DllImport("user32.dll")] public static extern bool EnumDisplaySettings(string n,int m,ref DM d);
 [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h,int c);
 [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h,IntPtr a,int x,int y,int w,int t,uint f);
 [DllImport("user32.dll")] public static extern bool SetCursorPos(int x,int y);
 [DllImport("user32.dll")] public static extern void mouse_event(int f,int x,int y,int d,int e);
 public static int Res(int w,int h){ DM d=new DM(); d.size=(short)Marshal.SizeOf(typeof(DM)); EnumDisplaySettings(null,-1,ref d); d.w=w; d.h=h; d.fields=0x180000; return ChangeDisplaySettings(ref d,0); }
}
'@
$cn='Server=(localdb)\MSSQLLocalDB;Database=ORDLIST_DEMO;Integrated Security=True;Connect Timeout=30'
function Sql($q){ $c=New-Object System.Data.SqlClient.SqlConnection($cn); $c.Open(); try{$k=$c.CreateCommand();$k.CommandText=$q;$k.ExecuteScalar()}finally{$c.Dispose()} }
function CaiDat($vai,$toi){ $d="$env:APPDATA\Ordlist"; [void](New-Item $d -ItemType Directory -Force); $t=if($toi){'true'}else{'false'}
 [IO.File]::WriteAllText("$d\caidat-demo-$vai.json","{`"GiaoDienToi`":$t,`"GiaoDienToiTheoTaiKhoan`":{`"$vai`":$t},`"TatHuongDan`":[`"$vai`"],`"TenDangNhap`":`"$vai`"}") }
function Mo($exe,$vai,$dau){ $p=Start-Process $exe -ArgumentList '--vai',$vai -PassThru
 for($i=0;$i -lt 240;$i++){ Start-Sleep 1; $p.Refresh(); if($p.HasExited){throw "$vai thoat $($p.ExitCode)"}; if($p.MainWindowTitle -like "$dau*"){ Start-Sleep 4; return $p } }; throw "khong mo $vai : $($p.MainWindowTitle)" }
$A=[Windows.Automation.AutomationElement]; $TS=[Windows.Automation.TreeScope]
function Cond($p,$v){ New-Object Windows.Automation.PropertyCondition($p,$v) }
function Tim($proc,$ten,$giay=12){ $c=New-Object Windows.Automation.AndCondition((Cond $A::ProcessIdProperty $proc.Id),(Cond $A::NameProperty $ten),(Cond $A::IsOffscreenProperty $false))
 for($i=0;$i -lt $giay*4;$i++){ foreach($w in $A::RootElement.FindAll($TS::Children,(Cond $A::ProcessIdProperty $proc.Id))){ $e=$w.FindFirst($TS::Descendants,$c); if($e){return $e} }; Start-Sleep -Milliseconds 250 }; return $null }
function Bam($proc,$ten,[switch]$thap){ $e=if($thap){TimThap $proc $ten}else{Tim $proc $ten}; if(!$e){ throw "khong thay '$ten'" }; $r=$e.Current.BoundingRectangle; BamXY ([int]($r.X+$r.Width/2)) ([int]($r.Y+$r.Height/2)); Write-Host "bam $ten"; Start-Sleep -Milliseconds 900 }
function BamXY($x,$y){ [void][W]::SetCursorPos($x,$y); Start-Sleep -Milliseconds 120; [W]::mouse_event(2,0,0,0,0); [W]::mouse_event(4,0,0,0,0) }
function O($proc){ $c=New-Object Windows.Automation.AndCondition((Cond $A::ProcessIdProperty $proc.Id),(Cond $A::ControlTypeProperty ([Windows.Automation.ControlType]::Edit)),(Cond $A::IsOffscreenProperty $false)); $l=@(); foreach($w in $A::RootElement.FindAll($TS::Children,(Cond $A::ProcessIdProperty $proc.Id))){ foreach($e in $w.FindAll($TS::Descendants,$c)){ $l+=,$e } }; $l | Sort-Object {[int]$_.Current.BoundingRectangle.Y},{[int]$_.Current.BoundingRectangle.X} }
function Dat($e,$t){ $r=$e.Current.BoundingRectangle; BamXY ([int]($r.X+$r.Width/2)) ([int]($r.Y+$r.Height/2)); Start-Sleep -Milliseconds 150; [Windows.Forms.SendKeys]::SendWait('^a'+$t); Start-Sleep -Milliseconds 400 }
function Truoc($p,$x=0,$y=0,$w=1366,$h=768){ $p.Refresh(); $m=$p.MainWindowHandle; [void][W]::ShowWindow($m,6); Start-Sleep -Milliseconds 300; [void][W]::ShowWindow($m,9); [void][W]::SetWindowPos($m,[IntPtr]::Zero,$x,$y,$w,$h,0x40); [void][W]::SetForegroundWindow($m); Start-Sleep -Milliseconds 900 }
function Chup($ten,$p){ Start-Sleep -Milliseconds 300; [void](New-Item anh -ItemType Directory -Force); $b=[Windows.Forms.Screen]::PrimaryScreen.Bounds
 if($p){ $p.Refresh(); $r=$A::FromHandle($p.MainWindowHandle).Current.BoundingRectangle; $b=[Drawing.Rectangle]::Intersect($b,(New-Object Drawing.Rectangle(([int]$r.X+8),([int]$r.Y),([int]$r.Width-16),([int]$r.Height-8)))) }
 $i=New-Object Drawing.Bitmap($b.Width,$b.Height); $g=[Drawing.Graphics]::FromImage($i); $g.CopyFromScreen($b.Location,[Drawing.Point]::Empty,$b.Size); $i.Save("$pwd\anh\$ten.png"); Write-Host "chup $ten $($b.Width)x$($b.Height)" }

function TimThap($proc,$ten){ $c=New-Object Windows.Automation.AndCondition((Cond $A::ProcessIdProperty $proc.Id),(Cond $A::NameProperty $ten),(Cond $A::IsOffscreenProperty $false)); $l=@(); foreach($w in $A::RootElement.FindAll($TS::Children,(Cond $A::ProcessIdProperty $proc.Id))){ foreach($e in $w.FindAll($TS::Descendants,$c)){ $l+=,$e } }; $l | Sort-Object {[int]$_.Current.BoundingRectangle.Y} | Select-Object -Last 1 }
function Ke($proc){ foreach($w in $A::RootElement.FindAll($TS::Children,(Cond $A::ProcessIdProperty $proc.Id))){ foreach($e in $w.FindAll($TS::Descendants,(Cond $A::IsOffscreenProperty $false))){ $k=$e.Current; $r=$k.BoundingRectangle; "KE $($k.ControlType.ProgrammaticName) [$($k.Name)] h=[$($k.HelpText)] $([int]$r.X),$([int]$r.Y),$([int]$r.Width),$([int]$r.Height)" } } }
function GuiAnh { foreach($f in Get-ChildItem anh\*.png){ Write-Host "ANH-DAU $($f.Name)"; $b=[Convert]::ToBase64String([IO.File]::ReadAllBytes($f.FullName)); for($i=0;$i -lt $b.Length;$i+=3000){ Write-Host ("B64:"+$b.Substring($i,[Math]::Min(3000,$b.Length-$i))) }; Write-Host "ANH-CUOI" } }
