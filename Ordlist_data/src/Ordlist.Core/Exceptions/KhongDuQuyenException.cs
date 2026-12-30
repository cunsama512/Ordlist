namespace Ordlist.Core.Exceptions;

/// <summary>Người đang đăng nhập không được làm việc này. Message hiện thẳng được cho người dùng.</summary>
public class KhongDuQuyenException(string message) : Exception(message);
