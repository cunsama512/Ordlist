namespace Ordlist.Core.Enums;

/// <summary>Giá trị khớp cột KetQua của thủ tục dbo.ChotCa.</summary>
public enum KetQuaChotCa
{
    ThanhCong = 0,
    CaDaDong = 1,
    ThieuLyDo = 2,
    SoLieuDaDoi = 3 // Chỉ có khi Chủ quán chốt ca thay, thủ tục ChotCa không trả về số này.
}
