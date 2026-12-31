using Ordlist.Core.Enums;

namespace Ordlist.Core.BanHang;

/// <summary>Một đơn kèm món, combo, phụ phí và thanh toán. Tên và giá là bản chụp tại lúc lập đơn.</summary>
public sealed class DonHang
{
    /// <summary>0 khi đơn chưa lưu lần nào.</summary>
    public int MaDonHang { get; set; }
    public string SoDon { get; set; } = string.Empty;
    /// <summary>Số ngắn trong ngày để gọi món, ví dụ 20261230-015 là "015".</summary>
    public string SoThuTu => RutGonSoDon(SoDon);
    public byte[]? PhienBan { get; set; }
    /// <summary>Khóa của lần soạn đơn. Mất mạng lúc đang lưu rồi bấm lại thì CSDL nhận ra và không tạo đơn thứ hai.</summary>
    public Guid KhoaLuu { get; init; } = Guid.NewGuid();
    public int MaNguoiLap { get; set; }
    public string TenNguoiLap { get; set; } = string.Empty;
    /// <summary>Đã gửi bếp ít nhất một lần. Từ lúc này mọi thay đổi đều được báo cho bếp.</summary>
    public bool DaGuiBep { get; set; }
    public DateTime NgayDat { get; set; }
    public TrangThaiDon TrangThai { get; set; } = TrangThaiDon.Nhap;

    public LoaiDon LoaiDon { get; set; }
    /// <summary>Chỉ có nghĩa với đơn giao hàng. Đang giao thì khóa món và số tiền, vì người giao đã cầm phiếu đi.</summary>
    public TrangThaiGiao TrangThaiGiao { get; set; }
    public DateTime? NgayDiGiao { get; set; }
    /// <summary>Lúc khách nhận hàng.</summary>
    public DateTime? NgayGiao { get; set; }
    public string? TenKhach { get; set; }
    public string? SoDienThoai { get; set; }
    /// <summary>Địa chỉ giao với đơn giao hàng, ghi chú bàn với đơn tại quán.</summary>
    public string? BanHoacDiaChi { get; set; }
    public string? GhiChu { get; set; }

    public List<DongMon> Mon { get; set; } = [];
    public List<DongCombo> Combo { get; set; } = [];
    public List<DongPhuPhi> PhuPhi { get; set; } = [];
    public MaGiam? MaGiam { get; set; }

    public decimal TamTinh { get; set; }
    public decimal TienGiam { get; set; }
    public decimal TongPhuPhi { get; set; }
    public decimal TyLeVat { get; set; }
    public decimal TienVat { get; set; }
    public decimal TongTien { get; set; }

    public ThongTinThanhToan? ThanhToan { get; set; }
    public string? LyDoHuy { get; set; }
    public string? TenNguoiHuy { get; set; }
    public DateTime? NgayHuy { get; set; }
    /// <summary>Tiền đã trả lại khách khi hủy. Null nếu đơn chưa thu tiền, hoặc hủy từ trước khi app ghi cách trả.</summary>
    public KhoanHoan? Hoan { get; set; }

    /// <summary>Tên món và combo đã hết mà nhân viên vẫn chọn bán, để không hỏi lại. Chỉ giữ trong lúc soạn đơn.</summary>
    public HashSet<string> VanBanDuHet { get; } = [];

    public static string RutGonSoDon(string soDon) => soDon[(soDon.LastIndexOf('-') + 1)..];

    /// <summary>Đơn nháp để qua ngày. Không tự hủy, chỉ đánh dấu "Đơn cũ" để Thu ngân xử lý.</summary>
    public bool LaDonCu => LaNhapCu(TrangThai, NgayDat);
    public static bool LaNhapCu(TrangThaiDon trangThai, DateTime ngayDat) => trangThai == TrangThaiDon.Nhap && ngayDat != default && ngayDat.Date < DateTime.Today;

    /// <summary>Hàng đang trên đường. Đơn đã hủy thì không tính.</summary>
    public bool DangGiao => TrangThaiGiao == TrangThaiGiao.DangGiao && TrangThai != TrangThaiDon.DaHuy;

    /// <summary>Tình trạng để hiện cho người dùng, gộp cả chuyện tiền và chuyện giao hàng.</summary>
    public static string TenTinhTrang(TrangThaiDon trangThai, LoaiDon loai, TrangThaiGiao giao) => (loai, trangThai, giao) switch
    {
        (LoaiDon.GiaoHang, TrangThaiDon.Nhap, TrangThaiGiao.DangGiao) => "Đang giao, chưa thu",
        (LoaiDon.GiaoHang, TrangThaiDon.DaThanhToan, TrangThaiGiao.ChoGiao) => "Đã thu, chờ giao",
        (LoaiDon.GiaoHang, TrangThaiDon.DaThanhToan, TrangThaiGiao.DangGiao) => "Đang giao, đã thu",
        (LoaiDon.GiaoHang, TrangThaiDon.DaThanhToan, TrangThaiGiao.DaGiao) => "Đã giao",
        _ => trangThai.TenHienThi()
    };

    public bool Trong => Mon.Count == 0 && Combo.Count == 0;

    /// <summary>Phụ phí được tính cho loại đơn hiện tại. Khoản không hợp loại đơn vẫn nằm trong PhuPhi, để đổi lại loại đơn không phải chọn lại.</summary>
    public IEnumerable<DongPhuPhi> PhuPhiApDung => PhuPhi.Where(p => p.ApDung.Gom(LoaiDon));
}

public sealed class DongMon
{
    public int MaMonAn { get; init; }
    public required string TenMonAn { get; init; }
    public required string DonViTinh { get; init; }
    public decimal DonGia { get; set; }
    /// <summary>Với món trong combo thì đây là số lượng của MỘT combo.</summary>
    public int SoLuong { get; set; } = 1;
    public string? GhiChu { get; set; }
    /// <summary>Số lượng đã nằm trong đơn nháp dưới CSDL.</summary>
    public int SoLuongDaLuu { get; set; }

    public decimal ThanhTien => DonGia * SoLuong;
}

public sealed class DongCombo
{
    public int MaCombo { get; init; }
    public required string TenCombo { get; init; }
    public decimal DonGia { get; set; }
    public int SoLuong { get; set; } = 1;
    public string? GhiChu { get; set; }
    public int SoLuongDaLuu { get; set; }
    public List<DongMon> Mon { get; set; } = [];

    public decimal ThanhTien => DonGia * SoLuong;

    /// <summary>
    /// Chia tiền combo cho từng món theo tỉ lệ giá lẻ, để cộng các dòng món luôn đúng bằng tạm tính.
    /// Phần lẻ do làm tròn dồn vào món đầu.
    /// </summary>
    public decimal[] ChiaTien()
    {
        var tongGiaLe = Mon.Sum(m => m.ThanhTien);
        var phan = Mon.Select(m => tongGiaLe == 0 ? 0 : Math.Floor(ThanhTien * m.ThanhTien / tongGiaLe)).ToArray();
        if (phan.Length > 0)
            phan[0] += ThanhTien - phan.Sum();
        return phan;
    }
}

public sealed class DongPhuPhi
{
    /// <summary>null khi thu ngân tự nhập khoản phí.</summary>
    public int? MaPhuPhi { get; init; }
    public required string Ten { get; init; }
    public NhomPhi Nhom { get; init; } = NhomPhi.Khac;
    public CachTinh Cach { get; init; } = CachTinh.SoTien;
    public decimal GiaTri { get; init; }
    /// <summary>Khoản tự nhập thì dùng được cho mọi loại đơn.</summary>
    public LoaiDonApDung ApDung { get; init; } = LoaiDonApDung.TatCa;
    /// <summary>Đã nằm trong đơn dưới CSDL. Khoản này giữ nguyên mức thu lúc chọn, như giá món.</summary>
    public bool DaLuu { get; init; }
    public decimal ThanhTien { get; set; }
}

/// <param name="CanThu">Số tiền phải trả, đã làm tròn nếu trả tiền mặt.</param>
/// <param name="TienLamTron">CanThu trừ tổng tiền của đơn; âm là làm tròn xuống.</param>
public sealed record KhoanThu(HinhThucThanhToan HinhThuc, decimal CanThu, decimal TienLamTron, decimal TienKhachDua, decimal TienThua);

/// <summary>Tiền trả lại khách khi hủy đơn đã thanh toán: tiền mặt hoặc chuyển khoản.</summary>
public sealed record KhoanHoan(HinhThucThanhToan HinhThuc, decimal SoTien);

public sealed record ThongTinThanhToan(KhoanThu Thu, DateTime Ngay, string? TenNguoiThu);

/// <summary>Một dòng trong danh sách lịch sử đơn.</summary>
public sealed record DonTomTat(int MaDonHang, string SoDon, DateTime NgayDat, LoaiDon LoaiDon, string? TenKhach, string? SoDienThoai,
    string? BanHoacDiaChi, decimal TongTien, TrangThaiDon TrangThai, HinhThucThanhToan? HinhThuc, string TenNguoiLap, TrangThaiInBep PhieuBep,
    TrangThaiGiao TrangThaiGiao = TrangThaiGiao.ChoGiao)
{
    public string SoThuTu => DonHang.RutGonSoDon(SoDon);
    public bool LaDonCu => DonHang.LaNhapCu(TrangThai, NgayDat);
    public bool DangGiao => TrangThaiGiao == TrangThaiGiao.DangGiao && TrangThai != TrangThaiDon.DaHuy;
    public string TinhTrang => DonHang.TenTinhTrang(TrangThai, LoaiDon, TrangThaiGiao);
}

/// <param name="Giao">Chỉ lấy đơn giao hàng chưa hủy đang ở bước này.</param>
/// <param name="DenNgay">Tính cả ngày này. Từ hôm nay trở đi thì kèm luôn đơn nháp cũ hơn TuNgay, để không đơn nào bị bỏ quên.</param>
public sealed record BoLocDon(DateTime TuNgay, DateTime DenNgay, TrangThaiDon? TrangThai = null, LoaiDon? LoaiDon = null, string TuKhoa = "",
    TrangThaiGiao? Giao = null);
