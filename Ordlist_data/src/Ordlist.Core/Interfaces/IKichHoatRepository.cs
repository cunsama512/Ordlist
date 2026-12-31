namespace Ordlist.Core.Interfaces;

/// <summary>Mã kích hoạt đã nhập cho một máy giữ dữ liệu.</summary>
public record MaKichHoatDaLuu(string MaMay, string Ma);

public interface IKichHoatRepository
{
    IReadOnlyList<MaKichHoatDaLuu> LayTatCa();

    /// <summary>Mỗi máy một mã; nhập lại thì thay mã cũ của máy đó.</summary>
    void Luu(MaKichHoatDaLuu kichHoat);
}
