# Kiến trúc Ordlist

- **Ordlist.Core**: kiểu dữ liệu, interface và lỗi dùng chung, không phụ thuộc tầng khác.
- **Ordlist.Data**: `DbHelper`, việc tạo và nâng cấp CSDL, `Repositories/` triển khai interface của `Core`.
- **Ordlist.Business**: nghiệp vụ, tính tiền, kiểm tra quyền, nội dung hóa đơn và báo cáo.
- **Ordlist.UI**: cửa sổ, trang, in ấn. `DichVu.cs` ghép các tầng lại.
- **Ordlist.Tests**: test cho `Business`, và cho `Data` khi có SQL Server.

## Đăng nhập

- `AuthService` (Business) lo đăng nhập, đổi mật khẩu và chủ quán đặt lại mật khẩu. Màn hình Nhân viên gọi lại các hàm này.
- Mật khẩu chỉ lưu ở bảng `NguoiDung` dưới dạng hash PBKDF2-SHA256 (100.000 vòng) với salt riêng, không đọc ngược lại được.
- `frmLogin` là form chính của ứng dụng: đăng nhập xong thì ẩn, đăng xuất thì hiện lại.
- Ô mật khẩu dùng `NutHienMatKhau.Gan(textBox)` để có nút con mắt hiện/ẩn. Đừng đổi `UseSystemPasswordChar` lúc đang chạy: việc đó tạo lại ô chữ và con mắt bên trong.

### Mã khôi phục của Chủ quán

- `MaKhoiPhucService` (Business) tạo mã 16 ký tự ngẫu nhiên và dùng mã để đặt mật khẩu mới. CSDL chỉ giữ hash và salt trong bảng `NguoiDung`, nên mã chỉ hiện một lần ở `frmMaKhoiPhuc`.
- Mã được phát ở lần thiết lập đầu (`frmKhoiDong.PhatMaKhoiPhuc`), sau mỗi lần dùng, và khi Chủ quán bấm Tạo mã khôi phục trong Cài đặt. Mã mới làm mã cũ hết tác dụng.
- Sai 5 lần thì phải chờ 15 phút mới nhập mã tiếp; đăng nhập bằng mật khẩu không bị ảnh hưởng. Số lần đếm trong CSDL, chung cho mọi máy.
- Nhật ký ghi lúc tạo mã và lúc dùng mã, không ghi mã.

### Tự khóa sau 15 phút

- `TuDongKhoa` (UI) đếm thời gian không có thao tác chuột, phím hay chạm trong Ordlist, rồi mở `frmKhoaManHinh`. Đổi thời gian ở `TuDongKhoa.ThoiGianCho`. Nút Khóa và Ctrl+L ở frmMain khóa ngay.
- Khi khóa, các cửa sổ chỉ trong suốt chứ không đóng hay ẩn, nên trang và hộp thoại đang nhập còn nguyên. Mở khóa bằng `AuthService.MoKhoa`.
- Timer và việc chạy nền vẫn tiếp tục khi khóa. Vòng in phiếu bếp phải chạy bằng Timer hoặc chạy nền, không phụ thuộc cửa sổ đang hiện hay được chọn, và báo lỗi máy in trên trang chứ không bật hộp thoại, vì hộp thoại sẽ hiện đè lên màn hình khóa.

## Giao diện sáng/tối

Form mới kế thừa `FormCoSo` và ghi đè `ApDungMau(BangMau mau)`, lấy màu từ `mau` thay vì ghi màu cứng.

Trang nằm trong cửa sổ chính thì kế thừa `TrangCoSo`, cách dùng giống hệt. Cách thêm mục vào menu: xem `README.md`.

## Nhân viên

- `NhanVienService` (Business) kiểm tra dữ liệu và quyền. Mỗi thao tác đều đọc lại người thực hiện từ CSDL, chỉ Chủ quán đang hoạt động mới làm được.
- Tài khoản chỉ khóa, không xóa. Câu SQL trong `NguoiDungRepository` không cho khóa hoặc hạ vai trò Chủ quán cuối cùng.

## Khởi động và cơ sở dữ liệu

- `frmKhoiDong` chạy trước đăng nhập: `KhoiTaoCsdl.ChuanBi` ở máy giữ dữ liệu, `KhoiTaoCsdl.KiemTra` ở máy nối qua mạng.
- `csdl_sql_server_ordlist.sql` được nhúng vào ứng dụng, nhưng chỉ phần nằm giữa các dấu `[ORDLIST:...]` được chạy. Thêm bảng hoặc cột thì viết trong phần `CAU_TRUC`, dữ liệu mẫu viết trong phần `DU_LIEU_MAU`, và thêm một file `database/cap_nhat` cho CSDL đã có (xem README trong đó).
- `QuanLyCsdl.XoaCsdl` là chỗ duy nhất xóa CSDL, chỉ được gọi từ `GoCaiDatService`.

## Mã kích hoạt (bản nhà hàng)

- Mã kích hoạt là chữ ký ECDSA P-256 trên mã máy của máy giữ dữ liệu. App chỉ có khóa công khai (`KichHoat/KhoaCongKhai.cs`), nên kiểm tra được mà không cần Internet và không tự tạo mã được. Công cụ tạo mã và khóa bí mật để ngoài kho này.
- Mã máy lấy từ `MachineGuid` của Windows (`Settings/MaMay.cs`), đã băm. Cài lại Windows hoặc chuyển máy giữ dữ liệu thì cần mã mới; dữ liệu của quán không đổi.
- `frmKhoiDong` hỏi mã sau khi chuẩn bị CSDL và trước khi thiết lập quán. Mã lưu trong bảng `KichHoat`. Máy nối qua mạng không phải nhập, chỉ kiểm tra quán đã có mã đúng.
- File .exe của bản nhà hàng luôn hỏi mã, kể cả khi `appsettings.json` bị sửa thành `Demo`. File .exe của bản demo không hỏi khi chạy dữ liệu demo.
- Khóa công khai còn trống thì build và test vẫn chạy, nhưng `dotnet publish` bản nhà hàng dừng lại và báo lỗi.
- Giới hạn: ai có mã nguồn thì bỏ được bước kiểm tra rồi tự build. Mã ngăn việc chép bản đã đóng gói sang quán khác, không ngăn người biết lập trình.

## Thực đơn và combo

- `ThucDonService` (Business): Chủ quán làm được mọi việc, Thu ngân chỉ đổi Còn/Hết, Phục vụ không sửa được gì. Màn hình lên đơn gọi `LayThucDonBan()` và `LayAnh()`.
- Đổi Còn/Hết ở trang Thực đơn hoặc nút "Còn/Hết món" trên màn hình lên đơn (`ucBanHang.DoiConHetAsync`). Cả hai gọi `ThucDonService.DoiConHang`, nơi kiểm tra quyền.
- Món và combo chỉ "Ngừng bán", danh mục chỉ ẩn, không xóa hẳn, để hóa đơn và báo cáo cũ vẫn đúng. Khóa ngoại từ đơn hàng cũng chặn xóa. Combo không có cờ Còn/Hết riêng: hết khi một món bên trong hết hoặc ngừng bán.
- Trạng thái món bấm nhanh: `DanhMuc.TrangThaiGoiY`, các ý cách nhau bằng dấu phẩy, Chủ quán sửa trong hộp Danh mục. Tách, ghép, bật tắt bằng `TrangThaiMon`; màn hình lên đơn lấy qua `ThucDonBanHang.TrangThaiGoiY(maMonAn)`.
- `Combo.GiaCombo` là giá riêng. Để NULL thì bán theo tổng giá lẻ.
- Ảnh món nằm trong `MonAn.AnhMon` (JPEG, cạnh dài tối đa 480), không kèm trong `LayMon()`. `ThucDonService` nhớ ảnh theo `PhienBan` nên chỉ tải ảnh vừa đổi. Cột `HinhAnh` cũ không dùng nữa.
- `PhienBan` của `MonAn`, `Combo`, `DanhMuc` tăng khi sửa nội dung. Lưu bằng phiên bản cũ thì bị từ chối và báo máy khác vừa sửa. Đổi Còn/Hết không tăng số này.
- Trang danh sách kế thừa `TrangDanhSach`, tự đọc lại khi số phiên bản đổi và chỉ vẽ lại khi dữ liệu khác.

## Cài đặt, khuyến mãi, khách hàng

- `CauHinhService`: ai cũng gọi được `Lay()`, chỉ Chủ quán `Luu()`. Logo, ảnh QR và mẫu hóa đơn nằm trong bảng `CauHinh` nên mọi máy dùng chung.
- `KhuyenMaiService`: màn hình lên đơn dùng `LayMaDangDung()` và `LayPhuPhiDangDung()`. Mã và phụ phí không xóa, chỉ tắt. Mỗi phụ phí có `ApDung` (`LoaiDonApDung`, ba cột `ApDung...` của bảng `PhuPhi`); `DonHang.PhuPhiApDung` lọc theo loại đơn.
- `KhachHangService.TimTheoDienThoai()`: tra khách khi lên đơn, không trả về khách đã ẩn.
- Cột `PhienBan` (ROWVERSION) cho biết máy khác đã sửa dòng đó chưa. Khác phiên bản thì không lưu và báo `LoiNhapLieu.NguoiKhacDaSua`.
- `SaoLuuRepository` ghi vào thư mục sao lưu mặc định trên máy chạy SQL Server. Phục hồi cần quyền sysadmin, ngắt mọi máy đang nối, tự sao lưu trước, rồi gọi `KhoiTaoCsdl` để chạy các cập nhật mà bản cũ còn thiếu.
- Tự sao lưu: sau khi chốt ca xong, gọi `DichVu.CauHinh.SaoLuuKhiChotCa(maNguoiDung)` trên luồng nền rồi hiện `ThongBao`; hàm không ném lỗi khi sao lưu hỏng. Mỗi ngày một tệp, 30 tệp `ORDLIST_tu-dong_01..30.bak`, ghi đè tệp cũ nhất vì máy Thu ngân không có quyền xóa tệp trên máy chủ. Thứ tự lấy từ nhật ký của SQL Server (`msdb`), không lấy từ CSDL của quán.
- Mã giảm giá: màn hình lên đơn lấy danh sách bằng `KhuyenMai.LayMaDangDung()` và gọi `KhuyenMai.KiemTraMa(ma, tamTinh)` lúc lưu và thanh toán (null là dùng được, nếu không là lý do). Hạn tính hết ngày theo đồng hồ máy chủ, mức tối thiểu so với `TamTinh`.
- `KhachHang.LayLichSuMua(maNguoiDung, khach)` chỉ tính đơn đã thanh toán, không tính đơn hủy và đơn nháp.
- Trang danh sách mới dùng `Controls/KhungDanhSach`, hộp thoại thêm/sửa kế thừa `Theme/FormNhapLieu`.

## Đồng bộ giữa các máy

- Bảng `ThayDoi` (`18_thay_doi.sql`): mỗi lần đổi thực đơn, khuyến mãi hay cài đặt thì thêm một dòng, `So` là số phiên bản. Repository gọi `ThayDoiRepository.Ghi` ở bước cuối của giao dịch. `NoiDung` NULL thì các máy tải lại mà không hiện popup.
- `TheoDoiThayDoi` (UI) chạy trong `frmMain`, 5 giây hỏi một lần: số lớn nhất và tài khoản này còn hoạt động không. Số không đổi thì không tải, không vẽ gì. Số đổi, vừa có mạng lại, hoặc sang ngày mới (mã giảm có thể hết hạn) thì trang đang mở tải lại qua `INhanThayDoi`.
- Số có thể nhỏ đi sau khi phục hồi bản sao lưu, nên so bằng "khác", không phải "lớn hơn".
- Popup là `Controls/ThongBaoGoc`. Người vừa đổi không thấy popup của chính mình, trừ Chủ quán.
- Tài khoản bị khóa: `frmMain.RaVaLuuNhapAsync` đóng hộp thoại đang mở, gọi `DonHangService.LuuNhapTruocKhiRoi` rồi về `frmLogin` kèm lý do. Đó là hàm ghi duy nhất nhận tài khoản đã khóa, và chỉ lưu nháp.
- Danh sách đơn và phiếu bếp vẫn có nhịp hỏi riêng, vì đơn đổi liên tục và không tính vào số phiên bản này.

## Lên đơn, thanh toán, lịch sử đơn

- `TinhTienService` (Business) là nơi duy nhất tính tiền: tạm tính, giảm giá, phụ phí, VAT, làm tròn tiền mặt. Giao diện chỉ hiển thị.
- `DonHangService`: soạn đơn, lưu nháp, thanh toán, hủy, nhân bản. Mọi hàm ghi đọc lại vai trò, Còn/Hết, VAT và mã giảm từ CSDL. Có gì đổi thì báo để thu ngân xem lại, không tự lưu với số tiền khác số đang hiện. Món đã vào đơn giữ giá lúc thêm.
- Món vừa hết mà bếp chưa nhận: gửi bếp và thanh toán ném `MonHetException`. Nhân viên đồng ý thì màn hình thêm tên món vào `DonHang.VanBanDuHet` rồi gọi lại. Lưu nháp thì không hỏi. Món đã ẩn khỏi thực đơn thì không thêm mới được.
- Đơn nháp đã đổi ở máy khác: ném `DonDaDoiException`, màn hình lên đơn tải lại bản mới nhất (`ucBanHang.TaiLaiDonAsync`), không ghi đè. Mất kết nối lúc lưu thì `frmThuLai` cho bấm "Thử lại", đơn còn nguyên trên màn hình.
- Đơn nháp qua ngày không tự hủy. Danh sách đơn đưa lên đầu và ghi "Đơn cũ" (`DonTomTat.LaDonCu`), kể cả khi cũ hơn khoảng ngày đang lọc.
- Hủy đơn đã thanh toán phải chọn trả lại bằng tiền mặt hay chuyển khoản (`DonHang.HinhThucHoan`, `TienHoan`, `MaCaHoan`, `12_hoan_tien.sql`). Trả tiền mặt thì làm tròn 1.000 đ.
- Sửa nhân viên so lại thông tin lúc mở form với CSDL ngay trong câu `UPDATE`; máy khác vừa sửa thì báo `KetQuaLuu.NguoiKhacDaSua`, không ghi đè. Thêm tài khoản, đổi tên đăng nhập hoặc vai trò được ghi nhật ký.
- Chỉ mục cho đơn hàng và phiếu bếp nằm ở `13_chi_muc.sql`. Câu lệnh mới lọc theo cột khác trên `DonHang` thì xem có cần thêm chỉ mục không, vì quét cả bảng làm các máy lưu đơn chặn nhau.
- Bảng có thể dài (đơn hàng, khách hàng, báo cáo) thì đưa dữ liệu vào bằng `BangNhieuDong.ThayCacDong`, không thêm từng dòng.
- `DonHangRepository.Luu` ghi cả đơn trong một transaction. `PhienBan` (ROWVERSION) chặn hai máy sửa hoặc thu tiền cùng một đơn nháp. `KhoaLuu` chặn đơn trùng khi mất mạng lúc đang lưu rồi bấm lại. Số đơn `yyyyMMdd-NNN` sinh trong CSDL; `DonHang.SoThuTu` là phần NNN.
- Combo trong đơn nằm ở `DonHangCombo`; món bên trong nằm ở `ChiTietDonHang` với `ThanhTien` là phần tiền combo đã chia, nên cộng `ThanhTien` luôn đúng tạm tính.
- `PhienBanHang` giữ đơn đang lập khi chuyển mục hoặc mất kết nối.
- `NoiDungPhieu` tạo chữ trên hóa đơn cho cả file Word (`PhieuDatMonExporter`) và in nhiệt (`HoaDonNhiet`). Phiếu nhiệt mới thì kế thừa `PhieuNhiet`.

## Giao hàng

- `DonHang.TrangThaiGiao` (`16_giao_hang.sql`): 0 chờ giao, 1 đang giao, 2 đã giao; chỉ có nghĩa với đơn giao hàng. `TrangThai` vẫn chỉ nói về tiền. Chữ hiện ra lấy từ `DonHang.TenTinhTrang`, ví dụ "Đang giao, chưa thu".
- `DonHangService`: `GiaoDi`, `DaGiao`, `GiaoKhongDuoc`. Câu `UPDATE` trong `DonHangRepository` kiểm tra bước hiện tại, nên hai máy bấm cùng lúc thì chỉ một máy được.
- Đơn đang giao bị khóa nội dung: `CapNhatDon` chỉ sửa khi `TrangThaiGiao = 0`. Thu tiền lúc giao xong đi qua `ThuTienGiao`, thu đúng tổng đã lưu, không tính lại giá, VAT hay mã giảm. Hàm này khóa dòng ca trước dòng đơn như khi thanh toán.
- Giao không được ghi `LoaiNhatKy.GiaoKhongDuoc` kèm lý do trong cùng giao dịch.
- `ThaoTacGiaoHang` (UI) giữ các bước bấm, dùng chung cho `ucLichSuDon` và `Demo/frmMoPhongGiaoHang`. Form mô phỏng chỉ giả quãng đường; trạng thái và tiền vẫn đi qua `DonHangService`.

## Phiếu bếp

- `DonHangRepository.Luu` và `Huy` xếp phiếu vào `PhieuBep`, `ChiTietPhieuBep` trong cùng giao dịch với đơn. `SoSanhBep` so đơn hiện tại với tổng các lần đã gửi nên chỉ ghi phần thay đổi: số dương là thêm, số âm là hủy.
- Nút Gửi bếp chỉ có ở Phục vụ. Quầy gọi `DonHangService.LuuDon`, hàm này tự báo bếp với đơn giao hàng và đơn đã gửi.
- `TimDonTrung` tìm đơn chưa thu trong ngày cùng bàn (`SoBan.ChuanHoa`) hoặc cùng điện thoại; `ucBanHang` gọi trước khi thu tiền hoặc trước khi Lưu đơn báo bếp.
- Gửi bếp khi: bấm Gửi bếp, lưu đơn giao hàng ở quầy, sửa đơn đã gửi, thanh toán đơn có món chưa báo bếp, hoặc hủy đơn đã gửi trong ngày.
- `MayInBep` chạy nền trong `frmMain` ở máy quầy. Máy nào nhận phiếu trong CSDL trước thì máy đó in, nên không in trùng. Máy tắt giữa lúc in thì phiếu thành "Cần xem lại" và chờ người bấm in lại. Phiếu chờ quá 12 giờ không tự in.
- "Đã in" nghĩa là Windows đã nhận lệnh in; Windows không cho biết chắc giấy đã ra.
- Bản demo (`PhieuNhiet.BanDemo`) không gửi ra máy in mà báo đã in và hiện hình phiếu.

## Trang chủ, báo cáo, ca làm

- Số liệu tính trong SQL (`database/cap_nhat/05_bao_cao_ca.sql`, `06_doanh_thu_truoc_vat.sql`): view `vw_DonDaThu`, `vw_MonDaBan`, `vw_DonHuy`, `vw_CaLam` và các thủ tục `BaoCao...`, `TongQuan...`. `BaoCaoRepository` chỉ gọi thủ tục.
- Doanh thu = `ThanhToan.SoTienCanThu` (đã trừ giảm giá, gồm phụ phí, VAT, làm tròn), tính vào ngày thanh toán, chỉ đơn `TrangThai = 2`. `DoanhThuTruocVAT` = doanh thu - `TienVAT`; giao diện hiện cả hai. Tiền theo món và nhóm món là `ChiTietDonHang.ThanhTien`, chưa trừ giảm giá và chưa cộng VAT.
- `BaoCaoService`: chỉ Chủ quán. `CaLamService`: Thu ngân, chỉ thấy ca của mình. Cả hai đọc lại vai trò từ CSDL.
- Mỗi Thu ngân có tối đa một ca đang mở (chỉ mục duy nhất trong CSDL). Đơn thuộc ca theo người thu và giờ thu, nên không cần cột mã ca trong đơn.
- Đang mở ca thì `NguoiDungRepository` không khóa tài khoản và không đổi vai trò, trả về `KetQuaLuu.DangMoCa`. Đường khẩn cấp là `NhanVienService.KhoaVaChotCaThay`: chốt ca, khóa tài khoản và ghi `LoaiNhatKy.ChotCaThay` trong một giao dịch. Mọi nơi đụng tới cả hai bảng đều khóa `CaLam` trước `NguoiDung`.
- Thu ngân phải có ca đang mở mới thu được tiền, Chủ quán thì không cần. `DonHangRepository.Luu` kiểm tra trong cùng giao dịch và ném `ChuaMoCaException`; màn hình hỏi tiền đầu ca bằng `frmMoCa` rồi thu tiếp. Dòng ca luôn được khóa trước dòng đơn, cùng thứ tự với `ChotCa`.
- Tiền phải có trong két = tiền đầu ca + tiền mặt thu - tiền mặt trả lại vì hủy đơn. Chỉ tiền trả lại bằng tiền mặt mới trừ, vào ca đang mở của người hủy; Chủ quán không có ca thì trừ vào ca đang mở của người thu, rồi tới ca mở gần nhất (`DonHangRepository.ChonCaHoan`). Thu ngân chưa mở ca thì phải mở ca trước. Ca đã chốt không đổi số nữa.
- Thủ tục `ChotCa` tính lại số tiền lúc chốt và từ chối nếu lệch mà không có lý do. Chốt xong mới sao lưu, sao lưu hỏng không ảnh hưởng ca.
- Thêm báo cáo: viết thủ tục SQL, thêm hàm tạo `BangBaoCao`, rồi thêm một nút trong `ucBaoCao`. Lưới và Excel (`XuatExcel`) dùng chung `BangBaoCao`.

## Nhật ký thao tác

- Bảng `NhatKy` (`database/cap_nhat/07_nhat_ky.sql`) chỉ thêm được: trigger `TR_NhatKy_ChiThem` từ chối mọi lệnh sửa và xóa. Màn hình nằm ở Báo cáo > Nhật ký, chỉ Chủ quán xem được (`NhatKyService` đọc lại vai trò từ CSDL).
- Repository nào đổi dữ liệu thì gọi `NhatKyRepository.Ghi(connection, tran, ...)` trong cùng giao dịch. Ghi nhật ký lỗi thì thay đổi cũng không được lưu. Vì vậy các hàm ghi đều nhận mã người thực hiện.
- Không bao giờ đưa mật khẩu, hash hay salt vào nhật ký. Đặt lại mật khẩu chỉ ghi ai làm và cho tài khoản nào.
- Phục hồi bản sao lưu đưa cả nhật ký về lúc sao lưu. Dòng "Phục hồi" được ghi sau khi xong và nêu tên tệp chứa dữ liệu ngay trước đó.
- Thêm loại mới: thêm vào `LoaiNhatKy` rồi gọi `Ghi`. CSDL lưu tên của mục, nên không đổi tên các mục đã có.

## Phím tắt và âm báo

- `frmMain.ProcessCmdKey`: F2 đơn mới, F9 bấm nút Thanh toán của trang bán hàng, nên mọi kiểm tra của nút vẫn chạy. `ProcessDialogKey`: Esc quay lại mục trước. Trang nào dùng Esc cho việc riêng thì tự nhận trước, như `ucBanHang` xóa ô tìm.
- `ChuongDonMoi` gắn vào `frmMain` ở máy Thu ngân, 4 giây hỏi CSDL một lần xem Phục vụ có đơn mới không. Tiếng do `AmBaoDonMoi` tạo, không cần tệp âm thanh. Bật tắt cho cả quán bằng `CauHinh.AmBaoDonMoi` (`08_am_bao.sql`).
