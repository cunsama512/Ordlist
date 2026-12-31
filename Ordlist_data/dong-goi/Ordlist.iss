; Bộ cài Ordlist. Đừng biên dịch thẳng file này: chạy "Dong goi.cmd", nó dựng app, tải SQL Server rồi gọi Inno Setup.
; Tham số nhận từ dong-goi.ps1: Ban (Demo | NhaHang), PhienBan, ThuMucApp, ThuMucTaiVe, ThuMucRa.

#ifndef Ban
  #error Hãy chạy Dong goi.cmd thay vì biên dịch thẳng file này.
#endif

#if Ban == "Demo"
  #define Ten "Ordlist Demo"
  #define MaApp "{{9C0D6E0B-6B0F-4E53-9D42-6B1E1B0C7A11}"
  #define KhoaGo "{9C0D6E0B-6B0F-4E53-9D42-6B1E1B0C7A11}_is1"
  #define TepSql "SqlLocalDB.msi"
  #define TenSql "SQL Server 2022 Express LocalDB"
  #define LoaiSql "LocalDb"
#else
  #define Ten "Ordlist"
  #define MaApp "{{2F7B3C58-0D0E-4C0A-8C57-0E5D2C9B4F22}"
  #define KhoaGo "{2F7B3C58-0D0E-4C0A-8C57-0E5D2C9B4F22}_is1"
  #define TepSql "SQLEXPR_x64_ENU.exe"
  #define TenSql "SQL Server 2022 Express"
  #define LoaiSql "Express"
#endif
#define KhoaGoBanKia Ban == "Demo" ? "{2F7B3C58-0D0E-4C0A-8C57-0E5D2C9B4F22}_is1" : "{9C0D6E0B-6B0F-4E53-9D42-6B1E1B0C7A11}_is1"
#define Exe "Ordlist.UI.exe"

[Setup]
; Không bao giờ đổi AppId: Windows dựa vào đó để biết đây là bản cập nhật chứ không phải app mới.
AppId={#MaApp}
AppName={#Ten}
AppVersion={#PhienBan}
AppVerName={#Ten} {#PhienBan}
AppPublisher=Ordlist
AppPublisherURL=https://github.com/cunsama512/Ordlist
VersionInfoVersion={#PhienBan}
VersionInfoDescription=Bộ cài {#Ten}
; Tên này phải khớp với Program.cs: app đang mở thì bộ cài nhắc đóng, để không mất đơn đang lập.
AppMutex=Ordlist.DangChay.{#Ban}
DefaultDirName={sd}\{#StringChange(Ten, " ", "")}
DefaultGroupName={#Ten}
DisableProgramGroupPage=yes
DisableDirPage=auto
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.17763
WizardStyle=modern
DisableWelcomePage=no
WizardSmallImageFile=..\src\Ordlist.UI\HinhAnh\logo-ordlist.png
SetupIconFile=..\src\Ordlist.UI\HinhAnh\logo-ordlist.ico
UninstallDisplayIcon={app}\{#Exe}
SetupLogging=yes
Compression=lzma2/max
SolidCompression=yes
OutputDir={#ThuMucRa}
OutputBaseFilename={#StringChange(Ten, " ", "-")}-Setup-{#PhienBan}

[Languages]
Name: "vi"; MessagesFile: "Vietnamese.isl"

[Messages]
; Tiếng Việt cần nhiều chỗ hơn các nhãn mặc định, và nói thẳng việc cần làm.
WelcomeLabel2=Bộ cài sẽ kiểm tra máy, cài những gì còn thiếu rồi cài [name/ver].%n%nMáy không cần có sẵn .NET hay SQL Server, và không cần Internet.
WinVersionTooLowError=Ordlist cần Windows 10 bản 1809 trở lên. Hãy cập nhật Windows rồi chạy lại bộ cài.
OnlyOnTheseArchitectures=Ordlist chỉ chạy trên Windows 64-bit. Máy này đang dùng Windows 32-bit.

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "cai-sql.ps1"; Flags: dontcopy
; Trình gỡ cũng cần file này.
Source: "cai-sql.ps1"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#ThuMucTaiVe}\{#TepSql}"; Flags: dontcopy nocompression
; "Go cai dat Ordlist.cmd" dành cho bản giải nén; bản cài thì gỡ trong Settings của Windows.
Source: "{#ThuMucApp}\*"; DestDir: "{app}"; Excludes: "*.pdb,Go cai dat Ordlist.cmd"; Flags: ignoreversion

[Icons]
Name: "{group}\{#Ten}"; Filename: "{app}\{#Exe}"
Name: "{group}\Gỡ cài đặt {#Ten}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#Ten}"; Filename: "{app}\{#Exe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#Exe}"; Description: "Mở {#Ten}"; Flags: postinstall nowait skipifsilent runasoriginaluser

[Code]
const
  LaBanDemo = {#Ban == "Demo" ? "True" : "False"};
  KhoaGo = 'SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{#KhoaGo}';
  KhoaGoBanKia = 'SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{#KhoaGoBanKia}';
  TenLuatTuongLua = 'Ordlist SQL Server 1433';
  SoDong = 5;
  GB = 1073741824;

type
  TMucDo = (Dat, LuuY, KhongDat);
  TBoNho = record
    DoDai, PhanTram: DWORD;
    Tong, Trong, TongTrang, TrongTrang, TongAo, TrongAo, TrongAoThem: Int64;
  end;

function GlobalMemoryStatusEx(var BoNho: TBoNho): BOOL; external 'GlobalMemoryStatusEx@kernel32.dll stdcall';

var
  TrangVaiTro, TrangKiemTra: TWizardPage;
  RadMayChu, RadMayPhu: TNewRadioButton;
  ChkMayKhac: TNewCheckBox;
  DongKetQua, DongTen: array[1..SoDong] of TNewStaticText;
  LblKetLuan: TNewStaticText;
  LoiChan: String;
  CanSuaDia, ThuMucMoi: Boolean;
  MaSql: Integer;
  GoSql, DonSach: Boolean;

{ ----- Hỏi máy ----- }

function CanSql: Boolean;
begin
  { Máy phụ dùng dữ liệu của máy khác nên không cần SQL Server. }
  Result := LaBanDemo or RadMayChu.Checked;
end;

function DaCoSql: Boolean;
var
  Ten: TArrayOfString;
begin
  if LaBanDemo then
    Result := RegGetSubkeyNames(HKLM64, 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions', Ten)
      and (GetArrayLength(Ten) > 0)
  else
    Result := RegValueExists(HKLM64, 'SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL', 'SQLEXPRESS');
end;

function ThuMucNhatKy: String;
begin
  Result := ExpandConstant('{commonappdata}\Ordlist\nhat-ky-cai-dat');
end;

function ChaySql(ThamSo: String): Integer;
begin
  ForceDirectories(ThuMucNhatKy);
  ExtractTemporaryFile('cai-sql.ps1');
  if not Exec(ExpandConstant('{sysnative}\WindowsPowerShell\v1.0\powershell.exe'),
    '-NoProfile -NonInteractive -ExecutionPolicy Bypass -File "' + ExpandConstant('{tmp}\cai-sql.ps1') + '" ' + ThamSo +
    ' -NhatKy "' + ThuMucNhatKy + '\cai-sql.log"', '', SW_HIDE, ewWaitUntilTerminated, Result) then
    Result := 198;
  Log(Format('cai-sql.ps1 %s: %d', [ThamSo, Result]));
end;

{ ----- Trang kiểm tra máy ----- }

procedure GhiDong(So: Integer; Ten, KetQua: String; MucDo: TMucDo);
var
  Dau: String;
begin
  case MucDo of
    Dat: begin Dau := 'Đạt'; DongTen[So].Font.Color := $3C7A1E; end;
    LuuY: begin Dau := 'Lưu ý'; DongTen[So].Font.Color := $0070C0; end;
    KhongDat: begin
      Dau := 'Chưa đạt';
      DongTen[So].Font.Color := $2020C0;
      if LoiChan <> '' then
        LoiChan := LoiChan + #13#10#13#10;
      LoiChan := LoiChan + Ten + ': ' + KetQua;
    end;
  end;
  DongTen[So].Caption := Ten + ': ' + Dau;
  DongKetQua[So].Caption := KetQua;
  Log(Format('Kiểm tra máy - %s: %s - %s', [Ten, Dau, KetQua]));
end;

procedure KiemTraMay;
var
  Win: TWindowsVersion;
  BoNho: TBoNho;
  Trong, Tong, Can: Int64;
  Ram: Integer;
begin
  LoiChan := '';
  CanSuaDia := False;

  GetWindowsVersionEx(Win);
  if IsArm64 and CanSql and not DaCoSql then
    GhiDong(1, 'Windows', 'Máy dùng chip ARM, SQL Server không cài được lên loại máy này. Hãy chọn một máy Intel hoặc AMD để giữ dữ liệu.', KhongDat)
  else
    GhiDong(1, 'Windows', Format('Windows 64-bit, bản dựng %d.', [Win.Build]), Dat);

  BoNho.DoDai := SizeOf(BoNho);
  if GlobalMemoryStatusEx(BoNho) then
  begin
    { Windows báo thiếu một ít so với dung lượng ghi trên máy, nên làm tròn lên. }
    Ram := (BoNho.Tong + GB - 1) div GB;
    if CanSql and (Ram < 2) then
      GhiDong(2, 'Bộ nhớ RAM', Format('Có %d GB, máy giữ dữ liệu cần ít nhất 2 GB.', [Ram]), KhongDat)
    else if Ram < 4 then
      GhiDong(2, 'Bộ nhớ RAM', Format('Có %d GB, vẫn cài được nhưng có thể chậm. Nên có từ 4 GB.', [Ram]), LuuY)
    else
      GhiDong(2, 'Bộ nhớ RAM', Format('Có %d GB.', [Ram]), Dat);
  end
  else
    GhiDong(2, 'Bộ nhớ RAM', 'Không đọc được dung lượng.', LuuY);

  { Bộ cài SQL Server Express cần 6 GB trống trên ổ Windows, kể cả khi cài sang ổ khác. }
  if not CanSql or DaCoSql then Can := 1 else if LaBanDemo then Can := 2 else Can := 6;
  if not GetSpaceOnDisk64(ExpandConstant('{sd}\'), Trong, Tong) then
    GhiDong(3, 'Ổ đĩa Windows', 'Không đọc được chỗ trống.', LuuY)
  else if Trong < Can * GB then
    GhiDong(3, 'Ổ đĩa Windows', Format('Còn trống %d GB, cần ít nhất %d GB. Hãy dọn bớt rồi bấm Kiểm tra lại.', [Trong div GB, Can]), KhongDat)
  else
    GhiDong(3, 'Ổ đĩa Windows', Format('Còn trống %d GB, cần %d GB.', [Trong div GB, Can]), Dat);

  if not CanSql then
    GhiDong(4, 'Loại ổ đĩa', 'Không cần kiểm tra, dữ liệu nằm ở máy khác.', Dat)
  else if not LaBanDemo and DaCoSql then
    GhiDong(4, 'Loại ổ đĩa', 'SQL Server đã cài được trên máy này.', Dat)
  else if ChaySql('-Viec KiemTraDia') = 106 then
  begin
    CanSuaDia := True;
    GhiDong(4, 'Loại ổ đĩa', 'Ổ này cần một thiết lập của Windows thì SQL Server mới chạy được. Bộ cài sẽ hỏi trước khi đổi, sau đó phải khởi động lại máy.', LuuY);
  end
  else
    GhiDong(4, 'Loại ổ đĩa', 'Dùng được với SQL Server.', Dat);

  if not CanSql then
    GhiDong(5, 'SQL Server', 'Không cần cài.', Dat)
  else if DaCoSql then
    GhiDong(5, 'SQL Server', 'Máy đã có, bộ cài sẽ dùng lại và giữ nguyên dữ liệu.', Dat)
  else
    GhiDong(5, 'SQL Server', 'Chưa có. Bộ cài sẽ cài {#TenSql} (miễn phí, của Microsoft).', Dat);

  if LoiChan = '' then
    LblKetLuan.Caption := 'Máy này cài được Ordlist.'
  else
    LblKetLuan.Caption := 'Chưa cài được. Hãy xử lý dòng "Chưa đạt" rồi bấm Kiểm tra lại.';
  WizardForm.NextButton.Enabled := LoiChan = '';
end;

procedure KiemTraLai(Sender: TObject);
begin
  KiemTraMay;
end;

function DatChu(Trang: TWizardPage; Chu: String; X, Y, Cao: Integer): TNewStaticText;
begin
  Result := TNewStaticText.Create(Trang);
  Result.Parent := Trang.Surface;
  Result.AutoSize := False;
  Result.WordWrap := True;
  Result.SetBounds(ScaleX(X), ScaleY(Y), Trang.SurfaceWidth - ScaleX(X), ScaleY(Cao));
  Result.Anchors := [akLeft, akTop, akRight];
  Result.Caption := Chu;
end;

procedure TaoTrangKiemTra(Sau: Integer);
var
  I: Integer;
  Nut: TNewButton;
begin
  TrangKiemTra := CreateCustomPage(Sau, 'Kiểm tra máy', 'Bộ cài xem máy này có đủ điều kiện chạy {#Ten} không.');
  for I := 1 to SoDong do
  begin
    DongTen[I] := DatChu(TrangKiemTra, '', 0, (I - 1) * 44, 16);
    DongTen[I].Font.Style := [fsBold];
    DongKetQua[I] := DatChu(TrangKiemTra, '', 0, (I - 1) * 44 + 15, 28);
  end;
  LblKetLuan := DatChu(TrangKiemTra, '', 0, SoDong * 44 + 6, 28);
  LblKetLuan.Width := TrangKiemTra.SurfaceWidth - ScaleX(110);
  Nut := TNewButton.Create(TrangKiemTra);
  Nut.Parent := TrangKiemTra.Surface;
  Nut.SetBounds(TrangKiemTra.SurfaceWidth - ScaleX(100), ScaleY(SoDong * 44 + 2), ScaleX(100), WizardForm.NextButton.Height);
  Nut.Anchors := [akTop, akRight];
  Nut.Caption := 'Kiểm tra lại';
  Nut.OnClick := @KiemTraLai;
end;

{ ----- Trang chọn vai trò của máy, chỉ có ở bản nhà hàng ----- }

procedure DoiVaiTro(Sender: TObject);
begin
  ChkMayKhac.Enabled := RadMayChu.Checked;
end;

function DaLaMayPhu: Boolean;
var
  Chu: AnsiString;
begin
  { Cập nhật máy đang dùng thì chọn sẵn đúng vai trò cũ. }
  Result := LoadStringFromFile(ExpandConstant('{commonappdata}\Ordlist\ketnoi.json'), Chu)
    and (Pos('"GiuDuLieu":false', String(Chu)) > 0);
end;

procedure TaoTrangVaiTro;
var
  VaiTro: String;
begin
  TrangVaiTro := CreateCustomPage(wpWelcome, 'Máy này dùng để làm gì?', 'Cả quán chỉ có một máy giữ dữ liệu, các máy còn lại nối tới máy đó.');

  RadMayChu := TNewRadioButton.Create(TrangVaiTro);
  RadMayChu.Parent := TrangVaiTro.Surface;
  RadMayChu.SetBounds(0, 0, TrangVaiTro.SurfaceWidth, ScaleY(20));
  RadMayChu.Font.Style := [fsBold];
  RadMayChu.Caption := 'Máy giữ dữ liệu';
  DatChu(TrangVaiTro, 'Chọn cho máy đầu tiên của quán, hoặc quán chỉ có một máy. Máy này phải mở suốt giờ bán. Bộ cài sẽ cài SQL Server nếu máy chưa có.', 18, 22, 44);

  ChkMayKhac := TNewCheckBox.Create(TrangVaiTro);
  ChkMayKhac.Parent := TrangVaiTro.Surface;
  ChkMayKhac.SetBounds(ScaleX(18), ScaleY(70), TrangVaiTro.SurfaceWidth - ScaleX(18), ScaleY(20));
  ChkMayKhac.Caption := 'Cho các máy khác trong quán nối vào máy này';
  DatChu(TrangVaiTro, 'Bật kết nối mạng của SQL Server và mở cổng 1433, chỉ cho mạng riêng (Private). Quán có một máy thì bỏ trống.', 36, 92, 32);

  RadMayPhu := TNewRadioButton.Create(TrangVaiTro);
  RadMayPhu.Parent := TrangVaiTro.Surface;
  RadMayPhu.SetBounds(0, ScaleY(140), TrangVaiTro.SurfaceWidth, ScaleY(20));
  RadMayPhu.Font.Style := [fsBold];
  RadMayPhu.Caption := 'Máy phụ, nối tới máy giữ dữ liệu';
  DatChu(TrangVaiTro, 'Chọn cho máy của Phục vụ, Thu ngân hoặc Chủ quán khi máy giữ dữ liệu đã cài xong. Không cần SQL Server.', 18, 162, 32);

  RadMayChu.OnClick := @DoiVaiTro;
  RadMayPhu.OnClick := @DoiVaiTro;

  { Cài hàng loạt không cần bấm: /VERYSILENT /VAITRO=mayphu, hoặc /VAITRO=maychu /CHOMAYKHAC=1. }
  VaiTro := Lowercase(ExpandConstant('{param:VAITRO|}'));
  RadMayPhu.Checked := (VaiTro = 'mayphu') or ((VaiTro = '') and DaLaMayPhu);
  RadMayChu.Checked := not RadMayPhu.Checked;
  ChkMayKhac.Checked := ExpandConstant('{param:CHOMAYKHAC|0}') = '1';
  DoiVaiTro(nil);
end;

{ ----- Luồng cài ----- }

function InitializeSetup: Boolean;
var
  Cu: String;
  SoCu, SoMoi: Int64;
begin
  Result := True;
  { Bản mới đã nâng cấp CSDL thì bản cũ không hiểu được nữa. }
  if RegQueryStringValue(HKLM64, KhoaGo, 'DisplayVersion', Cu) and StrToVersion(Cu, SoCu)
    and StrToVersion('{#PhienBan}', SoMoi) and (ComparePackedVersion(SoCu, SoMoi) > 0) then
  begin
    SuppressibleMsgBox('Máy đang có {#Ten} ' + Cu + ', mới hơn bộ cài này ({#PhienBan}).' + #13#10#13#10 +
      'Cài đè bản cũ có thể làm app không đọc được dữ liệu. Hãy dùng bộ cài mới nhất.', mbError, MB_OK, IDOK);
    Result := False;
  end;
end;

procedure InitializeWizard;
begin
  if LaBanDemo then
    TaoTrangKiemTra(wpWelcome)
  else
  begin
    TaoTrangVaiTro;
    TaoTrangKiemTra(TrangVaiTro.ID);
  end;
end;

procedure CurPageChanged(CurPageID: Integer);
begin
  if CurPageID = TrangKiemTra.ID then
  begin
    KiemTraMay;
    if WizardForm.NextButton.Enabled then
      WizardForm.ActiveControl := WizardForm.NextButton;
  end
  else if (CurPageID = wpFinished) and (MaSql and 3 <> 0) then
  begin
    if MaSql and 1 <> 0 then
      WizardForm.FinishedLabel.Caption := WizardForm.FinishedLabel.Caption + #13#10#13#10 +
        'Việc còn lại: mạng của máy này đang để Public nên máy khác chưa nối vào được. Mở Settings, Network & internet, chọn mạng đang dùng, đổi thành Private network.';
    if MaSql and 2 <> 0 then
      WizardForm.FinishedLabel.Caption := WizardForm.FinishedLabel.Caption + #13#10#13#10 +
        'Lưu ý: SQL Server có sẵn không cho bộ cài thêm người dùng. Nếu Ordlist báo không mở được dữ liệu, hãy mở bằng tài khoản Windows đã cài SQL Server.';
    WizardForm.FinishedLabel.Height := WizardForm.FinishedPage.Height - WizardForm.FinishedLabel.Top - WizardForm.RunList.Height;
    WizardForm.RunList.Top := WizardForm.FinishedLabel.Top + WizardForm.FinishedLabel.Height;
  end;
end;

function UpdateReadyMemo(Space, NewLine, MemoUserInfoInfo, MemoDirInfo, MemoTypeInfo, MemoComponentsInfo, MemoGroupInfo, MemoTasksInfo: String): String;
begin
  Result := MemoDirInfo + NewLine + NewLine;
  if CanSql and not DaCoSql then
    Result := Result + 'Cài thêm:' + NewLine + Space + '{#TenSql}' + NewLine +
      Space + 'Bấm Cài đặt là bạn đồng ý với điều khoản sử dụng SQL Server của Microsoft:' + NewLine +
      Space + 'https://aka.ms/useterms' + NewLine + NewLine;
  if CanSql and not LaBanDemo and ChkMayKhac.Checked then
    Result := Result + 'Mạng trong quán:' + NewLine + Space + 'Mở cổng 1433 cho mạng riêng' + NewLine + NewLine;
  Result := Result + MemoTasksInfo;
end;

function MoTaLoi(Ma: Integer): String;
begin
  case Ma of
    101, 102: Result := 'SQL Server chưa cài được. Hãy khởi động lại máy rồi chạy lại bộ cài.';
    103: Result := 'Windows đang cài một chương trình khác. Hãy chờ cài xong rồi bấm cài lại.';
    104: Result := 'Máy có SQL Server tên SQLEXPRESS nhưng quá cũ. Ordlist cần SQL Server 2016 trở lên. Hãy nâng cấp SQL Server đó, hoặc chọn máy khác giữ dữ liệu.';
    105: Result := 'Cổng 1433 đang bị một chương trình khác dùng, thường là một SQL Server khác trên máy này. Hãy bỏ chọn "Cho các máy khác nối vào", hoặc tắt chương trình đó rồi thử lại.';
    198: Result := 'Không chạy được Windows PowerShell. Máy có thể đang bị chính sách của công ty chặn.';
  else
    Result := 'Có lỗi khi chuẩn bị SQL Server.';
  end;
  Result := Result + #13#10#13#10 + 'Ordlist chưa được cài. Dữ liệu có sẵn trên máy không bị thay đổi.' + #13#10 +
    'Chi tiết nằm trong thư mục ' + ThuMucNhatKy + ' (mã ' + IntToStr(Ma) + ').';
end;

function SuaDia(var NeedsRestart: Boolean): String;
begin
  if RegValueExists(HKLM64, 'SYSTEM\CurrentControlSet\Services\stornvme\Parameters\Device', 'ForcedPhysicalSectorSizeInBytes') then
  begin
    Result := 'Windows đã có thiết lập cho ổ đĩa nhưng SQL Server vẫn chưa dùng được ổ này.' + #13#10#13#10 +
      'Nếu máy chưa khởi động lại sau lần đổi trước, hãy khởi động lại rồi chạy lại bộ cài. Nếu đã khởi động lại rồi, hãy chọn máy khác để giữ dữ liệu.';
    exit;
  end;
  if SuppressibleMsgBox('Ổ đĩa của máy này dùng sector lớn hơn 4 KB nên SQL Server không chạy được. ' +
    'Microsoft hướng dẫn sửa bằng một thiết lập trong Windows (ForcedPhysicalSectorSizeInBytes). Dữ liệu trên ổ không bị ảnh hưởng.' + #13#10#13#10 +
    'Đổi thiết lập này bây giờ? Sau đó máy cần khởi động lại, rồi bạn chạy lại bộ cài.', mbConfirmation, MB_YESNO, IDNO) <> IDYES then
  begin
    Result := 'Chưa cài. Máy này cần đổi thiết lập ổ đĩa trước khi cài được SQL Server.';
    exit;
  end;
  if ChaySql('-Viec SuaDia') <> 4 then
  begin
    Result := MoTaLoi(199);
    exit;
  end;
  NeedsRestart := True;
  Result := 'Đã đổi thiết lập ổ đĩa. Hãy khởi động lại máy, rồi chạy lại bộ cài này.';
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  Cho: TOutputMarqueeProgressWizardPage;
  ThamSo: String;
begin
  Result := '';
  { Cài im lặng thì không đi qua trang kiểm tra. }
  if WizardSilent then
    KiemTraMay;
  if LoiChan <> '' then
  begin
    Result := LoiChan;
    exit;
  end;
  ThuMucMoi := not DirExists(ExpandConstant('{app}'));
  if CanSuaDia then
  begin
    Result := SuaDia(NeedsRestart);
    exit;
  end;
  if not CanSql or (LaBanDemo and DaCoSql) then
    exit;

  Cho := CreateOutputMarqueeProgressPage('Đang chuẩn bị SQL Server', 'Bước này có thể mất vài phút. Đừng tắt máy.');
  Cho.Show;
  try
    Cho.SetText('Đang lấy bộ cài {#TenSql}...', '');
    if LaBanDemo then ThamSo := '-Viec LocalDb' else ThamSo := '-Viec Express';
    if not DaCoSql then
    begin
      ExtractTemporaryFile('{#TepSql}');
      ThamSo := ThamSo + ' -BoCai "' + ExpandConstant('{tmp}\{#TepSql}') + '"';
      Cho.SetText('Đang cài {#TenSql}...', '');
    end
    else
      Cho.SetText('Đang kiểm tra SQL Server có sẵn...', '');
    if not LaBanDemo and ChkMayKhac.Checked then
      ThamSo := ThamSo + ' -ChoMayKhac';
    MaSql := ChaySql(ThamSo);
  finally
    Cho.Hide;
  end;
  if (MaSql < 0) or (MaSql >= 100) then
    Result := MoTaLoi(MaSql);
end;

function NeedRestart: Boolean;
begin
  Result := (MaSql > 0) and (MaSql < 100) and (MaSql and 4 <> 0);
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  Ma: Integer;
begin
  { Thư mục ở gốc ổ C: mặc định cho mọi người dùng sửa file. App có lúc chạy với quyền quản trị nên phải khóa lại:
    người thường chỉ đọc và chạy. Thư mục đã có từ trước thì không đụng vào quyền. }
  if (CurStep = ssPostInstall) and ThuMucMoi then
    if not Exec(ExpandConstant('{sys}\icacls.exe'), '"' + ExpandConstant('{app}') +
      '" /inheritance:r /grant:r *S-1-5-18:(OI)(CI)F *S-1-5-32-544:(OI)(CI)F *S-1-5-32-545:(OI)(CI)RX', '', SW_HIDE, ewWaitUntilTerminated, Ma)
      or (Ma <> 0) then
      Log(Format('Chưa khóa được quyền thư mục cài: %d', [Ma]));
end;

{ ----- Gỡ cài đặt ----- }

function ChayGoSql(Viec: String): Integer;
begin
  if not Exec(ExpandConstant('{sysnative}\WindowsPowerShell\v1.0\powershell.exe'),
    '-NoProfile -NonInteractive -ExecutionPolicy Bypass -File "' + ExpandConstant('{app}\cai-sql.ps1') + '" -Viec ' + Viec +
    '{#LoaiSql} -NhatKy "' + ExpandConstant('{%TEMP}\ordlist-go-cai-dat.log') + '"', '', SW_HIDE, ewWaitUntilTerminated, Result) then
    Result := 198;
end;

procedure HoiGoSql;
begin
  { Chỉ hỏi khi SQL Server do bộ cài này cài và không còn dữ liệu nào trong đó. }
  if ChayGoSql('XemGo') = 0 then
    GoSql := MsgBox('Gỡ luôn {#TenSql}?' + #13#10#13#10 +
      'Phần này do bộ cài Ordlist thêm vào máy và hiện không còn dữ liệu nào. Chọn Có để máy trở lại như trước khi cài. ' +
      'Chọn Không nếu máy có chương trình khác đang dùng SQL Server.', mbConfirmation, MB_YESNO) = IDYES;
end;

function InitializeUninstall: Boolean;
var
  Ma: Integer;
begin
  Result := True;
  { Dùng khi thử tự động: /VERYSILENT /GOSQL=1. Vẫn không gỡ nếu còn dữ liệu. }
  if UninstallSilent and (ExpandConstant('{param:GOSQL|0}') = '1') then
  begin
    GoSql := True;
    DonSach := True;
  end;
  { Gỡ im lặng thì luôn giữ dữ liệu và cài đặt. }
  if UninstallSilent then
    exit;
  { Cửa sổ của app hỏi giữ hay xóa dữ liệu. Mã 0 là đã làm xong. }
  if Exec(ExpandConstant('{app}\{#Exe}'), '--go-cai-dat --tu-bo-cai', '', SW_SHOWNORMAL, ewWaitUntilTerminated, Ma) and (Ma = 0) then
  begin
    DonSach := True;
    HoiGoSql;
    exit;
  end;
  Result := MsgBox('Bạn đã đóng cửa sổ gỡ cài đặt, hoặc Ordlist không mở được dữ liệu.' + #13#10#13#10 +
    'Vẫn gỡ chương trình? Dữ liệu và cài đặt trên máy được giữ nguyên.', mbConfirmation, MB_YESNO or MB_DEFBUTTON2) = IDYES;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  Ma: Integer;
begin
  if (CurUninstallStep = usUninstall) and not LaBanDemo then
    Exec(ExpandConstant('{sys}\netsh.exe'), 'advfirewall firewall delete rule name="' + TenLuatTuongLua + '"', '', SW_HIDE, ewWaitUntilTerminated, Ma);
  if (CurUninstallStep = usUninstall) and GoSql then
  begin
    if not UninstallSilent then
      UninstallProgressForm.StatusLabel.Caption := 'Đang gỡ {#TenSql}. Có thể mất vài phút, đừng tắt máy.';
    Ma := ChayGoSql('Go');
    if (Ma <> 0) and (Ma <> 4) and not UninstallSilent then
      MsgBox('Chưa gỡ hết SQL Server (mã ' + IntToStr(Ma) + '). Hãy khởi động lại máy, mở Settings, Apps, rồi gỡ các mục có chữ "SQL Server 2022".' + #13#10#13#10 +
        'Ordlist vẫn được gỡ bình thường.', mbInformation, MB_OK);
  end;
  if (CurUninstallStep = usPostUninstall) and DonSach then
  begin
    { File .NET tự bung ra khi chạy, và nhật ký cài đặt. Hai bản dùng chung thư mục này nên bản kia còn thì giữ. }
    DelTree(ExpandConstant('{%TEMP}\.net\Ordlist.UI'), True, True, True);
    if not RegKeyExists(HKLM64, KhoaGoBanKia) then
      DelTree(ExpandConstant('{commonappdata}\Ordlist'), True, True, True);
    RemoveDir(ExpandConstant('{userappdata}\Ordlist'));
    RegDeleteKeyIfEmpty(HKLM64, 'SOFTWARE\Ordlist');
  end;
end;
