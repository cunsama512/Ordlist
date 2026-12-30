namespace Ordlist.Core.Exceptions;

/// <summary>Dữ liệu đã được sửa ở máy khác sau khi mở ra xem. Message hiện thẳng được cho người dùng.</summary>
public class XungDotDuLieuException(string message) : Exception(message);
