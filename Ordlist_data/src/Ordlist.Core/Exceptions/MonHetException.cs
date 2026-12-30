namespace Ordlist.Core.Exceptions;

/// <summary>Đơn có món vừa hết. Màn hình hỏi nhân viên, đồng ý thì thêm <see cref="Ten"/> vào DonHang.VanBanDuHet rồi làm lại.</summary>
public class MonHetException(IReadOnlyList<string> ten) : LoiNghiepVuException($"{string.Join(", ", ten)} đã hết hoặc ngừng bán.")
{
    public IReadOnlyList<string> Ten { get; } = ten;
}
