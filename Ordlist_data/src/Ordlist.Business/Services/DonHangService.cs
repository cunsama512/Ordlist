using System.Text.RegularExpressions;
using Ordlist.Core.BanHang;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Đơn vừa mở hoặc nhân bản, kèm những thay đổi người dùng cần biết (giá mới, món đã hết...).</summary>
public sealed record DonMoRa(DonHang Don, IReadOnlyList<string> ThayDoi);

/// <param name="TheoBan">True: cùng bàn. False: cùng số điện thoại.</param>
public sealed record DonTrung(DonTomTat Don, bool TheoBan);

/// <summary>
/// Nghiệp vụ lên đơn, thanh toán, hủy và nhân bản. Mọi hàm ghi đều đọc lại vai trò từ CSDL.
/// Bị từ chối thì ném <see cref="LoiNghiepVuException"/> hoặc <see cref="KhongDuQuyenException"/>.
/// </summary>
public partial class DonHangService
{
    public const int SoDonToiDa = 500;
    public const int SoLuongToiDa = 999;
    public const decimal TienToiDa = 999_999_999_999m;

    private readonly IDonHangRepository _repository;
    private readonly INguoiDungRepository _nguoiDungRepository;

    public DonHangService(IDonHangRepository repository, INguoiDungRepository nguoiDungRepository)
    {
        _repository = repository;
        _nguoiDungRepository = nguoiDungRepository;
    }

    public ThucDonBanHang LayThucDon() => _repository.LayThucDon();
    public IReadOnlyDictionary<int, byte[]> LayAnhMon() => _repository.LayAnhMon();
    public byte[]? LayAnhQr() => _repository.LayAnhQr();
    public MauPhieu LayMauPhieu() => _repository.LayMauPhieu();

    public TinDonMoi HoiDonMoi(int? sauMa) => _repository.HoiDonMoi(sauMa);

    public static bool DuocThuTien(VaiTro vaiTro) => vaiTro is VaiTro.ChuQuan or VaiTro.ThuNgan;

    // ----- Soạn đơn -----

    /// <summary>Cùng món, cùng giá, cùng trạng thái món thì cộng dồn; khác trạng thái thì tách dòng.</summary>
    /// <returns>Dòng chứa món vừa thêm.</returns>
    public static DongMon ThemMon(DonHang don, MonBan mon, string? ghiChu = null, int soLuong = 1)
    {
        if (!mon.ConHang)
            throw new LoiNghiepVuException($"{mon.TenMonAn} đã hết.");
        return ThemDong(don, new DongMon
        {
            MaMonAn = mon.MaMonAn, TenMonAn = mon.TenMonAn, DonViTinh = mon.DonViTinh,
            DonGia = mon.DonGia, SoLuong = soLuong, GhiChu = Gon(ghiChu)
        });
    }

    public static void ThemCombo(DonHang don, ComboBan combo)
    {
        if (!combo.ConHang)
            throw new LoiNghiepVuException($"{combo.TenCombo} đang có món đã hết.");

        // Combo đã đổi trạng thái món bên trong thì không gộp, nếu không phần mới gọi cũng bị làm theo trạng thái đó.
        var daCo = don.Combo.FirstOrDefault(c => c.MaCombo == combo.MaCombo && c.SoLuongDaLuu == 0 && c.DonGia == combo.GiaBan
                                                 && c.GhiChu == Gon(combo.GhiChu) && CungThanhPhan(c, combo)
                                                 && c.Mon.All(m => combo.Mon.Any(g => g.MaMonAn == m.MaMonAn && Gon(g.GhiChu) == m.GhiChu)));
        if (daCo is not null)
        {
            KiemTraSoLuong(daCo.SoLuong + 1);
            daCo.SoLuong++;
            return;
        }
        don.Combo.Add(TaoDongCombo(combo));
    }

    /// <summary>Bớt món khỏi combo: combo được tách, các món còn lại tính giá lẻ.</summary>
    public static void BotMonTrongCombo(DonHang don, DongCombo combo, IReadOnlyCollection<DongMon> giuLai)
    {
        var tach = combo.Mon.Where(giuLai.Contains).Select(mon => new DongMon
        {
            MaMonAn = mon.MaMonAn, TenMonAn = mon.TenMonAn, DonViTinh = mon.DonViTinh, DonGia = mon.DonGia,
            GhiChu = mon.GhiChu, SoLuong = mon.SoLuong * combo.SoLuong, SoLuongDaLuu = mon.SoLuong * combo.SoLuongDaLuu
        }).ToList();
        // Kiểm tra hết trước khi sửa: bị từ chối giữa chừng thì combo vẫn còn nguyên trong đơn.
        foreach (var mon in tach)
            KiemTraSoLuong(mon.SoLuong + (don.Mon.FirstOrDefault(m => CungDong(m, mon))?.SoLuong ?? 0));
        don.Combo.Remove(combo);
        foreach (var mon in tach)
            ThemDong(don, mon);
    }

    /// <summary>Đổi trạng thái món. Trùng với một dòng đã có thì gộp lại.</summary>
    public static void DoiGhiChu(DonHang don, DongMon dong, string? ghiChu)
    {
        var viTri = don.Mon.IndexOf(dong);
        dong.GhiChu = Gon(ghiChu);
        var trung = don.Mon.FirstOrDefault(m => m != dong && CungDong(m, dong));
        if (trung is null || viTri < 0)
            return;
        KiemTraSoLuong(trung.SoLuong + dong.SoLuong);
        trung.SoLuong += dong.SoLuong;
        trung.SoLuongDaLuu += dong.SoLuongDaLuu;
        don.Mon.RemoveAt(viTri);
    }

    /// <summary>Đổi trạng thái đúng một phần vừa thêm. Dòng có nhiều phần thì tách phần đó ra dòng khác.</summary>
    /// <returns>Dòng chứa phần vừa đổi.</returns>
    public static DongMon DoiMotPhan(DonHang don, DongMon dong, string? ghiChu)
    {
        if (dong.SoLuong == 1)
        {
            DoiGhiChu(don, dong, ghiChu);
            return don.Mon.First(m => CungDong(m, dong));
        }
        var phan = new DongMon
        {
            MaMonAn = dong.MaMonAn, TenMonAn = dong.TenMonAn, DonViTinh = dong.DonViTinh,
            DonGia = dong.DonGia, SoLuong = 1, GhiChu = Gon(ghiChu)
        };
        if (CungDong(phan, dong))
            return dong;
        var ketQua = ThemDong(don, phan);
        dong.SoLuong--;
        return ketQua;
    }

    public KhachQuen? TimKhach(string soDienThoai) =>
        ChuanHoaDienThoai(soDienThoai) is { } so && MauDienThoai().IsMatch(so) ? _repository.TimKhach(so) : null;

    // ----- Lưu, thanh toán, hủy -----

    /// <summary>Kiểm tra đơn và đối chiếu với thực đơn hiện tại, chưa ghi gì. Gọi trước khi mở màn hình thanh toán.</summary>
    public void KiemTraTruocKhiThanhToan(DonHang don, int maNguoi)
    {
        YeuCauThuTien(maNguoi);
        if (_repository.CanMoCa(maNguoi))
            throw new ChuaMoCaException();
        // Đơn đang giao thì thu đúng số tiền lúc hàng đi, không đối chiếu lại với thực đơn.
        if (!don.DangGiao)
            KiemTra(don);
        // Báo trước khi cầm tiền của khách, không đợi tới lúc ghi.
        if (don.MaDonHang != 0 && _repository.LayTheoMa(don.MaDonHang) is var hienTai
            && (hienTai is not { TrangThai: TrangThaiDon.Nhap } || !(hienTai.PhienBan ?? []).SequenceEqual(don.PhienBan ?? [])))
            throw new DonDaDoiException();
    }

    public DonHang LuuNhap(DonHang don, int maNguoi)
    {
        LayNguoi(maNguoi);
        KiemTra(don, hoiMonHet: false);
        return Ghi(don, maNguoi, null, guiBep: false);
    }

    /// <summary>
    /// Giữ đơn đang lập khi tài khoản vừa bị khóa và máy sắp về màn hình đăng nhập. Đây là hàm ghi duy nhất cho phép tài khoản đã khóa,
    /// nên chỉ lưu nháp: không báo bếp, không đụng đơn bếp đã nhận. Ném <see cref="LoiNghiepVuException"/> nếu không giữ được.
    /// </summary>
    public DonHang LuuNhapTruocKhiRoi(DonHang don, int maNguoi)
    {
        if (_nguoiDungRepository.LayTheoMa(maNguoi) is null)
            throw new KhongDuQuyenException("Không tìm thấy tài khoản.");
        if (don.DaGuiBep)
            throw new LoiNghiepVuException("Bếp đã nhận đơn này nên phần sửa thêm không tự lưu được.");
        try
        {
            KiemTra(don, hoiMonHet: false);
        }
        catch (LoiNghiepVuException)
        {
            // Giá, VAT hay mã giảm vừa đổi thì lần đầu đã cập nhật vào đơn. Còn lỗi khác thì lần này vẫn ném ra.
            KiemTra(don, hoiMonHet: false);
        }
        return Ghi(don, maNguoi, null, guiBep: false);
    }

    /// <summary>Lưu đơn và xếp phiếu cho bếp. Đơn đã gửi trước đó thì bếp chỉ nhận phần thay đổi.</summary>
    public DonHang GuiBep(DonHang don, int maNguoi)
    {
        LayNguoi(maNguoi);
        KiemTra(don);
        return Ghi(don, maNguoi, null, guiBep: true);
    }

    /// <summary>
    /// Lưu đơn ở quầy, nơi không có nút Gửi bếp. Đơn giao hàng và đơn bếp đã nhận thì báo bếp luôn;
    /// đơn còn lại là nháp, bếp nhận khi thu tiền.
    /// </summary>
    public DonHang LuuDon(DonHang don, int maNguoi)
    {
        YeuCauThuTien(maNguoi);
        return LuuSeBaoBep(don) ? GuiBep(don, maNguoi) : LuuNhap(don, maNguoi);
    }

    public static bool LuuSeBaoBep(DonHang don) => don.DaGuiBep || don.LoaiDon == LoaiDon.GiaoHang;

    /// <summary>
    /// Đơn khác trong ngày chưa thu tiền, cùng bàn hoặc cùng số điện thoại. Hỏi trước khi đơn này tới bếp lần đầu,
    /// để bếp không làm hai lần món mà Phục vụ đã gửi. Null nếu không có, hoặc bếp đã nhận đơn này rồi.
    /// </summary>
    public DonTrung? TimDonTrung(DonHang don, int maNguoi)
    {
        LayNguoi(maNguoi);
        if (don.DaGuiBep)
            return null;
        var ban = don.LoaiDon == LoaiDon.TaiCho ? SoBan.ChuanHoa(don.BanHoacDiaChi) : null;
        // Đơn tại quán không hiện ô điện thoại, nên số còn sót từ loại đơn khác không được tính.
        var dienThoai = don.LoaiDon == LoaiDon.TaiCho ? null : ChuanHoaDienThoai(don.SoDienThoai);
        if (ban is null && dienThoai is null)
            return null;
        // Hàng đang trên đường thì khách gọi tiếp là đơn mới thật.
        return _repository.Tim(new BoLocDon(DateTime.Today, DateTime.Today, TrangThaiDon.Nhap), SoDonToiDa)
            .Where(d => d.MaDonHang != don.MaDonHang && !d.LaDonCu && !d.DangGiao)
            .Select(d => ban is not null && d.LoaiDon == LoaiDon.TaiCho && SoBan.ChuanHoa(d.BanHoacDiaChi) == ban ? new DonTrung(d, true)
                : dienThoai is not null && d.SoDienThoai == dienThoai ? new DonTrung(d, false) : null)
            .FirstOrDefault(d => d is not null);
    }

    /// <summary>Thu tiền và chốt đơn. Món nào chưa báo bếp thì gửi luôn, để đơn lập ngay ở quầy cũng tới được bếp.</summary>
    public DonHang ThanhToan(DonHang don, HinhThucThanhToan hinhThuc, decimal tienKhachDua, int maNguoi)
    {
        YeuCauThuTien(maNguoi);
        if (!don.DangGiao)
            KiemTra(don);
        else if (don.TrangThai != TrangThaiDon.Nhap)
            throw new LoiNghiepVuException($"Đơn {don.SoThuTu} đã thu tiền rồi.");

        var canThu = TinhTienService.TinhCanThu(don.TongTien, hinhThuc);
        if (hinhThuc != HinhThucThanhToan.TienMat)
            tienKhachDua = canThu;
        else if (tienKhachDua < canThu)
            throw new LoiNghiepVuException("Tiền khách đưa chưa đủ.");
        else if (tienKhachDua > TienToiDa)
            throw new LoiNghiepVuException("Tiền khách đưa quá lớn, vui lòng kiểm tra lại.");
        var khoanThu = new KhoanThu(hinhThuc, canThu, canThu - don.TongTien, tienKhachDua, tienKhachDua - canThu);
        if (!don.DangGiao)
            return Ghi(don, maNguoi, khoanThu, guiBep: true);
        if (!_repository.ThuTienGiao(don, maNguoi, khoanThu))
            throw new DonDaDoiException();
        return LayDon(don.MaDonHang);
    }

    // ----- Giao hàng -----

    /// <summary>Đơn giao hàng bếp đã nhận, đã thu tiền hay chưa đều đi giao được.</summary>
    public static bool GiaoDiDuoc(DonHang don) =>
        don is { LoaiDon: LoaiDon.GiaoHang, TrangThaiGiao: TrangThaiGiao.ChoGiao }
        && (don.TrangThai == TrangThaiDon.DaThanhToan || don is { TrangThai: TrangThaiDon.Nhap, DaGuiBep: true });

    /// <summary>Hàng rời quán. Từ lúc này món và số tiền của đơn không sửa được nữa.</summary>
    public DonHang GiaoDi(DonHang don, int maNguoi)
    {
        YeuCauThuTien(maNguoi);
        if (!GiaoDiDuoc(don))
            throw new LoiNghiepVuException(don switch
            {
                { LoaiDon: not LoaiDon.GiaoHang } => "Chỉ đơn giao hàng mới có bước đi giao.",
                { TrangThai: TrangThaiDon.Nhap, DaGuiBep: false } => "Đơn chưa gửi bếp nên chưa đi giao được. Hãy mở đơn và bấm Lưu đơn để báo bếp trước.",
                _ => $"Đơn {don.SoThuTu} không còn ở bước chờ giao."
            });
        return DoiGiao(don, TrangThaiGiao.DangGiao, maNguoi);
    }

    /// <summary>Khách đã nhận hàng của đơn đã thu tiền. Đơn chưa thu thì dùng <see cref="ThanhToan"/>, thu xong đơn tự thành đã giao.</summary>
    public DonHang DaGiao(DonHang don, int maNguoi)
    {
        YeuCauThuTien(maNguoi);
        YeuCauDangGiao(don);
        if (don.TrangThai != TrangThaiDon.DaThanhToan)
            throw new LoiNghiepVuException($"Đơn {don.SoThuTu} chưa thu tiền. Hãy thu tiền rồi mới chuyển sang đã giao.");
        return DoiGiao(don, TrangThaiGiao.DaGiao, maNguoi);
    }

    /// <summary>Hàng quay về quán: đơn trở lại chờ giao để giao lại, sửa (nếu chưa thu tiền) hoặc hủy.</summary>
    public DonHang GiaoKhongDuoc(DonHang don, string lyDo, int maNguoi)
    {
        YeuCauThuTien(maNguoi);
        YeuCauDangGiao(don);
        var lyDoGon = Gon(lyDo) ?? throw new LoiNghiepVuException("Vui lòng nhập lý do giao không được.");
        KiemTraDoDai(lyDoGon, 300, "Lý do");
        return DoiGiao(don, TrangThaiGiao.ChoGiao, maNguoi, lyDoGon);
    }

    private static void YeuCauDangGiao(DonHang don)
    {
        if (!don.DangGiao)
            throw new LoiNghiepVuException($"Đơn {don.SoThuTu} không ở bước đang giao.");
    }

    private DonHang DoiGiao(DonHang don, TrangThaiGiao moi, int maNguoi, string? lyDo = null)
    {
        if (!_repository.DoiTrangThaiGiao(don, moi, maNguoi, lyDo))
            throw new DonDaDoiException();
        return LayDon(don.MaDonHang);
    }

    // ----- Hủy -----

    /// <summary>Phục vụ tự hủy được đơn nháp của mình khi bếp chưa nhận. Thu ngân và Chủ quán hủy được mọi đơn.</summary>
    public static bool DuocHuy(DonHang don, NguoiDung nguoi) =>
        don.TrangThai != TrangThaiDon.DaHuy
        && (DuocThuTien(nguoi.VaiTro) || don is { TrangThai: TrangThaiDon.Nhap, DaGuiBep: false } && don.MaNguoiLap == nguoi.MaNguoiDung);

    public static bool CanLyDoHuy(NguoiDung nguoi) => DuocThuTien(nguoi.VaiTro);

    /// <summary>Tiền trả lại khi hủy đơn đã thanh toán. Trả bằng tiền mặt thì làm tròn 1.000 đ như lúc thu tiền mặt.</summary>
    public static decimal TinhTienHoan(DonHang don, HinhThucThanhToan cachHoan) =>
        don.ThanhToan is { } daThu ? TinhTienService.TinhCanThu(daThu.Thu.CanThu, cachHoan) : 0;

    /// <param name="cachHoan">Bắt buộc với đơn đã thanh toán: tiền mặt hoặc chuyển khoản. Đơn nháp thì bỏ qua.</param>
    public void Huy(DonHang don, string lyDo, int maNguoi, HinhThucThanhToan? cachHoan = null)
    {
        var nguoi = LayNguoi(maNguoi);
        if (don.TrangThai == TrangThaiDon.DaHuy)
            throw new LoiNghiepVuException("Đơn này đã được hủy trước đó.");
        if (!DuocHuy(don, nguoi))
            throw new KhongDuQuyenException(don.DaGuiBep
                ? "Đơn đã gửi bếp. Hãy nhờ Thu ngân hoặc Chủ quán hủy."
                : "Phục vụ chỉ hủy được đơn nháp do mình lập.");
        var lyDoGon = Gon(lyDo) ?? (CanLyDoHuy(nguoi)
            ? throw new LoiNghiepVuException("Vui lòng nhập lý do hủy đơn.")
            : "Phục vụ hủy khi chưa gửi bếp");
        KiemTraDoDai(lyDoGon, 300, "Lý do hủy");
        KhoanHoan? hoan = null;
        if (don.TrangThai == TrangThaiDon.DaThanhToan)
        {
            if (cachHoan is not (HinhThucThanhToan.TienMat or HinhThucThanhToan.ChuyenKhoan))
                throw new LoiNghiepVuException("Vui lòng chọn trả lại khách bằng tiền mặt hay chuyển khoản.");
            hoan = new KhoanHoan(cachHoan.Value, TinhTienHoan(don, cachHoan.Value));
        }
        if (!_repository.Huy(don, lyDoGon, maNguoi, hoan))
            throw new LoiNghiepVuException("Đơn vừa được thay đổi ở máy khác. Vui lòng tải lại danh sách.");
    }

    // ----- Lịch sử -----

    /// <summary>Phục vụ chỉ xem được đơn nháp.</summary>
    public IReadOnlyList<DonTomTat> Tim(BoLocDon boLoc, int maNguoi)
    {
        if (!DuocThuTien(LayNguoi(maNguoi).VaiTro))
            boLoc = boLoc with { TrangThai = TrangThaiDon.Nhap };
        return _repository.Tim(boLoc with { TuKhoa = boLoc.TuKhoa.Trim() }, SoDonToiDa);
    }

    public DonHang Xem(int maDonHang, int maNguoi)
    {
        var don = LayDon(maDonHang);
        if (don.TrangThai != TrangThaiDon.Nhap && !DuocThuTien(LayNguoi(maNguoi).VaiTro))
            throw new KhongDuQuyenException("Phục vụ chỉ xem được đơn nháp.");
        return don;
    }

    /// <summary>Mở đơn nháp để làm tiếp. Món đã có giữ giá lúc lập đơn; VAT và mã giảm lấy theo hiện tại.</summary>
    public DonMoRa MoNhap(int maDonHang, int maNguoi)
    {
        LayNguoi(maNguoi);
        var don = LayDon(maDonHang);
        if (don.TrangThai != TrangThaiDon.Nhap)
            throw new LoiNghiepVuException($"Đơn {don.SoDon} không còn là đơn nháp nên không sửa được.");
        if (don.DangGiao)
            throw new LoiNghiepVuException($"Đơn {don.SoThuTu} đang đi giao nên không sửa được.");
        var (thayDoi, _, _) = DoiChieu(don, _repository.LayThucDon());
        return new DonMoRa(don, thayDoi);
    }

    /// <summary>Tạo đơn mới từ đơn cũ theo thực đơn và giá hiện tại. Đơn cũ không đổi.</summary>
    public DonMoRa NhanBan(int maDonHang, int maNguoi)
    {
        YeuCauThuTien(maNguoi);
        var cu = LayDon(maDonHang);
        var thucDon = _repository.LayThucDon();
        var thayDoi = new List<string>();
        var moi = new DonHang
        {
            LoaiDon = cu.LoaiDon, TenKhach = cu.TenKhach, SoDienThoai = cu.SoDienThoai,
            BanHoacDiaChi = cu.BanHoacDiaChi, GhiChu = cu.GhiChu, TyLeVat = thucDon.Quan.TyLeVat
        };

        foreach (var dong in cu.Mon)
            NhanBanMon(dong, dong.SoLuong);

        foreach (var dong in cu.Combo)
        {
            if (thucDon.Combo.FirstOrDefault(c => c.MaCombo == dong.MaCombo) is { ConHang: true } combo)
            {
                var dongMoi = TaoDongCombo(combo);
                dongMoi.SoLuong = dong.SoLuong;
                dongMoi.GhiChu = dong.GhiChu;
                if (CungThanhPhan(dong, combo))
                    // Giữ trạng thái món khách đã dặn lần trước.
                    foreach (var mon in dongMoi.Mon)
                        mon.GhiChu = dong.Mon.First(m => m.MaMonAn == mon.MaMonAn).GhiChu;
                else
                    thayDoi.Add($"{combo.TenCombo} đã đổi món thành phần.");
                moi.Combo.Add(dongMoi);
                BaoDoiGia(combo.TenCombo, dong.DonGia, combo.GiaBan);
                continue;
            }
            thayDoi.Add($"{dong.TenCombo} không còn bán, các món được tính giá lẻ.");
            foreach (var mon in dong.Mon)
                NhanBanMon(mon, mon.SoLuong * dong.SoLuong);
        }

        foreach (var phi in cu.PhuPhi)
        {
            if (phi.MaPhuPhi is not { } ma)
                moi.PhuPhi.Add(new DongPhuPhi { Ten = phi.Ten, Nhom = phi.Nhom, Cach = phi.Cach, GiaTri = phi.GiaTri });
            else if (thucDon.PhuPhi.FirstOrDefault(p => p.MaPhuPhi == ma) is not { } hienTai)
                thayDoi.Add($"Phụ phí \"{phi.Ten}\" không còn dùng nên đã bỏ ra.");
            else if (!hienTai.ApDung.Gom(cu.LoaiDon))
                thayDoi.Add(KhongConThu(phi.Ten, cu.LoaiDon));
            else
                moi.PhuPhi.Add(TaoPhuPhi(hienTai));
        }

        if (cu.MaGiam is { } giam)
        {
            moi.MaGiam = thucDon.MaGiam.FirstOrDefault(m => m.MaGiamGia == giam.MaGiamGia);
            if (moi.MaGiam is null)
                thayDoi.Add($"Mã {giam.MaCode} đã hết hạn hoặc bị tắt nên đã bỏ ra.");
        }

        TinhTienService.Tinh(moi);
        return new DonMoRa(moi, thayDoi);

        void NhanBanMon(DongMon dong, int soLuong)
        {
            if (thucDon.Mon.FirstOrDefault(m => m.MaMonAn == dong.MaMonAn) is not { ConHang: true } mon)
            {
                thayDoi.Add($"{dong.TenMonAn} đã hết hoặc không còn bán nên đã bỏ ra.");
                return;
            }
            ThemMon(moi, mon, dong.GhiChu, soLuong);
            BaoDoiGia(mon.TenMonAn, dong.DonGia, mon.DonGia);
        }

        void BaoDoiGia(string ten, decimal giaCu, decimal giaMoi)
        {
            if (giaCu != giaMoi)
                thayDoi.Add($"{ten}: giá {Tien(giaCu)} nay là {Tien(giaMoi)}.");
        }
    }

    public static DongPhuPhi TaoPhuPhi(KhoanPhi phi) =>
        new() { MaPhuPhi = phi.MaPhuPhi, Ten = phi.Ten, Nhom = phi.Nhom, Cach = phi.Cach, GiaTri = phi.GiaTri, ApDung = phi.ApDung };

    private static string KhongConThu(string ten, LoaiDon loai) =>
        $"Phụ phí \"{ten}\" không còn thu ở đơn {loai.TenHienThi().ToLowerInvariant()} nên đã bỏ ra.";

    // ----- Phần dùng chung -----

    private DonHang Ghi(DonHang don, int maNguoi, KhoanThu? khoanThu, bool guiBep)
    {
        var ma = _repository.Luu(don, maNguoi, khoanThu, guiBep)
                 ?? throw (don.MaDonHang == 0
                     ? new LoiNghiepVuException("Đơn này đã được lưu ở lần bấm trước, nên lần này không ghi thêm. Hãy mở mục Đơn hàng để kiểm tra.")
                     : new DonDaDoiException());
        return LayDon(ma);
    }

    private DonHang LayDon(int maDonHang) =>
        _repository.LayTheoMa(maDonHang) ?? throw new LoiNghiepVuException("Không tìm thấy đơn hàng.");

    private NguoiDung LayNguoi(int maNguoi) =>
        _nguoiDungRepository.LayTheoMa(maNguoi) is { TrangThai: true } nguoi
            ? nguoi
            : throw new KhongDuQuyenException("Tài khoản của bạn đã bị khóa.");

    private void YeuCauThuTien(int maNguoi)
    {
        if (!DuocThuTien(LayNguoi(maNguoi).VaiTro))
            throw new KhongDuQuyenException("Chỉ Chủ quán và Thu ngân được làm việc này.");
    }

    private void KiemTra(DonHang don, bool hoiMonHet = true)
    {
        if (don.Trong)
            throw new LoiNghiepVuException("Đơn chưa có món nào.");

        don.TenKhach = Gon(don.TenKhach);
        don.SoDienThoai = ChuanHoaDienThoai(don.SoDienThoai);
        don.BanHoacDiaChi = Gon(don.BanHoacDiaChi);
        don.GhiChu = Gon(don.GhiChu);

        if (don.LoaiDon == LoaiDon.GiaoHang)
        {
            if (don.SoDienThoai is null)
                throw new LoiNghiepVuException("Đơn giao hàng cần số điện thoại khách.");
            if (don.TenKhach is null)
                throw new LoiNghiepVuException("Đơn giao hàng cần tên khách.");
            if (don.BanHoacDiaChi is null)
                throw new LoiNghiepVuException("Đơn giao hàng cần địa chỉ giao.");
        }
        if (don.SoDienThoai is not null && !MauDienThoai().IsMatch(don.SoDienThoai))
            throw new LoiNghiepVuException("Số điện thoại phải có 10 hoặc 11 chữ số và bắt đầu bằng 0.");
        if (don.MaGiam is { ChiGiaoHang: true } ma && don.LoaiDon != LoaiDon.GiaoHang)
            throw new LoiNghiepVuException($"Mã {ma.MaCode} chỉ dùng cho đơn giao hàng.");

        KiemTraDoDai(don.TenKhach, 100, "Tên khách");
        KiemTraDoDai(don.BanHoacDiaChi, 250, "Bàn hoặc địa chỉ");
        KiemTraDoDai(don.GhiChu, 300, "Ghi chú đơn");
        foreach (var dong in don.Mon.Concat(don.Combo.SelectMany(c => c.Mon)))
        {
            KiemTraSoLuong(dong.SoLuong);
            KiemTraDoDai(dong.GhiChu, 250, $"Trạng thái của {dong.TenMonAn}");
        }
        foreach (var combo in don.Combo)
            KiemTraSoLuong(combo.SoLuong);
        foreach (var phi in don.PhuPhi)
        {
            if (Gon(phi.Ten) is null || phi.GiaTri < 0 || phi.GiaTri > TienToiDa)
                throw new LoiNghiepVuException("Mỗi phụ phí cần có tên và số tiền hợp lệ.");
            KiemTraDoDai(phi.Ten, 120, "Tên phụ phí");
        }
        // Đơn lưu từ trước đã có hai phí giao thì vẫn thu được, chỉ chặn khi chọn thêm.
        var phiGiao = don.PhuPhiApDung.Where(p => p.Nhom == NhomPhi.GiaoHang).ToList();
        if (phiGiao.Count > 1 && phiGiao.Any(p => !p.DaLuu))
            throw new LoiNghiepVuException("Mỗi đơn chỉ thu một phí giao hàng. Hãy bỏ bớt trong mục Phụ phí.");

        var tongCu = don.TongTien;
        var (thayDoi, chan, monHet) = DoiChieu(don, _repository.LayThucDon());
        if (chan.Count > 0)
            throw new LoiNghiepVuException(string.Join("\n", chan));
        if (thayDoi.Count > 0)
            throw new LoiNghiepVuException(string.Join("\n", thayDoi)
                + $"\nTổng tiền mới: {Tien(don.TongTien)}. Hãy kiểm tra lại đơn rồi thực hiện lại.");
        if (don.TongTien > TienToiDa)
            throw new LoiNghiepVuException("Tổng tiền quá lớn, vui lòng kiểm tra lại số lượng.");
        if (tongCu != don.TongTien)
            throw new LoiNghiepVuException($"Tổng tiền vừa được tính lại thành {Tien(don.TongTien)}. Hãy kiểm tra rồi thực hiện lại.");
        // Xét sau cùng, để lúc nhân viên quyết định thì đơn không còn gì khác phải sửa.
        if (hoiMonHet && monHet.Where(ten => !don.VanBanDuHet.Contains(ten)).Distinct().ToList() is { Count: > 0 } canHoi)
            throw new MonHetException(canHoi);
    }

    /// <summary>
    /// Đối chiếu đơn với thực đơn hiện tại, vì thực đơn trên màn hình có thể đã cũ. Món đã vào đơn thì giữ giá
    /// lúc thêm, để khách không bị tính khác giá đã xem. ThayDoi là những gì đã tự cập nhật,
    /// Chan là lỗi người dùng phải tự xử lý, MonHet là món đã hết mà bếp chưa nhận, nhân viên quyết định có bán tiếp hay không.
    /// </summary>
    private static (List<string> ThayDoi, List<string> Chan, List<string> MonHet) DoiChieu(DonHang don, ThucDonBanHang thucDon)
    {
        List<string> thayDoi = [], chan = [], monHet = [];

        foreach (var dong in don.Mon)
        {
            var themMoi = dong.SoLuong > dong.SoLuongDaLuu;
            if (!themMoi && don.DaGuiBep)
                continue; // Bếp đã nhận phần này.
            var mon = thucDon.Mon.FirstOrDefault(m => m.MaMonAn == dong.MaMonAn);
            if (mon is null && themMoi)
                chan.Add($"{dong.TenMonAn} vừa ngừng bán. Hãy bớt món này ra khỏi đơn.");
            if (mon is not { ConHang: true })
                monHet.Add(dong.TenMonAn);
        }

        foreach (var dong in don.Combo)
        {
            var themMoi = dong.SoLuong > dong.SoLuongDaLuu;
            if (!themMoi && don.DaGuiBep)
                continue;
            var combo = thucDon.Combo.FirstOrDefault(c => c.MaCombo == dong.MaCombo);
            if (combo is not { ConHang: true })
                monHet.Add(dong.TenCombo);
            if (combo is null && themMoi)
                chan.Add($"{dong.TenCombo} vừa ngừng bán. Hãy bớt combo này ra khỏi đơn.");
            if (combo is null || !themMoi || dong.SoLuongDaLuu > 0)
                continue;
            else if (!CungThanhPhan(dong, combo))
                chan.Add($"{dong.TenCombo} vừa đổi món thành phần. Hãy xóa rồi chọn lại combo.");
        }

        if (don.MaGiam is { } giam)
        {
            var hienTai = thucDon.MaGiam.FirstOrDefault(m => m.MaGiamGia == giam.MaGiamGia);
            if (hienTai is null)
                thayDoi.Add($"Mã {giam.MaCode} đã hết hạn hoặc bị tắt nên đã bỏ ra.");
            else if (hienTai != giam)
                thayDoi.Add($"Mã {giam.MaCode} vừa được chủ quán sửa.");
            don.MaGiam = hienTai;
            if (hienTai?.DuTien(don.Mon.Sum(m => m.ThanhTien) + don.Combo.Sum(c => c.ThanhTien)) == false)
                chan.Add($"Mã {hienTai.MaCode} chỉ dùng cho đơn từ {Tien(hienTai.DonToiThieu)} tiền món. Hãy thêm món hoặc bỏ mã.");
        }

        foreach (var phi in don.PhuPhi.Where(p => p is { MaPhuPhi: not null, DaLuu: false }).ToList())
        {
            var hienTai = thucDon.PhuPhi.FirstOrDefault(p => p.MaPhuPhi == phi.MaPhuPhi);
            var moi = hienTai is null ? null : TaoPhuPhi(hienTai);
            if (moi is not null && (moi.Ten, moi.Nhom, moi.Cach, moi.GiaTri, moi.ApDung) == (phi.Ten, phi.Nhom, phi.Cach, phi.GiaTri, phi.ApDung))
                continue;
            // Khoản đang ẩn vì khác loại đơn thì không ảnh hưởng tổng tiền, chỉ cập nhật chứ không cần báo.
            if (phi.ApDung.Gom(don.LoaiDon))
                thayDoi.Add(moi is null ? $"Phụ phí \"{phi.Ten}\" không còn dùng nên đã bỏ ra."
                    : !moi.ApDung.Gom(don.LoaiDon) ? KhongConThu(phi.Ten, don.LoaiDon)
                    : $"Phụ phí \"{phi.Ten}\" vừa được chủ quán sửa.");
            var viTri = don.PhuPhi.IndexOf(phi);
            don.PhuPhi.RemoveAt(viTri);
            if (moi is not null)
                don.PhuPhi.Insert(viTri, moi);
        }

        if (don.TyLeVat != thucDon.Quan.TyLeVat)
        {
            thayDoi.Add($"VAT {TienTe.PhanTram(don.TyLeVat)}% nay là {TienTe.PhanTram(thucDon.Quan.TyLeVat)}%.");
            don.TyLeVat = thucDon.Quan.TyLeVat;
        }

        TinhTienService.Tinh(don);
        return (thayDoi, chan, monHet);
    }

    private static DongCombo TaoDongCombo(ComboBan combo) => new()
    {
        MaCombo = combo.MaCombo, TenCombo = combo.TenCombo, DonGia = combo.GiaBan, GhiChu = Gon(combo.GhiChu),
        Mon = combo.Mon.Select(m => new DongMon
        {
            MaMonAn = m.MaMonAn, TenMonAn = m.TenMonAn, DonViTinh = m.DonViTinh,
            DonGia = m.DonGia, SoLuong = m.SoLuong, GhiChu = Gon(m.GhiChu)
        }).ToList()
    };

    private static DongMon ThemDong(DonHang don, DongMon dong)
    {
        var trung = don.Mon.FirstOrDefault(m => CungDong(m, dong));
        KiemTraSoLuong(dong.SoLuong + (trung?.SoLuong ?? 0));
        if (trung is null)
        {
            don.Mon.Add(dong);
            return dong;
        }
        trung.SoLuong += dong.SoLuong;
        trung.SoLuongDaLuu += dong.SoLuongDaLuu;
        return trung;
    }

    private static bool CungDong(DongMon a, DongMon b) =>
        a.MaMonAn == b.MaMonAn && a.DonGia == b.DonGia && string.Equals(a.GhiChu, b.GhiChu, StringComparison.CurrentCultureIgnoreCase);

    private static bool CungThanhPhan(DongCombo dong, ComboBan combo) =>
        dong.Mon.Select(m => (m.MaMonAn, m.SoLuong)).ToHashSet().SetEquals(combo.Mon.Select(m => (m.MaMonAn, m.SoLuong)));

    private static void KiemTraSoLuong(int soLuong)
    {
        if (soLuong is < 1 or > SoLuongToiDa)
            throw new LoiNghiepVuException($"Số lượng mỗi dòng phải từ 1 đến {SoLuongToiDa}.");
    }

    private static void KiemTraDoDai(string? chu, int toiDa, string ten)
    {
        if (chu?.Length > toiDa)
            throw new LoiNghiepVuException($"{ten} dài quá {toiDa} ký tự.");
    }

    private static string? Gon(string? chu) => string.IsNullOrWhiteSpace(chu) ? null : chu.Trim();

    private static string? ChuanHoaDienThoai(string? so) => Gon(DauTrongSoDienThoai().Replace(so ?? string.Empty, string.Empty));

    private static string Tien(decimal soTien) => TienTe.Tien(soTien);

    [GeneratedRegex(@"[\s.\-]")]
    private static partial Regex DauTrongSoDienThoai();

    [GeneratedRegex(@"\A0[0-9]{9,10}\z")]
    private static partial Regex MauDienThoai();
}
