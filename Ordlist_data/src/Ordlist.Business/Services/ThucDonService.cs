using System.Text.RegularExpressions;
using Ordlist.Core.BanHang;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Lỗi khi lưu thực đơn. Truong là tên thuộc tính bị sai, để form đưa con trỏ tới đúng ô.</summary>
public record LoiThucDon(string ThongBao, string? Truong = null);

/// <summary>Những gì màn hình lên đơn cần hiện. Món và combo hết hàng vẫn có mặt, với ConHang = false.</summary>
public record ThucDonBan(IReadOnlyList<DanhMuc> DanhMuc, IReadOnlyList<MonAn> Mon, IReadOnlyList<Combo> Combo);

/// <summary>
/// Danh mục, món và combo. Chủ quán làm được mọi việc, Thu ngân chỉ đổi Còn/Hết.
/// Hàm ghi đọc lại người thực hiện từ CSDL và trả về null nếu thành công.
/// </summary>
public partial class ThucDonService
{
    public const decimal GiaToiDa = 1_000_000_000m;
    public const int SoLuongToiDa = 99;
    public const int KichThuocAnhToiDa = 1024 * 1024;

    // Mã món -> phiên bản và ảnh đã tải, để không tải lại ảnh qua mạng mỗi lần làm mới.
    private readonly Dictionary<int, (int PhienBan, byte[] Anh)> _anhDaTai = [];

    private readonly IThucDonRepository _repository;
    private readonly INguoiDungRepository _nguoiDungRepository;

    public ThucDonService(IThucDonRepository repository, INguoiDungRepository nguoiDungRepository)
    {
        _repository = repository;
        _nguoiDungRepository = nguoiDungRepository;
    }

    /// <summary>Dành cho màn hình lên đơn: bỏ hết những gì đang ẩn.</summary>
    public ThucDonBan LayThucDonBan()
    {
        var danhMuc = _repository.LayDanhMuc().Where(d => d.TrangThai).ToList();
        var maDangBan = danhMuc.Select(d => d.MaDanhMuc).ToHashSet();
        return new ThucDonBan(
            danhMuc,
            _repository.LayMon().Where(m => m.TrangThai && maDangBan.Contains(m.MaDanhMuc)).ToList(),
            _repository.LayCombo().Where(c => c.TrangThai && c.ChiTiet.Count > 0).ToList());
    }

    /// <summary>Ảnh theo mã món, chỉ có mục cho món có ảnh. Chỉ tải những ảnh mới hoặc vừa đổi.</summary>
    public IReadOnlyDictionary<int, byte[]> LayAnh(IEnumerable<MonAn> mon)
    {
        var coAnh = mon.Where(m => m.CoAnh).ToList();
        lock (_anhDaTai)
        {
            var canTai = coAnh.Where(m => !_anhDaTai.TryGetValue(m.MaMonAn, out var a) || a.PhienBan != m.PhienBan).ToList();
            if (canTai.Count > 0)
            {
                var moi = _repository.LayAnh(canTai.Select(m => m.MaMonAn).ToList());
                foreach (var m in canTai)
                {
                    if (moi.TryGetValue(m.MaMonAn, out var anh))
                        _anhDaTai[m.MaMonAn] = (m.PhienBan, anh);
                    else
                        _anhDaTai.Remove(m.MaMonAn);
                }
            }
            return coAnh.Where(m => _anhDaTai.ContainsKey(m.MaMonAn))
                .ToDictionary(m => m.MaMonAn, m => _anhDaTai[m.MaMonAn].Anh);
        }
    }

    /// <summary>Ba hàm dưới dành cho màn hình quản lý, trả về cả mục đang ẩn.</summary>
    public IReadOnlyList<DanhMuc> LayDanhMuc() => _repository.LayDanhMuc();
    public IReadOnlyList<MonAn> LayMon() => _repository.LayMon();
    public IReadOnlyList<Combo> LayCombo() => _repository.LayCombo();

    public LoiThucDon? LuuDanhMuc(int maNguoiThucHien, DanhMuc danhMuc)
    {
        YeuCauChuQuan(maNguoiThucHien);
        danhMuc.TenDanhMuc = danhMuc.TenDanhMuc.Trim();
        if (danhMuc.TenDanhMuc.Length is 0 or > 100)
            return new("Vui lòng nhập tên danh mục (tối đa 100 ký tự).", nameof(DanhMuc.TenDanhMuc));

        var khac = _repository.LayDanhMuc().Where(d => d.MaDanhMuc != danhMuc.MaDanhMuc).ToList();
        if (khac.Any(d => string.Equals(d.TenDanhMuc, danhMuc.TenDanhMuc, StringComparison.CurrentCultureIgnoreCase)))
            return new("Đã có danh mục tên này.", nameof(DanhMuc.TenDanhMuc));

        var goiY = TrangThaiMon.Tach(danhMuc.TrangThaiGoiY);
        if (goiY.FirstOrDefault(g => g.Length > 30) is { } dai)
            return new($"Trạng thái \"{dai[..30]}...\" dài quá 30 ký tự. Các trạng thái cách nhau bằng dấu phẩy.", nameof(DanhMuc.TrangThaiGoiY));
        if (goiY.Count > 12)
            return new($"Mỗi danh mục tối đa 12 trạng thái, đang có {goiY.Count}.", nameof(DanhMuc.TrangThaiGoiY));
        danhMuc.TrangThaiGoiY = TrangThaiMon.Ghep(goiY);

        if (string.IsNullOrWhiteSpace(danhMuc.KyHieu))
            danhMuc.KyHieu = TaoKyHieuDanhMuc(danhMuc.TenDanhMuc, khac);
        return Luu(() => _repository.LuuDanhMuc(danhMuc));
    }

    /// <param name="doiAnh">True thì ghi mon.AnhMon (null là bỏ ảnh), false thì giữ ảnh cũ.</param>
    public LoiThucDon? LuuMon(int maNguoiThucHien, MonAn mon, bool doiAnh = false)
    {
        YeuCauChuQuan(maNguoiThucHien);
        mon.KyHieu = mon.KyHieu.Trim().ToUpperInvariant();
        mon.TenMonAn = mon.TenMonAn.Trim();
        mon.DonViTinh = mon.DonViTinh.Trim();

        if (KiemTraKyHieu(mon.KyHieu, nameof(MonAn.KyHieu)) is { } loi)
            return loi;
        if (_repository.LayMon().Any(m => m.MaMonAn != mon.MaMonAn && CungKyHieu(m.KyHieu, mon.KyHieu)))
            return new("Mã món này đã có, hãy chọn mã khác.", nameof(MonAn.KyHieu));
        if (mon.TenMonAn.Length is 0 or > 150)
            return new("Vui lòng nhập tên món (tối đa 150 ký tự).", nameof(MonAn.TenMonAn));
        if (_repository.LayDanhMuc().All(d => d.MaDanhMuc != mon.MaDanhMuc))
            return new("Vui lòng chọn danh mục.", nameof(MonAn.MaDanhMuc));
        if (mon.DonViTinh.Length is 0 or > 30)
            return new("Vui lòng nhập đơn vị tính, ví dụ Phần, Đĩa, Tô.", nameof(MonAn.DonViTinh));
        if (!GiaHopLe(mon.DonGia))
            return new("Giá phải là số nguyên từ 0 đến 1 tỷ đồng.", nameof(MonAn.DonGia));

        if (doiAnh && mon.AnhMon?.Length > KichThuocAnhToiDa)
            return new("Ảnh quá lớn, hãy chọn ảnh khác.");
        return Luu(() => _repository.LuuMon(mon, doiAnh, maNguoiThucHien));
    }

    public LoiThucDon? LuuCombo(int maNguoiThucHien, Combo combo)
    {
        YeuCauChuQuan(maNguoiThucHien);
        combo.KyHieu = combo.KyHieu.Trim().ToUpperInvariant();
        combo.TenCombo = combo.TenCombo.Trim();
        combo.MoTa = RongThanhNull(combo.MoTa);
        combo.GhiChuMacDinh = RongThanhNull(combo.GhiChuMacDinh);

        if (KiemTraKyHieu(combo.KyHieu, nameof(Combo.KyHieu)) is { } loi)
            return loi;
        if (_repository.LayCombo().Any(c => c.MaCombo != combo.MaCombo && CungKyHieu(c.KyHieu, combo.KyHieu)))
            return new("Mã combo này đã có, hãy chọn mã khác.", nameof(Combo.KyHieu));
        if (combo.TenCombo.Length is 0 or > 150)
            return new("Vui lòng nhập tên combo (tối đa 150 ký tự).", nameof(Combo.TenCombo));
        if (combo.MoTa?.Length > 300)
            return new("Mô tả tối đa 300 ký tự.", nameof(Combo.MoTa));
        if (combo.GhiChuMacDinh?.Length > 250)
            return new("Ghi chú tối đa 250 ký tự.", nameof(Combo.GhiChuMacDinh));
        if (KiemTraChiTiet(combo.ChiTiet) is { } loiChiTiet)
            return new(loiChiTiet, nameof(Combo.ChiTiet));
        if (combo.GiaCombo is not { } gia || gia <= 0 || !GiaHopLe(gia))
            return new("Vui lòng nhập giá combo, lớn hơn 0 và không quá 1 tỷ đồng.", nameof(Combo.GiaCombo));

        return Luu(() => _repository.LuuCombo(combo, maNguoiThucHien));
    }

    /// <summary>Tạo bản nháp giống combo cũ với mã mới. Chưa lưu, để Chủ quán sửa trước.</summary>
    public Combo NhanBanCombo(Combo goc)
    {
        const string hauTo = " (bản sao)";
        return new Combo
        {
            KyHieu = GoiYKyHieuCombo(),
            TenCombo = goc.TenCombo[..Math.Min(goc.TenCombo.Length, 150 - hauTo.Length)] + hauTo,
            MoTa = goc.MoTa,
            GhiChuMacDinh = goc.GhiChuMacDinh,
            GiaCombo = goc.GiaCombo,
            ChiTiet = goc.ChiTiet.Select(ct => ct with { }).ToList()
        };
    }

    /// <summary>Chủ quán và Thu ngân đều dùng được.</summary>
    public void DoiConHang(int maNguoiThucHien, int maMonAn, bool conHang)
    {
        YeuCauVaiTro(maNguoiThucHien, "Chỉ Chủ quán và Thu ngân được đổi Còn/Hết.", VaiTro.ChuQuan, VaiTro.ThuNgan);
        _repository.DatConHang(maMonAn, conHang, maNguoiThucHien);
    }

    public void AnHienDanhMuc(int maNguoiThucHien, int maDanhMuc, bool hien)
    {
        YeuCauChuQuan(maNguoiThucHien);
        _repository.DatTrangThaiDanhMuc(maDanhMuc, hien, maNguoiThucHien);
    }

    public void AnHienMon(int maNguoiThucHien, int maMonAn, bool hien)
    {
        YeuCauChuQuan(maNguoiThucHien);
        _repository.DatTrangThaiMon(maMonAn, hien, maNguoiThucHien);
    }

    public void AnHienCombo(int maNguoiThucHien, int maCombo, bool hien)
    {
        YeuCauChuQuan(maNguoiThucHien);
        _repository.DatTrangThaiCombo(maCombo, hien, maNguoiThucHien);
    }

    /// <summary>Mã kế tiếp theo kiểu các món cùng danh mục, ví dụ đã có MC01 đến MC10 thì gợi ý MC11.</summary>
    public string GoiYKyHieuMon(DanhMuc danhMuc)
    {
        var tatCa = _repository.LayMon();
        var tienTo = tatCa.Where(m => m.MaDanhMuc == danhMuc.MaDanhMuc)
            .Select(m => MauKyHieuCoSo().Match(m.KyHieu))
            .Where(khop => khop.Success)
            .GroupBy(khop => khop.Groups[1].Value)
            .MaxBy(nhom => nhom.Count())?.Key;
        if (tienTo is null)
        {
            var chuDau = ChuViet.BoDau(danhMuc.TenDanhMuc).ToUpperInvariant()
                .Split(' ').Where(tu => tu.Length > 0 && char.IsAsciiLetter(tu[0])).Take(3).Select(tu => tu[0]);
            tienTo = string.Concat(chuDau) is { Length: > 0 } chu ? chu : "MON";
        }
        return KyHieuKeTiep(tienTo, tatCa.Select(m => m.KyHieu));
    }

    public string GoiYKyHieuCombo() => KyHieuKeTiep("CB", _repository.LayCombo().Select(c => c.KyHieu));

    private static string KyHieuKeTiep(string tienTo, IEnumerable<string> daCo)
    {
        var soLonNhat = daCo.Select(k => MauKyHieuCoSo().Match(k))
            .Where(khop => khop.Success && khop.Groups[1].Value == tienTo)
            .Select(khop => int.Parse(khop.Groups[2].Value))
            .DefaultIfEmpty(0).Max();
        return $"{tienTo}{soLonNhat + 1:00}";
    }

    private static string TaoKyHieuDanhMuc(string ten, List<DanhMuc> khac)
    {
        var goc = string.Concat(ChuViet.BoDau(ten).ToUpperInvariant().Where(char.IsAsciiLetterOrDigit).Take(25));
        if (goc.Length == 0)
            goc = "DANHMUC";
        var kyHieu = goc;
        for (var so = 2; khac.Any(d => CungKyHieu(d.KyHieu, kyHieu)); so++)
            kyHieu = goc + so;
        return kyHieu;
    }

    private string? KiemTraChiTiet(List<ChiTietCombo> chiTiet)
    {
        if (chiTiet.Any(ct => ct.SoLuong is < 1 or > SoLuongToiDa))
            return $"Số lượng mỗi món phải từ 1 đến {SoLuongToiDa}.";
        if (chiTiet.Sum(ct => ct.SoLuong) < 2)
            return "Combo phải có ít nhất 2 phần món.";
        if (chiTiet.DistinctBy(ct => ct.MaMonAn).Count() != chiTiet.Count)
            return "Một món chỉ được thêm một lần, hãy tăng số lượng.";
        if (chiTiet.Any(ct => ct.GhiChu?.Length > 200))
            return "Ghi chú của món tối đa 200 ký tự.";
        var maDaCo = _repository.LayMon().Select(m => m.MaMonAn).ToHashSet();
        return chiTiet.All(ct => maDaCo.Contains(ct.MaMonAn)) ? null : "Có món không còn trong thực đơn.";
    }

    private static LoiThucDon? Luu(Func<int> ghi)
    {
        try
        {
            ghi();
            return null;
        }
        catch (XungDotDuLieuException ex)
        {
            return new(ex.Message);
        }
    }

    private static LoiThucDon? KiemTraKyHieu(string kyHieu, string truong) =>
        MauKyHieu().IsMatch(kyHieu)
            ? null
            : new("Mã dài 2 đến 30 ký tự, chỉ gồm chữ không dấu, số và các dấu _ -", truong);

    private static bool CungKyHieu(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    private static bool GiaHopLe(decimal gia) => gia is >= 0 and <= GiaToiDa && gia == decimal.Truncate(gia);

    private static string? RongThanhNull(string? chu) => string.IsNullOrWhiteSpace(chu) ? null : chu.Trim();

    private void YeuCauChuQuan(int maNguoiThucHien) =>
        YeuCauVaiTro(maNguoiThucHien, "Chỉ Chủ quán được sửa thực đơn và combo.", VaiTro.ChuQuan);

    private void YeuCauVaiTro(int maNguoiThucHien, string thongBao, params VaiTro[] duocPhep)
    {
        if (_nguoiDungRepository.LayTheoMa(maNguoiThucHien) is not { TrangThai: true } nguoi
            || !duocPhep.Contains(nguoi.VaiTro))
            throw new KhongDuQuyenException(thongBao);
    }

    [GeneratedRegex(@"\A[A-Z0-9_\-]{2,30}\z")]
    private static partial Regex MauKyHieu();

    // Tối đa 6 chữ số để int.Parse không tràn.
    [GeneratedRegex(@"\A([A-Z]+)([0-9]{1,6})\z")]
    private static partial Regex MauKyHieuCoSo();
}
