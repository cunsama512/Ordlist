using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Kết quả chốt ca. ThongBao null là đã chốt. TienDuKien là tiền mặt phải có, tính lại ngay lúc chốt.</summary>
public sealed record KetQuaChot(string? ThongBao, decimal TienDuKien, bool CanLyDo = false);

/// <summary>Mở ca, chốt ca. Thu ngân chỉ thấy ca của chính mình; Chủ quán xem mọi ca qua BaoCaoService.</summary>
public class CaLamService
{
    public const int SoCaHien = 30;
    public const int DoDaiLyDo = 300;
    public const int SoDonNhac = 5;

    private readonly ICaLamRepository _repository;
    private readonly INguoiDungRepository _nguoiDung;

    public CaLamService(ICaLamRepository repository, INguoiDungRepository nguoiDung)
    {
        _repository = repository;
        _nguoiDung = nguoiDung;
    }

    public TinhHinhCa LayCaCuaToi(int maThuNgan)
    {
        YeuCauThuNgan(maThuNgan);
        var ca = _repository.LayCaCuaNguoi(maThuNgan, SoCaHien);
        return new TinhHinhCa(ca.FirstOrDefault(c => c.DangMo), ca.Where(c => !c.DangMo).ToList(),
            _repository.LayThuNgoaiCaHomNay(maThuNgan));
    }

    /// <summary>Bắt buộc nhập tiền đầu ca, két trống thì nhập 0. Trả về null nếu thành công.</summary>
    public string? MoCa(int maThuNgan, decimal? tienDauCa)
    {
        YeuCauThuNgan(maThuNgan);
        if (tienDauCa is not >= 0)
            return "Vui lòng nhập số tiền có sẵn trong két. Két trống thì nhập 0.";
        if (_repository.MoCa(maThuNgan, tienDauCa.Value))
            return null;
        YeuCauThuNgan(maThuNgan); // Có thể vừa bị khóa ngay lúc bấm.
        return "Bạn đang có một ca chưa chốt, có thể đã mở ở máy khác.";
    }

    /// <summary>Các đơn của cả quán chưa thu tiền. Chỉ để nhắc, vẫn chốt ca được.</summary>
    public DonChuaThu LayDonChuaThu(int maThuNgan)
    {
        YeuCauThuNgan(maThuNgan);
        return _repository.LayDonChuaThu(SoDonNhac);
    }

    public KetQuaChot ChotCa(int maThuNgan, int maCa, decimal? tienDem, string lyDoLech)
    {
        YeuCauThuNgan(maThuNgan);
        if (tienDem is not >= 0)
            return new KetQuaChot("Vui lòng đếm và nhập số tiền mặt trong két.", 0);
        lyDoLech = lyDoLech.Trim();
        if (lyDoLech.Length > DoDaiLyDo)
            return new KetQuaChot($"Lý do tối đa {DoDaiLyDo} ký tự.", 0);

        var (ketQua, tienDuKien) = _repository.ChotCa(maCa, maThuNgan, tienDem.Value, lyDoLech);
        return ketQua switch
        {
            KetQuaChotCa.ThanhCong => new KetQuaChot(null, tienDuKien),
            KetQuaChotCa.ThieuLyDo => new KetQuaChot("Tiền đếm được đang lệch. Vui lòng ghi lý do để Chủ quán xem.", tienDuKien, true),
            _ => new KetQuaChot("Ca này đã được chốt, có thể ở máy khác. Hãy bấm Tải lại.", tienDuKien)
        };
    }

    private void YeuCauThuNgan(int ma)
    {
        if (_nguoiDung.LayTheoMa(ma) is not { VaiTro: VaiTro.ThuNgan, TrangThai: true })
            throw new KhongDuQuyenException("Chỉ thu ngân đang hoạt động mới dùng được mục Ca làm.");
    }
}
