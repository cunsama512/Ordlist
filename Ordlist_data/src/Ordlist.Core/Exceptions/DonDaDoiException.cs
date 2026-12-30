namespace Ordlist.Core.Exceptions;

/// <summary>Đơn nháp đã được lưu, thanh toán hoặc hủy ở máy khác trước. Màn hình tải lại đơn mới nhất thay vì ghi đè.</summary>
public class DonDaDoiException() : LoiNghiepVuException("Đơn này vừa được lưu ở máy khác nên lần này không ghi đè.");
