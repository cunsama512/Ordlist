using Ordlist.Business.Services;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.UI;

/// <summary>Các service dùng chung cho mọi màn hình. Phần mới thì thêm một thuộc tính ở đây.</summary>
public sealed class DichVu
{
    public AuthService Auth { get; }
    public MaKhoiPhucService MaKhoiPhuc { get; }
    public NhanVienService NhanVien { get; }
    public CauHinhService CauHinh { get; }
    public KhuyenMaiService KhuyenMai { get; }
    public KhachHangService KhachHang { get; }
    public ThucDonService ThucDon { get; }
    public BaoCaoService BaoCao { get; }
    public CaLamService CaLam { get; }
    public NhatKyService NhatKy { get; }
    public DonHangService DonHang { get; }
    public PhieuBepService PhieuBep { get; }
    public ThayDoiService ThayDoi { get; }

    /// <summary>Chỉ có ở máy giữ dữ liệu của bản nhà hàng; null thì ẩn nút "Cho máy khác kết nối".</summary>
    public KetNoiMangService? KetNoiMang { get; }

    public DichVu(DbHelper dbHelper, bool choMayKhacKetNoi = false)
    {
        var nguoiDungRepository = new NguoiDungRepository(dbHelper);
        PhieuBep = new PhieuBepService(new PhieuBepRepository(dbHelper), nguoiDungRepository);
        DonHang = new DonHangService(new DonHangRepository(dbHelper), nguoiDungRepository);
        ThayDoi = new ThayDoiService(new ThayDoiRepository(dbHelper));
        Auth = new AuthService(nguoiDungRepository);
        MaKhoiPhuc = new MaKhoiPhucService(new MaKhoiPhucRepository(dbHelper), Auth);
        var caLamRepository = new CaLamRepository(dbHelper);
        NhanVien = new NhanVienService(nguoiDungRepository, Auth, caLamRepository);

        var quyen = new KiemTraQuyen(nguoiDungRepository);
        if (choMayKhacKetNoi)
            KetNoiMang = new KetNoiMangService(quyen, new QuanLyCsdl(dbHelper.ConnectionString));
        NhatKy = new NhatKyService(new NhatKyRepository(dbHelper), nguoiDungRepository, quyen);
        CauHinh = new CauHinhService(
            new CauHinhRepository(dbHelper), new SaoLuuRepository(dbHelper), quyen);
        KhuyenMai = new KhuyenMaiService(new KhuyenMaiRepository(dbHelper), quyen);
        KhachHang = new KhachHangService(new KhachHangRepository(dbHelper), quyen);
        ThucDon = new ThucDonService(new ThucDonRepository(dbHelper), nguoiDungRepository);

        BaoCao = new BaoCaoService(new BaoCaoRepository(dbHelper), caLamRepository, nguoiDungRepository);
        CaLam = new CaLamService(caLamRepository, nguoiDungRepository);
    }
}
