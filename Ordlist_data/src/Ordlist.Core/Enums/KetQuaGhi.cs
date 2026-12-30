namespace Ordlist.Core.Enums;

/// <summary>Kết quả ghi một dòng dùng chung cho nhiều máy.</summary>
public enum KetQuaGhi
{
    ThanhCong,

    /// <summary>Mã hoặc số điện thoại đã thuộc dòng khác.</summary>
    BiTrung,

    /// <summary>Máy khác đã sửa dòng này sau khi màn hình đọc nó, nên không ghi đè.</summary>
    NguoiKhacDaSua
}
